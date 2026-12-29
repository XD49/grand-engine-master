using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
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
        static IEnumerator CoalStill(string name, Vector3 at, bool day)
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
                File.WriteAllBytes(Path.Combine(to, name + (close ? "_close.png" : "_3m.png")), t.EncodeToPNG());
            }
            cam.targetTexture = null;
            Object.Destroy(cam.gameObject);
            Object.Destroy(rt);
            Object.Destroy(t);
        }

        // the whole screen as he sees it, with the signs
        static IEnumerator CoalScreen(string name)
        {
            yield return Shot();
            string to = System.Environment.GetEnvironmentVariable("GE_CHARCOAL_OUT");
            if (string.IsNullOrEmpty(to)) yield break;
            Directory.CreateDirectory(to);
            File.WriteAllBytes(Path.Combine(to, name + ".png"), shot.EncodeToPNG());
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
            if (lumps.Count == 0) yield break;
            Say(!logs.Any(p => Wood.W.Pieces.Contains(p)), "the charred logs are gone");
            yield return Kept(3);
            yield return CoalStill("2_the_lumps", at, true);

            // 3. one taken with F by the crosshair
            O.Move.Place(Ground(at + Vector3.left * 1.5f), 90f);
            yield return Kept(2);
            WoodPiece mine = null;
            foreach (var p in lumps.OrderBy(p => (p.Mid - O.Valley.Player.transform.position).magnitude))
            {
                yield return GateInput.LookAt(O.Valley.Camera, p.Mid);
                yield return Kept(0.4);
                if (Wood.Aimed == null || Wood.Aimed.Kind != CharcoalRule.Kind) continue;
                mine = Wood.Aimed;
                break;
            }
            Say(mine != null, "the crosshair finds a lump");
            if (mine == null) yield break;
            yield return CoalScreen("3_aimed_at_a_lump");
            int had = bag.Inv.CountOf(CharcoalRule.Kind);
            yield return GateInput.Tap(Key.F);
            yield return Kept(1);
            Say(bag.Inv.CountOf(CharcoalRule.Kind) == had + 1 && !Wood.W.Pieces.Any(p => p == mine && !p.Held && !p.Carried), "F: one lump more in the pack, and it is off the ground");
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
            keepWell = false;
            Say(errors.Count == 0, $"errors logged: {errors.Count} {(errors.Count > 0 ? errors[0] : "")}");
        }
    }
}
