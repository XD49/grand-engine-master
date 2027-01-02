using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;
using static GE.Survival.Core.SheetRows;

[assembly: SheetRowsFrom(typeof(GE.Survival.Loop.Grid.FoundSheetRows))]

namespace GE.Survival.Loop.Grid
{
    // FOUNDATION-1, step one (the director 31 Dec: "Can the slab consider as foundation now ? So it is one block."; "i cant place the wall").
    // The switch grid.foundation, OFF by default; it needs grid.frame. Off: nothing here runs and the slab is today's slab.
    // On, the hammer's SLAB piece is a STONE BLOCK of one square:
    //   - The FIRST block begins a build: it sets the grid's place, its turn and its level 0 (the highest ground under its own square) and
    //     carries the mark. A block set on a square of a build joins that build. A first block is refused near another build: two builds
    //     never join; he goes on from the squares of the one that stands.
    //   - NO RANGE. A build has squares round every standing piece (blocks, walls, stairs, columns, floors, boxes), grid.block_margin squares
    //     out, however far from the first block. All of them are drawn. They are read when the build changes, when he aims at one, and every
    //     few seconds while he holds a piece near (the snow moves); not every half second.
    //   - A block fills its square from the earth under the snow up to a whole level of the build: the lowest whole metre that is not more
    //     than the let-through (GridBuild.flatSpreadM) under the square's lowest ground. Deeper than grid.reach_down_m it is refused with words.
    //   - WALLS REACH DOWN. In such a build a piece on the ground no longer asks for flat ground or a column: it stands on the same whole
    //     level and its body goes on down to the earth, as far as grid.reach_down_m. On a block it stands on the block's top.
    //   - A block costs grid.block_stones stones (the director: two). Taken up (right mouse) its stones come back; the first block goes last.
    //   - The save keeps a build of blocks (the build's flag 2, a block as piece kind 5). With the switch on, a frame slab of an older save
    //     loads as a first block and its pieces make their own squares. A build keeps its rules when the switch is turned off again.
    // Co-op: a build and its blocks are things of the world (a block is its build's square); who sets one is an argument of the one call
    // that sets it (FoundSet), and the paying is the builder's own pack, as for every piece.
    // NOT in step one: whole-metre steps by choice, the pressed land with its blended edge, a fire lifted onto a block, wood and machines
    // standing on a block's top (they still read the land under it), the block's looks (one stretched grey block, the mark a dark plate).
    public sealed class FoundSettings
    {
        public static readonly FoundSettings Live = new FoundSettings();
        public static bool On;
        public float blockStones = 2f, marginSquares = 2f, reachM = 2f;
    }
    static class FoundSheetRows
    {
        static void Rows()
        {
            SwStatic("grid.foundation", () => FoundSettings.On, v => FoundSettings.On = v);
            Where<FoundSettings>(Live);
            H<FoundSettings>("grid.block_stones", s => s.blockStones, (s, v) => s.blockStones = v);
            H<FoundSettings>("grid.block_margin", s => s.marginSquares, (s, v) => s.marginSquares = v);
            H<FoundSettings>("grid.reach_down_m", s => s.reachM, (s, v) => s.reachM = v);
        }
        static IEnumerable<FoundSettings> Live() { yield return FoundSettings.Live; }
    }

    public sealed partial class GridBuild
    {
        public static bool FoundOn => FoundSettings.On && FrameOn;
        static FoundSettings FS => FoundSettings.Live;
        static int Margin => Mathf.Clamp(Mathf.RoundToInt(FoundSettings.Live.marginSquares), 1, 6);
        public int BlocksSet, BlocksTaken, FoundReads;
        readonly Dictionary<Collider, Cell> foundCols = new Dictionary<Collider, Cell>();
        Vector3 foundNudge; float foundSnowT;

        /// <summary>The level a piece on the ground of a build of blocks stands on: the lowest whole metre not more than the let-through under the lowest ground, never under level 0</summary>
        public static int FoundFootOf(float lowestGround, float level0, float sinkLetThrough) => Mathf.Max(0, 2 * Mathf.CeilToInt((lowestGround - level0 - sinkLetThrough) / (2f * StepM) - 1e-4f));
        /// <summary>The squares a build has: every square within margin squares of a standing piece</summary>
        public static HashSet<Vector2Int> SquaresRound(IEnumerable<Vector2Int> pieces, int margin)
        {
            var all = new HashSet<Vector2Int>();
            foreach (var k in pieces) for (int i = -margin; i <= margin; i++) for (int j = -margin; j <= margin; j++) all.Add(new Vector2Int(k.x + i, k.y + j));
            return all;
        }
        static readonly Vector2[] Five = { new Vector2(-0.48f, -0.48f), new Vector2(0.48f, -0.48f), new Vector2(-0.48f, 0.48f), new Vector2(0.48f, 0.48f), Vector2.zero };
        // the five heights of a square: what he walks on (lo, hi) and the lowest earth under the snow
        void Heights(Vector3 mid, float yaw, out float lo, out float hi, out float earth)
        {
            lo = earth = float.MaxValue; hi = float.MinValue; var rot = Quaternion.Euler(0f, yaw, 0f);
            foreach (var o in Five) { var p = mid + rot * new Vector3(o.x * cellM, 0f, o.y * cellM); float h = G(p.x, p.z); lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h); earth = Mathf.Min(earth, Earth(p.x, p.z)); }
        }
        int FoundFoot(Slab s, Vector2Int k)
        {
            if (s.Cells.TryGetValue(k, out var c)) return c.Block ? c.BlockLv : FoundFootOf(c.Lo, s.Level0, flatSpreadM);
            Heights(CellWorld(s, k), s.Yaw, out float lo, out _, out _); return FoundFootOf(lo, s.Level0, flatSpreadM);
        }
        /// <summary>How far a piece on the ground at this level reaches down to the earth (0 on a block)</summary>
        public float ReachOf(Slab s, Vector2Int k, int lv)
        {
            if (s.Cells.TryGetValue(k, out var c) && c.Block && c.BlockLv == lv) return 0f;
            Heights(CellWorld(s, k), s.Yaw, out _, out _, out float earth); return Mathf.Max(0f, BaseY(s, k, lv) - earth);
        }
        /// <summary>How far the lowest snow top of the square lies under this level: what he sees of the reach, and what the limit is measured on (deep snow alone refuses nothing)</summary>
        public float GapOf(Slab s, Vector2Int k, int lv)
        {
            if (s.Cells.TryGetValue(k, out var c) && c.Block && c.BlockLv == lv) return 0f;
            Heights(CellWorld(s, k), s.Yaw, out float lo, out _, out _); return Mathf.Max(0f, BaseY(s, k, lv) - lo);
        }
        bool ReachOk(Slab s, Vector2Int k, int lv, string what, out string why)
        {
            why = ""; float d = GapOf(s, k, lv); if (d <= FS.reachM) return true;
            why = $"the ground lies {d:0.0} m under the build's level here: {what} reaches down {FS.reachM:0.#} m at most"; return false;
        }
        void FoundReach(Slab s, GridWall w) { if (!w.Column) w.BeReach(w.Grounded ? ReachOf(s, w.K, w.Level) : 0f); }

        // ---- the squares ----
        void FoundCells(Slab s)
        {
            var at = new List<Vector2Int>();
            foreach (var c in s.Cells.Values) if (c.Block || c.Box != null) at.Add(c.K);
            foreach (var w in s.Walls) if (w) at.Add(w.K);
            foreach (var f in s.Floors) if (f && f.Standing) at.Add(f.K);
            var want = SquaresRound(at, Margin);
            var gone = new List<Vector2Int>(); foreach (var k in s.Cells.Keys) if (!want.Contains(k)) gone.Add(k); foreach (var k in gone) s.Cells.Remove(k);
            foreach (var k in want) if (!s.Cells.ContainsKey(k)) s.Cells[k] = new Cell { K = k };
            Read(s); foreach (var c in s.Cells.Values) BlockTop(s, c);
            s.Sig = FoundSig(s); s.Dirty = false; s.Redraw = true; FoundReads++;
        }
        void BlockTop(Slab s, Cell c) { if (!c.Block) return; float top = BaseY(s, c.K, c.BlockLv); c.Lo = top; c.Spread = 0f; c.Valid = true; c.At = new Vector3(c.At.x, top, c.At.z); }
        // one square, read now (the one he aims at)
        void FoundFresh(Slab s, Vector2Int k)
        {
            if (!s.Cells.TryGetValue(k, out var c) || c.Block) return;
            var m = CellWorld(s, k); Heights(m, s.Yaw, out float lo, out float hi, out _);
            c.Lo = lo; c.Spread = hi - lo; c.Valid = c.Spread < flatSpreadM; c.At = new Vector3(m.x, G(m.x, m.z), m.z);
        }
        static int FoundSig(Slab s)
        {
            int n = 17; foreach (var w in s.Walls) if (w) n = n * 31 + w.K.x * 7 + w.K.y * 13 + w.Level;
            foreach (var f in s.Floors) if (f && f.Standing) n = n * 31 + f.K.x * 5 + f.K.y * 11 + f.Level + 1000;
            foreach (var c in s.Cells.Values) { if (c.Block) n += 100003 + c.K.x * 3 + c.K.y; if (c.Box != null) n += 200003 + c.K.x * 3 + c.K.y; }
            return n;
        }
        // every half second: has a piece of a build come or gone, is he near it; every few seconds while he holds a piece: the snow has moved
        void FoundSigs()
        {
            bool any = false; foreach (var s in Slabs) if (s.Found) any = true;
            if (!any) return;
            List<Collider> dead = null; foreach (var c in foundCols.Keys) if (!c) (dead ??= new List<Collider>()).Add(c); if (dead != null) foreach (var c in dead) foundCols.Remove(c);
            bool snow = Holding != Piece.None && Time.time - foundSnowT > 5f; if (snow) foundSnowT = Time.time;
            float near = (reachM + 6f) * (reachM + 6f); var me = Flat(Me);
            foreach (var s in Slabs)
            {
                if (!s.Found) continue;
                s.Near = false; foreach (var c in s.Cells.Values) if ((Flat(c.At) - me).sqrMagnitude < near) { s.Near = true; break; }
                if (FoundSig(s) != s.Sig || (snow && s.Near)) s.Dirty = true;
            }
        }
        void FoundDirty() { foreach (var s in Slabs) if (s.Found && s.Dirty) FoundCells(s); }
        /// <summary>The build of blocks that has a square at this point (the nearest square's, if two builds lie side by side)</summary>
        public Slab FoundAt(Vector3 at, out Vector2Int k, out float dist)
        {
            Slab best = null; k = default; dist = float.MaxValue;
            foreach (var s in Slabs)
            {
                if (!s.Found) continue;
                var l = ToLocal(s, at); var kk = new Vector2Int(Mathf.RoundToInt(l.x), Mathf.RoundToInt(l.y)); if (!s.Cells.ContainsKey(kk)) continue;
                float d = (l - (Vector2)kk).magnitude; if (d < dist) { dist = d; best = s; k = kk; }
            }
            return best;
        }
        float FoundNearest(Vector3 at)
        {
            float best = float.MaxValue; var a = Flat(at);
            foreach (var s in Slabs) if (s.Found) foreach (var c in s.Cells.Values) best = Mathf.Min(best, (Flat(CellWorld(s, c.K)) - a).magnitude);
            return best;
        }

        // ---- the rules ----
        /// <summary>May a first block begin a build here (the hammer asks the same)</summary>
        public bool FirstOk(Vector3 at, float yaw, out string why)
        {
            why = "";
            foreach (var o in Slabs) if (!o.Found && Vector3.Distance(Flat(o.At), Flat(at)) < 1.2f) { why = "a slab is there"; return false; }
            if (!FoundFree(at, yaw, out why)) return false; // the lift: what cannot go up with a block
            if (FoundNearest(at) < (Margin + 1.5f) * cellM) { why = "too near another build: set the block on one of its squares, or begin farther off (two builds never join)"; return false; }
            Heights(at, yaw, out float lo, out float hi, out _); float d = hi - 0.03f - lo;
            if (PressOn) { if (!PressFirst(at, yaw, d, out why)) return false; } else // GROUND-PRESS-1
            if (d > FS.reachM) { why = $"too steep for a first block: its square falls {d:0.0} m, a block fills {FS.reachM:0.#} m at most"; return false; }
            if ((Flat(Me) - Flat(at)).magnitude < 0.5f * cellM + 0.35f && Me.y < hi - 0.08f) { why = "you stand there"; return false; }
            return true;
        }
        /// <summary>May a block go on this square of a build, and on which level (the hammer asks the same)</summary>
        public bool BlockOk(Slab s, Vector2Int k, out int lv, out string why)
        {
            why = ""; lv = 0;
            if (s == null || !s.Found || !s.Cells.TryGetValue(k, out var c)) { why = "no square of a build here"; return false; }
            if (c.Block) { why = "a stone block is there"; return false; }
            if (c.Box != null) { why = "a box is there"; return false; }
            if (!FoundFree(CellWorld(s, k), s.Yaw, out why)) return false; // the lift: what cannot go up with a block
            foreach (var w in s.Walls) if (w && w.K == k) { why = "a piece stands there: take it down first"; return false; }
            foreach (var f in s.Floors) if (f && f.Standing && f.K == k) { why = "a floor is over it: take the floor up first"; return false; }
            FoundFresh(s, k); lv = FoundFootOf(c.Lo, s.Level0, flatSpreadM);
            if (s.Press) { if (!PressBlock(s, k, out lv, out why)) return false; } else // GROUND-PRESS-1
            if (!ReachOk(s, k, lv, "a block", out why)) return false;
            var lp = ToLocal(s, Me); float r = 0.5f + 0.35f / cellM;
            if (Mathf.Abs(lp.x - k.x) < r && Mathf.Abs(lp.y - k.y) < r && Me.y < BaseY(s, k, lv) - 0.08f && Me.y + 1.8f > c.Lo - 0.5f) { why = "you stand there"; return false; }
            return true;
        }
        void FoundAim()
        {
            var s = FoundAt(aimAt, out var k, out _);
            if (s == null) { aimSlab = null; aimK = Vector2Int.zero; aimLv = 0; aimOk = FirstOk(aimAt, CamYaw(), out aimWhy); return; }
            aimSlab = s; aimK = k; s.Cells.TryGetValue(k, out aimCell); aimOk = BlockOk(s, k, out aimLv, out aimWhy);
        }
        // a stone block under the crosshair nearer than the ground: its top is its own square, its side the square beside it
        void FoundRay(Ray ray, ref float hi)
        {
            foundNudge = Vector3.zero; if (foundCols.Count == 0) return;
            float bd = hi < 0f ? reachM + 6f : hi; RaycastHit best = default; bool any = false;
            foreach (var h in Physics.RaycastAll(ray, bd, ~0, QueryTriggerInteraction.Ignore)) if (h.distance < bd && foundCols.ContainsKey(h.collider)) { bd = h.distance; best = h; any = true; }
            if (!any) return;
            hi = bd; var n = best.normal; if (n.y <= 0.6f) foundNudge = new Vector3(n.x, 0f, n.z).normalized * 0.06f;
        }
        void FoundGhost(Material mat)
        {
            if (aimSlab != null && aimSlab.Found) { var m = CellWorld(aimSlab, aimK); ghost.SetPositionAndRotation(new Vector3(m.x, BaseY(aimSlab, aimK, aimLv), m.z), Quaternion.Euler(0f, aimSlab.Yaw, 0f)); }
            else ghost.SetPositionAndRotation(aimAt, Quaternion.Euler(0f, CamYaw(), 0f));
            ghostSlab.transform.localScale = new Vector3(cellM, 0.09f, cellM); ghostSlab.SetActive(true); ghostSlab.GetComponent<MeshRenderer>().sharedMaterial = mat;
        }

        // ---- setting and taking ----
        /// <summary>A build of blocks with no block yet (the first block and a load go on from here)</summary>
        public Slab FoundBegin(Vector3 at, float yaw)
        {
            var s = new Slab { At = at, Yaw = yaw, R = slabR, Found = true, Frame = true, Near = true, Root = new GameObject("build of stone blocks (FOUNDATION-1)").transform }; s.Root.SetParent(root, false);
            s.At.y = G(at.x, at.z); s.Root.SetPositionAndRotation(s.At, Quaternion.Euler(0f, yaw, 0f));
            var v = new GameObject("squares").AddComponent<MeshFilter>(); v.transform.SetParent(root, false); v.gameObject.AddComponent<MeshRenderer>().sharedMaterial = cellMat; v.mesh = new Mesh { name = "grid squares" }; s.View = v;
            Heights(at, yaw, out _, out float hi, out _); s.Level0 = hi - 0.03f; // the highest ground under the first square (sunk 3 cm, as a piece is today)
            Slabs.Add(s); return s;
        }
        /// <summary>A stone block on this square, its top on this level, its body down to the earth (checks and a load; the hammer goes through FoundSet)</summary>
        public Transform FoundBlock(Slab s, Vector2Int k, int lv)
        {
            if (!s.Cells.TryGetValue(k, out var c)) s.Cells[k] = c = new Cell { K = k };
            if (c.Block) return c.Block;
            var m = CellWorld(s, k); float top = BaseY(s, k, lv); Heights(m, s.Yaw, out _, out _, out float earth); float h = Mathf.Max(0.12f, top - earth + 0.1f);
            var hold = new GameObject(k == Vector2Int.zero ? "first stone block" : "stone block").transform; hold.SetParent(s.Root, true); hold.SetPositionAndRotation(new Vector3(m.x, top, m.z), Quaternion.Euler(0f, s.Yaw, 0f));
            var body = GameObject.CreatePrimitive(PrimitiveType.Cube); body.name = "body"; body.transform.SetParent(hold, false); body.transform.localPosition = new Vector3(0f, -h * 0.5f, 0f); body.transform.localScale = new Vector3(cellM, h, cellM);
            body.GetComponent<MeshRenderer>().sharedMaterial = stoneMat; foundCols[body.GetComponent<Collider>()] = c;
            if (k == Vector2Int.zero)
            {   // the mark (grey box): a darker plate on the top, and a notch that shows the grid's forward
                Part(hold, PrimitiveType.Cube, new Vector3(0f, 0.008f, 0f), new Vector3(0.5f * cellM, 0.016f, 0.5f * cellM), darkMat).name = "mark";
                Part(hold, PrimitiveType.Cube, new Vector3(0f, 0.012f, 0.36f * cellM), new Vector3(0.1f * cellM, 0.024f, 0.2f * cellM), darkMat).name = "mark: forward";
            }
            c.Block = hold; c.BlockLv = lv; BlockTop(s, c); s.Dirty = true; BlocksSet++;
            return hold;
        }
        /// <summary>The one call that sets a block: who sets it, the build and square (no build: a first block at the point)</summary>
        public Object FoundSet(int player, Slab s, Vector2Int k, Vector3 at, float yaw)
        {
            Transform b;
            if (s == null)
            {
                s = FoundBegin(at, yaw); s.Press = PressOn; b = FoundBlock(s, Vector2Int.zero, 0); PressSquare(s, Vector2Int.zero); FoundCells(s); FoundSpan(s); FoundLift(s, Vector2Int.zero);
                Say($"the first block is set: it carries the build's mark. Squares are drawn {Margin} round every piece ({Have("cobble")} stones left)");
            }
            else
            {
                FoundFresh(s, k); int lv = s.Press ? PressFoot(s, k, out _) : FoundFoot(s, k); // the hammer has asked BlockOk for this square (Aim), a check asks it itself
                b = FoundBlock(s, k, lv); PressSquare(s, k); FoundCells(s); FoundSpan(s); FoundLift(s, k); float deep = b.GetChild(0).localScale.y;
                Say($"a stone block set{(lv > 0 ? $", a step of {lv * StepM:0.#} m up" : "")}{(deep > 0.6f ? $", {deep:0.0} m down to the ground" : "")} ({Have("cobble")} stones left)");
            }
            Sfx.Play("stone_drop_snow", b.position, 0.8f); Sfx.Play("stone_clack", b.position, 0.5f, 0.8f);
            return b;
        }
        // right mouse on a block: it is taken up, its stones back; true: the click was a block's (taken or refused)
        bool FoundTake()
        {
            if (!aimHas) return false;
            var s = FoundAt(aimAt, out var k, out _); if (s == null || !s.Cells.TryGetValue(k, out var c) || !c.Block) return false;
            foreach (var w in s.Walls) if (w && w.K == k) { Refuse("a piece stands on the block: take it down first"); return true; }
            foreach (var f in s.Floors) if (f && f.Standing && f.K == k) { Refuse("a floor is over the block: take the floor up first"); return true; }
            if (c.Box != null) { Refuse("a box stands on the block: take it back first"); return true; }
            string load = FoundLoad(s, k); if (load != "") { Refuse(load); return true; } // the lift: nothing is dropped or buried by taking a block up
            if (k == Vector2Int.zero)
            {
                bool used = false; foreach (var w in s.Walls) if (w) used = true; foreach (var f in s.Floors) if (f && f.Standing) used = true;
                foreach (var o in s.Cells.Values) if (o != c && (o.Block || o.Box != null)) used = true;
                if (used) { Refuse("the first block carries the build's mark: take it up last"); return true; }
            }
            Give(c.Block, Piece.Slab); Destroy(c.Block.gameObject); c.Block = null; PressSquare(s, k); BlocksTaken++; Removed++;
            if (k == Vector2Int.zero) { Drop(s); Say("the first block taken up: the build is gone, its stones back"); }
            else { FoundCells(s); Say($"the stone block taken up: its stones back ({Have("cobble")} stones)"); }
            Sfx.Play("stone_clack", Me, 0.5f); return true;
        }

        // ---- for the checks: the ground rules asked without a hand ----
        /// <summary>May a wall piece stand on the ground of this square, and on which level</summary>
        public bool WallOk(Slab s, Vector2Int k, out int lv, out string why) { lv = Foot(s, k); return PieceOk(s, k, lv, out why); }
        public int BlocksOf(Slab s) { int n = 0; foreach (var c in s.Cells.Values) if (c.Block) n++; return n; }
        public void FoundRecount(Slab s) => FoundCells(s);
        public string BlockName => Name(Piece.Slab); public string BlockCost => Cost(Piece.Slab);
        public bool BlockOn(Slab s, Vector2Int k) => s.Cells.TryGetValue(k, out var c) && c.Block;

        // ---- every square drawn: an outline 0.9 m across, on the ground or on the block's top; made again only when the build was read ----
        void FoundView(Slab s)
        {
            bool show = Holding != Piece.None && (aimSlab == s || s.Near);
            s.View.gameObject.SetActive(show); if (!show || !s.Redraw) return; s.Redraw = false;
            var vs = new List<Vector3>(); var ts = new List<int>(); const float h = 0.45f, t = 0.035f;
            foreach (var c in s.Cells.Values)
            {
                if (c.Box != null) continue;
                void Quad(Vector2 a, Vector2 b)
                {
                    int i0 = vs.Count;
                    foreach (var o in new[] { a, new Vector2(b.x, a.y), b, new Vector2(a.x, b.y) }) { var p = CellWorld(s, c.K + o / cellM); p.y = (c.Block ? c.At.y : G(p.x, p.z)) + 0.03f; vs.Add(p); }
                    ts.AddRange(new[] { i0, i0 + 2, i0 + 1, i0, i0 + 3, i0 + 2 });
                }
                Quad(new Vector2(-h, -h), new Vector2(h, -h + t)); Quad(new Vector2(-h, h - t), new Vector2(h, h)); Quad(new Vector2(-h, -h + t), new Vector2(-h + t, h - t)); Quad(new Vector2(h - t, -h + t), new Vector2(h, h - t));
            }
            var mesh = s.View.mesh; mesh.Clear(); mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32; mesh.SetVertices(vs); mesh.SetTriangles(ts, 0); mesh.RecalculateBounds();
        }
    }
}
