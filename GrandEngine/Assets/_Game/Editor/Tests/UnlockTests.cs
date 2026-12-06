using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // M1 v2 C1-5 push 1: recipes come from recipes.csv; the start set; the three free unlocks fire once on their counts.
    public class UnlockTests
    {
        [SetUp] public void Up() { FreshStatics.Begin(); Tech.Reset(); }
        [TearDown] public void Down() { Grid.Clear(); Tech.Reset(); FreshStatics.End(); }

        [Test]
        public void StartSet_OnlyTheBriefsList()
        {
            foreach (var k in new[] { BKind.Smelter, BKind.Drill, BKind.BurnerArm, BKind.Belt, BKind.Chest })
                Assert.IsTrue(Tech.Unlocked[(int)k], k + " is open from the start");
            foreach (var k in new[] { BKind.Inserter, BKind.Lab, BKind.Tap, BKind.Shaft, BKind.Underground, BKind.Splitter, BKind.Assembler, BKind.Turret, BKind.Wall, BKind.BigDrill, BKind.Forge, BKind.Rack, BKind.Arm })
                Assert.IsFalse(Tech.Unlocked[(int)k], k + " is locked at the start");
            Assert.IsTrue(Craft.ForItem(OreType.Gear).On, "gears by hand from the start");
            Assert.IsFalse(Craft.ForItem(OreType.Circuit).On, "control plate waits for Fine work");
            Assert.IsNull(Craft.ForItem(OreType.IronBar), "no hand smelting: bars come from smelters");
            Assert.IsNull(Craft.ForItem(OreType.Lens), "nothing outside recipes.csv");
        }

        [Test]
        public void Recipes_FromTheData()
        {
            var plate = Craft.ForItem(OreType.Circuit);
            Assert.AreEqual(0.5f, plate.time, 1e-4f, "control plate 0.5 s (checked 7 Dec)");
            Assert.AreEqual(4, plate.ins.Length, "1 iron bar + 3 copper wire");
            Assert.AreEqual(2, Craft.ForItem(OreType.Cam).amount, "copper wire makes 2");
            var lab = Craft.For(BKind.Lab);
            Assert.AreEqual(20, lab.ins.Length, "10 control plates + 10 gears");
            Assert.AreEqual(4, lab.Bins.Length, "+ 4 belts from stock");
            Assert.AreEqual("Control plate", Ore.Name(OreType.Circuit));
        }

        [Test]
        public void FineWork_At10CopperBars_Once()
        {
            int fired = 0; string what = null; Unlocks.Opened = (w, g) => { fired++; what = w; };
            try
            {
                for (int i = 0; i < 9; i++) Unlocks.BarMade(OreType.CopperBar);
                Assert.IsFalse(Unlocks.HasFree("finework"));
                Assert.AreEqual("Locked: make 10 copper bars (9/10)", Tech.LockedText(BKind.Lab));
                Unlocks.BarMade(OreType.CopperBar);
                Assert.IsTrue(Unlocks.HasFree("finework"));
                Assert.AreEqual(1, fired); StringAssert.Contains("FINE WORK", what);
                Assert.IsTrue(Tech.Unlocked[(int)BKind.Lab] && Tech.Unlocked[(int)BKind.Inserter]);
                Assert.IsTrue(Craft.ForItem(OreType.Circuit).On && Craft.ForItem(OreType.Cam).On);
                for (int i = 0; i < 20; i++) Unlocks.BarMade(OreType.CopperBar);
                Assert.AreEqual(1, fired, "once");
                Assert.IsFalse(Tech.Unlocked[(int)BKind.Tap], "iron is a different count");
            }
            finally { Unlocks.Opened = null; }
        }

        [Test]
        public void HeatPower_At50IronBars()
        {
            for (int i = 0; i < 49; i++) Unlocks.BarMade(OreType.IronBar);
            Assert.IsFalse(Tech.Unlocked[(int)BKind.Tap]);
            Unlocks.BarMade(OreType.IronBar);
            Assert.IsTrue(Tech.Unlocked[(int)BKind.Tap] && Tech.Unlocked[(int)BKind.Shaft]);
            Assert.IsFalse(Tech.Unlocked[(int)BKind.Lab]);
        }

        [Test]
        public void StudyPack_OnTheFirstLabBuilt()
        {
            Assert.IsFalse(Craft.ForItem(OreType.Plug).On);
            Unlocks.Built(BKind.Chest);
            Assert.IsFalse(Unlocks.HasFree("studypack"));
            Unlocks.Built(BKind.Lab);
            Assert.IsTrue(Unlocks.HasFree("studypack"));
            Assert.IsTrue(Craft.ForItem(OreType.Plug).On);
            Assert.AreEqual(5f, Craft.ForItem(OreType.Plug).time, 1e-4f);
        }

        [Test]
        public void BarsMadeBySmelters_Count_PickedUpDoNot()
        {
            var s = new Smelter { origin = new Vector2Int(0, -70), kind = BKind.Smelter }; Grid.Register(s);
            var back = s.origin + Vector2Int.down;
            s.Take(OreType.Copper, back); s.Take(OreType.Copper, back); s.Take(OreType.Coal, back);
            int n = Mathf.RoundToInt(7f / Sim.Dt); for (int i = 0; i < n; i++) s.Tick(Sim.Dt);
            Assert.AreEqual(2, Unlocks.CopperBarsMade, "two bars made");
            s.TakeOne(2, out _); // taken out of the output slot: not made again
            Assert.AreEqual(2, Unlocks.CopperBarsMade);
        }
    }
}
