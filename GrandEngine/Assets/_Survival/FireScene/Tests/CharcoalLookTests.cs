using System.Linq;
using GE.Survival.FireScene;
using NUnit.Framework;

namespace GE.Survival.FireScene.Tests
{
    // CHARCOAL-LOOK-1: what of the look can be tried without a picture
    public class CharcoalLookTests
    {
        [Test]
        public void LumpsAreOfUnevenSizeButOnTheWholeTheSame()
        {
            var sizes = Enumerable.Range(1, 200).Select(CharcoalLook.Size).ToList();
            Assert.IsTrue(sizes.All(s => new[] { s.x, s.y, s.z }.All(k => k >= 0.69f && k <= 1.31f)));
            Assert.AreEqual(1f, sizes.Average(s => s.x * s.y * s.z), 0.06f, "the heap is as big as its weight says");
            // any eleven in a row, one fire's worth, differ
            for (int k = 0; k + 11 <= sizes.Count; k += 11)
            {
                var one = sizes.Skip(k).Take(11).Select(s => s.x * s.y * s.z).ToList();
                Assert.Greater(one.Max() / one.Min(), 1.5f);
            }
            Assert.AreEqual(CharcoalLook.Size(7), CharcoalLook.Size(7));
        }

        [Test]
        public void ItIsDullGreyBlackWithALittleAsh()
        {
            var all = Enumerable.Range(0, 64 * 64).Select(k => CharcoalLook.Grey(k % 64, k / 64)).ToList();
            Assert.Greater(all.Min(), 0.11f, "nowhere pure black");
            Assert.Less(all.Max(), 0.5f);
            float ash = all.Count(g => g > 0.3f) / (float)all.Count;
            Assert.That(ash, Is.InRange(0.03f, 0.35f), $"ash on {ash:0.00} of it");
        }
    }
}
