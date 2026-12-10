using GE.Survival.Core;
using GE.Survival.FireScene;
using GE.Survival.Snow;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.FireScene.Tests
{
    public class GridFireSnowTests
    {
        static SnowField Flat(float snow)
        {
            var g = new GroundData(Vector2.zero, 41, 41, 0.5f);
            for (int j = 0; j < 41; j++) for (int i = 0; i < 41; i++) g.SetGenerated(i, j, 0f, snow, GroundKind.FrozenSoil);
            return new SnowField(g, 2);
        }

        [Test]
        public void TheFireReadsAndMeltsTheOneGrid()
        {
            var f = Flat(0.4f); var s = new GridFireSnow(f); var c = new Vector2(10f, 10f);
            Assert.AreEqual(0.4f, s.DepthAt(c), 1e-3f);
            float got = s.Melt(c, 0.5f, 0.1f);
            Assert.Greater(got, 0.05f, "the centre melts");
            Assert.AreEqual(f.DepthAt(c.x, c.y), s.DepthAt(c), 1e-5f, "the fire sees the same snow the field holds");
            Assert.Less(f.DepthAt(c.x + 0.5f, c.y), 0.4f, "the pit reaches the next grid point, so it shows on a 0.5 m grid");
            Assert.AreEqual(0.4f, f.DepthAt(c.x + 3f, c.y), 1e-3f, "snow 3 m away is left alone");
        }

        [Test]
        public void MeltingBareGroundGivesNothing()
        {
            var s = new GridFireSnow(Flat(0f));
            Assert.AreEqual(0f, s.Melt(new Vector2(10f, 10f), 0.5f, 0.1f), 1e-6f);
        }
    }
}
