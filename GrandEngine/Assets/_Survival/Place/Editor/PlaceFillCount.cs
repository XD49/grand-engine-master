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
    // PLACE-4: what the fill gives before any tuning: how many of each kind, what lies near his wake place, what it costs, and that the way he walks changes nothing. No scene, no save.
    //   -batchmode -nographics -executeMethod GE.Survival.Place.EditorTools.PlaceFillCount.RunAndQuit -pfOut <file> [-pfSeeds=1,2,4,7,19,20]
    public static class PlaceFillCount
    {
        static string file; static int red; const float PageM = 512f, NearM = 300f, WreckM = 60f;
        static void Say(string s) { Debug.Log("PLACE-4 " + s); File.AppendAllText(file, s + "\n"); }
        static double Ms(System.Action a) { var sw = System.Diagnostics.Stopwatch.StartNew(); a(); return sw.Elapsed.TotalMilliseconds; }
        public static void RunAndQuit()
        {
            var a = System.Environment.GetCommandLineArgs(); file = Path.GetFullPath(a[System.Array.IndexOf(a, "-pfOut") + 1]); File.Delete(file); var seeds = new List<int> { 1, 2, 4, 7, 19, 20 }; foreach (var x in a) if (x.StartsWith("-pfSeeds=")) { seeds.Clear(); foreach (var q in x.Substring(9).Split(',')) seeds.Add(int.Parse(q)); }
            var sheet = TableReader.Get("places_fill"); if (sheet.Refused) { Red("places_fill.csv is refused, nothing counted: " + string.Join("; ", sheet.Faults)); seeds.Clear(); }
            try { foreach (int s in seeds) Seed(s, s == seeds[0]); } catch (System.Exception e) { red++; Say("RED STOPPED " + e); }
            Say(red == 0 ? "=== COUNTED" : $"=== {red} RED"); EditorApplication.Exit(red == 0 ? 0 : 1);
        }
        static void Red(string s) { red++; Say("RED " + s); }
        static void Seed(int seed, bool deep)
        {
            LandGeo.On = true; var S = Resources.Load<CrashWatchSettings>("CrashWatch/CrashWatchSettings"); CrashLayout.ReadSheet(); var t = CwLayerSheets.LandSet(true); t.shape.valley.deadForest = true;
            var w = PlaceCheck.Make(t, S, true, seed, out var crash, out _); var g = w.Land; var wake = new Vector2(crash.x, crash.z); var box = LandBiome.Box(g.Valley); int on = 0, foot = 0; const float Step = 25f;
            for (float z = box.yMin; z < box.yMax; z += Step) for (float x = box.xMin; x < box.xMax; x += Step) if (g.InForest(x, z)) { on++; if (g.Valley.Tiers.Way(x, z) == 1) foot++; }
            Say($"=== seed {seed}: forest {on * Step * Step / 1e6f:0.00} km2 on the whole land, {100f * foot / Mathf.Max(1, on):0} % of it reached on foot; he wakes at ({wake.x:0}, {wake.y:0}), {(g.InForest(wake.x, wake.y) ? "in the forest" : "NOT in the forest")}");
            var spots = new List<Vector2>(); for (int k = 0; spots.Count < RandomN && k < 100000; k++) { var p = new Vector2(Mathf.Lerp(box.xMin, box.xMax, PlaceChooserDraw(seed, k, 1)), Mathf.Lerp(box.yMin, box.yMax, PlaceChooserDraw(seed, k, 2))); if (g.InForest(p.x, p.y) && g.Valley.Tiers.Way(p.x, p.y) == 1) spots.Add(p); }
            // a soldier's fire must not start a siege: thaw sites within 15 m of a wreck's sleeper fall away (home, a stand-in). The sleepers: the row sleeper_first, as places.csv lays them
            sleepers.Clear(); var pf = new List<string>(); var first = PlaceRule.All(TableReader.Get("places"), pf).Find(r => r.Id == "sleeper_first"); if (first != null) sleepers.AddRange(w.Place(first, out _).At); Say($"  the wreck's sleepers: {sleepers.Count}, {string.Join(" ", sleepers.ConvertAll(q => $"{(q - wake).magnitude:0} m"))} from his wake place");
            // the sheet is the plan (the director's spacings, 31 Dec, stand-ins); beside it 15 degrees for soldier and crate, the machine 300 m apart, and once today's clear_m for the record
            for (int way = 0; way < (deep ? 4 : 3); way++)
            {
                steep = way == 1 ? 15f : 0f; Say($"  {(way == 0 ? "THE PLAN" : way == 1 ? "15 DEGREES for soldier and crate" : way == 2 ? "THE MACHINE 300 m apart" : "FOR THE RECORD, clear_m of places.csv off every kind")}:"); var fills = Fills(seed, w, way == 3 ? 1 : 0, 4, way == 2 ? 300f : 0f);
                foreach (var f in fills) if (way == 0 || way == 3 || way == 1 && (f.Rule.Id == "soldier" || f.Rule.Id == "crate") || way == 2 && f.Rule.Id == "machine") { List<PlaceSpot> l = null; double ms = Ms(() => l = f.In(box)); One(g, f, l, wake, ms); Round(f, wake, spots); }
                if (way == 0) Trees(g, fills, box, wake, deep, () => Fills(seed, w, 0, 4));
            }
            steep = 0f; Say("  LAID AND SPARE, the plan, 2 of 3 laid against 1 of 2:"); foreach (var f in Fills(seed, w, 0, 4)) if (Thaws(f.Rule.Id)) foreach (float share in new[] { 0.67f, 0.5f }) { f.LaidShare = share; Spares(f, box, wake, spots); }
            // the same places whichever way he walks: page by page from one corner, from the other, and from his wake place outwards
            var whole = Fills(seed, w, 0, 4); var pages = new List<Rect>(); for (float z = box.yMin; z < box.yMax; z += PageM) for (float x = box.xMin; x < box.xMax; x += PageM) pages.Add(new Rect(x, z, PageM, PageM));
            var want = new List<HashSet<int>>(); foreach (var f in whole) want.Add(Ids(f, new List<Rect> { box }));
            for (int way = deep ? 0 : 2; way < 3; way++)
            {
                var p = new List<Rect>(pages); if (way == 1) p.Reverse(); if (way == 2) p.Sort((a, b) => (a.center - wake).sqrMagnitude.CompareTo((b.center - wake).sqrMagnitude)); var fills = Fills(seed, w, 0, 4); if (way == 1) fills.Reverse(); var each = new List<double>(); var got = new Dictionary<string, HashSet<int>>(); foreach (var f in fills) got[f.Rule.Id] = new HashSet<int>();
                foreach (var r in p) each.Add(Ms(() => { foreach (var f in fills) foreach (var s in f.In(r)) got[f.Rule.Id].Add(s.Id); })); bool same = true; for (int i = 0; i < whole.Count; i++) same &= want[i].SetEquals(got[whole[i].Rule.Id]);
                double near = 0; for (int i = 0; way == 2 && i < 9; i++) near += each[i]; each.Sort(); if (!same) Red("another way over the land gives other places");
                Say($"  page by page ({PageM:0} m, {p.Count} pages), {(way == 0 ? "from one corner" : way == 1 ? "from the other corner, the rows the other way round" : "from his wake place outwards")}: {(same ? "the same places" : "OTHER PLACES")}; a page costs in the middle {each[each.Count / 2]:0.0} ms, 9 of 10 under {each[each.Count * 9 / 10]:0.0}, most {each[each.Count - 1]:0.0}{(way == 2 ? $"; the first 9 pages round him together {near:0} ms" : "")}");
            }
            if (!deep) return; Say("  how full it is: cells of a sixth of the spacing instead of a quarter:"); foreach (var f in Fills(seed, w, 0, 6)) { List<PlaceSpot> l = null; double ms = Ms(() => l = f.In(box)); Say($"    {f.Rule.Id}: {l.Count} places, {ms:0} ms"); }
        }
        static readonly List<Vector2> sleepers = new List<Vector2>(); const float SleeperM = 15f; static bool Thaws(string id) => id == "soldier" || id == "crate" || id == "machine";
        static bool Gone(PlaceFill f, Vector2 p, Vector2 wake) => (p - wake).magnitude < WreckM || Thaws(f.Rule.Id) && sleepers.Exists(q => (q - p).sqrMagnitude < SleeperM * SleeperM);
        // the evenness the thaw side asks today (CrashWatchThaw.Ground: 12 degrees over its reach), to see if the two sheets disagree
        static bool Even(TerrainGen g, Vector2 q) { const float R = 2.6f; float h0 = g.Height(q.x, q.y), most = Mathf.Tan(12f * Mathf.Deg2Rad) * R; for (int a = 0; a < 8; a++) { float w = a * Mathf.PI / 4f; if (Mathf.Abs(g.Height(q.x + Mathf.Sin(w) * R, q.y + Mathf.Cos(w) * R) - h0) > most) return false; } return true; }
        static float steep; const int RandomN = 40;
        // the trees the footprints take out of the forest: counted at every place, laid and spare, but not where the wreck lies
        static void Trees(TerrainGen g, List<PlaceFill> fills, Rect box, Vector2 wake, bool deep, System.Func<List<PlaceFill>> coldFills)
        {
            var forest = g.Valley.Forest; var was = forest.KeepFree; bool Lost(Vector2 p) => (p - wake).magnitude < WreckM; var all = new HashSet<Vector2Int>(); var by = new List<string>(); var near = new List<ForestTree>(); int none = 0, places = 0, close = 0;
            foreach (var f in fills) { int n = 0; foreach (var s in f.In(box)) { if (Gone(f, s.At, wake)) continue; places++; near.Clear(); forest.Near(s.At.x, s.At.y, f.RoomM, near); if (near.Count == 0) none++; foreach (var t in near) if (all.Add(t.Cell)) { n++; if ((t.Pos - wake).magnitude < NearM) close++; } } by.Add($"{f.Rule.Id} {n}"); }
            Say($"      TREES TAKEN OUT: {all.Count} on the whole land ({string.Join(", ", by)}), {close} within {NearM:0} m of his wake place; {none} of {places} places had none in the way"); if (!deep) return;
            // one question at a time, as a forest worker asks while it makes a tile: how long the lock is held at most (the main thread may wait for it)
            { var cold = PlaceFill.TreesOff(coldFills(), was, Lost); var each = new List<double>(); var lo = DeadForest.CellOf(wake.x - 768f, wake.y - 768f); var hi = DeadForest.CellOf(wake.x + 768f, wake.y + 768f); for (int z = lo.y; z <= hi.y; z++) for (int x = lo.x; x <= hi.x; x++) if (forest.TreeInCell(new Vector2Int(x, z), out var t)) each.Add(Ms(() => cold(t.Pos.x, t.Pos.y))); each.Sort(); Say($"      ONE QUESTION of a tree to a fill not yet worked out: {each.Count} asked, middle {each[each.Count / 2]:0.0000} ms, 999 of 1000 under {each[each.Count * 999 / 1000]:0.00}, longest {each[each.Count - 1]:0.0} ms, {each.FindAll(q => q > 1).Count} over 1 ms"); }
            var off = PlaceFill.TreesOff(fills, was, Lost); var r0 = new Rect(wake.x - 768f, wake.y - 768f, 1536f, 1536f); var had = new Dictionary<Vector2Int, ForestTree>(); void All(System.Action<ForestTree> a) { var lo = DeadForest.CellOf(r0.xMin, r0.yMin); var hi = DeadForest.CellOf(r0.xMax, r0.yMax); for (int z = lo.y; z <= hi.y; z++) for (int x = lo.x; x <= hi.x; x++) if (forest.TreeInCell(new Vector2Int(x, z), out var t)) a(t); }
            double before = Ms(() => All(t => had[t.Cell] = t)); int kept = 0, other = 0, fresh = 0, inside = 0; double after; forest.KeepFree = off;
            try { after = Ms(() => All(t => { if (!had.TryGetValue(t.Cell, out var o)) fresh++; else if (o.Kind != t.Kind || o.LeanYaw != t.LeanYaw || o.HeightM != t.HeightM) other++; else kept++; foreach (var f in fills) if (f.Any(t.Pos, f.RoomM, Lost)) { inside++; break; } })); } finally { forest.KeepFree = was; }
            Say($"      by the forest's own rule, {r0.width:0} m square round him: {had.Count} trees before, {kept + other} after; {kept} just as they were, {other} lie or stand another way (a fallen one that lay over a footprint), {fresh} new, {inside} still in a footprint; working out all of them {before:0} ms before, {after:0} ms after (the second with the footprint check of this tool in it)");
            if (fresh > 0 || inside > 0) Red("the forest's rule does not keep the footprints clear");
        }
        static float PlaceChooserDraw(int seed, int k, int draw) { uint h = 2166136261u; unchecked { foreach (int q in new[] { seed, k, draw }) { h = (h ^ (uint)q) * 16777619u; h ^= h >> 13; h *= 1540483477u; h ^= h >> 15; } } return (h >> 8) / 16777216f; }
        // what he finds round one point: laid places within NearM, and how far the nearest laid one is (looked for up to 1500 m)
        static (int N, float M) About(PlaceFill f, Vector2 c, Vector2 wake)
        {
            int n = 0; float best = float.MaxValue; for (float r = NearM; r <= 3000f && best > r; r += 300f) { best = float.MaxValue; int k = 0; foreach (var s in f.In(new Rect(c.x - r, c.y - r, 2f * r, 2f * r))) { if (!f.Laid(s) || Gone(f, s.At, wake)) continue; float d = (s.At - c).magnitude; best = Mathf.Min(best, d); if (d <= NearM) k++; } if (r == NearM) n = k; }
            return (n, best);
        }
        // what is laid and what waits as a spare: on the land, round the wake place, and round random places, since a thing comes back away from him
        static void Spares(PlaceFill f, Rect box, Vector2 wake, List<Vector2> spots)
        {
            const float Far = 600f; var on = new List<Vector2>(); var off = new List<Vector2>(); foreach (var s in f.In(box)) if (!Gone(f, s.At, wake)) (f.Laid(s) ? on : off).Add(s.At); int laid = on.Count, spare = off.Count;
            // an emptied thing comes back at the nearest free spare. Each asked alone, all spares free, and he is not standing near that spare
            var back = new List<float>(); foreach (var p in on) { float m = float.MaxValue; foreach (var q in off) m = Mathf.Min(m, (q - p).sqrMagnitude); back.Add(Mathf.Sqrt(m)); } back.Sort(); var hisBack = new List<float>(); foreach (var p in on) if ((p - wake).magnitude <= NearM) { float m = float.MaxValue; foreach (var q in off) m = Mathf.Min(m, (q - p).sqrMagnitude); hisBack.Add(Mathf.Sqrt(m)); } hisBack.Sort();
            (int Laid, int Spare) Round(Vector2 c, float r) { int a = 0, b = 0; foreach (var s in f.In(new Rect(c.x - r, c.y - r, 2f * r, 2f * r))) if ((s.At - c).magnitude <= r && !Gone(f, s.At, wake)) { if (f.Laid(s)) a++; else b++; } return (a, b); }
            var n = new List<int>(); var d = new List<float>(); int none = 0; foreach (var p in spots) { int k = Round(p, Far).Spare; n.Add(k); if (k == 0) none++; d.Add(About(f, p, wake).M); } n.Sort(); d.Sort(); var near = Round(wake, NearM); var wide = Round(wake, Far);
            Say($"    {f.Rule.Id} {f.Rule.ApartM:0} m, share {f.LaidShare:0.00}: {laid} laid, {spare} spare; way to the nearest laid: worst {M(d[d.Count - 1])}, 9 of 10 under {M(d[d.Count * 9 / 10])}, middle {M(d[d.Count / 2])}; wake place: {near.Laid} laid and {near.Spare} spare within {NearM:0} m, {wide.Laid} and {wide.Spare} within {Far:0} m; AN EMPTIED ONE COMES BACK {(off.Count == 0 ? "nowhere: no spare" : $"{M(back[back.Count / 2])} away in the middle, 9 of 10 under {M(back[back.Count * 9 / 10])}, worst {M(back[back.Count - 1])}{(hisBack.Count > 0 ? $", those within {NearM:0} m of the wake place {M(hisBack[hisBack.Count / 2])} in the middle, worst {M(hisBack[hisBack.Count - 1])}" : "")}")}; spares within {Far:0} m of {spots.Count} random places: middle {n[n.Count / 2]}, least {n[0]}, none at {none}");
        }
        static string M(float d) => d < 3000f ? $"{d:0} m" : "over 3000 m";
        static void Round(PlaceFill f, Vector2 wake, List<Vector2> spots)
        {
            var home = About(f, wake, wake); var n = new List<int>(); var d = new List<float>(); int none = 0; foreach (var p in spots) { var q = About(f, p, wake); n.Add(q.N); d.Add(q.M); if (q.N == 0) none++; } n.Sort(); d.Sort();
            Say($"      {f.Rule.Id} LAID: WORST WAY to the nearest from {spots.Count} random forest places {M(d[d.Count - 1])}, 9 of 10 under {M(d[d.Count * 9 / 10])}, middle {M(d[d.Count / 2])}; from the wake place {M(home.M)}; within {NearM:0} m: wake place {home.N}, random places middle {n[n.Count / 2]}, least {n[0]}, most {n[n.Count - 1]}, none at {none}");
        }
        static HashSet<int> Ids(PlaceFill f, List<Rect> l) { var h = new HashSet<int>(); foreach (var r in l) foreach (var s in f.In(r)) if (!h.Add(s.Id)) Red($"{f.Rule.Id}: a number twice"); return h; }
        static List<PlaceFill> Fills(int seed, PlaceWorld w, int off, int per, float machine = 0f)
        {
            var t = TableReader.Get("places_fill"); if (t.Refused) Red("places_fill.csv is refused: " + string.Join("; ", t.Faults)); var faults = new List<string>();
            var l = PlaceFill.All(t, seed, w.Land, w.Grounds, faults, r => { if (machine > 0f && r.Id == "machine") r.ApartM = machine; if (steep > 0f && (r.Id == "soldier" || r.Id == "crate")) r.SlopeDeg = steep; }, per); foreach (var f in faults) Red(f);
            if (off > 0) { var old = TableReader.Get("places"); foreach (var f in l) { float sheet = 0f; foreach (var r in old.Rows) if (r.Id == f.Rule.Id) sheet = r.Number("clear_m"); f.ClearOf = q => sheet; } } return l;
        }
        static void One(TerrainGen g, PlaceFill f, List<PlaceSpot> l, Vector2 wake, double ms)
        {
            int uneven = 0, siege = 0, laid = 0, near = 0, spare = 0, wreck = 0, foot = 0; float first = float.MaxValue; foreach (var s in l)
            {
                float d = (s.At - wake).magnitude; bool on = f.Laid(s); if (on) laid++; if (g.Valley.Tiers.Way(s.At.x, s.At.y) == 1) foot++; if (Thaws(f.Rule.Id) && !Even(g, s.At)) uneven++; if (d < WreckM) { wreck++; continue; } if (Gone(f, s.At, wake)) { siege++; continue; } if (on) first = Mathf.Min(first, d); if (d <= NearM) { if (on) near++; else spare++; }
                if (!g.InForest(s.At.x, s.At.y) || g.WaterLevel(s.At.x, s.At.y) > g.Height(s.At.x, s.At.y)) Red($"{f.Rule.Id} at {s.At}: not on dry forest ground");
            }
            for (int i = 0; i < l.Count; i++) for (int k = i + 1; k < l.Count; k++) if ((l[i].At - l[k].At).sqrMagnitude < f.Rule.ApartM * f.Rule.ApartM) { Red($"{f.Rule.Id}: two places nearer than {f.Rule.ApartM:0} m"); i = l.Count; break; }
            Say($"    {f.Rule.Id}: {l.Count} places, {laid} laid; {foot} reached on foot; within {NearM:0} m of his wake place {near} laid and {spare} spare{(first < 1e6f ? $", the nearest laid {first:0} m" : "")}{(wreck > 0 ? $"; {wreck} within {WreckM:0} m of it taken away" : "")}{(siege > 0 ? $"; {siege} within {SleeperM:0} m of a sleeper taken away" : "")}{(uneven > 0 ? $"; {uneven} would fail the thaw side's own question for even ground" : "")}; {ms:0} ms; of {f.OnGround} spots in the forest {f.Near} too near another kind, {f.Wet} wet or steep at the spot, {f.Crowded} too near its own, {f.Steep} on uneven ground or by water");
        }
    }
}
