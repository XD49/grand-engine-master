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
                    if (!was && s.Snowing && greyAt >= 0) leads.Add((t - greyAt) / 60f);
                    was = s.Snowing;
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
    }
}
