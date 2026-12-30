using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.FireScene.Tests
{
    // FIRE-LIGHT-1: with the switch on, the snow at the warm edge gets fire.light_edge_seen of light (the least he sees on the night
    // snow) for every fire size and less past it, unless that would make the snow at 0.5, 1 or 2 m brighter than fire.light_near_most
    // of today's (that comes first); the warm edge itself is left as it is. Off by default.
    public class FireLightTests
    {
        [TearDown] public void Reset() { FireLight.On = false; var s = FireLight.S; s.edgeLight = 0.048f; s.rangeX = 1.3f; s.farHeightX = 0.5f; s.nearMost = 0.6f; s.maxIntensity = 60f; }
        // today's lamp as FireView lights a fire: range and height over a spread of piles and flames (the last two: a wood fire's, small and big)
        static readonly (float r0, float h0)[] Today = { (2.2f, 0.15f), (3f, 0.3f), (4.5f, 0.5f), (6f, 0.9f), (6.5f, 0.9f), (15.3f, 0.9f) };
        static readonly float[] Kw = { 1f, 2.5f, 4.7f, 8f, 18f, 26f, 40f };
        static float I0(float kw) => 4.4f * Mathf.Sqrt(kw);   // about FireView's intensity for a wood fire (26 kW: 22.4 on the card)
        static float NearRatio(FireLight.Plan p, float i0, float r0, float h0)
        {
            float most = 0f; foreach (var d in FireLight.NearAt) most = Mathf.Max(most, FireLight.Total(p, p.near * i0, r0, h0, d) / (FireLight.S.nearMost * i0 * FireLight.FloorLight(d, h0, r0)));
            return most;
        }

        [Test]
        public void OffByDefault() => Assert.That(FireLight.On, Is.False);

        [Test]
        public void NearTheFireNeverBrighterThanTodayAtHalfOneAndTwoMetres()
        {
            var set = new WoodFireSettings();
            foreach (float kw in Kw)
                foreach (var (r0, h0) in Today)
                {
                    float edge = WoodFire.WarmEdgeM(set, kw), i0 = I0(kw); var p = FireLight.For(i0, r0, h0, edge);
                    Assert.That(NearRatio(p, i0, r0, h0), Is.LessThanOrEqualTo(1.0001f), $"{kw} kW, lamp {r0} m / {h0} m up");
                }
        }

        [Test]
        public void TheWarmEdgeGetsTheSeenLightAndLessPastIt()
        {
            var set = new WoodFireSettings(); float T = FireLight.S.edgeLight;
            foreach (float kw in Kw)
                foreach (var (r0, h0) in Today)
                {
                    float edge = WoodFire.WarmEdgeM(set, kw), i0 = I0(kw); var p = FireLight.For(i0, r0, h0, edge);
                    float atE = FireLight.Total(p, p.near * i0, r0, h0, edge);
                    Assert.That(atE, Is.LessThanOrEqualTo(T * 1.001f), $"{kw} kW, lamp {r0} / {h0}: no more than the seen light at the edge");
                    if (NearRatio(p, i0, r0, h0) < 0.999f && p.near > 0.021f)
                        Assert.That(atE, Is.EqualTo(T).Within(T * 0.01f), $"{kw} kW, lamp {r0} / {h0}: the seen light at the edge");
                    Assert.That(FireLight.Total(p, p.near * i0, r0, h0, edge + 0.3f), Is.LessThan(T), $"{kw} kW, lamp {r0} / {h0}: unseen 0.3 m past the edge");
                }
        }

        [Test]
        public void ABigFiresLowLampIsTurnedDownSoItEndsAtTheEdge()
        {   // today the big wood fire's light was seen 1 m past its warm edge (card, 12-30)
            float edge = WoodFire.WarmEdgeM(new WoodFireSettings(), 26.1f);
            Assert.That(22.43f * FireLight.FloorLight(edge, 0.9f, 15.3f), Is.GreaterThan(FireLight.S.edgeLight), "today: more than the seen light at the edge");
            Assert.That(FireLight.For(22.43f, 15.3f, 0.9f, edge).near, Is.LessThan(1f));
        }

        [Test]
        public void LessNearMostIsNeverBrighterNear()
        {
            FireLight.S.nearMost = 0.4f; var p = FireLight.For(5.43f, 6.5f, 0.9f, 4f);
            Assert.That(NearRatio(p, 5.43f, 6.5f, 0.9f), Is.LessThanOrEqualTo(1.0001f));
        }
    }
}
