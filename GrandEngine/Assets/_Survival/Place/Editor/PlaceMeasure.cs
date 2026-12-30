using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using GE.Survival.CrashWatch;
using GE.Survival.CrashWatch.EditorTools;
using GE.Survival.Items;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Place.EditorTools
{
    // PLACE-1 step 0: times what one placement system would cost, on the 12 km land, beside what today's placers cost. No game change, nothing saved but one text file.
    //   -batchmode -nographics -executeMethod GE.Survival.Place.EditorTools.PlaceMeasure.RunAndQuit [-plSeeds=1,2,19] [-plTag=office]  ->  reports/office/place-1/step0_<tag>.txt
    // The Watcher's eye is a stand-in near its seat, as in CwStartPlaces (the real one needs the scene). The rare rows are stand-ins too: 12 kinds alike, 25 of each.
    public static class PlaceMeasure
    {
        static readonly List<string> lines = new List<string>();
        static void Say(string s) { lines.Add(s); Debug.Log("PLACE-0 " + s); }
        static double Ms(System.Action a) { var sw = System.Diagnostics.Stopwatch.StartNew(); a(); return sw.Elapsed.TotalMilliseconds; }
        // 0 to 1 from whole numbers: the seed, the kind, the square, the try, the draw
        static float H01(int a, int b, int c, int d, int e) { uint h = 2166136261u; unchecked { foreach (int q in new[] { a, b, c, d, e }) { h = (h ^ (uint)q) * 16777619u; h ^= h >> 13; h *= 1540483477u; h ^= h >> 15; } } return (float)(h / 4294967296.0); }
        static void Each(bool many, int n, System.Action<int> a) { if (many) Parallel.For(0, n, a); else for (int i = 0; i < n; i++) a(i); }
        static string Spread(List<double> v) { if (v.Count == 0) return "none"; v.Sort(); double sum = 0; foreach (var x in v) sum += x; return $"mean {sum / v.Count:0.000}, middle {v[v.Count / 2]:0.000}, 9 of 10 under {v[v.Count * 9 / 10]:0.000}, most {v[v.Count - 1]:0.000} ms"; }

        public static void RunAndQuit()
        {
            int code = 0; string tag = "pc"; var seeds = new List<int> { 1, 2, 19 };
            foreach (var a in System.Environment.GetCommandLineArgs()) { if (a.StartsWith("-plTag=")) tag = a.Substring(7); if (a.StartsWith("-plSeeds=")) { seeds.Clear(); foreach (var x in a.Substring(9).Split(',')) seeds.Add(int.Parse(x)); } }
            try
            {
                Say($"=== step 0, the 12 km land, seeds {string.Join(", ", seeds)}; {SystemInfo.processorType}, {System.Environment.ProcessorCount} threads, {SystemInfo.systemMemorySize / 1024} GB; other Unitys running at the start: {Others()}");
                foreach (int s in seeds) Seed(s);
                Say($"other Unitys running at the end: {Others()}");
            }
            catch (System.Exception e) { code = 1; Say("STOPPED: " + e.Message); Debug.LogException(e); }
            string dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/office/place-1")); Directory.CreateDirectory(dir); File.WriteAllText(Path.Combine(dir, $"step0_{tag}.txt"), string.Join("\n", lines) + "\n"); EditorApplication.Exit(code);
        }
        static int Others() { int n = 0, me = System.Diagnostics.Process.GetCurrentProcess().Id; foreach (var p in System.Diagnostics.Process.GetProcessesByName("Unity")) if (p.Id != me) n++; return n; }

        sealed class Land { public int Seed; public TerrainGen G; public Vector3 Crash, Eye; public Vector2 Mid; public CrashWatchSettings S; }

        static void Seed(int seed)
        {
            var S = Resources.Load<CrashWatchSettings>("CrashWatch/CrashWatchSettings"); CrashLayout.ReadSheet(); var t = CwLayerSheets.LandSet(true); TerrainGen g = null; CrashLayout l = null;
            Say($"--- seed {seed}: today's placers");
            t.shape.valley.deadForest = false; double bare = Ms(() => t.GameLand(seed)), bare2 = Ms(() => t.GameLand(seed)); t.shape.valley.deadForest = true; double wood = Ms(() => g = t.GameLand(seed));
            double tiers = Ms(() => { var _ = g.Valley.Tiers; }); var site = CwLayerSheets.At(t, seed); g.Stamps = new LandStamps(); double layout = Ms(() => l = CrashLayout.Make(g, site, CrashLayout.WindTowardDeg(g, site)));
            var at = l.Ok ? new Vector2(l.Stand.x, l.Stand.y) : new Vector2(site.x, site.z); var L = new Land { Seed = seed, G = g, S = S, Crash = new Vector3(at.x, g.Height(at.x, at.y), at.y), Mid = new Vector2(0.5f * Land12k.WorldM, 0.5f * Land12k.WorldM) - g.Valley.SpawnM }; L.Eye = Eye(L);
            Say($"the land: {bare:0} ms the first time, {bare2:0} the second; with the dead forest {wood:0} (so the forest's middle costs {wood - bare2:0}); the four tiers {tiers:0} ms; the crash's layout {layout:0} ms, its place {(l.Ok ? "found" : "NOT found")}");
            Today(L); Point(L); Exact(L); Fast(L); Items(L); Ring(L, false); Ring(L, true); World(L);
        }
        // the Watcher's stand-in eye, as CwStartPlaces has it
        static Vector3 Eye(Land L) => EyeOf(L.G, L.Crash, L.S.searchRadiusM, true);
        internal static Vector3 EyeOf(TerrainGen g, Vector3 sp, float radius, bool land12k)
        {
            float edge = land12k ? Land12k.EdgeM : TerrainOne.EdgeM; var mid = land12k ? new Vector2(0.5f * Land12k.WorldM, 0.5f * Land12k.WorldM) - g.Valley.SpawnM : Vector2.zero; float best = float.MinValue; var pk = sp;
            for (float z = Mathf.Max(mid.y - edge, sp.z - radius); z <= Mathf.Min(mid.y + edge, sp.z + radius); z += 64f) for (float x = Mathf.Max(mid.x - edge, sp.x - radius); x <= Mathf.Min(mid.x + edge, sp.x + radius); x += 64f)
            { float d = new Vector2(x - sp.x, z - sp.z).magnitude; if (d > radius || d < 500f) continue; float h = g.Height(x, z); if (h > best) { best = h; pk = new Vector3(x, h, z); } }
            var to = new Vector3(sp.x - pk.x, 0f, sp.z - pk.z).normalized; return pk + to * Mathf.Min(900f, new Vector2(sp.x - pk.x, sp.z - pk.z).magnitude * 0.5f) + Vector3.up * 200f;
        }

        // the sleepers' search and the cover rocks' rule as the game runs them now (on all threads)
        static void Today(Land L)
        {
            var S = L.S; var avoid = new List<Vector3> { L.Crash }; var reads = new CrashWatchSleepers.Reads();
            double ms = Ms(() => { for (int i = 0; i < S.sleeperN; i++) { var s = CrashWatchSleepers.Place(S, L.G, L.Crash, L.Eye, false, L.Seed, avoid, reads); if (!s.Ok) break; avoid.Add(s.At); } });
            var sl = avoid.GetRange(1, avoid.Count - 1); var why = new int[7]; int tried = 0, allowed = 0, near = 0; List<CrashWatchRocks.Group> r = null; double rocks = Ms(() => r = CrashWatchRocks.Rule(S, L.G, L.Crash, L.Eye, L.Seed, sl, why, out tried, out allowed, out near));
            Say($"the sleepers' search on all threads: {ms:0} ms, {reads.Spots} spots read, {sl.Count} of {S.sleeperN} places found; the cover rocks' rule on all threads: {rocks:0} ms, {r.Count} groups of {allowed} allowed of {tried} tried");
        }

        static Vector2 Any(Land L, int k, int salt) { float a = H01(L.Seed, salt, k, 0, 1) * 2f * Mathf.PI, d = Mathf.Sqrt(H01(L.Seed, salt, k, 0, 2)) * Land12k.EdgeM; return L.Mid + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * d; }
        static double One(Land L, int n, int salt, System.Action<float, float> a) { var p = new Vector2[n]; for (int k = 0; k < n; k++) p[k] = Any(L, k, salt); for (int k = 0; k < 50; k++) a(p[k].x, p[k].y); return Ms(() => { for (int k = 0; k < n; k++) a(p[k].x, p[k].y); }) / n; }
        // the cheap rules of a stand-in rare row: on the land, dry, not steep, water not within waterM; the sums go the cheapest first
        static bool Cheap(Land L, float x, float z, float deg, float waterM) { var v = L.G.Valley; if (v.Tiers.Tier(x, z) == 0) return false; if (v.WaterLevel(x, z) > L.G.Height(x, z)) return false; return L.G.SlopeDeg(x, z) <= deg && !v.WaterWithin(x, z, waterM); }

        static void Point(Land L)
        {
            const int N = 2000; var g = L.G; var v = g.Valley; float f = 0f; int c = 0;
            double h = One(L, N, 1, (x, z) => f += g.Height(x, z)), sl = One(L, N, 2, (x, z) => f += g.SlopeDeg(x, z)), sub = One(L, N, 3, (x, z) => c += (int)v.Sub(x, z)), ti = One(L, N, 4, (x, z) => c += v.Tiers.Tier(x, z)), wl = One(L, N, 5, (x, z) => f += v.WaterLevel(x, z) > 0f ? 1f : 0f);
            double w4 = One(L, N, 6, (x, z) => { if (v.WaterWithin(x, z, 4f)) c++; }), w25 = One(L, N, 7, (x, z) => { if (v.WaterWithin(x, z, 25f)) c++; }), i4 = One(L, N, 8, (x, z) => f += g.Info(x, z, 4f).WaterDist), i29 = One(L, N, 9, (x, z) => f += g.Info(x, z, 29f).WaterDist), i64 = One(L, N, 10, (x, z) => f += g.Info(x, z, 64f).WaterDist), all = One(L, N, 11, (x, z) => { if (Cheap(L, x, z, 20f, 25f)) c++; });
            Say($"one point, one thread, {N} places over the whole land, microseconds: height {h * 1000:0.0}, slope {sl * 1000:0.0}, sub-biome {sub * 1000:0.0}, tier {ti * 1000:0.0}, water here {wl * 1000:0.0}, water within 4 m {w4 * 1000:0.0}, within 25 m {w25 * 1000:0.0}; the whole point call with water to 4 m {i4 * 1000:0.0}, to 29 m {i29 * 1000:0.0}, to 64 m {i64 * 1000:0.0}; a rare row's cheap rules, stopped at the first that fails {all * 1000:0.0} ({c + (f > 0 ? 0 : 1)})");
        }

        // the same two questions asked cheaply: the straight way's steepest 2 m step from the heights alone (today's also counts the metres near water, which no rule asks), stopped at the first over it; and water within a reach as yes or no
        static float WayFast(TerrainGen g, Vector3 a, Vector2 b, float stopOver)
        {
            float len = new Vector2(b.x - a.x, b.y - a.z).magnitude, worst = 0f; int n = Mathf.Max(1, Mathf.CeilToInt(len / 2f)); float h0 = g.Height(a.x, a.z);
            for (int i = 1; i <= n; i++) { float h = g.Height(Mathf.Lerp(a.x, b.x, i / (float)n), Mathf.Lerp(a.z, b.y, i / (float)n)); worst = Mathf.Max(worst, Mathf.Atan(Mathf.Abs(h - h0) / (len / n)) * Mathf.Rad2Deg); h0 = h; if (worst > stopOver) return worst; }
            return worst;
        }
        static void Fast(Land L)
        {
            var S = L.S; var g = L.G; var way = new List<double>(); var dry = new List<double>(); int wayOff = 0, dryOff = 0; for (int k = 0; k < RingN; k++)
            {
                var p = RingSpot(L, k); bool a = false, b = false; double w = Ms(() => a = WayFast(g, L.Crash, p, S.sleeperWayDeg) <= S.sleeperWayDeg), d = Ms(() => b = !g.Valley.WaterWithin(p.x, p.y, S.sleeperWaterM)); if (k >= 4) { way.Add(w); dry.Add(d); }
                if (a != (CrashWatchSleepers.Way(g, L.Crash, new Vector3(p.x, 0f, p.y), out _) <= S.sleeperWayDeg)) wayOff++; if (b != (g.Info(p.x, p.y, S.sleeperWaterM + 4f).WaterDist > S.sleeperWaterM)) dryOff++;
            }
            Say($"the same questions asked cheaply, one thread, all {RingN} spots of the ring: the straight way from the heights alone {Spread(way)}, another answer than today's on {wayOff} spots; water within {S.sleeperWaterM:0} m as yes or no {Spread(dry)}, another answer on {dryOff}");
        }
        static void Exact(Land L)
        {
            var S = L.S; var g = L.G; var rays = new List<double>(); var stop = new List<double>(); var dry = new List<double>(); var seen = new List<double>(); var way = new List<double>(); var whole = new List<double>(); var far = new List<double>();
            for (int k = 0; k < 120; k++)
            {
                var p = RingSpot(L, k); double r = Ms(() => CrashWatchSleepers.Steepest(g, p.x, p.y, S.sleeperRayM)), d = Ms(() => g.Info(p.x, p.y, S.sleeperWaterM + 4f)), s = Ms(() => CrashWatchRocks.LandSeen(g, L.Eye, p.x, p.y)), w = Ms(() => CrashWatchSleepers.Way(g, L.Crash, new Vector3(p.x, 0f, p.y), out _));
                if (k < 4) continue; rays.Add(r); dry.Add(d); seen.Add(s); way.Add(w); whole.Add(r + d + s + w); stop.Add(Ms(() => CrashWatchSleepers.Steepest(g, p.x, p.y, S.sleeperRayM, S.sleeperRayDeg)));
                var q = Any(L, k, 20); far.Add(Ms(() => CrashWatchSleepers.Steepest(g, q.x, q.y, S.sleeperRayM)));
            }
            Say($"one exact check, one thread, {rays.Count} spots of the ring: whole {Spread(whole)}. Its parts: 36 rays {Spread(rays)}; the same stopped at the first steep step {Spread(stop)}; water {Spread(dry)}; the Watcher's sight {Spread(seen)}; the straight way {Spread(way)}. The 36 rays anywhere on the land {Spread(far)}");
        }

        static void Items(Land L)
        {
            var table = Resources.Load<ItemTable>("ItemTable"); var hidden = new HashSet<string> { "boughs" }; /* CampSettings.hideItemIds, as the game */ var land = new ValleyLandFacts(L.G); var placer = new ItemPlacer(table, land, L.Seed) { Hidden = hidden }; placer.CellOf(L.Crash.x, L.Crash.z, out int cx, out int cz);
            var row = new List<double>(); int things = 0; for (int z = -5; z < 5; z++) for (int x = -5; x < 5; x++) { int a = x, b = z; row.Add(Ms(() => things += placer.Cell(cx + a, cz + b).Count)); } var rowAt = row.ToArray();
            var first = new List<string>(); foreach (var q in table.rows) first.Add(q.id); var cost = new List<(string id, double ms, int n)>(); int slow = 0; for (int i = 1; i < 100; i++) if (rowAt[i] > rowAt[slow]) slow = i;
            foreach (var id in new HashSet<string>(first)) { if (hidden.Contains(id)) continue; var only = new HashSet<string>(first); only.Remove(id); var one = new ItemPlacer(table, new ValleyLandFacts(L.G), L.Seed) { Hidden = only }; int n = 0; double ms = Ms(() => { for (int z = -5; z < 5; z++) for (int x = -5; x < 5; x++) n += one.Cell(cx + x, cz + z).Count; }); cost.Add((id, ms, n)); }
            cost.Sort((p, q) => q.ms.CompareTo(p.ms)); string by = ""; for (int i = 0; i < Mathf.Min(6, cost.Count); i++) by += $" {cost[i].id} {cost[i].ms / 100.0:0.00} ms ({cost[i].n} things);"; double alone = Ms(() => new ItemPlacer(table, new ValleyLandFacts(L.G), L.Seed) { Hidden = hidden }.Cell(cx - 5 + slow % 10, cz - 5 + slow / 10));
            Say($"those 100 cells by kind, each kind alone on a fresh placer, ms a cell on the mean, the dearest first:{by} the slowest cell was number {slow + 1} in the order, {rowAt[slow]:0} ms; made alone and first {alone:0} ms");
            var lone = new List<double>(); int there = 0; for (int k = 0; k < 40; k++) { var p = Any(L, k, 30); placer.CellOf(p.x, p.y, out int x, out int z); lone.Add(Ms(() => there += placer.Cell(x, z).Count)); }
            Say($"one cell of items (64 m, all rows, one thread; hidden rows: {string.Join(", ", hidden)}): the 100 cells round the crash, in the dead forest, in order: {Spread(row)}, {things} things; 40 lone cells anywhere, each with its neighbours' spots to work out: {Spread(lone)}, {there} things");
        }

        const int RingN = 256;
        static Vector2 RingSpot(Land L, int k) { var m = L.S.sleeperRingM; float a = H01(L.Seed, 40, k, 0, 1) * 2f * Mathf.PI, d = Mathf.Sqrt(Mathf.Lerp(m.x * m.x, m.y * m.y, H01(L.Seed, 40, k, 0, 2))); return new Vector2(L.Crash.x + Mathf.Cos(a) * d, L.Crash.z + Mathf.Sin(a) * d); }
        // the sleepers' row of the page: 256 spots of the ring by rank, the cheap rules, the exact check only on a spot whose turn it is, the first three that fit; the wishes dropped one by one
        static void Ring(Land L, bool cheaply)
        {
            var S = L.S; var g = L.G; int cheap = 0, dry = 0, flat = 0, seen = 0, easy = 0, land = 0, all = 0; var order = new int[RingN]; for (int k = 0; k < RingN; k++) order[k] = k; System.Array.Sort(order, (a, b) => H01(L.Seed, 40, a, 0, 3).CompareTo(H01(L.Seed, 40, b, 0, 3)));
            bool Near(Vector2 p, out bool dryHere) { dryHere = g.Valley.WaterLevel(p.x, p.y) <= g.Height(p.x, p.y); return dryHere && g.SlopeDeg(p.x, p.y) <= S.sleeperRayDeg; }
            if (!cheaply) for (int k = 0; k < RingN; k++) // every spot, every rule: what each lets through by itself
            {
                var p = RingSpot(L, k); bool c = Near(p, out bool d0), d = g.Info(p.x, p.y, S.sleeperWaterM + 4f).WaterDist > S.sleeperWaterM, f = CrashWatchSleepers.Steepest(g, p.x, p.y, S.sleeperRayM, S.sleeperRayDeg) <= S.sleeperRayDeg, s = CrashWatchRocks.LandSeen(g, L.Eye, p.x, p.y); if (d0) land++; if (c) cheap++; if (d) dry++; if (f) flat++; if (s) seen++;
                if (c && d && f && s) { all++; if (CrashWatchSleepers.Way(g, L.Crash, new Vector3(p.x, 0f, p.y), out _) <= S.sleeperWayDeg) easy++; }
            }
            int cheaps = 0, checks = 0, ways = 0; var won = new List<Vector2>(); string dropped = "none"; double ms = Ms(() =>
            {
                var state = new sbyte[RingN]; var way = new float[RingN]; for (int k = 0; k < RingN; k++) way[k] = -1f; var c0 = new Vector2(L.Crash.x, L.Crash.z);
                for (int wish = 0; wish < 3 && won.Count < S.sleeperN; wish++)
                {
                    if (wish > 0) dropped = wish == 1 ? "the straight way" : "the straight way and the direction"; won.Clear();
                    foreach (int k in order)
                    {
                        if (won.Count >= S.sleeperN) break; if (state[k] < 0) continue; var p = RingSpot(L, k); bool no = (p - c0).magnitude < S.sleeperApartM; foreach (var w in won) if ((p - w).magnitude < S.sleeperApartM || wish < 2 && Vector2.Angle(p - c0, w - c0) < S.sleeperTurnDeg) no = true; if (no) continue;
                        if (state[k] == 0) { cheaps++; if (!Near(p, out _)) { state[k] = -1; continue; } checks++; state[k] = (sbyte)((cheaply ? !g.Valley.WaterWithin(p.x, p.y, S.sleeperWaterM) : g.Info(p.x, p.y, S.sleeperWaterM + 4f).WaterDist > S.sleeperWaterM) && CrashWatchSleepers.Steepest(g, p.x, p.y, S.sleeperRayM, S.sleeperRayDeg) <= S.sleeperRayDeg && CrashWatchRocks.LandSeen(g, L.Eye, p.x, p.y) ? 1 : -1); if (state[k] < 0) continue; }
                        if (wish == 0) { if (way[k] < 0f) { ways++; way[k] = cheaply ? WayFast(g, L.Crash, p, S.sleeperWayDeg) : CrashWatchSleepers.Way(g, L.Crash, new Vector3(p.x, 0f, p.y), out _); } if (way[k] > S.sleeperWayDeg) continue; }
                        won.Add(p);
                    }
                }
            });
            if (!cheaply) Say($"the sleepers' rule on the row's {RingN} spots of the ring ({S.sleeperRingM.x:0} to {S.sleeperRingM.y:0} m): dry at the spot {land}, and not steep there {cheap}; by itself: no water within {S.sleeperWaterM:0} m {dry}, nothing over {S.sleeperRayDeg:0} degrees within {S.sleeperRayM:0} m {flat}, seen by the Watcher {seen}; EVERY must {all} = 1 in {(all > 0 ? (float)RingN / all : 0f):0.0}; of those with a straight way of {S.sleeperWayDeg:0} degrees or less {easy}");
            string at = ""; foreach (var w in won) at += $" ({w.x:0}, {w.y:0})"; Say($"the row's choice on ONE thread{(cheaply ? ", asked cheaply" : "")}: {won.Count} of {S.sleeperN} placed in {ms:0.0} ms, wishes dropped: {dropped}; {cheaps} spots read by the cheap rules, {checks} exact checks, {ways} straight ways; the places:{at}");
        }

        // the whole world's list of rare things: 12 rows alike, 4 spots a row in each 600 m district, 25 taken of each, 300 m from its own kind, the 36 rays on whoever's turn it is
        const int Rows = 12, Per = 4, Count = 25; const float DistrictM = 600f, ApartM = 300f;
        struct Spot { public Vector2 At; public float Rank; public bool Ok; }
        static void World(Land L)
        {
            string a = null, b = null, c = null; double one = 0, many = 0, again = 0; WorldList(L, false, out a, out one); WorldList(L, true, out b, out many); WorldList(L, false, out c, out again); string[] A = a.Split('|'), B = b.Split('|');
            Say($"the whole world's rare list, {Rows} rows of {Count}: ONE thread {one:0} ms, again {again:0} ms; ALL threads {many:0} ms ({one / System.Math.Max(0.001, many):0.0} times); {(A[0] == B[0] && c.Split('|')[0] == A[0] ? "the same places" : "NOT THE SAME PLACES")}. One thread: {A[1]}. All: {B[1]}");
        }
        static void WorldList(Land L, bool many, out string said, out double ms)
        {
            uint h = 2166136261u; int spots = 0, pass = 0, taken = 0, checks = 0; double cheapMs = 0, exactMs = 0; var lo = L.Mid - Vector2.one * Land12k.EdgeM; int n = Mathf.CeilToInt(2f * Land12k.EdgeM / DistrictM);
            ms = Ms(() =>
            {
                var all = new Spot[Rows][]; cheapMs = Ms(() =>
                {
                    for (int r = 0; r < Rows; r++)
                    {
                        var list = new List<Spot>(); for (int z = 0; z < n; z++) for (int x = 0; x < n; x++) for (int k = 0; k < Per; k++) { int id = z * n + x; var p = lo + new Vector2(x + H01(L.Seed, 100 + r, id, k, 1), z + H01(L.Seed, 100 + r, id, k, 2)) * DistrictM; if ((p - L.Mid).magnitude <= Land12k.EdgeM) list.Add(new Spot { At = p, Rank = H01(L.Seed, 100 + r, id, k, 3) }); }
                        all[r] = list.ToArray(); spots += list.Count;
                    }
                    for (int r = 0; r < Rows; r++) { var s = all[r]; Each(many, s.Length, k => s[k].Ok = Cheap(L, s[k].At.x, s[k].At.y, 20f, 25f)); }
                });
                exactMs = Ms(() =>
                {
                    for (int r = 0; r < Rows; r++)
                    {
                        var s = System.Array.FindAll(all[r], q => q.Ok); System.Array.Sort(s, (x, y) => y.Rank.CompareTo(x.Rank)); pass += s.Length; var won = new List<Vector2>(); int block = many ? 2 * System.Environment.ProcessorCount : 1; var fits = new bool[block];
                        for (int from = 0; from < s.Length && won.Count < Count; from += block) // on many threads a block is checked ahead of its turn; the taking keeps the order of rank, so the places are the same
                        {
                            int m = Mathf.Min(block, s.Length - from), f0 = from; bool Free(Vector2 p) { foreach (var w in won) if ((w - p).sqrMagnitude < ApartM * ApartM) return false; return true; }
                            var ask = new bool[m]; for (int k = 0; k < m; k++) if (ask[k] = Free(s[from + k].At)) checks++;
                            Each(many, m, k => fits[k] = ask[k] && CrashWatchSleepers.Steepest(L.G, s[f0 + k].At.x, s[f0 + k].At.y, 25f, 20f) <= 20f);
                            for (int k = 0; k < m && won.Count < Count; k++) if (fits[k] && Free(s[from + k].At)) { var p = s[from + k].At; won.Add(p); h = unchecked((h ^ (uint)Mathf.RoundToInt(p.x * 100f)) * 16777619u); h = unchecked((h ^ (uint)Mathf.RoundToInt(p.y * 100f)) * 16777619u); }
                        }
                        taken += won.Count;
                    }
                });
            });
            said = $"{h:x8} {taken}|{spots} spots, {pass} pass the cheap rules in {cheapMs:0} ms ({cheapMs / Rows:0.0} a row); {taken} of {Rows * Count} taken after {checks} exact checks in {exactMs:0} ms";
        }
    }
}
