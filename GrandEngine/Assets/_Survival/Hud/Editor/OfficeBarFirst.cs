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
    // OFFICE BAR-FIRST (the Lead 2 Jan; the director: "fill in the hot bar first before inventory"): his play set with pack.pickups_to_pack,0 and
    // gear.worn_by_hand,1. An office check file of its own, beside home's HudPackFirst (whose helpers it calls; that file is not changed).
    // Needs, as Play starts: -mySwitches <his play set>. Real F on a rock, a second rock, a stick and the hull rifle.
    // FORCED: the rocks and the stick are laid on the ground by hand; he is kept well; the axe is made by the craft's own MakeAxe (its sticks and
    // stones topped up); the heater is given by the bench's own give (WearRule.Made); twigs fill the bar and then the pack for the full cases.
    public static partial class HudGate
    {
        public static void BarFirst()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            Begin("bar_first.txt", RunBarFirst());
        }

        static IEnumerator BfStick(LoopInventory bag, float side)
        {
            var a = Ground(forestHe + Vector3.right * 1.2f + Vector3.forward * side) + Vector3.up * 0.04f;
            var p = Wood.W.MakeOf("stick", bag.settings.stickCm, bag.settings.stickLenM, 0f, a - Vector3.forward * 0.4f, a + Vector3.forward * 0.4f);
            Wood.W.Pieces.Add(p); Wood.PlaceAt(p, a, Vector3.forward); yield return Kept(1);
            yield return CoalLook(a); yield return Kept(0.4);
            Log($"   F would act on: {bag.AimNote()}");
            yield return GateInput.Tap(Key.F); yield return Kept(1);
        }

        // the stones lying on the ground within 3 m of where PfTake lays one (side along z): with bar + pack, nothing can vanish unseen
        static int BfGround(float side) { var at = Ground(forestHe + Vector3.right * 1.2f + Vector3.forward * side); return Object.FindObjectsByType<ItemThing>(FindObjectsSortMode.None).Count(x => x && x.gameObject.activeInHierarchy && x.Id == "cobble" && (x.transform.position - at).sqrMagnitude < 9f); }
        static IEnumerator RunBarFirst()
        {
            yield return Play(true);
            yield return ForestBegin();
            int err0 = errors.Count; foreach (var e in errors) Log($"   logged before he woke, not counted: {e}");
            var bag = Object.FindAnyObjectByType<LoopInventory>(); var items = Object.FindAnyObjectByType<ItemsRig>(); var craft = Object.FindAnyObjectByType<LoopCraft>();
            Say(bag && bag.Inv != null && items && craft && bag.Worn != null && bag.Worn.Gear != null, "he has a pack, worn places, a craft and the land has things");
            if (!bag || bag.Inv == null || !items || !craft || bag.Worn == null || bag.Worn.Gear == null) yield break;
            var inv = bag.Inv; int bar = inv.BarSlots;
            Say(!GE.Survival.Loop.PackFirst.On && !inv.PackFirst && GE.Survival.Core.WearRule.ByHand, $"his rows: pack.pickups_to_pack off (switch {GE.Survival.Loop.PackFirst.On}, pack {inv.PackFirst}), gear.worn_by_hand on ({GE.Survival.Core.WearRule.ByHand})");
            if (GE.Survival.Loop.PackFirst.On || inv.PackFirst)
            {   // WEAR-BAR-FIRST with pack.pickups_to_pack on: the rifle, the heater and the head light go to the pack as before
                var pp = GE.Survival.CrashWatch.CrashWatchPatrol.I; if (pp && !pp.HasRifle) { O.Move.Place(pp.RifleAt + Vector3.up * 0.1f, 90f); yield return Kept(1); yield return GateInput.Tap(Key.F); yield return Kept(1); }
                string w1 = GE.Survival.Core.WearRule.Made("heater", "heater"), w2 = GE.Survival.Core.WearRule.Made(GE.Survival.Rig.HeadLamp.ThingId, "head light"); yield return Kept(0.5);
                int r1 = PfPlace(inv, "rifle"), h1 = PfPlace(inv, "heater"), l1 = PfPlace(inv, GE.Survival.Rig.HeadLamp.ThingId);
                Say(r1 >= bar && h1 >= bar && l1 >= bar && !bag.Worn.Gear.Wears("rifle"), $"A, pickups on: the rifle, the heater and the head light lie in the pack as before, not worn (places {r1 + 1}, {h1 + 1}, {l1 + 1}); he reads '{w1}'");
                yield break;
            }
            int w0 = inv.CountOf(LoopInventory.Match), mBar = inv.Slots.Take(bar).Where(x => x.Id == LoopInventory.Match).Sum(x => x.Count);
            Say(w0 == 3 && mBar == 3, $"he wakes with 3 matches on the bar ({w0} in all, {mBar} on the bar; bar [{PfBar(inv)}]); home's ForestCalm then empties bar places 1-4 for room");
            yield return ForestCalm();
            while (inv.CountOf("cobble") > 0) bag.TakeOne("cobble");
            while (inv.CountOf("stick") > 0) bag.TakeOne("stick");
            inv.Selected = -1; yield return Kept(0.5);
            Log($"   he starts with: bar [{PfBar(inv)}], {inv.Total} things in all");
            // 1. a stone, then a second stone of the kind already on the bar
            yield return PfTake(bag, items, 0f);
            int rock = PfPlace(inv, "cobble");
            Say(inv.CountOf("cobble") == 1 && rock >= 0 && rock < bar, $"F takes a stone: it lies on the bar (place {rock + 1}); bar [{PfBar(inv)}]");
            yield return PfTake(bag, items, 1f);
            Say(inv.CountOf("cobble") == 2 && rock >= 0 && inv.Slots[rock].Id == "cobble" && inv.Slots[rock].Count == 2, $"a second stone joins its stack on the bar ({(rock >= 0 ? inv.Slots[rock].Count : 0)} in place {rock + 1})");
            // 2. a stick
            yield return BfStick(bag, -1f);
            int st = PfPlace(inv, "stick");
            Say(inv.CountOf("stick") >= 1 && st >= 0 && st < bar, $"F takes a stick: it lies on the bar (place {st + 1}, {inv.CountOf("stick")} sticks); bar [{PfBar(inv)}]");
            // 3. the axe, made by the craft's own MakeAxe
            for (int k = 0; k < 20 && !craft.CanAxe; k++) { var pl = O.Valley.Player.transform; inv.Add("stick", Wood.W.MakeOf("stick", bag.settings.stickCm, bag.settings.stickLenM, 0f, pl.position, pl.position + Vector3.right)); inv.Add("cobble", null); }
            bool made = craft.MakeAxe(); int axe = PfPlace(inv, "axe");
            Say(made && axe >= 0 && axe < bar, $"FORCED (its sticks and stones topped up): the craft's own axe lies on the bar (made {made}, place {axe + 1}); bar [{PfBar(inv)}]");
            // 4. the hull rifle with a real F: the rifle into the pack, not worn; its magazines onto the bar
            var patrol = GE.Survival.CrashWatch.CrashWatchPatrol.I;
            if (patrol && !patrol.HasRifle)
            {
                var back = O.Valley.Player.transform.position; int m0 = patrol.PackMags;
                // W: one pack place free (FORCED, twigs in the rest): the rifle takes it, its spare magazines find no room and lie before him, counted
                int tw0 = 0; while (tw0 < 5000 && inv.Add("twig", "twig") >= 0) tw0++; int keep = -1; for (int q = inv.Size - 1; q >= bar && keep < 0; q--) if (inv.Slots[q].Id == "twig") keep = q;
                if (keep >= 0) { inv.Slots[keep].Things.Clear(); inv.Slots[keep].Id = null; inv.Touch(); }
                int BundleMags() => bag.Bundles.Sum(x => x.Things.Count(y => y as string == GE.Survival.CrashWatch.CrashWatchPatrol.MagId));
                int bm0 = BundleMags(), im0 = inv.CountOf(GE.Survival.CrashWatch.CrashWatchPatrol.MagId); Log($"   --   FORCED: {tw0} twigs, the pack full but place {keep + 1}");
                O.Move.Place(patrol.RifleAt + Vector3.up * 0.1f, 90f); yield return Kept(1);
                yield return GateInput.Tap(Key.F); yield return Kept(1);
                { int bm1 = BundleMags(), rk = PfPlace(inv, "rifle");
                  Say(rk == keep && bm1 - bm0 == 3 && inv.CountOf(GE.Survival.CrashWatch.CrashWatchPatrol.MagId) == im0, $"W: with one pack place free the rifle takes it (place {rk + 1}) and its 3 magazines lie before him, none gone (magazines lying there {bm0} -> {bm1}, in the pack and bar {im0} -> {inv.CountOf(GE.Survival.CrashWatch.CrashWatchPatrol.MagId)})");
                  while (inv.CountOf("twig") > 0) bag.TakeOne("twig");
                  foreach (var bu in bag.Bundles.ToArray()) if (bu.Things.Any(y => y as string == GE.Survival.CrashWatch.CrashWatchPatrol.MagId)) bag.TakeBundle(bu);
                  Log($"   --   FORCED: the twigs out, the bundle taken by the game's own take ({inv.CountOf(GE.Survival.CrashWatch.CrashWatchPatrol.MagId)} magazines now, {BundleMags()} still lying)"); yield return Kept(0.5); }
                int rf = PfPlace(inv, "rifle"), mg = PfPlace(inv, GE.Survival.CrashWatch.CrashWatchPatrol.MagId);
                Say(rf >= bar && !bag.Worn.Gear.Wears("rifle"), $"F takes the hull rifle: it lies in the pack, not worn (weapons never on the bar) (place {rf + 1}, worn {bag.Worn.Gear.Wears("rifle")}, in the hands {patrol.HasRifle})");
                Say(patrol.PackMags - m0 == 3 && mg >= bar && inv.Slots.Take(bar).All(x => x.Id != GE.Survival.CrashWatch.CrashWatchPatrol.MagId) && inv.Slots.Skip(bar).Where(x => x.Id == GE.Survival.CrashWatch.CrashWatchPatrol.MagId).Sum(x => x.Count) >= 3, $"W: its magazines lie in the pack, none on the bar ({patrol.PackMags - m0} came, place {mg + 1}); bar [{PfBar(inv)}]");
                O.Move.Place(back, 90f); yield return Kept(1);
            }
            else Say(false, $"the hull rifle is there to take (patrol {(bool)patrol}, already taken {(patrol ? patrol.HasRifle : false)})");
            // 5. the heater, by the bench's own give
            string hs = GE.Survival.Core.WearRule.Made("heater", "heater"); yield return Kept(0.5); int ht = PfPlace(inv, "heater");
            Say(ht >= 0 && ht < bar && hs.Contains("open the pack") && GE.Survival.Core.WearRule.Carries("heater") && !bag.Worn.Gear.Wears("heater"), $"A, FORCED (the bench's own give): the heater lies on the bar, not worn (place {ht + 1}, worn {bag.Worn.Gear.Wears("heater")}); he reads '{hs}'");
            // 5b. can he fight with the rifle from the pack, and light the head light worn by hand (the Lead 3 Jan). Real: the right clicks in the
            //     window, Tab, 1, the wheel, U, R (GateInput's keyboard and mouse, read by the game as its own). FORCED in batch: the shot goes in by
            //     LoopGun.GateTrigger, as home's HudModes does (the rifle's mouse path asks for a locked cursor, which batch mode has none of).
            var pt = GE.Survival.CrashWatch.CrashWatchPatrol.I; bool drv = GE.Survival.Core.CursorGate.Driven; GE.Survival.Core.CursorGate.Driven = Application.isBatchMode;
            if (!H) H = Object.FindAnyObjectByType<GameHud>(); if (!H) Log("   --   5b: no GameHud in the scene"); // home's Win, Sign and BarShown read H
            int rfAt = PfPlace(inv, "rifle");
            if (pt && pt.Gun && rfAt >= 0)
            {
                if (!bag.PackShown) yield return GateInput.Tap(LoopModes.PackKey); yield return Kept(0.5);
                Say(Win && Win.Open, $"5b. {LoopModes.PackKeyName} opens the one window");
                if (Win && Win.Open)
                {
                    {   // W: the rifle and a magazine dragged onto an empty bar place (the real mouse): refused, in words
                        int eb = -1; for (int q = 0; q < bar && eb < 0; q++) if (inv.Slots[q].Empty) eb = q; int mp = PfPlace(inv, GE.Survival.CrashWatch.CrashWatchPatrol.MagId);
                        if (eb >= 0 && mp >= 0) { yield return DragTo(rfAt, MouseOn(eb)); string w1 = Win.Said; yield return Kept(0.3); yield return DragTo(mp, MouseOn(eb)); string w2 = Win.Said; yield return Kept(0.3);
                            Say(inv.Slots[eb].Empty && PfPlace(inv, "rifle") == rfAt && PfPlace(inv, GE.Survival.CrashWatch.CrashWatchPatrol.MagId) == mp && w1.Contains("stay in the pack") && w2.Contains("stay in the pack"), $"W: the rifle and a magazine dragged onto the bar (place {eb + 1}) stay in the pack, in words: '{w1}', '{w2}'"); }
                        else Say(false, $"W: an empty bar place and a magazine in the pack to drag (bar place {eb + 1}, magazine {mp + 1})");
                    }
                    yield return RightOn(rfAt); yield return Kept(0.5); int wp = Win.SlotIndex("weapon_1");
                    Say(pt.HasRifle && bag.Worn.Gear.Wears("rifle") && PfPlace(inv, "rifle") < 0 && wp >= 0 && Win.GearWritten(wp).Length > 0, $"5b. a right click on the rifle in the pack (place {rfAt + 1}) wears it: WEAPON 1 \"{(wp >= 0 ? Win.GearWritten(wp) : "")}\", in the pack {PfPlace(inv, "rifle") >= 0}, his {pt.HasRifle}");
                    int cellAt = Lay(inv, GE.Survival.Core.CellPower.PowerCell, 1, bar + 20), lampAt = -1; string lw = GE.Survival.Core.WearRule.Made(GE.Survival.Rig.HeadLamp.ThingId, "head light"); yield return Kept(0.5); lampAt = PfPlace(inv, GE.Survival.Rig.HeadLamp.ThingId);
                    Say(lampAt >= 0 && lampAt < bar && lw.Contains("open the pack"), $"A, FORCED (the bench's own give): the head light lies on the bar (place {lampAt + 1}); he reads '{lw}'");
                    Log($"   --   FORCED: a power cell laid in the pack at {cellAt + 1}");
                    var hl = GE.Survival.Rig.HeadLamp.I; int dev = Win.SlotIndex("device_1");
                    if (lampAt >= 0) { yield return RightOn(lampAt); yield return Kept(0.5); }
                    hl = GE.Survival.Rig.HeadLamp.I;
                    {   // A: the heater worn from its bar place too, then off again: into the pack
                        int htb = PfPlace(inv, "heater"), heat = Win.SlotIndex("heat");
                        if (htb >= 0 && htb < bar && heat >= 0) { yield return RightOn(htb); yield return Kept(0.5); bool on = bag.Worn.Gear.Wears("heater"); int after = PfPlace(inv, "heater");
                            Say(on && after < 0, $"5b. A: a right click on the heater's bar place (place {htb + 1}) wears it (worn {on}, still carried {after + 1})");
                            yield return RightOn(inv.Size + heat); yield return Kept(0.5); int back2 = PfPlace(inv, "heater");
                            Say(!bag.Worn.Gear.Wears("heater") && back2 >= bar, $"5b. a right click on HEAT takes the heater off: into the pack (place {back2 + 1})"); }
                        else Say(false, $"5b. A: the heater on the bar to wear (place {htb + 1}, HEAT place {heat})");
                    }
                    Say(hl && hl.Worn && lampAt >= 0 && inv.Slots[lampAt].Id != GE.Survival.Rig.HeadLamp.ThingId, $"5b. A: a right click on the head light's bar place wears it (worn {(hl ? hl.Worn : false)}, still there {(lampAt >= 0 && inv.Slots[lampAt].Id == GE.Survival.Rig.HeadLamp.ThingId)})");
                    yield return GateInput.Tap(LoopModes.PackKey); yield return Kept(0.5);
                    Say(!bag.PackShown && !Win.Open, "5b. the window shuts");
                    if (hl && hl.Worn) { bool on0 = hl.On; yield return GateInput.Tap(Key.U); yield return Kept(0.5); Say(hl.On != on0 && hl.On, $"5b. U lights it (on {on0} -> {hl.On}, {hl.LeftS:0} s of light left)"); if (hl.On) { yield return GateInput.Tap(Key.U); yield return Kept(0.3); }
                        // its charge, read once U has put a cell in (a made lamp is worn empty): the window's DEVICE place against the cell
                        yield return GateInput.Tap(LoopModes.PackKey); yield return Kept(0.5); float drawn = Win.Open ? Win.ChargeDrawn(dev) : -1f;
                        Say(drawn > 0.05f && Mathf.Abs(drawn - hl.Share) < 0.05f, $"5b. the worn head light shows its charge in DEVICE: {drawn:0.00} drawn, {hl.Share:0.00} in its cell ({hl.LeftS:0} s)");
                        yield return GateInput.Tap(LoopModes.PackKey); yield return Kept(0.5); }
                    // FIGHT
                    yield return GateInput.Tap(LoopModes.SwitchKey); for (double t5 = NowS; NowS - t5 < 6 && (!LoopModes.WeaponOut || LoopModes.Changing);) yield return Kept(0.1);
                    Say(LoopModes.WeaponOut && Sign == "FIGHT" && !BarShown, $"5b. Tab: FIGHT with the worn rifle (sign {Sign}, the bar shown {BarShown}{(LoopModes.RefusedWhy != "" ? $", refused: {LoopModes.RefusedWhy}" : "")})");
                    var mk = ModeKeys.I; bool rifleNow() => LoopModes.WeaponOut && pt.Gun.Cur.Kind == GE.Survival.Loop.GunPlay.GunFrame.Rifle;
                    yield return GateInput.Tap(Key.Digit1); yield return Kept(0.8);
                    Say(mk && mk.WeaponAt == 0 && rifleNow(), $"5b. 1 gives the rifle (weapon {(mk ? mk.WeaponAt + 1 : 0)}, in the hands {pt.Gun.Cur.Kind})");
                    if (mk) { yield return GateInput.Wheel(-120f); yield return Kept(0.6); yield return GateInput.Wheel(120f); yield return Kept(0.8); }
                    Say(mk && mk.WeaponAt == 0 && rifleNow(), $"5b. the wheel down and up comes back to the rifle (weapon {(mk ? mk.WeaponAt + 1 : 0)}, in the hands {pt.Gun.Cur.Kind})");
                    int shots = pt.Gun.RifleShots, in0 = pt.Gun.InMag; yield return GateInput.Click(); yield return Wait(0.3);
                    if (pt.Gun.RifleShots == shots && Application.isBatchMode) { Log("   --   batch mode: no locked cursor, the shot goes in by LoopGun.GateTrigger (FORCED)"); GE.Survival.Loop.GunPlay.LoopGun.GateTrigger = true; yield return Wait(0.3); }
                    Say(pt.Gun.RifleShots > shots && pt.Gun.InMag < in0, $"5b. the rifle fires ({pt.Gun.RifleShots - shots} shot, the magazine {in0} -> {pt.Gun.InMag})");
                    // W: no magazine lies on the bar any more, so R reads the pack only
                    // the second place: every magazine moved into the pack (FORCED, by the window's own move), one more shot, R again
                    for (int mb = 0; mb < bar; mb++) if (inv.Slots[mb].Id == GE.Survival.CrashWatch.CrashWatchPatrol.MagId) { int pe = -1; for (int q = bar; q < inv.Size && pe < 0; q++) if (inv.Slots[q].Empty) pe = q; if (pe >= 0) GE.Survival.Inventory.Moves.Move(inv, mb, pe, inv.Slots[mb].Count); }
                    int mP0 = inv.Slots.Skip(bar).Where(x => x.Id == GE.Survival.CrashWatch.CrashWatchPatrol.MagId).Sum(x => x.Count), mB = inv.Slots.Take(bar).Where(x => x.Id == GE.Survival.CrashWatch.CrashWatchPatrol.MagId).Sum(x => x.Count); yield return Kept(0.5);
                    Log($"   --   FORCED: the magazines moved to the pack ({mP0} there, {mB} on the bar)");
                    shots = pt.Gun.RifleShots; yield return GateInput.Click(); yield return Wait(0.3); if (pt.Gun.RifleShots == shots && Application.isBatchMode) { GE.Survival.Loop.GunPlay.LoopGun.GateTrigger = true; yield return Wait(0.3); }
                    int in2 = pt.Gun.InMag; yield return GateInput.Tap(Key.R); yield return Wait(pt.Gun.Cur.ReloadS + 0.8f);
                    int mP1 = inv.Slots.Skip(bar).Where(x => x.Id == GE.Survival.CrashWatch.CrashWatchPatrol.MagId).Sum(x => x.Count);
                    Say(mB == 0 && mP0 > 0 && in2 < pt.Gun.magSize && pt.Gun.InMag == pt.Gun.magSize && mP1 == mP0 - 1, $"5b. R loads from a magazine in the pack too (in the rifle {in2} -> {pt.Gun.InMag}, magazines in the pack {mP0} -> {mP1}, on the bar {mB})");
                    yield return GateInput.Tap(LoopModes.SwitchKey); for (double t6 = NowS; NowS - t6 < 6 && (LoopModes.WeaponOut || LoopModes.Changing);) yield return Kept(0.1);
                    Say(!LoopModes.WeaponOut && Sign == "WORK" && BarShown, $"5b. Tab back: WORK, the bar is back (sign {Sign})");
                    if (!bag.PackShown) yield return GateInput.Tap(LoopModes.PackKey); yield return Kept(0.5);
                    if (Win && Win.Open && wp >= 0) { yield return RightOn(inv.Size + wp); yield return Kept(0.5); }
                    int off = PfPlace(inv, "rifle"); Say(off >= bar && !bag.Worn.Gear.Wears("rifle") && !pt.HasRifle, $"A: taken off, the rifle goes to the pack as today (place {off + 1}, worn {bag.Worn.Gear.Wears("rifle")})");
                    yield return GateInput.Tap(LoopModes.PackKey); yield return Kept(0.5);
                }
            }
            else Say(false, $"5b. the rifle lies in the pack to wear (patrol {(bool)pt}, place {rfAt + 1})");
            GE.Survival.Core.CursorGate.Driven = drv;
            // 6. a full bar: the next kind goes to the pack, nothing refused
            while (inv.CountOf("cobble") > 0) bag.TakeOne("cobble");
            foreach (var kind in new[] { "wire", "chip", "lens", "scrap", "flake", "core", "empty_tin", "moving_part", "power_cell", "reeds" }) if (inv.Slots.Take(bar).Any(x => x.Empty) && inv.CountOf(kind) == 0) inv.Add(kind, kind); // a new kind each: Add lays it in the first free bar place (row at 0)
            int emptyBar = inv.Slots.Take(bar).Count(s => s.Empty), emptyPack = inv.Slots.Skip(bar).Count(s => s.Empty), total = inv.Total;
            Say(emptyBar == 0 && emptyPack > 0, $"FORCED: the bar is full ({emptyBar} free bar places: a new kind in each), the pack has {emptyPack} empty places; bar [{PfBar(inv)}]");
            if (emptyBar > 0) yield break; // a bar with room proves nothing here
            int gr0 = BfGround(1.5f); yield return PfTake(bag, items, 1.5f); int gr1 = BfGround(1.5f);
            rock = PfPlace(inv, "cobble");
            Say(inv.CountOf("cobble") == 1 && rock >= bar && inv.Total == total + 1 && gr1 == gr0 && (!pfRock || !pfRock.gameObject.activeInHierarchy), $"with the bar full F takes a stone into the pack (place {rock + 1}), none lost: bar + pack {total} then {inv.Total}, stones on the ground there {gr0} before it was laid, {gr1} after the take; he reads '{bag.LastSay}'");
            { int hp0 = inv.Slots.Skip(bar).Where(x => x.Id == "heater").Sum(x => x.Count); string hw = GE.Survival.Core.WearRule.Made("heater", "heater"); int hp1 = inv.Slots.Skip(bar).Where(x => x.Id == "heater").Sum(x => x.Count);
              Say(hp1 == hp0 + 1 && !hw.Contains("on the bar"), $"A, FORCED: with the bar full a made heater goes to the pack ({hp0} -> {hp1} there); he reads '{hw}'"); }
            Say(GE.Survival.Loop.WornGear.Swept == 0 && !bag.Worn.Gear.Wears("twig"), $"W: normal play, the net moved nothing (WornGear.Swept {GE.Survival.Loop.WornGear.Swept})");
            // 7. save and load keep every place and count
            if (GE.Survival.Core.SaveParts.On)
            {
                string Places() { var sb = new System.Text.StringBuilder(); for (int i = 0; i < inv.Slots.Length; i++) if (!inv.Slots[i].Empty) sb.Append($"{i + 1}:{inv.Slots[i].Id}x{inv.Slots[i].Count} "); return sb.ToString().Trim(); }
                string sav = System.IO.Path.Combine(Application.temporaryCachePath, "office_bar_first.sav"); if (System.IO.File.Exists(sav)) System.IO.File.Delete(sav);
                string before = Places(); string said = O.SaveDebug(sav); yield return Frames(4);
                string loaded = O.LoadDebug(sav); yield return Kept(2); inv = bag.Inv; string after = Places();
                Say(said.StartsWith("saved") && loaded.StartsWith("loaded") && GE.Survival.Core.SaveParts.Failed == 0 && before == after && after.Contains("rifle") && after.Contains("heater"),
                    $"saved and loaded (\"{said.Split(':')[0]}\", \"{loaded.Split(':')[0]}\"): every place and count kept ({(before == after ? "same" : "BEFORE " + before + " / AFTER " + after)}): {after}");
                Say(!bag.Worn.Gear.Wears("rifle") && !bag.Worn.Gear.Wears("heater"), "after the load the rifle and the heater are still not worn");
                Say(GE.Survival.Loop.WornGear.Swept == 0, $"W: the load of a save of today moved nothing (WornGear.Swept {GE.Survival.Loop.WornGear.Swept})");
            }
            else Say(false, "save.carried is off in this run, so the save is not tried");
            // 8. bar and pack both full: the thing stays on the ground
            while (inv.CountOf("cobble") > 0) bag.TakeOne("cobble");
            int twigs = 0; while (twigs < 5000 && inv.Add("twig", "twig") >= 0) twigs++;
            emptyBar = inv.Slots.Take(bar).Count(s => s.Empty); emptyPack = inv.Slots.Skip(bar).Count(s => s.Empty);
            Say(emptyBar == 0 && emptyPack == 0, $"FORCED: bar and pack full ({emptyBar} free bar, {emptyPack} free pack places; {twigs} twigs more)");
            if (emptyBar > 0 || emptyPack > 0) yield break; // room left proves nothing here
            string bar1 = PfBar(inv); bag.LastSay = ""; int tot2 = inv.Total, gb0 = BfGround(1.5f); yield return PfTake(bag, items, 1.5f); int gb1 = BfGround(1.5f); // where the last stone was taken, in his aim
            string words = bag.LastSay != "" ? bag.LastSay : Wood.LastSay;
            Say(inv.CountOf("cobble") == 0 && pfRock && pfRock.gameObject.activeInHierarchy && PfBar(inv) == bar1 && inv.Total == tot2 && gb1 == gb0 + 1 && words.Contains("full"), $"both full ({emptyBar} free bar, {emptyPack} free pack places): F does not take the stone, it still lies there ({(pfRock && pfRock.gameObject.activeInHierarchy ? "yes" : "NO")}; bar + pack {tot2} then {inv.Total}, stones on the ground there {gb0} then {gb1}) and the bar is as it was; he reads '{words}'");
            // W, an OLD SAVE: the rifle with a half-empty magazine and a magazine on the bar, written past the rule and saved in that same frame (FORCED), then loaded
            if (GE.Survival.Core.SaveParts.On)
            {
                void Force(int from, int to) { var a = inv.Slots[from]; var d = inv.Slots[to]; d.Id = a.Id; d.Things.AddRange(a.Things); a.Things.Clear(); a.Id = null; inv.Touch(); }
                int Free(int lo, int hi) { for (int q = lo; q < hi; q++) if (inv.Slots[q].Empty) return q; return -1; }
                int Rifles() => bag.Bundles.Sum(x => x.Things.Count(y => y is GearThing gt && gt.Id == "rifle"));
                string osav = System.IO.Path.Combine(Application.temporaryCachePath, "office_old_save.sav");
                for (int pass = 0; pass < 2; pass++)
                {
                    while (inv.CountOf("twig") > 0) bag.TakeOne("twig"); for (int q = 0; q < bar && inv.Slots.Take(bar).Count(x => x.Empty) < 2; q++) if (!inv.Slots[q].Empty && inv.Slots[q].Id != "rifle") for (int k = 0; k < 500 && !inv.Slots[q].Empty; k++) bag.TakeOne(inv.Slots[q].Id); yield return Kept(0.5);
                    int rp = PfPlace(inv, "rifle"), mq = PfPlace(inv, GE.Survival.CrashWatch.CrashWatchPatrol.MagId), b1 = Free(0, bar), b2 = -1;
                    var g = rp >= 0 ? inv.Slots[rp].Things[0] as GearThing : null;
                    if (rp < 0 || mq < 0 || b1 < 0 || g == null) { Say(false, $"W, old save {pass + 1}: a rifle (place {rp + 1}, a GearThing {g != null}), a magazine ({mq + 1}) and a free bar place ({b1 + 1}) to start from"); break; }
                    g.Rounds = 20; Force(rp, b1); b2 = Free(0, bar); if (pass == 0 && b2 >= 0) { var ms = inv.Slots[mq]; var d2 = inv.Slots[b2]; d2.Id = ms.Id; d2.Things.Add(ms.Things[0]); ms.Things.RemoveAt(0); if (ms.Things.Count == 0) ms.Id = null; inv.Touch(); }
                    if (pass == 1) { int tw = 0; while (tw < 5000 && inv.Add("twig", "twig") >= 0) tw++; for (int q = bar; q < inv.Size; q++) if (inv.Slots[q].Empty) { inv.Slots[q].Id = "twig"; inv.Slots[q].Things.Add("twig"); } inv.Touch(); }
                    int mags = inv.CountOf(GE.Survival.CrashWatch.CrashWatchPatrol.MagId), packFree = inv.Slots.Skip(bar).Count(x => x.Empty), r0 = Rifles();
                    if (System.IO.File.Exists(osav)) System.IO.File.Delete(osav); string os = O.SaveDebug(osav); // the same frame: the save has them on the bar
                    yield return Frames(4); int sw0 = GE.Survival.Loop.WornGear.Swept; r0 = Rifles(); string ol = O.LoadDebug(osav); yield return Kept(2); inv = bag.Inv;
                    int rAt = PfPlace(inv, "rifle"); var g2 = rAt >= 0 ? inv.Slots[rAt].Things[0] as GearThing : null; int swept = GE.Survival.Loop.WornGear.Swept - sw0;
                    bool offBar = inv.Slots.Take(bar).All(x => x.Id != "rifle" && x.Id != GE.Survival.CrashWatch.CrashWatchPatrol.MagId);
                    if (pass == 0) Say(os.StartsWith("saved") && ol.StartsWith("loaded") && offBar && rAt >= bar && g2 != null && g2.Rounds == 20 && inv.CountOf(GE.Survival.CrashWatch.CrashWatchPatrol.MagId) == mags && swept >= 2,
                        $"W, an old save with the rifle (20 rounds) and a magazine on the bar, the pack free ({packFree} places): after the load both lie in the pack (rifle place {rAt + 1}, rounds {(g2 != null ? g2.Rounds : -1)}, magazines {mags} -> {inv.CountOf(GE.Survival.CrashWatch.CrashWatchPatrol.MagId)}), the net moved {swept}");
                    else Say(os.StartsWith("saved") && ol.StartsWith("loaded") && offBar && rAt < 0 && Rifles() == r0 + 1 && swept >= 1,
                        $"W, the same with the pack full ({packFree} free places): after the load the rifle lies before him (rifles lying before him {r0} -> {Rifles()}, in the pack {rAt + 1}), the net moved {swept}");
                }
            }
            Say(errors.Count == err0, $"no errors since he woke ({errors.Count - err0}{(errors.Count > err0 ? ": " + errors[err0] : "")})");
        }
    }
}
