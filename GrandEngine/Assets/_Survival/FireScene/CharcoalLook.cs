using System;
using System.Collections.Generic;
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
        public float grey = 0.28f;
        public float ashGrey = 0.66f;
        public float ashShare = 0.4f;
        public float uneven = 0.3f;
        public float contact = 1.25f;
        public float glow = 3f;
        public float flame = 0.25f;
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
            SheetRows.H<CharcoalLookSettings>("fire.charcoal_contact", s => s.contact, (s, v) => s.contact = v);
            SheetRows.H<CharcoalLookSettings>("fire.charcoal_glow", s => s.glow, (s, v) => s.glow = v);
            SheetRows.H<CharcoalLookSettings>("fire.charcoal_flame", s => s.flame, (s, v) => s.flame = v);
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

        // the greys are in the picture on the shape: this makes one lump lighter than the next, so a heap reads as lumps, and darkens it when wet
        public static Color Tint(WoodPiece p, in WoodSeg s)
        {
            float own = 0.75f + 0.5f * Mathf.Repeat(p.Id * 0.618f + 0.3f, 1f);
            return Color.white * (own * Mathf.Lerp(1f, 0.7f, Mathf.Clamp01(s.Wet / 0.5f)));
        }

        // the dark where it touches the snow, a stand-in for a soft shadow: its own shape pressed flat, twice (k 0 the dark inner one, 1 the paler rim)
        public static Matrix4x4 Contact(WoodPiece p, Vector3 ground, Vector3 up, Vector3 dir, float r, float len, int k, Matrix4x4 fit)
        {
            var size = Size(p.Id);
            float wide = k == 0 ? S.contact : 1f + 2.2f * (S.contact - 1f);
            float thick = k == 0 ? 0.024f : 0.014f;
            var along = Vector3.ProjectOnPlane(dir, up);
            if (along.sqrMagnitude < 1e-6f) along = Vector3.ProjectOnPlane(Vector3.forward, up);
            var turn = Quaternion.AngleAxis(Mathf.Repeat(p.Id * 53f, 50f) - 25f, up) * Quaternion.LookRotation(along, up);
            return Matrix4x4.TRS(ground, turn, new Vector3(2f * r * size.x * wide, thick, len * size.z * wide)) * fit;
        }
        public static Color ContactTint(int k) => Color.white * (k == 0 ? 0.4f : 1.25f);

        // charcoal burns with little flame. The wood in the same fire keeps its own; a lump under it shows none
        public static void Low(WoodFire w, WoodGroup g, FireView v, ref Burn.Look look)
        {
            float coalKw = 0f;
            float allKw = 0f;
            foreach (var f in v.Feet) allKw += f.Kw;
            foreach (var p in w.Pieces)
            {
                if (!Is(p) || p.Held != g.Held) continue;
                foreach (var s in p.S)
                {
                    if (s.S != SegState.Burning) continue;
                    int at = v.Feet.FindIndex(f => f.At == s.At);
                    if (at < 0) continue;
                    var foot = v.Feet[at];
                    coalKw += foot.Kw;
                    // a flame's height goes with its heat to the power 0.4
                    foot.Kw *= Mathf.Pow(S.flame, 2.5f);
                    v.Feet[at] = foot;
                    coals.Add(s.At);
                }
            }
            if (coalKw > 0f)
            {
                float wood = Mathf.Clamp01(1f - coalKw / Mathf.Max(1e-4f, allKw));
                bool mixed = v.Feet.Count > coals.Count;
                look.FlameM *= mixed ? Mathf.Pow(wood, 0.4f) : S.flame;
                if (mixed) v.Feet.RemoveAll(f => coals.Contains(f.At));
            }
            coals.Clear();
        }
        static readonly HashSet<Vector3> coals = new HashSet<Vector3>();

        // where it glows when it burns: bright cracks, hottest in their middle, in a crust that stays dark
        public static float Crack(int x, int y)
        {
            float line = 1f - Mathf.Abs(0.7f * Noise(x, y, 16) + 0.3f * Noise(y, x, 8) - 0.5f) / 0.11f;
            return 0.03f + 0.97f * Mathf.Pow(Mathf.Clamp01(line), 1.5f);
        }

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
            var hot = new Texture2D(TexPx, TexPx, TextureFormat.RGB24, true) { name = "charcoal glow", wrapMode = TextureWrapMode.Repeat };
            var tex = new Texture2D(TexPx, TexPx, TextureFormat.RGB24, true) { name = "charcoal", wrapMode = TextureWrapMode.Repeat };
            for (int y = 0; y < TexPx; y++)
            {
                for (int x = 0; x < TexPx; x++)
                {
                    float g = Grey(x, y);
                    tex.SetPixel(x, y, new Color(g, g, g * 0.98f));
                    float c = Crack(x, y);
                    hot.SetPixel(x, y, new Color(c, c, c));
                }
            }
            tex.Apply();
            hot.Apply();
            var mat = new Material(wood) { name = "charcoal" };
            mat.SetTexture("_BaseMap", tex);
            // the glow's picture lies as the greys do: the shader has one tiling for both
            mat.SetTextureScale("_BaseMap", new Vector2(3f, 3f));
            mat.SetTexture("_EmissionMap", hot);
            mat.SetFloat("_Smoothness", 0.22f);
            return mat;
        }
        public static void Drop(Material mat)
        {
            if (!mat) return;
            UnityEngine.Object.Destroy(mat.GetTexture("_BaseMap"));
            UnityEngine.Object.Destroy(mat.GetTexture("_EmissionMap"));
            UnityEngine.Object.Destroy(mat);
        }
    }
}
