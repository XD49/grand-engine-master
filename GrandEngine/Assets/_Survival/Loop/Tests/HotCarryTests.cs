using System.Collections.Generic;
using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;
using Bag = GE.Survival.Inventory.Inventory;

namespace GE.Survival.Loop.Tests
{
    // FOREST-ITEMS-B: the hot thing in the pack and the hearth's stones, as numbers. The materials are the tests' own
    public class HotCarryTests
    {
        const float Air = -10f;
        const float PerKw = 2.75f;

        static HotKind Tin() => new HotKind
        {
            Id = "embers_tin",
            Kg = 0.5f,
            StartC = 600f,
            OutC = 60f,
            FilledFrom = "empty_tin",
            Cold = "empty_tin",
            Heat = new MaterialHeat { HoldsJkgK = 1000f, LosesWm2K = 5f, TakesWm2K = 40f, KgM3 = 250f },
        };

        [TearDown]
        public void Back()
        {
            HotCarry.Heater = null;
            HotCarry.HeaterOut = null;
            HotCarry.PackShare = 0.5f;
        }

        [Test]
        public void ItWarmsLessAndLessAndThenItIsOut()
        {
            var tin = new HotThing(Tin(), 600f, 0.0);
            var bag = new Bag();
            bag.Add("embers_tin", tin);
            var gone = new List<HotThing>();
            float first = HotCarry.FeltC(bag, Air, PerKw);
            Assert.That(first, Is.InRange(0.5f, 3f));
            HotCarry.Cool(bag, Air, 600.0, gone);
            Assert.That(HotCarry.FeltC(bag, Air, PerKw), Is.LessThan(first));
            Assert.IsEmpty(gone);
            float outS = 0f;
            for (float s = 600f; s < 20000f && gone.Count == 0; s += 10f)
            {
                HotCarry.Cool(bag, Air, s, gone);
                outS = s;
            }
            Assert.AreEqual(1, gone.Count);
            System.Console.WriteLine($"log  tin of embers: +{first:0.0} C from the pack at first, +{first * 2f:0.0} C in the heater, out after {outS / 60f:0} min at {Air:0} C");
        }

        [Test]
        public void OneLongStepIsManyShortOnes()
        {
            var a = new HotThing(Tin(), 600f, 0.0);
            var b = new HotThing(Tin(), 600f, 0.0);
            a.Cool(Air, 1800.0);
            for (int s = 1; s <= 1800; s++) b.Cool(Air, s);
            Assert.AreEqual(a.C, b.C, 0.5f);
        }

        [Test]
        public void TheHeaterGivesAllOfIt()
        {
            var tin = new HotThing(Tin(), 600f, 0.0);
            var bag = new Bag();
            bag.Add("embers_tin", tin);
            float pack = HotCarry.FeltC(bag, Air, PerKw);
            // still in the bag as well: counted once
            HotCarry.Heater = tin;
            Assert.AreEqual(pack * 2f, HotCarry.FeltC(bag, Air, PerKw), 1e-4f);
            bag.Remove(tin);
            Assert.AreEqual(pack * 2f, HotCarry.FeltC(bag, Air, PerKw), 1e-4f);
        }

        [Test]
        public void TheHeatersThingCoolsAndSaysOnceThatItIsOut()
        {
            var tin = new HotThing(Tin(), 600f, 0.0);
            int said = 0;
            HotCarry.Heater = tin;
            HotCarry.HeaterOut = t => said++;
            Assert.IsFalse(HotCarry.CoolHeater(Air, 600.0));
            Assert.That(tin.C, Is.LessThan(tin.FirstC));
            Assert.IsTrue(HotCarry.CoolHeater(Air, 90000.0));
            Assert.IsNull(HotCarry.Heater);
            Assert.IsFalse(HotCarry.CoolHeater(Air, 90001.0));
            Assert.AreEqual(1, said);
        }

        [Test]
        public void ABareIdIsCold()
        {
            var bag = new Bag();
            bag.Add("embers_tin", "embers_tin");
            Assert.AreEqual(0f, HotCarry.FeltC(bag, Air, PerKw));
        }

        [Test]
        public void HeGetsBackNoMoreRockThanHeGave()
        {
            Assert.AreEqual(20, HearthRule.Back(40f, 2f));
            Assert.AreEqual(13, HearthRule.Back(40f, 3f));
            Assert.AreEqual(0, HearthRule.Back(40f, 0f));
        }

        [Test]
        public void AStoneIsAsMuchLargerAsItsWeight()
        {
            Assert.AreEqual(1f, HearthRule.Larger(2f, 2f), 1e-4f);
            Assert.AreEqual(2.5f, Mathf.Pow(HearthRule.Larger(5f, 2f), 3f), 1e-3f);
        }

        [Test]
        public void TheRingTouchesTheFlames()
        {
            var set = new HearthSettings();
            Assert.That(HearthRule.Radius(set, 0.6f, 0.2f) - 0.6f, Is.LessThanOrEqualTo(0.15f));
            Assert.AreEqual(set.leastR, HearthRule.Radius(set, 0.1f, 0.2f));
            Assert.AreEqual(0.8f, HearthRule.Radius(set, 0.6f, 0.4f), 1e-4f, "a deep stone stands outside the fire");
        }

        [Test]
        public void TheHearthStaysWarmLongerThanTheLooseRing()
        {
            var rock = new MaterialHeat { HoldsJkgK = 790f, TakesWm2K = 40f, LosesWm2K = 10f, KgM3 = 2600f };
            var set = new HearthSettings();
            float each = 40f / set.stones;
            float Left(float kg, float hours) => HeatRule.Step(HeatRule.Step(Air, rock, kg, 650f, 1f, Air, 3f * 3600f), rock, kg, 0f, 0f, Air, hours * 3600f);
            float Felt(float kg, float hours) => PerKw * set.stones * (Left(kg, hours) - Air) * 10f * HeatRule.AreaM2(kg, 2600f) * 0.001f;
            for (int h = 1; h <= 4; h++)
            {
                Assert.That(Left(each, h), Is.GreaterThan(Left(2f, h)));
                System.Console.WriteLine($"log  {h} h after a 3 h fire, 8 stones felt at 1 m: loose ring +{Felt(2f, h):0.0} C, hearth +{Felt(each, h):0.0} C");
            }
        }
    }
}
