using System.Collections;
using System.Linq;
using GE.Survival.Items;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Hud.EditorTools
{
    // PACK-FIRST-1 in the play world: with pack.pickups_to_pack,1 a thing he picks up goes to the pack and never to an empty bar place.
    // Needs, as Play starts: -mySwitches <his play set plus pack.pickups_to_pack,1>. HudGate.PackFirstOff: the same world with his play set alone.
    // Real F presses on rocks set on the ground by hand. FORCED: the rocks are set down, he is kept well, the stack is moved to the bar by the
    // pack's own Swap (the window's move), the stick is put in a bar place, the pack is filled with twigs for the full case
    public static partial class HudGate
    {
        public static void PackFirst()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            Begin("pack_first.txt", RunPackFirst(true));
        }
        public static void PackFirstOff()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            Begin("pack_first_off.txt", RunPackFirst(false));
        }

        static string PfBar(GE.Survival.Inventory.Inventory inv) => string.Join(" ", inv.Slots.Take(inv.BarSlots).Select(s => s.Empty ? "-" : s.Id + ":" + s.Count));
        static int PfPlace(GE.Survival.Inventory.Inventory inv, string id) => System.Array.FindIndex(inv.Slots, s => s.Id == id && !s.Empty);

        // one rock set on the ground beside him and taken with a real F; out: it left the ground
        static ItemThing pfRock;
        static IEnumerator PfTake(LoopInventory bag, ItemsRig items, float side)
        {
            pfRock = items.SetByHand("cobble", Ground(forestHe + Vector3.right * 1.2f + Vector3.forward * side), 20f, 950);
            yield return Kept(1);
            if (pfRock) yield return CoalLook(pfRock.transform.position);
            yield return Kept(0.4);
            Log($"   F would act on: {bag.AimNote()}");
            yield return GateInput.Tap(Key.F);
            yield return Kept(1);
        }

        static IEnumerator RunPackFirst(bool on)
        {
            yield return Play(true);
            yield return ForestBegin();
            // what the editor logged before he woke is not the game's (Unity's own search index on a fresh checkout): shown, not counted
            int err0 = errors.Count; foreach (var e in errors) Log($"   logged before he woke, not counted: {e}");
            var bag = Object.FindAnyObjectByType<LoopInventory>();
            var items = Object.FindAnyObjectByType<ItemsRig>();
            Say(bag && bag.Inv != null && items, "he has a pack and the land has things");
            if (!bag || bag.Inv == null || !items) yield break;
            var inv = bag.Inv;
            int bar = inv.BarSlots;
            Say(GE.Survival.Loop.PackFirst.On == on && inv.PackFirst == on, $"pack.pickups_to_pack is {(on ? "on" : "off")} and his pack follows it (switch {GE.Survival.Loop.PackFirst.On}, pack {inv.PackFirst})");
            if (GE.Survival.Loop.PackFirst.On != on) yield break;
            // what he wakes with lies on the bar, switch on or off
            int matches = inv.CountOf(LoopInventory.Match), onBar = inv.Slots.Take(bar).Where(s => s.Id == LoopInventory.Match).Sum(s => s.Count);
            Log($"   he wakes with: bar [{PfBar(inv)}], {inv.Total} things in all");
            Say(matches == onBar, $"what he wakes with: {matches} matches, {onBar} of them on the bar");
            yield return ForestCalm();
            while (inv.CountOf("cobble") > 0) bag.TakeOne("cobble");
            inv.Selected = -1;
            yield return Kept(0.5);
            string bar0 = PfBar(inv);
            // 1. a new kind
            yield return PfTake(bag, items, 0f);
            int at = PfPlace(inv, "cobble");
            Log($"   bar before [{bar0}], after [{PfBar(inv)}]; the rock lies in place {at + 1}");
            if (on) Say(inv.CountOf("cobble") == 1 && at >= bar && PfBar(inv) == bar0, $"F takes a rock: it lies in the pack (place {at + 1}, the bar has {bar}) and the bar is as it was");
            else Say(inv.CountOf("cobble") == 1 && at >= 0 && at < bar, $"switch off: F takes a rock and it lies on the bar as before (place {at + 1})");
            // JOINT-16 (the Lead 1 Jan): the hull rifle taken with F: 45 rounds in it and rifle.start_spare (3) full magazines in the pack, switch on and off
            {
                var patrol = GE.Survival.CrashWatch.CrashWatchPatrol.I; var back = O.Valley.Player.transform.position;
                if (patrol && !patrol.HasRifle)
                {
                    int m0 = patrol.PackMags; O.Move.Place(patrol.RifleAt + Vector3.up * 0.1f, 90f); yield return Kept(1);
                    yield return GateInput.Tap(Key.F); yield return Kept(1);
                    if (!patrol.HasRifle) Log($"   --   F did not take it (in reach {patrol.RifleInReach()})");
                    RifleSpareSaid(patrol, m0);
                    if (patrol.HasRifle) Log($"   --   the pack after the rifle: [{PfBar(inv)}] + pack places; magazines lie in place {PfPlace(inv, GE.Survival.CrashWatch.CrashWatchPatrol.MagId) + 1}");
                    O.Move.Place(back, 90f); yield return Kept(1);
                }
                else Say(false, $"the hull rifle is there to take (patrol {(bool)patrol}, already taken {(patrol ? patrol.HasRifle : false)})");
            }
            if (!on) { Say(errors.Count == err0, $"no errors since he woke ({errors.Count - err0}{(errors.Count > err0 ? ": " + errors[err0] : "")})"); yield break; }
            // 2. the second joins the first's stack in the pack
            yield return PfTake(bag, items, 0.5f);
            Say(inv.CountOf("cobble") == 2 && at >= 0 && inv.Slots[at].Count == 2 && PfBar(inv) == bar0, $"a second rock joins the first in the pack ({(at >= 0 ? inv.Slots[at].Count : 0)} in place {at + 1})");
            // 3. by his hand the stack goes to the bar; the next rock joins it there
            int free = System.Array.FindIndex(inv.Slots, s => s.Empty);
            Say(free >= 0 && free < bar && at >= bar, $"the bar has an empty place ({free + 1})");
            if (free < 0 || free >= bar || at < bar) yield break;
            inv.Swap(at, free);
            yield return Kept(0.3);
            yield return PfTake(bag, items, 1f);
            Say(inv.Slots[free].Id == "cobble" && inv.Slots[free].Count == 3 && inv.CountOf("cobble") == 3, $"moved to the bar by hand, the third rock joins the stack on the bar ({inv.Slots[free].Count} in place {free + 1})");
            // 4. a stick held in the hand from the bar goes back to its bar place when the hand is emptied
            int stickAt = System.Array.FindIndex(inv.Slots, s => s.Empty);
            var pl = O.Valley.Player.transform;
            var stick = Wood.W.MakeOf("stick", bag.settings.stickCm, bag.settings.stickLenM, 0f, pl.position, pl.position + Vector3.right);
            Say(stickAt >= 0 && stickAt < bar && inv.AddAt(stickAt, "stick", stick) == stickAt, $"FORCED: a stick lies in bar place {stickAt + 1}");
            int came = bag.CameUp;
            inv.Selected = stickAt;
            yield return Kept(1.5);
            Say(bag.CameUp == came + 1 && bag.FromBar == stick && inv.Slots[stickAt].Empty, $"the stick came up into his hand (place {stickAt + 1} is {(inv.Slots[stickAt].Empty ? "empty" : "not empty")})");
            yield return GateInput.Tap(GateInput.Digit(stickAt));
            yield return Kept(1);
            Say(inv.Selected < 0 && PfPlace(inv, "stick") == stickAt, $"the same key again empties his hand and the stick is back in bar place {stickAt + 1} (it lies in place {PfPlace(inv, "stick") + 1})");
            // JOINT-16: the pack's save with the pack rule (save.carried on in his rows): saved and loaded, every pickup lies where it lay
            if (GE.Survival.Core.SaveParts.On)
            {
                string Places() { var sb = new System.Text.StringBuilder(); for (int i = 0; i < inv.Slots.Length; i++) if (!inv.Slots[i].Empty) sb.Append($"{i + 1}:{inv.Slots[i].Id}x{inv.Slots[i].Count} "); return sb.ToString().Trim(); }
                string sav = System.IO.Path.Combine(Application.temporaryCachePath, "pack_first_gate.sav"); if (System.IO.File.Exists(sav)) System.IO.File.Delete(sav);
                string before = Places(); string said = O.SaveDebug(sav); yield return Frames(4);
                string loaded = O.LoadDebug(sav); yield return Kept(2); inv = bag.Inv; string after = Places();
                Say(said.StartsWith("saved") && loaded.StartsWith("loaded") && GE.Survival.Core.SaveParts.Failed == 0 && inv.PackFirst && before == after && after.Contains("cobble"),
                    $"saved and loaded with the switch on (\"{said.Split(':')[0]}\", \"{loaded.Split(':')[0]}\"): the pickups lie where they lay ({(before == after ? "same" : "BEFORE " + before + " / AFTER " + after)}): {after}");
            }
            else Log("   --   NOT PLAYED: save.carried is off in this run, so the pack's save with the pack rule is not tried");
            // 5. a full pack refuses though the bar has room; the rock stays on the ground
            while (inv.CountOf("cobble") > 0) bag.TakeOne("cobble");
            int twigs = 0;
            while (twigs < 5000 && inv.Add("twig", "twig") >= 0) twigs++;
            int emptyBar = inv.Slots.Take(bar).Count(s => s.Empty), emptyPack = inv.Slots.Skip(bar).Count(s => s.Empty);
            Say(emptyPack == 0 && emptyBar > 0, $"FORCED: the pack is full of twigs ({twigs}), the bar still has {emptyBar} empty places");
            string bar1 = PfBar(inv);
            yield return PfTake(bag, items, 1.5f);
            Say(inv.CountOf("cobble") == 0 && pfRock && pfRock.gameObject.activeInHierarchy && PfBar(inv) == bar1, $"with the pack full F does not take the rock: it stays on the ground and the bar is as it was; he reads '{Wood.LastSay}'");
            Say(errors.Count == err0, $"no errors since he woke ({errors.Count - err0}{(errors.Count > err0 ? ": " + errors[err0] : "")})");
        }
    }
}
