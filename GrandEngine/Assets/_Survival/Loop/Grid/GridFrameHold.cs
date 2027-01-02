using System.Collections.Generic;
using GE.Survival.Fire;
using GE.Survival.Frame;
using UnityEngine;

namespace GE.Survival.Loop.Grid
{
    // BEAM-1 (switch grid.beam, OFF; it needs grid.frame): beams and braces in a frame build, held by the count the director signed
    // (BUILD-SYSTEM-1 section 7e; Frame/FrameCount.cs, its numbers the row "wood" of Tables/frame_reach.csv). None of its numbers is here.
    //   What the count is given: every wall piece and column that stands held today (Held), as cells of half a metre; every beam
    //   square and brace. The ground of a square is the foot of its lowest piece on the ground (a column's sunk foot, a wall's foot),
    //   else the foot of the square (a stone block's top on a build of blocks).
    //   A beam or a brace is set only where the count holds it (the ghost asks). After any change of the build (Support: a piece set
    //   or taken by hand, broken by the axe, by fire, by a machine) the beams and braces the count no longer holds fall at once, then
    //   what that leaves, until the rest holds (the wall drop of today, FLOOR-1b). Then today's floor rule runs: a floor that lost its
    //   hold creaks and falls (the crumble). Nothing floats.
    //   A floor holds on a holding beam at its height, or reach_flat squares beside one (corners too): the count's floor rule. A floor
    //   held so is the end of today's floor path (it gives no floor beyond it a hold), so a floor off a beam reaches reach_flat.
    //   Rules live with the build: a build that has beams keeps them and their rule if the switch is turned off later (a save loads
    //   them too); with the switch off no beam or brace is offered. A build with no beam is not asked anything new.
    //   The save: kind 6 beam (its first square, its top, axis, way), kind 7 brace (its foot square, its top, axis, way).
    // Co-op: the state is the build's (per Slab), never a player's; a piece's id is where it lies (GridBeam.Id).
    public sealed partial class GridBuild
    {
        public static bool BeamOn => FrameOn && BeamSwitch.On;
        public static bool IsFramePiece(Piece p) => p == Piece.Beam || p == Piece.Brace;
        public int BeamsSet, BracesSet, BeamsFallen, BracesFallen, BeamsTaken;
        readonly Dictionary<Slab, List<GridBeam>> beamsOf = new Dictionary<Slab, List<GridBeam>>();
        static FrameNumbers woodNumbers; static bool woodLooked;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetBeam() { woodNumbers = null; woodLooked = false; }
        /// <summary>The count's numbers: the row "wood" of frame_reach.csv (null: no such row, no beam is set)</summary>
        public static FrameNumbers BeamNumbers { get { if (!woodLooked) { woodLooked = true; woodNumbers = FrameSheet.Numbers("wood"); } return woodNumbers; } }

        /// <summary>The beams and braces standing in a build</summary>
        public List<GridBeam> BeamsOf(Slab s)
        {
            if (!beamsOf.TryGetValue(s, out var l))
            {
                foreach (var old in new List<Slab>(beamsOf.Keys)) if (!Slabs.Contains(old)) beamsOf.Remove(old); // builds gone (a load, a page away): their pieces went with them
                l = new List<GridBeam>(); beamsOf[s] = l;
            }
            l.RemoveAll(b => !b || b.Falling); return l;
        }
        bool HasBeams(Slab s) => s != null && beamsOf.TryGetValue(s, out var l) && l.Exists(b => b && !b.Falling);

        // ---------------- the count ----------------
        /// <summary>The count's cells of a build: every wall piece and column that stands held today</summary>
        void CountCells(Slab s, List<FramePiece> into)
        {
            var held = new HashSet<GridWall>(Held(s, null).Values);
            foreach (var w in s.Walls)
            {
                if (!w || !w.Blocking || w.Stair || !held.Contains(w)) continue;
                var kind = w.Column ? FrameKind.Column : FrameKind.Wall;
                for (int k = w.Level - w.Down; k < w.Level + Up(s); k++) into.Add(new FramePiece(kind, w.K.x, w.K.y, k));
            }
        }
        /// <summary>The count's ground under each square of a build, in half metres</summary>
        System.Func<int, int, int> CountGround(Slab s)
        {
            var low = new Dictionary<Vector2Int, int>();
            foreach (var w in s.Walls) if (w && w.Blocking && !w.Stair && w.Grounded) { int b = w.Level - w.Down; if (!low.TryGetValue(w.K, out int o) || b < o) low[w.K] = b; }
            return (x, y) => { var k = new Vector2Int(x, y); return low.TryGetValue(k, out int g) ? g : s.Cells.ContainsKey(k) ? Foot(s, k) : FrameCount.NoGround; };
        }
        /// <summary>What of a build's beams and braces the count holds, with `add` laid too and `without` taken away</summary>
        public HashSet<FramePiece> BeamHold(Slab s, List<FramePiece> add = null, GridBeam without = null)
        {
            var l = new List<FramePiece>(); CountCells(s, l);
            foreach (var b in BeamsOf(s)) if (b != without) b.Pieces(l);
            if (add != null) l.AddRange(add);
            return BeamNumbers == null ? new HashSet<FramePiece>() : FrameCount.Hold(l, CountGround(s), BeamNumbers);
        }
        static readonly List<FramePiece> onePiece = new List<FramePiece>();
        static bool Holds(GridBeam b, HashSet<FramePiece> hold) { onePiece.Clear(); b.Pieces(onePiece); foreach (var p in onePiece) if (!hold.Contains(p)) return false; return true; }
        /// <summary>The pieces that would fall if `without` went (it not counted): the beams and braces, round after round</summary>
        List<GridBeam> BeamsThatFall(Slab s, GridBeam without)
        {
            var fell = new List<GridBeam>(); if (!HasBeams(s) || BeamNumbers == null) return fell;
            var stand = new List<GridBeam>(BeamsOf(s)); stand.Remove(without);
            var cells = new List<FramePiece>(); CountCells(s, cells); var ground = CountGround(s);
            while (true)
            {
                var l = new List<FramePiece>(cells); foreach (var b in stand) b.Pieces(l);
                var h = FrameCount.Hold(l, ground, BeamNumbers); int n = fell.Count;
                for (int i = stand.Count - 1; i >= 0; i--) if (!Holds(stand[i], h)) { fell.Add(stand[i]); stand.RemoveAt(i); }
                if (fell.Count == n) return fell;
            }
        }
        // BEAM-1 step 2, first thing in Support: what the count no longer holds falls now (the wall drop), then the floors are asked
        bool beamCountDue; // BEAM-1 fault 1 (home's walk): a load counts the hold once, when every piece and the squares round the blocks are back
        Piece turnFor; GridWall warnCol; float warnT; bool handTake; // fault 7: R belongs to one piece; fault 8: the column warning, and his own take gives the logs back
        void LateUpdate()
        {
            if (Holding != turnFor) { turnFor = Holding; beamTurn = 0; }
            handTake = false;
            if (!beamCountDue || restoring) return; beamCountDue = false; foreach (var s in Slabs.ToArray()) if (s != null) BeamsSupport(s);
        }
        /// <summary>Fault 8: a column that carries beams is taken on the second right mouse; then what falls with it lays its logs down (a machine's break: today's rule, lost)</summary>
        bool ColumnWarn(GridWall w)
        {
            if (!w || !w.Column || !HasBeams(w.S)) return false;
            w.S.Walls.Remove(w); int n = BeamsThatFall(w.S, null).Count; w.S.Walls.Add(w);
            if (n == 0) return false;
            if (warnCol != w || Time.time - warnT > 5f) { warnCol = w; warnT = Time.time; Refuse($"it carries {n} beam piece{(n > 1 ? "s" : "")}: take again to drop {(n > 1 ? "them" : "it")}"); return true; }
            warnCol = null; handTake = true; return false;
        }
        void BeamsSupport(Slab s)
        {
            if (!HasBeams(s)) return; // a build with no beam: today's rule alone
            if (restoring) { beamCountDue = true; return; } // a load: not before the squares round the blocks are rebuilt (GridSave's FoundCells)
            var fell = BeamsThatFall(s, null); if (fell.Count == 0) return;
            var list = BeamsOf(s);
            foreach (var b in fell)
            {
                list.Remove(b); if (handTake) BeamGiveBack(b); else paid.Remove(b); // what it cost is lost with it, unless he took the column himself
                var m = b.transform.position; b.GroundY = G(m.x, m.z);
                b.Fall(); if (b.Brace) BracesFallen++; else BeamsFallen++;
            }
            int beams = fell.FindAll(b => !b.Brace).Count, braces = fell.Count - beams;
            string what = beams > 0 && braces > 0 ? $"{beams} beam{(beams > 1 ? "s" : "")} and {braces} brace{(braces > 1 ? "s" : "")}" : beams > 0 ? $"{beams} beam{(beams > 1 ? "s" : "")}" : $"{braces} brace{(braces > 1 ? "s" : "")}";
            Say($"{what} lost {(fell.Count > 1 ? "their" : "its")} hold and fell"); Debug.Log($"GRID BEAM fall: {what} no longer held by the count");
        }

        // ---------------- floors on beams ----------------
        /// <summary>A floor at level lv on square k holds on a holding beam at its height, or reach_flat squares beside one (corners too)</summary>
        public bool BeamHoldsFloor(Slab s, Vector2Int k, int lv)
        {
            if (!HasBeams(s) || BeamNumbers == null) return false;
            int r = BeamNumbers.FlatSquares;
            foreach (var b in BeamsOf(s))
            {
                if (b.Brace || b.K != lv) continue;
                if (Mathf.Max(Mathf.Abs(b.K0.x - k.x), Mathf.Abs(b.K0.y - k.y)) <= r || Mathf.Max(Mathf.Abs(b.K1.x - k.x), Mathf.Abs(b.K1.y - k.y)) <= r) return true;
            }
            return false;
        }
        /// <summary>A build on blocks keeps squares only round its pieces: a floor over a held beam's end may lie past them, so the beam adds that square (fault 5; GridFound's own squares untouched)</summary>
        void BeamCell(Slab s, Vector2Int k, int lv)
        {
            if (!s.Found || s.Cells.ContainsKey(k) || !BeamHoldsFloor(s, k, lv)) return;
            var m = CellWorld(s, k); s.Cells[k] = new Cell { K = k, At = new Vector3(m.x, G(m.x, m.z), m.z) }; FoundFresh(s, k);
        }
        // FloorHold's last step: a floor that today's path does not hold, but a beam does, holds as the end of a path
        void BeamFloors(Slab s, Dictionary<GridFloor, int> res)
        {
            if (!HasBeams(s)) return;
            foreach (var f in new List<GridFloor>(res.Keys)) if (res[f] < 0 && BeamHoldsFloor(s, f.K, f.Level)) res[f] = floorReachN;
        }

        // ---------------- a piece in the way ----------------
        /// <summary>"" unless a beam lies inside a piece standing on square k from half-level lo to hi (its top at hi may carry one)</summary>
        public string BeamIn(Slab s, Vector2Int k, int lo, int hi)
        {
            if (!HasBeams(s)) return "";
            foreach (var b in BeamsOf(s)) if (!b.Brace && (b.K0 == k || b.K1 == k) && b.K > lo && b.K < hi) return "a beam lies there";
            return "";
        }

        // ---------------- taking one down by hand ----------------
        /// <summary>It may go only if no other beam, brace or floor loses its hold by it</summary>
        public bool CanTakeBeam(GridBeam b, out string why)
        {
            why = ""; var s = b.S;
            var fall = BeamsThatFall(s, b);
            if (fall.Count > 0) { why = $"can't take it down: {(fall[0].Brace ? "a brace" : "a beam")} beyond it would lose its hold: take that one down first"; return false; }
            var list = BeamsOf(s); var before = FloorHold(s, null); list.Remove(b);
            try { var after = FloorHold(s, null); foreach (var kv in before) if (kv.Value >= 0 && after.TryGetValue(kv.Key, out int d) && d < 0) { why = "a floor rests on it: take the floor up first"; return false; } }
            finally { list.Add(b); }
            return true;
        }
        /// <summary>Its logs laid beside it, as many as it still holds (a column's rule: a log does not go into the pack)</summary>
        void BeamGiveBack(GridBeam b)
        {
            var p = b.Brace ? Piece.Brace : Piece.Beam; int cost = PieceRow(b.RowId) != null ? PieceRow(b.RowId).Whole("cost") : NeedN(p), n = HammerRule.Back(cost, b.Hp, b.MaxHp); string need = Need(p);
            paid.TryGetValue(b, out var l); paid.Remove(b);
            if (need == "log") { for (int i = 0; i < n; i++) LogBack(l != null && i < l.Count ? l[i] as WoodPiece : null, b.transform.position); }
            else for (int i = 0; i < n; i++) inv.Inv.Add(need, l != null && i < l.Count && l[i] != null ? l[i] : need);
            TakenBack += n; TakenLost += Mathf.Max(0, cost - n);
        }

        // ---------------- the save ----------------
        // kind 6 beam: square = its first, level = its top K, len 2, x = axis, y = way; kind 7 brace: square = its foot, level = its top, len 1, x = axis, y = way
        int BeamsPut(Slab s, List<float> a)
        {
            if (!beamsOf.ContainsKey(s)) return 0;
            int n = 0; foreach (var b in BeamsOf(s)) { Put(a, b.Brace ? KBrace : KBeam, b.K0, b.K, b.Hp, b.MaxHp, b.Brace ? 1f : b.Len, b.A, b.D, 0f); n++; }
            return n;
        }
        // a load sets it as it was saved (with the switch off too: the build keeps its rule); it is not asked again, as walls are not
        void BeamRestore(Slab s, bool brace, Vector2Int k, int lv, float[] a, int q)
        {
            int ax = Mathf.Clamp(Mathf.RoundToInt(a[q + 7]), 0, 1), d = a[q + 8] < 0f ? -1 : 1;
            var b = brace ? SetBrace(s, k, ax, d, lv) : SetBeam(s, k, ax, d, lv, a[q + 6] < 1.5f ? 1 : 2); // the length from the save: an old save says 2
            b.MaxHp = a[q + 5]; b.Hp = Mathf.Clamp(a[q + 4], 0f, b.MaxHp); beamCountDue = true;
        }
    }
}
