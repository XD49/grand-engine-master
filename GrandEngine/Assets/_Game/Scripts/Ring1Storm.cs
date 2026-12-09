using UnityEngine;

namespace GrandEngine
{
    // STORM-1: a storm every so often (ring 1 only, ring1_storm_on). The gap between storms is drawn from
    // ring1_storm_gap_min_s..max_s (12 to 20 min) and each lasts ring1_storm_len_min_s..max_s (3 to 5 min). The warning is
    // ring1_storm_warn_s (90 s) before, and it is visual only: the fog darkens and the snow goes sideways (Look ramps up to
    // ring1_storm_warn_look).
    // During the storm:
    //   - sight drops to ring1_storm_sight_m (8 m) round the player (IsoCamera.Fog)
    //   - warmth drains ring1_storm_cold_mult (x2) as fast (WarmthMeter)
    //   - stoves burn ring1_storm_fuel_mult (x1.5) as fast (Stove)
    //   - raids still come (Ring1Visits is not touched)
    // Sim data only; the view reads Look.
    public static class Storm
    {
        static float K(string n, float d) => Knobs.Get(n, d);
        public static bool Enabled => Ring1.On && (K("ring1_storm_on", 1f) > 0f || Weather.On); // WX-1: the weather brings storms (its blizzard)
        public static float WarnS => Mathf.Max(1f, K("ring1_storm_warn_s", 90f));
        public static float ToNext = -1f; // seconds until the next storm starts (-1 = not drawn yet)
        public static float Left;         // seconds left of the storm that is on (0 = none)
        public static int Count;          // storms so far (tests / telemetry)

        public static bool On => Enabled && Left > 0f;
        // TUNE-1 (c): in a blizzard the HUD gives nothing away about where things are (building state icons, Alt labels, spill counts,
        // wreck pins, enemy markers and edge arrows); bars, ammo and prompts stay. ring1_blizzard_hud_blind 0 = shown as before.
        public static bool HudBlind => On && K("ring1_blizzard_hud_blind", 1f) > 0.5f;
        public static bool Warning => Enabled && !On && ToNext >= 0f && ToNext <= WarnS;
        public static float ColdMult => On ? Mathf.Max(1f, K("ring1_storm_cold_mult", 2f)) : 1f;
        public static float FuelMult => On ? Mathf.Max(1f, K("ring1_storm_fuel_mult", 1.5f)) : 1f;
        // how much of the storm the world shows: 0 clear, ring1_storm_warn_look at the end of the warning, 1 in the storm
        public static float Look
        {
            get
            {
                if (On) return 1f;
                if (Warning) return Mathf.Clamp01(K("ring1_storm_warn_look", 0.5f)) * (1f - ToNext / WarnS);
                return 0f;
            }
        }

        public static void Reset() { ToNext = -1f; Left = 0f; Count = 0; }
        static float Draw(string lo, float dlo, string hi, float dhi) { float a = K(lo, dlo), b = Mathf.Max(a, K(hi, dhi)); return Random.Range(a, b); }
        static float Gap(bool first) { float f = K("ring1_storm_first_s", 0f); return first && f > 0f ? f : Draw("ring1_storm_gap_min_s", 720f, "ring1_storm_gap_max_s", 1200f); }

        // Fight's fixed step, beside Ring1Visits.Tick
        public static void Tick(float dt)
        {
            if (!Enabled || dt <= 0f) return;
            if (ToNext < 0f && Left <= 0f) ToNext = Gap(Count == 0);
            if (Left > 0f)
            {
                Left -= dt;
                if (Left <= 0f) { Left = 0f; ToNext = Gap(false); Telemetry.Log("storm_end", "n", Count); }
                return;
            }
            float was = ToNext; ToNext -= dt;
            if (was > WarnS && ToNext <= WarnS) Telemetry.Log("storm_warn", "in_s", Mathf.Round(WarnS));
            if (ToNext <= 0f)
            {
                ToNext = -1f; Left = Draw("ring1_storm_len_min_s", 180f, "ring1_storm_len_max_s", 300f); Count++;
                Telemetry.Log("storm_start", "n", Count, "len_s", Mathf.Round(Left));
            }
        }
        // dev / tests: the next storm `inS` seconds from now (0 = it starts on the next tick)
        public static void Force(float inS) { Left = 0f; ToNext = Mathf.Max(0.001f, inS); }
    }
}

