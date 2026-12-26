using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.CrashWatch.EditorTools
{
    // OFFICE-RETEST-5 on 3c907c0f7 (the Lead, 12-26), the short list. An office test, not a gate. Bugs only.
    // CW63_MODE "short", one seed:
    //   6  the rifle's three angles (on it at about 1.1 m; just above it; 100 deg away), then F at the last; the thin tree's end before F
    //   4  the axe: one press on a standing tree, one with a small machine in front of him
    //   5  the trail: one line walked twice; how deep after each pass
    //   7  R, F5, F9 without Alt in a death (W held from before the fall); then with Alt
    //   3  a save made with Alt+F5 in the fall, loaded with Alt+F9 once alive and once in a fall
    // Keys and the mouse are the test's input devices (GateInput, then In64 for the deaths); the walker steers with the mouse and W.
    public static partial class CwProbe
    {
        static IEnumerator Read67(List<string> into) { var set = new HashSet<string>(); for (int i = 0; i < 30; i++) { set.Add(Prompt64()); yield return null; } into.Add(string.Join(" | ", set)); }
        static string Aim67(Vector3 at)
        {
            var c = T.Camera; var cc = c.Cam.transform; var pl = T.Player.transform.position;
            return $"{Flat(at - pl).magnitude:0.00} m from him (flat), yaw {c.Yaw:0.0}, pitch {c.Pitch:0.0}, the crosshair {Vector3.Angle(cc.forward, at - cc.position):0.0} deg off it";
        }
        static string Save67() { string p = GE.Survival.One.OneSave.Path; return File.Exists(p) ? $"{new FileInfo(p).Length / 1024} KB, written {File.GetLastWriteTime(p):HH:mm:ss.fff}" : "no file"; }
        static IEnumerator Tap67(Key k) { In64.Down.Add(k); for (int i = 0; i < 4; i++) yield return null; In64.Down.Remove(k); yield return null; }

        // after a load: alive and keys working, dead, or stuck
        static IEnumerator After67(string what, float t0, int n0)
        {
            bool sawBlack = false; float tb = -1f, tl = -1f;
            while (Time.realtimeSinceStartup - t0 < 90f)
            {
                if (CrashWatchRestart.BlackUp && !sawBlack) { sawBlack = true; tb = Time.realtimeSinceStartup - t0; }
                if (sawBlack && !CrashWatchRestart.BlackUp && !CrashWatchRestart.KeysDead) { tl = Time.realtimeSinceStartup - t0; break; }
                if (!sawBlack && Time.realtimeSinceStartup - t0 > 20f) break;
                yield return null;
            }
            var cb = Body64();
            Say($"  {what}: a black {(sawBlack ? $"came at {tb:0.00} s" : "did NOT come in 20 s")}, {(tl > 0 ? $"lifted at {tl:0.00} s" : sawBlack ? "did NOT lift in 90 s (STUCK)" : "-")}; restarts {CrashWatchRestart.Count - n0}; the game: ready {CrashWatchRestart.LastHeldOk}, why '{CrashWatchRestart.LastWhy}'; {Flags64()}; dying {(cb ? cb.Dying : false)}, warmth {(cb ? cb.Warmth : -1f):0}, health {(cb ? cb.Health : -1f):0}; {Lift64()}");
            yield return Seconds(1.5f);
            yield return Proof64($"{what}, 1.5 s after");
            cb = Body64(); Say($"  {what}: OUTCOME: {(CrashWatchRestart.BlackUp ? "STUCK in the black" : cb && cb.Dying ? "DEAD (falling)" : CrashWatchDeath.Down ? "DEAD (the death line)" : "ALIVE")}; {St64()}");
        }

        static IEnumerator Run67()
        {
            dir55 = Path.GetFullPath(Path.Combine(Application.dataPath, $"../../reports/office/retest-5/{Game64}/short/seed{seed}/")); Directory.CreateDirectory(dir55); File.WriteAllText(dir55 + "stills.txt", ""); shots55 = 0; notDone55.Clear();
            Say($"=== OFFICE-RETEST-5 the short list, seed {seed}, game {Game64}: scripted input events, NOT a hand play ===");
            yield return First63("first_play", false);
            yield return Settle55(120f); yield return Up6();
            { float t = Time.time; while ((CrashWatchPatrol.I == null || (!CrashWatchPatrol.I.RifleLies && !CrashWatchPatrol.I.HasRifle)) && Time.time - t < 30f) yield return null; }
            var pl = T.Player.transform; var cam = T.Camera; var pat = CrashWatchPatrol.I; var W0 = W;
            GateInput.Begin(); yield return GateInput.Click(); yield return Seconds(0.3f);
            hold63 = true; Say($"  FORCED from here on, except in the deaths: his warmth and health held at 100 every frame. Start: {St64()}; the clock {O.Clock.Face}");

            // ===== 6: the rifle's three angles =====
            if (pat && pat.RifleLies)
            {
                var ra = pat.RifleAt; yield return GoF55(ra, 1.1f, 60f); Release55(); yield return Seconds(0.6f);
                var eye = pl.position + Vector3.up * 1.6f; var toR = Flat(ra - pl.position).normalized;
                var aims = new (string name, Vector3 at)[] {
                    ("A_on_the_rifle", ra),
                    ("B_just_above", ra + Vector3.up * 0.45f),
                    ("C_100deg_away", pl.position + Quaternion.Euler(0f, 100f, 0f) * toR * 4f + Vector3.up * 1.2f) };
                for (int i = 0; i < aims.Length; i++)
                {
                    yield return GateInput.LookAt(cam, aims[i].at, 1.0f, 240); yield return Seconds(0.5f);
                    var seen = new List<string>(); yield return Read67(seen);
                    Say($"  6 rifle {aims[i].name}: the RIFLE: {Aim67(ra)}; the prompts over 30 frames (the reader is not trusted: the still decides): {seen[0]}; aimed '{(W0.Aimed != null ? W0.Aimed.Name : "nothing")}'");
                    yield return Snap55($"6_rifle_{aims[i].name}", $"6: the rifle, {aims[i].name}: {Aim67(ra)}");
                }
                string before = St64(); yield return GateInput.Tap(Key.F); yield return Seconds(0.8f);
                Say($"  6 rifle: F AT C (100 deg away, {Flat(ra - pl.position).magnitude:0.00} m): {(pat.HasRifle ? "HE TOOK IT" : pat.RifleLies ? "it still lies" : "it lies no more and he does not hold it")}; the line '{W0.LastSay}'; before {before}; after {St64()}");
                if (pat.RifleLies) { yield return GateInput.LookAt(cam, ra, 1.0f, 240); yield return Seconds(0.4f); yield return GateInput.Tap(Key.F); yield return Seconds(0.8f); Say($"  6 rifle: F with the crosshair on it: {(pat.HasRifle ? "HE TOOK IT" : "not taken")}"); }
            }
            else Say($"  6 rifle: the rifle does not lie (has it {(pat ? pat.HasRifle : false)}): not tested");

            // ===== 6: the thin tree's end before F =====
            {
                var pcs = W0.W.Pieces.Where(q => q != null && !q.Held && !q.AnyHot && !q.Fixed && W0.DragOnly(q)).ToList();
                var tr = pcs.OrderBy(q => Mathf.Min(Flat(q.A - pl.position).sqrMagnitude, Flat(q.B - pl.position).sqrMagnitude)).FirstOrDefault();
                if (tr == null) Say("  6 tree: NO loose tree he can only drag: not tested");
                else
                {
                    var end = Flat(tr.A - pl.position).sqrMagnitude < Flat(tr.B - pl.position).sqrMagnitude ? tr.A : tr.B; var other = end == tr.A ? tr.B : tr.A;
                    var stand = end + Flat(end - other).normalized * 1.0f; stand.y = end.y;
                    yield return GoF55(stand, 0.4f, 90f); Release55(); yield return Seconds(0.4f);
                    yield return GateInput.LookAt(cam, end, 1.0f, 240); Release55(); yield return Seconds(1.0f);
                    var seen = new List<string>(); yield return Read67(seen);
                    Say($"  6 tree: '{tr.Name}' ({tr.Cm:0} cm, {tr.Len:0.0} m, {tr.Kg:0} kg), its end: {Aim67(end)}; stood still 1 s; the prompts over 30 frames: {seen[0]}; aimed '{(W0.Aimed != null ? W0.Aimed.Name : "nothing")}', on the crosshair {W0.AimedDirect}");
                    yield return Snap55("6_tree_end_before_F", $"6: the thin tree's end before F: {Aim67(end)}; aimed '{(W0.Aimed != null ? W0.Aimed.Name : "nothing")}'");
                    yield return GateInput.Tap(Key.F); yield return Seconds(0.8f);
                    Say($"  6 tree: F: dragged {(W0.Dragged != null ? W0.Dragged.Name : "nothing")}; the line '{W0.LastSay}'");
                    yield return Snap55("6_tree_after_F", $"6: the thin tree after F: dragged {(W0.Dragged != null ? W0.Dragged.Name : "nothing")}");
                    if (W0.Dragged == null)
                    {
                        // a second try nearer: 0.6 m from the end
                        var st2 = end + Flat(end - other).normalized * 0.6f; st2.y = end.y; yield return GoF55(st2, 0.25f, 30f); Release55(); yield return Seconds(0.4f);
                        yield return GateInput.LookAt(cam, end, 1.0f, 240); Release55(); yield return Seconds(1.0f);
                        var seen2 = new List<string>(); yield return Read67(seen2);
                        Say($"  6 tree, NEARER: its end: {Aim67(end)}; stood still 1 s; the prompts over 30 frames: {seen2[0]}; aimed '{(W0.Aimed != null ? W0.Aimed.Name : "nothing")}', on the crosshair {W0.AimedDirect}");
                        yield return Snap55("6_tree_end_before_F_nearer", $"6: the thin tree's end before F, nearer: {Aim67(end)}");
                        yield return GateInput.Tap(Key.F); yield return Seconds(0.8f);
                        Say($"  6 tree, NEARER: F: dragged {(W0.Dragged != null ? W0.Dragged.Name : "nothing")}; the line '{W0.LastSay}'");
                    }
                    if (W0.Dragged != null) { yield return GateInput.Tap(Key.Q); yield return Seconds(0.6f); if (W0.Dragged != null) { yield return GateInput.Tap(Key.F); yield return Seconds(0.6f); } Say($"  6 tree: let go: dragged {(W0.Dragged != null ? W0.Dragged.Name : "nothing")}"); }
                }
            }

            // ===== 4: the axe =====
            {
                var inv = Object.FindAnyObjectByType<LoopInventory>(); var axe = Object.FindAnyObjectByType<WoodAxe>();
                if (inv && inv.Inv.CountOf("axe") == 0) { inv.Inv.Add("axe", new GE.Survival.Inventory.Worn("axe", 999)); Say("  4 axe: FORCED: an axe put in his pack (he had none)"); yield return null; }
                int slot = -1; if (inv) for (int i = 0; i < inv.Inv.BarSlots; i++) if (inv.Inv.Slots[i].Id == "axe") slot = i;
                if (slot >= 0 && inv.Inv.Selected != slot) yield return GateInput.Tap(GateInput.Digit(slot)); yield return Seconds(0.8f);
                Say($"  4 axe: the bar place {slot + 1}, selected {(inv ? inv.Inv.Selected : -9) + 1}; {St64()}");
                // a standing tree
                WoodAxe.Standing tree = null; float bd = float.MaxValue;
                if (axe) foreach (var s in axe.Trees) { if (s.Falling || !s.Go || s.Burnt) continue; float d = Flat(s.At - pl.position).magnitude; if (d < bd) { bd = d; tree = s; } }
                if (tree != null && bd > 400f) { var at = pl.position + Flat(cam.Cam.transform.forward).normalized * 6f; at.y = T.Ground.SurfaceHeight(at.x, at.z); tree = axe.PlantAt(at, 30f, 18f, 9f, "office tree"); Say($"  4 axe: the nearest standing tree is {bd:0} m away: FORCED: a tree planted 6 m in front of him (inside the crash ground the axe may refuse it)"); }
                if (tree == null) Say("  4 axe: no standing tree: not tested");
                else
                {
                    Say($"  4 axe: the nearest standing tree that is not burnt: {bd:0.0} m away at ({tree.At.x:0.0}, {tree.At.z:0.0}), {tree.Need} blows to fell; he walks there (the game's way on foot, W and the mouse)"); var stand = tree.At + Flat(pl.position - tree.At).normalized * 1.0f; yield return Way55(stand, 1.5f, 240f); Release55(); yield return GoF55(stand, 0.35f, 60f); Release55(); yield return Seconds(0.4f);
                    yield return GateInput.LookAt(cam, tree.At + Vector3.up * 1.0f, 1.0f, 240); yield return Seconds(0.4f);
                    int sw0 = tree.Swings, all0 = axe.SwingsAll; string say0 = W0.LastSay; logs63.Clear(); keepLogs63 = true;
                    yield return GateInput.Click(); yield return Seconds(1.6f); keepLogs63 = false;
                    Say($"  4 axe ON A TREE ({Flat(tree.At - pl.position).magnitude:0.00} m, the crosshair {Vector3.Angle(cam.Cam.transform.forward, tree.At + Vector3.up - cam.Cam.transform.position):0} deg off its trunk): one left press: the tree's blows {sw0} -> {tree.Swings}, all axe blows {all0} -> {axe.SwingsAll}; the line '{say0}' -> '{W0.LastSay}'; the game's lines: {string.Join(" / ", logs63.Take(10))}");
                    yield return Snap55("4_axe_tree", $"4: one left press on a tree: blows {sw0} -> {tree.Swings}");
                }
                // a small machine in front of him
                var sw = pat ? pat.Swarm : null; if (!sw) sw = GE.Survival.Swarm.SwarmRig.I;
                if (!sw) Say("  4 axe: no swarm in the world (no small machine can be made): not tested");
                else
                {
                    yield return GateInput.LookAt(cam, pl.position + Flat(cam.Cam.transform.forward).normalized * 3f + Vector3.up * 0.4f, 1.5f, 120);
                    var f = Flat(cam.Cam.transform.forward).normalized; var at = pl.position + f * 1.3f; at.y = T.Ground.SurfaceHeight(at.x, at.z);
                    int k = sw.Spawn(at, Mathf.Atan2(-f.x, -f.z) * Mathf.Rad2Deg); bool froze = sw.Frozen; sw.Frozen = true; yield return null; yield return null;
                    Say($"  4 axe: FORCED: one small machine made 1.3 m in front of him (number {k}), and every machine held where it stands (SwarmRig.Frozen) so it does not run at him");
                    if (k >= 0)
                    {
                        yield return GateInput.LookAt(cam, sw.Pos[k] + Vector3.up * 0.3f, 1.0f, 240); yield return Seconds(0.3f);
                        var gun = WorldPlayer.I ? WorldPlayer.I.Gun : null; int es0 = gun != null ? gun.EnemySwings : -1, kills0 = sw.Kills; float hp0 = sw.Hp[k]; string say0 = W0.LastSay; logs63.Clear(); keepLogs63 = true;
                        yield return GateInput.Click(); yield return Seconds(1.6f); keepLogs63 = false;
                        Say($"  4 axe ON A SMALL MACHINE ({Flat(sw.Pos[k] - pl.position).magnitude:0.00} m, the crosshair {Vector3.Angle(cam.Cam.transform.forward, sw.Pos[k] + Vector3.up * 0.3f - cam.Cam.transform.position):0} deg off it): one left press: its health {hp0:0.0} -> {sw.Hp[k]:0.0}{(sw.Hp[k] < hp0 ? " (HURT)" : " (NOT hurt)")}, alive {sw.IsAlive(k)}, kills {kills0} -> {sw.Kills}, the gun's enemy swings {es0} -> {(gun != null ? gun.EnemySwings : -1)}; the line '{say0}' -> '{W0.LastSay}'; the game's lines: {string.Join(" / ", logs63.Take(10))}");
                        yield return Snap55("4_axe_machine", $"4: one left press on a small machine: health {hp0:0.0} -> {sw.Hp[k]:0.0}");
                        sw.Remove(k);
                    }
                    sw.Frozen = froze;
                }
            }

            // ===== 5: the trail, one line walked twice =====
            {
                var body = T.Player.GetComponent<GE.Survival.Move.MoveBody>(); var g = T.Ground; const float L = 20f;
                if (!body || body.Pack == null || !body.Prints || body.Prints.Data == null) Say("  5 trail: no packing or print layer: not tested");
                else
                {
                    var pr = body.Prints; Vector3 home = pl.position, A = home, dir = Vector3.forward; bool got = false; float least = 0f;
                    bool Line(Vector3 a, Vector3 d, out float lst)
                    {
                        lst = 99f; a.y = g.SurfaceHeight(a.x, a.z);
                        for (float m = -1f; m <= L + 1f; m += 1f) { var p = a + d * m; var q = p + d; float y = g.SurfaceHeight(p.x, p.z), y1 = g.SurfaceHeight(q.x, q.z); if (Mathf.Abs(y1 - y) > 0.25f) return false; if (Physics.CheckSphere(new Vector3(p.x, y + 1.3f, p.z), 0.7f, ~0, QueryTriggerInteraction.Ignore)) return false; lst = Mathf.Min(lst, body.Pack.LooseDepth(p.x, p.z)); }
                        return lst > 0.12f;
                    }
                    for (int ring = 0; ring <= 8 && !got; ring++) for (int k = 0; k < (ring == 0 ? 1 : 12) && !got; k++) { var c = home + Quaternion.Euler(0f, k * 30f, 0f) * Vector3.forward * (ring * 10f); for (int i = 0; i < 16 && !got; i++) { var d = Quaternion.Euler(0f, i * 22.5f, 0f) * Vector3.forward; if (Line(c, d, out least)) { A = c; dir = d; got = true; } } }
                    if (!got) Say("  5 trail: no open, level, snowy 20 m line within 80 m: not tested");
                    else
                    {
                        var B = A + dir * L; A.y = g.SurfaceHeight(A.x, A.z); B.y = g.SurfaceHeight(B.x, B.z);
                        float Drop(float m) { var p = A + dir * m; return pr.UntouchedTop(p.x, p.z) - pr.Data.SurfaceHeight(p.x, p.z); }
                        float Loose(float m) { var p = A + dir * m; return body.Pack.LooseDepth(p.x, p.z); }
                        string Depths() { var ms = new[] { 4f, 8f, 12f, 16f }; float sd = 0f, sl = 0f; int n = 0; for (float m = 3f; m <= L - 3f; m += 1f) { sd += Drop(m); sl += Loose(m); n++; } return $"pressed down {sd / n * 100f:0.0} cm on average from 3 to {L - 3:0} m (at 4/8/12/16 m: {string.Join(", ", ms.Select(m => (Drop(m) * 100f).ToString("0.0")))} cm); loose snow left {sl / n * 100f:0.0} cm"; }
                        Say($"  5 trail: the line from ({A.x:0.0}, {A.z:0.0}) {L:0} m toward {Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg:0} deg, {Flat(A - home).magnitude:0} m from where he stood; the least loose snow on it {least * 100f:0} cm; BEFORE: {Depths()}");
                        // to the start, off the line (from its side), then each pass
                        yield return GoF55(A - dir * 2f, 0.6f, 120f); Release55();
                        for (int pass = 1; pass <= 2; pass++)
                        {
                            var from = pass == 1 ? A - dir * 2f : B + dir * 2f; var to = pass == 1 ? B + dir * 2f : A - dir * 2f;
                            float t0 = Time.time; yield return GateInput.WalkTo(cam, pl, to, 0.6f, 60f); Release55(); yield return Seconds(0.6f);
                            Say($"  5 trail: PASS {pass} ({(pass == 1 ? "A to B" : "B back to A")}): {Time.time - t0:0.0} s, ends {Flat(pl.position - to).magnitude:0.0} m from the mark; AFTER: {Depths()}");
                            // the still: from 2 m off the line's side at its middle, looking at it
                            var mid = A + dir * (L * 0.5f); var side = Vector3.Cross(Vector3.up, dir).normalized; var st = mid + side * 2.2f;
                            yield return GoF55(st, 0.5f, 60f); Release55(); yield return GateInput.LookAt(cam, mid, 1.5f, 240); yield return Seconds(0.4f);
                            yield return Snap55($"5_trail_after_pass{pass}", $"5: the trail after pass {pass}, from 2.2 m off its middle; {Depths()}");
                            if (pass == 1) { yield return GoF55(B + dir * 2f, 0.6f, 60f); Release55(); }
                        }
                    }
                }
            }

            // ===== 7 and 3: the deaths =====
            GateInput.End(); In64.Begin(); yield return null;
            yield return Proof64("alive, before death K");
            {
                // death K: W held from 1 s before the fall; R, F5, F9 tapped without Alt in the fall and in the black
                string sv0 = Save67(); In64.Down.Add(Key.W); var p0 = pl.position; yield return Seconds(1f);
                Say($"  7 death K: W held from 1 s before the fall (he walked {Flat(T.Player.transform.position - p0).magnitude:0.00} m in that second); the debug save before: {sv0}");
                bool r1 = false, f5 = false, f9 = false, rb = false, f5b = false, f9b = false; float tBlack = -1f;
                yield return Die64("7 death K (W held from before the fall; R, F5, F9 without Alt at 0.6, 1.2, 1.8 s in the fall and 1, 2, 3 s into the black)", (t, d) =>
                {
                    In64.Down.Add(Key.W);
                    if (!r1 && t > 0.6f) { r1 = true; EditorCoroutine64(Tap67(Key.R)); }
                    if (!f5 && t > 1.2f) { f5 = true; EditorCoroutine64(Tap67(Key.F5)); }
                    if (!f9 && t > 1.8f) { f9 = true; EditorCoroutine64(Tap67(Key.F9)); }
                    if (CrashWatchRestart.BlackUp && tBlack < 0f) tBlack = t;
                    if (tBlack > 0f && !rb && t > tBlack + 1f) { rb = true; EditorCoroutine64(Tap67(Key.R)); }
                    if (tBlack > 0f && !f5b && t > tBlack + 2f) { f5b = true; EditorCoroutine64(Tap67(Key.F5)); }
                    if (tBlack > 0f && !f9b && t > tBlack + 3f) { f9b = true; EditorCoroutine64(Tap67(Key.F9)); }
                }, false);
                In64.Clear(); Say($"  7 death K: the keys sent: in the fall R {r1}, F5 {f5}, F9 {f9}; in the black R {rb}, F5 {f5b}, F9 {f9b}; the debug save after: {Save67()} (before {sv0})");
            }
            yield return Proof64("alive, after death K");
            // death S: Alt+F5 in the fall: the fall save
            { string sv0 = Save67();
              yield return Die64("3 death S (Alt+F5, 0.5 s into the fall)", (t, d) => { if (t > 0.5f && t < 0.6f && !d.name.EndsWith("*")) { d.name += "*"; EditorCoroutine64(AltKey64(Key.F5)); } }, false);
              Say($"  3 death S: the debug save before {sv0}; after {Save67()}"); }
            yield return Proof64("alive, after death S");
            // 3a: load the fall save while alive
            { yield return Seconds(1f); int n0 = CrashWatchRestart.Count; float t0 = Time.realtimeSinceStartup; Say($"  3a: Alt+F9 ALIVE (the save made in the fall): {St64()}; the save {Save67()}");
              hold63 = false; Say("  3a: the warmth and health hold LET GO before the load, so the loaded state shows");
              yield return AltKey64(Key.F9);
              for (int i = 0; i < 4; i++) { yield return Seconds(0.25f); var cb0 = Body64(); Say($"  3a: {0.25f * (i + 1):0.00} s after the key: dying {(cb0 ? cb0.Dying : false)}, warmth {(cb0 ? cb0.Warmth : -1f):0.0}, health {(cb0 ? cb0.Health : -1f):0.0}; {Flags64()}; {St64()}"); }
              yield return After67("3a Alt+F9 alive", t0, n0); }
            yield return Settle55(60f); yield return Seconds(1.5f); hold63 = true; yield return Seconds(1f);
            // 3b: load the fall save in a fall
            yield return Die64("3b death L (Alt+F9, 0.5 s into the fall: the fall save loaded in a fall)", (t, d) => { if (t > 0.5f && t < 0.6f && !d.name.EndsWith("*")) { d.name += "*"; EditorCoroutine64(AltKey64(Key.F9)); } }, false);
            { var cb = Body64(); Say($"  3b: OUTCOME: {(CrashWatchRestart.BlackUp ? "STUCK in the black" : cb && cb.Dying ? "DEAD (falling)" : CrashWatchDeath.Down ? "DEAD (the death line)" : "ALIVE")}; ready {CrashWatchRestart.LastHeldOk}; {St64()}"); }
            yield return Proof64("alive, after death L");
            // 7: Alt+R in a fall
            yield return Die64("7 death R (Alt+R, 0.5 s into the fall)", (t, d) => { if (t > 0.5f && t < 0.6f && !d.name.EndsWith("*")) { d.name += "*"; EditorCoroutine64(AltKey64(Key.R)); } }, false);
            yield return Proof64("alive, after death R");
            In64.End();
            foreach (var n in notDone55.Distinct()) Say($"  NOT DONE: {n}");
            Say($"RESULT cw63 short seed {seed}: done; {shots55} stills; game {Game64}");
            Done(0);
        }
    }
}
