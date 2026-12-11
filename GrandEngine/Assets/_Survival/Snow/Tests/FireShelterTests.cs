using GE.Survival.Core;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Snow.Tests
{
    // FIRESHELTER: a knee-high snow wall shelters a campfire (rays at campfire height); the body's felt cold reads as before.
    public class FireShelterTests
    {
        // flat 20 m ground, a 0.7 m snow wall 1.3 m upwind of the fire at (10, 10), 2 m wide, 0.75 m thick; the wind blows toward +x
        static GroundData WallGround(bool wall)
        {
            var g = new GroundData(Vector2.zero, 81, 81, 0.25f);
            for (int j = 0; j < 81; j++) for (int i = 0; i < 81; i++)
            {
                float x = i * 0.25f, z = j * 0.25f;
                bool w = wall && x >= 7.95f && x <= 8.7f && z >= 9f && z <= 11f;
                g.SetGenerated(i, j, 0f, w ? 0.7f : 0f, GroundKind.FrozenSoil);
            }
            return g;
        }
        static readonly Vector3 Fire = new Vector3(10f, 0f, 10f);
        static readonly Vector2 Toward = new Vector2(1f, 0f);

        [Test]
        public void A_knee_high_wall_shelters_the_fire()
        {
            var f = new FeltSettings();
            float open = SnowRig.Rays(f, WallGround(false), Fire, Toward, f.fireRayLowM, f.fireRayHighM, null);
            float behind = SnowRig.Rays(f, WallGround(true), Fire, Toward, f.fireRayLowM, f.fireRayHighM, null);
            Assert.AreEqual(0f, open, 1e-4f, "flat open ground: no shelter");
            Assert.Greater(behind, 0.5f, "a 0.7 m wall 1.3 m upwind, 2 m wide: real shelter for a campfire");
            // the old body-height rays at the fire (what the fire used to get) gave much less
            float old = SnowRig.Rays(f, WallGround(true), Fire, Toward, 0.5f, 1.3f, null);
            Assert.Greater(behind, old + 0.15f, $"fire {behind:0.00} vs old {old:0.00}");
        }

        [Test]
        public void The_body_behind_the_wall_reads_as_before()
        {
            var f = new FeltSettings();
            Assert.AreEqual(0.5f, f.bodyRayLowM, 1e-6f); Assert.AreEqual(1.3f, f.bodyRayHighM, 1e-6f);
            var g = WallGround(true);
            foreach (float tall in new[] { 1f, 0.6f })
            {
                float body = SnowRig.Rays(f, g, Fire, Toward, f.bodyRayLowM * tall, f.bodyRayHighM * tall, null);
                float before = SnowRig.Rays(f, g, Fire, Toward, 0.5f * tall, 1.3f * tall, null);
                Assert.AreEqual(before, body, 1e-6f);
            }
        }
    }
}
