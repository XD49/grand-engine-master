using System.Collections.Generic;
using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;
using Bag = GE.Survival.Inventory.Inventory;

namespace GE.Survival.Loop.Tests
{
    // HEATER-2: how long and how much, with the numbers of hot_carry.csv as it was first written (stand-ins)
    public class HotClockTests
    {
        const float Air = -10f;
        const float PerKw = 2.75f;

        static HotKind Stone() => new HotKind
        {
            Id = "hot_stone",
            Name = "hot stone",
            Kg = 2f,
            StartC = 400f,
            OutC = 100f,
            FullC = 150f,
            SpentC = 40f,
            HeaterC = 3f,
            PackC = 1f,
            HeaterMin = 10f,
            PackMin = 6f,
            Cold = "cobble",
            Heat = new MaterialHeat { HoldsJkgK = 790f, LosesWm2K = 10f, TakesWm2K = 40f, KgM3 = 2600f },
        };

        static HotKind Tin() => new HotKind
        {
            Id = "embers_tin",
            Name = "tin of embers",
            Kg = 0.5f,
            StartC = 600f,
            OutC = 60f,
            SpentC = 200f,
            HeaterC = 4f,
            PackC = 1f,
            HeaterMin = 12f,
            PackMin = 10f,
            FilledFrom = "empty_tin",
            Cold = "empty_tin",
            Heat = new MaterialHeat { HoldsJkgK = 1000f, LosesWm2K = 5f, TakesWm2K = 40f, KgM3 = 250f },
        };

        static HotThing Full(HotKind k) => new HotThing(k, k.StartC, 0.0);

        [SetUp]
        public void Before()
        {
            HotCarry.Heater = null;
            HotCarry.Two = true;
        }

        [TearDown]
        public void After()
        {
            HotCarry.Heater = null;
            HotCarry.HeaterOut = null;
            HotCarry.Kinds = null;
            HotClockSettings.Live.hold = 1f;
            HotCarry.Two = false;
        }

        // runs until all are out: the minutes, those at the full degrees, and when each step comes
        static float Run(List<HotThing> things, bool heater, float air, out float full, out float first, out string steps)
        {
            var bag = new Bag();
            var gone = new List<HotThing>();
            foreach (var t in things)
            {
                if (heater) Assert.IsTrue(HotCarry.PutIn(t));
                else bag.Add(t.Kind.Id, t);
            }
            first = HotCarry.FeltC(bag, air, PerKw);
            full = 0f;
            steps = $"+{first:0}";
            float was = first;
            float end = 0f;
            for (int s = 1; s < 7200; s++)
            {
                if (heater) HotCarry.CoolHeater(air, s);
                else HotCarry.Cool(bag, air, s, gone);
                foreach (var t in gone) bag.Remove(t);
                float c = HotCarry.FeltC(bag, air, PerKw);
                Assert.AreEqual(Mathf.Round(c), c, "whole degrees only");
                Assert.That(c, Is.LessThanOrEqualTo(was), "it only falls");
                if (c < was) steps += $" until {s / 60f:0.0}, +{c:0}";
                was = c;
                end = s;
                if (c <= 0f) break;
                if (c >= first) full = s;
            }
            end /= 60f;
            full /= 60f;
            return end;
        }

        [TestCase(1, 0, 3f, 10f)]
        [TestCase(2, 0, 3f, 15f)]
        [TestCase(3, 0, 3f, 17.5f)]
        [TestCase(0, 1, 4f, 12f)]
        [TestCase(0, 2, 4f, 18f)]
        [TestCase(0, 3, 4f, 21f)]
        [TestCase(1, 1, 4f, 15.2f)]
        [TestCase(2, 1, 4f, 16.8f)]
        [TestCase(1, 2, 4f, 19.6f)]
        public void InTheHeater(int stones, int tins, float degrees, float minutes)
        {
            var things = new List<HotThing>();
            for (int n = 0; n < stones; n++) things.Add(Full(Stone()));
            for (int n = 0; n < tins; n++) things.Add(Full(Tin()));
            var again = new List<HotThing>();
            foreach (var t in things) again.Add(Full(t.Kind));
            float said = HotClock.AllS(things, Air) / 60f;
            float lasted = Run(things, true, Air, out float full, out float first, out string steps);
            System.Console.WriteLine($"log  heater, {stones} stones {tins} tins: {steps} min (told {said:0.0})");
            Assert.AreEqual(lasted, full, 0.05f, "no fade: full until it ends");
            // the later trial: the same minutes, full for the first half
            HotClockSettings.Live.hold = 0.5f;
            HotCarry.Heater = null;
            float trial = Run(again, true, Air, out float held, out _, out string fall);
            System.Console.WriteLine($"log     at 0.5: {fall} min");
            Assert.AreEqual(lasted, trial, 0.05f);
            Assert.That(held, Is.GreaterThanOrEqualTo(lasted * 0.5f - 0.05f), "full for the first half");
            Assert.AreEqual(degrees, first, 0.05f);
            Assert.AreEqual(minutes, lasted, 0.3f);
            Assert.AreEqual(said, lasted, 0.3f, "what he is told is what he gets");
        }

        [TestCase(1, 0, 6f)]
        [TestCase(2, 0, 9f)]
        [TestCase(3, 0, 10.5f)]
        [TestCase(0, 1, 10f)]
        [TestCase(0, 2, 15f)]
        [TestCase(0, 3, 17.5f)]
        [TestCase(1, 1, 11.2f)]
        [TestCase(12, 0, 12f)]
        public void InThePack(int stones, int tins, float minutes)
        {
            var things = new List<HotThing>();
            for (int n = 0; n < stones; n++) things.Add(Full(Stone()));
            for (int n = 0; n < tins; n++) things.Add(Full(Tin()));
            float lasted = Run(things, false, Air, out float full, out float first, out string steps);
            System.Console.WriteLine($"log  pack, {stones} stones {tins} tins: {steps} min");
            Assert.AreEqual(1f, first);
            Assert.AreEqual(minutes, lasted, 0.3f);
        }

        [Test]
        public void ABarelyWarmStoneAddsNextToNothing()
        {
            var things = new List<HotThing> { Full(Stone()), new HotThing(Stone(), 45f, 0.0) };
            Assert.That(HotClock.Stretch(things, Air), Is.InRange(1.01f, 1.06f));
            Assert.AreEqual(10f, Run(things, true, Air, out _, out float first, out _), 0.3f);
            Assert.AreEqual(3f, first, 0.05f, "nor does it pull the hot one down");
        }

        [Test]
        public void ThePackDoesNotStretchTheHeater()
        {
            var bag = new Bag();
            for (int n = 0; n < 5; n++) bag.Add("hot_stone", Full(Stone()));
            var one = Full(Stone());
            HotCarry.PutIn(one);
            Assert.AreEqual(600f, HotCarry.HeaterLeftS(Air), 1f);
            Assert.AreEqual(4f, HotCarry.FeltC(bag, Air, PerKw), 0.05f, "both places are felt");
            var gone = new List<HotThing>();
            HotCarry.Cool(bag, Air, 590.0, gone);
            Assert.IsEmpty(gone, "five in the pack slow each other: 6 minutes alone, over 11 together");
            Assert.IsFalse(HotCarry.CoolHeater(Air, 590.0));
            Assert.IsTrue(HotCarry.CoolHeater(Air, 610.0));
        }

        // the most he can get out of a pack full of stones: the heater refilled from it with the hottest ones as it runs out
        [Test]
        public void AFullPackDoesNotFeedTheHeaterForLong()
        {
            var bag = new Bag();
            for (int n = 0; n < 12; n++) bag.Add("hot_stone", Full(Stone()));
            var gone = new List<HotThing>();
            int s = 0;
            for (; s < 7200; s++)
            {
                HotCarry.Cool(bag, Air, s, gone);
                foreach (var t in gone) bag.Remove(t);
                HotCarry.CoolHeater(Air, s);
                while (HotCarry.InHeater.Count < HotCarry.Room)
                {
                    HotThing best = null;
                    foreach (var slot in bag.Slots)
                    {
                        foreach (var o in slot.Things) if (o is HotThing t && (best == null || t.C > best.C)) best = t;
                    }
                    if (best == null) break;
                    bag.Remove(best);
                    HotCarry.PutIn(best);
                }
                if (HotCarry.InHeater.Count == 0) break;
            }
            System.Console.WriteLine($"log  twelve stones, the heater kept full from the pack: {s / 60f:0.0} min");
            Assert.That(s / 60f, Is.InRange(17.4f, 24f));
        }

        [Test]
        public void AHalfWarmStoneStartsLower()
        {
            var t = new HotThing(Stone(), 60f, 0.0);
            Assert.AreEqual(3f, HotClock.Degrees(t, 3f, Air), "no fade: it only has less time");
            HotClockSettings.Live.hold = 0.5f;
            Assert.AreEqual(2f, HotClock.Degrees(t, 3f, Air), "under half its time left");
            Assert.AreEqual(3f, HotClock.Degrees(new HotThing(Stone(), 90f, 0.0), 3f, Air));
            Assert.AreEqual(0f, HotClock.Degrees(new HotThing(Stone(), 40f, 0.0), 3f, Air));
        }

        [Test]
        public void TheRingIsTheClock()
        {
            HotCarry.Kinds = new List<HotKind> { Stone(), Tin() };
            string said = "";
            foreach (var kind in new[] { Stone(), Tin() })
            {
                HotCarry.Heater = null;
                float was = 0f;
                for (int n = 0; n < 3; n++)
                {
                    HotCarry.PutIn(Full(kind));
                    float ring = HotCarry.HeaterRing(Air);
                    Assert.That(ring, Is.GreaterThan(was));
                    was = ring;
                    said += $" {kind.Name} {n + 1}: {ring * 100f:0} %;";
                }
            }
            System.Console.WriteLine($"log  the ring:{said}");
            Assert.AreEqual(1f, HotCarry.HeaterRing(Air), 0.001f, "three tins fill it");
            // it runs down evenly, and is empty as the heat ends
            float all = HotCarry.HeaterLeftS(Air);
            var bag = new Bag();
            for (int s = 1; s <= all + 5f; s++)
            {
                HotCarry.CoolHeater(Air, s);
                float ring = HotCarry.HeaterRing(Air);
                Assert.AreEqual(Mathf.Clamp01(1f - s / all), ring, 0.01f);
                Assert.AreEqual(ring > 0f ? 4f : 0f, HotCarry.FeltC(bag, Air, PerKw));
            }
            Assert.AreEqual(0f, HotCarry.HeaterRing(Air));
        }

        [TestCase("small", 4.7f, 0.25f)]
        [TestCase("middle", 12f, 0.33f)]
        [TestCase("big", 26.1f, 0.45f)]
        public void AStoneByAFire(string fire, float kw, float radius)
        {
            var k = Stone();
            float source = HeatRule.FireC(kw, 600f, 900f, 30f);
            // 0.62: the hearth ring; then half a metre and more from the wood
            foreach (float d in new[] { 0f, 0.62f, radius + 0.5f, radius + 0.75f, radius + 1f, radius + 1.5f })
            {
                float e = HeatRule.Exposure(d, radius + 0.35f);
                string line = "";
                foreach (int m in new[] { 1, 2, 4, 6 }) line += $" {m} min {HeatRule.Step(Air, k.Heat, k.Kg, source, e, Air, m * 60f):0} C;";
                string words = HotStoneRule.Warming(k, k.Kg, Air, source, e, Air);
                System.Console.WriteLine($"log  {fire} fire, {(d == 0f ? "in the flames" : d + " m from its middle")}:{line} '{words}'");
                if (d == 0f)
                {
                    Assert.That(HeatRule.Step(Air, k.Heat, k.Kg, source, e, Air, 4.8f * 60f), Is.GreaterThanOrEqualTo(k.StartC));
                    StringAssert.Contains("full heat in", words);
                }
            }
            Assert.AreEqual("full heat: +3\u00b0 for 10 min in the heater", HotStoneRule.Warming(k, k.Kg, 151f, source, 1f, Air));
            // milder air: it lasts longer than its row says, and the plate and his words give the same minutes
            string plate = HotStoneRule.Warming(k, k.Kg, 151f, source, 1f, -4f);
            string said = HotStoneRule.WordsTwo(new HotThing(k, k.StartC, 0.0), -4f);
            string minutes = plate.Substring(plate.IndexOf("for ") + 4);
            StringAssert.DoesNotContain("10 min", plate);
            StringAssert.Contains(minutes, said);
            Assert.IsNull(HotStoneRule.Warming(k, k.Kg, Air, 0f, 0f, Air));
        }

        [Test]
        public void ACoolerStoneGivesTheSameForLess()
        {
            float was = 0f;
            foreach (float c in new[] { 41f, 50f, 60f, 80f, 100f, 125f, 150f })
            {
                var t = new HotThing(Stone(), c, 0.0);
                float s = HotClock.AloneS(t, Air);
                System.Console.WriteLine($"log  a stone taken at {c:0} C: +{HotClock.Degrees(t, 3f, Air):0} for {s / 60f:0.0} min; '{HotStoneRule.WordsTwo(t, Air)}'");
                Assert.AreEqual(3f, HotClock.Degrees(t, 3f, Air));
                Assert.That(s, Is.GreaterThan(was));
                was = s;
            }
            Assert.AreEqual(600f, was, 1f);
            Assert.AreEqual(150f, HotStoneRule.Taken(Stone(), 300f), "hotter gives nothing more");
        }

        // a refused row is no error on this side: the game quietly goes on with an older copy of the table
        [TestCase("hot_carry")]
        [TestCase("bushes")]
        [TestCase("foods")]
        public void TheSheetInTheGameIsNotRefused(string sheet)
        {
            string tables = Tables();
            var t = GE.Survival.Core.TableReader.Parse(GE.Survival.Core.TableReader.Spec(sheet), System.IO.File.ReadAllText(tables + sheet + ".csv"), sheet + ".csv");
            Assert.IsEmpty(t.Faults, string.Join("; ", t.Faults));
            Assert.IsNotEmpty(t.Rows);
        }
        static string Tables([System.Runtime.CompilerServices.CallerFilePath] string me = "")
            => System.IO.Path.GetDirectoryName(me) + "/../../../StreamingAssets/Tables/";

        [Test]
        public void TheTimer()
        {
            var k = Stone();
            // a middle fire, against the wood: each second it says a second less, and it is right
            float source = HeatRule.FireC(12f, 600f, 900f, 30f);
            float c = Air;
            int s = 0;
            for (; s < 600 && c < k.StartC - 1f; s++)
            {
                if (s == 60) Assert.AreEqual($"full heat in {HotStoneRule.Clock(Left() - 60f)}", HotStoneRule.Warming(k, k.Kg, c, source, 1f, Air));
                c = HeatRule.Step(c, k.Heat, k.Kg, source, 1f, Air, 1f);
            }
            Assert.AreEqual(Left(), s, 3f);
            float Left()
            {
                float to = HeatRule.Settles(k.Heat, source, 1f, Air);
                return HeatRule.TimeS(k.Heat, k.Kg, 1f) * Mathf.Log((to - Air) / (to - k.StartC));
            }
            string dies = HotStoneRule.Warming(k, k.Kg, Air, source, 1f, Air, 100f);
            Assert.AreEqual("the fire dies in 1:40, before full heat: feed it", dies);
            StringAssert.StartsWith("full heat in", HotStoneRule.Warming(k, k.Kg, Air, source, 1f, Air, 900f));
            Assert.AreEqual("too far from the fire: lay it against the burning wood", HotStoneRule.Warming(k, k.Kg, Air, source, 0.1f, Air));
            string cools = HotStoneRule.Warming(k, k.Kg, 100f, 0f, 0f, Air);
            Assert.AreEqual("cooling: 7 min of heat left in it", cools);
            Assert.AreEqual(cools, HotStoneRule.Warming(k, k.Kg, 100f, source, 0.03f, Air), "by a fire too faint to hold it");
            Assert.IsNull(HotStoneRule.Warming(k, k.Kg, 5f, 0f, 0f, Air), "an ordinary rock says nothing");
            // half a metre from the wood it gets there, and he reads the time; at a metre it needs over ten minutes, and that stays said as it warms
            float half = HeatRule.Exposure(0.83f, 0.68f);
            float metre = HeatRule.Exposure(1.33f, 0.68f);
            StringAssert.StartsWith("full heat in", HotStoneRule.Warming(k, k.Kg, Air, source, half, Air));
            foreach (float at in new[] { Air, 60f, 120f })
                StringAssert.StartsWith("too far", HotStoneRule.Warming(k, k.Kg, at, source, metre, Air), $"at {at:0} C");
        }

        [Test]
        public void ANightInOneStepIsTheSameAsManySmallOnes()
        {
            var a = new List<HotThing> { Full(Stone()), Full(Tin()), Full(Stone()) };
            var b = new List<HotThing> { Full(Stone()), Full(Tin()), Full(Stone()) };
            HotClock.Cool(a, Air, 700.0);
            for (int s = 1; s <= 700; s++) HotClock.Cool(b, Air, s);
            for (int n = 0; n < 3; n++) Assert.AreEqual(b[n].C, a[n].C, 1.5f);
            HotClock.Cool(a, Air, 90000.0);
            foreach (var t in a) Assert.IsTrue(t.Out);
        }

        [Test]
        public void TheHeaterHoldsThreeAndSaysEachOneOut()
        {
            int said = 0;
            HotCarry.HeaterOut = t => said++;
            Assert.IsTrue(HotCarry.PutIn(Full(Stone())));
            Assert.IsTrue(HotCarry.PutIn(Full(Tin())));
            Assert.IsTrue(HotCarry.PutIn(Full(Stone())));
            Assert.IsFalse(HotCarry.PutIn(Full(Stone())), "it is full");
            HotCarry.CoolHeater(Air, 90000.0);
            Assert.AreEqual(3, said);
            Assert.IsNull(HotCarry.Heater);
        }

        [Test]
        public void ColdAirTakesItSooner()
        {
            float At(float air)
            {
                float m = HotClock.AllS(new List<HotThing> { Full(Stone()) }, air) / 60f;
                System.Console.WriteLine($"log  one stone in the heater in {air:0} C air: {m:0.0} min");
                return m;
            }
            Assert.That(At(-25f), Is.LessThan(At(-10f)));
            Assert.That(At(5f), Is.GreaterThan(At(-10f)));
        }

        [Test]
        public void FourMinutesInTheFlamesIsFullHot()
        {
            var k = Stone();
            float C(float sourceC) => HeatRule.Step(Air, k.Heat, k.Kg, sourceC, 1f, Air, 240f);
            System.Console.WriteLine($"log  a stone 4 min in the flames: {C(600f):0} C in a small fire, {C(900f):0} C in a big one; full at {k.StartC:0}");
            Assert.That(C(900f), Is.GreaterThanOrEqualTo(k.StartC));
            Assert.That(C(600f), Is.GreaterThan(k.StartC * 0.75f));
        }

        [Test]
        public void HeIsToldWhenItIsFullHot()
        {
            Assert.AreEqual("the hot stone, about 150 C, full hot: 10 min in the heater, 6 min in the pack", HotStoneRule.WordsTwo(new HotThing(Stone(), 150f, 0.0), Air));
            StringAssert.Contains("hardly worth it", HotStoneRule.WordsTwo(new HotThing(Stone(), 50f, 0.0), Air));
        }

        [Test]
        public void OffIsTheOldRuleToTheDigit()
        {
            HotCarry.Two = false;
            var k = Stone();
            Assert.AreEqual(400f, k.StartC);
            Assert.AreEqual(100f, k.OutC);
            var t = Full(k);
            HotCarry.Heater = t;
            Assert.IsFalse(HotCarry.PutIn(Full(Stone())), "one place");
            float kw = (400f - Air) * 10f * HeatRule.AreaM2(2f, 2600f) * 0.001f;
            Assert.AreEqual(PerKw * kw / (0.5f * 0.5f) * HotCarry.HeaterShare, HotCarry.FeltC(new Bag(), Air, PerKw));
            HotCarry.CoolHeater(Air, 600.0);
            Assert.AreEqual(HeatRule.Step(400f, k.Heat, 2f, 0f, 0f, Air, 600f), t.C);
        }
    }
}
