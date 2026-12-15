using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Terrain;
using UnityEngine;

namespace GE.Survival.Items
{
    public enum WaterKind : byte { None = 0, Running = 1, Still = 2 }

    public struct WaterFact
    {
        public WaterKind Kind;       // the nearest water within the search reach
        public float Edge;           // signed distance to its edge, m (minus = in the water); +inf when none
        public float Level;          // its surface height (NaN when none)
        public int Bend;             // running water: -1 the inside of a bend, +1 the outside, 0 a straight reach
        public float StreamSlope;    // running water: drop per metre along the stream
        public static WaterFact None => new WaterFact { Kind = WaterKind.None, Edge = float.PositiveInfinity, Level = float.NaN };
    }

    public struct TreeFact { public Vector2 At; public TreeKind Kind; public int Cx, Cz; }

    // a piece of a wet river line (world xz), its index on the land (stable for the land) and its half width
    public struct RiverSeg { public int K; public Vector2 A, B; public float HalfWidth, ArcA; } // ArcA: arc length along its line at A, m

    // ITEMS-1: the only way the items read the land. Coder 4's point call on Gen will fill this; until then ValleyLandFacts fills it
    // from what exists (Gen.Sample, Gen.SlopeDeg, the valley's water and river line, its wind) and marks what is a stand-in.
    public interface ILandFacts
    {
        SubBiome Sub(float x, float z);
        float Height(float x, float z);
        float SlopeDeg(float x, float z);
        float WindShare(float x, float z);                 // 1 = the open floor
        WaterFact Water(float x, float z, float reach);    // the costly one: call it last
        bool NearRunning(float x, float z, float reach);   // cheap: a river or creek channel within reach of its edge?
        bool IsWater(float x, float z);                    // open or frozen water over the ground here
        void RiverIn(Rect area, List<RiverSeg> into);      // every wet river line piece touching the area, by K
        void TreesIn(Rect area, List<TreeFact> into);      // every tree standing in the area (world xz)
        bool NearestTree(float x, float z, float reach, out TreeFact tree);
        Vector2 Spawn { get; }
    }

    public sealed class ValleyLandFacts : ILandFacts
    {
        // which facts are stand-ins today (printed on the proof)
        public const string StandIns = "trees = TerrainTrees' 40 m cell rule copied (STAND-IN; none in open water, as the scene inside its ground window), kind by the sub-biome at the tree; " +
                                       "water edge, bend side and stream slope measured here from the river line and WaterLevel (STAND-IN for Coder 4's call); " +
                                       "wind share = ValleyMap.Wind (real), the knoll test is a STAND-IN for snow depth";
        public readonly TerrainGen Gen; readonly ValleyMap v;
        public Vector2 Spawn => Vector2.zero;

        public ValleyLandFacts(TerrainGen gen)
        {
            Gen = gen; v = gen.Valley; if (v == null) throw new System.ArgumentException("ITEMS-1 needs the valley land");
            BuildRiver();
        }

        public SubBiome Sub(float x, float z) => v.Sub(x, z);
        public float Height(float x, float z) => Gen.Height(x, z);
        public float SlopeDeg(float x, float z) => Gen.SlopeDeg(x, z);
        public float WindShare(float x, float z) { v.Wind(x, z, out float s); return s; }
        bool Wet(float x, float z) { float wl = v.WaterLevel(x, z); return wl != GroundData.NoWater && wl > v.Height(x, z); }
        public bool IsWater(float x, float z) => Wet(x, z);
        public void RiverIn(Rect area, List<RiverSeg> into)
        {
            int x0 = Mathf.FloorToInt(area.xMin / Bucket), x1 = Mathf.FloorToInt(area.xMax / Bucket), z0 = Mathf.FloorToInt(area.yMin / Bucket), z1 = Mathf.FloorToInt(area.yMax / Bucket);
            segSeen.Clear(); int from = into.Count;
            for (int bz = z0; bz <= z1; bz++) for (int bx = x0; bx <= x1; bx++)
            {
                if (!buckets.TryGetValue(Key(bx, bz), out var l)) continue;
                foreach (int k in l)
                {
                    if (!segSeen.Add(k)) continue; var a = rp[k]; var b = rp[k + 1];
                    var box = Rect.MinMaxRect(Mathf.Min(a.x, b.x), Mathf.Min(a.y, b.y), Mathf.Max(a.x, b.x), Mathf.Max(a.y, b.y));
                    if (!box.Overlaps(area)) continue;
                    into.Add(new RiverSeg { K = k, A = a, B = b, HalfWidth = v.RiverHalfWidthAt(k), ArcA = arc[k] });
                }
            }
            into.Sort(from, into.Count - from, SegByK);
        }
        readonly HashSet<int> segSeen = new HashSet<int>();
        static readonly IComparer<RiverSeg> SegByK = Comparer<RiverSeg>.Create((a, b) => a.K.CompareTo(b.K));

        // ---- the river line, bucketed ----
        const float Bucket = 32f;
        Vector2[] rp; float[] arc; int[] lineStart, lineEnd; readonly Dictionary<long, List<int>> buckets = new Dictionary<long, List<int>>();
        static long Key(int a, int b) => ((long)a << 32) ^ (uint)b;
        void BuildRiver()
        {
            int n = v.RiverPoints; rp = new Vector2[n]; arc = new float[n]; lineStart = new int[n]; lineEnd = new int[n];
            for (int k = 0; k < n; k++) rp[k] = v.RiverWorld(k);
            int s0 = 0;
            for (int k = 0; k < n; k++)
            {
                arc[k] = k == s0 ? 0f : arc[k - 1] + Vector2.Distance(rp[k - 1], rp[k]);
                if (k == n - 1 || v.RiverBreak(k)) { for (int q = s0; q <= k; q++) { lineStart[q] = s0; lineEnd[q] = k; } s0 = k + 1; }
            }
            for (int k = 0; k + 1 < n; k++)
            {
                if (v.RiverBreak(k) || !v.RiverWetAt(k) || v.RiverKindAt(k) == 2) continue; // no strip across a break; dry ravines are not water
                var a = rp[k]; var b = rp[k + 1];
                int x0 = Mathf.FloorToInt(Mathf.Min(a.x, b.x) / Bucket), x1 = Mathf.FloorToInt(Mathf.Max(a.x, b.x) / Bucket);
                int z0 = Mathf.FloorToInt(Mathf.Min(a.y, b.y) / Bucket), z1 = Mathf.FloorToInt(Mathf.Max(a.y, b.y) / Bucket);
                for (int bz = z0; bz <= z1; bz++) for (int bx = x0; bx <= x1; bx++)
                { long key = Key(bx, bz); if (!buckets.TryGetValue(key, out var l)) buckets[key] = l = new List<int>(); l.Add(k); }
            }
        }
        bool NearestRiver(Vector2 p, float reach, out int seg, out float t, out float dist)
        {
            seg = -1; t = 0f; dist = float.PositiveInfinity; int r = Mathf.CeilToInt(reach / Bucket);
            int cx = Mathf.FloorToInt(p.x / Bucket), cz = Mathf.FloorToInt(p.y / Bucket);
            for (int bz = cz - r; bz <= cz + r; bz++) for (int bx = cx - r; bx <= cx + r; bx++)
            {
                if (!buckets.TryGetValue(Key(bx, bz), out var l)) continue;
                foreach (int k in l)
                {
                    var a = rp[k]; var ab = rp[k + 1] - a; float tt = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(1e-6f, ab.sqrMagnitude));
                    float d = Vector2.Distance(p, a + ab * tt); if (d < dist) { dist = d; seg = k; t = tt; }
                }
            }
            return seg >= 0 && dist <= reach + v.RiverHalfWidthAt(Mathf.Max(seg, 0));
        }
        int AtArc(int k, float s) // the point of k's line nearest arc length s
        {
            int a = lineStart[k], b = lineEnd[k]; int i = k;
            while (i > a && arc[i] > s) i--; while (i < b && arc[i] < s) i++;
            return i;
        }

        public bool NearRunning(float x, float z, float reach) => NearestRiver(new Vector2(x, z), reach + 12f, out int k, out _, out float d) && d <= reach + RunReach(k);

        // ITEMS-1 item 7: how far from the line the river's water reaches. The net's water shows to rHalf + min(6, rHalf) from the
        // line (ValleyMapNet.WetAt); RiverHalfWidthAt is rHalf + min(4, rHalf), so on any river wider than rHalf 4 m the outer
        // (up to) 2 m of water fell outside it and was classed Still: the wide main river lost its bank things. RiverHalfWidthAt
        // + 2 covers WetAt for every rHalf; + 0.5 for the water point being 0.25 m past the bisected edge.
        public static bool OldRunReach; // diag only: the step-2 rule (the before)
        float RunReach(int k) => OldRunReach ? v.RiverHalfWidthAt(k) : v.RiverHalfWidthAt(k) + 2.5f;
        // diag: the nearest wet river line point within reach (-1 none)
        public int NearestRiverPoint(Vector2 p, float reach, out float dist) => NearestRiver(p, reach, out int k, out _, out dist) ? k : -1;
        public float RiverHalfWidthAt(int k) => v.RiverHalfWidthAt(k);
        public bool WetAt(float x, float z) => Wet(x, z);

        public WaterFact Water(float x, float z, float reach)
        {
            var p = new Vector2(x, z); var f = WaterFact.None; bool wet0 = Wet(x, z);
            // the edge: march out from the point in 16 directions (1 m steps), then halve the step 4 times on the nearest crossing
            float best = float.PositiveInfinity; Vector2 bestDir = Vector2.zero;
            const int Dirs = 16; float step = 1f;
            for (int d = 0; d < Dirs; d++)
            {
                float a = d * Mathf.PI * 2f / Dirs; var dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                for (float s = step; s <= Mathf.Min(best, reach + step); s += step)
                {
                    var q = p + dir * s; if (Wet(q.x, q.y) != wet0) { if (s < best) { best = s; bestDir = dir; } break; }
                }
            }
            if (float.IsPositiveInfinity(best)) { if (!wet0) return f; best = reach; bestDir = Vector2.right; } // deep inside water
            float lo = best - step, hi = best;
            for (int it = 0; it < 4; it++) { float m = (lo + hi) * 0.5f; var q = p + bestDir * m; if (Wet(q.x, q.y) != wet0) hi = m; else lo = m; }
            float edge = (lo + hi) * 0.5f; f.Edge = wet0 ? -edge : edge;
            var w = wet0 ? p : p + bestDir * (hi + 0.25f); // a point in the water
            f.Level = v.WaterLevel(w.x, w.y);
            // running or still: is that water point in a river channel?
            if (NearestRiver(w, 16f, out int k, out float t, out float dr) && dr <= RunReach(k))
            {
                f.Kind = WaterKind.Running;
                // the bend: the turn of the line over +-BendM of arc around the nearest point; the point's side of the line
                // the window: 20 m, or 3 half widths on a wide river; at least one line point each way
                float BendM = Mathf.Max(20f, 3f * v.RiverHalfWidthAt(k)); const float MinTurnDeg = 20f;
                float s = Mathf.Lerp(arc[k], arc[k + 1], t); int ia = Mathf.Min(AtArc(k, s - BendM), Mathf.Max(lineStart[k], k - 1)), ib = Mathf.Max(AtArc(k, s + BendM), Mathf.Min(lineEnd[k], k + 2));
                var c = Vector2.Lerp(rp[k], rp[k + 1], t); var t0 = c - rp[ia]; var t1 = rp[ib] - c;
                if (t0.sqrMagnitude > 1f && t1.sqrMagnitude > 1f)
                {
                    float turn = Vector2.SignedAngle(t0, t1); // + = turns counter-clockwise (x right, z up)
                    if (Mathf.Abs(turn) >= MinTurnDeg)
                    {
                        var tan = (rp[ib] - rp[ia]).normalized; float side = tan.x * (p.y - c.y) - tan.y * (p.x - c.x); // + = left of the flow line
                        f.Bend = (side > 0f) == (turn > 0f) ? -1 : +1;
                    }
                    float la = v.RiverLevelAt(ia), lb = v.RiverLevelAt(ib), len = arc[ib] - arc[ia];
                    f.StreamSlope = len > 1f ? (la - lb) / len : 0f;
                }
            }
            else f.Kind = WaterKind.Still;
            return f;
        }

        // ---- trees: STAND-IN, TerrainTrees' scatter rule copied by value (Terrain/TerrainTrees.cs Update; its own fields' defaults) ----
        public const float DefTreeCellM = 40f, DefTreeChance = 0.35f, DefTreeClearM = 60f, DefTreeMaxSlopeDeg = 30f; public const int DefTreeSeed = 1;
        public float TreeCellM = DefTreeCellM, TreeChance = DefTreeChance, TreeClearM = DefTreeClearM, TreeMaxSlopeDeg = DefTreeMaxSlopeDeg; public int TreeSeed = DefTreeSeed;
        readonly Dictionary<long, TreeFact?> treeCells = new Dictionary<long, TreeFact?>();
        public bool TreeInCell(int cx, int cz, out TreeFact tree)
        {
            long key = Key(cx, cz);
            if (!treeCells.TryGetValue(key, out var got)) { got = MakeTree(cx, cz); treeCells[key] = got; }
            tree = got ?? default; return got.HasValue;
        }
        TreeFact? MakeTree(int cx, int cz)
        {
            var rng = new System.Random(TreeSeed * 7919 + cx * 73856093 ^ cz * 19349663); // the same expression as TerrainTrees
            if (rng.NextDouble() > TreeChance) return null;
            var at = new Vector2((cx + (float)rng.NextDouble()) * TreeCellM, (cz + (float)rng.NextDouble()) * TreeCellM);
            if (at.magnitude < TreeClearM || Gen.SlopeDeg(at.x, at.y) > TreeMaxSlopeDeg) return null;
            // Plant: none where the water is over the walked surface. Inside the ground window that surface is the ice's top on frozen
            // water (TerrainTrees plants on ice there); past the window it reads the bare ground (none on ice). Here: open water only,
            // as inside the window, where the items are made (ITEMS-1 step 3; the scene check counts both ways)
            float wl = Gen.WaterLevel(at.x, at.y, out float iceM, out _);
            if (wl != GroundData.NoWater && wl > Gen.Height(at.x, at.y) && iceM < GroundData.MinWalkIce) return null;
            var sub = v.Sub(at.x, at.y);
            var kind = sub == SubBiome.Spruce ? TreeKind.LiveSpruce : sub == SubBiome.Burned ? TreeKind.BurnedDead : TreeKind.DeadSnag;
            return new TreeFact { At = at, Kind = kind, Cx = cx, Cz = cz };
        }
        public void TreesIn(Rect area, List<TreeFact> into)
        {
            int x0 = Mathf.FloorToInt(area.xMin / TreeCellM), x1 = Mathf.FloorToInt(area.xMax / TreeCellM);
            int z0 = Mathf.FloorToInt(area.yMin / TreeCellM), z1 = Mathf.FloorToInt(area.yMax / TreeCellM);
            for (int cz = z0; cz <= z1; cz++) for (int cx = x0; cx <= x1; cx++)
                if (TreeInCell(cx, cz, out var t) && area.Contains(t.At)) into.Add(t);
        }
        public bool NearestTree(float x, float z, float reach, out TreeFact tree)
        {
            tree = default; float best = reach; bool found = false;
            int x0 = Mathf.FloorToInt((x - reach) / TreeCellM), x1 = Mathf.FloorToInt((x + reach) / TreeCellM);
            int z0 = Mathf.FloorToInt((z - reach) / TreeCellM), z1 = Mathf.FloorToInt((z + reach) / TreeCellM);
            for (int cz = z0; cz <= z1; cz++) for (int cx = x0; cx <= x1; cx++)
            {
                if (!TreeInCell(cx, cz, out var t)) continue; float d = Vector2.Distance(t.At, new Vector2(x, z));
                if (d <= best) { best = d; tree = t; found = true; }
            }
            return found;
        }
    }
}
