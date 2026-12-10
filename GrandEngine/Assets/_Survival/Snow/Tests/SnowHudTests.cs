using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Snow.Tests
{
    // SNOW-UI-1: the HUD's averaging and wording (display only)
    public class SnowHudTests
    {
        [Test]
        public void Average_FlattensAJumpyNumber_AndCatchesUpWithinTheWindow()
        {
            var a = new TimeAverage(3f); float t = 0f, dt = 1f / 60f, lo = 1e9f, hi = -1e9f;
            // -12 with a +-3 deg jitter every frame (what walking past rocks and the wall did): the average stays within half a degree
            for (int i = 0; i < 600; i++) { t += dt; float v = a.Add(t, -12f + (i % 2 == 0 ? 3f : -3f), dt); if (t > 3f) { lo = Mathf.Min(lo, v); hi = Mathf.Max(hi, v); } }
            Assert.Less(hi - lo, 0.5f, "the average still jumps");
            // a real step to -20: within the window it has fully arrived, and half way at about half the window
            float half = float.NaN;
            for (int i = 0; i < 240; i++) { t += dt; float v = a.Add(t, -20f, dt); if (float.IsNaN(half) && v <= -16f) half = (i + 1) * dt; }
            Assert.AreEqual(-20f, a.Value, 0.05f);
            Assert.AreEqual(1.5f, half, 0.2f, "the delay should be about half the window");
        }

        [Test]
        public void Average_ZeroWindow_IsTheRawNumber()
        {
            var a = new TimeAverage(0f);
            Assert.AreEqual(-7f, a.Add(1f, -7f, 0.016f)); Assert.AreEqual(4f, a.Add(1.016f, 4f, 0.016f));
        }

        [Test]
        public void Hold_StopsFlickerAtTheHalfDegree()
        {
            int s = -12;
            s = SnowHud.Hold(s, -12.6f, 0.3f); Assert.AreEqual(-12, s);  // just past half way: hold
            s = SnowHud.Hold(s, -12.4f, 0.3f); Assert.AreEqual(-12, s);
            s = SnowHud.Hold(s, -12.85f, 0.3f); Assert.AreEqual(-13, s); // clearly past: move
            s = SnowHud.Hold(s, -12.4f, 0.3f); Assert.AreEqual(-13, s);  // and hold there too
            s = SnowHud.Hold(s, -15.2f, 0.3f); Assert.AreEqual(-15, s);  // a big change moves straight away
        }

        [Test]
        public void Wind_CalmHidesShelter_ShelterShowsBeforeAndAfter()
        {
            var s = new SnowHudSettings();
            Assert.AreEqual("no wind", SnowHud.Wind(s, 0.4f, 0.1f, "from the left"));             // near calm: no shelter, no number
            Assert.AreEqual("wind 8 m/s from the left", SnowHud.Wind(s, 8.2f, 7.9f, "from the left"));
            Assert.AreEqual("wind 8 → 3 m/s from the left", SnowHud.Wind(s, 8.2f, 2.9f, "from the left"));
            Assert.AreEqual("wind 13 m/s from the right", SnowHud.Wind(s, 15.1f, 12.9f, "from the right")); // a 15% cut is not worth a readout
        }

        [Test]
        public void From_SaysWhereTheWindComesFromAsSeen()
        {
            // the wind blows toward +z (0 deg): looking down +z it comes from behind; looking back (180) it is in your face
            Assert.AreEqual("from behind", SnowHud.From(0f, 0f));
            Assert.AreEqual("from ahead", SnowHud.From(0f, 180f));
            // looking toward +x (90): -z is on your right, so the wind (from -z) comes from the right
            Assert.AreEqual("from the right", SnowHud.From(0f, 90f));
            Assert.AreEqual("from the left", SnowHud.From(0f, -90f));
        }
    }
}
