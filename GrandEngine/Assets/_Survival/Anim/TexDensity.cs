using System;
using UnityEngine;

namespace GE.Survival.Anim
{
    // TEX-2 part 2: texture density beside the character. The props' own models and atlases (the game's Resources copies of
    // Art's files), measured once in the editor (GE/Anim/Make density set): pixels per metre at the source size, from the mesh's
    // UV area against its world area. Smaller copies are real downscaled textures (TexSizes). Nothing is ever upscaled.
    [CreateAssetMenu(menuName = "Survival/Tex Density Set", fileName = "TexDensitySet")]
    public sealed class TexDensitySet : ScriptableObject
    {
        [Tooltip("The density every object should match in mode (a): the character at 1024, px/m (Art's TEX2 table: 330)")] public float target = 330f;
        [Tooltip("Mode (b), the old ladder: every prop at this size (the character stays at 1024)")] public int ladderProp = 512;
        [Tooltip("The character's size in both modes")] public int bodySize = 1024;
        [Tooltip("The character's px/m at its source size, measured from its mesh (read only, the tool fills it)")] public float bodyPxAtSource; public int bodySource;
        public DensityItem[] items = new DensityItem[0];
        [Tooltip("Gap between objects in the row, m (room for the character to stand between them)")] public float gap = 1.6f;
    }

    [Serializable]
    public sealed class DensityItem
    {
        public string name;
        public GameObject model;
        [Tooltip("The atlas the game uses now (the source: the largest there is)")] public Texture2D source;
        [Tooltip("Smaller real copies of the source, smallest first")] public Texture2D[] sizes = new Texture2D[0];
        [Tooltip("Read only, measured: px/m at the source size (area-weighted mean over the triangles), and the 10th-90th percentile")] public float pxAtSource, pxP10, pxP90;
        [Tooltip("Read only: the model's size, m (bounds)")] public Vector3 sizeM;
        [Tooltip("Renderers whose name holds this keep their own texture (e.g. the campfire's ember) and are not measured")] public string skipNode;
        public Texture2D skipTexture;

        public int SourcePx => source ? Mathf.Max(source.width, source.height) : 0;
        // the texture for a size: the source at or above its own size (never upscaled), else the copy of that size
        public Texture2D At(int px)
        {
            if (!source || px >= SourcePx) return source;
            foreach (var t in sizes) if (t && Mathf.Max(t.width, t.height) == px) return t;
            return source;
        }
    }

    // the pure rules (EditMode tests)
    public static class DensityMath
    {
        // the nearest power of two (in log terms: 790 -> 1024, 2485 -> 2048), at least 32
        public static int Pow2Near(float px) => px <= 32f ? 32 : 1 << Mathf.RoundToInt(Mathf.Log(px, 2f));

        // px/m of a texture `size` px when the source (sourcePx) gives pxAtSource
        public static float At(float pxAtSource, int sourcePx, int size) => sourcePx > 0 ? pxAtSource * size / sourcePx : 0f;

        public struct Pick { public int Want, Have; public bool Short => Have < Want; }
        // mode (a) same density: the power of two nearest to the target px/m; mode (b): the ladder size. Never above the source
        public static Pick Choose(int sourcePx, float pxAtSource, float target, bool same, int ladder)
        {
            int want = same ? (pxAtSource > 0f ? Pow2Near(sourcePx * target / pxAtSource) : sourcePx) : ladder;
            return new Pick { Want = want, Have = Mathf.Min(want, sourcePx) };
        }

        // texel density of a mesh: per triangle T x sqrt(UV area / world area) (T = the texture's px along u and v), mean
        // weighted by world area; also the 10th and 90th percentile of surface area. Triangles with no area are skipped
        public static float PxPerMetre(Vector3[] v, Vector2[] uv, int[] tri, Matrix4x4 toWorld, int texW, int texH, out float worldArea, out float p10, out float p90)
        {
            worldArea = 0f; p10 = p90 = 0f; if (v == null || uv == null || tri == null || uv.Length != v.Length) return 0f;
            int n = tri.Length / 3; var d = new float[n]; var a = new float[n]; double sum = 0, sw = 0; int k = 0;
            for (int i = 0; i + 2 < tri.Length; i += 3)
            {
                Vector3 p0 = toWorld.MultiplyPoint3x4(v[tri[i]]), p1 = toWorld.MultiplyPoint3x4(v[tri[i + 1]]), p2 = toWorld.MultiplyPoint3x4(v[tri[i + 2]]);
                float wa = Vector3.Cross(p1 - p0, p2 - p0).magnitude * 0.5f;
                Vector2 u0 = uv[tri[i]], u1 = uv[tri[i + 1]], u2 = uv[tri[i + 2]];
                float ua = Mathf.Abs((u1.x - u0.x) * (u2.y - u0.y) - (u2.x - u0.x) * (u1.y - u0.y)) * 0.5f * texW * texH;
                if (wa < 1e-9f || ua < 1e-9f) continue;
                d[k] = Mathf.Sqrt(ua / wa); a[k] = wa; sum += d[k] * wa; sw += wa; k++;
            }
            if (sw <= 0) return 0f;
            worldArea = (float)sw;
            var idx = new int[k]; for (int i = 0; i < k; i++) idx[i] = i;
            Array.Sort(idx, (x, y) => d[x].CompareTo(d[y]));
            double acc = 0; bool got10 = false;
            foreach (int i in idx) { acc += a[i]; if (!got10 && acc >= sw * 0.1) { p10 = d[i]; got10 = true; } if (acc >= sw * 0.9) { p90 = d[i]; break; } }
            return (float)(sum / sw);
        }
    }
}
