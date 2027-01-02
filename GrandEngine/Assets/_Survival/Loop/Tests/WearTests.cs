using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using GE.Survival.Inventory;
using NUnit.Framework;
using Bag = GE.Survival.Inventory.Inventory;

namespace GE.Survival.Loop.Tests
{
    // WORN-BY-HAND-1, with the game's own tables: nothing is worn by itself, nothing is lost or doubled
    public class WearTests
    {
        const string Dir = "Assets/StreamingAssets/Tables/";
        static Table Csv(string name)
        {
            var t = TableReader.Parse(TableReader.Spec(name), File.ReadAllText(Dir + name + ".csv"), name + ".csv");
            Assert.IsFalse(t.Refused, name + ": " + t.Why);
            Assert.IsEmpty(t.Faults, name);
            return t;
        }
        static List<string> Slots()
        {
            var ids = new List<string>();
            foreach (var line in File.ReadAllLines(Dir + "gear_slots.csv")) ids.Add(line.Split(',')[0]);
            ids.RemoveAt(0);
            return ids;
        }

        sealed class Device : IWearEffect
        {
            public string Does { get; set; }
            public GearThing Now;
            public bool Loose; // it works though nobody put it on (an older save)
            public string Works => Now != null ? Now.Id : Loose ? "head_lamp" : null;
            public int Ons, Offs;
            public float Charge;
            public void On(WornGear who, WearRow row, GearThing t) { Assert.IsNull(Now, "two at once"); Now = t; Charge = t.Charge; Ons++; }
            public void Off(WornGear who, WearRow row, GearThing t) { if (!Loose) Assert.AreSame(Now, t); t.Charge = Charge; Now = null; Loose = false; Offs++; }
            public void Sync(WornGear who, WearRow row, GearThing t) => t.Charge = Charge;
        }

        Bag bag;
        WornGear gear;
        Device light;

        [SetUp]
        public void Before()
        {
            WearRow.All = WearRow.Read(Csv("wear"));
            WearSettings.Live.wornWeighs = 0f;
            light = new Device { Does = "light" };
            WornGear.Device(light);
            WornGear.Device(new Device { Does = "heater" });
            WornGear.Device(new Device { Does = "gun" });
            (bag, gear) = Player(0);
        }
        [TearDown]
        public void After()
        {
            WearRow.All = null;
            WearSettings.Live.wornWeighs = 0f;
        }
        static (Bag, WornGear) Player(int id)
        {
            var b = new Bag(10, 30) { PackFirst = true, StackOf = _ => 1 };
            return (b, new WornGear(id, b, Slots()));
        }
        int Put(string id) => bag.Add(id, id);
        int GearAt(string id) => bag.Size + gear.PlaceOf(id);
        int All() { int n = bag.Total; foreach (var s in bag.Gear) n += s.Count; return n; }

        [Test]
        public void EveryRowIsAThingWithAPlaceAndAStackOfOne()
        {
            var stacks = new Dictionary<string, string>();
            foreach (var line in File.ReadAllLines(Dir + "things.csv")) { var c = line.Split(','); stacks[c[0]] = c[2]; }
            var slots = Slots();
            Assert.Greater(WearRow.All.Count, 0);
            foreach (var r in WearRow.All.Values)
            {
                Assert.IsTrue(stacks.TryGetValue(r.Id, out var stack), r.Id + " has no row in things.csv");
                Assert.AreEqual("1", stack, r.Id);
                foreach (var p in r.Places) Assert.Contains(p, slots, r.Id);
                if (r.Ammo != null) Assert.IsTrue(stacks.ContainsKey(r.Ammo), r.Id);
            }
        }

        [Test]
        public void NothingIsWornByItself()
        {
            foreach (var id in WearRow.All.Keys) Assert.GreaterOrEqual(Put(id), bag.BarSlots, id);
            gear.Look();
            foreach (var id in WearRow.All.Keys) Assert.IsFalse(gear.Wears(id), id);
            Assert.AreEqual(0, light.Ons);
        }

        [Test]
        public void EachGoesOnAndOffByHisActAndNoneIsLost()
        {
            foreach (var id in WearRow.All.Keys)
            {
                int at = Put(id);
                Assert.IsTrue(gear.Mine(at), id);
                Assert.IsTrue(gear.Act(at, out var said), id);
                Assert.AreEqual(WearRow.Of(id).SaidOn, said);
                Assert.IsTrue(gear.Wears(id), id);
                Assert.AreEqual(0, bag.CountOf(id), id);
                Assert.IsTrue(gear.Act(GearAt(id), out said), id);
                Assert.AreEqual(WearRow.Of(id).SaidOff, said);
                Assert.IsFalse(gear.Wears(id), id);
                Assert.AreEqual(1, bag.CountOf(id), id);
            }
            Assert.AreEqual(WearRow.All.Count, All());
        }

        [Test]
        public void HisBodyShowsWhatLiesInTheHandsPlaceAndOnlyHis()
        {
            Assert.AreEqual("", gear.LookIn("hands"), "he starts bare-handed");
            int at = Put("gloves");
            Assert.AreEqual("", gear.LookIn("hands"), "in the pack they are not worn");
            gear.Act(at, out _);
            Assert.AreEqual(WearRow.Of("gloves").Look, gear.LookIn("hands"));
            Assert.AreEqual("", gear.LookIn("feet"));
            var (_, other) = Player(78);
            Assert.AreEqual("", other.LookIn("hands"));
            gear.Act(GearAt("gloves"), out _);
            Assert.AreEqual("", gear.LookIn("hands"));
            gear.Act(Put("snowshoes"), out _);
            Assert.AreEqual("", gear.LookIn("feet"), "snowshoes draw themselves: his feet stay as they are");
        }

        [Test]
        public void AThingThatCannotBeWornIsNotHisAct()
        {
            int at = Put("stick");
            Assert.IsFalse(gear.Mine(at));
            Assert.IsFalse(gear.Act(at, out var said));
            Assert.AreEqual("", said);
            Assert.AreEqual(1, bag.CountOf("stick"));
        }

        [Test]
        public void ClothesForTheCoatChangePlacesEvenWithAFullPack()
        {
            gear.Act(Put("coat"), out _);
            int at = Put("clothes");
            while (bag.HasRoom("stick")) Put("stick");
            int all = All();
            Assert.IsTrue(gear.Act(at, out _));
            Assert.IsTrue(gear.Wears("clothes"));
            Assert.IsFalse(gear.Wears("coat"));
            Assert.AreEqual("coat", bag.Slots[at].Id);
            Assert.AreEqual(all, All());
        }

        [Test]
        public void AFullPackKeepsItOnHimAndTheBarStaysEmpty()
        {
            gear.Act(Put("coat"), out _);
            while (bag.HasRoom("stick")) Put("stick");
            Assert.IsFalse(gear.Act(GearAt("coat"), out var said));
            Assert.AreEqual("the pack is full", said);
            Assert.IsTrue(gear.Wears("coat"));
            for (int i = 0; i < bag.BarSlots; i++) Assert.IsTrue(bag.Slots[i].Empty);
        }

        [Test]
        public void ASecondLightChangesWithTheFirstAndEachKeepsItsCharge()
        {
            var a = new GearThing("head_lamp") { Cell = "power_cell", Charge = 80f };
            var b = new GearThing("head_lamp") { Cell = "power_cell", Charge = 20f };
            gear.Act(bag.Add("head_lamp", a), out _);
            light.Charge = 65f;
            int at = bag.Add("head_lamp", b);
            Assert.IsTrue(gear.Act(at, out _));
            Assert.AreSame(b, gear.Thing("head_lamp"));
            Assert.AreSame(b, light.Now);
            Assert.AreEqual(65f, a.Charge);
            Assert.AreEqual(20f, light.Charge);
            Assert.AreSame(a, bag.Slots[at].Things[0]);
            Assert.AreEqual(2, All());
        }

        [Test]
        public void ADragObeysTheSameRule()
        {
            int lamp = Put("head_lamp"), second = Put("head_lamp"), stick = Put("stick");
            int d1 = bag.Size + Slots().IndexOf("device_1"), body = bag.Size + Slots().IndexOf("body");
            Assert.AreEqual(Moves.Result.Refused, Moves.Move(bag, stick, body, 1));
            Assert.AreEqual(Moves.Result.Refused, Moves.Move(bag, lamp, body, 1));
            Assert.AreEqual(Moves.Result.Moved, Moves.Move(bag, lamp, d1, 1));
            Assert.AreEqual(Moves.Result.Refused, Moves.Move(bag, second, d1 + 1, 1), "two lights on one head");
            gear.Look();
            Assert.IsNotNull(light.Now);
            Assert.IsNotNull(gear.Thing("head_lamp"), "a bare name becomes a thing with a state");
            Assert.AreEqual(1, Moves.Take(bag, d1, 1, out _).Count);
            gear.Look();
            Assert.IsNull(light.Now);
        }

        [Test]
        public void WhatWorkedBeforeGetsItsThingOnHim()
        {
            light.Loose = true;
            light.Charge = 40f;
            gear.Look();
            gear.Adopt(_ => Assert.Fail("nothing falls"));
            Assert.IsTrue(gear.Wears("head_lamp"));
            gear.Look();
            Assert.AreEqual(0, light.Ons, "it works already");
            Assert.AreEqual(0, light.Offs);
        }

        [Test]
        public void AMakerThatPutsItOnHimTheOldWayFindsItInThePack()
        {
            gear.Adopt(_ => { });
            light.Loose = true;
            gear.Look();
            gear.Adopt(_ => Assert.Fail("the pack has room"));
            Assert.IsFalse(gear.Wears("head_lamp"));
            Assert.AreEqual(1, bag.CountOf("head_lamp"));
            Assert.IsNull(light.Works);
            while (bag.HasRoom("stick")) Put("stick");
            light.Loose = true;
            int lay = 0;
            gear.Adopt(_ => lay++);
            Assert.AreEqual(1, lay);
        }

        [Test]
        public void ALoadSetsTheDevicesByTheSavedThings()
        {
            gear.Act(Put("head_lamp"), out _);
            gear.Forget();
            var place = bag.Gear[gear.PlaceOf("head_lamp")];
            place.Things.Clear();
            place.Id = null;
            bag.Touch();
            light.Now = null;
            light.Loose = true; // the old block put it on
            gear.RestUnworn();
            gear.Look();
            gear.Adopt(_ => Assert.Fail("nothing comes of it"));
            Assert.IsNull(light.Works, "not worn in the save: off");
            Assert.AreEqual(0, All(), "and no second one");
        }

        [Test]
        public void TheSwitchGoesOffInTheMiddleOfAGame()
        {
            gear.Act(Put("head_lamp"), out _);
            gear.Act(Put("snowshoes"), out _);
            System.Func<int, string, bool> windows = (_, __) => true;
            bag.Takes = windows;
            gear.HoldRule();
            gear.Release(_ => Assert.Fail("the pack has room"));
            Assert.AreEqual(0, light.Offs, "the light goes on working");
            Assert.AreEqual(1, All(), "the shoes have no device here: they go to the pack");
            Assert.AreEqual(1, bag.CountOf("snowshoes"));
            Assert.AreSame(windows, bag.Takes);
        }

        [Test]
        public void TheWindowsOwnRuleDoesNotCount()
        {
            bag.Takes = (_, __) => true;
            gear.HoldRule();
            Assert.AreEqual(Moves.Result.Refused, Moves.Move(bag, Put("stick"), bag.Size, 1));
        }

        [Test]
        public void ADeviceThatComesLaterIsTurnedOnOnceAndLooksDoNotRepeat()
        {
            gear.Act(Put("head_lamp"), out _);
            gear.Look();
            gear.Look();
            Assert.AreEqual(1, light.Ons);
            var next = new Device { Does = "light" };
            WornGear.Device(next);
            gear.Look();
            gear.Look();
            Assert.AreEqual(1, light.Offs);
            Assert.AreEqual(1, next.Ons);
        }

        [Test]
        public void SyncWritesTheLiveChargeIntoTheWornThing()
        {
            gear.Act(Put("head_lamp"), out _);
            light.Charge = 42f;
            gear.Sync();
            Assert.AreEqual(42f, gear.Thing("head_lamp").Charge);
        }

        [Test]
        public void ANewCoatIsARowAndNoCode()
        {
            WearRow.All["great_coat"] = new WearRow { Id = "great_coat", Places = new[] { "body" }, WarmC = 9f, SaidOn = "on", SaidOff = "off" };
            WearRow.All["wide_shoes"] = new WearRow { Id = "wide_shoes", Places = new[] { "feet" }, SinkKPa = 3f, TrackX = 1.5f, SaidOn = "on", SaidOff = "off" };
            int coat = Put("great_coat");
            Assert.AreEqual(0f, gear.WarmC, "in the pack it does not warm");
            gear.Act(coat, out _);
            gear.Act(Put("wide_shoes"), out _);
            Assert.AreEqual(9f, gear.WarmC);
            Assert.AreEqual(3f, gear.SinkKPa);
            Assert.AreEqual(1.5f, gear.TrackX);
        }

        [Test]
        public void WornThingsWeighNothingUntilTheNumberSaysSo()
        {
            gear.Act(Put("coat"), out _);
            Assert.AreEqual(0f, gear.Kg(_ => 5f));
            WearSettings.Live.wornWeighs = 1f;
            Assert.AreEqual(5f, gear.Kg(_ => 5f));
        }

        [Test]
        public void DeathTakesAllHeWearsOnce()
        {
            foreach (var id in WearRow.All.Keys) if (id != "coat") gear.Act(Put(id), out _);
            var all = gear.TakeAll();
            Assert.AreEqual(WearRow.All.Count - 1, all.Count);
            Assert.AreEqual(0, All());
            Assert.IsNull(light.Now);
            foreach (var t in all) Assert.IsNotNull(WearRow.Of(t.ToString()), t.ToString());
        }

        [Test]
        public void TwoPlayersWearTheirOwn()
        {
            var (bag2, gear2) = Player(1);
            gear.Act(Put("coat"), out _);
            Assert.IsFalse(gear2.Wears("coat"));
            Assert.AreSame(gear, WornGear.Of(0));
            Assert.AreSame(gear2, WornGear.Of(1));
        }
    }
}
