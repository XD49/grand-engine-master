using System.IO;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Terrain.EditorTools
{
    // BIOME-1: the valley's map pictures without Play (batch): seeds 1-4 with the asset's shape, 2 km across, the sub-biomes tinted
    // and the open water blue. Each seed's valley is described in the log (BIOME lines): its build time and sub-biome shares.
    public static class Biome1Tools
    {
        const string SettingsPath = "Assets/_Survival/Settings/TerrainSettings.asset";

        // ICE-CHECK (Lead 12-15, N picked once from seeds 1-4, never tuned): within IceCheckM of the spawn, the walkable ice
        // (>= GE.Survival.Core.GroundData.MinWalkIce under water) on a 2 m grid: its bare patches (snow share under IceBareShare, 4-connected, at
        // least IceBareMinCells points = 16 m2) and its thin edge (the ice on points next to land vs the thickest)
        const float IceCheckM = 150f, IceStep = 2f, IceBareShare = 0.05f; const int IceBareMinCells = 4;
        public static string IceCheck(ValleyMap v) => IceCheck(v, out _);
        public static string IceCheck(ValleyMap v, out int patches)
        {
            int n = Mathf.CeilToInt(IceCheckM / IceStep), w = 2 * n + 1; var ice = new float[w * w]; var bare = new bool[w * w]; var land = new bool[w * w];
            float thick = 0f; int icePts = 0;
            for (int j = 0; j < w; j++) for (int i = 0; i < w; i++)
            {
                float x = (i - n) * IceStep, z = (j - n) * IceStep; int k = j * w + i;
                if (x * x + z * z > IceCheckM * IceCheckM) { land[k] = true; continue; }
                float wl = v.WaterLevel(x, z, out float im, out float sh);
                if (!(wl > v.Height(x, z))) { land[k] = true; continue; }
                if (im < GE.Survival.Core.GroundData.MinWalkIce) continue;
                ice[k] = im; bare[k] = sh < IceBareShare; thick = Mathf.Max(thick, im); icePts++;
            }
            patches = 0; int biggest = 0; var seen = new bool[w * w]; var stack = new System.Collections.Generic.Stack<int>();
            for (int k0 = 0; k0 < w * w; k0++)
            {
                if (!bare[k0] || seen[k0]) continue; int size = 0; stack.Push(k0); seen[k0] = true;
                while (stack.Count > 0)
                {
                    int k = stack.Pop(); size++; int i = k % w, j = k / w;
                    foreach (var (a, b) in new[] { (i + 1, j), (i - 1, j), (i, j + 1), (i, j - 1) })
                    { if (a < 0 || b < 0 || a >= w || b >= w) continue; int q = b * w + a; if (bare[q] && !seen[q]) { seen[q] = true; stack.Push(q); } }
                }
                if (size >= IceBareMinCells) patches++; biggest = Mathf.Max(biggest, size);
            }
            float edgeSum = 0f; int edgeN = 0;
            for (int j = 1; j < w - 1; j++) for (int i = 1; i < w - 1; i++)
            {
                int k = j * w + i; if (ice[k] <= 0f) continue;
                if (land[k - 1] || land[k + 1] || land[k - w] || land[k + w]) { edgeSum += ice[k]; edgeN++; }
            }
            float edge = edgeN > 0 ? edgeSum / edgeN : 0f;
            return $"ice check within {IceCheckM:0} m: walkable ice {icePts * IceStep * IceStep:0} m2, bare patches {patches} (>= {IceBareMinCells * IceStep * IceStep:0} m2; biggest {biggest * IceStep * IceStep:0} m2), " +
                   $"edge ice {edge:0.00} m on {edgeN} shore points vs thickest {thick:0.00} m ({(thick > 0f ? edge / thick : 0f):0.00})";
        }

        [MenuItem("Survival/BIOME-1/Valley maps (seeds 1-4)")]
        public static void Maps()
        {
            var t = AssetDatabase.LoadAssetAtPath<TerrainSettings>(SettingsPath);
            var shape = t != null ? t.shape : new TerrainShape();
            bool fromNet = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-valleyNet") >= 0; shape.valley.fromNet = fromNet; // in memory only
            foreach (int seed in new[] { 1, 2, 3, 4 })
            {
                var g = new TerrainGen(seed, shape);
                if (g.Valley == null) { Debug.LogError("BIOME the asset's land is not the valley"); return; }
                Debug.Log("BIOME " + g.Valley.Describe()); Debug.Log("BIOME " + g.Valley.NetDescribe());
                { var vv = g.Valley; var sw = System.Diagnostics.Stopwatch.StartNew(); float acc = 0f; for (int q = 0; q < 100000; q++) acc += vv.Height((q % 316) * 1.3f - 200f, (q / 316) * 1.3f - 200f); long th = sw.ElapsedMilliseconds; sw.Restart();
                  for (int q = 0; q < 100000; q++) acc += vv.WaterLevel((q % 316) * 1.3f - 200f, (q / 316) * 1.3f - 200f, out _, out _); Debug.Log($"BIOME cost: 100k Height {th} ms, 100k WaterLevel {sw.ElapsedMilliseconds} ms ({acc:0})"); }
                Debug.Log("BIOME " + Seams(g.Valley));
                Debug.Log($"BIOME seed {seed}: " + IceCheck(g.Valley));
                {   // CAP-A report: the start's air and the warmest land vs the start, before (floor 0 m) and after (floor = start ground);
                    // the snow settings' coolPerM 0.25 C/m, windPer10m 0.25 (OneSnowSettings)
                    const float cool = 0.25f, wind10 = 0.25f; float hs = g.Height(0f, 0f), low = float.MaxValue;
                    float high = float.MinValue;
                    for (int q = 0; q < 160000; q++) { float x = (q % 400) * 5f - 1000f, z = (q / 400) * 5f - 1000f; if (x * x + z * z <= 1e6f) { float hh = g.Height(x, z); low = Mathf.Min(low, hh); high = Mathf.Max(high, hh); } }
                    // the change at a height y: after - before (floor hs vs 0); it is monotone in y, so the ends give the range
                    float Change(float y) => -cool * (Mathf.Max(0f, y - hs) - Mathf.Max(0f, y));
                    float cLow = Change(low), cHigh = Change(high), cMin = Mathf.Min(cLow, cHigh), cMax = Mathf.Max(cLow, cHigh);
                    float startBefore = -cool * Mathf.Max(0f, hs), warmBefore = -cool * Mathf.Max(0f, low);
                    Debug.Log($"BIOME seed {seed}: CAP-A start ground {hs:0.0} m, lowest ground within 1 km {low:0.0} m; air vs the weather's floor air: " +
                              $"before start {startBefore:+0.0;-0.0;0.0} C, warmest {warmBefore:+0.0;-0.0;0.0} C ({warmBefore - startBefore:+0.0;-0.0;0.0} C warmer than the start), wind x{1f + wind10 * Mathf.Max(0f, hs) / 10f:0.00} at the start; " +
                              (fromNet ? $"after start 0.0 C, warmest 0.0 C (never warmer), wind x1.00 at the start; the land within 1 km ({low:0} to {high:0} m) changes {cMin:+0.0;-0.0;0.0} to {cMax:+0.0;-0.0;0.0} C"
                                       : "after: unchanged (the hand-built valley keeps floorY 0)"));
                }
                float sp = g.Valley.WaterLevel(0f, 0f), h0 = g.Height(0f, 0f);
                Debug.Log($"BIOME seed {seed}: spawn ground {h0:0.0} m, pond centre {g.Valley.PondCentre.magnitude:0} m away, water at the spawn {(sp > h0 ? "YES (bad)" : "no")}, " +
                          $"first island {g.Valley.FirstIsland.magnitude:0} m, sub at spawn {g.Valley.Sub(0f, 0f)}");
                string mp = TerrainMap.ValleyPath(seed).Replace(".png", fromNet ? "_net.png" : ".png");
                TerrainMap.Save(g, 2048f, 1024, 0f, mp);
                TerrainMap.Save(g, 512f, 1024, 0f, mp.Replace(".png", "_near.png"));
                if (fromNet) Near(g, seed);
            }
        }
        // VALLEY-NET-1 stage B: the 1 km round the spawn at 1 m (heights, water levels) for tools/level/valley_net_near.py
        static void Near(TerrainGen g, int seed)
        {
            const int n = 1000; var path = $"../reports/playtest/valleynet/near_s{seed}.bin"; Directory.CreateDirectory(Path.GetDirectoryName(path));
            var h = new float[n * n]; var w = new float[n * n]; var v = g.Valley;
            System.Threading.Tasks.Parallel.For(0, n, j => { for (int i = 0; i < n; i++) { float x = i - n / 2 + 0.5f, z = j - n / 2 + 0.5f; h[j * n + i] = v.Height(x, z); w[j * n + i] = v.WaterLevel(x, z); } });
            using (var bw = new BinaryWriter(File.Create(path)))
            {
                bw.Write(n); var pc = v.PondCentre; bw.Write(pc.x); bw.Write(pc.y);
                foreach (var f in h) bw.Write(f); foreach (var f in w) bw.Write(f);
                int rp = 0; for (int k = 0; k < v.RiverPoints; k++) { var p = v.RiverWorld(k); if (Mathf.Abs(p.x) < 500f && Mathf.Abs(p.y) < 500f) rp++; }
                bw.Write(rp); for (int k = 0; k < v.RiverPoints; k++) { var p = v.RiverWorld(k); if (Mathf.Abs(p.x) < 500f && Mathf.Abs(p.y) < 500f) { bw.Write(p.x); bw.Write(p.y); bw.Write(v.RiverBreak(k) ? 1 : 0); } }
            }
            Debug.Log($"BIOME near dump {path}");
        }
        // B2 walk: steps in the ground at 1 m across the 1 km round the spawn: a rise over 0.4 m between two points whose neighbours
        // both rise under 0.35 of it (a seam, not a slope); within 150 m and in all, and how many of them on walkable ground (under 26 deg)
        static string Seams(ValleyMap v)
        {
            const int n = 1000; var h = new float[n * n];
            System.Threading.Tasks.Parallel.For(0, n, j => { for (int i = 0; i < n; i++) h[j * n + i] = v.Height(i - n / 2 + 0.5f, j - n / 2 + 0.5f); });
            int near = 0, all = 0, walk = 0; string eg = "";
            for (int ax = 0; ax < 2; ax++)
                for (int a = 0; a < n; a++)
                    for (int b = 2; b < n - 2; b++)
                    {
                        float H(int t) => ax == 0 ? h[a * n + t] : h[t * n + a];
                        float m = Mathf.Abs(H(b + 1) - H(b)), s = Mathf.Max(Mathf.Abs(H(b) - H(b - 1)), Mathf.Abs(H(b + 2) - H(b + 1)));
                        if (m <= 0.4f || s >= 0.35f * m) continue;
                        all++; int x = ax == 0 ? b : a, z = ax == 0 ? a : b; if (Mathf.Abs(x - n / 2) <= 150 && Mathf.Abs(z - n / 2) <= 150) near++;
                        if (m > 1f) { walk++; if (walk <= 3) eg += $" ({x - n / 2},{z - n / 2}) {m:0.0} m;"; }
                    }
            return $"seams (steps over 0.4 m at 1 m): {near} within 150 m, {all} in the 1 km, {walk} of them over 1 m, e.g.{eg}";
        }
        public static void MapsAndQuit()
        {
            int code = 0; try { Maps(); } catch (System.Exception e) { Debug.LogException(e); code = 1; }
            EditorApplication.Exit(code);
        }
    }
}
