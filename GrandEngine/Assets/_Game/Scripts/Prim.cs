using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine
{
    // Graybox geometry and URP materials made at runtime.
    public static class Prim
    {
        static Shader lit;
        static readonly Dictionary<Color, Material> cache = new Dictionary<Color, Material>();

        // Resources/GE_Lit_Emissive.mat keeps the Lit shader (and its emission variant) in builds.
        public static Shader Lit
        {
            get
            {
                if (lit != null && lit.isSupported) return lit;
                var keep = Resources.Load<Material>("GE_Lit_Emissive");
                lit = keep != null ? keep.shader : Shader.Find("Universal Render Pipeline/Lit");
                return lit;
            }
        }

        public static Material Mat(Color c, float smooth = 0.3f, float metal = 0f)
        {
            if (cache.TryGetValue(c, out var m) && m != null) return m; // entries die when Play mode ends without a domain reload
            m = new Material(Lit) { color = c };
            m.SetFloat("_Smoothness", smooth);
            m.SetFloat("_Metallic", metal);
            cache[c] = m;
            return m;
        }

        public static Material Emissive(Color baseColor)
        {
            var m = new Material(Lit) { color = baseColor };
            m.EnableKeyword("_EMISSION");
            m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            m.SetColor("_EmissionColor", Color.black);
            return m;
        }

        // Destroy that also works in edit mode (the batch checks build scenes without Play).
        public static void Kill(Object o) { if (Application.isPlaying) Object.Destroy(o); else Object.DestroyImmediate(o); }

        // Box with its pivot at the bottom centre (art spec convention).
        public static GameObject Box(string name, Transform parent, Vector3 size, Vector3 localPos, Color c, bool collider = true)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            if (!collider) Kill(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localScale = size;
            go.transform.localPosition = localPos + Vector3.up * size.y * 0.5f;
            go.GetComponent<Renderer>().sharedMaterial = Mat(c);
            return go;
        }

        public static GameObject Shape(PrimitiveType t, string name, Transform parent, Vector3 scale, Vector3 localPos, Color c, bool collider = false)
        {
            var go = GameObject.CreatePrimitive(t);
            go.name = name;
            if (!collider) Kill(go.GetComponent<Collider>());
            go.transform.SetParent(parent, false);
            go.transform.localScale = scale;
            go.transform.localPosition = localPos;
            go.GetComponent<Renderer>().sharedMaterial = Mat(c);
            return go;
        }

        public static float Gaussian(float mean, float sd)
        {
            float u1 = 1f - Random.value, u2 = Random.value;
            return mean + sd * Mathf.Sqrt(-2f * Mathf.Log(u1)) * Mathf.Sin(2f * Mathf.PI * u2);
        }
    }
}
