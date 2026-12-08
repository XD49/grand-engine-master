using NUnit.Framework;
using UnityEngine;

namespace GrandEngine.Tests
{
    // SCROLL-1 + CAM-1: the wheel walks third person <-> build view; the bench framing sits behind cam_framing_v2.
    public class Scroll1Tests
    {
        ViewMode mode; float zoom, blend, camK, runK; int step; bool on, aiming;

        [SetUp] public void Up()
        {
            mode = IsoCamera.Mode; zoom = IsoCamera.BuildZoom; step = IsoCamera.ThirdStep; blend = Fight.Blend;
            on = Fight.On; aiming = Fight.Aiming; camK = Fight.CamK; runK = Fight.RunK;
            Knobs.Reload(); IsoCamera.Mode = ViewMode.Third; IsoCamera.ThirdStep = 0; IsoCamera.BuildZoom = 20f;
            Fight.Blend = 1f; Fight.On = false; Fight.Aiming = false; Fight.CamK = 0f; Fight.RunK = 0f;
        }
        [TearDown] public void Down()
        {
            IsoCamera.Mode = mode; IsoCamera.BuildZoom = zoom; IsoCamera.ThirdStep = step; Fight.Blend = blend;
            Fight.On = on; Fight.Aiming = aiming; Fight.CamK = camK; Fight.RunK = runK; Knobs.Reload();
        }

        [Test]
        public void Scroll1_OutStepsBackThenGlidesUpToTheClosestBuildZoom_AndHolsters()
        {
            Fight.On = true;
            Assert.IsTrue(IsoCamera.Scroll(-1f)); Assert.AreEqual(1, IsoCamera.ThirdStep); Assert.AreEqual(ViewMode.Third, IsoCamera.Mode);
            Assert.IsTrue(IsoCamera.Scroll(-1f)); Assert.AreEqual(2, IsoCamera.ThirdStep); Assert.AreEqual(ViewMode.Third, IsoCamera.Mode);
            Assert.IsTrue(IsoCamera.Scroll(-1f));
            Assert.AreEqual(ViewMode.Build, IsoCamera.Mode, "the step past cam_scroll_third_steps goes up to the build view");
            Assert.AreEqual(Knobs.Get("build_zoom_min_m", 5f), IsoCamera.BuildZoom, 1e-4f, "it lands at the closest build zoom");
            Assert.IsFalse(Fight.On, "in the build view the gun is away");
        }

        [Test]
        public void Scroll1_InFromTheClosestBuildZoomGlidesDown_OtherwiseTheWheelZooms()
        {
            IsoCamera.Mode = ViewMode.Build; Fight.Blend = 0f;
            IsoCamera.BuildZoom = 20f;
            Assert.IsFalse(IsoCamera.Scroll(1f), "above the closest zoom the wheel is the build zoom's");
            Assert.AreEqual(ViewMode.Build, IsoCamera.Mode);
            Assert.IsFalse(IsoCamera.Scroll(-1f), "out in the build view is the build zoom's");
            IsoCamera.BuildZoom = Knobs.Get("build_zoom_min_m", 5f);
            Assert.IsTrue(IsoCamera.Scroll(1f));
            Assert.AreEqual(ViewMode.Third, IsoCamera.Mode);
            Assert.AreEqual(2, IsoCamera.ThirdStep, "back down at the furthest third-person step, so in-steps walk closer");
            Assert.IsTrue(IsoCamera.Scroll(1f)); Assert.IsTrue(IsoCamera.Scroll(1f)); Assert.IsTrue(IsoCamera.Scroll(1f));
            Assert.AreEqual(0, IsoCamera.ThirdStep); Assert.AreEqual(ViewMode.Third, IsoCamera.Mode);
        }

        [Test]
        public void Scroll1_NoHandOverMidGlide_NoneWhileAiming_OffKnobLeavesTheWheelToBuildZoom()
        {
            IsoCamera.ThirdStep = 2; Fight.Blend = 0.5f;
            IsoCamera.Scroll(-1f);
            Assert.AreEqual(ViewMode.Third, IsoCamera.Mode, "mid-glide: no hand-over");
            Fight.Blend = 1f; Fight.Aiming = true;
            Assert.IsTrue(IsoCamera.ScrollBlocked, "not while aiming");
            Fight.Aiming = false;
            Knobs.Set("cam_scroll_on", 0f);
            Assert.IsFalse(IsoCamera.Scroll(-1f)); Assert.AreEqual(ViewMode.Third, IsoCamera.Mode);
            Assert.AreEqual(Fight.SwitchTime, IsoCamera.GlideS, 1e-4f, "off: B glides at the old 0.6 s");
            Knobs.Set("cam_scroll_on", 1f);
            Assert.AreEqual(0.4f, IsoCamera.GlideS, 1e-4f);
        }

        [Test]
        public void Cam1_BenchFramingAndRunPullBack_OldFramingOneKnobAway()
        {
            Assert.AreEqual(1.85f, Fight.CamBack, 1e-3f); Assert.AreEqual(0.4f, Fight.CamRight, 1e-3f);
            Assert.AreEqual(1.8f, Fight.CamUp, 1e-3f); Assert.AreEqual(70f, Fight.CamFov, 1e-3f);
            Assert.AreEqual(12f, Fight.RestPitch, 1e-3f);
            Fight.CamK = 1f;
            Assert.AreEqual(1.7f, Fight.CamBack, 1e-3f, "aim variant C"); Assert.AreEqual(0.5f, Fight.CamRight, 1e-3f);
            Assert.AreEqual(1.84f, Fight.CamUp, 1e-3f); Assert.AreEqual(70f * 0.786f, Fight.CamFov, 1e-3f);
            Fight.CamK = 0f; Fight.RunK = 1f;
            Assert.AreEqual(1.85f * 1.1f, Fight.CamBack, 1e-3f, "a full run pulls back x1.1"); Assert.AreEqual(75f, Fight.CamFov, 1e-3f, "and opens +5 deg");
            Knobs.Set("cam_framing_v2", 0f);
            Assert.AreEqual(4f, Fight.CamBack, 1e-3f, "old framing, no run pull-back"); Assert.AreEqual(60f, Fight.CamFov, 1e-3f);
            Assert.AreEqual(15f, Fight.RestPitch, 1e-3f);
        }
    }
}
