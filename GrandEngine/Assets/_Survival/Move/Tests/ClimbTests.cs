using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Move.Tests
{
    // PLAY-1 step 2: the hands state and the height cost (pure rules, default ClimbRules)
    public class ClimbTests
    {
        static readonly ClimbRules C = new ClimbRules();

        [Test]
        public void HandsBandIs42To50ByDefault()
        {
            Assert.IsFalse(MoveRules.Hands(C, 41.9f, true, 1.5f, out _, out bool r0)); Assert.IsFalse(r0);
            Assert.IsTrue(MoveRules.Hands(C, 42f, true, 1.5f, out float s42, out _));
            Assert.IsTrue(MoveRules.Hands(C, 49.9f, true, 1.5f, out _, out _));
            Assert.IsFalse(MoveRules.Hands(C, 50f, true, 1.5f, out float s50, out bool r50)); Assert.IsTrue(r50); Assert.AreEqual(0f, s50);
            // 12 m/min of height at 42
            float up = s42 * 1.5f * C.walkSpeedMul * Mathf.Sin(42f * Mathf.Deg2Rad) * 60f;
            Assert.AreEqual(12f, up, 0.01f);
        }

        [Test]
        public void HandsSpeedIsAlongTheSlope()
        {   // ANIM-2e: the walker moves over the map: the share it is given climbs the rule's height a minute (45 deg: 10.5 m, was 14.8)
            foreach (float deg in new[] { 42f, 45f, 49f })
            {
                Assert.IsTrue(MoveRules.Hands(C, deg, true, 1.5f, out float s, out _));
                float rate = Mathf.Lerp(C.handsRateFrom, C.handsRateTo, Mathf.InverseLerp(C.handsFromDeg, C.handsRateToDeg, deg));
                float map = MoveRules.HandsMapShare(s, deg) * 1.5f * C.walkSpeedMul;
                Assert.AreEqual(rate, map * Mathf.Tan(deg * Mathf.Deg2Rad) * 60f, 0.01f);
            }
            Assert.AreEqual(10.5f, MoveRules.HandsMapShare(Share(45f), 45f) * 1.5f * C.walkSpeedMul * 60f, 0.01f); // tan 45 = 1
        }
        static float Share(float deg) { MoveRules.Hands(C, deg, true, 1.5f, out float s, out _); return s; }

        [Test]
        public void HandsDownAndAcrossCostHalfOfUp()
        {
            float rad = 45f * Mathf.Deg2Rad, up = MoveRules.ClimbCost(C, 10f * Mathf.Sin(rad), 45f, true); // 10 m along the slope, straight up
            Assert.AreEqual(up * 0.5f, MoveRules.HandsOffUpCost(C, 10f * Mathf.Cos(rad), 45f, 1f, true), 1e-3f);   // the same 10 m straight down
            Assert.AreEqual(up * 0.5f, MoveRules.HandsOffUpCost(C, 10f, 45f, 0f, true), 1e-3f);                    // 10 m level across
            Assert.AreEqual(0f, MoveRules.HandsOffUpCost(C, 10f, 45f, -1f, true));                                 // uphill: the height cost has it
            Assert.AreEqual(0f, MoveRules.HandsOffUpCost(C, 10f, 41f, 1f, true));                                  // not hands ground: free
            Assert.AreEqual(0f, MoveRules.HandsOffUpCost(C, 10f, 50f, 1f, true));
            Assert.AreEqual(0f, MoveRules.HandsOffUpCost(C, 10f, 45f, 1f, false));
            var free = new ClimbRules { handsDownStaminaShare = 0f, handsAcrossStaminaShare = 0f };
            Assert.AreEqual(0f, MoveRules.HandsOffUpCost(free, 10f, 45f, 1f, true)); Assert.AreEqual(0f, MoveRules.HandsOffUpCost(free, 10f, 45f, 0f, true));
        }

        [Test]
        public void NoHandsOnGroundThatTakesNone()
        {
            Assert.IsFalse(MoveRules.Hands(C, 45f, false, 1.5f, out _, out bool r)); Assert.IsFalse(r); // the old rules decide
        }

        [Test]
        public void GearCanRaiseTheTopTo60()
        {
            var g = new ClimbRules { handsToDeg = 60f };
            Assert.IsTrue(MoveRules.Hands(g, 55f, true, 1.5f, out float s55, out _));
            Assert.IsTrue(MoveRules.Hands(g, 45f, true, 1.5f, out float s45, out _));
            Assert.Less(s55, s45);
            Assert.IsFalse(MoveRules.Hands(g, 60f, true, 1.5f, out _, out bool r)); Assert.IsTrue(r);
        }

        [Test]
        public void HeightCostOnlyGoingUp()
        {
            Assert.AreEqual(0f, MoveRules.ClimbCost(C, -1f, 30f, false));
            Assert.AreEqual(0f, MoveRules.ClimbCost(C, 0f, 30f, false));
            Assert.AreEqual(50f, MoveRules.ClimbCost(C, 100f, 30f, false), 1e-3f);   // 100 m up at 30 = half the bar
            Assert.AreEqual(100f, MoveRules.ClimbCost(C, 100f, 45f, true), 1e-3f);   // on hands x2
        }

        [Test]
        public void GentleClimbIsFreeAndTheCostFadesIn()
        {
            Assert.AreEqual(0f, MoveRules.ClimbCost(C, 100f, 10f, false));
            Assert.AreEqual(0f, MoveRules.ClimbCost(C, 100f, 15f, false));
            Assert.AreEqual(25f, MoveRules.ClimbCost(C, 100f, 20f, false), 1e-3f);   // half way from 15 to 25
            Assert.AreEqual(50f, MoveRules.ClimbCost(C, 100f, 25f, false), 1e-3f);
        }

        [Test]
        public void RefillShareScalesTheRest()
        {
            var r = new StaminaRules(); bool ex = false; float wait = 0f;
            float full = MoveRules.StaminaStep(r, 50f, 100f, 1f, false, false, 0f, 0f, false, false, 1f, ref ex, ref wait);
            wait = 0f; float part = MoveRules.StaminaStep(r, 50f, 100f, 1f, false, false, 0f, 0f, false, false, 1f, ref ex, ref wait, 0f, 0.3f);
            Assert.AreEqual(0.3f * (full - 50f), part - 50f, 1e-3f);
        }

        [Test]
        public void ExtraDrainSpendsAndHoldsTheRefill()
        {
            var r = new StaminaRules(); bool ex = false; float wait = 0f;
            float s = MoveRules.StaminaStep(r, 80f, 100f, 1f, true, false, 0.5f, 0f, false, false, 0.1f, ref ex, ref wait, 2f);
            Assert.AreEqual(78f, s, 1e-3f); Assert.AreEqual(r.refillDelayS, wait);
        }
    }
}
