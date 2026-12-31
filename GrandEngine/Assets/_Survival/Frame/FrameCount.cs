using System;
using System.Collections.Generic;

namespace GE.Survival.Frame
{
    // BUILD-1 (the director, 30 Dec: "Use the counted rule with braces, plus your two additions"; page reports/office/build-system-1, section 7e).
    // The support count: which pieces of a build hold. Plain C#: no scene, no Unity type, whole numbers only, so every machine counts the same.
    // It is the count of rules_brace.py (the page's script), line for line; the tests hold it against that script's builds piece by piece.
    //
    // Grid: squares of 1 m, heights in HALF metres (k).
    //   Column, Wall, Door, Window: one half-metre cell from k to k+1 (a 1 m wall is two cells).
    //   Beam: a beam square lying at height k along axis A (0 = x, 1 = y).   Floor: a floor square at height k.
    //   Brace: in the bay from square (x, y) to the next along A, from k to k+2. S = +1: its low end is at (x, y); S = -1: at the far square.
    // The rule, in twelfths of a square so every cost is whole:
    //   a beam counts 12 x beam_m from a support; a square along costs 12, the support's own too; a square holds while what is left covers its cost
    //   a stack on the ground counts 24 x stack_m; half a metre up costs 12
    //   B1  where a brace whose foot is on the ground's own pieces meets a beam, the beam counts again from there (knee_line braces in a line at most)
    //   B2  rows 1 m apart joined by a filled bay count as one: a square costs 12 / rows (braced_most at most) while the chain from the support is
    //       unbroken; the rows count no more than the columns braced together under the support. Upright the same, per level.
    //   a bay is FILLED by a brace, or by two neighbours of which one is a wall (a door or a window does not fill)
    //   a wall is heavy: where a wall and no brace fills the bay, the cost is wall_cost_halves / 2 times as much
    //   both ends: a whole row between two supports gets one square more, where the two counts meet
    //   what stands on a beam and not on the ground pays 6 / rows per half metre from what the beam square has left; the count never starts again
    //   a floor holds on, or reach_flat beside (corners too), a holding beam, a top or the ground; a wall hangs reach_wall sideways from a standing one
    // One cell holds one piece: of two cell pieces given for the same cell, the first counts and the other never holds (placing must refuse it).
    // The count takes ONE material's numbers for a whole build (the script is wood only): a build of mixed materials is not decided yet.
    // Braces and walls as braces are step 9 of the plan. They are written here now: the script has them woven through the count, and cutting them
    // out would have cost more than porting it whole. A build with no brace piece never meets B1; wallBrace = false turns the walls' share off.
    public enum FrameKind : byte { Column = 0, Wall = 1, Door = 2, Window = 3, Beam = 4, Floor = 5, Brace = 6 }

    public readonly struct FramePiece : IEquatable<FramePiece>
    {
        public readonly FrameKind Kind; public readonly int X, Y, K, A, S;
        public FramePiece(FrameKind kind, int x, int y, int k, int a = 0, int s = 0)
        {
            Kind = kind; X = x; Y = y; K = k; A = kind == FrameKind.Beam || kind == FrameKind.Brace ? a : 0; S = kind == FrameKind.Brace ? (s < 0 ? -1 : 1) : 0;
        }
        public bool IsCell => Kind <= FrameKind.Window;
        /// <summary>One whole number per piece; x, y and k must lie within -30000..30000</summary>
        public long Key => FrameCount.Pack((int)Kind, X, Y, K, A, S);
        public bool Equals(FramePiece o) => Kind == o.Kind && X == o.X && Y == o.Y && K == o.K && A == o.A && S == o.S;
        public override bool Equals(object o) => o is FramePiece p && Equals(p);
        public override int GetHashCode() => Key.GetHashCode();
        public override string ToString() => $"{Kind} {X} {Y} {K} {A} {S}";
    }

    /// <summary>The count's numbers for one material: a row of the sheet frame_reach.csv. None of them is written in code</summary>
    public sealed class FrameNumbers
    {
        public int FlatSquares, BeamM, StackM, WallSquares, BracedMost, KneeLine, BothEnds, WallCostHalves;
    }

    public static class FrameCount
    {
        public const int NoGround = -1000000;
        const int O = 32768;
        internal static long Pack(int kind, int x, int y, int k, int a, int s) => ((long)kind << 52) | ((long)(s > 0 ? 1 : 0) << 49) | ((long)a << 48) | ((long)(x + O) << 32) | ((long)(y + O) << 16) | (long)(k + O);
        static long CK(int x, int y, int k) => ((long)(x + O) << 32) | ((long)(y + O) << 16) | (long)(k + O);
        static long BK(int x, int y, int k, int a) => Pack(4, x, y, k, a, 0);
        static long RK(int x, int y, int k, int a, int s) => Pack(6, x, y, k, a, s);
        static readonly int[] EX = { 1, 0 }, EY = { 0, 1 };

        /// <summary>The pieces that hold, by one pass of the count. Ground: the height in half metres of the ground under a square, or NoGround</summary>
        public static HashSet<FramePiece> Hold(IEnumerable<FramePiece> pieces, Func<int, int, int> ground, FrameNumbers n, bool wallBrace = true)
            => new Solver(pieces, ground, n, wallBrace).Run();

        /// <summary>What is left standing once everything that does not hold has fallen, and what then no longer holds, until the rest stands</summary>
        public static HashSet<FramePiece> Standing(IEnumerable<FramePiece> pieces, Func<int, int, int> ground, FrameNumbers n, bool wallBrace = true)
        {
            var now = new HashSet<FramePiece>(pieces);
            while (true)
            {
                var h = Hold(now, ground, n, wallBrace);
                if (h.Count == now.Count) return h;
                now = h;
            }
        }

        /// <summary>Would this piece hold if it were placed now (the ghost's question)</summary>
        public static bool WouldHold(HashSet<FramePiece> standing, FramePiece piece, Func<int, int, int> ground, FrameNumbers n, bool wallBrace = true)
        {
            if (standing.Contains(piece)) return true;
            standing.Add(piece);
            try { return Hold(standing, ground, n, wallBrace).Contains(piece); }
            finally { standing.Remove(piece); }
        }

        const int ModeS = 1, ModeN = 2; // a beam square's count came from a support, or is a bare one; else an unbroken truss: TMode(b, d, rows)
        static int TMode(int b, int d, int me) => 0x1000 | (b << 8) | ((d > 0 ? 1 : 0) << 4) | me;

        struct MV { public int Mode, V; }

        sealed class Solver
        {
            readonly Func<int, int, int> gh; readonly FrameNumbers N; readonly bool wallBrace;
            readonly List<FramePiece> all = new List<FramePiece>(), beams = new List<FramePiece>(), braces = new List<FramePiece>(), cells = new List<FramePiece>();
            readonly Dictionary<long, FrameKind> cell = new Dictionary<long, FrameKind>();
            readonly HashSet<long> beamSet = new HashSet<long>(), braceSet = new HashSet<long>();
            readonly HashSet<long> founded = new HashSet<long>(), valid = new HashSet<long>(), hang = new HashSet<long>();
            readonly HashSet<long> holdCell = new HashSet<long>(), holdBeam = new HashSet<long>(), holdBrace = new HashSet<long>();
            readonly Dictionary<long, List<MV>> st = new Dictionary<long, List<MV>>(), up = new Dictionary<long, List<MV>>();
            readonly List<FramePiece> stOrder = new List<FramePiece>();
            readonly List<int> hs = new List<int>(8); bool heavyRows; bool changed;

            public Solver(IEnumerable<FramePiece> pieces, Func<int, int, int> ground, FrameNumbers n, bool wallBrace)
            {
                gh = ground; N = n; this.wallBrace = wallBrace;
                var seen = new HashSet<long>();
                foreach (var p in pieces)
                {
                    if (!seen.Add(p.Key)) continue;
                    all.Add(p);
                    if (p.IsCell) { long c = CK(p.X, p.Y, p.K); if (!cell.ContainsKey(c)) { cell[c] = p.Kind; cells.Add(p); } }
                    else if (p.Kind == FrameKind.Beam) { beams.Add(p); beamSet.Add(p.Key); }
                    else if (p.Kind == FrameKind.Brace) { braces.Add(p); braceSet.Add(p.Key); }
                }
            }

            static bool Stiff(FrameKind k) => k == FrameKind.Column || k == FrameKind.Wall;
            bool WallPair(long c1, long c2, bool mustHold)
            {
                if (!cell.TryGetValue(c1, out var k1) || !cell.TryGetValue(c2, out var k2)) return false;
                if (!Stiff(k1) || !Stiff(k2) || (k1 != FrameKind.Wall && k2 != FrameKind.Wall)) return false;
                return !mustHold || (holdCell.Contains(c1) && holdCell.Contains(c2));
            }
            // is the bay from (x, y) to the next square along a filled at half-level lv: 2 by a brace, 1 by a wall, 0 not
            int Fill(int x, int y, int a, int lv)
            {
                if (holdBrace.Contains(RK(x, y, lv, a, 1)) || holdBrace.Contains(RK(x, y, lv, a, -1)) || holdBrace.Contains(RK(x, y, lv - 1, a, 1)) || holdBrace.Contains(RK(x, y, lv - 1, a, -1))) return 2;
                if (!wallBrace) return 0;
                return WallPair(CK(x, y, lv), CK(x + EX[a], y + EY[a], lv), true) ? 1 : 0;
            }
            // the same by what is placed (used for how high the ground's own stacks may go)
            int FillPlaced(int x, int y, int a, int lv)
            {
                if (braceSet.Contains(RK(x, y, lv, a, 1)) || braceSet.Contains(RK(x, y, lv, a, -1)) || braceSet.Contains(RK(x, y, lv - 1, a, 1)) || braceSet.Contains(RK(x, y, lv - 1, a, -1))) return 2;
                if (!wallBrace) return 0;
                return WallPair(CK(x, y, lv), CK(x + EX[a], y + EY[a], lv), false) ? 1 : 0;
            }
            int Cost2(int n, bool heavy) => (12 / n) * (heavy && n > 1 ? N.WallCostHalves : 2); // twice the cost of one square or half metre
            // columns braced together at this half-level, in a line, BracedMost at most; and whether a wall does the bracing
            void Group(int x, int y, int k, out int bestN, out bool bestHeavy)
            {
                bestN = 1; bestHeavy = false;
                for (int a = 0; a < 2; a++)
                {
                    int n = 1; bool heavy = false;
                    for (int d = 1; d >= -1; d -= 2)
                    {
                        int cx = x, cy = y;
                        while (n < N.BracedMost)
                        {
                            int nx = cx + d * EX[a], ny = cy + d * EY[a], ox = d > 0 ? cx : nx, oy = d > 0 ? cy : ny, fl = FillPlaced(ox, oy, a, k);
                            int nk = cell.ContainsKey(CK(nx, ny, k)) ? k : k - 1; // the neighbour may be one cell behind, so two stacks can be raised in turn;
                            if (fl == 0 && wallBrace && cell.ContainsKey(CK(nx, ny, nk)) && WallPair(CK(cx, cy, k), CK(nx, ny, nk), false)) fl = 1; // it may itself stand on a beam
                            if ((cell.ContainsKey(CK(nx, ny, nk)) || gh(nx, ny) == k) && fl != 0) { n++; cx = nx; cy = ny; heavy = heavy || fl == 1; }
                            else break;
                        }
                    }
                    if (Cost2(n, heavy) < Cost2(bestN, bestHeavy)) { bestN = n; bestHeavy = heavy; }
                }
            }
            bool Support(FramePiece q) => gh(q.X, q.Y) == q.K || valid.Contains(CK(q.X, q.Y, q.K - 1));
            static bool Put(Dictionary<long, List<MV>> d, long key, int mode, int v)
            {
                if (!d.TryGetValue(key, out var e)) { e = new List<MV>(2); d[key] = e; }
                for (int i = 0; i < e.Count; i++)
                    if (e[i].Mode == mode) { if (e[i].V < v) { e[i] = new MV { Mode = mode, V = v }; return true; } return false; }
                e.Add(new MV { Mode = mode, V = v }); return true;
            }
            bool PutSt(FramePiece q, int mode, int v)
            {
                long key = q.Key; bool had = st.ContainsKey(key);
                if (!Put(st, key, mode, v)) return false;
                if (!had) stOrder.Add(q);
                return true;
            }
            // the heights of the rows braced together at square q toward d (into hs, sorted), and whether a wall does the bracing
            void Rows(FramePiece q, int d)
            {
                int x = q.X, y = q.Y, k = q.K, a = q.A, ox = d > 0 ? x : x - EX[a], oy = d > 0 ? y : y - EY[a];
                hs.Clear(); hs.Add(k); heavyRows = false;
                int h = k;
                while (holdBeam.Contains(BK(x, y, h + 2, a)))
                {
                    int f1 = Fill(ox, oy, a, h), f2 = f1 == 0 ? 0 : Fill(ox, oy, a, h + 1);
                    if (f1 == 0 || f2 == 0) break;
                    heavyRows = heavyRows || f1 == 1 || f2 == 1; h += 2; hs.Add(h);
                }
                h = k;
                while (holdBeam.Contains(BK(x, y, h - 2, a)))
                {
                    int f1 = Fill(ox, oy, a, h - 2), f2 = f1 == 0 ? 0 : Fill(ox, oy, a, h - 1);
                    if (f1 == 0 || f2 == 0) break;
                    heavyRows = heavyRows || f1 == 1 || f2 == 1; h -= 2; hs.Add(h);
                }
                hs.Sort();
            }
            // columns (or ground) braced together behind the support, the rows carried back over them
            int BaseCount(FramePiece q, int d)
            {
                int a = q.A, lo = hs[0], hi = hs[hs.Count - 1], b = 1, px = q.X, py = q.Y;
                for (int j = 1; j < N.BracedMost; j++)
                {
                    int sx = px - d * EX[a], sy = py - d * EY[a], ox = d > 0 ? sx : px, oy = d > 0 ? sy : py;
                    bool ok = gh(sx, sy) == lo || valid.Contains(CK(sx, sy, lo - 1));
                    for (int i = 0; ok && i < hs.Count; i++) ok = holdBeam.Contains(BK(sx, sy, hs[i], a));
                    if (ok)
                    {
                        int from = Math.Max(Math.Max(gh(sx, sy), gh(px, py)), lo - 1000);
                        for (int lv = from; ok && lv < hi; lv++) ok = Fill(ox, oy, a, lv) != 0;
                    }
                    if (!ok) break;
                    b++; px = sx; py = sy;
                }
                return b;
            }
            bool FootOk(int fx, int fy, int k) => gh(fx, fy) >= k || valid.Contains(CK(fx, fy, k)) || valid.Contains(CK(fx, fy, k - 1));
            bool Meets(int mx, int my, int h) => holdBeam.Contains(BK(mx, my, h, 0)) || holdBeam.Contains(BK(mx, my, h, 1)) || holdCell.Contains(CK(mx, my, h)) || holdCell.Contains(CK(mx, my, h - 1)) || gh(mx, my) >= h;

            void Step(FramePiece q, int d, bool relax)
            {
                int a = q.A, k = q.K, nx = q.X + d * EX[a], ny = q.Y + d * EY[a];
                if (!beamSet.Contains(BK(nx, ny, k, a))) return;
                Rows(q, d); int m = Math.Min(N.BracedMost, hs.Count); bool heavy = heavyRows;
                var list = st[q.Key]; int baseB = -1;
                for (int i = 0; i < list.Count; i++)
                {
                    int mode = list[i].Mode, pv = list[i].V, b, me;
                    if (mode == ModeS) { if (baseB < 0) baseB = m > 1 ? BaseCount(q, d) : 1; b = baseB; me = Math.Min(m, b); }
                    else if (mode != ModeN && ((mode >> 4) & 1) == (d > 0 ? 1 : 0)) { b = (mode >> 8) & 15; me = Math.Min(m, b); }
                    else { b = 1; me = 1; }
                    int cost = Cost2(me, heavy) / 2, v = pv - cost;
                    if (v < (relax ? 0 : cost)) continue;
                    if (relax) v = cost;
                    int nm = me > 1 ? TMode(b, d, me) : ModeN;
                    if (me > 1)
                    {
                        for (int j = 0; j < hs.Count; j++)
                        {
                            var t = new FramePiece(FrameKind.Beam, nx, ny, hs[j], a);
                            if (beamSet.Contains(t.Key) && PutSt(t, nm, v)) changed = true;
                        }
                    }
                    else if (PutSt(new FramePiece(FrameKind.Beam, nx, ny, k, a), nm, v)) changed = true;
                }
            }

            public HashSet<FramePiece> Run()
            {
                // cells that reach the ground through cells
                cells.Sort((p, q) => p.K.CompareTo(q.K));
                foreach (var c in cells) if (c.K == gh(c.X, c.Y) || founded.Contains(CK(c.X, c.Y, c.K - 1))) founded.Add(CK(c.X, c.Y, c.K));
                // the ground's own stacks, as high as their bracing lets them stand: each half metre pays by the bracing at its own level
                foreach (var c in cells)
                {
                    if (c.K != gh(c.X, c.Y)) continue;
                    int left = 24 * N.StackM, kk = c.K;
                    while (founded.Contains(CK(c.X, c.Y, kk)))
                    {
                        Group(c.X, c.Y, kk, out int g, out bool heavy);
                        left -= Cost2(g, heavy) / 2;
                        if (left < 0) break;
                        valid.Add(CK(c.X, c.Y, kk)); kk++;
                    }
                }
                foreach (var c in valid) holdCell.Add(c);
                int beamCount = 12 * N.BeamM;
                changed = true;
                while (changed)
                {
                    changed = false;
                    foreach (var q in beams) if (Support(q) && PutSt(q, ModeS, beamCount)) changed = true;
                    foreach (var q in braces) // B1, and whether a brace holds at all
                    {
                        int a = q.A, fx = q.S > 0 ? q.X : q.X + EX[a], fy = q.S > 0 ? q.Y : q.Y + EY[a], tx = q.S > 0 ? q.X + EX[a] : q.X, ty = q.S > 0 ? q.Y + EY[a] : q.Y;
                        bool b1 = FootOk(fx, fy, q.K);
                        int lx = fx, ly = fy;
                        for (int j = 1; !b1 && j < N.KneeLine; j++) // braces below in the same line, down to one whose foot is on the ground's own pieces
                        {
                            int px = lx, py = ly; lx -= tx - fx; ly -= ty - fy;
                            if (!holdBrace.Contains(RK(Math.Min(lx, px), Math.Min(ly, py), q.K - 2 * j, a, q.S))) break;
                            b1 = FootOk(lx, ly, q.K - 2 * j);
                        }
                        if ((b1 || Meets(fx, fy, q.K) || Meets(tx, ty, q.K + 2)) && holdBrace.Add(q.Key)) changed = true;
                        var top = new FramePiece(FrameKind.Beam, tx, ty, q.K + 2, a);
                        if (b1 && beamSet.Contains(top.Key) && PutSt(top, ModeN, beamCount)) changed = true;
                    }
                    for (int i = 0; i < stOrder.Count; i++) if (holdBeam.Add(stOrder[i].Key)) changed = true;
                    int n0 = stOrder.Count;
                    for (int i = 0; i < n0; i++) { Step(stOrder[i], 1, false); Step(stOrder[i], -1, false); } // steps along a row
                    if (N.BothEnds > 0) // both ends: a whole row between two supports gets one square more, where the two counts meet
                    {
                        n0 = stOrder.Count;
                        for (int i = 0; i < n0; i++)
                        {
                            var q = stOrder[i]; if (!HasMode(st[q.Key], ModeS)) continue;
                            int a = q.A, cx = q.X, cy = q.Y, len = 1, miss = 0, missAt = -1; bool whole = false;
                            while (true)
                            {
                                cx += EX[a]; cy += EY[a];
                                var t = new FramePiece(FrameKind.Beam, cx, cy, q.K, a);
                                if (!beamSet.Contains(t.Key)) break;
                                len++;
                                if (Support(t)) { whole = true; break; }
                                if (!st.ContainsKey(t.Key)) { miss++; missAt = len - 1; }
                            }
                            if (!whole || len < 3 || miss != 1) continue;
                            var before = new FramePiece(FrameKind.Beam, q.X + (missAt - 1) * EX[a], q.Y + (missAt - 1) * EY[a], q.K, a);
                            var after = new FramePiece(FrameKind.Beam, q.X + (missAt + 1) * EX[a], q.Y + (missAt + 1) * EY[a], q.K, a);
                            if (st.ContainsKey(before.Key)) Step(before, 1, true);
                            if (st.ContainsKey(after.Key)) Step(after, -1, true);
                        }
                    }
                    foreach (var c in cells) // what stands on a beam, and what hangs sideways
                    {
                        long ck = CK(c.X, c.Y, c.K);
                        if (founded.Contains(ck)) continue; // a stack that stands on the ground holds by its own count only: a beam on it gives it no new one
                        for (int a = 0; a < 2; a++)
                            if (st.TryGetValue(BK(c.X, c.Y, c.K, a), out var e))
                                for (int i = 0; i < e.Count; i++)
                                {
                                    int me = e[i].Mode == ModeS || e[i].Mode == ModeN ? 1 : e[i].Mode & 15, cost = 6 / me;
                                    if (e[i].V - cost >= cost && Put(up, ck, me, e[i].V - cost)) changed = true;
                                }
                        if (up.TryGetValue(CK(c.X, c.Y, c.K - 1), out var below))
                            for (int i = 0; i < below.Count; i++)
                            {
                                int me = below[i].Mode, cost = 6 / me;
                                if (below[i].V - cost >= cost && Put(up, ck, me, below[i].V - cost)) changed = true;
                            }
                        if (N.WallSquares > 0 && c.Kind != FrameKind.Column && !up.ContainsKey(ck) && !hang.Contains(ck))
                        {
                            long n1 = CK(c.X + 1, c.Y, c.K), n2 = CK(c.X - 1, c.Y, c.K), n3 = CK(c.X, c.Y + 1, c.K), n4 = CK(c.X, c.Y - 1, c.K);
                            if (valid.Contains(n1) || up.ContainsKey(n1) || valid.Contains(n2) || up.ContainsKey(n2) || valid.Contains(n3) || up.ContainsKey(n3) || valid.Contains(n4) || up.ContainsKey(n4)) { hang.Add(ck); changed = true; }
                        }
                        if ((up.ContainsKey(ck) || hang.Contains(ck)) && holdCell.Add(ck)) changed = true;
                    }
                    foreach (var q in beams) // a beam on a stack that stands on a beam: the count goes on, it never starts again
                        if (up.TryGetValue(CK(q.X, q.Y, q.K - 1), out var e))
                            for (int i = 0; i < e.Count; i++) if (PutSt(q, ModeN, e[i].V)) changed = true;
                }
                var hold = new HashSet<FramePiece>();
                int r = N.FlatSquares;
                foreach (var p in all)
                {
                    if (p.IsCell) { if (holdCell.Contains(CK(p.X, p.Y, p.K)) && cell[CK(p.X, p.Y, p.K)] == p.Kind) hold.Add(p); }
                    else if (p.Kind == FrameKind.Beam) { if (holdBeam.Contains(p.Key)) hold.Add(p); }
                    else if (p.Kind == FrameKind.Brace) { if (holdBrace.Contains(p.Key)) hold.Add(p); }
                    else
                    {
                        bool ok = false;
                        for (int dx = -r; dx <= r && !ok; dx++)
                            for (int dy = -r; dy <= r && !ok; dy++)
                            {
                                int nx = p.X + dx, ny = p.Y + dy; long under = CK(nx, ny, p.K - 1);
                                ok = gh(nx, ny) == p.K || valid.Contains(under) || up.ContainsKey(under) || holdBeam.Contains(BK(nx, ny, p.K, 0)) || holdBeam.Contains(BK(nx, ny, p.K, 1));
                            }
                        if (ok) hold.Add(p);
                    }
                }
                return hold;
            }
            static bool HasMode(List<MV> e, int mode) { for (int i = 0; i < e.Count; i++) if (e[i].Mode == mode) return true; return false; }
        }
    }
}
