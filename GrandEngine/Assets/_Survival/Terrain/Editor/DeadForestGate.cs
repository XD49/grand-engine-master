using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Terrain.EditorTools
{
    // LAND-12K-1 stage 3's gate: the dead forest on today's land and on the 12 km one, seeds 1 to 8, and on the 12 km one the four worst crash rings too (Hard), nothing played.
    //   -executeMethod GE.Survival.Terrain.EditorTools.DeadForestGate.CheckAndQuit -forestOut <file> [-forestGeo: the forest where the land's own rule puts it (FOREST-GEO-1), the 12 km lands only]
    public static class DeadForestGate
    {
        static string Arg(string n) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        static ulong Mix(ulong h, float v) { h ^= (uint)System.BitConverter.SingleToInt32Bits(v); return h * 1099511628211UL; }
        const ulong H0 = 1469598103934665603UL;
        static ulong Ground(TerrainGen g, Vector2 c) { ulong h = H0; for (float z = -500f; z <= 500f; z += 10f) for (float x = -500f; x <= 500f; x += 10f) { h = Mix(h, g.Height(c.x + x, c.y + z)); h = Mix(h, g.WaterLevel(c.x + x, c.y + z)); } return h; }
        static ulong Winds(TerrainGen g, Vector2 c) { ulong h = H0; for (float z = -500f; z <= 500f; z += 25f) for (float x = -500f; x <= 500f; x += 25f) { var d = g.Valley.Wind(c.x + x, c.y + z, out float s); h = Mix(Mix(Mix(h, d.x), d.y), s); } return h; }
        static ulong Trees(IEnumerable<ForestTree> l) { ulong h = H0; foreach (var t in l) { h = Mix(Mix(Mix(Mix(h, t.Pos.x), t.Pos.y), t.ButtCm), t.HeightM); h = Mix(h, (int)t.Kind + (t.Burnt ? 10 : 0)); } return h; }
        /// <summary>The 12 km lands with the hardest crash ring of seeds 1 to 40 (the office's review, Lead 29 Dec): 24 and 31 steep, 19 and 40 wet</summary>
        public static readonly int[] Hard = { 19, 24, 31, 40 };
        // -forestOnly "today 5,12km 3": these lands only (a look at one fault; the gate itself runs without it)
        static bool Asked(bool big, int seed) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-forestOnly"); return i < 0 || i + 1 >= a.Length || a[i + 1].Split(',').Contains($"{(big ? "12km" : "today")} {seed}"); }
        // what the land says of water round a point the rule and the search disagree on
        static string Why(TerrainGen g, Vector2 q)
        {
            var i = g.Info(q.x, q.y, 7f); float most = -99f, d0 = 99f; string kind = "none"; for (float r = 0f; r <= 7.5f; r += 0.25f) for (int k = 0; k < 48; k++) { float a = k * Mathf.PI / 24f, x = q.x + r * Mathf.Cos(a), z = q.y + r * Mathf.Sin(a), wl = g.WaterLevel(x, z); if (wl == GE.Survival.Core.GroundData.NoWater) continue; float o = wl - g.Height(x, z); if (o > most) most = o; if (o > 0f && r < d0) { d0 = r; kind = g.Info(x, z, 2f).Water.ToString(); } }
            return $" [the land's own answer: {i.Water}, running {i.Running}, {i.WaterDist:0.00} m; standing water in 7.5 m: {kind} at {d0:0.00} m, at its deepest {most:0.00} m over the ground]";
        }
        static float Seg(Vector2 p, Vector2 a, Vector2 b) { var d = b - a; return (p - a - d * Mathf.Clamp01(Vector2.Dot(p - a, d) / d.sqrMagnitude)).magnitude; }
        public static void CheckAndQuit()
        {
            int bad = 0, known = 0, rockWater = 0, rockBank = 0; var o = new List<string>(); void Say(string s) { o.Add(s); Debug.Log("FORG " + s); } void Check(bool ok, string s) { if (!ok) bad++; Say((ok ? "PASS " : "FAIL ") + s); }
            bool geo = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-forestGeo") >= 0; bool geoWas = LandGeo.On; LandGeo.On = geo;
            try
            {
                var asset = AssetDatabase.LoadAssetAtPath<TerrainSettings>("Assets/_Survival/LoopScene/Settings/LoopTerrainSettings.asset"); Check(!asset.shape.valley.deadForest, "the asset's own switch is off");
                foreach (bool big in new[] { false, true }) foreach (int seed in big ? Enumerable.Range(1, 8).Concat(Hard) : Enumerable.Range(1, 8)) if (Asked(big, seed) && (big || !geo))
                {
                    int bad0 = bad; string w = $"{(big ? "12 km" : "today")} seed {seed}: "; var t = Object.Instantiate(asset); t.shape.valley.land12k = big; t.shape.valley.deadForest = geo; var at = t.StartPlaceM(seed); t.shape.valley.deadForest = false;
                    var g = t.GameLand(seed); Check(g.Valley.Forest == null, w + "no forest with the switch off"); ulong g0 = Ground(g, at), w0 = Winds(g, at);
                    int sc0 = TerrainTrees.TreesNear(g, at.x, at.y, 500f).Count;
                    t.shape.valley.deadForest = true; if (geo) g = t.GameLand(seed); else t.WithForest(g); var f = g.Valley.Forest;
                    if (geo) { var lg = g.Valley.Geo; Check(lg != null && lg.StartCell >= 0, w + "the land's own rule gives a start: " + lg?.Summary()); if (lg == null || lg.StartCell < 0) continue; Check(lg.At(at.x, at.y) == "dead_tree_forest" && lg.Start == at, w + $"the start is in the biome {lg.At(at.x, at.y)}, {at.magnitude:0} m from home, which is in {lg.At(0f, 0f)}"); int off = 0, n9 = 0; for (float z = -2000f; z <= 2000f; z += 25f) for (float x = -2000f; x <= 2000f; x += 25f) { n9++; bool inB = lg.At(at.x + x, at.y + z) == "dead_tree_forest"; if (f.Share(at.x + x, at.y + z) > 0.5f && !inB) off++; } Check(off == 0, w + $"{off} of {n9} places within 2 km carry the forest outside its biome; it is {100f * lg.ShareOfLand("dead_tree_forest"):0.0} % of the land"); } Check(f != null, w + "a forest with it on"); if (f == null) continue; Say("  " + f.Summary());
                    // the trees are measured round the start where the land's own rule puts the forest: a patch's middle can lie outside a crooked patch (seed 2, 12-31) and far from him
                    var mid = geo ? at : f.Centre;
                    // deeper snow among the live trees, the born snow of before on the burnt ground (the first night's)
                    g.WaterLevel(at.x, at.y, out _, out float snB); g.Valley.Forest = null; g.WaterLevel(at.x, at.y, out _, out float sn0); int deep = 0, dry = 0; var some = f.Near(mid.x, mid.y, 430f).Where(q => !q.Burnt && f.Alive(q.Pos.x, q.Pos.y) >= 1f).Take(500).ToList(); var was = some.Select(q => { g.WaterLevel(q.Pos.x, q.Pos.y, out _, out float s); return s; }).ToList(); g.Valley.Forest = f;
                    for (int k = 0; k < some.Count; k++) { g.WaterLevel(some[k].Pos.x, some[k].Pos.y, out _, out float s); dry++; if (Mathf.Abs(s - was[k] * f.K.SnowMul) < 1e-4f) deep++; } Check(snB == sn0 && dry > 100 && deep == dry, w + $"the snow is x{f.K.SnowMul} at {deep} of {dry} live trees; at the start as before ({sn0:0.00}, {snB:0.00})");
                    bool burntAsBefore = true; for (float z = -90f; z <= 90f; z += 10f) for (float x = -90f; x <= 90f; x += 10f) if (x * x + z * z < 8100f && f.Alive(at.x + x, at.y + z) != 0f) burntAsBefore = false; Check(burntAsBefore, w + "no shelter and no deeper snow within 90 m of the start: the first night's ground is as it was");
                    Check(Ground(g, at) == g0, w + "the forest moves no ground and no water"); Check(Winds(g, at) != w0, w + "it does change the wind");
                    var l = f.Near(mid.x, mid.y, 430f); var live = l.Where(q => !q.Burnt).ToList();
                    Check(f.Share(at.x, at.y) > 0.99f, w + $"the start stands inside it (share {f.Share(at.x, at.y):0.00})");
                    int inside = 0; for (float z = -600f; z <= 600f; z += 10f) for (float x = -600f; x <= 600f; x += 10f) if (f.Share(f.Centre.x + x, f.Centre.y + z) > 0.5f) inside++; float across = 2f * Mathf.Sqrt(inside * 100f / Mathf.PI);
                    if (!geo) Check(across > 480f && across < 720f, w + $"about 600 m across: {across:0} m"); { string s = w + $"{100f * f.DryShare:0} % of its ground can carry trees"; if (big && !geo) Check(f.DryShare > 0.7f, s); else Say("  " + s + " (no limit on today's land: Lead 29 Dec, nor where the land's own rule puts it)"); }
                    int wet = l.Count(q => g.WaterLevel(q.Pos.x, q.Pos.y) > g.Height(q.Pos.x, q.Pos.y)); Check(wet == 0, w + $"{wet} trees in water");
                    float liveNear = live.Count == 0 ? 0f : live.Min(q => (q.Pos - at).magnitude); Check(liveNear >= f.K.StartBurntM, w + $"no tree he can fell within {f.K.StartBurntM:0} m of the start: nearest {liveNear:0} m"); Check(l.All(q => (q.Pos - at).magnitude >= f.K.StartClearM), w + "the start itself is bare");
                    // spacing where it is full forest, live trees
                    var gap = new List<float>(); foreach (var q in live) { if ((q.Pos - mid).magnitude > 200f || (q.Pos - at).magnitude < f.K.StartBurntM + 10f || f.Share(q.Pos.x, q.Pos.y) < 1f) continue; float b = 20f; foreach (var r in f.Near(q.Pos.x, q.Pos.y, 12f)) if (r.Cell != q.Cell) b = Mathf.Min(b, (r.Pos - q.Pos).magnitude); gap.Add(b); } gap.Sort();
                    Check(gap.Count > 1000, w + $"{live.Count} live trees, {l.Count - live.Count} burnt, {gap.Count} measured"); if (gap.Count == 0) continue;
                    Check(gap[0] >= f.K.MinGapM - 0.001f && gap[gap.Count / 2] >= 2f && gap[gap.Count / 2] <= 5f && gap[gap.Count * 95 / 100] <= 5f, w + $"the nearest tree is {gap[0]:0.0} m away at the least, {gap[gap.Count / 2]:0.0} m in the middle, {gap[gap.Count * 95 / 100]:0.0} m for 95 in 100");
                    float poles = live.Count(q => q.Kind == ForestTreeKind.Pole) / (float)live.Count; Check(poles > 0.6f && poles < 0.85f, w + $"{100f * poles:0} % poles");
                    {   // the fallen ones: clear of every standing tree and of each other, off the water, close to the ground all along
                        var down = live.Where(q => q.Kind == ForestTreeKind.Fallen).ToList(); int touch = 0, cross = 0, wetN = 0, air = 0; foreach (var a in down)
                        {
                            var tip = DeadForestView.Tip(a); foreach (var b in f.Near(a.Pos.x, a.Pos.y, a.HeightM + 1f)) if (b.Cell != a.Cell && b.Kind != ForestTreeKind.Fallen && Seg(b.Pos, a.Pos, tip) < f.K.FallenGapM - 0.001f) touch++;
                            foreach (var b in down) if (b.Cell != a.Cell && (b.Pos - a.Pos).sqrMagnitude < 400f) for (float u = 0f; u <= b.HeightM; u += 0.25f) if (Seg(Vector2.Lerp(b.Pos, DeadForestView.Tip(b), u / b.HeightM), a.Pos, tip) < 0.3f) { cross++; break; }
                            for (float u = 0f; u <= a.HeightM; u += 0.5f) { var q = Vector2.Lerp(a.Pos, tip, u / a.HeightM); float h = g.Height(q.x, q.y), off = h - Mathf.Lerp(g.Height(a.Pos.x, a.Pos.y), g.Height(tip.x, tip.y), u / a.HeightM); if (g.WaterLevel(q.x, q.y) > h) wetN++; if (off > 0.3f || off < -0.5f) air++; }
                        }
                        Check(down.Count > 10 && touch == 0 && cross == 0 && wetN == 0 && air == 0, w + $"{down.Count} fallen trunks: {touch} touch a standing tree, {cross} lie across another, {wetN} points in water, {air} points off the ground");
                    }
                    // the same trees however they are asked for, and from a land made anew
                    var parts = new HashSet<Vector2Int>(); for (float z = -450f; z <= 450f; z += 60f) for (float x = -450f; x <= 450f; x += 60f) foreach (var q in f.Near(mid.x + x, mid.y + z, 50f)) parts.Add(q.Cell); Check(l.All(q => parts.Contains(q.Cell)), w + "asked for in parts: the same trees");
                    var f2 = t.GameLand(seed).Valley.Forest; Check(Trees(f2.Near(mid.x, mid.y, 430f)) == Trees(l), w + "a land made anew: the same trees");
                    // the crash's own shape: with nothing burnt the start is no bald spot, a place kept free is bare, and taking both away gives the same trees back
                    f2.Burnt = (x, z) => false; var full = f2.Near(at.x, at.y, f.K.StartBurntM); int inSpot = full.Count(q => (q.Pos - at).magnitude < f.K.StartClearM); int could = 0; for (float z = -14f; z <= 14f; z += 2f) for (float x = -14f; x <= 14f; x += 2f) if (x * x + z * z < 196f && f2.Share(at.x + x, at.y + z) > 0.9f) could++;
                    f2.KeepFree = (x, z) => (new Vector2(x, z) - at).sqrMagnitude < 400f; int inFree = f2.Near(at.x, at.y, 19.9f).Count; f2.Burnt = null; f2.KeepFree = null;
                    { bool rest = full.All(q => !q.Burnt) && inFree == 0 && Trees(f2.Near(mid.x, mid.y, 430f)) == Trees(l), near = could < 100 || inSpot > 5; string s = w + $"the crash's shape: {inSpot} trees within {f.K.StartClearM:0} m of the start with nothing burnt ({could} of 145 points there are full forest), {full.Count} standing whole within {f.K.StartBurntM:0} m, {inFree} where it keeps free, and the same trees again without it"; // the Lead's word, 30 Dec: this one old fault is known (the same numbers on 29 Dec; the game refuses seed 8 on today's land). It is said and counted, not hidden, and only while the rest of the line holds
                      if (rest && !near && !big && seed == 8) { known++; Say("KNOWN FAULT " + s); } else Check(near && rest, s); }
                    // the snow and the lee come in over a slope at the burnt edge, not in a step: tried with a burnt circle as the crash would give it
                    f2.Burnt = (x, z) => (new Vector2(x, z) - at).magnitude < 60f; float step0 = 0f, step1 = 0f, end = 0f; bool bare = true; for (int turn = 0; turn < 2; turn++)
                    {
                        f2.BurntOffM = turn == 0 ? null : (x, z) => Mathf.Max(0f, (new Vector2(x, z) - at).magnitude - 60f);
                        for (int a = 0; a < 8; a++) { var d = new Vector2(Mathf.Sin(a * Mathf.PI / 4f), Mathf.Cos(a * Mathf.PI / 4f)); float was0 = 0f; for (float r = 55f; r <= 90f; r += 0.5f) { var q = at + d * r; float v = f2.Alive(q.x, q.y); if (r < 59.9f && v != 0f) bare = false; float up = Mathf.Abs(v - was0); if (turn == 0) step0 = Mathf.Max(step0, up); else { step1 = Mathf.Max(step1, up); if (r == 90f) end = Mathf.Max(end, Mathf.Abs(v - f2.Share(q.x, q.y))); } was0 = v; } }
                    }
                    f2.Burnt = null; f2.BurntOffM = null;
                    Check(step0 > 0.9f && step1 < 0.05f && end == 0f && bare, w + $"the burnt edge: the forest's share jumps {step0:0.00} in half a metre with no distance given, {step1:0.000} with it; none on burnt ground, all of it 30 m out");
                    float wLo = 9f, wHi = -9f; foreach (var q in live) if (f.Alive(q.Pos.x, q.Pos.y) >= 1f) { g.Valley.Wind(q.Pos.x, q.Pos.y, out float s); wLo = Mathf.Min(wLo, s); wHi = Mathf.Max(wHi, s); } Check(wLo > f.K.WindShare - 0.001f && wHi < f.K.WindShare + 0.001f, w + $"the wind inside is steady: {wLo:0.00} to {wHi:0.00} of the weather's");
                    // big rocks (d): against a search of its own, 0.5 m steps over the ground round the point, for running water that stands over the ground
                    {
                        float bank = DeadForest.BigRockBankM; bool Runs(float x, float z) => g.WaterLevel(x, z) > g.Height(x, z) && g.Info(x, z, 2f).Running;
                        float River(Vector2 q) { if (Runs(q.x, q.y)) return 0f; for (float r = 0.5f; r <= bank + 1.5f; r += 0.5f) { int n = Mathf.CeilToInt(2f * Mathf.PI * r / 0.5f); for (int i = 0; i < n; i++) { float a = 2f * Mathf.PI * i / n; if (Runs(q.x + r * Mathf.Cos(a), q.y + r * Mathf.Sin(a))) return r; } } return 99f; }
                        int outN = 0, outBad = 0, inWater = 0, inBank = 0, inFar = 0, edge = 0, wrong = 0; string first = ""; var ask = new List<Vector2>(); void One(Vector2 q) => ask.Add(q); void Judge(Vector2 q, float d)
                        {
                            bool may = f.BigRockMayLie(q.x, q.y); if (f.Share(q.x, q.y) <= 0f) { outN++; if (!may) outBad++; return; }
                            if (d > bank - 0.75f && d < bank + 0.75f) { edge++; return; } bool want = d <= bank; if (d <= 0f) inWater++; else if (want) inBank++; else inFar++; if (may != want) { wrong++; if (wrong <= 4) first += $"; at {q.x:0.0}, {q.y:0.0}: river {d:0.0} m off, the rule says {may}{Why(g, q)}"; }
                        }
                        for (float z = -560f; z <= 560f; z += 40f) for (float x = -560f; x <= 560f; x += 40f) One(f.Centre + new Vector2(x, z));
                        var run = new List<Vector2>(); for (int k = 0; k < g.Valley.RiverPoints; k++) { var c = g.Valley.RiverWorld(k); if (f.Share(c.x, c.y) > 0f && g.Valley.RiverWetAt(k)) run.Add(c); }
                        for (int k = 0; k < run.Count; k += Mathf.Max(1, run.Count / 60)) { var c = run[k]; One(c); for (int i = 0; i < 8; i++) { float a = i * Mathf.PI / 4f, r = 3f + 3f * (i % 4); One(c + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r); } }
                        var far = new float[ask.Count]; System.Threading.Tasks.Parallel.For(0, ask.Count, k => far[k] = f.Share(ask[k].x, ask[k].y) <= 0f ? 99f : River(ask[k])); for (int k = 0; k < ask.Count; k++) Judge(ask[k], far[k]);
                        rockWater += inWater; rockBank += inBank; Check(outN > 50 && outBad == 0 && inFar > 50 && wrong == 0, w + $"big rocks: allowed at all {outN - outBad} of {outN} points outside the forest; inside it {inWater} in the river, {inBank} on its bank, {inFar} away from it, {wrong} answered wrong ({edge} too near the {bank:0.#} m line to judge){first}");
                    }
                    var sc = TerrainTrees.TreesNear(g, at.x, at.y, 500f); Check(sc.All(q => f.Share(q.Pos.x, q.Pos.y) <= 0f), w + $"none of the land's scattered trees stands in it ({sc0} within 500 m before, {sc.Count} now)"); Object.DestroyImmediate(t);
                    if (big && Hard.Contains(seed)) Say($"HARD LAND {w}{(bad == bad0 ? "all its checks pass" : $"{bad - bad0} of its checks FAIL")}");
                }
            }
            catch (System.Exception e) { bad++; Say("FAIL " + e); }
            LandGeo.On = geoWas; if (!geo) Check(rockWater > 20 && rockBank > 20, $"the river rule was tried in the water ({rockWater} points) and on the bank ({rockBank}) over all lands");
            Say((bad == 0 ? "GATE PASS" : $"GATE FAIL {bad}") + (known > 0 ? $", {known} KNOWN FAULT (today's land, seed 8: Lead 30 Dec)" : "")); var p = Arg("-forestOut"); if (p != null) File.WriteAllLines(p, o); EditorApplication.Exit(bad == 0 ? 0 : 1);
        }
    }
}
