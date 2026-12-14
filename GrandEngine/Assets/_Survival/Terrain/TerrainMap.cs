using System.IO;
using System.Threading.Tasks;
using UnityEngine;

namespace GE.Survival.Terrain
{
    // TERRAIN-1 judging view: a top-down picture of the land from the generator (height + slope), north up (+z).
    //   shading: hill shade lit from the north-west; tint from low grey-blue to high white
    //   slope: rubble a warm grey, rock a dark brown-grey (the same limits as the ground kinds)
    //   lines: a thin contour every 10 m, a stronger one every 50 m; a faint 100 m grid
    //   landforms (TERRAIN-1c): a tint by the blend weights (mountain foot green, cliff red, wide valley blue, narrow pass violet)
    //   marks: the start (red), the walkable patch's edge (yellow)
    public static class TerrainMap
    {
        public static Color32[] Pixels(TerrainGen g, float metres, int px, float patchSize, out float minH, out float maxH)
        {
            var h = new float[(px + 1) * (px + 1)]; float m = metres / px, x0 = -metres * 0.5f, z0 = -metres * 0.5f; int w = px + 1;
            var lf = new Color[w * w];
            Parallel.For(0, w, j =>
            {
                for (int i = 0; i < w; i++)
                {
                    var p = g.Sample(x0 + i * m, z0 + j * m); h[j * w + i] = p.Height;
                    if (g.Valley != null) { var c = SubTint(p.Sub); if (g.WaterLevel(x0 + i * m, z0 + j * m) > p.Height) c = WaterTint; c.a = 0.5f; lf[j * w + i] = c; }
                    else lf[j * w + i] = p.Basin * Basin + p.Foot * Foot + p.Cliff * Cliff + p.Wide * Wide + p.Pass * Pass;
                }
            });
            float lo = float.MaxValue, hi = float.MinValue; foreach (var v in h) { if (v < lo) lo = v; if (v > hi) hi = v; }
            minH = lo; maxH = hi;
            var cs = new Color32[px * px]; var sh = g.Shape;
            var light = new Vector3(-1f, 1.4f, 1f).normalized; float half = patchSize * 0.5f;
            Parallel.For(0, px, j =>
            {
                for (int i = 0; i < px; i++)
                {
                    float a = h[j * w + i], b = h[j * w + i + 1], c = h[(j + 1) * w + i];
                    var n = new Vector3(a - b, m, a - c).normalized;
                    float deg = Mathf.Acos(Mathf.Clamp01(n.y)) * Mathf.Rad2Deg;
                    float shade = 0.45f + 0.55f * Mathf.Clamp01(Vector3.Dot(n, light));
                    float t = Mathf.InverseLerp(lo, Mathf.Max(lo + 1f, hi), a);
                    var col = Color.Lerp(new Color(0.55f, 0.6f, 0.68f), new Color(0.97f, 0.97f, 0.98f), Mathf.Sqrt(t));
                    if (deg >= sh.rockFromDeg) col = new Color(0.42f, 0.37f, 0.34f);
                    else if (deg >= sh.rubbleFromDeg) col = Color.Lerp(col, new Color(0.7f, 0.64f, 0.58f), 0.7f);
                    // the landform tint (blended by the weights, so the soft borders between wedges show)
                    var tint = lf[j * w + i]; col = Color.Lerp(col, tint, g.Valley != null ? (tint == WaterTint ? 0.85f : 0.5f) : 0.33f); col.a = 1f;
                    col *= shade;
                    float x = x0 + i * m, z = z0 + j * m;
                    if (Crosses(a, b, c, 50f)) col = Color.Lerp(col, new Color(0.15f, 0.15f, 0.2f), 0.75f);
                    else if (Crosses(a, b, c, 10f)) col = Color.Lerp(col, new Color(0.2f, 0.2f, 0.25f), 0.35f);
                    if (Near(x, 100f, m) || Near(z, 100f, m)) col = Color.Lerp(col, new Color(0.3f, 0.5f, 0.8f), 0.18f);
                    bool edge = (Mathf.Abs(Mathf.Abs(x) - half) < m * 1.5f && Mathf.Abs(z) <= half) || (Mathf.Abs(Mathf.Abs(z) - half) < m * 1.5f && Mathf.Abs(x) <= half);
                    if (edge) col = new Color(0.95f, 0.8f, 0.1f);
                    if (x * x + z * z < 36f) col = new Color(0.9f, 0.1f, 0.1f);
                    col.a = 1f; cs[j * px + i] = col;
                }
            });
            return cs;
        }
        // landform tints (F3 legend): mountain foot green, cliff red, wide valley blue, narrow pass violet
        public static readonly Color Basin = new Color(0.95f, 0.8f, 0.35f), Foot = new Color(0.35f, 0.85f, 0.35f), Cliff = new Color(0.95f, 0.3f, 0.25f), Wide = new Color(0.3f, 0.55f, 0.95f), Pass = new Color(0.75f, 0.35f, 0.9f);
        // BIOME-1 sub-biome tints (F3 legend): burned brown, spruce dark green, open bog straw, wet flats teal, valley side grey-violet,
        // ravine purple, river ice pale blue; open water deep blue
        public static readonly Color[] SubTints = { new Color(0.5f, 0.38f, 0.3f), new Color(0.62f, 0.82f, 0.98f), new Color(0.4f, 0.72f, 0.72f), new Color(0.12f, 0.42f, 0.2f),
                                                    new Color(0.92f, 0.85f, 0.5f), new Color(0.66f, 0.62f, 0.74f), new Color(0.62f, 0.3f, 0.62f), new Color(0.2f, 0.4f, 0.8f) };
        public static readonly Color WaterTint = new Color(0.2f, 0.4f, 0.8f, 0.5f);
        public static Color SubTint(SubBiome b) => SubTints[(int)b];
        public static readonly string[] SubNames = { "B burned", "R river", "W wet flats", "S spruce", "O open bog", "V side", "G ravine", "water" };
        static bool Crosses(float a, float b, float c, float step) => Mathf.Floor(a / step) != Mathf.Floor(b / step) || Mathf.Floor(a / step) != Mathf.Floor(c / step);
        static bool Near(float v, float step, float m) { float r = Mathf.Repeat(v, step); return r < m || step - r < m; }

        // writes the picture as a PNG (main thread); returns the path
        public static string Save(TerrainGen g, float metres, int px, float patchSize, string path)
        {
            var tex = Save(g, metres, px, patchSize, path, true);
            Object.DestroyImmediate(tex);
            return path;
        }

        // the same, and hands back the picture (the caller owns it: F3 shows it on screen)
        public static Texture2D Save(TerrainGen g, float metres, int px, float patchSize, string path, bool keep)
        {
            var cs = Pixels(g, metres, px, patchSize, out float lo, out float hi);
            var tex = new Texture2D(px, px, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; tex.SetPixels32(cs); tex.Apply();
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Debug.Log($"TERRAIN map seed {g.Seed}: {metres:0} m across at {metres / px:0.0} m a pixel, heights {lo:0}..{hi:0} m -> {path}");
            return tex;
        }
        public static string DefaultPath(int seed) => Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/playtest/2026-12-14_terrain1", $"map_seed{seed}.png"));
        public static string ValleyPath(int seed) => Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/playtest/biome1", $"valley_seed{seed}.png"));
    }
}
