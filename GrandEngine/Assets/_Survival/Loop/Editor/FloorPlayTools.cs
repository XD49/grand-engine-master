using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Loop.Grid;
using GE.Survival.Loop.GunPlay;
using GE.Survival.Loop.Siege;
using GE.Survival.Move;
using GE.Survival.Swarm;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Loop.EditorTools
{
    // FLOOR-1 (director 12-20) on an 8 m slab in the siege scene:
    //   a  placing: a 2x2 tower 2 high gets 4 floor units (one by the real aim and left mouse); a 1 m floor is allowed (no
    //      height rule); a unit N+1 from every cap is refused with the reason
    //   b  getting up: the real Space climb onto a floor on 1-high walls
    //   c  the ammo box on a floor refills him up there
    //   6x6 the director's example: a 6x6 floor on 4 single 2-high columns at the quarters' middles, N = 3: break one, the units
    //      that lost their hold go one at a time; he and the box on them drop; the rest stands. Again at N = 2 (the quarter).
    //   e  the crumble: each unit creaks >= 0.5 s, falls in outward order, none left in the air, he ends on the ground, the box
    //      lands with its stock and refills there
    //   f  rebuild: a support set inside the creak saves the unit behind it
    //   d  the swarm and a 1 m floor: what bodies do today at a capped 1-high block he stands on (facts for the Lead)
    //   g  the cost: frame mean / p95 with 80 alive and the floors standing
    //   Unity -projectPath . -executeMethod GE.Survival.Loop.EditorTools.LoopTools.FloorGate -logFile <log>   (Survival_SiegePlay)
    public static partial class LoopTools
    {
        public static void FloorGate() { GateGo(FloorRun(), SiegePlayScenePath, MakeSiegePlay); }

        static IEnumerator FloorRun()
        {
            float t = Time.time; LoopGun gun = null; GridBuild g = null; SiegeRules rules = null; SwarmRig rig = null;
            while ((W == null || !W.Ready || I == null || I.Inv == null || (gun = Object.FindAnyObjectByType<LoopGun>()) == null || !gun.Ready || (g = Object.FindAnyObjectByType<GridBuild>()) == null || (rules = Object.FindAnyObjectByType<SiegeRules>()) == null || rules.StartAt == Vector3.zero || (rig = Object.FindAnyObjectByType<SwarmRig>()) == null) && Time.time - t < 180f) yield return null;
            if (rules == null || g == null || rig == null || gun == null) { Check(false, "the siege scene did not come up"); Done(); yield break; }
            var o = O; var cam = o.Valley.Camera; var pl = o.Valley.Player; var cb = Object.FindAnyObjectByType<ColdBody>(); var life = Object.FindAnyObjectByType<SwarmLife>();
            Directory.CreateDirectory(Out + "floor");
            Time.captureFramerate = 30;
            GateInput.Begin(); yield return null; yield return null; yield return GateInput.Click(); yield return null;
            var G = o.Valley.Ground; rig.Clear();
            Debug.Log($"LOOPC FLOOR settings: reach N {g.floorReachN}, creak {g.floorCreakS:0.00} s, step {g.floorStepS:0.00} s, {g.floorSticks} sticks a unit; climb (MoveAct) up to {(MoveAct.I ? MoveAct.I.settings.climbMaxM : -1f):0.00} m; swarm climbs walls up to {rig.settings.climbWallM:0.00} m");

            // the flattest spot within 40 m of the start for an 8 m slab
            Vector3 best = rules.StartAt; float bestSpread = float.MaxValue;
            for (int i = -4; i <= 4; i++) for (int j = -4; j <= 4; j++)
            {
                var c = rules.StartAt + new Vector3(i * 10f, 0f, j * 10f); float lo = float.MaxValue, hi = float.MinValue; bool on = true;
                for (int a = -12; a <= 12; a += 2) for (int b = -12; b <= 12; b += 2) if (!G.Contains(c.x + a, c.z + b)) on = false; // on the land (off it: no collider, he falls through)
                if (!on) continue;
                for (int a = -8; a <= 8; a += 2) for (int b = -8; b <= 8; b += 2) { float h = G.SurfaceHeight(c.x + a, c.z + b); lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h); }
                if (hi - lo < bestSpread) { bestSpread = hi - lo; best = c; }
            }
            best.y = G.SurfaceHeight(best.x, best.z);
            var slab = g.SetSlab(best, 0f, g.bigSlabR); yield return Frames(4);
            Debug.Log($"LOOPC FLOOR the slab at {best} (spread {bestSpread:0.00} m over 16 m): {slab.Cells.Count} cells, {slab.Cells.Count(kv => kv.Value.Valid)} flat");
            void Hold() { if (cb) { cb.Hold = true; cb.Health = 100f; cb.Warmth = 100f; } gun.GateHeal(); }
            Vector3 Cell(Vector2Int k) => slab.Cells.TryGetValue(k, out var c) ? c.At : g.CellWorld(slab, k);
            float Gy(Vector3 p) => G.SurfaceHeight(p.x, p.z);
            GridWall Put(Vector2Int k, int lv) { if (lv == 0 && (!slab.Cells.TryGetValue(k, out var c) || !c.Valid)) { Debug.Log($"LOOPC FLOOR cell {k} not flat"); return null; } return g.SetWall(slab, k, lv); }
            float NbTop(Vector2Int k, int lv) { foreach (var d in GridWall.D4) { var f = g.FloorAt(slab, k + d, lv); if (f) return f.TopY; } return g.BaseY(slab, k, lv); }
            string lastWhy = "";
            GridFloor Lay(Vector2Int k, int lv) { float top = g.PieceAt(slab, k, lv - 1) ? g.BaseY(slab, k, lv) : NbTop(k, lv); if (!g.FloorOk(slab, k, lv, top, out lastWhy)) return null; return g.SetFloor(slab, k, lv, top); }
            int LayAll(IEnumerable<Vector2Int> cells, int lv) { var left = cells.ToList(); int n = 0; bool more = true; while (more && left.Count > 0) { more = false; foreach (var k in left.ToList()) if (Lay(k, lv)) { left.Remove(k); n++; more = true; } } return n; }
            void ClearAll()
            {
                foreach (var b in g.Boxes.ToList()) { if (b.C != null && b.C.Box == b) b.C.Box = null; g.Boxes.Remove(b); if (b.Root) Object.DestroyImmediate(b.Root.gameObject); }
                foreach (var f in slab.Floors.ToList()) if (f) Object.DestroyImmediate(f.gameObject); slab.Floors.Clear();
                foreach (var w in slab.Walls.ToList()) if (w) Object.DestroyImmediate(w.gameObject); slab.Walls.Clear();
                rig.Clear();
            }
            IEnumerator Eye(Vector3 stand, Vector3 look, string name, string note)
            {
                pl.Place(stand + Vector3.up * 0.1f, 0f); yield return Frames(8);
                yield return GateInput.LookAt(cam, look, 1.5f); yield return Frames(4); yield return ScreenStill("floor/" + name, note);
            }
            void Drain() { gun.HandOver(); gun.HandOverRifle(); }

            // ===== a: the 2x2 tower 2 high, a 1-high step; floors on it =====
            var T0 = new Vector2Int(-4, 2); var tower = new[] { T0, T0 + Vector2Int.right, T0 + Vector2Int.up, T0 + Vector2Int.one };
            pl.Place(Cell(new Vector2Int(-1, 5)) + Vector3.up * 0.2f, 0f); yield return Frames(6);
            foreach (var k in tower) { Put(k, 0); Put(k, 1); }
            Put(T0 + new Vector2Int(2, 0), 0); // the step
            yield return Frames(4);
            // one by the real aim: he looks at the top of the 1-high step and presses left mouse (a 1 m floor: no height rule)
            var stepK = T0 + new Vector2Int(2, 0); var stand = Cell(stepK + new Vector2Int(1, 2)); pl.Place(stand + Vector3.up * 0.2f, 0f); yield return Frames(6);
            var topAim = g.PieceAt(slab, stepK, 0).Top + new Vector3(0f, -0.02f, 0f);
            g.Hold(GridBuild.Piece.Floor); yield return Frames(2);
            yield return GateInput.LookAt(cam, topAim, 0.5f); yield return Frames(4);
            Debug.Log($"LOOPC FLOOR a: the aim: ok {g.AimOk} at {g.AimK} level {g.AimLevel} ({g.AimWhy})");
            int sticks0 = I.Inv.CountOf("stick"), laid0 = g.FloorsLaid; GridBuild.GateLeft = true; yield return Frames(4);
            bool byAim = g.FloorsLaid == laid0 + 1; int paid = sticks0 - I.Inv.CountOf("stick");
            var low = g.FloorAt(slab, stepK, 1);
            int towerN = LayAll(tower, 2);
            g.Hold(GridBuild.Piece.None);
            var towerTop = g.FloorAt(slab, T0, 2); float towerUp = towerTop ? towerTop.TopY - Cell(T0).y : -1f;
            Check(byAim && low != null && paid == g.floorSticks, $"a: a floor on the 1-high step by the real aim and left mouse: {(low ? $"set, {low.TopY - Cell(stepK).y:0.00} m up (no height rule)" : "NOT set")}, it took {paid} sticks");
            Check(towerN == 4 && slab.Floors.All(f => f.Dist == 0), $"a: the 2x2 tower 2 high: {towerN} floor units, all on wall tops (dist 0), {towerUp:0.00} m up");
            // flush: the floor's top is the pole's top
            var under = g.PieceAt(slab, T0, 1); Check(towerTop && under && Mathf.Abs(under.Top.y - towerTop.TopY) < 0.02f && under.Tall, $"a: flush: the floor top {(towerTop ? towerTop.TopY : 0f):0.000}, the wall top under it {(under ? under.Top.y : 0f):0.000} (arms full height: {(under && under.Tall ? "yes" : "no")}); the wall reads capped: {(under && under.Capped ? "yes" : "no")}");
            // a 1 m floor: allowed (no height rule)
            // reach: a line out from the tower's edge at level 2: 1..3 set, the 4th refused
            int outN = 0; for (int i = 1; i <= 3; i++) if (Lay(T0 + new Vector2Int(0, -i), 2)) outN++;
            var far = Lay(T0 + new Vector2Int(0, -4), 2); string farWhy = lastWhy;
            Check(outN == 3 && far == null && farWhy.Contains("reaches"), $"a: reach N = {g.floorReachN}: {outN} of 3 set out from the edge; the 4th: {(far ? "SET" : "refused: " + farWhy)}");
            yield return Eye(Cell(new Vector2Int(1, 6)) , Cell(T0 + new Vector2Int(1, 2)) + Vector3.up * 1.4f, "floor_a_2x2_tower", $"FLOOR-1: a 2x2 tower 2 high with 4 floor units, a 3-unit ledge out of it (N = {g.floorReachN}), a 1-high step with a 1 m floor; his camera");

            // ===== c: the box on the tower's floor refills him up there =====
            var boxT = g.SetBox(slab, slab.Cells[T0], towerTop); yield return Frames(4);
            pl.Teleport(g.FloorAt(slab, T0 + Vector2Int.right, 2).transform.position + Vector3.up * 0.05f, 0f); yield return Frames(15);
            float onTopY = pl.transform.position.y - towerTop.TopY;
            Drain(); int beats0 = g.BoxBeats; yield return Seconds(3f);
            Check(boxT.On == towerTop && Mathf.Abs(onTopY) < 0.15f && g.BoxBeats - beats0 >= 3, $"c: the box on the floor ({(boxT.On ? "on it" : "NOT on it")}), he stands on the floor ({onTopY:+0.00;-0.00} m off its top): {g.BoxBeats - beats0} magazines from it in 3 s");
            ClearAll(); yield return Frames(4);

            // ===== the director's 6x6 on 4 single 2-high columns, N = 3 =====
            Vector2Int Q(int i, int j) => new Vector2Int(1 + i, -3 + j);
            var poles = new[] { Q(1, 1), Q(1, 4), Q(4, 1), Q(4, 4) };
            var all36 = new List<Vector2Int>(); for (int i = 0; i < 6; i++) for (int j = 0; j < 6; j++) all36.Add(Q(i, j));
            IEnumerator Build6(int n)
            {
                g.floorReachN = n; pl.Place(Cell(new Vector2Int(-3, -5)) + Vector3.up * 0.2f, 0f); yield return Frames(6);
                foreach (var k in poles) { Put(k, 0); Put(k, 1); }
                int laid = LayAll(all36, 2); yield return Frames(4);
                Debug.Log($"LOOPC FLOOR 6x6 N {n}: {laid} of 36 units laid on 4 columns at {string.Join(" ", poles)}{(laid < 36 ? " (last refusal: " + lastWhy + ")" : "")}");
            }
            yield return Build6(3);
            Check(slab.Floors.Count(f => f && f.Standing) == 36, $"6x6: N = 3, 4 single columns at the quarters' middles (cells (1,1) (1,4) (4,1) (4,4) of the 6x6): {slab.Floors.Count(f => f && f.Standing)} of 36 units hold");
            {   // FLOOR-1b: from above: he stands on a 3-high column by the corner, looking down across the floor
                var vk = Q(-2, -2); Put(vk, 0); Put(vk, 1); var vtop = Put(vk, 2); yield return Frames(4);
                pl.Teleport(vtop.Top + Vector3.up * 0.05f, 45f); yield return Frames(10);
                yield return GateInput.LookAt(cam, Cell(Q(3, 3)) + Vector3.up * 1.5f, 1.5f); yield return Frames(4);
                yield return ScreenStill("floor/floor_6x6_on_4_poles", "FLOOR-1b: the director's 6x6 floor on 4 single 2-high columns (the quarters' middles), N = 3; his camera from a 3-high column by its corner");
                foreach (var w in slab.Walls.Where(w => w && w.K == vk).ToList()) { slab.Walls.Remove(w); Object.DestroyImmediate(w.gameObject); }
                pl.Place(Cell(new Vector2Int(-3, -5)) + Vector3.up * 0.2f, 0f); yield return Frames(6);
            }
            // he stands on the corner unit (0,0), the box on (1,0); break the column at (1,1)
            var box6 = g.SetBox(slab, slab.Cells[Q(1, 0)], g.FloorAt(slab, Q(1, 0), 2)); int boxStock = box6.Mags + box6.Shells + box6.Rifle;
            var corner = g.FloorAt(slab, Q(0, 0), 2);
            gun.TopUp(999, 999); gun.TopUpRifle(999); // full again: he takes nothing from the box till it is down
            pl.Teleport(corner.transform.position + Vector3.up * 0.05f, 0f); yield return Frames(15);
            float heY0 = pl.transform.position.y;
            HashSet<Vector2Int> Expect(int n)
            {   // the units out of reach (n floor steps) of the 3 columns left: the gate's own flood, not GridBuild's
                var dist = new Dictionary<Vector2Int, int>(); var q = new Queue<Vector2Int>();
                foreach (var p in poles.Skip(1)) { dist[p] = 0; q.Enqueue(p); }
                while (q.Count > 0) { var c = q.Dequeue(); if (dist[c] >= n) continue; foreach (var d in GridWall.D4) { var m = c + d; if (all36.Contains(m) && !dist.ContainsKey(m)) { dist[m] = dist[c] + 1; q.Enqueue(m); } } }
                return new HashSet<Vector2Int>(all36.Where(k => !dist.ContainsKey(k)));
            }
            var expect3 = Expect(3);
            IEnumerator Crumble(string tag, HashSet<Vector2Int> expect, bool heOn, GridBuild.AmmoBox bx, string stillMid, string stillBox)
            {
                var col0 = g.PieceAt(slab, poles[0], 0); var col1 = g.PieceAt(slab, poles[0], 1); var at = col0.transform.position;
                int fallen0 = g.FloorsFallen; var units = slab.Floors.Where(f => f && f.Standing).ToList();
                int sag0 = g.SagDrops; col0.Damage(col0.MaxHp * 10f); yield return Frames(3);
                bool byHand = false; string hud = g.LastLine; // FLOOR-1b: Grid drops the piece left hanging (no hand)
                Check(col1 && !col1.Blocking && g.SagDrops > sag0, $"{tag}: the column's top piece, left with no hold, dropped by Grid's own rule: {(col1 && !col1.Blocking ? "broken" : "STILL STANDING")} (drops {g.SagDrops - sag0})");
                Check(hud.Contains("the floor creaks"), $"{tag}: the HUD keeps the creak line after the top piece broke too: \"{hud}\"");
                var snap = new Dictionary<GridFloor, (Vector2Int k, float cr, float ft)>();
                float tb = Time.time, heMin = pl.transform.position.y, heDropT = -1f; bool midDone = stillMid == null, boxDone = stillBox == null; float boxMinY = bx != null ? bx.Root.position.y : 0f;
                while (Time.time - tb < 9f)
                {
                    Hold();
                    foreach (var f in units) if (f && f.FellAtT >= 0f && !snap.ContainsKey(f)) snap[f] = (f.K, f.FellAtT - f.CreakedAtT, f.FellAtT - tb);
                    heMin = Mathf.Min(heMin, pl.transform.position.y); if (heOn && heDropT < 0f && pl.transform.position.y < heY0 - 0.5f) heDropT = Time.time - tb;
                    if (bx != null) boxMinY = Mathf.Min(boxMinY, bx.Root.position.y);
                    if (!midDone && units.Count(f => f && f.Down) >= 1 && units.Any(f => f && f.Standing && f.FallAt >= 0f && f.CreakedAtT >= 0f)) { midDone = true; yield return ScreenStill("floor/" + stillMid, $"FLOOR-1 {tag}: mid-crumble: {units.Count(f => !f || !f.Standing)} gone, the next creaking (tilted toward the gap); his camera"); }
                    if (!boxDone && bx != null && bx.On != null && bx.On.Falling && bx.Root.position.y < bx.On.LandY + 1.2f) { boxDone = true; yield return ScreenStill("floor/" + stillBox, $"FLOOR-1 {tag}: the ammo box riding its unit down; his camera"); }
                    yield return null;
                }
                var gone = units.Where(f => !f || !f.Standing).ToList(); var goneK = new HashSet<Vector2Int>(snap.Values.Select(x => x.k));
                bool outward = true;
                var booked = snap.Values.Select(x => (k: x.k, d: FlatD(g.CellWorld(slab, x.k), at), cr: x.cr, ft: x.ft)).OrderBy(x => x.ft).ToList();
                for (int i = 1; i < booked.Count; i++) if (booked[i].d + 0.01f < booked[i - 1].d) outward = false;
                float creakMin = booked.Count > 0 ? booked.Min(x => x.cr) : 0f;
                int inAir = slab.Floors.Count(f => f && f.Standing && f.Dist < 0);
                Debug.Log($"LOOPC FLOOR {tag}: the column broke ({(byHand ? "its top piece broken by hand" : "the top piece dropped by Grid's rule")}); {gone.Count} units fell: " + string.Join(", ", booked.Select(x => $"({x.k.x - 1},{x.k.y + 3}) {x.d:0.0} m, creak {x.cr:0.00} s, fell at {x.ft:0.00} s")));
                Check(goneK.SetEquals(expect) && gone.Count == expect.Count && g.FloorsFallen - fallen0 == expect.Count, $"{tag}: the units that fell = the ones out of reach of every other column: {gone.Count} (expected {expect.Count}: {string.Join(" ", expect.Select(k => $"({k.x - 1},{k.y + 3})"))}); {units.Count - gone.Count} stand");
                Check(creakMin >= 0.5f && outward, $"e {tag}: each creaks >= 0.5 s (least {creakMin:0.00}), one at a time outward from the broken column: {(outward ? "yes" : "NO")}");
                Check(inAir == 0, $"e {tag}: units standing with no hold: {inAir}");
                if (heOn)
                {
                    var hp = pl.transform.position; float up = hp.y - Gy(hp);
                    Check(heDropT >= 0f && up < 0.3f, $"e {tag}: he dropped with his unit at {heDropT:0.00} s ({heY0 - Gy(hp):0.00} m to the ground), now {up:0.00} m over the ground (nothing caught him)");
                }
                if (bx != null)
                {
                    int left = bx.Mags + bx.Shells + bx.Rifle; float bup = bx.Root.position.y - Gy(bx.Root.position);
                    Check(bx.On == null && bup < 0.2f && left > 0, $"e {tag}: the box rode its unit down: {(bx.On == null ? "off it" : "STILL ON")}, {bup:0.00} m over the ground, {left} in it (it had {boxStock})");
                }
            }
            yield return Crumble("6x6 N=3", expect3, true, box6, null, null);
            {   // the box down there still refills him (he stands by it)
                pl.Place(box6.Root.position + box6.Root.right * 0.9f + Vector3.up * 0.2f, 0f); yield return Frames(10); Drain(); int b0 = g.BoxBeats; yield return Seconds(2f);
                Check(g.BoxBeats - b0 >= 2, $"e: the fallen box refills him on the ground: {g.BoxBeats - b0} in 2 s");
            }
            ClearAll(); yield return Frames(4);

            // ===== again at N = 2: the quarter; he watches from the ground =====
            yield return Build6(2);
            Check(slab.Floors.Count(f => f && f.Standing) == 36, $"6x6: N = 2, the same 4 columns: {slab.Floors.Count(f => f && f.Standing)} of 36 hold");
            var box2 = g.SetBox(slab, slab.Cells[Q(2, 0)], g.FloorAt(slab, Q(2, 0), 2)); boxStock = box2.Mags + box2.Shells + box2.Rifle;
            var expect2 = Expect(2);
            pl.Place(Cell(Q(-3, -2)) + Vector3.up * 0.2f, 0f); yield return Frames(8);
            yield return GateInput.LookAt(cam, Cell(Q(1, 1)) + Vector3.up * 1.6f, 1f); yield return Frames(4);
            g.floorStepS = 0.45f; // the stills: slower steps so mid-way reads
            yield return Crumble("6x6 N=2", expect2, false, box2, "floor_crumble_midway", "floor_box_riding_down");
            g.floorStepS = 0.3f;
            ClearAll(); yield return Frames(4);
            g.floorReachN = 3;

            // ===== f: rebuild inside the creak saves =====
            {
                var A = new Vector2Int(-3, 5); var B = new Vector2Int(1, 5); Put(A, 0); var qb = Put(B, 0);
                int n = LayAll(Enumerable.Range(-3, 5).Select(x => new Vector2Int(x, 5)), 1); yield return Frames(3);
                var endU = g.FloorAt(slab, B, 1); qb.Damage(qb.MaxHp * 10f); yield return Frames(1);
                bool booked = endU && endU.FallAt >= 0f; float tf = Time.time; yield return Seconds(0.25f);
                Put(new Vector2Int(0, 5), 0); int saved0 = g.FloorsSaved; yield return Seconds(2f);
                Check(n == 5 && booked && endU && endU.Standing && endU.FallAt < 0f && endU.Dist == 1, $"f: a 5-unit floor on 2 columns, the end one broken: the end unit {(booked ? "booked to fall" : "NOT booked")}; a wall set under its neighbour 0.25 s later: it {(endU && endU.Standing ? "stands (saved)" : "fell")}, dist {(endU ? endU.Dist : -9)}, saved count {g.FloorsSaved}");
                ClearAll(); yield return Frames(4);
            }

            // ===== b + d: a 3x3 block 1 high, capped by 9 floor units =====
            var blk = new List<Vector2Int>(); for (int i = -4; i <= -2; i++) for (int j = -4; j <= -2; j++) blk.Add(new Vector2Int(i, j));
            foreach (var k in blk) Put(k, 0);
            int capN = LayAll(blk, 1); yield return Frames(4);
            {   // b: the real climb: he walks at the block's south side and presses Space
                var sk = new Vector2Int(-3, -4); var from = Cell(sk + new Vector2Int(0, -1)) + (Cell(sk) - Cell(sk + new Vector2Int(0, -1))) * 0.1f;
                pl.Place(from + Vector3.up * 0.2f, 0f); yield return Frames(10);
                yield return GateInput.LookAt(cam, Cell(sk) + Vector3.up * 1.0f, 1f);
                int c0 = MoveAct.I ? MoveAct.I.Climbs : 0; GateInput.Hold(Key.W, true); yield return Frames(6); yield return GateInput.Tap(Key.Space);
                float tw = Time.time; while (Time.time - tw < 1f && MoveAct.I && MoveAct.I.Now == MoveAct.Act.None) yield return null; // W only till the climb starts
                GateInput.Hold(Key.W, false); yield return Seconds(2f);
                var pp = pl.transform.position; var onU = g.FloorAt(slab, sk, 1); float off = onU ? pp.y - onU.TopY : 99f;
                Check(MoveAct.I && MoveAct.I.Climbs > c0 && Mathf.Abs(off) < 0.15f, $"b: the real Space climb onto a floor on 1-high walls ({(onU ? onU.TopY - Gy(onU.transform.position) : 0f):0.00} m up): climbs {(MoveAct.I ? MoveAct.I.Climbs - c0 : -1)}, he stands {off:+0.00;-0.00} m off the floor top (ledge: {(MoveAct.I ? MoveAct.I.LedgeNote : "?")})");
            }
            {   // b2 (facts only, FALL-1a's climbMaxM): from the 1 m floor, the real Space at a 2 m floor beside it (a 2-high column north
                // of the block, a floor unit on it): does he climb the 1 m up from a floor? Taken down after, so d sees the block alone
                // a full wall, 3 pieces wide and 2 high (a lone piece is a 0.5 m pole, too thin for the climb's rays), floor units on it
                var ck = new Vector2Int(-3, -1); var row = new[] { ck + Vector2Int.left, ck, ck + Vector2Int.right };
                var ws = new List<GridWall>(); foreach (var k in row) { ws.Add(Put(k, 0)); } foreach (var k in row) { ws.Add(Put(k, 1)); }
                var ups = new List<GridFloor>(); foreach (var k in row) ups.Add(Lay(k, 2)); var up = ups[1]; yield return Frames(4);
                var fromU = g.FloorAt(slab, ck + Vector2Int.down, 1); // the 1 m unit right beside the column: he presses from on it
                pl.Teleport(fromU.transform.position + Vector3.up * 0.05f, 0f); yield return Frames(10);
                yield return GateInput.LookAt(cam, Cell(ck) + Vector3.up * 2.0f, 1f);
                int c0 = MoveAct.I ? MoveAct.I.Climbs : 0, tooHigh0 = MoveAct.I ? MoveAct.I.ClimbTooHigh : 0;
                GateInput.Hold(Key.W, true); yield return Frames(4); var pressAt = pl.transform.position; yield return GateInput.Tap(Key.Space);
                float tw = Time.time; while (Time.time - tw < 1f && MoveAct.I && MoveAct.I.Now == MoveAct.Act.None) yield return null;
                GateInput.Hold(Key.W, false); yield return Seconds(2f);
                var pp = pl.transform.position; float off2 = up ? pp.y - up.TopY : 99f, rise = up && fromU ? up.TopY - fromU.TopY : 0f;
                Debug.Log($"LOOPC FLOOR b2 (facts): Space from a 1 m floor at a 2 m floor on a full wall beside it ({rise:0.00} m up; climbMaxM {(MoveAct.I ? MoveAct.I.settings.climbMaxM : 0f):0.00}): pressed {pressAt.y - fromU.TopY:+0.00;-0.00} m off the 1 m top, {FlatD(pressAt, Cell(ck)) - 0.5f:0.00} m from the column's face; climbs {(MoveAct.I ? MoveAct.I.Climbs - c0 : -1)}, too high {(MoveAct.I ? MoveAct.I.ClimbTooHigh - tooHigh0 : -1)}, he stands {off2:+0.00;-0.00} m off the 2 m top (ledge: {(MoveAct.I ? MoveAct.I.LedgeNote : "?")})");
                foreach (var f in ups) if (f) { slab.Floors.Remove(f); Object.DestroyImmediate(f.gameObject); }
                ws.Reverse(); foreach (var w in ws) if (w) { slab.Walls.Remove(w); Object.DestroyImmediate(w.gameObject); }
                yield return Frames(4);
            }
            {   // d: he stands on the middle; 8 bodies sent from the south
                var midU = g.FloorAt(slab, new Vector2Int(-3, -3), 1); pl.Teleport(midU.transform.position + Vector3.up * 0.05f, 0f); yield return Frames(10);
                var capped = slab.Walls.Count(w => w is ICapped ic && ic.Capped); var me = pl.transform.position;
                Check(capped == 9, $"d: the 9 block pieces read capped through Core's ICapped: {capped}");
                Check(Object.FindAnyObjectByType<FloorTune>() != null, "the floor sliders (Alt+T, beside the siege panel) are in the scene");
                var swarmTop = rig.WallTopAt(Cell(new Vector2Int(-3, -4))) - Gy(Cell(new Vector2Int(-3, -4)));
                Debug.Log($"LOOPC FLOOR d: the block: 9 wall pieces 1 high, {capN} floor units on them, {capped} pieces read Capped; the swarm reads its top {swarmTop:0.00} m over the ground (climbs up to {rig.settings.climbWallM:0.00})");
                var at = me + Vector3.back * 22f; at.y = Gy(at); rig.SpawnGroup(at, me - at, 8, SwarmRig.Shape.Clump);
                int c0 = rig.Climbs, d0 = rig.ClimbsDone, b0 = life ? life.Bites : 0, g0 = life ? life.Gnaws : 0; float t0 = Time.time, upMost = 0f, firstClimb = -1f; int inBlockMost = 0; var modes = new Dictionary<string, int>(); bool still = false;
                while (Time.time - t0 < 30f)
                {
                    Hold(); int inBlk = 0;
                    for (int k = 0; k < rig.Count; k++)
                    {
                        if (!rig.IsAlive(k)) continue; var p = rig.Pos[k];
                        var l = Quaternion.Euler(0f, -slab.Yaw, 0f) * (p - slab.At); var kk = new Vector2Int(Mathf.RoundToInt(l.x), Mathf.RoundToInt(l.z));
                        if (blk.Contains(kk)) { inBlk++; upMost = Mathf.Max(upMost, p.y - Gy(p)); var m = (rig.Climbing(k) ? "climbing" : rig.Doing[k].ToString()); modes[m] = modes.TryGetValue(m, out int v) ? v + 1 : 1; }
                    }
                    inBlockMost = Mathf.Max(inBlockMost, inBlk); if (firstClimb < 0f && rig.Climbs > c0) firstClimb = Time.time - t0;
                    if (!still && rig.Climbs > c0 && Time.time - t0 > firstClimb + 0.5f) { still = true; yield return GateInput.LookAt(cam, me + Vector3.back * 4f + Vector3.down * 0.4f, 2f); yield return ScreenStill("floor/floor_d_1m_floor_swarm", "FLOOR-1 d: he stands on a 1 m floor (a 3x3 block capped); bodies at its south side; his camera"); }
                    yield return null;
                }
                int brokenB = blk.Count(k => g.PieceAt(slab, k, 0) == null);
                Debug.Log($"LOOPC FLOOR d: 30 s, 8 sent at him on the 1 m floor: climbs started {rig.Climbs - c0} (first at {firstClimb:0.0} s), done {rig.ClimbsDone - d0}; inside the block's cells most {inBlockMost} at once, their feet at most {upMost:0.00} m over the ground; frames by what they did there: {string.Join(", ", modes.Select(kv => kv.Key + " " + kv.Value))}; bites on him {(life ? life.Bites - b0 : -1)}, gnaws {(life ? life.Gnaws - g0 : -1)}, block pieces broken {brokenB}, units fallen {slab.Floors.Count(f => !f || !f.Standing)}");
                Check(true, "d: facts only (logged)");
            }

            // ===== g: the cost: 80 alive near, the floors standing =====
            {
                rig.Clear(); var me = pl.transform.position; var at = me + Vector3.forward * 24f; at.y = Gy(at);
                rig.SpawnGroup(at, me - at, 80, SwarmRig.Shape.Clump); yield return Seconds(1f);
                // the same 36-unit 6x6 floor as the director's, then the same 10 s with no floor (A/B: the floor's own cost)
                foreach (var k in poles) { Put(k, 0); Put(k, 1); }
                int laidG = LayAll(all36, 2); yield return Frames(4);
                IEnumerator Bench(List<float> ms) { float t0 = Time.time; while (Time.time - t0 < 10f) { Hold(); ms.Add(Time.unscaledDeltaTime * 1000f); yield return null; } }
                var on = new List<float>(); yield return Bench(on); int floorsOn = slab.Floors.Count(f => f && f.Standing);
                foreach (var f in slab.Floors.ToList()) if (f) Object.DestroyImmediate(f.gameObject); slab.Floors.Clear(); g.Support(slab, slab.At);
                var off = new List<float>(); yield return Bench(off);
                int alive = 0; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) alive++;
                Debug.Log($"LOOPC FLOOR g: {alive} alive at the end, {slab.Walls.Count} wall pieces: with {floorsOn} floor units frame mean {on.Average():0.0} ms, p95 {Pq(on, 0.95f):0.0}; with none {off.Average():0.0} / {Pq(off, 0.95f):0.0} ms");
            }
            ClearAll(); Done();
        }
    }
}
