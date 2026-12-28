using System.IO;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // CRASH-REBUILD-1 step 3: the layout of seeds 1 to 3 made with no Play, read against A2's ranges, and drawn from above (1 px = 0.5 m).
    public static class CwProbeLayout
    {
        const string Out = "../reports/world/crash-rebuild/";
        public static void Run()
        {
            int code = 0;
            try
            {
                var t = AssetDatabase.LoadAssetAtPath<TerrainSettings>(CwScan.TerrainPath); var site = t.startSiteOn ? new Vector3(t.startSiteM.x, 0f, t.startSiteM.y) : Vector3.zero;
                foreach (int seed in new[] { 1, 2, 3 })
                {
                    var g = new TerrainGen(seed, t.shape) { Scale = TerrainOne.Scales[0] }; g.Stamps = new LandStamps();
                    float wind = CrashLayout.WindTowardDeg(g, site); var l = CrashLayout.Make(g, site, wind);
                    Debug.Log("CW layout: " + l.Describe()); if (!l.Ok) code = 1;
                    float maxUp = 0f, maxDown = 0f, steep = 0f; var c = l.WakePut.At + l.UpSlide * 45f;
                    for (int j = -260; j <= 260; j++) for (int i = -260; i <= 260; i++) { float x = c.x + i * 0.5f, z = c.y + j * 0.5f, d = g.Height(x, z) - g.BareHeight(x, z); maxUp = Mathf.Max(maxUp, d); maxDown = Mathf.Min(maxDown, d); if (d != 0f) steep = Mathf.Max(steep, g.SlopeDeg(x, z, 0.5f)); }
                    Debug.Log($"CW layout: seed {seed}: the crash raises the land by up to {maxUp:0.00} m and cuts it by up to {-maxDown:0.00} m; the steepest shaped ground is {steep:0} degrees (rubble from 30, rock from 42; he walks 45)");
                    Draw(g, l, seed);
                }
                Debug.Log("CW layout: RESULT: " + (code == 0 ? "PASS" : "FAIL"));
            }
            catch (System.Exception e) { Debug.LogException(e); code = 1; }
            EditorApplication.Exit(code);
        }
        static void Draw(TerrainGen g, CrashLayout l, int seed)
        {
            const int N = 520; const float px = 0.5f; var c = l.WakePut.At + l.UpSlide * 45f; var tex = new Texture2D(N, N, TextureFormat.RGB24, false); var col = new Color[N * N];
            Vector2 W(int i, int j) => c + new Vector2((i - N / 2) * px, (j - N / 2) * px);
            for (int j = 0; j < N; j++) for (int i = 0; i < N; i++)
            {
                var w = W(i, j); float h = g.Height(w.x, w.y), hx = g.Height(w.x + 1f, w.y), hz = g.Height(w.x, w.y + 1f), d = h - g.BareHeight(w.x, w.y);
                float shade = Mathf.Clamp01(0.62f + (h - hx) * 0.9f + (hz - h) * 0.6f), tint = g.Stamps.TintAt(w.x, w.y); var k = new Color(shade, shade, shade * 1.03f) * (1f - 0.55f * tint);
                if (d > 0.02f) k = Color.Lerp(k, new Color(1f, 1f, 1f), Mathf.Clamp01(d) * 0.5f); else if (d < -0.02f) k = Color.Lerp(k, new Color(0.25f, 0.3f, 0.45f), Mathf.Clamp01(-d * 1.5f) * 0.6f);
                if (g.WaterLevel(w.x, w.y) > g.BareHeight(w.x, w.y) + 0.05f) k = new Color(0.1f, 0.25f, 0.5f);
                col[j * N + i] = k;
            }
            void Dot(Vector2 w, Color k, int r) { int ci = Mathf.RoundToInt((w.x - c.x) / px) + N / 2, cj = Mathf.RoundToInt((w.y - c.y) / px) + N / 2; for (int j = -r; j <= r; j++) for (int i = -r; i <= r; i++) { int x = ci + i, y = cj + j; if (x >= 0 && y >= 0 && x < N && y < N && i * i + j * j <= r * r) col[y * N + x] = k; } }
            void Line(Vector2 a, Vector2 b, Color k) { int n = Mathf.CeilToInt(Vector2.Distance(a, b) / (px * 0.5f)); for (int s = 0; s <= n; s++) Dot(Vector2.Lerp(a, b, s / (float)Mathf.Max(1, n)), k, 0); }
            foreach (var p in l.Puts)
            {
                var f = p.Fwd; var r = new Vector2(f.y, -f.x); var k = p.Wake ? new Color(1f, 0.85f, 0.2f) : p.WalkIn ? new Color(0.95f, 0.55f, 0.15f) : new Color(0.3f, 0.8f, 0.9f);
                var q = new[] { p.At + f * p.F.AlongLo + r * p.F.AcrossLo, p.At + f * p.F.AlongHi + r * p.F.AcrossLo, p.At + f * p.F.AlongHi + r * p.F.AcrossHi, p.At + f * p.F.AlongLo + r * p.F.AcrossHi };
                for (int e = 0; e < 4; e++) Line(q[e], q[(e + 1) % 4], k); Line(p.At, p.At + f * 4f, k);
            }
            foreach (var f in l.Fires) Dot(f.At, f.Kind == "hull" ? new Color(1f, 0.2f, 0.1f) : new Color(1f, 0.45f, 0.1f), 3);
            Dot(l.Stand, Color.green, 2); Dot(l.Pile, new Color(0.6f, 0.4f, 0.2f), 2); Dot(l.Site, Color.magenta, 3);
            var from = c + new Vector2(-110f, 110f); Line(from, from + CrashLayout.Dir(l.WindToward) * 18f, Color.cyan); Dot(from + CrashLayout.Dir(l.WindToward) * 18f, Color.cyan, 2); // the wind: the dot is where it blows to
            tex.SetPixels(col); tex.Apply(); string dir = Path.GetFullPath(Path.Combine(Application.dataPath, "..", Out)); Directory.CreateDirectory(dir); File.WriteAllBytes(Path.Combine(dir, $"layout_seed{seed}.png"), tex.EncodeToPNG()); Object.DestroyImmediate(tex);
        }
    }
}
