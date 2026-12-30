using System.Collections.Generic;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.Items
{
    // one thing in the world, from the rules (step 2: data only; the grey shapes come in step 3)
    public struct PlacedItem
    {
        public int Row, Cx, Cz, K, Member; public string Id; public Vector3 At; public float Yaw;
        public Vector2 Tree; public bool HasTree; // tree things: the trunk they belong to (world xz)
        public ulong Grown; // KEPT-1: its grown id (0 with kept.store off: none is made)
        // the stable name: placement cell + thing + spot + member. Step 5 keys "picked up" on it.
        public string Key => $"{Cx}:{Cz}:{Id}:{K}.{Member}";
    }

    // ITEMS-1 step 2: placement from the seed and the position only. The world is cut in fixed cells (table.cellM, 64 m); each
    // cell's things come from a hash of (seed, cell, thing id), so a cell gives the same things whatever was made before it and
    // whatever page it loads in. Spacing without load order: every cell makes its candidate spots first (pure), and a spot is kept
    // only if no spot of the same thing (and, for beat things, no beat spot) within the spacing has a higher random rank.
    public sealed class ItemPlacer
    {
        public readonly ItemTable Table; public readonly ILandFacts Land; public readonly int Seed;
        readonly Dictionary<(int, int, int), List<Cand>> cands = new Dictionary<(int, int, int), List<Cand>>();
        readonly uint[] idHash; readonly List<TreeFact> treeBuf = new List<TreeFact>();
        struct Cand { public Vector2 At; public float Rank; public int K; }

        public ItemPlacer(ItemTable table, ILandFacts land, int seed)
        {
            Table = table; Land = land; Seed = seed; idHash = new uint[table.rows.Count];
            for (int r = 0; r < idHash.Length; r++) idHash[r] = Fnv(table.rows[r].id);
            if (land is ValleyLandFacts v && v.Gen != null) { Big = v.Gen.Shape.valley.land12k && v.Gen.Shape.valley.fromNet; forest = v.Gen.Valley?.Forest; }
        }
        // FOREST-ROCKS-1: the 12 km land reads each row's openPerHa12k for its open rule (and the dead forest's trees keep the pieces off); today's land reads openPerHa as before
        public bool Big { get; private set; }
        readonly GE.Survival.Terrain.DeadForest forest; readonly List<GE.Survival.Terrain.ForestTree> forestBuf = new List<GE.Survival.Terrain.ForestTree>();
        public float OpenPerHa(ItemRule row) => Big ? row.openPerHa12k : row.openPerHa;

        public float CellM => Table.cellM;
        // OPEN-SPEED (Lead 12-17): ids the host hides (ItemsRig.Hidden): their rows make no candidates and no things. Set before the
        // first cell (a change needs a fresh placer: the candidates are kept per cell)
        public System.Collections.Generic.ICollection<string> Hidden;
        bool Hid(int r) => Hidden != null && Hidden.Count > 0 && Hidden.Contains(Table.rows[r].id);
        public void CellOf(float x, float z, out int cx, out int cz) { cx = Mathf.FloorToInt(x / CellM); cz = Mathf.FloorToInt(z / CellM); }

        // every thing whose spot lies in this cell
        public List<PlacedItem> Cell(int cx, int cz, List<PlacedItem> into = null)
        {
            into ??= new List<PlacedItem>();
            for (int r = 0; r < Table.rows.Count; r++)
            {
                var row = Table.rows[r]; if (Hid(r)) continue;
                foreach (var c in Cands(cx, cz, r))
                {
                    if (!Kept(cx, cz, r, c)) continue;
                    Members(row, r, cx, cz, c, into);
                }
            }
            return into;
        }

        // all cells touching a world rectangle
        public List<PlacedItem> Area(Rect a)
        {
            var list = new List<PlacedItem>();
            CellOf(a.xMin, a.yMin, out int x0, out int z0); CellOf(a.xMax, a.yMax, out int x1, out int z1);
            for (int cz = z0; cz <= z1; cz++) for (int cx = x0; cx <= x1; cx++) Cell(cx, cz, list);
            return list;
        }

        // ---- candidates (pure per cell) ----
        List<Cand> Cands(int cx, int cz, int r)
        {
            var key = (cx, cz, r); if (cands.TryGetValue(key, out var got)) return got;
            var row = Table.rows[r]; var list = new List<Cand>();
            if (Hid(r)) { cands[key] = list; return list; } // hidden: nothing, and nothing it would beat
            var rng = new Rng(Seed, cx, cz, idHash[r], 0);
            if (row.TreeRow)
            {
                treeBuf.Clear(); Land.TreesIn(new Rect(cx * CellM, cz * CellM, CellM, CellM), treeBuf);
                treeBuf.Sort((a, b) => a.Cz != b.Cz ? a.Cz.CompareTo(b.Cz) : a.Cx.CompareTo(b.Cx));
                for (int t = 0; t < treeBuf.Count; t++)
                {
                    var tr = treeBuf[t]; float rank = rng.Next();
                    if (tr.Kind != row.tree || !row.InSub(Land.Sub(tr.At.x, tr.At.y))) continue;
                    list.Add(new Cand { At = tr.At, Rank = rank, K = t });
                }
            }
            else if (row.BankRow && row.perBankM > 0f) BankCands(cx, cz, r, row, list);
            else
            {
                float tries = row.perHa * CellM * CellM / 10000f; int n = Mathf.FloorToInt(tries); if (rng.Next() < tries - n) n++;
                for (int k = 0; k < n; k++)
                {
                    var at = new Vector2((cx + rng.Next()) * CellM, (cz + rng.Next()) * CellM); float rank = rng.Next(); // 3 draws a try, always
                    if (Fits(row, at)) list.Add(new Cand { At = at, Rank = rank, K = k });
                }
            }
            if (OpenPerHa(row) > 0f && !row.TreeRow) // COBBLE-OPEN: single pieces on open flat ground too, on their own draws (the row's own spots unchanged)
            {
                var ro = new Rng(Seed, cx, cz, idHash[r], 3);
                float tries = OpenPerHa(row) * CellM * CellM / 10000f; int n = Mathf.FloorToInt(tries); if (ro.Next() < tries - n) n++;
                for (int k = 0; k < n; k++)
                {
                    var at = new Vector2((cx + ro.Next()) * CellM, (cz + ro.Next()) * CellM); float rank = ro.Next();
                    if (FitsOpen(row, at)) list.Add(new Cand { At = at, Rank = rank, K = OpenK + k });
                }
            }
            if (Big && !row.TreeRow) Causes(cx, cz, r, row, list); // FOREST-ROCKS-1: the 12 km land's rocks by cause
            if (cands.Count > 60000) cands.Clear(); // pure per (cell, row): forgetting only costs a remake
            cands[key] = list; return list;
        }

        // Lead 12-15 (ruling 6): bank things by metres of bank. Samples sit every 1 / perBankM along each line's arc length (a phase
        // per thing and seed, so the spacing runs on across line pieces and cells); each sample has its own draws (seed, piece,
        // sample number), takes a bank (either side), finds the water's edge along the normal and is set into the row's band past
        // it. Kept only if that spot is in this cell and the full land rule fits. No random tries far from water.
        readonly List<RiverSeg> segBuf = new List<RiverSeg>();
        public int LastBankSamples { get; private set; }
        void BankCands(int cx, int cz, int r, ItemRule row, List<Cand> list)
        {
            var cell = new Rect(cx * CellM, cz * CellM, CellM, CellM); float step = 1f / row.perBankM; int k = 0;
            // a spot can lie up to half width + 12 m (the edge search) + the band from its line: look that far round the cell
            const float Margin = 48f;
            segBuf.Clear(); Land.RiverIn(new Rect(cell.x - Margin, cell.y - Margin, cell.width + 2f * Margin, cell.height + 2f * Margin), segBuf);
            float phase = new Rng(Seed, 0, 0, idHash[r], 1).Next() * step;
            foreach (var sg in segBuf)
            {
                var ab = sg.B - sg.A; float len = ab.magnitude; if (len < 1e-3f) continue; var tan = ab / len; var nrm = new Vector2(-tan.y, tan.x);
                long n0 = (long)System.Math.Ceiling((sg.ArcA - phase) / step);
                for (long n = n0; ; n++)
                {
                    float s = (float)(n * step + phase - sg.ArcA); if (s >= len) break; if (s < 0f) continue;
                    var sr = new Rng(Seed, sg.K, (int)n, idHash[r], 2);
                    float side = sr.Next() < 0.5f ? -1f : 1f, u = sr.Next(), rank = sr.Next(); int kk = k++;
                    var c = sg.A + tan * s; float out2 = sg.HalfWidth + 12f + Mathf.Max(Mathf.Abs(row.minM), Mathf.Abs(row.maxM)) + 1f;
                    if (c.x < cell.xMin - out2 || c.x > cell.xMax + out2 || c.y < cell.yMin - out2 || c.y > cell.yMax + out2) continue; // its spot can't land here
                    LastBankSamples++;
                    if (!Land.IsWater(c.x, c.y)) continue;
                    // the edge: out along the normal in 0.5 m steps, then halved twice
                    float e = 0f, reach = sg.HalfWidth + 12f; var nv = nrm * side;
                    while (e < reach && Land.IsWater(c.x + nv.x * (e + 0.5f), c.y + nv.y * (e + 0.5f))) e += 0.5f;
                    if (e >= reach) continue;
                    float lo = e, hi = e + 0.5f; for (int it = 0; it < 2; it++) { float m = (lo + hi) * 0.5f; if (Land.IsWater(c.x + nv.x * m, c.y + nv.y * m)) lo = m; else hi = m; }
                    var at = c + nv * ((lo + hi) * 0.5f + Mathf.Lerp(row.minM, row.maxM, u));
                    if (!cell.Contains(at)) continue;
                    if (Fits(row, at)) list.Add(new Cand { At = at, Rank = rank, K = kk });
                }
            }
        }

        bool Kept(int cx, int cz, int r, Cand c)
        {
            var row = Table.rows[r];
            if (c.K >= OpenK)
            {
                // OPEN-SPEED: an open piece keeps openSpacingM (0 = the row's spacingM) from the other open pieces (the higher rank
                // stays) and gives way to every one of the row's own spots within it; the row's own spots never see the open ones
                float os = row.openSpacingM > 0f ? row.openSpacingM : row.spacingM;
                if (os > 0f && OpenBeaten(cx, cz, r, c, os)) return false;
            }
            else if (row.spacingM > 0f && Beaten(cx, cz, r, c, row.spacingM, -1, true)) return false;
            if (row.beat && Table.beatM > 0f)
                for (int o = 0; o < Table.rows.Count; o++) if (o != r && Table.rows[o].beat && Beaten(cx, cz, o, c, Table.beatM, r)) return false;
            return true;
        }
        // is there a higher-ranked candidate of row `o` within `space` of c (c belongs to row `self`, cell cx,cz)?
        // ownOnly: the row's own spots only (the open pieces left out)
        bool Beaten(int cx, int cz, int o, Cand c, float space, int self = -1, bool ownOnly = false)
        {
            if (self < 0) self = o; int rr = Mathf.CeilToInt(space / CellM);
            for (int dz = -rr; dz <= rr; dz++) for (int dx = -rr; dx <= rr; dx++)
                foreach (var e in Cands(cx + dx, cz + dz, o))
                {
                    if (ownOnly && e.K >= OpenK) continue;
                    if (o == self && dx == 0 && dz == 0 && e.K == c.K) continue;
                    if ((e.At - c.At).sqrMagnitude >= space * space) continue;
                    if (e.Rank > c.Rank || (e.Rank == c.Rank && o < self)) return true;
                }
            return false;
        }

        bool OpenBeaten(int cx, int cz, int r, Cand c, float space)
        {
            // only the cells the disc touches (space is a few metres: mostly this cell alone)
            float x0 = c.At.x - space, x1 = c.At.x + space, z0 = c.At.y - space, z1 = c.At.y + space;
            int ax = Mathf.FloorToInt(x0 / CellM), bx = Mathf.FloorToInt(x1 / CellM), az = Mathf.FloorToInt(z0 / CellM), bz = Mathf.FloorToInt(z1 / CellM);
            for (int qz = az; qz <= bz; qz++) for (int qx = ax; qx <= bx; qx++)
                foreach (var e in Cands(qx, qz, r))
                {
                    if (qx == cx && qz == cz && e.K == c.K) continue;
                    if ((e.At - c.At).sqrMagnitude >= space * space) continue;
                    if (e.K < OpenK || e.Rank > c.Rank) return true;
                }
            return false;
        }

        // ---- the land rule of a row ----
        const int OpenK = 1 << 20; // candidate numbers from here up are COBBLE-OPEN pieces (one each, no patch)
        const int FootK = OpenK + (1 << 18), BreakK = OpenK + (1 << 19); // FOREST-ROCKS-1: from here up, groups by cause (they keep the open spacing)
        public static bool IsFoot(int k) => k >= FootK && k < BreakK; public static bool IsBreak(int k) => k >= BreakK;
        // FOREST-ROCKS-1 (director 12-30): on the 12 km land, small groups where a rock has a reason to lie: at the foot of a dead tree (a fallen one: at its roots)
        // and at the foot of a steep break or rock face. Pure per cell: the trees standing in this cell, then the cell's own tries, each on its own draws
        void Causes(int cx, int cz, int r, ItemRule row, List<Cand> list)
        {
            if (row.footShare12k > 0f && forest != null)
            {
                var ro = new Rng(Seed, cx, cz, idHash[r], 5); var lo = DeadForest.CellOf(cx * CellM, cz * CellM); var hi = DeadForest.CellOf((cx + 1) * CellM - 0.001f, (cz + 1) * CellM - 0.001f); int k = 0;
                for (int fz = lo.y; fz <= hi.y; fz++) for (int fx = lo.x; fx <= hi.x; fx++)
                {
                    if (!forest.TreeInCell(new Vector2Int(fx, fz), out var t)) continue; var tp = t.Pos; /* the tree */
                    if (Mathf.FloorToInt(tp.x / CellM) != cx || Mathf.FloorToInt(tp.y / CellM) != cz) continue; // the tree's own cell places it
                    float a = ro.Next() * Mathf.PI * 2f, d = ro.Next(), rank = ro.Next(); int kk = k++; if (!FootHolds(row, r, t)) continue;
                    float r0 = Mathf.Max(t.ButtCm * 0.005f * GE.Survival.Core.SizeLook.Wood, TrunkReachM(forest.K, t) + StoneHalfM(row) - 0.2f); // FOREST-ROCKS-1: start past the flared foot and the stone's half size (with the 0.25 below), so the trunk test does not refuse every side of a thick tree
                    for (int q = 0; q < 4; q++) // the drawn side first, then round the tree (on a slope the roots hold it on one side)
                    {
                        float aq = a + q * Mathf.PI * 0.5f; var at = tp + new Vector2(Mathf.Cos(aq), Mathf.Sin(aq)) * (r0 + 0.25f + 0.6f * d);
                        if (FitsCause(row, at, row.footSlope12kDeg) && !InTrunk(row, at)) { list.Add(new Cand { At = at, Rank = rank, K = FootK + kk }); break; }
                    }
                }
            }
            if (row.breakPerHa12k > 0f)
            {
                var ro = new Rng(Seed, cx, cz, idHash[r], 6); float tries = row.breakPerHa12k * CellM * CellM / 10000f; int n = Mathf.FloorToInt(tries); if (ro.Next() < tries - n) n++;
                for (int k = 0; k < n; k++)
                {
                    var at = new Vector2((cx + ro.Next()) * CellM, (cz + ro.Next()) * CellM); float rank = ro.Next();
                    if (!FitsCause(row, at, row.maxSlopeDeg)) continue; bool brk = false;
                    for (int q = 0; q < 8 && !brk; q++) { float a = q * Mathf.PI * 0.25f; for (float m = 1f; m <= 3f && !brk; m += 1f) if (Land.SlopeDeg(at.x + Mathf.Cos(a) * m, at.y + Mathf.Sin(a) * m) >= row.break12kDeg) brk = true; }
                    if (brk) list.Add(new Cand { At = at, Rank = rank, K = BreakK + k });
                }
            }
        }
        // FOREST-ROCKS-1 (Lead 12-30, close the gaps): a tree holds a group by its own draw (footShare12k); and the land is cut in squares of gap12kM: a square
        // whose trees hold none by their draw gives one to its tree with the lowest second draw. Each draw is the tree's own (seed, its forest cell) and a
        // square's answer is kept, so any page gives the same answer and each square is worked out once
        float TreeDraw(int r, in GE.Survival.Terrain.ForestTree t, int sub) => new Rng(Seed, t.Cell.x, t.Cell.y, idHash[r], sub).Next();
        readonly Dictionary<Vector3Int, Vector2Int> squareGives = new Dictionary<Vector3Int, Vector2Int>(); // (square, row) -> the forest cell of its tree that holds one (or none)
        static readonly Vector2Int NoTree = new Vector2Int(int.MinValue, int.MinValue);
        bool FootHolds(ItemRule row, int r, in GE.Survival.Terrain.ForestTree t)
        {
            if (TreeDraw(r, t, 11) < row.footShare12k) return true; float g = row.gap12kM; if (g <= 0f) return false;
            var sq = new Vector2Int(Mathf.FloorToInt(t.Pos.x / g), Mathf.FloorToInt(t.Pos.y / g));
            var key = new Vector3Int(sq.x, sq.y, r); if (!squareGives.TryGetValue(key, out var give))
            {
                give = NoTree; float best = 2f; bool any = false; var lo = GE.Survival.Terrain.DeadForest.CellOf(sq.x * g, sq.y * g); var hi = GE.Survival.Terrain.DeadForest.CellOf((sq.x + 1) * g - 0.001f, (sq.y + 1) * g - 0.001f);
                for (int fz = lo.y; fz <= hi.y && !any; fz++) for (int fx = lo.x; fx <= hi.x && !any; fx++)
                {
                    if (!forest.TreeInCell(new Vector2Int(fx, fz), out var o)) continue; if (Mathf.FloorToInt(o.Pos.x / g) != sq.x || Mathf.FloorToInt(o.Pos.y / g) != sq.y) continue;
                    if (TreeDraw(r, o, 11) < row.footShare12k) { any = true; break; } float d2 = TreeDraw(r, o, 12); if (d2 < best) { best = d2; give = o.Cell; }
                }
                if (any) give = NoTree; if (squareGives.Count > 20000) squareGives.Clear(); squareGives[key] = give;
            }
            return give == t.Cell;
        }
        // FOREST-ROCKS-1 (Lead 12-30, rocks inside trunks): a stone's middle stays out of every dead tree as the game draws it: a standing tree's foot with its root flare
        // (DeadForestView.Root: the snow-line rim is Lerp(1.03, 1 + 1.6 flare, 0.4) times the trunk's radius), a fallen tree all along where it lies, plus the stone's own half size.
        // The old test asked only within 0.6 m of a tree's middle with the bare radius: a fallen pole's length and the flare were missed
        public static float TrunkReachM(GE.Survival.Terrain.ForestRow k, in GE.Survival.Terrain.ForestTree t)
        {
            float r0 = t.ButtCm * 0.005f * GE.Survival.Core.SizeLook.Wood; if (t.Kind == GE.Survival.Terrain.ForestTreeKind.Fallen) return r0;
            float flare = k != null ? k.FootFlare : 0f; return r0 * Mathf.Max(1f, Mathf.Lerp(1.03f, 1f + 1.6f * flare, 0.4f));
        }
        /// <summary>How far a place lies outside a dead tree's drawn trunk, m (below 0 = inside)</summary>
        public static float OutsideTrunkM(GE.Survival.Terrain.ForestRow k, in GE.Survival.Terrain.ForestTree t, Vector2 p)
        {
            float d; if (t.Kind == GE.Survival.Terrain.ForestTreeKind.Fallen) { var tip = GE.Survival.Terrain.DeadForestView.Tip(t); var ab = tip - t.Pos; float u = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(p - t.Pos, ab) / ab.sqrMagnitude) : 0f; d = (p - (t.Pos + ab * u)).magnitude; }
            else d = (p - t.Pos).magnitude;
            return d - TrunkReachM(k, t);
        }
        /// <summary>The farthest a dead tree's trunk reaches from its middle (a fallen pole's whole length), m: the search radius for OutsideTrunkM</summary>
        public static float TrunkSearchM(GE.Survival.Terrain.ForestRow k) => k == null ? 2f : Mathf.Max(k.PoleHighHi * Mathf.Max(1f, k.FallenLongHi), 2f) + 1f;
        public static float StoneHalfM(ItemRule row) { var s = row.Size * GE.Survival.Core.SizeLook.Rock; return 0.5f * Mathf.Max(s.x, s.z); }
        readonly Dictionary<Vector2Int, List<GE.Survival.Terrain.ForestTree>> trunksNear = new Dictionary<Vector2Int, List<GE.Survival.Terrain.ForestTree>>(); // 16 m squares -> the trees whose trunk may reach in
        bool InTrunk(ItemRule row, Vector2 p)
        {
            const float sq = 16f; var key = new Vector2Int(Mathf.FloorToInt(p.x / sq), Mathf.FloorToInt(p.y / sq)); var k = forest.K;
            if (!trunksNear.TryGetValue(key, out var list))
            {   // once a square: the trees near it, the standing ones only where their foot can reach the square (a fallen pole reaches far)
                if (trunksNear.Count > 4096) trunksNear.Clear(); float half = 0.5f * sq, far = TrunkSearchM(k); var c = new Vector2((key.x + 0.5f) * sq, (key.y + 0.5f) * sq);
                forestBuf.Clear(); forest.Near(c.x, c.y, half * 1.415f + far, forestBuf); list = new List<GE.Survival.Terrain.ForestTree>();
                foreach (var t in forestBuf) if (t.Kind == GE.Survival.Terrain.ForestTreeKind.Fallen || (t.Pos - c).magnitude <= half * 1.415f + 3f) list.Add(t);
                trunksNear[key] = list;
            }
            float h = StoneHalfM(row); foreach (var t in list) if (OutsideTrunkM(k, t, p) < h) return true; return false;
        }
        bool FitsCause(ItemRule row, Vector2 p, float maxDeg) => Land.SlopeDeg(p.x, p.y) <= maxDeg && !Land.IsWater(p.x, p.y) && !Land.WaterWithin(p.x, p.y, 1f);
        public bool FitsOpen(ItemRule row, Vector2 p)
        {
            var L = Land; float x = p.x, z = p.y;
            // the cheapest test first (the answer is the same in any order)
            if (!(!L.NearestTree(x, z, row.openTreeM, out _) && L.SlopeDeg(x, z) <= row.maxSlopeDeg && !L.WaterWithin(x, z, 4f))) return false;
            if (Big && forest != null) { forestBuf.Clear(); if (forest.Near(x, z, row.openTreeM, forestBuf).Count > 0) return false; } // FOREST-ROCKS-1: not in a dead tree
            return true;
        }
        public bool Fits(ItemRule row, Vector2 p)
        {
            var L = Land; float x = p.x, z = p.y;
            if (!row.InSub(L.Sub(x, z)) || L.SlopeDeg(x, z) > row.maxSlopeDeg) return false;
            switch (row.place)
            {
                case Place.GravelBar: { var w = L.Water(x, z, row.maxM + 2f); return w.Kind == WaterKind.Running && w.Bend < 0 && w.Edge >= row.minM && w.Edge <= row.maxM; }
                case Place.WaterLine: { var w = L.Water(x, z, 3f); return w.Kind == WaterKind.Running && w.Edge >= row.minM && w.Edge <= row.maxM; }
                case Place.OutsideBend: { var w = L.Water(x, z, row.maxM + 2f); return w.Kind == WaterKind.Running && w.Bend > 0 && w.Edge >= row.minM && w.Edge <= row.maxM; }
                case Place.NearStill: { if (row.wetIsEnough && L.Sub(x, z) == SubBiome.Wet) return !L.IsWater(x, z); var w = L.Water(x, z, row.maxM + 1f); return w.Kind == WaterKind.Still && w.Edge >= row.minM && w.Edge <= row.maxM; }
                case Place.Exposed:
                {
                    if (row.minM > 0f && L.WindShare(x, z) < row.minM) return false; // wind share at least minM (0 = no wind test)
                    float h = L.Height(x, z), ring = 0f; for (int a = 0; a < 6; a++) { float t = a * Mathf.PI / 3f; ring += L.Height(x + 6f * Mathf.Cos(t), z + 6f * Mathf.Sin(t)); }
                    return h - ring / 6f >= row.maxM; // STAND-IN for thin snow: a small rise in the wind
                }
                case Place.FarFromShelter:
                {
                    if ((p - L.Spawn).magnitude < row.maxM) return false; // the spawn's fire
                    if (L.NearestTree(x, z, row.minM, out _)) return false;
                    for (int a = 0; a < 8; a++)
                    {
                        float t = a * Mathf.PI / 4f;
                        foreach (float d in new[] { row.minM * 0.5f, row.minM })
                        { var s = L.Sub(x + d * Mathf.Cos(t), z + d * Mathf.Sin(t)); if (s == SubBiome.Spruce || s == SubBiome.Side) return false; }
                    }
                    return !L.WaterWithin(x, z, 4f);
                }
                case Place.OpenFlat: return !L.NearestTree(x, z, row.minM, out _) && !L.WaterWithin(x, z, 4f);
                default: return true;
            }
        }

        // ---- a kept spot becomes its members ----
        void Members(ItemRule row, int r, int cx, int cz, Cand c, List<PlacedItem> into)
        {
            var rng = new Rng(Seed, cx, cz, idHash[r], c.K + 1);
            int count;
            if (row.TreeRow) { count = Mathf.FloorToInt(row.perTree); if (rng.Next() < row.perTree - count) count++; }
            else if (c.K >= FootK) count = row.group12k.x + Mathf.FloorToInt(rng.Next() * (Mathf.Max(row.group12k.y, row.group12k.x) - row.group12k.x + 1));
            else if (c.K >= OpenK) count = 1;
            else count = row.patch.x + Mathf.FloorToInt(rng.Next() * (Mathf.Max(row.patch.y, row.patch.x) - row.patch.x + 1));
            bool water = row.place == Place.GravelBar || row.place == Place.WaterLine || row.place == Place.OutsideBend || row.place == Place.NearStill;
            float spread = c.K >= FootK ? row.member12kR : Big && row.bank12kR > 0f ? row.bank12kR : row.patchR; int again = 0; // FOREST-ROCKS-1 (director 12-30, no heaps): wider groups on the 12 km land
            for (int m = 0; m < count; m++)
            {
                float a = rng.Next() * Mathf.PI * 2f, u = rng.Next(), yaw = rng.Next() * 360f; Vector2 at;
                switch (row.place)
                {
                    case Place.UnderTree: at = c.At + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * Mathf.Lerp(row.minM, row.maxM, Mathf.Sqrt(u)); break;
                    case Place.OnTree: at = c.At + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * Mathf.Lerp(row.minM, row.maxM, u); break;
                    case Place.TreeItself: at = c.At; break;
                    default: at = m == 0 ? c.At : c.At + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * spread * Mathf.Sqrt(u); break; // FOREST-ROCKS-1: a cause's group lies close
                }
                bool miss = false;
                if (m > 0 && !row.TreeRow)
                {
                    if (!row.InSub(Land.Sub(at.x, at.y)) || Land.SlopeDeg(at.x, at.y) > row.maxSlopeDeg) miss = true;
                    else if (water && row.place != Place.WaterLine && Land.IsWater(at.x, at.y)) miss = true; // members stay on land
                }
                if (!miss && c.K >= FootK && forest != null && InTrunk(row, at)) miss = true;
                if (miss) { if (Big && m > 0 && again < 3 * count) { again++; m--; } continue; } // FOREST-ROCKS-1: on the 12 km land a member that misses draws again (the wider group keeps its count); today's land as before // FOREST-ROCKS-1: no stone of a cause (tree foot, square, break), the first nor the rest, inside a dead tree
                into.Add(new PlacedItem { Row = r, Id = row.id, Cx = cx, Cz = cz, K = c.K, Member = m, At = new Vector3(at.x, Land.Height(at.x, at.y), at.y), Yaw = yaw, Tree = c.At, HasTree = row.TreeRow });
            }
        }

        static uint Fnv(string s) { uint h = 2166136261; foreach (char ch in s) { h ^= ch; h *= 16777619; } return h; }

        // a small counter-based random stream: the same inputs give the same numbers on every machine
        struct Rng
        {
            ulong state;
            public Rng(int seed, int cx, int cz, uint id, int sub)
            {
                state = Mix((ulong)(uint)seed * 0x9E3779B97F4A7C15UL ^ Mix((ulong)(uint)cx << 32 | (uint)cz) ^ Mix((ulong)id << 20 ^ (ulong)(uint)sub));
            }
            static ulong Mix(ulong z) { z += 0x9E3779B97F4A7C15UL; z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL; z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL; return z ^ (z >> 31); }
            public float Next() { state += 0x9E3779B97F4A7C15UL; return (Mix(state) >> 40) / (float)(1UL << 24); }
        }
    }
}
