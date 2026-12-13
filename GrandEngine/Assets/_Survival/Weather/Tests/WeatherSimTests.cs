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
#if UNITY_EDITOR
        [Test] public void TheStartAsset_HoldsTheWhiteLook()
        {
            var a = UnityEditor.AssetDatabase.LoadAssetAtPath<ClimateProfile>("Assets/_Survival/Weather/Climate_Start.asset");
            Assert.IsNotNull(a); Assert.IsTrue(a.whiteQuiet); Assert.AreEqual(0f, a.clearDayChance); Assert.AreEqual(new Vector2(40f, 200f), a.fogQuiet);
            Assert.AreEqual(new Vector2(11f, 77f), a.fogOvercast); Assert.AreEqual(-26f, a.nightLowClearC); Assert.AreEqual(0.2f, a.snowFloorCmH, 1e-4f);
        }
#endif
    }
}
