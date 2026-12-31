using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.CrashWatch.EditorTools;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Place.EditorTools
{
    // PLACE-1 step 1: places.csv worked out over many seeds on both lands, beside today's sleepers, every place judged again with today's own questions.
    //   -batchmode -nographics -executeMethod GE.Survival.Place.EditorTools.PlaceCheck.RunAndQuit [-pcSeeds=1-40] [-pcLand=both|12|old] [-pcTag=x] [-pcForest: the 12 km land with its forest where the land's own rule puts it (FOREST-GEO-1); without it the rows that ask for forest are left out] [-pcWhy: for each row with a key, what its spots fail on, and how many would fit with other reaches of the steepness question]  ->  reports/office/place-1/check_<tag>.txt
    // RED (exit 1): a broken must, a row whose key count is not reached, another place the second time, a refused row, another answer than today's to the same question. Fewer than count, or than today: listed, not red.
    // The Watcher's eye is the stand-in of CwStartPlaces and PlaceMeasure, the same for both sides.
    public static class PlaceCheck
    {
        static readonly List<string> lines = new List<string>(); static int red; static bool forest;
        static void Say(string s) { lines.Add(s); Debug.Log("PLACE-1 check " + s); }
        static void Red(string s) { red++; Say("RED " + s); }
        static double Ms(System.Action a) { var sw = System.Diagnostics.Stopwatch.StartNew(); a(); return sw.Elapsed.TotalMilliseconds; }

        sealed class Sum { public string Land; public int Seeds, Today, New, Fewer, Asked, WaterShort, WaterExact, WaterFar, Flat, Way; public double TodayMs, NewMs, TodayMost, NewMost; public readonly SortedDictionary<string, int> Dropped = new SortedDictionary<string, int>(), Got = new SortedDictionary<string, int>(); }

        public static void RunAndQuit()
        {
            int a = 1, b = 40; string land = "both", tag = "office"; forest = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-pcForest") >= 0; sayWhy = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-pcWhy") >= 0;
            foreach (var x in System.Environment.GetCommandLineArgs()) { if (x.StartsWith("-pcTag=")) tag = x.Substring(7); if (x.StartsWith("-pcLand=")) land = x.Substring(8); if (x.StartsWith("-pcSeeds=")) { var q = x.Substring(9).Split('-'); a = int.Parse(q[0]); b = int.Parse(q[q.Length - 1]); } }
            try
            {
                var faults = new List<string>(); var t = TableReader.Get("places"); var rules = PlaceRule.All(t, faults); if (t.Refused) Red("places.csv is refused: " + string.Join("; ", t.Faults)); foreach (var f in faults) Red(f);
                if (!forest) rules.RemoveAll(r => r.Ground.Length > 0);
                else { land = "12"; var on = typeof(TerrainGen).Assembly.GetType("GE.Survival.Terrain.LandGeo")?.GetField("On"); if (on == null || typeof(TerrainGen).GetMethod("InForest") == null) throw new System.Exception("this code has no forest by the land's rule"); on.SetValue(null, true); }
                Say($"=== seeds {a} to {b}; rows: {string.Join(", ", rules.ConvertAll(r => r.Id))}");
                foreach (bool on in new[] { true, false }) if (land == "both" || on == (land == "12")) OneLand(on, a, b, rules);
            }
            catch (System.Exception e) { Red("STOPPED: " + e.Message); Debug.LogException(e); }
            Say(red == 0 ? "=== PASS" : $"=== {red} RED");
            string dir = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/office/place-1")); File.WriteAllText(Path.Combine(dir, $"check_{tag}.txt"), string.Join("\n", lines) + "\n"); EditorApplication.Exit(red == 0 ? 0 : 1);
        }

        static void OneLand(bool on12, int a, int b, List<PlaceRule> rules)
        {
            var S = Resources.Load<CrashWatchSettings>("CrashWatch/CrashWatchSettings"); CrashLayout.ReadSheet(); var t = CwLayerSheets.LandSet(on12); t.shape.valley.deadForest = forest; var byRow = new SortedDictionary<string, List<int>>(); var sum = new Sum { Land = on12 ? "12 km land" : "today's land" }; Say($"--- the {sum.Land}");
            var keep = new List<(int seed, string first)>();
            for (int seed = a; seed <= b; seed++)
            {
                var w = Make(t, S, on12, seed, out var crash, out var eye); var g = w.Land; sum.Seeds++;
                var today = new List<Vector2>(); var avoid = new List<Vector3> { crash }; var reads = new CrashWatchSleepers.Reads(); // today's search, as the game runs it: all threads
                double tm = Ms(() => { for (int i = 0; i < S.sleeperN; i++) { var s = CrashWatchSleepers.Place(S, g, crash, eye, S.sleeperUseList && !on12, seed, avoid, reads); if (!s.Ok) break; avoid.Add(s.At); today.Add(new Vector2(s.At.x, s.At.z)); } });
                string all = "";
                foreach (var r in rules)
                {
                    Placed p = null; string why = null; double nm = Ms(() => p = w.Place(r, out why)); if (p == null) { Red($"seed {seed}: {why}"); continue; }
                    all += Key(p); for (int i = 0; i < p.At.Count; i++) Judge(w, r, p, i, seed, crash, eye); if (p.KeyShort) Red($"seed {seed} {r.Id}: {p.At.Count} placed, {r.Key} must exist"); if (sayWhy && r.Key > 0) Why(w, r, p, seed);
                    if (!byRow.TryGetValue(r.Id, out var got)) byRow[r.Id] = got = new List<int>(); got.Add(p.At.Count); if (forest && w.Points.TryGetValue("first_crash", out var home)) foreach (var q in p.At) Say($"   {r.Id} {(q - home).magnitude:0} m from the wreck, game x z {q.x:0} {q.y:0}; steepest 1 m step within 3 m {CrashWatchSleepers.Steepest(g, q.x, q.y, 3f):0}, 6 m {CrashWatchSleepers.Steepest(g, q.x, q.y, 6f):0}, 12 m {CrashWatchSleepers.Steepest(g, q.x, q.y, 12f):0} degrees; mean over 40 m {MeanDeg(g, q):0}");
                    if (r.Id != "sleeper_first") { Say($"seed {seed} {r.Id}: {p.At.Count} of {p.Wanted}{(p.Outside > 0 ? $", {p.Outside} outside its ground" : "")}, dropped: {(p.Dropped.Count == 0 ? "none" : string.Join(" ", p.Dropped))}, {nm:0} ms"); continue; }
                    sum.Today += today.Count; sum.New += p.At.Count; if (p.At.Count < today.Count) sum.Fewer++; sum.TodayMs += tm; sum.NewMs += nm; sum.TodayMost = System.Math.Max(sum.TodayMost, tm); sum.NewMost = System.Math.Max(sum.NewMost, nm);
                    string d = p.Dropped.Count == 0 ? "none" : string.Join(" ", p.Dropped); Add(sum.Dropped, d); Add(sum.Got, p.At.Count.ToString()); var c = new Vector2(crash.x, crash.z);
                    Say($"seed {seed}: today {today.Count} in {tm:0} ms:{Facts(w, S, crash, eye, today)} | new {p.At.Count} in {nm:0} ms, dropped: {d}:{Facts(w, S, crash, eye, p.At)}{(p.At.Count < today.Count ? " | FEWER THAN TODAY" : "")}");
                    Same(w, r, S, seed, crash, sum);
                }
                keep.Add((seed, all));
            }
            for (int i = keep.Count - 1; i >= 0; i -= Mathf.Max(1, keep.Count / 8)) // some seeds again from nothing, the last first, the rows the other way round
            {
                var w = Make(t, S, on12, keep[i].seed, out _, out _); var parts = new List<string>(); for (int q = rules.Count - 1; q >= 0; q--) parts.Insert(0, Key(w.Place(rules[q], out _)));
                if (string.Concat(parts) != keep[i].first) Red($"seed {keep[i].seed}: other places the second time"); else Say($"seed {keep[i].seed} again, made anew: the same places");
            }
            foreach (var x in byRow) { x.Value.Sort(); Say($"=== {x.Key}: places a seed, least {x.Value[0]}, middle {x.Value[x.Value.Count / 2]}, most {x.Value[x.Value.Count - 1]}"); }
            Say($"=== the {sum.Land}, {sum.Seeds} seeds: today {sum.Today} places, new {sum.New}; new fewer than today on {sum.Fewer} seeds; how many a seed got: {Many(sum.Got)}; wishes dropped: {Many(sum.Dropped)}; time today {sum.TodayMs / System.Math.Max(1, sum.Seeds):0} ms on the mean, most {sum.TodayMost:0} (all threads); new {sum.NewMs / System.Math.Max(1, sum.Seeds):0}, most {sum.NewMost:0} (one thread)");
            Say($"=== the same question asked today's way and the new way on {sum.Asked} spots: water another answer on {sum.WaterExact} (by the short question alone it would be {sum.WaterShort}; today's own question overlooks water that the same question asked to 64 m finds on {sum.WaterFar}); steepness {sum.Flat}; the straight way {sum.Way}");
        }
        static void Add(SortedDictionary<string, int> d, string k) { d.TryGetValue(k, out int n); d[k] = n + 1; }
        static string Many(SortedDictionary<string, int> d) { var l = new List<string>(); foreach (var k in d) l.Add($"{k.Key}: {k.Value} seeds"); return string.Join(", ", l); }
        static string Key(Placed p) { var s = p.Rule.Id; foreach (var q in p.At) s += FormattableString(q); return s; }
        static string FormattableString(Vector2 q) => $"|{System.BitConverter.ToInt32(System.BitConverter.GetBytes(q.x), 0):x8}{System.BitConverter.ToInt32(System.BitConverter.GetBytes(q.y), 0):x8}"; // bit for bit

        internal static PlaceWorld Make(TerrainSettings t, CrashWatchSettings S, bool on12, int seed, out Vector3 crash, out Vector3 eye)
        {
            crash = eye = default; var g = t.GameLand(seed); var site = CwLayerSheets.At(t, seed); g.Stamps = new LandStamps(); var l = CrashLayout.Make(g, site, CrashLayout.WindTowardDeg(g, site)); var at = l.Ok ? new Vector2(l.Stand.x, l.Stand.y) : new Vector2(site.x, site.z);
            crash = new Vector3(at.x, g.Height(at.x, at.y), at.y); eye = PlaceMeasure.EyeOf(g, crash, S.searchRadiusM, on12); return PlaceShadow.World(seed, g, crash, eye);
        }

        // every must of the row, asked with today's own code
        static void Judge(PlaceWorld w, PlaceRule r, Placed p, int i, int seed, Vector3 crash, Vector3 eye)
        {
            var g = w.Land; var q = p.At[i]; string bad = ""; float d = float.MaxValue; bool ring = false; foreach (var from in From(w, r)) { float e = (q - from).magnitude; d = Mathf.Min(d, e); ring |= e >= r.FromMinM - 0.1f && e <= (i >= p.At.Count - p.Outside ? r.BeyondM : r.FromMaxM) + 0.1f; } if (!ring) bad += $" {d:0} m from the nearest {r.From};"; if (r.ClearM > 0f) foreach (var u in r.Above) foreach (var o in w.Place(u, out _).At) if ((o - q).magnitude < r.ClearM) bad += $" {(o - q).magnitude:0} m from a {u.Id};";
            if (i >= p.At.Count - p.Outside) { if (g.Valley.Tiers.Way(q.x, q.y) != 1) bad += " not reached on foot;"; Say($"seed {seed} {r.Id} place {i + 1}: OUTSIDE its ground, {d:0} m from {r.From}, {EdgeOf(w, r, q)}, {g.Valley.Tiers.Walk(q.x, q.y):0} m to walk from home"); }
            float st = CrashWatchSleepers.Steepest(g, q.x, q.y, r.SlopeReachM), step = r.SlopeMeanM > 0f ? r.StepDeg > 0f ? r.StepDeg : 90f : r.SlopeDeg; if (r.SlopeMeanM > 0f && LandAsk.MeanDeg(g, q.x, q.y, r.SlopeMeanM) > r.SlopeDeg) bad += $" {LandAsk.MeanDeg(g, q.x, q.y, r.SlopeMeanM):0.0} degrees on the mean;"; if (st > step) bad += $" {st:0.0} degrees;"; float wd = g.Info(q.x, q.y, r.WaterM + 4f).WaterDist; if (wd <= r.WaterM) bad += $" water at {wd:0.0} m;";
            if (r.SeenBy == "watcher" && !CrashWatchRocks.LandSeen(g, eye, q.x, q.y)) bad += " not seen;"; for (int k = 0; k < i; k++) if ((p.At[k] - q).magnitude < r.ApartM) bad += $" {(p.At[k] - q).magnitude:0} m from place {k + 1};";
            if (bad.Length > 0) Red($"seed {seed} {r.Id} place {i + 1} breaks a must:{bad}");
        }
        static string EdgeOf(PlaceWorld w, PlaceRule r, Vector2 q) { if (!w.Grounds.TryGetValue(r.Ground, out var on)) return ""; if (on(q.x, q.y)) return "yet on such ground"; for (float m = 10f; m <= 1500f; m += 10f) for (int a = 0; a < 72; a++) { float rad = a * 5f * Mathf.Deg2Rad; if (on(q.x + Mathf.Sin(rad) * m, q.y + Mathf.Cos(rad) * m)) return $"about {m:0} m from the nearest {r.Ground}"; } return $"no {r.Ground} within 1500 m"; }
        // for a row that must exist: of 4,096 spots of its ring, what they fail on (in this order), and how many of the rest pass the steepness at each reach; "fit" = how many of those stand far enough apart
        static bool sayWhy;
        static void Why(PlaceWorld w, PlaceRule r, Placed p, int seed)
        {
            var g = w.Land; var from = From(w, r); if (from.Count == 0) return; System.Func<float, float, bool> ground = null; if (r.Ground.Length > 0) w.Grounds.TryGetValue(r.Ground, out ground); var off = new List<Vector2>(); if (r.ClearM > 0f) foreach (var u in r.Above) off.AddRange(w.Place(u, out _).At);
            int noGround = 0, near = 0, wet = 0; var left = new List<Vector2>(); var leftK = new List<(int, Vector2)>(); for (int k = 0; k < 4096; k++)
            {
                var q = PlaceChooser.Spot(r, seed, from, k); if (ground != null && !ground(q.x, q.y)) { noGround++; continue; } if (off.Exists(o => (o - q).magnitude < r.ClearM)) { near++; continue; }
                if (g.WaterLevel(q.x, q.y) > g.Height(q.x, q.y) || !LandAsk.Dry(g, q.x, q.y, r.WaterM)) { wet++; continue; } left.Add(q); leftK.Add((k, q));
            }
            Spares(w, r, p, seed, leftK); string t = ""; foreach (float reach in new[] { 2f, 4f, 6f, 8f, 12f }) { var won = new List<Vector2>(); int n = 0; foreach (var q in left) if (g.SlopeDeg(q.x, q.y) <= r.SlopeDeg && LandAsk.Flat(g, q.x, q.y, reach, r.SlopeDeg)) { n++; if (!won.Exists(o => (o - q).magnitude < r.ApartM)) won.Add(q); } t += $" {reach:0} m: {n} (fit {won.Count}),"; }
            { // the Level Designer's own question (tools/level/ld_gen8/forest_marks.py): the slope between the two neighbour cells of the net (9.8 m each way), then the mean over 40 m (5 x 5 cells); and the same with a level foot of 2 m under the thing
                var won = new List<Vector2>(); var wonFoot = new List<Vector2>(); int n = 0, m = 0; var worst = new List<float>(); foreach (var q in left)
                { if (MeanDeg(g, q) > r.SlopeDeg) continue; n++; worst.Add(CrashWatchSleepers.Steepest(g, q.x, q.y, 6f)); if (!won.Exists(o => (o - q).magnitude < r.ApartM)) won.Add(q); if (g.SlopeDeg(q.x, q.y) > r.SlopeDeg || !LandAsk.Flat(g, q.x, q.y, 2f, r.SlopeDeg)) continue; m++; if (!wonFoot.Exists(o => (o - q).magnitude < r.ApartM)) wonFoot.Add(q); }
                worst.Sort(); t = t.TrimEnd(',') + $"; mean over 40 m as the Level Designer measures it: {n} (fit {won.Count}), with a level foot of 2 m too: {m} (fit {wonFoot.Count}); the steepest 1 m step within 6 m on his spots: half under {(n > 0 ? worst[n / 2] : 0f):0} degrees, the worst {(n > 0 ? worst[n - 1] : 0f):0};";
            }
            Say($"seed {seed} {r.Id} why: {p.At.Count} placed, key {r.Key}; of 4096 spots {noGround} not on its ground, {near} too near another kind, {wet} at water, {left.Count} left; of these no step over {r.SlopeDeg:0} degrees within{t.TrimEnd(',', ';')}; the row asks {r.SlopeReachM:0} m and {r.Tries} spots");
        }
        static float MeanDeg(TerrainGen g, Vector2 q) => LandAsk.MeanDeg(g, q.x, q.y, 40f);
        // how often an emptied one can come back elsewhere before the list has to start again: as many stand as wanted, the oldest goes, its next place is apart_m from all that stand and from its old one. And how many fit side by side
        static string Spare(PlaceRule r, List<Vector2> good, int want)
        {
            var side = new List<Vector2>(); foreach (var q in good) if (!side.Exists(o => (o - q).magnitude < r.ApartM)) side.Add(q);
            var stand = new List<Vector2>(); int turns = 0; foreach (var q in good) { if (stand.Exists(o => (o - q).magnitude < r.ApartM)) continue; if (stand.Count >= want) { stand.RemoveAt(0); turns++; } stand.Add(q); }
            return $"{good.Count} good, {side.Count} side by side, {turns} times elsewhere{(turns < 3 * want ? " SHORT" : "")}";
        }
        static void Spares(PlaceWorld w, PlaceRule r, Placed p, int seed, List<(int k, Vector2 at)> left)
        {
            var g = w.Land; List<Vector2> Mine(int most) { var l = new List<Vector2>(); foreach (var q in left) if (q.k < most && g.SlopeDeg(q.at.x, q.at.y) <= r.SlopeDeg && LandAsk.Flat(g, q.at.x, q.at.y, r.SlopeReachM, r.SlopeDeg)) l.Add(q.at); return l; }
            List<Vector2> His(int most) { var l = new List<Vector2>(); foreach (var q in left) if (q.k < most && MeanDeg(g, q.at) <= r.SlopeDeg) l.Add(q.at); return l; }
            Say($"seed {seed} {r.Id} spare: {p.Wanted} wanted, {3 * p.Wanted} spare asked; the row's slope, {r.Tries} spots: {Spare(r, Mine(r.Tries), p.Wanted)}; 4096 spots: {Spare(r, Mine(4096), p.Wanted)}; the Level Designer's slope, {r.Tries} spots: {Spare(r, His(r.Tries), p.Wanted)}; 4096 spots: {Spare(r, His(4096), p.Wanted)}");
        }
        static List<Vector2> From(PlaceWorld w, PlaceRule r) => w.Points.TryGetValue(r.From, out var p) ? new List<Vector2> { p } : w.Place(r.Above.Find(q => q.Id == r.From), out _).At;
        static string Reaches(TerrainGen g, Vector2 p) { string s = "asked to"; foreach (float q in new[] { 5f, 10f, 20f, 25f, 27f, 29f, 33f, 40f, 64f }) { float d = g.Info(p.x, p.y, q).WaterDist; s += $" {q:0} m: {(d >= q ? "none" : d.ToString("0.0"))},"; } return s.TrimEnd(','); }
        static string Facts(PlaceWorld w, CrashWatchSettings S, Vector3 crash, Vector3 eye, List<Vector2> at)
        {
            string s = ""; var g = w.Land; foreach (var q in at) { float wd = g.Info(q.x, q.y, 64f).WaterDist; s += $" [{(q - new Vector2(crash.x, crash.z)).magnitude:0} m, {CrashWatchSleepers.Steepest(g, q.x, q.y, S.sleeperRayM):0} deg, water {(wd >= 64f ? "64+" : wd.ToString("0"))} m, way {CrashWatchSleepers.Way(g, crash, new Vector3(q.x, 0f, q.y), out _):0} deg{(CrashWatchRocks.LandSeen(g, eye, q.x, q.y) ? "" : ", NOT SEEN")}]"; }
            return s;
        }
        // the row's own spots: today's question and the new one must give the same answer
        static void Same(PlaceWorld w, PlaceRule r, CrashWatchSettings S, int seed, Vector3 crash, Sum sum)
        {
            var g = w.Land; var from = w.Points[r.From]; for (int k = 0; k < r.Tries; k++)
            {
                var p = PlaceChooser.Spot(r, seed, from, k); sum.Asked++; float m = r.WaterM, wd = g.Info(p.x, p.y, m + 4f).WaterDist; bool dry = wd > m;
                if (g.Valley != null && !g.Valley.WaterWithin(p.x, p.y, m) != dry) { sum.WaterShort++; Say($"seed {seed} spot {k}: the short question says {(dry ? "water" : "no water")} within {m:0} m, today's distance to it is {wd:0.00} m; {Reaches(g, p)}"); }
                if (dry) { float far = g.Info(p.x, p.y, 64f).WaterDist; if (far <= m) { sum.WaterFar++; Say($"seed {seed} spot {k}: today's own question (asked to {m + 4f:0} m) finds no water within {m:0} m, the same question asked to 64 m finds it at {far:0.00} m; {Reaches(g, p)}"); } }
                if (LandAsk.Dry(g, p.x, p.y, m) != dry) { sum.WaterExact++; Red($"seed {seed} spot {k}: water, another answer than today's ({wd:0.00} m)"); }
                if (LandAsk.Flat(g, p.x, p.y, r.SlopeReachM, r.SlopeDeg) != (CrashWatchSleepers.Steepest(g, p.x, p.y, r.SlopeReachM) <= r.SlopeDeg)) { sum.Flat++; Red($"seed {seed} spot {k}: steepness, another answer than today's"); }
                if (k % 4 == 0 && (LandAsk.WayDeg(g, from, p, S.sleeperWayDeg) <= S.sleeperWayDeg) != (CrashWatchSleepers.Way(g, crash, new Vector3(p.x, 0f, p.y), out _) <= S.sleeperWayDeg)) { sum.Way++; Red($"seed {seed} spot {k}: the straight way, another answer than today's"); }
            }
        }
    }
}
