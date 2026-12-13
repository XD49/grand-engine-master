using System.Collections.Generic;
using GE.Survival.Snow;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Weather.Tests
{
    // WX-SIM: the weather sim's promises (plain C#, no scene)
    public class WeatherSimTests
    {
        ClimateProfile p;
        [SetUp] public void SetUp() { p = ScriptableObject.CreateInstance<ClimateProfile>(); p.name = "Start (test)"; }
        [TearDown] public void TearDown() { Object.DestroyImmediate(p); }

        [Test] public void OneSeed_OneTimeline()
        {
            Assert.AreEqual(WeatherSim.TimelineHash(p, 42, 30f), WeatherSim.TimelineHash(p, 42, 30f));
            Assert.AreNotEqual(WeatherSim.TimelineHash(p, 42, 30f), WeatherSim.TimelineHash(p, 43, 30f));
        }

        [Test] public void FrameRateDoesNotChangeTheWeather()
        {
            var a = new WeatherSim(p, 7); var b = new WeatherSim(p, 7);
            for (int i = 0; i < 30 * 60 * 20; i++) a.Advance(1f / 20f);
            for (int i = 0; i < 30 * 60 * 144; i++) b.Advance(1f / 144f);
            Assert.That(Mathf.Abs(a.Steps - b.Steps), Is.LessThanOrEqualTo(1));
            var c = new WeatherSim(p, 7); c.StepSeconds(Mathf.Min(a.Steps, b.Steps));
            var d = new WeatherSim(p, 7); d.StepSeconds(Mathf.Min(a.Steps, b.Steps));
            Assert.AreEqual(c.Cloud, d.Cloud); Assert.AreEqual(c.WindMs, d.WindMs); Assert.AreEqual(c.Fronts, d.Fronts);
            Assert.AreEqual(a.Fronts, b.Fronts);
        }

        [Test] public void Blizzard_AboutOneFrontInTwelve()
        {
            var s = new WeatherSim(p, 1234); while (s.Fronts < 2000) s.StepSeconds(600);
            float rate = s.BlizzardFronts / (float)s.Fronts, snow = s.SnowFronts / (float)s.Fronts;
            Assert.That(rate, Is.InRange(0.06f, 0.11f), $"blizzard rate {rate:0.000}");
            Assert.That(snow, Is.InRange(0.45f, 0.62f), $"snow rate {snow:0.000} (0.5 + the blizzards)");
        }

        [Test] public void TheSkyGreys_BeforeTheFirstFlakes()
        {
            var leads = new List<float>();
            for (int seed = 1; seed <= 60; seed++)
            {
                var s = new WeatherSim(p, seed); int greyAt = -1; bool was = false;
                for (int t = 0; t < 60 * 60; t++)
                {
                    s.StepSeconds(1);
                    if (!s.InFront) greyAt = -1; else if (greyAt < 0 && s.Cloud > 0.3f) greyAt = t;
                    if (!was && s.FrontSnowing && greyAt >= 0) leads.Add((t - greyAt) / 60f);
                    was = s.FrontSnowing;
                }
            }
            Assert.That(leads.Count, Is.GreaterThan(20));
            foreach (var l in leads) Assert.That(l, Is.InRange(1.8f, 4.5f), "play minutes from a grey sky to the first flakes");
        }

        [Test] public void AClearNight_IsTheColdest()
        {
            Assert.AreEqual(-26f, WeatherSim.NightLowC(p, 0f), 0.01f);
            Assert.AreEqual(-18f, WeatherSim.NightLowC(p, 1f), 0.01f);
            // through DayClock's rule: the preset's air + (clock air - calm air) x nightSwing, the clock at night = calm - 12
            var o = new WeatherSim(p, 3).Preset();
            Assert.AreEqual(-10f, o.airC, 0.01f);
            Assert.AreEqual(-26f, o.airC + (-12f) * WeatherSim.NightSwing(p, 0f), 0.01f);
        }

        [Test] public void TheLowsHold_OnAnotherClock()
        {
            // a clock running -8 by day to -30 at night, calm preset -10: the same -10 day high and -26 / -18 night lows
            foreach (float cloud in new[] { 0f, 1f })
            {
                Assert.AreEqual(-10f, WeatherSim.DayHighC(p, cloud, -8f, -30f, -10f), 0.01f);
                Assert.AreEqual(cloud == 0f ? -26f : -18f, WeatherSim.NightLowC(p, cloud, -8f, -30f, -10f), 0.01f);
            }
        }

        [Test] public void NoCalmDay_WindStaysInRange()
        {
            var s = new WeatherSim(p, 11); float lo = 99f, hi = 0f;
            for (int t = 0; t < 4 * 3600; t++) { s.StepSeconds(1); if (!s.FrontBlizzard) { lo = Mathf.Min(lo, s.WindMs); hi = Mathf.Max(hi, s.WindMs); } }
            Assert.That(lo, Is.GreaterThanOrEqualTo(3f), "never calm"); Assert.That(hi, Is.LessThanOrEqualTo(9f + 2f), "max + a gust");
        }

        [Test] public void APin_WinsUntilReleased()
        {
            var s = new WeatherSim(p, 5); var blizz = new WeatherPreset("blizzard", -22f, 15f, 8f, new Vector2(1f, 14f), 3500f);
            s.Pin(blizz); var o = s.Preset(); Assert.AreEqual(15f, o.windMs); Assert.AreEqual(8f, o.fallCmPerHour);
            s.Release(); o = s.Preset(); Assert.AreNotEqual("blizzard", o.name);
        }

        [Test] public void ABlizzardSeed_CanBeFound()
        {
            int seed = WeatherSim.FindBlizzardSeed(p, 1, 30f);
            Assert.That(seed, Is.GreaterThan(0));
            Debug.Log($"WX-SIM: the first blizzard seed (30 play min) from 1 is {seed}");
        }

        // the Lead 12-13: the start zone's day is white and foggy; cloud 0 is quiet white, never the open blue sky (clear day chance 0)
        static void Run100Days(ClimateProfile p, int seed, System.Action<WeatherSim, WeatherPreset> each)
        {
            var s = new WeatherSim(p, seed); var o = new WeatherPreset("t", 0f, 0f, 0f, Vector2.one, 0f);
            for (int t = 0; t < 100 * 30 * 60; t += 10) { s.StepSeconds(10); s.WriteTo(o); each(s, o); }
        }
        [Test] public void StartZone_SnowAlwaysFalls_SkyNeverOpens_In100Days()
        {
            float minNear = 1e9f, maxFar = 0f, minCloud = 1f, minFall = 1e9f;
            for (int seed = 1; seed <= 20; seed++)
                Run100Days(p, seed, (s, o) =>
                {
                    Assert.AreEqual(0f, o.clearSky, $"seed {seed} at {s.PlaySeconds / 60:0} min: a clear sky");
                    Assert.GreaterOrEqual(o.fallCmPerHour, p.snowFloorCmH, $"seed {seed} at {s.PlaySeconds / 60:0} min: snow under the floor");
                    Assert.Greater(o.flakes, 0f, $"seed {seed}: no flakes"); minFall = Mathf.Min(minFall, o.fallCmPerHour);
                    Assert.LessOrEqual(o.fog.y, p.fogQuiet.y + 0.01f, $"seed {seed} at {s.PlaySeconds / 60:0} min: fog far {o.fog.y:0}");
                    minNear = Mathf.Min(minNear, o.fog.x); maxFar = Mathf.Max(maxFar, o.fog.y); minCloud = Mathf.Min(minCloud, s.Cloud);
                });
            Assert.Less(minCloud, 0.05f, "cloud still falls to about 0 between fronts (the coldest nights)");
            Debug.Log($"WX-SIM quiet white, 20 seeds x 100 days: fog far max {maxFar:0} m, fog near min {minNear:0.0} m, cloud min {minCloud:0.000}, snow min {minFall:0.00} cm/h, clear sky 0 throughout");
        }
        [Test] public void QuietWhite_TheNightLowStillFollowsCloud()
        {
            Assert.AreEqual(-26f, WeatherSim.NightLowC(p, 0f), 0.01f); Assert.AreEqual(-18f, WeatherSim.NightLowC(p, 1f), 0.01f);
        }
        [Test] public void AClearDay_OnlyAfterABlizzard_NeverOnDayOne()
        {
            p.clearDayChance = 1f; int days = 0; float peak = 0f;
            for (int seed = 1; seed <= 20; seed++)
            {
                bool was = false;
                Run100Days(p, seed, (s, o) =>
                {
                    if (s.ClearDay && !was) { days++; Assert.IsTrue(s.FrontBlizzard, $"seed {seed}: a clear day after a front that was no blizzard"); Assert.GreaterOrEqual(s.PlaySeconds, 30 * 60, $"seed {seed}: a clear day on day one"); }
                    was = s.ClearDay; peak = Mathf.Max(peak, o.clearSky);
                });
            }
            Assert.Greater(days, 0); Assert.Greater(peak, 0.9f, "the clear day opens the sky");
            Debug.Log($"WX-SIM clear day chance 1 (after blizzards only, not day one): {days} clear days in 20 x 100 days, clear sky peak {peak:0.00}");
        }
        [Test] public void ClearDayChanceZero_LeavesTheTimelineAsItWas()
        {
            ulong h0 = WeatherSim.TimelineHash(p, 42, 120f); p.clearAfterBlizzardOnly = false; p.notFirstDay = false;
            Assert.AreEqual(h0, WeatherSim.TimelineHash(p, 42, 120f));
        }
        // WX-DAY (the Lead 12-13): the day sight bands; 300 m the calm exception, 90 m most of the time; fog always (never past 300)
        [Test] public void DaySight_Bands()
        {
            Assert.AreEqual(300f, WeatherSim.DaySight(p, 0f, p.snowFloorCmH, false), 0.01f, "thinnest cloud, floor snow");
            Assert.AreEqual(90f, WeatherSim.DaySight(p, 0.4f, p.snowFloorCmH, false), 0.01f, "an ordinary day");
            Assert.AreEqual(60f, WeatherSim.DaySight(p, 1f, p.snowFloorCmH, false), 0.01f, "full cloud");
            Assert.AreEqual(35f, WeatherSim.DaySight(p, 1f, p.snowMaxCmH, false), 0.01f, "a snowing front's peak");
            Assert.AreEqual(15f, WeatherSim.DaySight(p, 1f, p.blizzardSnowCmH, true), 0.01f, "a blizzard's peak");
        }
        [Test] public void DaySight_In100Days_OrdinaryMostOfTheTime()
        {
            int n = 0, far = 0, mid = 0, ord = 0, grey = 0, front = 0, bliz = 0; float lo = 1e9f, hi = 0f;
            for (int seed = 1; seed <= 10; seed++)
                Run100Days(p, seed, (s, o) =>
                {
                    float d = s.DaySightM; n++; lo = Mathf.Min(lo, d); hi = Mathf.Max(hi, d);
                    if (d >= 250f) far++; else if (d >= 120f) mid++; else if (d >= 80f) ord++; else if (d >= 55f) grey++; else if (d >= 25f) front++; else bliz++;
                });
            string line = $"day sight in 100 days x 10 seeds: 250-300 m {100f * far / n:0.0}%, 120-250 {100f * mid / n:0.0}%, 80-120 {100f * ord / n:0.0}%, 55-80 {100f * grey / n:0.0}%, 25-55 {100f * front / n:0.0}%, under 25 {100f * bliz / n:0.0}%; range {lo:0}-{hi:0} m";
            Debug.Log("WXDAY " + line);
            Assert.LessOrEqual(hi, 300.01f, line); Assert.GreaterOrEqual(lo, 14.99f, line);
            Assert.Greater(100f * ord / n, 50f, "the ordinary 90 m is not most of the time: " + line);
            Assert.Less(100f * far / n, 15f, "300 m is not the calm exception: " + line);
            Assert.Greater(far, 0, "300 m never shows: " + line);
        }
        // SNOW-LADDER (the Lead 12-13): how often and how long each ladder step happens in 100 days (information; nothing asserted on the shares)
        [Test] public void Ladder_Steps_In100Days()
        {
            var li = ScriptableObject.CreateInstance<GE.Survival.WeatherLook.SnowIntensitySettings>();
            float[] cut = { 0.2f, 0.4f, 0.65f, 0.9f }; string[] names = { "1 floor snow", "2 ordinary front", "3 front peak", "4 blizzard", "5 worst blizzard" };
            var n = new long[5]; var spells = new int[5]; var spellSum = new double[5]; var spellMax = new double[5]; long all = 0; float hi = 0f;
            for (int seed = 1; seed <= 10; seed++)
            {
                int cur = -1; double len = 0;
                Run100Days(p, seed, (s, o) =>
                {
                    float v = GE.Survival.WeatherLook.SnowIntensity.IntensityOf(li, s.FallCmPerHour, s.WindMs); hi = Mathf.Max(hi, v);
                    int k = 0; while (k < 4 && v >= cut[k]) k++;
                    n[k]++; all++;
                    if (k != cur) { if (cur >= 0) { spells[cur]++; spellSum[cur] += len; spellMax[cur] = System.Math.Max(spellMax[cur], len); } cur = k; len = 0; }
                    len += 10.0 / 60.0;
                });
                spells[cur]++; spellSum[cur] += len; spellMax[cur] = System.Math.Max(spellMax[cur], len);
            }
            var sb = new System.Text.StringBuilder($"ladder in 100 days x 10 seeds (one game day = 30 play min; highest intensity {hi:0.00}):");
            for (int k = 0; k < 5; k++)
                sb.Append($" | {names[k]}: {100.0 * n[k] / all:0.0}% of the time, {spells[k] / 10.0:0.0} times per 100 days, {(spells[k] > 0 ? spellSum[k] / spells[k] : 0):0.0} play min on average (longest {spellMax[k]:0.0})");
            Debug.Log("LADDER " + sb);
            UnityEngine.Object.DestroyImmediate(li);
            Assert.Greater(n[0], 0L);
        }
        [Test] public void Ladder_TheFiveStepsClimb()
        {
            var li = ScriptableObject.CreateInstance<GE.Survival.WeatherLook.SnowIntensitySettings>();
            float a = GE.Survival.WeatherLook.SnowIntensity.IntensityOf(li, 0.2f, 5f), b = GE.Survival.WeatherLook.SnowIntensity.IntensityOf(li, 1f, 7f),
                  c = GE.Survival.WeatherLook.SnowIntensity.IntensityOf(li, 2f, 9f), d = GE.Survival.WeatherLook.SnowIntensity.IntensityOf(li, 8f, 15f),
                  e = GE.Survival.WeatherLook.SnowIntensity.IntensityOf(li, 10f, 20f);
            Debug.Log($"LADDER steps: {a:0.00} {b:0.00} {c:0.00} {d:0.00} {e:0.00}");
            UnityEngine.Object.DestroyImmediate(li);
            Assert.Less(a, 0.2f); Assert.Less(a, b); Assert.Less(b, c); Assert.Less(c, d); Assert.Less(d, e); Assert.AreEqual(1f, e, 1e-4f);
        }
#if UNITY_EDITOR
        [Test] public void TheStartAsset_HoldsTheWhiteLook()
        {
            var a = UnityEditor.AssetDatabase.LoadAssetAtPath<ClimateProfile>("Assets/_Survival/Weather/Climate_Start.asset");
            Assert.IsNotNull(a); Assert.IsTrue(a.whiteQuiet); Assert.AreEqual(0f, a.clearDayChance); Assert.AreEqual(new Vector2(40f, 200f), a.fogQuiet);
            Assert.AreEqual(new Vector2(11f, 77f), a.fogOvercast); Assert.AreEqual(-26f, a.nightLowClearC); Assert.AreEqual(0.2f, a.snowFloorCmH, 1e-4f); Assert.AreEqual(300f, a.daySightThinM); Assert.AreEqual(90f, a.daySightOrdinaryM); Assert.AreEqual(60f, a.daySightOvercastM); Assert.AreEqual(35f, a.daySightFrontM); Assert.AreEqual(15f, a.daySightBlizzardM); Assert.AreEqual(3f, a.dayFogStartM);
        }
#endif
    }
}
