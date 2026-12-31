using System;
using GE.Survival.Core;
using GE.Survival.Swarm;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Move.Tests
{
    // UPHILL-HALF (the director 12-31: "walking up hill ... about half less" speed lost)
    public sealed class UphillTests
    {
        static MoveSettings S(float share) { var s = UnityEngine.Object.Instantiate(UnityEditor.AssetDatabase.LoadAssetAtPath<MoveSettings>("Assets/_Survival/Move/Settings/MoveSettings.asset")); s.slope.uphillLossShare = share; return s; }
        // the rule as it stood on b32fa0690
        static float Was(SlopeRules s, MoverSpec m, float deg)
        {
            if (deg < 0f) return 1f + s.downBonus * Mathf.Clamp01(-deg / 6f);
            float g = Mathf.Tan(Mathf.Clamp(deg, -80f, 80f) * Mathf.Deg2Rad), tob = Mathf.Exp(-s.toblerK * Mathf.Abs(g + 0.05f)) / Mathf.Exp(-s.toblerK * 0.05f), sp = Mathf.Min(1f, Mathf.Pow(Mathf.Min(1f, tob), m.slopeLossMul));
            return deg >= m.refuseUpDeg ? 0f : deg >= s.scrambleFromDeg ? Mathf.Min(sp, s.scrambleSpeed) : sp;
        }

        [Test] public void OneIsExactlyTheOldRule()
        {
            var s = S(1f); foreach (var m in new[] { s.player, s.box, s.sledge }) for (float d = -40f; d <= 60f; d += 0.25f) { MoveRules.Slope(s.slope, m, d, out float v, out _, out _, out _); Assert.That(v, Is.EqualTo(Was(s.slope, m, d)).Within(1e-6f), $"{m.name} at {d} deg"); }
        }

        [Test] public void HalfTheLossAndNothingElse()
        {
            var a = S(1f); var b = S(0.5f); var p = b.player; float k = b.slope.walkCapDeg / p.refuseUpDeg;
            foreach (float real in new[] { 10f, 20f, 30f })
            {
                MoveRules.Slope(a.slope, a.player, real / k, out float was, out _, out _, out _); MoveRules.Slope(b.slope, p, real / k, out float now, out _, out _, out _);
                Debug.Log($"UPHILL-HALF {real:0} deg on the ground: he keeps {was:0.000} before, {now:0.000} after"); Assert.That(1f - now, Is.EqualTo((1f - was) * 0.5f).Within(1e-5f));
            }
            for (float d = -40f; d <= 60f; d += 0.25f)
            {
                MoveRules.Slope(a.slope, a.player, d, out float v0, out float e0, out bool r0, out bool s0); MoveRules.Slope(b.slope, p, d, out float v1, out float e1, out bool r1, out bool s1);
                Assert.AreEqual(e0, e1, $"effort at {d}"); Assert.AreEqual(r0, r1, $"refused at {d}"); Assert.AreEqual(s0, s1, $"scramble at {d}");
                if (d <= 0f || r0 || s0) Assert.AreEqual(v0, v1, $"downhill, a scramble and the refuse as before, {d}");
            }
        }

        sealed class Host : IGroundHost
        {
            public bool Ready => true; public GroundData Ground => null; public GroundChunks Chunks => null; public Walker Player { get; set; } public FollowCamera Camera => null; public Vector3 StartPoint => default; public LookSettings Look => null; public Material GroundMaterial => null;
            public event Action WindowMoved { add { } remove { } }
        }

        // enemy.slope_slow_share is a share of HIS uphill slowing: the machines ask the same rule, so they lose half as much too
        [Test] public void TheMachinesLoseHalfAsMuchToo()
        {
            var go = new GameObject("uphill test"); try
            {
                var w = go.AddComponent<Walker>(); var mb = go.AddComponent<MoveBody>(); var g = new SwarmGround(new Host { Player = w });
                float At(float share, float deg, float slope) { mb.Settings = S(share); mb.Spec = mb.Settings.player; return g.Uphill(Mathf.Tan(deg * Mathf.Deg2Rad), 1f, new GroundFeet { SlopeShare = slope }); }
                foreach (float d in new[] { 10f, 20f, 30f })
                {
                    float was = At(1f, d, 1f), now = At(0.5f, d, 1f); Debug.Log($"UPHILL-HALF machine at {d:0} deg: keeps {was:0.000} before, {now:0.000} after");
                    Assert.That(1f - now, Is.EqualTo((1f - was) * 0.5f).Within(1e-4f)); Assert.That(1f - At(0.5f, d, 0.4f), Is.EqualTo((1f - now) * 0.4f).Within(1e-4f), "its own share of that"); Assert.AreEqual(1f, At(0.5f, d, 0f));
                }
                Assert.AreEqual(At(1f, 38f, 1f), At(0.5f, 38f, 1f), "over 35 deg, his scramble: as before");
            }
            finally { UnityEngine.Object.DestroyImmediate(go); }
        }
    }
}
