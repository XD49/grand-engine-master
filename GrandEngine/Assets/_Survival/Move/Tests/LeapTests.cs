using GE.Survival.Move;
using NUnit.Framework;

namespace GE.Survival.Move.Tests
{
    // FIGHT-LEAP-1: when the second press counts, and the speed after the roll
    public class LeapTests
    {
        [Test]
        public void OnlyAPressShortlyBeforeTheLandingRolls()
        {
            var n = new LeapSettings { airS = 0.45f, earlyS = 0.2f };
            Assert.IsFalse(MoveAct.InWindow(0f, n));
            Assert.IsFalse(MoveAct.InWindow(0.24f, n));
            Assert.IsTrue(MoveAct.InWindow(0.26f, n));
            Assert.IsTrue(MoveAct.InWindow(0.45f, n));
        }

        [Test]
        public void TheRollKeepsMostOfHisSpeedAndNeverLessThanAWalk()
        {
            var n = new LeapSettings { keepShare = 0.9f };
            Assert.AreEqual(4.5f, MoveAct.SpeedAfter(5f, 1.6f, n), 1e-4f);
            Assert.AreEqual(1.6f, MoveAct.SpeedAfter(0f, 1.6f, n), 1e-4f);
        }
    }
}
