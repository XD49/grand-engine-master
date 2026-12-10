using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.One.Tests
{
    // S0-SNOW-MERGE last stage: the day and night clock's maths
    public class DayClockTests
    {
        static DayClockSettings S() => new DayClockSettings { dayMin = 20f, nightMin = 10f, turnMin = 2f, startMin = 3f, dayC = -12f, nightC = -24f, warmestAtDay = 0.65f };

        [Test]
        public void ACycleIsTwentyMinutesOfDayAndTenOfNight()
        {
            var s = S();
            Assert.AreEqual(1800f, DayClock.CycleS(s), 1e-3f);
            Assert.AreEqual(1f, DayClock.Daylight(s, 0f), 1e-5f, "morning: full day");
            Assert.AreEqual(1f, DayClock.Daylight(s, 17.9f * 60f), 1e-5f, "still day before the evening turn");
            Assert.AreEqual(0.5f, DayClock.Daylight(s, 19f * 60f), 1e-4f, "half way through the evening turn");
            Assert.AreEqual(0f, DayClock.Daylight(s, 20f * 60f), 1e-5f, "dark at the end of the day");
            Assert.AreEqual(0f, DayClock.Daylight(s, 27.9f * 60f), 1e-5f, "night until the dawn turn");
            Assert.AreEqual(0.5f, DayClock.Daylight(s, 29f * 60f), 1e-4f, "half way through the dawn turn");
            Assert.AreEqual(1f, DayClock.Daylight(s, 30f * 60f), 1e-5f, "a full day again: the cycle wraps");
            int night = 0; for (int k = 0; k < 1800; k++) if (DayClock.IsNight(s, k)) night++;
            Assert.AreEqual(600, night, 2, "dark (under half light) for ten minutes of thirty");
        }

        [Test]
        public void TheLightTurnsSmoothly()
        {
            var s = S(); float prev = DayClock.Daylight(s, 0f);
            for (float t = 1f; t <= 1800f; t += 1f) { float d = DayClock.Daylight(s, t); Assert.Less(Mathf.Abs(d - prev), 0.02f, "no jump at " + t); prev = d; }
        }

        [Test]
        public void TheAirIsColdestAtDawnAndWarmestInTheAfternoon()
        {
            var s = S();
            Assert.AreEqual(-24f, DayClock.AirC(s, 0f), 1e-3f, "coldest at the end of the night");
            Assert.AreEqual(-24f, DayClock.AirC(s, 1800f), 1e-3f);
            Assert.AreEqual(-12f, DayClock.AirC(s, 0.65f * 1200f), 1e-3f, "warmest at 65 % of the day");
            float min = 99f, max = -99f, prev = DayClock.AirC(s, 0f);
            for (float t = 0f; t <= 1800f; t += 2f)
            {
                float a = DayClock.AirC(s, t); min = Mathf.Min(min, a); max = Mathf.Max(max, a);
                Assert.Less(Mathf.Abs(a - prev), 0.1f, "no jump"); prev = a;
            }
            Assert.AreEqual(-24f, min, 1e-3f); Assert.AreEqual(-12f, max, 1e-3f, "never outside the two settings");
            Assert.Less(DayClock.AirC(s, 25f * 60f), DayClock.AirC(s, 20f * 60f), "it keeps cooling through the night");
            Assert.Less(DayClock.AirC(s, 20f * 60f), DayClock.AirC(s, 13f * 60f), "the evening is colder than the afternoon");
        }

        [Test]
        public void TheClockRunsPausesJumpsAndWraps()
        {
            var s = S(); var c = new DayClock(s);
            Assert.AreEqual(180f, c.T, 1e-3f, "starts 3 minutes after dawn");
            Assert.AreEqual("08:48", c.Face, "3 of 20 day minutes past 07:00 = 07:00 + 1.8 h");
            c.Advance(60f); Assert.AreEqual(240f, c.T, 1e-3f);
            c.Paused = true; c.Advance(500f); Assert.AreEqual(240f, c.T, 1e-3f, "paused: no time passes");
            c.Paused = false; c.Jump(30f * 60f); Assert.AreEqual(240f, c.T, 1e-2f, "a whole cycle comes round");
            c.JumpToNextTurn(); Assert.AreEqual(18f * 60f, c.T, 1e-3f, "to the evening turn");
            c.JumpToNextTurn(); Assert.AreEqual(28f * 60f, c.T, 1e-3f, "to the dawn turn");
            c.JumpToNextTurn(); Assert.AreEqual(18f * 60f, c.T, 1e-3f, "round to the next evening");
            c.Advance(1900f); Assert.AreEqual(Mathf.Repeat(18f * 60f + 1900f, 1800f), c.T, 1e-2f, "wraps");
            c.Restart(); Assert.AreEqual(180f, c.T, 1e-3f);
        }

        [Test]
        public void TheFaceRunsSevenToSevenByDayAndSevenToSevenByNight()
        {
            var s = S();
            Assert.AreEqual(7f, DayClock.Hour(s, 0f), 1e-4f);
            Assert.AreEqual(13f, DayClock.Hour(s, 600f), 1e-4f, "half the day = 13:00");
            Assert.AreEqual(19f, DayClock.Hour(s, 1200f), 1e-4f, "dusk");
            Assert.AreEqual(1f, DayClock.Hour(s, 1500f), 1e-4f, "half the night = 01:00");
        }

        [Test]
        public void SettingsChangeTheLengthsAndTheStart()
        {
            var s = new DayClockSettings { dayMin = 10f, nightMin = 5f, turnMin = 1f, startMin = 12f };
            Assert.AreEqual(900f, DayClock.CycleS(s), 1e-3f);
            Assert.AreEqual(720f, new DayClock(s).T, 1e-3f, "starts at night, 12 minutes in");
            Assert.IsTrue(new DayClock(s).Night);
            s.startMin = 20f; Assert.AreEqual(300f, DayClock.StartT(s), 1e-3f, "a start past the cycle wraps");
        }
    }
}
