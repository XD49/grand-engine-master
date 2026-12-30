using GE.Survival.Fire;
using GE.Survival.Loop.Grid;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Loop.Tests
{
    public class BuildSticksTests
    {
        static WoodPiece Piece(string kind)
        {
            var w = new WoodFire(new WoodFireSettings());
            return w.MakeOf(kind, 3f, 0.9f, 0f, Vector3.zero, Vector3.right * 0.9f);
        }

        // a wall of 3: two in the pack and one in the hand build it, and the hand pays
        [Test]
        public void TheHandsStickMakesTheThird()
        {
            bool hand = BuildSticks.Counts(Piece("stick"), 1);
            Assert.IsTrue(hand);
            Assert.AreEqual(3, BuildSticks.Have(2, hand));
            Assert.IsTrue(BuildSticks.HandPays(2, 3, hand));
        }

        [Test]
        public void ThePackPaysAloneWhenItCan()
        {
            Assert.IsFalse(BuildSticks.HandPays(3, 3, true));
            Assert.IsFalse(BuildSticks.HandPays(5, 3, true));
        }

        [Test]
        public void OneInTheHandIsNotTwo()
        {
            Assert.AreEqual(2, BuildSticks.Have(1, true));
            Assert.IsFalse(BuildSticks.HandPays(1, 3, true));
            Assert.IsFalse(BuildSticks.HandPays(2, 3, false));
        }

        [Test]
        public void OnlyASingleColdStickCounts()
        {
            Assert.IsFalse(BuildSticks.Counts(null, 0));
            Assert.IsFalse(BuildSticks.Counts(Piece("twig"), 0));
            Assert.IsFalse(BuildSticks.Counts(Piece("stick"), 4));
            var torch = Piece("stick");
            torch.S[0].S = SegState.Burning;
            Assert.IsFalse(BuildSticks.Counts(torch, 1));
        }
    }
}
