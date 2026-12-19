using NUnit.Framework;

namespace GE.Survival.Move.Tests
{
    // FALL-1 (director 12-20): the fall's hurt by the default rules: none under 1.5 m, 10 at 2 m, +10 a metre past it, half in
    // loose snow deeper than 0.3 m
    public class FallTests
    {
        static readonly FallRules F = new FallRules();

        [Test]
        public void NothingUnderTheFreeHeight()
        {
            Assert.AreEqual(0f, F.Hurt(0.9f, 0f)); Assert.AreEqual(0f, F.Hurt(1.49f, 0f)); Assert.AreEqual(0f, F.Hurt(1.5f, 0f), 1e-4f);
        }

        [Test]
        public void TenAtTwoMetresThenTenAMetre()
        {
            Assert.AreEqual(5f, F.Hurt(1.75f, 0f), 1e-4f); // the ramp from the free height
            Assert.AreEqual(10f, F.Hurt(2f, 0f), 1e-4f);
            Assert.AreEqual(20f, F.Hurt(3f, 0f), 1e-4f);
            Assert.AreEqual(40f, F.Hurt(5f, 0f), 1e-4f);
        }

        [Test]
        public void DeepLooseSnowHalvesIt()
        {
            Assert.AreEqual(10f, F.Hurt(3f, 0.31f), 1e-4f);
            Assert.AreEqual(20f, F.Hurt(3f, 0.3f), 1e-4f); // not deeper than 0.3 m: the full hurt
            Assert.AreEqual(5f, F.Hurt(2f, 0.6f), 1e-4f);
        }
    }
}
