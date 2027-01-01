using System.Collections.Generic;
using GE.Survival.Fire;
using GE.Survival.Inventory;
using NUnit.Framework;

namespace GE.Survival.Loop.Tests
{
    // The storage box's save keeps what a thing holds: heat, uses, a device's charge, a gun's rounds (WORN-BY-HAND-1)
    public class ThingStateTests
    {
        static readonly HotKind Stone = new HotKind { Id = "hot_stone", Name = "hot stone", Kg = 2f, StartC = 400f, OutC = 100f, Cold = "cobble", Heat = new MaterialHeat { HoldsJkgK = 790f, LosesWm2K = 10f, TakesWm2K = 40f, KgM3 = 2600f } };

        [SetUp]
        public void Before()
        {
            HotCarry.Kinds = new List<HotKind> { Stone };
            ThingState.Unread = 0;
        }
        [TearDown]
        public void After() => HotCarry.Kinds = null;

        // ---- the state of a thing, there and back through the numbers of a land page ----
        static object Box(object thing, string id, double savedAt, double loadedAt, out int entries)
        {
            var page = new Dictionary<string, float[]>();
            var slot = new Slot { Id = id };
            slot.Things.Add(id);
            slot.Things.Add(thing);
            ThingState.PlaceOut(page, "-120_3400", 7, slot, savedAt);
            entries = page.Count;
            foreach (var k in page.Keys) Assert.IsTrue(ThingState.IsPlaceKey(k));
            Assert.IsNull(ThingState.BoxIn(page, "-120_340"), "another box's states");
            var states = ThingState.BoxIn(page, "-120_3400");
            return states == null ? id : ThingState.In(id, states[(7, 1)].words, states[(7, 1)].n, loadedAt);
        }

        [Test]
        public void ANameAloneAddsNothingToTheBoxSave()
        {
            Assert.AreEqual("scrap", Box("scrap", "scrap", 5.0, 5.0, out int entries));
            Assert.AreEqual(0, entries);
        }

        [Test]
        public void ADroppedHotStoneComesBackUnderItsOwnId()
        {
            object t = new HotThing(Stone, 300f, 10.0);
            Assert.AreEqual("hot_stone", t.ToString()); // a bundle on the ground asks the thing for its id this way
        }

        [Test]
        public void AHotStoneKeepsItsHeatAndCoolsForTheTimeBetween()
        {
            var a = new HotThing(Stone, 300f, 400f, 1000.0, 0f);
            var b = (HotThing)Box(a, "hot_stone", 1000.0, 1600.0, out _);
            Assert.AreEqual(300f, b.C);
            Assert.AreEqual(400f, b.FirstC);
            Assert.AreEqual(600f, b.BehindS(1600.0), 0.01f);
            a.Cool(-10f, 1600.0);
            b.Cool(-10f, 1600.0);
            Assert.AreEqual(a.C, b.C, 0.01f);
            Assert.Less(b.C, 300f);
        }

        [Test]
        public void AToolKeepsItsUses()
        {
            var b = (Worn)Box(new Worn("axe", 40) { Left = 13 }, "axe", 0.0, 0.0, out _);
            Assert.AreEqual("axe", b.Id);
            Assert.AreEqual(40, b.Max);
            Assert.AreEqual(13, b.Left);
        }

        [Test]
        public void ALightAHeaterAndARifleKeepWhatTheyHold()
        {
            var lamp = (GearThing)Box(new GearThing("head_lamp") { Cell = "power_cell", Charge = 37.5f, On = true }, "head_lamp", 0.0, 0.0, out _);
            Assert.AreEqual("power_cell", lamp.Cell);
            Assert.AreEqual(37.5f, lamp.Charge);
            Assert.IsTrue(lamp.On);

            var empty = (GearThing)Box(new GearThing("head_lamp"), "head_lamp", 0.0, 0.0, out _);
            Assert.IsNull(empty.Cell);
            Assert.IsFalse(empty.On);

            var full = new GearThing("heater");
            full.Hot.Add(new HotThing(Stone, 300f, 10.0));
            full.Hot.Add(new HotThing(Stone, 200f, 10.0));
            var heater = (GearThing)Box(full, "heater", 10.0, 10.0, out _);
            Assert.AreEqual(2, heater.Hot.Count);
            Assert.AreEqual(200f, heater.Hot[1].C);

            var rifle = (GearThing)Box(new GearThing("rifle") { Rounds = 12, Mods = new[] { 0, 2, 0, 0, 5, 0 } }, "rifle", 0.0, 0.0, out _);
            Assert.AreEqual("rifle", rifle.ToString());
            Assert.AreEqual(12, rifle.Rounds);
            CollectionAssert.AreEqual(new[] { 0, 2, 0, 0, 5, 0 }, rifle.Mods);
            Assert.AreEqual(0, ThingState.Unread);
        }

        [Test]
        public void WordsThisBuildCannotReadGiveTheThingWithoutItsState()
        {
            Assert.AreEqual("hot_stone", ThingState.In("hot_stone", "hot|lava_lump", new float[3], 0.0));
            Assert.AreEqual("rifle", ThingState.In("rifle", "gear|", new float[] { 0f, 0f, 5f, 6f }, 0.0));
            Assert.AreEqual("axe", ThingState.In("axe", "later|x", null, 0.0));
            Assert.AreEqual(3, ThingState.Unread);
        }
    }
}
