using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Hold.Tests
{
    public sealed class HoldTests
    {
        [Test]
        public void RadiusFromMassAndLength()
        {
            // a 1 m, 15 kg log of 500 kg/m3 wood: 0.03 m3 -> radius ~9.8 cm
            Assert.AreEqual(0.0977f, HoldPiece.RadiusFor(1f, 15f, 500f), 0.001f);
            // a 4 m, 120 kg trunk -> ~13.8 cm
            Assert.AreEqual(0.138f, HoldPiece.RadiusFor(4f, 120f, 500f), 0.001f);
        }

        [Test]
        public void PullIsCappedAndPointsToTheHand()
        {
            var f = PhysicsHold.Pull(new Vector3(0f, 0f, 2f), Vector3.zero, 120f, 2.2f, 0.9f, 700f);
            Assert.AreEqual(700f, f.magnitude, 0.01f);
            Assert.Greater(f.z, 0f);
            // a light piece near the hand is pulled gently, below the cap
            var g = PhysicsHold.Pull(new Vector3(0.05f, 0f, 0f), Vector3.zero, 0.5f, 2.2f, 0.9f, 700f);
            Assert.Less(g.magnitude, 10f);
        }

        [Test]
        public void TrunkCanBeLiftedByItsEndOnly()
        {
            // the hands' cap lies between half a trunk's weight (one end on the ground) and its whole weight
            var s = new HoldSettings(); float w = 120f * 9.81f;
            Assert.Greater(s.maxPullN, w * 0.5f);
            Assert.Less(s.maxPullN, w);
        }
    
        [Test]
        public void LevelTipsBackAndIsCapped()
        {
            // a piece hanging straight down gets the capped twist; a level one gets none
            var up = PhysicsHold.Level(Vector3.down, Vector3.zero, 2f, 1.5f, 0.9f, 60f);
            Assert.AreEqual(60f, up.magnitude, 0.01f);
            var lvl = PhysicsHold.Level(Vector3.right, Vector3.zero, 2f, 1.5f, 0.9f, 60f);
            Assert.Less(lvl.magnitude, 1e-3f);
            // tipped 30 deg nose-down along x: the twist turns it back up (about +z here)
            var tip = new Vector3(Mathf.Cos(0.5236f), -Mathf.Sin(0.5236f), 0f);
            var t = PhysicsHold.Level(tip, Vector3.zero, 0.5f, 1.5f, 0.9f, 60f);
            Assert.Greater(t.z, 0f);
        }
}
}
