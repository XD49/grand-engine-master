using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.FireScene.Tests
{
    // WIND-RAYS-1: no answer older than 2 s, and no pile of places asked in one step.
    public class RayPlanTests
    {
        // 600 s of steps; even: every 0.1 s, else as frames of 11 to 28 ms bring them
        static (RayPlan r, int most, int asked) Night(int places, bool even, int joinAt = -1, int more = 0)
        {
            int inStep = 0, most = 0; var r = new RayPlan((x, z) => { inStep++; return 0f; }); var rnd = new System.Random(3); float frame = 0f, next = 0f;
            for (int i = 0; i < 6000; i++)
            {
                float now = i * 0.1f; if (!even) { next += 0.1f; while (frame < next) frame += 0.011f + 0.017f * (float)rnd.NextDouble(); now = frame; }
                inStep = 0; int n = places + (joinAt >= 0 && i >= joinAt ? more : 0); for (int k = 0; k < n; k++) r.At(k, 7, now); if (i > 0 && i != joinAt) most = Mathf.Max(most, inStep);
            }
            Debug.Log($"RAYPLAN {places} places{(more > 0 ? $" + {more}" : "")}, {(even ? "even" : "uneven")} steps: at most {most} in a step (after the first), {r.Asked} asked, the oldest {r.OldestS:0.000} s, over its share {r.Over} times"); return (r, most, r.Asked);
        }
        [Test] public void NoAnswerIsOlderThanTwoSeconds([Values(1, 4, 30, 40, 41, 64, 120, 300)] int places, [Values(true, false)] bool even)
        {
            var (r, most, _) = Night(places, even); Assert.That(r.OldestS, Is.LessThanOrEqualTo(2f)); int share = Mathf.Max(2, Mathf.CeilToInt(places / 18f - 1e-3f));
            Assert.That(most, Is.LessThanOrEqualTo(even ? share : share * 2 + 2), "places in one step");
        }
        [Test] public void ItAsksNoMoreThanBefore() { var (_, _, asked) = Night(30, true); Assert.That(asked, Is.LessThanOrEqualTo(30 * 300 * 1.06f)); }
        [Test] public void ManyNewPlacesAtOnceDoNotMakeOthersLate() { var (r, most, _) = Night(30, true, 1000, 90); Assert.That(r.OldestS, Is.LessThanOrEqualTo(2f)); Assert.That(most, Is.LessThanOrEqualTo(12)); }
        [Test] public void ALongFrameIsNotAnsweredWithOldNews()
        {
            var r = new RayPlan((x, z) => 0f); float now = 0f; for (int i = 0; i < 200; i++) { now += i == 100 ? 3f : 0.1f; for (int k = 0; k < 30; k++) r.At(k, 0, now); } Assert.That(r.OldestS, Is.LessThanOrEqualTo(2f));
        }
    }
}
