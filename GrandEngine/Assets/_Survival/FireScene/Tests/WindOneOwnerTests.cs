using GE.Survival.Snow;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.FireScene.Tests
{
    // SNOW-NAN-1: the grid pad's frame, in its order: the snow rig's step (Update 100), the night scene's wind (Update 150), the pad's own
    // wind (BuildPlayRules, LateUpdate: want - (WindMs - WindAdd)). The real weather state, the pad's numbers (area wind 1.2, pad 0 or 6)
    public class WindOneOwnerTests
    {
        static float Run(bool mended, bool pad, float padWant, int frames, out int badAt, out float worst)
        {
            var s = new WeatherSettings(); var w = new WeatherState(s, WeatherKind.Snowfall); float last = 0f; bool wrote = false; badAt = -1; worst = 0f;
            for (int i = 0; i < frames; i++)
            {
                w.Update(s, 0.033f);
                if (i > 3) worst = Mathf.Max(worst, Mathf.Abs(w.WindMs - (pad ? padWant : 1.2f)));
                if (badAt < 0 && (float.IsNaN(w.WindMs) || float.IsInfinity(w.WindMs))) badAt = i;
                if (!mended || NightScene.WindIsOurs(false, wrote, last, w.WindAdd)) { wrote = true; w.WindAdd = last = NightScene.AddFor(1.2f, w.WindMs, last); }
                if (pad) { float baseMs = w.WindMs - w.WindAdd; w.WindAdd = padWant - baseMs; }
            }
            return w.WindMs;
        }
        [Test] public void The_old_way_the_two_winds_run_away_to_no_number() { Run(false, true, 0f, 600, out int at, out _); Assert.That(at, Is.InRange(150, 250)); }
        [TestCase(0f)] [TestCase(6f)] public void With_a_pads_own_wind_the_pads_wind_holds(float want) { Run(true, true, want, 3000, out int at, out float worst); Assert.AreEqual(-1, at); Assert.Less(worst, 1e-3f); }
        [Test] public void Alone_the_scenes_wind_is_as_before_to_the_bit() { Assert.AreEqual(Run(false, false, 0f, 3000, out _, out float a), Run(true, false, 0f, 3000, out _, out float b)); Assert.AreEqual(a, b); }
        [Test] public void On_the_window_host_the_wind_is_always_the_scenes() { Assert.IsTrue(NightScene.WindIsOurs(true, true, 1f, 5f)); }
    }
}
