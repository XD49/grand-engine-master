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
            Assert.AreEqual(1.6f, Knobs.Get("master_walk_v", 0f), 1e-4f); Assert.AreEqual(6f, Knobs.Get("master_run_v", 0f), 1e-4f);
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
    }
}
