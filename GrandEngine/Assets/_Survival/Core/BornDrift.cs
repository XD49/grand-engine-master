using System;
using System.Diagnostics;
using System.Threading.Tasks;
using UnityEngine;

namespace GE.Survival.Core
{
    // How long and how finely the generator lets the prevailing wind work before the player arrives.
    [Serializable]
    public sealed class BornDriftSettings
    {
        [Tooltip("Hours of the prevailing wind the snow has already seen (more = deeper lee piles, barer crests, until the windward snow runs out)")]
        public float hours = 8f;
        [Tooltip("Ground points per side in one drift cell (2 = 1 m at 0.5 m points, as the live drift)")] [Range(1, 4)] public int pointsPerCell = 2;
        [Tooltip("The coarsest level's cell, m: most of the moving is done there, where it is cheap")] public float coarsestCell = 4f;
        [Tooltip("Steps on the coarsest level at least (they share all the hours)")] [Min(1)] public int coarseSteps = 40;
        [Tooltip("Steps on each finer level at least (they share the polish hours)")] [Min(0)] public int fineSteps = 4;
        [Tooltip("Extra hours of wind on each finer level, to settle the finer shape")] public float polishHours = 0.05f;
        [Tooltip("One step may drop at most this share of a cell's width of snow from the open-ground load (more steps when the wind is strong); big steps make false dunes")]
        public float maxDropShare = 0.2f;
        [Tooltip("Steps per level at most (caps the cost in a gale)")] [Min(1)] public int maxSteps = 240;
        [Tooltip("Relaxing passes after each step at most (each slides what is over the angle of repose)")] [Min(2)] public int relaxPasses = 6;
        [Tooltip("Run the shelter rows on several threads (same result, faster)")] public bool threads = true;
        [Tooltip("Feed a full load in at the upwind edge (as if open snow lay beyond). Off: the edge scours like the live drift's; give the grid a margin instead. On can pile without end where the edge is a lee")]
        public bool feedUpwindEdge = false;
        [Tooltip("Slope passes over all the ground points at the end")] [Min(0)] public int pointPasses = 4;
        [Tooltip("Then passes over only the rows still sliding (cliff edges), at most")] [Min(0)] public int pointPassesMax = 30;
    }

    public struct BornDriftReport
    {
        public double Ms, CoarseMs, FineMs, PointMs;
        public int Levels, DriftCellsFine, StepsRun;
        public double SnowIn, SnowOut;       // m^3 of snow, before and after
        public float MaxOverRepose;         // the worst rise over the angle of repose left between two points, m
        public int OverRepose2cm; public long Points; // neighbour pairs still more than 2 cm over repose (steep cliff edges), of all points
        public float MinDepth, MaxDepth;
        public override string ToString() =>
            $"born drift {Ms:0} ms (coarse {CoarseMs:0}, fine {FineMs:0}, points {PointMs:0}); {Levels} levels, {DriftCellsFine} fine drift cells, {StepsRun} steps; " +
            $"snow {SnowIn:0.0} -> {SnowOut:0.0} m3; depth {MinDepth:0.00}..{MaxDepth:0.00} m; worst rise over repose {MaxOverRepose * 100f:0.0} cm ({OverRepose2cm} of {Points} points over by 2+ cm)";
    }

    // Born-drifted snow: the snow the world starts with, already shaped by one prevailing wind. Pure, no scene: a ground height
    // grid in, the snow depth per ground point out. It runs the live drift's own rules (DriftGrid: shelter, carry, the upwind
    // sweep, the slide) for many hours of wind with big steps, coarse first (4 m cells) and then finer (2 m, 1 m) to polish, so the
    // result is close to a resting state of the live drift: windward faces and crests scoured, lee hollows filled.
    // Kept: the total snow (whatever blows off the grid edge or is fed in at the upwind edge is put back in proportion), and the
    // angle of repose (relaxed between every step and once more on the ground points).
    // Runs once at generation; never per frame.
    public static class BornDrift
    {
        // ground[i, j]: height of point (i, j), i along x, spaced `cell` m. windToward: the xz direction the wind blows to.
        // snowAmount: the even depth that fell, m (it lands only where the ground is under fallHoldDeg).
        public static float[,] Make(float[,] ground, float cell, Vector2 windToward, float windMs, float snowAmount,
                                    in DriftParams p, BornDriftSettings b, out BornDriftReport rep)
        {
            int nx = ground.GetLength(0), nz = ground.GetLength(1);
            var cover = new float[nx, nz];
            float holdTan = Mathf.Tan(Mathf.Clamp(p.fallHoldDeg, 1f, 89f) * Mathf.Deg2Rad);
            for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++) cover[i, j] = Slope(ground, i, j, cell) < holdTan ? snowAmount : 0f;
            return Make(ground, cell, windToward, windMs, cover, p, b, out rep);
        }

        // the same, from any starting cover (e.g. deeper snow farther out); the cover's total is what is kept
        public static float[,] Make(float[,] ground, float cell, Vector2 windToward, float windMs, float[,] startCover,
                                    in DriftParams p, BornDriftSettings b, out BornDriftReport rep)
        {
            var sw = Stopwatch.StartNew(); rep = default;
            int nx = ground.GetLength(0), nz = ground.GetLength(1);
            if (startCover.GetLength(0) != nx || startCover.GetLength(1) != nz) throw new ArgumentException("cover and ground differ in size");
            var dir = DriftGrid.WindDir(windToward);
            double target = 0; for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++) target += startCover[i, j];
            rep.SnowIn = target * cell * cell;

            // the finest drift grid: the average of each K x K block of points
            int K = Mathf.Max(1, b.pointsPerCell), fx = (nx + K - 1) / K, fz = (nz + K - 1) / K;
            if (fx < 2 || fz < 2) throw new ArgumentException("ground grid too small");
            var fine = new DriftGrid(fx, fz, cell * K);
            for (int cj = 0; cj < fz; cj++) for (int ci = 0; ci < fx; ci++)
            {
                double g = 0, s = 0; int c = 0;
                for (int dj = 0; dj < K; dj++) for (int di = 0; di < K; di++)
                {
                    int i = ci * K + di, j = cj * K + dj; if (i >= nx || j >= nz) continue;
                    g += ground[i, j]; s += startCover[i, j]; c++;
                }
                int k = fine.Index(ci, cj); fine.Ground[k] = (float)(g / c); fine.Snow[k] = (float)(s / c);
            }
            fine.FinishGround();
            rep.DriftCellsFine = fx * fz;

            // the pyramid, fine to coarse (each level halves the cells per side)
            var levels = new System.Collections.Generic.List<DriftGrid> { fine };
            var starts = new System.Collections.Generic.List<float[]> { null }; // each level's snow before the wind (the finest's is not needed)
            while (levels[levels.Count - 1].Cell * 2f <= b.coarsestCell + 1e-4f && levels[levels.Count - 1].Nx >= 8 && levels[levels.Count - 1].Nz >= 8)
            {
                var a = levels[levels.Count - 1];
                var c = new DriftGrid((a.Nx + 1) / 2, (a.Nz + 1) / 2, a.Cell * 2f);
                for (int cj = 0; cj < c.Nz; cj++) for (int ci = 0; ci < c.Nx; ci++)
                {
                    float g = 0f, s = 0f; int n = 0;
                    for (int dj = 0; dj < 2; dj++) for (int di = 0; di < 2; di++)
                    {
                        int i = ci * 2 + di, j = cj * 2 + dj; if (i >= a.Nx || j >= a.Nz) continue;
                        int k = a.Index(i, j); g += a.Ground[k]; s += a.Snow[k]; n++;
                    }
                    int kc = c.Index(ci, cj); c.Ground[kc] = g / n; c.Snow[kc] = s / n;
                }
                c.FinishGround();
                levels.Add(c);
                starts.Add((float[])c.Snow.Clone());
            }
            rep.Levels = levels.Count;

            // coarsest: all the hours
            var t0 = sw.Elapsed.TotalMilliseconds;
            var top = levels[levels.Count - 1];
            Run(top, p, b, dir, windMs, b.hours * 3600f, b.coarseSteps, b.relaxPasses, ref rep);
            rep.CoarseMs = sw.Elapsed.TotalMilliseconds - t0;

            // finer levels: take the shape down, then polish
            t0 = sw.Elapsed.TotalMilliseconds;
            for (int l = levels.Count - 2; l >= 0; l--)
            {
                Down(levels[l + 1], starts[l + 1], levels[l]);
                Run(levels[l], p, b, dir, windMs, b.polishHours * 3600f, b.fineSteps, 2, ref rep); // two slides a step, as live
            }
            // settle the slope on the finest drift grid (flat arrays, a quarter of the points) before going to the points
            float riseF = Mathf.Tan(Mathf.Clamp(p.reposeDeg, 5f, 85f) * Mathf.Deg2Rad) * fine.Cell;
            for (int pass = 0; pass < 4 * b.relaxPasses; pass++) if (fine.Relax(riseF) < 1e-4f) break;
            rep.FineMs = sw.Elapsed.TotalMilliseconds - t0;

            // onto the ground points: the snow SURFACE bilinear from the drift cells' centres (so small bumps of the finer ground sink
            // into the snow instead of lifting it), depth = surface - ground; bare where the drift left no snow around. Then the
            // total is put back and the slope relaxed again.
            t0 = sw.Elapsed.TotalMilliseconds;
            var outp = new float[nx, nz]; float half = (K - 1) * 0.5f;
            for (int j = 0; j < nz; j++)
            {
                float fj = (j - half) / K;
                for (int i = 0; i < nx; i++)
                {
                    float fi = (i - half) / K;
                    outp[i, j] = Sample(fine.Snow, fine, fi, fj) < 1e-3f ? 0f : Mathf.Max(0f, SampleTop(fine, fi, fj) - ground[i, j]);
                }
            }
            Rescale(outp, target);
            float riseP = Mathf.Tan(Mathf.Clamp(p.reposeDeg, 5f, 85f) * Mathf.Deg2Rad) * cell;
            RelaxPoints(ground, outp, riseP, b.pointPasses, b.pointPassesMax);
            rep.PointMs = sw.Elapsed.TotalMilliseconds - t0;

            double sum = 0; float mn = float.MaxValue, mx = 0f;
            for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++) { float d = outp[i, j]; sum += d; if (d < mn) mn = d; if (d > mx) mx = d; }
            rep.SnowOut = sum * cell * cell; rep.MinDepth = mn; rep.MaxDepth = mx;
            rep.MaxOverRepose = WorstOverRepose(ground, outp, riseP, out rep.OverRepose2cm); rep.Points = (long)nx * nz;
            rep.Ms = sw.Elapsed.TotalMilliseconds;
            return outp;
        }

        // `steps` live-drift steps sharing `seconds` of wind, the edges' gain and loss put back, the slope relaxed after each
        static void Run(DriftGrid g, in DriftParams p, BornDriftSettings b, Vector2 dir, float windMs, float seconds, int steps, int relaxPasses, ref BornDriftReport rep)
        {
            if (steps <= 0 || seconds <= 0f) return;
            double keep = g.TotalSnow();
            float over = Mathf.Max(0f, windMs * (1f + p.windwardBoost * 0.25f) - p.thresholdMs), load = p.carryPerMs3 * over * over * over;
            if (load > 0f) steps = Mathf.Clamp(Mathf.CeilToInt(seconds * load / (b.maxDropShare * g.Cell * g.Cell)), steps, Mathf.Max(steps, b.maxSteps));
            float dt = seconds / steps, rise = Mathf.Tan(Mathf.Clamp(p.reposeDeg, 5f, 85f) * Mathf.Deg2Rad) * g.Cell;
            for (int s = 0; s < steps; s++)
            {
                Shelter(g, p, dir, windMs, b.threads);
                g.Sweep(p, dt, dir, b.feedUpwindEdge);
                Rescale(g.Snow, keep);
                for (int r = 0; r < relaxPasses; r++) if (g.Relax(rise) < 1e-4f) break;
                rep.StepsRun++;
            }
            g.LostOffEdge = 0f;
        }

        static void Shelter(DriftGrid g, in DriftParams p, Vector2 dir, float windMs, bool threads)
        {
            if (!threads || g.Nz < 64) { g.ShelterAndCarry(p, dir, windMs, 0, g.Nz); return; }
            const int band = 16; int bands = (g.Nz + band - 1) / band; var pp = p;
            Parallel.For(0, bands, bi => g.ShelterAndCarry(pp, dir, windMs, bi * band, Mathf.Min(g.Nz, (bi + 1) * band)));
        }

        // a coarse level's CHANGE onto the next finer one (bilinear), added to the finer level's own start, so its sharper detail
        // (a bank, a gully) is kept where the wind did not touch it; the mean depth is kept
        static void Down(DriftGrid c, float[] cStart, DriftGrid f)
        {
            var delta = new float[c.Snow.Length]; for (int k = 0; k < delta.Length; k++) delta[k] = c.Snow[k] - cStart[k];
            for (int j = 0; j < f.Nz; j++)
            {
                float cj = (j + 0.5f) * 0.5f - 0.5f;
                for (int i = 0; i < f.Nx; i++) { int k = f.Index(i, j); f.Snow[k] = Mathf.Max(0f, f.Snow[k] + Sample(delta, c, (i + 0.5f) * 0.5f - 0.5f, cj)); }
            }
            double now = f.TotalSnow(), want = c.TotalSnow() * ((double)f.Nx * f.Nz) / ((double)c.Nx * c.Nz);
            if (now > 1e-9) { float m = (float)(want / now); for (int k = 0; k < f.Snow.Length; k++) f.Snow[k] *= m; }
        }

        static float Sample(float[] a, DriftGrid g, float fi, float fj)
        {
            fi = Mathf.Clamp(fi, 0f, g.Nx - 1); fj = Mathf.Clamp(fj, 0f, g.Nz - 1);
            int i0 = Mathf.Min((int)fi, g.Nx - 2), j0 = Mathf.Min((int)fj, g.Nz - 2); float u = fi - i0, v = fj - j0;
            int k = g.Index(i0, j0);
            return Mathf.Lerp(Mathf.Lerp(a[k], a[k + 1], u), Mathf.Lerp(a[k + g.Nx], a[k + g.Nx + 1], u), v);
        }
        static float SampleTop(DriftGrid g, float fi, float fj)
        {
            fi = Mathf.Clamp(fi, 0f, g.Nx - 1); fj = Mathf.Clamp(fj, 0f, g.Nz - 1);
            int i0 = Mathf.Min((int)fi, g.Nx - 2), j0 = Mathf.Min((int)fj, g.Nz - 2); float u = fi - i0, v = fj - j0;
            int k = g.Index(i0, j0);
            float a = g.Ground[k] + g.Snow[k], b = g.Ground[k + 1] + g.Snow[k + 1];
            float c = g.Ground[k + g.Nx] + g.Snow[k + g.Nx], d = g.Ground[k + g.Nx + 1] + g.Snow[k + g.Nx + 1];
            return Mathf.Lerp(Mathf.Lerp(a, b, u), Mathf.Lerp(c, d, u), v);
        }

        static void Rescale(float[] s, double want)
        {
            double now = 0; for (int k = 0; k < s.Length; k++) now += s[k];
            if (now <= 1e-9) return; float m = (float)(want / now); for (int k = 0; k < s.Length; k++) s[k] *= m;
        }
        static void Rescale(float[,] s, double want)
        {
            int nx = s.GetLength(0), nz = s.GetLength(1); double now = 0;
            for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++) now += s[i, j];
            if (now <= 1e-9) return; float m = (float)(want / now);
            for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++) s[i, j] *= m;
        }

        // the live slide rule on the ground points (same half-the-excess move as DriftGrid.Relax): `full` passes over every row, then
        // more passes over only the rows that still moved (cliff edges), until nothing moves or `most` passes
        static void RelaxPoints(float[,] g, float[,] s, float maxRise, int full, int most)
        {
            int nx = g.GetLength(0), nz = g.GetLength(1);
            var dirty = new bool[nz + 1]; var next = new bool[nz + 1];
            for (int j = 0; j < nz; j++) dirty[j] = true;
            for (int pass = 0; pass < Mathf.Max(full, most); pass++)
            {
                bool any = false; System.Array.Clear(next, 0, next.Length);
                for (int j = 0; j < nz; j++)
                {
                    if (pass >= full && !dirty[j] && !(j > 0 && dirty[j - 1])) continue;
                    for (int i = 0; i < nx; i++)
                    {
                        if (i + 1 < nx && SlidePair(g, s, i, j, i + 1, j, maxRise) > 1e-4f) { next[j] = true; any = true; }
                        if (j + 1 < nz && SlidePair(g, s, i, j, i, j + 1, maxRise) > 1e-4f) { next[j] = next[j + 1] = true; any = true; }
                    }
                }
                if (!any) break;
                var t = dirty; dirty = next; next = t;
            }
        }
        static float SlidePair(float[,] g, float[,] s, int ia, int ja, int ib, int jb, float maxRise)
        {
            float d = g[ia, ja] + s[ia, ja] - g[ib, jb] - s[ib, jb];
            if (d > maxRise && s[ia, ja] > 0f) { float m = Mathf.Min(s[ia, ja], (d - maxRise) * 0.5f); s[ia, ja] -= m; s[ib, jb] += m; return m; }
            if (-d > maxRise && s[ib, jb] > 0f) { float m = Mathf.Min(s[ib, jb], (-d - maxRise) * 0.5f); s[ib, jb] -= m; s[ia, ja] += m; return m; }
            return 0f;
        }

        // the worst place where the snow surface between two neighbours rises more than repose allows, and snow could still slide
        public static float WorstOverRepose(float[,] g, float[,] s, float maxRise, out int over2cm)
        {
            int nx = g.GetLength(0), nz = g.GetLength(1); float worst = 0f; over2cm = 0;
            for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++)
            {
                if (i + 1 < nx) { float o = Over(g, s, i, j, i + 1, j, maxRise); worst = Mathf.Max(worst, o); if (o > 0.02f) over2cm++; }
                if (j + 1 < nz) { float o = Over(g, s, i, j, i, j + 1, maxRise); worst = Mathf.Max(worst, o); if (o > 0.02f) over2cm++; }
            }
            return worst;
        }
        static float Over(float[,] g, float[,] s, int ia, int ja, int ib, int jb, float maxRise)
        {
            float d = g[ia, ja] + s[ia, ja] - g[ib, jb] - s[ib, jb];
            if (d > maxRise && s[ia, ja] > 1e-4f) return Mathf.Min(s[ia, ja], d - maxRise);
            if (-d > maxRise && s[ib, jb] > 1e-4f) return Mathf.Min(s[ib, jb], -d - maxRise);
            return 0f;
        }

        public static float Slope(float[,] a, int i, int j, float cell)
        {
            int nx = a.GetLength(0), nz = a.GetLength(1);
            int i0 = Math.Max(i - 1, 0), i1 = Math.Min(i + 1, nx - 1), j0 = Math.Max(j - 1, 0), j1 = Math.Min(j + 1, nz - 1);
            float gx = (a[i1, j] - a[i0, j]) / ((i1 - i0) * cell), gz = (a[i, j1] - a[i, j0]) / ((j1 - j0) * cell);
            return Mathf.Sqrt(gx * gx + gz * gz);
        }
    }
}
