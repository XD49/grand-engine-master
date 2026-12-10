using System;
using UnityEngine;

namespace GE.Survival.Core
{
    // The numbers the drift rules read (Snow's DriftSettings maps onto this; Core cannot see the Snow assembly).
    public struct DriftParams
    {
        public float thresholdMs, carryPerMs3, shelterReach, shelterFullDeg, windwardBoost, reposeDeg, fallHoldDeg, wallStayShare;

        // the tuned numbers (S0-SNOW); Snow's DriftSettings starts from these, and places that cannot see Snow (the world) use them
        public static readonly DriftParams Default = new DriftParams
        {
            thresholdMs = 4f, carryPerMs3 = 0.00000075f, shelterReach = 22f, shelterFullDeg = 12f, windwardBoost = 1.6f, reposeDeg = 38f,
            fallHoldDeg = 50f, wallStayShare = 0.25f
        };
    }

    // The wind moving snow, on a coarse grid (pure data). The rules live here so that Snow's live DriftSim and the generator's
    // BornDrift run the same maths. Each Step:
    //   1. Shelter per cell: the highest angle up to anything upwind (ground, snow, the wall) within shelterReach. A cell behind a
    //      ridge, rock or wall sees a high horizon and the wind there drops; a slope facing the wind speeds it up.
    //   2. What the wind can carry there: carryPerMs3 x (wind over the threshold) cubed.
    //   3. One sweep from upwind to downwind: each cell takes what flows in, picks up snow while the wind can carry more, drops it
    //      where it can carry less (the lee), and passes the rest on. Snow that would flow into the wall stays in front of it. Mass is
    //      kept except what blows off the grid edge, so drifts are scour moved, not snow made.
    //   4. Snow steeper than the angle of repose slides down (one relaxing pass).
    // Snowfall lands first, on ground under fallHoldDeg.
    public sealed class DriftGrid
    {
        public readonly int Nx, Nz; public readonly float Cell;
        public readonly float[] Ground, Snow, Shelter, Carry, Flow;
        public readonly bool[] Blocked;      // the wall stands here: no snow, no flow
        public readonly float[] ObstacleTop; // the wall's top (used for shelter), NaN elsewhere
        public readonly float[] GroundSlope; // tan of the ground's slope
        public float LostOffEdge;            // snow blown off the grid (m of depth x cells), for the checks
        int[] order; Vector2 orderDir = new Vector2(9f, 9f); float[] key;
        static readonly float[] Reach = { 1f, 2f, 3.5f, 5f, 7f, 9.5f, 12.5f, 16f, 20f, 25f, 31f };

        public DriftGrid(int nx, int nz, float cell)
        {
            if (nx < 2 || nz < 2 || cell <= 0f) throw new ArgumentException("bad drift grid");
            Nx = nx; Nz = nz; Cell = cell; int n = nx * nz;
            Ground = new float[n]; Snow = new float[n]; Shelter = new float[n]; Carry = new float[n]; Flow = new float[n];
            Blocked = new bool[n]; ObstacleTop = new float[n]; GroundSlope = new float[n];
            for (int k = 0; k < n; k++) ObstacleTop[k] = float.NaN;
        }

        public int Index(int i, int j) => j * Nx + i;
        public float Top(int k) => float.IsNaN(ObstacleTop[k]) ? Ground[k] + Snow[k] : ObstacleTop[k];
        public double TotalSnow() { double s = 0; for (int k = 0; k < Snow.Length; k++) s += Snow[k]; return s; }

        // call once the ground is filled in
        public void FinishGround()
        {
            for (int j = 0; j < Nz; j++) for (int i = 0; i < Nx; i++)
            {
                int l = Index(Mathf.Max(i - 1, 0), j), r = Index(Mathf.Min(i + 1, Nx - 1), j), b = Index(i, Mathf.Max(j - 1, 0)), f = Index(i, Mathf.Min(j + 1, Nz - 1));
                float gx = (Ground[r] - Ground[l]) / (2f * Cell), gz = (Ground[f] - Ground[b]) / (2f * Cell);
                GroundSlope[Index(i, j)] = Mathf.Sqrt(gx * gx + gz * gz);
            }
        }

        public static Vector2 WindDir(Vector2 windToward) => windToward.sqrMagnitude > 1e-6f ? windToward.normalized : Vector2.up;

        // dt: game seconds. windToward: unit xz direction the wind blows to. windMs: open-ground wind. fallMs: new snow, m per s.
        public void Step(in DriftParams s, float dt, Vector2 windToward, float windMs, float fallMs)
        {
            if (dt <= 0f) return;
            var dir = WindDir(windToward);
            Fall(s, dt, fallMs);
            ShelterAndCarry(s, dir, windMs, 0, Nz);
            Sweep(s, dt, dir, false);
            Slide(s);
        }

        // 0. new snow
        public void Fall(in DriftParams s, float dt, float fallMs)
        {
            if (fallMs <= 0f) return;
            float holdTan = Mathf.Tan(Mathf.Clamp(s.fallHoldDeg, 1f, 89f) * Mathf.Deg2Rad);
            int n = Nx * Nz;
            for (int k = 0; k < n; k++) if (!Blocked[k] && GroundSlope[k] < holdTan) Snow[k] += fallMs * dt;
        }

        // 1 + 2. shelter and what the wind can carry, rows j0..j1-1 (each cell reads only, so rows may run on several threads)
        public void ShelterAndCarry(in DriftParams s, Vector2 dir, float windMs, int j0, int j1)
        {
            float fullTan = Mathf.Tan(Mathf.Clamp(s.shelterFullDeg, 0.5f, 80f) * Mathf.Deg2Rad);
            for (int j = j0; j < j1; j++) for (int i = 0; i < Nx; i++)
            {
                int k = Index(i, j);
                if (Blocked[k]) { Shelter[k] = 1f; Carry[k] = 0f; continue; }
                float h = Ground[k] + Snow[k], best = 0f;
                for (int r = 0; r < Reach.Length && Reach[r] <= s.shelterReach; r++)
                {
                    float d = Reach[r]; float hu = TopAt(i - dir.x * d / Cell, j - dir.y * d / Cell, out bool inside);
                    if (!inside) break;
                    float t = (hu - h) / d; if (t > best) best = t;
                }
                float shelter = Mathf.Clamp01(best / fullTan);
                float up = (TopAt(i + dir.x, j + dir.y, out _) - TopAt(i - dir.x, j - dir.y, out _)) / (2f * Cell); // rise along the wind
                float u = windMs * (1f - shelter) * (1f + s.windwardBoost * Mathf.Max(0f, up));
                float over = Mathf.Max(0f, u - s.thresholdMs);
                Shelter[k] = shelter; Carry[k] = s.carryPerMs3 * over * over * over;
            }
        }

        // 3. the sweep, upwind to downwind. openUpwind: the cells on the upwind edge are fed a full load, as if more open snow lay
        // beyond the grid (the generator uses it; the live drift does not, so its upwind edge scours).
        public void Sweep(in DriftParams s, float dt, Vector2 dir, bool openUpwind)
        {
            int n = Nx * Nz;
            Order(dir);
            Array.Clear(Flow, 0, n);
            float ax = Mathf.Abs(dir.x), az = Mathf.Abs(dir.y), wx = ax / (ax + az), wz = az / (ax + az);
            int sx = dir.x > 0f ? 1 : -1, sz = dir.y > 0f ? 1 : -1;
            if (openUpwind) FeedUpwindEdge(sx, sz, wx, wz);
            float keep = Mathf.Clamp01(s.wallStayShare);
            for (int o = 0; o < n; o++)
            {
                int k = order[o];
                int i = k % Nx, j = k / Nx, tx = i + sx, tz = j + sz;
                if (Blocked[k]) { Pass(k, i, j, tx, tz, Flow[k], wx, wz, dt); continue; } // over the wall: no landing on it
                float qin = Flow[k], avail = qin + Snow[k] * Cell / dt;
                float qout = Mathf.Min(Carry[k], avail);
                // a share of what heads into the wall stops in front of it; the rest is blown over it
                float stay = 0f;
                if (wx > 0f && tx >= 0 && tx < Nx && Blocked[Index(tx, j)]) stay += wx * keep;
                if (wz > 0f && tz >= 0 && tz < Nz && Blocked[Index(i, tz)]) stay += wz * keep;
                float sent = qout * (1f - stay);
                Snow[k] = Mathf.Max(0f, Snow[k] + (qin - sent) * dt / Cell);
                Pass(k, i, j, tx, tz, sent, wx, wz, dt);
            }
        }

        void FeedUpwindEdge(int sx, int sz, float wx, float wz)
        {
            int ie = sx > 0 ? 0 : Nx - 1, je = sz > 0 ? 0 : Nz - 1;
            if (wx > 0f) for (int j = 0; j < Nz; j++) { int k = Index(ie, j); if (!Blocked[k]) Flow[k] += Carry[k] * wx; }
            if (wz > 0f) for (int i = 0; i < Nx; i++) { int k = Index(i, je); if (!Blocked[k]) Flow[k] += Carry[k] * wz; }
        }

        // 4. slide what is too steep (two relaxing passes, as the live step does)
        public void Slide(in DriftParams s)
        {
            float rise = Mathf.Tan(Mathf.Clamp(s.reposeDeg, 5f, 85f) * Mathf.Deg2Rad) * Cell;
            Relax(rise); Relax(rise);
        }

        void Pass(int k, int i, int j, int tx, int tz, float q, float wx, float wz, float dt)
        {
            if (q <= 0f) return;
            if (wx > 0f) { if (tx >= 0 && tx < Nx) Flow[Index(tx, j)] += q * wx; else LostOffEdge += q * wx * dt / Cell; }
            if (wz > 0f) { if (tz >= 0 && tz < Nz) Flow[Index(i, tz)] += q * wz; else LostOffEdge += q * wz * dt / Cell; }
        }

        // one relaxing pass; returns the most snow moved between two cells (m)
        public float Relax(float maxRise)
        {
            float most = 0f;
            for (int j = 0; j < Nz; j++) for (int i = 0; i < Nx; i++)
            {
                int k = Index(i, j); if (Blocked[k]) continue;
                if (i + 1 < Nx) most = Mathf.Max(most, SlideOne(k, Index(i + 1, j), maxRise));
                if (j + 1 < Nz) most = Mathf.Max(most, SlideOne(k, Index(i, j + 1), maxRise));
            }
            return most;
        }
        float SlideOne(int a, int b, float maxRise)
        {
            if (Blocked[b]) return 0f;
            float ha = Ground[a] + Snow[a], hb = Ground[b] + Snow[b], d = ha - hb;
            if (d > maxRise && Snow[a] > 0f) { float m = Mathf.Min(Snow[a], (d - maxRise) * 0.5f); Snow[a] -= m; Snow[b] += m; return m; }
            if (-d > maxRise && Snow[b] > 0f) { float m = Mathf.Min(Snow[b], (-d - maxRise) * 0.5f); Snow[b] -= m; Snow[a] += m; return m; }
            return 0f;
        }

        // nearest-cell top (ground + snow, or the wall's top) at fractional cell coords
        float TopAt(float fi, float fj, out bool inside)
        {
            int i = Mathf.RoundToInt(fi), j = Mathf.RoundToInt(fj);
            inside = i >= 0 && j >= 0 && i < Nx && j < Nz;
            return Top(Index(Mathf.Clamp(i, 0, Nx - 1), Mathf.Clamp(j, 0, Nz - 1)));
        }

        // cells sorted from upwind to downwind (rebuilt when the wind turns)
        void Order(Vector2 dir)
        {
            if (order != null && Vector2.Dot(dir, orderDir) > 0.99985f) return;
            int n = Nx * Nz; order = new int[n]; key = new float[n];
            for (int k = 0; k < n; k++) { order[k] = k; key[k] = (k % Nx) * dir.x + (k / Nx) * dir.y; }
            Array.Sort(key, order); orderDir = dir;
        }
    }
}
