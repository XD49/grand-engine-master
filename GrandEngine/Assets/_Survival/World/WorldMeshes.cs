using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;
using MeshArrays = GE.Survival.Core.GroundChunks.MeshArrays;

namespace GE.Survival.World
{
    // Mesh arrays for the world: open lake water, the far land, a stand-in pine and rock. Plain C#, any thread.
    public static class WorldMeshes
    {
        // flat quads where all four corners hold lake water, a little under the ice top (seen only through holes)
        public static MeshArrays Water(GroundData d, int i0, int j0, int n, float below)
        {
            var vs = new List<Vector3>(); var tris = new List<int>();
            for (int j = j0; j < j0 + n; j++) for (int i = i0; i < i0 + n; i++)
            {
                if (!d.HasWater(i, j) || !d.HasWater(i + 1, j) || !d.HasWater(i, j + 1) || !d.HasWater(i + 1, j + 1)) continue;
                float y = d.WaterAt(i, j) - below; int b = vs.Count;
                var p = d.Origin;
                vs.Add(new Vector3(p.x + i * d.Cell, y, p.y + j * d.Cell)); vs.Add(new Vector3(p.x + (i + 1) * d.Cell, y, p.y + j * d.Cell));
                vs.Add(new Vector3(p.x + i * d.Cell, y, p.y + (j + 1) * d.Cell)); vs.Add(new Vector3(p.x + (i + 1) * d.Cell, y, p.y + (j + 1) * d.Cell));
                tris.Add(b); tris.Add(b + 2); tris.Add(b + 1); tris.Add(b + 1); tris.Add(b + 2); tris.Add(b + 3);
            }
            if (vs.Count == 0) return null;
            var ns = new Vector3[vs.Count]; var cs = new Color[vs.Count];
            for (int v = 0; v < ns.Length; v++) { ns[v] = Vector3.up; cs[v] = Color.white; }
            return new MeshArrays { Vertices = vs.ToArray(), Normals = ns, Colors = cs, Triangles = tris.ToArray() };
        }

        // the far land of one piece: a coarse grid of the generator's height, dropped a little so the real ground always wins
        public static MeshArrays FarTile(WorldGen g, int px, int pz, float cell, float drop, LookSettings look)
        {
            int n = Mathf.Max(1, Mathf.RoundToInt(g.PieceSize / cell)); float c = g.PieceSize / n;
            var o = g.PieceOrigin(px, pz); int w = n + 1;
            var hs = new float[w + 2, w + 2];
            for (int j = 0; j < w + 2; j++) for (int i = 0; i < w + 2; i++) hs[i, j] = g.Raw(o.x + (i - 1) * c, o.y + (j - 1) * c);
            var vs = new Vector3[w * w]; var ns = new Vector3[w * w]; var cs = new Color[w * w]; var tris = new int[n * n * 6];
            Color snow = GroundChunks.ToLinear(look.snow), rock = GroundChunks.ToLinear(look.rock);
            for (int j = 0; j < w; j++) for (int i = 0; i < w; i++)
            {
                int v = j * w + i;
                vs[v] = new Vector3(o.x + i * c, hs[i + 1, j + 1] - drop, o.y + j * c);
                var nn = new Vector3(hs[i, j + 1] - hs[i + 2, j + 1], 2f * c, hs[i + 1, j] - hs[i + 1, j + 2]).normalized;
                ns[v] = nn;
                cs[v] = Color.Lerp(snow, rock, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.8f, 0.6f, nn.y)));
            }
            int t = 0;
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++)
            {
                int a = j * w + i;
                tris[t++] = a; tris[t++] = a + w; tris[t++] = a + 1; tris[t++] = a + 1; tris[t++] = a + w; tris[t++] = a + w + 1;
            }
            return new MeshArrays { Vertices = vs, Normals = ns, Colors = cs, Triangles = tris };
        }

        // ---- stand-in things (flat shaded, vertex colour) ----
        sealed class Builder
        {
            public readonly List<Vector3> V = new List<Vector3>(); public readonly List<Vector3> N = new List<Vector3>();
            public readonly List<Color> C = new List<Color>(); public readonly List<int> T = new List<int>();
            public void Tri(Vector3 a, Vector3 b, Vector3 c, Color ca, Color cb, Color cc)
            {
                var n = Vector3.Cross(b - a, c - a).normalized; int i = V.Count;
                V.Add(a); V.Add(b); V.Add(c); N.Add(n); N.Add(n); N.Add(n); C.Add(ca); C.Add(cb); C.Add(cc);
                T.Add(i); T.Add(i + 1); T.Add(i + 2);
            }
            public Mesh Make(string name)
            {
                var m = new Mesh { name = name }; m.SetVertices(V); m.SetNormals(N); m.SetColors(C); m.SetTriangles(T, 0); m.RecalculateBounds(); return m;
            }
        }

        // a low pine: a short trunk and three stacked cones, snow on the upper half of each cone
        public static Mesh Tree(LookSettings look)
        {
            var b = new Builder(); const int seg = 7;
            Color bark = GroundChunks.ToLinear(new Color(0.3f, 0.29f, 0.28f)), needle = GroundChunks.ToLinear(new Color(0.3f, 0.33f, 0.31f)); // grey, washed out
            Color snow = GroundChunks.ToLinear(look != null ? look.snow : Color.white);
            for (int s = 0; s < seg; s++) // trunk
            {
                float a0 = s * Mathf.PI * 2f / seg, a1 = (s + 1) * Mathf.PI * 2f / seg; const float r = 0.2f, h = 1.6f;
                var p0 = new Vector3(Mathf.Cos(a0) * r, -0.5f, Mathf.Sin(a0) * r); var p1 = new Vector3(Mathf.Cos(a1) * r, -0.5f, Mathf.Sin(a1) * r);
                var q0 = p0 + Vector3.up * (h + 0.5f); var q1 = p1 + Vector3.up * (h + 0.5f);
                b.Tri(p0, q0, p1, bark, bark, bark); b.Tri(p1, q0, q1, bark, bark, bark);
            }
            float[] baseY = { 1.1f, 2.7f, 4.1f }, rad = { 1.7f, 1.3f, 0.85f }, hgt = { 3.0f, 2.6f, 2.4f };
            for (int c = 0; c < 3; c++)
            {
                var tip = new Vector3(0f, baseY[c] + hgt[c], 0f);
                for (int s = 0; s < seg; s++)
                {
                    float a0 = (s + c * 0.5f) * Mathf.PI * 2f / seg, a1 = (s + 1 + c * 0.5f) * Mathf.PI * 2f / seg;
                    var p0 = new Vector3(Mathf.Cos(a0) * rad[c], baseY[c], Mathf.Sin(a0) * rad[c]); var p1 = new Vector3(Mathf.Cos(a1) * rad[c], baseY[c], Mathf.Sin(a1) * rad[c]);
                    var m0 = Vector3.Lerp(p0, tip, 0.45f); var m1 = Vector3.Lerp(p1, tip, 0.45f);
                    b.Tri(p0, m0, p1, needle, needle, needle); b.Tri(p1, m0, m1, needle, needle, needle);
                    b.Tri(m0, tip, m1, snow, snow, snow);
                    b.Tri(p0, p1, new Vector3(0f, baseY[c], 0f), needle, needle, needle); // underside
                }
            }
            return b.Make("Stand-in pine");
        }

        // a lumpy rock: an octahedron split once, points pushed in and out by a hash, snow on the faces that look up
        public static Mesh Rock(LookSettings look, int variant)
        {
            var pts = new List<Vector3> { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };
            var faces = new List<int[]> { new[] { 2, 4, 0 }, new[] { 2, 0, 5 }, new[] { 2, 5, 1 }, new[] { 2, 1, 4 }, new[] { 3, 0, 4 }, new[] { 3, 5, 0 }, new[] { 3, 1, 5 }, new[] { 3, 4, 1 } };
            var mid = new Dictionary<long, int>(); var split = new List<int[]>();
            int Mid(int a, int c)
            {
                long key = a < c ? ((long)a << 32) | (uint)c : ((long)c << 32) | (uint)a;
                if (!mid.TryGetValue(key, out int m)) { m = pts.Count; pts.Add(((pts[a] + pts[c]) * 0.5f).normalized); mid[key] = m; }
                return m;
            }
            foreach (var f in faces)
            {
                int ab = Mid(f[0], f[1]), bc = Mid(f[1], f[2]), ca = Mid(f[2], f[0]);
                split.Add(new[] { f[0], ab, ca }); split.Add(new[] { f[1], bc, ab }); split.Add(new[] { f[2], ca, bc }); split.Add(new[] { ab, bc, ca });
            }
            for (int i = 0; i < pts.Count; i++)
            {
                float k = 0.75f + 0.5f * Noise.Hash01(variant, i, 0, 77);
                var p = pts[i] * k; p.y = p.y * 0.6f + 0.15f; pts[i] = p;
            }
            var b = new Builder();
            Color rock = GroundChunks.ToLinear(look != null ? look.rock : Color.gray), snow = GroundChunks.ToLinear(look != null ? look.snow : Color.white);
            foreach (var f in split)
            {
                Vector3 a = pts[f[0]], c1 = pts[f[1]], c2 = pts[f[2]];
                var n = Vector3.Cross(c1 - a, c2 - a).normalized; var col = n.y > 0.55f ? snow : rock;
                b.Tri(a, c1, c2, col, col, col);
            }
            return b.Make("Stand-in rock " + variant);
        }
    }
}
