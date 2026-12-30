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

        static TorchRest.Log LogOf(float x0, float z0, float x1, float z1, float y, float r = 0.035f)
        {
            return new TorchRest.Log { A = new Vector3(x0, y, z0), B = new Vector3(x1, y, z1), R = r, Hot = true };
        }

        static bool OnAFlat(Vector3 d)
        {
            float turn = Mathf.Repeat(Mathf.Atan2(d.z, d.x) * Mathf.Rad2Deg, 45f);
            return turn < 0.1f || turn > 44.9f;
        }

        // two layers of three logs, turned every way: the stick always has a log on each side of its weight and touches both
        [Test]
        public void AThrownStickRestsOnTwoLogs()
        {
            for (int deg = 0; deg < 180; deg += 10)
            {
                float c = Mathf.Cos(deg * Mathf.Deg2Rad);
                float s = Mathf.Sin(deg * Mathf.Deg2Rad);
                var logs = new System.Collections.Generic.List<TorchRest.Log>();
                for (int k = -1; k <= 1; k++)
                {
                    float o = k * 0.09f;
                    logs.Add(LogOf(-0.35f * c - o * s, -0.35f * s + o * c, 0.35f * c - o * s, 0.35f * s + o * c, 0.04f));
                    logs.Add(LogOf(0.35f * s + o * c, -0.35f * c + o * s, -0.35f * s + o * c, 0.35f * c + o * s, 0.1f));
                }
                Assert.IsTrue(TorchRest.Find(logs, Vector3.zero, Vector3.right, 0.7f, 0.7f, 0.01f, 0.3f, 0.175f, (x, z) => 0f, out var lie), $"{deg} degrees");
                Assert.AreEqual(2, lie.Logs, $"{deg} degrees");
                Assert.GreaterOrEqual(lie.MarginM, 0.05f, $"{deg} degrees");
                Assert.AreEqual(0.7f, (lie.B - lie.A).magnitude, 1e-3f);
                Assert.IsTrue(OnAFlat(lie.B - lie.A), $"{deg} degrees");
                Assert.AreEqual(0.145f, Vector3.Lerp(lie.A, lie.B, 0.3f / 0.7f).y, 0.002f, $"{deg} degrees");
            }
        }

        // the top layer burnt down to one log that lies higher than the rest: it leans from that one to the next, never balances on it
        [Test]
        public void AThrownStickNeverBalancesOnOneLog()
        {
            var logs = new System.Collections.Generic.List<TorchRest.Log>();
            logs.Add(LogOf(0f, -0.35f, 0f, 0.35f, 0.1f));
            logs.Add(LogOf(0.2f, -0.35f, 0.2f, 0.35f, 0.04f));
            logs.Add(LogOf(-0.2f, -0.35f, -0.2f, 0.35f, 0.04f));
            Assert.IsTrue(TorchRest.Find(logs, Vector3.zero, Vector3.right, 0.7f, 0.7f, 0.01f, 0.3f, 0.175f, (x, z) => 0f, out var lie));
            Assert.AreEqual(2, lie.Logs);
            Assert.GreaterOrEqual(lie.MarginM, 0.02f);
            Assert.AreNotEqual(0f, lie.Slope);
        }

        // one log alone: an end on the snow holds the other side. Without snow there is no such place
        [Test]
        public void OnOneLogTheOtherEndIsOnTheSnow()
        {
            var logs = new System.Collections.Generic.List<TorchRest.Log>();
            logs.Add(LogOf(0f, -0.35f, 0f, 0.35f, 0.035f));
            Assert.IsTrue(TorchRest.Find(logs, Vector3.zero, Vector3.right, 0.7f, 0.7f, 0.01f, 0.3f, 0.175f, (x, z) => 0f, out var lie));
            Assert.AreEqual(1, lie.Logs);
            Assert.IsFalse(TorchRest.Find(logs, Vector3.zero, Vector3.right, 0.7f, 0.7f, 0.01f, 0.3f, 0.175f, null, out _));
        }

        [Test]
        public void ABurntStickHangsNearerTheHand()
        {
            var w = new WoodFire(new WoodFireSettings());
            var p = Stick(w, 0.7f);
            Assert.AreEqual(0.35f, TorchRest.BalanceM(p, true), 1e-3f);
            TorchRule.Write(p, true, 0.8f, 0f);
            float at80 = TorchRest.BalanceM(p, true);
            Assert.Less(at80, 0.34f);
            Assert.Greater(at80, 0.28f);
            Assert.AreEqual(0.175f, TorchRest.BalanceM(p, true, 1), 1e-3f);
            TorchRule.Write(p, true, 0.4f, 0f);
            Assert.AreEqual(0.175f, TorchRest.BalanceM(p, true), 1e-3f);
        }
    }
}
