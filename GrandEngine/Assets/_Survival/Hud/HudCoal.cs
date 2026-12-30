using UnityEngine;

namespace GE.Survival.Hud
{
    // CHARCOAL: three broken lumps, near black with a little ash grey, the pack's and the bar's picture of charcoal, drawn in code. A stand-in until the Artist's file is in HudLook.things.
    public static class HudCoal
    {
        public const string Id = "charcoal";
        const int Px = 96;
        // each point of an edge is asked this many times across, so that the edges are smooth
        const int Fine = 3;
        // from below left, 0 to 1; the last lump lies in front
        static readonly Vector3[] Lumps = { new Vector3(0.33f, 0.40f, 0.25f), new Vector3(0.62f, 0.64f, 0.24f), new Vector3(0.67f, 0.30f, 0.24f) };
        const int Corners = 7;
        static Texture2D picture;

        public static Texture2D Picture
        {
            get
            {
                if (picture) return picture;
                picture = new Texture2D(Px, Px, TextureFormat.RGBA32, true) { name = "charcoal picture", wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
                for (int y = 0; y < Px; y++)
                {
                    for (int x = 0; x < Px; x++) picture.SetPixel(x, y, At(x, y));
                }
                picture.Apply();
                return picture;
            }
        }

        public static Color At(int x, int y)
        {
            float grey = 0f;
            int on = 0;
            for (int k = 0; k < Fine * Fine; k++)
            {
                float g = Grey(new Vector2(x + (k % Fine + 0.5f) / Fine, y + (k / Fine + 0.5f) / Fine) / Px);
                if (g < 0f) continue;
                grey += g;
                on++;
            }
            if (on == 0) return Color.clear;
            grey /= on;
            return new Color(grey, grey, grey, on / (float)(Fine * Fine));
        }

        // below 0: no lump here
        static float Grey(Vector2 at)
        {
            for (int n = Lumps.Length - 1; n >= 0; n--)
            {
                var mid = new Vector2(Lumps[n].x, Lumps[n].y);
                // the faces meet off the middle, up and to the left, where the light comes from
                var top = mid + new Vector2(-0.18f, 0.22f) * Lumps[n].z;
                for (int c = 0; c < Corners; c++)
                {
                    var a = Corner(n, c);
                    var b = Corner(n, (c + 1) % Corners);
                    if (Side(top, a, at) < 0f || Side(a, b, at) < 0f || Side(b, top, at) < 0f) continue;
                    float rim = Side(a, b, at) / (b - a).magnitude;
                    var face = ((a + b) * 0.5f - top).normalized;
                    float light = 0.5f + 0.5f * Vector2.Dot(face, new Vector2(-0.6f, 0.8f));
                    // the lit edge is pale, so that black lumps stand off the dark plate
                    if (rim < 0.012f) return Mathf.Lerp(0.05f, 0.45f, light);
                    // a little ash, more on the faces that look up
                    if (Ash(at) > 0.8f - 0.25f * light) return Mathf.Lerp(0.3f, 0.52f, light);
                    return Mathf.Lerp(0.07f, 0.27f, light);
                }
            }
            return -1f;
        }
        // smooth noise from 0 to 1, patches about a tenth of the picture wide
        static float Ash(Vector2 at)
        {
            var p = at * 11f;
            int i = Mathf.FloorToInt(p.x);
            int j = Mathf.FloorToInt(p.y);
            float u = p.x - i;
            float v = p.y - j;
            return Mathf.Lerp(Mathf.Lerp(Dot(i, j), Dot(i + 1, j), u), Mathf.Lerp(Dot(i, j + 1), Dot(i + 1, j + 1), u), v);
        }
        static float Dot(int i, int j) => Mathf.Repeat(i * 0.618f + j * 0.377f + i * j * 0.719f, 1f);
        static Vector2 Corner(int n, int c)
        {
            float turn = (c + 0.35f * Mathf.Repeat(n * 0.377f + c * 0.618f, 1f)) / Corners * 2f * Mathf.PI + n;
            float far = Lumps[n].z * (0.8f + 0.2f * Mathf.Repeat(n * 0.719f + c * 0.414f, 1f));
            return new Vector2(Lumps[n].x, Lumps[n].y) + new Vector2(Mathf.Cos(turn), Mathf.Sin(turn)) * far;
        }
        // above 0: p lies left of the line from a to b
        static float Side(Vector2 a, Vector2 b, Vector2 p) => (b.x - a.x) * (p.y - a.y) - (b.y - a.y) * (p.x - a.x);
    }
}
