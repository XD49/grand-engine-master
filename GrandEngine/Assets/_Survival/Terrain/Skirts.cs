using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Terrain
{
    // A short wall hanging down from the outer edge of the drawn ground ring, so no crack to the far land shows where the two meet
    // (the far land is a little lower and coarser there). Rebuilt when the ring changes; one mesh, no collider, no shadow.
    public sealed class Skirts : MonoBehaviour
    {
        public float Depth = 12f;
        GroundChunks chunks; LookSettings look; Mesh mesh; bool dirty;

        public void Build(GroundChunks near, LookSettings lk, Material mat)
        {
            chunks = near; look = lk;
            mesh = new Mesh { name = "Ring skirts", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            gameObject.AddComponent<MeshFilter>().sharedMesh = mesh;
            var mr = gameObject.AddComponent<MeshRenderer>(); mr.sharedMaterial = mat;
            mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            chunks.RingChanged += () => dirty = true; dirty = true;
        }
        void OnDestroy() { if (mesh) Destroy(mesh); }

        void LateUpdate() { using (pLate.Auto()) if (dirty && !chunks.ShiftedThisFrame) { dirty = false; Rebuild(); } }
        static readonly Unity.Profiling.ProfilerMarker pLate = new("GE.Skirts.Late");

        readonly List<Vector3> vs = new List<Vector3>(); readonly List<Vector3> ns = new List<Vector3>();
        readonly List<Color> cs = new List<Color>(); readonly List<Vector2> uv = new List<Vector2>(); readonly List<int> tris = new List<int>();

        void Rebuild()
        {
            vs.Clear(); ns.Clear(); cs.Clear(); uv.Clear(); tris.Clear();
            var d = chunks.Data; int c = chunks.CellsPerChunk;
            for (int cz = 0; cz < chunks.ChunksZ; cz++) for (int cx = 0; cx < chunks.ChunksX; cx++)
            {
                if (!chunks.Drawn(cx, cz)) continue;
                int i0 = cx * c, j0 = cz * c, i1 = Mathf.Min(i0 + c, d.Nx - 1), j1 = Mathf.Min(j0 + c, d.Nz - 1);
                if (!Drawn(cx - 1, cz)) Edge(d, i0, j0, i0, j1, new Vector3(-1f, 0f, 0f));
                if (!Drawn(cx + 1, cz)) Edge(d, i1, j0, i1, j1, new Vector3(1f, 0f, 0f));
                if (!Drawn(cx, cz - 1)) Edge(d, i0, j0, i1, j0, new Vector3(0f, 0f, -1f));
                if (!Drawn(cx, cz + 1)) Edge(d, i0, j1, i1, j1, new Vector3(0f, 0f, 1f));
            }
            mesh.Clear(); mesh.SetVertices(vs); mesh.SetNormals(ns); mesh.SetColors(cs); mesh.SetUVs(0, uv);
            mesh.SetTriangles(tris, 0, false); mesh.RecalculateBounds();
        }
        bool Drawn(int cx, int cz) => cx >= 0 && cz >= 0 && cx < chunks.ChunksX && cz < chunks.ChunksZ && chunks.Drawn(cx, cz);

        // a strip from (ia, ja) to (ib, jb) along one side; both faces drawn (two triangles each way)
        void Edge(GroundData d, int ia, int ja, int ib, int jb, Vector3 outward)
        {
            int n = Mathf.Max(Mathf.Abs(ib - ia), Mathf.Abs(jb - ja)), b = vs.Count;
            for (int k = 0; k <= n; k++)
            {
                int i = ia + (ib > ia ? k : 0), j = ja + (jb > ja ? k : 0);
                var p = d.PointAt(i, j);
                var col = look != null ? GroundChunks.ToLinear(GroundChunks.GroundColourAt(d, look, i, j)) : Color.grey;
                var nn = (Vector3.up + outward * 0.3f).normalized;
                vs.Add(p); vs.Add(p - new Vector3(0f, Depth, 0f));
                ns.Add(nn); ns.Add(nn); cs.Add(col); cs.Add(col); uv.Add(new Vector2(0f, 1f)); uv.Add(new Vector2(0f, 1f));
            }
            for (int k = 0; k < n; k++)
            {
                int a = b + 2 * k;
                tris.Add(a); tris.Add(a + 1); tris.Add(a + 2); tris.Add(a + 2); tris.Add(a + 1); tris.Add(a + 3);
                tris.Add(a); tris.Add(a + 2); tris.Add(a + 1); tris.Add(a + 2); tris.Add(a + 3); tris.Add(a + 1);
            }
        }
    }
}
