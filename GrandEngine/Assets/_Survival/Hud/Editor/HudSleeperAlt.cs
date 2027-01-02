using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.FireScene;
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
        static IEnumerator AltKeys(Transform him)
        {
            int bad = 0;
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
            string real = OneSave.Path; bool had = File.Exists(real); var realAt = had ? File.GetLastWriteTimeUtc(real) : System.DateTime.MinValue; // SAVE-SAFE-2: his save is only looked at
            System.Environment.SetEnvironmentVariable("GE_DEBUG_SAVE", System.IO.Path.Combine(Application.temporaryCachePath, "sleeper_alt_check.sav"));
            string path = OneSave.Path; File.Delete(path); File.Delete(path + ".bak");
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
            File.Delete(path); File.Delete(path + ".bak"); System.Environment.SetEnvironmentVariable("GE_DEBUG_SAVE", null);
            Say(path != real && File.Exists(real) == had && (!had || File.GetLastWriteTimeUtc(real) == realAt), $"the save of a play by hand is untouched, the check used its own ({(had ? "his save not written" : "there was none")})");
            // today the key only sets the clock back in this world; the real new start is Coder 3's to build
            bool heard = RifleOut();
            var gun = Object.FindAnyObjectByType<LoopGun>();
            bool rush = gun && gun.rushOn;
            float startT = DayClock.StartT(O.DaySettings.clock);
            O.Clock.Set(startT + 200f);
            yield return Wait(0.5);
            float late = O.Clock.T - startT;
            yield return WithAlt(Key.R);
            yield return Wait(0.5);
            float now = O.Clock.T - startT;
            Say(late > 190f && Mathf.Abs(now) < 60f, $"Alt+R is heard, the switch off: the clock goes from {late:0} s after the start to {now:0} s");
            Say(heard && gun && gun.rushOn == rush, $"Alt+R leaves the rush alone (the rifle out {heard})");
            yield return Wait(15);
            yield return OthersText();
            string words = OthersCanvases(true);
            Say(seen.Count < 50 && words == "", $"15 s after Alt+R nobody else writes on the screen ({seen.Count} points) {words}");
            yield return GateInput.Tap(Key.F12);
            RifleOut();
            yield return WithAlt(Key.R);
            Say(gun && gun.rushOn != rush, "with F12 on Alt+R turns the rush too");
            yield return GateInput.Tap(Key.F12);
            yield return Wait(15);
            yield return OthersText();
            words = OthersCanvases(true);
            Say(seen.Count < 50 && words == "", $"the same with F12 on, then off again: nobody else writes on the screen ({seen.Count} points) {words}");
            GateInput.End();
        }
    }
}
