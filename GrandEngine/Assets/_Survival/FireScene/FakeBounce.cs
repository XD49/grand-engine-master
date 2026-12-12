using UnityEngine;

namespace GE.Survival.FireScene
{
    // LOOK-TEST: a fake bounce for any light (the director asked for light that reacts to everything around it; URP has no
    // real-time GI for moving lights). Snow sends back about 80% of the light it gets, so every light carries a second light,
    // wide, soft and shadowless, for the light coming back off the snow:
    //   a point light (a fire, a torch): the bounce sits UNDER the snow, straight below it, so it lights what faces down and
    //     sideways (a body's front, the underside of logs, trunks) and not the snow itself (lit twice it would look like a hotspot);
    //   a spot (flashlight, lighthouse): the bounce sits just under the patch the beam hits, scaled by the beam's own light.
    // Colour = the light's x the snow's (white with a little blue). Reach = the light's x rangeMul. No shadow: it lights through
    // walls and from below through the ground's thin parts, the known leak.
    [DisallowMultipleComponent]
    public sealed class FakeBounce : MonoBehaviour
    {
        [Tooltip("Share of the light carried by the bounce")] [Range(0f, 1f)] public float share = 0.35f;
        [Tooltip("Bounce reach = the light's range x this")] public float rangeMul = 2.4f;
        [Tooltip("A point light's bounce reaches at least this x sqrt(intensity), m (a light kept short still lights the snow around it)")] public float minReach = 3.5f;
        [Tooltip("How far under the snow the bounce sits, m")] public float under = 0.45f;
        [Tooltip("Snow colour (what it sends back)")] public Color snow = new Color(0.92f, 0.95f, 1f);
        // the ground's top at (x, z); the scene sets it. Without it a physics ray is used (and no ground = no bounce).
        public static System.Func<float, float, float> GroundY;
        public Light Bounce => bounce;

        Light src, bounce;

        void OnEnable()
        {
            src = GetComponent<Light>();
            if (!bounce) { bounce = new GameObject(name + " bounce").AddComponent<Light>(); bounce.gameObject.hideFlags = HideFlags.DontSave; bounce.type = LightType.Point; bounce.shadows = LightShadows.None; }
            bounce.enabled = true;
        }
        void OnDisable() { if (bounce) bounce.enabled = false; }
        void OnDestroy() { if (bounce) Destroy(bounce.gameObject); }

        void LateUpdate()
        {
            if (!src || !bounce) return;
            bool lit = src.enabled && src.isActiveAndEnabled && src.intensity > 0.001f && src.range > 0.01f;
            if (!lit) { bounce.enabled = false; return; }
            var o = src.transform.position; Vector3 at; float gain, reach;
            if (src.type == LightType.Spot)
            {
                if (!Hit(o, src.transform.forward, src.range, out var hit)) { bounce.enabled = false; return; }
                float d = Vector3.Distance(o, hit), cone = Mathf.Tan(src.spotAngle * 0.5f * Mathf.Deg2Rad);
                // the light on the patch is I / d^2 over an area ~ (d tan)^2: the flux back is ~ I tan^2, faded toward the range end
                float fade = 1f - Mathf.Clamp01(d / src.range); gain = cone * cone * 4f * fade * fade;
                at = hit - Vector3.up * under; reach = Mathf.Max(2.5f, (d * cone * 2f + 1.5f) * rangeMul * 0.6f);
            }
            else
            {
                if (!Ground(o.x, o.z, o.y, out float gy)) { bounce.enabled = false; return; }
                float h = Mathf.Max(0f, o.y - gy);
                gain = 1f / (1f + 0.15f * h * h);                       // a light high up sends less of itself to the snow below it
                at = new Vector3(o.x, gy - under, o.z); reach = Mathf.Max(src.range * rangeMul, minReach * Mathf.Sqrt(src.intensity));
            }
            bounce.enabled = true; bounce.transform.position = at; bounce.range = reach;
            bounce.color = src.color * snow; bounce.intensity = src.intensity * share * gain;
        }

        static bool Ground(float x, float z, float fromY, out float y)
        {
            if (GroundY != null) { y = GroundY(x, z); return true; }
            if (Physics.Raycast(new Vector3(x, fromY + 0.5f, z), Vector3.down, out var h, 50f)) { y = h.point.y; return true; }
            y = 0f; return false;
        }

        // where a ray from o along f first meets the ground within range (marched on the ground height, then a physics ray)
        public static bool Hit(Vector3 o, Vector3 f, float range, out Vector3 hit)
        {
            if (GroundY != null)
            {
                float step = 0.4f, prev = 0f;
                for (float t = step; t <= range; t += step)
                {
                    var p = o + f * t;
                    if (p.y <= GroundY(p.x, p.z))
                    {
                        float a = prev, b = t; for (int k = 0; k < 6; k++) { float m = (a + b) * 0.5f; var q = o + f * m; if (q.y <= GroundY(q.x, q.z)) b = m; else a = m; }
                        hit = o + f * b; return true;
                    }
                    prev = t;
                }
            }
            if (Physics.Raycast(o, f, out var h, range)) { hit = h.point; return true; }
            hit = o + f * range; return false;
        }
    }
}
