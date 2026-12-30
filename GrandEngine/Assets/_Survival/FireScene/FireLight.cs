using UnityEngine;

namespace GE.Survival.FireScene
{
    // FIRE-LIGHT-1 (home 12-29, director: "Yes fire light reach as far as it warmth"; home 12-30: the light near the fire never brighter
    // than today, and the burnt-out yellow round a fire mended). With fire.light_follows_warmth on, a flame's light on the snow ends where
    // its warmth ends. The warm edge (WoodFire.WarmEdgeM: where the felt gain falls to 0) is the master and is not changed; the light is.
    // What his eye sees is the light itself, not a share of the light at 1 m: on the night snow the fire's own light shows as long as it
    // lifts the snow by a step on the screen, and that step comes at about the same light for every fire (window check, 12-30: about
    // 0.004 of linear screen light for a 1 % step, small fire and big). So the light at the warm edge is set to fire.light_edge_seen
    // (lamp units: intensity x the floor's 1 / d^2 x cos, as URP lights the snow), and it falls off past it:
    //  - today's low lamp is turned down until alone it gives no more than that at the edge (a big fire's already reached past it), and
    //    never more than fire.light_near_most of today's at 0.5, 1 and 2 m;
    //  - a second, higher lamp over the fire (fire.light_far_height_x x the warm edge up, its range just past the edge) tops the edge
    //    up to the number where the low lamp alone falls short (a small fire's).
    // Off: FireView's light as before, to the last bit (the far light is not even made).
    // The light is round: the warm edge is round too (the pool's edge depends on kW only); wind and walls scale the warmth inside it
    // (WindShelter's heat keep), they do not move the edge.
    public sealed class FireLightSettings
    {
        [Tooltip("The far light's range = its distance to the snow at the warm edge x this (a point light fades to nothing at its range)")] public float rangeX = 1.3f;
        [Tooltip("The light on the snow at the warm edge, lamp units (intensity x 1 / d^2 x cos): the least he sees on the night snow (fitted on the card: the seen end on the warm edge)")] public float edgeLight = 0.048f;
        [Tooltip("The far light's height over the fire = the warm edge x this: higher is a flatter, broader pool (the falloff)")] public float farHeightX = 0.5f;
        [Tooltip("Near the fire (0.5, 1, 2 m) at most this share of today's light, the far light counted in (below 1 mends the burnt-out yellow)")] public float nearMost = 0.6f;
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
        /// <summary>From today's lamp (intensity i0 without its flicker, range r0, h0 up) and the warm edge: the share of today's intensity
        /// the near lamp keeps, and the far lamp: its intensity per unit of the near lamp's (kept) intensity, its range and its height.
        /// boost: the day's lift of the lamp (FireView.DayBoost), so the edge number holds the same share of it</summary>
        public static Plan For(float i0, float r0, float h0, float edgeM, float boost = 1f)
        {
            var p = new Plan { near = 1f }; if (edgeM <= 0.05f || r0 <= 0f || i0 <= 1e-4f) return p;
            h0 = Mathf.Max(0.05f, h0); float T = Mathf.Max(0f, S.edgeLight) * Mathf.Max(1f, boost), m = Mathf.Clamp01(S.nearMost);
            p.farH = Mathf.Max(0.5f, edgeM * Mathf.Max(0.05f, S.farHeightX)); p.farRange = Mathf.Sqrt(edgeM * edgeM + p.farH * p.farH) * Mathf.Max(1.05f, S.rangeX);
            float g0e = FloorLight(edgeM, h0, r0), gfe = FloorLight(edgeM, p.farH, p.farRange);
            // the near lamp: at most m, alone no more than T at the edge, and with the far lamp that tops the edge up no more than m of today near
            float n = m; if (g0e > 1e-9f) n = Mathf.Min(n, T / (i0 * g0e));
            if (gfe > 1e-9f) foreach (var d in NearAt)
            {
                float g0 = FloorLight(d, h0, r0), gf = FloorLight(d, p.farH, p.farRange), den = g0 - g0e * gf / gfe;
                if (den > 1e-9f) n = Mathf.Min(n, (m * g0 - T * gf / (gfe * i0)) / den);
            }
            n = Mathf.Clamp(n, 0.02f, 1f);
            float far = gfe > 1e-9f ? Mathf.Max(0f, T - n * i0 * g0e) / gfe : 0f;
            foreach (var d in NearAt) { float g0 = FloorLight(d, h0, r0), gf = FloorLight(d, p.farH, p.farRange); if (gf > 1e-9f) far = Mathf.Min(far, Mathf.Max(0f, (m - n) * i0 * g0 / gf)); }
            p.near = n; p.farPerNear = far / (n * i0); return p;
        }
        /// <summary>The light on the snow d m out: the near lamp (intensity nearI) and the far one as planned</summary>
        public static float Total(Plan p, float nearI, float r0, float h0, float d) => nearI * (FloorLight(d, Mathf.Max(0.05f, h0), r0) + p.farPerNear * FloorLight(d, p.farH, p.farRange));
    }

    // FIRE-LIGHT-1: runs last in the frame (after FireView and after the night look, LookTest 6200, has lifted the fire's lamp), so the
    // plan works on the lamp as it will be drawn: the near lamp turned down and a high far lamp, so the light at the warm edge is the
    // least he sees and falls off past it (FireLight.For). Planned on the lamp without its flicker: both lamps keep it. Made by FireView
    // only when the switch is first used; with it off it turns the far lamp off and changes nothing else.
    [DefaultExecutionOrder(10000)]
    public sealed class FireLightFollow : MonoBehaviour
    {
        public FireView View; Light far;
        public Light Far => far;
        void LateUpdate()
        {
            var v = View; var lamp = v ? v.Lamp : null; float fs = v ? v.WarmthShare : 0f;
            if (!FireLight.On || !lamp || !lamp.enabled || fs <= 0f || v.PoolM <= 0f) { if (far && far.enabled) far.enabled = false; return; }
            var pl = FireLight.For(lamp.intensity / Mathf.Max(0.05f, v.LastFlicker), lamp.range, lamp.transform.localPosition.y, v.PoolM, v.LastDayBoost); v.LastPlan = pl;
            lamp.intensity *= Mathf.Lerp(1f, pl.near, fs);
            float farI = Mathf.Min(FireLight.S.maxIntensity, lamp.intensity * pl.farPerNear * fs);
            if (!far && farI > 1e-3f)
            {
                far = new GameObject("Firelight far").AddComponent<Light>(); far.transform.SetParent(transform, false);
                far.type = LightType.Point; far.shadows = LightShadows.None; far.renderMode = LightRenderMode.ForcePixel;
            }
            if (!far) return;
            far.enabled = farI > 1e-3f; far.intensity = farI; far.range = pl.farRange; far.color = lamp.color; far.transform.localPosition = new Vector3(0f, pl.farH, 0f);
        }
    }
}
