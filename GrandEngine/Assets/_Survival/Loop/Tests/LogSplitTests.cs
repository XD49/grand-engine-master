using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Loop.Tests
{
    public class LogSplitTests
    {
        readonly LogSplitRules r = new LogSplitRules();
        static WoodPiece Piece(string kind, float cm, float len) => new WoodFire(new WoodFireSettings()).MakeOf(kind, cm, len, 0f, Vector3.zero, Vector3.right * len);

        // what the axe leaves him in the real world: 0.7 m lengths off a thin and a thick stem, a whole trunk
        [Test]
        public void ALengthGivesSixSticksAndATrunkEightAMetre()
        {
            var thin = Piece("log", 8f, 0.7f);
            Assert.IsTrue(r.Splits(thin));
            Assert.AreEqual(6, r.Sticks(thin));
            Assert.AreEqual(2, r.Strikes(thin));
            var trunk = Piece("trunk", 24f, 2.5f);
            Assert.IsTrue(r.Splits(trunk));
            Assert.AreEqual(20, r.Sticks(trunk));
            Assert.AreEqual(4, r.Strikes(trunk));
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
        public void AThickLogNeverTakesMoreThanEightStrikes() => Assert.AreEqual(8, r.Strikes(Piece("trunk", 80f, 3f)));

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
            Assert.IsFalse(LogSplitRules.NoLogInPack);
        }
    }
}
