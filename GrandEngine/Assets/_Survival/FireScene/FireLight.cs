using UnityEngine;

namespace GE.Survival.FireScene
{
    // FIRE-LIGHT-1 (home 12-29, director: "Yes fire light reach as far as it warmth"): with fire.light_follows_warmth on, a flame's light
    // on the snow ends where its warmth ends. The warm edge (WoodFire.WarmEdgeM: where the felt gain falls to 0) is the master and is not
    // changed; the light is moved: its range is the edge x fire.light_range_x, and its intensity is set so the snow at the edge gets the
    // same light (fire.light_edge_level, in the point light's own units: intensity x cos / distance^2 x the range fade) for every size.
    // The level is the one number fitted on the card (FireLightGate): the seen end on the snow (5 % above the dark, as PlayFixGate reads
    // it) lands on the warm edge. Off: FireView's light as before, to the last bit.
    // The light is round: the warm edge is round too (the pool's edge depends on kW only); wind and walls scale the warmth inside it
    // (WindShelter's heat keep), they do not move the edge.
    public sealed class FireLightSettings
    {
        [Tooltip("The light's range = the warm edge x this (the point light fades to nothing at its range)")] public float rangeX = 1.3f;
        [Tooltip("The light at the warm edge on flat snow: intensity x cos / d^2 x the range fade (fitted so the 5 % line is on the edge)")] public float edgeLevel = 0.05f;
        [Tooltip("At most this intensity (a huge fire stays a fire, not a flood lamp)")] public float maxIntensity = 60f;
    }

    public static class FireLight
    {
        public static bool On;
        public static readonly FireLightSettings S = new FireLightSettings();
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Reset() { On = false; }

        // URP's point light on a flat floor, d m out from a lamp h m up with this range: 1 / D^2 x cos (h / D) x (1 - (D^2 / r^2)^2)^2
        public static float FloorLight(float d, float h, float range)
        {
            float D2 = d * d + h * h; if (D2 < 1e-6f || range <= 0f) return 0f; float D = Mathf.Sqrt(D2), k = D2 / (range * range);
            float fade = Mathf.Clamp01(1f - k * k); return h / (D2 * D) * fade * fade;
        }
        /// <summary>The range and the intensity (before flicker and the day's boost) that put edgeLevel of light on the snow at the warm edge</summary>
        public static (float range, float intensity) Follow(float edgeM, float lampH)
        {
            float r = Mathf.Max(0.5f, edgeM * Mathf.Max(1.05f, S.rangeX)), geo = FloorLight(edgeM, Mathf.Max(0.05f, lampH), r);
            return (r, geo > 1e-6f ? Mathf.Min(S.maxIntensity, Mathf.Max(0f, S.edgeLevel) / geo) : 0f);
        }
    }
}
