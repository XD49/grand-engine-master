using NUnit.Framework;
using GE.Survival.Loop.Grid;

namespace GE.Survival.Loop.Tests
{
    // BUILD-1 step 1 (grid.frame): the level a piece on the ground stands on, from the lowest ground of its square. Levels count
    // half metres from the build's level 0; today's pieces are 1 m high, so a foot is a whole metre (an even count).
    public class GridFrameFootTests
    {
        const float Air = 0.25f; // GridBuild.flatSpreadM: this much air under a piece is let through, as on flat ground today

        [TestCase(0.03f, 0)]    // flat ground: level 0 lies 3 cm under the first square's ground
        [TestCase(-0.20f, 0)]   // 20 cm lower: still level 0, with 20 cm of air under the piece
        [TestCase(0.74f, 0)]    // 74 cm higher: level 0, the piece stands 74 cm in the ground
        [TestCase(0.76f, 2)]    // 76 cm higher: one metre up, 24 cm of air under it
        [TestCase(1.00f, 2)]
        [TestCase(1.80f, 4)]
        [TestCase(-0.26f, -2)]  // 26 cm lower: the ground is under the build's level, nothing stands on it yet
        [TestCase(-1.50f, -4)]
        public void TheFootOfASquare(float groundOverLevel0, int foot)
        {
            Assert.That(GridBuild.FootOf(10f + groundOverLevel0, 10f, Air), Is.EqualTo(foot));
        }

        [Test]
        public void AFootIsAlwaysAWholeMetre()
        {
            for (float g = -3f; g <= 3f; g += 0.01f) Assert.That(GridBuild.FootOf(g, 0f, Air) % 2, Is.EqualTo(0), $"ground {g:0.00}");
        }

        [Test]
        public void APieceOnItsFootHasAtMostTheLetThroughAirUnderIt()
        {
            for (float g = -3f; g <= 3f; g += 0.01f)
            {
                float air = GridBuild.FootOf(g, 0f, Air) * GridBuild.StepM - g;
                Assert.That(air, Is.LessThanOrEqualTo(Air + 1e-4f).And.GreaterThan(Air - 1f - 1e-4f), $"ground {g:0.00}");
            }
        }
    }
}
