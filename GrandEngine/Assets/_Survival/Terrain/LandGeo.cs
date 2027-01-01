using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using GE.Survival.Core;
using UnityEngine;

[assembly: TablesFrom(typeof(GE.Survival.Terrain.LandGeoTables))]

namespace GE.Survival.Terrain
{
    // FOREST-GEO-1 (the director 12-31: the biomes follow the land itself, map B of the Level Designer's reports/level/biome-geo-1; his tool tools/level/ld_gen8/geo.py):
    // every cell of the finished 12 km net gets its biome from facts of the land alone, never by chance. The facts are how high it lies over home, how steep it is,
    // how high it stands over the land round it, how sheltered it is from the wind, how far it is to ice and to the land's edge.
    // Tables/biome_rules.csv: one row is one biome, the first row that fits wins, an empty cell is no limit. A new biome is a new row, no code.
    // Tables/land_facts.csv: how the facts are measured and where the start may lie. Tables/start_passes.csv: how even the start must be, the first pass that finds one wins
    // (the Level Designer's reports/level/forest-rule-1). Only the forest and the start read this so far.
    public sealed partial class LandGeo
    {
        /// <summary>The switch land.biomes_by_land, off: the forest is land-forest-1's circle round home. Works only with the 12 km land and its forest on</summary>
        public static bool On;
        /// <summary>The switch land.start_low, off: the row land12k of land_facts.csv, today's start. On: the row land12k_low, with a limit on how high over home the start may lie; that row's wind is then the land's own wind too (ValleyMap.WindTowardOf)</summary>
        public static bool StartLow; public static string FactsRow => StartLow ? "land12k_low" : "land12k";
        /// <summary>The bearing the whole land's wind blows toward by the row, deg; -1 = the seed's own, as with land.start_low off</summary>
        public static float RowWindToward() { if (!On || !StartLow) return -1f; var f = TableReader.Get("land_facts")[FactsRow]; float from = f == null ? -1f : f.Number("wind_from_deg"); return from < 0f ? -1f : Mathf.Repeat(from + 180f, 360f); }

        sealed class Rule { public string Id; public float UpLo, UpHi, ShelLo, ShelHi, OverLo, OverHi, SteepLo, SteepHi, Ice, Edge; }
        public readonly ValleyNet Net; public readonly int N; public readonly string[] Ids; readonly byte[] biome; // 0 = off the land, else the row's number from 1
        readonly Dictionary<string, float[]> deep = new Dictionary<string, float[]>();
        /// <summary>The facts, for gates and pictures: m over home, m over the land round it, degrees, degrees, m, m. Dropped unless KeepFacts</summary>
        public float[] Up, Over, Steep, Shelter, Ice, Edge; public static bool KeepFacts;
        public LandTiers Tiers { get; } public double BuildMs { get; private set; } public string Fault { get; private set; } = "";
        /// <summary>The start's cell, -1 = none found; its place in the game's metres (home is 0, 0); its patch: ha, middle; m from the start to the patch's border</summary>
        public int StartCell { get; private set; } = -1; public Vector2 Start { get; private set; } public float PatchHa { get; private set; } public Vector2 PatchMiddle { get; private set; } public float StartDeepM { get; private set; } /// <summary>How high over home the start lies, m</summary>
        public float StartUpM { get; private set; } /// <summary>The most height inside the start's circle, m; the pass that found it, from 1</summary>
        public float StartRoughM { get; private set; } public int StartPass { get; private set; }

        // the last lands' starts: StartPlaceM is asked before and after the land is made
        static readonly Dictionary<int, Vector2> starts = new Dictionary<int, Vector2>(); static readonly object gate = new object(); static Table rulesOf, factsOf, passesOf; static string rowOf;
        public static string KeyNow() { if (!On) return ""; var sb = new System.Text.StringBuilder("geo ").Append(FactsRow); foreach (var name in new[] { "biome_rules", "land_facts", "start_passes" }) { var spec = TableReader.Spec(name); foreach (var r in TableReader.Get(name).Rows) { sb.Append('|').Append(r.Id); foreach (var c in spec.Columns) if (c.Name != "id") sb.Append(',').Append(!r.Has(c.Name) ? "" : c.Kind == CellKind.Text ? r.Text(c.Name) : r.Number(c.Name).ToString("R", System.Globalization.CultureInfo.InvariantCulture)); } } return sb.ToString(); }
        // the tables were read again: an old start may be wrong. Every land notes the tables it was made with, or the next question would throw its start away and cut the rivers again
        static void Fresh() { lock (gate) { var a = TableReader.Get("biome_rules"); var b = TableReader.Get("land_facts"); var c = TableReader.Get("start_passes"); if (a != rulesOf || b != factsOf || c != passesOf || rowOf != FactsRow) { starts.Clear(); rowOf = FactsRow; rulesOf = a; factsOf = b; passesOf = c; } } }
        /// <summary>How many lands' biomes were worked out this Play: one a start, for the gate</summary>
        public static int Made { get; private set; } [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetMade() => Made = 0;
        /// <summary>The start of a seed's 12 km land; makes the net when this seed's land was not made yet (about as long as the land itself)</summary>
        public static Vector2 StartOf(int seed, float seedWindToward)
        {
            Fresh();
            lock (gate) if (starts.TryGetValue(seed, out var v)) return v; // asked often
            return LandGeoKeep.Get(seed, NetKeep.Get(seed, Land12k.Net(seed)), seedWindToward).Start;
        }

        /// <summary>Where the wind comes from by this map, deg: the row's wind_from_deg, or the seed's own where the row says -1</summary>
        public float WindFromDeg { get; private set; }
        /// <summary>From a net as it was made: before the valley map lifts the ground under its lakes to their ice. seedWindToward: the seed's regional wind, the bearing it blows toward</summary>
        public LandGeo(int seed, ValleyNet net, float seedWindToward)
        {
            Fresh(); Made++; var sw = System.Diagnostics.Stopwatch.StartNew(); Net = net; N = net.N; var F = TableReader.Get("land_facts")[FactsRow]; var rows = TableReader.Get("biome_rules").Rows; biome = new byte[N * N]; Ids = new string[rows.Count + 1]; Ids[0] = "";
            if (F == null || rows.Count == 0) { Fault = $"land_facts.csv has no row {FactsRow} or biome_rules.csv has no rows"; Debug.LogError("LAND GEO: " + Fault); Tiers = new LandTiers(net); Keep(seed); return; }
            WindFromDeg = F.Number("wind_from_deg"); if (WindFromDeg < 0f) WindFromDeg = Mathf.Repeat(seedWindToward + 180f, 360f);
            var rules = new Rule[rows.Count];
            for (int k = 0; k < rows.Count; k++)
            {
                var r = rows[k]; float Lo(string c) => r.Has(c) ? r.Number(c) : float.NegativeInfinity; float Hi(string c) => r.Has(c) ? r.Number(c) : float.PositiveInfinity; Ids[k + 1] = r.Id;
                rules[k] = new Rule { Id = r.Id, UpLo = Lo("up_lo_m"), UpHi = Hi("up_hi_m"), ShelLo = Lo("shelter_lo_deg"), ShelHi = Hi("shelter_hi_deg"), OverLo = Lo("over_lo_m"), OverHi = Hi("over_hi_m"), SteepLo = Lo("steep_lo_deg"), SteepHi = Hi("steep_hi_deg"), Ice = Hi("ice_within_m"), Edge = Hi("edge_within_m") };
            }
            var walks = Task.Run(() => new LandTiers(net)); // he must walk to the start; the land's own tiers are the same ones, so they are counted once
            int n2 = N * N; float c1 = net.Cell; var land = new bool[n2]; var ground = net.Inland8; var h = new float[n2]; for (int i = 0; i < n2; i++) { land[i] = ground == null || ground[i] > 0f; h[i] = net.H[i] + net.Water[i]; }
            int hx = Mathf.FloorToInt(net.StartX / c1) + net.Pad, hz = Mathf.FloorToInt(net.StartZ / c1) + net.Pad; float h0; { var q = new List<float>(); for (int z = hz - 3; z <= hz + 3; z++) for (int x = hx - 3; x <= hx + 3; x++) q.Add(h[z * N + x]); q.Sort(); h0 = q[q.Count / 2]; } // the middle height of 7 by 7 cells round the net's own start
            var up = new float[n2]; var sl = new float[n2]; var look = new float[n2]; for (int i = 0; i < n2; i++) { up[i] = h[i] - h0; look[i] = land[i] ? up[i] : -90f; }
            Parallel.For(0, N, z => { for (int x = 0; x < N; x++) { int i = z * N + x, a = Math.Max(0, x - 1), b = Math.Min(N - 1, x + 1), d = Math.Max(0, z - 1), e = Math.Min(N - 1, z + 1); double gx = (h[z * N + b] - h[z * N + a]) / ((b - a) * (double)c1), gz = (h[e * N + x] - h[d * N + x]) / ((e - d) * (double)c1); sl[i] = (float)(Math.Atan(Math.Sqrt(gx * gx + gz * gz)) * 180.0 / Math.PI); } });
            Steep = Mean(sl, land, F.Number("steep_mean_m")); Up = Mean(up, land, F.Number("up_mean_m")); Over = Mean(up, land, F.Number("over_mean_m")); var round = Mean(up, land, F.Number("over_round_m")); for (int i = 0; i < n2; i++) Over[i] -= round[i];
            Shelter = Lee(Mean(look, null, F.Number("shelter_look_mean_m")), land, F);
            // ice: every sheet of the least size and up
            var wet = new bool[n2]; for (int i = 0; i < n2; i++) wet[i] = land[i] && net.Water[i] > 0.05f; var part = Parts(wet, out var size); float ha = c1 * c1 / 10000f; for (int i = 0; i < n2; i++) wet[i] = part[i] > 0 && size[part[i]] * ha >= F.Number("ice_least_ha");
            Ice = Away(wet); var sea = new bool[n2]; for (int i = 0; i < n2; i++) sea[i] = !land[i]; Edge = Away(sea);
            Parallel.For(0, N, z =>
            {
                for (int i = z * N, e = i + N; i < e; i++)
                {
                    if (!land[i]) continue; float u = Up[i], s = Shelter[i], o = Over[i], t = Steep[i];
                    for (int k = 0; k < rules.Length; k++) { var r = rules[k]; if (u >= r.UpLo && u <= r.UpHi && s >= r.ShelLo && s <= r.ShelHi && o >= r.OverLo && o <= r.OverHi && t >= r.SteepLo && t <= r.SteepHi && Ice[i] <= r.Ice && Edge[i] <= r.Edge) { biome[i] = (byte)(k + 1); break; } }
                }
            });
            Tidy(land, F.Number("smooth_m") / c1, F.Number("crumb_ha") / ha, F.Whole("crumb_rounds"));
            Tiers = walks.Result; Begin(land, h, h0, F, ha); Keep(seed); if (!KeepFacts) Up = Over = Steep = Shelter = Ice = Edge = null; BuildMs = sw.Elapsed.TotalMilliseconds;
        }
        void Keep(int seed) { lock (gate) starts[seed] = Start; }

        // the mean over a square m wide round each cell, of land cells only (land null: of all)
        float[] Mean(float[] a, bool[] land, float m)
        {
            int w = Mathf.RoundToInt(m / Net.Cell) | 1, r = w / 2, S = N + 1; var s = new double[S * S]; var c = new int[S * S]; var o = new float[N * N];
            for (int z = 0; z < N; z++) { double q = 0; int n = 0; for (int x = 0; x < N; x++) { int i = z * N + x; if (land == null || land[i]) { q += a[i]; n++; } s[(z + 1) * S + x + 1] = s[z * S + x + 1] + q; c[(z + 1) * S + x + 1] = c[z * S + x + 1] + n; } }
            Parallel.For(0, N, z => { int z0 = Math.Max(0, z - r) * S, z1 = Math.Min(N, z + r + 1) * S; for (int x = 0; x < N; x++) { int x0 = Math.Max(0, x - r), x1 = Math.Min(N, x + r + 1), n = c[z1 + x1] - c[z0 + x1] - c[z1 + x0] + c[z0 + x0]; o[z * N + x] = n == 0 ? 0f : (float)((s[z1 + x1] - s[z0 + x1] - s[z1 + x0] + s[z0 + x0]) / n); } });
            return o;
        }
        // how high the land stands up towards the wind within the reach, degrees, seen from an eye over the ground: the mean of three bearings, then over the shelter's square
        float[] Lee(float[] g, bool[] land, TableRow F)
        {
            var o = new float[N * N]; int step = Math.Max(1, F.Whole("shelter_step_cells")), last = (int)(F.Number("shelter_reach_m") / Net.Cell); float eye = F.Number("shelter_eye_m"); var dir = new List<(int z, int x, float m)>[3];
            for (int k = 0; k < 3; k++) { double a = (WindFromDeg + (k - 1) * F.Number("wind_fan_deg")) * Math.PI / 180; dir[k] = new List<(int, int, float)>(); for (int r = step; r <= last; r += step) dir[k].Add(((int)Math.Floor(r * Math.Cos(a) + 0.5), (int)Math.Floor(r * Math.Sin(a) + 0.5), r * Net.Cell)); }
            Parallel.For(0, N, z => { for (int x = 0; x < N; x++) { int i = z * N + x; double sum = 0; foreach (var d in dir) { double best = double.NegativeInfinity; foreach (var (dz, dx, m) in d) { double t = (g[Math.Clamp(z + dz, 0, N - 1) * N + Math.Clamp(x + dx, 0, N - 1)] - g[i] - eye) / m; if (t > best) best = t; } sum += Math.Atan(best); } o[i] = (float)(sum * 60.0 / Math.PI); } });
            return Mean(o, land, F.Number("shelter_mean_m"));
        }
        // patches of cells that touch by a side: each cell's number from 1, and each number's cells
        int[] Parts(bool[] on, out List<int> size)
        {
            var o = new int[N * N]; size = new List<int> { 0 }; var st = new Stack<int>();
            for (int s = 0; s < o.Length; s++)
            {
                if (!on[s] || o[s] != 0) continue; int id = size.Count, n = 0; o[s] = id; st.Push(s);
                while (st.Count > 0) { int i = st.Pop(), x = i % N; n++; if (x > 0) Go(i - 1); if (x < N - 1) Go(i + 1); if (i >= N) Go(i - N); if (i < o.Length - N) Go(i + N); }
                size.Add(n); void Go(int j) { if (on[j] && o[j] == 0) { o[j] = id; st.Push(j); } }
            }
            return o;
        }
        // the nearest cell that is on, for every cell (exact); -1 where there is none
        int[] Nearest(bool[] on)
        {
            const int None = int.MaxValue; var row = new int[N * N]; var o = new int[N * N];
            Parallel.For(0, N, x => { int l = -1; for (int z = 0; z < N; z++) { if (on[z * N + x]) l = z; row[z * N + x] = l < 0 ? None : l; } l = -1; for (int z = N - 1; z >= 0; z--) { if (on[z * N + x]) l = z; if (l >= 0 && (row[z * N + x] == None || l - z < z - row[z * N + x])) row[z * N + x] = l; } });
            Parallel.For(0, N, z =>
            {
                var v = new int[N]; var at = new double[N + 1]; int k = -1; double F(int x) { double d = row[z * N + x] - z; return d * d; }
                for (int x = 0; x < N; x++)
                {
                    if (row[z * N + x] == None) continue; double f = F(x) + (double)x * x, s = double.NegativeInfinity;
                    while (k >= 0) { s = (f - F(v[k]) - (double)v[k] * v[k]) / (2.0 * (x - v[k])); if (s > at[k]) break; k--; }
                    if (k < 0) s = double.NegativeInfinity; k++; v[k] = x; at[k] = s;
                }
                int m = k, j = 0; for (int x = 0; x < N; x++) { if (m < 0) { o[z * N + x] = -1; continue; } while (j < m && at[j + 1] < x) j++; o[z * N + x] = row[z * N + v[j]] * N + v[j]; }
            });
            return o;
        }
        float[] Away(bool[] on) { var q = Nearest(on); var o = new float[N * N]; for (int i = 0; i < o.Length; i++) { if (q[i] < 0) { o[i] = float.PositiveInfinity; continue; } double x = q[i] % N - i % N, z = q[i] / N - i / N; o[i] = (float)(Math.Sqrt(x * x + z * z) * Net.Cell); } return o; }

        // each cell takes what most of the ground round it is; then patches under the crumb size join their nearest neighbour
        void Tidy(bool[] land, float sigma, float crumb, int rounds)
        {
            int n2 = N * N, r = (int)(4f * sigma + 0.5f); var w = new float[r + 1]; double all = 0; for (int k = 0; k <= r; k++) all += (k == 0 ? 1 : 2) * Math.Exp(-0.5 * k * k / (sigma * (double)sigma)); for (int k = 0; k <= r; k++) w[k] = (float)(Math.Exp(-0.5 * k * k / (sigma * (double)sigma)) / all);
            var most = new float[n2]; var take = new byte[n2]; var a = new float[n2]; var b = new float[n2]; int Mirror(int k) => k < 0 ? -k - 1 : k >= N ? 2 * N - 1 - k : k;
            for (int id = 1; id < Ids.Length; id++)
            {
                byte me = (byte)id; Parallel.For(0, N, z => { for (int x = 0; x < N; x++) { float s = biome[z * N + x] == me ? w[0] : 0f; for (int k = 1; k <= r; k++) { if (biome[z * N + Mirror(x - k)] == me) s += w[k]; if (biome[z * N + Mirror(x + k)] == me) s += w[k]; } a[z * N + x] = s; } });
                Parallel.For(0, N, z => { int o = z * N; for (int x = 0; x < N; x++) b[o + x] = a[o + x] * w[0]; for (int k = 1; k <= r; k++) { int p = Mirror(z - k) * N, q = Mirror(z + k) * N; float g = w[k]; for (int x = 0; x < N; x++) b[o + x] += g * (a[p + x] + a[q + x]); } for (int x = 0; x < N; x++) if (b[o + x] > most[o + x]) { most[o + x] = b[o + x]; take[o + x] = me; } });
            }
            for (int i = 0; i < n2; i++) biome[i] = land[i] ? take[i] : (byte)0;
            for (int t = 0; t < rounds; t++)
            {
                var good = new bool[n2]; for (int id = 1; id < Ids.Length; id++) { var on = new bool[n2]; for (int i = 0; i < n2; i++) on[i] = biome[i] == id; var part = Parts(on, out var size); for (int i = 0; i < n2; i++) if (on[i] && size[part[i]] >= crumb) good[i] = true; }
                var near = Nearest(good); var was = (byte[])biome.Clone(); for (int i = 0; i < n2; i++) if (land[i] && !good[i] && near[i] >= 0) biome[i] = was[near[i]];
            }
        }
        // the start: a gentle, sheltered, dry spot inside its biome, not higher over home than the row allows (an empty cell: no limit), that he can walk to. The passes are tried in order; in the first that has any, the largest patch wins, and in it the most even spot
        void Begin(bool[] land, float[] h, float h0, TableRow F, float ha)
        {
            string id = F.Text("start_biome"); var on = Is(id); if (on == null) { Fault = $"no biome {id}"; Debug.LogError("LAND GEO: " + Fault); return; }
            var part = Parts(on, out var size); double mx = 0, mz = 0; int m = 0; for (int i = 0; i < land.Length; i++) if (land[i]) { mx += i % N; mz += i / N; m++; } mx /= m; mz /= m;
            var off = new bool[on.Length]; for (int i = 0; i < off.Length; i++) off[i] = !on[i]; var d = Away(off); for (int i = 0; i < off.Length; i++) off[i] = Net.Water[i] > 0f; var lake = Away(off); float drain = F.Number("start_river_ha") * 10000f; for (int i = 0; i < off.Length; i++) off[i] = Net.Area[i] >= drain; var river = Away(off);
            float least = F.Number("start_deep_m"), steep = F.Number("start_steep_deg"), lee = F.Number("start_shelter_deg"), dry = F.Number("start_dry_m"), bank = F.Number("start_river_m"), upHi = F.Has("start_up_hi_m") ? F.Number("start_up_hi_m") : float.PositiveInfinity; int reach = (int)(F.Number("start_even_round_m") / Net.Cell);
            var may = new List<(int i, float rough, double off)>();
            for (int i = 0; i < on.Length; i++)
            {
                if (part[i] == 0 || d[i] < least || Steep[i] > steep || Shelter[i] < lee || lake[i] <= dry || river[i] < bank || h[i] - h0 > upHi || Tiers.WayOf(i) != 1) continue;
                int cx = i % N, cz = i / N; float lo = float.MaxValue, hi = float.MinValue; for (int z = -reach; z <= reach; z++) for (int x = -reach; x <= reach; x++) { if (x * x + z * z > reach * reach || cx + x < 0 || cz + z < 0 || cx + x >= N || cz + z >= N) continue; float v = h[(cz + z) * N + cx + x]; if (v < lo) lo = v; if (v > hi) hi = v; }
                double ox = cx - mx, oz = cz - mz; may.Add((i, hi - lo, Math.Sqrt(ox * ox + oz * oz) * Net.Cell));
            }
            var best = new int[size.Count]; var bestRough = new float[size.Count]; int take = 0; foreach (var p in TableReader.Get("start_passes").Rows)
            {
                float even = p.Has("even_hi_m") ? p.Number("even_hi_m") : float.PositiveInfinity, near = p.Has("near_m") ? p.Number("near_m") : float.PositiveInfinity, big = p.Has("patch_least_ha") ? p.Number("patch_least_ha") : 0f; StartPass++; for (int k = 0; k < best.Length; k++) best[k] = -1;
                foreach (var q in may) { int k = part[q.i]; if (q.rough <= even && q.off <= near && size[k] * ha > big && (best[k] < 0 || q.rough < bestRough[k])) { best[k] = q.i; bestRough[k] = q.rough; } }
                for (int k = 1; k < best.Length; k++) if (best[k] >= 0 && (take == 0 || size[k] > size[take])) take = k; if (take != 0) break;
            }
            if (take == 0) { Fault = $"no pass finds a start in {id} ({may.Count} spots passed the rest): the start stays home"; Debug.LogError("LAND GEO: " + Fault); return; }
            StartRoughM = bestRough[take]; StartUpM = h[best[take]] - h0;
            StartCell = best[take]; Start = Place(StartCell); StartDeepM = d[StartCell]; PatchHa = size[take] * ha; double sx = 0, sz = 0; for (int i = 0; i < part.Length; i++) if (part[i] == take) { sx += i % N; sz += i / N; } sx /= size[take]; sz /= size[take];
            // the patch's middle: its mean place may lie in a hole of it, so the nearest cell to it as deep inside as the start must be
            int mid = StartCell; double md = double.MaxValue; for (int i = 0; i < part.Length; i++) if (part[i] == take && d[i] >= least) { double x = i % N - sx, z = i / N - sz, q = x * x + z * z; if (q < md) { md = q; mid = i; } } PatchMiddle = Place(mid);
        }
        bool[] Is(string id) { int k = Array.IndexOf(Ids, id); if (k < 1) return null; var on = new bool[biome.Length]; for (int i = 0; i < on.Length; i++) on[i] = biome[i] == k; return on; }
        /// <summary>A cell's middle, the game's metres (home is 0, 0)</summary>
        public Vector2 Place(int i) => new Vector2((i % N - Net.Pad + 0.5f) * Net.Cell - Net.StartX, (i / N - Net.Pad + 0.5f) * Net.Cell - Net.StartZ);
        /// <summary>The biome of a place, a row's id; "" = off the land</summary>
        public string At(float x, float z) { int i = Tiers.Cell(x, z); return i < 0 ? "" : Ids[biome[i]]; }
        public int Of(int cell) => biome[cell]; public float ShareOfLand(string id) { int k = Array.IndexOf(Ids, id), n = 0, all = 0; foreach (byte b in biome) { if (b != 0) all++; if (b == k) n++; } return all == 0 ? 0f : (float)n / all; }
        /// <summary>How far inside a biome's border each cell lies, m, 0 outside: made when first asked for, then only read</summary>
        public float[] Deep(string id) { lock (deep) { if (deep.TryGetValue(id, out var v)) return v; var on = Is(id); if (on == null) return deep[id] = null; for (int i = 0; i < on.Length; i++) on[i] = !on[i]; v = Away(on); for (int i = 0; i < v.Length; i++) v[i] = Mathf.Max(0f, v[i] - 0.5f * Net.Cell); return deep[id] = v; } }
        /// <summary>A field of cells read between their middles</summary>
        public float Read(float[] f, float x, float z)
        {
            float u = (x + Net.StartX) / Net.Cell + Net.Pad - 0.5f, v = (z + Net.StartZ) / Net.Cell + Net.Pad - 0.5f; int i = Mathf.FloorToInt(u), j = Mathf.FloorToInt(v); if (i < 0 || j < 0 || i >= N - 1 || j >= N - 1) return 0f;
            int k = j * N + i; float a = f[k], b = f[k + 1], c = f[k + N], d = f[k + N + 1]; if (a + b + c + d <= 0f) return 0f; u -= i; v -= j; return (a + (b - a) * u) * (1f - v) + (c + (d - c) * u) * v;
        }
        public ulong Fingerprint() { ulong f = 1469598103934665603UL; foreach (byte b in biome) { f ^= b; f *= 1099511628211UL; } return f; }
        public string Summary() => $"LAND GEO: start {(StartCell < 0 ? "NONE (" + Fault + ")" : $"cell {StartCell / N},{StartCell % N} at {Start.x:0},{Start.y:0}, {StartDeepM:0} m inside a patch of {PatchHa:0} ha, {StartRoughM:0.0} m uneven, {StartUpM:0} m over home, row {FactsRow}, pass {StartPass}")}, wind from {WindFromDeg:0}, map {Fingerprint():x16}, {(Kept ? "unpacked" : "made")} in {BuildMs:0} ms{(LandGeoKeep.On ? "; " + LandGeoKeep.LastSaid : "")}";
    }

    static class LandGeoTables
    {
        static void Tables()
        {
            TableReader.Define(new TableSpec("biome_rules").Optional("up_lo_m", -500f, 2000f).Optional("up_hi_m", -500f, 2000f).Optional("shelter_lo_deg", -90f, 90f).Optional("shelter_hi_deg", -90f, 90f).Optional("over_lo_m", -1000f, 1000f).Optional("over_hi_m", -1000f, 1000f)
                .Optional("steep_lo_deg", 0f, 90f).Optional("steep_hi_deg", 0f, 90f).Optional("ice_within_m", 0f, 20000f).Optional("edge_within_m", 0f, 20000f));
            TableReader.Define(new TableSpec("land_facts").Number("wind_from_deg", -1f, 360f).Number("wind_fan_deg", 0f, 90f).Number("shelter_reach_m", 50f, 3000f).Whole("shelter_step_cells", 1, 50).Number("shelter_eye_m", 0f, 50f).Number("shelter_look_mean_m", 1f, 1000f).Number("shelter_mean_m", 1f, 1000f)
                .Number("steep_mean_m", 1f, 1000f).Number("up_mean_m", 1f, 2000f).Number("over_mean_m", 1f, 2000f).Number("over_round_m", 10f, 5000f).Number("ice_least_ha", 0f, 100f).Number("smooth_m", 1f, 500f).Number("crumb_ha", 0f, 500f).Whole("crumb_rounds", 0, 10)
                .Text("start_biome", 60).Number("start_deep_m", 0f, 2000f).Number("start_steep_deg", 1f, 60f).Number("start_shelter_deg", -90f, 90f).Number("start_dry_m", 0f, 2000f).Number("start_river_m", 0f, 2000f).Number("start_river_ha", 0.1f, 100000f).Number("start_even_round_m", 10f, 300f).Optional("start_up_hi_m", -500f, 2000f));
            TableReader.Define(new TableSpec("start_passes").Optional("even_hi_m", 0f, 1000f).Optional("near_m", 0f, 9000f).Optional("patch_least_ha", 0f, 100000f));
        }
    }
}
