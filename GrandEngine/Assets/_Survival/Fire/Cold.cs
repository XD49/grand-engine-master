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
        [Header("NIGHT-1 two-stage cold (director 12-13): warmth like oxygen, then health. Off = Cold1 as before")]
        [Tooltip("Health under the warmth: at warmth 0 health drains; death at health 0 (off: death at warmth 0, Cold1)")] public bool healthOn;
        [Tooltip("At warmth 0, health drains this many times as fast as the warmth was falling")] public float healthDrainX = 2f;
        [Tooltip("Health comes back at this many points a second, only while warmth >= healthBackFromW and not losing")] public float healthBackPerS = 0.67f;
        [Tooltip("Health comes back only from this warmth up")] public float healthBackFromW = 50f;
        [Tooltip("Hard work multiplies the warmth loss by this (0.5 = half the loss while chopping, sawing, digging); 1 = off")] public float workDrainX = 1f;
        [Tooltip("Fire rewarm: by a fire you gain at least rewarmPerS x (the fire's heat / fullRewarmC), warmth points a second (0 = off)")] public float rewarmPerS = 0f;
        [Tooltip("The fire's heat (deg C added to the felt) that gives the full rewarm rate")] public float fullRewarmC = 20f;
        [Tooltip("Clothes: the warmth loss is divided by this (1 = as dressed today)")] public float insulation = 1f;
        [Tooltip("Heat carried on the body (a hot stone, a torch close), deg C added to the effective temperature")] public float carriedHeatC = 0f;
        [Tooltip("The first frost on the screen shows from this warmth (0 = from shiverAt, as Cold1)")] public float firstFrostAt = 0f;
        [Tooltip("With health on: health under which the legs stumble / crawl")] public float stumbleHealth = 60f, crawlHealth = 25f;
        [Tooltip("With health on: health after the placeholder death's wake")] public float wakeHealth = 50f;
        [Header("HARD-1 (director 12-13: warmth is a breath meter, the fire is the surface)")]
        [Tooltip("The fire's rewarm is added to the loss always (on: by a fire you fill up unless the wind strips its heat; off: the rewarm only sets a floor while gaining, as before)")] public bool rewarmAlways;
        [Tooltip("Running (over runMs) multiplies the warmth loss by this (hard breathing of cold air, sweat); 1 = off")] public float runDrainX = 1f;
        [Tooltip("Running counts from this speed, m/s")] public float runMs = 2.2f;
        [Header("COLD-ZERO-1 (director 12-13: the number on screen is the whole truth)")]
        [Tooltip("On: warmth a second = zeroK x the felt temperature shown (air - wind chill with shelter + fire heat). Below 0 drains, above 0 refills, 0 holds. Nothing else moves the bar (no sun, walking, work, running, rewarm, clothes). Off: the rule above")] public bool zeroRule;
        [Tooltip("Warmth points a second per deg C of felt (0.104: a full bar lasts 120 s at -8)")] public float zeroK = 0.104f;
    }

    public enum ColdStage { Warm = 0, Cold = 1, Shivering = 2, Freezing = 3, Collapse = 4, Dead = 5 }

    public static class Cold
    {
        public static float Effective(ColdSettings s, float feltC, float daylight, float sunShare, bool walking, bool working) =>
            feltC + s.sunC * Mathf.Clamp01(daylight) * Mathf.Clamp01(sunShare) + (working ? s.workC : walking ? s.walkC : 0f);
        // COLD-ZERO-1: warmth points a second from the felt number alone (linear, no cap)
        public static float ZeroRate(ColdSettings s, float feltC) => s.zeroK * feltC;
        // warmth points a second (negative = losing)
        public static float Rate(ColdSettings s, float effC)
        {
            float g = effC - s.neutralC;
            return g >= 0f ? s.gainX * s.k * Mathf.Pow(g, s.pow) : -s.k * Mathf.Pow(-g, s.pow) / Mathf.Max(0.05f, s.insulation);
        }
        // NIGHT-1: the full rate: work cuts the loss, a fire's heat gives at least the rewarm rate while gaining
        public static float Rate(ColdSettings s, float effC, bool working, float fireHeatC) => Rate(s, effC, working, false, fireHeatC);
        public static float Rate(ColdSettings s, float effC, bool working, bool running, float fireHeatC)
        {
            float r = Rate(s, effC + s.carriedHeatC);
            if (r < 0f && working) r *= s.workDrainX;
            if (r < 0f && running) r *= s.runDrainX;
            // HARD-1: the fire fills the breath: its rewarm is added to the loss (the wind's strip of the fire's heat decides who wins)
            if (s.rewarmAlways) return s.rewarmPerS > 0f && fireHeatC > 0f ? r + s.rewarmPerS * Mathf.Clamp01(fireHeatC / Mathf.Max(0.1f, s.fullRewarmC)) : r;
            if (r >= 0f && s.rewarmPerS > 0f && fireHeatC > 0f) r = Mathf.Max(r, s.rewarmPerS * Mathf.Clamp01(fireHeatC / Mathf.Max(0.1f, s.fullRewarmC)));
            return r;
        }
        // NIGHT-1: health a second: drains at warmth 0 (healthDrainX x the warmth loss), comes back slowly while warm and not losing
        public static float HealthRate(ColdSettings s, float warmth, float warmthRate)
        {
            if (warmth <= 0f && warmthRate < 0f) return warmthRate * s.healthDrainX;
            if (warmth >= s.healthBackFromW && warmthRate >= 0f) return s.healthBackPerS;
            return 0f;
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
            // NIGHT-1: an early first frost (a thin rim from firstFrostAt down to shiverAt)
            if (s.firstFrostAt > s.shiverAt && w >= s.shiverAt) return w >= s.firstFrostAt ? 0f : Mathf.Lerp(0.06f, 0.02f, (w - s.shiverAt) / (s.firstFrostAt - s.shiverAt));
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
