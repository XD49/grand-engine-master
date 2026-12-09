using NUnit.Framework;
using GrandEngine.Explore;
using UnityEngine;

namespace GrandEngine.Tests
{
    // TERRAIN-2: the valley generator is deterministic per seed, its shelves sit on the levels it says, and the gully climbs walkably.
    public class ValleyGenTests
    {
        [Test]
        public void SameSeedSameValley_OtherSeedOther()
        {
            var a = new ValleyGen(1); var b = new ValleyGen(1); var c = new ValleyGen(2);
            Assert.AreEqual(a.V[200, 300], b.V[200, 300]);
            float diff = 0f; for (int j = 0; j < a.Nz; j += 7) for (int i = 0; i < a.Nx; i += 7) diff += Mathf.Abs(a.V[i, j] - c.V[i, j]);
            Assert.Greater(diff, 1000f, "seed 2 should give a different valley");
        }

        [Test]
        public void ShelvesSitOnTheirLevels()
        {
            var g = new ValleyGen(1);
            for (int j = 0; j < g.Nz; j += 5) for (int i = 0; i < g.Nx; i += 5)
            {
                if (g.Kind[i, j] == 3) continue; // the gully path is a ramp, not a shelf
                float x = ValleyGen.WX(i), z = ValleyGen.WZ(j), s = g.S[i, j]; g.Sides(x, z, out _, out float ds);
                bool onLevel = ds > -1f ? s <= g.RimSteep + 0.01f ? System.Array.Exists(g.SteepLevels, l => Mathf.Abs(l - s) < 0.01f) : true
                                        : Mathf.Abs(s / g.GentleStep - Mathf.Round(s / g.GentleStep)) < 0.01f;
                Assert.IsTrue(onLevel, $"shelf {s} at ({x},{z}) is not on a level");
            }
            Assert.That(g.GentleStep, Is.InRange(1f, 1.5f));
            for (int i = 1; i < g.SteepLevels.Length; i++) Assert.That(g.SteepLevels[i] - g.SteepLevels[i - 1], Is.InRange(3f, 6f));
        }

        [Test]
        public void GullyClimbsUnderTheSlopeLimit()
        {
            foreach (int seed in new[] { 1, 2, 3 })
            {
                var g = new ValleyGen(seed); float prev = float.NaN, worst = 0f;
                for (float ds = -4f; ds < g.SteepWidth(g.GullyZ) + 6f; ds += 1f)
                {
                    float z = g.GullyZAt(ds), x = g.Centre(z) - g.GentleSide * (ds + g.FloorHalf(z)), y = g.VisY(x, z);
                    if (!float.IsNaN(prev)) worst = Mathf.Max(worst, Mathf.Atan(Mathf.Abs(y - prev) / 1f) * Mathf.Rad2Deg);
                    prev = y;
                }
                Assert.Less(worst, 40f, $"seed {seed}: the gully is too steep to walk ({worst:0} deg)");
            }
        }
    }
}
