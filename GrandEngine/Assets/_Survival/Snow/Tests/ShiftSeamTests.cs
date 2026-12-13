using GE.Survival.Core;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Snow.Tests
{
    // TERRAIN-1b drift seam: the fine window and the coarse valley drift carry on across a ground window shift (the ground moved
    // whole pages; the world moved back by as many metres).
    public class ShiftSeamTests
    {
        const int N = 257, Page = 64; const float Cell = 0.5f, Snow = 0.3f;
        static float H(int i, int j) => 1.2f * Mathf.Sin(i * 0.05f) * Mathf.Cos(j * 0.04f);
        static GroundData Ground()
        {
            var g = new GroundData(Vector2.zero, N, N, Cell);
            for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) g.SetGenerated(i, j, H(i, j), Snow, GroundKind.FrozenSoil);
            return g;
        }
        static DriftParams Coarse(DriftSettings s) => ValleyDrift.Params(s, new ValleyDriftSettings());

        // shift by di, dj points and fill what came in as the window does (the generator's land at those world points: H at i + off)
        static void ShiftAndFill(GroundData g, int di, int dj, ref int offI, ref int offJ)
        {
            g.Shift(di, dj); offI += di; offJ += dj;
            for (int j = 0; j < N; j++) for (int i = 0; i < N; i++)
            {
                int oi = i + di, oj = j + dj; if (oi >= 0 && oj >= 0 && oi < N && oj < N) continue;
                g.SetGenerated(i, j, H(i + offI, j + offJ), Snow, GroundKind.FrozenSoil);
            }
        }

        [TestCase(Page, 0)]
        [TestCase(-Page, Page)]
        [TestCase(Page, Page)]   // (a shift is always toward the player, who stays mid-window; a window pushed to the grid's
                                 // edge loses snow off that closed edge, shift or not: not a seam matter)
        public void TheDriftCarriesOnAcrossAShift(int di, int dj)
        {
            var g = Ground(); var f = new SnowField(g, 2, 12f); f.SetFocus(new Vector3(64f, 0f, 64f));
            var v = new ValleyDrift(f, 4f); var s = new DriftSettings(); f.BandM = new ValleyDriftSettings().bandM; var t = new TrackSettings();
            var wind = new Vector2(1f, 0.4f).normalized;
            for (int k = 0; k < 12; k++) { f.Step(s, t, 300f, wind, 12f, 0f); if (k % 6 == 5) v.Pass(Coarse(s), 1800f, wind, 12f); }
            var born = (float[])v.Born.Clone(); var ground = (float[])v.Grid.Ground.Clone();
            // a pass in flight when the shift comes is dropped, not written over moved land
            v.Tick(Coarse(s), 1800f, 0.001f, 1800f, wind, 12f); bool wasBusy = v.Busy;
            int offI = 0, offJ = 0; ShiftAndFill(g, di, dj, ref offI, ref offJ);
            Assert.AreEqual(1, f.ShiftsTaken); Assert.AreEqual(1, v.ShiftsTaken);
            if (wasBusy) { Assert.IsFalse(v.Busy, "the pass in flight was dropped"); Assert.AreEqual(1, v.Dropped); }
            // the coarse cells that stayed hold what they held, one place on
            int P = v.P, dx = di / P, dz = dj / P;
            for (int j = 0; j < v.Nz; j++) for (int i = 0; i < v.Nx; i++)
            {
                int oi = i + dx, oj = j + dz; if (oi < 0 || oj < 0 || oi >= v.Nx || oj >= v.Nz) continue;
                Assert.AreEqual(born[oj * v.Nx + oi], v.Born[j * v.Nx + i], 0f, $"baseline of cell {i},{j}");
                Assert.AreEqual(ground[oj * v.Nx + oi], v.Grid.Ground[j * v.Nx + i], 0f, $"ground of cell {i},{j}");
            }
            // the window follows the land: the player is moved back too
            f.SetFocus(new Vector3(64f - di * Cell, 0f, 64f - dj * Cell));
            double total = f.Total();
            for (int k = 0; k < 12; k++) { f.Step(s, t, 300f, wind, 12f, 0f); if (k % 6 == 5) v.Pass(Coarse(s), 1800f, wind, 12f); }
            Assert.Greater(v.CellsRefreshed, 0, "the cells that came in were read");
            Assert.AreEqual(total, f.Total(), total * 1e-4, $"the snow is kept after the shift (short: window {f.Shortfall}, valley {v.Shortfall})");
            // the cells that came in: their ground is the new land's, their baseline the generator's loose snow
            var fresh = new ValleyDrift(f, 4f);
            for (int j = 0; j < v.Nz; j++) for (int i = 0; i < v.Nx; i++)
            {
                int oi = i + dx, oj = j + dz; if (oi >= 0 && oj >= 0 && oi < v.Nx && oj < v.Nz) continue;
                Assert.AreEqual(fresh.Grid.Ground[j * v.Nx + i], v.Grid.Ground[j * v.Nx + i], 1e-5f, $"new cell {i},{j} ground");
                Assert.AreEqual(Snow, v.Born[j * v.Nx + i], 1e-5f, $"new cell {i},{j} baseline");
            }
            fresh.Detach();
        }
    }
}
