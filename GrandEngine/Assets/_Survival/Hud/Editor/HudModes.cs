using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.CrashWatch;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.GunPlay;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Hud.EditorTools
{
    // MODES-1: the play world, played by keys. He wakes, takes the rifle, X, a shot only after the draw time, X back, X with a burning
    // stick in his hand at night, X while he climbs. The rifle's part needs the crash site's half of MODES-1 (Coder 3).
    // Pictures go to GE_TORCH_OUT, outside git.
    public static partial class HudGate
    {
        public static void Modes()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            GateRun.Begin();
            mostS = 3600;
            Begin("modes.txt", RunModes());
        }

        static LoopGun ModeGun => CrashWatchPatrol.I ? CrashWatchPatrol.I.Gun : null;
        static bool OnHisBack => WorldPlayer.I.Rig.Mix.RifleStowed;
        static bool BarShown => H.Pack.IsVisible;
        static string ModeNow() => $"weapon out {LoopModes.WeaponOut}, changing {LoopModes.Changing}, gun on {ModeGun.enabled}, on his back {OnHisBack}, bar {BarShown}, shots {ModeGun.RifleShots}, place {Object.FindAnyObjectByType<LoopInventory>().Inv.Selected}; nos {LoopModes.Refusals} '{LoopModes.RefusedWhy}'";

        static IEnumerator RunModes()
        {
            Say(!LoopModes.Active, "play.two_modes is off as the game stands");
            yield return Play(true);
            yield return Until(() =>
            {
                O = Object.FindAnyObjectByType<OneRig>();
                Wood = Object.FindAnyObjectByType<WoodFireRig>();
                H = Object.FindAnyObjectByType<GameHud>();
                Cold = Object.FindAnyObjectByType<ColdBody>();
                return O && O.Ready && Wood && Wood.Ready && H && H.Pack && WorldPlayer.I && CrashWatchPatrol.I && ModeGun && CrashWatchRig.I && CrashWatchRig.I.HullNightLaid;
            }, 400);
            while (CrashWatchRestart.BlackUp) yield return null;
            GateInput.Begin();
            yield return Wait(8);
            yield return GateInput.Click();
            keepWell = true;
            foreach (var l in Object.FindObjectsByType<GE.Survival.Swarm.SwarmLife>(FindObjectsSortMode.None)) l.enabled = false;
            foreach (var death in Object.FindObjectsByType<CrashWatchDeath>(FindObjectsSortMode.None)) death.enabled = false;
            Say(!Object.FindAnyObjectByType<ModeKeys>(), "off: nothing of it is in the scene");
            LoopModes.Active = true;
            LoopTorch.On = true;
            yield return Kept(1);
            Say(!LoopModes.WeaponOut && BarShown, "he wakes in work mode, the bar shown");
            yield return GateInput.Tap(LoopModes.SwitchKey);
            Say(!LoopModes.WeaponOut && LoopModes.RefusedWhy == "no weapon", "X without a weapon is a no: " + ModeNow());

            var patrol = CrashWatchPatrol.I;
            O.Move.Place(patrol.RifleAt + Vector3.up * 0.1f, 90f);
            yield return Kept(1);
            yield return GateInput.Tap(Key.F);
            if (!patrol.HasRifle) Log($"F did not take it (in reach {patrol.RifleInReach()}): taken by the call {patrol.TakeRifle()}");
            Say(patrol.HasRifle, "he has the rifle");
            yield return Kept(1.5);
            Say(OnHisBack && !ModeGun.enabled && BarShown, "it is on his back with empty hands: " + ModeNow());

            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * 0.5f);
            O.Move.Place(Ground(O.Valley.Player.transform.position + new Vector3(25f, 0f, -12f)), 90f);
            yield return Kept(3);
            var bag = Object.FindAnyObjectByType<LoopInventory>();
            int place = Enumerable.Range(0, bag.Inv.BarSlots).FirstOrDefault(i => bag.Inv.Slots[i].Empty);
            bag.Inv.Selected = -1;
            yield return TorchStill("work_day", true);

            // the draw: the trigger held from the press on
            int shots = ModeGun.RifleShots;
            double t = NowS;
            GateInput.Hold(LoopModes.SwitchKey, true);
            yield return Until(() => LoopModes.WeaponOut, 1);
            double at = NowS;
            Say(LoopModes.WeaponOut, $"X: the rifle comes round, {at - t:0.00} s after the key");
            GateInput.Hold(LoopModes.SwitchKey, false);
            GateInput.Mouse(true);
            yield return Until(() => !LoopModes.Changing, 3);
            Say(ModeGun.RifleShots == shots, $"no shot in the draw time ({NowS - at:0.00} s, trigger held): " + ModeNow());
            GateInput.Mouse(false);
            yield return Frames(3);
            Say(NowS - at < LoopModes.S.drawS + 0.2, $"the draw takes {LoopModes.S.drawS} s");
            shots = ModeGun.RifleShots;
            yield return GateInput.Click();
            yield return Wait(0.3);
            Say(ModeGun.RifleShots > shots, $"after it he shoots ('{ModeGun.BusyLine}'): " + ModeNow());
            Say(!BarShown && !OnHisBack, "weapon mode: no bar, the rifle in his hands: " + ModeNow());
            yield return TorchStill("weapon_day", true);
            int nos = LoopModes.Refusals;
            yield return GateInput.Tap(LoopModes.FirstWeapon);
            Say(LoopModes.Refusals == nos && bag.Inv.Selected < 0, "1: the rifle stays, the bar does not move");
            yield return GateInput.Tap(LoopModes.SecondWeapon);
            yield return GateInput.Tap(LoopModes.Injector);
            yield return GateInput.Tap(LoopModes.Throwable);
            Say(LoopModes.Refusals == nos + 3 && bag.Inv.Selected < 0, "2, 3 and 4 are a no each: " + ModeNow());

            yield return GateInput.Tap(LoopModes.SwitchKey);
            yield return Wait(1);
            Say(!LoopModes.WeaponOut && BarShown && OnHisBack && !ModeGun.enabled, "X back: the bar, the rifle on his back: " + ModeNow());
            shots = ModeGun.RifleShots;
            yield return GateInput.Click();
            yield return Wait(0.3);
            Say(ModeGun.RifleShots == shots, "in work mode the trigger shoots nothing");
            yield return GateInput.Tap(GateInput.Digit(place));
            yield return Wait(0.5);
            Log($"the number key {place + 1} in work mode (an empty place): " + ModeNow());
            bag.Inv.Selected = -1;

            // at night, with fire.torch and without
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) + 60f);
            yield return Kept(3);
            yield return ModeStick(true);
            LoopTorch.On = false;
            yield return Kept(1);
            yield return ModeStick(false);
            LoopTorch.On = true;

            yield return ModeClimb();
            Say(errors.Count == 0, $"errors logged: {errors.Count} {(errors.Count > 0 ? errors[0] : "")}");
            GateInput.End();
        }

        // a burning stick in his hand, X: it lies at his feet and burns on
        static IEnumerator ModeStick(bool torch)
        {
            string of = torch ? "fire.torch on" : "fire.torch off";
            var p = TorchStick(2.5f, 0.7f);
            yield return IntoHand(p);
            yield return Kept(4);
            if (torch) yield return TorchStill("stick_before");
            Log($"{of}, before X: {Parts(p)}; wind {Wood.WindMs:0.0} m/s");
            yield return GateInput.Tap(LoopModes.SwitchKey);
            Say(LoopModes.WeaponOut && Wood.Live != p, $"{of}: X lays it down and draws: " + ModeNow());
            foreach (int s in new[] { 1, 5, 20, 60 })
            {
                yield return Kept(s == 1 ? 1 : s == 5 ? 4 : s == 20 ? 15 : 40);
                bool lit = p.S.Any(q => q.S == SegState.Burning);
                float m = Vector3.Distance(p.Mid, O.Valley.Player.transform.position);
                string words = $"{of}: {s} s after X it {(lit ? "burns" : "is OUT")}, {m:0.0} m from him; {Parts(p)}; cover {p.S.Max(q => q.Cover):0.00}, buried {p.S.Any(q => q.Buried)}; wind {Wood.WindMs:0.0} m/s";
                // without the torch rules it is today's loose stick, and the wind may have it: said, not judged
                if (torch) Say(lit, words);
                else Log(words);
                if (torch && s == 5) yield return TorchStill("stick_after");
            }
            Say(!OnHisBack && LoopModes.WeaponOut, "the rifle is still in his hands");
            bool took = Wood.TakeIntoHand(p);
            yield return Kept(1.5);
            Say(took && !LoopModes.WeaponOut && OnHisBack, $"{of}: the stick back in his hand puts him in work mode: " + ModeNow());
            Wood.DropAll();
            yield return Kept(1);
            Wood.W.Pieces.Remove(p);
        }

        static IEnumerator ModeClimb()
        {
            O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * 0.5f);
            Climb = WorldPlayer.I.Rig.Climber;
            Free = WorldPlayer.I.Rig.Free;
            var me = O.Valley.Player.transform;
            var ledges = new List<Spot>();
            var steep = new List<Spot>();
            Scan(me.position, ledges, steep);
            bool tried = false;
            foreach (var s in ledges.Where(q => q.Height > 1.3f && q.Height < 2.4f).OrderBy(q => (q.Feet - me.position).sqrMagnitude).Take(10))
            {
                float yaw = Mathf.Atan2(s.Into.x, s.Into.z) * Mathf.Rad2Deg;
                O.Move.Place(s.Feet, yaw);
                O.Valley.Camera.ResetView(yaw);
                yield return Kept(1);
                GateInput.Hold(Key.W, true);
                GateInput.Hold(Key.Space, true);
                yield return Until(() => Climb.Mix.Climbing || Free && Free.OnWall, 2);
                GateInput.Hold(Key.Space, false);
                bool on = Climb.Mix.Climbing || Free && Free.OnWall;
                if (on)
                {
                    tried = true;
                    int nos = LoopModes.Refusals;
                    yield return GateInput.Tap(LoopModes.SwitchKey);
                    Say(!LoopModes.WeaponOut && LoopModes.Refusals == nos + 1, $"X while he climbs ({s.On}, {s.Height:0.0} m) is a no: " + ModeNow());
                }
                GateInput.Hold(Key.W, false);
                yield return Kept(3);
                if (!on) continue;
                yield return GateInput.Tap(LoopModes.SwitchKey);
                yield return Wait(1);
                Say(LoopModes.WeaponOut && !OnHisBack, "after the climb X works again: " + ModeNow());
                break;
            }
            Say(tried, $"a climb was found to press X in ({ledges.Count} ledges)");
        }
    }
}
