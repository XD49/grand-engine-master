using System;
using UnityEngine;

namespace GE.Survival.One
{
    // S0-SNOW-MERGE last stage (approved 2026-12-10): Survival_One's day and night clock. 20 min of day + 10 min of night = one
    // 30-minute cycle (real minutes at time x1; Y's x10 / x60 speed it up like the snow). The light turns from the white day to the
    // dark night over the evening turn and back over the dawn turn (the trunk's WX-1 rule and rows, copied by value). The air
    // cools into the night, coldest at dawn, warmest in the afternoon; the weather's own chill comes on top, and "feels like"
    // reads the result. Display only: the cold does nothing to the player yet.
    [Serializable]
    public sealed class DayClockSettings
    {
        [Tooltip("Length of the day, minutes (its last turnMin is the evening turn)")] [Min(1f)] public float dayMin = 20f;
        [Tooltip("Length of the night, minutes (its last turnMin is the dawn turn)")] [Min(1f)] public float nightMin = 10f;
        [Tooltip("Light turns over this long at dusk and at dawn, minutes")] [Min(0.05f)] public float turnMin = 2f;
        [Tooltip("The clock starts this many minutes after dawn (0 = just after the dawn turn)")] public float startMin = 3f;
        [Tooltip("Air at its warmest (mid-afternoon) in calm weather, deg C")] public float dayC = -12f;
        [Tooltip("Air at its coldest (the end of the night) in calm weather, deg C")] public float nightC = -24f;
        [Tooltip("The warmest moment, as a share of the day")] [Range(0.1f, 0.95f)] public float warmestAtDay = 0.65f;
        [Tooltip("N jumps the clock forward this many minutes (Shift+N: to the next dusk or dawn)")] [Min(0.1f)] public float jumpMin = 3f;
    }

    // The trunk's WX-1 light rows, by value (knobs ring1_wx_day_* = the white day; the night row is empty there = today's dusk,
    // the Survival valleys' dusk LookSettings, copied here by value: Survival_One's own valley look is a grey day, not the dusk).
    [Serializable]
    public sealed class DayLookSettings
    {
        [Tooltip("White day: the air colour (fog, sky, far snow) - ring1_wx_day_air_r/g/b")] public Color dayAir = new Color(0.8f, 0.82f, 0.84f);
        [Tooltip("White day: the sun's strength - ring1_wx_day_sun")] public float daySun = 0.25f;
        public Color daySunColor = Color.white;
        [Tooltip("White day: sun shadow strength - ring1_wx_day_shadow")] [Range(0f, 1f)] public float dayShadow = 0f;
        [Tooltip("White day: ambient = air x this - ring1_wx_day_ambient")] public float dayAmbient = 0.5f;
        [Tooltip("Night: the air colour (fog, sky) - the dusk look's sky")] public Color nightAir = new Color(0.16f, 0.19f, 0.24f);
        [Tooltip("Night: the sun's (moon's) strength - the dusk look's sun")] public float nightSun = 0.35f;
        public Color nightSunColor = new Color(0.72f, 0.8f, 1f);
        [Tooltip("Night: ambient = air x this - the dusk look's ambient")] public float nightAmbient = 1.2f;
        [Tooltip("Night: the dusk row darkened this much (1 = the trunk's night row, today's dusk)")] [Range(0.1f, 1f)] public float nightDarken = 1f;
        [Tooltip("Night: sun (moon) shadow strength")] [Range(0f, 1f)] public float nightShadow = 1f;
    }

    // the clock maths (pure; the tests drive it)
    public sealed class DayClock
    {
        public DayClockSettings S;
        public float T { get; private set; }      // seconds into the cycle; 0 = morning, the dawn turn just done
        public bool Paused;
        public DayClock(DayClockSettings s) { S = s; T = StartT(s); }

        public static float DayS(DayClockSettings s) => Mathf.Max(1f, s.dayMin) * 60f;
        public static float NightS(DayClockSettings s) => Mathf.Max(1f, s.nightMin) * 60f;
        public static float CycleS(DayClockSettings s) => DayS(s) + NightS(s);
        public static float TurnS(DayClockSettings s) => Mathf.Clamp(s.turnMin * 60f, 1f, Mathf.Min(DayS(s), NightS(s)));
        public static float StartT(DayClockSettings s) => Mathf.Repeat(s.startMin * 60f, CycleS(s));

        // daylight 0..1 at time t: 1 all day, eased to 0 over the evening turn (the day's last turnMin), 0 all night, eased back to
        // 1 over the dawn turn (the night's last turnMin). The trunk's Weather.Daylight, the same rule.
        public static float Daylight(DayClockSettings s, float t)
        {
            float day = DayS(s), cyc = CycleS(s), turn = TurnS(s); t = Mathf.Repeat(t, cyc);
            if (t < day) return 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(day - turn, day, t));
            return Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(cyc - turn, cyc, t));
        }
        // 0 at the coldest (the end of the night = t 0), 1 at the warmest (warmestAtDay of the day); half-cosines between
        public static float Warmth(DayClockSettings s, float t)
        {
            float cyc = CycleS(s), tw = Mathf.Clamp01(s.warmestAtDay) * DayS(s); t = Mathf.Repeat(t, cyc);
            if (t <= tw) return 0.5f - 0.5f * Mathf.Cos(Mathf.PI * t / Mathf.Max(1e-3f, tw));
            return 0.5f + 0.5f * Mathf.Cos(Mathf.PI * (t - tw) / Mathf.Max(1e-3f, cyc - tw));
        }
        // the calm-weather air at time t, deg C
        public static float AirC(DayClockSettings s, float t) => Mathf.Lerp(s.nightC, s.dayC, Warmth(s, t));
        // a weather's air with the clock: its own air plus the clock's cooling from the calm afternoon, x its night swing
        // (CLEAR 1.5: no cloud blanket, the night gets colder than under cloud)
        public static float WeatherAirC(GE.Survival.Snow.WeatherPreset w, float calmAirC, float clockAirC) => w.airC + Offset(calmAirC, clockAirC, w.nightSwing);
        public static float Offset(float calmAirC, float clockAirC, float nightSwing) => (clockAirC - calmAirC) * nightSwing;
        // a 24-hour face for the HUD: dawn (t 0) = 07:00, dusk (the end of the day) = 19:00, the night 19:00 -> 07:00
        public static float Hour(DayClockSettings s, float t)
        {
            float day = DayS(s); t = Mathf.Repeat(t, CycleS(s));
            float h = t < day ? 7f + 12f * t / day : 19f + 12f * (t - day) / NightS(s);
            return Mathf.Repeat(h, 24f);
        }
        public static bool IsNight(DayClockSettings s, float t) => Daylight(s, t) < 0.5f;

        public float Light => Daylight(S, T);
        public float Air => AirC(S, T);
        public float HourNow => Hour(S, T);
        public bool Night => IsNight(S, T);
        public string Face { get { float h = HourNow; int hh = Mathf.FloorToInt(h), mm = Mathf.FloorToInt((h - hh) * 60f); return $"{hh:00}:{mm:00}"; } }

        // gameDt: seconds at the snow's time scale
        public void Advance(float gameDt) { if (!Paused && gameDt > 0f) T = Mathf.Repeat(T + gameDt, CycleS(S)); }
        public void Jump(float seconds) => T = Mathf.Repeat(T + seconds, CycleS(S));
        public void Set(float t) => T = Mathf.Repeat(t, CycleS(S));
        // to the start of the next evening turn or dawn turn, whichever comes first
        public void JumpToNextTurn()
        {
            float day = DayS(S), cyc = CycleS(S), turn = TurnS(S), dusk = day - turn, dawn = cyc - turn;
            float t = T;
            float next = t < dusk - 0.5f ? dusk : t < dawn - 0.5f ? dawn : dusk + cyc;
            T = Mathf.Repeat(next, cyc);
        }
        public void Restart() { T = StartT(S); }
    }
}
