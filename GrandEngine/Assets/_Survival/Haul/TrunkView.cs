using UnityEngine;

namespace GE.Survival.Haul
{
    // TRUNK-1: the grey box. One cylinder between the two ends (models come later from Art) and a dark ring at the held end.
    public sealed class TrunkView : MonoBehaviour
    {
        Transform body, end; Renderer endR; Transform[] arms = new Transform[2];
        public Collider Solid => body ? body.GetComponent<Collider>() : null; // the trunk's capsule

        public static TrunkView Make(Transform parent)
        {
            var go = new GameObject("Trunk view"); go.transform.SetParent(parent, false); var v = go.AddComponent<TrunkView>();
            // washed-out grey-brown (the scene's look: everything grey, only fire saturated)
            v.body = Part(go.transform, PrimitiveType.Cylinder, "Trunk", new Color(0.80f, 0.74f, 0.66f), true);
            v.end = Part(go.transform, PrimitiveType.Cylinder, "Held end", new Color(0.62f, 0.57f, 0.50f), false); v.endR = v.end.GetComponent<Renderer>();
            for (int k = 0; k < 2; k++) v.arms[k] = Part(go.transform, PrimitiveType.Cylinder, "Arm (grey box)", new Color(0.78f, 0.78f, 0.79f), false);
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

        // FIRE-PLAY-2: burned in a fire or under burning oil: the grey box turns charcoal dark
        public void Char() { var r = body ? body.GetComponent<Renderer>() : null; if (!r) return; var c = new Color(0.30f, 0.27f, 0.25f); var m = r.material; if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c); m.color = c; }
        // the trunk, and while held two plain grey arms from the shoulders to the held end (so the hold reads; no rope, no rule)
        public void Show(in Trunk t, Vector3 feet, Vector3 facing)
        {
            facing.y = 0f; facing = facing.sqrMagnitude > 1e-4f ? facing.normalized : Vector3.forward; var right = Vector3.Cross(Vector3.up, facing);
            for (int k = 0; k < 2; k++)
            {
                var a = arms[k]; a.gameObject.SetActive(t.Held); if (!t.Held) continue;
                var sh = feet + Vector3.up * 1.35f + right * (k == 0 ? 0.2f : -0.2f);
                var grip = t.Head + right * (k == 0 ? 0.07f : -0.07f) + Vector3.up * t.Radius * 0.6f;
                var d = grip - sh; float l = d.magnitude; if (l < 1e-3f) { a.gameObject.SetActive(false); continue; }
                a.SetPositionAndRotation((sh + grip) * 0.5f, Quaternion.FromToRotation(Vector3.up, d / l)); a.localScale = new Vector3(0.07f, l * 0.5f, 0.07f);
            }
            Show(t);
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
