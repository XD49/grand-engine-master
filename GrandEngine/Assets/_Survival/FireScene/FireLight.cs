using UnityEngine;

namespace GE.Survival.FireScene
{
    // FIRE-LIGHT-1 (home 12-29, director: "Yes fire light reach as far as it warmth"; home 12-30: the light near the fire never brighter
    // than today, and the burnt-out yellow round a fire mended). With fire.light_follows_warmth on, a flame's light on the snow ends where
    // its warmth ends. The warm edge (WoodFire.WarmEdgeM: where the felt gain falls to 0) is the master and is not changed; the light is.
    // A low point light falls off as 1 / d^3 on the snow, so no strength moves its seen end out (the end is read against the snow at 1 m):
    // the falloff is changed instead, by a second, higher light over the fire (fire.light_far_height_x x the warm edge up) whose pool is
    // broad and flat. Today's near light is turned down (fire.light_near_most of today's, at most) and the far one is set so that
    //  - the snow at the warm edge gets fire.light_edge_share of the light on the snow at 1 m (the one number fitted on the card,
    //    FireLightGate: the 5 % line PlayFixGate reads lands on the warm edge), and
    //  - the snow at 0.5, 1 and 2 m gets no more than fire.light_near_most of today's light there, the far light counted in.
    // Off: FireView's light as before, to the last bit (the far light is not even made).
    // The light is round: the warm edge is round too (the pool's edge depends on kW only); wind and walls scale the warmth inside it
    // (WindShelter's heat keep), they do not move the edge.
    public sealed class FireLightSettings
    {
        [Tooltip("The far light's range = its distance to the snow at the warm edge x this (a point light fades to nothing at its range)")] public float rangeX = 1.3f;
        [Tooltip("The light on the snow at the warm edge, as a share of the light on the snow at 1 m (fitted: the 5 % line on the edge)")] public float edgeShare = 0.05f;
        [Tooltip("The far light's height over the fire = the warm edge x this: higher is a flatter, broader pool (the falloff); raised by itself when a big fire's edge is too far for it")] public float farHeightX = 0.5f;
        [Tooltip("Near the fire (0.5, 1, 2 m) at most this share of today's light, the far light counted in (below 1 mends the burnt-out yellow)")] public float nearMost = 0.7f;
        [Tooltip("The far light at most this intensity (a huge fire stays a fire, not a flood lamp)")] public float maxIntensity = 60f;
    }

    public static class FireLight
    {
        public static bool On;
        public static readonly FireLightSettings S = new FireLightSettings();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() { On = false; }
        public static readonly float[] NearAt = { 0.5f, 1f, 2f };

        // URP's point light on a flat floor, d m out from a lamp h m up with this range: 1 / D^2 x cos (h / D) x (1 - (D^2 / r^2)^2)^2
        public static float FloorLight(float d, float h, float range)
        {
            float D2 = d * d + h * h; if (D2 < 1e-6f || range <= 0f) return 0f; float D = Mathf.Sqrt(D2), k = D2 / (range * range);
            float fade = Mathf.Clamp01(1f - k * k); return h / (D2 * D) * fade * fade;
        }

        public struct Plan { public float near, farPerNear, farRange, farH; }
        /// <summary>From today's lamp (range r0, h0 up) and the warm edge: the share of today's intensity the near lamp keeps, and the far
        /// lamp: its intensity per unit of the near lamp's (kept) intensity, its range and its height</summary>
        public static Plan For(float r0, float h0, float edgeM)
        {
            var p = new Plan { near = 1f }; if (edgeM <= 0.05f || r0 <= 0f) return p;
            h0 = Mathf.Max(0.05f, h0); float q = Mathf.Max(0f, S.edgeShare);
            p.farH = Mathf.Max(0.5f, edgeM * Mathf.Max(0.05f, S.farHeightX)); p.farRange = Mathf.Sqrt(edgeM * edgeM + p.farH * p.farH) * Mathf.Max(1.05f, S.rangeX);
            // a big fire's edge is far: a far lamp that low lights the edge under q of what it gives at 1 m, and no share of it makes the edge q. Raised until it can (at most 2 x the edge up)
            for (int up = 0; up < 40 && p.farH < 2f * edgeM && FloorLight(edgeM, p.farH, p.farRange) < 1.5f * q * FloorLight(1f, p.farH, p.farRange); up++)
            { p.farH *= 1.1f; p.farRange = Mathf.Sqrt(edgeM * edgeM + p.farH * p.farH) * Mathf.Max(1.05f, S.rangeX); }
            float g01 = FloorLight(1f, h0, r0), g0e = FloorLight(edgeM, h0, r0), gf1 = FloorLight(1f, p.farH, p.farRange), gfe = FloorLight(edgeM, p.farH, p.farRange);
            float den = gfe - q * gf1; float k = den > 1e-9f ? Mathf.Max(0f, q * g01 - g0e) / den : 0f;   // far per near: edge = q x (the light at 1 m)
            float keep = 1f; foreach (var d in NearAt) { float g0 = FloorLight(d, h0, r0), gf = FloorLight(d, p.farH, p.farRange); if (g0 + k * gf > 1e-9f) keep = Mathf.Min(keep, g0 / (g0 + k * gf)); }
            p.near = Mathf.Clamp01(Mathf.Clamp01(S.nearMost) * keep); p.farPerNear = k; return p;
        }
        /// <summary>The light on the snow d m out: the near lamp (intensity nearI) and the far one as planned</summary>
        public static float Total(Plan p, float nearI, float r0, float h0, float d) => nearI * (FloorLight(d, Mathf.Max(0.05f, h0), r0) + p.farPerNear * FloorLight(d, p.farH, p.farRange));
    }
}
