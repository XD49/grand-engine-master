using System.Linq;
using GE.Survival.Fire;
using GE.Survival.Loop;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Loop.Tests
{
    // TORCH-1: the burn front is the stick's own wood, read from its parts and written back
    public class TorchRuleTests
    {
        static WoodPiece Stick(WoodFire w, float len = 1f)
        {
            var p = w.MakeOf("stick", 2.5f, len, 0.1f, Vector3.zero, Vector3.right * len);
            for (int i = 0; i < p.S.Length; i++)
            {
                p.S[i].S = SegState.Burning;
                p.S[i].Heat = 1f;
            }
            return p;
        }

        [Test]
        public void AGoodTorchWarmsFullyAndASinkingOneDoesNot()
        {
            var s = new WoodFireSettings();
            Assert.AreEqual(1f, TorchRule.WarmShare(s, 1.2f));
            Assert.Less(TorchRule.WarmShare(s, 0.24f), 0.6f);
            Assert.AreEqual(0f, TorchRule.WarmShare(s, 0f));
        }

        [Test]
        public void WhatIsWrittenIsReadBack()
        {
            var p = Stick(new WoodFire(new WoodFireSettings()));
            foreach (bool atA in new[] { true, false })
                foreach (float left in new[] { 1f, 0.9f, 0.667f, 0.5f, 0.2f, 0.01f })
                {
                    TorchRule.Write(p, atA, left, 0f);
                    Assert.AreEqual(left, TorchRule.Left(p), 1e-4f);
                }
        }

        [Test]
        public void APartTheFrontHasPassedIsAshAndOnlyTheFrontBurns()
        {
            var p = Stick(new WoodFire(new WoodFireSettings()));
            Assert.AreEqual(3, p.S.Length);
            TorchRule.Write(p, true, 0.5f, 1f);
            CollectionAssert.AreEqual(new[] { SegState.Cold, SegState.Burning, SegState.Ash }, p.S.Select(s => s.S));
            Assert.AreEqual(0.5f, p.S[1].Kg / p.S[1].Kg0, 1e-3f);
            p = Stick(new WoodFire(new WoodFireSettings()));
            TorchRule.Write(p, false, 0.5f, 1f);
            CollectionAssert.AreEqual(new[] { SegState.Ash, SegState.Burning, SegState.Cold }, p.S.Select(s => s.S));
        }

        [Test]
        public void TheDrawnLengthComesBackFromThePartsAfterTheFiresOwnSteps()
        {
            foreach (bool atA in new[] { true, false })
            {
                var w = new WoodFire(new WoodFireSettings());
                var p = Stick(w);
                Assert.IsFalse(TorchRule.Marked(p, out _, out _));
                w.Pieces.Add(p);
                TorchRule.Write(p, atA, 0.45f, 1f);
                TorchRule.Mark(p, atA, 0.45f);
                for (int s = 0; s < 100; s++) w.Step(0.1f, Vector2.right, 0f);
                // as a save and a load make it: a new piece with the parts' own numbers
                var back = new WoodPiece { Kind = p.Kind, Cm = p.Cm, Len = p.Len, A = p.A, B = p.B, S = (WoodSeg[])p.S.Clone() };
                Assert.IsTrue(TorchRule.Marked(back, out bool handAtA, out float drawn));
                Assert.AreEqual(atA, handAtA);
                Assert.AreEqual(0.45f, drawn, 1e-3f);
            }
        }

        [Test]
        public void WindBlowsItOutByTheSmallFiresOwnNumber()
        {
            var w = new WoodFire(new WoodFireSettings());
            var p = Stick(w);
            float ms = TorchRule.OutAtMs(w, p);
            Assert.Greater(ms, 0f);
            Assert.IsTrue(TorchRule.Keeps(w, p, 0, ms - 0.1f));
            Assert.IsFalse(TorchRule.Keeps(w, p, 0, ms + 0.1f));
        }

        [Test]
        public void AFatTorchStandsTheSameWindAsANormalOne()
        {
            var w = new WoodFire(new WoodFireSettings());
            float thin = TorchRule.OutAtMs(w, Stick(w));
            try
            {
                WoodFire.FatSticksOn = true;
                WoodFire.FireKHook = kind => 1.6f;
                Assert.AreEqual(thin, TorchRule.OutAtMs(w, Stick(w)), 0.05f);
            }
            finally
            {
                WoodFire.FatSticksOn = false;
                WoodFire.FireKHook = null;
            }
        }

        [Test]
        public void TheFlameShrinksAtTheHand()
        {
            Assert.AreEqual(1f, TorchRule.FlameShare(0.5f, 0.2f, 0.06f, 0.2f), 1e-4f);
            Assert.AreEqual(1f, TorchRule.FlameShare(0.2f, 0.2f, 0.06f, 0.2f), 1e-4f);
            Assert.AreEqual(0.6f, TorchRule.FlameShare(0.1f, 0.2f, 0.06f, 0.2f), 1e-4f);
            Assert.AreEqual(0.2f, TorchRule.FlameShare(0f, 0.2f, 0.06f, 0.2f), 1e-4f);
            Assert.AreEqual(0.1f, TorchRule.FlameShare(-0.06f, 0.2f, 0.06f, 0.2f), 1e-4f);
            Assert.AreEqual(0f, TorchRule.FlameShare(-0.12f, 0.2f, 0.06f, 0.2f), 1e-4f);
        }

        // half a torch laid over a log that lies along x: across it, its wood (not its burnt half) over the place, the way it came
        [Test]
        public void AThrownStickLiesAcrossThePile()
        {
            var at = new Vector3(3f, 0.4f, 5f);
            TorchRule.Across(at, new Vector3(1f, 0.3f, 0f), new Vector3(0.7f, -0.5f, -0.2f), 0.7f, 0.5f, out var a, out var b);
            Assert.AreEqual(0f, (a + (b - a) * 0.25f - at).magnitude, 1e-4f);
            Assert.AreEqual(0.7f, (b - a).magnitude, 1e-4f);
            Assert.AreEqual(0f, b.x - a.x, 1e-4f);
            Assert.Less(b.z, a.z);
        }
    }
}
