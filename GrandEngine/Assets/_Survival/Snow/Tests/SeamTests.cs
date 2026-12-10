using GE.Survival.Core;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Snow.Tests
{
    // WORLD-DRIFT SEAM: the coarse valley drift outside the fine window, against the real SnowField window.
    public class SeamTests
    {
        static GroundData Ground(int n, float cell, float snow, bool hills)
        {
            var g = new GroundData(Vector2.zero, n, n, cell);
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++)
                g.SetGenerated(i, j, hills ? 1.2f * Mathf.Sin(i * 0.05f) * Mathf.Cos(j * 0.04f) : 0f, snow, GroundKind.FrozenSoil);
            return g;
        }
        static DriftSettings Fine => new DriftSettings { carryPerMs3 = 1e-5f };
        static DriftParams Coarse(DriftSettings s) => ValleyDrift.Params(s, new ValleyDriftSettings());
        static double Loose(GroundData g) { double t = 0; foreach (var v in g.LooseLayer) t += v; return t; }

        // the valley drift never writes a point of the window, and keeps the snow (what it could not take is counted)
        [Test]
        public void TheValleyDriftKeepsOutOfTheWindowAndKeepsTheSnow()
        {
            var g = Ground(201, 0.5f, 0.3f, true); var f = new SnowField(g, 2, 12f); f.SetFocus(new Vector3(50f, 0f, 50f));
            var v = new ValleyDrift(f, 4f); var wind = new Vector2(1f, 0.4f).normalized;
            var before = (float[])g.LooseLayer.Clone(); double total = Loose(g);
            for (int k = 0; k < 8; k++) v.Pass(Coarse(Fine), 900f, wind, 12f);
            Assert.Greater(v.HoleCells, 0, "the window is a hole in the coarse grid");
            int k0 = f.WinX0 * f.K, k1 = (f.WinX0 + f.Drift.Nx) * f.K, l0 = f.WinZ0 * f.K, l1 = (f.WinZ0 + f.Drift.Nz) * f.K;
            int changedOutside = 0;
            for (int j = 0; j < g.Nz; j++) for (int i = 0; i < g.Nx; i++)
            {
                int n = g.Index(i, j); bool inside = i >= k0 && i < k1 && j >= l0 && j < l1;
                if (inside) Assert.AreEqual(before[n], g.LooseLayer[n], 0f, "window point " + i + "," + j);
                else if (Mathf.Abs(before[n] - g.LooseLayer[n]) > 1e-4f) changedOutside++;
            }
            Assert.Greater(changedOutside, 1000, "the wind moved snow outside the window");
            Assert.AreEqual(total, Loose(g), total * 1e-5, "no snow made or lost (gains cut " + v.Shortfall + ")");
            Assert.Less(v.Shortfall, total * 1e-3, "almost nothing short");
            Assert.AreEqual(0f, v.Unplaced);
        }

        // a pass spread over many frames is the same as a pass at once
        [Test]
        public void ASlicedPassIsTheSameAsOnePass()
        {
            var ga = Ground(161, 0.5f, 0.3f, true); var gb = Ground(161, 0.5f, 0.3f, true);
            var fa = new SnowField(ga, 2, 10f); var fb = new SnowField(gb, 2, 10f);
            fa.SetFocus(new Vector3(40f, 0f, 40f)); fb.SetFocus(new Vector3(40f, 0f, 40f));
            var va = new ValleyDrift(fa, 4f); var vb = new ValleyDrift(fb, 4f); var wind = new Vector2(-0.3f, 1f).normalized;
            va.Pass(Coarse(Fine), 600f, wind, 12f);
            int frames = 0; vb.Tick(Coarse(Fine), 600f, 0.02f, 1800f, wind, 12f);
            while (vb.Busy && frames < 100000) { vb.Tick(Coarse(Fine), 0f, 0.02f, 1800f, wind, 12f); frames++; }
            Assert.Greater(frames, 5, "the pass took several frames");
            Assert.AreEqual(1, vb.Passes);
            for (int n = 0; n < ga.LooseLayer.Length; n++) Assert.AreEqual(ga.LooseLayer[n], gb.LooseLayer[n], 1e-6f, "point " + n);
        }

        // both together, hours of wind on open flat ground: the snow is kept, and the window's edge shows no step against the coarse
        // field beyond it (the exchange is only through the window's edge bands)
        [TestCase(60f, 1f, 0.3f)]
        [TestCase(61f, 1f, 0.3f)]
        [TestCase(62.5f, -0.4f, 1f)]
        [TestCase(63.5f, 0.7f, -0.7f)]
        public void TheWindowAndTheValleyMeetWithoutAStep(float at, float wx, float wz)
        {
            var g = Ground(241, 0.5f, 0.3f, false); var f = new SnowField(g, 2, 15f); f.SetFocus(new Vector3(at, 0f, at));
            var v = new ValleyDrift(f, 4f); var s = new DriftSettings(); f.BandM = new ValleyDriftSettings().bandM; var t = new TrackSettings(); // the real carry
            var wind = new Vector2(wx, wz).normalized; double total = f.Total();
            for (int k = 0; k < 6 * 12; k++) // 6 h: a window step every 5 min, a coarse pass every 30 min
            {
                f.Step(s, t, 300f, wind, 12f, 0f);
                if (k % 6 == 5) v.Pass(Coarse(s), 1800f, wind, 12f);
            }
            Assert.AreEqual(total, f.Total(), total * 1e-4, "the snow is kept (short: window " + f.Shortfall + ", valley " + v.Shortfall + ")");
            // mean depth in strips just inside and just outside each window edge (2 m wide), away from the corners
            float x0 = f.WinX0 * 1f, x1 = (f.WinX0 + f.Drift.Nx) * 1f, z0 = f.WinZ0 * 1f, z1 = (f.WinZ0 + f.Drift.Nz) * 1f;
            float Mean(float ax, float bx, float az, float bz) { float sum = 0f; int c = 0; for (float z = az + 0.25f; z < bz; z += 0.5f) for (float x = ax + 0.25f; x < bx; x += 0.5f) { sum += f.DepthAt(x, z); c++; } return sum / c; }
            float zm0 = z0 + 4f, zm1 = z1 - 4f, xm0 = x0 + 4f, xm1 = x1 - 4f;
            float upIn = Mean(x0, x0 + 2f, zm0, zm1), upOut = Mean(x0 - 2f, x0, zm0, zm1);
            float dnIn = Mean(x1 - 2f, x1, zm0, zm1), dnOut = Mean(x1, x1 + 2f, zm0, zm1);
            float loIn = Mean(xm0, xm1, z0, z0 + 2f), loOut = Mean(xm0, xm1, z0 - 2f, z0);
            float hiIn = Mean(xm0, xm1, z1 - 2f, z1), hiOut = Mean(xm0, xm1, z1, z1 + 2f);
            string say = $"x-min {upIn:F3}/{upOut:F3} x-max {dnIn:F3}/{dnOut:F3} z-min {loIn:F3}/{loOut:F3} z-max {hiIn:F3}/{hiOut:F3} (in/out)";
            Debug.Log($"SEAM step test at {at} wind ({wx},{wz}): " + say);
            Assert.Less(Mathf.Abs(upIn - upOut), 0.05f, say);
            Assert.Less(Mathf.Abs(dnIn - dnOut), 0.05f, say);
            Assert.Less(Mathf.Abs(loIn - loOut), 0.05f, say);
            Assert.Less(Mathf.Abs(hiIn - hiOut), 0.05f, say);
        }
    }
}
