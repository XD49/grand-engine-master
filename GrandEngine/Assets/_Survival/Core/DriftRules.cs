using System;
using UnityEngine;

namespace GE.Survival.Core
{
    // The numbers the drift rules read (Snow's DriftSettings maps onto this; Core cannot see the Snow assembly).
    public struct DriftParams
    {
        public float thresholdMs, carryPerMs3, shelterReach, shelterFullDeg, windwardBoost, reposeDeg, fallHoldDeg, wallStayShare;
        public float shelterMinDeg; // WORLD-DRIFT: rises seen under this angle give no shelter (0 = every rise counts, the fine window)
        public int shelterSmooth;   // WORLD-DRIFT: shelter sees the snow averaged over (2r+1)^2 cells (0 = each cell's own snow, the fine window)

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
        public bool[] Covered;               // ROOF-1: cells under a roof: no snow FALLS on them, the wind moves it there as before (null = none)
        public float LostOffEdge;            // snow blown off the grid (m of depth x cells), for the checks

        // S0-SNOW-MERGE (Survival_One): a window inside a bigger snow field. An open UPWIND side lets in what the wind can carry at its
        // edge cells (the snow beyond the window is moving too), so the window's edge is not scoured; what reaches an open DOWNWIND
        // side goes out to the snow beyond instead of being lost. All false = a closed grid (the generator, Survival_Snow).
        public bool OpenXMin, OpenXMax, OpenZMin, OpenZMax;
        public bool[] Hole;                 // WORLD-DRIFT SEAM: cells (also Blocked) that take no snow at all: the fine window
        public float CameInOverEdge, WentOutOverEdge;   // snow let in / passed out over open edges (m of depth x cells), for the checks
        // per edge cell, m of depth of one cell, the last step: In* came in over the UPWIND open edge (index j for the X edge, i for
        // the Z edge), Out* went out over the DOWNWIND open edge. SnowField takes In from the snow beyond upwind and gives Out to the
        // snow beyond downwind, so a window loses and makes no snow. Supply*: the most the snow beyond can give (m), null = unlimited.
        public readonly float[] InX, InZ, OutX, OutZ; public float[] SupplyX, SupplyZ;
        public int StepSX { get; private set; } = 1; public int StepSZ { get; private set; } = 1; // the last step's wind signs
        public bool StepInX { get; private set; } public bool StepInZ { get; private set; }  // the last step let snow in over X / Z
        int[] order; Vector2 orderDir = new Vector2(9f, 9f); float[] key;
        static readonly float[] Reach = { 1f, 2f, 3.5f, 5f, 7f, 9.5f, 12.5f, 16f, 20f, 25f, 31f };

        public DriftGrid(int nx, int nz, float cell)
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
        // CALM (WORLD-DRIFT): evening out the drift's change between neighbour cells, per GAME HOUR, so a day gives the same result
        // whatever the time scale or the pass length. It is a diffusion: perHour x (dt / 1 h) of trading over dt seconds, split into
        // rounds of at most `most` each (0.2 both ways: under 0.25 keeps a round stable, a cell trades with 4 neighbours; 0.35
        // downwind: a cell gives to at most 2, with shares summing to at most 1.41 x 0.35, under a half)
        public static float CalmShare(float perHour, float dt, out int rounds, float most = 0.2f)
        {
            rounds = 0; if (perHour <= 0f || dt <= 0f) return 0f;
            float total = perHour * dt / 3600f;
            rounds = Mathf.Max(1, Mathf.CeilToInt(total / Mathf.Clamp(most, 0.01f, 0.35f)));
            return total / rounds;
        }
        // calm only on open flat ground: a trade's share x the flatness of both cells (1 where the ground around is under flatDeg,
        // 0 over steepDeg), so the terrain's real drifts (a lee bank, a scoured crest) keep their shape. null = everywhere
        public float[] CalmWeight;
        public void SetCalmSlopes(float flatDeg, float steepDeg)
        {
            if (steepDeg <= 0f) { CalmWeight = null; return; }
            CalmWeight ??= new float[Nx * Nz];
            float t0 = Mathf.Tan(Mathf.Clamp(flatDeg, 0f, 80f) * Mathf.Deg2Rad), t1 = Mathf.Tan(Mathf.Clamp(Mathf.Max(steepDeg, flatDeg + 0.5f), 0f, 85f) * Mathf.Deg2Rad);
            for (int j = 0; j < Nz; j++) for (int i = 0; i < Nx; i++)
            {
                float s = 0f;
                for (int b = -1; b <= 1; b++) for (int a = -1; a <= 1; a++)
                {
                    int x = i + a, z = j + b; if (x < 0 || z < 0 || x >= Nx || z >= Nz) continue;
                    s = Mathf.Max(s, GroundSlope[Index(x, z)]);
                }
                CalmWeight[Index(i, j)] = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(t0, t1, s));
            }
        }
        // one round over rows j0..j1-1: each cell trades with its east and north neighbour share x the difference of their change
        // (snow - start), never more than the giver holds; exact total
        // DOWNWIND (windToward not zero): snow only moves with the wind, from a cell whose change is higher to its downwind
        // neighbour, share x the wind's part along that side. A ripple fills its downwind trough and dies; a scoured crest upwind of
        // its lee bank gets nothing back (an even trade both ways would smear the bank over the crest)
        public void CalmRows(float[] start, float share, int j0, int j1, Vector2 windToward = default)
        {
            if (share <= 0f) return;
            float m = windToward.magnitude; bool down = m > 1e-4f;
            float wx = down ? windToward.x / m : 0f, wz = down ? windToward.y / m : 0f;
            for (int j = j0; j < j1; j++) for (int i = 0; i < Nx; i++)
            {
                int k = Index(i, j); if (Blocked[k]) continue;
                if (i + 1 < Nx) CalmTrade(start, k, k + 1, down ? share * Mathf.Abs(wx) : share, down ? (wx > 0f ? 1 : -1) : 0);
                if (j + 1 < Nz) CalmTrade(start, k, k + Nx, down ? share * Mathf.Abs(wz) : share, down ? (wz > 0f ? 1 : -1) : 0);
            }
        }
        // only: +1 = snow may go a -> b only, -1 = b -> a only, 0 = both ways
        void CalmTrade(float[] start, int a, int b, float c, int only)
        {
            if (Blocked[b] || c <= 0f) return;
            if (CalmWeight != null) { c *= Mathf.Min(CalmWeight[a], CalmWeight[b]); if (c <= 0f) return; }
            float f = c * ((Snow[a] - start[a]) - (Snow[b] - start[b]));
            if ((only > 0 && f < 0f) || (only < 0 && f > 0f)) return;
            f = f > 0f ? Mathf.Min(f, Mathf.Max(0f, Snow[a])) : Mathf.Max(f, -Mathf.Max(0f, Snow[b]));
            Snow[a] -= f; Snow[b] += f;
        }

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
            Begin(s, dt, windToward, windMs, fallMs);
            while (!Work(int.MaxValue)) { }
        }

        // ---- the same step spread over frames (S0-SNOW-MERGE: the live window under 2 ms a frame) ----
        // Begin, then Work(units) every frame until it returns true. A unit is one row (or one row's worth of the sweep). The phases
        // run in the order of one Step (Fall, ShelterAndCarry, Sweep, Slide), so a sliced step gives exactly the same snow.
        public bool Busy => phase != Phase.Idle;
        enum Phase { Idle, Fall, Smooth, Shelter, SweepStart, Sweep, Relax1, Relax2 }
        public float[] SnowSm; // WORLD-DRIFT: the snow as the shelter sees it (shelterSmooth > 0)
        Phase phase; int row, col; DriftParams ps;
        // WORLD-DRIFT: cells of shelter work per unit (it is the dearest phase: each cell looks upwind). 0 = a whole row (the fine window)
        public int ShelterCellsPerUnit; float pdt, pwind, pfall; Vector2 pdir;

        public void Begin(in DriftParams s, float dt, Vector2 windToward, float windMs, float fallMs)
        {
            ps = s; pdt = dt; pwind = windMs; pfall = fallMs; pdir = WindDir(windToward);
            phase = dt <= 0f ? Phase.Idle : fallMs > 0f ? Phase.Fall : AfterFall; row = 0; col = 0;
        }
        public void Abort() { phase = Phase.Idle; }
        Phase AfterFall => ps.shelterSmooth > 0 ? Phase.Smooth : Phase.Shelter;

        // WORLD-DRIFT: rows j0..j1-1 of the snow averaged over (2r+1)^2 cells (blocked cells and the edge left out)
        public void SmoothSnowRows(int r, int j0, int j1)
        {
            if (SnowSm == null || SnowSm.Length != Snow.Length) SnowSm = new float[Snow.Length];
            for (int j = j0; j < j1; j++) for (int i = 0; i < Nx; i++)
            {
                float s = 0f; int m = 0;
                for (int b = Mathf.Max(0, j - r); b <= Mathf.Min(Nz - 1, j + r); b++) for (int a = Mathf.Max(0, i - r); a <= Mathf.Min(Nx - 1, i + r); a++)
                { int q = Index(a, b); if (Blocked[q]) continue; s += Snow[q]; m++; }
                SnowSm[Index(i, j)] = m > 0 ? s / m : Snow[Index(i, j)];
            }
        }

        // do up to `units` rows of work; true = the step is done
        public bool Work(int units)
        {
            while (units > 0 && phase != Phase.Idle)
            {
                switch (phase)
                {
                    case Phase.Fall: FallRow(ps, pdt, pfall, row); if (++row >= Nz) { phase = AfterFall; row = 0; } break;
                    case Phase.Smooth: SmoothSnowRows(ps.shelterSmooth, row, row + 1); if (++row >= Nz) { phase = Phase.Shelter; row = 0; } break;
                    case Phase.Shelter:
                        {
                            int c1 = ShelterCellsPerUnit > 0 ? Mathf.Min(Nx, col + ShelterCellsPerUnit) : Nx;
                            ShelterAndCarry(ps, pdir, pwind, row, row + 1, col, c1);
                            col = c1; if (col >= Nx) { col = 0; if (++row >= Nz) { phase = Phase.SweepStart; row = 0; } }
                        }
                        break;
                    case Phase.SweepStart: SweepBegin(ps, pdt, pdir, false); phase = Phase.Sweep; row = 0; break;
                    case Phase.Sweep:
                        {
                            int o1 = Mathf.Min(order.Length, row + Nx);
                            for (int o = row; o < o1; o++) SweepCell(order[o]);
                            row = o1; if (row >= order.Length) { phase = Phase.Relax1; row = 0; }
                        }
                        break;
                    case Phase.Relax1: case Phase.Relax2:
                        RelaxRow(row, RepositRise(ps));
                        if (++row >= Nz) { row = 0; phase = phase == Phase.Relax1 ? Phase.Relax2 : Phase.Idle; }
                        break;
                }
                units--;
            }
            return phase == Phase.Idle;
        }

        // 0. new snow
        public void Fall(in DriftParams s, float dt, float fallMs)
        {
            if (fallMs <= 0f) return;
            for (int j = 0; j < Nz; j++) FallRow(s, dt, fallMs, j);
        }
        void FallRow(in DriftParams s, float dt, float fallMs, int j)
        {
            float holdTan = Mathf.Tan(Mathf.Clamp(s.fallHoldDeg, 1f, 89f) * Mathf.Deg2Rad);
            for (int i = 0; i < Nx; i++) { int k = Index(i, j); if (!Blocked[k] && (Covered == null || !Covered[k]) && GroundSlope[k] < holdTan) Snow[k] += fallMs * dt; }
        }

        // 1 + 2. shelter and what the wind can carry, rows j0..j1-1 (each cell reads only, so rows may run on several threads)
        public void ShelterAndCarry(in DriftParams s, Vector2 dir, float windMs, int j0, int j1) => ShelterAndCarry(s, dir, windMs, j0, j1, 0, Nx);
        public void ShelterAndCarry(in DriftParams s, Vector2 dir, float windMs, int j0, int j1, int i0, int i1)
        {
            float fullTan = Mathf.Tan(Mathf.Clamp(s.shelterFullDeg, 0.5f, 80f) * Mathf.Deg2Rad), minTan = Mathf.Tan(Mathf.Clamp(s.shelterMinDeg, 0f, s.shelterFullDeg * 0.9f) * Mathf.Deg2Rad);
            for (int j = j0; j < j1; j++) for (int i = i0; i < i1; i++)
            {
                int k = Index(i, j);
                if (Blocked[k]) { Shelter[k] = 1f; Carry[k] = 0f; continue; }
                bool sm = s.shelterSmooth > 0 && SnowSm != null && SnowSm.Length == Snow.Length;
                float h = Ground[k] + (sm ? SnowSm[k] : Snow[k]), best = 0f;
                for (int r = 0; r < Reach.Length && Reach[r] <= s.shelterReach; r++)
                {
                    float d = Reach[r]; float hu = sm ? ShelterTopAt(i - dir.x * d / Cell, j - dir.y * d / Cell, out bool inside) : TopAt(i - dir.x * d / Cell, j - dir.y * d / Cell, out inside);
                    if (!inside) break;
                    float t = (hu - h) / d; if (t > best) best = t;
                }
                float shelter = Mathf.Clamp01((best - minTan) / (fullTan - minTan));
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
            SweepBegin(s, dt, dir, openUpwind);
            for (int o = 0; o < order.Length; o++) SweepCell(order[o]);
        }

        float sdt, swx, swz, skeep; int ssx, ssz;
        void SweepBegin(in DriftParams s, float dt, Vector2 dir, bool openUpwind)
        {
            Order(dir);
            Array.Clear(Flow, 0, Flow.Length);
            float ax = Mathf.Abs(dir.x), az = Mathf.Abs(dir.y); swx = ax / (ax + az); swz = az / (ax + az);
            ssx = dir.x > 0f ? 1 : -1; ssz = dir.y > 0f ? 1 : -1; sdt = dt; skeep = Mathf.Clamp01(s.wallStayShare);
            StepSX = ssx; StepSZ = ssz;
            Array.Clear(InX, 0, InX.Length); Array.Clear(InZ, 0, InZ.Length); Array.Clear(OutX, 0, OutX.Length); Array.Clear(OutZ, 0, OutZ.Length);
            if (openUpwind) FeedUpwindEdge(ssx, ssz, swx, swz);
            // open upwind window edges: the air arriving there already carries snow (taken from the snow beyond: Supply, In)
            bool inX = ssx > 0 ? OpenXMin : OpenXMax, inZ = ssz > 0 ? OpenZMin : OpenZMax;
            StepInX = inX && swx > 0f; StepInZ = inZ && swz > 0f;
            if (StepInX)
            {
                int ei = ssx > 0 ? 0 : Nx - 1;
                for (int j = 0; j < Nz; j++)
                {
                    int k = Index(ei, j); if (Blocked[k]) continue;
                    float q = Carry[k] * swx; if (SupplyX != null) q = Mathf.Min(q, Mathf.Max(0f, SupplyX[j]) * Cell / dt);
                    Flow[k] += q; float m = q * dt / Cell; InX[j] += m; CameInOverEdge += m;
                }
            }
            if (StepInZ)
            {
                int ej = ssz > 0 ? 0 : Nz - 1;
                for (int i = 0; i < Nx; i++)
                {
                    int k = Index(i, ej); if (Blocked[k]) continue;
                    float q = Carry[k] * swz; if (SupplyZ != null) q = Mathf.Min(q, Mathf.Max(0f, SupplyZ[i]) * Cell / dt);
                    Flow[k] += q; float m = q * dt / Cell; InZ[i] += m; CameInOverEdge += m;
                }
            }
        }

        void SweepCell(int k)
        {
            float dt = sdt, wx = swx, wz = swz;
            int i = k % Nx, j = k / Nx, tx = i + ssx, tz = j + ssz;
            if (Blocked[k]) { Pass(k, i, j, tx, tz, Flow[k], wx, wz, dt); return; } // over the wall: no landing on it
            float qin = Flow[k], avail = qin + Snow[k] * Cell / dt;
            float qout = Mathf.Min(Carry[k], avail);
            // a share of what heads into the wall stops in front of it; the rest is blown over it
            float stay = 0f;
            if (wx > 0f && tx >= 0 && tx < Nx && Blocked[Index(tx, j)]) stay += wx * skeep;
            if (wz > 0f && tz >= 0 && tz < Nz && Blocked[Index(i, tz)]) stay += wz * skeep;
            // WORLD-DRIFT SEAM: a HOLE (the fine window, inside the coarse valley drift) takes nothing: what heads into it stops here
            if (Hole != null)
            {
                bool hx = wx > 0f && tx >= 0 && tx < Nx && Hole[Index(tx, j)], hz = wz > 0f && tz >= 0 && tz < Nz && Hole[Index(i, tz)];
                if (hx || hz)
                {
                    float px = hx ? 0f : wx, pz = hz ? 0f : wz, w = px + pz;
                    stay = 0f; // a hole side keeps all; the other side's wall share still applies
                    if (hx) stay += wx; else if (tx >= 0 && tx < Nx && Blocked[Index(tx, j)]) stay += wx * skeep;
                    if (hz) stay += wz; else if (tz >= 0 && tz < Nz && Blocked[Index(i, tz)]) stay += wz * skeep;
                    float sentH = qout * Mathf.Max(0f, 1f - stay);
                    Snow[k] = Mathf.Max(0f, Snow[k] + (qin - sentH) * dt / Cell);
                    if (w > 0f) Pass(k, i, j, tx, tz, sentH, px / w, pz / w, dt);
                    return;
                }
            }
            float sent = qout * (1f - stay);
            Snow[k] = Mathf.Max(0f, Snow[k] + (qin - sent) * dt / Cell);
            Pass(k, i, j, tx, tz, sent, wx, wz, dt);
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
            float rise = RepositRise(s);
            Relax(rise); Relax(rise);
        }
        float RepositRise(in DriftParams s) => Mathf.Tan(Mathf.Clamp(s.reposeDeg, 5f, 85f) * Mathf.Deg2Rad) * Cell;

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

        // one relaxing pass; returns the most snow moved between two cells (m)
        public float Relax(float maxRise)
        {
            float most = 0f;
            for (int j = 0; j < Nz; j++) most = Mathf.Max(most, RelaxRow(j, maxRise));
            return most;
        }
        float RelaxRow(int j, float maxRise)
        {
            float most = 0f;
            for (int i = 0; i < Nx; i++)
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

        // as TopAt, with the averaged snow (WORLD-DRIFT shelterSmooth)
        float ShelterTopAt(float fi, float fj, out bool inside)
        {
            int i = Mathf.RoundToInt(fi), j = Mathf.RoundToInt(fj);
            inside = i >= 0 && j >= 0 && i < Nx && j < Nz;
            int k = Index(Mathf.Clamp(i, 0, Nx - 1), Mathf.Clamp(j, 0, Nz - 1));
            return float.IsNaN(ObstacleTop[k]) ? Ground[k] + SnowSm[k] : ObstacleTop[k];
        }

        // nearest-cell top (ground + snow, or the wall's top) at fractional cell coords
        float TopAt(float fi, float fj, out bool inside)
        {
            int i = Mathf.RoundToInt(fi), j = Mathf.RoundToInt(fj);
            inside = i >= 0 && j >= 0 && i < Nx && j < Nz;
            return Top(Index(Mathf.Clamp(i, 0, Nx - 1), Mathf.Clamp(j, 0, Nz - 1)));
        }

        // cells sorted from upwind to downwind (rebuilt when the wind turns)
        // WORLD-DRIFT: sort the sweep order for this wind now (a big grid's sort is several ms: do it at load, not in a frame)
        public void PrepareOrder(Vector2 windToward) => Order(WindDir(windToward));
        void Order(Vector2 dir)
        {
            if (order != null && Vector2.Dot(dir, orderDir) > 0.99985f) return;
            int n = Nx * Nz; order = new int[n]; key = new float[n];
            for (int k = 0; k < n; k++) { order[k] = k; key[k] = (k % Nx) * dir.x + (k / Nx) * dir.y; }
            Array.Sort(key, order); orderDir = dir;
        }
    }
}
