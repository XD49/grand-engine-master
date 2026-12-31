using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Hud.EditorTools
{
    // CHARCOAL-1, the look and feel in the play world: a dead fire with wood left, the wait, the lumps, one taken with F, burnt again.
    // Needs fire.charcoal on as Play starts: -mySwitches <a file with fire.charcoal,1>. Pictures go to GE_CHARCOAL_OUT, outside git.
    // FORCED: the fire is lit and put out by the gate, he is kept well, the night scene's own weather is off.
    public static partial class HudGate
    {
        public static void Charcoal()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            Begin("charcoal.txt", RunCharcoal());
        }

        static List<WoodPiece> CoalLogs(Vector3 at, int count)
        {
            var logs = new List<WoodPiece>();
            for (int k = 0; k < count; k++)
            {
                var along = Quaternion.Euler(0f, k * 60f, 0f) * Vector3.right;
                var mid = at + Vector3.up * (0.06f + 0.1f * k);
                var p = Wood.W.MakeOf("log", 11f, 0.45f, 0f, mid - along * 0.22f, mid + along * 0.22f);
                CoalState(p, SegState.Burning, 1f);
                Wood.W.Pieces.Add(p);
                Wood.PlaceAt(p, at, along);
                logs.Add(p);
            }
            return logs;
        }

        static void CoalState(WoodPiece p, SegState to, float heat)
        {
            for (int i = 0; i < p.S.Length; i++)
            {
                if (p.S[i].S == SegState.Ash) continue;
                p.S[i].S = to;
                p.S[i].Heat = heat;
                p.S[i].Kw = 0f;
                p.S[i].Charred = true;
            }
        }

        static List<WoodPiece> CoalLumps(Vector3 at) => Wood.W.Pieces.Where(p => p.Kind == CharcoalRule.Kind && !p.Held && (p.Mid - at).magnitude < 3f).ToList();
        static string CoalSays(IEnumerable<WoodPiece> all) =>
            string.Join(", ", all.SelectMany(p => p.S).GroupBy(s => s.S).Select(g => $"{g.Count()} {g.Key}")) + $"; {all.Sum(p => p.Kg):0.00} kg, {all.SelectMany(p => p.S).Sum(s => s.Kw):0.0} kW";

        // two pictures: from his eye 3 m off, and close
        static IEnumerator CoalStill(string name, Vector3 at, bool day, bool far = false)
        {
            string to = System.Environment.GetEnvironmentVariable("GE_CHARCOAL_OUT");
            if (string.IsNullOrEmpty(to)) yield break;
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * (day ? 0.5f : 1f) + 60f);
            O.Snow.SetWeatherNow(day ? WeatherKind.Snowfall : WeatherKind.Clear);
            yield return Kept(1.5);
            Directory.CreateDirectory(to);
            var cam = new GameObject("charcoal still").AddComponent<Camera>();
            cam.CopyFrom(Camera.main);
            LookTest.PostOn(cam);
            var rt = new RenderTexture(1280, 720, 24);
            cam.targetTexture = rt;
            cam.aspect = 1280f / 720f;
            var t = new Texture2D(1280, 720, TextureFormat.RGB24, false);
            foreach (bool close in new[] { false, true })
            {
                cam.transform.position = at + (close ? new Vector3(-0.8f, 1.1f, -0.6f) : new Vector3(-2.4f, 1.7f, -1.8f));
                cam.transform.LookAt(at);
                cam.Render();
                RenderTexture.active = rt;
                t.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
                t.Apply();
                RenderTexture.active = null;
                // one picture in memory at a time
                File.WriteAllBytes(Path.Combine(to, name + (close ? "_close.png" : "_3m.png")), t.EncodeToPNG());
            }
            if (far)
            {
                // from 8 m, at the height of his eyes
                cam.transform.position = at + new Vector3(-6.4f, 1.6f, -4.5f);
                cam.transform.LookAt(at);
                cam.Render();
                RenderTexture.active = rt;
                t.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0);
                t.Apply();
                RenderTexture.active = null;
                File.WriteAllBytes(Path.Combine(to, name + "_8m.png"), t.EncodeToPNG());
            }
            cam.targetTexture = null;
            Object.Destroy(cam.gameObject);
            rt.Release();
            Object.Destroy(rt);
            Object.Destroy(t);
            yield return CoalFree(name);
        }

        // the laptop has little memory: what a picture took is given back before the next
        static IEnumerator CoalFree(string name)
        {
            yield return null;
            yield return null;
            var op = Resources.UnloadUnusedAssets();
            while (!op.isDone) yield return null;
            System.GC.Collect();
            Log($"   picture {name} written; Unity holds {UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() / 1048576} MB");
        }

        // the mouse turns the view until the crosshair is on a point. Goes by where the camera truly looks
        static float coalOff;
        static IEnumerator CoalLook(Vector3 at)
        {
            var fc = O.Valley.Camera;
            float sens = Mathf.Max(1e-4f, fc.Settings.mouseSens);
            for (int k = 0; k < 200; k++)
            {
                var eye = fc.Cam.transform;
                var want = Quaternion.LookRotation(at - eye.position).eulerAngles;
                var now = eye.rotation.eulerAngles;
                float yaw = Mathf.DeltaAngle(now.y, want.y);
                float down = Mathf.DeltaAngle(now.x, want.x);
                coalOff = Vector3.Angle(eye.forward, at - eye.position);
                if (coalOff < 0.7f) yield break;
                GateInput.MoveDelta(new Vector2(Mathf.Clamp(yaw * 0.4f, -15f, 15f), -Mathf.Clamp(down * 0.4f, -10f, 10f)) / sens);
                Keep();
                yield return null;
                yield return null;
            }
        }

        static string CoalAim(IEnumerable<WoodPiece> lumps)
        {
            var eye = O.Valley.Camera.Cam.transform;
            var me = O.Valley.Player.transform.position;
            float Far(Vector3 p) => new Vector2(p.x - me.x, p.z - me.z).magnitude;
            var a = Wood.Aimed;
            string on = a == null ? "nothing" : $"{a.Kind} {a.Id}, {Far(a.Mid):0.00} m from him";
            return $"aimed at: {on}; the view is {eye.eulerAngles.x:0} deg down, eye {eye.position.y - me.y:0.0} m over his feet, mouse taken {CursorGate.Locked}, in his hand {(Wood.Live != null ? Wood.Live.Kind : "nothing")}; "
                + $"reach {Wood.pickReachM:0.0} m; lumps (id, m from him, deg off the crosshair): "
                + string.Join("; ", lumps.Select(p => $"{p.Id} {Far(p.Mid):0.00} m {Vector3.Angle(eye.forward, p.Mid - eye.position):0.0}"));
        }

        // the whole screen as he sees it, with the signs
        static IEnumerator CoalScreen(string name)
        {
            yield return Shot();
            string to = System.Environment.GetEnvironmentVariable("GE_CHARCOAL_OUT");
            if (string.IsNullOrEmpty(to)) yield break;
            Directory.CreateDirectory(to);
            File.WriteAllBytes(Path.Combine(to, name + ".png"), shot.EncodeToPNG());
            Object.Destroy(shot);
            shot = null;
            yield return CoalFree(name);
        }

        static IEnumerator RunCharcoal()
        {
            yield return Play(true);
            yield return Until(() =>
            {
                O = Object.FindAnyObjectByType<OneRig>();
                Wood = Object.FindAnyObjectByType<WoodFireRig>();
                Cold = Object.FindAnyObjectByType<ColdBody>();
                return O && O.Ready && Wood && Wood.Ready && CrashWatchRig.I && CrashWatchRig.I.HullNightLaid;
            }, 400);
            // a run without a window cannot lock the mouse, and the view turns only while it is locked: this counts as locked
            CursorGate.Driven = true;
            GateInput.Begin();
            while (CrashWatchRestart.BlackUp) yield return null;
            yield return Wait(8);
            Say(LoopCharcoal.On && LoopCharcoal.I, "fire.charcoal is on and its object is in the scene");
            if (!LoopCharcoal.I) yield break;
            keepWell = true;
            foreach (var l in Object.FindObjectsByType<GE.Survival.Swarm.SwarmLife>(FindObjectsSortMode.None)) l.enabled = false;
            foreach (var death in Object.FindObjectsByType<CrashWatchDeath>(FindObjectsSortMode.None)) death.enabled = false;
            foreach (var n in Object.FindObjectsByType<NightScene>(FindObjectsSortMode.None)) n.enabled = false;
            var bag = Object.FindAnyObjectByType<LoopInventory>();
            var he = Ground(O.Valley.Player.transform.position + new Vector3(60f, 0f, -30f));
            O.Move.Place(he, 90f);
            yield return Kept(4);
            var at = Ground(he + Vector3.right * 2f);

            // 1. a fire burns for a minute and a half, then it is dead with wood left
            var logs = CoalLogs(at, 3);
            float whole = logs.Sum(p => p.Kg);
            yield return Kept(5);
            Log($"   the fire: {CoalSays(logs)}");
            yield return CoalStill("0_the_fire", at, true);
            yield return Kept(85);
            foreach (var p in logs) CoalState(p, SegState.Cold, 0f);
            float dead = Wood.SceneS;
            float left = logs.Sum(p => p.Kg);
            Log($"   put out by the gate: {left:0.00} kg of {whole:0.00} is left; {CoalSays(logs)}");
            yield return Kept(2);
            yield return CoalStill("1_dead_fire_wood_left", at, true);

            // 2. the wait
            while (Wood.SceneS < dead + LoopCharcoal.S.waitS - 5f)
            {
                Keep();
                yield return null;
            }
            Say(CoalLumps(at).Count == 0, $"{Wood.SceneS - dead:0} s after the last glow: no lump yet");
            yield return Until(() => CoalLumps(at).Count > 0, 30);
            var lumps = CoalLumps(at);
            float kg = lumps.Sum(p => p.Kg);
            Say(lumps.Count > 0, $"{Wood.SceneS - dead:0} s after the last glow: {lumps.Count} lumps, {kg:0.00} kg, {kg / left:0.00} of the wood that was left");
            Say(!logs.Any(p => Wood.W.Pieces.Contains(p)), "the charred logs are gone");
            if (lumps.Count == 0)
            {
                Log("   FORCED: the gate lays eleven lumps itself, for the pictures");
                foreach (var p in logs) Wood.W.Pieces.Remove(p);
                for (int k = 0; k < 11; k++)
                {
                    var dir = Quaternion.Euler(0f, k * 137.5f, 0f) * Vector3.forward;
                    var p = CharcoalRule.Lump(Wood.W, LoopCharcoal.S, at, dir, CharcoalRule.LumpKg(LoopCharcoal.S));
                    Wood.W.Pieces.Add(p);
                    Wood.PlaceAt(p, at + dir * (0.05f + 0.02f * k), dir);
                }
                yield return Kept(2);
                lumps = CoalLumps(at);
            }
            yield return Kept(3);
            yield return CoalStill("2_the_lumps", at, true);

            // 3. one taken with F by the crosshair
            O.Move.Place(Ground(at + Vector3.left * 1.5f), 90f);
            yield return Kept(2);
            Log("   before he looks: " + CoalAim(lumps));
            WoodPiece mine = null;
            bool turned = false;
            foreach (var p in lumps.OrderBy(p => (p.Mid - O.Valley.Player.transform.position).magnitude))
            {
                yield return CoalLook(p.Mid);
                bool there = coalOff < 0.7f;
                turned |= there;
                yield return Kept(0.4);
                Log($"   looks at lump {p.Id}: {(there ? "the view arrived" : $"the view did NOT arrive, {coalOff:0.0} deg off")}; {CoalAim(lumps)}");
                if (Wood.Aimed == null || Wood.Aimed.Kind != CharcoalRule.Kind) continue;
                mine = Wood.Aimed;
                break;
            }
            Say(turned, "the mouse turned his view onto a lump (if not: the gate's fault, not the game's)");
            Say(mine != null, "the crosshair finds a lump");
            if (mine == null)
            {
                Log("   FORCED: the gate names the nearest lump as the one aimed at, for the pictures and for F");
                mine = lumps.OrderBy(p => (p.Mid - O.Valley.Player.transform.position).magnitude).First();
                Wood.AimTest = mine;
                yield return Kept(0.3);
            }
            var sign = Object.FindAnyObjectByType<GameHud>();
            // the words as drawn: the HUD's state is empty again once it has drawn
            string Drawn(string part) => sign && sign.OnScreen.Contains(part) ? sign.Written(part) : "";
            string says = (Drawn(HudParts.PromptKey) + " " + Drawn(HudParts.PromptWord)).Trim();
            Say(says == "F take charcoal", $"the sign says 'F take charcoal' ('{says}')");
            yield return CoalScreen("3_aimed_at_a_lump");
            int had = bag.Inv.CountOf(CharcoalRule.Kind);
            yield return GateInput.Tap(Key.F);
            yield return Kept(1);
            Say(bag.Inv.CountOf(CharcoalRule.Kind) == had + 1 && !Wood.W.Pieces.Any(p => p == mine && !p.Held && !p.Carried), "F: one lump more in the pack, and it is off the ground");
            Wood.AimTest = null;
            // two more, so that the square has a number to show (one thing shows none, wood too)
            foreach (var p in CoalLumps(at).OrderBy(p => (p.Mid - O.Valley.Player.transform.position).magnitude).Take(6))
            {
                if (bag.Inv.CountOf(CharcoalRule.Kind) >= had + 3) break;
                yield return CoalLook(p.Mid);
                yield return Kept(0.4);
                if (Wood.Aimed == null || Wood.Aimed.Kind != CharcoalRule.Kind) continue;
                yield return GateInput.Tap(Key.F);
                yield return Kept(1);
            }
            int have = bag.Inv.CountOf(CharcoalRule.Kind);
            int square = System.Array.FindIndex(bag.Inv.Slots.ToArray(), s => s.Id == CharcoalRule.Kind);
            var pack = Object.FindAnyObjectByType<GE.Survival.Inventory.InventoryView>();
            string written = pack && square >= 0 ? pack.Written(square) : "no square";
            Say(have == had + 3, $"three lumps are in the pack ({have - had})");
            Say(have > 1 && written == "|" + have, $"square {square + 1} shows a picture and the number {have} ('{written}')");
            yield return GateInput.Tap(Key.Tab);
            yield return Kept(1);
            yield return CoalScreen("4_in_the_pack");
            yield return GateInput.Tap(Key.Tab);

            // 4. burnt again: two new logs lit on the heap
            lumps = CoalLumps(at);
            float before = lumps.Sum(p => p.Kg);
            O.Move.Place(he, 90f);
            logs = CoalLogs(at, 2);
            double t0 = Time.timeAsDouble;
            yield return Until(() => lumps.Any(p => p.AnyHot), 180);
            Say(lumps.Any(p => p.AnyHot), $"a fire on them lights them: the first after {Time.timeAsDouble - t0:0} s");
            yield return CoalStill("5_burning_again", at, true);
            for (int k = 1; k <= 6; k++)
            {
                yield return Kept(20);
                Log($"   {k * 20} s on: lumps {CoalSays(lumps)}; logs {CoalSays(logs)}");
            }
            int hot = lumps.Count(p => p.AnyHot);
            yield return CoalStill("6_burning_day", at, true);
            yield return CoalStill("7_burning_night", at, false);
            Say(lumps.Sum(p => p.Kg) < before, $"the lumps burn away: {before:0.00} kg, now {lumps.Sum(p => p.Kg):0.00}; {hot} of {lumps.Count} glow");
            // the logs taken off: what the lumps do alone
            foreach (var p in logs) Wood.W.Pieces.Remove(p);
            yield return Kept(20);
            Log($"   20 s without the logs: {CoalSays(lumps)}");
            yield return CoalStill("8_lumps_alone_night", at, false);
            float then = lumps.Sum(p => p.Kg);
            for (int k = 2; k <= 6; k++)
            {
                yield return Kept(20);
                Log($"   {k * 20} s without the logs: {CoalSays(lumps)}");
            }
            int flames = lumps.Count(p => p.AnyBurning);
            Say(flames == lumps.Count, $"a heap alone keeps burning: {flames} of {lumps.Count} lumps in flame after 120 s; {(then - lumps.Sum(p => p.Kg)) * 1000f:0} g burnt in the last 100 s");
            keepWell = false;
            CursorGate.Driven = false;
            Say(errors.Count == 0, $"errors logged: {errors.Count} {(errors.Count > 0 ? errors[0] : "")}");
        }
    }
}
