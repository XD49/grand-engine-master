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
            foreach (var (name, clear) in new[] { ("clear_m as in the sheet", -1f), ("clear_m 30 for soldier, crate and bush", 30f), ("no clear_m for soldier, crate and bush", 0f) })
            {
                Say($"  {name}:"); var fills = Fills(seed, w, clear, 4);
                foreach (var f in fills) { List<PlaceSpot> l = null; double ms = Ms(() => l = f.In(box)); One(g, f, l, wake, ms); }
            }
            if (!deep) return;
            // the same places whichever way he walks: page by page from one corner, from the other, and from his wake place outwards
            var whole = Fills(seed, w, -1f, 4); var pages = new List<Rect>(); for (float z = box.yMin; z < box.yMax; z += PageM) for (float x = box.xMin; x < box.xMax; x += PageM) pages.Add(new Rect(x, z, PageM, PageM));
            var want = new List<HashSet<int>>(); foreach (var f in whole) want.Add(Ids(f, new List<Rect> { box }));
            for (int way = 0; way < 3; way++)
            {
                var p = new List<Rect>(pages); if (way == 1) p.Reverse(); if (way == 2) p.Sort((a, b) => (a.center - wake).sqrMagnitude.CompareTo((b.center - wake).sqrMagnitude)); var fills = Fills(seed, w, -1f, 4); if (way == 1) fills.Reverse(); var each = new List<double>(); var got = new Dictionary<string, HashSet<int>>(); foreach (var f in fills) got[f.Rule.Id] = new HashSet<int>();
                foreach (var r in p) each.Add(Ms(() => { foreach (var f in fills) foreach (var s in f.In(r)) got[f.Rule.Id].Add(s.Id); })); bool same = true; for (int i = 0; i < whole.Count; i++) same &= want[i].SetEquals(got[whole[i].Rule.Id]);
                double near = 0; for (int i = 0; way == 2 && i < 9; i++) near += each[i]; each.Sort(); if (!same) Red("another way over the land gives other places");
                Say($"  page by page ({PageM:0} m, {p.Count} pages), {(way == 0 ? "from one corner" : way == 1 ? "from the other corner, the rows the other way round" : "from his wake place outwards")}: {(same ? "the same places" : "OTHER PLACES")}; a page costs in the middle {each[each.Count / 2]:0.0} ms, 9 of 10 under {each[each.Count * 9 / 10]:0.0}, most {each[each.Count - 1]:0.0}{(way == 2 ? $"; the first 9 pages round him together {near:0} ms" : "")}");
            }
            Say("  how full it is: cells of a sixth of the spacing instead of a quarter:"); foreach (var f in Fills(seed, w, -1f, 6)) { List<PlaceSpot> l = null; double ms = Ms(() => l = f.In(box)); Say($"    {f.Rule.Id}: {l.Count} places, {ms:0} ms"); }
        }
        static HashSet<int> Ids(PlaceFill f, List<Rect> l) { var h = new HashSet<int>(); foreach (var r in l) foreach (var s in f.In(r)) if (!h.Add(s.Id)) Red($"{f.Rule.Id}: a number twice"); return h; }
        static List<PlaceFill> Fills(int seed, PlaceWorld w, float clear, int per)
        {
            var t = TableReader.Get("places_fill"); if (t.Refused) Red("places_fill.csv is refused: " + string.Join("; ", t.Faults)); var faults = new List<string>();
            var l = PlaceFill.All(t, seed, w.Land, w.Grounds, faults, r => { if (clear >= 0f && (r.Id == "soldier" || r.Id == "crate" || r.Id == "berry_bush")) r.ClearM = clear; }, per); foreach (var f in faults) Red(f); return l;
        }
        static void One(TerrainGen g, PlaceFill f, List<PlaceSpot> l, Vector2 wake, double ms)
        {
            int laid = 0, near = 0, spare = 0, wreck = 0, foot = 0; float first = float.MaxValue; foreach (var s in l)
            {
                float d = (s.At - wake).magnitude; bool on = f.Laid(s); if (on) laid++; if (g.Valley.Tiers.Way(s.At.x, s.At.y) == 1) foot++; if (d < WreckM) { wreck++; continue; } if (on) first = Mathf.Min(first, d); if (d <= NearM) { if (on) near++; else spare++; }
                if (!g.InForest(s.At.x, s.At.y) || g.WaterLevel(s.At.x, s.At.y) > g.Height(s.At.x, s.At.y)) Red($"{f.Rule.Id} at {s.At}: not on dry forest ground");
            }
            for (int i = 0; i < l.Count; i++) for (int k = i + 1; k < l.Count; k++) if ((l[i].At - l[k].At).sqrMagnitude < f.Rule.ApartM * f.Rule.ApartM) { Red($"{f.Rule.Id}: two places nearer than {f.Rule.ApartM:0} m"); i = l.Count; break; }
            Say($"    {f.Rule.Id}: {l.Count} places, {laid} laid; {foot} reached on foot; within {NearM:0} m of his wake place {near} laid and {spare} spare{(first < 1e6f ? $", the nearest laid {first:0} m" : "")}{(wreck > 0 ? $"; {wreck} within {WreckM:0} m of it taken away" : "")}; {ms:0} ms; of {f.OnGround} spots in the forest {f.Near} too near another kind, {f.Wet} wet or steep at the spot, {f.Crowded} too near its own, {f.Steep} on uneven ground or by water");
        }
    }
}
