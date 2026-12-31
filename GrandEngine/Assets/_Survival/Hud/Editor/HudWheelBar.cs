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
            Say(GE.Survival.Hold.HoldRig.WheelBar, $"play.wheel_bar is on (his rows: play.two_modes {LoopModes.Active}, grid.frame {GridBuild.FrameOn}); the bar has {B} places");
            string bar = ""; for (int i = 0; i < B; i++) bar += $" {i + 1}:{(v.Slots[i].Empty ? "-" : v.Slots[i].Id)}"; Log($"   --   the bar:{bar}");
            // keep the hammer and the shovel off the places the bar walks over in the first parts (they have their own part below)
            int Place(string id) { for (int i = 0; i < B; i++) if (v.Slots[i].Id == id) return i; return -1; }
            int FreeAt(int from) { for (int i = from; i < B; i++) if (v.Slots[i].Empty) return i; return -1; }
            foreach (var id in new[] { GridBuild.HammerId, "shovel", "pick" }) { int at = Place(id); if (at < 0) continue; for (int j = B; j < v.Size; j++) if (v.Slots[j].Empty) { v.Swap(at, j); Log($"   --   FORCED: the {id} moved from bar place {at + 1} into the pack for the first parts"); break; } }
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

            // 3. the hammer with wood in the arms: the bar has the wheel, not the hammer
            int hp = FreeAt(1); if (hp < 0) hp = 1; int hi = v.Add(GridBuild.HammerId, new Worn(GridBuild.HammerId, 999)); if (hi >= 0 && hi != hp) v.Swap(hi, hp); yield return Kept(0.3);
            if (v.Selected != hp) bag.Select(hp); yield return Kept(1);
            var piece0 = grid ? grid.Holding : GridBuild.Piece.None;
            yield return Notch(-120f); Say(v.Selected == LoopWheel.Next(hp, B, 1) && Wood.Hands.Count > 0 && (!grid || grid.Holding == piece0), $"3. the hammer in the bar's hand AND wood in the arms: the bar steps ({BarIs(v)}), the hammer's piece stays {piece0}; reader {LoopWheel.LastOwner}");
            Wood.DropAll(); yield return Kept(1.5);

            // 4. the hammer with free hands keeps the wheel (its next piece), the bar stays
            if (v.Selected != hp) bag.Select(hp); yield return Kept(1.5);
            piece0 = grid ? grid.Holding : GridBuild.Piece.None;
            yield return Notch(-120f); var piece1 = grid ? grid.Holding : GridBuild.Piece.None;
            Say(v.Selected == hp && LoopWheel.LastOwner == LoopWheel.Who.Hammer && piece1 != piece0, $"4. the hammer with free hands keeps the wheel: {BarIs(v)}, its piece {piece0} -> {piece1}");
            yield return Notch(120f); Say(v.Selected == hp && (grid ? grid.Holding : GridBuild.Piece.None) == piece0, $"4. and back the other way: {BarIs(v)}, its piece {(grid ? grid.Holding : GridBuild.Piece.None)}");

            // 5. the shovel with free hands keeps the wheel, the bar stays
            int sp = FreeAt(hp + 1); if (sp < 0) sp = (hp + 2) % B; int si = v.Add("shovel", new Worn("shovel", 999)); if (si >= 0 && si != sp) v.Swap(si, sp); yield return Kept(0.3);
            bag.Select(sp); yield return Kept(1.5);
            Say(ShovelTool.InHand, $"5. the shovel in the hand: {BarIs(v)}");
            yield return Notch(-120f); Say(v.Selected == sp && LoopWheel.LastOwner == LoopWheel.Who.Shovel, $"5. the shovel keeps the wheel (down): {BarIs(v)}; reader {LoopWheel.LastOwner}");
            yield return Notch(120f); Say(v.Selected == sp, $"5. and up: {BarIs(v)}");
            bag.Select(sp); yield return Kept(0.5);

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
