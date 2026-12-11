using NUnit.Framework;

namespace GE.Survival.FireScene.Tests
{
    // TRUNK7 Lead rule 12-11: hold F has no aim test. A round in the hands is set down and split; empty hands at the trunk cut a round;
    // away from the trunk a loose round is split.
    public class AxeHoldTests
    {
        [Test]
        public void ARoundInTheHandsIsAlwaysSplit()
        {
            Assert.AreEqual(FireRig.AxeJob.SplitHeld, FireRig.PickAxe(true, true, true, true), "even at the trunk's end with a round lying near");
            Assert.AreEqual(FireRig.AxeJob.SplitHeld, FireRig.PickAxe(true, true, false, false));
        }

        [Test]
        public void EmptyHandsAtTheTrunkAlwaysCut()
        {
            Assert.AreEqual(FireRig.AxeJob.CutTrunk, FireRig.PickAxe(true, false, true, true), "a round lying near does not change it");
            Assert.AreEqual(FireRig.AxeJob.CutTrunk, FireRig.PickAxe(true, false, true, false));
        }

        [Test]
        public void AwayFromTheTrunkALooseRoundIsSplit()
        {
            Assert.AreEqual(FireRig.AxeJob.SplitLying, FireRig.PickAxe(true, false, false, true));
            Assert.AreEqual(FireRig.AxeJob.Nothing, FireRig.PickAxe(true, false, false, false));
            Assert.AreEqual(FireRig.AxeJob.Tree, FireRig.PickAxe(false, true, true, true), "a standing tree is felled first");
        }
    }
}
