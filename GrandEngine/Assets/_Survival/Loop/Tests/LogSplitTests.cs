using GE.Survival.Core;
using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Loop.Tests
{
    public class LogSplitTests
    {
        readonly LogSplitRules r = new LogSplitRules();
        static WoodPiece Piece(string kind, float cm, float len) => new WoodFire(new WoodFireSettings()).MakeOf(kind, cm, len, 0f, Vector3.zero, Vector3.right * len);

        // as in his play set: wood drawn twice as thick, sticks 1.6 times more, one weight
        bool one; System.Func<WoodPiece, float> drawn; float wood, tall, rock;
        [SetUp]
        public void AsHePlays()
        {
            (one, drawn, wood, tall, rock) = (WoodFire.OneWeightOn, WoodFire.DrawnHook, SizeLook.Wood, SizeLook.Tall, SizeLook.Rock);
            SizeLook.Set(true, 2f, 1f, 1f); WoodFire.OneWeightOn = true; WoodFire.DrawnHook = p => p.Kind == "stick" || p.Kind == "twig" ? 1.6f : 1f;
        }
        [TearDown]
        public void Back() { SizeLook.Set(true, wood, tall, rock); WoodFire.OneWeightOn = one; WoodFire.DrawnHook = drawn; LogSplitRules.SetSplit(false); }
        // thick as he sees it
        static WoodPiece Drawn(float cm, float len) => Piece(cm >= 32f ? "trunk" : "log", cm * 0.5f, len);

        // his number (3 Jan): 30 percent of the whole wood, so a trunk 40 cm thick and 4 m long gives 67, and its pieces within one of it
        [Test]
        public void HisTrunkGivesThirtyPercentHoweverItIsCut()
        {
            Assert.AreEqual(67, r.Sticks(Drawn(40f, 4f)));
            Assert.AreEqual(67, 4 * r.Sticks(Drawn(40f, 1f)), 1);
            Assert.AreEqual(67, 5 * r.Sticks(Drawn(40f, 0.7f)) + r.Sticks(Drawn(40f, 0.5f)), 1);
        }

        [TestCase(12f, 1, 1)]
        [TestCase(20f, 3, 1)]
        [TestCase(30f, 7, 2)]
        [TestCase(40f, 12, 3)]
        [TestCase(56f, 23, 6)]
        public void ALengthGivesByItsWood(float cm, int sticks, int strikes)
        {
            var p = Drawn(cm, 0.7f);
            Assert.IsTrue(r.Splits(p));
            Assert.AreEqual(sticks, r.Sticks(p));
            Assert.AreEqual(strikes, r.Strikes(p));
        }

        // what is left after a strike says the count that is left, to the last stick
        [Test]
        public void TheRestOfTheLogHoldsTheRestOfTheSticks()
        {
            float kg = Drawn(56f, 1f).Kg;
            int n = r.SticksIn(kg);
            while (n > r.PerStrike)
            {
                kg -= r.WoodOf(r.PerStrike);
                Assert.AreEqual(n - r.PerStrike, r.SticksIn(kg));
                n -= r.PerStrike;
            }
        }

        [Test]
        public void NoStrikeDropsMoreThanTheMost()
        {
            var s = new LogSplitRules { perStrike = 50f, bodiesMax = 24f };
            Assert.AreEqual(24, s.PerStrike);
            Assert.AreEqual(3, s.StrikesFor(65));
        }

        [Test]
        public void ALongLogIsCutShorterFirst()
        {
            var trunk = Drawn(40f, 4f);
            Assert.IsFalse(r.Splits(trunk));
            Assert.IsTrue(r.TooLong(trunk));
            Assert.IsFalse(r.TooLong(Drawn(40f, 1f)));
        }

        [Test]
        public void EveryStickIsTheOneStick()
        {
            LogSplitRules.SetSplit(true);
            var w = new WoodFire(new WoodFireSettings());
            var old = w.MakeOf("stick", 3f, 0.9f, 0.1f, Vector3.zero, Vector3.right * 0.9f);
            var now = OneStick.Of(w, old);
            Assert.AreEqual(OneStick.Cm, now.Cm);
            Assert.AreEqual(OneStick.LenM, now.Len, 1e-4f);
            Assert.AreEqual(OneStick.Kg, now.Kg, 1e-3f);
            Assert.AreEqual(1.126f, now.Kg, 0.002f);
            Assert.AreEqual(0.1f, now.Wet, 1e-3f);
            Assert.AreSame(now, OneStick.Of(w, now));
            old.S[0].Charred = true;
            Assert.AreSame(old, OneStick.Of(w, old), "a burnt stub stays a stub");
            LogSplitRules.SetSplit(false);
            old.S[0].Charred = false;
            Assert.AreSame(old, OneStick.Of(w, old), "off: as before");
            Assert.AreEqual(3f, OneStick.CmOr(3f));
        }

        [Test]
        public void RoundsSplitLogsSticksAndKindlingAreAsBefore()
        {
            Assert.IsFalse(r.Splits(Piece("round", 25f, 0.33f)));
            Assert.IsFalse(r.Splits(Piece("log", 11f, 0.33f)));
            Assert.IsFalse(r.Splits(Piece("stick", 3f, 0.9f)));
            Assert.IsFalse(r.Splits(Piece("twig", 1f, 0.5f)));
            Assert.IsFalse(r.Splits(null));
        }

        // no point of a log is both: the nearest cut across lies 0.33 m in
        [Test]
        public void TheEndIsAQuarterMetreAndTheCutIsOutsideIt()
        {
            Assert.IsTrue(r.OnEnd(0.25f, 2.5f, out bool a));
            Assert.IsTrue(a);
            Assert.IsTrue(r.OnEnd(2.3f, 2.5f, out a));
            Assert.IsFalse(a);
            Assert.IsFalse(r.OnEnd(0.33f, 2.5f, out _));
            Assert.IsFalse(r.OnEnd(1.2f, 2.5f, out _));
        }

        [Test]
        public void LogsAreHauledSticksAreNot()
        {
            foreach (var k in new[] { "log", "trunk", "round" }) Assert.IsTrue(LogSplitRules.IsLog(Piece(k, 12f, 0.33f)), k);
            foreach (var k in new[] { "stick", "twig", "branch" }) Assert.IsFalse(LogSplitRules.IsLog(Piece(k, 2f, 0.5f)), k);
            Assert.IsFalse(LogSplitRules.IsLog(null));
        }

        [Test]
        public void BothAreOffUntilASwitchSaysSo()
        {
            Assert.IsFalse(LogSplitRules.Split);
            Assert.IsFalse(OneStick.On);
            Assert.IsFalse(LogSplitRules.NoLogInPack);
        }
    }
}
