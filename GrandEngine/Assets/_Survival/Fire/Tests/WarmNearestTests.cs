using GE.Survival.Fire;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Fire.Tests
{
    // WARM-1 (Lead 12-14, the BURN-2 fault in the felt heat): the felt fire heat is measured from the group's nearest flaming
    // segment, not from the edge of its circle. A compact fire reads as before; a long pole burning away from the body no longer
    // stretches the circle over him.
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

        [Test] public void ACompactFireReadsAsBefore()
        {
            var f = Bundle(); for (int k = 0; k < 5; k++) f.Step(Dt, Vector2.right, 0f);
            foreach (var at in new[] { new Vector3(1.5f, 1.3f, 0f), new Vector3(0f, 1.3f, -2f), new Vector3(-1f, 1.3f, 0.5f) })
            {
                float now = f.FeltC(at), old = Old(f, at);
                Debug.Log($"WARM1 compact fire, chest at {at}: felt +{now:0.0} C (circle rule +{old:0.0} C)");
                Assert.AreEqual(old, now, old * 0.3f + 0.5f, "a compact fire: within 30 % of the old reading");
            }
        }

        [Test] public void ALongPoleBurningAwayNoLongerWarmsTheOtherSide()
        {
            var f = Bundle(); var pole = f.Make("branch", 0.1f, new Vector3(0.3f, 0.05f, 0f), new Vector3(3.8f, 0.05f, 0f)); f.Pieces.Add(pole); Lit(pole, pole.S.Length / 2);
            for (int k = 0; k < 5; k++) f.Step(Dt, Vector2.right, 0f);
            var him = new Vector3(-2f, 1.3f, 0f); float now = f.FeltC(him), old = Old(f, him), radius = 0f; foreach (var g in f.Groups) radius = Mathf.Max(radius, g.Radius);
            Debug.Log($"WARM1 bundle + pole burning away, chest 2 m from the centre on the far side: felt +{now:0.0} C (circle rule +{old:0.0} C, circle {radius:0.00} m)");
            Assert.Less(now, old * 0.7f, "measured from the nearest flame, not the stretched circle");
            var atTip = new Vector3(2.2f, 1.3f, 0.8f); Assert.Greater(f.FeltC(atTip), f.FeltC(him), "by the pole's flames it is warmer");
        }

        // ONE-WORLD-1: a window shift moves the flame capsules with the fire, so the felt heat at the same place on the fire is unchanged
        [Test] public void AShiftMovesTheWarmthWithTheFire()
        {
            var f = Bundle(); var pole = f.Make("branch", 0.1f, new Vector3(0.3f, 0.05f, 0f), new Vector3(3.8f, 0.05f, 0f)); f.Pieces.Add(pole); Lit(pole, pole.S.Length / 2);
            for (int k = 0; k < 5; k++) f.Step(Dt, Vector2.right, 0f);
            var him = new Vector3(2.2f, 1.3f, 0.8f); float before = f.FeltC(him); var d = new Vector3(-32f, 0f, 64f);
            f.Shift(d); Assert.AreEqual(before, f.FeltC(him + d), 1e-3f, "the same heat at the same place on the moved fire");
        }
    }
}
