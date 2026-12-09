using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // WX-1 part 4 (Coder 3): the factory runs while you sleep (ring1_sleep_factory, ships 0, with ring1_sleep_night).
    // A small burner line: an iron drill (hand coal) -> 4 belts -> a burner arm -> a smelter (hand coal) -> an arm -> a chest,
    // plus the home fire. The same night is slept at the game's own step (0.05 s) and at coarser steps; totals must agree.
    public class WeatherSleepFactoryTests
    {
        static readonly Vector2Int O = new Vector2Int(0, -300), Home = new Vector2Int(40, -300);
        const int DrillCoal = 10, SmelterCoal = 10;

        class Line { public BurnerDrill d; public Smelter sm; public Chest box; public HomeHeat h; public OrePatch patch; }
        struct Tot { public int bars, made, mined, drillFuel, smFuel, homeCoal; public float homeBurn; public override string ToString() => $"bars {bars} made {made} mined {mined} drill coal {drillFuel} smelter coal {smFuel} home coal {homeCoal} burn {homeBurn:0.0}"; }

        [SetUp] public void Up()
        {
            FreshStatics.Begin(); Grid.Clear(); OrePatches.Clear(); Knobs.Reload(); Building.SleepOn = true; Ring1.OnForTest = 1; Knobs.Set("ring1_place_cold", 0f); // PLAY3-3: the old rule (the night factory stands in the cold field)
            Cmds.Reset(); Players.Reset(); Sack.Reset(); FieldBurner.Reset(); Heat.Points.Clear(); Sim.Reset();
            Weather.Reset(); Storm.Reset(); Ring1Visits.Reset(); Weather.OnForTest = 1;
            Knobs.Set("ring1_sleep_night", 1f); Knobs.Set("ring1_sleep_factory", 1f);
            Knobs.Set("burner_arm_start_burn_s", 100000f); // the arms on the iron line never see coal: let them run on their start burn
            Ring1Visits.PlayT = Ring1Visits.FirstS + 10f;
            Storm.ToNext = 50000f;
        }
        [TearDown] public void Down()
        {
            Weather.OnForTest = -1; Weather.Reset(); Storm.Reset(); Ring1Visits.Reset(); Sim.Reset();
            Grid.Clear(); OrePatches.Clear(); Knobs.Reload(); Cmds.Reset(); Players.Reset(); Sack.Reset(); FieldBurner.Reset(); Heat.Points.Clear();
            HomeHeat.I = null; FreshStatics.End();
        }

        static Line Build(int homeCoal = 30)
        {
            Grid.Clear(); OrePatches.Clear(); Heat.Points.Clear(); HomeHeat.I = null;
            var p = new OrePatch(OreType.Iron, O.x, O.y, 2, 2, 300); for (int i = 0; i < p.amt.Length; i++) p.amt[i] = 300; OrePatches.All.Add(p);
            var L = new Line { patch = p };
            L.d = BurnerDrill.Make(O, 0); for (int i = 0; i < DrillCoal; i++) L.d.Take(OreType.Coal, O + new Vector2Int(-1, 0));
            for (int y = 2; y <= 5; y++) BeltTile.Make(O + new Vector2Int(0, y), 0);
            BurnerArm.Make(O + new Vector2Int(0, 6), 0);
            L.sm = Smelter.Make(O + new Vector2Int(0, 7), 0); for (int i = 0; i < SmelterCoal; i++) L.sm.Take(OreType.Coal, O + new Vector2Int(-1, 7));
            BurnerArm.Make(O + new Vector2Int(0, 9), 0);
            L.box = Chest.Make(O + new Vector2Int(0, 10));
            L.h = HomeHeat.Make(Home); L.h.items.Clear(); while (L.h.Coal < homeCoal) L.h.items.Add(OreType.Coal);
            return L;
        }
        static Tot Count(Line L)
        {
            int left = 0; for (int i = 0; i < L.patch.amt.Length; i++) left += L.patch.amt[i];
            return new Tot { bars = L.box.CountOf(OreType.IronBar), made = L.box.CountOf(OreType.IronBar) + (L.sm.outType == OreType.IronBar ? L.sm.outN : 0), mined = 4 * 300 - left, drillFuel = L.d.fuelN, smFuel = L.sm.fuelN, homeCoal = L.h.Coal, homeBurn = L.h.Coal * L.h.StoveBurnS + L.h.burnLeft };
        }
        static float Night => Weather.DayS + 60f;
        static void Step(float s, float max) { Knobs.Set("ring1_sleep_factory_step_s", s); Knobs.Set("ring1_sleep_factory_max_step_s", max); Knobs.Set("ring1_sleep_factory_wall_s", 1000f); }
        static Tot SleepAt(float step, float max, out WeatherSleep.Woke why, float start = -1f, int homeCoal = 30)
        {
            Step(step, max); var L = Build(homeCoal); Weather.Set(start >= 0f ? start : Night);
            why = WeatherSleep.Sleep(0); return Count(L);
        }
        static void Near(int want, int got, string what, Tot a, Tot b)
        {
            float tol = Mathf.Max(2f, Mathf.Abs(want) * 0.05f); // within 5% (2 items on small counts)
            Assert.AreEqual(want, got, tol, what + "\n fine:   " + a + "\n coarse: " + b);
        }

        [Test] public void Ships_off_and_the_factory_waits_for_morning_when_off()
        {
            Knobs.Reload(); Assert.AreEqual(0f, Knobs.Get("ring1_sleep_factory", 1f), "ring1_sleep_factory ships 0");
            Knobs.Set("ring1_sleep_night", 1f); Knobs.Set("burner_arm_start_burn_s", 100000f);
            var L = Build(); Weather.Set(Night);
            Assert.AreEqual(WeatherSleep.Woke.Dawn, WeatherSleep.Sleep(0));
            var t = Count(L); Assert.AreEqual(0, t.bars); Assert.AreEqual(0, t.mined); Assert.AreEqual(DrillCoal, t.drillFuel, "part 3 as it was: only stoves burn");
            Assert.Less(t.homeBurn, 30 * L.h.StoveBurnS, "the home fire still burns the night (part 3)");
        }

        [Test] public void The_factory_runs_through_the_night()
        {
            var t = SleepAt(0.25f, 0.25f, out var why);
            Assert.AreEqual(WeatherSleep.Woke.Dawn, why); Assert.Greater(WeatherSleep.LastSlept, 200f, "a real night");
            Assert.Greater(t.mined, 20, "the drill mined: " + t); Assert.Greater(t.bars, 15, "bars reached the chest: " + t);
            Assert.Less(t.drillFuel, DrillCoal, "the drill burnt coal"); Assert.Less(t.smFuel, SmelterCoal, "the smelter burnt coal");
        }

        [TestCase(0.1f)] [TestCase(0.25f)]
        public void Coarse_steps_match_the_games_step_within_5_percent(float step)
        {
            var a = SleepAt(0.05f, 0.05f, out _); float sa = WeatherSleep.LastSlept; int na = WeatherSleep.LastSteps;
            var b = SleepAt(step, step, out _); Assert.AreEqual(sa, WeatherSleep.LastSlept, 1e-3f, "the same night");
            Assert.Less(WeatherSleep.LastSteps, na, "fewer steps");
            Near(a.mined, b.mined, "ore mined", a, b); Near(a.made, b.made, "bars made (in the chest and still in the smelter)", a, b);
            Near(a.drillFuel, b.drillFuel, "drill coal", a, b); Near(a.smFuel, b.smFuel, "smelter coal", a, b);
            Assert.AreEqual(a.homeBurn, b.homeBurn, Mathf.Max(2f, a.homeBurn * 0.05f), "home fire fuel\n" + a + "\n" + b);
        }

        [Test] public void Half_second_steps_drift_more_so_the_max_step_ships_at_a_quarter()
        {
            Knobs.Reload(); Assert.AreEqual(0.25f, Knobs.Get("ring1_sleep_factory_max_step_s", 0f), "ships 0.25 s: 0.5 s steps lost 6% of the bars, 1 s 17% (the arms and the smelter move one item a step)");
            Assert.AreEqual(0.05f, Knobs.Get("ring1_sleep_factory_step_s", 0f), "ships the game's own step");
            Knobs.Set("ring1_sleep_night", 1f); Knobs.Set("ring1_sleep_factory", 1f); Knobs.Set("burner_arm_start_burn_s", 100000f);
            var a = SleepAt(0.05f, 0.05f, out _); var b = SleepAt(0.5f, 0.5f, out _);
            UnityEngine.Debug.Log($"WX4 0.5 s steps: fine {a} / coarse {b}");
            Near(a.mined, b.mined, "ore mined", a, b);
        }

        [Test] public void Sim_time_moves_on_with_the_night()
        {
            long t0 = Sim.TickNo; SleepAt(0.25f, 0.25f, out _);
            Assert.AreEqual(WeatherSleep.LastSlept, (Sim.TickNo - t0) * Sim.Dt, 0.051f, "Sim.Time moved by the slept time (arms time their catches by it)");
        }

        [Test] public void A_raid_wakes_you_and_the_factory_ran_only_until_then()
        {
            var full = SleepAt(0.25f, 0.25f, out _);
            Step(0.25f, 0.25f); var L = Build(); Weather.Set(Night);
            var s = new Ring1Visits.Site { at = Vector3.zero, heat = 10f }; s.t = Ring1Visits.IntervalS(10f) - Ring1Visits.CallS - 120f; Ring1Visits.Sites.Add(s);
            Assert.AreEqual(WeatherSleep.Woke.Raid, WeatherSleep.Sleep(0)); Assert.AreEqual(120f, WeatherSleep.LastSlept, 0.01f);
            var t = Count(L);
            Assert.Less(t.mined, full.mined, "less than a whole night"); Assert.Greater(t.mined, 0);
            Assert.AreEqual(120f * 0.25f, t.mined, 6f, "about 2 minutes of a 0.25 ore/s drill: " + t);
        }

        [Test] public void A_blizzard_warning_wakes_you_and_the_factory_ran_only_until_then()
        {
            Step(0.25f, 0.25f); var L = Build(); Weather.Set(Night); Storm.ToNext = Storm.WarnS + 60f;
            Assert.AreEqual(WeatherSleep.Woke.Warning, WeatherSleep.Sleep(0)); Assert.AreEqual(60f, WeatherSleep.LastSlept, 0.01f);
            Assert.AreEqual(60f * 0.25f, Count(L).mined, 4f);
        }

        [Test] public void The_home_fire_going_out_wakes_you_at_that_step()
        {
            Step(0.25f, 0.25f); var L = Build(0); L.h.burnLeft = 100f; L.h.Wake(); Weather.Set(Night); // a stove made empty starts asleep; a lit one is awake
            Assert.AreEqual(WeatherSleep.Woke.FireOut, WeatherSleep.Sleep(0));
            Assert.AreEqual(100f / Weather.FuelMult, WeatherSleep.LastSlept, 0.3f, "woken within one step of it going out");
            Assert.IsFalse(L.h.Lit); Assert.AreEqual(Night + WeatherSleep.LastSlept, Weather.T, 0.01f);
            Assert.AreEqual(WeatherSleep.LastSlept * 0.25f, Count(L).mined, 4f, "the factory ran until then");
        }

        [Test] public void An_arm_feeding_the_home_fire_keeps_it_lit_all_night()
        {
            Step(0.25f, 0.25f); var L = Build(0); L.h.burnLeft = 60f; L.h.Wake();
            var src = Chest.Make(Home + new Vector2Int(-2, 0)); for (int i = 0; i < 60; i++) src.Take(OreType.Coal, src.origin);
            var arm = BurnerArm.Make(Home + new Vector2Int(-1, 0), 1);
            Assume.That(Grid.At(arm.Front), Is.SameAs(L.h), "the arm's front is the home fire");
            Weather.Set(Night);
            Assert.AreEqual(WeatherSleep.Woke.Dawn, WeatherSleep.Sleep(0), "fed through the night: you sleep to dawn");
            Assert.IsTrue(L.h.Lit);
        }

        [Test] public void Waking_with_the_fire_out_leaves_the_warmth_that_long_without_fire_leaves()
        {
            Step(0.25f, 0.25f); var L = Build(0); L.h.burnLeft = 0f; L.h.items.Clear(); Assume.That(L.h.Lit, Is.False);
            var p = Players.Get(0); float max = WarmthMeter.Max(0); p.warm = max;
            float start = Weather.CycleS - Weather.TurnS - 30f; Weather.Set(start); // 30 s before dawn, the fire already out
            Assert.AreEqual(WeatherSleep.Woke.Dawn, WeatherSleep.Sleep(0));
            Assert.AreEqual(30f, WeatherSleep.LastColdS, 0.01f);
            Assert.AreEqual(max - 30f * Weather.ColdMult, p.warm, 0.01f, "30 s without fire");
        }

        [Test] public void A_whole_night_without_fire_stops_at_the_floor_not_the_collapse_line()
        {
            Step(1f, 1f); var L = Build(0); L.h.burnLeft = 0f; L.h.items.Clear();
            var p = Players.Get(0); float max = WarmthMeter.Max(0); p.warm = max; Weather.Set(Night);
            WeatherSleep.Sleep(0);
            Assert.AreEqual(max * 0.2f, p.warm, 0.01f, "20% of the meter left (ring1_sleep_warm_floor)"); Assert.Greater(p.warm, 0f);
        }

        [Test] public void Woken_as_the_fire_goes_out_you_are_still_warm()
        {
            Step(0.25f, 0.25f); var L = Build(0); L.h.burnLeft = 100f; L.h.Wake();
            var p = Players.Get(0); float max = WarmthMeter.Max(0); p.warm = 10f; Weather.Set(Night);
            Assert.AreEqual(WeatherSleep.Woke.FireOut, WeatherSleep.Sleep(0));
            Assert.AreEqual(max, p.warm, 0.01f, "it burned all the time you slept: full, 0 s without fire");
        }

        [Test] public void The_fire_lit_at_dawn_leaves_the_warmth_alone()
        {
            Step(0.25f, 0.25f); Build(30); var p = Players.Get(0); p.warm = 33f; Weather.Set(Night);
            Assert.AreEqual(WeatherSleep.Woke.Dawn, WeatherSleep.Sleep(0)); Assert.AreEqual(33f, p.warm, 1e-4f);
        }

        // the cost cap: a 10-minute night on a bigger base takes under ring1_sleep_factory_wall_s; past it, steps get coarser
        [Test] public void A_ten_minute_night_on_a_bigger_base_fits_the_time_cap()
        {
            Knobs.Reload(); Knobs.Set("ring1_sleep_night", 1f); Knobs.Set("ring1_sleep_factory", 1f); Knobs.Set("burner_arm_start_burn_s", 100000f); // the shipped steps
            Build(60);
            for (int r = 0; r < 40; r++) // 40 more lines of chest -> arm -> 6 belts -> arm -> chest (about 400 buildings)
            {
                var o = new Vector2Int(100, -400 + r * 3);
                var a = Chest.Make(o); for (int i = 0; i < 50; i++) a.Take(OreType.Iron, a.origin);
                BurnerArm.Make(o + new Vector2Int(1, 0), 1);
                for (int x = 2; x < 8; x++) BeltTile.Make(o + new Vector2Int(x, 0), 1);
                BurnerArm.Make(o + new Vector2Int(8, 0), 1); Chest.Make(o + new Vector2Int(9, 0));
            }
            Assert.AreEqual(-1f, WeatherSleep.RunFactory(600f, true), "60 coal last 10 minutes");
            Assert.Less(WeatherSleep.LastWallS, 2f, $"10 minutes in {WeatherSleep.LastWallS:0.00} s ({WeatherSleep.LastSteps} steps of {WeatherSleep.LastStepS} s)");
            UnityEngine.Debug.Log($"WX4 ten minutes, {Grid.all.Count} buildings: {WeatherSleep.LastWallS:0.000} s wall, {WeatherSleep.LastSteps} steps of {WeatherSleep.LastStepS} s");
        }

        [Test] public void Over_the_time_budget_the_steps_get_coarser()
        {
            Knobs.Set("ring1_sleep_factory_step_s", 0.05f); Knobs.Set("ring1_sleep_factory_max_step_s", 0.25f); Knobs.Set("ring1_sleep_factory_wall_s", 0.001f);
            Build(); Weather.Set(Night);
            WeatherSleep.Sleep(0);
            Assert.Greater(WeatherSleep.LastStepS, 0.05f + 1e-4f, "it coarsened"); Assert.LessOrEqual(WeatherSleep.LastStepS, 0.25f + 1e-4f, "never past the max step");
            Assert.Less(WeatherSleep.LastSteps, WeatherSleep.LastSlept / 0.05f, "fewer steps than the game's own");
        }
    }
}
