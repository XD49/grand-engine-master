using System.Collections.Generic;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.One;
using UnityEngine;

namespace GE.Survival.Camp
{
    // SCORCH (Lead 12-17): the ground in a fire's melt pit is darker than the frozen soil round it. One flat disc per pit, on the
    // ground surface, drawn MULTIPLY (it darkens what is under it, so the firelight and the night still light it): darkest at the
    // middle, none at the pit's edge, and none wherever snow lies (snow put back in the pit stays white). Drawing only.
    public sealed class PitScorch : MonoBehaviour
    {
        public CampSettings settings;
        const int Rings = 5, Segs = 24;
        WoodFireRig rig; OneRig one; Material mat; float nextT;
        readonly Dictionary<FirePits.Pit, (MeshFilter mf, float r)> discs = new Dictionary<FirePits.Pit, (MeshFilter, float)>();

        void Update()
        {
            if (!rig) { rig = GetComponent<WoodFireRig>(); one = FindAnyObjectByType<OneRig>(); }
            if (!settings || !rig || !rig.Ready || rig.W == null || one == null || one.Valley == null || one.Valley.Ground == null) return;
            if (Time.time < nextT) return; nextT = Time.time + 0.5f;
            var pits = rig.W.Pits.Pits;
            foreach (var p in pits)
            {
                float r = p.R - settings.scorchInsetM; if (r < 0.2f || p.Hollow) continue; // SMALL-HOLLOW-1: no disc over a small hollow, it would lie on the snow top above it
                if (!discs.TryGetValue(p, out var d)) { d = (Make(), -1f); discs[p] = d; }
                Draw(p, d.mf, r); discs[p] = (d.mf, r); // redrawn each half second: the snow under it changes (melts, is put back)
            }
            if (discs.Count > pits.Count) foreach (var k in new List<FirePits.Pit>(discs.Keys)) if (!pits.Contains(k)) { if (discs[k].mf) Destroy(discs[k].mf.gameObject); discs.Remove(k); }
        }

        MeshFilter Make()
        {
            if (!mat)
            {
                mat = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit")) { name = "pit scorch (multiply)" };
                mat.SetFloat("_Surface", 1f); mat.SetFloat("_Blend", 3f); // multiply
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.DstColor); mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.Zero);
                mat.SetInt("_ZWrite", 0); mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); mat.EnableKeyword("_ALPHAMODULATE_ON");
                mat.SetColor("_BaseColor", Color.white); mat.renderQueue = 2990;
            }
            var go = new GameObject("pit scorch"); go.transform.SetParent(transform, false); go.transform.position = Vector3.zero; go.transform.rotation = Quaternion.identity;
            var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterial = mat; mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; mr.receiveShadows = false;
            var mf = go.AddComponent<MeshFilter>(); mf.sharedMesh = new Mesh { name = "pit scorch" }; return mf;
        }

        readonly List<Vector3> vs = new List<Vector3>(); readonly List<Color> cs = new List<Color>(); readonly List<int> ts = new List<int>();
        void Draw(FirePits.Pit p, MeshFilter mf, float r)
        {
            var g = one.Valley.Ground; vs.Clear(); cs.Clear(); ts.Clear();
            void V(float x, float z, float edge)
            {
                float snow = g.SnowDepth(x, z), keep = Mathf.Max(Mathf.SmoothStep(0f, 1f, edge), Mathf.Clamp01(snow / 0.03f));
                vs.Add(new Vector3(x, g.SurfaceHeight(x, z) + 0.015f, z)); var c = Color.Lerp(settings.scorchShade, Color.white, keep); c.a = 1f; cs.Add(c);
            }
            V(p.At.x, p.At.y, 0f);
            for (int k = 1; k <= Rings; k++)
            {
                float rr = r * k / Rings, e = k / (float)Rings;
                for (int s = 0; s < Segs; s++) { float a = s * Mathf.PI * 2f / Segs; V(p.At.x + Mathf.Sin(a) * rr, p.At.y + Mathf.Cos(a) * rr, e * e); }
            }
            for (int s = 0; s < Segs; s++) { ts.Add(0); ts.Add(1 + s); ts.Add(1 + (s + 1) % Segs); }
            for (int k = 1; k < Rings; k++)
            {
                int a0 = 1 + (k - 1) * Segs, b0 = 1 + k * Segs;
                for (int s = 0; s < Segs; s++) { int s1 = (s + 1) % Segs; ts.Add(a0 + s); ts.Add(b0 + s); ts.Add(b0 + s1); ts.Add(a0 + s); ts.Add(b0 + s1); ts.Add(a0 + s1); }
            }
            var m = mf.sharedMesh; m.Clear(); m.SetVertices(vs); m.SetColors(cs); m.SetTriangles(ts, 0); m.RecalculateBounds();
        }
        void OnDestroy() { if (mat) Destroy(mat); foreach (var d in discs.Values) if (d.mf) { Destroy(d.mf.sharedMesh); Destroy(d.mf.gameObject); } }
    }
}
