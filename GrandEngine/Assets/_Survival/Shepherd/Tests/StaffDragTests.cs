using System;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Shepherd.Tests
{
    // SHEPHERD-FIGHT-1: the staff's end stays on the land
    public class StaffDragTests
    {
        const float L = 6f, Hand = 3f, Dt = 1f / 60f;
        static float EndX(float t) => L / Mathf.Sqrt(1f + t * t); static float EndY(float t, float hand = Hand) => hand - EndX(t) * t;
        static float Under(Func<float, float> h, float t, float hand) { float worst = 9f; for (float x = 0.5f; x <= EndX(t); x += 0.02f) worst = Mathf.Min(worst, hand - x * t - h(x)); return worst; } // how near the shaft comes to the land, below 0 = through it

        [Test] public void OnLevelAndSlopedGroundItsEndLiesOnTheGround()
        {
            foreach (float k in new[] { 0f, 0.6f, -0.35f, 0.2f }) { var s = new StaffDrag(); float t = s.Rest((x, y) => -k * x, Hand, L, 0f); Assert.AreEqual(-k * EndX(t), EndY(t), 0.03f, "slope " + k); Assert.IsTrue(s.AtEnd); }
        }
        [Test] public void OverRoughGroundNeverThroughAndNeverAfloat()
        {
            for (float o = 0f; o < 8f; o += 0.1f) { float oo = o; Func<float, float> h = x => 0.5f * Mathf.Sin((x + oo) * 1.1f) + 0.2f * Mathf.Sin((x + oo) * 2.3f); var s = new StaffDrag(); float hand = Hand + h(0f), t = s.Rest((x, y) => h(x), hand, L, 0f), u = Under(h, t, hand); Assert.Greater(u, -0.06f, "through, " + o); Assert.Less(u, 0.05f, "afloat, " + o); }
        }
        [Test] public void DrawnUpOverAnEdgeOfOneMetre()
        {   // the hand walks on at 1 m over the land behind; the edge comes nearer to the end
            bool edge = false, top = false; for (float e = 0.6f; e < 7f; e += 0.1f) { float ee = e; Func<float, float> h = x => x < ee ? 1f : 0f; var s = new StaffDrag(); float t = s.Rest((x, y) => h(x), Hand + 1f, L, 0f); Assert.Greater(Under(h, t, Hand + 1f), -0.12f, "edge at " + e); if (!s.AtEnd) edge = true; if (e > 6f) { Assert.AreEqual(1f, EndY(t, Hand + 1f), 0.05f); top = true; } } Assert.IsTrue(edge, "it lay on the edge on its way"); Assert.IsTrue(top);
        }
        [Test] public void ComingOffAnEdgeItsEndNeverCutsTheCorner()
        {   // a floor 0.3 to 1.4 m high ends; the hand walks away from it
            foreach (float high in new[] { 0.3f, 0.6f, 1f, 1.4f }) { var s = new StaffDrag(); int landed = 0; for (float time = 0f; time < 9f; time += Dt) { float edge = 1.5f + 0.75f * time, hh = high; Func<float, float> h = x => x > edge ? hh : 0f; float t = s.Step(Dt, (x, y) => h(x), Hand, L, 0f, 0.35f); if (s.Landed > 0f && time > 1f) landed++; /* the first second it only comes down from where the test holds it */ if (time > 0.5f) Assert.Greater(Under(h, t, Hand), -0.1f, "through " + high + " at " + time); } Assert.LessOrEqual(landed, 1); }
        }
        [Test] public void OffAnEdgeItFallsAndLandsOnce()
        {
            var s = new StaffDrag(); int landed = 0; float most = 0f, was = 0f, t = 0f; for (float time = 0f; time < 9f; time += Dt) { float edge = 1.5f + 0f + 0.75f * time; /* it has come down and walks away from the edge behind it */ t = s.Step(Dt, (x, y) => x > edge ? 1f : 0f, Hand, L, 0f, 0.35f); float y1 = EndY(t); if (s.Landed > 0f) { landed++; most = s.Landed; } if (time > 0.1f) Assert.Less(was - y1, 0.15f, "it drops, it does not jump"); was = y1; } Assert.AreEqual(1, landed); Assert.Greater(most, 1f); Assert.AreEqual(0f, EndY(t), 0.03f);
        }
    }
}
