using System.Collections;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.FireScene;
using GE.Survival.Inventory;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.Grid;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Hud.EditorTools
{
    // WHEEL-BAR-1 (the director 1 Jan): real wheel events through the gate's mouse (notch 120, and once 1), each state once each way:
    // empty hands, wood in the arms (it stays, it does not turn), a window open, fight mode (the four weapons), the hammer and the shovel
    // (they keep the wheel), the hammer with wood in the arms (the bar has it). Run with his play set and play.wheel_bar,1.
    public static partial class HudGate
    {
        public static void WheelBar()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            GateRun.Begin();
            mostS = 900;
            Begin("wheel_bar.txt", RunWheelBar());
        }
        static IEnumerator Notch(float v) { yield return GateInput.Wheel(v); yield return Kept(0.4); }
        static string BarIs(GE.Survival.Inventory.Inventory v) => v.Selected < 0 ? "empty hands" : $"place {v.Selected + 1} ({(v.Slots[v.Selected].Empty ? "empty" : v.Slots[v.Selected].Id)})";
        static IEnumerator RunWheelBar()
        {
            yield return Play(true);
            if (errors.Count > 0) { Log($"   --   {errors.Count} error(s) logged by the editor before the play began, not counted: {errors[0]}"); errors.Clear(); }
            yield return Until(() =>
            {
                O = Object.FindAnyObjectByType<OneRig>(); Wood = Object.FindAnyObjectByType<WoodFireRig>(); H = Object.FindAnyObjectByType<GameHud>(); Cold = Object.FindAnyObjectByType<ColdBody>();
                return O && O.Ready && Wood && Wood.Ready && H && H.Pack && WorldPlayer.I && CrashWatchPatrol.I && CrashWatchRig.I && CrashWatchRig.I.HullNightLaid;
            }, 400);
            while (CrashWatchRestart.BlackUp) yield return null;
            GateInput.Begin(); CursorGate.Driven = Application.isBatchMode;
            yield return Wait(8);
            yield return GateInput.Click();
            keepWell = true;
            foreach (var l in Object.FindObjectsByType<GE.Survival.Swarm.SwarmLife>(FindObjectsSortMode.None)) l.enabled = false;
            foreach (var death in Object.FindObjectsByType<CrashWatchDeath>(FindObjectsSortMode.None)) death.enabled = false;
            var bag = Object.FindAnyObjectByType<LoopInventory>(); var v = bag.Inv; var grid = Object.FindAnyObjectByType<GridBuild>(); var hold = Object.FindAnyObjectByType<GE.Survival.Hold.HoldRig>();
            int B = Mathf.Min(10, v.BarSlots);
            Say(WheelGate.BarOnly, $"play.wheel_bar is on (his rows: play.two_modes {LoopModes.Active}, grid.frame {GridBuild.FrameOn}); the bar has {B} places");
            string bar = ""; for (int i = 0; i < B; i++) bar += $" {i + 1}:{(v.Slots[i].Empty ? "-" : v.Slots[i].Id)}"; Log($"   --   the bar:{bar}");
            if (v.Selected >= 0) bag.Select(v.Selected); yield return Kept(0.5);

            // 1. empty hands: down = next, up = the one before, round at both ends; a notch of 1 counts as one too
            Say(v.Selected < 0, "1. hands empty before the wheel: " + BarIs(v));
            yield return Notch(-120f); Say(v.Selected == 0 && LoopWheel.LastOwner == LoopWheel.Who.Bar, $"1. one notch down (120) with empty hands: {BarIs(v)} (the wheel's reader: {LoopWheel.LastOwner})");
            yield return Notch(120f); Say(v.Selected == B - 1, $"1. one notch up from place 1 goes round to the last place: {BarIs(v)}");
            yield return Notch(-120f); Say(v.Selected == 0, $"1. one notch down from the last place goes round to place 1: {BarIs(v)}");
            yield return Notch(-1f); Say(v.Selected == 1, $"1. a notch of 1 (the other set-up) steps one place too: {BarIs(v)}");
            yield return Notch(1f); Say(v.Selected == 0, $"1. and one of 1 back: {BarIs(v)}");
            if (v.Selected >= 0) bag.Select(v.Selected); yield return Kept(0.5);

            // 2. wood in the arms: the bar steps, the wood stays in the arms, and the set-down does not turn
            var me = O.Valley.Player.transform; var fwd = me.forward; fwd.y = 0f; fwd.Normalize(); var at0 = me.position + fwd * 1.0f + Vector3.up * 0.05f;
            var st = Wood.W.MakeOf("stick", 2f, 0.7f, 0f, at0 - me.right * 0.35f, at0 + me.right * 0.35f); if (!Wood.W.Pieces.Contains(st)) Wood.W.Pieces.Add(st); Wood.PlaceAt(st, at0, me.right); yield return Kept(1);
            bool took = Wood.TakeIntoHand(st); yield return Kept(1.5);
            Say(took && Wood.Hands.Count > 0, $"2. a stick in his arms ({Wood.Hands.Count} in the arms), {BarIs(v)}");
            float yaw0 = hold ? hold.SetDownYawDeg : 0f;
            yield return Notch(-120f); Say(v.Selected == 0 && Wood.Hands.Count > 0 && LoopWheel.LastOwner == LoopWheel.Who.Bar, $"2. one notch down with wood in the arms: {BarIs(v)}, still {Wood.Hands.Count} in the arms");
            yield return Notch(120f); Say(v.Selected == B - 1 && Wood.Hands.Count > 0, $"2. one notch up: {BarIs(v)}, still {Wood.Hands.Count} in the arms");
            Say(hold && hold.SetDownYawDeg == yaw0, $"2. the carried wood did not turn: set-down turn {(hold ? hold.SetDownYawDeg : -1f):0.0} deg (it was {yaw0:0.0})");

            Wood.DropAll(); yield return Kept(1.5);

            // 3. every thing he can hold: the hammer, the shovel and the axe go onto the bar too; for each bar place one notch down moves the bar
            // by one and changes nothing else (the hammer's piece, the shovel's tool, the arms, the set-down turn), and one notch up comes back
            foreach (var id in new[] { GridBuild.HammerId, "shovel", "axe" })
            {
                if (v.CountOf(id) > 0) continue; int free = -1; for (int i = 0; i < B; i++) if (v.Slots[i].Empty) { free = i; break; }
                int at = v.Add(id, new Worn(id, 999)); if (at >= 0 && free >= 0 && at != free) v.Swap(at, free); Log($"   --   FORCED: a {id} onto the bar ({(free >= 0 ? "place " + (free + 1) : "no free place: " + at)})");
            }
            yield return Kept(0.5);
            bar = ""; for (int i = 0; i < B; i++) bar += $" {i + 1}:{(v.Slots[i].Empty ? "-" : v.Slots[i].Id)}"; Log($"   --   the bar now:{bar}");
            string Else() => $"hammer piece {(grid ? grid.Holding : GridBuild.Piece.None)}, {Wood.Hands.Count} in the arms, set-down turn {(hold ? hold.SetDownYawDeg : 0f):0}";
            for (int i = 0; i < B; i++)
            {
                if (v.Selected != i) bag.Select(i); yield return Kept(1.2);
                string thing = v.Slots[i].Empty ? "nothing" : v.Slots[i].Id, e0 = Else();
                yield return Notch(-120f); string e1 = Else(); int to = v.Selected;
                yield return Kept(0.8); if (v.Selected != i) bag.Select(i); yield return Kept(1.2); string e2 = Else();
                yield return Notch(120f); int back = v.Selected;
                Say(to == LoopWheel.Next(i, B, 1) && back == LoopWheel.Next(i, B, -1) && e1 == e0 && e2 == e0,
                    $"3. {thing} in the hand (place {i + 1}): a notch down goes to place {to + 1}, a notch up to place {back + 1}; nothing else moved: {e0} / after the notches: {e1} / {e2}");
                Say(grid == null || e1.Split(',')[0] == e0.Split(',')[0], $"3. {thing}: the hammer's piece did not change on the wheel ({e0.Split(',')[0]} -> {e1.Split(',')[0]})");
            }
            if (v.Selected >= 0) bag.Select(v.Selected); yield return Kept(0.5);

            // 6. a window open: nothing moves
            yield return GateInput.Tap(LoopModes.PackKey); yield return Kept(0.5);
            int sel6 = v.Selected;
            yield return Notch(-120f); Say(bag.PackShown && v.Selected == sel6 && LoopWheel.LastOwner == LoopWheel.Who.Nobody, $"6. the pack window open: a notch down moves nothing ({BarIs(v)}, reader {LoopWheel.LastOwner})");
            yield return Notch(120f); Say(v.Selected == sel6, $"6. a notch up moves nothing either ({BarIs(v)})");
            yield return GateInput.Tap(LoopModes.PackKey); yield return Kept(0.5);
            Say(!bag.PackShown, "6. the window closed again");

            // 7. fight mode: the four weapons, round at the ends; the bar stays
            if (LoopModes.Active)
            {
                var patrol = CrashWatchPatrol.I; if (!patrol.HasRifle) Log($"   --   FORCED: the rifle taken by the call ({patrol.TakeRifle()})");
                if (v.Selected >= 0) bag.Select(v.Selected); yield return Kept(0.5);
                yield return GateInput.Tap(LoopModes.SwitchKey); for (double t = NowS; NowS - t < 6 && (!LoopModes.WeaponOut || LoopModes.Changing);) yield return Kept(0.1);
                var mk = ModeKeys.I; int r0 = LoopModes.Refusals;
                Say(LoopModes.WeaponOut && mk, $"7. fight mode ({ModeNow()})");
                if (mk)
                {
                    int w0 = mk.WeaponAt;
                    yield return Notch(-120f); Say(mk.WeaponAt == (w0 + 1) % 4 && v.Selected < 0 && LoopWheel.LastOwner == LoopWheel.Who.Weapons, $"7. a notch down: weapon {w0 + 1} -> {mk.WeaponAt + 1} (\"{LoopModes.RefusedWhy}\"), the bar {BarIs(v)}");
                    yield return Notch(120f); Say(mk.WeaponAt == w0, $"7. a notch up: weapon {mk.WeaponAt + 1}");
                    yield return Notch(120f); Say(mk.WeaponAt == (w0 + 3) % 4, $"7. a notch up from weapon 1 goes round to weapon 4: weapon {mk.WeaponAt + 1}");
                    yield return Notch(-120f); Say(mk.WeaponAt == w0 && LoopModes.Refusals > r0, $"7. and down again round to weapon 1: weapon {mk.WeaponAt + 1} ({LoopModes.Refusals - r0} refused, no weapon there)");
                }
                yield return GateInput.Tap(LoopModes.SwitchKey); yield return Kept(2);
            }
            else Log("   --   7. play.two_modes is off: no fight mode to try");
            Log($"   --   the wheel stepped the bar {LoopWheel.Steps} times and the weapons {LoopWheel.WeaponSteps} times");
            GateInput.End(); yield return Kept(0.5);
        }
    }
}
