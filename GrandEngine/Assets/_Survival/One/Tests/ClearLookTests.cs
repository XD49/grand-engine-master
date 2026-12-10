using GE.Survival.Snow;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.One.Tests
{
    // S0-SNOW-MERGE, the CLEAR weather: the sun's path, the orange window, the coldest air, the look by day and night
    public class ClearLookTests
    {
        static DayClockSettings S() => new DayClockSettings();
        static ClearLookSettings C() => new ClearLookSettings();

        [Test]
        public void TheSunRisesAndSetsInTheMiddleOfTheTurns()
        {
            var s = S(); var c = C(); float day = DayClock.DayS(s), cyc = DayClock.CycleS(s), turn = DayClock.TurnS(s);
            Assert.AreEqual(0f, ClearLook.SunDeg(s, c, cyc - turn / 2f), 0.01f, "sunrise in the middle of the dawn turn");
            Assert.AreEqual(0f, ClearLook.SunDeg(s, c, day - turn / 2f), 0.01f, "sunset in the middle of the evening turn");
            Assert.AreEqual(c.sunNoonDeg, ClearLook.SunDeg(s, c, day / 2f - turn / 2f), 0.01f, "highest at noon");
            Assert.Less(ClearLook.SunDeg(s, c, day + 4f * 60f), -10f, "under the horizon at night");
            Assert.AreEqual(c.riseYaw, ClearLook.SunYaw(s, c, cyc - turn / 2f), 0.01f);
            Assert.AreEqual(180f, ClearLook.SunYaw(s, c, day / 2f - turn / 2f), 0.01f, "south at noon");
            Assert.AreEqual(c.setYaw, ClearLook.SunYaw(s, c, day - turn / 2f), 0.01f);
        }

        [Test]
        public void TheOrangeLightLastsAboutTwoMinutesAtEachEnd()
        {
            var s = S(); var c = C(); float day = DayClock.DayS(s), cyc = DayClock.CycleS(s);
            int morning = 0, evening = 0;
            for (int n = 0; n < (int)cyc; n++)
            {
                var l = ClearLook.At(s, c, n);
                if (l.SunIntensity < 0.3f || ClearLook.Golden(c, l.SunDeg) < 0.5f) continue;
                if (n < day / 2f || n > cyc - 300f) morning++; else evening++;
            }
            Assert.That(morning, Is.InRange(90, 130), "orange after sunrise, s (the director: 1.5-2 min)");
            Assert.That(evening, Is.InRange(90, 130), "orange before sunset, s");
        }

        [Test]
        public void ClearIsTheColdestWeatherAndAClearNightTheColdestOfAll()
        {
            var s = S(); var w = new WeatherSettings(); float cyc = DayClock.CycleS(s);
            float clearMin = 1e9f, othersMin = 1e9f;
            foreach (var k in new[] { WeatherKind.Calm, WeatherKind.Snowfall, WeatherKind.Blizzard })
                for (float t = 0f; t < cyc; t += 10f)
                {
                    float clock = DayClock.AirC(s, t), clear = DayClock.WeatherAirC(w.clear, w.calm.airC, clock), other = DayClock.WeatherAirC(w.Get(k), w.calm.airC, clock);
                    Assert.Less(clear, other, $"clear colder than {k} at {t:0} s");
                    clearMin = Mathf.Min(clearMin, clear); othersMin = Mathf.Min(othersMin, other);
                }
            Assert.Less(clearMin, othersMin - 3f, "the clear night is the coldest of all");
            Assert.AreEqual(w.calm.airC + DayClock.AirC(s, 0f) - w.calm.airC, DayClock.WeatherAirC(w.calm, w.calm.airC, DayClock.AirC(s, 0f)), 1e-4f, "calm unchanged");
            Assert.AreEqual(WeatherKind.Clear, (WeatherKind)3);
            Assert.AreEqual(0f, w.clear.fallCmPerHour); Assert.Less(w.clear.windMs, 1f); Assert.Greater(w.clear.fog.y, 300f);
        }

        [Test]
        public void BlueByDayOrangeAtFirstLightDarkWithStarsAtNight()
        {
            var s = S(); var c = C(); float day = DayClock.DayS(s), cyc = DayClock.CycleS(s), turn = DayClock.TurnS(s);
            var noon = ClearLook.At(s, c, day / 2f - turn / 2f);
            Assert.Greater(noon.Zenith.b, noon.Zenith.r * 3f, "deep blue sky"); Assert.AreEqual(0f, noon.Stars, 1e-4f);
            Assert.Greater(noon.SunIntensity, 1f); Assert.Greater(noon.Ambient.b, noon.Ambient.r);
            var first = ClearLook.At(s, c, Mathf.Repeat(cyc - turn / 2f + 50f, cyc));
            Assert.Greater(first.SunColor.r, first.SunColor.b * 2f, "orange sun"); Assert.Greater(first.Ambient.b, first.Ambient.r * 1.2f, "blue shadow");
            Assert.Greater(first.SunIntensity, 0.5f);
            var night = ClearLook.At(s, c, day + 5f * 60f);
            Assert.Less(night.Horizon.grayscale, 0.05f, "dark"); Assert.Greater(night.Stars, 0.9f); Assert.Less(night.SunIntensity, 0.2f);
        }

        [Test]
        public void TheShadowIsASoftGreyBlueNotPaint()
        {   // director 12-11: "soften the shadow blue a bit" - lower saturation, a little lighter, at first light and at midday
            var s = S(); var c = C(); float day = DayClock.DayS(s), cyc = DayClock.CycleS(s), turn = DayClock.TurnS(s);
            var old = new[] { new Color(0.3f, 0.4f, 0.68f), new Color(0.36f, 0.46f, 0.68f) };   // the 11 Dec values
            var now = new[] { ClearLook.At(s, c, Mathf.Repeat(cyc - turn / 2f + 45f, cyc)).Ambient, ClearLook.At(s, c, day / 2f - turn / 2f).Ambient };
            for (int k = 0; k < 2; k++)
            {
                Assert.Greater(now[k].b, now[k].r * 1.15f, "still blue-ish");
                Assert.Less(ClearLook.Saturation(now[k]), 0.32f, "soft, not paint");
                Assert.Less(ClearLook.Saturation(now[k]), ClearLook.Saturation(old[k]) * 0.6f, "much less saturated than before");
                Assert.Greater(now[k].grayscale, old[k].grayscale * 1.05f, "a little lighter");
                Assert.Less(now[k].grayscale, old[k].grayscale * 1.3f, "only a little");
            }
            // the sky and the orange sun are untouched
            Assert.Greater(ClearLook.At(s, c, day / 2f - turn / 2f).Zenith.b, 0.5f);
        }

        [Test]
        public void ClearShadowsReachFurtherAndTheNearCascadesKeepTheirSize()
        {
            var c = C(); var split = new Vector3(0.123f, 0.2926f, 0.536f);
            Assert.AreEqual(50f, ClearLook.ShadowDistance(c, 50f, 0f), 1e-4f, "other weathers: the pipeline's own");
            Assert.AreEqual(c.shadowDistance, ClearLook.ShadowDistance(c, 50f, 1f), 1e-4f);
            Assert.Greater(c.shadowDistance, 100f);
            var cut = ClearLook.Cascade4(split, 50f, 150f);
            Assert.AreEqual(split.x * 50f, cut.x * 150f, 1e-3f, "first cascade the same metres");
            Assert.AreEqual(split.z * 50f, cut.z * 150f, 1e-3f);
            Assert.AreEqual(split, ClearLook.Cascade4(split, 50f, 50f));
            c.shadowDistance = 0f; Assert.AreEqual(50f, ClearLook.ShadowDistance(c, 50f, 1f), 1e-4f, "0 = leave it");
        }
    }
}
