using GE.Survival.Core;
using NUnit.Framework;

namespace GE.Survival.Move.Tests
{
    // ICE-WET-1: water soaks a body by its depth's share, deep water (fallen in) fully; out of it the body dries very slowly in the
    // open and faster by heat; the rule takes no body type (any walker).
    public class WetTests
    {
        static float Run(WalkerSettings s, float wet, float depth, float heat, float seconds)
        {
            for (float t = 0f; t < seconds; t += 0.02f) wet = Walker.WetStep(s, wet, depth, heat, 0.02f);
            return wet;
        }

        [Test]
        public void WadingWetsByDepthFallingInSoaks()
        {
            var s = new WalkerSettings();
            float knee = Run(s, 0f, 0.5f, 0f, 10f), fell = Run(s, 0f, 2f, 0f, 10f);
            Assert.AreEqual(0.5f / s.wetFullDepth, knee, 0.01f, "knee-deep: wet by the depth's share");
            Assert.AreEqual(1f, fell, 1e-4f, "fallen in: soaked");
            Assert.AreEqual(knee, Run(s, knee, 0.5f, 0f, 60f), 0.01f, "standing on in the same water: no wetter, no drier");
        }

        [Test]
        public void DriesSlowlyInTheOpenFasterByAFire()
        {
            var s = new WalkerSettings();
            float open = Run(s, 1f, 0f, 0f, 120f), fire = Run(s, 1f, 0f, 20f, 120f);
            Assert.Greater(open, 0.75f, "two minutes in the open: still mostly wet");
            Assert.AreEqual(0f, fire, 1e-4f, "two minutes by a fire (+20 C): dry");
            Assert.Less(Run(s, 1f, 0f, 0f, 900f), 0.01f, "15 minutes in the open: dry");
        }
    }
}
