using NUnit.Framework;

namespace GE.Survival.Fire.Tests
{
    public class ColdTests
    {
        static readonly ColdSettings S = new ColdSettings();

        [Test]
        public void GainingIsThreeTimesFasterThanLosing()
        {
            float lose = Cold.Rate(S, S.neutralC - 10f), gain = Cold.Rate(S, S.neutralC + 10f);
            Assert.Less(lose, 0f); Assert.AreEqual(3f, gain / -lose, 1e-4f);
        }

        [Test]
        public void ACalmDayHoldsWhileYouWalkButANightDoesNot()
        {
            // the coldest calm day air on our clock (just after dawn) is about -22.5; the sun is up
            float dayWalk = Cold.Effective(S, -22.5f, 1f, 1f, true, false);
            float t = Cold.SecondsTo(S, 100f, 0f, dayWalk);
            Assert.IsTrue(float.IsPositiveInfinity(t) || t > 60f * 60f, $"a calm morning walk kills in {t / 60f:0} min");
            float nightStand = Cold.Effective(S, -22f, 0f, 1f, false, false);
            float tn = Cold.SecondsTo(S, 100f, 0f, nightStand) / 60f;
            Assert.That(tn, Is.InRange(5f, 10f), "a calm night in the open, standing");
        }

        [Test]
        public void ABlizzardNightIsFasterThanACalmNightButNotInstant()
        {
            float calm = Cold.SecondsTo(S, 100f, 0f, -22f), bliz = Cold.SecondsTo(S, 100f, 0f, -55f);
            Assert.Less(bliz, calm); Assert.That(bliz / 60f, Is.InRange(2f, 4f));
        }

        [Test]
        public void StagesGoDownInOrderAndTheFrostNeverReachesTheMiddle()
        {
            ColdStage last = ColdStage.Warm; float lastCover = 0f;
            for (float w = 100f; w >= 0f; w -= 0.5f)
            {
                var st = Cold.StageOf(S, w); Assert.GreaterOrEqual((int)st, (int)last); last = st;
                float c = Cold.FrostCover(S, w); Assert.GreaterOrEqual(c + 1e-5f, lastCover); Assert.LessOrEqual(c, 0.7f); lastCover = c;
            }
            Assert.AreEqual(ColdStage.Dead, last); Assert.AreEqual(0f, Cold.FrostCover(S, 60f));
        }
    }
}
