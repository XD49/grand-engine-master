using System;
using UnityEngine;

namespace GE.Survival.Snow
{
    // The wind moving snow, on a coarse grid (pure data; the tests drive it by hand).
    // Each step:
    //   1. Shelter per cell: the highest angle up to anything upwind (ground, snow, the wall) within shelterReach. A cell behind a
    //      ridge, rock or wall sees a high horizon and the wind there drops; a slope facing the wind speeds it up.
    //   2. What the wind can carry there: carryPerMs3 x (wind over the threshold) cubed.
    //   3. One sweep from upwind to downwind: each cell takes what flows in, picks up snow while the wind can carry more, drops it
    //      where it can carry less (the lee), and passes the rest on. Snow that would flow into the wall stays in front of it. Mass is
    //      kept except what blows off the grid edge, so drifts are scour moved, not snow made.
    //   4. Snow steeper than the angle of repose slides down (one relaxing pass).
    // Snowfall lands first, on ground under fallHoldDeg.
    public sealed class DriftSim
    {
        public readonly int Nx, Nz; public readonly float Cell;
        public readonly float[] Ground, Snow, Shelter, Carry, Flow;
        public readonly bool[] Blocked;      // the wall stands here: no snow, no flow
        public readonly float[] ObstacleTop; // the wall's top (used for shelter), NaN elsewhere
        public readonly float[] GroundSlope; // tan of the ground's slope
        public float LostOffEdge;            // snow blown off the grid (m of depth x cells), for the checks
        // S0-SNOW-MERGE: a window inside a bigger snow field. An open UPWIND side lets in what the wind can carry at its edge cells
        // (the snow beyond the window is moving too), so the window's edge is not scoured. All false = a closed grid (as before).
        public bool OpenXMin, OpenXMax, OpenZMin, OpenZMax;
        public float CameInOverEdge;         // snow let in over open edges (m of depth x cells), for the checks
        int[] order; Vector2 orderDir = new Vector2(9f, 9f); float[] key;
        static readonly float[] Reach = { 1f, 2f, 3.5f, 5f, 7f, 9.5f, 12.5f, 16f, 20f, 25f, 31f };

        public DriftSim(int nx, int nz, float cell)
        {
            if (nx < 2 || nz < 2 || cell <= 0f) throw new ArgumentException("bad drift grid");
            Nx = nx; Nz = nz; Cell = cell; int n = nx * nz;
            Ground = new float[n]; Snow = new float[n]; Shelter = new float[n]; Carry = new float[n]; Flow = new float[n];
            Blocked = new bool[n]; ObstacleTop = new float[n]; GroundSlope = new float[n];
            InX = new float[nz]; OutX = new float[nz]; InZ = new float[nx]; OutZ = new float[nx];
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

        // S0-SNOW-MERGE step 1 (Survival_One): what crossed the window's open edges in the last step, per edge cell, in m of depth of
        // one drift cell. In*: came in over the UPWIND open edge (index j for the X edge, i for the Z edge); Out*: went out over the
        // DOWNWIND open edge. SnowField takes In from the cells just outside upwind and gives Out to the cells just outside downwind,
        // so a window loses and makes no snow. Supply*: the most the cell just outside upwind can give (m of depth), null = unlimited.
        public readonly float[] InX, InZ, OutX, OutZ; public float[] SupplyX, SupplyZ;
        public float WentOutOverEdge;        // snow passed out over open edges (m of depth x cells), for the checks
        public int StepSX { get; private set; } = 1; public int StepSZ { get; private set; } = 1; // the last step's wind signs
        public bool StepInX { get; private set; } public bool StepInZ { get; private set; }  // the last step let snow in over X / Z

        // dt: game seconds. windToward: unit xz direction the wind blows to. windMs: open-ground wind. fallMs: new snow, m per s.
        public void Step(DriftSettings s, float dt, Vector2 windToward, float windMs, float fallMs)
        {
            if (dt <= 0f) return;
            Begin(s, dt, windToward, windMs, fallMs);
            while (!Work(int.MaxValue)) { }
        }

        // ---- the same step spread over frames (S0-SNOW-MERGE: under 2 ms a frame) ----
        // Begin, then Work(rows) every frame until it returns true. A unit of work is one row (or one row's worth of the sweep).
        // The phases run in the same order as one Step, so a sliced step gives exactly the same snow.
        public bool Busy => phase != Phase.Idle;
        enum Phase { Idle, Fall, Shelter, SweepStart, Sweep, Relax1, Relax2 }
        Phase phase; int row; DriftSettings ps; float pdt, pwind, pfall, holdTan, fullTan, keep, wx, wz; Vector2 pdir; int sx, sz;

        public void Begin(DriftSettings s, float dt, Vector2 windToward, float windMs, float fallMs)
        {
            ps = s; pdt = dt; pwind = windMs; pfall = fallMs;
            pdir = windToward.sqrMagnitude > 1e-6f ? windToward.normalized : Vector2.up;
            holdTan = Mathf.Tan(Mathf.Clamp(s.fallHoldDeg, 1f, 89f) * Mathf.Deg2Rad);
            fullTan = Mathf.Tan(Mathf.Clamp(s.shelterFullDeg, 0.5f, 80f) * Mathf.Deg2Rad);
            keep = Mathf.Clamp01(s.wallStayShare);
            float ax = Mathf.Abs(pdir.x), az = Mathf.Abs(pdir.y); wx = ax / (ax + az); wz = az / (ax + az);
            sx = pdir.x > 0f ? 1 : -1; sz = pdir.y > 0f ? 1 : -1; StepSX = sx; StepSZ = sz;
            Array.Clear(InX, 0, InX.Length); Array.Clear(InZ, 0, InZ.Length); Array.Clear(OutX, 0, OutX.Length); Array.Clear(OutZ, 0, OutZ.Length);
            phase = fallMs > 0f ? Phase.Fall : Phase.Shelter; row = 0;
        }
        public void Abort() { phase = Phase.Idle; }

        // do up to `units` rows of work; true = the step is done
        public bool Work(int units)
        {
            while (units > 0 && phase != Phase.Idle)
            {
                switch (phase)
                {
                    case Phase.Fall: // 0. new snow
                        for (int i = 0; i < Nx; i++) { int k = Index(i, row); if (!Blocked[k] && GroundSlope[k] < holdTan) Snow[k] += pfall * pdt; }
                        if (++row >= Nz) { phase = Phase.Shelter; row = 0; }
                        break;
                    case Phase.Shelter: // 1 + 2. shelter and what the wind can carry
                        ShelterRow(row);
                        if (++row >= Nz) { phase = Phase.SweepStart; row = 0; }
                        break;
                    case Phase.SweepStart: SweepStart(); phase = Phase.Sweep; row = 0; break;
                    case Phase.Sweep: // 3. the sweep, upwind to downwind, Nx cells a unit
                        {
                            int o1 = Mathf.Min(order.Length, row + Nx);
                            for (int o = row; o < o1; o++) SweepCell(order[o]);
                            row = o1; if (row >= order.Length) { phase = Phase.Relax1; row = 0; }
                        }
                        break;
                    case Phase.Relax1: case Phase.Relax2: // 4. slide what is too steep (two relaxing passes)
                        {
                            float rise = Mathf.Tan(Mathf.Clamp(ps.reposeDeg, 5f, 85f) * Mathf.Deg2Rad) * Cell;
                            RelaxRow(row, rise);
                            if (++row >= Nz) { row = 0; phase = phase == Phase.Relax1 ? Phase.Relax2 : Phase.Idle; }
                        }
                        break;
                }
                units--;
            }
            return phase == Phase.Idle;
        }

        void ShelterRow(int j)
        {
            var s = ps; var dir = pdir;
            for (int i = 0; i < Nx; i++)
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
                float u = pwind * (1f - shelter) * (1f + s.windwardBoost * Mathf.Max(0f, up));
                float over = Mathf.Max(0f, u - s.thresholdMs);
                Shelter[k] = shelter; Carry[k] = s.carryPerMs3 * over * over * over;
            }
        }

        void SweepStart()
        {
            Order(pdir);
            Array.Clear(Flow, 0, Flow.Length);
            // open upwind edges: the air arriving there already carries snow (taken from the snow beyond: Supply, In)
            bool inX = sx > 0 ? OpenXMin : OpenXMax, inZ = sz > 0 ? OpenZMin : OpenZMax;
            StepInX = inX && wx > 0f; StepInZ = inZ && wz > 0f;
            if (StepInX)
            {
                int ei = sx > 0 ? 0 : Nx - 1;
                for (int j = 0; j < Nz; j++)
                {
                    int k = Index(ei, j); if (Blocked[k]) continue;
                    float q = Carry[k] * wx; if (SupplyX != null) q = Mathf.Min(q, Mathf.Max(0f, SupplyX[j]) * Cell / pdt);
                    Flow[k] += q; float m = q * pdt / Cell; InX[j] += m; CameInOverEdge += m;
                }
            }
            if (StepInZ)
            {
                int ej = sz > 0 ? 0 : Nz - 1;
                for (int i = 0; i < Nx; i++)
                {
                    int k = Index(i, ej); if (Blocked[k]) continue;
                    float q = Carry[k] * wz; if (SupplyZ != null) q = Mathf.Min(q, Mathf.Max(0f, SupplyZ[i]) * Cell / pdt);
                    Flow[k] += q; float m = q * pdt / Cell; InZ[i] += m; CameInOverEdge += m;
                }
            }
        }

        void SweepCell(int k)
        {
            float dt = pdt;
            int i = k % Nx, j = k / Nx, tx = i + sx, tz = j + sz;
            if (Blocked[k]) { Pass(k, i, j, tx, tz, Flow[k], wx, wz, dt); return; } // over the wall: no landing on it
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

        void Pass(int k, int i, int j, int tx, int tz, float q, float wx, float wz, float dt)
        {
            if (q <= 0f) return;
            if (wx > 0f)
            {
                if (tx >= 0 && tx < Nx) Flow[Index(tx, j)] += q * wx;
                else { float m = q * wx * dt / Cell; if (tx >= Nx ? OpenXMax : OpenXMin) { OutX[j] += m; WentOutOverEdge += m; } else LostOffEdge += m; }
            }
            if (wz > 0f)
            {
                if (tz >= 0 && tz < Nz) Flow[Index(i, tz)] += q * wz;
                else { float m = q * wz * dt / Cell; if (tz >= Nz ? OpenZMax : OpenZMin) { OutZ[i] += m; WentOutOverEdge += m; } else LostOffEdge += m; }
            }
        }

        void RelaxRow(int j, float maxRise)
        {
            for (int i = 0; i < Nx; i++)
            {
                int k = Index(i, j); if (Blocked[k]) continue;
                if (i + 1 < Nx) Slide(k, Index(i + 1, j), maxRise);
                if (j + 1 < Nz) Slide(k, Index(i, j + 1), maxRise);
            }
        }
        void Slide(int a, int b, float maxRise)
        {
            if (Blocked[b]) return;
            float ha = Ground[a] + Snow[a], hb = Ground[b] + Snow[b], d = ha - hb;
            if (d > maxRise && Snow[a] > 0f) { float m = Mathf.Min(Snow[a], (d - maxRise) * 0.5f); Snow[a] -= m; Snow[b] += m; }
            else if (-d > maxRise && Snow[b] > 0f) { float m = Mathf.Min(Snow[b], (-d - maxRise) * 0.5f); Snow[b] -= m; Snow[a] += m; }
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
