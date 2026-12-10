using System;
using UnityEngine;

namespace GE.Survival.Core
{
    // WORLD-DRIFT (S0-SNOW-MERGE step 4, drift layer 3): the slow coarse drift over the whole world.
    //  - One DriftGrid of coarse cells (about 4 m) over the drifted square: Ground = the mean ground + packed crust, Snow = the mean
    //    LOOSE snow. The packed crust is ground to it, so it never moves.
    //  - A pass is the live drift's step (DriftGrid.Begin/Work) covering all the game time since the last one, spread over about
    //    passSeconds of real time and never more than budgetMs of a frame.
    //  - Nothing leaves: the world's edges are open only so that what blows out over the downwind edge is counted, and it is put
    //    back on the downwind edge cells (a drift against the world's edge). Nothing comes in over the upwind edge. So the total is
    //    kept exactly (Total()).
    //  - What the ground points show is a View, published after every pass and read on any thread (pieces are made on workers):
    //    per cell a Scale and an Add for the point's loose snow without this drift: loose = base x Scale + Add, bilinear between
    //    cell centres. A cell that gained snow adds it evenly; a cell that lost snow keeps its shape, scaled down (never below zero).
    [Serializable]
    public sealed class WorldDriftSettings
    {
        [Tooltip("The slow drift over the whole world is on")] public bool on = true;
        [Tooltip("Coarse cell, m (rounded to whole ground points)")] public float cell = 4f;
        [Tooltip("One full pass is spread over about this many real seconds")] public float passSeconds = 10f;
        [Tooltip("The most the drift may take of one frame, ms (redrawing the loaded pieces gets the same again)")] public float budgetMs = 0.08f;
        [Tooltip("A pass covers at most this much game time, s (more waits for the next pass). Long passes grow false dunes: 2 h passes made 35 cm stripes where 10-30 min passes make 7")] public float maxPassGameS = 1800f;
        [Tooltip("A loaded ground point is redrawn once its loose snow moved this much, m")] public float writeStep = 0.01f;
        [Tooltip("The wind's speed-up up a windward slope on this coarse grid (the fine drift's is 1.6): above about 0.5 it grows 8 m ripples here")] public float windwardBoost = 0f;
        [Tooltip("The drift's change is evened out between neighbour cells by this share of the difference per GAME HOUR (0..0.25), as snow moved from cell to cell (the total stays exact; the same day at any time scale). A 4 m grid cannot hold dunes; without it the change grows 8-20 m stripes across the wind. 6/h downwind on ground under 8-20 deg: about 10 cm rms on open flat ground, lee banks kept")] [Range(0f, 12f)] public float calm = 6f;
        [Tooltip("The calm works in full where the ground around is under this slope, deg (open flat ground)")] [Range(0f, 30f)] public float calmFlatDeg = 8f;
        [Tooltip("...and not at all over this slope, deg, so the terrain's own drifts keep their shape (0 = calm everywhere)")] [Range(0f, 45f)] public float calmSteepDeg = 20f;
        [Tooltip("The calm moves snow only with the wind (a ripple fills its downwind trough; a scoured crest stays bare)")] public bool calmDownwind = true;
        [Tooltip("Rises seen upwind under this angle give no shelter, deg. On a 4 m grid a cm-high bump would shelter the next cell and grow ripples of about 9 cells (a grid artefact: they halve with a 2 m cell); real flow needs a real slope to break away. 0 = every rise counts")] [Range(0f, 8f)] public float shelterMinDeg = 0f;
        [Tooltip("The same for the born snow made at load, deg (0 = as before: the born snow has the grid ripples). Changes the world's starting snow")] [Range(0f, 8f)] public float bornShelterMinDeg = 0f;
        [Tooltip("The shelter sees the snow averaged over (2r+1) x (2r+1) cells (0 = each cell's own): a bump of snow one cell wide cannot shelter the next cell and grow ripples")] [Range(0, 4)] public int shelterSmooth = 0;
        [Tooltip("The view smooths the coarse change once (1-2-1 each way): no 4-8 m ripples or steps on the ground points")] public bool smoothView = true;
        [Tooltip("The time-scale key cycles these (1 = real time; 1440 = a day in a minute)")] public float[] timeScales = { 1f, 60f, 1440f };
    }

    // one published look of the coarse field (immutable: safe on worker threads)
    public sealed class WorldDriftView
    {
        public readonly Vector2 Origin; public readonly float Cell; public readonly int Nx, Nz, Version;
        public readonly float[] Scale, Add;
        public WorldDriftView(Vector2 origin, float cell, int nx, int nz, int version, float[] scale, float[] add)
        { Origin = origin; Cell = cell; Nx = nx; Nz = nz; Version = version; Scale = scale; Add = add; }

        public bool Covers(float x, float z) => x >= Origin.x && z >= Origin.y && x < Origin.x + Nx * Cell && z < Origin.y + Nz * Cell;

        // the drifted loose snow at (x, z) for a point whose loose snow without the drift is baseLoose
        public float Loose(float x, float z, float baseLoose)
        {
            float fx = (x - Origin.x) / Cell - 0.5f, fz = (z - Origin.y) / Cell - 0.5f;
            int i0 = Mathf.FloorToInt(fx), j0 = Mathf.FloorToInt(fz); float u = fx - i0, v = fz - j0;
            int ia = Mathf.Clamp(i0, 0, Nx - 1), ib = Mathf.Clamp(i0 + 1, 0, Nx - 1), ja = Mathf.Clamp(j0, 0, Nz - 1), jb = Mathf.Clamp(j0 + 1, 0, Nz - 1);
            int a = ja * Nx + ia, b = ja * Nx + ib, c = jb * Nx + ia, d = jb * Nx + ib;
            float s = (Scale[a] * (1f - u) + Scale[b] * u) * (1f - v) + (Scale[c] * (1f - u) + Scale[d] * u) * v;
            float add = (Add[a] * (1f - u) + Add[b] * u) * (1f - v) + (Add[c] * (1f - u) + Add[d] * u) * v;
            return Mathf.Max(0f, baseLoose * s + add);
        }
    }

    public sealed class WorldDrift
    {
        public readonly DriftGrid Grid; public readonly Vector2 Origin; public readonly float Cell; public readonly int Nx, Nz;
        public readonly float[] Born;          // the loose snow per cell when it began (m)
        public WorldDriftView View { get; private set; }
        public double GameSeconds { get; private set; }  // game time the finished passes covered
        public int Passes { get; private set; }
        public float LastPassGameS { get; private set; }
        public float LastPassMs { get; private set; }     // the work of the last whole pass, ms
        public float FrameMs { get; private set; }        // this frame's work, ms
        public float WorstFrameMs;                        // the checks reset it
        public float WorstUnitMs; public string WorstUnitWhat = ""; // the slowest single unit of work (the checks reset it)
        public float PutBack { get; private set; }        // snow blown out over the downwind edge and put back, all passes (m x cells)
        public float Waiting => acc;                       // game time not yet in a pass, s

        float acc, passDt, quota, passMs; readonly System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();

        public WorldDrift(Vector2 origin, int nx, int nz, float cell)
        {
            Origin = origin; Nx = nx; Nz = nz; Cell = cell; Grid = new DriftGrid(nx, nz, cell) { ShelterCellsPerUnit = ShelterCells }; Born = new float[nx * nz];
        }
        public int Index(int i, int j) => j * Nx + i;

        // after Grid.Ground and Grid.Snow are filled in
        public void Ready()
        {
            Grid.FinishGround();
            Grid.SetCalmSlopes(CalmFlatDeg, CalmSteepDeg); calmFlatAt = CalmFlatDeg; calmSteepAt = CalmSteepDeg; // at load, not in a frame
            Grid.OpenXMin = Grid.OpenXMax = Grid.OpenZMin = Grid.OpenZMax = true;
            Grid.SupplyX = new float[Nz]; Grid.SupplyZ = new float[Nx]; // nothing comes in over the upwind edge
            Array.Copy(Grid.Snow, Born, Born.Length);
            Publish();
        }

        // sort the sweep for this wind at load (a new wind direction costs one sort, a few ms, in the frame it starts)
        public void Prepare(Vector2 windToward) => Grid.PrepareOrder(windToward);
        public double Total() => Grid.TotalSnow();
        public double BornTotal() { double s = 0; foreach (var b in Born) s += b; return s; }
        public bool Busy => Grid.Busy || calmRow >= 0 || publishRow >= 0;
        int calmRow = -1, calmRounds; float calmShare; Vector2 calmDir; bool calmWind; public bool CalmDownwind = true; public float Calm = 6f; public float CalmFlatDeg = 8f, CalmSteepDeg = 20f; float calmFlatAt = -1f, calmSteepAt = -1f; // Calm: share per game hour (DriftGrid.CalmShare)
        const int ShelterCells = 48; // shelter work per unit: a 250-cell row is ~0.1 ms in the editor, 48 cells ~0.02
        int Units => Nz * (7 + (Nx + ShelterCells - 1) / ShelterCells) + 2; // units of one pass: fall, shelter (pieces of rows), sweep start, sweep, two relax, the view (two rows)
        int publishRow = -1; float[] pubScale, pubAdd, pubD, pubDx; public bool SmoothView = true;

        // every frame. gameDt: game seconds this frame (time-scaled). realDt: real seconds (paces the pass).
        public void Tick(in DriftParams p, WorldDriftSettings s, float gameDt, float realDt, Vector2 windToward, float windMs, float fallMs)
        {
            acc += Mathf.Max(0f, gameDt); FrameMs = 0f;
            if (!Busy)
            {
                if (acc <= 0f) return;
                passDt = Mathf.Min(acc, Mathf.Max(1f, s.maxPassGameS)); acc -= passDt; passMs = 0f; calmDir = windToward; calmWind = windMs > p.thresholdMs;
                Grid.Begin(p, passDt, windToward, windMs, fallMs);
            }
            quota += Units * Mathf.Max(0f, realDt) / Mathf.Max(0.1f, s.passSeconds);
            int want = Mathf.Max(1, (int)quota); quota = Mathf.Max(0f, quota - want);
            if (acc > s.maxPassGameS) want = int.MaxValue; // behind (a fast time scale): the whole budget every frame
            sw.Restart(); bool done = false;
            double t0 = 0;
            for (int u = 0; u < want && !done; u++)
            {
                string what = calmRow >= 0 ? "calm" : publishRow < 0 ? "work" : "publish";
                if (calmRow >= 0) CalmRow();
                else if (publishRow < 0) { if (Grid.Work(1)) { Finish(false); what = "finish"; } }
                else done = PublishRow();
                double t1 = sw.Elapsed.TotalMilliseconds; if (t1 - t0 > WorstUnitMs) { WorstUnitMs = (float)(t1 - t0); WorstUnitWhat = what; } t0 = t1;
                if (t1 >= s.budgetMs) break;
            }
            FrameMs = (float)sw.Elapsed.TotalMilliseconds; passMs += FrameMs; WorstFrameMs = Mathf.Max(WorstFrameMs, FrameMs);
            if (done) LastPassMs = passMs;
        }

        // a whole pass at once (tests, stills, the time-lapse)
        public void Pass(in DriftParams p, float dt, Vector2 windToward, float windMs, float fallMs)
        {
            while (calmRow >= 0) CalmRow();
            if (publishRow >= 0) while (!PublishRow()) { }
            if (Grid.Busy) Grid.Abort();
            passDt = dt; sw.Restart(); calmDir = windToward; calmWind = windMs > p.thresholdMs;
            Grid.Begin(p, dt, windToward, windMs, fallMs);
            while (!Grid.Work(int.MaxValue)) { }
            Finish(true); LastPassMs = (float)sw.Elapsed.TotalMilliseconds;
        }

        void Finish(bool publishNow)
        {
            // what went out over the downwind edges lands on the edge cells (nothing leaves the world)
            int ex = Grid.StepSX > 0 ? Nx - 1 : 0, ez = Grid.StepSZ > 0 ? Nz - 1 : 0;
            for (int j = 0; j < Nz; j++) if (Grid.OutX[j] > 0f) { Grid.Snow[Index(ex, j)] += Grid.OutX[j]; PutBack += Grid.OutX[j]; }
            for (int i = 0; i < Nx; i++) if (Grid.OutZ[i] > 0f) { Grid.Snow[Index(i, ez)] += Grid.OutZ[i]; PutBack += Grid.OutZ[i]; }
            Passes++; GameSeconds += passDt; LastPassGameS = passDt;
            calmShare = DriftGrid.CalmShare(calmWind ? Calm : 0f, passDt, out calmRounds, CalmDownwind ? 0.35f : 0.2f); calmRow = 0; // no drift, no calm
            if (calmFlatAt != CalmFlatDeg || calmSteepAt != CalmSteepDeg) { Grid.SetCalmSlopes(CalmFlatDeg, CalmSteepDeg); calmFlatAt = CalmFlatDeg; calmSteepAt = CalmSteepDeg; }
            if (publishNow) { while (calmRow >= 0) CalmRow(); while (!PublishRow()) { } }
        }

        // one row of evening out: each cell trades with its east and north neighbour a share of the difference in their change
        // (drifted - born), never more than the giver holds; what one loses the other gains, so the total is exact
        void CalmRow()
        {
            if (calmRounds > 0) Grid.CalmRows(Born, calmShare, calmRow, calmRow + 1, CalmDownwind ? calmDir : Vector2.zero);
            if (++calmRow < Nz) return;
            if (--calmRounds > 0) { calmRow = 0; return; }
            calmRow = -1; pubScale = new float[Nx * Nz]; pubAdd = new float[Nx * Nz]; publishRow = 0;
        }
        void Publish() { calmRow = -1; pubScale = new float[Nx * Nz]; pubAdd = new float[Nx * Nz]; publishRow = 0; while (!PublishRow()) { } }

        // one row of the next view (the snow does not change meanwhile: the next pass starts after it); true = published.
        // Rows 0..Nz-1: the change per cell, smoothed along x; rows Nz..2Nz-1: smoothed along z, then Scale and Add.
        bool PublishRow()
        {
            int n = Nx * Nz, r = publishRow;
            if (pubD == null || pubD.Length != n) { pubD = new float[n]; pubDx = new float[n]; }
            if (!SmoothView) { if (r < Nz) { for (int i = 0; i < Nx; i++) { int k = Index(i, r); pubDx[k] = Mathf.Max(0f, Grid.Snow[k]) - Born[k]; } } else ViewRow(r - Nz, pubDx); }
            else if (r < Nz)
            {
                var snow = Grid.Snow;
                for (int i = 0; i < Nx; i++) { int k = Index(i, r); pubD[k] = Mathf.Max(0f, snow[k]) - Born[k]; }
                for (int i = 0; i < Nx; i++) { int k = Index(i, r); pubDx[k] = Smooth(pubD[Index(Mathf.Max(0, i - 1), r)], pubD[k], pubD[Index(Mathf.Min(Nx - 1, i + 1), r)]); }
            }
            else
            {
                int j = r - Nz, a = Mathf.Max(0, j - 1), b = Mathf.Min(Nz - 1, j + 1);
                for (int i = 0; i < Nx; i++) pubD[Index(i, j)] = Smooth(pubDx[Index(i, a)], pubDx[Index(i, j)], pubDx[Index(i, b)]);
                ViewRow(j, pubD); // row j of pubD is final (rows above it are no longer read as pubDx)
            }
            if (++publishRow < 2 * Nz) return false;
            View = new WorldDriftView(Origin, Cell, Nx, Nz, (View?.Version ?? 0) + 1, pubScale, pubAdd);
            publishRow = -1; pubScale = pubAdd = null; return true;
        }
        static float Smooth(float a, float b, float c) => 0.25f * a + 0.5f * b + 0.25f * c;
        void ViewRow(int j, float[] d)
        {
            for (int i = 0; i < Nx; i++)
            {
                int k = Index(i, j); float b = Born[k], now = b + d[k];
                if (now >= b) { pubScale[k] = 1f; pubAdd[k] = now - b; }
                else { pubScale[k] = b > 1e-6f ? Mathf.Max(0f, now) / b : 0f; pubAdd[k] = 0f; }
            }
        }
    }
}
