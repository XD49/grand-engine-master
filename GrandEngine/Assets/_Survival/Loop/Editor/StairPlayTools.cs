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
    // STAIR-1 (director 12-20, "for me only") on an 8 m slab in the siege scene:
    //   s  placing: by the real aim and left mouse beside a 1 m floor: it faces the floor by itself, 3 sticks; R turns it
    //   1  walk up with W only (no Space, no climb) onto a 1 m floor
    //   2  a straight run to a 2 m floor: stair, then a stair on a wall piece, then the floor (held by the stair's top)
    //   t  the turn: stair, a 1 m wall-top landing, a stair at 90 degrees on a wall piece, a 2 m floor
    //   x  he stands on the level-2 stair, the piece under it breaks: the stair drops (Grid's rule), he falls; the 2 m floor held
    //      only by that stair's top crumbles
    //   r  the rules: nothing on a stair, no ammo box on it, take-back refused while a floor rests on its top step, the step slider
    //   w  the swarm: a stair is a 1 m wall to them (BreakCells, the height query, the flow map): what bodies do at it (facts)
    //   Unity -projectPath . -executeMethod GE.Survival.Loop.EditorTools.LoopTools.StairGate -logFile <log>   (Survival_SiegePlay)
    public static partial class LoopTools
    {
        public static void StairGate() { GateGo(StairRun(), SiegePlayScenePath, MakeSiegePlay); }

        static IEnumerator StairRun()
        {
            float t = Time.time; LoopGun gun = null; GridBuild g = null; SiegeRules rules = null; SwarmRig rig = null;
            while ((W == null || !W.Ready || I == null || I.Inv == null || (gun = Object.FindAnyObjectByType<LoopGun>()) == null || !gun.Ready || (g = Object.FindAnyObjectByType<GridBuild>()) == null || (rules = Object.FindAnyObjectByType<SiegeRules>()) == null || rules.StartAt == Vector3.zero || (rig = Object.FindAnyObjectByType<SwarmRig>()) == null) && Time.time - t < 180f) yield return null;
            if (rules == null || g == null || rig == null || gun == null) { Check(false, "the siege scene did not come up"); Done(); yield break; }
            var o = O; var cam = o.Valley.Camera; var pl = o.Valley.Player; var cb = Object.FindAnyObjectByType<ColdBody>(); var life = Object.FindAnyObjectByType<SwarmLife>();
            Directory.CreateDirectory(Out + "stair");
            Time.captureFramerate = 30;
            GateInput.Begin(); yield return null; yield return null; yield return GateInput.Click(); yield return null;
            var G = o.Valley.Ground; rig.Clear();
            var cc = pl.GetComponent<CharacterController>();
            Debug.Log($"LOOPC STAIR settings: step {g.stairStepM:0.00} m, {g.stairSticks} sticks; the look: {(GridWall.HasStairModel ? "Art's Stair_v01 (Resources/" + GridWall.StairModelPath + ")" : "a PLAIN WEDGE (the Art model is not in Resources/" + GridWall.StairModelPath + ")")}; his walker steps up {(cc ? cc.stepOffset : -1f):0.00} m, slope limit {(cc ? cc.slopeLimit : -1f):0} deg; climb (MoveAct) up to {(MoveAct.I ? MoveAct.I.settings.climbMaxM : -1f):0.00} m");

            // the flattest spot on the land within 40 m of the start for an 8 m slab (as FloorGate)
            Vector3 best = rules.StartAt; float bestSpread = float.MaxValue;
            for (int i = -4; i <= 4; i++) for (int j = -4; j <= 4; j++)
            {
                var c = rules.StartAt + new Vector3(i * 10f, 0f, j * 10f); float lo = float.MaxValue, hi = float.MinValue; bool on = true;
                for (int a = -12; a <= 12; a += 2) for (int b = -12; b <= 12; b += 2) if (!G.Contains(c.x + a, c.z + b)) on = false;
                if (!on) continue;
                for (int a = -8; a <= 8; a += 2) for (int b = -8; b <= 8; b += 2) { float h = G.SurfaceHeight(c.x + a, c.z + b); lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h); }
                if (hi - lo < bestSpread) { bestSpread = hi - lo; best = c; }
            }
            best.y = G.SurfaceHeight(best.x, best.z);
            var slab = g.SetSlab(best, 0f, g.bigSlabR); yield return Frames(4);
            Debug.Log($"LOOPC STAIR the slab at {best} (spread {bestSpread:0.00} m over 16 m): {slab.Cells.Count} cells, {slab.Cells.Count(kv => kv.Value.Valid)} flat");
            void Hold() { if (cb) { cb.Hold = true; cb.Health = 100f; cb.Warmth = 100f; } gun.GateHeal(); }
            Vector3 Cell(Vector2Int k) => slab.Cells.TryGetValue(k, out var c) ? c.At : g.CellWorld(slab, k);
            float Gy(Vector3 p) => G.SurfaceHeight(p.x, p.z);
            GridWall Put(Vector2Int k, int lv) => g.SetWall(slab, k, lv);
            GridWall Stair(Vector2Int k, int lv, int face) => g.SetWall(slab, k, lv, face);
            GridFloor Lay(Vector2Int k, int lv) { float top = g.BaseY(slab, k, lv); foreach (var d in GridWall.D4) { var f = g.FloorAt(slab, k + d, lv); if (f) { top = f.TopY; break; } } if (g.PieceAt(slab, k, lv - 1)) top = g.BaseY(slab, k, lv); return g.FloorOk(slab, k, lv, top, out var why) ? g.SetFloor(slab, k, lv, top) : null; }
            void ClearAll()
            {
                foreach (var b in g.Boxes.ToList()) { if (b.C != null && b.C.Box == b) b.C.Box = null; g.Boxes.Remove(b); if (b.Root) Object.DestroyImmediate(b.Root.gameObject); }
                foreach (var f in slab.Floors.ToList()) if (f) Object.DestroyImmediate(f.gameObject); slab.Floors.Clear();
                foreach (var w in slab.Walls.ToList()) if (w) Object.DestroyImmediate(w.gameObject); slab.Walls.Clear();
                rig.Clear();
            }
            // he walks with W only toward a point (the camera on it), till he is within 0.3 m of it flat or the time is up; the
            // biggest rise in one frame (a bob) and any climb are read
            float bobMost = 0f; int climbs0 = 0;
            // over: a place to watch on the way (the landing); overBest = his height off overY nearest to it while over it (a step's foot
            // at its edge does not count: he is on that step then)
            System.Func<Vector3, bool> over = null; float overY = 0f, overBest = float.MaxValue;
            IEnumerator Walk(Vector3 to, float maxS)
            {
                yield return GateInput.LookAt(cam, to + Vector3.up * 1.4f, 2f); GateInput.Hold(Key.W, true);
                float t0 = Time.time, y = pl.transform.position.y; var from = pl.transform.position; var along = to - from; along.y = 0f; along.Normalize();
                // till he is up there by the goal (its height, within 0.8 m: the camera sits over his shoulder, so his line runs a little
                // to the side of it), or has come level with it along his line
                while (Time.time - t0 < maxS && !(Mathf.Abs(pl.transform.position.y - to.y) < 0.15f && FlatD(pl.transform.position, to) < 0.8f) && Vector3.Dot(to - pl.transform.position, along) > 0f)
                {
                    Hold(); var p = pl.transform.position; bobMost = Mathf.Max(bobMost, p.y - y); y = p.y;
                    if (over != null && over(p) && Mathf.Abs(p.y - overY) < Mathf.Abs(overBest)) overBest = p.y - overY;
                    if (Time.frameCount % 15 == 0) { var cf = cam.transform.forward; Debug.Log($"LOOPC STAIR walk: at {p} ({FlatD(p, to):0.00} m to go, {p.y - to.y:+0.00;-0.00} m to the goal's height), cam fwd {cf}, to the goal {(to - p).normalized}, act {(MoveAct.I ? MoveAct.I.Now.ToString() : "?")}"); }
                    yield return null;
                }
                GateInput.Hold(Key.W, false); yield return Frames(10);
            }
            IEnumerator Eye(Vector3 stand, Vector3 look, string name, string note)
            {
                pl.Place(stand + Vector3.up * 0.1f, 0f); yield return Frames(8);
                yield return GateInput.LookAt(cam, look, 1.5f); yield return Frames(4); yield return ScreenStill("stair/" + name, note);
            }
            string Up(float y, Vector2Int k) => $"{y - Cell(k).y:0.00} m";

            // ===== s + 1: a 1 m floor (2 walls, 2 units); the stair by the real aim beside it; he walks up with W only =====
            var F1 = new Vector2Int(-1, 3); var F2 = F1 + Vector2Int.right; var S1 = F1 + Vector2Int.left;
            Put(F1, 0); Put(F2, 0); Lay(F1, 1); Lay(F2, 1); yield return Frames(4);
            pl.Place(Cell(S1 + new Vector2Int(-1, -2)) + Vector3.up * 0.2f, 0f); yield return Frames(8);
            g.Hold(GridBuild.Piece.Stair); yield return Frames(2);
            yield return GateInput.LookAt(cam, Cell(S1) + Vector3.up * 0.02f, 0.5f); yield return Frames(4);
            int faceAuto = g.AimFace; bool okAuto = g.AimOk; string whyAuto = g.AimWhy;
            // the real R key (the gun reads it too): a magazine part spent first, so a reload would show
            gun.GateEmpty(); int mag0 = gun.InMag, magsR0 = gun.Mags + gun.RifleMags;
            yield return GateInput.Tap(Key.R); yield return Frames(2); int faceTurned = g.AimFace; bool reloadedInBuild = gun.Reloading;
            for (int i = 0; i < 3; i++) { yield return GateInput.Tap(Key.R); yield return Frames(2); reloadedInBuild |= gun.Reloading; } // 4 turns: back round
            int faceBack = g.AimFace, mags0 = gun.Mags + gun.RifleMags;
            int sticks0 = I.Inv.CountOf("stick"), laid0 = g.StairsLaid; GridBuild.GateLeft = true; yield return Frames(4);
            var s1 = g.PieceAt(slab, S1, 0); int paid = sticks0 - I.Inv.CountOf("stick");
            g.Hold(GridBuild.Piece.None); yield return Frames(4);
            // out of the build mode the same R reloads (the empty magazine fills)
            yield return GateInput.Tap(Key.R); bool reloadStarted = gun.Reloading; float rt = Time.time; while (Time.time - rt < 4f && gun.Reloading) yield return null; yield return Frames(2);
            Check(!reloadedInBuild && mags0 == magsR0 && reloadStarted && !gun.Reloading && gun.InMag > mag0, $"s: R out of the build mode reloads: started {reloadStarted}, the magazine {mag0} -> {gun.InMag} in {Time.time - rt:0.0} s; in the build mode it did not ({(reloadedInBuild ? "RELOADED" : "no reload")})");
            Check(okAuto && g.StairsLaid == laid0 + 1 && s1 && s1.Stair && paid == g.stairSticks, $"s: a stair by the real aim and left mouse beside the 1 m floor: {(s1 && s1.Stair ? "set" : "NOT set (" + whyAuto + ")")}, it took {paid} sticks");
            Check(faceAuto == 0 && s1 && s1.Face == 0, $"s: it faced the floor beside it by itself: aim face {faceAuto} (0 = +x, the floor's side), set face {(s1 ? s1.Face : -1)}");
            Check(faceTurned != faceAuto && faceBack == faceAuto && !reloadedInBuild, $"s: the real R turns it a quarter ({faceAuto} -> {faceTurned}), 4 turns back to {faceBack}; R did not reload the gun in the build mode ({(gun.Reloading ? "RELOADING" : "no reload")})");
            {
                var start = Cell(S1 + Vector2Int.left * 3); pl.Place(start + Vector3.up * 0.2f, 90f); yield return Frames(10);
                bobMost = 0f; climbs0 = MoveAct.I ? MoveAct.I.Climbs : 0; var target = Cell(F2); target.y = g.FloorAt(slab, F2, 1).TopY;
                yield return Walk(target, 8f);
                var p = pl.transform.position; var onF = g.FloorAt(slab, F2, 1); float off = p.y - onF.TopY;
                Check(Mathf.Abs(off) < 0.15f && FlatD(p, target) < 0.9f && (MoveAct.I ? MoveAct.I.Climbs : 0) == climbs0, $"1: W only, up the stair onto the 1 m floor ({Up(onF.TopY, F2)}): he stands {off:+0.00;-0.00} m off its top, {FlatD(p, target):0.00} m from the goal; climbs {(MoveAct.I ? MoveAct.I.Climbs - climbs0 : -1)}, no Space; the most he rose in a frame {bobMost:0.000} m");
            }
            if (s1)
            {   // the look: Art's model at scale 1: its size, its high side toward the stair's face, its top tread flush with the floor
                var rs = s1.GetComponentsInChildren<MeshFilter>(true).Where(m => m.sharedMesh && m.gameObject.activeInHierarchy && m.name != "col ramp").ToList();
                var vs = new List<Vector3>(); foreach (var m in rs) foreach (var v in m.sharedMesh.vertices) vs.Add(m.transform.TransformPoint(v));
                if (vs.Count > 0)
                {
                    float y0 = s1.transform.position.y, yTop = vs.Max(v => v.y), ySize = yTop - vs.Min(v => v.y);
                    var c = s1.transform.position; var face = g.CellWorld(slab, (Vector2)S1 + (Vector2)GridWall.D4[s1.Face] * 0.5f) - g.CellWorld(slab, S1); face.y = 0f; face.Normalize();
                    var highs = vs.Where(v => v.y > y0 + 0.8f).ToList(); float lean = highs.Count > 0 ? highs.Average(v => Vector3.Dot(v - c, face)) : -9f;
                    var fl = g.FloorAt(slab, F1, 1);
                    float sx = vs.Max(v => Vector3.Dot(v - c, face)) - vs.Min(v => Vector3.Dot(v - c, face));
                    Check(GridWall.HasStairModel, $"look: Art's Stair_v01 is the look ({(GridWall.HasStairModel ? "loaded from Resources/" + GridWall.StairModelPath : "NOT FOUND: a plain wedge")}), {vs.Count} vertices, materials {string.Join(", ", s1.GetComponentsInChildren<Renderer>().SelectMany(r => r.sharedMaterials).Select(m => m ? m.name : "none"))}");
                    Check(Mathf.Abs(ySize - 1f) < 0.05f && Mathf.Abs(sx - 1f) < 0.08f, $"look: its size at scale 1: {ySize:0.000} m high, {sx:0.000} m deep along the walk");
                    Check(lean > 0.15f, $"look: its high side is toward the stair's face (where he walks up to): the top part sits {lean:+0.00;-0.00} m that way from the middle");
                    Check(fl && Mathf.Abs(yTop - fl.TopY) < 0.03f, $"look: the top tread {yTop:0.000}, the floor top beside it {(fl ? fl.TopY : 0f):0.000}: {(fl ? yTop - fl.TopY : 0f):+0.000;-0.000} m (no stretch, no lift: scale 1)");
                }
            }
            yield return Eye(Cell(S1 + new Vector2Int(-2, -3)), Cell(S1) + Vector3.up * 0.6f, "stair_1m_floor", $"STAIR-1: a stair beside a 1 m floor ({(GridWall.HasStairModel ? "Art's Stair_v01" : "a PLAIN WEDGE: the Art model is not in")}); his camera");
            ClearAll(); yield return Frames(4);

            // ===== 2: a straight run to a 2 m floor =====
            var R0 = new Vector2Int(-3, -1); var R1 = R0 + Vector2Int.right; var R2 = R1 + Vector2Int.right; var R3 = R2 + Vector2Int.right;
            var sA = Stair(R0, 0, 0); var wR1 = Put(R1, 0); var sB = Stair(R1, 1, 0); yield return Frames(2);
            var fR2 = Lay(R2, 2); var fR3 = Lay(R3, 2); yield return Frames(4);
            Check(fR2 && fR2.Dist == 0 && fR3 && fR3.Dist == 1, $"2: the 2 m floor past the level-2 stair's top is held by it: {(fR2 ? $"dist {fR2.Dist}" : "NOT SET")} (and one more unit, dist {(fR3 ? fR3.Dist : -9)}); {Up(fR2 ? fR2.TopY : 0f, R2)} up");
            {
                pl.Place(Cell(R0 + Vector2Int.left * 3) + Vector3.up * 0.2f, 90f); yield return Frames(10);
                bobMost = 0f; climbs0 = MoveAct.I ? MoveAct.I.Climbs : 0; var target = Cell(R3); target.y = fR3.TopY;
                yield return Walk(target, 10f);
                var p = pl.transform.position; float off = p.y - fR3.TopY;
                Check(Mathf.Abs(off) < 0.15f && FlatD(p, target) < 0.9f && (MoveAct.I ? MoveAct.I.Climbs : 0) == climbs0, $"2: W only, a straight run of 2 stairs onto the 2 m floor: he stands {off:+0.00;-0.00} m off its top; climbs {(MoveAct.I ? MoveAct.I.Climbs - climbs0 : -1)}; the most he rose in a frame {bobMost:0.000} m");
                yield return Eye(Cell(R0 + new Vector2Int(-1, -4)), Cell(R1) + Vector3.up * 1.2f, "stair_2m_run", "STAIR-1: a straight run to a 2 m floor: a stair, a stair on a wall piece, the floor held by its top; his camera");
            }

            // ===== x: he stands on the level-2 stair; the piece under it breaks =====
            {
                var fw = sB.transform.rotation * new Vector3(GridWall.D4[sB.Face].x, 0f, GridWall.D4[sB.Face].y);
                pl.Teleport(sB.transform.position + fw * 0.375f + Vector3.up * 1.05f, 90f); yield return Frames(15); // on its top tread
                float y0 = pl.transform.position.y; int sag0 = g.SagDrops, fall0 = g.FloorsFallen;
                wR1.Damage(wR1.MaxHp * 10f); float tb = Time.time, yMin = y0; bool still = false;
                while (Time.time - tb < 4f)
                {
                    Hold(); yMin = Mathf.Min(yMin, pl.transform.position.y);
                    if (!still && y0 - pl.transform.position.y > 0.4f) { still = true; yield return ScreenStill("stair/stair_break_he_falls", "STAIR-1 x: the piece under the level-2 stair broke: the stair drops, he falls; his camera"); }
                    yield return null;
                }
                var hp = pl.transform.position; float up = hp.y - Gy(hp);
                Check(!sB.Blocking && g.SagDrops > sag0, $"x: the level-2 stair, its piece broken under it: {(sB.Blocking ? "STILL STANDING" : "dropped (Grid's no-hold rule)")}");
                Check(y0 - yMin > 0.8f && up < 1.2f, $"x: he fell {y0 - yMin:0.00} m with it, now {up:0.00} m over the ground (on the stair below or the ground; nothing caught him in the air)");
                Check(g.FloorsFallen - fall0 == 2, $"x: the 2 m floor held only by that stair's top crumbled: {g.FloorsFallen - fall0} of 2 units fell");
            }
            ClearAll(); yield return Frames(4);

            // ===== t: the turn with a landing =====
            {
                var T0 = new Vector2Int(-3, -3); var T1 = T0 + Vector2Int.right; var T2 = T1 + Vector2Int.up; var T3 = T2 + Vector2Int.up;
                Stair(T0, 0, 0); Put(T1, 0); Put(T2, 0); Stair(T2, 1, 2); yield return Frames(2);
                var landF = Lay(T1, 1); var fT = Lay(T3, 2); yield return Frames(4); // the landing: a floor unit on the wall top (a lone piece is a 0.5 m pole)
                pl.Place(Cell(T0 + Vector2Int.left * 3) + Vector3.up * 0.2f, 90f); yield return Frames(10);
                bobMost = 0f; climbs0 = MoveAct.I ? MoveAct.I.Climbs : 0; var land = g.CellWorld(slab, (Vector2)T1 + new Vector2(0f, -0.25f)); land.y = landF ? landF.TopY : g.PieceAt(slab, T1, 0).Top.y; // the landing's far half from the next stair
                var landC = Cell(T1); over = q => Mathf.Abs(q.x - landC.x) < 0.35f && Mathf.Abs(q.z - landC.z) < 0.5f; overY = land.y; overBest = float.MaxValue;
                yield return Walk(land, 8f);
                var target = Cell(T3); target.y = fT ? fT.TopY : land.y + 1f;
                yield return Walk(target, 8f); float landOff = overBest; over = null; // his height nearest the landing's top while over its cell, on either walk (at its edge by the next stair he is on that stair's foot, up to 0.3 m)
                var p = pl.transform.position; float off = p.y - target.y;
                Check(fT && landOff > -0.1f && landOff < 0.3f && Mathf.Abs(off) < 0.15f && FlatD(p, target) < 0.9f && (MoveAct.I ? MoveAct.I.Climbs : 0) == climbs0, $"t: W only, up a stair to a 1 m landing (a floor unit on a wall piece) ({landOff:+0.00;-0.00} m off it while over it), a quarter turn, up the next stair onto the 2 m floor ({off:+0.00;-0.00} m off it); climbs {(MoveAct.I ? MoveAct.I.Climbs - climbs0 : -1)}; the most he rose in a frame {bobMost:0.000} m");
                yield return Eye(Cell(T0 + new Vector2Int(-2, 4)), Cell(T1) + Vector3.up * 1.0f, "stair_turn_landing", "STAIR-1: the turn: a stair, a 1 m landing, a stair at 90 degrees, the 2 m floor; his camera");

                // ===== r: the rules =====
                var sT = g.PieceAt(slab, T2, 1);
                bool onTop = g.PieceOk(slab, T2, 2, out var whyTop);
                Check(!onTop && whyTop.Contains("stair"), $"r: nothing goes on a stair: {(onTop ? "ALLOWED" : "refused: " + whyTop)}");
                bool take = g.CanTake(sT, out var whyTake);
                Check(!take && whyTake.Contains("floor"), $"r: taking the stair back while a floor rests on its top step: {(take ? "ALLOWED" : "refused: " + whyTake)}");
                pl.Place(Cell(T0 + new Vector2Int(-2, -1)) + Vector3.up * 0.2f, 0f); yield return Frames(8);
                g.Hold(GridBuild.Piece.Box); yield return Frames(2); yield return GateInput.LookAt(cam, Cell(T0) + Vector3.up * 0.5f, 0.5f); yield return Frames(4);
                bool boxOk = g.AimOk; string boxWhy = g.AimWhy; g.Hold(GridBuild.Piece.None);
                Check(!boxOk, $"r: no ammo box on a stair: {(boxOk ? "ALLOWED" : "refused: " + boxWhy)}");
                var s0 = g.PieceAt(slab, T0, 0); float st0 = g.stairStepM; g.stairStepM = 0.5f; g.Restep(); int n2 = s0.Steps; g.stairStepM = st0; g.Restep(); int n4 = s0.Steps;
                Check(n2 == 2 && n4 == 4, $"r: the step slider: at 0.50 m the stairs standing take {n2} steps, back at {st0:0.00} m {n4} (the look stays the 4-step model: the slider changes the walk only)");
                Check(Object.FindAnyObjectByType<FloorTune>() != null, "r: the stair sliders (step height, sticks) are on the floor panel beside Alt+T");
            }
            ClearAll(); yield return Frames(4);

            // ===== w: the swarm and a stair: a 1 m wall to them =====
            {
                var F = new Vector2Int(0, -2); var Sx = F + Vector2Int.down; Put(F, 0); Put(F + Vector2Int.right, 0); Put(F + Vector2Int.left, 0);
                foreach (var k in new[] { F, F + Vector2Int.right, F + Vector2Int.left }) Lay(k, 1);
                var sw = Stair(Sx, 0, 2); yield return Frames(4);
                bool inCells = BreakCells.All.Contains(sw); int high = BreakCells.PiecesHigh(Cell(Sx));
                pl.Teleport(g.FloorAt(slab, F, 1).transform.position + Vector3.up * 0.05f, 180f); yield return Frames(10);
                var me = pl.transform.position; float top = rig.WallTopAt(Cell(Sx)) - Gy(Cell(Sx));
                Check(inCells && high == 1, $"w: the stair is a wall piece to the swarm: in BreakCells {(inCells ? "yes" : "NO")}, pieces high {high}, the flow map reads its top {top:0.00} m over the ground");
                var at = me + Vector3.back * 22f; at.y = Gy(at); rig.SpawnGroup(at, me - at, 8, SwarmRig.Shape.Clump);
                int c0 = rig.Climbs, b0 = life ? life.Bites : 0, g0 = life ? life.Gnaws : 0; float t0 = Time.time, upMost = 0f; int onStair = 0; bool still = false;
                while (Time.time - t0 < 25f)
                {
                    Hold();
                    for (int k = 0; k < rig.Count; k++)
                    {
                        if (!rig.IsAlive(k)) continue; var p = rig.Pos[k]; var l = Quaternion.Euler(0f, -slab.Yaw, 0f) * (p - slab.At);
                        if (new Vector2Int(Mathf.RoundToInt(l.x), Mathf.RoundToInt(l.z)) == Sx) { onStair++; upMost = Mathf.Max(upMost, p.y - Gy(p)); }
                    }
                    if (!still && rig.Climbs > c0) { still = true; yield return GateInput.LookAt(cam, Cell(Sx) + Vector3.up * 0.3f, 2f); yield return ScreenStill("stair/stair_swarm_wall", "STAIR-1 w: bodies at a stair to his 1 m floor: to them a 1 m wall (climb or gnaw), not steps; his camera"); }
                    yield return null;
                }
                Debug.Log($"LOOPC STAIR w: 25 s, 8 sent at him on a 1 m floor with a stair to it: climbs {rig.Climbs - c0}, bites {(life ? life.Bites - b0 : -1)}, gnaws {(life ? life.Gnaws - g0 : -1)}; frames with a body in the stair's cell {onStair}, their feet at most {upMost:0.00} m over the ground; the stair {(sw.Blocking ? $"stands ({sw.Hp:0} hp)" : "broken")}");
                Check(true, "w: facts only (logged)");
            }
            ClearAll(); Done();
        }
    }
}
