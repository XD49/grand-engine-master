using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.FireScene.Tests
{
    // FIRE-LIGHT-1: with the switch on, the snow at the warm edge gets fire.light_edge_share of the light at 1 m for every fire size
    // (the seen end follows the warmth), the snow at 0.5, 1 and 2 m never more than fire.light_near_most of today's, and the warm edge
    // itself is left as it is. Off by default.
    public class FireLightTests
    {
        [TearDown] public void Reset() { FireLight.On = false; var s = FireLight.S; s.edgeShare = 0.05f; s.rangeX = 1.3f; s.farHeightX = 0.5f; s.nearMost = 0.7f; s.maxIntensity = 60f; }
        // today's lamp as FireView lights a flaming fire: range and height over a spread of piles and flames
        static readonly (float r0, float h0)[] Today = { (2.2f, 0.15f), (3f, 0.3f), (4.5f, 0.5f), (6f, 0.9f) };

        [Test]
        public void OffByDefault() => Assert.That(FireLight.On, Is.False);

        [Test]
        public void NearTheFireNeverBrighterThanTodayAtHalfOneAndTwoMetres()
        {
            var set = new WoodFireSettings();
            foreach (float kw in new[] { 1f, 2.5f, 8f, 18f, 40f })
                foreach (var (r0, h0) in Today)
                {
                    float edge = WoodFire.WarmEdgeM(set, kw); var p = FireLight.For(r0, h0, edge);
                    foreach (var d in FireLight.NearAt)
                    {
                        float today = FireLight.FloorLight(d, h0, r0), on = FireLight.Total(p, p.near, r0, h0, d);
                        Assert.That(on, Is.LessThanOrEqualTo(FireLight.S.nearMost * today * 1.0001f + 1e-7f), $"{kw} kW, lamp {r0} m / {h0} m up: at {d} m");
                    }
                }
        }

        [Test]
        public void TheWarmEdgeGetsTheSameShareOfTheLightAtOneMetreForEverySize()
        {
            var set = new WoodFireSettings();
            foreach (float kw in new[] { 1f, 2.5f, 8f, 18f, 40f })
                foreach (var (r0, h0) in Today)
                {
                    float edge = WoodFire.WarmEdgeM(set, kw); var p = FireLight.For(r0, h0, edge);
                    float at1 = FireLight.Total(p, 1f, r0, h0, 1f), atE = FireLight.Total(p, 1f, r0, h0, edge);
                    if (FireLight.FloorLight(edge, h0, r0) < FireLight.S.edgeShare * FireLight.FloorLight(1f, h0, r0))
                        Assert.That(atE / at1, Is.EqualTo(FireLight.S.edgeShare).Within(1e-3f), $"{kw} kW, lamp {r0} / {h0}: the share at the edge");
                    Assert.That(FireLight.Total(p, 1f, r0, h0, edge + 0.5f), Is.LessThan(atE), $"{kw} kW: darker past the edge");
                    Assert.That(p.farRange, Is.GreaterThan(edge), $"{kw} kW: the far light reaches past the edge");
                }
        }

        [Test]
        public void TodaysLowLampAloneEndsShortOfTheEdge()
        {   // why the far light: today's lamp's light at the warm edge is under the share at 1 m for a big fire, however strong it is
            float edge = WoodFire.WarmEdgeM(new WoodFireSettings(), 18f);
            Assert.That(FireLight.FloorLight(edge, 0.5f, 4.5f), Is.LessThan(FireLight.S.edgeShare * FireLight.FloorLight(1f, 0.5f, 4.5f)));
        }

        [Test]
        public void LessNearMostIsDimmerNear()
        {
            var a = FireLight.For(3f, 0.3f, 5f); FireLight.S.nearMost = 0.4f; var b = FireLight.For(3f, 0.3f, 5f);
            Assert.That(b.near, Is.LessThan(a.near)); Assert.That(b.farPerNear, Is.EqualTo(a.farPerNear).Within(1e-6f), "the far light keeps its share of the near one");
        }
    }
}
