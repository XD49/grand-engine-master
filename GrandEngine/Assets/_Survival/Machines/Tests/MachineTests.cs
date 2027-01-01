using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.Gear;
using GE.Survival.Items;
using GE.Survival.Kept;
using NUnit.Framework;

namespace GE.Survival.Machines.Tests
{
    // The damage model. Pure: no scene and no Unity call, so they also run without the editor (then with -tableDir)
    public class MachineTests
    {
        static ulong made;

        static Table Load(string name)
        {
            Assert.IsNotNull(typeof(Harm).Assembly.GetCustomAttributes(typeof(TablesFromAttribute), false));
            var t = TableReader.Parse(TableReader.Spec(name), File.ReadAllText(Path.Combine(TableReader.Dir, name + ".csv")), name + ".csv");
            Assert.IsFalse(t.Refused, string.Join(" | ", t.Faults));
            return t;
        }

        static readonly Lazy<MachineBook> book = new Lazy<MachineBook>(() => new MachineBook(Load));
        static readonly Lazy<GearBook> gear = new Lazy<GearBook>(() => new GearBook(Load));

        static Machine New(string row, int tier = 1) => new Machine(book.Value, row, tier);

        static GunNumbers Gun(string row, string magazine, params string[] mods)
        {
            var w = gear.Value.Make(row, new ThingId(1, KeptId.Made(0, ++made)));
            for (int i = 0; i < mods.Length; i++)
                Assert.AreEqual(Fit.Yes, w.PutMod(i, mods[i]), mods[i]);
            Assert.Greater(w.Load(magazine, 9), 0);
            return w.Numbers;
        }

        // hits of this damage until the place is gone (a plate) or the machine is dead
        static int Hits(Machine m, string place, float damage, string harm = "bullet")
        {
            int n = 0;
            while (!m.Dead && n < 1000)
            {
                n++;
                if (m.Hit(place, damage, harm, 0, n * 0.1, 1).PlateBroke)
                    break;
            }
            return n;
        }

        [Test]
        public void EveryRowLoadsAndWhatItGivesIsAThing()
        {
            Assert.IsEmpty(book.Value.Faults);
            Assert.AreEqual(Load("machine_parts").Rows.Count, book.Value.Machines.Values.Sum(m => m.Parts.Count));
            var things = Load("things");
            foreach (var m in book.Value.Machines.Values)
            {
                Assert.AreEqual(1, m.Parts.Count(p => p.Kind == PartKind.core), m.Id);
                foreach (var p in m.Parts.Where(p => p.Gives != null))
                    Assert.IsTrue(things.Has(p.Gives), $"{p.Id}: {p.Gives}");
            }
            Assert.AreEqual(14, book.Value.Machines["shepherd"].Parts.Count(p => p.Kind == PartKind.plate));
        }

        // the decided health numbers, and the pages' own check of them with the starting rifle's average of 14
        [TestCase("roller", null, 112f, 8)]
        [TestCase("roller", "roller_core", 112f, 4)]
        [TestCase("shepherd", null, 336f, 24)]
        [TestCase("charger", null, 560f, 40)]
        [TestCase("charger", "charger_front", 560f, 31)]
        [TestCase("shepherd", "shepherd_chest_left", 336f, 21)]
        public void TheStartingRifleNeedsWhatThePagesSay(string row, string place, float health, int hits)
        {
            Assert.AreEqual(health, New(row).Health);
            Assert.AreEqual(14f, Gun("rifle", "magazine").Damage);
            Assert.AreEqual(hits, Hits(New(row), place, 14f));
        }

        [Test]
        public void AHitIsDamageAgainstHealthAndAStrongerGunNeedsFewer()
        {
            var m = New("roller");
            m.Hit(null, 14f, "bullet", 0, 0.0, 1);
            Assert.AreEqual(98f, m.Health, 1e-3f);
            m.Hit("roller_core", 14f, "bullet", 0, 0.0, 1);
            Assert.AreEqual(70f, m.Health, 1e-3f);
            Assert.AreEqual(5, Hits(New("roller"), null, Gun("rifle", "hard_magazine", "tight_barrel").Damage));
            Assert.AreEqual(1, Hits(New("roller"), null, Gun("shotgun", "shotgun_shells").Damage));
            Assert.AreEqual(1, Hits(New("roller"), null, Gun("sniper", "sniper_clip").Damage));
        }

        [Test]
        public void ThePlateCrackerOpensPlatesAndTheCoreTakesNoDouble()
        {
            var n = Gun("sniper", "sniper_clip", "plate_cracker");
            Assert.AreEqual("blast", n.Harm);
            Assert.AreEqual(1, Hits(New("shepherd"), "shepherd_chest_left", n.Damage, n.Harm));
            var m = New("charger");
            Assert.AreEqual(n.Damage, m.Hit("charger_core", n.Damage, n.Harm, 0, 0.0, 1, opening: true).Body, 1e-3f);
        }

        [Test]
        public void NothingPassesAPlateUntilItIsBroken()
        {
            var m = New("shepherd");
            var d = m.Hit("shepherd_core", 14f, "bullet", 0, 0.0, 1);
            StringAssert.Contains("plate", book.Value.Machines["shepherd"].Part(d.Took).Kind.ToString());
            Assert.AreEqual((0f, 0f, 0f), (d.Body, d.StopS, d.PushM));
            Assert.AreEqual(336f, m.Health);
            d = m.Hit("shepherd_back_left", 1000f, "bullet", 0, 1.0, 1);
            Assert.IsTrue(d.PlateBroke);
            Assert.AreEqual(336f, m.Health, "what is over does not go on into the body");
            Assert.AreEqual(0.4f, d.StopS);
            Assert.IsTrue(m.Stopped(1.3));
            Assert.AreEqual(28f, m.Hit("shepherd_core", 14f, "bullet", 0, 2.0, 1).Body, 1e-3f);
            Assert.IsFalse(m.Open("shepherd_order_coil"));
            // the gap itself is the bare body now
            Assert.AreEqual(14f, m.Hit("shepherd_back_left", 14f, "bullet", 0, 3.0, 1).Body, 1e-3f);
        }

        [Test]
        public void AShotPartIsLostAndHurtsTheBodyToo()
        {
            var m = New("roller");
            Assert.IsFalse(m.Hit("roller_leg_motor", 14f, "bullet", 0, 0.0, 1).PartLost);
            Assert.IsTrue(m.Hit("roller_leg_motor", 14f, "bullet", 0, 0.1, 1).PartLost);
            Assert.IsTrue(m.Lost("roller_leg_motor"));
            Assert.AreEqual(70f, m.Health, 1e-3f);
            Assert.AreEqual(14f, m.Hit("roller_leg_motor", 14f, "bullet", 0, 0.2, 1).Body, 1e-3f);
            for (ulong s = 0; s < 50; s++)
            {
                var x = New("roller");
                x.Hit("roller_leg_motor", 20f, "bullet", 0, 0.0, s);
                x.Hit(null, 999f, "bullet", 0, 0.1, s);
                CollectionAssert.DoesNotContain(x.Saved, "roller_leg_motor");
            }
        }

        [Test]
        public void SteadyFireHoldsARollerAboutHalfTheTimeAlsoFromTwoPlayers()
        {
            var m = New("roller", 8);
            int stopped = 0, all = 0;
            for (int i = 0; i < 400; i++)
            {
                double now = i * 0.01;
                if (i % 5 == 0)
                    m.Hit(null, 1f, "bullet", i / 5 % 2, now, 1);
                all++;
                if (m.Stopped(now))
                    stopped++;
            }
            Assert.IsFalse(m.Dead);
            Assert.AreEqual(0.5, stopped / (double)all, 0.06);
        }

        [Test]
        public void ACoreHitPushesItBackButSteadyFireDoesNotDriveItOff()
        {
            var m = New("roller", 8);
            Assert.AreEqual(0f, m.Hit(null, 1f, "bullet", 0, 0.0, 1).PushM);
            var first = m.Hit("roller_core", 1f, "bullet", 0, 0.1, 1);
            Assert.AreEqual(0.5f, first.PushM);
            Assert.AreEqual(0f, first.StopS, "it rests from the stop before");
            float pushed = 0f;
            for (int i = 0; i < 100; i++)
                pushed += m.Hit("roller_core", 1f, "bullet", 0, 10.0 + i * 0.1, 1).PushM;
            // 10 s of fire: less than it walks in the half of the time it is free, at 2.5 m/s
            Assert.Less(pushed, 10f * 0.5f * 2.5f * 0.7f);
            Assert.Greater(pushed, 4f);
            Assert.AreEqual(0f, New("charger").Hit("charger_core", 14f, "bullet", 0, 0.0, 1, opening: true).PushM);
        }

        [Test]
        public void AKillThroughTheCoreRuinsPartsByChanceAndAnyOtherKillSavesThem()
        {
            int core = 0, body = 0, cells = 0;
            const int many = 6000;
            for (ulong s = 0; s < many; s++)
            {
                var a = New("roller");
                Assert.IsTrue(a.Hit("roller_core", 999f, "bullet", 3, 0.0, s).CoreKill);
                Assert.AreEqual(3, a.KilledBy);
                CollectionAssert.DoesNotContain(a.Saved, "roller_core");
                core += a.Saved.Contains("roller_leg_motor") ? 1 : 0;
                var b = New("roller");
                Assert.IsFalse(b.Hit(null, 999f, "bullet", 0, 0.0, s).CoreKill);
                Assert.IsFalse(b.Lost("roller_leg_motor"));
                body += b.Saved.Contains("roller_leg_motor") ? 1 : 0;
                cells += b.Gives.Count(g => g == "power_cell");
            }
            Assert.AreEqual(0.333, body / (double)many, 0.02);
            Assert.AreEqual(0.167, core / (double)many, 0.02);
            Assert.AreEqual(0.1, cells / (double)many, 0.015);
        }

        [Test]
        public void TheSameSeedSavesTheSameOnEveryPcAndADeadOneTakesNoMore()
        {
            for (ulong s = 0; s < 40; s++)
            {
                var a = New("shepherd");
                var b = New("shepherd");
                a.Hit(null, 999f, "bullet", 0, 0.0, s);
                b.Hit(null, 999f, "bullet", 1, 5.0, s);
                CollectionAssert.AreEqual(a.Saved, b.Saved);
                Assert.AreEqual(14, a.Gives.Count(g => g == "metal"), "a plate that was not shot is a metal");
                Assert.IsNull(a.Hit("shepherd_hood", 14f, "bullet", 1, 1.0, s).Took);
                Assert.AreEqual(0, a.KilledBy);
            }
        }

        [Test]
        public void EachTierIsTougherByTheSameStep()
        {
            Assert.AreEqual(112f * 1.3f * 1.3f, New("roller", 3).Health, 0.01f);
            Assert.AreEqual(150f * 1.3f, New("charger", 2).LeftOf("charger_rear"), 0.01f);
        }
    }
}
