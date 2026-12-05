using NUnit.Framework;

namespace GrandEngine.Tests
{
    // Smelter phase 2 (Systems keys note, LOCKED 13:55): research is paid in keys per unit, Factorio-style. Each unit eats its
    // keys from a lab as it starts, every working lab runs units side by side, and a starved lab pauses the research.
    public class ResearchTests
    {
        [SetUp] public void Up() { FreshStatics.Begin(); Tech.Reset(); Lab.All.Clear(); }
        [TearDown] public void Down() { Lab.All.Clear(); Tech.Reset(); FreshStatics.End(); }

        static Lab NewLab(int plugs, int cams = 0)
        {
            var l = new Lab { kind = BKind.Lab, TestPowered = true };
            for (int i = 0; i < plugs; i++) l.items.Add(OreType.Plug);
            for (int i = 0; i < cams; i++) l.items.Add(OreType.Cam);
            Lab.All.Add(l); return l;
        }

        [Test]
        public void Keys_SpreadEvenly_OverUnits()
        {
            var n = Tech.Find("slot3"); Assert.NotNull(n, "slot3 in techs.csv");
            Assert.AreEqual(75, Tech.Units(n), "units = the bigger key count");
            int p = 0, c = 0; for (int i = 0; i < Tech.Units(n); i++) { p += Tech.KeysForUnit(n, OreType.Plug, i); c += Tech.KeysForUnit(n, OreType.Cam, i); }
            Assert.AreEqual(75, p); Assert.AreEqual(50, c, "the smaller kind comes out exact");
            Assert.AreEqual(10, Tech.Units(Tech.Find("belts")));
            Assert.IsNull(Tech.Find("chargeforge"), "Charge forge is parked (its row is off)");
            Assert.AreEqual(14, System.Array.FindAll(Tech.Nodes, t => t.col <= 2).Length);
        }

        [Test]
        public void TwoLabs_RunSideBySide_AndEatKeys()
        {
            var n = Tech.Find("belts"); float ut = Tech.UnitTime(n);
            var a = NewLab(5); var b = NewLab(5);
            Assert.AreEqual(1, Tech.Click(n), "starts (embers only)");
            Assert.AreEqual(2f, Tech.Speed, 0.01f);
            float t = 0f, dt = 0.1f; Tech.Node done = null;
            while (done == null && t < ut * 20) { done = Tech.Tick(dt); t += dt; }
            Assert.AreEqual(n, done);
            Assert.AreEqual(ut * 5, t, dt * 6, "10 units over 2 labs = 5 rounds");
            Assert.AreEqual(0, a.items.Count); Assert.AreEqual(0, b.items.Count);
            Assert.IsTrue(Tech.Done.Contains("belts"));
        }

        [Test]
        public void StarvedLab_Pauses_NoPocketKeys()
        {
            var n = Tech.Find("belts"); float ut = Tech.UnitTime(n);
            var l = NewLab(0);
            Assert.AreEqual(1, Tech.Click(n));
            for (int i = 0; i < 300; i++) Tech.Tick(0.1f);
            Assert.AreEqual(0f, Tech.ActiveProgress, 0.001f, "no keys in the lab: no progress");
            l.items.Add(OreType.Plug);
            for (float t = 0; t < ut + 0.2f; t += 0.1f) Tech.Tick(0.1f);
            Assert.AreEqual(1, Tech.UnitsDone); Assert.AreEqual(0.1f, Tech.ActiveProgress, 0.001f);
        }

        [Test]
        public void LabSpeed_TwoUnitsPerLab()
        {
            var n = Tech.Find("belts"); float ut = Tech.UnitTime(n);
            NewLab(10); Tech.UnitsPerLab = 2;
            Tech.Click(n);
            float t = 0f, dt = 0.1f; Tech.Node done = null;
            while (done == null && t < ut * 20) { done = Tech.Tick(dt); t += dt; }
            Assert.AreEqual(ut * 5, t, dt * 6, "one lab running 2 units at once");
        }
    }
}
