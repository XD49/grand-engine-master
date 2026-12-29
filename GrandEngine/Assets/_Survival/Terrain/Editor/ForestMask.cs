using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Terrain.EditorTools
{
    // LAND-12K-1: why a place in the dead forest has no trees. For any seed and land: a map round the start, half a metre a pixel, and the counts.
    // The forest stands with nothing burnt and nothing kept free. Grey = trees may stand; blue = water; light blue = within 2 m of water; red = steeper than the forest allows; black = outside the forest; green = a tree.
    //   -executeMethod GE.Survival.Terrain.EditorTools.ForestMask.RunAndQuit -maskOut <folder> -maskSeed n [-maskBig]
    public static class ForestMask
    {
        const float MaxSlopeDeg = 32f; // DeadForest's own limit (private there); the mask is checked against the forest's trees below
        static string Arg(string n) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        public static void RunAndQuit()
        {
            int code = 1;
            try
            {
                string dir = Arg("-maskOut"); Directory.CreateDirectory(dir); int seed = int.Parse(Arg("-maskSeed")); bool big = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-maskBig") >= 0; string tag = $"{(big ? "12km" : "today")}_seed{seed}"; var o = new List<string>();
                var t = Object.Instantiate(AssetDatabase.LoadAssetAtPath<TerrainSettings>("Assets/_Survival/LoopScene/Settings/LoopTerrainSettings.asset")); t.shape.valley.land12k = big; t.shape.valley.deadForest = true;
                var at = t.StartPlaceM(seed); var g = t.GameLand(seed); var v = g.Valley; var f = v.Forest; f.Burnt = (x, z) => false; f.KeepFree = null;
                int Kind(float x, float z)
                {
                    if (f.Share(x, z) <= 0f) return 0; float h = v.Height(x, z); if (v.WaterLevel(x, z) > h) return 1;
                    float gx = (v.Height(x + 1f, z) - v.Height(x - 1f, z)) * 0.5f, gz = (v.Height(x, z + 1f) - v.Height(x, z - 1f)) * 0.5f; if (Mathf.Atan(Mathf.Sqrt(gx * gx + gz * gz)) * Mathf.Rad2Deg > MaxSlopeDeg) return 3;
                    return v.WaterWithin(x, z, 2f) ? 2 : 4;
                }
                var col = new[] { Color.black, new Color(0.1f, 0.3f, 0.9f), new Color(0.5f, 0.75f, 1f), new Color(0.85f, 0.2f, 0.15f), new Color(0.7f, 0.7f, 0.7f) }; const int n = 400; var tex = new Texture2D(n, n, TextureFormat.RGB24, false);
                for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) tex.SetPixel(i, j, col[Kind(at.x + (i - n / 2) * 0.5f, at.y + (j - n / 2) * 0.5f)]);
                int wrong = 0; var trees = f.Near(at.x, at.y, 140f); foreach (var q in trees) { if (Kind(q.Pos.x, q.Pos.y) != 4) wrong++; int i = Mathf.RoundToInt((q.Pos.x - at.x) * 2f) + n / 2, j = Mathf.RoundToInt((q.Pos.y - at.y) * 2f) + n / 2; if (i > 0 && j > 0 && i < n - 1 && j < n - 1) for (int a = 0; a < 2; a++) for (int b = 0; b < 2; b++) tex.SetPixel(i + a, j + b, new Color(0f, 0.55f, 0.1f)); }
                for (int k = 0; k < 720; k++) { float a = k * Mathf.PI / 360f; tex.SetPixel(n / 2 + Mathf.RoundToInt(28f * Mathf.Cos(a)), n / 2 + Mathf.RoundToInt(28f * Mathf.Sin(a)), Color.yellow); }
                tex.Apply(); File.WriteAllBytes(Path.Combine(dir, tag + "_tree_mask.png"), tex.EncodeToPNG());
                o.Add($"{tag}: the forest with nothing burnt, start {at.x:0}, {at.y:0}; the picture is 200 m wide, up = +z, the yellow ring is 14 m; {wrong} of {trees.Count} trees stand where this map says none may (0 = the map is the forest's own rule)");
                foreach (float r in new[] { 14f, 30f, 60f, 95f })
                {
                    var c = new int[5]; int all = 0; float lo = 1e9f, hi = -1e9f, deep = 0f, steep = 0f;
                    for (float z = -r; z <= r; z += 0.5f) for (float x = -r; x <= r; x += 0.5f) if (x * x + z * z < r * r) { float px = at.x + x, pz = at.y + z, h = v.Height(px, pz), w = v.WaterLevel(px, pz); all++; c[Kind(px, pz)]++; lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h); if (w > h) deep = Mathf.Max(deep, w - h); steep = Mathf.Max(steep, g.SlopeDeg(px, pz)); }
                    string P(int k) => $"{100f * c[k] / all:0.0} %"; o.Add($"  within {r:0} m: {f.Near(at.x, at.y, r).Count} trees; under water {P(1)}, within 2 m of water {P(2)}, steeper than {MaxSlopeDeg:0} degrees {P(3)}, outside the forest {P(0)}, trees may stand {P(4)}; ground {lo:0.0} to {hi:0.0} m, water up to {deep:0.00} m deep, steepest {steep:0} degrees; the land's water there: {g.Info(at.x, at.y, r).Water}");
                }
                File.WriteAllLines(Path.Combine(dir, tag + "_tree_mask.txt"), o); foreach (var s in o) Debug.Log("FMASK " + s); code = wrong == 0 ? 0 : 1;
            }
            catch (System.Exception e) { Debug.LogError("FMASK FAIL " + e); }
            EditorApplication.Exit(code);
        }
    }
}
