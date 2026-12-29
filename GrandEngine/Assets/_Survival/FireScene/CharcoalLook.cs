using System;
using GE.Survival.Core;
using GE.Survival.Fire;
using UnityEngine;

[assembly: GE.Survival.Core.SheetRowsFrom(typeof(GE.Survival.FireScene.CharcoalLookRows))]

namespace GE.Survival.FireScene
{
    // CHARCOAL-LOOK-1: how a lump of charcoal is drawn. The hauled stone's broken shape (a stand-in, no new model), each lump of its own size and turn,
    // a dull grey-black with a little ash grey on it, so that its faces take the light. Only the look: the weight, the body and the fire are the piece's own.
    [Serializable]
    public sealed class CharcoalLookSettings
    {
        public float grey = 0.17f;
        public float ashGrey = 0.42f;
        public float ashShare = 0.25f;
        public float uneven = 0.3f;
    }

    static class CharcoalLookRows
    {
        static void Rows()
        {
            SheetRows.Where<CharcoalLookSettings>(() => new[] { CharcoalLook.S });
            SheetRows.H<CharcoalLookSettings>("fire.charcoal_grey", s => s.grey, (s, v) => s.grey = v);
            SheetRows.H<CharcoalLookSettings>("fire.charcoal_ash_grey", s => s.ashGrey, (s, v) => s.ashGrey = v);
            SheetRows.H<CharcoalLookSettings>("fire.charcoal_ash_share", s => s.ashShare, (s, v) => s.ashShare = v);
            SheetRows.H<CharcoalLookSettings>("fire.charcoal_uneven", s => s.uneven, (s, v) => s.uneven = v);
        }
    }

    public static class CharcoalLook
    {
        public const string Kind = "charcoal";
        // the place of its shape among the kinds of WoodDraw
        public const int Draw = 3;
        const int TexPx = 64;

        public static readonly CharcoalLookSettings S = new CharcoalLookSettings();

        public static bool Is(WoodPiece p) => p.Kind == Kind;

        // how many times its thickness, height and length this lump is drawn; always the same for the same lump
        public static Vector3 Size(int id)
        {
            float a = Mathf.Repeat(id * 0.618f, 1f);
            float b = Mathf.Repeat(id * 0.377f + 0.2f, 1f);
            float c = Mathf.Repeat(id * 0.719f + 0.5f, 1f);
            return new Vector3(1f + S.uneven * (2f * a - 1f), 1f + S.uneven * (2f * b - 1f), 1f + S.uneven * (2f * c - 1f));
        }

        // fit: the shape's own box made one metre. r: the piece's drawn radius
        public static Matrix4x4 Pose(WoodPiece p, Vector3 mid, Vector3 dir, float r, float len, Matrix4x4 fit)
        {
            var size = Size(p.Id);
            // a thin lump lies as low as a thick one: on the ground, not in the air
            mid.y -= r * (1f - Mathf.Min(size.x, size.y));
            var turn = Quaternion.AngleAxis(Mathf.Repeat(p.Id * 53f, 50f) - 25f, Vector3.up) * Quaternion.FromToRotation(Vector3.forward, dir) * Quaternion.Euler(0f, 0f, p.Id * 97f);
            return Matrix4x4.TRS(mid, turn, new Vector3(2f * r * size.x, 2f * r * size.y, len * size.z)) * fit;
        }

        // its snow cap, made to fit
        public static Matrix4x4 Cap(WoodPiece p, Vector3 mid, float r, Matrix4x4 cap)
        {
            var size = Size(p.Id);
            float k = Mathf.Min(size.x, size.y);
            return Matrix4x4.Translate(mid + Vector3.down * (r * (1f - k))) * Matrix4x4.Scale(new Vector3(k, k, k)) * Matrix4x4.Translate(-mid) * cap;
        }

        // the greys are in the picture on the shape: this only darkens it when wet
        public static Color Tint(in WoodSeg s) => Color.white * Mathf.Lerp(1f, 0.7f, Mathf.Clamp01(s.Wet / 0.5f));

        // the grey of one point: patches of ash on dull black, both a little uneven
        public static float Grey(int x, int y)
        {
            float patch = 0.65f * Noise(x, y, 16) + 0.35f * Noise(x, y, 6);
            float grain = Noise(x, y, 2);
            float ash = Mathf.Clamp01((patch - (1f - S.ashShare)) / 0.15f + 0.5f);
            return Mathf.Lerp(S.grey * (0.75f + 0.5f * grain), S.ashGrey * (0.85f + 0.3f * grain), ash);
        }

        // smooth noise from 0 to 1 that meets itself at the picture's edges, spread evenly over that range
        static float Noise(int x, int y, int cell)
        {
            int n = TexPx / cell;
            int i = x / cell % n;
            int j = y / cell % n;
            float u = x % cell / (float)cell;
            float v = y % cell / (float)cell;
            float low = Mathf.Lerp(Dot(i, j, cell), Dot((i + 1) % n, j, cell), u);
            float high = Mathf.Lerp(Dot(i, (j + 1) % n, cell), Dot((i + 1) % n, (j + 1) % n, cell), u);
            return Mathf.Lerp(low, high, v);
        }
        static float Dot(int i, int j, int cell)
        {
            unchecked
            {
                uint h = (uint)(i * 374761393 + j * 668265263 + cell * 974711);
                h = (h ^ (h >> 13)) * 1274126177u;
                return ((h ^ (h >> 16)) & 1023) / 1023f;
            }
        }

        public static Material Mat(Material wood)
        {
            var tex = new Texture2D(TexPx, TexPx, TextureFormat.RGB24, true) { name = "charcoal", wrapMode = TextureWrapMode.Repeat };
            for (int y = 0; y < TexPx; y++)
            {
                for (int x = 0; x < TexPx; x++)
                {
                    float g = Grey(x, y);
                    tex.SetPixel(x, y, new Color(g, g, g * 0.98f));
                }
            }
            tex.Apply();
            var mat = new Material(wood) { name = "charcoal" };
            mat.SetTexture("_BaseMap", tex);
            mat.SetTextureScale("_BaseMap", new Vector2(3f, 3f));
            mat.SetFloat("_Smoothness", 0.22f);
            return mat;
        }
    }
}
