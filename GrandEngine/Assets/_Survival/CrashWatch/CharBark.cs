using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.CrashWatch
{
    // CHAR-BARK-1 (Lead 12-30: the charred stumps and felled trunks read as flat black blocks). The project has no bark picture, so this one is made in code:
    // burnt bark in long split plates, dark in the splits, grey ash on some ridges. 128 px to the metre, the same all round. It gives back about 5% of the light, as real char does; the flat colour before it gave back 0.4%, which is why it read as a hole in the snow.
    public static class CharBark
    {
        const int N = 128, CX = 11, CY = 3; public const float TileM = 1f;
        static Texture2D tex;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Clear() { tex = null; }
        public static Texture2D Picture
        {
            get
            {
                if (tex) return tex;
                tex = new Texture2D(N, N, TextureFormat.RGBA32, true, true) { name = "charred bark (made in code)", wrapMode = TextureWrapMode.Repeat, filterMode = FilterMode.Bilinear, anisoLevel = 4 };
                var px = new Color32[N * N]; for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) { byte c = (byte)Mathf.RoundToInt(255f * Tone((x + 0.5f) / N, (y + 0.5f) / N)); px[y * N + x] = new Color32(c, c, c, 255); }
                tex.SetPixels32(px); tex.Apply(true, true); return tex;
            }
        }
        public static Material Make()
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "Charred wood (CHAR-BARK-1)" };
            m.SetColor("_BaseColor", new Color(0.19f, 0.175f, 0.168f).gamma); m.SetTexture("_BaseMap", Picture); m.SetFloat("_Smoothness", 0.04f); return m;
        }
        /// <summary>how many times the picture goes round a stem of this radius: whole, so it has no seam</summary>
        public static int Rounds(float r) => Mathf.Max(1, Mathf.RoundToInt(2f * Mathf.PI * r / TileM));

        /// <summary>a copy of an upright stem (its foot at 0, its axis +y) that carries the picture: every face gets its own corners</summary>
        public static Mesh Skin(Mesh src)
        {
            var v = src.vertices; var n = src.normals; var ix = src.triangles; float r = 0f; foreach (var p in v) r = Mathf.Max(r, new Vector2(p.x, p.z).magnitude); int round = Rounds(r);
            var V = new Vector3[ix.Length]; var Nm = new Vector3[ix.Length]; var U = new Vector2[ix.Length]; var I = new int[ix.Length];
            for (int t = 0; t < ix.Length; t += 3)
            {
                Vector3 a = v[ix[t]], b = v[ix[t + 1]], c = v[ix[t + 2]]; bool end = Mathf.Abs(Vector3.Cross(b - a, c - a).normalized.y) > 0.8f; float first = 0f;
                for (int k = 0; k < 3; k++)
                {
                    var p = v[ix[t + k]]; V[t + k] = p; Nm[t + k] = n.Length == v.Length ? n[ix[t + k]] : Vector3.up; I[t + k] = t + k;
                    if (end) { U[t + k] = new Vector2(p.x, p.z) / TileM; continue; }
                    float turn = Mathf.Atan2(p.z, p.x) / (2f * Mathf.PI); if (k == 0) first = turn; else turn += Mathf.Round(first - turn); // the face over the seam stays whole
                    U[t + k] = new Vector2(turn * round, p.y / TileM);
                }
            }
            var m = new Mesh { name = src.name + " (charred bark)" }; m.vertices = V; m.normals = Nm; m.uv = U; m.triangles = I; m.RecalculateBounds(); return m;
        }

        static float H(int a, int b, int k) { unchecked { uint x = (uint)(a * 73856093 ^ b * 19349663 ^ k * 83492791); x ^= x >> 13; x *= 0x5bd1e995; x ^= x >> 15; return (x & 0xffff) / 65535f; } }
        // a soft noise that meets itself at the picture's edges
        static float Soft(float u, float v, int cx, int cy, int k)
        {
            float x = u * cx, y = v * cy; int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y); float fx = x - i, fy = y - j; fx = fx * fx * (3f - 2f * fx); fy = fy * fy * (3f - 2f * fy);
            return Mathf.Lerp(Mathf.Lerp(H(i % cx, j % cy, k), H((i + 1) % cx, j % cy, k), fx), Mathf.Lerp(H(i % cx, (j + 1) % cy, k), H((i + 1) % cx, (j + 1) % cy, k), fx), fy);
        }
        static float Tone(float u, float v)
        {
            float cu = u * CX + (Soft(u, v, 6, 7, 5) - 0.5f) * 1.5f, cv = v * CY + (Soft(u, v, 11, 5, 6) - 0.5f) * 0.9f; int i = Mathf.FloorToInt(cu), j = Mathf.FloorToInt(cv); float d1 = 9f, d2 = 9f, own = 0f;
            for (int b = j - 1; b <= j + 1; b++) for (int a = i - 1; a <= i + 1; a++)
            {
                int wa = (a % CX + CX) % CX, wb = (b % CY + CY) % CY; float dx = a + 0.15f + 0.7f * H(wa, wb, 1) - cu, dy = (b + 0.15f + 0.7f * H(wa, wb, 2) - cv) * 0.8f, d = Mathf.Sqrt(dx * dx + dy * dy);
                if (d < d1) { d2 = d1; d1 = d; own = H(wa, wb, 3); } else if (d < d2) d2 = d;
            }
            float e = Mathf.SmoothStep(0f, 1f, (d2 - d1) / (0.18f + 0.5f * Soft(u, v, 7, 5, 9))), ash = Mathf.Max(0f, Soft(u, v, 4, 3, 7) - 0.55f) / 0.45f, g = 0.6f * Soft(u, v, 32, 6, 8) + 0.4f * Soft(u, v, 64, 20, 10);
            return Mathf.Clamp01(0.1f + (0.25f + 0.75f * e) * (0.14f + 0.26f * own + 0.7f * ash * g) * (0.35f + 1.3f * g));
        }
    }
}
