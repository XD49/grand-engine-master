using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace GE.Survival.Gear.Tests
{
    // ITEM-BASE-1: when a gun fires and what each pellet does. Pure, as GearTests
    public class TriggerTests
    {
        static ulong made;

        static Weapon Gun(string row, params string[] mods)
        {
            var b = new GearBook(GearTests.Load);
            var w = b.Make(row, new ThingId(1, Kept.KeptId.Made(0, ++made)));
            for (int i = 0; i < mods.Length; i++)
                Assert.AreEqual(Fit.Yes, w.PutMod(i, mods[i]), mods[i]);
            w.Load(b.PlainMagazine(w.Kind.Takes).Id, 99);
            return w;
        }

        static List<double> Fire(Weapon w, Trigger t, double from, double to, Func<double, bool> held, double frame = 1.0 / 60.0)
        {
            var at = new List<double>();
            var shots = new List<Shot>();
            ulong seed = 0;
            for (double now = from; now < to; now += frame)
            {
                shots.Clear();
                t.Tick(w, now, held(now), () => ++seed, shots);
                foreach (var _ in shots)
                    at.Add(now);
            }
            return at;
        }

        [TestCase("rifle", "", 30)]
        [TestCase("rifle", "", 144)]
        [TestCase("rifle", "fast_feed", 60)]
        [TestCase("rifle", "burst_trigger", 60)]
        [TestCase("shotgun", "", 60)]
        [TestCase("shotgun", "twin_trigger", 60)]
        [TestCase("sniper", "heavy_rounds", 60)]
        public void HeldItFiresAtItsRateAtAnyFrameRate(string row, string mod, int fps)
        {
            var w = mod == "" ? Gun(row) : Gun(row, mod);
            var n = w.Numbers;
            int pulls = Math.Min(4, w.Left / (n.RoundsAShot * n.ShotsAPull));
            double time = (pulls - 0.5) * n.ShotsAPull / n.FireRate;
            Assert.AreEqual(pulls * n.ShotsAPull, Fire(w, new Trigger(), 10.0, 10.0 + time, _ => true, 1.0 / fps).Count);
        }

        [Test]
        public void TheRifleEmptiesItsMagazineAndStops()
        {
            var w = Gun("rifle");
            Assert.AreEqual(45, Fire(w, new Trigger(), 0.0, 10.0, _ => true).Count);
            Assert.AreEqual(0, w.Left);
        }

        [Test]
        public void OneShortPullGivesThreeRoundsCloseTogetherAndThenAPause()
        {
            var w = Gun("rifle", "burst_trigger");
            var t = new Trigger();
            var at = Fire(w, t, 0.0, 2.0, now => now < 0.01, 0.001);
            Assert.AreEqual(3, at.Count);
            Assert.IsFalse(t.Busy);
            double round = 1.0 / w.Numbers.FireRate;
            Assert.AreEqual(round * Trigger.InBurstX, at[1] - at[0], 0.0021);
            var two = Fire(w, t, 3.0, 3.0 + round * 4.3, _ => true, 0.001);
            Assert.AreEqual(6, two.Count);
            Assert.Greater(two[3] - two[2], round);
            Assert.AreEqual(round * 3, two[3] - two[0], 0.0021);
        }

        [Test]
        public void AReloadOrASwapEndsTheBurst()
        {
            var w = Gun("rifle", "burst_trigger");
            var t = new Trigger();
            var shots = new List<Shot>();
            t.Tick(w, 0.0, true, () => 1, shots);
            Assert.IsTrue(t.Busy);
            t.Stop();
            Assert.IsEmpty(Fire(w, t, 0.01, 2.0, _ => false));
        }

        [Test]
        public void PressingFastOrWaitingGainsNothing()
        {
            var w = Gun("sniper");
            double gap = 1.0 / w.Numbers.FireRate;
            bool on = false;
            var at = Fire(w, new Trigger(), 0.0, gap * 2.5, _ => on = !on, 0.01);
            Assert.AreEqual(3, at.Count);
            // a shot, then a wait of nearly two gaps: the next one still makes him wait a whole gap after it
            w = Gun("sniper");
            at = Fire(w, new Trigger(), 0.0, gap * 3.4, now => now < 0.01 || now > gap * 1.9, 0.01);
            Assert.AreEqual(3, at.Count);
            Assert.GreaterOrEqual(at[2] - at[1], gap - 0.011);
        }

        [Test]
        public void ALongFrameGivesThreeRoundsAtMostAndNoDebt()
        {
            var w = Gun("rifle");
            var t = new Trigger();
            var shots = new List<Shot>();
            t.Tick(w, 0.0, true, () => 1, shots);
            shots.Clear();
            t.Tick(w, 2.0, true, () => 1, shots);
            Assert.AreEqual(Trigger.MostAFrame, shots.Count);
            shots.Clear();
            t.Tick(w, 2.0 + 0.101, true, () => 1, shots);
            Assert.LessOrEqual(shots.Count, 2);
        }

        [Test]
        public void TwoShellsInOnePullAndTheLastOddOneDoesHalf()
        {
            var w = Gun("shotgun", "twin_trigger");
            w.Shoot();
            var odd = Weapon.In(w.Book, w.Out().Replace("left=6", "left=1"));
            Assert.AreEqual(1, odd.Left);
            var shots = new List<Shot>();
            new Trigger().Tick(odd, 0.0, true, () => 5, shots);
            Assert.AreEqual(0.5f, shots.Single().Share);
            Assert.AreEqual(0.5f * new Shot(w.Numbers, 1f, 5).Damage, shots[0].Damage, 1e-3f);
        }

        [Test]
        public void ThePelletsTogetherDoTheShotAndStayInTheirRound()
        {
            var n = Gun("shotgun").Numbers;
            double sum = 0;
            for (ulong s = 0; s < 4000; s++)
            {
                var shot = new Shot(n, 1f, s);
                Assert.That(shot.Damage, Is.InRange(n.DamageMin, n.DamageMax));
                Assert.AreEqual(shot.Damage, shot.Hit(0, 1f) * n.Pellets, 1e-2f);
                sum += shot.Damage;
                for (int i = 0; i < n.Pellets; i++)
                {
                    var (x, y) = shot.Pellet(i);
                    Assert.LessOrEqual(Math.Sqrt(x * x + y * y), n.SpreadDeg + 1e-3);
                }
            }
            Assert.AreEqual(n.Damage, sum / 4000, 0.15);
        }

        [Test]
        public void ThePelletsFillTheRoundEvenly()
        {
            var n = Gun("shotgun").Numbers;
            int inner = 0;
            double left = 0;
            for (ulong s = 0; s < 4000; s++)
                for (int i = 0; i < n.Pellets; i++)
                {
                    var (x, y) = new Shot(n, 1f, s).Pellet(i);
                    left += x;
                    if (Math.Sqrt(x * x + y * y) < n.SpreadDeg * 0.5)
                        inner++;
                }
            // the inner half of the round is a quarter of its area
            Assert.AreEqual(0.25, inner / (4000.0 * n.Pellets), 0.01);
            Assert.AreEqual(0.0, left / (4000.0 * n.Pellets), 0.05);
        }

        [Test]
        public void TheSameSeedIsTheSameShotOnEveryPc()
        {
            var n = Gun("shotgun").Numbers;
            var a = new Shot(n, 1f, 77);
            var b = new Shot(Gun("shotgun").Numbers, 1f, 77);
            Assert.AreEqual(a.Damage, b.Damage);
            Assert.AreEqual(a.Pellet(3), b.Pellet(3));
            Assert.AreNotEqual(a.Pellet(3), new Shot(n, 1f, 78).Pellet(3));
        }

        [Test]
        public void PiercingGoesThroughOneBodyAndNoMore()
        {
            var plain = new Shot(Gun("sniper").Numbers, 1f, 3);
            Assert.AreEqual(0f, plain.Hit(1, 5f));
            var s = new Shot(Gun("sniper", "pierce").Numbers, 1f, 3);
            Assert.AreEqual(0.9f * plain.Damage, s.Hit(0, 5f), 0.01f);
            Assert.AreEqual(0.8f * s.Hit(0, 5f), s.Hit(1, 5f), 0.01f);
            Assert.AreEqual(0f, s.Hit(2, 5f));
        }

        [Test]
        public void FarOffItDoesLess()
        {
            var n = Gun("shotgun").Numbers;
            Assert.AreEqual(1f, n.AtX(8f));
            Assert.AreEqual(0.625f, n.AtX(14f), 1e-4f);
            Assert.AreEqual(0.25f, n.AtX(20f), 1e-4f);
            Assert.AreEqual(0.25f, n.AtX(90f));
            Assert.AreEqual(1f, Gun("shotgun", "long_barrel").Numbers.AtX(12f));
        }
    }
}
