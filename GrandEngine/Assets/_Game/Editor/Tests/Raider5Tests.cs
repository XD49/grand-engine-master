using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using GrandEngine.Raider4Bench;

namespace GrandEngine.Tests
{
    // RAID-5b: Art's Raider5 model on the Raider4Rig walk, behind ring1_raider5 (ships 0).
    public class Raider5Tests
    {
        static GameObject Model5 => AssetDatabase.LoadAssetAtPath<GameObject>("Assets/_Game/Resources/Raider5/Raider5_model_v01.fbx");
        [SetUp] public void Up() { Knobs.Reload(); Raider4Pieces.Clear(); }
        [TearDown] public void Down() { Raider4Pieces.Clear(); Knobs.Reload(); }

        [Test]
        public void Knob0_IsTheRaider4AsBefore_Knob1_IsRaider5()
        {
            Assert.AreEqual(0, Knobs.GetI("ring1_raider5", -1), "ships 0");
            var h0 = new GameObject("h0"); var h1 = new GameObject("h1");
            try
            {
                var b0 = Raider4Body.Attach(h0);
                Assert.IsNull(b0.Rig.R5); Assert.AreEqual("Raider4", b0.Rig.name); Assert.AreEqual("Body", b0.Rig.body.name);
                Knobs.Set("ring1_raider5", 1f);
                var b1 = Raider4Body.Attach(h1);
                Assert.IsNotNull(b1.Rig.R5); Assert.AreEqual("Raider5", b1.Rig.name); Assert.IsNotNull(b1.Rig.R5.Ring, "the ring part");
            }
            finally { Object.DestroyImmediate(h0); Object.DestroyImmediate(h1); }
        }

        [Test]
        public void Raider5_MeasuredLegs_Walks_RingSpinsUpOnTheStab_DiesInParts()
        {
            var rig = Raider4Rig.Make(Model5, Vector3.zero);
            try
            {
                Assert.AreEqual(0.231f, rig.FL.L1, 0.04f, "upper leg as measured"); Assert.AreEqual(1.059f, rig.FL.L2, 0.04f, "lower leg as measured");
                float dt = 1f / 60f, slow = Knobs.Get("raider5_ring_slow_dps", 40f), fast = Knobs.Get("raider5_ring_fast_dps", 1440f);
                rig.Speed = 2f; for (int i = 0; i < 120; i++) rig.Step(dt);
                Assert.Greater(rig.Steps, 3, "it steps"); Assert.AreEqual(slow, rig.R5.Spin, 0.01f, "slow turn while walking");
                Assert.Greater(rig.Pos.z, 3.5f);
                rig.Speed = 0f; Assert.IsTrue(rig.Stab());
                float wu = Knobs.Get("raider4_stab_windup_s", 0.3f); for (float s = 0f; s < wu; s += dt) rig.Step(dt);
                Assert.Greater(rig.R5.Spin, fast * 0.9f, "spun up over the windup");
                for (int i = 0; i < 60 && rig.Stabbing; i++) rig.Step(dt);
                for (float s = 0f; s < Knobs.Get("raider5_ring_down_s", 0.8f) + 0.1f; s += dt) rig.Step(dt);
                Assert.AreEqual(slow, rig.R5.Spin, 0.01f, "spun down after");
                int n = rig.Die(); Assert.AreEqual(12, n, "body, head, ring mount, ring, 8 leg parts (the eye rides on the head)");
            }
            finally { Object.DestroyImmediate(rig.gameObject); }
        }
    }
}
