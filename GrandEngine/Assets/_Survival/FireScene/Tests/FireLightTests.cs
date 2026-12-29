using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.FireScene.Tests
{
    // FIRE-LIGHT-1: with the switch on, the light on the snow at the warm edge is the same for every fire size (fire.light_edge_level),
    // the range reaches past the edge, and the warm edge itself is left as it is. Off by default.
    public class FireLightTests
    {
        [TearDown] public void Reset() { FireLight.On = false; FireLight.S.edgeLevel = 0.05f; FireLight.S.rangeX = 1.3f; FireLight.S.maxIntensity = 60f; }

        [Test]
        public void OffByDefault() => Assert.That(FireLight.On, Is.False);

        [Test]
        public void TheSnowAtTheWarmEdgeGetsTheSameLightForEverySize()
        {
            var set = new WoodFireSettings();
            foreach (float kw in new[] { 1f, 2.5f, 8f, 18f, 40f })
            {
                float edge = WoodFire.WarmEdgeM(set, kw), h = 0.6f; var (r, i) = FireLight.Follow(edge, h);
                Assert.That(r, Is.GreaterThan(edge), $"{kw} kW: the light reaches past the edge");
                Assert.That(i * FireLight.FloorLight(edge, h, r), Is.EqualTo(FireLight.S.edgeLevel).Within(1e-4f), $"{kw} kW: the level at the edge");
                Assert.That(i * FireLight.FloorLight(edge + 0.3f, h, r), Is.LessThan(FireLight.S.edgeLevel), $"{kw} kW: darker past it");
            }
        }

        [Test]
        public void ABiggerFireLightsFurtherAndTheCapHolds()
        {
            var (r1, i1) = FireLight.Follow(3.8f, 0.5f); var (r2, i2) = FireLight.Follow(6.4f, 0.9f);
            Assert.That(r2, Is.GreaterThan(r1)); Assert.That(i2, Is.GreaterThan(i1));
            FireLight.S.maxIntensity = 1f; Assert.That(FireLight.Follow(6.4f, 0.9f).intensity, Is.EqualTo(1f));
        }
    }
}
