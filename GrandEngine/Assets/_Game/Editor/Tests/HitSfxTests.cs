using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // Hit sounds v02: the trigger rules from Sound's import list.
    public class HitSfxTests
    {
        [SetUp] public void Up() => HitSfx.Reset();
        [TearDown] public void Down() => HitSfx.Reset();

        [Test]
        public void Pick_NeverTheSameVariantTwiceInARow()
        {
            int last = -1, prev = -1;
            for (int n = 0; n < 500; n++)
            {
                int i = HitSfx.Pick(5, ref last, n, n * 1f); // a new target each time: the 60 ms gate never bites
                Assert.That(i, Is.InRange(0, 4));
                Assert.AreNotEqual(prev, i, "the same file twice in a row");
                prev = i;
            }
        }

        [Test]
        public void Pick_UsesAllFiveVariants()
        {
            int last = -1; var seen = new bool[5];
            for (int n = 0; n < 200; n++) seen[HitSfx.Pick(5, ref last, n, 0f)] = true;
            CollectionAssert.DoesNotContain(seen, false);
        }

        [Test]
        public void Pick_OnePerSixtyMsPerTarget_OtherTargetsStillSound()
        {
            int last = -1;
            Assert.GreaterOrEqual(HitSfx.Pick(5, ref last, 7, 1.00f), 0);
            Assert.AreEqual(-1, HitSfx.Pick(5, ref last, 7, 1.05f), "the same target 50 ms later: quiet");
            Assert.GreaterOrEqual(HitSfx.Pick(5, ref last, 8, 1.05f), 0, "another target is not gated");
            Assert.GreaterOrEqual(HitSfx.Pick(5, ref last, 7, 1.10f), 0, "10 shots a second each sound");
        }

        [Test]
        public void Volumes_MatchTheImportList() { Assert.AreEqual(0.40f, HitSfx.ArmourVol); Assert.AreEqual(0.50f, HitSfx.WeakVol); }
    }
}
