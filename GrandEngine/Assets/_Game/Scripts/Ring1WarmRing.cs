using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // PLAY-2 item 5 (director 12-09: "a faint indicator how far the warmth in each area is"). Behind ring1_warm_ring (1).
    //   A soft band on the ground at the edge of every warm circle that gives off heat (the home heat source, each lit field
    //   burner: Heat.Points with heat > 0, so the bunk's own spot has none), gone when the source goes out. Faint on purpose
    //   (ring1_warm_ring_alpha): it must read as the warmth thinning on the snow, not as UI. The band is ring1_warm_ring_w wide,
    //   most of it inside the edge; it fades in the fog like the ground (a transparent particle-unlit mesh, fog on).
    public class WarmRingView : MonoBehaviour
    {
        public static bool On => Ring1.On && Knobs.GetI("ring1_warm_ring", 1) == 1;
        public static int Shown; // tests / stills: rings drawn last frame
        const int Segs = 96;
        class R { public GameObject g; public MeshFilter f; public float r = -1f, w = -1f; }
        readonly List<R> rings = new List<R>();
        Material mat;

        public static WarmRingView Make(Transform parent)
        {
            var g = new GameObject("WarmRings"); g.transform.SetParent(parent, false);
            return g.AddComponent<WarmRingView>();
        }

        void LateUpdate()
        {
            int n = 0;
            if (On)
                foreach (var p in Heat.Points)
                    if (p.heat > 0f && p.r > 0.5f) Draw(n++, p.pos, p.r);
            for (int i = n; i < rings.Count; i++) if (rings[i].g.activeSelf) rings[i].g.SetActive(false);
            Shown = n;
        }

        void Draw(int i, Vector3 c, float r)
        {
            while (rings.Count <= i)
            {
                var g = new GameObject("WarmRing"); g.transform.SetParent(transform, false);
                var mr = g.AddComponent<MeshRenderer>(); mr.sharedMaterial = Mat();
                mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; mr.receiveShadows = false;
                rings.Add(new R { g = g, f = g.AddComponent<MeshFilter>() });
            }
            var ring = rings[i];
            if (!ring.g.activeSelf) ring.g.SetActive(true);
            float w = Mathf.Max(0.1f, Knobs.Get("ring1_warm_ring_w", 2.5f));
            if (!Mathf.Approximately(ring.r, r) || !Mathf.Approximately(ring.w, w)) { ring.f.sharedMesh = Band(r, w, ring.f.sharedMesh); ring.r = r; ring.w = w; }
            ring.g.transform.position = new Vector3(c.x, 0.05f, c.z);
            var a = Mathf.Clamp01(Knobs.Get("ring1_warm_ring_alpha", 0.09f));
            var col = new Color(1f, 0.62f, 0.3f, a);
            if (mat.GetColor("_BaseColor") != col) mat.SetColor("_BaseColor", col);
        }

        // a flat band from r - 0.7w to r + 0.3w; v runs inner (0) to outer (1) and the texture's alpha peaks just inside the edge
        static Mesh Band(float r, float w, Mesh m)
        {
            if (m == null) m = new Mesh { name = "WarmBand" };
            float r0 = Mathf.Max(0.1f, r - 0.7f * w), r1 = r + 0.3f * w;
            var v = new Vector3[Segs * 2]; var uv = new Vector2[Segs * 2]; var t = new int[Segs * 6];
            for (int s = 0; s < Segs; s++)
            {
                float a = s * Mathf.PI * 2f / Segs, cs = Mathf.Cos(a), sn = Mathf.Sin(a);
                v[s * 2] = new Vector3(cs * r0, 0f, sn * r0); v[s * 2 + 1] = new Vector3(cs * r1, 0f, sn * r1);
                uv[s * 2] = new Vector2(0.5f, 0f); uv[s * 2 + 1] = new Vector2(0.5f, 1f);
                int n0 = s * 2, n1 = ((s + 1) % Segs) * 2;
                t[s * 6] = n0; t[s * 6 + 1] = n1 + 1; t[s * 6 + 2] = n0 + 1;
                t[s * 6 + 3] = n0; t[s * 6 + 4] = n1; t[s * 6 + 5] = n1 + 1;
            }
            m.Clear(); m.vertices = v; m.uv = uv; m.triangles = t; m.RecalculateNormals(); m.RecalculateBounds();
            return m;
        }

        Material Mat()
        {
            if (mat) return mat;
            var sh = Shader.Find("Universal Render Pipeline/Particles/Unlit") ?? Shader.Find("Sprites/Default");
            mat = new Material(sh);
            const int n = 32;
            var tex = new Texture2D(1, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.HideAndDontSave };
            for (int y = 0; y < n; y++)
            {
                float k = y / (n - 1f), peak = 0.7f; // the edge of the warmth sits at 0.7 of the band
                float a = k < peak ? Mathf.SmoothStep(0f, 1f, k / peak) : Mathf.SmoothStep(1f, 0f, (k - peak) / (1f - peak));
                tex.SetPixel(0, y, new Color(1f, 1f, 1f, a * a));
            }
            tex.Apply();
            mat.SetTexture("_BaseMap", tex); mat.mainTexture = tex;
            mat.SetFloat("_Surface", 1f); mat.SetOverrideTag("RenderType", "Transparent"); mat.renderQueue = 3000;
            mat.SetFloat("_SrcBlend", 5f); mat.SetFloat("_DstBlend", 10f); mat.SetFloat("_ZWrite", 0f); mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.SetColor("_BaseColor", new Color(1f, 0.62f, 0.3f, 0.22f));
            return mat;
        }
    }
}
