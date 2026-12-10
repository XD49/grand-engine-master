using NUnit.Framework;

namespace GE.Survival.FireScene.Tests
{
    // Lead call 12-11: the felt fire heat eases toward the cap (+35) and never passes it; small heat is left alone
    public class FeltCapTests
    {
        [Test]
        public void FeltHeatEasesTowardTheCap()
        {
            Assert.AreEqual(10f, FireRig.FeltCap(10f, 35f), 1e-4f, "under half the cap: unchanged");
            Assert.AreEqual(0f, FireRig.FeltCap(0f, 35f), 1e-4f);
            float big = FireRig.FeltCap(81f, 35f), mid = FireRig.FeltCap(27f, 35f);
            Assert.That(big, Is.LessThanOrEqualTo(35f).And.GreaterThan(33f), "a 24 kW fire at 1.5 m: about +35");
            Assert.That(mid, Is.LessThan(big).And.GreaterThan(17.5f), "still ordered: lee hotter than windward");
            Assert.That(FireRig.FeltCap(1000f, 35f), Is.LessThanOrEqualTo(35f));
            Assert.AreEqual(81f, FireRig.FeltCap(81f, 0f), 1e-4f, "cap 0 = off");
        }
    }
}
