using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Fire.Tests
{
    // WARM-1 (Lead 12-14, the BURN-2 fault in the felt heat): a compact fire reads as designed; a long pole burning away from
    // the body no longer stretches the warm zone over him. PLAY-FIX 12-19: rewritten against the pool rule (WoodFire.warmPool).
    public class WarmNearestTests
    {
        const float Dt = 0.1f;
        static void Lit(WoodPiece p, int upTo = int.MaxValue) { for (int i = 0; i < p.S.Length && i < upTo; i++) { var s = p.S[i]; s.S = SegState.Burning; s.Heat = 1f; s.Charred = true; p.S[i] = s; } }
        static WoodFire Bundle()
        {
            var f = new WoodFire(new WoodFireSettings());
            for (int k = 0; k < 4; k++) { var d = Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward * 0.35f; var p = f.Make("log", 0.1f, -d + Vector3.up * (0.06f + 0.1f * k), d + Vector3.up * (0.06f + 0.1f * k)); f.Pieces.Add(p); Lit(p); }
            return f;
        }
        // the old reading: the group's kW at the distance to the edge of its circle
        static float Old(WoodFire f, Vector3 at)
        {
            float h = 0f; foreach (var g in f.Groups) { float d = Mathf.Max(0.5f, Vector3.Distance(at, g.At + Vector3.up * 0.3f) - g.Radius); h += f.Set.feltCPerKw / (d * d) * g.Kw; }
            return h;
        }

        // PLAY-FIX 12-19 (director): the felt warmth is the lit pool: strong and flat near the fire, nothing past its warm edge
        // (WoodFire.WarmEdgeM, which grows with the fire's kW). The two WARM-1 intents, rewritten against it.
        static Vector3 Flat(float x, float z) => new Vector3(x, 1.3f, z);
        static float Edge(WoodFire f) { float e = 0f; foreach (var g in f.Groups) e = Mathf.Max(e, f.WarmEdgeM(g)); return e; }
        static Vector3 Mid(WoodFire f) { Vector3 m = default; float k = 0f; foreach (var g in f.Groups) { m += g.At * g.Kw; k += g.Kw; } return k > 0f ? m / k : m; }

        [Test] public void ACompactFireReadsAsBefore()
        {
            var f = Bundle(); for (int k = 0; k < 5; k++) f.Step(Dt, Vector2.right, 0f);
            Assert.IsTrue(f.Set.warmPool, "the pool rule is on by default");
            float edge = Edge(f), near = f.FeltC(Flat(0.5f, 0f));
            Debug.Log($"POOL compact fire: edge {edge:0.00} m, felt at 0.5 m +{near:0.0} C, 1 m +{f.FeltC(Flat(1f, 0f)):0.0}, half edge +{f.FeltC(Flat(edge * 0.5f, 0f)):0.0}, 0.9 edge +{f.FeltC(Flat(edge * 0.9f, 0f)):0.0}, past the edge +{f.FeltC(Flat(edge + 0.3f, 0f)):0.0}");
            Assert.Greater(near, 15f, "a compact fire warms strongly close by");
            foreach (var at in new[] { Flat(1f, 0f), Flat(0f, -1f), Flat(-0.7f, 0.7f) })
                Assert.GreaterOrEqual(f.FeltC(at), near * 0.85f, "flat near the fire: about as warm at 1 m as at 0.5 m, any side");
            Assert.Greater(f.FeltC(Flat(edge * 0.5f, 0f)), near * 0.6f, "still warm half way to the edge");
            Assert.Less(f.FeltC(Flat(edge * 0.9f, 0f)), near * 0.5f, "it drops fast near the edge");
            foreach (var at in new[] { Flat(edge + 0.3f, 0f), Flat(0f, -(edge + 0.3f)), Flat(8f, 0f), Flat(15f, 0f) })
                Assert.AreEqual(0f, f.FeltC(at), 1e-3f, "nothing past the warm edge (the old rule still gave a degree at 15 m)");
        }

        [Test] public void ALongPoleBurningAwayNoLongerWarmsTheOtherSide()
        {
            var b = Bundle(); for (int k = 0; k < 5; k++) b.Step(Dt, Vector2.right, 0f);
            float bundleEdge = Edge(b);
            var f = Bundle(); var pole = f.Make("branch", 0.1f, new Vector3(0.3f, 0.05f, 0f), new Vector3(3.8f, 0.05f, 0f)); f.Pieces.Add(pole); Lit(pole, pole.S.Length / 2);
            for (int k = 0; k < 5; k++) f.Step(Dt, Vector2.right, 0f);
            var him = Flat(-(bundleEdge + 0.4f), 0f); float now = f.FeltC(him), old = Old(f, him);
            Debug.Log($"POOL bundle + pole burning away: bundle edge {bundleEdge:0.00} m, with the pole edge {Edge(f):0.00} m about {Mid(f)}; chest {-him.x:0.00} m out on the far side: felt +{now:0.0} C (circle rule +{old:0.0} C)");
            Assert.Less(now, Mathf.Max(1f, old * 0.3f), "the pole burning the other way does not stretch the warm zone over him");
            var atPole = Flat(2.2f, 0.8f); Assert.Greater(f.FeltC(atPole), now + 5f, "by the pole's flames it is warm");
        }
    }
}
