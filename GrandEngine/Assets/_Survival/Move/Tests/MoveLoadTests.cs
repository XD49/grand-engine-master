using GE.Survival.Core;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Move.Tests
{
    // MOVE-LOAD: the wind along the way you walk and the load you carry slow you; snow x wind x load with a floor of x0.12.
    public class MoveLoadTests
    {
        static WindLoadRules R() => new WindLoadRules();

        [Test] public void TheHeadwindCurveGoesThroughItsPointsSmoothlyAndOnlyDown()
        {
            var r = R();
            Assert.AreEqual(1f, MoveRules.WindShare(r, 0f), 1e-5f); Assert.AreEqual(1f, MoveRules.WindShare(r, 4.9f), 1e-5f);
            Assert.AreEqual(1f, MoveRules.WindShare(r, 5f), 1e-5f); Assert.AreEqual(0.9f, MoveRules.WindShare(r, 10f), 1e-5f);
            Assert.AreEqual(0.7f, MoveRules.WindShare(r, 15f), 1e-5f); Assert.AreEqual(0.45f, MoveRules.WindShare(r, 20f), 1e-5f);
            Assert.AreEqual(0.3f, MoveRules.WindShare(r, 25f), 1e-5f); Assert.AreEqual(0.3f, MoveRules.WindShare(r, 40f), 1e-5f);
            float prev = 1f, prevStep = 0f;
            for (float v = 0f; v <= 30f; v += 0.05f)
            {
                float s = MoveRules.WindShare(r, v);
                Assert.LessOrEqual(s, prev + 1e-5f, $"never faster into a stronger wind ({v:0.00} m/s)");
                Assert.Less(Mathf.Abs((prev - s) - prevStep), 0.01f, $"no kink at {v:0.00} m/s"); // smooth: the step changes little
                prevStep = prev - s; prev = s;
            }
        }

        [Test] public void ATailwindHelpsALittleAndNeverMore()
        {
            var r = R();
            Assert.AreEqual(1f, MoveRules.WindShare(r, -3f), 1e-5f);
            Assert.AreEqual(1.05f, MoveRules.WindShare(r, -15f), 1e-5f);
            for (float v = 0f; v <= 40f; v += 0.5f) Assert.LessOrEqual(MoveRules.WindShare(r, -v), 1.05f + 1e-5f);
        }

        [Test] public void OnlyThePartAlongTheWayCounts()
        {
            var r = R(); var wind = new Vector2(0f, -15f); // 15 m/s blowing toward -z
            Assert.AreEqual(0.7f, MoveRules.WindShare(r, MoveRules.Headwind(wind, Vector3.forward)), 1e-4f, "walking into it");
            Assert.AreEqual(1.05f, MoveRules.WindShare(r, MoveRules.Headwind(wind, Vector3.back)), 1e-4f, "walking with it");
            Assert.AreEqual(1f, MoveRules.WindShare(r, MoveRules.Headwind(wind, Vector3.right)), 1e-4f, "across it");
            float diag = MoveRules.Headwind(wind, new Vector3(1f, 0f, 1f)); Assert.AreEqual(15f * Mathf.Sqrt(0.5f), diag, 1e-3f, "at 45 deg: the part along");
        }

        [Test] public void TheLoadIsFreeToTenKgThenStraightLines()
        {
            var r = R();
            Assert.AreEqual(1f, MoveRules.LoadShare(r, 0f), 1e-5f); Assert.AreEqual(1f, MoveRules.LoadShare(r, 10f), 1e-5f);
            Assert.AreEqual(0.875f, MoveRules.LoadShare(r, 20f), 1e-5f); Assert.AreEqual(0.75f, MoveRules.LoadShare(r, 30f), 1e-5f);
            Assert.AreEqual(0.625f, MoveRules.LoadShare(r, 40f), 1e-5f); Assert.AreEqual(0.5f, MoveRules.LoadShare(r, 50f), 1e-5f);
            Assert.AreEqual(0.5f, MoveRules.LoadShare(r, 90f), 1e-5f);
        }

        [Test] public void TheFactorsMultiplyWithAFloor()
        {
            var r = R();
            Assert.AreEqual(0.84f * 0.7f * 0.9f, MoveRules.Combine(r, 0.84f, 0.7f, 0.9f), 1e-6f);
            Assert.AreEqual(0.12f, MoveRules.Combine(r, 0.5f, 0.3f, 0.5f), 1e-6f, "never under x0.12");
            Assert.AreEqual(0.1f, MoveRules.Combine(r, 0.1f, 1f, 1f), 1e-6f, "still air, no load: the snow's own share, even under the floor");
            Assert.AreEqual(0.1f, MoveRules.Combine(r, 0.1f, 0.3f, 1f), 1e-6f, "the floor never makes you faster than the snow alone");
        }

        // the walker on flat snow: no wind and no load give exactly the snow's speed; a 15 m/s headwind and 40 kg multiply in
        [Test] public void TheBodyWalksAtTheProduct()
        {
            var s = ScriptableObject.CreateInstance<MoveSettings>(); var go = new GameObject("moveload");
            try
            {
                int n = 41; var d = new GroundData(Vector2.zero, n, n, 0.5f);
                for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) d.SetGenerated(i, j, 0f, 0.3f, GroundKind.FrozenSoil);
                go.transform.position = new Vector3(10f, 0f, 10f);
                go.AddComponent<CharacterController>(); var w = go.AddComponent<Walker>(); w.Ground = d;
                var b = go.AddComponent<MoveBody>(); b.Settings = s; b.Spec = s.player; b.Data = d;
                float Top() { var st = new WalkStep(); b.Step(w, Vector3.forward, false, 0.02f, ref st); return st.Target.magnitude; }
                float still = Top(); float snow = b.SnowShare;
                Assert.Less(snow, 1f, "0.3 m of loose snow slows"); Assert.AreEqual(s.player.walkSpeed * s.climb.walkSpeedMul * snow, still, 1e-5f, "no wind, no load: the snow alone");
                Assert.AreEqual(1f, b.WindShare); Assert.AreEqual(1f, b.LoadShare); Assert.AreEqual(snow, b.SpeedShare, 1e-6f);
                w.Wind = new Vector2(0f, -15f); w.SetLoad(this, 40f);
                Assert.AreEqual(s.player.walkSpeed * s.climb.walkSpeedMul * snow * 0.7f * 0.625f, Top(), 1e-4f, "snow x headwind x load");
                StringAssert.Contains("wind x0.70", w.MoveNote); StringAssert.Contains("load x0.63", w.MoveNote);
                w.SetLoad(this, 0f); w.Wind = Vector2.zero; Assert.AreEqual(still, Top(), 1e-6f, "back to the old speed");
            }
            finally { Object.DestroyImmediate(go); Object.DestroyImmediate(s); }
        }

        [Test] public void NoRunningIntoAStrongHeadwindOrWithAHeavyLoad()
        {
            var s = ScriptableObject.CreateInstance<MoveSettings>(); var go = new GameObject("norun");
            try
            {
                int n = 41; var d = new GroundData(Vector2.zero, n, n, 0.5f);
                for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) d.SetGenerated(i, j, 0f, 0f, GroundKind.FrozenSoil);
                go.transform.position = new Vector3(10f, 0f, 10f);
                go.AddComponent<CharacterController>(); var w = go.AddComponent<Walker>(); w.Ground = d;
                var b = go.AddComponent<MoveBody>(); b.Settings = s; b.Spec = s.player; b.Data = d; b.ResetStamina();
                bool Runs() { var st = new WalkStep(); b.Step(w, Vector3.forward, true, 0.02f, ref st); return st.Sprinting; }
                Assert.IsTrue(Runs(), "bare ground, still air: you can run");
                w.Wind = new Vector2(0f, -17.5f); Assert.IsTrue(Runs(), "17.5 m/s headwind: still a run");
                w.Wind = new Vector2(0f, -18f); Assert.IsFalse(Runs(), "18 m/s headwind: walk only");
                w.Wind = new Vector2(0f, -17f); Assert.IsFalse(Runs(), "a gust drops to 17 m/s: still walk only (back on under 16)");
                w.Wind = new Vector2(0f, -15.9f); Assert.IsTrue(Runs(), "under 16 m/s: the run is back");
                w.Wind = new Vector2(0f, -17f); Assert.IsTrue(Runs(), "rising to 17 m/s: still a run (off only at 18)");
                w.Wind = new Vector2(0f, 18f); Assert.IsTrue(Runs(), "18 m/s behind you: run");
                w.Wind = Vector2.zero; w.SetLoad(this, 30f); Assert.IsTrue(Runs(), "30 kg: still a run");
                w.SetLoad(this, 31f); Assert.IsFalse(Runs(), "over 30 kg: walk only");
                w.SetLoad(this, 28f); Assert.IsFalse(Runs(), "down to 28 kg: still walk only (back on under 27)");
                w.SetLoad(this, 26.5f); Assert.IsTrue(Runs(), "under 27 kg: the run is back");
            }
            finally { Object.DestroyImmediate(go); Object.DestroyImmediate(s); }
        }
    }
}
