using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Move.Tests
{
    // ANIM-3 (director 12-21): a plain jump. By the default rules it goes 0.55 m up against the walk's gravity of 20, which is
    // 0.47 s in the air; in the air he covers 1.3 times the walk's ground: about 2.1 m at a 3.5 m/s sprint and 1.3 m at a 2.2 m/s walk.
    // It stays under the fall's free height.
    public class JumpTests
    {
        static readonly MoveActSettings S = new MoveActSettings();
        const float G = 20f;

        [Test]
        public void TheSpeedUpCarriesHimToTheSetHeight()
        {
            float v = MoveAct.JumpSpeed(S.jumpM, G); Assert.AreEqual(S.jumpM, v * v / (2f * G), 1e-4f); Assert.AreEqual(0.55f, S.jumpM, 1e-4f);
        }

        [Test]
        public void ASprintingJumpClearsTwoMetresAndAWalkingOneOne()
        {
            float air = 2f * MoveAct.JumpSpeed(S.jumpM, G) / G; Assert.AreEqual(0.469f, air, 0.005f);
            Assert.GreaterOrEqual(3.5f * S.jumpReach * air, 2f); Assert.GreaterOrEqual(2.2f * S.jumpReach * air, 1f); // the playground's loaded sprint and walk
        }

        [Test]
        public void TheJumpItselfIsUnderTheFallsFreeHeight()
        {
            Assert.Less(S.jumpM, new FallRules().freeM); Assert.AreEqual(0f, new FallRules().Hurt(S.jumpM, 0f));
        }

        [Test]
        public void NoHeightIsNoSpeed()
        {
            Assert.AreEqual(0f, MoveAct.JumpSpeed(0f, G)); Assert.AreEqual(0f, MoveAct.JumpSpeed(-1f, G));
        }
    }
}
