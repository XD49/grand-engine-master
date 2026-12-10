using GE.Survival.Core;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Snow.Tests
{
    // S0-SNOW-MERGE step 2: born-drifted snow (Core/BornDrift) and the drift rules' move into Core (Core/DriftRules).
    public class BornDriftTests
    {
        const float Cell = 0.5f, Amount = 0.4f, Wind = 15f;

        // 160 x 60 m: flat, a 10 m ridge across the wind at x = 50 m, a 2.5 m bank (a wall of raised ground, 2 m thick) at x = 100 m
        static float[,] Ground()
        {
            int nx = 320, nz = 120; var g = new float[nx, nz];
            for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++)
            {
                float x = i * Cell;
                g[i, j] = 10f * Mathf.Exp(-(x - 50f) * (x - 50f) / (2f * 9f * 9f)) + (x >= 100f && x < 102f ? 2.5f : 0f);
            }
            return g;
        }
        static DriftParams P => DriftSim.Params(new DriftSettings());
        static float[,] Born(out BornDriftReport r) => BornDrift.Make(Ground(), Cell, Vector2.right, Wind, Amount, P, new BornDriftSettings(), out r);

        static float Band(float[,] s, float x0, float x1)
        {
            int nz = s.GetLength(1); double sum = 0; int n = 0;
            for (int i = Mathf.RoundToInt(x0 / Cell); i < Mathf.RoundToInt(x1 / Cell); i++) for (int j = 0; j < nz; j++) { sum += s[i, j]; n++; }
            return (float)(sum / n);
        }

        [Test]
        public void LiveDriftIsUnchangedByTheMoveIntoCore()
        {
            // recorded on trunk f5680018 with the old DriftSim, before the rules moved: same grid, same steps, same numbers
            var d = new DriftSim(40, 30, 1f); var s = new DriftSettings();
            for (int j = 0; j < 30; j++) for (int i = 0; i < 40; i++)
            {
                int k = d.Index(i, j);
                d.Ground[k] = 3f * Mathf.Exp(-((i - 12) * (i - 12)) / 18f) + 0.05f * ((i * 7 + j * 13) % 5); d.Snow[k] = 0.3f;
            }
            for (int j = 8; j < 14; j++) { int k = d.Index(25, j); d.Blocked[k] = true; d.ObstacleTop[k] = d.Ground[k] + 2f; d.Snow[k] = 0f; }
            d.FinishGround();
            for (int t = 0; t < 25; t++) d.Step(s, 40f, new Vector2(0.8f, 0.6f), 18f, 2e-5f);
            double w = 0, tot = 0; for (int k = 0; k < d.Snow.Length; k++) { w += d.Snow[k] * (1 + k % 17); tot += d.Snow[k]; }
            Assert.AreEqual(2967.8499181716106, w, 1e-6, "weighted snow");
            Assert.AreEqual(328.18042146185326, tot, 1e-7, "total snow");
            Assert.AreEqual(53.8998375f, d.LostOffEdge, 1e-5f, "blown off the edge");
        }

        [Test]
        public void SnowIsKept()
        {
            var s = Born(out var r);
            Assert.AreEqual(r.SnowIn, r.SnowOut, r.SnowIn * 1e-4, "total snow in = out");
            Assert.Greater(r.SnowIn, 0.0);
            foreach (var d in s) { Assert.IsFalse(float.IsNaN(d) || float.IsInfinity(d)); Assert.GreaterOrEqual(d, 0f); }
        }

        [Test]
        public void ScouredOnTheWindwardFaceAndCrestPiledInTheLee()
        {
            var s = Born(out var r);
            Debug.Log(r);
            float windward = Band(s, 36f, 47f), crest = Band(s, 48f, 52f), lee = Band(s, 53f, 68f), open = Band(s, 20f, 30f);
            float wallFront = Band(s, 96f, 100f), wallLee = Band(s, 102f, 108f);
            Debug.Log($"windward {windward:0.00}, crest {crest:0.00}, lee {lee:0.00}, open upwind {open:0.00}, before the bank {wallFront:0.00}, behind it {wallLee:0.00} (even cover {Amount})");
            Assert.Less(windward, 0.5f * Amount, "the windward face is scoured");
            Assert.Less(crest, 0.5f * Amount, "the crest is scoured");
            Assert.Greater(lee, 2f * Amount, "the lee of the ridge holds a pile");
            Assert.Greater(wallLee, Amount, "the lee of the bank holds more than the even cover");
            Assert.Greater(wallLee, wallFront, "more behind the bank than in front of it");
        }

        [Test]
        public void SlopeLimitIsRespected()
        {
            Born(out var r);
            Assert.Less(r.MaxOverRepose, 0.02f, "no snow left steeper than the angle of repose (2 cm grace between 0.5 m points)");
        }

        [Test]
        public void CalmLeavesTheEvenCover()
        {
            var g = Ground();
            var s = BornDrift.Make(g, Cell, Vector2.right, 2f, Amount, P, new BornDriftSettings(), out _); // under the 4 m/s threshold
            float holdTan = Mathf.Tan(new DriftSettings().fallHoldDeg * Mathf.Deg2Rad);
            for (int j = 0; j < g.GetLength(1); j += 7) for (int i = 0; i < g.GetLength(0); i += 3)
            {
                if (BornDrift.Slope(g, i, j, Cell) >= holdTan * 0.8f) continue;
                if (i * Cell > 95f && i * Cell < 107f) continue; // the slide rule tips the bank top's snow onto its foot (the live drift does too)
                Assert.AreEqual(Amount, s[i, j], 0.02f, $"calm: even cover at point {i},{j}");
            }
        }

        [Test]
        public void SameInputSameSnow()
        {
            var a = Born(out _); var b = Born(out _);
            for (int j = 0; j < a.GetLength(1); j++) for (int i = 0; i < a.GetLength(0); i++) Assert.AreEqual(a[i, j], b[i, j], 0f);
        }

        // A born-drifted field should be close to a resting state of the live drift: run today's live DriftSim on it, and on the even
        // cover, for the same half hour of the same wind, and compare how much each changes (away from the upwind edge, which the
        // live drift always scours).
        [Test]
        public void BornFieldIsNearlyAFixedPointOfTheLiveDrift()
        {
            var g = Ground(); var born = Born(out _);
            float holdTan = Mathf.Tan(new DriftSettings().fallHoldDeg * Mathf.Deg2Rad);
            var even = new float[g.GetLength(0), g.GetLength(1)];
            for (int j = 0; j < g.GetLength(1); j++) for (int i = 0; i < g.GetLength(0); i++) even[i, j] = BornDrift.Slope(g, i, j, Cell) < holdTan ? Amount : 0f;
            float dBorn = LiveChange(g, born), dEven = LiveChange(g, even);
            Debug.Log($"live drift, 30 min of {Wind} m/s: born field moves {dBorn * 100f:0.00} cm per cell, even cover {dEven * 100f:0.00} cm (ratio {dBorn / dEven:0.00})");
            Assert.Less(dBorn, 0.35f * dEven, "the born field barely moves under the live drift");
        }

        // mean |change| of snow per 1 m drift cell between x = 30 and 150 m after 30 live steps of 60 s
        static float LiveChange(float[,] g, float[,] snow)
        {
            int K = 2, nx = g.GetLength(0) / K, nz = g.GetLength(1) / K;
            var d = new DriftSim(nx, nz, Cell * K); var st = new DriftSettings();
            for (int cj = 0; cj < nz; cj++) for (int ci = 0; ci < nx; ci++)
            {
                float gg = 0f, ss = 0f;
                for (int dj = 0; dj < K; dj++) for (int di = 0; di < K; di++) { gg += g[ci * K + di, cj * K + dj]; ss += snow[ci * K + di, cj * K + dj]; }
                int k = d.Index(ci, cj); d.Ground[k] = gg / (K * K); d.Snow[k] = ss / (K * K);
            }
            d.FinishGround();
            var start = (float[])d.Snow.Clone();
            for (int t = 0; t < 30; t++) d.Step(st, 60f, Vector2.right, Wind, 0f);
            double sum = 0; int n = 0;
            for (int cj = 0; cj < nz; cj++) for (int ci = 30; ci < 150; ci++) { int k = d.Index(ci, cj); sum += Mathf.Abs(d.Snow[k] - start[k]); n++; }
            return (float)(sum / n);
        }
    }
}
