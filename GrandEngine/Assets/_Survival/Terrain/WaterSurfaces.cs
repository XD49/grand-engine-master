using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;
using UnityEngine.Rendering;

namespace GE.Survival.Terrain
{
    // BIOME-1: a STAND-IN surface on the open water (the pond, the oxbows, the beaver pond): one flat sheet per body at its level,
    // and a strip along the river at its falling level (the ground hides it on the banks). Frozen-over water has none (the ice and its
    // snow are the ground).
    // a marked flat blue-grey so it reads as "water goes here, look not done". No collider: you wade to the bed under it.
    public static class WaterSurfaces
    {
        public static readonly Color StandIn = new Color(0.28f, 0.42f, 0.52f);

        public static int Build(ValleyMap v, Transform parent, float step = 1f)
        {
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.SetColor("_BaseColor", StandIn); mat.SetFloat("_Smoothness", 0.85f); mat.SetFloat("_Metallic", 0f); mat.SetFloat("_Cull", 0f); // both faces: the river strip's winding follows its line
            int made = 0;
            for (int k = 0; k < v.WaterBodies; k++)
            {
                // ICE-WET-1: a frozen body keeps its sheet just under the ice (its open mouths show water)
                var box = v.WaterBox(k); float level = v.WaterLevelOf(k) - (v.WaterIceOf(k) ? 0.04f : 0f);
                int nx = Mathf.CeilToInt(box.width / step) + 1, nz = Mathf.CeilToInt(box.height / step) + 1;
                var wet = new bool[nx * nz];
                for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++)
                {
                    float x = box.x + i * step, z = box.y + j * step;
                    // only its open water (a mouth, a lead): the frozen part is drawn by the ground (ice, its snow)
                    wet[j * nx + i] = Mathf.Abs(v.WaterLevel(x, z, out float iceM, out _) - v.WaterLevelOf(k)) < 0.01f && iceM < GE.Survival.Core.GroundData.MinWalkIce;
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
            if (v.RiverPoints > 1)
            {
                var vs = new List<Vector3>(); var tris = new List<int>();
                for (int k = 0; k < v.RiverPoints; k++)
                {
                    var p = v.RiverWorld(k); var d = v.RiverWorld(Mathf.Min(k + 1, v.RiverPoints - 1)) - v.RiverWorld(Mathf.Max(k - 1, 0));
                    var side = new Vector2(-d.y, d.x).normalized * v.RiverHalfWidthAt(k); float y = v.RiverLevelAt(k) + (v.RiverFrozen ? -0.04f : 0.02f);
                    vs.Add(new Vector3(p.x - side.x, y, p.y - side.y)); vs.Add(new Vector3(p.x + side.x, y, p.y + side.y));
                    if (k > 0 && !v.RiverBreak(k - 1) && v.RiverWetAt(k - 1) && v.RiverWetAt(k)) { int a = 2 * k - 2; tris.Add(a); tris.Add(a + 1); tris.Add(a + 2); tris.Add(a + 2); tris.Add(a + 1); tris.Add(a + 3); }
                }
                var mesh = new Mesh { name = "River stand-in", indexFormat = vs.Count > 65000 ? IndexFormat.UInt32 : IndexFormat.UInt16 };
                mesh.SetVertices(vs); mesh.SetTriangles(tris, 0); mesh.RecalculateNormals(); mesh.RecalculateBounds();
                var go = new GameObject("River (stand-in)"); go.transform.SetParent(parent, false);
                go.AddComponent<MeshFilter>().sharedMesh = mesh;
                var r = go.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = ShadowCastingMode.Off;
                made++;
            }
            return made;
        }
    }
}
