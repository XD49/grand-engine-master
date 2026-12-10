using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Anim.Tests
{
    public class LocoMathTests
    {
        static StrideSettings S() => new StrideSettings { walkClipSpeed = 0.9f, runClipSpeed = 6.0f, sprintClipSpeed = 8.6f };

        [Test]
        public void StrideOn_CadenceTimesStrideCoversTheSpeed()
        {
            var s = S();
            foreach (float speed in new[] { 0.7f, 0.9f, 1.4f, 3.0f, 4.5f, 6.0f, 7.5f })
            {
                var g = LocoMath.GaitFor(speed, s, true);
                float shown = LocoMath.ClipSpeedAt(g.Param, s) * g.Rate * g.Warp;
                Assert.AreEqual(speed, shown, speed * 0.02f, $"speed {speed}: param {g.Param}, rate {g.Rate}, warp {g.Warp}");
            }
        }

        [Test]
        public void StrideOn_PicksTheNearestGait()
        {
            var s = S();
            Assert.AreEqual(1f, LocoMath.GaitFor(1.2f, s, true).Param, 1e-4f); // a walk
            Assert.AreEqual(2f, LocoMath.GaitFor(4.5f, s, true).Param, 1e-4f); // a run
            Assert.AreEqual(3f, LocoMath.GaitFor(9f, s, true).Param, 1e-4f);   // a sprint
            Assert.Less(LocoMath.GaitFor(0.2f, s, true).Param, 1f);            // fading in from the idle
        }

        // ANIM-FIX-1: a 1 Hz twist swing about a fixed offset: the shown swing is smaller and later; the offset is kept
        [Test]
        public void TwistFilter_CutsAndSlowsTheSwing_KeepsTheMiddle()
        {
            var f = new LocoMath.TwistFilter(); float dt = 1f / 60f, lo = 999f, hi = -999f, peakRawT = 0f, peakShownT = 0f, best = -999f, bestRaw = -999f;
            for (int i = 0; i < 600; i++)
            {
                float t = i * dt, raw = 5f + 10f * Mathf.Sin(2f * Mathf.PI * t);
                float shown = f.Step(raw, dt, 0.5f, 0.2f, 1f);
                if (t < 6f) continue; // settled
                lo = Mathf.Min(lo, shown); hi = Mathf.Max(hi, shown);
                if (t < 7f) { if (raw > bestRaw) { bestRaw = raw; peakRawT = t; } if (shown > best) { best = shown; peakShownT = t; } }
            }
            float amp = (hi - lo) * 0.5f;
            Assert.Less(amp, 10f * 0.5f + 0.01f, "at most half the swing");
            Assert.Greater(amp, 10f * 0.2f, "still a swing");
            Assert.AreEqual(5f, (hi + lo) * 0.5f, 0.6f, "the middle stays");
            Assert.Greater(peakShownT, peakRawT, "slower: it peaks later");
        }

        [Test]
        public void TwistFilter_KeepAllNoSmooth_IsTheClip()
        {
            var f = new LocoMath.TwistFilter();
            for (int i = 0; i < 100; i++) { float raw = 8f * Mathf.Sin(i * 0.3f); Assert.AreEqual(raw, f.Step(raw, 1f / 60f, 1f, 0f, 1f), 1e-4f); }
            Assert.AreEqual(30f, LocoMath.YawBetween(Vector3.right, Quaternion.AngleAxis(30f, Vector3.up) * Vector3.right), 1e-3f);
        }

        [Test]
        public void StrideOff_PlaysAtOneWithNoWarp()
        {
            var g = LocoMath.GaitFor(2.6f, S(), false);
            Assert.AreEqual(1f, g.Rate); Assert.AreEqual(1f, g.Warp);
        }

        [Test]
        public void Sink_FollowsDepthAndCaps()
        {
            var s = new SnowStepSettings { thinDepth = 0.1f, sinkShare = 0.75f, maxSink = 0.6f };
            Assert.AreEqual(0f, LocoMath.Sink(0f, s), 1e-5f);
            Assert.AreEqual(0f, LocoMath.Sink(0.08f, s), 1e-5f);    // thin snow: no sink
            Assert.AreEqual(0.225f, LocoMath.Sink(0.4f, s), 1e-5f);
            Assert.AreEqual(0.6f, LocoMath.Sink(2f, s), 1e-5f);
        }

        [Test]
        public void HipDrop_LowerFootSetsIt_Capped()
        {
            Assert.AreEqual(0.2f, LocoMath.HipDrop(10f, 9.8f, 9.95f, 0.45f), 1e-4f);
            Assert.AreEqual(0f, LocoMath.HipDrop(10f, 10.1f, 10.2f, 0.45f), 1e-4f);
            Assert.AreEqual(0.45f, LocoMath.HipDrop(10f, 9f, 10f, 0.45f), 1e-4f);
        }

        [Test]
        public void FootY_KeepsTheSwingOverItsOwnGround()
        {
            Assert.AreEqual(9.8f, LocoMath.FootY(10f, 10f, 9.8f, 0f, 0.45f), 1e-4f);   // planted foot goes down to a lower ground
            Assert.AreEqual(10.3f, LocoMath.FootY(10f, 10.1f, 10.2f, 0f, 0.45f), 1e-4f); // swinging foot keeps its 0.1 over a higher ground
        }

        [Test]
        public void Lean_ForwardUphill_LessDownhill_Capped()
        {
            var s = new LeanSettings { perSlopeDeg = 0.35f, downhillShare = 0.5f, maxDeg = 12f };
            Assert.AreEqual(7f, LocoMath.Lean(20f, s), 1e-4f);
            Assert.AreEqual(-3.5f, LocoMath.Lean(-20f, s), 1e-4f);
            Assert.AreEqual(12f, LocoMath.Lean(60f, s), 1e-4f);
        }

        [Test]
        public void SoleTilt_FlatIsNone_SlopeIsCapped()
        {
            Assert.AreEqual(0f, Quaternion.Angle(Quaternion.identity, LocoMath.SoleTilt(Vector3.up, 35f, 1f)), 1e-3f);
            var n = Quaternion.Euler(50f, 0f, 0f) * Vector3.up;
            Assert.AreEqual(35f, Quaternion.Angle(Quaternion.identity, LocoMath.SoleTilt(n, 35f, 1f)), 0.1f);
        }

        [Test]
        public void WarpDrop_LongerStepLowersTheHips()
        {
            Assert.AreEqual(0f, LocoMath.WarpDrop(0.9f, 0.3f, 1f), 1e-5f);
            Assert.Greater(LocoMath.WarpDrop(0.9f, 0.3f, 1.4f), 0.03f);
        }

        [Test]
        public void Torso_InsideIsDepthUnderTheEllipse_OutsideIsZero()
        {
            var t = new TorsoShape { Valid = true, Left = 0.2f, Right = 0.25f, Front = 0.15f, Back = 0.1f, Lo = 0f, Hi = 0.5f };
            Vector3 hips = new Vector3(1f, 2f, 3f), up = Vector3.up, right = Vector3.right; // forward = +z
            Assert.AreEqual(0.05f, t.Inside(hips + new Vector3(-0.15f, 0.2f, 0f), hips, up, right), 1e-4f, "left side, 5 cm in");
            Assert.AreEqual(0.10f, t.Inside(hips + new Vector3(0.15f, 0.2f, 0f), hips, up, right), 1e-4f, "right side is wider");
            Assert.AreEqual(0.05f, t.Inside(hips + new Vector3(0f, 0.2f, 0.10f), hips, up, right), 1e-4f, "front");
            Assert.AreEqual(0f, t.Inside(hips + new Vector3(-0.3f, 0.2f, 0f), hips, up, right), "outside");
            Assert.AreEqual(0f, t.Inside(hips + new Vector3(0f, 0.8f, 0f), hips, up, right), "above the band");
            Assert.AreEqual(0f, default(TorsoShape).Inside(hips, hips, up, right), "not measured");
        }
        [Test]
        public void Torso_ClearanceOnlyBesideTheTorso_AndOnlyAsMuchAsNeeded()
        {
            var t = new TorsoShape { Valid = true, Left = 0.2f, Right = 0.25f, Front = 0.15f, Back = 0.1f, Lo = -0.1f, Hi = 0.5f };
            Vector3 hips = new Vector3(1f, 2f, 3f), up = Vector3.up, right = Vector3.right; // forward = +z
            const float m = 0.01f, fade = 0.35f, max = 0.2f;
            Assert.AreEqual(0.08f, t.Clearance(hips + new Vector3(0.18f, 0.1f, 0f), hips, up, right, 1f, m, fade, max), 0.003f, "right side, 7 cm in: out to the edge + margin");
            Assert.AreEqual(0.06f, t.Clearance(hips + new Vector3(-0.15f, 0.1f, 0f), hips, up, right, -1f, m, fade, max), 0.003f, "left side");
            Assert.AreEqual(0f, t.Clearance(hips + new Vector3(0.3f, 0.1f, 0f), hips, up, right, 1f, m, fade, max), "already clear");
            Assert.AreEqual(0f, t.Clearance(hips + new Vector3(0.05f, 0.1f, 0.2f), hips, up, right, 1f, m, fade, max), "in front of the body");
            Assert.AreEqual(0f, t.Clearance(hips + new Vector3(0.05f, 0.1f, -0.12f), hips, up, right, 1f, m, fade, max), "behind the body");
            Assert.AreEqual(0f, t.Clearance(hips + new Vector3(-0.1f, 0.1f, 0f), hips, up, right, 1f, m, fade, max), "across the spine line: not the right arm's business");
            Assert.AreEqual(0f, t.Clearance(hips + new Vector3(0.18f, 0.8f, 0f), hips, up, right, 1f, m, fade, max), "above the band");
            float side = t.Clearance(hips + new Vector3(0.18f, 0.1f, 0.0f), hips, up, right, 1f, m, fade, max), forward = t.Clearance(hips + new Vector3(0.18f, 0.1f, 0.12f), hips, up, right, 1f, m, fade, max);
            Assert.Less(forward, side, "fades as the hand goes forward");
        }

        [Test]
        public void Torso_RimCatchesWhatStickOutOfTheEllipse()
        {
            var t = new TorsoShape { Valid = true, Left = 0.2f, Right = 0.2f, Front = 0.15f, Back = 0.15f, Lo = -0.1f, Hi = 0.5f };
            Vector3 hips = Vector3.zero, up = Vector3.up, right = Vector3.right;
            var p = new Vector3(0.17f, 0.1f, 0.1f); // front right, where a belt pouch sits
            Assert.AreEqual(0f, t.Inside(p, hips, up, right), 1e-4f, "the ellipse misses it");
            t.Rim = new float[TorsoShape.Sectors]; for (int k = 0; k < TorsoShape.Sectors; k++) t.Rim[k] = 0.17f;
            t.Rim[1] = t.Rim[2] = t.Rim[3] = 0.26f; // the pouch: 15-60 deg from the right toward the front
            Assert.Greater(t.Inside(p, hips, up, right), 0.04f, "the rim catches it");
            Assert.Greater(t.Clearance(p, hips, up, right, 1f, 0.01f, 0.35f, 0.2f), 0.03f, "and the arm is pushed out past it");
        }

        [Test]
        public void Pitch_ForwardIsPositive()
        {
            Assert.AreEqual(0f, LocoMath.Pitch(Vector3.up, Vector3.forward), 1e-3f);
            Assert.AreEqual(45f, LocoMath.Pitch(new Vector3(0f, 1f, 1f), Vector3.forward), 1e-3f);
            Assert.AreEqual(-20f, LocoMath.Pitch(new Vector3(0f, Mathf.Cos(20f * Mathf.Deg2Rad), -Mathf.Sin(20f * Mathf.Deg2Rad)), Vector3.forward), 1e-3f);
        }

        [Test]
        public void HeavyRun_LeanStaysUnderTheCap()
        {
            Assert.AreEqual(7f, LocoMath.CapLean(2f, 7f, 12f, 1f), 1e-4f, "under the cap: the lean as asked");
            Assert.AreEqual(12f, 30f + LocoMath.CapLean(30f, 7f, 12f, 1f), 1e-4f, "a clip that dives is taken back to the cap");
            Assert.AreEqual(7f, LocoMath.CapLean(30f, 7f, 12f, 0f), 1e-4f, "walking (share 0): no cap");
        }

        [Test]
        public void HeavyRun_FeetBarelyLeaveTheGround()
        {
            float knee = 0.5f, free = 0.1f; // the lowest 5 cm stay the clip's
            Assert.AreEqual(0.04f, LocoMath.RunFoot(0.04f, knee, free, 0.5f, 0.4f, 1f), 1e-4f, "lift-off and landing: the clip's own");
            Assert.AreEqual(0.05f + 0.025f, LocoMath.RunFoot(0.1f, knee, free, 0.5f, 0.4f, 1f), 1e-4f, "above that: half the clip's rise");
            Assert.AreEqual(knee * 0.4f, LocoMath.RunFoot(0.6f, knee, free, 0.5f, 0.4f, 1f), 1e-4f, "no high kick: capped at the knee share");
            Assert.AreEqual(0.6f, LocoMath.RunFoot(0.6f, knee, free, 0.5f, 0.4f, 0f), 1e-4f, "walking: the clip as it is");
            Assert.AreEqual(-0.02f, LocoMath.RunFoot(-0.02f, knee, free, 0.5f, 0.4f, 1f), 1e-4f, "on the ground: left alone");
        }
    
        [Test]
        public void GpuBytes_CountsEveryMipInItsFormat()
        {
            var t = new Texture2D(256, 256, TextureFormat.DXT1, true);
            try
            {
                long want = 0; for (int w = 256; w >= 1; w /= 2) { int blocks = Mathf.Max(1, w / 4); want += blocks * blocks * 8; } // 8 bytes a 4x4 block
                Assert.AreEqual(9, t.mipmapCount);
                Assert.AreEqual(want, AnimRig.GpuBytes(t), "BC1, 256 px, full mip chain");
                Assert.AreEqual(0, AnimRig.GpuBytes(null));
            }
            finally { Object.DestroyImmediate(t); }
        }
}
}
