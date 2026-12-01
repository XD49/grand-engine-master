using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Director rule 17: visible layout geometry comes from the LD/Art Blender files, never from code boxes.
    // The files are world-aligned (1 unit = 1 m, Y up, pivot at the engine centre, south = -Z, east = +X), so they go in at the
    // origin with no rotation; the trays are one south-face module turned 90 degrees for each face.
    // COL_<part> meshes become hidden MeshColliders. If a file is missing the old code boxes stay, with a PLACEHOLDER log line.
    // Editor: loads the highest version of Assets/_Game/Art/Layout/<prefix>*.fbx. Builds: Resources/Layout/<prefix>* (not set up yet).
    public static class LayoutModels
    {
        public const string Outline = "PH_EngineOutline_s0", Gasket = "PH_Gasket_s0", Trays = "LD_Trays_Z2_s0";
        public static bool On => Knobs.GetI("layout_models", 1) == 1;
        const string Dir = "Assets/_Game/Art/Layout";
        static readonly Dictionary<string, GameObject> cache = new Dictionary<string, GameObject>();

        // a pinned version (knob <prefix knob> = N picks _vNN), else the highest; the Gasket is pinned to v05 (the 49 m lock: v06 is the far-wall reading)
        static int Pin(string prefix) => prefix == Gasket ? Knobs.GetI("gasket_model_ver", 5) : prefix == Outline ? Knobs.GetI("outline_model_ver", 0) : 0;
        public static GameObject Source(string prefix)
        {
            if (!On) return null;
            if (cache.TryGetValue(prefix, out var hit) && hit) return hit;
            int pin = Pin(prefix); string want = pin > 0 ? $"{prefix}_v{pin:00}" : null;
            GameObject best = null;
#if UNITY_EDITOR
            string bestName = null, bestPath = null;
            foreach (var g in UnityEditor.AssetDatabase.FindAssets(prefix + " t:Model", new[] { Dir }))
            {
                var p = UnityEditor.AssetDatabase.GUIDToAssetPath(g);
                var n = System.IO.Path.GetFileNameWithoutExtension(p);
                if (!n.StartsWith(prefix) || want != null && n != want) continue;
                if (bestName == null || string.CompareOrdinal(n, bestName) > 0) { bestName = n; bestPath = p; } // _v05 beats _v04
            }
            if (bestPath != null) best = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(bestPath);
#else
            foreach (var go in Resources.LoadAll<GameObject>("Layout"))
                if (go.name.StartsWith(prefix) && (want == null || go.name == want) && (best == null || string.CompareOrdinal(go.name, best.name) > 0)) best = go;
#endif
            cache[prefix] = best;
            return best;
        }

        // place a world-aligned model; null (and a PLACEHOLDER line) when the file is missing
        public static GameObject Place(string prefix, Transform parent, Quaternion rot, string tag = null, int colLayer = -1)
        {
            var src = Source(prefix);
            if (!src) { Placeholder(prefix); return null; }
            var go = Object.Instantiate(src, Vector3.zero, rot * src.transform.rotation);
            go.name = src.name + (tag != null ? "_" + tag : "");
            if (parent) go.transform.SetParent(parent, true);
            foreach (var mf in go.GetComponentsInChildren<MeshFilter>(true))
            {
                if (!mf.name.StartsWith("COL_")) continue;
                var r = mf.GetComponent<Renderer>(); if (r) r.enabled = false;
                var mc = mf.gameObject.AddComponent<MeshCollider>(); mc.sharedMesh = mf.sharedMesh;
                if (colLayer >= 0) mf.gameObject.layer = colLayer;
            }
            Telemetry.Log("layout_model", "model", src.name, "tag", tag ?? "");
            return go;
        }

        static readonly HashSet<string> warned = new HashSet<string>();
        public static void Placeholder(string what)
        {
            if (warned.Add(what)) Debug.Log($"PLACEHOLDER: no {what} model in {Dir}; code grey boxes stand in (rule 17)");
        }

        public static Transform Find(GameObject go, string name)
        {
            foreach (var t in go.GetComponentsInChildren<Transform>(true)) if (t.name == name) return t;
            return null;
        }

        // the trays module turned to face s (Grid.Dirs: the model is the south face, -Z)
        public static Quaternion FaceRot(int s) { var d = Grid.Dirs[s]; return Quaternion.LookRotation(-new Vector3(d.x, 0, d.y), Vector3.up); }

        // Ground holes: every trays mesh that dips below the ground (the basin pits, to -0.55) cuts its footprint out, on all 4 faces
        public static List<Rect> GroundHoles()
        {
            var holes = new List<Rect>();
            if (!Layout.TraysOn) return holes;
            var src = Source(Trays);
            if (!src) return holes;
            foreach (var r in src.GetComponentsInChildren<Renderer>(true))
            {
                if (r.name.StartsWith("COL_") || r.bounds.min.y > -0.1f) continue;
                var b = r.bounds;
                for (int s = 0; s < 4; s++)
                {
                    var q = FaceRot(s);
                    Vector3 a = q * new Vector3(b.min.x, 0, b.min.z), c = q * new Vector3(b.max.x, 0, b.max.z);
                    var rect = Rect.MinMaxRect(Mathf.Min(a.x, c.x), Mathf.Min(a.z, c.z), Mathf.Max(a.x, c.x), Mathf.Max(a.z, c.z));
                    bool dup = false;
                    foreach (var h in holes) if (h.Overlaps(rect) && Vector2.Distance(h.center, rect.center) < 0.01f) dup = true;
                    if (!dup) holes.Add(rect);
                }
            }
            return holes;
        }

        // A flat ground mesh over [min,max] with the holes cut out: the cut lines split it into cells, the cells inside a hole are dropped.
        // UVs are world metres / 2, so the 2x2 checker gives 1 m tiles with edges on the half metres (like the old plane).
        public static Mesh GroundMesh(Vector2 min, Vector2 max, List<Rect> holes)
        {
            var xs = new List<float> { min.x, max.x }; var zs = new List<float> { min.y, max.y };
            foreach (var h in holes) { xs.Add(h.xMin); xs.Add(h.xMax); zs.Add(h.yMin); zs.Add(h.yMax); }
            xs.Sort(); zs.Sort();
            var v = new List<Vector3>(); var uv = new List<Vector2>(); var tri = new List<int>();
            for (int i = 0; i + 1 < xs.Count; i++)
                for (int j = 0; j + 1 < zs.Count; j++)
                {
                    float x0 = xs[i], x1 = xs[i + 1], z0 = zs[j], z1 = zs[j + 1];
                    if (x1 - x0 < 1e-4f || z1 - z0 < 1e-4f || x0 < min.x || x1 > max.x || z0 < min.y || z1 > max.y) continue;
                    var c = new Vector2((x0 + x1) * 0.5f, (z0 + z1) * 0.5f);
                    bool hole = false; foreach (var h in holes) if (h.Contains(c)) { hole = true; break; }
                    if (hole) continue;
                    int k = v.Count;
                    v.Add(new Vector3(x0, 0, z0)); v.Add(new Vector3(x0, 0, z1)); v.Add(new Vector3(x1, 0, z1)); v.Add(new Vector3(x1, 0, z0));
                    foreach (var p in v.GetRange(k, 4)) uv.Add(new Vector2((p.x - 0.5f) * 0.5f, (p.z - 0.5f) * 0.5f));
                    tri.AddRange(new[] { k, k + 1, k + 2, k, k + 2, k + 3 });
                }
            var m = new Mesh { name = "GroundCut" };
            if (v.Count > 65000) m.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            m.SetVertices(v); m.SetUVs(0, uv); m.SetTriangles(tri, 0);
            m.RecalculateNormals(); m.RecalculateBounds();
            return m;
        }
    }
}
