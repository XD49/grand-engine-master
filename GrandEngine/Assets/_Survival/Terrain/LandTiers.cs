using System;

namespace GE.Survival.Terrain
{
    // LAND-12K-1 stage 6: the walk from home to every place, and the four tiers: far AND high (the director 12-25; the Level Designer's
    // reports/level/ld-handover-1, steps 5 to 7). By rule from the finished net, nothing by chance. Lengths are whole centimetres, so the
    // answer is the same on every machine. A border may leave the pure walk line by BeltM: inside that belt it settles on ridges and valley lines.
    public sealed partial class LandTiers
    {
        /// <summary>Tier 2, 3 and 4: at least this walk from home (on foot, then hands) and this height over home, m</summary>
        public static readonly int[] WalkM = { 1500, 3000, 4500 }, UpM = { 95, 191, 286 };
        public const int BeltM = 300, LineRoundM = 300, TopHa = 50, TopWithinM = 700, SummitWithinM = 520, SummitUpM = 973;
        const double Foot = 0.8107, Hands = 3.0; // rise² against run²: 42 and 60 degrees
        const int Far = int.MaxValue;

        public readonly ValleyNet Net; public readonly int N; readonly int[] walk; readonly byte[] way, tier; readonly bool[] top;
        public int Home { get; } public int Tower { get; } public double BuildMs { get; }

        public LandTiers(ValleyNet net)
        {
            Net = net; N = net.N; var sw = System.Diagnostics.Stopwatch.StartNew(); int n2 = N * N;
            Home = CellAt(net.StartX, net.StartZ); var land = net.Inland8; var g = new double[n2]; var h = net.H; var w = net.Water; double run2 = 4.0 * net.Cell * net.Cell;
            // how steep each cell is, over the cells beside it; lakes are ice and count as their surface. Past the coast nothing is walked
            for (int z = 1; z < N - 1; z++) for (int x = 1; x < N - 1; x++)
                { int i = z * N + x; double gx = (double)h[i + 1] + w[i + 1] - h[i - 1] - w[i - 1], gz = (double)h[i + N] + w[i + N] - h[i - N] - w[i - N]; g[i] = land == null || land[i] > 0f ? (gx * gx + gz * gz) / run2 : 1e9; }
            for (int k = 0; k < N; k++) g[k] = g[(N - 1) * N + k] = g[k * N] = g[k * N + N - 1] = 1e9;
            walk = new int[n2]; way = new byte[n2]; for (int i = 0; i < n2; i++) walk[i] = Far;
            walk[Home] = 0; g[Home] = Math.Min(g[Home], Foot * 0.5); Spread(walk, g, Foot, null); for (int i = 0; i < n2; i++) if (walk[i] != Far) way[i] = 1;
            // on from there with bare hands: what he reaches on foot keeps its walk
            var foot = (int[])walk.Clone(); Spread(walk, g, Hands, null); for (int i = 0; i < n2; i++) if (way[i] == 1) walk[i] = foot[i]; else if (walk[i] != Far) way[i] = 2;

            int tw = Home; for (int i = 0; i < n2; i++) if (h[i] > h[tw]) tw = i; Tower = tw;
            tier = new byte[n2]; var line = Lines(); for (int i = 0; i < n2; i++) tier[i] = (byte)(land == null || land[i] > 0f ? 1 : 0);
            for (int t = 0; t < 3; t++)
            {
                var far = Farther(WalkM[t] * 100, line);
                for (int i = 0; i < n2; i++) if (tier[i] == t + 1 && far[i] && h[i] - h[Home] >= UpM[t]) tier[i] = (byte)(t + 2);
            }
            // the highest 50 ha round the tower are tier 4
            float cell = net.Cell; int want = (int)(TopHa * 10000.0 / (cell * cell)), r = (int)(TopWithinM / cell), m = 0, tx = tw % N, tz = tw / N; var at = new int[(2 * r + 1) * (2 * r + 1)];
            for (int z = Math.Max(0, tz - r); z <= Math.Min(N - 1, tz + r); z++) for (int x = Math.Max(0, tx - r); x <= Math.Min(N - 1, tx + r); x++)
                { int i = z * N + x; if ((x - tx) * (x - tx) + (z - tz) * (z - tz) > r * r || tier[i] == 0) continue; at[m++] = i; }
            Array.Resize(ref at, m); Array.Sort(at, (a, b) => h[a] != h[b] ? h[b].CompareTo(h[a]) : a.CompareTo(b)); for (int k = 0; k < Math.Min(want, m); k++) tier[at[k]] = 4;
            // the summit: what stands over the foot of the cliff band, in one piece with the tower
            top = new bool[n2]; float lo = LowestGap(); int rs = (int)(SummitWithinM / cell); var q = new int[(2 * rs + 1) * (2 * rs + 1)]; int a0 = 0, b0 = 0; if (h[tw] - lo >= SummitUpM) { top[tw] = true; q[b0++] = tw; }
            while (a0 < b0)
            {
                int i = q[a0++]; for (int d = 0; d < 4; d++)
                { int j = i + (d == 0 ? 1 : d == 1 ? -1 : d == 2 ? N : -N), dx = j % N - tx, dz = j / N - tz; if (j < 0 || j >= n2 || top[j] || dx * dx + dz * dz > rs * rs || h[j] - lo < SummitUpM) continue; top[j] = true; q[b0++] = j; }
            }
            SummitCells = b0; BuildMs = sw.Elapsed.TotalMilliseconds;
        }

        public int SummitCells { get; }
        int CellAt(float x, float z) { int i = (int)Math.Floor(x / Net.Cell) + Net.Pad, j = (int)Math.Floor(z / Net.Cell) + Net.Pad; return i < 0 || j < 0 || i >= N || j >= N ? -1 : j * N + i; }
        /// <summary>The cell of a place in the game's metres (home is 0, 0); -1 = off the land's grid</summary>
        public int Cell(float x, float z) => CellAt(x + Net.StartX, z + Net.StartZ);
        /// <summary>1 to 4; 0 = past the coast. The summit is in no tier: ask Summit first</summary>
        public int Tier(float x, float z) { int i = Cell(x, z); return i < 0 ? 0 : tier[i]; }
        public bool Summit(float x, float z) { int i = Cell(x, z); return i >= 0 && top[i]; }
        /// <summary>The shortest walk from home, m; -1 = never reached</summary>
        public float Walk(float x, float z) { int i = Cell(x, z); return i < 0 || walk[i] == Far ? -1f : walk[i] / 100f; }
        /// <summary>0 not reached, 1 on foot, 2 with bare hands</summary>
        public int Way(float x, float z) { int i = Cell(x, z); return i < 0 ? 0 : way[i]; }
        public int TierOf(int i) => tier[i]; public int WayOf(int i) => way[i]; public int WalkCmOf(int i) => walk[i]; public bool SummitOf(int i) => top[i];
        public ulong Fingerprint() { ulong f = 1469598103934665603UL; for (int i = 0; i < tier.Length; i++) { f ^= (ulong)(uint)(walk[i] ^ (tier[i] << 28) ^ (top[i] ? 1 << 27 : 0)); f *= 1099511628211UL; } return f; }

        // where the big rivers leave the land: the lowest of those cells
        float LowestGap()
        {
            float best = float.MaxValue; var land = Net.Inland8; for (int i = 0; i < Net.Recv.Length; i++) { int r = Net.Recv[i]; if (r < 0 || Net.Area[i] < 5e6f || (land != null && land[i] <= 0f)) continue; if (r == i || r == Net.Outlet || (land != null && land[r] <= 0f)) best = Math.Min(best, Net.H[i]); }
            return best == float.MaxValue ? 0f : best;
        }

        // ---- shortest ways in whole centimetres: 4 straight, 4 diagonal, 8 like a chess knight (its two between cells must be open too) ----
        static readonly int[] SX = { 1, -1, 0, 0, 1, 1, -1, -1, 2, 2, -2, -2, 1, 1, -1, -1 }, SZ = { 0, 0, 1, -1, 1, -1, 1, -1, 1, -1, 1, -1, 2, -2, 2, -2 };
        // line null: lengths along the ground over cells under maxG. line set: an even spread whose step costs more on a ridge or valley line
        void Spread(int[] dist, double[] g, double maxG, int[] line, bool[] open = null, byte[] mark = null)
        {
            const int B = 8192; var head = new int[B]; for (int k = 0; k < B; k++) head[k] = -1; int n2 = N * N; var next = new int[1 << 21]; var node = new int[1 << 21]; var key = new int[1 << 21]; int free = -1, used = 0, count = 0, now = Far;
            void Put(int i, int d) { int e; if (free >= 0) { e = free; free = next[e]; } else { if (used == next.Length) { Array.Resize(ref next, used * 2); Array.Resize(ref node, used * 2); Array.Resize(ref key, used * 2); } e = used++; } node[e] = i; key[e] = d; next[e] = head[d & (B - 1)]; head[d & (B - 1)] = e; count++; }
            // the starts can lie any length apart (the walk by hand starts from every cell walked on foot): they join in the order of their length
            var starts = new System.Collections.Generic.List<int>(); for (int i = 0; i < n2; i++) if (dist[i] != Far && Edge(dist, i)) starts.Add(i); starts.Sort((a, b) => dist[a] != dist[b] ? dist[a].CompareTo(dist[b]) : a.CompareTo(b)); int s = 0; if (starts.Count == 0) return;
            now = dist[starts[0]]; var h = Net.H; var w = Net.Water; double c = Net.Cell;
            while (count > 0 || s < starts.Count)
            {
                if (count == 0) now = Math.Max(now, dist[starts[s]]); while (s < starts.Count && dist[starts[s]] <= now) { Put(starts[s], dist[starts[s]]); s++; }
                int b = now & (B - 1), e = head[b]; if (e < 0) { now++; continue; }
                head[b] = next[e]; int i = node[e], d = key[e]; next[e] = free; free = e; count--; if (d != dist[i]) continue;
                int x = i % N, z = i / N;
                for (int k = 0; k < 16; k++)
                {
                    int X = x + SX[k], Z = z + SZ[k]; if (X < 0 || Z < 0 || X >= N || Z >= N) continue; int j = Z * N + X;
                    if (open != null ? !open[j] : g[j] > maxG) continue;
                    if (k >= 8) { int p = k < 12 ? z * N + x + SX[k] / 2 : (z + SZ[k] / 2) * N + x, q = k < 12 ? Z * N + x + SX[k] / 2 : (z + SZ[k] / 2) * N + X; if (open != null ? !open[p] || !open[q] : g[p] > maxG || g[q] > maxG) continue; }
                    int len; if (line == null) { double up = (double)h[j] + w[j] - h[i] - w[i], r = c * c * (SX[k] * SX[k] + SZ[k] * SZ[k]); len = (int)(Math.Sqrt(r + up * up) * 100.0 + 0.5); if (len >= B) continue; }
                    else { if (k >= 8) continue; len = (k < 4 ? 100 : 141) * (1 + Math.Min(line[j], 30)); }
                    int t = d + len; if (t >= dist[j]) { if (mark == null || t > dist[j] || mark[j] <= mark[i]) continue; mark[j] = mark[i]; Put(j, t); continue; }
                    dist[j] = t; if (mark != null) mark[j] = mark[i]; Put(j, t);
                }
            }
        }
        bool Edge(int[] dist, int i)
        {
            int x = i % N, z = i / N; if (x < 2 || z < 2 || x >= N - 2 || z >= N - 2) return true; for (int k = 0; k < 16; k++) if (dist[i + SX[k] + SZ[k] * N] == Far) return true; return false;
        }

        // how strongly a cell is a ridge or a valley line: metres over or under the mean of the 300 m round it
        int[] Lines()
        {
            int r = (int)(LineRoundM / Net.Cell); var sum = new long[(N + 1) * (N + 1)]; var o = new int[N * N];
            for (int z = 0; z < N; z++) { long row = 0; for (int x = 0; x < N; x++) { row += (long)Math.Floor(Net.H[z * N + x] * 100.0 + 0.5); sum[(z + 1) * (N + 1) + x + 1] = sum[z * (N + 1) + x + 1] + row; } }
            for (int z = 0; z < N; z++) for (int x = 0; x < N; x++)
                {
                    int x0 = Math.Max(0, x - r), x1 = Math.Min(N, x + r + 1), z0 = Math.Max(0, z - r), z1 = Math.Min(N, z + r + 1); long s = sum[z1 * (N + 1) + x1] - sum[z0 * (N + 1) + x1] - sum[z1 * (N + 1) + x0] + sum[z0 * (N + 1) + x0];
                    long mean = s / ((x1 - x0) * (z1 - z0)), a = (long)Math.Floor(Net.H[z * N + x] * 100.0 + 0.5) - mean; o[z * N + x] = (int)(Math.Abs(a) / 100);
                }
            return o;
        }
        // near and far meet inside the belt: both spread through it, slower over ridge and valley lines, so they meet there. A wall nobody can climb goes with the ground beside it
        bool[] Farther(int cm, int[] line)
        {
            int n2 = N * N, belt = BeltM * 100; var side = new byte[n2]; var open = new bool[n2]; var d = new int[n2]; for (int i = 0; i < n2; i++)
            {
                d[i] = Far; if (tier[i] == 0) continue; if (walk[i] == Far) open[i] = true; else if (walk[i] >= cm + belt) { side[i] = 2; d[i] = 0; } else if (walk[i] <= cm - belt) { side[i] = 1; d[i] = 0; } else open[i] = true;
            }
            Spread(d, null, 0, line, open, side); var far = new bool[n2]; for (int i = 0; i < n2; i++) far[i] = side[i] == 2 || (side[i] == 0 && tier[i] != 0 && walk[i] >= cm); return far;
        }
    }
}
