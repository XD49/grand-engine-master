using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Office brief 12 item 3: the M1 grey boxes (Art 3D stage 0, reports/Art - M1 building grey boxes s0.md, Building grey
    // boxes s0.md, Logistics grey boxes s0.md, Wall v3 grey box s0.md). Director rule 17: what you see comes from Art's files,
    // not code boxes. View-only (world rules 1-2): the sim, footprints, ports and timings don't change.
    // Each file is Assets/_Game/Art/Buildings/<Kind>/PH_<Kind>_s0_vNN.fbx, imported like the other Art FBXs (no Bake Axis
    // Conversion: front = +Z, origin = the view's root). A view calls Put() after making its code shapes: the code shapes keep their
    // colliders but stop drawing, and the model draws instead. The view then picks its moving parts (Head, Boom, Window, Dome,
    // Recipe, Filter, Corner) out of the model with Part(). No model, or building_models 0: the code shapes stay (PLACEHOLDER).
    // Editor: the highest _vNN in the folder; a knob <kind>_model_ver pins one. Builds: Resources/Buildings (not set up yet).
    public static class BuildingModels
    {
        public static bool On => Knobs.GetI("building_models", 1) == 1;
        const string Dir = "Assets/_Game/Art/Buildings";
        static readonly Dictionary<string, GameObject> cache = new Dictionary<string, GameObject>();
        static readonly HashSet<string> warned = new HashSet<string>();

        public static GameObject Source(string kind)
        {
            if (!On) return null;
            string prefix = $"PH_{kind}_s0";
            int pin = Knobs.GetI(kind.ToLowerInvariant() + "_model_ver", 0);
            string want = pin > 0 ? $"{prefix}_v{pin:00}" : null;
            string ck = prefix + "#" + pin; // keyed by the pin: the cache outlives Play mode when the domain doesn't reload
            if (cache.TryGetValue(ck, out var hit) && hit) return hit;
            GameObject best = null;
#if UNITY_EDITOR
            string bestName = null, bestPath = null;
            foreach (var g in UnityEditor.AssetDatabase.FindAssets(prefix + " t:Model", new[] { Dir + "/" + kind }))
            {
                var p = UnityEditor.AssetDatabase.GUIDToAssetPath(g);
                var n = System.IO.Path.GetFileNameWithoutExtension(p);
                if (!n.StartsWith(prefix + "_v") || want != null && n != want) continue;
                if (bestName == null || string.CompareOrdinal(n, bestName) > 0) { bestName = n; bestPath = p; }
            }
            if (bestPath != null) best = UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(bestPath);
#else
            foreach (var go in Resources.LoadAll<GameObject>("Buildings"))
                if (go.name.StartsWith(prefix + "_v") && (want == null || go.name == want) && (best == null || string.CompareOrdinal(go.name, best.name) > 0)) best = go;
#endif
            cache[ck] = best;
            return best;
        }

        // the model under the view's root; the code shapes already there stop drawing (their colliders stay). Null = no model.
        public static GameObject Put(string kind, Transform root)
        {
            var src = Source(kind);
            if (!src)
            {
                if (On && warned.Add(kind)) Debug.Log($"PLACEHOLDER: no Art model for {kind} in {Dir}/{kind}; code shapes stay");
                return null;
            }
            // brief 12b step 9: the code shapes go collider-only (their MeshRenderer + MeshFilter removed; transforms and colliders
            // stay, so the views still move them and the sim's hits still land). Anything with other parts (a TextMesh) is only hidden.
            // Knob code_shapes_collider_only 0 = hide them as before.
            bool strip = Knobs.Get("code_shapes_collider_only", 1f) >= 1f;
            foreach (var r in root.GetComponentsInChildren<Renderer>(true))
            {
                r.enabled = false;
                if (!strip || !(r is MeshRenderer)) continue;
                bool plain = true;
                foreach (var c in r.GetComponents<Component>()) if (!(c is Transform || c is MeshFilter || c is MeshRenderer || c is Collider)) { plain = false; break; }
                if (!plain) continue;
                var mf = r.GetComponent<MeshFilter>();
                if (Application.isPlaying) { Object.Destroy(r); if (mf) Object.Destroy(mf); } else { Object.DestroyImmediate(r); if (mf) Object.DestroyImmediate(mf); } // edit-mode tests build views too
            }
            var go = Object.Instantiate(src, root, false);
            go.name = "Model";
            // the FBX root keeps its own rotation and scale (Blender's Z-up comes in as a 90 deg X turn on the root, even with Bake Axis Conversion)
            go.transform.localPosition = Vector3.zero; go.transform.localRotation = src.transform.localRotation; go.transform.localScale = src.transform.localScale;
            foreach (var c in go.GetComponentsInChildren<Collider>(true)) Object.Destroy(c); // the code shapes are the colliders
            foreach (var mf in go.GetComponentsInChildren<MeshFilter>(true))
                if (mf.name.StartsWith("COL_")) { var r = mf.GetComponent<Renderer>(); if (r) r.enabled = false; }
            foreach (var t in go.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = root.gameObject.layer;
            return go;
        }

        // a named part of the model (the first match, depth first); Unity may append " 1" etc. to duplicates, so exact names only
        public static Transform Part(GameObject model, string name)
        {
            if (!model) return null;
            foreach (var t in model.GetComponentsInChildren<Transform>(true)) if (t.name == name) return t;
            return null;
        }
        // a moving part gets a plain pivot under the view root, so the view's code turns and moves it as it did its code shape
        // (the FBX root has a 90 deg X turn, so the part's own axes are not the view's). restYaw = the code angle Art's rest pose is
        // at; atRoot = the pivot sits on the root (for parts the code moves by localPosition), else on the part.
        public static Transform Pivot(Transform part, Transform root, float restYaw = 0f, bool atRoot = false)
        {
            if (!part) return null;
            var p = new GameObject("Pivot_" + part.name).transform;
            p.SetParent(root, false);
            p.localPosition = atRoot ? Vector3.zero : root.InverseTransformPoint(part.position);
            p.localRotation = Quaternion.Euler(0, restYaw, 0);
            p.gameObject.layer = root.gameObject.layer;
            part.SetParent(p, true);
            return p;
        }
        public static Renderer PartRenderer(GameObject model, string name)
        {
            var t = Part(model, name);
            return t ? t.GetComponent<Renderer>() : null;
        }
    }
}
