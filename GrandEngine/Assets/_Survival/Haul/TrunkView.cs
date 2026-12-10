using UnityEngine;

namespace GE.Survival.Haul
{
    // TRUNK-1: the grey box. One cylinder between the two ends (models come later from Art) and a dark ring at the held end.
    public sealed class TrunkView : MonoBehaviour
    {
        Transform body, end; Renderer endR;

        public static TrunkView Make(Transform parent)
        {
            var go = new GameObject("Trunk view"); go.transform.SetParent(parent, false); var v = go.AddComponent<TrunkView>();
            // washed-out grey-brown (the scene's look: everything grey, only fire saturated)
            v.body = Part(go.transform, PrimitiveType.Cylinder, "Trunk", new Color(0.80f, 0.74f, 0.66f), true);
            v.end = Part(go.transform, PrimitiveType.Cylinder, "Held end", new Color(0.62f, 0.57f, 0.50f), false); v.endR = v.end.GetComponent<Renderer>();
            return v;
        }
        static Transform Part(Transform parent, PrimitiveType t, string name, Color c, bool solid)
        {
            var go = GameObject.CreatePrimitive(t); go.name = name; go.transform.SetParent(parent, false);
            // the trunk is solid: the cylinder's own capsule (along y, scaled to radius r and the trunk's length) stops the walker
            var col = go.GetComponent<Collider>(); if (col && !solid) Object.Destroy(col);
            var r = go.GetComponent<Renderer>(); var sh = Shader.Find("Universal Render Pipeline/Lit");
            var m = sh ? new Material(sh) : new Material(r.sharedMaterial); if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c); m.color = c;
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.08f); r.sharedMaterial = m;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
            return go.transform;
        }

        public void Show(in Trunk t)
        {
            var axis = t.Head - t.Tail; float len = axis.magnitude; if (len < 1e-3f) return;
            var rot = Quaternion.FromToRotation(Vector3.up, axis / len);
            body.SetPositionAndRotation(t.Centre, rot); body.localScale = new Vector3(2f * t.Radius, len * 0.5f, 2f * t.Radius);
            end.SetPositionAndRotation(t.Head - axis / len * 0.15f, rot); end.localScale = new Vector3(2.15f * t.Radius, 0.08f, 2.15f * t.Radius);
            endR.enabled = t.Held;
        }
    }
}
