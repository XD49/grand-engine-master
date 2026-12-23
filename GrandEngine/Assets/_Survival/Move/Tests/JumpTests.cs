using NUnit.Framework;
using UnityEngine;
using GE.Survival.Core;

namespace GE.Survival.Move.Tests
{
    // ANIM-3 (director 12-23): the jump is 0.51 m high and 0.65 s long: the walk's gravity of 20 up and down, less of it at the top.
    // In the air he covers 1.3 times the walk's ground. It stays under the fall's free height. With jumpAirS 0 and jumpM 0.55 it is
    // the jump of before (0.47 s).
    public class JumpTests
    {
        static readonly MoveActSettings S = new MoveActSettings();
        const float G = 20f;

        [Test]
        public void TheSpeedUpCarriesHimToTheSetHeight()
        {
            float v = MoveAct.JumpSpeed(S.jumpM, G); Assert.AreEqual(S.jumpM, v * v / (2f * G), 1e-4f); Assert.AreEqual(0.51f, S.jumpM, 1e-4f); Assert.AreEqual(0.65f, S.jumpAirS, 1e-4f);
        }

        static void Fly(float h, float airS, float dt, out float top, out float air)
        {
            MoveAct.JumpArc(h, airS, S.jumpHangFrom, G, out float v, out float softV, out float softG); float y = 0f; top = 0f; air = 0f;
            for (int i = 0; i < 5000; i++) { float y0 = y; y += Walker.ArcStep(ref v, G, softV, softG, dt); top = Mathf.Max(top, y); if (y <= 0f) { air += dt * y0 / Mathf.Max(1e-6f, y0 - y); return; } air += dt; }
        }

        [TestCase(1f / 30f)] [TestCase(1f / 60f)] [TestCase(1f / 144f)] [TestCase(0.09f)]
        public void HeightAndTimeAreTheSettingsAtAnyFrameRate(float dt)
        {
            foreach (float h in new[] { 0.5f, 0.51f, 0.75f, 1f }) foreach (float s in new[] { 0.45f, 0.55f, 0.65f, 0.85f, 0.9f }) { Fly(h, s, dt, out float top, out float air); Assert.AreEqual(h, top, 0.005f + 5f * dt * dt /* the top falls between two frames */, $"{h} m, {s} s"); Assert.AreEqual(s, air, 0.02f, $"{h} m, {s} s"); }
        }

        [Test]
        public void HeHangsAtTheTopAndComesDownByTheWalksGravity()
        {
            MoveAct.JumpArc(1f, 0.85f, S.jumpHangFrom, G, out float up, out float softV, out float softG); Assert.Less(softG, G * 0.6f); Assert.Greater(softG, 0f); Assert.Greater(up, softV);
            float v = -softV - 0.01f, v0 = v; Walker.ArcStep(ref v, G, softV, softG, 0.05f); Assert.AreEqual(v0 - G * 0.05f, v, 1e-3f);
            MoveAct.JumpArc(1f, 0.3f, S.jumpHangFrom, G, out up, out softV, out softG); Assert.Greater(softG, G); Assert.AreEqual(up, softV, 1e-4f);
            MoveAct.JumpArc(1f, 0f, S.jumpHangFrom, G, out up, out softV, out softG); Assert.AreEqual(MoveAct.JumpSpeed(1f, G), up, 1e-4f); Assert.AreEqual(G, softG);
        }

        [Test]
        public void ASprintingJumpClearsTwoMetresAndAWalkingOneOne()
        {
            float air = S.jumpAirS;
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
