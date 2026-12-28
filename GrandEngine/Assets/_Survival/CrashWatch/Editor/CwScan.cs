using System.IO;
using System.Text;
using System.Threading.Tasks;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // WORLD-CW-1 probe: what the generator gives per seed (the highest ground, where, and the ground under the crash site)
    public static class CwScan
    {
        public const string TerrainPath = "Assets/_Survival/LoopScene/Settings/LoopTerrainSettings.asset";
        static string Out => Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/world/crash-watcher/"));

        public static void ScanAndQuit()
        {
            int code = 0;
            try
            {
                var t = AssetDatabase.LoadAssetAtPath<TerrainSettings>(TerrainPath);
                var sb = new StringBuilder();
                foreach (int seed in new[] { 1, 2, 3, 7, 42 }) sb.AppendLine(Scan(t, seed));
                Directory.CreateDirectory(Out); File.WriteAllText(Out + "scan.txt", sb.ToString()); Debug.Log("CWSCAN\n" + sb);
            }
            catch (System.Exception e) { Debug.LogException(e); code = 1; }
            EditorApplication.Exit(code);
        }

        static string Scan(TerrainSettings t, int seed)
        {
            var g = new TerrainGen(seed, t.shape) { Scale = TerrainOne.Scales[0] };
            var sb = new StringBuilder();
            var site = t.startSiteOn ? t.startSiteM : Vector2.zero; float h0 = g.Height(site.x, site.y);
            sb.AppendLine($"seed {seed}: start site ({site.x:0}, {site.y:0}) height {h0:0.0} m, slope {g.SlopeDeg(site.x, site.y):0.0} deg; valley up ({g.Axis.x:0.00}, {g.Axis.y:0.00})");
            foreach (float R in new[] { 1000f, 2000f, 4000f, 5000f })
            {
                float step = 16f; int n = Mathf.RoundToInt(2f * R / step) + 1; var hs = new float[n * n];
                Parallel.For(0, n, j => { for (int i = 0; i < n; i++) { float x = -R + i * step, z = -R + j * step; hs[j * n + i] = x * x + z * z <= R * R ? g.Height(x, z) : float.MinValue; } });
                int best = 0; for (int k = 1; k < hs.Length; k++) if (hs[k] > hs[best]) best = k;
                float bx = -R + (best % n) * step, bz = -R + (best / n) * step;
                float d = new Vector2(bx - site.x, bz - site.y).magnitude;
                // how wide the top is: the mean drop 100, 200, 400 m out
                string drops = "";
                foreach (float rr in new[] { 100f, 200f, 400f, 800f }) { float sum = 0f; for (int a = 0; a < 16; a++) { float an = a * Mathf.PI / 8f; sum += hs[best] - g.Height(bx + Mathf.Cos(an) * rr, bz + Mathf.Sin(an) * rr); } drops += $" {rr:0} m: {sum / 16f:0}"; }
                sb.AppendLine($"  within {R:0} m: top {hs[best]:0} m at ({bx:0}, {bz:0}), {hs[best] - h0:0} m above the site, {d:0} m from the site, bearing {Mathf.Atan2(bx - site.x, bz - site.y) * Mathf.Rad2Deg:0} deg; mean drop round it{drops}");
                if (R == 5000f) Map(hs, n, seed, site, R, new Vector2(bx, bz));
            }
            // the crash strip: v02 runs x 0..27, z -71..+40 from the spawn
            float lo = float.MaxValue, hi = float.MinValue, worst = 0f;
            for (float z = -72f; z <= 40f; z += 2f) for (float x = -4f; x <= 30f; x += 2f) { float h = g.Height(site.x + x, site.y + z); lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h); worst = Mathf.Max(worst, g.SlopeDeg(site.x + x, site.y + z, 2f)); }
            sb.AppendLine($"  crash strip (34 x 112 m at the site): ground {lo - h0:0.0} .. {hi - h0:+0.0;-0.0} m from the spawn's, steepest {worst:0.0} deg");
            return sb.ToString();
        }

        static void Map(float[] hs, int n, int seed, Vector2 site, float R, Vector2 top)
        {
            float lo = float.MaxValue, hi = float.MinValue; foreach (var v in hs) { if (v == float.MinValue) continue; lo = Mathf.Min(lo, v); hi = Mathf.Max(hi, v); }
            var tex = new Texture2D(n, n, TextureFormat.RGB24, false); var cs = new Color32[n * n];
            for (int k = 0; k < cs.Length; k++) { if (hs[k] == float.MinValue) { cs[k] = new Color32(20, 20, 30, 255); continue; } byte b = (byte)(255f * Mathf.InverseLerp(lo, hi, hs[k])); bool line = Mathf.Floor(hs[k] / 100f) != Mathf.Floor(hs[Mathf.Min(cs.Length - 1, k + 1)] / 100f); cs[k] = line ? new Color32(40, 60, 120, 255) : new Color32(b, b, b, 255); }
            void Dot(Vector2 p, Color32 c) { int i = Mathf.RoundToInt((p.x + R) / (2f * R) * (n - 1)), j = Mathf.RoundToInt((p.y + R) / (2f * R) * (n - 1)); for (int dj = -4; dj <= 4; dj++) for (int di = -4; di <= 4; di++) { int ii = i + di, jj = j + dj; if (ii >= 0 && jj >= 0 && ii < n && jj < n) cs[jj * n + ii] = c; } }
            Dot(site, new Color32(255, 40, 40, 255)); Dot(top, new Color32(255, 200, 0, 255));
            tex.SetPixels32(cs); tex.Apply(); Directory.CreateDirectory(Out); File.WriteAllBytes(Out + $"heights_seed{seed}_10km.png", tex.EncodeToPNG()); Object.DestroyImmediate(tex);
        }
    }
}
