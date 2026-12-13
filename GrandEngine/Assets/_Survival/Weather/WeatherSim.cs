using System;
using System.Collections.Generic;
using GE.Survival.Snow;
using UnityEngine;

namespace GE.Survival.Weather
{
    // WX-SIM (Lead 12-13, director: "every playtest different"): a simple weather simulation. Plain C#, no scene objects.
    // Time is PLAY seconds (seconds of play at normal speed; the caller passes real dt x the clock's speed-up, so Y runs it faster).
    // It steps exactly once per play second with its own random numbers from the seed, so one seed = one timeline on any frame rate.
    //   front: a weather system passing, phase 0..1 over its length (0.5 = its peak); between fronts a quiet spell (cloud 0, light wind; the look is the profile's: quiet white, or the rare clear day)
    //   cloud: follows the front with a lag, so the sky greys and the fog closes before the first flakes
    //   wind: light between fronts, rising with the front, gusts on top; the direction veers as a front passes
    //   snow: only if the front's roll said so, once cloud passes snowCloud; a blizzard is the same numbers driven harder
    // WriteTo fills one WeatherPreset a frame (the knobs the drift, fire, cold body and look already read). Pin = a forced state.
    public sealed class WeatherSim
    {
        public readonly int Seed; public ClimateProfile Profile;
        public double PlaySeconds { get; private set; }
        public int Steps { get; private set; }

        // the state (read freely)
        public bool InFront { get; private set; }
        public float Phase { get; private set; }               // 0..1 through the current front; 0 between fronts
        public float Strength { get; private set; }            // the current front's strength 0.5..1
        public bool FrontSnows { get; private set; }
        public bool FrontBlizzard { get; private set; }
        public float Cloud { get; private set; }               // 0 clear .. 1 overcast
        public bool ClearDay { get; private set; }             // the rare clear day (profile clearDayChance); off from the next front
        public float ClearShare { get; private set; }          // eases toward ClearDay with the cloud lag, so the sky opens and closes softly
        public int ClearDays { get; private set; }
        public float WindMs { get; private set; }
        public float WindTowardDeg { get; private set; }
        public float FallCmPerHour { get; private set; }
        public bool Snowing => FallCmPerHour > 0f;             // with the profile's floor: always (director 12-13)
        public float FrontFallCmH { get; private set; }        // the front's own snow, cm per game hour (0 between fronts)
        public bool FrontSnowing => FrontFallCmH > 0f;
        public int Fronts { get; private set; }
        public int BlizzardFronts { get; private set; }
        public int SnowFronts { get; private set; }

        // a forced weather (the debug keys): written instead of the sim; the sim keeps running underneath
        public WeatherPreset Pinned;
        public void Pin(WeatherPreset p) { Pinned = p; Say($"pinned to {p?.name}"); }
        public void Release() { if (Pinned != null) Say("released to the sim"); Pinned = null; }

        public readonly List<string> Log = new List<string>();
        public event Action<string> OnEvent;

        ulong rng; double acc; float quietLeft, frontLen, baseToward, veer, gustA, gustB; int gustAt;

        public WeatherSim(ClimateProfile p, int seed)
        {
            Profile = p; Seed = seed == 0 ? 1 : seed; rng = (ulong)(uint)Seed * 0x9E3779B97F4A7C15UL + 0x632BE59BD9B9B97FUL; Next();
            baseToward = p.windTowardDeg; WindTowardDeg = baseToward; gustA = Signed(); gustB = Signed();
            quietLeft = Range(p.quietMin) * 60f * p.firstQuietShare; WindMs = Mathf.Max(p.windRangeMs.x, Mathf.Lerp(p.windRangeMs.x, p.windMeanMs, 0.4f));
            Say($"WEATHER seed {Seed}, profile {p.name}");
        }

        public static int NewSeed() { unchecked { int s = Environment.TickCount * 7919 ^ Guid.NewGuid().GetHashCode(); return (s & 0x7fffffff) == 0 ? 1 : (s & 0x7fffffff); } }

        // advance by play seconds (real dt x time speed); steps whole seconds
        public void Advance(float playDt) { acc += Mathf.Max(0f, playDt); while (acc >= 1.0) { acc -= 1.0; Step(); } }

        void Step()
        {
            var p = Profile; Steps++; PlaySeconds = Steps;
            if (!InFront)
            {
                quietLeft -= 1f;
                if (quietLeft <= 0f) StartFront();
            }
            else
            {
                Phase += 1f / Mathf.Max(1f, frontLen);
                if (Phase >= 1f) EndFront();
            }
            float f = InFront ? Mathf.Sin(Mathf.PI * Phase) : 0f; // the front's shape: 0 at its ends, 1 at its peak
            // cloud leads: its target runs ahead of the front's shape (rises in the first third), then follows it with a lag
            float lead = InFront ? Mathf.Sin(Mathf.PI * Mathf.Clamp01(Phase * 1.5f) * 0.5f) * (Phase < 0.67f ? 1f : Mathf.Clamp01((1f - Phase) / 0.33f)) : 0f;
            float cloudTarget = InFront ? Mathf.Clamp01(Mathf.Max(lead, f) * (0.75f + 0.25f * Strength) + (FrontSnows ? 0.1f : 0f)) : 0f;
            Cloud += (cloudTarget - Cloud) * (1f - Mathf.Exp(-1f / Mathf.Max(1f, p.cloudLagMin * 60f)));
            ClearShare += ((ClearDay ? 1f : 0f) - ClearShare) * (1f - Mathf.Exp(-1f / Mathf.Max(1f, p.cloudLagMin * 60f)));
            // wind: light in the quiet, rising with the front; a blizzard drives it to blizzardWindMs
            float quiet = Mathf.Lerp(p.windRangeMs.x, p.windMeanMs, 0.4f), peak = FrontBlizzard ? p.blizzardWindMs : Mathf.Lerp(p.windMeanMs, p.windRangeMs.y, Strength);
            if (Steps >= gustAt) { gustA = gustB; gustB = Signed(); gustAt = Steps + Mathf.Max(1, Mathf.RoundToInt(p.gustPeriodS)); }
            float gt = 1f - (gustAt - Steps) / Mathf.Max(1f, p.gustPeriodS), gust = Mathf.Lerp(gustA, gustB, gt * gt * (3f - 2f * gt)) * p.gustMs * (0.5f + 0.5f * Mathf.Max(f, 0.3f));
            WindMs = Mathf.Max(p.windRangeMs.x, Mathf.Lerp(quiet, peak, f) + gust);
            WindTowardDeg = baseToward + veer * (InFront ? Mathf.SmoothStep(0f, 1f, Phase) : 0f);
            // snow
            float was = FrontFallCmH;
            FrontFallCmH = FrontSnows && Cloud > p.snowCloud ? Mathf.Clamp01((Cloud - p.snowCloud) / Mathf.Max(0.01f, 1f - p.snowCloud) * 1.5f) * (FrontBlizzard ? p.blizzardSnowCmH : p.snowMaxCmH * Strength) : 0f;
            FallCmPerHour = Mathf.Max(ClearDay ? 0f : p.snowFloorCmH, FrontFallCmH); // the floor: snow never stops (only the rare clear day stops it)
            if (was <= 0f && FrontFallCmH > 0f) Say($"heavier snow starts{(FrontBlizzard ? " (blizzard)" : "")}, cloud {Cloud:0.00}, wind {WindMs:0.0} m/s");
            if (was > 0f && FrontFallCmH <= 0f) Say("the front's snow stops (the floor snow goes on)");
        }

        void StartFront()
        {
            var p = Profile; InFront = true; Phase = 0f; Fronts++; if (ClearDay) Say("the clear day ends"); ClearDay = false;
            FrontBlizzard = Next01() < p.blizzardChance; FrontSnows = FrontBlizzard || Next01() < p.snowChance; if (FrontBlizzard) BlizzardFronts++; if (FrontSnows) SnowFronts++;
            Strength = FrontBlizzard ? 1f : 0.5f + 0.5f * Next01();
            frontLen = (FrontBlizzard ? Range(p.blizzardMin) + 4f : Range(p.frontMin)) * 60f; // a blizzard's front: its snow length + the build-up and clearing
            veer = Range(p.veerDeg) * (Next01() < 0.5f ? -1f : 1f);
            Say($"front {Fronts} starts: {(FrontBlizzard ? "BLIZZARD" : FrontSnows ? "snow" : "dry")}, strength {Strength:0.00}, {frontLen / 60f:0.0} play min, veers {veer:0} deg");
        }

        void EndFront()
        {
            InFront = false; Phase = 0f; baseToward = Mathf.Repeat(baseToward + veer, 360f); veer = 0f;
            // the rare clear day: rolled only when the chance is above 0 and the front qualifies (so chance 0 leaves every timeline as it was)
            var p = Profile; if (p.whiteQuiet && p.clearDayChance > 0f && (!p.clearAfterBlizzardOnly || FrontBlizzard) && (!p.notFirstDay || PlaySeconds >= p.dayMin * 60f) && Next01() < p.clearDayChance)
            { ClearDay = true; ClearDays++; Say("a clear day follows"); }
            quietLeft = Range(Profile.quietMin) * 60f; Say($"front {Fronts} clears; quiet for {quietLeft / 60f:0.0} play min");
        }

        // WX-0 day sight (the Lead 12-13): how far past the player the white day shows, m; the day look reads it (night keeps the fog)
        public float DaySightM => DaySight(Profile, Cloud, FallCmPerHour, FrontBlizzard && FrontSnowing);
        public float DayBlizzard => FrontBlizzard && FrontSnowing ? Mathf.Clamp01((FallCmPerHour - Profile.snowFloorCmH) / Mathf.Max(0.01f, Profile.blizzardSnowCmH - Profile.snowFloorCmH)) : 0f;
        public static float DaySight(ClimateProfile p, float cloud, float fallCmH, bool blizzard)
        {
            float s = cloud <= p.daySightThinCloud ? p.daySightThinM
                : cloud < p.daySightOrdinaryCloud ? Mathf.Lerp(p.daySightThinM, p.daySightOrdinaryM, Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(p.daySightThinCloud, p.daySightOrdinaryCloud, cloud)))
                : cloud <= p.daySightOvercastFrom ? p.daySightOrdinaryM
                : Mathf.Lerp(p.daySightOrdinaryM, p.daySightOvercastM, Mathf.InverseLerp(p.daySightOvercastFrom, 1f, cloud));
            float snow = Mathf.Clamp01((fallCmH - p.snowFloorCmH) / Mathf.Max(0.01f, p.snowMaxCmH - p.snowFloorCmH));
            s = Mathf.Lerp(s, Mathf.Min(s, p.daySightFrontM), snow);
            if (blizzard) s = Mathf.Lerp(s, p.daySightBlizzardM, Mathf.Clamp01((fallCmH - p.snowFloorCmH) / Mathf.Max(0.01f, p.blizzardSnowCmH - p.snowFloorCmH)));
            return s;
        }
        // the one sim a scene drives (set by the scene's hook; null = none: the day look falls back to the weather kind)
        public static WeatherSim Live;

        // the knobs today's systems read. dayHigh as the preset's air; the night cooling scaled so the clock's night lands on
        // nightLowClearC under a clear sky and cloudNightWarmC warmer under full cloud
        public void WriteTo(WeatherPreset o)
        {
            if (Pinned != null) { o.name = Pinned.name; o.airC = Pinned.airC; o.windMs = Pinned.windMs; o.fallCmPerHour = Pinned.fallCmPerHour; o.fog = Pinned.fog; o.flakes = Pinned.flakes; o.nightSwing = Pinned.nightSwing; o.clearSky = Pinned.clearSky; return; }
            var p = Profile; o.name = FrontBlizzard && FrontSnowing ? "sim blizzard" : FrontSnowing ? "sim snow" : InFront ? "sim front" : ClearDay ? "sim clear day" : "sim light snow";
            o.nightSwing = NightSwing(p, Cloud, ClockDayC, ClockNightC); o.airC = AirC(p, o.nightSwing, ClockDayC, CalmAirC);
            o.windMs = WindMs; o.fallCmPerHour = FallCmPerHour;
            float snow = Mathf.Clamp01(FallCmPerHour / Mathf.Max(0.01f, p.snowMaxCmH));
            float open = p.whiteQuiet ? ClearShare : 1f; // the sky look: quiet white unless the rare clear day (or a profile without whiteQuiet)
            var fog = Vector2.Lerp(Vector2.Lerp(p.fogQuiet, p.fogClear, open), p.fogOvercast, Cloud); fog = Vector2.Lerp(fog, p.fogSnow, snow);
            if (FrontBlizzard && FrontSnowing) fog = Vector2.Lerp(fog, p.fogBlizzard, Mathf.Clamp01(FallCmPerHour / Mathf.Max(0.01f, p.blizzardSnowCmH)));
            o.fog = fog;
            o.flakes = FrontBlizzard && FrontSnowing ? Mathf.Lerp(FallCmPerHour * p.flakesPerCmH, p.blizzardFlakes, Mathf.Clamp01(FallCmPerHour / Mathf.Max(0.01f, p.blizzardSnowCmH))) : FallCmPerHour * p.flakesPerCmH;
            o.clearSky = open * (1f - Cloud);
        }
        // the clock's night cooling x this: the night low = nightLowClearC + cloudNightWarmC x cloud, the day high = dayHighC
        // (DayClock.Offset: (clock air - calm air) x nightSwing, the clock running calm air -12 by day to -24 at night)
        // Any clock: the scene passes DayClock's dayC / nightC and the calm preset's airC (Coder 4 12-13: the formula must not hang on
        // -12 / -24 / -12). Day high = airC + (dayC - calmAirC) x swing; night low = airC + (nightC - calmAirC) x swing.
        public float ClockDayC = -12f, ClockNightC = -24f, CalmAirC = -12f;
        public static float NightSwing(ClimateProfile p, float cloud, float clockDayC = -12f, float clockNightC = -24f) =>
            (p.dayHighC - p.nightLowClearC - p.cloudNightWarmC * Mathf.Clamp01(cloud)) / Mathf.Max(0.1f, clockDayC - clockNightC);
        public static float AirC(ClimateProfile p, float swing, float clockDayC = -12f, float calmAirC = -12f) => p.dayHighC - (clockDayC - calmAirC) * swing;
        public static float NightLowC(ClimateProfile p, float cloud, float clockDayC = -12f, float clockNightC = -24f, float calmAirC = -12f)
        { float sw = NightSwing(p, cloud, clockDayC, clockNightC); return AirC(p, sw, clockDayC, calmAirC) + (clockNightC - calmAirC) * sw; }
        public static float DayHighC(ClimateProfile p, float cloud, float clockDayC = -12f, float clockNightC = -24f, float calmAirC = -12f)
        { float sw = NightSwing(p, cloud, clockDayC, clockNightC); return AirC(p, sw, clockDayC, calmAirC) + (clockDayC - calmAirC) * sw; }
        // tests: run whole steps without a frame loop
        public void StepSeconds(int n) { for (int i = 0; i < n; i++) Step(); }
        public WeatherPreset Preset() { var o = new WeatherPreset("sim", 0f, 0f, 0f, Vector2.one, 0f); WriteTo(o); return o; }

        // the gate's determinism check: one number for a seed's whole timeline (every 10 play s: cloud, wind, direction, snow)
        public static ulong TimelineHash(ClimateProfile p, int seed, float playMinutes)
        {
            var s = new WeatherSim(p, seed); ulong h = 14695981039346656037UL;
            int n = Mathf.RoundToInt(playMinutes * 60f);
            for (int i = 0; i < n; i++)
            {
                s.Step();
                if (i % 10 != 0) continue;
                foreach (int v in new[] { Mathf.RoundToInt(s.Cloud * 1000f), Mathf.RoundToInt(s.WindMs * 100f), Mathf.RoundToInt(s.WindTowardDeg * 10f), Mathf.RoundToInt(s.FallCmPerHour * 100f), s.Fronts })
                    unchecked { h ^= (ulong)(uint)v; h *= 1099511628211UL; }
            }
            return h;
        }

        // the first seed from `from` whose first `fronts` fronts include a blizzard within `playMinutes` (the gate's S3)
        public static int FindBlizzardSeed(ClimateProfile p, int from, float playMinutes, int tries = 5000)
        {
            for (int seed = Mathf.Max(1, from); seed < from + tries; seed++)
            {
                var s = new WeatherSim(p, seed); int n = Mathf.RoundToInt(playMinutes * 60f);
                for (int i = 0; i < n; i++) { s.Step(); if (s.FrontBlizzard && s.FrontSnowing) return seed; }
            }
            return 0;
        }

        void Say(string m) { string line = $"WEATHER {Clock()} {m}"; Log.Add(line); OnEvent?.Invoke(line); }
        string Clock() { int t = Steps; return $"{t / 60:00}:{t % 60:00}"; }
        ulong Next() { rng ^= rng << 13; rng ^= rng >> 7; rng ^= rng << 17; return rng; }
        float Next01() => (Next() >> 40) / (float)(1UL << 24);
        float Signed() => Next01() * 2f - 1f;
        float Range(Vector2 r) => r.x + (r.y - r.x) * Next01();
    }
}
