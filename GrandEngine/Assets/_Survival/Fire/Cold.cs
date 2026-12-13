using UnityEngine;

namespace GE.Survival.Fire
{
    // COLD-1 (director 12-12: "try without any gauge first, only cold overlay"): one hidden body number, warmth 100 (warm) .. 0 (dead).
    // Each second it moves by Rate(effective felt):
    //   effective = the felt temperature the game already computes (air, wind chill, wind shelter, fire heat)
    //             + sun warmth by day (sunC x daylight x how much sun the weather lets through)
    //             + the body's own heat: walking (walkC) or hard work (workC: swinging a tool, dragging, carrying a heavy load)
    //   gap = effective - neutralC; losing = k x gap^pow, gaining = gainX times faster (a fire warms you in about 2 min, not 15).
    // The power under 1 keeps a calm night and a blizzard night apart without making a blizzard instant.
    // Lead 12-12: a calm day must hold about steady while you walk or work (no fire-visit chore by day): the sun term does that,
    // the morning air (-22) is as cold as the night's, so felt alone could not tell day from night. Night and wind are what push.
    [System.Serializable]
    public sealed class ColdSettings
    {
        [Tooltip("Felt temperature at which a dressed body standing still neither loses nor gains, deg C")] public float neutralC = -10f;
        [Tooltip("Loss: warmth points a second at 1 deg under neutral (then x gap^pow)")] public float k = 0.043f;
        [Tooltip("Power on the gap (under 1: a blizzard is faster than a calm night, but not by the full temperature ratio)")] public float pow = 0.7f;
        [Tooltip("Gaining is this many times faster than losing")] public float gainX = 3f;
        [Tooltip("Walking adds this to the felt temperature, deg C")] public float walkC = 5f;
        [Tooltip("Hard work (a tool swing, dragging, a heavy load) adds this, deg C")] public float workC = 12f;
        [Tooltip("Full daylight in calm weather adds this (sun on dark clothes), deg C")] public float sunC = 8f;
        [Tooltip("Walking counts from this speed, m/s")] public float walkMs = 0.6f;
        [Tooltip("Carrying this many kg while walking counts as hard work")] public float heavyKg = 10f;
        [Tooltip("Stage borders (warmth): cold, shivering, freezing, collapse")] public float coldAt = 70f, shiverAt = 45f, freezeAt = 25f, collapseAt = 10f;
        [Tooltip("Walk speed share while freezing / collapsed")] public float freezeSpeed = 0.7f, collapseSpeed = 0.3f;
        [Tooltip("Shivering sways the aim (the director's test: switch off here)")] public bool aimSway = true;
        [Tooltip("Aim sway at full shiver, deg")] public float swayDeg = 0.45f;
        [Tooltip("PLACEHOLDER death (until the director rules): wake at the camp fire with this warmth")] public float wakeWarmth = 30f;
        [Tooltip("Warming up: the frost melts back at this many warmth points a second (colour comes back at once)")] public float frostMeltPerS = 5f;
        [Tooltip("Warming up: the legs come back at this many warmth points a second (after the colour and the frost)")] public float legsBackPerS = 1.2f;
    }

    public enum ColdStage { Warm = 0, Cold = 1, Shivering = 2, Freezing = 3, Collapse = 4, Dead = 5 }

    public static class Cold
    {
        public static float Effective(ColdSettings s, float feltC, float daylight, float sunShare, bool walking, bool working) =>
            feltC + s.sunC * Mathf.Clamp01(daylight) * Mathf.Clamp01(sunShare) + (working ? s.workC : walking ? s.walkC : 0f);
        // warmth points a second (negative = losing)
        public static float Rate(ColdSettings s, float effC)
        {
            float g = effC - s.neutralC;
            return g >= 0f ? s.gainX * s.k * Mathf.Pow(g, s.pow) : -s.k * Mathf.Pow(-g, s.pow);
        }
        public static float Step(ColdSettings s, float warmth, float effC, float dt) => Mathf.Clamp(warmth + Rate(s, effC) * dt, 0f, 100f);
        // seconds from one warmth to another at a steady effective temperature (infinite if it never gets there)
        public static float SecondsTo(ColdSettings s, float from, float to, float effC)
        {
            float r = Rate(s, effC); if (Mathf.Abs(r) < 1e-6f || (to - from) * r <= 0f) return float.PositiveInfinity;
            return (to - from) / r;
        }
        public static ColdStage StageOf(ColdSettings s, float w) =>
            w <= 0f ? ColdStage.Dead : w < s.collapseAt ? ColdStage.Collapse : w < s.freezeAt ? ColdStage.Freezing : w < s.shiverAt ? ColdStage.Shivering : w < s.coldAt ? ColdStage.Cold : ColdStage.Warm;
        // the screen: frost cover 0..0.7 of the way in from the edges (never reaching the crosshair), and how much colour drains 0..1
        public static float FrostCover(ColdSettings s, float w)
        {
            if (w >= s.shiverAt) return 0f;
            if (w >= s.freezeAt) return Mathf.Lerp(0.3f, 0.06f, (w - s.freezeAt) / (s.shiverAt - s.freezeAt));
            if (w >= s.collapseAt) return Mathf.Lerp(0.55f, 0.3f, (w - s.collapseAt) / (s.freezeAt - s.collapseAt));
            return Mathf.Lerp(0.7f, 0.55f, w / Mathf.Max(1e-3f, s.collapseAt));
        }
        public static float Drain(ColdSettings s, float w) => w >= s.shiverAt ? 0f : Mathf.Clamp01((s.shiverAt - w) / Mathf.Max(1e-3f, s.shiverAt - s.collapseAt * 0.5f));
        public static float Shiver(ColdSettings s, float w) => w >= s.shiverAt ? 0f : Mathf.Clamp01((s.shiverAt - w) / Mathf.Max(1e-3f, s.shiverAt - s.freezeAt));
        public static float SpeedShare(ColdSettings s, float legs) => legs >= s.freezeAt ? 1f : legs >= s.collapseAt ? s.freezeSpeed : s.collapseSpeed;
    }
}
