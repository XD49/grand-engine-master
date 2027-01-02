using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Loop.Grid;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Hud.EditorTools
{
    // FOUNDATION-1, the three checks after the first (seed 1, his rows plus grid.foundation,1):
    //   1. HE WALKS on blocks: with the real W key and the mouse he walks up onto a platform of 22 blocks that lies about level with the
    //      ground, along the row, back along the seam between the two rows, stands still 10 s, presses SPACE, walks off the edge.
    //      Counted: how far his feet are from the blocks' top (sunk, lifted), how much he moves while standing (shake), whether he arrives.
    //   2. Other things on a block: a column, the hammer's ammo box, and every piece of another file the hammer offers (the storage box,
    //      the work bench), on a block level with the ground and on a block raised 1 m. Ten seconds later: does it stand on the top? (A piece longer than a block is set on a row of raised blocks; how far it would hang over one block is said.)
    //   3. AN OLD SLAB: a slab with walls set with grid.foundation off (as an older game made it), saved with ALT+F5; then the switch on
    //      and ALT+F9: it is a first block and its walls stand where they stood.
    // FORCED: stones, sticks, hammer in the pack; the blocks of 1 and 2 are set through the builder's one call, not by a click; the
    // button presses are the check's own (no window); the switch is turned off and on by the check for 3; he is kept well.
    public static partial class HudGate
    {
        public static void FoundationWalk()
        {
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1");
            Begin("foundation_walk.txt", RunFoundationWalk());
        }

        static Transform FwHe => O.Valley.Player.transform;
        // he walks to a point of the build's grid with W; out: the trace of his feet against the top while he is over a block
        static float fwLow, fwHigh; static int fwOn; static bool fwArrived;
        static IEnumerator FwWalk(GridBuild.Slab s, Vector2 local, float maxS = 25f)
        {
            var to = fdG.CellWorld(s, local); float t0 = Time.time;
            var e = GateInput.WalkTo(O.Valley.Camera, FwHe, to, 0.35f, maxS, 20f);
            while (e.MoveNext()) { FwSample(s); Keep(); yield return e.Current; }
            var d = to - FwHe.position; d.y = 0f; bool reached = Time.time - t0 < maxS - 0.5f; fwArrived = reached || d.magnitude <= 0.6f; // the walk ends only at the point (0.35 m) or at its time limit; in a slow batch frame he runs on past it before he stops
            Log($"      walked to ({local.x:0.0}, {local.y:0.0}) in {Time.time - t0:0.0} s: {(reached ? $"reached, he stopped {d.magnitude:0.00} m from it" : fwArrived ? "there" : $"NOT there, {d.magnitude:0.00} m off")}");
        }
        static void FwSample(GridBuild.Slab s)
        {
            var g = fdG; var p = FwHe.position; var l = Quaternion.Euler(0f, -s.Yaw, 0f) * (p - s.At); var k = new Vector2Int(Mathf.RoundToInt(l.x), Mathf.RoundToInt(l.z));
            // well inside a block's square (not on its outer edge, where he steps up or down)
            if (!g.BlockOn(s, k) || Mathf.Abs(l.x - k.x) > 0.5f || Mathf.Abs(l.z - k.y) > 0.5f) return;
            bool inner = true; foreach (var d in GridWall.D4) if (!g.BlockOn(s, k + d) && Mathf.Abs(Vector2.Dot(new Vector2(l.x - k.x, l.z - k.y), d)) > 0.2f && Vector2.Dot(new Vector2(l.x - k.x, l.z - k.y), d) > 0f) inner = false;
            if (!inner) return;
            float dy = p.y - g.BaseY(s, k, g.Foot(s, k)); fwLow = Mathf.Min(fwLow, dy); fwHigh = Mathf.Max(fwHigh, dy); fwOn++;
        }
        // what stands at this foot point that is not the build's own block, a wall or him: the lowest point of its colliders
        static bool FwThing(GridBuild.Slab s, Vector3 foot, out float bottom, out float topY, out string name)
        {
            bottom = float.MaxValue; topY = float.MinValue; name = "";
            foreach (var c in Physics.OverlapBox(foot + Vector3.up * 0.6f, new Vector3(0.3f, 1.2f, 0.3f), Quaternion.identity, ~0, QueryTriggerInteraction.Ignore))
            {
                if (!c || c.transform.IsChildOf(FwHe) || c.GetComponentInParent<GridWall>() || c.name == "body" && c.transform.parent && c.transform.parent.name.Contains("stone block")) continue;
                if (c is TerrainCollider || c is MeshCollider && c.bounds.size.x > 6f) continue;
                bottom = Mathf.Min(bottom, c.bounds.min.y); topY = Mathf.Max(topY, c.bounds.max.y); name = name == "" ? c.transform.root.name + "/" + c.name : name;
            }
            return bottom < float.MaxValue;
        }
        static IEnumerator FwPress(GridBuild.Slab s, Vector2 standLocal, Vector3 lookAt)
        {
            O.Move.Place(Ground(fdG.CellWorld(s, standLocal)), s.Yaw); yield return Kept(0.8);
            yield return GateInput.LookAt(O.Valley.Camera, lookAt, 0.6f, 160); yield return Frames(6);
        }
        // one thing of the hammer on the top of the block at k; said: allowed or the words, and three seconds later where it stands
        static IEnumerator FwOn(GridBuild.Slab s, Vector2Int k, string what, System.Func<bool> held, bool raised)
        {
            var g = fdG; float top = g.BaseY(s, k, g.Foot(s, k)); var at = g.CellWorld(s, k); at.y = top + 0.02f;
            for (int i = 0; i < 24 && !held(); i++) { GridBuild.GateNext = true; yield return Frames(3); }
            string where = raised ? "a block raised 1 m" : "a block level with the ground";
            if (!held()) { Log($"   {what} on {where}: the hammer does not offer it here (not in this world, or not in its list)"); yield break; }
            yield return FwPress(s, new Vector2(k.x, k.y - 2.4f), at);
            bool ok = g.AimOk; string why = g.AimWhy; int placed0 = g.Placed;
            if (!ok) { Say(why != "", $"{what} on {where}: REFUSED WITH WORDS: '{why}'"); yield break; }
            GridBuild.GateLeft = true; yield return Frames(6);
            yield return Kept(10.5);
            float boxY = float.NaN; if (s.Cells.TryGetValue(k, out var c) && c.Box != null) boxY = c.Box.Root.position.y;
            var col = g.PieceAt(s, k, g.Foot(s, k));
            if (!float.IsNaN(boxY)) Say(Mathf.Abs(boxY - top) < 0.04f, $"{what} on {where}: set; its foot {(boxY - top) * 100f:0} cm from the block's top");
            else if (col) Say(Mathf.Abs(col.transform.position.y - top) < 0.04f, $"{what} on {where}: set; its foot {(col.transform.position.y - top) * 100f:0} cm from the block's top");
            else if (FwThing(s, at, out float bottom, out float topY, out string name))
                Say(Mathf.Abs(bottom - top) < 0.06f, $"{what} on {where}: set ({name}); ten seconds later its lowest point is {(bottom - top) * 100f:0} cm from the block's top{(bottom < top - 0.06f ? ": IT SANK INTO THE BLOCK" : bottom > top + 0.06f ? ": IT FLOATS" : "")} (it is {topY - bottom:0.00} m high)");
            else Say(false, $"{what} on {where}: the hammer allowed it, but nothing stands there after the press; he read '{g.LastLine}'");
        }

        static IEnumerator RunFoundationWalk()
        {
            yield return Play(true);
            yield return ForestBegin();
            int err0 = errors.Count; foreach (var e in errors) Log($"   logged before he woke, not counted: {e}");
            var g = fdG = GridBuild.Live; fdBag = Object.FindAnyObjectByType<LoopInventory>(); fdForced = 0;
            Say(g && fdBag && fdBag.Inv != null && GridBuild.FoundOn, $"the builder is in the world, he has a pack, grid.frame and grid.foundation are on ({GridBuild.FrameOn}, {FoundSettings.On})");
            if (!g || !fdBag || fdBag.Inv == null || !GridBuild.FoundOn) yield break;
            var inv = fdBag.Inv;
            yield return ForestCalm();
            var he = forestHe;
            FdStock();
            // JOINT-16 (the Lead 1 Jan): AddToBar, as what he wakes with: with pack.pickups_to_pack on, Add lays a new thing in the pack (PACK-FIRST-1) and the number key never reached it
            if (inv.CountOf(GridBuild.HammerId) == 0) inv.AddToBar(GridBuild.HammerId, GridBuild.HammerId);
            int hs = System.Array.FindIndex(inv.Slots, x => !x.Empty && x.Id == GridBuild.HammerId);
            Say(hs >= 0 && hs < inv.BarSlots, $"the hammer lies in the bar before it is taken: place {hs + 1}");

            // the flattest place near him
            Vector3 best = he; float bestE = float.MaxValue;
            for (float x = -120f; x <= 120f; x += 5f) for (float z = -120f; z <= 120f; z += 5f)
            {
                var p = he + new Vector3(x, 0f, z); if (new Vector2(x, z).magnitude < 15f) continue;
                float e = FdDeg(p); foreach (var o in new[] { new Vector3(5f, 0f, 0f), new Vector3(-5f, 0f, 0f), new Vector3(0f, 0f, 5f), new Vector3(0f, 0f, -5f), new Vector3(10f, 0f, 0f), new Vector3(0f, 0f, 10f) }) e = Mathf.Max(e, FdDeg(p + o));
                if (e < bestE) { bestE = e; best = p; }
            }
            best = Ground(best);
            var grad = FdGrad(best); var up = grad.sqrMagnitude > 1e-6f ? new Vector3(grad.x, 0f, grad.y).normalized : Vector3.forward;
            float yaw = Mathf.Atan2(up.x, up.z) * Mathf.Rad2Deg; // the grid's forward up the slope: its rows lie along the level line
            Log($"--- 1. he walks: a platform at ({best.x:0}, {best.z:0}), the land there {FdDeg(best):0.0} degrees (at most {bestE:0.0} within 10 m), snow {O.Valley.Ground.SnowDepth(best.x, best.z) * 100f:0} cm");
            var s = (GridBuild.Slab)null; g.FoundSet(0, null, default, best, yaw); s = g.Slabs[g.Slabs.Count - 1];
            for (int j = 0; j <= 1; j++) for (int i = 0; i <= 10; i++) { var k = new Vector2Int(i, j); if (k != Vector2Int.zero) g.FoundSet(0, s, k, best, yaw); }
            yield return Kept(1);
            int level = 0; float overMin = float.MaxValue, overMax = float.MinValue;
            foreach (var c in s.Cells.Values) if (c.Block) { if (c.BlockLv == 0) level++; var m = g.CellWorld(s, c.K); float over = g.BaseY(s, c.K, c.BlockLv) - FdH(m.x, m.z); overMin = Mathf.Min(overMin, over); overMax = Mathf.Max(overMax, over); }
            Say(g.BlocksOf(s) == 22 && level == 22, $"FORCED: 22 blocks stand, two rows of 11, {level} of them on the first block's level; their tops lie {overMin * 100f:0} to {overMax * 100f:0} cm over the snow at their middles");

            // from the snow 3 m before the row's end, up onto it and along the first row
            O.Move.Place(Ground(g.CellWorld(s, new Vector2(-3.5f, 0f))), yaw + 90f); yield return Kept(1.5);
            float y0 = FwHe.position.y;
            fwLow = float.MaxValue; fwHigh = float.MinValue; fwOn = 0;
            yield return FwWalk(s, new Vector2(0f, 0f)); bool up1 = fwArrived; float stepUp = FwHe.position.y - y0;
            Say(up1, $"he walks from the snow up onto the first block ({stepUp * 100f:0} cm up from where he stood)");
            yield return FwWalk(s, new Vector2(10f, 0f)); bool row = fwArrived;
            Say(row, "he walks the row of 11 blocks, over its ten seams, to the last block");
            yield return FwWalk(s, new Vector2(10f, 0.5f));
            yield return FwWalk(s, new Vector2(5f, 0.5f)); bool seam = fwArrived;
            Say(seam, "he walks back 5 m along the seam between the two rows");
            Say(fwOn > 60 && fwLow > -0.06f && fwHigh < 0.10f, $"walking on the blocks his feet stay on their top: between {fwLow * 100f:0.0} and {fwHigh * 100f:0.0} cm from it over {fwOn} frames (sunk under -6 or lifted over 10 would fail)");
            // stands still 10 s on the seam
            { yield return Kept(1.5); /* he has come to a stop */ float t = Time.time; var p0 = FwHe.position; float lo = float.MaxValue, hi = float.MinValue, side = 0f;
              while (Time.time - t < 10f) { Keep(); var p = FwHe.position; lo = Mathf.Min(lo, p.y); hi = Mathf.Max(hi, p.y); side = Mathf.Max(side, new Vector2(p.x - p0.x, p.z - p0.z).magnitude); yield return null; }
              float top = g.BaseY(s, new Vector2Int(5, 0), 0);
              Say(hi - lo < 0.01f && side < 0.03f && Mathf.Abs(lo - top) < 0.06f, $"standing still 10 s on the seam: his height moves {(hi - lo) * 1000f:0.0} mm, he drifts {side * 1000f:0.0} mm sideways, his feet {(lo - top) * 100f:0.0} cm from the top (no shake, no sinking)"); }
            // SPACE
            { float top = g.BaseY(s, new Vector2Int(5, 0), 0), peak = float.MinValue; yield return GateInput.Tap(Key.Space); float t = Time.time;
              while (Time.time - t < 2.5f) { Keep(); peak = Mathf.Max(peak, FwHe.position.y); yield return null; }
              float end = FwHe.position.y;
              Say(Mathf.Abs(end - top) < 0.06f, $"SPACE on the block: he rises {(peak - top) * 100f:0} cm at most and 2.5 s later his feet are {(end - top) * 100f:0.0} cm from the top{(peak - top < 0.1f ? " (SPACE does not lift him here: no jump in this game, or not from a stand)" : "")}"); }
            // off the edge
            { yield return FwWalk(s, new Vector2(5f, -3f)); var p = FwHe.position; float gy = FdH(p.x, p.z);
              Say(fwArrived && p.y - gy < 0.15f, $"he walks off the edge down to the snow: {(fwArrived ? "there" : "NOT there")}, his feet {(p.y - gy) * 100f:0} cm over the snow surface"); }
            // and up again over the long side
            { yield return FwWalk(s, new Vector2(5f, 0f)); float top = g.BaseY(s, new Vector2Int(5, 0), 0);
              Say(fwArrived && Mathf.Abs(FwHe.position.y - top) < 0.06f, $"and up onto it again over the long side: {(fwArrived ? "there" : "NOT there")}, his feet {(FwHe.position.y - top) * 100f:0.0} cm from the top"); }

            // ---- 2. other things on a block ----
            Log("--- 2. a column, the ammo box and the hammer's other pieces on a block");
            if (hs >= 0 && hs < inv.BarSlots) { yield return GateInput.Tap(GateInput.Digit(hs)); yield return Frames(4); }
            if (!g.HammerInHand && hs >= 0 && hs < inv.BarSlots) { inv.Selected = hs; yield return Frames(4); }
            Say(g.HammerInHand, "the hammer is in his hand");
            var raisedK = new Vector2Int[] { new Vector2Int(2, -3), new Vector2Int(4, -3), new Vector2Int(6, -3), new Vector2Int(8, -3), new Vector2Int(9, -3) };
            // FORCED: a second platform row, raised 1 m, three squares from the first (two blocks side by side for the long pieces)
            for (int i = 1; i <= 10; i++) g.FoundBlock(s, new Vector2Int(i, -3), 2);
            g.FoundRecount(s); yield return Kept(1);
            Log($"   the hammer offers of other files: {(BuildExtras.All.Count == 0 ? "nothing" : string.Join(", ", BuildExtras.All.Select(x => x.GetType().Name)))}");
            FdStock();
            // (a column on a block: HudFoundationLift.cs, part A)
            yield return FwOn(s, new Vector2Int(3, 1), "the hammer's ammo box", () => g.Holding == GridBuild.Piece.Box, false);
            yield return FwOn(s, raisedK[0], "the hammer's ammo box", () => g.Holding == GridBuild.Piece.Box, true);
            int xi = 0;
            foreach (var x in BuildExtras.All.ToArray())
            {
                string nm = x.GetType().Name; if (!(x is IBuildExtraAt)) { Log($"   {nm}: aims by its own rule (not a piece that stands where he aims): not asked"); continue; }
                var sz = ((IBuildExtraAt)x).Size; float over = Mathf.Max(0f, (Mathf.Max(sz.x, sz.z) - 1f) * 0.5f);
                Log($"   {nm} is {sz.x:0.00} x {sz.z:0.00} m and {sz.y:0.00} m high: on ONE block it {(over > 0.01f ? $"hangs {over * 100f:0} cm over each end" : "fits")}; set here on the raised ROW of blocks first, then on the level platform");
                yield return FwOn(s, raisedK[1 + xi % 4], "the hammer's piece " + nm, () => g.HeldExtra == x, true);
                yield return FwOn(s, new Vector2Int(5 + 2 * (xi % 3), 1), "the hammer's piece " + nm, () => g.HeldExtra == x, false);
                xi++;
            }

            // ---- 3. an old slab ----
            Log("--- 3. an old slab with walls, saved with the switch off, loaded with it on");
            g.ClearBuilds(); yield return Kept(1);
            foreach (var x in g.Slabs) Log("   (a build is still there)");
            FoundSettings.On = false;
            var oldAt = Ground(best + up * 14f);
            var os = g.SetSlab(oldAt, yaw + 20f, g.slabR); yield return Kept(1);
            var want = new List<Vector2Int>(); foreach (var k in new[] { new Vector2Int(1, 0), new Vector2Int(2, 0), new Vector2Int(2, 1), new Vector2Int(0, 2), new Vector2Int(-1, -1) }) if (g.WallOk(os, k, out int lv, out _)) { g.SetWall(os, k, lv); want.Add(k); }
            { if (want.Count > 0 && g.PieceOk(os, want[0], g.Foot(os, want[0]) + GridBuild.Up(os), out _)) g.SetWall(os, want[0], g.Foot(os, want[0]) + GridBuild.Up(os)); }
            yield return Kept(1);
            string P(GridWall w) => $"{w.transform.position.x:0.00},{w.transform.position.y:0.00},{w.transform.position.z:0.00}";
            var before = os.Walls.Where(w => w).Select(P).OrderBy(x => x).ToList(); Vector3 slabAt = os.At; float l0 = os.Level0;
            Say(!os.Found && os.Frame && before.Count >= 3, $"FORCED, the switch off: an old frame slab with {before.Count} wall pieces stands (one of them on another)");
            string checkSav = System.IO.Path.Combine(UnityEngine.Application.temporaryCachePath, "foundation_walk_check.sav"); string saidSave = O.SaveDebug(checkSav); yield return Frames(3); // FOUND-CHECKS-1: the check's own file, never the player's save (what Alt+F5 writes)
            yield return Kept(2);
            FoundSettings.On = true; int set0 = g.BlocksSet;
            string saidLoad = O.LoadDebug(checkSav); yield return Frames(3); // FOUND-CHECKS-1: the check's own file
            yield return Kept(4);
            Log($"   save: '{saidSave}'; load: '{saidLoad}'");
            var ns = g.Slabs.Count == 1 ? g.Slabs[0] : null;
            Say(ns != null && ns.Found && g.BlockOn(ns, Vector2Int.zero) && g.BlocksSet - set0 == 1, $"after the load there is {g.Slabs.Count} build; it is a build of blocks with a first block: {(ns != null && ns.Found && g.BlockOn(ns, Vector2Int.zero))}");
            if (ns != null)
            {
                var after = ns.Walls.Where(w => w).Select(P).OrderBy(x => x).ToList();
                Say(after.SequenceEqual(before), $"its {after.Count} wall pieces stand where the {before.Count} stood, to the centimetre{(after.SequenceEqual(before) ? "" : ": before [" + string.Join(" | ", before) + "] after [" + string.Join(" | ", after) + "]")}");
                Say((Flat3(ns.At) - Flat3(slabAt)).magnitude < 0.01f && Mathf.Abs(ns.Level0 - l0) < 0.001f, $"the first block is where the slab was, on its level ({(Flat3(ns.At) - Flat3(slabAt)).magnitude * 100f:0.0} cm off, level {(ns.Level0 - l0) * 100f:0.0} cm off)");
                Say(ns.Cells.Count >= 25, $"the build has {ns.Cells.Count} squares round its pieces; walls reach down {string.Join(" ", ns.Walls.Where(w => w).Select(w => w.Reach.ToString("0.00")))} m");
            }
            Say(errors.Count == err0, $"no errors since he woke ({errors.Count - err0}{(errors.Count > err0 ? ": " + errors[err0] : "")})");
        }
    }
}
