using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace GE.Survival.Terrain
{
    // BIOME-1: a STAND-IN surface on the open water (the pond, the oxbows, the beaver pond): one flat sheet per body at its level,
    // a marked flat blue-grey so it reads as "water goes here, look not done". No collider: you wade to the bed under it.
    public static class WaterSurfaces
    {
        public static readonly Color StandIn = new Color(0.28f, 0.42f, 0.52f);

        public static int Build(ValleyMap v, Transform parent, float step = 1f)
        {
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.SetColor("_BaseColor", StandIn); mat.SetFloat("_Smoothness", 0.85f); mat.SetFloat("_Metallic", 0f);
            int made = 0;
            for (int k = 0; k < v.WaterBodies; k++)
            {
                var box = v.WaterBox(k); float level = v.WaterLevelOf(k);
                int nx = Mathf.CeilToInt(box.width / step) + 1, nz = Mathf.CeilToInt(box.height / step) + 1;
                var wet = new bool[nx * nz];
                for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++)
                {
                    float x = box.x + i * step, z = box.y + j * step;
                    wet[j * nx + i] = Mathf.Abs(v.WaterLevel(x, z) - level) < 0.01f;
                }
                var vs = new List<Vector3>(); var tris = new List<int>(); var map = new int[nx * nz];
                for (int n = 0; n < map.Length; n++) map[n] = -1;
                int V(int i, int j)
                {
                    int n = j * nx + i; if (map[n] >= 0) return map[n];
                    map[n] = vs.Count; vs.Add(new Vector3(box.x + i * step, level + 0.02f, box.y + j * step)); return map[n];
                }
                for (int j = 0; j < nz - 1; j++) for (int i = 0; i < nx - 1; i++)
                {
                    // a quad when any corner is wet (the sheet reaches a little past the shore; the bank hides its edge)
                    if (!wet[j * nx + i] && !wet[j * nx + i + 1] && !wet[(j + 1) * nx + i] && !wet[(j + 1) * nx + i + 1]) continue;
                    int a = V(i, j), b = V(i + 1, j), c = V(i, j + 1), d = V(i + 1, j + 1);
                    tris.Add(a); tris.Add(c); tris.Add(b); tris.Add(b); tris.Add(c); tris.Add(d);
                }
                if (tris.Count == 0) continue;
                var mesh = new Mesh { name = "Water stand-in", indexFormat = vs.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
                mesh.SetVertices(vs); mesh.SetTriangles(tris, 0); mesh.RecalculateNormals(); mesh.RecalculateBounds();
                var go = new GameObject("Water (stand-in)"); go.transform.SetParent(parent, false);
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                var r = go.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = ShadowCastingMode.Off;
                made++;
            }
            return made;
        }
    }
}
