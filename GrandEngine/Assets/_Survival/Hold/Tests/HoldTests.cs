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

        [Test]
        public void ThrowSpeedFallsWithMass()
        {
            var s = new HoldSettings();
            float twig = HoldRules.ThrowSpeed(s, 0.05f), stick = HoldRules.ThrowSpeed(s, 0.5f), branch = HoldRules.ThrowSpeed(s, 3f), log = HoldRules.ThrowSpeed(s, 15f);
            Assert.Greater(twig, stick); Assert.Greater(stick, branch); Assert.Greater(branch, log);
            // a 15 kg log is a heave: ~2.5 m/s, which from the hands' height lands 1-2 m out
            Assert.That(log, Is.InRange(2f, 3.5f));
            Assert.That(twig, Is.InRange(6f, 12f));
        }

        [Test]
        public void DragIsSlowerInSnowAndUphill()
        {
            var s = new HoldSettings();
            float flat = HoldRules.DragPullN(s, 65f, 0f, 0f), snow = HoldRules.DragPullN(s, 65f, 0.45f, 0f), up = HoldRules.DragPullN(s, 65f, 0f, Mathf.Sin(20f * Mathf.Deg2Rad));
            Assert.Greater(snow, flat * 2f); Assert.Greater(up, flat * 1.5f);
            Assert.Greater(HoldRules.DragShare(s, flat), HoldRules.DragShare(s, up));
            Assert.Greater(HoldRules.DragShare(s, up), HoldRules.DragShare(s, snow));
            Assert.AreEqual(1f, HoldRules.DragShare(s, 0f), 1e-4f);
            Assert.GreaterOrEqual(HoldRules.DragShare(s, 1e6f), s.dragFloor);
        }

        [Test]
        public void TurnTakesTheShortWayAlongALine()
        {
            // a line at 170 deg wanted at 0 deg is 10 deg away (the other end), not 170
            float t = PhysicsHold.Turn(170f, 0f, 0f, 1f, 1.5f, 0.9f, 1000f);
            Assert.Greater(t, 0f); Assert.Less(Mathf.Abs(t), 1f * Mathf.Pow(2f * Mathf.PI * 1.5f, 2f) * 11f * Mathf.Deg2Rad);
            Assert.AreEqual(60f, Mathf.Abs(PhysicsHold.Turn(90f, 0f, 0f, 100f, 1.5f, 0.9f, 60f)), 1e-3f);
        }

        [Test]
        public void SegmentsClosestPoints()
        {
            HoldRig.SegSeg(new Vector3(-1f, 0f, 0f), new Vector3(1f, 0f, 0f), new Vector3(0f, 1f, -1f), new Vector3(0f, 1f, 1f), out var a, out var b);
            Assert.Less((a - Vector3.zero).magnitude, 1e-4f); Assert.Less((b - Vector3.up).magnitude, 1e-4f);
        }

        [Test]
        public void PinnedEndLiftsByTheLever()
        {
            // a uniform trunk held at one end, the other on the ground: half its weight; held at its middle: all of it
            Assert.AreEqual(60f, PhysicsHold.LeverLiftKg(120f, 2f, 4f), 1e-3f);
            Assert.AreEqual(120f, PhysicsHold.LeverLiftKg(120f, 2f, 2f), 1e-3f);
            Assert.AreEqual(0f, PhysicsHold.LeverLiftKg(120f, 2f, 0f), 1e-3f);
        }

        [Test]
        public void TorchIsALightPieceTakenNearAnEnd()
        {
            Assert.IsTrue(PhysicsHold.IsTorch(0.5f, 1.2f, 0.08f, 4f));
            Assert.IsTrue(PhysicsHold.IsTorch(3f, 1.8f, 0.1f, 4f));
            Assert.IsFalse(PhysicsHold.IsTorch(3f, 1.8f, 0.9f, 4f), "in the middle: carried level");
            Assert.IsFalse(PhysicsHold.IsTorch(15f, 1.5f, 0.1f, 4f), "a log by its end: too heavy to hold up");
            Assert.IsFalse(PhysicsHold.IsTorch(0.05f, 0.3f, 0.02f, 4f), "a twig is too short to have a far end");
        }
        // HOLD-B: the slide hold's rules
        [Test]
        public void SlideFollowsLightFastHeavySlow()
        {
            var s = new HoldSettings();
            Assert.Greater(SlideHold.FollowHz(s, 0.3f), SlideHold.FollowHz(s, 15f));
            Assert.AreEqual(s.springHz * 2f, SlideHold.FollowHz(s, 0.01f), 1e-4f);
            Assert.AreEqual(s.springHz * 0.6f, SlideHold.FollowHz(s, 500f), 1e-4f);
        }

        [Test]
        public void SlideDroopsOnlyPastTheWrists()
        {
            var s = new HoldSettings();
            // a 0.3 kg stick by its end (0.4 m lever): 1.2 N m, held level
            Assert.AreEqual(0f, SlideHold.DroopDeg(s, 0.3f, 0.4f));
            // held in the middle: no lever, no droop
            Assert.AreEqual(0f, SlideHold.DroopDeg(s, 15f, 0f));
            // a 15 kg log by its end (0.45 m): 66 N m over 60: a little droop; a 3 kg branch by its end (1 m): none
            float log = SlideHold.DroopDeg(s, 15f, 0.45f);
            Assert.Greater(log, 0f); Assert.Less(log, 10f);
            Assert.AreEqual(0f, SlideHold.DroopDeg(s, 3f, 1f));
            // a 40 kg log by its end: hangs a lot, under the cap
            float heavy = SlideHold.DroopDeg(s, 40f, 0.7f);
            Assert.Greater(heavy, 25f); Assert.LessOrEqual(heavy, SlideHold.DroopMaxDeg);
        }
    }
}
