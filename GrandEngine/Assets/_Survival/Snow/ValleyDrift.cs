using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Snow
{
    [System.Serializable]
    public sealed class ValleyDriftSettings
    {
        [Tooltip("WORLD-DRIFT SEAM: the slow coarse drift over the valley outside the fine window is on (off = the snow out there only catches up with the snowfall)")] public bool on = false;
        [Tooltip("Coarse cell, m (whole fine-drift cells)")] [Min(1f)] public float cell = 4f;
        [Tooltip("With the valley drift on, the window takes and gives its edge snow this far beyond its edge, m (the coarse field piles snow right in front of the window and scours right behind it; 10 m meets it with steps of a few cm)")] [Min(1f)] public float bandM = 10f;
        [Tooltip("The most it may take of one frame, ms")] [Min(0.01f)] public float budgetMs = 0.3f;
        [Tooltip("A pass covers at most this much game time, s (long passes grow false dunes)")] [Min(60f)] public float maxPassGameS = 1800f;
        [Tooltip("A pass starts once this much game time is waiting, s (at x1 a pass every 2 game minutes, not one every frame)")] [Min(1f)] public float minPassGameS = 120f;
        [Tooltip("The wind's speed-up up a windward slope on this coarse grid (as Survival_World: 0)")] public float windwardBoost = 0f;
        [Tooltip("The drift's change is evened out per GAME HOUR, downwind, on gentle ground (as Survival_World)")] [Range(0f, 12f)] public float calm = 6f;
        [Range(0f, 30f)] public float calmFlatDeg = 8f;
        [Range(0f, 45f)] public float calmSteepDeg = 20f;
    }

    // WORLD-DRIFT SEAM (Survival_One): the slow coarse drift over the whole valley OUTSIDE the fine window, so what the wind did while
    // the player was away is what they find. It moves only LOOSE snow on the one layer, like the window:
    //  - each pass gathers the loose snow of every 4 m cell from the ground points OUTSIDE the window (the window's points are the
    //    window's), drifts it with the world's rules (no windward boost, no shelter from rises under 2 deg, the downwind calm on
    //    gentle ground), and puts back only its own change on those same points, exactly (no snow made or lost).
    //  - the cells that touch the window are a HOLE: snow blown toward the window stops in front of it, in the band the
    //    window already draws its upwind supply from; nothing is blown over or through the window. What the window blows out of its
    //    downwind edge it already spreads over its downwind band (SnowField.EdgeLine). So the window and the coarse field meet ONLY
    //    through SnowField's existing edge bands.
    //  - the valley's own edges: what blows out over the downwind edge lands on the edge cells (nothing leaves the valley).
    //  - a pass covers at most maxPassGameS of game time (long passes grow false dunes) and is spread over frames inside a budget.
    // Snowfall outside the window stays SnowField's catch-up (this drift has no fall of its own).
    public sealed class ValleyDrift
    {
        public readonly SnowField Field; public readonly GroundData Data; public readonly DriftGrid Grid;
        public readonly int P, Nx, Nz; public readonly float Cell;     // P ground points per side in one coarse cell
        public readonly float[] Born;                                   // each cell's loose snow when the field began (the calm's baseline)
        public float Calm = 6f, CalmFlatDeg = 8f, CalmSteepDeg = 20f;   // per game hour, downwind, on gentle ground (as Survival_World)
        public int Passes { get; private set; }
        public double GameSeconds { get; private set; }
        public float Shortfall { get; private set; }                    // m x points of gain cut because the losses found less snow than the grid thought (the total stays exact)
        public float LastPassMs { get; private set; }
        public float FrameMs { get; private set; }
        public float WorstFrameMs { get; private set; }
        public int HoleCells { get; private set; }
        public bool Busy => stage != Stage.Idle;
        public void ResetWorst() { WorstFrameMs = 0f; }

        enum Stage { Idle, Gather, Drift, Calm, Weigh, Take, Write }
        Stage stage; int row, calmRounds; float acc, passDt, calmShare, passMs; Vector2 passDir; bool calmWind;
        readonly float[] old, give, weight, weightL; readonly int[] open; int startMoves;
        int wi0, wj0, wi1, wj1; // the window's ground points at the gather: [wi0, wi1) x [wj0, wj1)
        readonly System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();

        public static DriftParams Params(DriftSettings fine, ValleyDriftSettings v)
        {
            var p = DriftSim.Params(fine); p.windwardBoost = v.windwardBoost; p.shelterMinDeg = 0f; p.shelterSmooth = 0; return p;
        }

        public ValleyDrift(SnowField field, float cellM = 4f)
        {
            Field = field; Data = field.Data;
            P = Mathf.Max(field.K, field.K * Mathf.RoundToInt(cellM / (Data.Cell * field.K))); Cell = P * Data.Cell; // whole window cells
            Nx = Mathf.Max(2, Data.Nx / P); Nz = Mathf.Max(2, Data.Nz / P); // whole cells only: the valley's last few points (< P) stay as born
            Grid = new DriftGrid(Nx, Nz, Cell) { ShelterCellsPerUnit = 32 };
            Grid.OpenXMin = Grid.OpenXMax = Grid.OpenZMin = Grid.OpenZMax = true;
            Grid.SupplyX = new float[Nz]; Grid.SupplyZ = new float[Nx]; // nothing comes in over the valley's upwind edge
            Grid.Hole = new bool[Nx * Nz];
            old = new float[Nx * Nz]; give = new float[Nx * Nz]; weight = new float[Nx * Nz]; weightL = new float[Nx * Nz]; open = new int[Nx * Nz]; Born = new float[Nx * Nz];
            for (int j = 0; j < Nz; j++) for (int i = 0; i < Nx; i++)
            {
                int c = Grid.Index(i, j); float g = 0f, s = 0f; int all = 0, cnt = 0;
                Points(i, j, out int i0, out int j0, out int i1, out int j1);
                for (int b = j0; b < j1; b++) for (int a = i0; a < i1; a++)
                {
                    int n = Data.Index(a, b); g += Data.GroundAt(a, b) + Data.PackedLayer[n]; all++;
                    if (Field.WallAt(n)) continue; s += Data.LooseLayer[n]; cnt++;
                }
                Grid.Ground[c] = g / Mathf.Max(1, all); Born[c] = cnt > 0 ? s / cnt : 0f;
            }
            Grid.FinishGround(); Grid.SetCalmSlopes(CalmFlatDeg, CalmSteepDeg);
            stale = new bool[Nx * Nz];
            Data.Shifted += OnShifted;
        }
        public void Detach() { Data.Shifted -= OnShifted; }

        // ---- TERRAIN-1b / the drift seam: the ground window moved (di, dj) points ----
        // A pass in flight is dropped (its game time waits for the next). The coarse grid moves with the land (whole coarse cells);
        // the cells that came in are stale: their ground and baseline are read at the next pass's start (the window has filled
        // them by then). Their baseline is the generator's loose snow (what the field would have found there when it began), so
        // the calm evens out only what the wind did since, as for the cells that never left.
        bool[] stale; bool anyStale;
        public int ShiftsTaken { get; private set; }
        public int CellsRefreshed { get; private set; }
        void OnShifted(int di, int dj)
        {
            ShiftsTaken++;
            if (stage != Stage.Idle) { Grid.Abort(); stage = Stage.Idle; acc += passDt; Dropped++; }
            if (di % P == 0 && dj % P == 0)
            {
                int dx = di / P, dz = dj / P;
                GroundData.ShiftGrid(Grid.Ground, Nx, Nz, dx, dz, 0f); GroundData.ShiftGrid(Born, Nx, Nz, dx, dz, 0f);
                GroundData.ShiftGrid(stale, Nx, Nz, dx, dz, true);
            }
            else for (int k = 0; k < stale.Length; k++) stale[k] = true;
            anyStale = true;
        }
        void Refresh()
        {
            anyStale = false;
            for (int j = 0; j < Nz; j++) for (int i = 0; i < Nx; i++)
            {
                int c = Grid.Index(i, j); if (!stale[c]) continue; stale[c] = false; CellsRefreshed++;
                float g = 0f, s = 0f; int all = 0, cnt = 0;
                Points(i, j, out int i0, out int j0, out int i1, out int j1);
                for (int b = j0; b < j1; b++) for (int a = i0; a < i1; a++)
                {
                    int n = Data.Index(a, b); g += Data.GroundAt(a, b) + Data.PackedLayer[n]; all++;
                    if (Field.WallAt(n)) continue; s += Data.GeneratedLooseAt(n); cnt++;
                }
                Grid.Ground[c] = g / Mathf.Max(1, all); Born[c] = cnt > 0 ? s / cnt : 0f;
            }
            Grid.FinishGround(); Grid.SetCalmSlopes(CalmFlatDeg, CalmSteepDeg);
        }

        void Points(int i, int j, out int i0, out int j0, out int i1, out int j1)
        {
            i0 = i * P; j0 = j * P; i1 = i0 + P; j1 = j0 + P;
        }
        float HoleSnow(int i0, int j0, int i1, int j1)
        {
            float s = 0f; int m = 0;
            for (int b = j0; b < j1; b++) for (int a = i0; a < i1; a++) { int n = Data.Index(a, b); if (Field.WallAt(n)) continue; s += Data.LooseLayer[n]; m++; }
            return m > 0 ? s / m : 0f;
        }
        bool InWin(int a, int b) => a >= wi0 && a < wi1 && b >= wj0 && b < wj1;

        // a frame: game time in; at most budgetMs of work
        public void Tick(in DriftParams p, float gameDt, float budgetMs, float maxPassGameS, Vector2 windToward, float windMs, float minPassGameS = 0f)
        {
            FrameMs = 0f;
            // under the threshold the wind moves nothing and there is no calm either: that time is simply over
            if (windMs <= p.thresholdMs) { if (stage == Stage.Idle) acc = 0f; }
            else acc += Mathf.Max(0f, gameDt);
            if (stage == Stage.Idle)
            {
                if (acc <= 0f || acc < minPassGameS) return;
                passDt = Mathf.Min(acc, Mathf.Max(1f, maxPassGameS)); acc -= passDt; passMs = 0f;
                passDir = windToward; calmWind = windMs > p.thresholdMs; prm = p; pwind = windMs;
                Begin();
            }
            sw.Restart();
            while (stage != Stage.Idle && sw.Elapsed.TotalMilliseconds < budgetMs) { CheckWindow(); Work(1); }
            FrameMs = (float)sw.Elapsed.TotalMilliseconds; passMs += FrameMs; WorstFrameMs = Mathf.Max(WorstFrameMs, FrameMs);
        }
        DriftParams prm; float pwind;

        // the whole pass at once (tests, the checks)
        public void Pass(in DriftParams p, float dt, Vector2 windToward, float windMs)
        {
            while (stage != Stage.Idle) Work(int.MaxValue);
            passDt = dt; passDir = windToward; calmWind = windMs > p.thresholdMs; prm = p; pwind = windMs; sw.Restart();
            Begin(); while (stage != Stage.Idle) Work(int.MaxValue);
            LastPassMs = (float)sw.Elapsed.TotalMilliseconds;
        }

        void Begin()
        {
            if (anyStale) Refresh();
            int k = Field.K; wi0 = Field.WinX0 * k; wj0 = Field.WinZ0 * k;
            wi1 = Mathf.Min(Data.Nx, (Field.WinX0 + Field.Drift.Nx) * k); wj1 = Mathf.Min(Data.Nz, (Field.WinZ0 + Field.Drift.Nz) * k);
            Grid.PrepareOrder(passDir); stage = Stage.Gather; row = 0; HoleCells = 0; startMoves = Field.WindowMoves;
        }
        // the window moved under a pass: its points are no longer ours, so the pass is dropped and its game time waits for the next
        public int Dropped { get; private set; }
        void CheckWindow()
        {
            if (stage == Stage.Idle || Field.WindowMoves == startMoves) return;
            if (stage == Stage.Weigh || stage == Stage.Take || stage == Stage.Write) return; // the write keeps to the points it began with; the window's own step
                                                                       // puts back only its change, so both edits stay
            Grid.Abort(); stage = Stage.Idle; acc += passDt; Dropped++;
        }

        void Work(int units)
        {
            while (units-- > 0 && stage != Stage.Idle)
            {
                switch (stage)
                {
                    case Stage.Gather:
                        GatherRow(row);
                        if (++row >= Nz) { Grid.Begin(prm, passDt, passDir, pwind, 0f); stage = Stage.Drift; }
                        break;
                    case Stage.Drift:
                        if (Grid.Work(1)) { PutBackEdges(); calmShare = DriftGrid.CalmShare(calmWind ? Calm : 0f, passDt, out calmRounds, 0.35f); row = 0; if (calmRounds > 0) stage = Stage.Calm; else BeginWeigh(); }
                        break;
                    case Stage.Calm:
                        Grid.CalmRows(Born, calmShare, row, row + 1, passDir);
                        if (++row >= Nz) { row = 0; if (--calmRounds <= 0) BeginWeigh(); }
                        break;
                    case Stage.Weigh:
                        WeighRow(row);
                        if (++row >= Data.Nz) { row = 0; stage = Stage.Take; taken = 0.0; planned = 0.0; for (int c = 0; c < give.Length; c++) if (give[c] > 0f) planned += give[c]; for (int c = 0; c < give.Length; c++) if ((give[c] > 0f && weight[c] <= 0f) || (give[c] < 0f && weightL[c] <= 0f)) Unplaced += Mathf.Abs(give[c]); }
                        break;
                    case Stage.Take:
                        WriteRow(row, false);
                        if (++row >= Data.Nz) { row = 0; stage = Stage.Write; gainScale = planned > 0.0 ? (float)(taken / planned) : 0f; if (planned > 0.0) Shortfall += (float)(planned - taken); }
                        break;
                    case Stage.Write:
                        WriteRow(row, true);
                        if (++row >= Data.Nz) { stage = Stage.Idle; Passes++; GameSeconds += passDt; LastPassMs = passMs; }
                        break;
                }
            }
        }

        void GatherRow(int j)
        {
            var loose = Data.LooseLayer;
            for (int i = 0; i < Nx; i++)
            {
                int c = Grid.Index(i, j); Points(i, j, out int i0, out int j0, out int i1, out int j1);
                float s = 0f; int cnt = 0, inside = 0, all = 0;
                for (int b = j0; b < j1; b++) for (int a = i0; a < i1; a++)
                {
                    all++; if (InWin(a, b)) { inside++; continue; }
                    int n = Data.Index(a, b); if (Field.WallAt(n)) continue; s += loose[n]; cnt++;
                }
                // a cell that touches the window is a hole: its outside points are in the window's edge band (SnowField takes and gives
                // there), and a part cell would hold less snow than the grid thinks it does
                bool hole = inside > 0 || cnt == 0;
                Grid.Hole[c] = hole; Grid.Blocked[c] = hole; if (hole) HoleCells++;
                open[c] = hole ? 0 : cnt; Grid.Snow[c] = hole ? 0f : s / cnt; old[c] = Grid.Snow[c];
                // the hole stands as high as the snow on it, so the shelter upwind of it sees the window's snow, not a pit
                Grid.ObstacleTop[c] = hole ? Grid.Ground[c] + HoleSnow(i0, j0, i1, j1) : float.NaN;
            }
        }

        // what went out over the valley's downwind edges lands on its edge cells (as Survival_World: nothing leaves)
        void PutBackEdges()
        {
            int ex = Grid.StepSX > 0 ? Nx - 1 : 0, ez = Grid.StepSZ > 0 ? Nz - 1 : 0;
            for (int j = 0; j < Nz; j++) if (Grid.OutX[j] > 0f) PutOn(ex, j, Grid.OutX[j], true);
            for (int i = 0; i < Nx; i++) if (Grid.OutZ[i] > 0f) PutOn(i, ez, Grid.OutZ[i], false);
        }
        void PutOn(int i, int j, float m, bool alongZ)
        {
            int c = Grid.Index(i, j); if (!Grid.Hole[c]) { Grid.Snow[c] += m; return; }
            // a hole on the edge: the nearest open edge cell along that edge takes it
            int n = alongZ ? Nz : Nx;
            for (int d = 1; d < n; d++)
                foreach (int s in new[] { -d, d })
                {
                    int q = alongZ ? j + s : i + s; if (q < 0 || q >= n) continue;
                    int k = alongZ ? Grid.Index(i, q) : Grid.Index(q, j); if (!Grid.Hole[k]) { Grid.Snow[k] += m; return; }
                }
            Shortfall += m * P * P;
        }

        // the change goes back as a smooth TENT splat (each point takes from the 4 nearest cell centres, bilinear), so no 4 m steps;
        // each cell's change is shared over the open points its tent covers by weights that add up to 1, so the total is exact.
        // A gain is shared by tent weight; a loss by tent weight x the snow each point holds (a thin point gives little).
        void BeginWeigh()
        {
            for (int c = 0; c < give.Length; c++)
            {
                give[c] = open[c] > 0 ? (Mathf.Max(0f, Grid.Snow[c]) - old[c]) * P * P : 0f; // the grid keeps depth x a whole cell
                weight[c] = 0f; weightL[c] = 0f;
            }
            row = 0; stage = Stage.Weigh;
        }
        bool Ours(int a, int b, int n) => a < Nx * P && b < Nz * P && !InWin(a, b) && !Field.WallAt(n);
        // the point's 4 tent cells and weights (cells clamped at the valley's edge, so the edge half-cells count fully)
        readonly int[] tc = new int[4]; readonly float[] tw = new float[4];
        void Tent(int a, int b)
        {
            float fx = (a + 0.5f) / P - 0.5f, fz = (b + 0.5f) / P - 0.5f;
            int ia = Mathf.FloorToInt(fx), ja = Mathf.FloorToInt(fz); float u = fx - ia, v = fz - ja;
            int i0 = Mathf.Clamp(ia, 0, Nx - 1), i1 = Mathf.Clamp(ia + 1, 0, Nx - 1), j0 = Mathf.Clamp(ja, 0, Nz - 1), j1 = Mathf.Clamp(ja + 1, 0, Nz - 1);
            tc[0] = Grid.Index(i0, j0); tw[0] = (1f - u) * (1f - v);
            tc[1] = Grid.Index(i1, j0); tw[1] = u * (1f - v);
            tc[2] = Grid.Index(i0, j1); tw[2] = (1f - u) * v;
            tc[3] = Grid.Index(i1, j1); tw[3] = u * v;
        }
        void WeighRow(int b)
        {
            for (int a = 0; a < Data.Nx; a++)
            {
                int n = Data.Index(a, b); if (!Ours(a, b, n)) continue;
                Tent(a, b); float l = Data.LooseLayer[n]; for (int q = 0; q < 4; q++) { weight[tc[q]] += tw[q]; weightL[tc[q]] += tw[q] * l; }
            }
        }
        // two sweeps: the losses first (a point never below zero), then the gains scaled to exactly what was taken, so the total is
        // exact by construction (Shortfall = the gains cut, m x points; tiny)
        double taken, planned; float gainScale;
        void WriteRow(int b, bool gains)
        {
            var loose = Data.LooseLayer; int lo = int.MaxValue, hi = -1;
            for (int a = 0; a < Data.Nx; a++)
            {
                int n = Data.Index(a, b); if (!Ours(a, b, n)) continue;
                Tent(a, b); float add = 0f, l = loose[n];
                for (int q = 0; q < 4; q++)
                {
                    int c = tc[q]; float gv = give[c];
                    if (gains) { if (gv > 0f && weight[c] > 0f) add += gv * tw[q] / weight[c]; }
                    else if (gv < 0f && weightL[c] > 0f) add += gv * tw[q] * l / weightL[c]; // a loss is taken where the snow is
                }
                if (add == 0f) continue;
                if (gains) add *= gainScale;
                else { add = Mathf.Max(add, -l); taken -= add; }
                loose[n] = l + add;
                if (Mathf.Abs(add) >= 0.0005f) { lo = Mathf.Min(lo, a); hi = Mathf.Max(hi, a); }
            }
            if (hi >= 0) Data.MarkSnowChanged(lo, b, hi, b);
        }
        // a cell whose change found no point to land on (all its tent points are the window's or walls): kept as Shortfall
        public float Unplaced { get; private set; }
    }
}
