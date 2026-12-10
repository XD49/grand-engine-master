using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.World.EditorTools
{
    // WORLD-DRIFT seam stage, the stripe question: on flat ground with a little seeded noise, does the coarse drift grow
    // ripples whose spacing follows the CELL (a grid artefact) or the metres (physics)? Logs "STRIPES ..." lines.
    public static class StripeProbe
    {
        public struct Result { public float Rms, Ripple, WaveAlong, WaveAcross, Aniso; }

        // sweepMode 0 steady wind; 1 the wind swings +-3 deg every other pass (a different sweep order and split each pass); 2 a random +-5 deg
        public static Result Run(float cell, float sizeM, float calm, int passes, Vector2 toward, float windMs, int seed, int sweepMode = 0, float minDeg = 0f, int smooth = 0, float slopeDeg = 0.1f, float noise = 0.02f, float fullDeg = 12f, float passDt = 3600f, float boost = 0f)
        {
            int n = Mathf.RoundToInt(sizeM / cell); var w = new WorldDrift(Vector2.zero, n, n, cell); var rng = new System.Random(seed);
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++) { int k = w.Index(i, j); w.Grid.Ground[k] = -Mathf.Tan(slopeDeg * Mathf.Deg2Rad) * cell * i; w.Grid.Snow[k] = Mathf.Max(0f, 0.5f + noise * (float)(rng.NextDouble() - 0.5)); }
            w.Ready(); w.Calm = calm; var dp = DriftParams.Default; dp.windwardBoost = boost; dp.shelterMinDeg = minDeg; dp.shelterSmooth = smooth; dp.shelterFullDeg = fullDeg;
            for (int p = 0; p < passes; p++)
            {
                float turn = sweepMode == 1 ? (p % 2 == 0 ? 3f : -3f) : sweepMode == 2 ? (float)(rng.NextDouble() * 10.0 - 5.0) : 0f;
                w.Pass(dp, passDt, (Vector2)(Quaternion.Euler(0f, 0f, turn) * toward), windMs, 0f);
            }
            // the change, inner 60% only (away from the edges)
            int a = n / 5, b = n - n / 5; double ss = 0; int m = 0; var dir = toward.normalized;
            float[] d = new float[n * n]; for (int k = 0; k < d.Length; k++) d[k] = w.Grid.Snow[k] - w.Born[k];
            double rs = 0;
            for (int j = a; j < b; j++) for (int i = a; i < b; i++)
            {
                ss += d[w.Index(i, j)] * d[w.Index(i, j)]; m++;
                float mean = 0f; for (int y = -4; y <= 4; y++) for (int x = -4; x <= 4; x++) mean += d[w.Index(i + x, j + y)]; mean /= 81f;
                rs += (d[w.Index(i, j)] - mean) * (d[w.Index(i, j)] - mean);
            }
            // mean spacing by sign changes of the change (less its local mean) along a line in the wind's way and across it
            float Wave(Vector2 u)
            {
                int cross = 0; float len = 0f; float step = cell * 0.5f;
                for (int line = 0; line < 40; line++)
                {
                    var perp = new Vector2(-u.y, u.x); var c = new Vector2(n * cell * 0.5f, n * cell * 0.5f) + perp * ((line - 20) * cell * 1.3f);
                    float prev = 0f; bool have = false;
                    for (float t = -0.3f * n * cell; t <= 0.3f * n * cell; t += step)
                    {
                        var q = c + u * t; float v = Sample(w, d, q) - Mean(w, d, q, 6); if (have && Mathf.Sign(v) != Mathf.Sign(prev)) cross++; prev = v; have = true; len += step;
                    }
                }
                return cross > 0 ? 2f * len / cross : float.PositiveInfinity;
            }
            float gx = 0f, gz = 0f; var pu = new Vector2(-dir.y, dir.x);
            for (int j = a; j < b; j++) for (int i = a; i < b; i++)
            {
                var q = new Vector2((i + 0.5f) * cell, (j + 0.5f) * cell);
                gx += Mathf.Abs(Sample(w, d, q + dir * cell) - Sample(w, d, q)); gz += Mathf.Abs(Sample(w, d, q + pu * cell) - Sample(w, d, q));
            }
            return new Result { Rms = Mathf.Sqrt((float)(ss / m)), Ripple = Mathf.Sqrt((float)(rs / m)), WaveAlong = Wave(dir), WaveAcross = Wave(pu), Aniso = gx / Mathf.Max(1e-9f, gz) };
        }
        static float Sample(WorldDrift w, float[] d, Vector2 q)
        {
            float fx = q.x / w.Cell - 0.5f, fz = q.y / w.Cell - 0.5f; int i = Mathf.Clamp(Mathf.FloorToInt(fx), 0, w.Nx - 2), j = Mathf.Clamp(Mathf.FloorToInt(fz), 0, w.Nz - 2);
            float tx = Mathf.Clamp01(fx - i), tz = Mathf.Clamp01(fz - j);
            return Mathf.Lerp(Mathf.Lerp(d[w.Index(i, j)], d[w.Index(i + 1, j)], tx), Mathf.Lerp(d[w.Index(i, j + 1)], d[w.Index(i + 1, j + 1)], tx), tz);
        }
        static float Mean(WorldDrift w, float[] d, Vector2 q, int r)
        {
            int ci = Mathf.Clamp((int)(q.x / w.Cell), 0, w.Nx - 1), cj = Mathf.Clamp((int)(q.y / w.Cell), 0, w.Nz - 1); float s = 0f; int m = 0;
            for (int j = Mathf.Max(0, cj - r); j <= Mathf.Min(w.Nz - 1, cj + r); j++) for (int i = Mathf.Max(0, ci - r); i <= Mathf.Min(w.Nx - 1, ci + r); i++) { s += d[w.Index(i, j)]; m++; }
            return s / m;
        }

        // the fine window's case: small cells, short steps (a live step covers timeScale / stepsPerSecond game seconds), its boost
        public static void ReportFine(string what, float cell, float sizeM, int passes, float passDt, float minDeg, float boost, Vector2 toward)
        {
            var r = Run(cell, sizeM, 0f, passes, toward, 14f, 7, 0, minDeg, 0, 0.1f, 0.02f, 12f, passDt, boost);
            Debug.Log($"STRIPES {what}: cell {cell} m, {passes} steps of {passDt:0} s, boost {boost:0.0}, shelter from {minDeg:0.0} deg: change rms {r.Rms * 100f:0.0} cm, ripples rms {r.Ripple * 100f:0.0} cm, spacing along the wind {r.WaveAlong:0.0} m = {r.WaveAlong / cell:0.0} cells, across {r.WaveAcross:0.0} m");
        }
        public static void Report(string what, float cell, float calm, Vector2 toward, int sweepMode = 0, float minDeg = 0f, int smooth = 0, float slopeDeg = 0.1f, float noise = 0.02f, float fullDeg = 12f)
        {
            var r = Run(cell, 512f, calm, 24, toward, 14f, 7, sweepMode, minDeg, smooth, slopeDeg, noise, fullDeg);
            Debug.Log($"STRIPES {what}: cell {cell} m, calm {calm:0.00}, sweep {sweepMode}, shelter from {minDeg:0.0} deg, smooth {smooth}, ground falls {slopeDeg:0.0} deg downwind, start noise {noise * 100f:0} cm, full shelter at {fullDeg:0} deg: change rms {r.Rms * 100f:0.0} cm, ripples rms {r.Ripple * 100f:0.0} cm, spacing along the wind {r.WaveAlong:0.0} m = {r.WaveAlong / cell:0.0} cells, across {r.WaveAcross:0.0} m = {r.WaveAcross / cell:0.0} cells, along/across roughness {r.Aniso:0.00}");
        }
    }
}
