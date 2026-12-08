using GrandEngine.MasterBody;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace GrandEngine.Tests
{
    // CHAR-1: the Master body — a valid human avatar, the gait blend by speed, the chest turning to the aim point.
    public class MasterTests
    {
        static MasterKit Kit() => AssetDatabase.LoadAssetAtPath<MasterKit>(MasterBenchTools.KitPath);

        [Test]
        public void AvatarIsValidAndHuman()
        {
            var kit = Kit(); Assert.NotNull(kit, "MasterKit asset"); Assert.NotNull(kit.model);
            var av = kit.model.GetComponent<Animator>().avatar;
            Assert.IsTrue(av && av.isValid && av.isHuman, "avatar valid + human");
            foreach (var c in new[] { kit.idle, kit.walk, kit.run, kit.fire, kit.hit, kit.fall, kit.dig, kit.chop, kit.lift }) Assert.NotNull(c);
        }

        [Test]
        public void BlendPicksIdleWalkRun()
        {
            var w = new float[3];
            MasterBody.MasterBody.Blend(0f, w); Assert.AreEqual(1f, w[0], 1e-4f, "idle at 0");
            MasterBody.MasterBody.Blend(Knobs.Get("master_walk_v", 1.6f), w); Assert.AreEqual(1f, w[1], 1e-4f, "walk at walk_v");
            MasterBody.MasterBody.Blend(Knobs.Get("master_run_v", 6f), w); Assert.AreEqual(1f, w[2], 1e-4f, "run at run_v");
            Assert.AreEqual(1.6f, Knobs.Get("master_walk_v", 0f), 1e-4f); Assert.AreEqual(4.5f, Knobs.Get("master_run_v", 0f), 1e-4f); // 12-09 Lead: 6 -> 4.5 (the ring 1 move plays the full run)
        }

        [Test]
        public void AimTurnsChestToTarget()
        {
            var host = new GameObject("Master test");
            try
            {
                var b = MasterBody.MasterBody.Attach(host, Kit());
                foreach (float side in new[] { -35f, 35f })
                {
                    b.AimPoint = host.transform.position + Quaternion.Euler(0f, side, 0f) * Vector3.forward * 20f + Vector3.up * 1.4f;
                    for (int i = 0; i < 60; i++) { b.SetMove(0f, 0f, true); b.Tick(1f / 30f); }
                    var to = b.AimPoint - host.transform.position; to.y = 0f;
                    float err = Vector3.Angle(b.ChestFacing, to);
                    Assert.Less(err, 12f, $"chest within 12 deg of the aim point at {side} deg (off {err:0.0}, chest at {Vector3.SignedAngle(Vector3.forward, b.ChestFacing, Vector3.up):0.0}, aim {b.Aim:0.00})");
                }
            }
            finally { Object.DestroyImmediate(host); }
        }

        // CAM-1: the two framings against the Lead's table (16:9), the run's small pull-back, and the wall check
        [Test]
        public void Camera_FramesMovingAndAiming_AndPullsInFrontOfAWall()
        {
            var go = new GameObject("Master bench test"); var cg = new GameObject("cam"); GameObject wall = null;
            try
            {
                var b = go.AddComponent<MasterBody.MasterBench>(); b.kit = Kit(); b.cam = cg.AddComponent<Camera>(); b.Build();
                void Run(float s, Vector2 mv, bool run, bool aim) { for (float t = 0f; t < s; t += 1f / 30f) b.Step(1f / 30f, mv, run, aim, 0f); }
                Run(2f, Vector2.up, false, false); var m = MasterBody.MasterBenchTools.Measure(b, out _);
                Assert.GreaterOrEqual(m.x, 0.55f, "moving: the whole body is at least 55% of the screen height"); Assert.LessOrEqual(m.z + m.x, 1f, "moving: feet inside the bottom edge");
                Assert.That(m.y, Is.InRange(0.40f, 0.46f), "moving: centre x near 0.42, never further left than 0.40"); Assert.That(m.w, Is.InRange(0.32f, 0.38f), "moving: horizon");
                float back = (b.cam.transform.position - b.Host.position).magnitude, fov = b.cam.fieldOfView;
                Run(2.5f, Vector2.up, true, false);
                Assert.LessOrEqual((b.cam.transform.position - b.Host.position).magnitude, back * 1.1f + 0.01f, "run: at most 10% further back");
                Assert.That(b.cam.fieldOfView - fov, Is.InRange(1f, 5.01f), "run: the view opens by at most 5 deg");
                b.Build(); Run(1.5f, Vector2.zero, false, true); m = MasterBody.MasterBenchTools.Measure(b, out float clear);
                Assert.That(m.y, Is.InRange(0.34f, 0.44f), "aiming: centre x not further left than 0.34 (CAM-2)"); Assert.That(m.z, Is.InRange(0.42f, 0.52f), "aiming: head top between 0.42 and 0.52 (CAM-2)");
                Assert.Less((b.Body.Hand(true) - (b.Body.Gun.position + b.Body.GunDir * b.Body.Fore)).magnitude, 0.01f, "aiming: the left hand is on its hold (CAM-2: the hold slides back to where the arm reaches)");
                Assert.Greater(clear, 0.01f, "aiming: the character does not cover the crosshair");
                wall = GameObject.CreatePrimitive(PrimitiveType.Cube); wall.transform.localScale = new Vector3(6f, 6f, 0.5f);
                wall.transform.position = b.Host.position - b.Host.forward * 0.9f; Physics.SyncTransforms(); b.Follow();
                Assert.Less(Vector3.Dot(b.Host.position - b.cam.transform.position, b.Host.forward), 0.65f + 0.01f, "the camera stays in front of the wall behind him");
            }
            finally { Object.DestroyImmediate(go); Object.DestroyImmediate(cg); if (wall) Object.DestroyImmediate(wall); foreach (var n in new[] { "Master", "Bench ground" }) { var o = GameObject.Find(n); if (o) Object.DestroyImmediate(o); } }
        }
    }
}
