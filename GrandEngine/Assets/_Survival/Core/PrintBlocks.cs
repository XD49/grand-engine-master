using System.Collections.Generic;

namespace GE.Survival.Core
{
    // TERRAIN-1b: SnowPrints' fine presses, kept in square blocks of B x B fine points in a world-steady frame (the key is the fine
    // index plus the window's running offset). A window shift then changes only the offset and drops the blocks that left; nothing is
    // re-keyed (with 270k points on the window the old rebuild cost 60-125 ms a shift). A page leaving reads its blocks only.
    // Keys are the caller's: ((long)sx << 32) | (uint)sy in the steady frame.
    public sealed class PrintBlocks
    {
        public const int B = 40;
        sealed class Block { public readonly Dictionary<long, float> P = new Dictionary<long, float>(); public HashSet<long> Rim; }
        readonly Dictionary<long, Block> blocks = new Dictionary<long, Block>();
        public int Count { get; private set; }
        public int Rims { get; private set; }
        public int Blocks => blocks.Count;

        public static int Sx(long k) => (int)(k >> 32);
        public static int Sy(long k) => (int)(uint)(k & 0xffffffffL);
        public static long Make(int sx, int sy) => ((long)sx << 32) | (uint)sy;
        static int Floor(int a) => a >= 0 ? a / B : -((-a + B - 1) / B);
        static long BlockOf(long k) => Make(Floor(Sx(k)), Floor(Sy(k)));

        public bool TryGetValue(long k, out float v)
        {
            if (blocks.TryGetValue(BlockOf(k), out var b)) return b.P.TryGetValue(k, out v);
            v = 0f; return false;
        }
        public bool ContainsKey(long k) => blocks.TryGetValue(BlockOf(k), out var b) && b.P.ContainsKey(k);
        public float this[long k]
        {
            set
            {
                long bk = BlockOf(k);
                if (!blocks.TryGetValue(bk, out var b)) { b = new Block(); blocks[bk] = b; }
                int n = b.P.Count; b.P[k] = value; Count += b.P.Count - n;
            }
        }
        public bool Remove(long k)
        {
            long bk = BlockOf(k);
            if (!blocks.TryGetValue(bk, out var b) || !b.P.Remove(k)) return false;
            Count--; if (b.Rim != null && b.Rim.Remove(k)) Rims--;
            if (b.P.Count == 0) { if (b.Rim != null) Rims -= b.Rim.Count; blocks.Remove(bk); }
            return true;
        }
        public void AddRim(long k)
        {
            if (!blocks.TryGetValue(BlockOf(k), out var b)) { b = new Block(); blocks[BlockOf(k)] = b; }
            if ((b.Rim ??= new HashSet<long>()).Add(k)) Rims++;
        }
        public void RemoveRim(long k) { if (blocks.TryGetValue(BlockOf(k), out var b) && b.Rim != null && b.Rim.Remove(k)) Rims--; }
        public bool IsRim(long k) => blocks.TryGetValue(BlockOf(k), out var b) && b.Rim != null && b.Rim.Contains(k);
        public void Clear() { blocks.Clear(); Count = 0; Rims = 0; }

        // keep only the points in [sx0, sx1] x [sy0, sy1] (steady frame, inclusive): whole blocks outside are dropped at once
        readonly List<long> drop = new List<long>(); readonly List<long> dropKeys = new List<long>();
        public void KeepOnly(int sx0, int sy0, int sx1, int sy1)
        {
            drop.Clear();
            foreach (var kv in blocks)
            {
                int bx0 = Sx(kv.Key) * B, by0 = Sy(kv.Key) * B, bx1 = bx0 + B - 1, by1 = by0 + B - 1;
                if (bx0 >= sx0 && by0 >= sy0 && bx1 <= sx1 && by1 <= sy1) continue;
                if (bx1 < sx0 || by1 < sy0 || bx0 > sx1 || by0 > sy1) { drop.Add(kv.Key); continue; }
                dropKeys.Clear();
                foreach (var p in kv.Value.P.Keys) { int x = Sx(p), y = Sy(p); if (x < sx0 || y < sy0 || x > sx1 || y > sy1) dropKeys.Add(p); }
                foreach (var p in dropKeys) { kv.Value.P.Remove(p); Count--; if (kv.Value.Rim != null && kv.Value.Rim.Remove(p)) Rims--; }
                if (kv.Value.P.Count == 0) drop.Add(kv.Key);
            }
            foreach (var bk in drop) { var b = blocks[bk]; Count -= b.P.Count; if (b.Rim != null) Rims -= b.Rim.Count; blocks.Remove(bk); }
        }

        // the points in [sx0, sx1) x [sy0, sy1) as (x - sx0, y - sy0, value) triples
        public List<float> Collect(int sx0, int sy0, int sx1, int sy1, List<float> into = null)
        {
            for (int by = Floor(sy0); by <= Floor(sy1 - 1); by++) for (int bx = Floor(sx0); bx <= Floor(sx1 - 1); bx++)
            {
                if (!blocks.TryGetValue(Make(bx, by), out var b)) continue;
                foreach (var kv in b.P)
                {
                    int x = Sx(kv.Key), y = Sy(kv.Key); if (x < sx0 || y < sy0 || x >= sx1 || y >= sy1) continue;
                    (into ??= new List<float>()).Add(x - sx0); into.Add(y - sy0); into.Add(kv.Value);
                }
            }
            return into;
        }
    }
}
