using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Loop.Grid;
using GE.Survival.Loop.GunPlay;
using GE.Survival.Loop.Siege;
using GE.Survival.Swarm;
using UnityEngine;

namespace GE.Survival.Loop.EditorTools
{
    // SWARM-3 on the REAL GRID-2 fence (Lead 12-19): our pieces are 1.0 m a level (a plank arm 0.875 m, a pole 1.0 m), Coder 4
    // tested 1.2 m blocks. On an 8 m slab in the siege scene, a square pen of wall pieces 5 cells round him, bodies sent at him:
    //   a  1 high: they climb it (about 1.5 s each), the scrabble heard
    //   b  2 high: no climb; they go round or gnaw (the time to the first gap)
    //   c  he stands on a 2-high stack (3x3 block): no bites while it stands
    //   d  pole vs plank arm: stubs out on every other piece put a pole there; climbs over each kind
    //   e  a window (3 wide x 3 high, the middle empty) in a 3-high pen: none through it, none climb into it
    //   f  x1.5 bodies: none end up standing on top of a 1-high fence or inside it
    //   Unity -projectPath . -executeMethod GE.Survival.Loop.EditorTools.LoopTools.Swarm3Gate -logFile <log>   (Survival_SiegePlay)
    public static partial class LoopTools
    {
        public static void Swarm3Gate() { GateGo(Swarm3Run(), SiegePlayScenePath, MakeSiegePlay); }

        sealed class S3Watch { public int climbs, climbsPreGap = -1, done, scrabbleFrames, insideMost, onTopMost, onTopFrames, bites, gnaws, broken, inWindow; public float firstIn = -1f, firstGap = -1f, tMin = 99f, tMax; public string onTopWho = ""; }

        static IEnumerator Swarm3Run()
        {
            float t = Time.time; LoopGun gun = null; GridBuild g = null; SiegeRules rules = null; SwarmRig rig = null;
            while ((W == null || !W.Ready || I == null || I.Inv == null || (gun = Object.FindAnyObjectByType<LoopGun>()) == null || !gun.Ready || (g = Object.FindAnyObjectByType<GridBuild>()) == null || (rules = Object.FindAnyObjectByType<SiegeRules>()) == null || rules.StartAt == Vector3.zero || (rig = Object.FindAnyObjectByType<SwarmRig>()) == null) && Time.time - t < 180f) yield return null;
            if (rules == null || g == null || rig == null || gun == null) { Check(false, "the siege scene did not come up"); Done(); yield break; }
            var o = O; var cam = o.Valley.Camera; var pl = o.Valley.Player; var cb = Object.FindAnyObjectByType<ColdBody>(); var life = Object.FindAnyObjectByType<SwarmLife>();
            Directory.CreateDirectory(Out + "swarm3");
            Time.captureFramerate = 30;
            GateInput.Begin(); yield return null; yield return null; yield return GateInput.Click(); yield return null;
            var G = o.Valley.Ground;
            Debug.Log($"LOOPC SWARM3 settings: climb wall up to {rig.settings.climbWallM:0.00} m, climb {rig.settings.climbWallS:0.00} s, climb cost {rig.settings.climbWallCost}; body x{rig.SizeK:0.00} ({rig.BodyM.x:0.00} x {rig.BodyM.y:0.00} x {rig.BodyM.z:0.00} m); our piece: plank arm {GridWall.ArmH:0.000} m, pole {GridWall.PoleH:0.000} m, a level {GridWall.LevelH:0.0} m");

            // the flattest spot within 40 m of the start for an 8 m slab
            Vector3 best = rules.StartAt; float bestSpread = float.MaxValue;
            for (int i = -4; i <= 4; i++) for (int j = -4; j <= 4; j++)
            {
                var c = rules.StartAt + new Vector3(i * 10f, 0f, j * 10f); float lo = float.MaxValue, hi = float.MinValue;
                for (int a = -8; a <= 8; a += 2) for (int b = -8; b <= 8; b += 2) { float h = G.SurfaceHeight(c.x + a, c.z + b); lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h); }
                if (hi - lo < bestSpread) { bestSpread = hi - lo; best = c; }
            }
            best.y = G.SurfaceHeight(best.x, best.z);
            var slab = g.SetSlab(best, 0f, g.bigSlabR); yield return Frames(4);
            int valid = slab.Cells.Count(kv => kv.Value.Valid);
            Debug.Log($"LOOPC SWARM3 the slab at {best} (spread {bestSpread:0.00} m over 16 m): {slab.Cells.Count} cells, {valid} flat");
            var mid = g.CellWorld(slab, Vector2.zero); mid.y = G.SurfaceHeight(mid.x, mid.z);
            var walls = new List<GridWall>();
            void Clear() { foreach (var w in walls) if (w) { slab.Walls.Remove(w); Object.DestroyImmediate(w.gameObject); } walls.Clear(); rig.Clear(); }
            GridWall Put(Vector2Int k, int lv) { if (!slab.Cells.TryGetValue(k, out var c) || !c.Valid) return null; var w = g.SetWall(slab, k, lv); if (w) walls.Add(w); return w; }
            List<Vector2Int> Ring(int r) { var l = new List<Vector2Int>(); for (int i = -r; i <= r; i++) for (int j = -r; j <= r; j++) if (Mathf.Max(Mathf.Abs(i), Mathf.Abs(j)) == r) l.Add(new Vector2Int(i, j)); return l; }
            void Hold() { if (cb) { cb.Hold = true; cb.Health = 100f; cb.Warmth = 100f; } gun.GateHeal(); GateInput.Mouse(false); }
            bool Inside(Vector3 p, int r) { var d = Quaternion.Euler(0f, -slab.Yaw, 0f) * (p - slab.At); return Mathf.Abs(d.x) < r - 0.5f && Mathf.Abs(d.z) < r - 0.5f; }
            // a body on top of a standing piece or inside one: its foot point inside the piece's bounds (flat), or its feet well above the ground
            string OnTop(int k)
            {
                var p = rig.Pos[k]; float gy = G.SurfaceHeight(p.x, p.z);
                if (p.y - gy > 0.35f) return $"feet {p.y - gy:0.00} m up";
                foreach (var w in walls) { if (!w || !w.Blocking) continue; var b = w.Bounds; b.Expand(new Vector3(-0.05f, 0f, -0.05f)); var q = new Vector3(p.x, b.center.y, p.z); if (b.Contains(q)) { var lp = Quaternion.Euler(0f, -slab.Yaw, 0f) * (p - w.transform.position); return $"inside the {w.ShapeName} piece at ({w.K.x},{w.K.y}) level {w.Level} (its box {b.size.x:0.00} x {b.size.z:0.00}; the body {lp.x:+0.00;-0.00} / {lp.z:+0.00;-0.00} m off its middle, mode {rig.Doing[k]}, hunt {(life ? life.HuntOf(k) : -9)}, climbing {rig.Climbing(k)})"; } }
                return null;
            }
            int Scrabbling() { int n = 0; foreach (var s in Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None)) if (s.isPlaying && s.clip && s.clip.name.StartsWith("swarm_scrabble_wood")) n++; return n; }
            IEnumerator Send(int n, float fromDeg)
            {
                var dir = Quaternion.Euler(0f, fromDeg, 0f) * Vector3.forward; var at = mid + dir * 22f; at.y = G.SurfaceHeight(at.x, at.z);
                rig.SpawnGroup(at, mid - at, n, SwarmRig.Shape.Clump); yield return null;
            }
            IEnumerator Watch(S3Watch wt, float s, int pen, System.Func<bool> stop = null, System.Action each = null)
            {
                int c0 = rig.Climbs, d0 = rig.ClimbsDone, b0 = life ? life.Bites : 0, g0 = life ? life.Gnaws : 0; rig.ClimbSMin = 99f; rig.ClimbSMax = 0f; float t0 = Time.time;
                while (Time.time - t0 < s && (stop == null || !stop()))
                {
                    Hold(); each?.Invoke();
                    if (Scrabbling() > 0) wt.scrabbleFrames++;
                    int inside = 0, onTop = 0;
                    for (int k = 0; k < rig.Count; k++)
                    {
                        if (!rig.IsAlive(k)) continue;
                        if (Inside(rig.Pos[k], pen) && !rig.Climbing(k)) inside++;
                        if (rig.Climbing(k)) continue; var why = OnTop(k); if (why != null) { onTop++; if (wt.onTopWho == "") wt.onTopWho = $"body {k}: {why} at t {Time.time - t0:0.0} s"; }
                    }
                    wt.insideMost = Mathf.Max(wt.insideMost, inside); wt.onTopMost = Mathf.Max(wt.onTopMost, onTop); if (onTop > 0) wt.onTopFrames++;
                    if (inside > 0 && wt.firstIn < 0f) wt.firstIn = Time.time - t0;
                    if (wt.firstGap < 0f && walls.Any(w => !w || !w.Blocking)) { wt.firstGap = Time.time - t0; wt.climbsPreGap = rig.Climbs - c0; }
                    yield return null;
                }
                wt.climbs += rig.Climbs - c0; if (wt.climbsPreGap < 0) wt.climbsPreGap = rig.Climbs - c0; wt.done += rig.ClimbsDone - d0; wt.bites += (life ? life.Bites : 0) - b0; wt.gnaws += (life ? life.Gnaws : 0) - g0; wt.broken = walls.Count(w => !w || !w.Blocking);
                if (rig.ClimbsDone > d0) { wt.tMin = Mathf.Min(wt.tMin, rig.ClimbSMin); wt.tMax = Mathf.Max(wt.tMax, rig.ClimbSMax); }
            }
            IEnumerator EyeStills(string name, string note)
            {
                var pp = pl.transform.position; var f0 = Vector3.ProjectOnPlane(mid + Vector3.forward * 22f - pp, Vector3.up).normalized; if (f0.sqrMagnitude < 0.1f) f0 = Vector3.forward;
                yield return GateInput.LookAt(cam, pp + Vector3.up * 1.4f + f0 * 10f, 1.5f); yield return Frames(3); yield return ScreenStill($"swarm3/{name}", note);
            }
            var seenC = new HashSet<int>();
            void Kinds(ref int pole, ref int arm)
            {
                for (int k = 0; k < rig.Count; k++)
                {
                    if (!rig.IsAlive(k) || !rig.Climbing(k)) { seenC.Remove(k); continue; }
                    if (!seenC.Add(k)) continue;
                    var p = rig.Pos[k]; GridWall near = null; float nd = 9f; foreach (var w in walls) { if (!w) continue; float d = FlatD(w.transform.position, p); if (d < nd) { nd = d; near = w; } }
                    if (near != null) { if (near.HasPole) pole++; else arm++; }
                }
            }
            // a piece left in the air: standing, level > 0, nothing standing under it in its cell
            int Floaters() { int n = 0; foreach (var w in walls) if (w && w.Blocking && w.Level > 0 && g.PieceAt(slab, w.K, w.Level - 1) == null) n++; return n; }
            // where they go over: the pen cell nearest each climb's start (SWARM-3b: spread along the fence)
            var spots = new HashSet<Vector2Int>(); var seenS = new HashSet<int>(); float spreadM = 0f; var spotPos = new List<Vector3>();
            void Spots()
            {
                for (int k = 0; k < rig.Count; k++)
                {
                    if (!rig.IsAlive(k) || !rig.Climbing(k)) { seenS.Remove(k); continue; }
                    if (!seenS.Add(k)) continue;
                    GridWall near = null; float nd = 9f; foreach (var w in walls) { if (!w) continue; float d = FlatD(w.transform.position, rig.Pos[k]); if (d < nd) { nd = d; near = w; } }
                    if (near != null && spots.Add(near.K)) { foreach (var q in spotPos) spreadM = Mathf.Max(spreadM, FlatD(q, near.transform.position)); spotPos.Add(near.transform.position); }
                }
            }
            pl.Place(mid + Vector3.up * 0.2f, 0f); yield return Frames(10);

            // ===== a + f: 1 high, a closed pen 5 cells round him; 8 bodies from the north =====
            foreach (var k in Ring(5)) Put(k, 0);
            yield return Frames(6);
            int lowCells = walls.Count; float topMax = walls.Max(w => w.Bounds.max.y - G.SurfaceHeight(w.Mid.x, w.Mid.z));
            Debug.Log($"LOOPC SWARM3 a: the 1-high pen: {walls.Count} pieces (ring of 40 cells), the highest top {topMax:0.00} m over the ground; the swarm reads {walls.Count(w => rig.WallTopAt(w.Mid) - G.SurfaceHeight(w.Mid.x, w.Mid.z) <= rig.settings.climbWallM)} as low");
            var A = new S3Watch(); bool stillA = false; int aPole = 0, aArm = 0; seenC.Clear();
            yield return Send(16, 0f);
            {   // the eye still while they go over: his camera, level, toward them (SWARM-3b: spread along the fence)
                float tw = Time.time; while (Time.time - tw < 25f) { Hold(); Spots(); int cl = 0; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && rig.Climbing(k)) cl++; if (cl >= 3) break; yield return null; }
                yield return EyeStills("swarm3_a_1high_over", $"SWARM-3b on our fence: 1 high ({topMax:0.00} m): going over at {spots.Count} places so far; his camera, level");
                stillA = true;
            }
            yield return Watch(A, 30f, 5, null, () => { Kinds(ref aPole, ref aArm); Spots(); });
            Debug.Log($"LOOPC SWARM3 a: 30 s, 16 sent: went over at {spots.Count} cells, {spreadM:0.0} m apart at most; {A.climbs} climbs started, {A.done} done, each {A.tMin:0.00}-{A.tMax:0.00} s; scrabble heard {A.scrabbleFrames} frames; inside the pen most {A.insideMost} (first at {A.firstIn:0.0} s); gnaws {A.gnaws}, pieces broken {A.broken}; on top / inside a piece most {A.onTopMost} ({A.onTopFrames} frames) {A.onTopWho}; over a pole piece {aPole}, over a plank-arm piece {aArm} (the pen: {walls.Count(w => w.HasPole)} with a pole, {walls.Count(w => !w.HasPole)} arm only)");
            Check(lowCells >= 36 && A.done >= 8 && A.tMin >= rig.settings.climbWallS - 0.2f && A.tMax <= rig.settings.climbWallS + 0.5f && A.scrabbleFrames > 0 && A.insideMost >= 8, $"a: 1-high fence ({topMax:0.00} m): {A.done} climbed over in {A.tMin:0.00}-{A.tMax:0.00} s (slider {rig.settings.climbWallS:0.0}), scrabble heard ({A.scrabbleFrames} frames), {A.insideMost} inside");
            Check(spots.Count >= 4, $"a: spread: over at {spots.Count} cells, {spreadM:0.0} m apart at most");
            Check(A.onTopMost == 0, $"f: x{rig.SizeK:0.00} bodies standing on top of / inside a 1-high piece: {A.onTopMost} ({A.onTopWho})");

            // ===== d: pole vs plank arm: stubs out on every other piece of the north side put a pole there =====
            Clear(); yield return Frames(4);
            foreach (var k in Ring(5)) Put(k, 0);
            var poleCells = new HashSet<Vector2Int>();
            for (int i = -4; i <= 4; i++) { if (Put(new Vector2Int(i, 6), 0)) poleCells.Add(new Vector2Int(i, 5)); }
            yield return Frames(6);
            var northPieces = walls.Where(w => w && w.K.y == 5 && Mathf.Abs(w.K.x) <= 4).ToList();
            Debug.Log($"LOOPC SWARM3 d: the north side: {northPieces.Count(w => w.HasPole)} pieces with a pole (1.0 m), {northPieces.Count(w => !w.HasPole)} plank arm only (0.875 m)");
            int overPole = 0, overArm = 0; seenC.Clear(); var D = new S3Watch();
            yield return Send(10, 0f);
            yield return Watch(D, 30f, 5, null, () => Kinds(ref overPole, ref overArm));
            Debug.Log($"LOOPC SWARM3 d: 30 s, 10 sent: {D.climbs} climbs: over a pole piece {overPole}, over a plank-arm piece {overArm}; done {D.done}, {D.tMin:0.00}-{D.tMax:0.00} s; inside most {D.insideMost}; on top {D.onTopMost} {D.onTopWho}");
            Check(overPole + aPole > 0 && overArm + aArm > 0, $"d: they climb both: over a pole {overPole + aPole}, over a plank arm {overArm + aArm} (1-high pen {aPole}/{aArm}, the pole side {overPole}/{overArm})");
            Check(D.onTopMost == 0, $"f: (pole/arm pen) none on top / inside: {D.onTopMost} ({D.onTopWho})");

            // ===== b: 2 high: no climb; round or gnaw, the time to the first gap =====
            Clear(); yield return Frames(4);
            foreach (var k in Ring(5)) { Put(k, 0); Put(k, 1); }
            yield return Frames(6);
            float topB = walls.Max(w => w.Bounds.max.y - G.SurfaceHeight(w.Mid.x, w.Mid.z));
            var B = new S3Watch();
            yield return Send(8, 0f);
            yield return Watch(B, 45f, 5);
            Debug.Log($"LOOPC SWARM3 b: the 2-high pen ({walls.Count} pieces, top {topB:0.00} m): 45 s, 8 sent: climbs {B.climbs} ({B.climbsPreGap} before the first gap); gnaws {B.gnaws}, first gap at {B.firstGap:0.0} s, broken {B.broken}; first inside at {B.firstIn:0.0} s, most {B.insideMost}; on top {B.onTopMost} {B.onTopWho}");
            yield return EyeStills("swarm3_b_2high_gnawed", $"SWARM-3 on our fence: 2 high ({topB:0.00} m): no climb; gnawed (first gap {B.firstGap:0.0} s); his camera, level");
            // a climb is fine once a gap is gnawed (the stack is lower there): count only climbs before the first gap
            Check(B.climbsPreGap == 0 && (B.firstIn < 0f || (B.firstGap >= 0f && B.firstIn >= B.firstGap)), $"b: 2-high fence: no climb before a gap ({B.climbsPreGap}), none inside before it (first gap {B.firstGap:0.0} s, first inside {B.firstIn:0.0} s); climbs after a gap {B.climbs - B.climbsPreGap}");

            // ===== c: he stands on a 2-high stack (a 3x3 block), no bites while it stands =====
            Clear(); yield return Frames(4);
            for (int i = -1; i <= 1; i++) for (int j = -1; j <= 1; j++) { Put(new Vector2Int(i, j), 0); Put(new Vector2Int(i, j), 1); }
            yield return Frames(6);
            var topPiece = walls.FirstOrDefault(w => w && w.K == Vector2Int.zero && w.Level == 1);
            float standY = topPiece ? topPiece.Bounds.max.y : mid.y + 2f;
            pl.Teleport(new Vector3(mid.x, standY + 0.05f, mid.z), 0f); yield return Frames(20);
            float upBy = pl.transform.position.y - G.SurfaceHeight(mid.x, mid.z);
            Debug.Log($"LOOPC SWARM3 c: he stands on the 3x3 block 2 high: feet {upBy:0.00} m over the ground ({walls.Count} pieces)");
            var C = new S3Watch(); int bitesStanding = 0; float standS = 0f; int b0c = life ? life.Bites : 0;
            yield return Send(8, 0f);
            yield return Watch(C, 40f, 0, null, () =>
            {
                bool stands = walls.All(w => w && w.Blocking) && pl.transform.position.y - G.SurfaceHeight(mid.x, mid.z) > 1.5f;
                int nb = (life ? life.Bites : 0) - b0c; b0c = life ? life.Bites : 0;
                if (stands) { bitesStanding += nb; standS += Time.deltaTime; }
            });
            Debug.Log($"LOOPC SWARM3 c: 40 s on the block: bites while it all stood and he was up {bitesStanding} (over {standS:0.0} s); bites in all {C.bites}; gnaws {C.gnaws}, first gap at {C.firstGap:0.0} s; climbs {C.climbs} ({C.climbsPreGap} before the first gap); on top {C.onTopMost} {C.onTopWho}");
            yield return EyeStills("swarm3_c_on_stack", $"SWARM-3: he stands on a 2-high stack ({upBy:0.00} m up): bites while it stands {bitesStanding}; his camera, level");
            Check(upBy > 1.5f && standS > 5f && bitesStanding == 0, $"c: on a 2-high stack ({upBy:0.00} m up, {standS:0.0} s while it stood): bites {bitesStanding}");

            // ===== e0: the control: a 3-high pen without a window (do they gnaw it?) =====
            Clear(); yield return Frames(4);
            pl.Place(mid + Vector3.up * 0.2f, 0f); yield return Frames(10);
            foreach (var k in Ring(5)) for (int lv = 0; lv < 3; lv++) Put(k, lv);
            yield return Frames(30);
            var E0 = new S3Watch(); int floatMost = 0, cas0 = life ? life.CascadeBreaks : 0; bool e0Still = false; float gapAt = -1f;
            yield return Send(8, 0f);
            float t0e = Time.time; int g0e = life ? life.Gnaws : 0;
            while (Time.time - t0e < 90f)
            {
                Hold(); floatMost = Mathf.Max(floatMost, Floaters());
                if (gapAt < 0f && walls.Any(w => !w || !w.Blocking)) gapAt = Time.time - t0e;
                int inside = 0; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && Inside(rig.Pos[k], 5) && !rig.Climbing(k)) inside++;
                E0.insideMost = Mathf.Max(E0.insideMost, inside); if (inside > 0 && E0.firstIn < 0f) E0.firstIn = Time.time - t0e;
                if (!e0Still && gapAt >= 0f && Time.time - t0e > gapAt + 2f)
                {   // the column dropped: his camera, level, at the gap
                    e0Still = true; var gw = walls.FirstOrDefault(w => !w || !w.Blocking); var gp = gw ? gw.transform.position : mid + Vector3.forward * 5f;
                    yield return GateInput.LookAt(cam, pl.transform.position + Vector3.up * 1.4f + Vector3.ProjectOnPlane(gp - pl.transform.position, Vector3.up).normalized * 10f, 1.5f); yield return Frames(3);
                    yield return ScreenStill("swarm3/swarm3_e0_3high_column_down", $"SWARM-3b: a 3-high pen of our pieces: the column gnawed out at {gapAt:0.0} s, nothing left hanging ({Floaters()} in the air); his camera, level");
                }
                if (E0.firstIn >= 0f && Time.time - t0e > E0.firstIn + 5f) break;
                yield return null;
            }
            E0.gnaws = (life ? life.Gnaws : 0) - g0e; int brokenE0 = walls.Count(w => !w || !w.Blocking);
            Debug.Log($"LOOPC SWARM3 e0: the 3-high pen, no window ({walls.Count} pieces): {Time.time - t0e:0} s: gnaws {E0.gnaws}, first gap at {gapAt:0.0} s, broken {brokenE0} (cascade breaks {(life ? life.CascadeBreaks - cas0 : 0)}); pieces in the air most {floatMost}, Grid's hanging count now {g.Hanging(slab)}; first inside at {E0.firstIn:0.0} s, most {E0.insideMost}");
            Check(gapAt >= 0f && E0.insideMost >= 1 && floatMost == 0, $"e0: a 3-high pen of our pieces gnawed in: gap at {gapAt:0.0} s, {E0.insideMost} inside, pieces left in the air {floatMost}");

            // ===== e: a window (3 wide x 3 high, the middle empty) in the north side of a 3-high pen =====
            Clear(); yield return Frames(4);
            pl.Place(mid + Vector3.up * 0.2f, 0f); yield return Frames(10);
            foreach (var k in Ring(5)) for (int lv = 0; lv < 3; lv++) { if (k == new Vector2Int(0, 5) && lv == 1) continue; Put(k, lv); }
            yield return Frames(30);
            var over = walls.FirstOrDefault(w => w && w.K == new Vector2Int(0, 5) && w.Level == 2);
            float hole0 = mid.y + 1f, hole1 = mid.y + 2f; var holeAt = g.CellWorld(slab, new Vector2(0f, 5f));
            Debug.Log($"LOOPC SWARM3 e: the 3-high pen with a window at (0,5) level 2 (the piece over it {(over && over.Blocking ? "stands" : "fell / none")}); the swarm reads the window column top {rig.WallTopAt(holeAt) - G.SurfaceHeight(holeAt.x, holeAt.z):0.00} m");
            var E = new S3Watch(); int inHole = 0;
            yield return Send(8, 0f);
            yield return Watch(E, 45f, 5, () => E.firstGap >= 0f, () =>
            {
                for (int k = 0; k < rig.Count; k++) { if (!rig.IsAlive(k)) continue; var p = rig.Pos[k]; if (FlatD(p, holeAt) < 0.6f && p.y - G.SurfaceHeight(p.x, p.z) > 0.4f) inHole++; }
            });
            var eModes = new System.Text.StringBuilder(); for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) eModes.Append($"[{FlatD(rig.Pos[k], holeAt):0.0} m from the window, {FlatD(rig.Pos[k], mid):0.0} from him, {rig.Doing[k]}, hunt {(life ? life.HuntOf(k) : -9)}] ");
            Debug.Log($"LOOPC SWARM3 e bodies: {eModes}");
            float eNear = 0f; int eN = 0; for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k)) { eN++; eNear += FlatD(rig.Pos[k], mid); } eNear = eN > 0 ? eNear / eN : -1f;
            Debug.Log($"LOOPC SWARM3 e: {eN} alive, {eNear:0.0} m from him on the mean; up to 45 s (or the first gap at {E.firstGap:0.0} s): climbs {E.climbs}; bites {E.bites}; in the window {inHole} frames; inside the pen most {E.insideMost} (first {E.firstIn:0.0} s); gnaws {E.gnaws}");
            yield return EyeStills("swarm3_e_window", $"SWARM-3: a window (3x3, the middle empty) in a 3-high pen: climbs {E.climbs}, in the window {inHole}; his camera, level");
            Check(over && E.climbs == 0 && inHole == 0 && (E.firstIn < 0f || (E.firstGap >= 0f && E.firstIn >= E.firstGap)), $"e: the window: climbs {E.climbs}, in the window {inHole} frames, inside before a gap {(E.firstIn >= 0f && (E.firstGap < 0f || E.firstIn < E.firstGap) ? "YES" : "no")}");

            Clear();
            Done();
        }
    }
}
