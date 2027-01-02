using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Shepherd.Tests
{
    // SHEPHERD-FIGHT-1: how the Shepherd gets over the land
    public class ShepherdWalkTests
    {
        const float Dt = 0.05f;
        sealed class Land : IWalkLand
        {
            public Func<float, float, float> H = (x, z) => 0f; public Func<float, float, bool> Wet = (x, z) => false; public readonly List<Vector3> Posts = new List<Vector3>(); /* y = radius */ public float S = 1f;
            public float Ground(Vector3 at, float over) => H(at.x, at.z);
            public float Bare(Vector3 at) => H(at.x, at.z);
            public bool Room(Vector3 f, float r, float lo, float hi) { foreach (var p in Posts) if (new Vector2(p.x - f.x, p.z - f.z).magnitude < r + p.y) return false; return true; }
            public bool Closed(Vector3 a) => Wet(a.x, a.z); public float Share(Vector3 a, Vector3 d) => S;
        }
        static float Yaw(Vector3 d) => Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
        // walks it to the end; `steepest` = the highest it rose in one step of the net it was asked to keep to
        static Vector3 Run(ShepherdWalk w, Vector3 at, float s, out float t, Action<Vector3> each = null)
        {
            float yaw = Yaw(w.Heading); for (t = 0f; t < s; t += Dt) { w.Begin(); yaw = Mathf.MoveTowardsAngle(yaw, Yaw(w.Heading), 90f * Dt); at = w.Step(Dt, at, 1.2f, yaw); each?.Invoke(at); if (w.Held || w.Points.Count > 0 && (w.Points[w.Points.Count - 1] - at).magnitude < 0.3f) break; } return at;
        }

        [Test] public void AStepOfOneMetreUpAndDown()
        {
            var l = new Land { H = (x, z) => z > 5f && z < 12f ? 1f : 0f }; var w = new ShepherdWalk(new ShepherdNumbers { clipSpeed = 1f, walkMs = 1.2f }, l); Assert.IsTrue(w.Plan(Vector3.zero, new Vector3(0f, 0f, 17f))); float high = 0f; var end = Run(w, Vector3.zero, 60f, out float t, p => high = Mathf.Max(high, p.y));
            Assert.Less((end - new Vector3(0f, 0f, 17f)).magnitude, 0.5f); Assert.Greater(high, 0.95f); Assert.Greater(t, 17f / 1.2f); Assert.AreEqual(0, w.Helds);
        }
        [Test] public void AStepTooHighIsNotItsWay()
        {
            var l = new Land { H = (x, z) => z > 5f ? 1.5f : 0f }; var w = new ShepherdWalk(new ShepherdNumbers { clipSpeed = 1f, walkMs = 1.2f }, l); Assert.IsFalse(w.Plan(Vector3.zero, new Vector3(0f, 0f, 12f)));
            l.H = (x, z) => z > 5f ? -1.5f : 0f; Assert.IsFalse(w.Plan(Vector3.zero, new Vector3(0f, 0f, 12f)), "nor down");
        }
        [Test] public void RoundACliffThatEnds()
        {
            var l = new Land { H = (x, z) => z > 5f && x < 8f ? 6f : z > 5f ? 6f * Mathf.Clamp01((z - 5f) / 14f) : 0f }; var w = new ShepherdWalk(new ShepherdNumbers { clipSpeed = 1f, walkMs = 1.2f }, l); Assert.IsTrue(w.Plan(Vector3.zero, new Vector3(3f, 0f, 24f)), "up the easy side"); float x1 = 0f; var end = Run(w, Vector3.zero, 90f, out _, p => x1 = Mathf.Max(x1, p.x));
            Assert.Greater(x1, 8f); Assert.AreEqual(6f, end.y, 0.2f);
        }
        [Test] public void ALongSlopeIsWalkedToItsLimitAndNoSteeper()
        {
            foreach (var (deg, can) in new[] { (30f, true), (42f, false) }) { float k = Mathf.Tan(deg * Mathf.Deg2Rad); var l = new Land { H = (x, z) => Mathf.Max(0f, z - 3f) * k }; Assert.AreEqual(can, new ShepherdWalk(new ShepherdNumbers { clipSpeed = 1f, walkMs = 1.2f }, l).Plan(Vector3.zero, new Vector3(0f, 0f, 20f)), deg + " degrees"); }
        }
        [Test] public void BetweenTrunksNeverThroughOne()
        {
            var l = new Land(); var r = new System.Random(3); for (int i = 0; i < 60; i++) { var p = new Vector3((float)r.NextDouble() * 30f - 15f, 0.25f, (float)r.NextDouble() * 24f + 2f); if (new Vector2(p.x, p.z - 30f).magnitude > 3f) l.Posts.Add(p); } var n = new ShepherdNumbers { clipSpeed = 1f, walkMs = 1.2f }; var w = new ShepherdWalk(n, l); Assert.IsTrue(w.Plan(Vector3.zero, new Vector3(0f, 0f, 30f))); float near = 99f;
            var end = Run(w, Vector3.zero, 120f, out _, p => { foreach (var q in l.Posts) near = Mathf.Min(near, new Vector2(p.x - q.x, p.z - q.z).magnitude - q.y); }); Assert.Less((end - new Vector3(0f, 0f, 30f)).magnitude, 0.5f); Assert.Greater(near, 0.55f);
        }
        [Test] public void RoundWater()
        {
            var l = new Land { Wet = (x, z) => z > 6f && z < 10f && x < 9f }; var w = new ShepherdWalk(new ShepherdNumbers { clipSpeed = 1f, walkMs = 1.2f }, l); Assert.IsTrue(w.Plan(Vector3.zero, new Vector3(0f, 0f, 16f))); bool wet = false; Run(w, Vector3.zero, 90f, out _, p => wet |= l.Wet(p.x, p.z)); Assert.IsFalse(wet);
        }
        [Test] public void AWallBuiltInItsWayItGoesRoundThenGivesUpWhenShutIn()
        {
            var l = new Land(); var w = new ShepherdWalk(new ShepherdNumbers { clipSpeed = 1f, walkMs = 1.2f }, l); Assert.IsTrue(w.Plan(Vector3.zero, new Vector3(0f, 0f, 20f))); var at = Run(w, Vector3.zero, 3f, out _); for (int i = -6; i <= 6; i++) l.Posts.Add(new Vector3(i * 0.5f, 0.3f, 10f)); at = Run(w, at, 60f, out _); Assert.Greater(w.Again, 0); Assert.AreEqual(20f, at.z, 0.5f);
            Assert.IsTrue(w.Plan(at, Vector3.zero)); at = Run(w, at, 3f, out _); for (int a = 0; a < 40; a++) l.Posts.Add(at + new Vector3(Mathf.Sin(a * 0.157f) * 4f, 0.5f, Mathf.Cos(a * 0.157f) * 4f)); at = Run(w, at, 60f, out float t); Assert.IsTrue(w.Held); Assert.Less(t, 15f, "it does not walk on the spot");
        }
        [Test] public void WindOrSnowThatHoldsItFastEndsTheWalk() { var l = new Land { S = 0f }; var w = new ShepherdWalk(new ShepherdNumbers { clipSpeed = 1f, walkMs = 1.2f }, l); Assert.IsTrue(w.Plan(Vector3.zero, new Vector3(0f, 0f, 20f))); int again = 0; for (int i = 0; i < 400 && !w.Held; i++) { w.Begin(); w.Step(Dt, Vector3.zero, 1.2f, 0f); again = w.Again; } Assert.Greater(again, 0); }
        [Test] public void TheSameLandGivesTheSameWay()
        {
            Func<float, float, float> h = (x, z) => Mathf.Sin(x * 0.5f) * 0.8f + Mathf.Cos(z * 0.4f) * 0.8f; var a = new ShepherdWalk(new ShepherdNumbers { clipSpeed = 1f, walkMs = 1.2f }, new Land { H = h }); var b = new ShepherdWalk(new ShepherdNumbers { clipSpeed = 1f, walkMs = 1.2f }, new Land { H = h }); var s = new Vector3(0f, h(0f, 0f), 0f); Assert.IsTrue(a.Plan(s, new Vector3(14f, 0f, 22f))); b.Plan(s, new Vector3(14f, 0f, 22f)); CollectionAssert.AreEqual(a.Points, b.Points);
        }
        [Test] public void ItTurnsBeforeItWalks() { var w = new ShepherdWalk(new ShepherdNumbers { clipSpeed = 1f, walkMs = 1.2f }, new Land()); w.Plan(Vector3.zero, new Vector3(0f, 0f, 20f)); Assert.AreEqual(0f, w.Step(Dt, Vector3.zero, 1.2f, 120f).magnitude, 1e-4f); }
        [Test] public void NightSnowfallAndForestShortenItsSight()
        {
            var r = new SightRows { DayM = 35f, NightM = 18f, ForestDayM = 20f, ForestNightM = 10f, FogShare = 0.6f }; Assert.AreEqual(35f, r.Range(false, 0.2f, false)); Assert.AreEqual(18f, r.Range(true, 0f, false)); Assert.AreEqual(18f, r.Range(false, 0.7f, false)); Assert.AreEqual(20f, r.Range(false, 0f, true)); Assert.AreEqual(10f, r.Range(true, 0f, true));
        }
    }
}
