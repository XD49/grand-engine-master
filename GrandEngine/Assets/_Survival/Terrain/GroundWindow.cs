using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Terrain
{
    // TERRAIN-1b: the ground as a window that follows the player. One GroundData of Pages x Pages pages (Page points a side);
    // when the player is more than Trigger m from its centre, the window shifts by whole pages toward the player. ONE-WORLD-1 1b
    // (director 12-14, world capped at 5 km): fixed world coordinates. The data's Origin moves with the window; the world (the
    // player, the far land, everything placed) never moves. Float steps at 5 km from the start are about 0.5 mm.
    //   leaving pages: the player's changes are kept (only pages with changes), by world page
    //   entering pages: generated from the seed (pointwise: the same land each time), then any kept changes put back
    // World position = the scene's position (metres from where the land started); Offset is how far the window has moved.
    public sealed class GroundWindow : System.IDisposable
    {
        public readonly GroundData Data;
        public readonly int Page, Pages;
        public float Trigger = 64f;
        readonly TerrainGen gen;
        readonly float cell;
        long offI, offJ; // world point index of local point (0, 0), in points from the land's start
        readonly long startI, startJ;
        readonly Dictionary<(long, long), GroundData.Page> kept = new Dictionary<(long, long), GroundData.Page>();
        // pages made ahead on worker threads (Ahead pages round the window), by world page: heights and kinds, ready to copy in
        sealed class Made { public float[] H; public GroundKind[] K; public float[] W; public float[] I, S; public GroundKind[] FK; public float[] FS, FI; } // W: the water's level (null: none on the page); I: its ice, m; S: the snow share on it
        readonly ConcurrentDictionary<(long, long), Made> made = new ConcurrentDictionary<(long, long), Made>();
        readonly HashSet<(long, long)> asked = new HashSet<(long, long)>();
        public int Ahead = 2;
        // two low-priority workers make them, nearest first (a pool of workers on every core starved the main thread; B2 walk: one
        // fell behind at the gate's fast walk on the river net, whose water costs more: pages made late, 53-64 ms fills)
        readonly BlockingCollection<(long, long)> queue = new BlockingCollection<(long, long)>();
        Thread worker, worker2;
        public float LastAheadMs { get; private set; }
        public int PagesFromAhead { get; private set; }
        public int PagesMadeLate { get; private set; } // not ready in time: made on the spot (the slow path)

        public int Shifts { get; private set; }
        public float LastShiftMs { get; private set; }
        public float WorstShiftMs { get; private set; }
        public float LastGenerateMs { get; private set; }
        // the parts of the last shift, ms: keeping the leaving pages, moving the data (with every Shifted listener), filling
        public float LastKeepMs { get; private set; }
        public float LastMoveMs { get; private set; }
        public float LastFillMs { get; private set; }
        public int KeptPages => kept.Count;
        public Vector2 Offset => new Vector2((offI - startI) * cell, (offJ - startJ) * cell);

        // a window of pages x pages pages of `page` points, centred on the start
        public GroundWindow(TerrainGen g, int page, int pages, float cellSize, LandKeep.GroundCopy copy = null)
        {
            gen = g; Page = page; Pages = pages; cell = cellSize;
            int n = page * pages;
            var origin = new Vector2(-n * 0.5f * cell, -n * 0.5f * cell);
            Data = new GroundData(origin, n, n, cell);
            startI = offI = -n / 2; startJ = offJ = -n / 2;
            if (copy != null) PutBase(copy); else Generate(0, 0, n, n);
            worker = new Thread(Work) { IsBackground = true, Priority = System.Threading.ThreadPriority.BelowNormal, Name = "GroundWindow ahead" };
            worker.Start();
            worker2 = new Thread(Work) { IsBackground = true, Priority = System.Threading.ThreadPriority.BelowNormal, Name = "GroundWindow ahead 2" };
            worker2.Start();
            MakeAhead();
        }

        // LAND-KEEP-1: the window's generated points as they stand (only right after the land is made: nothing has changed a point yet)
        public LandKeep.GroundCopy CopyBase()
        {
            int n = Page * Pages; var c = new LandKeep.GroundCopy { N = n, Cell = cell, OffI = offI, OffJ = offJ, Shifts = Shifts, Ground = new float[n * n], Snow = new float[n * n], Packed = new float[n * n], Ice = new float[n * n], Water = new float[n * n], Kind = new GroundKind[n * n] };
            Parallel.For(0, n, j =>
            {
                for (int i = 0; i < n; i++)
                {
                    int k = j * n + i; c.Ground[k] = Data.BaseGroundAt(i, j); c.Snow[k] = Data.BaseSnowAt(i, j); c.Packed[k] = Data.BasePackedAt(i, j);
                    c.Ice[k] = Data.BaseIceAt(i, j); c.Water[k] = Data.WaterAt(i, j); c.Kind[k] = Data.KindAt(i, j);
                }
            });
            return c;
        }
        // the copy into this new window: the window stands where the copy was taken (its points are copied in, never shared)
        void PutBase(LandKeep.GroundCopy c)
        {
            float t0 = Time.realtimeSinceStartup; int n = Page * Pages;
            if (c.OffI != offI || c.OffJ != offJ) { Data.Shift((int)(c.OffI - offI), (int)(c.OffJ - offJ)); offI = c.OffI; offJ = c.OffJ; }
            Data.SetGeneratedBlock(0, 0, n, n, c.Ground, c.Kind, c.Snow, c.Ice);
            Parallel.For(0, n, j => { for (int i = 0; i < n; i++) { int k = j * n + i; Data.SetWater(i, j, c.Water[k]); if (c.Packed[k] > 0f) Data.SetGeneratedPacked(i, j, c.Packed[k]); } });
            Shifts = c.Shifts; LastGenerateMs = (Time.realtimeSinceStartup - t0) * 1000f;
        }

        void Work()
        {
            try { foreach (var key in queue.GetConsumingEnumerable()) { if (Volatile.Read(ref stopped)) break; made[key] = Make(key.Item1, key.Item2); } }
            catch (System.ObjectDisposedException) { }
            catch (System.InvalidOperationException) { }
        }
        bool stopped;
        public void Dispose() { Volatile.Write(ref stopped, true); queue.CompleteAdding(); }

        // queue the pages round the window that are not made yet (nearest the player's side first); forget the ones far behind
        void MakeAhead()
        {
            float t0 = Time.realtimeSinceStartup;
            long p0 = offI / Page, q0 = offJ / Page, p1 = p0 + Pages - 1, q1 = q0 + Pages - 1;
            var want = new List<(long, long)>();
            for (long q = q0 - Ahead; q <= q1 + Ahead; q++) for (long p = p0 - Ahead; p <= p1 + Ahead; p++)
            {
                if (p >= p0 && p <= p1 && q >= q0 && q <= q1) continue;
                var key = (p, q); if (asked.Add(key)) want.Add(key);
            }
            // the ring next to the window first
            want.Sort((a, b) => Out(a, p0, q0, p1, q1).CompareTo(Out(b, p0, q0, p1, q1)));
            if (!queue.IsAddingCompleted) foreach (var k in want) queue.Add(k);
            var far = new List<(long, long)>();
            foreach (var k in made.Keys) if (!asked.Contains(k)) far.Add(k); // made after it was forgotten
            foreach (var k in asked) if (k.Item1 < p0 - Ahead - 2 || k.Item1 > p1 + Ahead + 2 || k.Item2 < q0 - Ahead - 2 || k.Item2 > q1 + Ahead + 2) far.Add(k);
            foreach (var k in far) { asked.Remove(k); made.TryRemove(k, out _); }
            LastAheadMs = (Time.realtimeSinceStartup - t0) * 1000f;
        }
        static long Out((long, long) k, long p0, long q0, long p1, long q1)
            => System.Math.Max(System.Math.Max(p0 - k.Item1, k.Item1 - p1), System.Math.Max(q0 - k.Item2, k.Item2 - q1));
        // one page from the seed (any thread): heights with one ring of extra points for the slope, kinds from the slope
        Made Make(long p, long q)
        {
            int W = Page + 2; var hs = new float[W * W]; long bi = p * Page - 1, bj = q * Page - 1;
            for (int jj = 0; jj < W; jj++) for (int ii = 0; ii < W; ii++) hs[jj * W + ii] = gen.Height((bi + ii) * cell, (bj + jj) * cell);
            var m = new Made { H = new float[Page * Page], K = new GroundKind[Page * Page] }; float c2 = 2f * cell;
            for (int j = 0; j < Page; j++) for (int i = 0; i < Page; i++)
            {
                int k = (j + 1) * W + i + 1;
                float gx = (hs[k + 1] - hs[k - 1]) / c2, gz = (hs[k + W] - hs[k - W]) / c2;
                m.H[j * Page + i] = hs[k]; m.K[j * Page + i] = gen.KindFor(Mathf.Atan(Mathf.Sqrt(gx * gx + gz * gz)) * Mathf.Rad2Deg);
                float wl = gen.WaterLevel((bi + i + 1) * cell, (bj + j + 1) * cell, out float iceM, out float snowSh);
                if (wl > hs[k]) { if (m.W == null) { m.W = new float[Page * Page]; m.I = new float[Page * Page]; for (int w = 0; w < m.W.Length; w++) m.W[w] = GroundData.NoWater; } m.W[j * Page + i] = wl; m.I[j * Page + i] = iceM; }
                // OFFICE-SNOW-RELOAD-1: every point's snow share, dry land too (the shore's snow lip), as Generate -> SetPoint reads it.
                // It was kept only on the water points of a page with water, so every dry point there came back with share 0: no born
                // snow, no crust, and a stored page's packed snow then counted as pressed by walking (the feet read 0.58 m on the way home).
                if (snowSh != 1f && m.S == null) { m.S = new float[Page * Page]; for (int w = 0; w < m.S.Length; w++) m.S[w] = 1f; }
                if (m.S != null) m.S[j * Page + i] = snowSh;
            }
            // B2 walk: the points as TerrainGen.SetPoint sets them (kind, snow, ice), made here so the main thread copies rows
            int pn = Page * Page; m.FK = new GroundKind[pn]; m.FS = new float[pn]; m.FI = new float[pn];
            for (int k = 0; k < pn; k++)
            {
                float wl = m.W != null ? m.W[k] : GroundData.NoWater, h = m.H[k], sh = m.S != null ? m.S[k] : 1f; var kd = m.K[k];
                if (!(wl > h)) { m.FK[k] = kd; m.FS[k] = Mathf.Max(0f, gen.BornSnow(kd) * sh); }
                else if (m.I[k] >= GroundData.MinWalkIce) { m.FK[k] = GroundKind.Ice; m.FS[k] = Mathf.Max(0f, gen.BornSnow(kd) * sh); m.FI[k] = Mathf.Max(0f, m.I[k]); }
                else m.FK[k] = kd;
            }
            return m;
        }
        // a page of the window from the seed: from the made-ahead store when ready, else made now
        void FillPage(int i0, int j0)
        {
            var key = WorldPage(i0, j0); asked.Remove(key);
            if (made.TryRemove(key, out var m)) PagesFromAhead++;
            else { m = Make(key.Item1, key.Item2); PagesMadeLate++; }
            Data.SetGeneratedBlock(i0, j0, Page, Page, m.H, m.FK, m.FS, m.FI);
            float ps = gen.PackedShare; // SNOW-N1: the born crust (land only, as TerrainGen.SetPoint)
            if (ps > 0f) for (int j = 0; j < Page; j++) for (int i = 0; i < Page; i++) { int k = j * Page + i; if (m.FK[k] != GroundKind.Ice && m.FS[k] > 0f) Data.SetGeneratedPacked(i0 + i, j0 + j, m.FS[k] * ps); }
            if (m.W != null)
                for (int j = 0; j < Page; j++) for (int i = 0; i < Page; i++) { int k = j * Page + i; if (m.W[k] > m.H[k]) Data.SetWater(i0 + i, j0 + j, m.W[k]); }
        }

        // local point (i, j) -> world metres
        float WorldX(int i) => (offI + i) * cell;
        float WorldZ(int j) => (offJ + j) * cell;

        // fill points [i0, i0+w) x [j0, j0+h) from the seed (heights on workers; kind from the slope)
        void Generate(int i0, int j0, int w, int h)
        {
            float t0 = Time.realtimeSinceStartup;
            int W = w + 2, H = h + 2; var hs = new float[W * H];
            Parallel.For(0, H, jj =>
            {
                float z = WorldZ(j0 + jj - 1);
                for (int ii = 0; ii < W; ii++) hs[jj * W + ii] = gen.Height(WorldX(i0 + ii - 1), z);
            });
            var d = Data; float c2 = 2f * cell;
            Parallel.For(0, h, j =>
            {
                for (int i = 0; i < w; i++)
                {
                    int k = (j + 1) * W + i + 1;
                    float gx = (hs[k + 1] - hs[k - 1]) / c2, gz = (hs[k + W] - hs[k - W]) / c2;
                    float deg = Mathf.Atan(Mathf.Sqrt(gx * gx + gz * gz)) * Mathf.Rad2Deg;
                    var kd = gen.KindFor(deg); float wl = gen.WaterLevel(WorldX(i0 + i), WorldZ(j0 + j), out float iceM, out float snowSh);
                    gen.SetPoint(d, i0 + i, j0 + j, hs[k], kd, wl, iceM, snowSh);
                }
            });
            LastGenerateMs = (Time.realtimeSinceStartup - t0) * 1000f;
        }

        // call each frame with the player's position; true when the window shifted (its data moved; nothing in the world moves)
        public bool Follow(Vector3 player)
        {
            float pm = Page * cell, half = Page * Pages * 0.5f * cell;
            float rx = player.x - (Data.Origin.x + half), rz = player.z - (Data.Origin.y + half);
            // past Trigger on either axis: re-centre on BOTH (the hysteresis: after any shift the player is within half a page of the
            // centre both ways, so turning back at the line needs Trigger - half a page more before the next shift; no thrash)
            if (Mathf.Abs(rx) <= Trigger && Mathf.Abs(rz) <= Trigger) return false;
            int si = Mathf.RoundToInt(rx / pm), sj = Mathf.RoundToInt(rz / pm);
            if (si == 0 && sj == 0) return false;
            Shift(si * Page, sj * Page);
            return true;
        }

        public void Shift(int di, int dj)
        {
            float t0 = Time.realtimeSinceStartup; Data.ClearShiftCost();
            int n = Page * Pages;
            // 1. keep the changes on the pages that leave
            for (int pj = 0; pj < Pages; pj++) for (int pi = 0; pi < Pages; pi++)
            {
                int ni = pi * Page - di, nj = pj * Page - dj;
                if (ni >= 0 && nj >= 0 && ni < n && nj < n) continue; // stays in the window
                var key = WorldPage(pi * Page, pj * Page);
                var p = Data.ExportPage(pi * Page, pj * Page, Page, Page);
                if (p.Changed) kept[key] = p; else kept.Remove(key);
            }
            float t1 = Time.realtimeSinceStartup; LastKeepMs = (t1 - t0) * 1000f;
            // 2. the data moves; whoever keeps point indices hears Shifted
            Data.Shift(di, dj); offI += di; offJ += dj;
            float t2 = Time.realtimeSinceStartup; LastMoveMs = (t2 - t1) * 1000f;
            // 3. the pages that came in: from the seed, then any kept changes on top
            for (int pj = 0; pj < Pages; pj++) for (int pi = 0; pi < Pages; pi++)
            {
                int oi = pi * Page + di, oj = pj * Page + dj;
                if (oi >= 0 && oj >= 0 && oi < n && oj < n) continue; // was in the window
                FillPage(pi * Page, pj * Page);
                if (kept.TryGetValue(WorldPage(pi * Page, pj * Page), out var p)) Data.ImportPage(p, pi * Page, pj * Page);
            }
            LastFillMs = (Time.realtimeSinceStartup - t2) * 1000f;
            MakeAhead();
            Shifts++;
            LastShiftMs = (Time.realtimeSinceStartup - t0) * 1000f; if (LastShiftMs > WorstShiftMs) WorstShiftMs = LastShiftMs;
        }
        (long, long) WorldPage(int i, int j) => ((offI + i) / Page, (offJ + j) / Page);

        // ---- TERRAIN-1b step 4: the save ----
        // what the save keeps of the window: where it stands (world points from the land's start), the game time, and every page
        // with the player's changes: the kept ones and the window's own (read for the save: rigs copy, never take away). Returns
        // the pages written.
        public int WriteTo(System.IO.BinaryWriter w)
        {
            var pages = new List<((long, long) key, GroundData.Page p)>(); var inWin = new HashSet<(long, long)>();
            Data.BeginSave();
            try
            {
                for (int pj = 0; pj < Pages; pj++) for (int pi = 0; pi < Pages; pi++)
                {
                    var key = WorldPage(pi * Page, pj * Page); inWin.Add(key);
                    var p = Data.ExportPage(pi * Page, pj * Page, Page, Page); if (p.Changed) pages.Add((key, p));
                }
            }
            finally { Data.EndSave(); }
            foreach (var kv in kept) if (!inWin.Contains(kv.Key)) pages.Add((kv.Key, kv.Value)); // a kept page inside is an old copy
            w.Write(offI); w.Write(offJ); w.Write(Data.PlayTime); w.Write(pages.Count);
            foreach (var (key, p) in pages) { w.Write(key.Item1); w.Write(key.Item2); p.Write(w); }
            return pages.Count;
        }
        public static (long oi, long oj, double t, Dictionary<(long, long), GroundData.Page> pages) ReadFrom(System.IO.BinaryReader r)
        {
            long oi = r.ReadInt64(), oj = r.ReadInt64(); double t = r.ReadDouble(); int n = r.ReadInt32();
            var pages = new Dictionary<(long, long), GroundData.Page>();
            for (int k = 0; k < n; k++) { long p = r.ReadInt64(), q = r.ReadInt64(); pages[(p, q)] = GroundData.Page.Read(r); }
            return (oi, oj, t, pages);
        }

        // a load: the whole window goes to (oi, oj) with these kept pages; nothing of the window as it was stays (nothing in the
        // world moves).
        public int Jumps { get; private set; }
        public float LastJumpMs { get; private set; }
        public void Jump(long oi, long oj, Dictionary<(long, long), GroundData.Page> pages)
        {
            float t0 = Time.realtimeSinceStartup;
            int n = Page * Pages;
            Data.RaiseReloading();
            kept.Clear(); foreach (var kv in pages) kept[kv.Key] = kv.Value;
            long di = oi - offI, dj = oj - offJ;
            // two grid moves that add up to the real one: the first takes the whole window out (every listener drops what it keeps
            // by point), the second makes the sum the real move (what keeps world positions through Shifted moves the right way)
            Data.Shift(n, n); Data.Shift((int)(di - n), (int)(dj - n));
            offI = oi; offJ = oj;
            Generate(0, 0, n, n);
            for (int pj = 0; pj < Pages; pj++) for (int pi = 0; pi < Pages; pi++)
                if (kept.TryGetValue(WorldPage(pi * Page, pj * Page), out var p)) Data.ImportPage(p, pi * Page, pj * Page);
            asked.Clear(); made.Clear(); MakeAhead();
            Shifts++; Jumps++;
            LastJumpMs = (Time.realtimeSinceStartup - t0) * 1000f;
        }
    }
}
