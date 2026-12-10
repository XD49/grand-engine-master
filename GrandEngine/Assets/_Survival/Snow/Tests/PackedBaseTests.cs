using GE.Survival.Core;
using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Snow.Tests
{
    // PACKED-BASE: born snow is a packed base (the older wind-packed crust the wind cannot move) under the loose snow the drift moves.
    // Scoured ground shows the crust, not the ground; only exposed scoured points (crests, windward tops) and steep rock are bare.
    // The same test ground as BornDriftTests: 160 x 60 m, a 10 m ridge across the wind at x = 50 m, a 2.5 m bank at x = 100 m.
    public class PackedBaseTests
    {
        const float Cell = 0.5f, Amount = 0.4f, Wind = 15f, Depth = 0.15f;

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
        static BornDriftSettings Settings(float depth = Depth, float thinTo = -1f)
        {
            var b = new BornDriftSettings(); b.packedBase.depth = depth;
            if (thinTo > 0f) { b.packedBase.thinFrom = thinTo - 0.01f; b.packedBase.thinTo = thinTo; }
            return b;
        }
        static float[,] Born(float[,] g, BornDriftSettings b, out float[,] packed, out BornDriftReport r)
            => BornDrift.Make(g, Cell, Vector2.right, Wind, BornDrift.EvenCover(g, Cell, Amount, P), P, b, out packed, out r);

        static float Band(float[,] s, float x0, float x1)
        {
            int nz = s.GetLength(1); double sum = 0; int n = 0;
            for (int i = Mathf.RoundToInt(x0 / Cell); i < Mathf.RoundToInt(x1 / Cell); i++) for (int j = 0; j < nz; j++) { sum += s[i, j]; n++; }
            return (float)(sum / n);
        }

        static float[,] Slice(float[,] a, float x0, float x1)
        {
            int i0 = Mathf.RoundToInt(x0 / Cell), i1 = Mathf.RoundToInt(x1 / Cell), nz = a.GetLength(1); var o = new float[i1 - i0, nz];
            for (int j = 0; j < nz; j++) for (int i = i0; i < i1; i++) o[i - i0, j] = a[i, j];
            return o;
        }

        // the share of points under 45 degrees with less snow than the bare line
        static float BareWalkable(float[,] g, float[,] s, float bareUnder, out float bareAll)
        {
            float t45 = Mathf.Tan(45f * Mathf.Deg2Rad); int walk = 0, bare = 0, all = 0, bareA = 0;
            for (int j = 0; j < g.GetLength(1); j++) for (int i = 0; i < g.GetLength(0); i++)
            {
                all++; bool b = s[i, j] < bareUnder; if (b) bareA++;
                if (BornDrift.Slope(g, i, j, Cell) >= t45) continue;
                walk++; if (b) bare++;
            }
            bareAll = bareA / (float)all; return bare / (float)walk;
        }

        [Test]
        public void BareShareIsInsideTheTarget()
        {
            var g = Ground();
            var loose = BornDrift.Make(g, Cell, Vector2.right, Wind, BornDrift.EvenCover(g, Cell, Amount, P), P, Settings(0f), out _, out var r0);
            var s = Born(g, Settings(), out var packed, out var r);
            float bareUnder = new PackedBaseSettings().bareUnder;
            float wasBare = BareWalkable(g, loose, bareUnder, out _), bare = BareWalkable(g, s, bareUnder, out float bareAll);
            Debug.Log($"PACKED-BASE test ground: bare {bare * 100f:0.0}% of the walkable points ({bareAll * 100f:0.0}% of all), all loose {wasBare * 100f:0.0}%\n  packed: {r}\n  all loose: {r0}");
            Assert.Greater(bare, 0.02f, "the sharpest crest is still bare");
            Assert.Less(bare, 0.10f, "at most a tenth of the walkable ground is bare");
            Assert.Less(bare, 0.5f * wasBare, "far less bare than the all-loose born field");
            Assert.Less(Band(s, 49f, 51f), bareUnder, "the ridge crest is bare");
            float face = Band(s, 30f, 37f), faceBare = BareWalkable(Slice(g, 30f, 37f), Slice(s, 30f, 37f), bareUnder, out _); // the upper face, within ~10 m of the crest, may go bare
            Assert.Greater(face, 0.6f * Depth, $"the lower windward face is scoured to the crust, not to the ground (mean {face:0.000} m)");
            Assert.Less(faceBare, 0.05f, $"hardly any bare ground on the lower windward face ({faceBare * 100f:0.0}%)");
        }

        [Test]
        public void TheDriftNeverMovesThePackedBase()
        {
            // no stripping (exposure never reaches 100): the packed base out is exactly the base in, everywhere
            var g = Ground(); var cover = BornDrift.EvenCover(g, Cell, Amount, P);
            var s = BornDrift.Make(g, Cell, Vector2.right, Wind, cover, P, Settings(Depth, 100f), out var packed, out var r);
            for (int j = 0; j < g.GetLength(1); j++) for (int i = 0; i < g.GetLength(0); i++)
            {
                Assert.AreEqual(Mathf.Min(cover[i, j], Depth), packed[i, j], 0f, $"packed at {i},{j}");
                Assert.GreaterOrEqual(s[i, j], packed[i, j], $"the total holds the packed base at {i},{j}");
            }
            Assert.AreEqual(0.0, r.StrippedM3, 0.0);
            Assert.AreEqual(r.SnowIn, r.SnowOut, r.SnowIn * 1e-4, "total snow in = out");
            Assert.GreaterOrEqual(Band(s, 36f, 47f), Depth * 0.999f, "the windward face keeps its full crust");
            Assert.Less(Band(s, 36f, 47f) - Band(packed, 36f, 47f), 0.5f * (Amount - Depth), "but its loose snow is scoured");

            // with stripping: the crust only ever thins, and only where the wind took all the loose snow
            s = Born(g, Settings(), out packed, out r);
            float bareUnder = new PackedBaseSettings().bareUnder;
            for (int j = 0; j < g.GetLength(1); j++) for (int i = 0; i < g.GetLength(0); i++)
            {
                float base0 = Mathf.Min(cover[i, j], Depth);
                Assert.LessOrEqual(packed[i, j], base0 + 1e-6f);
                if (packed[i, j] < base0 - 1e-6f) Assert.Less(s[i, j] - packed[i, j], bareUnder * 1.5f, $"crust stripped only where scoured, {i},{j}");
            }
            Assert.Greater(r.StrippedM3, 0.0, "the crest's crust is stripped");
            Assert.AreEqual(r.SnowIn, r.SnowOut, r.SnowIn * 1e-4, "total snow in = out (the stripped crust joins the loose snow)");
        }

        [Test]
        public void SlopeLimitStillHolds()
        {
            var g = Ground(); Born(g, Settings(), out _, out var r);
            Assert.Less(r.MaxOverRepose, 0.02f, "no loose snow left steeper than the angle of repose over the packed base");
        }

        [Test]
        public void NoPackedBaseIsBornDriftAsItWas()
        {
            var g = Ground();
            var old = BornDrift.Make(g, Cell, Vector2.right, Wind, Amount, P, new BornDriftSettings(), out _);
            var now = Born(g, Settings(0f), out var packed, out _);
            for (int j = 0; j < g.GetLength(1); j++) for (int i = 0; i < g.GetLength(0); i++) { Assert.AreEqual(old[i, j], now[i, j], 0f); Assert.AreEqual(0f, packed[i, j]); }
        }

        // the loose snow of the born field barely moves under the live drift over ground + packed (the live grid keeps packed apart)
        [Test]
        public void BornFieldIsNearlyAFixedPointOfTheLiveDrift()
        {
            var g = Ground(); var cover = BornDrift.EvenCover(g, Cell, Amount, P);
            var s = Born(g, Settings(), out var packed, out _);
            int nx = g.GetLength(0), nz = g.GetLength(1);
            var floor = new float[nx, nz]; var loose = new float[nx, nz]; var even = new float[nx, nz];
            for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++)
            { floor[i, j] = g[i, j] + packed[i, j]; loose[i, j] = s[i, j] - packed[i, j]; even[i, j] = Mathf.Max(0f, cover[i, j] - packed[i, j]); }
            float dBorn = LiveChange(floor, loose), dEven = LiveChange(floor, even);
            Debug.Log($"PACKED-BASE live drift, 30 min of {Wind} m/s: born loose snow moves {dBorn * 100f:0.00} cm per cell, even loose cover {dEven * 100f:0.00} cm (ratio {dBorn / dEven:0.00})");
            Assert.Less(dBorn, 0.35f * dEven, "the born field barely moves under the live drift");
        }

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
