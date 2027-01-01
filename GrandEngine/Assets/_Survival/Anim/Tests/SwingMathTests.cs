using GE.Survival.AnimMix;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Anim.Tests
{
    // WALK-HEAVY-1
    public class SwingMathTests
    {
        [Test]
        public void Zero_LeavesHisArmsAsTheyWere()
        {
            foreach (float plain in new[] { 0f, 0.3f, 1f })
            {
                Assert.AreEqual(1f - plain, SwingMath.HangShare(plain, 0f), 1e-6f);
                Assert.AreEqual(1f, SwingMath.OwnSwing(plain, 0f));
            }
            Assert.AreEqual(0f, SwingMath.Back(3f, 20f, 0f, 25f), 1e-6f);
        }

        [Test]
        public void AThingInTheHand_KeepsTheArmsAsTheyWere()
        {
            Assert.AreEqual(1f, SwingMath.HangShare(0f, 0.4f), 1e-6f);
            Assert.AreEqual(1f, SwingMath.OwnSwing(0f, 0.4f), 1e-6f);
        }

        [Test]
        public void EmptyHands_TheShareIsTakenAway()
        {
            Assert.AreEqual(0.4f, SwingMath.HangShare(1f, 0.4f), 1e-6f);
            Assert.AreEqual(0f, SwingMath.OwnSwing(1f, 0.4f), 1e-6f);
        }

        [TestCase(1.1f)]
        [TestCase(0.7f)]
        public void Shoulders_SwingLess_AndTheirMiddleStays(float stepPairS)
        {
            float mid = -44f, lo = 999f, hi = -999f, sum = 0f; int n = 0; const float dt = 1f / 60f;
            for (int i = 0; i < 1200; i++)
            {
                float yaw = -44f + 19f * Mathf.Sin(2f * Mathf.PI * i * dt / stepPairS);
                mid = SwingMath.Middle(mid, yaw, dt, 0.8f); float got = yaw + SwingMath.Back(mid, yaw, 0.4f, 25f);
                if (i < 600) continue; lo = Mathf.Min(lo, got); hi = Mathf.Max(hi, got); sum += got; n++;
            }
            Assert.AreEqual(-44f, sum / n, 1f);
            Assert.Less(hi - lo, 38f * 0.7f); // 38 deg from side to side before
            Assert.Greater(hi - lo, 38f * 0.55f);
        }

        [Test]
        public void ATurn_IsFollowedAndNotHeldBack()
        {
            float mid = 0f; for (int i = 0; i < 240; i++) mid = SwingMath.Middle(mid, -44f, 1f / 60f, 0.8f);
            Assert.AreEqual(0f, SwingMath.Back(mid, -44f, 1f, 25f), 1f);
        }
    }
}
