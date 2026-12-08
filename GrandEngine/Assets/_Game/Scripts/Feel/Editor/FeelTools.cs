using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace GrandEngine.Feel
{
    // FEEL-1c editor tool (batch mode friendly): the two screen overlays (frost, red edge) at strength 0.25 / 0.5 / 1, drawn over
    // a grey card and over a captured still, so they can be looked at without Play mode. It uses the game's own overlay textures,
    // rectangles and tints (Feel.EdgeTex / FrostRect / FrostTint / HurtTint) and blends them the way the screen does (linear light).
    // It is a model of the draw, not a capture of the running game.
    //   Unity -batchmode -projectPath GrandEngine -executeMethod GrandEngine.Feel.FeelTools.Overlays -quit
    public static class FeelTools
    {
        const string Out = "../reports/playtest/2026-12-09_feel1c_", Still = "../reports/playtest/2026-12-09_exp3_valley_a.png";

        [MenuItem("Grand Engine/Feel/Overlay sheet stills")]
        public static void Overlays()
        {
            Knobs.Reload(); var sb = new StringBuilder("FEEL-1c OVERLAYS\n");
            var still = File.Exists(Still) ? Load(Still) : null; if (!still) sb.Append("no still found at ").Append(Still).Append(": grey card only\n");
            foreach (float k in new[] { 0.25f, 0.5f, 1f })
                foreach (bool frost in new[] { true, false })
                {
                    string name = (frost ? "frost_" : "red_") + Mathf.RoundToInt(k * 100f).ToString("000");
                    sb.Append(name).Append(" card 1920x1080: ").Append(Draw(Card(1920, 1080), 1920, 1080, frost, k, Out + name + "_card1080.png")).Append('\n');
                    if (still) sb.Append(name).Append(" still 1280x720: ").Append(Draw(Fit(still, 1280, 720), 1280, 720, frost, k, Out + name + "_still720.png")).Append('\n');
                }
            sb.Append("red_100 card 1280x720: ").Append(Draw(Card(1280, 720), 1280, 720, false, 1f, Out + "red_100_card720.png")).Append('\n');
            Debug.Log(sb.ToString());
        }

        // draws one overlay over the base and saves it; returns what was measured on the way
        static string Draw(Color32[] bas, int w, int h, bool frost, float k, string path)
        {
            var tex = Feel.EdgeTex(frost); var tp = tex.GetPixels32(); int n = tex.width;
            Rect r = frost ? Feel.FrostRect(w, h, k) : new Rect(0, 0, w, h); Color tint = (frost ? Feel.FrostTint : Feel.HurtTint(k)).linear; float cap = frost ? Feel.FrostTint.a : Feel.HurtTint(k).a;
            float top = 0f, mid = 0f, clear = frost ? FeelCore.FrostClear : FeelCore.HurtClear, jump = 0f; var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
            {
                float prev = -1f;
                for (int x = 0; x < w; x++)
                {
                    float a = Sample(tp, n, (x + 0.5f - r.x) / r.width, (y + 0.5f - r.y) / r.height) * cap;
                    if (a > top) top = a;
                    if (Mathf.Abs((x + 0.5f) / w * 2f - 1f) <= clear && Mathf.Abs((y + 0.5f) / h * 2f - 1f) <= clear && a > mid) mid = a;
                    if (!frost && prev >= 0f && Mathf.Abs(a - prev) > jump) jump = Mathf.Abs(a - prev); // biggest step between two pixels side by side: a band would show here
                    prev = a;
                    Color b = ((Color)bas[y * w + x]).linear, o = Color.Lerp(b, tint, a).gamma; o.a = 1f; px[y * w + x] = o;
                }
            }
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false); t.SetPixels32(px); t.Apply();
            File.WriteAllBytes(path, t.EncodeToPNG()); Object.DestroyImmediate(t);
            return "top alpha " + top.ToString("0.000") + ", top alpha inside the clear middle " + mid.ToString("0.0000") + (frost ? "" : ", biggest step between neighbour pixels " + jump.ToString("0.0000"));
        }
        // bilinear, clamped: what the screen does when it stretches the texture
        static float Sample(Color32[] tp, int n, float u, float v)
        {
            if (u < 0f || u > 1f || v < 0f || v > 1f) return 0f;
            float fx = Mathf.Clamp(u * n - 0.5f, 0f, n - 1f), fy = Mathf.Clamp(v * n - 0.5f, 0f, n - 1f); int x0 = (int)fx, y0 = (int)fy, x1 = Mathf.Min(n - 1, x0 + 1), y1 = Mathf.Min(n - 1, y0 + 1);
            float tx = fx - x0, ty = fy - y0;
            return Mathf.Lerp(Mathf.Lerp(tp[y0 * n + x0].a, tp[y0 * n + x1].a, tx), Mathf.Lerp(tp[y1 * n + x0].a, tp[y1 * n + x1].a, tx), ty) / 255f;
        }
        // a mid grey card with a darker figure in the middle and a light floor band, so the clear middle and the edges can both be judged
        static Color32[] Card(int w, int h)
        {
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
            {
                float u = (x + 0.5f) / w, v = (y + 0.5f) / h; byte g = (byte)(v < 0.3f ? 150 : 118);
                if (Mathf.Abs(u - 0.5f) < 0.045f && v > 0.12f && v < 0.52f) g = 45;
                px[y * w + x] = new Color32(g, g, g, 255);
            }
            return px;
        }
        static Texture2D Load(string path) { var t = new Texture2D(2, 2, TextureFormat.RGBA32, false); t.LoadImage(File.ReadAllBytes(path)); return t; }
        static Color32[] Fit(Texture2D t, int w, int h)
        {
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) px[y * w + x] = t.GetPixelBilinear((x + 0.5f) / w, (y + 0.5f) / h);
            return px;
        }
    }
}
