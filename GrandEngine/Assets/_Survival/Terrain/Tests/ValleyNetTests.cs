using NUnit.Framework;

namespace GE.Survival.Terrain.Tests
{
    // VALLEY-NET-1 stage A: the same seed gives the same land, and every cell's water reaches the outlet (lakes are filled cells on the way)
    public sealed class ValleyNetTests
    {
        static ValleyNetSettings Small() => new ValleyNetSettings { cells = 128, worldM = 2500f, startEdgeM = 300f, startJunctionM = 1500f };

        [Test]
        public void SameSeedSameLand()
        {
            var a = new ValleyNet(5, Small()); var b = new ValleyNet(5, Small()); var c = new ValleyNet(6, Small());
            Assert.AreEqual(a.Fingerprint(), b.Fingerprint(), "seed 5 twice");
            Assert.AreNotEqual(a.Fingerprint(), c.Fingerprint(), "seeds 5 and 6 differ");
            Assert.AreEqual(a.Junctions.Count, b.Junctions.Count); Assert.AreEqual(a.StartX, b.StartX); Assert.AreEqual(a.StartZ, b.StartZ);
        }

        [Test]
        public void EveryCellDrains()
        {
            for (int seed = 1; seed <= 3; seed++)
            {
                var v = new ValleyNet(seed, Small());
                Assert.IsTrue(v.AllDrain(out int bad), $"seed {seed}: {bad} cells do not reach the outlet");
                foreach (var l in v.Rivers) Assert.Greater(l.X.Count, 1, "every river line has a length");
            }
        }
    }
}
