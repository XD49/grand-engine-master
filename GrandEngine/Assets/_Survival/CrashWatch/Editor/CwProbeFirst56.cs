using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // -cw56 : OFFICE-FIRST-TEN-1, run 2 (the Lead, 12-25): only the steps run 1 did not do. Same rules as cw55: scripted input events,
    // NOT a hand play; the director's start, seed from -cwSeed; only a player's keys and mouse; nothing forced. Stills into stills2/.
    //   the pack after the rifle; feeding the hull fire from the pack (the words before and after); the thin tree (every tree list,
    //   the nearest printed); fell it, F on a piece, carry it to his place past the nose gap; I and F3; LAST: the death beside the
    //   dead crewman, standing with no key.
    public static partial class CwProbe
    {
        static bool Cw56 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw56") >= 0;

        static List<WoodAxe.Standing> AllTrees56(out string how)
        {
            var all = new List<WoodAxe.Standing>(); int axes = 0;
            foreach (var a in Object.FindObjectsByType<WoodAxe>(FindObjectsSortMode.None)) { axes++; foreach (var t in a.Trees) if (t != null && !all.Contains(t)) all.Add(t); }
            int snags = 0, stand = 0, fall = 0;
            foreach (var n in Object.FindObjectsByType<NightScene>(FindObjectsSortMode.None))
            {
                foreach (var t in n.Snags) { snags++; if (t != null && !all.Contains(t)) all.Add(t); }
                foreach (var t in n.Stand) { stand++; if (t != null && !all.Contains(t)) all.Add(t); }
                if (n.Fall != null) foreach (var t in n.Fall.Trees) { fall++; if (t != null && t.Stand != null && !all.Contains(t.Stand)) all.Add(t.Stand); }
            }
            how = $"{axes} axe tree lists, night scene snags {snags}, stand {stand}, deadfall {fall}; {all.Count} trees in all";
            return all;
        }
        static WoodAxe AxeOf56(WoodAxe.Standing t) => Object.FindObjectsByType<WoodAxe>(FindObjectsSortMode.None).FirstOrDefault(a => a.Trees.Contains(t));

        static IEnumerator Run56()
        {
            Application.logMessageReceived += Log55; notDone55.Clear(); shots55 = 0; fails22 = 0; stuck30 = 0; walked30 = 0f;
            dir55 = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/office/first-ten-1/stills2/")); Directory.CreateDirectory(dir55); File.WriteAllText(dir55 + "stills.txt", "");
            yield return Up6(); yield return Settle55(240f);
            { float t = Time.time; while ((CrashWatchSleepers.Made.Count == 0 || !CrashWatchRig.I.AxeLaid) && Time.time - t < 120f) yield return null; }
            var r = CrashWatchRig.I; if (r == null || T == null || cb30 == null) { Say("the world did not come up"); Done(2); yield break; }
            Say($"=== OFFICE-FIRST-TEN-1 run 2, seed {T.Seed}: only the steps run 1 did not do; scripted input events, NOT a hand play; nothing forced ===");
            Say($"  start: hour switch {CrashWatchRig.DayStartHour}, patrol held {CrashWatchPatrol.ProbeOff}, rifle forced in hand {CrashWatchPatrol.ProbeRifleInHand}, maze kept {CrashWatchRig.ProbeKeepMaze}");
            GateInput.Begin(); yield return Seconds(1.0f);
            var pl = T.Player.transform; var cam = T.Camera; var pat = CrashWatchPatrol.I; var inv = Object.FindAnyObjectByType<LoopInventory>(); var craft = Object.FindAnyObjectByType<LoopCraft>();
            yield return GateInput.Click(); yield return Seconds(0.5f);
            var hb = r.HullBodyAt; var fire = r.HullFireAt;

            // ===== the trees first, as printed facts (read only) =====
            { var all = AllTrees56(out string how); Say($"  trees: {how}");
              foreach (var t in all.Where(t => t.Go).OrderBy(t => Flat(t.At - hb).magnitude).Take(5))
                  Say($"    a tree {Flat(t.At - hb).magnitude:0} m from his hull place, {Flat(t.At - pl.position).magnitude:0} m from him: {t.ButtCm:0} cm, {t.H:0.0} m tall, burnt {t.Burnt}, falling {t.Falling}, '{t.Go.name}', in an axe list {AxeOf56(t) != null}");
              var a1 = Object.FindAnyObjectByType<WoodAxe>(); Say($"  run 1's list (FindAnyObjectByType<WoodAxe>): {(a1 ? a1.Trees.Count + " trees, the nearest " + (a1.Trees.Count > 0 ? a1.Trees.Min(t => Flat(t.At - hb).magnitude).ToString("0") + " m from the hull" : "-") : "none")}"); }

            // ===== to the hull along the game's way; the rifle =====
            yield return Way55(hb, 0.8f, 180f); Say($"  to the hull place: {(go30Ok ? "there" : "NOT there: " + go30Why)}; {State55()}");
            if (Dead30) goto end;
            for (int k = 0; k < 4 && pat.RifleLies && !pat.HasRifle && !Dead30; k++)
            {
                var ra = pat.RifleAt; var by = ra + Quaternion.Euler(0f, k * 90f, 0f) * Flat(hb - ra).normalized * 0.8f;
                yield return GoF55(by, 0.35f, 20f); yield return GateInput.LookAt(cam, ra + Vector3.up * 0.06f, 1.5f, 200); yield return Seconds(0.3f);
                yield return GateInput.Tap(Key.F); yield return Seconds(0.6f);
                Say($"  the rifle, try {k + 1}: has it {pat.HasRifle}; '{W.LastSay}'");
            }

            // ===== 3. the pack after the rifle =====
            {
                yield return Snap55("before_tab", $"3: before Tab: the pack shown {inv.PackShown}");
                yield return GateInput.Tap(Key.Tab); yield return Seconds(0.8f);
                Say($"  3: Tab: the pack shown {inv.PackShown}, cursor {Cursor.lockState} visible {Cursor.visible}; the bar: {string.Join(", ", Enumerable.Range(0, inv.Inv.BarSlots).Where(i => !inv.Inv.Slots[i].Empty).Select(i => $"{i + 1} {inv.Inv.Slots[i].Id} x{inv.Inv.Slots[i].Count}"))}; total {inv.Inv.Total}");
                yield return Snap55("pack_open", $"3: the pack open after Tab (shown {inv.PackShown})");
                yield return GateInput.Tap(Key.Tab); yield return Seconds(0.6f);
                Say($"  3: Tab again: the pack shown {inv.PackShown}, cursor {Cursor.lockState}");
                yield return Snap55("pack_closed", $"3: Tab again (shown {inv.PackShown})");
                if (Cursor.lockState != CursorLockMode.Locked) { yield return GateInput.Click(); yield return Seconds(0.3f); }
            }

            // ===== 4. wood for the fire: the nearest kindling and stick into the pack, then back =====
            WoodPiece Near(string kind) => W.W.Pieces.Where(p => p != null && p.Kind == kind && !p.Held && !p.AnyHot).OrderBy(p => Flat(p.Mid - pl.position).magnitude).FirstOrDefault();
            foreach (var kind in new[] { "twig", "stick" })
            {
                if (Dead30) break; var p = Near(kind); if (p == null) { Say($"  4: no {kind} lies anywhere"); continue; }
                Say($"  4: the nearest {kind}: '{p.Name}', {Flat(p.Mid - pl.position).magnitude:0} m away"); int tot0 = inv.Inv.Total;
                yield return Way55(p.Mid + Flat(pl.position - p.Mid).normalized * 1.0f, 0.5f, 120f); yield return GateInput.LookAt(cam, p.Mid, 1.0f, 200); yield return Seconds(0.3f);
                yield return GateInput.Tap(Key.F); yield return Seconds(0.6f);
                Say($"  4: F on the {kind}: the pack {tot0} to {inv.Inv.Total}; '{W.LastSay}'");
                if (W.Hands.Count > 0) { yield return GateInput.Tap(Key.Q); yield return Seconds(0.3f); }
            }
            if (Dead30) goto end;
            var stand = fire + Flat(hb - fire).normalized * 1.0f; yield return Way55(stand, 0.5f, 180f); Say($"  4: back at the hull fire: {(go30Ok ? "there" : "NOT there: " + go30Why)}; {State55()}");
            if (Dead30) goto end;
            yield return GateInput.LookAt(cam, fire, 1.5f, 200); yield return Seconds(0.8f);
            Say($"  4: the words before feeding: aimed '{(W.Aimed != null ? W.Aimed.Name : "nothing")}', '{W.LastSay}', the crash says '{r.CatchSaid}'");
            yield return Snap55("fire_before_feed", "4: the crosshair on the hull fire before feeding");
            foreach (var kind in new[] { "twig", "stick" })
            {
                if (Dead30) break; int slot = -1;
                for (int i = 0; i < inv.Inv.BarSlots; i++) { var s = inv.Inv.Slots[i]; if (!s.Empty && s.Things[s.Count - 1] is WoodPiece wp && wp.Kind == kind) slot = i; }
                if (slot < 0) { notDone55.Add($"4: no {kind} on the bar to feed"); continue; }
                int fed0 = r.FeedsLaid, tot0 = inv.Inv.Total;
                if (inv.Inv.Selected == slot) { yield return GateInput.Tap(GateInput.Digit(slot)); yield return Seconds(0.4f); }
                yield return GateInput.Tap(GateInput.Digit(slot)); { float t = Time.time; while (W.Hands.Count == 0 && Time.time - t < 2f) yield return null; }
                yield return GateInput.LookAt(cam, fire + Vector3.up * 0.08f, 1.0f, 200); yield return Seconds(0.4f);
                Say($"  4: place {slot + 1} ({kind}): in his hands {W.Hands.Count} ('{(W.Hands.Count > 0 ? W.Hands[0].Name : "-")}'); '{W.LastSay}'");
                yield return Snap55($"feed_{kind}_in_hand", $"4: the {kind} from the bar in his hands, the crosshair on the fire");
                yield return GateInput.Tap(Key.Q); yield return Seconds(1.5f);
                Say($"  4: Q with the {kind}: laid on the fire {r.FeedsLaid > fed0} (feeds {fed0} to {r.FeedsLaid}), in hands {W.Hands.Count}, the pack {tot0} to {inv.Inv.Total}; '{W.LastSay}', the crash says '{r.CatchSaid}'");
                yield return Snap55($"feed_{kind}_after_Q", $"4: after Q with the {kind}: the words");
                yield return Seconds(4f); yield return Snap55($"feed_{kind}_5s", $"4: 5 s after feeding the {kind}");
            }
            if (inv.Inv.Selected >= 0) { yield return GateInput.Tap(GateInput.Digit(inv.Inv.Selected)); yield return Seconds(0.3f); }
            if (Dead30) goto end;

            // ===== 5. the thin tree: the nearest standing one of every list; the crosshair; F; fell it =====
            WoodAxe.Standing tree = null;
            { var all = AllTrees56(out _); tree = all.Where(t => t.Go && !t.Falling).OrderBy(t => Flat(t.At - hb).magnitude).FirstOrDefault();
              if (tree == null) notDone55.Add("5: no standing tree in any list"); }
            if (tree != null && !Dead30)
            {
                var axe = AxeOf56(tree); Say($"  5: to the nearest standing tree: {Flat(tree.At - hb).magnitude:0} m from the hull, {tree.ButtCm:0} cm, '{tree.Go.name}', axe list {(axe ? "yes" : "NO")}");
                if (!r.AxeTaken)
                    for (int k = 0; k < 3 && !r.AxeTaken && !Dead30; k++)
                    { var by = r.AxeAt + Quaternion.Euler(0f, k * 120f, 0f) * Flat(pl.position - r.AxeAt).normalized * 1.0f; yield return Way55(by, 0.4f, 120f); yield return GateInput.LookAt(cam, r.AxeAt + Vector3.up * 0.1f, 1.5f, 200); yield return GateInput.Tap(Key.F); yield return Seconds(0.5f); }
                Say($"  5: the axe taken {r.AxeTaken}");
                var near = tree.At + Flat(pl.position - tree.At).normalized * 1.3f; yield return Way55(near, 0.5f, 240f);
                Say($"  5: at the tree: {(go30Ok ? "there" : "NOT there: " + go30Why)}, {Flat(tree.At - pl.position).magnitude:0.0} m off; {State55()}");
                if (!Dead30)
                {
                    yield return GateInput.LookAt(cam, tree.At + Vector3.up * 0.8f, 1.2f, 200); yield return Seconds(0.5f);
                    Say($"  5: the crosshair on the tree: aimed '{(W.Aimed != null ? W.Aimed.Name : "nothing")}', the axe on it '{(axe && axe.OnTree != null ? axe.OnTree.Go.name : "none")}'; '{W.LastSay}'");
                    yield return Snap55("tree_aimed", "5: the crosshair on the nearest standing tree");
                    int tot0 = inv.Inv.Total; yield return GateInput.Tap(Key.F); yield return Seconds(0.8f);
                    Say($"  5: F on the tree: still standing {tree.Go && !tree.Falling}, pack {tot0} to {inv.Inv.Total}, in hands {W.Hands.Count}, dragged {(W.Dragged != null ? W.Dragged.Name : "none")}; '{W.LastSay}'");
                    yield return Snap55("tree_after_F", "5: after F on the tree");
                    if (W.Dragged != null) { yield return GateInput.Tap(Key.Q); yield return Seconds(0.4f); }
                }
                // fell it with the axe
                int axeSlot = -1; for (int i = 0; i < inv.Inv.BarSlots; i++) if (inv.Inv.Slots[i].Id == "axe") axeSlot = i;
                WoodPiece piece = null;
                if (axe && axeSlot >= 0 && !Dead30 && tree.Go && !tree.Falling)
                {
                    var before = new HashSet<WoodPiece>(W.W.Pieces); float tF = Time.time; int sw0 = axe.SwingsFell;
                    while (!Dead30 && Time.time - tF < 180f && axe.Trees.Contains(tree) && !tree.Falling)
                    {
                        yield return GoF55(tree.At, 1.7f, 60f); if (!go30Ok) break;
                        if (!craft.AxeInHand) { yield return GateInput.Tap(GateInput.Digit(axeSlot)); float t = Time.time; while (!craft.AxeInHand && Time.time - t < 2f) yield return null; }
                        var notch = tree.At + Vector3.up * 0.5f; yield return GateInput.LookAt(cam, notch, 1.2f, 200);
                        GateInput.Mouse(true); float tc = Time.time; int swHere = axe.SwingsFell;
                        while (!Dead30 && axe.Trees.Contains(tree) && !tree.Falling && Time.time - tc < 60f) { Aim30(cam, notch, 1.5f); if (Time.time - tc > 8f && axe.SwingsFell == swHere) break; yield return null; }
                        GateInput.Mouse(false); yield return Seconds(0.3f);
                        if (axe.SwingsFell == swHere) { Say($"  5: 8 s of the left mouse and no strike landed (axe in hand {craft.AxeInHand})"); break; }
                    }
                    { float t = Time.time; while (axe.Trees.Contains(tree) && tree.Falling && Time.time - t < 12f) yield return null; } yield return Seconds(0.8f);
                    var fresh = W.W.Pieces.Where(p => !before.Contains(p)).ToList();
                    Say($"  5: the axe on the tree: {axe.SwingsFell - sw0} strikes in {Time.time - tF:0} s, felled {!axe.Trees.Contains(tree)}; {fresh.Count} pieces ({string.Join(", ", fresh.GroupBy(p => p.Name).Select(x => x.Count() + " " + x.Key))})");
                    yield return Snap55("tree_felled", $"5: after the axe: felled {!axe.Trees.Contains(tree)}");
                    if (inv.Inv.Selected >= 0) { yield return GateInput.Tap(GateInput.Digit(inv.Inv.Selected)); yield return Seconds(0.4f); }
                    int Rank(WoodPiece p) => p.Kind == "log" ? 0 : p.Kind == "stick" ? 1 : p.Kind == "branch" ? 2 : 3;
                    foreach (var p in fresh.OrderBy(Rank).ThenBy(p => Flat(p.Mid - pl.position).magnitude).Take(4))
                    {
                        if (Dead30) break; k30First = true; yield return Take30(p);
                        Say($"  5: F on the felled piece '{p.Name}' ({p.Kind}, {p.Len:0.0} m): taken {took30}; {take30Note}'{W.LastSay}'");
                        if (took30) { piece = p; break; }
                    }
                    yield return Snap55("felled_piece_after_F", $"5: after F on the felled piece: in hands {W.Hands.Count}, dragged {(W.Dragged != null ? W.Dragged.Name : "none")}");
                }
                else if (!Dead30) notDone55.Add($"5 (fell): {(axe ? (axeSlot < 0 ? "the axe is not on the bar" : "the tree was gone") : "the tree is in no axe list: the axe cannot fell it")}");

                // ===== 7. carry it to his place past the nose gap =====
                if (piece != null && !Dead30)
                {
                    var gap = NoseGap55(out string how); Say($"  7: the nose gap: ({gap.x:0.0}, {gap.z:0.0}), {how}");
                    float nearG = 1e9f; bool shot = false; int st0 = stuck30; float t0 = Time.time;
                    System.Func<bool> watch = () => { float d = Flat(pl.position - gap).magnitude; if (d < nearG) nearG = d; if (!shot && d < 1.5f) { shot = true; ScreenCapture.CaptureScreenshot(dir55 + $"{++shots55:00}_carry_at_nose_gap.png"); Say($"  still {shots55:00}_carry_at_nose_gap.png: 7: carrying, {d:0.0} m from the nose gap | {State55()}"); File.AppendAllText(dir55 + "stills.txt", $"{shots55:00}_carry_at_nose_gap.png: 7: carrying at the nose gap | {State55()}\n"); } return false; };
                    yield return Way55(hb, 0.8f, 240f, watch);
                    bool still = W.Dragged == piece || W.Hands.Contains(piece);
                    Say($"  7: with the wood to his place: {(go30Ok ? "there" : "NOT there: " + go30Why)} in {Time.time - t0:0} s, stuck {stuck30 - st0} times, {Flat(hb - pl.position).magnitude:0.0} m off; the wood still his {still}; nearest to the nose gap {nearG:0.0} m; at ({pl.position.x:0.0}, {pl.position.z:0.0})");
                    yield return Snap55("carry_end", $"7: where the carry ended ({(go30Ok ? "at his place" : "held")}), the wood his {still}");
                    if (W.Hands.Count > 0) { yield return GateInput.Tap(Key.Q); yield return Seconds(0.4f); } else if (W.Dragged != null) { yield return GateInput.Tap(Key.Q); yield return Seconds(0.4f); }
                }
                else if (!Dead30) notDone55.Add("7 (carry): no felled piece in his hands");
            }
            if (Dead30) goto end;

            // ===== I and F3 with the test words off (run 1 did not measure what they switch) =====
            {
                Say($"  9b: the test words {OldHud.Tests}; the fire rig's debug shown {W.DebugShown}");
                yield return GateInput.Tap(Key.I); yield return Seconds(0.6f); Say($"  9b: I: the fire rig's debug shown {W.DebugShown}");
                yield return Snap55("key_I", $"9b: after I (debug shown {W.DebugShown})");
                yield return GateInput.Tap(Key.I); yield return Seconds(0.4f);
                yield return GateInput.Tap(Key.F3); yield return Seconds(0.6f); var sr = Object.FindAnyObjectByType<GE.Survival.Snow.SnowRig>(); Say($"  9b: F3: the snow info rows shown {(sr ? sr.InfoRowsShown.ToString() : "?")}");
                yield return Snap55("key_F3", "9b: after F3");
                yield return GateInput.Tap(Key.F3); yield return Seconds(0.4f); Say($"  9b: F3 again: {(sr ? sr.InfoRowsShown.ToString() : "?")}");
            }

            // ===== LAST: the death beside the dead crewman, no key =====
            {
                var crew = CrashWatchSearch.I ? CrashWatchSearch.I.Spots.Where(x => x.Row.model == CrashWatchSettings.FindModel.CrewSlumped || x.Row.model == CrashWatchSettings.FindModel.CrewSide).OrderBy(x => Flat(x.At - hb).magnitude).ToList() : new List<CrashWatchSearch.Spot>();
                Say($"  8b: dead crewmen: {crew.Count}; {string.Join("; ", crew.Select(x => $"({x.At.x:0.0}, {x.At.z:0.0}) {Flat(x.At - hb).magnitude:0.0} m from his place, searched {x.Searched}"))}");
                Vector3 trial = new Vector3(-21.3f, 0f, -159.3f);
                if (crew.Count == 0) notDone55.Add("8b: no dead crewman found");
                else
                {
                    var c = crew.OrderBy(x => Flat(x.At - trial).magnitude).First();
                    yield return Way55(c.At + Flat(pl.position - c.At).normalized * 1.2f, 0.5f, 180f);
                    yield return GateInput.LookAt(cam, c.At + Vector3.up * 0.4f, 1.5f, 200); yield return Seconds(0.5f);
                    Say($"  8b: beside the crewman at ({c.At.x:0.0}, {c.At.z:0.0}), {Flat(c.At - pl.position).magnitude:0.0} m off, the trial's place {Flat(trial - pl.position).magnitude:0.0} m off; {State55()}");
                    yield return Snap55("by_the_crewman", "8b: beside the dead crewman, looking at him, before standing still");
                    Release55(); float t = Time.time, said = Time.time;
                    while (!Dead30 && Time.time - t < 900f) { if (Time.time - said > 60f) { said = Time.time; Nearest30(pl.position, out float bd); Say($"  8b: {Time.time - t:0} s: {State55()}; nearest machine {bd:0} m"); } yield return null; }
                    if (!Dead30) notDone55.Add("8b: he did not die in 15 min beside the crewman");
                }
            }
            end:
            Release55();
            if (Dead30)
            {
                yield return Seconds(0.5f); yield return Snap55("death", $"he died: '{CrashWatchDeath.Line}'; {Flat(pl.position - new Vector3(-21.3f, 0f, -159.3f)).magnitude:0.0} m from the trial's death place");
                yield return Seconds(2.0f); yield return Snap55("death_2s", "2.5 s after the death");
                yield return Seconds(4.0f); yield return Snap55("death_6s", "6.5 s after the death");
            }
            GateInput.End(); Application.logMessageReceived -= Log55;
            foreach (var n in notDone55) Say($"  NOT DONE: {n}");
            Say($"RESULT cw56 seed {(T ? T.Seed : seed)}: done; {shots55} stills; stuck {stuck30} times; {notDone55.Count} parts not done");
            Done(0);
        }
    }
}
