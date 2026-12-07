using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // M1 v2 job PF-3 "Play fixes 3" (the director's third play, Mon 7 Dec). Edit mode, no scene: the sim's plain data, sleep on.
    public class PlayFix3Tests
    {
        const float Dt = 0.05f;
        // the push 1 rules are the arm with fuel on (burner_arm_needs_fuel 1, the director's later call made 0 the start) at its
        // first speed (1.25 s a cycle, the counts below); NoFuelArm_* checks the start (0, 2 s)
        [SetUp] public void Up() { FreshStatics.Begin(); Grid.Clear(); OrePatches.Clear(); Knobs.Reload(); Building.SleepOn = true; Knobs.Set("burner_arm_needs_fuel", 1f); Knobs.Set("burner_arm_cycle_s", 1.25f); }
        [TearDown] public void Down() { Grid.Clear(); OrePatches.Clear(); Knobs.Reload(); Building.SleepOn = true; FreshStatics.End(); }

        static void Run(float s) { int n = Mathf.RoundToInt(s / Dt); for (int i = 0; i < n; i++) Sim.TickBuildings(Dt, false); }
        static void CoalPatch(int x0, int y0, int w, int h) { var p = new OrePatch(OreType.Coal, x0, y0, w, h, 300); for (int i = 0; i < p.amt.Length; i++) p.amt[i] = 300; OrePatches.All.Add(p); }

        // item 1, the blocker, built exactly as the director's game held it (read live from his Play, 7 Dec): two burner drills on
        // coal facing each other, a burner arm at (-11,-82) facing north with no fuel, a stone smelter at (-11,-81) behind it.
        // The arm's back tile (-11,-83) is the top-right tile of the drill at (-12,-84). The drills start empty, so the arm must
        // also be woken when coal comes up.
        [TestCase(0f, TestName = "DirectorLayout_ArmWithNoFuel_StillFeedsTheSmelter")]
        [TestCase(10f, TestName = "DirectorLayout_NewArm_FeedsTheSmelter")]
        public void DirectorLayout(float startBurn)
        {
            Knobs.Set("burner_arm_start_burn_s", startBurn); Knobs.Set("smelter_auto_fuel", 2f); Knobs.Set("bdrill_auto_fuel", 2f); // PF-6 item 1: the defaults are the cap now (the drills facing each other would fill each other to 50 first)
            CoalPatch(-16, -86, 8, 6);
            var d1 = BurnerDrill.Make(new Vector2Int(-14, -84), 1);
            var d2 = BurnerDrill.Make(new Vector2Int(-12, -84), 3);
            var arm = BurnerArm.Make(new Vector2Int(-11, -82), 0);
            var sm = Smelter.Make(new Vector2Int(-11, -81), 3);
            Assert.AreSame(d2, Grid.At(new Vector2Int(-11, -83)), "the arm's back is the drill");
            Assert.AreSame(sm, Grid.At(arm.Front), "the arm's front is the smelter");
            d1.Take(OreType.Coal, d1.origin); d1.Take(OreType.Coal, d1.origin); d2.Take(OreType.Coal, d2.origin); d2.Take(OreType.Coal, d2.origin);
            Run(60f);
            Assert.AreEqual(2, sm.fuelN, "coal reached the smelter's fuel slot (an arm tops it up to 2)");
            Assert.IsTrue(arm.fuelN == 1 || arm.BurnS > 0f, "the arm fuelled itself from the drill's coal");
            Assert.AreNotEqual(3, arm.RawState, "no no-fuel badge");
        }

        // item 1: the arm keeps running on the coal it carries (a coal line, no hand fuel, no start burn): about 0.8 a second
        [Test]
        public void ArmOnACoalLine_RunsOnWhatItCarries()
        {
            Knobs.Set("burner_arm_start_burn_s", 0f);
            var o = new Vector2Int(0, -200);
            var from = Chest.Make(o); var arm = BurnerArm.Make(o + Vector2Int.right, 1); var to = Chest.Make(o + new Vector2Int(2, 0));
            for (int i = 0; i < 100; i++) from.Take(OreType.Coal, from.origin);
            Run(60f);
            Assert.That(to.items.Count, Is.InRange(40, 49), "about 0.8 coal a second for 60 s, less the few it burns");
            Assert.AreEqual(1, arm.fuelN, "it keeps one coal for itself");
        }

        // item 1: with no fuel it reaches for coal at its source even when the front does not want coal, and eats it
        [Test]
        public void NoFuel_ReachesForCoalAtTheSource_EvenForAnIronLine()
        {
            Knobs.Set("burner_arm_start_burn_s", 0f);
            var o = new Vector2Int(0, -200);
            var from = Chest.Make(o); var arm = BurnerArm.Make(o + Vector2Int.right, 1); var to = Chest.Make(o + new Vector2Int(2, 0));
            from.Take(OreType.Coal, from.origin); for (int i = 0; i < 20; i++) from.Take(OreType.Iron, from.origin);
            Run(10f);
            Assert.AreEqual(0, from.CountOf(OreType.Coal), "it took the coal for itself");
            Assert.AreEqual(0, to.CountOf(OreType.Coal), "and did not hand it on");
            Assert.That(to.CountOf(OreType.Iron), Is.InRange(6, 9), "then moved iron");
        }

        // item 1: a new arm starts with burner_arm_start_burn_s of burn: it moves items with no coal at all, then stops
        [Test]
        public void NewArm_StartsWithASmallBurn_ThenStops()
        {
            Assert.AreEqual(10f, Knobs.Get("burner_arm_start_burn_s", -1f));
            var o = new Vector2Int(0, -200);
            var from = Chest.Make(o); var arm = BurnerArm.Make(o + Vector2Int.right, 1); var to = Chest.Make(o + new Vector2Int(2, 0));
            for (int i = 0; i < 40; i++) from.Take(OreType.Iron, from.origin);
            Run(20f);
            Assert.That(to.items.Count, Is.InRange(7, 9), "about 10 s of work");
            Assert.AreEqual(3, arm.RawState, "then the no-fuel badge");
        }

        // item 1: a burner drill only holds its ore (or hands it to what is on its out tile); an arm behind any of its 4 tiles takes
        // from that held stack, and an arm napping beside an empty drill wakes when ore comes up
        [Test]
        public void ArmTakesFromTheDrill_AnyTile_AndWakesWhenOreComesUp()
        {
            CoalPatch(0, -210, 2, 2);
            var d = BurnerDrill.Make(new Vector2Int(0, -210), 0); // out tile (0,-208)
            var arm = BurnerArm.Make(new Vector2Int(2, -209), 1); // behind the drill's tile (1,-209), not its out tile
            var to = Chest.Make(new Vector2Int(3, -209));
            Run(2f);
            Assert.IsTrue(arm.asleep, "nothing to take yet: the arm naps");
            d.Take(OreType.Coal, d.origin);
            Run(30f);
            Assert.Greater(to.items.Count, 3, "the arm woke and moved the drill's coal");
        }

        // director's call (7 Dec): the first arm needs no fuel and is slow instead. Knob at 0: no coal anywhere, it moves iron ore
        // from a burner drill's held stack into a smelter; no fuel taken, no badge, 2 s a cycle
        [Test]
        public void NoFuelArm_MovesIronFromADrillIntoASmelter_WithNoCoalAnywhere()
        {
            Knobs.Set("burner_arm_needs_fuel", 0f); Knobs.Reload(); // the csv's start values: needs fuel 0, cycle 2
            Assert.IsFalse(BurnerArm.NeedsFuel);
            Assert.AreEqual(2f, Knobs.Get("burner_arm_cycle_s", -1f), "0.5 items a second");
            Knobs.Set("smelter_auto_ore", 2f); // PF-6 item 1: the default is the cap now
            var o = new Vector2Int(0, -200);
            var d = BurnerDrill.Make(o, 0); d.outType = OreType.Iron; d.outN = 10; // the drill's held iron (no coal: it mines nothing more)
            var arm = BurnerArm.Make(o + new Vector2Int(0, 2), 0); // behind it: the drill's top-left tile
            var sm = Smelter.Make(o + new Vector2Int(0, 3), 0);
            Assert.AreSame(d, Grid.At(o + new Vector2Int(0, 1))); Assert.AreSame(sm, Grid.At(arm.Front));
            Assert.IsFalse(arm.AcceptsFuel(OreType.Coal, false), "it takes no coal by hand");
            Run(10.5f);
            Assert.AreEqual(2, sm.oreN, "iron in the smelter, topped up to smelter_auto_ore (2: it has no coal to smelt with)");
            Assert.AreEqual(8, d.outN, "taken from the drill");
            Assert.AreEqual(0, arm.fuelN); Assert.AreNotEqual(3, arm.RawState, "no no-fuel badge");
            // the speed: chest to chest, 20 s
            var o2 = new Vector2Int(10, -200);
            var from = Chest.Make(o2); var arm2 = BurnerArm.Make(o2 + Vector2Int.right, 1); var to = Chest.Make(o2 + new Vector2Int(2, 0));
            for (int i = 0; i < 30; i++) from.Take(OreType.Iron, from.origin);
            Run(20f);
            Assert.That(to.items.Count, Is.InRange(9, 11), "about 0.5 items a second for 20 s, no coal");
        }
    }
}