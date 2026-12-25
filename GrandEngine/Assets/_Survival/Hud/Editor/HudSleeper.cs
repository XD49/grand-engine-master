using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.One;
using GE.Survival.Snow;
using GE.Survival.Swarm;
using GE.Survival.Terrain;
using GE.Survival.WatchGaze;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace GE.Survival.Hud.EditorTools
{
    // UI-BUILD-1: the one HUD in the sleeper world as the director starts it (SleeperStart), 1920 x 1080. No value of the HUD is given by hand;
    // what was done to the world to save waiting is written down for each still.
    public static partial class HudGate
    {
        public static void Sleeper()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            // else the game stands still as soon as this window is not the one in front
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            Begin("sleeper.txt", RunSleeper());
        }
        static ColdBody Cold;
        static bool keepWell;
        static string sleeperTo;
        static void Keep()
        {
            if (!keepWell || !Cold) return;
            Cold.Warmth = Mathf.Max(Cold.Warmth, 70f);
            Cold.Health = Mathf.Max(Cold.Health, 85f);
        }
        static IEnumerator Kept(double s)
        {
            double to = UnityEditor.EditorApplication.timeSinceStartup + s;
            while (UnityEditor.EditorApplication.timeSinceStartup < to)
            {
                Keep();
                yield return null;
            }
        }
        static IEnumerator Until(System.Func<bool> ok, double s)
        {
            double to = UnityEditor.EditorApplication.timeSinceStartup + s;
            while (!ok() && UnityEditor.EditorApplication.timeSinceStartup < to)
            {
                Keep();
                yield return null;
            }
        }
        static IEnumerator Still(string name, string done)
        {
            yield return Shot();
            File.WriteAllBytes(sleeperTo + name + ".png", shot.EncodeToPNG());
            Log($"   {name}: {done}");
            Log($"      on the screen: {string.Join(", ", H.OnScreen)}; ring {H.Top.Number}; fire says '{Wood.LastWords}'; felt {O.Snow.ShownFeltC:0.0}, life {Cold.Health:0}, warmth {Cold.Warmth:0}, wanted {GazeRig.I.Wanted:0}, {GazeRig.I.State}; time runs x{Time.timeScale:0.0}");
            Say(H.Canvases(out int n), $"{name}: one canvas ({n})");
            string words = OthersCanvases(true);
            Say(words == "", $"{name}: no text from anyone else {words}");
        }
        static void Look(Vector3 at)
        {
            var eye = Camera.main.transform.position;
            var d = at - eye;
            float yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            O.Valley.Camera.ResetView(yaw);
            O.Valley.Camera.Pitch = -Mathf.Asin(d.normalized.y) * Mathf.Rad2Deg;
        }
        static IEnumerator LookAt(Vector3 at)
        {
            // the camera goes round him: after a turn it stands elsewhere
            for (int i = 0; i < 4; i++)
            {
                Look(at);
                yield return Kept(0.25);
            }
        }
        // every key that some rig uses for tests or help (U is the hand light, a part of the game): in a play none may write on the screen, move him, turn the Watcher or change the pace of time
        static readonly Key[] testKeys =
        {
            Key.H, Key.I, Key.Backquote, Key.Period, Key.Comma, Key.Semicolon, Key.Slash, Key.LeftBracket, Key.RightBracket, Key.Insert, Key.Delete, Key.PageDown, Key.PageUp, Key.Home, Key.End,
            Key.F1, Key.F2, Key.F3, Key.F4, Key.F6, Key.F7, Key.F8, Key.F9, Key.F10, Key.F11, Key.T, Key.M, Key.N, Key.K, Key.L, Key.O, Key.J, Key.Y, Key.V, Key.B
        };
        static IEnumerator OthersText()
        {
            H.enabled = false;
            yield return OverTheWorld();
            H.enabled = true;
        }
        // the cover hides a canvas that a camera draws, so those are asked by name: every other canvas on the screen with something in it
        static string OthersCanvases(bool onlyText = false)
        {
            var names = new List<string>();
            foreach (var g in Object.FindObjectsByType<Graphic>(FindObjectsSortMode.None))
            {
                if (!g.isActiveAndEnabled || !g.canvas || !g.canvas.isActiveAndEnabled || g.GetComponentInParent<GameHud>()) continue;
                if (g.canvas.rootCanvas.renderMode == RenderMode.WorldSpace || g.color.a < 0.02f || g.canvasRenderer.GetInheritedAlpha() < 0.02f) continue;
                if (onlyText && !(g is Text)) continue;
                if (g is Text t && string.IsNullOrWhiteSpace(t.text)) continue;
                names.Add($"{g.canvas.rootCanvas.name}/{g.name}");
            }
            names.Sort();
            return string.Join(", ", names);
        }
        static IEnumerator TestKeys(Transform him)
        {
            yield return OthersText();
            int before = seen.Count;
            string canvases = OthersCanvases();
            Log($"   other canvases with something in them: {(canvases == "" ? "none" : canvases)}");
            Say(before == 0, $"nobody else draws in the sleeper world ({before} points)");
            int bad = 0;
            foreach (var k in testKeys)
            {
                var at = him.position;
                float fog = RenderSettings.fogDensity + RenderSettings.fogEndDistance, pace = Time.timeScale, wind = O.Snow.WindDeg;
                var state = GazeRig.I.State;
                yield return GateInput.Tap(k);
                yield return Wait(0.3);
                yield return OthersText();
                string did = "";
                if (seen.Count > before + 50)
                {
                    did += $" writes on the screen ({seen.Count} points)";
                    File.WriteAllBytes(sleeperTo + $"key_{k}.png", seen.Picture.EncodeToPNG());
                }
                string now = OthersCanvases();
                if (now != canvases) did += $" other canvases now: {now}";
                if (Vector3.Distance(at, him.position) > 3f) did += $" moves him {Vector3.Distance(at, him.position):0} m";
                if (Time.timeScale != pace) did += $" time runs x{Time.timeScale:0.0}";
                if (O.Snow.WindDeg != wind) did += $" turns the wind to {O.Snow.WindDeg:0}";
                if (GazeRig.I.State != state) did += $" the Watcher: {state} to {GazeRig.I.State}";
                if (Mathf.Abs(RenderSettings.fogDensity + RenderSettings.fogEndDistance - fog) > 20f) did += " changes the fog";
                if (did == "") continue;
                bad++;
                Log($"   test key {k}:{did}");
                // most of them turn back by a second press
                yield return GateInput.Tap(k);
                yield return Wait(0.3);
            }
            Say(bad == 0, $"{testKeys.Length} test and help keys pressed in the play, {bad} do something");

            // F12 is the one switch: on, the Watcher's sliders open; off, nothing of it stays
            var sliders = Object.FindAnyObjectByType<CrashWatchPanel>();
            yield return GateInput.Tap(Key.F12);
            yield return GateInput.Tap(Key.Period);
            yield return Wait(0.3);
            yield return OthersText();
            Say(OldHud.ShowTests && sliders.Open && seen.Count > 1000, $"F12: test text comes on and the . key opens the Watcher's sliders ({seen.Count} points, sliders open {sliders.Open})");
            yield return GateInput.Tap(Key.F12);
            yield return Wait(0.3);
            yield return OthersText();
            Say(!OldHud.ShowTests && seen.Count == 0 && OthersCanvases() == canvases, $"F12 again: all of it is gone, the open sliders too ({seen.Count} points)");
            yield return GateInput.Tap(Key.F12);
            yield return GateInput.Tap(Key.Period);
            yield return GateInput.Tap(Key.F12);
            Say(!OldHud.ShowTests && !sliders.Open, "the sliders are closed again and the switch is off");
        }
        static IEnumerator RunSleeper()
        {
            sleeperTo = Out + "sleeper/";
            Directory.CreateDirectory(sleeperTo);
            yield return Play(true);
            yield return Until(() =>
            {
                O = Object.FindAnyObjectByType<OneRig>();
                Wood = Object.FindAnyObjectByType<WoodFireRig>();
                H = Object.FindAnyObjectByType<GameHud>();
                Cold = Object.FindAnyObjectByType<ColdBody>();
                return O && O.Ready && Wood && Wood.Ready && H && H.Top != null && WorldPlayer.I && CrashWatchRig.I && CrashWatchRig.I.CrashLaid && GazeRig.I && GazeRig.I.Ready && CrashWatchSleepers.Made.Count > 0;
            }, 300);
            bool up = O && H && H.Top != null && GazeRig.I && CrashWatchSleepers.Made.Count > 0;
            Say(up, "the sleeper world and its HUD are there");
            if (!up) yield break;
            // as in a play by hand
            TerrainOne.DebugHud = false;
            GateInput.Begin();
            yield return Wait(10);
            yield return GateInput.Click();
            var r = CrashWatchRig.I;
            var g = GazeRig.I;
            var him = O.Valley.Player.transform;
            wakeAt = him.position;
            wakeT = O.Clock.T;
            var clock = O.DaySettings.clock;
            float noon = DayClock.DayS(clock) * 0.5f, night = DayClock.DayS(clock) + DayClock.NightS(clock) * 0.5f;
            yield return Still("0_as_it_starts", "nothing done, 10 s after the start");

            O.Clock.Set(noon);
            yield return Wait(8);
            yield return Still("1_day", "the clock set to noon");

            O.Clock.Set(night);
            yield return Wait(8);
            yield return Still("2_night", "the clock set to the middle of the night");

            yield return TestKeys(him);
            yield return AltKeys(him);

            // away from the fires, to an open place the eye sees
            keepWell = true;
            var start = him.position;
            for (int i = 0; i < 24 && (i == 0 || !g.SightFree(him.position) || O.Snow.ShownFeltC > 0f); i++)
            {
                var p = start + Quaternion.Euler(0f, i * 30f, 0f) * Vector3.forward * (30f + 10f * (i / 12));
                if (!O.Valley.Ground.Contains(p.x, p.z)) continue;
                p.y = O.Valley.Ground.SurfaceHeight(p.x, p.z);
                O.Move.Place(p, 0f);
                yield return Kept(1.5);
            }
            keepWell = false;
            Cold.Warmth = 0f;
            Cold.Health = 48f;
            yield return Wait(4);
            yield return Still("3_cold_hurting", "night, put 30 m or more from the fires; his warmth set to 0 and his life to 48 of 100, 4 s before; the cold and the frost are the game's own");
            keepWell = true;
            Cold.Warmth = 80f;
            Cold.Health = 100f;
            O.Clock.Set(noon);
            yield return Kept(6);
            g.Call(him.position);
            yield return Until(() => g.State == GazeState.Locked, 90);
            Say(g.State == GazeState.Locked, $"the Watcher has locked on ({g.State})");
            yield return LookAt(r.EyeAt);
            yield return Kept(3);
            yield return Still("5_watcher_locked", "noon; put on open ground, the Watcher's gaze called to him by the test; the lock and wanted are its own");
            O.Clock.Set(night);
            yield return Kept(6);
            yield return LookAt(r.EyeAt);
            yield return Still("5b_watcher_locked_night", "the same at night");
            g.LetGo();
            O.Clock.Set(noon);

            // the sleeper: its fire, its raid
            var sl = CrashWatchSleepers.Made[0];
            var stand = sl.transform.position + sl.transform.forward * 9f;
            stand.y = r.GroundY(stand.x, stand.z);
            O.Valley.Player.Teleport(stand + Vector3.up * 0.5f, O.Valley.Player.Yaw);
            yield return Until(() => sl.layFire && sl.LaidPieces > 0, 40);
            yield return Kept(2);
            var fs = sl.FireSpot;
            stand = fs + sl.transform.forward * 2.2f;
            stand.y = r.GroundY(stand.x, stand.z);
            O.Valley.Player.Teleport(stand + Vector3.up * 0.3f, O.Valley.Player.Yaw);
            yield return Kept(2);
            yield return LookAt(fs + Vector3.up * 0.1f);
            yield return Kept(1);
            yield return Still("6_at_the_laid_fire", "noon; put before the sleeper's laid fire, looking at it");
            int lit = 0;
            foreach (var p in Wood.W.Pieces)
                if ((p.Mid - fs).magnitude < 1.4f && p.Kind == "twig")
                {
                    Wood.W.Light(p, p.A, true);
                    lit++;
                }
            yield return Kept(25);
            yield return LookAt(fs + Vector3.up * 0.2f);
            yield return Kept(1);
            yield return Still("7_the_fires_words", $"its {lit} twigs lit by the test 25 s before");
            O.Clock.Set(night);
            yield return Kept(6);
            yield return LookAt(fs + Vector3.up * 0.2f);
            yield return Still("7b_the_fires_words_night", "the same at night");
            O.Clock.Set(noon);

            sl.GateFaceC = 80f;
            sl.GateLit = 1;
            yield return Until(() => RaidClock.I && RaidClock.I.Running, 90);
            Say(RaidClock.I && RaidClock.I.Running, "the raid runs");
            var rig = SwarmRig.I;
            float near = 999f;
            Vector3 at = him.position + him.forward * 20f;
            void Nearest()
            {
                near = 999f;
                for (int k = 0; k < rig.Count; k++)
                {
                    if (!rig.IsAlive(k)) continue;
                    float d = Vector3.Distance(rig.Pos[k], him.position);
                    if (d >= near) continue;
                    near = d;
                    at = rig.Pos[k];
                }
            }
            yield return Until(() =>
            {
                Nearest();
                return near < 22f;
            }, 120);
            Look(at + Vector3.up * 0.5f);
            yield return Kept(0.3);
            Nearest();
            Look(at + Vector3.up * 0.5f);
            GateInput.Mouse(true);
            yield return Kept(1.2);
            GateInput.Mouse(false);
            Nearest();
            Look(at + Vector3.up * 0.5f);
            yield return Kept(0.1);
            yield return Still("4_raid", $"noon; the sleeper's thaw forced warm so the raid comes at once; its machines and the shots are the game's own, {rig.Alive} alive, the nearest {near:0} m off; he is kept alive by the test");

            yield return GateInput.Tap(Key.Tab);
            yield return Kept(0.5);
            yield return Still("8_pack", "the pack opened by its key in the raid");
            // the clicks bring a mouse of their own
            GateInput.End();
            yield return Frames(3);
            yield return WorldClicks("the sleeper world", H);
            yield return AltStays(him);
            yield return Play(false);
            SleeperStart.Set(false);
            Say(errors.Count == 0, $"errors logged: {errors.Count}{(errors.Count > 0 ? " (" + errors[0] + ")" : "")}");
        }
    }
}
