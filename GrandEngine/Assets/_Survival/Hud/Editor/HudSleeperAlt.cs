using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.GunPlay;
using GE.Survival.One;
using GE.Survival.Snow;
using GE.Survival.Swarm;
using GE.Survival.Terrain;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Hud.EditorTools
{
    // The keys held with Alt, in the sleeper world: test tools need F12 first; start over, save and load work on Alt alone
    public static partial class HudGate
    {
        static readonly Key[] altKeys =
        {
            Key.Digit0, Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5, Key.Digit6, Key.Digit7, Key.Digit8, Key.LeftBracket, Key.RightBracket, Key.Y, Key.N, Key.O, Key.M, Key.T, Key.J, Key.V, Key.K, Key.L,
            Key.F1, Key.F2, Key.F3, Key.F6, Key.F7, Key.F8, Key.F10, Key.End, Key.Home
        };
        // what the test keys change; the clock's own walk is taken out by its pace
        static List<string> World()
        {
            var land = Object.FindAnyObjectByType<TerrainOne>();
            var gun = Object.FindAnyObjectByType<LoopGun>();
            var swarm = Object.FindAnyObjectByType<SwarmPlay>();
            int alive = 0;
            // the crash world's patrol walks in by itself (75 s after waking): its machines are not made by a key
            var patrol = Object.FindAnyObjectByType<CrashWatchPatrol>();
            foreach (var s in Object.FindObjectsByType<SwarmRig>(FindObjectsSortMode.None))
                if (!patrol || s != patrol.Swarm) alive += s.Alive;
            var l = new List<string>
            {
                $"weather {O.Snow.Weather.Kind}",
                $"wind {O.Snow.WindDeg:0}",
                $"snow time x{O.Snow.TimeScale:0}",
                $"clock stopped {O.Clock.Paused}",
                $"frost softness {Cold.overlaySoft:0.00}",
                $"game pace {Time.timeScale:0.0}",
                $"machines {alive}"
            };
            if (land) l.AddRange(new[] { $"seed {land.Seed}", $"fog {land.FogMode}/{land.FogStepNow}", $"flakes {ViewOptions.FlakeMul:0.0}", $"high view {land.HighView}", $"map {land.MapShown}", $"fast {land.Fast}" });
            if (gun) l.AddRange(new[] { $"ammo from the pile {gun.ammoOn}", $"rush {gun.rushOn}" });
            var look = LookTest.I;
            if (look) l.AddRange(new[] { $"night look {look.On}", $"look follows the clock {look.AutoNight}", $"flashlight {look.Flashlight}", $"bounce light {look.BounceOn}" });
            if (swarm) l.Add($"siege sliders {swarm.Tune}");
            return l;
        }
        static string Changed(List<string> a, List<string> b)
        {
            var l = new List<string>();
            for (int i = 0; i < Mathf.Min(a.Count, b.Count); i++)
                if (a[i] != b[i]) l.Add($"{a[i]} to {b[i]}");
            return string.Join(", ", l);
        }
        // the gun hears its keys only while it is out
        static bool RifleOut()
        {
            var patrol = Object.FindAnyObjectByType<CrashWatchPatrol>();
            if (!patrol) return false;
            patrol.ProbeHands(true);
            return patrol.RifleOut;
        }
        static IEnumerator WithAlt(Key k, float s = 0f)
        {
            GateInput.Hold(Key.LeftAlt, true);
            yield return Frames(3);
            if (s > 0f) yield return GateInput.HoldFor(k, s);
            else yield return GateInput.Tap(k);
            GateInput.Hold(Key.LeftAlt, false);
            yield return Frames(3);
        }
        // where and when he woke in this Play: a new start must give the same
        static Vector3 wakeAt;
        static float wakeT;
        // what is drawn: the HUD's state is empty again by the time a test reads it
        static bool Drawn(string words)
        {
            foreach (var t in H.GetComponentsInChildren<UnityEngine.UI.Text>())
                if (t.isActiveAndEnabled && t.text == words) return true;
            return false;
        }
        // his hands are empty at the start: the rifle is taken where it lies, the game's own way
        static IEnumerator TakeRifle(Transform him)
        {
            var patrol = Object.FindAnyObjectByType<CrashWatchPatrol>();
            if (!patrol || patrol.HasRifle) yield break;
            var stood = him.position;
            const string putAway = "the same number key again: hands empty, the rifle out";
            // the HUD sets OldHud.Help anew each frame from these two: set by hand it was off again before anything was drawn
            var fire = Object.FindAnyObjectByType<GE.Survival.FireScene.WoodFireRig>();
            bool full = fire.FullHelp;
            bool tests = OldHud.ShowTests;
            OldHud.ShowTests = true;
            fire.FullHelp = true;
            // the help says nothing of a rifle he has not got
            float t = 0f;
            bool early = false;
            while (t < 1f)
            {
                yield return null;
                t += Time.deltaTime;
                early |= Drawn(putAway);
            }
            Say(OldHud.Help && !early, "with the help on (H) and no rifle yet, no line tells him to put it away");
            fire.FullHelp = full;
            OldHud.ShowTests = tests;
            // in reach of it, looking at it
            Say(!Drawn("take the rifle"), "far from the rifle the HUD does not offer it");
            var side = him.position - patrol.RifleAt;
            side.y = 0f;
            var by = patrol.RifleAt + side.normalized * 0.9f;
            float yaw = Quaternion.LookRotation(-side).eulerAngles.y;
            O.Move.Place(by, yaw);
            O.Valley.Camera.ResetView(yaw);
            yield return Wait(1);
            Say(patrol.RifleInReach() && Drawn("F") && Drawn("take the rifle"), "in reach of the rifle the HUD says: F take the rifle");
            yield return Still("1b_the_rifle", "put beside the rifle in the hull by the test");
            // the key itself, not the call
            yield return GateInput.Tap(Key.F);
            yield return Wait(0.5);
            bool took = patrol.HasRifle;
            Say(!Drawn("take the rifle"), "once taken the HUD offers it no more");
            // the check can see: the help line does come once he has it and puts it away
            OldHud.ShowTests = true;
            fire.FullHelp = true;
            // the item in the first slot in his hands puts the rifle away
            yield return GateInput.Tap(Key.Digit1);
            // what he just took in his hand is said first, a few seconds; the help stands after it
            for (float w = 0f; w < 8f && !Drawn(putAway); w += Time.deltaTime) yield return null;
            Log($"      the rifle out {patrol.RifleOut}; on the screen: {string.Join(" | ", System.Linq.Enumerable.Select(System.Linq.Enumerable.Where(H.GetComponentsInChildren<UnityEngine.UI.Text>(), x => x.isActiveAndEnabled && x.text != ""), x => x.text))}; help {OldHud.Help}, has it {patrol.HasRifle}, the gun {(patrol.Gun ? patrol.Gun.enabled.ToString() : "none")}");
            Say(Drawn(putAway), "with the rifle put away the help says how it comes out");
            fire.FullHelp = full;
            OldHud.ShowTests = tests;
            patrol.ProbeHands(true);
            O.Move.Place(stood, 0f);
            yield return Wait(1);
            Say(took && patrol.HasRifle, "F takes the rifle from the hull (put there and back by the test)");
        }
        static IEnumerator AltKeys(Transform him)
        {
            int bad = 0;
            yield return TakeRifle(him);
            var look = LookTest.I;
            // J and K of the look are heard only while it is on, so this part stands in the night
            Say(look && look.On && look.AutoNight, "it is night and the night look is on, so all of its keys are heard");
            Say(RifleOut(), "the rifle is out, so the gun hears its keys");
            foreach (var k in altKeys)
            {
                RifleOut();
                var was = World();
                var at = him.position;
                float hour = O.Clock.HourNow;
                yield return WithAlt(k, k == Key.End || k == Key.Home || k == Key.F6 ? 1.6f : 0f);
                yield return Wait(0.3);
                yield return OthersText();
                string did = Changed(was, World());
                if (Mathf.Abs(Mathf.DeltaAngle(hour * 15f, O.Clock.HourNow * 15f)) > 3f) did += $" the clock {hour:0.0} to {O.Clock.HourNow:0.0}";
                if (Vector3.Distance(at, him.position) > 3f) did += $" moves him {Vector3.Distance(at, him.position):0} m";
                if (seen.Count > 50) did += $" writes on the screen ({seen.Count} points)";
                if (did == "") continue;
                bad++;
                Log($"   Alt+{k}: {did}");
            }
            // P is the game's own pause, with Alt or without; Alt+P also stopped the day's clock for good
            yield return WithAlt(Key.P);
            bool paused = Time.timeScale == 0f, stopped = O.Clock.Paused;
            yield return GateInput.Tap(Key.P);
            Say(paused && Time.timeScale > 0f && !stopped && !O.Clock.Paused, "Alt+P is the game's pause and no more: the day's clock is not stopped by it, P again goes on");
            Say(bad == 0, $"{altKeys.Length} keys pressed with Alt in the play, the switch off: {bad} do something");

            // the check can see: with the switch on the same keys work
            var kind = O.Snow.Weather.Kind;
            RifleOut();
            var before = World();
            var land = Object.FindAnyObjectByType<TerrainOne>();
            int fog = land.FogStepNow;
            yield return GateInput.Tap(Key.F12);
            // the night scene turns snowfall, clear and blizzard back by itself; calm stays
            // (M first: a number key puts the rifle away)
            yield return WithAlt(Key.M);
            yield return WithAlt(Key.Digit5);
            yield return WithAlt(Key.F8);
            yield return WithAlt(Key.O);
            yield return WithAlt(Key.J);
            yield return WithAlt(Key.K);
            yield return WithAlt(Key.L);
            string on = Changed(before, World());
            Say(on.Contains("weather") && on.Contains("ammo") && on.Contains("fog") && on.Contains("frost") && on.Contains("night look") && on.Contains("follows") && on.Contains("flashlight") && on.Contains("bounce"), $"with F12 on the Alt test keys work: {on}");
            O.Snow.SetWeatherNow(kind);
            RifleOut();
            yield return WithAlt(Key.M);
            for (int i = 1; i < TerrainOne.FogSteps.Length && land.FogStepNow != fog; i++) yield return WithAlt(Key.F8);
            for (int i = 1; i < 5; i++) yield return WithAlt(Key.O);
            yield return WithAlt(Key.L);
            yield return WithAlt(Key.J);
            yield return WithAlt(Key.K);
            // no key gives the look back to the clock
            look.AutoNight = true;
            yield return GateInput.Tap(Key.F12);
            string left = Changed(before, World());
            Say(left == "" && !OldHud.ShowTests, $"all put back, the switch is off {left}");

            // by day the look is off: L must not turn it on
            float hourT = O.Clock.T;
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * 0.5f);
            yield return Wait(2);
            bool off = !look.On;
            before = World();
            yield return WithAlt(Key.L);
            yield return WithAlt(Key.J);
            yield return WithAlt(Key.K);
            yield return Wait(0.3);
            string day = Changed(before, World());
            Say(off && day == "", $"at noon, the switch off: Alt+L, J and K do nothing {day}");
            O.Clock.Set(hourT);
            yield return Wait(2);
        }
        // last, for it starts the world again. The save file is the one a play by hand uses: it is kept aside and put back
        static IEnumerator AltStays(Transform him)
        {
            GateInput.Begin();
            yield return Frames(3);
            string path = OneSave.Path, aside = path + ".gate_kept";
            bool had = File.Exists(path);
            if (had) File.Copy(path, aside, true);
            var was = World();
            var saved = him.position;
            yield return WithAlt(Key.F5);
            yield return Wait(1);
            Say(File.Exists(path) && O.LastSay.StartsWith("saved"), $"Alt+F5 saves, the switch off ({O.LastSay})");
            var away = saved + Vector3.forward * 25f;
            away.y = O.Valley.Ground.SurfaceHeight(away.x, away.z);
            O.Move.Place(away, 0f);
            yield return Wait(1);
            float gone = Vector3.Distance(saved, him.position);
            yield return WithAlt(Key.F9);
            yield return Wait(1);
            float back = Vector3.Distance(saved, him.position);
            string flakes = Changed(was.FindAll(s => s.StartsWith("flakes")), World().FindAll(s => s.StartsWith("flakes")));
            Say(gone > 15f && back < 4f && O.LastSay.StartsWith("loaded"), $"Alt+F9 loads, the switch off ({O.LastSay}): he was {gone:0} m away, now {back:0.0} m from where he saved");
            Say(flakes == "", $"Alt+F9 leaves the falling snow alone {flakes}");
            if (had)
            {
                File.Copy(aside, path, true);
                File.Delete(aside);
            }
            else File.Delete(path);
            Say(File.Exists(path) == had, $"the save of a play by hand is as before ({(had ? "put back" : "there was none")})");
            // Alt+R loads the scene again, the same world (Coder 3, ONE-WORLD-1): every rig from before is gone after it
            var land = Object.FindAnyObjectByType<TerrainOne>();
            int seed = land.Seed;
            int count = CrashWatchRestart.Count;
            var oldRig = O;
            // so that a clock that merely went on can not pass
            O.Clock.Set(wakeT + 900f);
            var far = saved + Vector3.forward * 25f;
            far.y = O.Valley.Ground.SurfaceHeight(far.x, far.z);
            O.Move.Place(far, 0f);
            yield return Wait(0.5);
            keepWell = false;
            yield return WithAlt(Key.R);
            yield return Until(() => CrashWatchRestart.Count > count && !CrashWatchRestart.Busy, 120);
            Say(CrashWatchRestart.Count == count + 1 && !oldRig, $"Alt+R loads the scene again, the switch off: {CrashWatchRestart.Count - count} time, {CrashWatchRestart.LastTookS:0.0} s; the old rig is gone {!oldRig}");
            yield return Until(() =>
            {
                O = Object.FindAnyObjectByType<OneRig>();
                Wood = Object.FindAnyObjectByType<WoodFireRig>();
                H = Object.FindAnyObjectByType<GameHud>();
                Cold = Object.FindAnyObjectByType<ColdBody>();
                return O && O.Ready && Wood && Wood.Ready && H && H.Top != null && WorldPlayer.I && CrashWatchRig.I && CrashWatchRig.I.CrashLaid;
            }, 300);
            Say(O && O.Ready && H && H.Top != null, "the world and the one HUD are up again");
            yield return Wait(3);
            land = Object.FindAnyObjectByType<TerrainOne>();
            float now = O.Clock.T - wakeT;
            float off = Vector3.Distance(O.Valley.Player.transform.position, wakeAt);
            var hands = Object.FindAnyObjectByType<CrashWatchPatrol>();
            Say(hands && !hands.HasRifle, "his hands are empty again after it, as at every start");
            Say(land && land.Seed == seed && Mathf.Abs(now) < 60f && off < 10f, $"it is the same world from its start: seed {(land ? land.Seed : -1)} (was {seed}), the clock {now:0} s from the hour of the first start, he is {off:0.0} m from where he woke the first time");
            Say(Object.FindObjectsByType<GameHud>(FindObjectsSortMode.None).Length == 1, "one HUD, not two");
            yield return Wait(15);
            yield return OthersText();
            string words = OthersCanvases(true);
            Say(seen.Count < 50 && words == "", $"15 s after it nobody else writes on the screen ({seen.Count} points) {words}");
            GateInput.End();
        }
    }
}
