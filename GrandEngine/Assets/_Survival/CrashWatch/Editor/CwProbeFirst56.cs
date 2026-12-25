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
        static bool Cw56tree => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw56tree") >= 0 || Cw58;
        // run 2b (the Lead 12-25): the tree and the carry, a run of its own; warmth and health held at 100 and no machines, FORCED in every row
        static bool Cw58 => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cw58carry") >= 0;
        static float hold58T;
        static void Hold58()
        {
            if (!UnityEditor.EditorApplication.isPlaying) { UnityEditor.EditorApplication.update -= Hold58; return; }
            var cb = cb30 ? cb30 : Object.FindAnyObjectByType<ColdBody>(); if (cb) { cb.Warmth = 100f; cb.Health = 100f; }
            CrashWatchPatrol.ProbeHold = true;
            if (Time.realtimeSinceStartup - hold58T > 0.5f) { hold58T = Time.realtimeSinceStartup; if (CrashWatchPatrol.I && CrashWatchPatrol.I.Swarm != null) CrashWatchPatrol.I.Swarm.Clear(); }
        }
        // what the dragged trunk's line goes through (not the ground, not him, not wood)
        static string Through58(WoodPiece p)
        {
            if (p == null) return "-"; var pl = T.Player.transform; var a = p.A; var b = p.B; var d = b - a; float L = d.magnitude; if (L < 0.05f) return "-";
            var hits = Physics.RaycastAll(a, d / L, L, ~0, QueryTriggerInteraction.Ignore).Concat(Physics.RaycastAll(b, -d / L, L, ~0, QueryTriggerInteraction.Ignore))
                .Where(h => !h.collider.transform.IsChildOf(pl) && !h.collider.name.EndsWith(" ground") && !h.collider.name.StartsWith("Chunk"))
                .Select(h => $"{(h.collider.transform.parent ? h.collider.transform.parent.name + "/" : "")}{h.collider.name}").Distinct().Take(6).ToList();
            return hits.Count == 0 ? "nothing" : string.Join(" | ", hits);
        }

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

        // near the hull: anything with a name like a tree or a pole within 80 m that is in no tree list (the dark poles in the stills)
        static void Poles56(Vector3 hb, List<WoodAxe.Standing> trees)
        {
            var near = new List<string>(); var seen = new HashSet<string>();
            foreach (var mr in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
            {
                var nm = mr.gameObject.name.ToLowerInvariant(); if (!(nm.Contains("tree") || nm.Contains("snag") || nm.Contains("pole") || nm.Contains("trunk") || nm.Contains("dead") || nm.Contains("stump") || nm.Contains("mast"))) continue;
                float d = Flat(mr.bounds.center - hb).magnitude; if (d > 80f) continue;
                bool listed = trees.Any(t => t.Go && (mr.transform.IsChildOf(t.Go.transform) || t.Go.transform.IsChildOf(mr.transform)));
                string key = $"{mr.gameObject.name}@{mr.bounds.center.x:0},{mr.bounds.center.z:0}"; if (!seen.Add(key)) continue;
                near.Add($"'{mr.gameObject.name}' {d:0} m at ({mr.bounds.center.x:0.0}, {mr.bounds.center.z:0.0}), {mr.bounds.size.y:0.0} m high, in a tree list {listed}");
            }
            Say($"  5: tree-like things within 80 m of his hull place: {near.Count}"); foreach (var x in near.OrderBy(x => x).Take(25)) Say($"     {x}");
        }

        static string Fire56(Vector3 fire, Vector3 me)
        {
            int n = 0, burn = 0; float kw = 0f; foreach (var p in W.W.Pieces) { if (p == null || Flat(p.Mid - fire).magnitude > 1.5f) continue; n++; if (p.AnyBurning) burn++; foreach (var sg in p.S) kw += sg.Kw; }
            return $"the hull fire: {n} pieces within 1.5 m, {burn} burning, {kw:0.0} kW; felt here {W.W.FeltC(me):0} C, his felt {cb30.FeltNow:0}, {Flat(me - fire).magnitude:0.0} m from it";
        }
        static IEnumerator Run56()
        {
            Application.logMessageReceived += Log55; Application.logMessageReceived -= Black57; Application.logMessageReceived += Black57; blackN57 = -1; notDone55.Clear(); shots55 = 0; fails22 = 0; stuck30 = 0; walked30 = 0f; runWay55 = false;
            dir55 = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/office/first-ten-2/stills/")); Directory.CreateDirectory(dir55); shots55 = Cw58 ? 300 : Cw56tree ? 200 : 100;   // run 2: one folder; cw55 01.., cw56 101.., the tree life 201..
            yield return Up6(); yield return Settle55(240f);
            { float t = Time.time; while ((CrashWatchSleepers.Made.Count == 0 || !CrashWatchRig.I.AxeLaid) && Time.time - t < 120f) yield return null; }
            if (CrashWatchRig.I == null || T == null || cb30 == null) { Say("the world did not come up"); Done(2); yield break; }
            if (Cw58)
            {
                sayPre = "[FORCED: warmth+health 100, no machines] "; hold58T = 0f; UnityEditor.EditorApplication.update -= Hold58; UnityEditor.EditorApplication.update += Hold58;
                Say("=== OFFICE-FIRST-TEN-2 the tree and the carry, a run of its own: FORCED, his warmth and health held at 100 every frame and the machines taken away; it tests the tree and the way, nothing else ===");
            }
            Say($"=== OFFICE-FIRST-TEN-1 new steps, TRIAL on seed {T.Seed}: scripted input events, NOT a hand play; nothing forced ===");
            Say($"  start: hour switch {CrashWatchRig.DayStartHour}, patrol held {CrashWatchPatrol.ProbeOff}, rifle forced in hand {CrashWatchPatrol.ProbeRifleInHand}, maze kept {CrashWatchRig.ProbeKeepMaze}");
            GateInput.Begin(); yield return Seconds(1.0f); yield return GateInput.Click(); yield return Seconds(0.5f);
            Object trL = T; int nL = CrashWatchRestart.Count; bool Dn() => Dead30 || T != trL || !cb30 || CrashWatchRestart.Count != nL;
            bool d3 = false, d4 = false, d9 = false, d5 = false, d8 = false; int lives = 0; bool treeTried = false, treeDied = false, treeStraight = false, inTree = false;
            CrashWatchRig r = null; Transform pl = null; GE.Survival.Core.FollowCamera cam = null; CrashWatchPatrol pat = null; LoopInventory inv = null; LoopCraft craft = null; Vector3 hb = default, fire = default;

            life:
            trL = T; nL = CrashWatchRestart.Count;
            r = CrashWatchRig.I; pl = T.Player.transform; cam = T.Camera; pat = CrashWatchPatrol.I; inv = Object.FindAnyObjectByType<LoopInventory>(); craft = Object.FindAnyObjectByType<LoopCraft>(); hb = r.HullBodyAt; fire = r.HullFireAt;
            Say($"  life {lives + 1}: {State55()}");
            if (lives == 0)
            {
                var all = AllTrees56(out string how); Say($"  trees: {how}");
                foreach (var t in all.Where(t => t.Go).OrderBy(t => Flat(t.At - hb).magnitude).Take(5))
                    Say($"    a tree {Flat(t.At - hb).magnitude:0} m from his hull place, {Flat(t.At - pl.position).magnitude:0} m from him: {t.ButtCm:0} cm, {t.H:0.0} m tall, burnt {t.Burnt}, '{t.Go.name}', in an axe list {AxeOf56(t) != null}");
                Poles56(hb, all);
            }

            // ===== to the hull; the rifle; 3. the pack =====
            if ((treeStraight || Cw56tree) && !d5) goto tree;
            if (!d3 || !d4)
            {
                yield return Way55(hb, 0.8f, 180f); Say($"  to the hull place: {(go30Ok ? "there" : "NOT there: " + go30Why)}; {State55()}"); if (Dn()) goto died;
                for (int k = 0; k < 4 && pat.RifleLies && !pat.HasRifle && !Dn(); k++)
                {
                    var ra = pat.RifleAt; var by = ra + Quaternion.Euler(0f, k * 90f, 0f) * Flat(hb - ra).normalized * 0.8f;
                    yield return GoF55(by, 0.35f, 20f); yield return GateInput.LookAt(cam, ra + Vector3.up * 0.06f, 1.5f, 200); yield return Seconds(0.3f);
                    yield return GateInput.Tap(Key.F); yield return Seconds(0.6f); Say($"  the rifle, try {k + 1}: has it {pat.HasRifle}; '{W.LastSay}'");
                }
                if (Dn()) goto died;
            }
            if (!d3)
            {
                yield return Snap55("before_tab", $"3: before Tab: the pack shown {inv.PackShown}");
                yield return GateInput.Tap(Key.Tab); yield return Seconds(0.8f);
                Say($"  3: Tab: the pack shown {inv.PackShown}, cursor {Cursor.lockState} visible {Cursor.visible}; the bar: {string.Join(", ", Enumerable.Range(0, inv.Inv.BarSlots).Where(i => !inv.Inv.Slots[i].Empty).Select(i => $"{i + 1} {inv.Inv.Slots[i].Id} x{inv.Inv.Slots[i].Count}"))}; total {inv.Inv.Total}");
                yield return Snap55("pack_open", $"3: the pack open after Tab (shown {inv.PackShown})");
                yield return GateInput.Tap(Key.Tab); yield return Seconds(0.6f); Say($"  3: Tab again: the pack shown {inv.PackShown}, cursor {Cursor.lockState}");
                yield return Snap55("pack_closed", $"3: Tab again (shown {inv.PackShown})");
                if (Cursor.lockState != CursorLockMode.Locked) { yield return GateInput.Click(); yield return Seconds(0.3f); }
                d3 = true;
            }

            // ===== 4. kindling and a stick into the pack, fed to the hull fire from the bar =====
            if (!d4)
            {
                WoodPiece Near(string kind) => W.W.Pieces.Where(p => p != null && p.Kind == kind && !p.Held && !p.AnyHot).OrderBy(p => Flat(p.Mid - pl.position).magnitude).FirstOrDefault();
                foreach (var kind in new[] { "twig", "stick" })
                {
                    if (Dn()) break; var p = Near(kind); if (p == null) { Say($"  4: no {kind} lies anywhere"); continue; }
                    Say($"  4: the nearest {kind}: '{p.Name}', {Flat(p.Mid - pl.position).magnitude:0} m away"); int tot0 = inv.Inv.Total;
                    for (int k = 0; k < 4 && !Dn(); k++)
                    {
                        var side = Quaternion.Euler(0f, k * 90f, 0f) * Flat(pl.position - p.Mid).normalized; if (side.sqrMagnitude < 0.01f) side = Vector3.forward;
                        yield return Way55(p.Mid + side * 0.7f, 0.35f, 120f); yield return GateInput.LookAt(cam, p.Mid, 0.8f, 200); yield return Seconds(0.3f);
                        if (W.Aimed == p) break; Say($"  4: from side {k + 1} the crosshair is on '{(W.Aimed != null ? W.Aimed.Name : "nothing")}', not the {kind}");
                    }
                    Say($"  4: aimed before F: '{(W.Aimed != null ? W.Aimed.Name + " (" + W.Aimed.Kind + ")" : "nothing")}', the one meant {(W.Aimed == p ? "yes" : "NO")}");
                    yield return GateInput.Tap(Key.F); yield return Seconds(0.6f);
                    Say($"  4: F on the {kind}: the pack {tot0} to {inv.Inv.Total}, the one meant held now {p.Held}; '{W.LastSay}'");
                    if (W.Hands.Count > 0) { yield return GateInput.Tap(Key.Q); yield return Seconds(0.3f); }
                }
                if (Dn()) goto died;
                yield return Way55(fire + Flat(hb - fire).normalized * 1.0f, 0.5f, 180f); Say($"  4: back at the hull fire: {(go30Ok ? "there" : "NOT there: " + go30Why)}; {State55()}"); if (Dn()) goto died;
                yield return GateInput.LookAt(cam, fire, 1.5f, 200); yield return Seconds(0.8f);
                Say($"  4: the words before feeding: aimed '{(W.Aimed != null ? W.Aimed.Name : "nothing")}', '{W.LastSay}', the crash line '{r.CatchSaid}'");
                yield return Snap55("fire_before_feed", "4: the crosshair on the hull fire before feeding");
                foreach (var kind in new[] { "twig", "stick" })
                {
                    if (Dn()) break; int slot = -1;
                    for (int i = 0; i < inv.Inv.BarSlots; i++) { var sl = inv.Inv.Slots[i]; if (!sl.Empty && sl.Things[sl.Count - 1] is WoodPiece wp && wp.Kind == kind) slot = i; }
                    if (slot < 0) { notDone55.Add($"4: no {kind} on the bar to feed"); continue; }
                    int fed0 = r.FeedsLaid, tot0 = inv.Inv.Total;
                    if (inv.Inv.Selected == slot) { yield return GateInput.Tap(GateInput.Digit(slot)); yield return Seconds(0.4f); }
                    yield return GateInput.Tap(GateInput.Digit(slot)); { float t = Time.time; while (W.Hands.Count == 0 && Time.time - t < 2f) yield return null; }
                    yield return GateInput.LookAt(cam, fire + Vector3.up * 0.08f, 1.0f, 200); yield return Seconds(0.4f);
                    Say($"  4: place {slot + 1} ({kind}): in his hands {W.Hands.Count} ('{(W.Hands.Count > 0 ? W.Hands[0].Name : "-")}'); '{W.LastSay}'");
                    yield return Snap55($"feed_{kind}_in_hand", $"4: the {kind} from the bar in his hands, the crosshair on the fire");
                    yield return GateInput.Tap(Key.Q); yield return Seconds(1.5f);
                    Say($"  4: Q with the {kind}: laid on the fire {r.FeedsLaid > fed0} (feeds {fed0} to {r.FeedsLaid}), in hands {W.Hands.Count}, the pack {tot0} to {inv.Inv.Total}; '{W.LastSay}', the crash line '{r.CatchSaid}'");
                    yield return Snap55($"feed_{kind}_after_Q", $"4: after Q with the {kind}: the words");
                    yield return Seconds(4f); yield return Snap55($"feed_{kind}_5s", $"4: 5 s after feeding the {kind}");
                }
                if (inv.Inv.Selected >= 0) { yield return GateInput.Tap(GateInput.Digit(inv.Inv.Selected)); yield return Seconds(0.3f); }
                if (Dn()) goto died; d4 = true;
            }

            // ===== 9b. I and F3 (run 1 did not measure what they switch) =====
            if (!d9)
            {
                Say($"  9b: the test words {OldHud.Tests}; the fire rig's debug shown {W.DebugShown}");
                yield return GateInput.Tap(Key.I); yield return Seconds(0.6f); Say($"  9b: I: the fire rig's debug shown {W.DebugShown}");
                yield return Snap55("key_I", $"9b: after I (debug shown {W.DebugShown})");
                yield return GateInput.Tap(Key.I); yield return Seconds(0.4f);
                var sr = Object.FindAnyObjectByType<GE.Survival.Snow.SnowRig>();
                yield return GateInput.Tap(Key.F3); yield return Seconds(0.6f); Say($"  9b: F3: the snow info rows shown {(sr ? sr.InfoRowsShown.ToString() : "?")}");
                yield return Snap55("key_F3", "9b: after F3");
                yield return GateInput.Tap(Key.F3); yield return Seconds(0.4f); Say($"  9b: F3 again: {(sr ? sr.InfoRowsShown.ToString() : "?")}");
                d9 = true;
            }

            // ===== 5 + 7. the nearest tree: crosshair, F, fell, F on a piece, carry it home past the nose gap (one try only) =====
            tree:
            if (!d5 && (!treeTried || treeStraight))
            {
                if (treeStraight) Say("  5: this life goes straight from the start to the tree (the Lead: the last life froze on the way)");
                treeTried = true; inTree = true;
                var tree = AllTrees56(out _).Where(t => t.Go && !t.Falling).OrderBy(t => Flat(t.At - hb).magnitude).FirstOrDefault();
                if (tree == null) { notDone55.Add("5: no standing tree in any list"); goto crew; }
                var axe = AxeOf56(tree); float far = Flat(tree.At - hb).magnitude;
                Say($"  5: the nearest standing tree: {far:0} m from his hull place{(far > 80f ? " (NONE within 80 m)" : "")}, {tree.ButtCm:0} cm, '{tree.Go.name}', axe list {(axe ? "yes" : "NO")}");
                if (!r.AxeTaken)
                    for (int k = 0; k < 3 && !r.AxeTaken && !Dn(); k++)
                    { var by = r.AxeAt + Quaternion.Euler(0f, k * 120f, 0f) * Flat(pl.position - r.AxeAt).normalized * 1.0f; yield return Way55(by, 0.4f, 120f); yield return GateInput.LookAt(cam, r.AxeAt + Vector3.up * 0.1f, 1.5f, 200); yield return GateInput.Tap(Key.F); yield return Seconds(0.5f); }
                Say($"  5: the axe taken {r.AxeTaken}"); if (Dn()) goto died;
                // warm at the hull fire before the long walk, no key (as a player would)
                if (!treeStraight && !Cw56tree)   // run 2: the tree life goes from the wake spot straight there (the axe first), no warming
                {
                    yield return Way55(fire + Flat(hb - fire).normalized * 1.0f, 0.6f, 120f);
                    float t = Time.time, ts = -99f; while (!Dn() && Time.time - t < 120f && cb30.Warmth < 95f) { if (Time.time - ts > 20f) { ts = Time.time; Say($"  5: warming {Time.time - t:0} s: {Fire56(fire, pl.position)}; {State55()}"); } yield return null; }
                    Say($"  5: warmed at the hull fire {Time.time - t:0} s: {Fire56(fire, pl.position)}; {State55()}");
                }
                if (Dn()) goto died;
                var near = tree.At + Flat(pl.position - tree.At).normalized * 1.3f; float tw = Time.time, said = Time.time; var lastAt = pl.position;
                System.Func<bool> prog = () => { if (Time.time - said > 15f) { said = Time.time; Say($"  5: walking {Time.time - tw:0} s: {Flat(tree.At - pl.position).magnitude:0} m from the tree, {Flat(pl.position - lastAt).magnitude / 15f:0.0} m/s over 15 s; {State55()}"); lastAt = pl.position; } return false; };
                runWay55 = true; yield return Way55(near, 0.6f, 300f, prog); runWay55 = false; GateInput.Hold(Key.LeftShift, false);
                Say($"  5: at the tree: {(go30Ok ? "there" : "NOT there: " + go30Why)} in {Time.time - tw:0} s, {Flat(tree.At - pl.position).magnitude:0.0} m off; {State55()}");
                if (Dn()) { treeDied = true; goto died; } if (!go30Ok) { notDone55.Add($"5: did not reach the tree ({go30Why})"); goto crew; }
                yield return GateInput.LookAt(cam, tree.At + Vector3.up * 0.8f, 1.2f, 200); yield return Seconds(0.5f);
                Say($"  5: the crosshair on the tree: aimed '{(W.Aimed != null ? W.Aimed.Name : "nothing")}', the axe on it '{(axe && axe.OnTree != null ? axe.OnTree.Go.name : "none")}'; '{W.LastSay}'");
                yield return Snap55("tree_aimed", "5: the crosshair on the nearest standing tree");
                { int tot0 = inv.Inv.Total; yield return GateInput.Tap(Key.F); yield return Seconds(0.8f);
                  Say($"  5: F on the standing tree: still standing {tree.Go && !tree.Falling}, pack {tot0} to {inv.Inv.Total}, in hands {W.Hands.Count}, dragged {(W.Dragged != null ? W.Dragged.Name : "none")}; '{W.LastSay}'");
                  yield return Snap55("tree_after_F", "5: after F on the standing tree");
                  if (W.Dragged != null || W.Hands.Count > 0) { yield return GateInput.Tap(Key.Q); yield return Seconds(0.4f); } }
                int axeSlot = -1; for (int i = 0; i < inv.Inv.BarSlots; i++) if (inv.Inv.Slots[i].Id == "axe") axeSlot = i;
                WoodPiece piece = null;
                if (!axe || axeSlot < 0) { notDone55.Add($"5 (fell): {(axe ? "the axe is not on the bar" : "the tree is in no axe list")}"); goto crew; }
                {
                    var before = new HashSet<WoodPiece>(W.W.Pieces); float tF = Time.time; int sw0 = axe.SwingsFell;
                    while (!Dn() && Time.time - tF < 180f && axe.Trees.Contains(tree) && !tree.Falling)
                    {
                        yield return GoF55(tree.At, 1.7f, 60f); if (!go30Ok) break;
                        if (!craft.AxeInHand) { yield return GateInput.Tap(GateInput.Digit(axeSlot)); float t = Time.time; while (!craft.AxeInHand && Time.time - t < 2f) yield return null; }
                        var notch = tree.At + Vector3.up * 0.5f; yield return GateInput.LookAt(cam, notch, 1.2f, 200);
                        GateInput.Mouse(true); float tc = Time.time; int swHere = axe.SwingsFell;
                        while (!Dn() && axe.Trees.Contains(tree) && !tree.Falling && Time.time - tc < 60f) { Aim30(cam, notch, 1.5f); if (Time.time - tc > 8f && axe.SwingsFell == swHere) break; yield return null; }
                        GateInput.Mouse(false); yield return Seconds(0.3f);
                        if (axe.SwingsFell == swHere) { Say($"  5: 8 s of the left mouse and no strike landed (axe in hand {craft.AxeInHand})"); break; }
                    }
                    { float t = Time.time; while (axe.Trees.Contains(tree) && tree.Falling && Time.time - t < 12f) yield return null; } yield return Seconds(0.8f);
                    var fresh = W.W.Pieces.Where(p => !before.Contains(p)).ToList();
                    Say($"  5: the axe on the tree: {axe.SwingsFell - sw0} strikes in {Time.time - tF:0} s, felled {!axe.Trees.Contains(tree)}; {fresh.Count} pieces ({string.Join(", ", fresh.GroupBy(p => p.Name).Select(x => x.Count() + " " + x.Key))}); {State55()}");
                    yield return Snap55("tree_felled", $"5: after the axe: felled {!axe.Trees.Contains(tree)}");
                    if (Dn()) goto died;
                    if (inv.Inv.Selected >= 0) { yield return GateInput.Tap(GateInput.Digit(inv.Inv.Selected)); yield return Seconds(0.4f); }
                    int Rank(WoodPiece p) => p.Kind == "log" ? 0 : p.Kind == "stick" ? 1 : p.Kind == "branch" ? 2 : 3;
                    foreach (var p in fresh.OrderBy(Rank).ThenBy(p => Flat(p.Mid - pl.position).magnitude).Take(4))
                    {
                        if (Dn()) break;
                        if (p.Kind == "log")
                        {   // the Lead: stand 0.5 to 0.8 m from the near end; a loose piece under the crosshair goes into the pack first; aim along its first half metre
                            var end = Flat(p.A - pl.position).magnitude < Flat(p.B - pl.position).magnitude ? p.A : p.B; var axis = (end - p.Mid); axis.y = 0f; axis.Normalize();
                            var stand = end + axis * 0.65f; yield return GoF55(new Vector3(stand.x, end.y, stand.z), 0.15f, 30f);
                            Say($"  5: the trunk '{p.Name}' {p.Len:0.0} m, {p.Kg:0} kg, ends ({p.A.x:0.00}, {p.A.y:0.00}, {p.A.z:0.00}) and ({p.B.x:0.00}, {p.B.y:0.00}, {p.B.z:0.00}); he stands {Flat(end - pl.position).magnitude:0.00} m from its near end (flat), {Vector3.Distance(end, pl.position):0.00} m in 3D from his feet");
                            took30 = false; int loose = 0;
                            foreach (float m in new[] { 0.05f, 0.2f, 0.35f, 0.5f })
                            {
                                for (int k = 0; k < 4 && !took30 && !Dn(); k++)
                                {
                                    var at = end + (p.Mid - end).normalized * m; yield return GateInput.LookAt(cam, at, 0.8f, 200); yield return Seconds(0.3f);
                                    var aim = W.Aimed;
                                    if (aim == p)
                                    {
                                        if (m == 0.05f || loose > 0) yield return Snap55("trunk_end_aimed", $"5: the crosshair on the trunk, {m:0.00} m in from its end");
                                        yield return GateInput.Tap(Key.F); yield return Seconds(0.8f); took30 = W.Dragged == p || W.Hands.Contains(p);
                                        Say($"  5: the crosshair on the trunk {m:0.00} m in from its end: F: his now {took30} (dragged {(W.Dragged != null ? W.Dragged.Name : "none")}, in hands {W.Hands.Count}); '{W.LastSay}'");
                                        break;
                                    }
                                    if (aim != null && aim.Kind != "log")
                                    {
                                        int t0 = inv.Inv.Total; string nm = aim.Name; yield return GateInput.Tap(Key.F); yield return Seconds(0.6f); loose++;
                                        Say($"  5: {m:0.00} m in from the end, a loose '{nm}' was under the crosshair: F took it, pack {t0} to {inv.Inv.Total}, in hands {W.Hands.Count}; '{W.LastSay}'; aiming again");
                                        if (W.Hands.Count > 0 && W.Dragged == null) { yield return GateInput.Tap(Key.Q); yield return Seconds(0.4f); }
                                        continue;
                                    }
                                    Say($"  5: {m:0.00} m in from the end, the crosshair on '{(aim != null ? aim.Name : "nothing")}'; '{W.LastSay}'"); break;
                                }
                                if (took30 || Dn()) break;
                            }
                            if (took30)
                            {   // by which end: walk 2 m away and see which end came with his hand
                                var a0 = p.A; var b0 = p.B; yield return Snap55("trunk_taken", "5: after F on the trunk");
                                Say($"  5: he drags it by the end {(Flat(p.A - pl.position).magnitude < Flat(p.B - pl.position).magnitude ? "A" : "B")}, the near end at the start {(end == p.A || Flat(end - a0).magnitude < Flat(end - b0).magnitude ? "A" : "B")}; the trunk's line goes through: {Through58(p)}");
                                piece = p; break;
                            }
                            if (Cw58) { Say("  5: the trunk was NOT taken from its end"); break; }   // never Take30 for a log
                            continue;
                        }
                        k30First = true; yield return Take30(p);
                        Say($"  5: F on the felled piece '{p.Name}' ({p.Kind}, {p.Len:0.0} m): taken {took30}; {take30Note}'{W.LastSay}'");
                        if (took30) { piece = p; break; }
                    }
                    yield return Snap55("felled_piece_after_F", $"5: after F on the felled piece: in hands {W.Hands.Count}, dragged {(W.Dragged != null ? W.Dragged.Name : "none")}");
                }
                inTree = false; treeStraight = false; treeDied = false;
                if (Dn()) goto died; if (piece == null) { notDone55.Add("7 (carry): no felled piece taken"); goto crew; }
                {
                    var gap = NoseGap55(out string how); if (Cw58) { gap = new Vector3(-23.2f, gap.y, -151.6f); how = "the pinch the director sticks at (the Lead's point)"; } Say($"  7: the nose gap: ({gap.x:0.0}, {gap.z:0.0}), {how}");
                    float nearG = 1e9f; bool shot = false; int st0 = stuck30; float t0 = Time.time; said = Time.time; tw = Time.time; lastAt = pl.position;
                    int st58 = stuck30; var thr58 = new HashSet<string>(); float thrT = 0f; int pinch58 = 0;
                    System.Func<bool> watch = () => { if (Cw58) { if (Time.time - thrT > 1f) { thrT = Time.time; var th = Through58(piece); if (th != "nothing" && th != "-") foreach (var x in th.Split('|')) thr58.Add(x.Trim()); } if (stuck30 != st58) { st58 = stuck30; if (Flat(pl.position - gap).magnitude < 3f) pinch58++; Say($"  7: HELD ({stuck30 - st0}) with the trunk at ({pl.position.x:0.0}, {pl.position.z:0.0}): the trunk still his {W.Dragged == piece}, its far end ({(Flat(piece.A - pl.position).magnitude > Flat(piece.B - pl.position).magnitude ? piece.A : piece.B).x:0.0}, {(Flat(piece.A - pl.position).magnitude > Flat(piece.B - pl.position).magnitude ? piece.A : piece.B).z:0.0}), its line goes through: {Through58(piece)}; drag share {W.DragShareNow:0.00}"); } } prog(); float d = Flat(pl.position - gap).magnitude; if (d < nearG) nearG = d; if (!shot && d < 1.5f) { shot = true; ScreenCapture.CaptureScreenshot(dir55 + $"{++shots55:00}_carry_at_nose_gap.png"); Say($"  still {shots55:00}_carry_at_nose_gap.png: 7: carrying, {d:0.0} m from the nose gap | {State55()}"); File.AppendAllText(dir55 + "stills.txt", $"{shots55:00}_carry_at_nose_gap.png: 7: carrying at the nose gap | {State55()}\n"); } return false; };
                    bool route58 = false;
                    if (Cw58)
                    {   // run 3 (the Lead): the scan, the walk without the trunk, then the carry through the nearest open row
                        var mb58 = pl.GetComponent<GE.Survival.Move.MoveBody>(); var cc58 = pl.GetComponent<CharacterController>();
                        float cap58 = mb58 && mb58.Settings ? mb58.Settings.slope.walkCapDeg : 50f; if (cap58 <= 1f) cap58 = 50f;
                        var open58 = Scan58(r, pl, cap58);
                        // stops on ground under the cap: what touches him and what the trunk's line goes through (once per 4 s)
                        Vector3 sAt = pl.position; float sT = Time.time, sSaid = -9f; int stops58 = 0, pinchStops58 = 0;
                        System.Func<bool> watch58 = () => { watch(); if (Time.time - sT >= 2f) { float mv = Flat(pl.position - sAt).magnitude; if (mv < 0.3f && Time.time - sSaid > 4f && (!mb58 || mb58.SlopeDeg < cap58)) { sSaid = Time.time; stops58++; if (Flat(pl.position - gap).magnitude < 3f) pinchStops58++; Say($"  7: STOPPED (under 0.3 m in 2 s) at ({pl.position.x:0.0}, {pl.position.z:0.0}) on ground of {(mb58 ? mb58.SlopeDeg : -1f):0.0} deg ({(mb58 ? mb58.Kind.ToString() : "-")}), refused {(mb58 && mb58.Refused)}: touching him: {Touch42(pl, cc58)}; the trunk's line goes through: {Through58(piece)}; the trunk still his {W.Dragged == piece}"); } sAt = pl.position; sT = Time.time; } return false; };
                        // to (25, -145) by the walk-out points, the trunk dragged
                        foreach (var pq0 in new[] { new Vector3(90.8f, 0f, -137.5f), new Vector3(63.7f, 0f, -140.5f), new Vector3(25f, 0f, -145f) })
                        {
                            if (Dn()) break; var pq = pq0; pq.y = pl.position.y; yield return GoF55(pq, 1.0f, 90f, false, watch58);
                            Say($"  7: point ({pq.x:0.0}, {pq.z:0.0}): {(go30Ok ? "there" : "NOT there")}, at ({pl.position.x:0.0}, {pl.position.z:0.0}); the trunk still his {W.Dragged == piece}");
                        }
                        // let go of the trunk (F), the still at (23, -145) looking west
                        if (W.Dragged == piece) { yield return GateInput.Tap(Key.Q); yield return Seconds(0.6f); }
                        Say($"  7b: Q to let go (the game's own words: 'Q lets the tree go'; the take line says 'F let go'): dragged now {(W.Dragged != null ? W.Dragged.Name : "none")}; '{W.LastSay}'; the trunk lies ({piece.A.x:0.0}, {piece.A.z:0.0}) to ({piece.B.x:0.0}, {piece.B.z:0.0})");
                        yield return GoF55(new Vector3(23f, pl.position.y, -145f), 0.3f, 20f);
                        yield return GateInput.LookAt(cam, pl.position + Vector3.left * 12f + Vector3.up * 1.6f, 1.0f, 200); yield return Seconds(0.5f);
                        yield return Snap55("face_from_23_-145_west", $"7a: from ({pl.position.x:0.0}, {pl.position.z:0.0}) looking west at the face, his own camera, dragged {(W.Dragged != null ? W.Dragged.Name : "nothing")}");
                        // 2: without the trunk, from (25, -145) west for 20 s
                        yield return GoF55(new Vector3(25f, pl.position.y, -145f), 0.3f, 20f);
                        yield return Bare58(pl, 20f, open58.Count == 0 ? "the bare-hand climb (no open row)" : "without the trunk");
                        if (open58.Count == 0) { Say("  7: NO OPEN ROW in y -100..-200: the way back from the nearest tree needs a climb; no more routes tried (the Lead)"); }
                        else
                        {
                            if (bareUp58) { var back = new Vector3(26f, pl.position.y, -145f); yield return GoF55(back, 0.8f, 40f); Say($"  7: back down east to the trunk: at ({pl.position.x:0.0}, {pl.position.z:0.0})"); }
                            yield return TakeEnd58(piece, pl, cam, inv);
                            if (W.Dragged == piece)
                            {
                                float row = open58.OrderBy(z => Mathf.Abs(z - (-145f))).First(); route58 = true;
                                Say($"  7c: the carry through the nearest open row y {row:0}, then (-2.9, -148.8), (-20.7, -149.1), the pinch (-23.2, -151.6), his place ({hb.x:0.0}, {hb.z:0.0})");
                                var pts = new[] { new Vector3(28f, 0f, row), new Vector3(12f, 0f, row), new Vector3(-2.9f, 0f, -148.8f), new Vector3(-20.7f, 0f, -149.1f), new Vector3(-23.2f, 0f, -151.6f) };
                                for (int q = 0; q < pts.Length && !Dn(); q++)
                                {
                                    var pq = pts[q]; pq.y = pl.position.y; yield return GoF55(pq, q == pts.Length - 1 ? 0.8f : 1.2f, 120f, false, watch58);
                                    Say($"  7c: point {q + 1} of {pts.Length} ({pq.x:0.0}, {pq.z:0.0}): {(go30Ok ? "there" : "NOT there")}, {Flat(pq - pl.position).magnitude:0.0} m off, at ({pl.position.x:0.0}, {pl.position.z:0.0}); the trunk still his {W.Dragged == piece}");
                                    if (!go30Ok) break;
                                }
                                if (go30Ok) yield return GoF55(hb, 0.8f, 60f, false, watch58);
                                if (!go30Ok && !Dn())
                                {
                                    var p0 = pl.position; GateInput.Hold(Key.S, true); yield return Seconds(1.5f); GateInput.Hold(Key.S, false); yield return Seconds(0.3f);
                                    Say($"  7c: held: S for 1.5 s moved him {Flat(pl.position - p0).magnitude:0.00} m, the trunk still his {W.Dragged == piece}");
                                }
                            }
                            else Say("  7c: the trunk was NOT taken again; no carry");
                        }
                        Say($"  7c: stops on ground under the cap: {stops58}; of them within 3 m of the pinch (-23.2, -151.6): {pinchStops58}");
                    }
                    if (!Cw58) yield return Way55(hb, 0.8f, 300f, watch);
                    if (Cw58) Say($"  7: stops (HELD) within 3 m of the pinch (-23.2, -151.6): {pinch58} of {stuck30 - st0}");
                    if (Cw58) Say($"  7: all that the trunk's line went through on the way (sampled each second): {(thr58.Count == 0 ? "nothing" : string.Join(" | ", thr58.Take(12)))}");
                    bool still = W.Dragged == piece || W.Hands.Contains(piece);
                    Say($"  7: with the wood to his place: {(go30Ok ? "there" : "NOT there: " + go30Why)} in {Time.time - t0:0} s, stuck {stuck30 - st0} times, {Flat(hb - pl.position).magnitude:0.0} m off; the wood still his {still}; nearest to the nose gap {nearG:0.0} m; at ({pl.position.x:0.0}, {pl.position.z:0.0})");
                    yield return Snap55("carry_end", $"7: where the carry ended ({(go30Ok ? "at his place" : "held")}), the wood his {still}");
                    if (W.Hands.Count > 0 || W.Dragged != null) { yield return GateInput.Tap(Key.Q); yield return Seconds(0.4f); }
                    if (Dn()) goto died; d5 = true;
                }
            }

            // ===== LAST: the death beside the dead crewman, no key =====
            crew:
            treeStraight = false; treeDied = false;
            if (Cw56tree) goto end;   // run 2: the tree and the carry in a life of their own, from the wake spot straight there
            if (Dn()) goto died;
            {
                var crew = CrashWatchSearch.I ? CrashWatchSearch.I.Spots.Where(x => x.Row.model == CrashWatchSettings.FindModel.CrewSlumped || x.Row.model == CrashWatchSettings.FindModel.CrewSide).OrderBy(x => Flat(x.At - hb).magnitude).ToList() : new List<CrashWatchSearch.Spot>();
                Say($"  8b: dead crewmen: {crew.Count}; {string.Join("; ", crew.Select(x => $"({x.At.x:0.0}, {x.At.z:0.0}) {Flat(x.At - hb).magnitude:0.0} m from his place, searched {x.Searched}"))}");
                Vector3 trial = new Vector3(-21.3f, 0f, -159.3f);
                if (crew.Count == 0) { notDone55.Add("8b: no dead crewman found"); goto end; }
                var c = crew.OrderBy(x => Flat(x.At - trial).magnitude).First();
                yield return Way55(c.At + Flat(pl.position - c.At).normalized * 1.2f, 0.5f, 180f); if (Dn()) goto died;
                yield return GateInput.LookAt(cam, c.At + Vector3.up * 0.4f, 1.5f, 200); yield return Seconds(0.5f);
                Say($"  8b: beside the crewman at ({c.At.x:0.0}, {c.At.z:0.0}), {Flat(c.At - pl.position).magnitude:0.0} m off, the trial's place {Flat(trial - pl.position).magnitude:0.0} m off; {State55()}");
                yield return Snap55("by_the_crewman", "8b: beside the dead crewman, looking at him, before standing still");
                Release55(); float t = Time.time, said = Time.time;
                while (!Dn() && Time.time - t < 900f) { if (Time.time - said > 60f) { said = Time.time; Nearest30(pl.position, out float bd); Say($"  8b: {Time.time - t:0} s: {State55()}; nearest machine {bd:0} m"); } yield return null; }
                if (!Dn()) { notDone55.Add("8b: he did not die in 15 min beside the crewman"); goto end; }
                d8 = true;
                Say($"  8b: he died beside the crewman: '{CrashWatchDeath.Line}'; {Flat(pl.position - c.At).magnitude:0.0} m from him");
                yield return Seconds(0.5f); yield return Snap55("crew_death", "8b: the death beside the crewman: does the F hint stay up");
                yield return Seconds(2.0f); yield return Snap55("crew_death_2s", "8b: 2.5 s after");
                yield return Seconds(4.0f); yield return Snap55("crew_death_6s", "8b: 6.5 s after");
                goto end;
            }

            // a death before the end: its stills, the restart by itself, then the next life goes on from the first step not done
            died:
            Release55(); runWay55 = false;
            if (lives < 3)
            {
                int n0 = nL; float tD = Time.realtimeSinceStartup; var tr0 = trL;
                Say($"  he died (life {lives + 1}): '{CrashWatchDeath.Line}'; {State55()}");
                yield return Seconds(0.5f); yield return Snap55($"death_{lives + 1}", $"he died (life {lives + 1}): '{CrashWatchDeath.Line}'");
                yield return Back55($"restart_{lives + 1}", tD, n0, tr0); lives++; yield return GateInput.Click(); yield return Seconds(0.5f); if (treeDied) treeStraight = true; goto life;
            }
            notDone55.Add("he died 3 times: the steps not done by then were not done");

            end:
            Release55(); GateInput.End(); Application.logMessageReceived -= Log55;
            foreach (var (ok, name) in new[] { (d3, "3: the pack"), (d4, "4: feeding the hull fire"), (d9, "9b: I and F3"), (d5, "5+7: the tree, fell, carry"), (d8, "8b: the death by the crewman") })
                if (!ok) notDone55.Add($"{name}: not finished");
            foreach (var n in notDone55.Distinct()) Say($"  NOT DONE: {n}");
            Say($"RESULT cw56 seed {(T ? T.Seed : seed)}: done; {lives} restarts; {shots55} stills; stuck {stuck30} times; {notDone55.Distinct().Count()} parts not done");
            Done(0);
        }
    }
}
