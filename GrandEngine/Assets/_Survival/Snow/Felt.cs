using UnityEngine;

namespace GE.Survival.Snow
{
    // The one cold number. Felt = wind chill of (air, wind) + nearby heat, where
    //   air  = the weather's floor temperature - coolPerM x height above the floor,
    //   wind = the weather's wind x min(1 + windPer10m per 10 m up, windMaxGain) x (1 - shelterCut x shelter).
    // Wind chill is the North American index (Environment Canada / US NWS, 2001): real numbers, so the readings make sense to anyone
    // who has lived through a winter. Pure; the tests read it.
    public static class Felt
    {
        // deg C felt on bare skin at air T (deg C) in wind v (m/s at about face height)
        public static float WindChill(float airC, float windMs)
        {
            float v = windMs * 3.6f;
            if (v < 4.8f || airC > 10f) return airC;
            float p = Mathf.Pow(v, 0.16f);
            return 13.12f + 0.6215f * airC - 11.37f * p + 0.3965f * airC * p;
        }
        // floorY: the height the cold is measured up from (NaN: the settings' floorY; CAP-A: a host's start ground)
        public static float Air(FeltSettings s, float floorAirC, float y, float floorY = float.NaN) => floorAirC - s.coolPerM * Mathf.Max(0f, y - Floor(s, floorY));
        public static float Wind(FeltSettings s, float openWindMs, float y, float shelter, float floorY = float.NaN) =>
            Mathf.Max(0f, (openWindMs * Gain(s, y, floorY) + Up(s, y, floorY)) * (1f - s.shelterCut * Mathf.Clamp01(shelter)));
        // WIND-HEIGHT-1: the extra wind high up, m/s: none up to windUpFromM over the floor, windUpPerM for every m above, flat at windUpMaxMs
        public static float Up(FeltSettings s, float y, float floorY = float.NaN) => s.windUpMaxMs > 0f ? Mathf.Clamp(s.windUpPerM * (y - Floor(s, floorY) - s.windUpFromM), 0f, s.windUpMaxMs) : 0f;
        // WIND-HEIGHT-1: the share of the wind chill that gets through clothes that keep out a wind up to keepMs: none up to keepMs, whole from keepMs + keepOverMs
        public static float Through(FeltSettings s, float keepMs, float windMs) => keepMs <= 0f ? 1f : s.keepOverMs <= 0f ? (windMs > keepMs ? 1f : 0f) : Mathf.Clamp01((windMs - keepMs) / s.keepOverMs);
        // COLD-H: wind growth with height, capped at windMaxGain
        public static float Gain(FeltSettings s, float y, float floorY = float.NaN) { float g = 1f + s.windPer10m * Mathf.Max(0f, y - Floor(s, floorY)) / 10f; return s.windMaxGain > 0f ? Mathf.Min(g, s.windMaxGain) : g; }
        static float Floor(FeltSettings s, float floorY) => float.IsNaN(floorY) ? s.floorY : floorY;
        // heat from one fire at distance d (m): heatAt1m at 1 m, a little more closer in, falling to 0 at heatReach
        public static float FireHeat(FireSettings f, float d)
        {
            if (d >= f.heatReach) return 0f;
            if (d <= 1f) return f.heatAt1m * (1f + 0.4f * (1f - Mathf.Max(0f, d)));
            float t = 1f - (d - 1f) / Mathf.Max(0.01f, f.heatReach - 1f); return f.heatAt1m * t * t;
        }
        public static float MeltRadius(FireSettings f, float burnSeconds) => Mathf.Min(f.maxRadius, f.startRadius + f.growth * Mathf.Sqrt(Mathf.Max(0f, burnSeconds) / 60f));

        public struct Reading
        {
            public float AirC, WindMs, Shelter, ChillC, HeatC, FeltC;
            public float OpenWindMs; // the wind at this height with no shelter (shown only: SNOW-UI-1)
            public float ClothesC;   // FROZEN-1: warmer by worn clothes, deg C (in FeltC; the walker's reading only)
            public float KeptC;      // WIND-HEIGHT-1: wind chill kept out by worn clothes, deg C (already taken off ChillC and out of FeltC; the player's reading only)
            public float WetC;       // ICE-WET-1: colder by wet clothes, deg C (in FeltC; set by the walker's reading only)
        }
        public static Reading At(FeltSettings s, float floorAirC, float openWindMs, float y, float shelter, float heatC, float floorY = float.NaN)
        {
            var r = new Reading { Shelter = Mathf.Clamp01(shelter), HeatC = heatC };
            r.AirC = Air(s, floorAirC, y, floorY); r.WindMs = Wind(s, openWindMs, y, shelter, floorY); r.OpenWindMs = Wind(s, openWindMs, y, 0f, floorY);
            float wc = WindChill(r.AirC, r.WindMs); r.ChillC = r.AirC - wc;
            r.FeltC = wc + heatC;
            return r;
        }
    }

    // The weather now: a blend toward the chosen kind over blendSeconds (real time).
    public sealed class WeatherState
    {
        public WeatherKind Kind { get; private set; }
        public float AirC, WindMs, FallCmPerHour, Flakes, NightSwing = 1f, ClearSky; public Vector2 Fog;
        public float WindAdd; // S0-FIRE stage 2: m/s added on top of the preset's wind (the scene's rising wind); 0 elsewhere
        public float FallSet = -1f; // COLD-ZERO-1: an area's own snowfall, cm/h, in place of the preset's (-1 = the preset's)
        WeatherPreset from; float t = 1f;

        public WeatherState(WeatherSettings s, WeatherKind k) { Kind = k; Snap(s.Get(k)); }
        void Snap(WeatherPreset p) { AirC = p.airC; WindMs = p.windMs; FallCmPerHour = p.fallCmPerHour; Fog = p.fog; Flakes = p.flakes; NightSwing = p.nightSwing; ClearSky = p.clearSky; }
        public void Set(WeatherSettings s, WeatherKind k)
        {
            if (k == Kind) return;
            from = new WeatherPreset("now", AirC, WindMs, FallCmPerHour, Fog, Flakes, NightSwing, ClearSky); Kind = k; t = 0f;
        }
        public void Force(WeatherSettings s, WeatherKind k) { Kind = k; from = null; t = 1f; Snap(s.Get(k)); }
        public void Update(WeatherSettings s, float realDt)
        {
            var to = s.Get(Kind);
            if (from == null || t >= 1f) { Snap(to); WindMs += WindAdd; if (FallSet >= 0f) FallCmPerHour = FallSet; return; }
            t = Mathf.Min(1f, t + realDt / Mathf.Max(0.01f, s.blendSeconds)); float e = Mathf.SmoothStep(0f, 1f, t);
            AirC = Mathf.Lerp(from.airC, to.airC, e); WindMs = Mathf.Lerp(from.windMs, to.windMs, e);
            FallCmPerHour = Mathf.Lerp(from.fallCmPerHour, to.fallCmPerHour, e); Fog = Vector2.Lerp(from.fog, to.fog, e); Flakes = Mathf.Lerp(from.flakes, to.flakes, e);
            NightSwing = Mathf.Lerp(from.nightSwing, to.nightSwing, e); ClearSky = Mathf.Lerp(from.clearSky, to.clearSky, e);
            WindMs += WindAdd; if (FallSet >= 0f) FallCmPerHour = FallSet;
        }
        public static Vector2 Toward(float yawDeg) { float r = yawDeg * Mathf.Deg2Rad; return new Vector2(Mathf.Sin(r), Mathf.Cos(r)); }
    }
}
