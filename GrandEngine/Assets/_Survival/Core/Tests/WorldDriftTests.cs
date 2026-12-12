using NUnit.Framework;
using UnityEngine;

namespace GE.Survival.Core.Tests
{
    // WORLD-DRIFT: the slow coarse drift over the whole world (Core/WorldDrift.cs)
    public class WorldDriftTests
    {
        static readonly Vector2 East = new Vector2(1f, 0.3f);

        // n x n cells of 4 m: a ridge across the wind, 0.5 m of loose snow everywhere
        static WorldDrift Ridge(int n = 64, float snow = 0.5f)
        {
            var w = new WorldDrift(Vector2.zero, n, n, 4f);
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++)
            {
                float x = i * 4f, mid = n * 2f;
                int k = w.Index(i, j); w.Grid.Ground[k] = 12f * Mathf.Exp(-(x - mid) * (x - mid) / (2f * 20f * 20f)) + 0.02f * j;
                w.Grid.Snow[k] = snow;
            }
            w.Ready(); return w;
        }

        [Test]
        public void TheTotalIsKeptAndTheSnowMoves()
        {
            var w = Ridge(); double t0 = w.Total();
            for (int p = 0; p < 24; p++) w.Pass(DriftParams.Default, 3600f, East, 14f, 0f); // a day of a strong wind
            double t1 = w.Total(); float most = 0f;
            for (int k = 0; k < w.Born.Length; k++) most = Mathf.Max(most, Mathf.Abs(w.Grid.Snow[k] - w.Born[k]));
            Assert.That(System.Math.Abs(t1 - t0) / t0, Is.LessThan(1e-4), $"total {t0:0.000} -> {t1:0.000} (put back over the edge {w.PutBack:0.000})");
            Assert.That(most, Is.GreaterThan(0.2f), "the wind moved the snow (most change per cell)");
            Assert.That(w.GameSeconds, Is.EqualTo(24 * 3600.0).Within(1.0));
        }

        static DriftParams World() { var p = DriftParams.Default; p.windwardBoost = 0f; p.shelterMinDeg = 2f; return p; } // the world's own

        // the stripe question: on flat ground a centimetre of noise must not grow ripples (it did: 32 cm rms in a day, about 9 cells
        // apart whatever the cell, so a grid artefact); with no shelter from rises under 2 deg it stays smooth
        static float Ripples(float minDeg)
        {
            int n = 96; var w = new WorldDrift(Vector2.zero, n, n, 4f); var rng = new System.Random(7);
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) { int k = w.Index(i, j); w.Grid.Ground[k] = 0.002f * i; w.Grid.Snow[k] = 0.5f + 0.02f * (float)(rng.NextDouble() - 0.5); }
            w.Ready(); w.Calm = 0.2f; var dir = new Vector2(0.966f, -0.259f); var p = World(); p.shelterMinDeg = minDeg;
            for (int q = 0; q < 24; q++) w.Pass(p, 3600f, dir, 14f, 0f);
            // the ripples: the change less its mean over 9 x 9 cells (the slow scour from the bare upwind edge is not a ripple)
            float D(int i, int j) => w.Grid.Snow[w.Index(i, j)] - w.Born[w.Index(i, j)];
            double ss = 0; int m = 0;
            for (int j = n / 5; j < n - n / 5; j++) for (int i = n / 5; i < n - n / 5; i++)
            {
                float mean = 0f; for (int b = -4; b <= 4; b++) for (int a = -4; a <= 4; a++) mean += D(i + a, j + b); mean /= 81f;
                float d = D(i, j) - mean; ss += d * d; m++;
            }
            return Mathf.Sqrt((float)(ss / m));
        }

        // the stripe question: on flat ground 2 cm of noise grew ripples about 9 cells apart whatever the cell (a grid artefact:
        // a cm-high bump sheltered the next cell). With no shelter from rises under 2 deg they mostly go.
        [Test]
        public void FlatNoisySnowGrowsNoRipples()
        {
            float before = Ripples(0f), now = Ripples(2f);
            Assert.That(now, Is.LessThan(0.05f), $"ripples on flat ground after a day of 14 m/s: rms {now * 100f:0.0} cm (every rise sheltering: {before * 100f:0.0} cm)");
            Assert.That(now, Is.LessThan(before * 0.3f), $"{now * 100f:0.0} cm against {before * 100f:0.0} cm with every rise sheltering");
        }

        // CALM per game hour: a day at x1 (10 s passes), x60 (600 s) and x1440 (the 30 min cap) must end alike, as must the total
        static float DayRipples(float passDt, out double t0, out double t1)
        {
            int n = 48; var w = new WorldDrift(Vector2.zero, n, n, 4f); var rng = new System.Random(11);
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) { int k = w.Index(i, j); w.Grid.Ground[k] = 0.002f * i + 0.05f * (float)(rng.NextDouble() - 0.5); w.Grid.Snow[k] = 0.5f + 0.02f * (float)(rng.NextDouble() - 0.5); }
            w.Ready(); w.Calm = 1f; t0 = w.Grid.TotalSnow(); var dir = new Vector2(0.966f, -0.259f); var p = World();
            int passes = Mathf.RoundToInt(86400f / passDt); for (int q = 0; q < passes; q++) w.Pass(p, passDt, dir, 14f, 0f);
            t1 = w.Grid.TotalSnow();
            float D(int i, int j) => w.Grid.Snow[w.Index(i, j)] - w.Born[w.Index(i, j)];
            double ss = 0; int m = 0;
            for (int j = n / 5; j < n - n / 5; j++) for (int i = n / 5; i < n - n / 5; i++)
            {
                float mean = 0f; for (int b = -4; b <= 4; b++) for (int a = -4; a <= 4; a++) mean += D(i + a, j + b); mean /= 81f;
                float d = D(i, j) - mean; ss += d * d; m++;
            }
            return Mathf.Sqrt((float)(ss / m));
        }

        [Test]
        public void ADayGivesTheSameRipplesAtAnyTimeScale()
        {
            float x1 = DayRipples(10f, out double a0, out double a1), x60 = DayRipples(600f, out _, out _), x1440 = DayRipples(1800f, out double c0, out double c1);
            string all = $"ripples rms x1 {x1 * 100f:0.00} cm, x60 {x60 * 100f:0.00} cm, x1440 {x1440 * 100f:0.00} cm";
            Assert.That(Mathf.Abs(x60 - x1), Is.LessThan(Mathf.Max(0.005f, 0.25f * x1)), all);
            Assert.That(Mathf.Abs(x1440 - x1), Is.LessThan(Mathf.Max(0.005f, 0.25f * x1)), all);
            Assert.That(System.Math.Abs(a1 - a0) / a0, Is.LessThan(1e-3), "total kept at x1");
            Assert.That(System.Math.Abs(c1 - c0) / c0, Is.LessThan(1e-3), "total kept at x1440");
            UnityEngine.Debug.Log("CALM TIMESCALE " + all);
        }

        [Test]
        public void CalmShareIsPerGameHour()
        {
            float one = DriftGrid.CalmShare(1f, 3600f, out int r1), half = DriftGrid.CalmShare(1f, 1800f, out int r2), tiny = DriftGrid.CalmShare(1f, 10f, out int r3);
            Assert.That(one * r1, Is.EqualTo(1f).Within(1e-5f)); Assert.That(one, Is.LessThanOrEqualTo(0.2f + 1e-6f));
            Assert.That(half * r2, Is.EqualTo(0.5f).Within(1e-5f)); Assert.That(tiny * r3, Is.EqualTo(10f / 3600f).Within(1e-6f));
            Assert.That(DriftGrid.CalmShare(0f, 3600f, out int r0), Is.EqualTo(0f)); Assert.That(r0, Is.EqualTo(0));
        }

        [Test]
        public void WithTheWorldsShelterRuleTheLeeStillGains()
        {
            var w = Ridge(); int n = w.Nx, j = n / 2;
            for (int p = 0; p < 24; p++) w.Pass(World(), 3600f, East, 14f, 0f);
            float crest = w.Grid.Snow[w.Index(n / 2, j)], lee = 0f;
            for (int i = n / 2 + 2; i < n / 2 + 10; i++) lee = Mathf.Max(lee, w.Grid.Snow[w.Index(i, j)]);
            Assert.That(lee, Is.GreaterThan(0.6f), $"the lee holds more ({lee:0.00} m; crest {crest:0.00} m)");
            Assert.That(lee, Is.GreaterThan(crest + 0.1f), $"more in the lee than on the crest ({lee:0.00} against {crest:0.00} m)");
        }

        [Test]
        public void TheLeeOfTheRidgeGainsAndTheCrestLoses()
        {
            var w = Ridge(); int n = w.Nx, j = n / 2;
            for (int p = 0; p < 24; p++) w.Pass(DriftParams.Default, 3600f, East, 14f, 0f);
            float crest = w.Grid.Snow[w.Index(n / 2, j)], lee = 0f;
            for (int i = n / 2 + 2; i < n / 2 + 10; i++) lee = Mathf.Max(lee, w.Grid.Snow[w.Index(i, j)]);
            Assert.That(crest, Is.LessThan(0.5f), "the crest is scoured");
            Assert.That(lee, Is.GreaterThan(0.5f), "the lee holds more");
        }

        [Test]
        public void TheViewShowsTheBornSnowAtFirstAndKeepsTheVolumeOnThePoints()
        {
            var w = Ridge(32);
            Assert.That(w.View.Loose(37.3f, 51.1f, 0.42f), Is.EqualTo(0.42f).Within(1e-6f), "no drift yet: the point keeps its own snow");
            for (int p = 0; p < 12; p++) w.Pass(DriftParams.Default, 3600f, East, 14f, 0f);
            // points of 0.5 m, each with its born loose snow (here 0.5 m): their sum against the coarse field's
            double pts = 0; int m = 0; float pc = 0.5f; int np = Mathf.RoundToInt(32 * 4f / pc);
            for (int b = 0; b < np; b++) for (int a = 0; a < np; a++) { pts += w.View.Loose((a + 0.5f) * pc, (b + 0.5f) * pc, 0.5f); m++; }
            double coarse = w.Total() / (w.Nx * w.Nz);
            Assert.That(System.Math.Abs(pts / m - coarse) / coarse, Is.LessThan(0.02), $"mean on the points {pts / m:0.0000} m, on the coarse field {coarse:0.0000} m");
            float lowest = float.MaxValue; for (int b = 0; b < np; b++) for (int a = 0; a < np; a++) lowest = Mathf.Min(lowest, w.View.Loose((a + 0.5f) * pc, (b + 0.5f) * pc, 0.5f));
            Assert.That(lowest, Is.GreaterThanOrEqualTo(0f));
        }

        [Test]
        public void ThePackedCrustStaysAndAPlayersChangeIsKept()
        {
            var d = new GroundData(Vector2.zero, 5, 5, 0.5f);
            for (int j = 0; j < 5; j++) for (int i = 0; i < 5; i++) { d.SetGenerated(i, j, 1f, 0.5f, GroundKind.FrozenSoil); d.SetGeneratedPacked(i, j, 0.15f); }
            int n = d.Index(2, 2);
            d.SetSnow(2, 2, d.LooseLayer[n] - 0.1f, d.PackedLayer[n]); // the player took 10 cm of loose snow here
            Assert.That(d.RegenerateLoose(n, 0.6f), Is.True);
            Assert.That(d.PackedLayer[n], Is.EqualTo(0.15f).Within(1e-6f), "the crust is not moved by the drift");
            Assert.That(d.LooseLayer[n], Is.EqualTo(0.5f).Within(1e-5f), "0.6 drifted, less the 10 cm the player took");
            Assert.That(d.Edits.Count, Is.EqualTo(1), "only the player's point is an edit");
            int m = d.Index(1, 1); d.RegenerateLoose(m, 0.6f);
            Assert.That(d.LooseLayer[m], Is.EqualTo(0.6f).Within(1e-5f)); Assert.That(d.PackedLayer[m], Is.EqualTo(0.15f).Within(1e-6f));
            Assert.That(d.Edits.Count, Is.EqualTo(1), "a drifted point is not an edit");
            Assert.That(d.RegenerateLoose(m, 0.605f, 0.01f), Is.False, "under the write step: not redrawn yet");
        }

        [Test]
        public void APassIsSpreadOverFramesInsideTheBudget()
        {
            var w = Ridge(250); var s = new WorldDriftSettings { budgetMs = 0.2f, passSeconds = 10f }; w.Prepare(East);
            // warm-up: one whole pass first (the JIT and first-touch costs of every path), then a GC, then the measured pass.
            // The promise is unchanged (p99, mean, worst frame); only the first-run cost, which a game pays once at load, is out.
            int warm = 0; while (w.View.Version < 2 && warm < 5000) { w.Tick(DriftParams.Default, s, 1f, 1f / 60f, East, 14f, 0f); warm++; }
            Assert.That(w.Passes, Is.EqualTo(1), "the warm-up pass ran");
            System.GC.Collect(); System.GC.WaitForPendingFinalizers();
            w.Tick(DriftParams.Default, s, 1f, 1f / 60f, East, 14f, 0f);
            w.WorstFrameMs = 0f; int frames = 1;
            var ms = new System.Collections.Generic.List<float>();
            while (w.View.Version < 3 && frames < 5000) { w.Tick(DriftParams.Default, s, 60f / 60f, 1f / 60f, East, 14f, 0f); ms.Add(w.FrameMs); frames++; }
            ms.Sort(); float p99 = ms[(int)(0.99f * (ms.Count - 1))], mean = 0f; foreach (var m in ms) mean += m; mean /= ms.Count;
            Assert.That(w.Passes, Is.EqualTo(2)); Assert.That(w.View.Version, Is.EqualTo(3), "the view is published after the pass");
            Assert.That(frames, Is.InRange(400, 900), $"one pass took {frames} frames at 60 fps (about 10 s wanted)");
            string said = $"frames p99 {p99:0.000} ms, mean {mean:0.000} ms, worst {w.WorstFrameMs:0.000} ms (the editor's own hiccups); a whole pass {w.LastPassMs:0.0} ms";
            Assert.That(p99, Is.LessThan(0.35f), said); Assert.That(mean, Is.LessThan(0.25f), said); Assert.That(w.WorstFrameMs, Is.LessThan(3f), said);
            TestContext.WriteLine(said);
        }
    }
}
