using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.AnimMix;
using GE.Survival.CrashWatch;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.One;
using GE.Survival.Snow;
using GE.Survival.Terrain;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Hud.EditorTools
{
    // CLIMB-LEG-1 (the director, 12-24: "The leg keep shooting up when climb"). The sleeper world as he starts it: real keys at what stands round his start.
    // Every frame: how high each toe and knee is over his hips, and how fast it goes against his hips. Env LEGS_TO = the name of the folder (before / after).
    public static partial class HudGate
    {
        public static void Legs()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            // another world than the scene's own, in memory only
            if (int.TryParse(System.Environment.GetEnvironmentVariable("LEGS_SEED"), out int seed)) UnityEditor.AssetDatabase.LoadAssetAtPath<TerrainSettings>("Assets/_Survival/LoopScene/Settings/LoopTerrainSettings.asset").seed = seed;
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            legsTo = System.Environment.GetEnvironmentVariable("LEGS_TO") ?? "before";
            Begin($"legs_{legsTo}.txt", RunLegs());
        }
        static string legsTo;
        static MixClimber Climb;
        static FreeClimber Free;
        static Camera legCam;

        struct Spot
        {
            public Vector3 Feet;
            public Vector3 Into;
            public float Height;
            public string On;
        }

        static IEnumerator RunLegs()
        {
            sleeperTo = Out + "legs_" + legsTo + "/";
            Directory.CreateDirectory(sleeperTo);
            yield return Play(true);
            yield return Until(() =>
            {
                O = Object.FindAnyObjectByType<OneRig>();
                Wood = Object.FindAnyObjectByType<WoodFireRig>();
                H = Object.FindAnyObjectByType<GameHud>();
                Cold = Object.FindAnyObjectByType<ColdBody>();
                return O && O.Ready && Wood && Wood.Ready && H && H.Top != null && WorldPlayer.I && CrashWatchRig.I && CrashWatchRig.I.CrashLaid && CrashWatchSleepers.Made.Count > 0;
            }, 300);
            TerrainOne.DebugHud = false;
            GateInput.Begin();
            yield return Wait(8);
            yield return GateInput.Click();
            keepWell = true;
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * 0.5f);
            Climb = WorldPlayer.I.Rig.Climber;
            Free = WorldPlayer.I.Rig.Free;
            Log($"the climber: gear {Free && Free.Gear}, slopes without gear {Free && Free.Able}, hands state {Climb.S.ledge.handsState}");
            var him = O.Valley.Player.transform;
            var start = him.position;
            var spots = new List<Spot>();
            var steep = new List<Spot>();
            Scan(start, spots, steep);
            Log($"round his start (45 m): {spots.Count} places with a ledge, {steep.Count} places at the foot of steep ground");
            Time.captureFramerate = 60;
            // one of each thing and each kind of climb
            var used = new HashSet<string>();
            int n = 0;
            bool slopes = System.Environment.GetEnvironmentVariable("LEGS_ONLY") is "slopes" or "one" or "pairs" or "count" or "still" or "speed" or "walk8" or "edge" or "bank" or "stand" or "leave";
            highTold = highTries = 0;
            foreach (var s in spots.OrderBy(q => (q.Feet - start).sqrMagnitude))
            {
                if (slopes) break;
                string kind = s.On + (s.Height < 0.7f ? " a" : s.Height < 1.3f ? " b" : s.Height < 1.9f ? " c" : s.Height < 2.4f ? " d" : " e");
                if (!used.Add(kind)) continue;
                yield return LegTry($"{++n:00} {s.On} {s.Height:0.00} m", s, false);
                if (n >= 22) break;
            }
            if (System.Environment.GetEnvironmentVariable("LEGS_ONLY") == "walk8") yield return Walk8(start, steep);
            else if (System.Environment.GetEnvironmentVariable("LEGS_ONLY") == "edge") yield return Edges(start, steep);
            else if (System.Environment.GetEnvironmentVariable("LEGS_ONLY") == "bank") yield return Bank();
            else if (System.Environment.GetEnvironmentVariable("LEGS_ONLY") == "stand") yield return Stands(spots, start);
            else if (System.Environment.GetEnvironmentVariable("LEGS_ONLY") == "leave") yield return Leaves(steep, spots, start);
            else if (System.Environment.GetEnvironmentVariable("LEGS_ONLY") == "speed") yield return LegSpeed(start, steep);
            else if (System.Environment.GetEnvironmentVariable("LEGS_ONLY") is "count" or "still") yield return LegCount(start, steep);
            else if (System.Environment.GetEnvironmentVariable("LEGS_ONLY") != "ledges") yield return LegPairs(start, steep);
            Log($"HIGH tries with a foot kept up by his hip while on his feet: {highTries}");
            Time.captureFramerate = 0;
            Say(errors.Count == 0, $"errors logged: {errors.Count} {(errors.Count > 0 ? errors[0] : "")}");
        }

        static float toeTop;
        static bool held;

        // every steep place round his start: which ones he takes hold of, and those climbed twice, the capsule in the way and not
        static IEnumerator LegPairs(Vector3 start, List<Spot> steep)
        {
            var found = new List<Spot>();
            foreach (var s in steep.OrderBy(q => (q.Feet - start).sqrMagnitude))
            {
                float yaw = Mathf.Atan2(s.Into.x, s.Into.z) * Mathf.Rad2Deg;
                O.Move.Place(s.Feet, yaw);
                O.Valley.Camera.ResetView(yaw);
                yield return Frames(20);
                Keep();
                GateInput.Hold(Key.W, true);
                bool on = false;
                for (int f = 0; f < 90 && !on; f++)
                {
                    yield return null;
                    Keep();
                    on = Free.OnWall;
                }
                GateInput.Hold(Key.W, false);
                if (on) found.Add(s);
                yield return Frames(10);
            }
            Log($"of {steep.Count} steep places he took hold of {found.Count}");
            // the walker is put down with his body switched off and on: is he still let through?
            var body = WorldPlayer.I.Rig.Player.Controller;
            var ghosts = Object.FindObjectsByType<Collider>(FindObjectsSortMode.None).Where(c => c.name == "body keep-out" || c.name.StartsWith("swarm hit")).ToList();
            int passed = ghosts.Count(c => Physics.GetIgnoreCollision(c, body));
            Say(ghosts.Count > 0 && passed == ghosts.Count, $"after {steep.Count} times put down, physics still lets him through {passed} of {ghosts.Count} (the capsule and the enemies' boxes)");
            var tops = new List<float>[] { new List<float>(), new List<float>() };
            int n = 0;
            foreach (var s in found.Take(24))
            {
                n++;
                for (int k = 0; k < 2; k++)
                {
                    LedgeFind.PassOn = k == 1;
                    yield return LegTry($"p{n:00} slope {s.Height:0} deg {(k == 0 ? "off" : "on")}", s, true);
                    if (held) tops[k].Add(toeTop);
                }
            }
            LedgeFind.PassOn = true;
            for (int k = 0; k < 2; k++)
                Log($"PAIRS fix {(k == 0 ? "off" : "on")}: {tops[k].Count} climbs held; a toe over his hips in {tops[k].Count(x => x > 0f)}, within 0.2 m under them in {tops[k].Count(x => x <= 0f && x > -0.2f)}; the highest {(tops[k].Count > 0 ? tops[k].Max() : 0f):+0.00;-0.00} m, the middle one {(tops[k].Count > 0 ? tops[k].OrderBy(x => x).ElementAt(tops[k].Count / 2) : 0f):+0.00;-0.00} m");
        }

        // the Lead's question: which slopes round his start change with the fix, and does he ever hold one steeper than the rule? And where he takes hold and stands still
        static IEnumerator LegCount(Vector3 start, List<Spot> steep)
        {
            Log($"the rule: walks to {Inner("WalkTop")} deg, bare hands to {Free.S.bareTo:0} deg (S.bareTo), steeper needs the gear");
            var order = steep.OrderBy(q => (q.Feet - start).sqrMagnitude).ToList();
            var got = new bool[2, order.Count];
            var most = new float[2];
            int stills = 0, tries = 0;
            bool only = System.Environment.GetEnvironmentVariable("LEGS_ONLY") == "still";
            for (int k = only ? 1 : 0; k < 2; k++)
                for (int i = 0; i < order.Count; i++)
                {
                    LedgeFind.PassOn = k == 1;
                    yield return LegHold(order[i], 0f, 0f);
                    got[k, i] = held;
                    most[k] = Mathf.Max(most[k], faceMost);
                    Log($"c{i + 1:000} {order[i].Height:0} deg, fix {(k == 0 ? "off" : "on")}: {(held ? $"HELD, the face at first {faceFirst:0} deg, at most {faceMost:0}" : "not held")}; note: {firstNo}");
                }
            LedgeFind.PassOn = true;
            foreach (var band in new[] { (0f, 42f), (42f, 50f), (50f, 60f), (60f, 90f) })
            {
                var at = Enumerable.Range(0, order.Count).Where(i => order[i].Height >= band.Item1 && order[i].Height < band.Item2).ToList();
                Log($"COUNT {band.Item1:0} to {band.Item2:0} deg: {at.Count} places; held with the fix off {at.Count(i => got[0, i])}, on {at.Count(i => got[1, i])}; new {at.Count(i => got[1, i] && !got[0, i])}, lost {at.Count(i => !got[1, i] && got[0, i])}");
            }
            Log($"COUNT the steepest face he held: fix off {most[0]:0.0} deg, on {most[1]:0.0} deg");
            // the same slopes again and again, a little beside and a little turned, till he stands still
            for (int turn = 0; turn < (only ? 9 : 5); turn++)
                for (int i = 0; i < order.Count; i++)
                {
                    if (!got[1, i]) continue;
                    tries++;
                    int was = stillSeen;
                    yield return LegHold(order[i], (turn - 2) * 0.12f, (turn - 2) * 7f);
                    if (stillSeen > was)
                    {
                        stills++;
                        Log($"   that was c{i + 1:000} {order[i].Height:0} deg, {(turn - 2) * 0.12f:+0.00;-0.00} m aside, turned {(turn - 2) * 7f:0} deg");
                    }
                }
            Log($"STILL: {stills} of {tries} tries");
        }
        // the speed the walker says, against how far he really went, on the level, running and on the free climb; and who in this world reads it
        static IEnumerator LegSpeed(Vector3 start, List<Spot> steep)
        {
            var parts = Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);
            Log($"SPEED who reads it here: camera bob {parts.Count(q => q.GetType().Name == "WalkPlayCam")}, its steps and breath {parts.Count(q => q.GetType().Name == "WalkPlaySound")}, the cold body {(Cold ? 1 : 0)} (warmth by the felt cold alone: {Cold.Cold.zeroRule}), the shown body {(Climb.Mix ? 1 : 0)}");
            for (int run = 0; run < 2; run++)
            {
                O.Move.Place(start, O.Valley.Player.Yaw);
                yield return Frames(30);
                GateInput.Hold(Key.LeftShift, run == 1);
                GateInput.Hold(Key.W, true);
                yield return Frames(40);
                yield return SpeedOver(run == 1 ? "running" : "walking", 90, () => true);
                GateInput.Hold(Key.W, false);
                GateInput.Hold(Key.LeftShift, false);
                yield return Frames(10);
            }
            int n = 0;
            foreach (var s in steep.OrderBy(q => (q.Feet - start).sqrMagnitude))
            {
                if (n >= 8) break;
                float yaw = Mathf.Atan2(s.Into.x, s.Into.z) * Mathf.Rad2Deg;
                O.Move.Place(s.Feet, yaw);
                O.Valley.Camera.ResetView(yaw);
                yield return Frames(20);
                Keep();
                GateInput.Hold(Key.W, true);
                for (int f = 0; f < 90 && !Free.OnWall; f++)
                {
                    yield return null;
                    Keep();
                }
                if (Free.OnWall)
                {
                    n++;
                    yield return SpeedOver($"climbing {n}, {s.Height:0} deg", 90, () => Free.OnWall);
                    // on, or over the top
                    yield return SpeedOver($"climb {n}, the next half second{(Free.OnWall ? "" : ", off the wall")}", 30, () => true);
                    // let go: the first second off the wall
                    GateInput.Hold(Key.W, false);
                    yield return GateInput.Tap(Key.LeftCtrl);
                    yield return SpeedOver($"climb {n}, let go", 60, () => true);
                }
                GateInput.Hold(Key.W, false);
                yield return Frames(20);
            }
        }
        static IEnumerator SpeedOver(string what, int frames, System.Func<bool> on)
        {
            var him = O.Valley.Player.transform;
            var was = him.position;
            var said = new List<float>();
            var real = new List<float>();
            var body = new List<float>();
            var arm = typeof(MixBody).GetField("runArm", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            float armMost = 0f, outOf = 0f;
            var doing = new Dictionary<string, int>();
            int runs = 0;
            for (int f = 0; f < frames; f++)
            {
                yield return null;
                Keep();
                if (!on()) break;
                var step = him.position - was;
                was = him.position;
                step.y = 0f;
                real.Add(step.magnitude / Mathf.Max(1e-4f, Time.deltaTime));
                said.Add(O.Valley.Player.Speed);
                body.Add(Climb.Mix.Speed);
                armMost = Mathf.Max(armMost, (float)arm.GetValue(Climb.Mix));
                if (Cold.Running) runs++;
                doing.TryGetValue(Cold.Doing ?? "?", out int c);
                doing[Cold.Doing ?? "?"] = c + 1;
                var v = O.Valley.Player.Controller.velocity;
                v.y = 0f;
                if (Free.OnWall) outOf += Vector3.Dot(v, MixClimber.Flat((Vector3)Inner("N")).normalized);
            }
            if (said.Count == 0) yield break;
            Log($"SPEED {what}: {said.Count} frames; really {real.Average():0.00} m/s (most {real.Max():0.00}); the walker says {said.Average():0.00} (most {said.Max():0.00}); the shown body says {body.Average():0.00} (most {body.Max():0.00}); the controller's own number out of the face {outOf / said.Count:0.00}; running arms at most {armMost:0.00}; the cold body: running in {runs} frames, {string.Join(", ", doing.Select(d => d.Key + " " + d.Value))}");
        }
        static float faceFirst, faceMost;
        static string firstNo;
        static int stillSeen;
        static object Inner(string f)
        {
            const System.Reflection.BindingFlags all = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public;
            var fi = typeof(FreeClimber).GetField(f, all);
            if (fi != null) return fi.GetValue(Free);
            var pi = typeof(FreeClimber).GetProperty(f, all);
            return pi != null ? pi.GetValue(Free) : "?";
        }
        static string Insides()
        {
            var l = new List<string>();
            foreach (var f in new[] { "Now", "P", "N", "U", "inT", "outW", "stuckT", "noTop", "auto", "autoAt", "keyKept", "flip", "topView", "full", "edgeTake", "skid", "playT", "phV", "rules", "yaw" })
            {
                var v = Inner(f);
                l.Add($"{f} {(v is Vector3 q ? q.ToString("0.00") : v ?? "none")}");
            }
            return string.Join(", ", l);
        }
        static IEnumerator LegHold(Spot s, float aside, float turned)
        {
            var him = O.Valley.Player.transform;
            var feet = s.Feet + Vector3.Cross(Vector3.up, s.Into) * aside;
            feet.y = O.Valley.Ground.SurfaceHeight(feet.x, feet.z);
            float yaw = Mathf.Atan2(s.Into.x, s.Into.z) * Mathf.Rad2Deg + turned;
            O.Move.Place(feet, yaw);
            O.Valley.Camera.ResetView(yaw);
            yield return Frames(20);
            Keep();
            held = false;
            faceFirst = faceMost = 0f;
            firstNo = "";
            GateInput.Hold(Key.W, true);
            var at = Vector3.zero;
            int still = 0;
            var story = new List<string>();
            string told = "";
            for (int f = 0; f < 240; f++)
            {
                yield return null;
                Keep();
                if (!Free.OnWall)
                {
                    if (held || f > 90) break;
                    if (Free.Note.StartsWith("no hold")) firstNo = Free.Note;
                    continue;
                }
                if (!held) faceFirst = Free.FaceDeg;
                held = true;
                faceMost = Mathf.Max(faceMost, Free.FaceDeg);
                var hips = (Vector3)Inner("P");
                // every change of what he is told and what he says, by frame
                string now = $"told {O.Valley.Player.Move} '{Free.Note}' {Free.Now} noTop {Inner("noTop")} keyboard {Keyboard.current?.name}";
                if (now != told) story.Add($"{f}: {now}, P {hips:0.00}");
                told = now;
                if ((hips - at).magnitude > 0.05f)
                {
                    at = hips;
                    still = 0;
                }
                else still++;
                if (still < 75) continue;
                stillSeen++;
                Log($"STILL at {f / 60f:0.0} s, up {him.position.y - s.Feet.y:0.00} m: note '{Free.Note}', way '{Free.Way}'; the key W {Keyboard.current.wKey.isPressed}, he is told {O.Valley.Player.Move}, input on {Climb.Input && Climb.Input.enabled}, view {O.Valley.Camera.Yaw:0}, {Free.Dbg}");
                Log("      " + Insides());
                Log($"      story ({story.Count} changes): " + string.Join(" | ", story.Skip(Mathf.Max(0, story.Count - 12))));
                Log($"      keyboards: {string.Join(", ", InputSystem.devices.OfType<Keyboard>().Select(q => q.name + (q == Keyboard.current ? " (current)" : "") + (q.enabled ? "" : " OFF")))}; the test holds W: {GateInput.Down(Key.W)}; focus {Application.isFocused}");
                // does he go on when the key is let go and pressed again?
                GateInput.Hold(Key.W, false);
                yield return Frames(15);
                GateInput.Hold(Key.W, true);
                yield return Frames(60);
                Log($"      the key let go and pressed again: {(Free.OnWall ? $"{((Vector3)Inner("P") - at).magnitude:0.00} m on" : "off the wall")}, note '{Free.Note}', way '{Free.Way}'");
                break;
            }
            GateInput.Hold(Key.W, false);
            yield return Frames(10);
        }

        static void Scan(Vector3 mid, List<Spot> spots, List<Spot> steep)
        {
            var q = Climb.Query();
            for (float x = -44f; x <= 44f; x += 1.5f)
                for (float z = -44f; z <= 44f; z += 1.5f)
                {
                    float px = mid.x + x, pz = mid.z + z;
                    if (!O.Valley.Ground.Contains(px, pz)) continue;
                    var feet = new Vector3(px, O.Valley.Ground.SurfaceHeight(px, pz), pz);
                    // under or inside a thing: not a place he stands
                    if (Physics.CheckCapsule(feet + Vector3.up * 0.5f, feet + Vector3.up * 1.6f, 0.28f, ~0, QueryTriggerInteraction.Ignore)) continue;
                    for (int a = 0; a < 8; a++)
                    {
                        var into = Quaternion.Euler(0f, a * 45f, 0f) * Vector3.forward;
                        var l = LedgeFind.Find(q, feet, into);
                        if (l.Ok && l.Height > 0.45f)
                        {
                            string on = Physics.Raycast(l.Crest + l.Into * 0.05f + Vector3.up * 0.4f, Vector3.down, out var h, 0.8f, ~0, QueryTriggerInteraction.Ignore) ? h.collider.name : "?";
                            spots.Add(new Spot { Feet = feet, Into = l.Into, Height = l.Height, On = on });
                        }
                        float up = O.Valley.Ground.SurfaceHeight(px + into.x * 2.5f, pz + into.z * 2.5f) - O.Valley.Ground.SurfaceHeight(px + into.x * 1f, pz + into.z * 1f);
                        float deg = Mathf.Atan2(up, 1.5f) * Mathf.Rad2Deg;
                        if (deg > 38f) steep.Add(new Spot { Feet = feet, Into = into, Height = deg, On = "the ground" });
                    }
                }
        }

        static IEnumerator LegTry(string name, Spot s, bool walk)
        {
            var him = O.Valley.Player.transform;
            float yaw = Mathf.Atan2(s.Into.x, s.Into.z) * Mathf.Rad2Deg;
            O.Move.Place(s.Feet, yaw);
            O.Valley.Camera.ResetView(yaw);
            yield return Frames(45);
            Keep();
            var an = Climb.Mix.Anim;
            var hip = an.GetBoneTransform(HumanBodyBones.Hips);
            var bones = new[] { HumanBodyBones.LeftToes, HumanBodyBones.RightToes, HumanBodyBones.LeftLowerLeg, HumanBodyBones.RightLowerLeg }.Select(b => an.GetBoneTransform(b)).ToArray();
            string[] says = { "left toe", "right toe", "left knee", "right knee" };
            var was = new Vector3[4];
            var top = new float[4];
            var topAt = new string[4];
            var fast = new float[4];
            var fastAt = new string[4];
            for (int i = 0; i < 4; i++)
            {
                was[i] = bones[i].position - hip.position;
                top[i] = -9f;
            }
            float y0 = him.position.y;
            var posWas = him.position;
            float said = 0f, real = 0f;
            int wallFrames = 0;
            int starts = Climb.Starts;
            var rows = new List<string>();
            var shots = new List<Texture2D>();
            string clips = "", clipWas = "";
            toeTop = -9f;
            held = false;
            GateInput.Hold(Key.W, true);
            if (!walk) GateInput.Hold(Key.Space, true);
            int busyEnd = -1;
            for (int f = 0; f < (walk ? 360 : 330); f++)
            {
                yield return null;
                Keep();
                if (f == 4) GateInput.Hold(Key.Space, false);
                string clip = Climb.Mix.Climbing || Climb.Mix.ClimbExiting ? (Climb.Mix.ClimbNow != null ? Climb.Mix.ClimbNow.name : "?") + (Climb.Mix.ClimbExiting ? " (out)" : "") : Free && Free.OnWall ? "free " + Free.Now : Climb.HandsW > 0.3f ? "on his hands" : him.GetComponent<GE.Survival.Core.Walker>().Grounded ? "walk" : "air";
                // the speed the walker says, against how far he really moved this frame (level both)
                var step = him.position - posWas;
                step.y = 0f;
                posWas = him.position;
                float realNow = step.magnitude / Mathf.Max(1e-4f, Time.deltaTime);
                if (Free.OnWall)
                {
                    said += O.Valley.Player.Speed;
                    real += realNow;
                    wallFrames++;
                    held = true;
                    toeTop = Mathf.Max(toeTop, Mathf.Max(bones[0].position.y, bones[1].position.y) - hip.position.y);
                }
                HighFoot(name, clip, s, hip, bones);
                if (clip != clipWas) clips += $" | {f / 60f:0.00} s {clip}";
                clipWas = clip;
                for (int i = 0; i < 4; i++)
                {
                    var q = bones[i].position - hip.position;
                    float v = (q - was[i]).magnitude * 100f;
                    if (q.y > top[i])
                    {
                        top[i] = q.y;
                        topAt[i] = $"{f / 60f:0.00} s '{clip}'";
                    }
                    if (v > fast[i])
                    {
                        fast[i] = v;
                        fastAt[i] = $"{f / 60f:0.00} s '{clip}'";
                    }
                    was[i] = q;
                }
                rows.Add($"{f / 60f:0.000},{clip},{him.position.y - y0:0.00},{hip.position.y - y0:0.00},{string.Join(",", was.Select(q => q.y.ToString("0.00")))},{Vector3.Dot(was[0], s.Into):0.00},{Vector3.Dot(was[1], s.Into):0.00},{Free.FaceDeg:0},{O.Valley.Player.Speed:0.00},{realNow:0.00},{Free.Dbg}");
                if (f % 12 == 6 && shots.Count < 16) shots.Add(LegShot(hip.position, s.Into));
                if (!walk && Climb.Starts > starts && !Climb.Mix.Climbing && !Climb.Mix.ClimbExiting && busyEnd < 0) busyEnd = f;
                if (busyEnd >= 0 && f > busyEnd + 20) break;
            }
            GateInput.Hold(Key.W, false);
            GateInput.Hold(Key.Space, false);
            string file = string.Concat(name.Select(c => char.IsLetterOrDigit(c) || c == '.' ? c : '_'));
            File.WriteAllLines(sleeperTo + file + ".csv", new[] { "s,clip,he_up,hips_up,toeL,toeR,kneeL,kneeR,toeL_in,toeR_in,face,speed_said,speed_real,held" }.Concat(rows));
            Strip(shots, sleeperTo + file + ".png");
            Log($"{name}: climbs {Climb.Starts - starts}, he went up {him.position.y - y0:0.00} m; {(walk ? $"at the end {(Free.OnWall ? "held" : "off")}, his note: {Free.Note}" : Climb.WorldNote)}{clips}");
            if (wallFrames > 0) Log($"      on the free climb {wallFrames} frames: the walker says {said / wallFrames:0.00} m/s, he really moves {real / wallFrames:0.00} m/s (level, mean)");
            for (int i = 0; i < 4; i++) Log($"      {says[i]}: highest {top[i]:+0.00;-0.00} m over his hips at {topAt[i]}; fastest {fast[i]:0} cm in a frame at {fastAt[i]}");
            yield return Frames(20);
        }

        static Texture2D LegShot(Vector3 mid, Vector3 into)
        {
            if (!legCam)
            {
                legCam = new GameObject("legs cam").AddComponent<Camera>();
                legCam.enabled = false;
                legCam.fieldOfView = 40f;
                legCam.nearClipPlane = 0.05f;
            }
            var side = Vector3.Cross(Vector3.up, into);
            // the side that is free
            float right = Physics.Raycast(mid + side * 0.6f, side, out var a, 3.4f, ~0, QueryTriggerInteraction.Ignore) ? a.distance : 3.4f;
            float left = Physics.Raycast(mid - side * 0.6f, -side, out var b, 3.4f, ~0, QueryTriggerInteraction.Ignore) ? b.distance : 3.4f;
            var eye = right >= left ? mid + side * (0.5f + right) : mid - side * (0.5f + left);
            legCam.transform.position = eye - into * 0.8f + Vector3.up * 0.3f;
            legCam.transform.LookAt(mid);
            var rt = RenderTexture.GetTemporary(360, 400, 24);
            legCam.targetTexture = rt;
            legCam.Render();
            legCam.targetTexture = null;
            var was = RenderTexture.active;
            RenderTexture.active = rt;
            var t = new Texture2D(360, 400, TextureFormat.RGB24, false);
            t.ReadPixels(new Rect(0, 0, 360, 400), 0, 0);
            t.Apply();
            RenderTexture.active = was;
            RenderTexture.ReleaseTemporary(rt);
            return t;
        }

        static void Strip(List<Texture2D> shots, string to)
        {
            if (shots.Count == 0) return;
            int across = Mathf.Min(8, shots.Count), down = (shots.Count + 7) / 8;
            var all = new Texture2D(across * 360, down * 400, TextureFormat.RGB24, false);
            for (int i = 0; i < shots.Count; i++)
            {
                all.SetPixels(i % 8 * 360, (down - 1 - i / 8) * 400, 360, 400, shots[i].GetPixels());
                Object.Destroy(shots[i]);
            }
            all.Apply();
            File.WriteAllBytes(to, all.EncodeToPNG());
            Object.Destroy(all);
        }
    }
}
