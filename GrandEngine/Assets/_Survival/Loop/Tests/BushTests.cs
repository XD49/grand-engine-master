using System.Collections.Generic;
using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;
using Bag = GE.Survival.Inventory.Inventory;

namespace GE.Survival.Loop.Tests
{
    // FOREST-ITEMS-B: the berry bush's days and the hot stone, as numbers. The materials are the tests' own
    public class BushTests
    {
        const float Day = 1800f;
        const float Air = -10f;
        const float PerKw = 2.75f;

        [Test]
        public void PickedItIsBareUntilItsDaysAreOver()
        {
            var picks = new BushPicks();
            picks.Time(100.0);
            Assert.IsTrue(picks.Full("a", 20f, 100.0, Day), "never picked");
            picks.Set("a", 100.0);
            Assert.IsFalse(picks.Full("a", 20f, 100.0, Day));
            Assert.IsFalse(picks.Full("a", 20f, 100.0 + 19 * Day, Day));
            Assert.IsTrue(picks.Full("b", 20f, 100.0, Day), "the next bush is its own");
            Assert.IsTrue(picks.Full("a", 20f, 100.0 + 20 * Day, Day));
            Assert.AreEqual(0, picks.All.Count, "back, so nothing to keep");
        }

        [Test]
        public void WithNoDaysItNeverComesBack()
        {
            var picks = new BushPicks();
            picks.Set("a", 0.0);
            Assert.IsFalse(picks.Full("a", 0f, 1e9, Day));
        }

        [Test]
        public void AnotherWorldKnowsNoPicks()
        {
            var picks = new BushPicks();
            picks.Time(5000.0);
            picks.Set("a", 5000.0);
            picks.Time(5001.0);
            Assert.AreEqual(1, picks.All.Count);
            picks.Time(3.0);
            Assert.AreEqual(0, picks.All.Count);
        }

        [Test]
        public void ItsTipsStandOutOfAnySnow()
        {
            var k = new BushKind { TallM = 0.6f, OutM = 0.25f };
            Assert.AreEqual(10f, k.FootY(10f, 10.1f), 1e-4f, "thin snow: it stands on the ground");
            Assert.AreEqual(12.25f, k.FootY(10f, 12f) + 0.6f, 1e-4f, "deep snow: 25 cm stand out");
        }

        static HotKind Stone() => new HotKind
        {
            Id = "hot_stone",
            Name = "hot stone",
            Kg = 2f,
            StartC = 400f,
            OutC = 100f,
            Cold = "cobble",
            Heat = new MaterialHeat { HoldsJkgK = 790f, LosesWm2K = 10f, TakesWm2K = 40f, KgM3 = 2600f },
        };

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

        [Test]
        public void OnlyAHotStoneIsTakenHot()
        {
            var kinds = new List<HotKind> { Tin(), Stone() };
            Assert.IsNull(HotStoneRule.Of(kinds, "cobble", Air));
            Assert.IsNull(HotStoneRule.Of(kinds, "cobble", 100f));
            Assert.AreEqual("hot_stone", HotStoneRule.Of(kinds, "cobble", 101f).Id);
            Assert.IsNull(HotStoneRule.Of(kinds, "stick", 200f));
            Assert.IsNull(HotStoneRule.Of(kinds, "empty_tin", 200f), "a tin is filled, not picked up hot");
        }

        [Test]
        public void ItComesAtItsOwnHeatUpToTheRowsMost()
        {
            Assert.AreEqual(140f, HotStoneRule.Taken(Stone(), 140f));
            Assert.AreEqual(400f, HotStoneRule.Taken(Stone(), 500f));
        }

        [Test]
        public void AFullPackOfStonesWarmsAsOne()
        {
            var bag = new Bag();
            bag.Add("hot_stone", new HotThing(Stone(), 400f, 0.0));
            float one = HotCarry.FeltC(bag, Air, PerKw);
            Assert.That(one, Is.InRange(0.5f, 1f));
            for (int n = 0; n < 20; n++) bag.Add("hot_stone", new HotThing(Stone(), 300f, 0.0));
            Assert.AreEqual(one, HotCarry.FeltC(bag, Air, PerKw), 1e-4f);
            bag.Add("embers_tin", new HotThing(Tin(), 600f, 0.0));
            Assert.That(HotCarry.FeltC(bag, Air, PerKw), Is.InRange(one, 1.4f), "the tin is the best one now");
        }

        static float First(HotKind k, out float minutes)
        {
            var hot = new HotThing(k, k.StartC, 0.0);
            var bag = new Bag();
            bag.Add(k.Id, hot);
            float felt = HotCarry.FeltC(bag, Air, PerKw);
            double s = 0;
            while (!hot.Out && s < 100000)
            {
                s += 10;
                hot.Cool(Air, s);
            }
            minutes = (float)(s / 60);
            return felt;
        }

        [Test]
        public void HeIsToldHowHotTheStoneIs()
        {
            Assert.AreEqual("the hot stone, about 250 C: it warms you from the pack", HotStoneRule.Words(Stone(), 250f, 0.58f));
            StringAssert.StartsWith("the hot stone, about 70 C: too weak", HotStoneRule.Words(Stone(), 69f, 0.18f));
        }

        [Test]
        public void TheBerriesAreRed()
        {
            var c = BushKind.Hex("6B1A1A");
            Assert.AreEqual(107f / 255f, c.r, 1e-4f);
            Assert.AreEqual(26f / 255f, c.b, 1e-4f);
            Assert.Throws<System.FormatException>(() => BushKind.Hex("red"));
        }

        [Test]
        public void TheStoneIsWeakerThanTheTinAndLastsLonger()
        {
            float stone = First(Stone(), out float stoneMin);
            float tin = First(Tin(), out float tinMin);
            System.Console.WriteLine($"log  from the pack at {Air:0} C: hot stone +{stone:0.0} C for {stoneMin:0} min, tin of embers +{tin:0.0} C for {tinMin:0} min");
            Assert.That(stone, Is.LessThan(tin));
            Assert.That(stoneMin, Is.GreaterThan(tinMin));
        }
    }
}
