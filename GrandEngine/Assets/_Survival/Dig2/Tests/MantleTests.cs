using GE.Survival.Dig2;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Dig2.Tests
{
    // DIG2-MANTLE: the body climbs out only at a real wall or hole edge, never for slow walking (snow, wind, load, a trunk).
    public class MantleTests
    {
        const float Limit = 45f, MaxRise = 2f; // the walker's controller slope limit; the highest climb
        static float Slope(float deg, float k) => Mathf.Tan(deg * Mathf.Deg2Rad) * k;
        static bool Mantles(float wanted, float progress, bool held, System.Func<float, float> riseAt) =>
            MantleRules.Blocked(wanted, progress, held) && MantleRules.FindStep(riseAt, Limit, MaxRise, out _, out _);
        // the old rule: under a fixed 0.6 m/s, and the SURFACE 0.35-2.2 m ahead 0.2 m above the feet
        static bool OldRule(float progress, System.Func<float, float> surfaceAboveFeet)
        {
            if (progress > 0.6f) return false;
            for (float k = 0.35f; k <= 2.2f; k += 0.15f) if (surfaceAboveFeet(k) >= 0.2f) return true;
            return false;
        }

        [Test]
        public void Slow_walk_up_10deg_in_40cm_powder_never_mantles()
        {
            System.Func<float, float> support = k => Slope(10f, k);       // the firm ground under the powder
            System.Func<float, float> surface = k => Slope(10f, k) + 0.4f; // the powder top, above the sunk feet
            Assert.IsTrue(OldRule(0.45f, surface), "the old rule fired here (the misfire)");
            // the walker's own wanted speed in powder uphill is low, and it makes it: not blocked
            Assert.IsFalse(Mantles(0.5f, 0.45f, false, support));
            // even a stall (a stumble) finds no step: 10 deg is walkable
            Assert.IsFalse(Mantles(0.5f, 0.02f, false, support));
        }

        [Test]
        public void Loaded_walk_into_a_head_wind_uphill_never_mantles()
        {
            System.Func<float, float> support = k => Slope(18f, k);
            Assert.IsFalse(Mantles(0.25f, 0.22f, false, support), "slow by design is not blocked");
            Assert.IsFalse(Mantles(0.25f, 0.0f, false, support), "a gust stop on a walkable slope is not a step");
            Assert.IsFalse(Mantles(0.25f, 0.0f, false, k => Slope(40f, k)), "a refused 40 deg slope is a slope, not a wall");
        }

        [Test]
        public void Walking_into_a_0_6m_hole_wall_still_mantles()
        {
            System.Func<float, float> wall = k => k >= 0.3f ? 0.6f : 0f; // the wall face 0.3 m ahead of the body's centre
            Assert.IsTrue(MantleRules.Blocked(1.5f, 0.0f, false));
            Assert.IsTrue(MantleRules.FindStep(wall, Limit, MaxRise, out float k, out float rise));
            Assert.AreEqual(0.6f, rise, 1e-4f); Assert.LessOrEqual(k, MantleRules.stepReachM);
            // a wall too high to climb stays a wall
            Assert.IsFalse(MantleRules.FindStep(kk => kk >= 0.3f ? 3f : 0f, Limit, MaxRise, out _, out _));
            // a gentle rise far ahead is not a step
            Assert.IsFalse(MantleRules.FindStep(kk => kk >= 1.5f ? 0.6f : 0f, Limit, MaxRise, out _, out _));
        }

        [Test]
        public void The_trunk_pulled_uphill_never_mantles()
        {
            // the old rule: dragging 154 kg is 0.63 m/s at best, slower uphill: it fired on any slope
            Assert.IsTrue(OldRule(0.33f, k => Slope(12f, k) + 0.15f), "the old rule fired here (the misfire)");
            // held back: never, even facing a real step
            Assert.IsFalse(Mantles(1.4f, 0.33f, true, k => k >= 0.3f ? 0.6f : 0f));
            // and the slope itself is no step, held or not
            Assert.IsFalse(Mantles(1.4f, 0.05f, false, k => Slope(12f, k)));
        }
    }
}
