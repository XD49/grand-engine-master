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

    // ITEMS-1: the only way the items read the land. ValleyLandFacts reads it through Coder 4's point call (gen.Info) and the tree
    // scatter's own call (TerrainTrees.TreeInCell); the knoll test for thin snow (ItemPlacer, Exposed) is the one stand-in left.
    public interface ILandFacts
    {
        SubBiome Sub(float x, float z);
        float Height(float x, float z);
        float SlopeDeg(float x, float z);
        float WindShare(float x, float z);                 // 1 = the open floor
        WaterFact Water(float x, float z, float reach);    // the costly one (~0.3 ms): call it last
        bool IsWater(float x, float z);                    // open or frozen water over the ground here
        bool WaterWithin(float x, float z, float reach);   // any water within reach (Water(..).Kind != None, without the rest of the point call)
        void RiverIn(Rect area, List<RiverSeg> into);      // every wet river line piece touching the area, by K (where to look for banks)
        void TreesIn(Rect area, List<TreeFact> into);      // every tree standing in the area (world xz)
        bool NearestTree(float x, float z, float reach, out TreeFact tree);
        Vector2 Spawn { get; }
    }

    public sealed class ValleyLandFacts : ILandFacts
    {
        // what the facts come from (printed on the proof)
        public const string StandIns = "water edge, running or still, bend side and stream slope = Coder 4's point call gen.Info (real); " +
                                       "trees = TerrainTrees.TreeInCell, the call the tree view plants from (real), kind by the sub-biome at the tree; " +
                                       "wind share = ValleyMap.Wind (real); the bank sampler walks the valley's own river line to find where to look, the rule test is the point call; " +
                                       "the knoll test is a STAND-IN for snow depth (not in the call)";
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
        // OPEN-SPEED: the valley's own water search alone (the point call also reads height, slope and wind: about half its time on
        // the new land; on the loop land the search itself is most of it, ~0.9 ms)
        public bool WaterWithin(float x, float z, float reach) => v.WaterWithin(x, z, reach); // ValleyMap.WaterWithin (Coder 4): the same answer as WaterNear(..).Water != None, with an early out
        public int InfoCalls; // diag

        // Lead 12-15: the point call. Bank = WaterDist within the row's metres while Running.
        public WaterFact Water(float x, float z, float reach)
        {
            InfoCalls++; var p = Gen.Info(x, z, reach);
            if (p.Water == PointWater.None) return WaterFact.None;
            return new WaterFact
            {
                Kind = p.Running ? WaterKind.Running : WaterKind.Still, Edge = p.WaterDist, Level = p.WaterSurface,
                Bend = p.Bend == BendSide.Inside ? -1 : p.Bend == BendSide.Outside ? +1 : 0, StreamSlope = p.StreamSlope,
            };
        }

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

        // ---- the river line, bucketed (where the bank sampler looks; the facts themselves come from the point call) ----
        const float Bucket = 32f;
        Vector2[] rp; float[] arc; readonly Dictionary<long, List<int>> buckets = new Dictionary<long, List<int>>();
        static long Key(int a, int b) => ((long)a << 32) ^ (uint)b;
        void BuildRiver()
        {
            int n = v.RiverPoints; rp = new Vector2[n]; arc = new float[n];
            for (int k = 0; k < n; k++) rp[k] = v.RiverWorld(k);
            int s0 = 0;
            for (int k = 0; k < n; k++)
            {
                arc[k] = k == s0 ? 0f : arc[k - 1] + Vector2.Distance(rp[k - 1], rp[k]);
                if (k == n - 1 || v.RiverBreak(k)) s0 = k + 1;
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
        // diag: the nearest wet river line point within reach (-1 none)
        public int NearestRiverPoint(Vector2 p, float reach, out float dist)
        {
            int seg = -1; dist = float.PositiveInfinity; int r = Mathf.CeilToInt(reach / Bucket);
            int cx = Mathf.FloorToInt(p.x / Bucket), cz = Mathf.FloorToInt(p.y / Bucket);
            for (int bz = cz - r; bz <= cz + r; bz++) for (int bx = cx - r; bx <= cx + r; bx++)
            {
                if (!buckets.TryGetValue(Key(bx, bz), out var l)) continue;
                foreach (int k in l)
                {
                    var a = rp[k]; var ab = rp[k + 1] - a; float tt = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(1e-6f, ab.sqrMagnitude));
                    float d = Vector2.Distance(p, a + ab * tt); if (d < dist) { dist = d; seg = k; }
                }
            }
            return dist <= reach ? seg : -1;
        }

        // ---- trees: TerrainTrees.TreeInCell (Lead 12-15), the same call the tree view plants from, with its default rule ----
        public static float TreeCellM => TerrainTrees.TreeRule.Default.CellM;
        readonly Dictionary<long, TreeFact?> treeCells = new Dictionary<long, TreeFact?>();
        public bool TreeInCell(int cx, int cz, out TreeFact tree)
        {
            long key = Key(cx, cz);
            if (!treeCells.TryGetValue(key, out var got))
            {
                got = null;
                if (TerrainTrees.TreeInCell(Gen, new Vector2Int(cx, cz), out var t))
                {
                    // the item kind from the sub-biome at the tree (the call has one kind today, "dead tree")
                    var sub = v.Sub(t.Pos.x, t.Pos.y);
                    var kind = sub == SubBiome.Spruce ? TreeKind.LiveSpruce : sub == SubBiome.Burned ? TreeKind.BurnedDead : TreeKind.DeadSnag;
                    got = new TreeFact { At = t.Pos, Kind = kind, Cx = cx, Cz = cz };
                }
                if (treeCells.Count > 200000) treeCells.Clear();
                treeCells[key] = got;
            }
            tree = got ?? default; return got.HasValue;
        }
        public void TreesIn(Rect area, List<TreeFact> into)
        {
            float c = TreeCellM; int x0 = Mathf.FloorToInt(area.xMin / c), x1 = Mathf.FloorToInt(area.xMax / c);
            int z0 = Mathf.FloorToInt(area.yMin / c), z1 = Mathf.FloorToInt(area.yMax / c);
            for (int cz = z0; cz <= z1; cz++) for (int cx = x0; cx <= x1; cx++)
                if (TreeInCell(cx, cz, out var t) && area.Contains(t.At)) into.Add(t);
        }
        public bool NearestTree(float x, float z, float reach, out TreeFact tree)
        {
            tree = default; float best = reach; bool found = false; float c = TreeCellM;
            int x0 = Mathf.FloorToInt((x - reach) / c), x1 = Mathf.FloorToInt((x + reach) / c);
            int z0 = Mathf.FloorToInt((z - reach) / c), z1 = Mathf.FloorToInt((z + reach) / c);
            for (int cz = z0; cz <= z1; cz++) for (int cx = x0; cx <= x1; cx++)
            {
                if (!TreeInCell(cx, cz, out var t)) continue; float d = Vector2.Distance(t.At, new Vector2(x, z));
                if (d <= best) { best = d; tree = t; found = true; }
            }
            return found;
        }
    }
}
