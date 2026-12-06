using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // Research is paid in study packs per unit, Factorio-style: each unit eats its packs from a lab as it starts, every working
    // lab runs units side by side, a starved lab pauses. M1 v2 C1-5: the seven technologies; switching keeps every pack paid.
    public class ResearchTests
    {
        [SetUp] public void Up() { FreshStatics.Begin(); Tech.Reset(); Lab.All.Clear(); }
        [TearDown] public void Down() { Lab.All.Clear(); Grid.Clear(); Tech.Reset(); FreshStatics.End(); }

        static Lab NewLab(int packs)
        {
            var l = new Lab { kind = BKind.Lab, TestPowered = true };
            for (int i = 0; i < packs; i++) l.items.Add(OreType.Plug);
            Lab.All.Add(l); return l;
        }
        static int Packs() { int n = 0; foreach (var l in Lab.All) n += l.CountOf(OreType.Plug); return n; }

        [Test]
        public void TheSevenTechnologies_FromTheData()
        {
            var ids = new[] { "fitter", "turret", "wall", "firstguns", "logistics", "heatdrill", "fastarm" };
            var packs = new[] { 10, 10, 10, 10, 20, 25, 30 };
            Assert.AreEqual(7, Tech.Nodes.Length, "only the seven");
            for (int i = 0; i < 7; i++)
            {
                var n = Tech.Find(ids[i]); Assert.NotNull(n, ids[i]);
                Assert.AreEqual(packs[i], Tech.Units(n), ids[i] + " study packs");
                Assert.AreEqual(0, n.req.Length, ids[i] + " needs nothing first");
            }
            Assert.IsNull(Tech.Find("belts")); Assert.IsNull(Tech.Find("automation")); Assert.IsNull(Tech.Find("slot2"));
            CollectionAssert.AreEqual(new[] { OreType.Plug }, Lab.Packs, "labs take study packs only");
            Assert.IsFalse(new Lab().Accepts(OreType.Cam), "copper wire is not a pack");
        }

        [Test]
        public void TwoLabs_RunSideBySide_AndEatPacks()
        {
            var n = Tech.Find("fitter"); float ut = Tech.UnitTime(n);
            var a = NewLab(5); var b = NewLab(5);
            Assert.AreEqual(1, Tech.Click(n), "starts");
            Assert.AreEqual(2f, Tech.Speed, 0.01f);
            float t = 0f, dt = 0.1f; Tech.Node done = null;
            while (done == null && t < ut * 20) { done = Tech.Tick(dt); t += dt; }
            Assert.AreEqual(n, done);
            Assert.AreEqual(ut * 5, t, dt * 6, "10 units over 2 labs = 5 rounds");
            Assert.AreEqual(0, a.items.Count); Assert.AreEqual(0, b.items.Count);
            Assert.IsTrue(Tech.Done.Contains("fitter"));
            Assert.IsTrue(Tech.Unlocked[(int)BKind.Assembler], "the Fitter can be built");
        }

        [Test]
        public void StarvedLab_Pauses()
        {
            var n = Tech.Find("fitter"); float ut = Tech.UnitTime(n);
            var l = NewLab(0);
            Assert.AreEqual(1, Tech.Click(n));
            for (int i = 0; i < 300; i++) Tech.Tick(0.1f);
            Assert.AreEqual(0f, Tech.ActiveProgress, 0.001f, "no packs in the lab: no progress");
            l.items.Add(OreType.Plug);
            for (float t = 0; t < ut + 0.2f; t += 0.1f) Tech.Tick(0.1f);
            Assert.AreEqual(1, Tech.UnitsDone); Assert.AreEqual(0.1f, Tech.ActiveProgress, 0.001f);
        }

        [Test]
        public void Switch_MidWay_LosesNoPacks_AndResumes()
        {
            var a = Tech.Find("fitter"); var b = Tech.Find("wall"); float ut = Tech.UnitTime(a);
            NewLab(20);
            Tech.Click(a);
            for (float t = 0; t < ut * 3.5f; t += 0.1f) Tech.Tick(0.1f); // 3 done, the 4th half way (its pack eaten)
            Assert.AreEqual(3, Tech.UnitsDone); Assert.AreEqual(16, Packs());
            Assert.AreEqual(1, Tech.Click(b), "switching starts the other at once");
            Assert.AreEqual(b, Tech.Active); Assert.IsTrue(Tech.Paused.ContainsKey("fitter"));
            Assert.AreEqual(0.3f, Tech.PausedProgress(a), 0.001f);
            Tech.Node done = null; for (int i = 0; i < 10000 && done == null; i++) done = Tech.Tick(0.1f);
            Assert.AreEqual(b, done); Assert.AreEqual(6, Packs(), "the wall ate its 10");
            Tech.Click(a); done = null;
            for (int i = 0; i < 10000 && done == null; i++) done = Tech.Tick(0.1f);
            Assert.AreEqual(a, done);
            Assert.AreEqual(0, Packs(), "the Fitter ate 10 in all: 4 before the switch, 6 after (the half-done unit ran again for free)");
        }

        [Test]
        public void LabSpeed_TwoUnitsPerLab()
        {
            var n = Tech.Find("fitter"); float ut = Tech.UnitTime(n);
            NewLab(10); Tech.UnitsPerLab = 2;
            Tech.Click(n);
            float t = 0f, dt = 0.1f; Tech.Node done = null;
            while (done == null && t < ut * 20) { done = Tech.Tick(dt); t += dt; }
            Assert.AreEqual(ut * 5, t, dt * 6, "one lab running 2 units at once");
        }

        // ---- what the seven open
        static void Research(string id) { Tech.Done.Add(id); Tech.Find(id).apply(); }

        [Test]
        public void EachTech_OpensItsRows()
        {
            var opens = new (string id, BKind k)[] { ("fitter", BKind.Assembler), ("turret", BKind.Turret), ("wall", BKind.Wall), ("logistics", BKind.Underground), ("logistics", BKind.Splitter), ("heatdrill", BKind.BigDrill), ("fastarm", BKind.Arm) };
            foreach (var o in opens) Assert.IsFalse(Tech.Unlocked[(int)o.k], o.k + " locked first");
            Assert.IsFalse(Craft.ForItem(OreType.Clip).On);
            foreach (var o in opens) Research(o.id);
            Research("firstguns");
            foreach (var o in opens) Assert.IsTrue(Tech.Unlocked[(int)o.k], o.k + " opened by " + o.id);
            Assert.IsTrue(Craft.ForItem(OreType.Clip).On, "First guns opens the clip");
            Assert.AreEqual("Heat drill", GameState.BNames[(int)BKind.BigDrill]); Assert.AreEqual("Fast arm", GameState.BNames[(int)BKind.Arm]);
        }

        [Test]
        public void Fitter_MakesOpenParts_AtHalfSpeed_AllItsOutput()
        {
            Heat.OnForTest = 0;
            try
            {
                var f = new Assembler { kind = BKind.Assembler, origin = new Vector2Int(40, 40), dir = 0, TestShare = 1f };
                int wire = Assembler.IndexOf(OreType.Cam);
                f.SetRecipe(wire); Assert.AreNotEqual(wire, f.recipe, "copper wire is locked before Fine work");
                for (int i = 0; i < 10; i++) Unlocks.BarMade(OreType.CopperBar);
                f.SetRecipe(wire); Assert.AreEqual(wire, f.recipe);
                Assert.AreEqual(1f, Assembler.TimeOf(f.R), 1e-4f, "0.5 s by hand, 1 s in the Fitter");
                var back = f.origin * 2 - f.Front;
                Assert.IsTrue(f.CanTake(OreType.CopperBar, back));
                f.Take(OreType.CopperBar, back);
                for (int i = 0; i < 9; i++) f.Tick(0.1f);
                Assert.AreEqual(0, f.Drain().FindAll(o => o == OreType.Cam).Count, "not yet at 0.9 s");
                f.Take(OreType.CopperBar, back);
                for (int i = 0; i < 11; i++) f.Tick(0.1f);
                Assert.AreEqual(2, f.Drain().FindAll(o => o == OreType.Cam).Count, "one bar makes 2 wire");
                f.TestShare = 0.5f; f.Take(OreType.CopperBar, back);
                for (int i = 0; i < 15; i++) f.Tick(0.1f);
                Assert.AreEqual(0, f.Drain().FindAll(o => o == OreType.Cam).Count, "half heat: half speed");
            }
            finally { Heat.OnForTest = -1; }
        }

        [Test]
        public void HeatDrill_NoCoal_MinesOnHeat()
        {
            var o = new Vector2Int(0, -70);
            var p = new OrePatch(OreType.Iron, o.x, o.y, 2, 2, 300); for (int i = 0; i < p.amt.Length; i++) p.amt[i] = 300; OrePatches.All.Add(p);
            try
            {
                var d = new BurnerDrill { kind = BKind.BigDrill, origin = o, dir = 0, size = new Vector2Int(2, 2), TestShare = 1f }; Grid.Register(d);
                Assert.IsTrue(d.HeatFed);
                Assert.IsFalse(d.CanTake(OreType.Coal, o + Vector2Int.down), "takes no coal");
                for (int i = 0; i < 41; i++) { d.asleep = false; d.Tick(0.05f); }
                Assert.AreEqual(1, d.outN, "0.5 ore a second at full heat");
                d.TestShare = 0f;
                for (int i = 0; i < 100; i++) { d.asleep = false; d.Tick(0.05f); }
                Assert.AreEqual(1, d.outN, "no heat: no ore");
            }
            finally { OrePatches.All.Remove(p); }
        }

        [Test]
        public void FastArm_AlmostThreeTimesTheArm()
        {
            var arm = new Inserter { kind = BKind.Inserter }; var fast = new Inserter { kind = BKind.Arm };
            Assert.AreEqual(2.77f, arm.CycleS / fast.CycleS, 0.01f);
        }
    }
}
