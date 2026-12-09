using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // WX-1 part 3 (Coder 3): sleep passes the night; coal, raids, a blizzard warning and the home fire going out are paid
    public class WeatherSleepTests
    {
        static readonly Vector2Int T = new Vector2Int(80, -160);
        HomeHeat h;

        [SetUp] public void Up()
        {
            FreshStatics.Begin(); Grid.Clear(); OrePatches.Clear(); Knobs.Reload(); Building.SleepOn = true; Ring1.OnForTest = 1;
            Cmds.Reset(); Players.Reset(); Sack.Reset(); FieldBurner.Reset(); Heat.Points.Clear();
            Weather.Reset(); Storm.Reset(); Ring1Visits.Reset(); Weather.OnForTest = 1; Knobs.Set("ring1_sleep_night", 1f);
            h = HomeHeat.Make(T);
            Ring1Visits.PlayT = Ring1Visits.FirstS + 10f; // past the first-visit gate
            Storm.ToNext = 5000f; // no blizzard tonight unless a test says so
        }
        [TearDown] public void Down()
        {
            Weather.OnForTest = -1; Weather.Reset(); Storm.Reset(); Ring1Visits.Reset();
            Grid.Clear(); OrePatches.Clear(); Knobs.Reload(); Cmds.Reset(); Players.Reset(); Sack.Reset(); FieldBurner.Reset(); Heat.Points.Clear();
            HomeHeat.I = null; FreshStatics.End();
        }
        void Fill(int coal) { while (h.Coal < coal) h.items.Add(OreType.Coal); }
        float Night => Weather.DayS + 60f;

        [Test] public void Ships_off_and_does_nothing_by_day()
        {
            Knobs.Reload(); Assert.AreEqual(0f, Knobs.Get("ring1_sleep_night", 1f), "ring1_sleep_night ships 0");
            Weather.Set(Night); Assert.AreEqual(WeatherSleep.Woke.None, WeatherSleep.Sleep(), "off: sleep is only a save");
            Knobs.Set("ring1_sleep_night", 1f);
            Weather.Set(300f); Assert.AreEqual(WeatherSleep.Woke.None, WeatherSleep.Sleep(), "by day: only a save"); Assert.AreEqual(300f, Weather.T, 1e-3f);
            Weather.Set(Weather.CycleS - 10f); Assert.AreEqual(WeatherSleep.Woke.None, WeatherSleep.Sleep(), "the dawn turn is morning already");
        }
        [Test] public void Night_sleep_wakes_at_dawn_and_the_fire_burns_the_coal()
        {
            Fill(20); Weather.Set(Night); float coal0 = h.Coal * h.StoveBurnS + h.burnLeft, want = WeatherSleep.ToDawn;
            Assert.AreEqual(WeatherSleep.Woke.Dawn, WeatherSleep.Sleep());
            Assert.AreEqual(Weather.CycleS - Weather.TurnS, Weather.T, 0.01f, "woken at the start of the dawn turn");
            Assert.AreEqual(want, WeatherSleep.LastSlept, 0.01f);
            float coal1 = h.Coal * h.StoveBurnS + h.burnLeft;
            Assert.AreEqual(want * Weather.FuelMult, coal0 - coal1, 1.1f, "the night's coal is burnt");
            Assert.IsTrue(h.Lit, "20 coal last the night");
        }
        [Test] public void The_evening_turn_counts_as_night()
        {
            Fill(20); Weather.Set(Weather.DayS - Weather.TurnS * 0.5f);
            Assert.AreEqual(WeatherSleep.Woke.Dawn, WeatherSleep.Sleep());
        }
        [Test] public void The_home_fire_going_out_wakes_you_cold_at_that_moment()
        {
            h.items.Clear(); h.burnLeft = 100f; Weather.Set(Night); // 100 s of fire left
            Assert.AreEqual(WeatherSleep.Woke.FireOut, WeatherSleep.Sleep());
            Assert.AreEqual(100f / Weather.FuelMult, WeatherSleep.LastSlept, 0.05f);
            Assert.IsFalse(h.Lit, "woke to a dead fire"); Assert.IsTrue(h.burntOut);
            Assert.AreEqual(Night + 100f / Weather.FuelMult, Weather.T, 0.05f);
        }
        [Test] public void A_raid_due_tonight_wakes_you_at_its_horn()
        {
            Fill(20); Weather.Set(Night);
            var s = new Ring1Visits.Site { at = Vector3.zero, heat = 10f }; float iv = Ring1Visits.IntervalS(10f), call = iv - Ring1Visits.CallS;
            s.t = call - 120f; Ring1Visits.Sites.Add(s); // its far call is 2 minutes away
            Assert.AreEqual(WeatherSleep.Woke.Raid, WeatherSleep.Sleep());
            Assert.AreEqual(120f, WeatherSleep.LastSlept, 0.01f); Assert.AreEqual(call, s.t, 0.01f, "the next visit tick sounds its horn");
            Assert.IsFalse(s.called, "not skipped: it is called by the game, now");
            Assert.GreaterOrEqual(s.t, call - 1e-3f, "at its call: the next Ring1Visits tick sounds the horn (the tick rebuilds sites, so it is not run here)");
        }
        [Test] public void No_raid_wake_before_the_first_visit_gate()
        {
            Fill(20); Weather.Set(Night); Ring1Visits.PlayT = 0f;
            var s = new Ring1Visits.Site { at = Vector3.zero, heat = 10f, t = 0f }; Ring1Visits.Sites.Add(s);
            float gate = Ring1Visits.FirstS - Ring1Visits.CallS;
            Assert.AreEqual(Mathf.Max(gate, Ring1Visits.IntervalS(10f) - Ring1Visits.CallS), WeatherSleep.ToRaidCall(), 0.01f);
        }
        [Test] public void A_blizzard_warning_wakes_you()
        {
            Fill(20); Weather.Set(Night); Storm.ToNext = Storm.WarnS + 90f; // the warning starts in 90 s
            Assert.AreEqual(WeatherSleep.Woke.Warning, WeatherSleep.Sleep());
            Assert.AreEqual(90f, WeatherSleep.LastSlept, 0.01f); Assert.IsTrue(Storm.Warning, "the warning is on as you wake");
        }
        [Test] public void The_soonest_reason_wins()
        {
            h.items.Clear(); h.burnLeft = 200f; Weather.Set(Night); Storm.ToNext = Storm.WarnS + 50f;
            Assert.AreEqual(WeatherSleep.Woke.Warning, WeatherSleep.Sleep(), "50 s warning before 200 s of fire");
            Assert.IsTrue(h.Lit, "the fire still burns");
        }
    }
}
