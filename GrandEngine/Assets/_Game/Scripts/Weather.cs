using UnityEngine;

namespace GrandEngine
{
    // WX-1 (Coder 3, approved 12-09): weather as STATES, each state one row of numbers, one owner blending them.
    //   Behind ring1_weather_on (ships 0: nothing changes).
    //
    // The table lives in knobs.csv: ring1_wx_<state>_<column>. A cell that has no knob is "as the game sets it today",
    // so the night row is empty: night = today's dusk, untouched (director 12-09). Adding a state = a row name here, its knobs,
    // and its weight in Weights(). The view (WeatherLook) blends the rows for sight, sky, light, snow, sound; the sim reads the
    // same rows for what the weather does to the world (today: cold and fuel). Nothing asks "is it a blizzard?"; things read
    // the blended numbers.
    //
    // The clock: one cycle = ring1_wx_day_min of day + ring1_wx_night_min of night. The evening and dawn turns
    // (ring1_wx_turn_min each) sit inside those times: the last turn of the day eases day into night, the last turn of the night
    // eases night into day. T = 0 is morning (the dawn turn just done). Sim data, ticked in Fight's fixed step beside the storm,
    // saved with the world. Night does nothing to gameplay yet (Lead call 12-09): it is a look.
    //
    // The blizzard is STORM-1's storm (Ring1Storm: gap, length, warning): its weight is the storm's look. By day it goes to the
    // white air, at night it keeps today's darkening (Lead call).
    public static class Weather
    {
        public static int OnForTest = -1; // tests: 1 = on, 0 = off, -1 = the knob
        public static bool On => Ring1.On && (OnForTest >= 0 ? OnForTest == 1 : Knobs.Get("ring1_weather_on", 0f) > 0.5f);

        // ---- the table ----
        public const int Day = 0, Night = 1, BlizzardDay = 2, BlizzardNight = 3;
        public static readonly string[] States = { "day", "night", "blizzard_day", "blizzard_night" };
        public enum C
        {
            air_r, air_g, air_b, air_mult,   // the air: fog, sky and the far snow are this one colour (x air_mult)
            sky_top,                          // the sky overhead, times the air (1 = flat, today 0.8 at dusk)
            start_m, sight_m,                 // fog starts this far from the camera; everything is the air this far beyond the player
            sun, sun_r, sun_g, sun_b, shadow, // the sun's strength, colour and shadow strength
            ambient,                          // the ambient light, times the air colour
            ground,                           // how much pale snow ground takes the air's colour (0..1)
            snow_mult, fall_mult, wind_ms,    // snowfall times, fall speed times, sideways wind m/s
            flake_grey, flake_alpha, flake_size, streak, flake_max_screen, // the flakes
            edge,                             // the whiter haze at the screen edges (0..1)
            cold, fuel,                       // SIM: warmth drains this many times as fast; stoves burn this many times as fast
            wind_sound,                       // the wind loop's level (0..1)
            smoke, glow,                      // part 2: smoke columns over lit fires (0..1); small lights (masts, eyes) glow this many times
        }
        public static readonly int Cols = System.Enum.GetValues(typeof(C)).Length;
        public static string Key(int state, C c) => "ring1_wx_" + States[state] + "_" + c;
        // a cell: its knob, or NaN = "as the game sets it today"
        public static float Cell(int state, C c) => Knobs.Get(Key(state, c), float.NaN);
        public static float Or(float cell, float today) => float.IsNaN(cell) ? today : cell;

        // how much each state shows: day light 0..1, storm 0..1 (more states later: ice fog, whiteout wind, a still freezing night)
        public static void Weights(float day, float storm, float[] w)
        {
            day = Mathf.Clamp01(day); storm = Mathf.Clamp01(storm);
            w[Day] = day * (1f - storm); w[Night] = (1f - day) * (1f - storm); w[BlizzardDay] = day * storm; w[BlizzardNight] = (1f - day) * storm;
        }
        static readonly float[] simW = new float[4];
        // one column blended (today = the value a blank cell stands for)
        public static float Mix(C c, float[] w, float today)
        {
            float s = 0f; for (int i = 0; i < States.Length; i++) if (w[i] > 0f) s += w[i] * Or(Cell(i, c), today); return s;
        }

        // ---- the clock ----
        public static float T = -1f; // seconds into the cycle (-1 = not started: the next tick starts at ring1_wx_start_min)
        public static float DayS => Mathf.Max(60f, Knobs.Get("ring1_wx_day_min", 20f) * 60f);
        public static float NightS => Mathf.Max(60f, Knobs.Get("ring1_wx_night_min", 10f) * 60f);
        public static float CycleS => DayS + NightS;
        public static float TurnS => Mathf.Clamp(Knobs.Get("ring1_wx_turn_min", 2f) * 60f, 1f, Mathf.Min(DayS, NightS));
        public static float StartT => Mathf.Repeat(Knobs.Get("ring1_wx_start_min", 0f) * 60f, CycleS);
        // daylight at time t: 1 all day, eased to 0 over the evening turn, 0 all night, eased back to 1 over the dawn turn
        public static float Daylight(float t)
        {
            float day = DayS, cyc = CycleS, turn = TurnS; t = Mathf.Repeat(t, cyc);
            if (t < day) return 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(day - turn, day, t));
            return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(cyc - turn, cyc, t));
        }
        public static float Light => Daylight(T < 0f ? StartT : T);
        public static bool IsNight => Light < 0.5f;
        public static void Reset() { T = -1f; wasStorm = false; StormRaids = 0; }
        public static void Loaded(float t) { T = t >= 0f ? Mathf.Repeat(t, CycleS) : -1f; } // SAVE-1: -1 = an old save without a clock
        public static void Set(float t) { T = Mathf.Repeat(t, CycleS); } // dev / tests / the stills tool
        // Fight's fixed step, beside Storm.Tick
        public static void Tick(float dt)
        {
            if (!On || dt <= 0f) return;
            if (T < 0f) T = StartT;
            bool n0 = IsNight; T = Mathf.Repeat(T + dt, CycleS);
            if (IsNight != n0) Telemetry.Log(IsNight ? "wx_night" : "wx_day", "t", Mathf.Round(T));
            bool st = Storm.On; if (st && !wasStorm && Roll() < RaidChance) StormRaid(); wasStorm = st;
        }

        // ---- the blizzard brings a raid (ring1_storm_raid_chance): when a blizzard starts, with that chance the base's
        // next raid is pulled in so its far call sounds now and they come CallS later, inside the storm. No raid before the
        // first-visit gate (W2); a raid already called is left alone. Ring1Visits is not edited: only its public clock moves.
        static bool wasStorm;
        public static int StormRaids; // tests / telemetry
        public static System.Func<float> Roll = () => Random.value; // tests
        public static float RaidChance => Mathf.Clamp01(Knobs.Get("ring1_storm_raid_chance", 0.35f));
        public static bool StormRaid()
        {
            if (Ring1FireOnly.On) return false; // ZERO-1: no raids
            if (Ring1Visits.PlayT < Ring1Visits.FirstS) return false;
            Ring1Visits.Site best = null; float left = float.MaxValue;
            foreach (var s in Ring1Visits.Sites)
            {
                if (s.called) continue;
                float l = Ring1Visits.IntervalS(s.heat) - s.t; if (l < left) { left = l; best = s; }
            }
            if (best == null) return false;
            best.t = Mathf.Max(best.t, Ring1Visits.IntervalS(best.heat) - Ring1Visits.CallS); // the next Ring1Visits tick calls it
            StormRaids++; Telemetry.Log("wx_storm_raid", "heat", best.heat, "was_in_s", Mathf.Round(left));
            return true;
        }

        // ---- what the weather does to the world (sim: no easing; a storm is on or off) ----
        static float SimMix(C c, float today)
        {
            Weights(Light, Storm.On ? 1f : 0f, simW); return Mix(c, simW, today);
        }
        public static float ColdMult => On ? Mathf.Max(0f, SimMix(C.cold, 1f)) : Storm.ColdMult;
        public static float FuelMult => On ? Mathf.Max(0f, SimMix(C.fuel, 1f)) : Storm.FuelMult;
    }
}
