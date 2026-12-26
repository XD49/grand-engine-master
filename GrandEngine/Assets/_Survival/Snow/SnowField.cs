using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Snow
{
    // S0-SNOW-MERGE step 1: the snow rules on the ONE snow layer of a GroundData (loose on packed, per point). No copy of its own:
    // the drift, snowfall, footprints, the shovel and the fire all read and write GroundData directly.
    //  - The drift (DriftSim, coarse: K x K ground points a cell) runs on a WINDOW around a focus point (the player). It moves only
    //    LOOSE snow; packed snow is part of the ground it blows over. Each step copies the window's loose snow in, steps, and puts the
    //    change back exactly (no blend), so no snow is made. The upwind edge of a window that is not the grid's edge lets in what the
    //    wind there can carry, so the window's edge is not scoured.
    //  - Snowfall inside the window comes with the drift step. Outside it, each coarse cell remembers how much had fallen when it was
    //    last brought up to date, and catches up when the window reaches it or the slow round robin (CatchUpSome) passes.
    //  - Footprints are Move's packing (S0-MOVE): loose snow under the foot is pressed into packed snow. New snow lands loose on top,
    //    so a track fills up again.
    //  - The mesh: every layer write fires GroundData.CellChanged (the chunks rebuild, budgeted); the drift's tiny changes are only
    //    shown once a coarse cell has changed by writeStep.
    // Window radius 0 = the whole grid (the Survival_Snow scene, the tests).
    public sealed class SnowField
    {
        public readonly GroundData Data; public readonly int K; // ground points per drift cell (per side)
        public readonly float WindowRadius;
        public readonly int LatticeX, LatticeZ;                // drift cells over the whole grid
        public DriftSim Drift { get; private set; }             // the window's drift grid
        public int WinX0 { get; private set; }                  // the window's first drift cell in the lattice
        public int WinZ0 { get; private set; }
        public int WindowMoves { get; private set; }
        public int CaughtUp { get; private set; }               // cells brought up to date outside the window so far
        public double Fallen { get; private set; }              // m of snow fallen on open ground since the start
        public float HoldDeg = 50f;                             // snowfall only lands where the ground is under this slope

        bool[] wallPoint;                                        // ground points under a wall: no snow
        readonly float[] clock;                                  // per lattice cell: Fallen when it was last up to date
        readonly List<Wall> walls = new List<Wall>();
        float[] old, unshown; int[] count; int catchCursor; bool haveWindow;
        struct Wall { public Vector3 Centre; public float Yaw, Length, Thick, Top; public int Id; }
        int nextWallId;

        public SnowField(GroundData data, int cellsPerDrift, float windowRadius = 0f)
        {
            Data = data; K = Mathf.Max(1, cellsPerDrift); WindowRadius = Mathf.Max(0f, windowRadius);
            LatticeX = (data.Nx + K - 1) / K; LatticeZ = (data.Nz + K - 1) / K;
            wallPoint = new bool[data.Nx * data.Nz]; clock = new float[LatticeX * LatticeZ];
            SetFocus(new Vector3(data.Origin.x + data.SizeX * 0.5f, 0f, data.Origin.y + data.SizeZ * 0.5f));
            data.Shifted += OnShifted; data.PageExported += OnPageOut; data.PageImported += OnPageIn;
        }
        // a new field on the same ground (the rig re-binds): this one stops listening
        public void Detach() { Data.Shifted -= OnShifted; Data.PageExported -= OnPageOut; Data.PageImported -= OnPageIn; }

        // ---- TERRAIN-1b: the ground is a window that moved (di, dj) points; the world moved back by as many cells ----
        // The snow itself moved with the layer. Here: the snowfall clocks (per lattice cell), the wall points, the walls' centres,
        // the drift window (same land: its lattice origin moves back), the redraw queue. A step in flight is dropped (its game time
        // is given to the next one). Cells that came in have clock 0 (all the snow fallen so far lands when they are caught up),
        // unless their page comes back from the store (OnPageIn puts its own clocks back).
        public int ShiftsTaken { get; private set; }
        public void OnShifted(int di, int dj)
        {
            ShiftsTaken++;
            if (Stepping) AbortStep();
            MoveMarks(di, dj);
            GroundData.ShiftGrid(wallPoint, Data.Nx, Data.Nz, di, dj, false);
            foreach (var w in walls) MarkPoints(w, false); // a wall whose land came back in: its points again
            if (di % K == 0 && dj % K == 0)
            {
                int dx = di / K, dz = dj / K;
                GroundData.ShiftGrid(clock, LatticeX, LatticeZ, dx, dz, 0f);
                if (haveWindow)
                {
                    int x0 = WinX0 - dx, z0 = WinZ0 - dz;
                    if (x0 >= 0 && z0 >= 0 && x0 + Drift.Nx <= LatticeX && z0 + Drift.Nz <= LatticeZ)
                    {
                        WinX0 = x0; WinZ0 = z0;
                        Drift.OpenXMin = x0 > 0; Drift.OpenXMax = x0 + Drift.Nx < LatticeX; Drift.OpenZMin = z0 > 0; Drift.OpenZMax = z0 + Drift.Nz < LatticeZ;
                        return;
                    }
                    haveWindow = false; // the window's land left the grid: made again where the rig next asks
                }
            }
            else { System.Array.Clear(clock, 0, clock.Length); haveWindow = false; } // (not whole cells: every cell catches up from 0)
            if (!haveWindow) SetFocus(new Vector3(Data.Origin.x + Data.SizeX * 0.5f, 0f, Data.Origin.y + Data.SizeZ * 0.5f));
        }
        const string ClockKey = "snow.clock";
        void OnPageOut(GroundData.Page p, int i0, int j0)
        {
            if (i0 % K != 0 || j0 % K != 0 || p.W % K != 0 || p.H % K != 0) return;
            int w = p.W / K, h = p.H / K; var a = new float[w * h];
            for (int z = 0; z < h; z++) for (int x = 0; x < w; x++) { int lx = i0 / K + x, lz = j0 / K + z; if (lx < LatticeX && lz < LatticeZ) a[z * w + x] = clock[lz * LatticeX + lx]; }
            if (p.Extra == null) p.Extra = new Dictionary<string, float[]>(); p.Extra[ClockKey] = a;
        }
        void OnPageIn(GroundData.Page p, int i0, int j0)
        {
            if (p.Extra == null || !p.Extra.TryGetValue(ClockKey, out var a) || i0 % K != 0 || j0 % K != 0) return;
            int w = p.W / K, h = p.H / K;
            for (int z = 0; z < h; z++) for (int x = 0; x < w; x++) { int lx = i0 / K + x, lz = j0 / K + z; if (lx < LatticeX && lz < LatticeZ) clock[lz * LatticeX + lx] = a[z * w + x]; }
        }

        public int C(int i, int j) => (j / K) * LatticeX + (i / K);
        public float DepthAt(float x, float z) { Data.Nearest(x, z, out int i, out int j); return Data.SnowAt(i, j); }
        public float DepthOf(int n) => Data.LooseLayer[n] + Data.PackedLayer[n];
        public float[] DepthSnapshot() { var a = new float[Data.Nx * Data.Nz]; for (int n = 0; n < a.Length; n++) a[n] = DepthOf(n); return a; }
        public double Total() { double s = 0; for (int n = 0; n < wallPoint.Length; n++) s += DepthOf(n); return s; } // tests / checks only
        public bool WholeGrid => WindowRadius <= 0f;
        public bool WallAt(int n) => NoSnow(n);                // WORLD-DRIFT SEAM: the valley drift keeps off the wall's points too
        // BIOME-1: no snow settles or drifts onto open water either (a wall's points or a water point)
        bool NoSnow(int n) => wallPoint[n] || Data.WaterPoint(n);

        // ---- the window ----
        public const float NearM = 12f;
        // move the window to cover `p` (re-made only once the focus has left its middle half)
        public void SetFocus(Vector3 p)
        {
            float dc = Data.Cell * K;
            int wx = WholeGrid ? LatticeX : Mathf.Min(LatticeX, Mathf.Max(2, 2 * Mathf.CeilToInt(WindowRadius / dc)));
            int wz = WholeGrid ? LatticeZ : Mathf.Min(LatticeZ, Mathf.Max(2, 2 * Mathf.CeilToInt(WindowRadius / dc)));
            int cx = Mathf.FloorToInt((p.x - Data.Origin.x) / dc), cz = Mathf.FloorToInt((p.z - Data.Origin.y) / dc);
            int x0 = Mathf.Clamp(cx - wx / 2, 0, LatticeX - wx), z0 = Mathf.Clamp(cz - wz / 2, 0, LatticeZ - wz);
            if (haveWindow && Drift.Nx == wx && Drift.Nz == wz)
            {
                if (x0 == WinX0 && z0 == WinZ0) return;
                if (Mathf.Abs(cx - (WinX0 + wx / 2)) <= wx / 4 && Mathf.Abs(cz - (WinZ0 + wz / 2)) <= wz / 4) return;
            }
            if (!haveWindow || Drift.Nx != wx || Drift.Nz != wz)
            {
                Drift = new DriftSim(wx, wz, dc); old = new float[wx * wz]; unshown = new float[wx * wz]; count = new int[wx * wz];
            }
            else { System.Array.Clear(unshown, 0, unshown.Length); for (int k = 0; k < Drift.Blocked.Length; k++) { Drift.Blocked[k] = false; Drift.ObstacleTop[k] = float.NaN; } }
            if (Stepping) AbortStep();
            WinX0 = x0; WinZ0 = z0; haveWindow = true; WindowMoves++;
            Drift.OpenXMin = x0 > 0; Drift.OpenXMax = x0 + wx < LatticeX; Drift.OpenZMin = z0 > 0; Drift.OpenZMax = z0 + wz < LatticeZ;
            // GATES-3: the snow round him is brought up to date and marked at once; the rest of the window row by row as the next step
            // gathers it, its marks with that step's (all 14400 cells here took one frame 17-20 ms). No step reads a row before that.
            int near = Mathf.CeilToInt(NearM / dc);
            for (int z = Mathf.Max(z0, cz - near); z <= Mathf.Min(z0 + wz - 1, cz + near); z++) for (int x = Mathf.Max(x0, cx - near); x <= Mathf.Min(x0 + wx - 1, cx + near); x++) CatchUp(x, z, 0f, true);
            foreach (var w in walls) RasterWall(w);
        }

        // the window cell (x, z) -> its ground points [i0, i1) x [j0, j1)
        void Points(int lx, int lz, out int i0, out int j0, out int i1, out int j1)
        {
            i0 = lx * K; j0 = lz * K; i1 = Mathf.Min(i0 + K, Data.Nx); j1 = Mathf.Min(j0 + K, Data.Nz);
        }

        // ---- PERF-1: the band and catch-up redraws, sent once per step ----
        // A drift step touches each band cell several times (its catch-up, the supply sum, the take or give); each touch used to
        // mark its points. Now a touched lattice cell is queued once and the queue is sent when the step is done (or, outside a
        // step, at the end of the call). The snow itself is written at once, as before: this is the redraw only.
        // GATES-3 (the Lead 12-26): the step's marks are its last phase (Stage.Show), MarksPerUnit a unit, inside the frame's budget.
        // They all went out in the step's last frame before (2500 cells in the middle, 7500 at most: 2-5 ms over the budget).
        bool[] queued; readonly List<int> queue = new List<int>();
        void MarkLater(int c)
        {
            if (queued == null) queued = new bool[LatticeX * LatticeZ];
            if (queued[c]) return; queued[c] = true; queue.Add(c);
        }
        // GATES-3 (the Checker 12-26): the ground has moved under the waiting marks: point (i, j) is (i - di, j - dj) now. They were sent
        // from here by their old numbers, one shift away from the snow that changed. They take their new numbers and wait for the next
        // send (this rig's CatchUpSome or the next step's end), when every listener has moved too. Cells that left the grid go.
        void MoveMarks(int di, int dj)
        {
            if (MarksWaiting == 0) return;
            var was = queue.GetRange(sent, MarksWaiting); foreach (int c in was) queued[c] = false; queue.Clear(); sent = 0;
            if (di % K != 0 || dj % K != 0) { foreach (int c in was) { Points(c % LatticeX, c / LatticeX, out int i0, out int j0, out int i1, out int j1); Data.MarkSnowChanged(i0 - di, j0 - dj, i1 - 1 - di, j1 - 1 - dj); } return; }
            foreach (int c in was) { int x = c % LatticeX - di / K, z = c / LatticeX - dj / K; if (x >= 0 && z >= 0 && x < LatticeX && z < LatticeZ) MarkLater(z * LatticeX + x); }
        }
        public const int MarksPerUnit = 32, MarksPerCall = 512; int sent; // queue[0..sent) has gone out already
        // up to `most` marks sent, the oldest first; true = none left
        bool SendSome(int most)
        {
            for (; most > 0 && sent < queue.Count; most--, sent++)
            {
                int c = queue[sent]; queued[c] = false;
                Points(c % LatticeX, c / LatticeX, out int i0, out int j0, out int i1, out int j1); Data.MarkSnowChanged(i0, j0, i1 - 1, j1 - 1);
            }
            if (sent < queue.Count) return false;
            queue.Clear(); sent = 0; return true;
        }
        public int MarksWaiting => queue.Count - sent;

        // ---- snowfall outside the window: catch up ----
        // bring lattice cell (lx, lz) up to date if it is at least `min` m behind. Returns true if it changed.
        // now: mark it here (else with the marks that wait)
        bool CatchUp(int lx, int lz, float min, bool now = false)
        {
            int c = lz * LatticeX + lx; float add = (float)Fallen - clock[c]; // (both rounded alike: a current cell read a hair behind, and the whole window was marked for nothing)
            if (add <= 0f) return false;
            if (add < min) return false;
            clock[c] = (float)Fallen;
            Points(lx, lz, out int i0, out int j0, out int i1, out int j1);
            float holdTan = Mathf.Tan(Mathf.Clamp(HoldDeg, 1f, 89f) * Mathf.Deg2Rad);
            var loose = Data.LooseLayer;
            for (int j = j0; j < j1; j++) for (int i = i0; i < i1; i++)
            {
                int n = Data.Index(i, j); if (NoSnow(n) || PointSlopeTan(i, j) >= holdTan) continue;
                loose[n] += add;
            }
            if (now) Data.MarkSnowChanged(i0, j0, i1 - 1, j1 - 1); else MarkLater(c); CaughtUp++;
            return true;
        }
        float PointSlopeTan(int i, int j)
        {
            int l = Mathf.Max(i - 1, 0), r = Mathf.Min(i + 1, Data.Nx - 1), b = Mathf.Max(j - 1, 0), f = Mathf.Min(j + 1, Data.Nz - 1);
            float gx = (Data.GroundAt(r, j) - Data.GroundAt(l, j)) / ((r - l) * Data.Cell), gz = (Data.GroundAt(i, f) - Data.GroundAt(i, b)) / ((f - b) * Data.Cell);
            return Mathf.Sqrt(gx * gx + gz * gz);
        }
        // the slow pass over the cells outside the window: up to `cells` looked at, those at least `min` m behind brought up to date
        public int CatchUpSome(int cells, float min)
        {
            int done = 0, total = LatticeX * LatticeZ;
            for (int k = 0; k < cells; k++)
            {
                int c = catchCursor++ % total; int lx = c % LatticeX, lz = c / LatticeX;
                if (Stepping && InWindow(lx, lz)) continue; // (the step in flight has its own hold on the window's clocks)
                if (CatchUp(lx, lz, min)) done++;
            }
            if (!Stepping) SendSome(Mathf.Max(MarksPerCall, 2 * cells)); // (more than it can add, so the queue runs dry)
            return done;
        }
        public bool InWindow(int lx, int lz) => lx >= WinX0 && lz >= WinZ0 && lx < WinX0 + Drift.Nx && lz < WinZ0 + Drift.Nz;
        public bool InWindow(float x, float z)
        {
            float dc = Data.Cell * K; return InWindow(Mathf.FloorToInt((x - Data.Origin.x) / dc), Mathf.FloorToInt((z - Data.Origin.y) / dc));
        }

        // ---- the wall: its drift cells are blocked, the ground under it holds no snow ----
        // LEAN-TO 1 (Coder 4, the Lead's OK 12-13): returns the wall's id, for RemoveWall
        public int SetWall(Vector3 centre, float yawDeg, float length, float thick, float top)
        {
            if (Stepping) AbortStep();
            var w = new Wall { Centre = centre, Yaw = yawDeg, Length = length, Thick = thick, Top = top, Id = ++nextWallId }; walls.Add(w);
            MarkPoints(w, true);
            RasterWall(w);
            return w.Id;
        }
        // LEAN-TO 1: a wall taken away (a lean-to fallen or burnt): its ground points hold snow again (snow falls and drifts there
        // from now on; nothing is put back), its drift cells open; the other walls stay as they were. False if there is no such wall
        public bool RemoveWall(int id)
        {
            int at = walls.FindIndex(x => x.Id == id); if (at < 0) return false;
            if (Stepping) AbortStep();
            var gone = walls[at]; walls.RemoveAt(at);
            MarkPoints(gone, false, false);
            foreach (var w in walls) MarkPoints(w, false);
            if (haveWindow) for (int k = 0; k < Drift.Blocked.Length; k++) { Drift.Blocked[k] = false; Drift.ObstacleTop[k] = float.NaN; }
            if (haveWindow) foreach (var w in walls) RasterWall(w);
            return true;
        }
        public int WallCount => walls.Count;
        void MarkPoints(Wall w, bool clearSnow, bool mark = true)
        {
            var centre = w.Centre; float length = w.Length, thick = w.Thick;
            var rot = Quaternion.Euler(0f, -w.Yaw, 0f); float hl = length * 0.5f, ht = Mathf.Max(thick * 0.5f, Data.Cell * K * 0.5f), reach = hl + ht + Data.Cell * K;
            Data.Nearest(centre.x - reach, centre.z - reach, out int ia, out int ja); Data.Nearest(centre.x + reach, centre.z + reach, out int ib, out int jb);
            for (int j = ja; j <= jb; j++) for (int i = ia; i <= ib; i++)
            {
                // the same test as the drift cells: the centre of the point's drift cell
                var p = CellCentre(i / K, j / K); var l = rot * (p - new Vector3(centre.x, 0f, centre.z));
                if (Mathf.Abs(l.x) > hl || Mathf.Abs(l.z) > ht) continue;
                int n = Data.Index(i, j); wallPoint[n] = mark; if (clearSnow) Data.SetSnow(i, j, 0f, 0f);
            }
        }
        Vector3 CellCentre(int lx, int lz) => new Vector3(Data.Origin.x + (lx + 0.5f) * K * Data.Cell - Data.Cell * 0.5f, 0f, Data.Origin.y + (lz + 0.5f) * K * Data.Cell - Data.Cell * 0.5f);
        void RasterWall(Wall w)
        {
            var rot = Quaternion.Euler(0f, -w.Yaw, 0f); float hl = w.Length * 0.5f, ht = Mathf.Max(w.Thick * 0.5f, Drift.Cell * 0.5f);
            for (int z = 0; z < Drift.Nz; z++) for (int x = 0; x < Drift.Nx; x++)
            {
                var l = rot * (CellCentre(WinX0 + x, WinZ0 + z) - new Vector3(w.Centre.x, 0f, w.Centre.z));
                if (Mathf.Abs(l.x) <= hl && Mathf.Abs(l.z) <= ht) { int c = Drift.Index(x, z); Drift.Blocked[c] = true; Drift.ObstacleTop[c] = w.Top; }
            }
        }

        // ---- one drift step on the window: layer -> coarse, step, the change back exactly ----
        // writeStep: a coarse cell's change is shown (mesh) once it adds up to this, m
        public void Step(DriftSettings s, TrackSettings tr, float dt, Vector2 windToward, float windMs, float fallMs, float writeStep = 0.01f)
        {
            if (dt <= 0f) return;
            if (Stepping) AbortStep();
            BeginStep(s, dt, windToward, windMs, fallMs, writeStep);
            while (!WorkStep(int.MaxValue)) { }
            written = 0f; // (this caller melts for itself)
        }

        // ---- the same step spread over frames (S0-SNOW-MERGE: the 60 m window in under 2 ms a frame) ----
        // BeginStep, then WorkStep(rows) each frame until it returns true: gather the window's rows from the layer, the drift's
        // own phases (DriftSim.Work), then put each row's change back. The layer may change in between (feet, shovel): the step
        // adds or takes only its own change, so those edits stay. A window move or a new wall drops the step (AbortedDt says how
        // much game time it held, so the caller can give it to the next step).
        public bool Stepping => stage != Stage.Idle;
        public bool Showing => stage == Stage.Show;             // the step's snow is all put back, its redraw marks are going out
        float written; // game time of steps whose snow is put back and not yet taken (the caller's melt runs once a step, whatever its redraw does)
        public float TakeWrittenDt() { float t = written; written = 0f; return t; }
        public float AbortedDt { get; private set; }
        public float StepDt => sdt;
        public float Shortfall { get; private set; }            // m3-ish: snow the step wanted to take but was no longer there
        enum Stage { Idle, Gather, Drift, Write, Show }
        Stage stage; int srow; DriftSettings sset; float sdt, swind, sfall, swrite; Vector2 sdir;

        public void BeginStep(DriftSettings s, float dt, Vector2 windToward, float windMs, float fallMs, float writeStep = 0.01f)
        {
            if (Stepping) AbortStep();
            sset = s; sdt = dt; sdir = windToward; swind = windMs; sfall = fallMs; swrite = writeStep;
            HoldDeg = s.fallHoldDeg; stage = Stage.Gather; srow = 0;
            var d = Drift; var dir = windToward.sqrMagnitude > 1e-6f ? windToward.normalized : Vector2.up;
            ssx = dir.x > 0f ? 1 : -1; ssz = dir.y > 0f ? 1 : -1;
            upX = dir.x != 0f && (ssx > 0 ? d.OpenXMin : d.OpenXMax); upZ = dir.y != 0f && (ssz > 0 ? d.OpenZMin : d.OpenZMax);
            band = Mathf.Max(1, Mathf.CeilToInt((BandM > 0f ? BandM : s.edgeBandM) / (Data.Cell * K)));
            if (supX == null || supX.Length != d.Nz) supX = new float[d.Nz];
            if (supZ == null || supZ.Length != d.Nx) supZ = new float[d.Nx];
        }
        public void AbortStep()
        {
            if (!Stepping) return;
            if (stage == Stage.Show) { stage = Stage.Idle; return; } // its snow is all put back: the marks left go out with CatchUpSome or the next step's
            // GATES-3 (the Checker 12-26): dropped while its snow is put back, its snowfall is in Fallen already: the rows left get it when
            // they are caught up. Its time is spent (given back, the same snow fell twice). Those rows miss its wind change only.
            if (stage == Stage.Write) written += sdt; else AbortedDt += sdt;
            stage = Stage.Idle; Drift.Abort();
        }
        // the layer was put back from a save: every cell counts as up to date, no step in flight
        public void ResetClocks()
        {
            if (Stepping) AbortStep(); AbortedDt = 0f; Fallen = 0; System.Array.Clear(clock, 0, clock.Length); System.Array.Clear(unshown, 0, unshown.Length);
        }
        public float TakeAbortedDt() { float t = AbortedDt; AbortedDt = 0f; return t; }

        // up to `units` rows of work (a unit is one row of the window); true = the step is done (or there was none)
        public bool WorkStep(int units)
        {
            var d = Drift;
            while (units > 0 && stage != Stage.Idle)
            {
                if (stage == Stage.Gather)
                {
                    GatherRow(srow); SupplyLine(srow, srow == d.Nz - 1); units--;
                    if (++srow >= d.Nz) { d.FinishGround(); d.SupplyX = upX ? supX : null; d.SupplyZ = upZ ? supZ : null; d.Begin(sset, sdt, sdir, swind, sfall); stage = Stage.Drift; }
                }
                else if (stage == Stage.Drift)
                {
                    int u = Mathf.Min(units, 1 << 20); bool done = d.Work(u); units -= u;
                    if (done) { stage = Stage.Write; srow = 0; Fallen += sfall * sdt; }
                }
                else if (stage == Stage.Write)
                {
                    WriteRow(srow); EdgeLine(srow, srow == d.Nz - 1); units--;
                    if (++srow >= d.Nz) { stage = Stage.Show; written += sdt; }
                }
                else { units--; if (SendSome(MarksPerUnit)) stage = Stage.Idle; }
            }
            return stage == Stage.Idle;
        }

        void GatherRow(int z)
        {
            var d = Drift; var snow = d.Snow; var loose = Data.LooseLayer; var packed = Data.PackedLayer;
            for (int x = 0; x < d.Nx; x++)
            {
                CatchUp(WinX0 + x, WinZ0 + z, 0f); // (new under the window since it moved: see SetFocus)
                int c = d.Index(x, z); Points(WinX0 + x, WinZ0 + z, out int i0, out int j0, out int i1, out int j1);
                float sn = 0f, gr = 0f; int cnt = 0, all = 0;
                for (int j = j0; j < j1; j++) for (int i = i0; i < i1; i++)
                {
                    int n = Data.Index(i, j); gr += Data.GroundAt(i, j) + packed[n]; all++;
                    if (NoSnow(n)) continue; sn += loose[n]; cnt++;
                }
                count[c] = cnt; d.Ground[c] = gr / Mathf.Max(1, all);
                snow[c] = cnt > 0 ? sn / cnt : 0f; old[c] = snow[c];
            }
        }

        void WriteRow(int z)
        {
            var d = Drift; var snow = d.Snow;
            for (int x = 0; x < d.Nx; x++)
            {
                int c = d.Index(x, z); clock[(WinZ0 + z) * LatticeX + WinX0 + x] = (float)Fallen;
                if (d.Blocked[c] || count[c] == 0) continue;
                float delta = Mathf.Max(0f, snow[c]) - old[c];
                if (delta == 0f) continue;
                AddToCell(WinX0 + x, WinZ0 + z, delta, false);
                unshown[c] += Mathf.Abs(delta);
                if (unshown[c] >= swrite) { unshown[c] = 0f; Points(WinX0 + x, WinZ0 + z, out int i0, out int j0, out int i1, out int j1); Data.MarkSnowChanged(i0, j0, i1 - 1, j1 - 1); }
            }
        }

        // add (or take, delta < 0) `delta` m of loose snow on each open point of lattice cell (lx, lz). Taking scales the cell's loose
        // snow down so its sum drops by exactly that much (or all of it, if less is there now: the rest is Shortfall).
        // Returns the depth actually moved (per point).
        float AddToCell(int lx, int lz, float delta, bool mark)
        {
            Points(lx, lz, out int i0, out int j0, out int i1, out int j1);
            var loose = Data.LooseLayer; int cnt = 0; float sum = 0f;
            for (int j = j0; j < j1; j++) for (int i = i0; i < i1; i++) { int n = Data.Index(i, j); if (NoSnow(n)) continue; cnt++; sum += loose[n]; }
            if (cnt == 0) { Shortfall += Mathf.Abs(delta); return 0f; }
            float moved = delta;
            if (delta > 0f) { for (int j = j0; j < j1; j++) for (int i = i0; i < i1; i++) { int n = Data.Index(i, j); if (!NoSnow(n)) loose[n] += delta; } }
            else
            {
                float want = -delta * cnt, take = Mathf.Min(want, sum);
                if (take < want) { Shortfall += (want - take) / cnt; moved = -take / cnt; }
                float ratio = sum > 0f ? (sum - take) / sum : 0f;
                for (int j = j0; j < j1; j++) for (int i = i0; i < i1; i++) { int n = Data.Index(i, j); if (!NoSnow(n)) loose[n] *= ratio; }
            }
            if (mark) MarkLater(lz * LatticeX + lx);
            return moved;
        }
        // the loose snow of lattice cell (lx, lz): its sum over the open points (m x points) and how many open points
        float LooseSum(int lx, int lz, out int cnt)
        {
            Points(lx, lz, out int i0, out int j0, out int i1, out int j1);
            var loose = Data.LooseLayer; cnt = 0; float sum = 0f;
            for (int j = j0; j < j1; j++) for (int i = i0; i < i1; i++) { int n = Data.Index(i, j); if (NoSnow(n)) continue; cnt++; sum += loose[n]; }
            return sum;
        }

        // ---- the window's open edges: snow is kept ----
        // Snow carried in over an upwind open edge is taken from the BAND of cells beyond it (edgeBandM, along the wind's axis), each
        // giving its share of what it holds, so the air arrives loaded without scouring one cell; snow blown out over a downwind open
        // edge is spread evenly over the band beyond that edge. The band work is done one window row (and column) per slice.
        int ssx = 1, ssz = 1, band = 1; bool upX, upZ; float[] supX, supZ;
        public float BandM;   // WORLD-DRIFT SEAM: with the valley drift on, its band (the coarse field piles and scours right at the window); 0 = edgeBandM

        // the lattice cells of the band beyond the window's edge on the X axis at window row z (side -1 = x min, +1 = x max)
        void BandX(int z, int side, System.Action<int, int> f)
        {
            int lz = WinZ0 + z;
            if (side < 0) for (int lx = WinX0 - 1; lx >= 0 && lx >= WinX0 - band; lx--) f(lx, lz);
            else for (int lx = WinX0 + Drift.Nx; lx < LatticeX && lx < WinX0 + Drift.Nx + band; lx++) f(lx, lz);
        }
        void BandZ(int x, int side, System.Action<int, int> f)
        {
            int lx = WinX0 + x;
            if (side < 0) for (int lz = WinZ0 - 1; lz >= 0 && lz >= WinZ0 - band; lz--) f(lx, lz);
            else for (int lz = WinZ0 + Drift.Nz; lz < LatticeZ && lz < WinZ0 + Drift.Nz + band; lz++) f(lx, lz);
        }
        // (the drift counts in m of depth of one whole drift cell, K x K points; the band in m x points, so part cells at the grid's
        // edge get their fair share)
        float bandSum; int bandPoints;
        void SumBand(int lx, int lz) { CatchUp(lx, lz, 0f); bandSum += LooseSum(lx, lz, out int c); bandPoints += c; }

        // gather: how much the band upwind of edge row / column `k` holds (the most that edge cell can draw in this step)
        void SupplyLine(int z, bool last)
        {
            var d = Drift;
            if (upX) { bandSum = 0f; bandPoints = 0; BandX(z, -ssx, SumBandF); supX[z] = bandSum / (K * K); }
            if (upZ) for (int x = z; x < d.Nx && (x == z || last); x++) { bandSum = 0f; bandPoints = 0; BandZ(x, -ssz, SumBandF); supZ[x] = bandSum / (K * K); }
        }

        // write: take what came in from the upwind band (by shares of what each cell holds), spread what went out over the downwind band
        void EdgeLine(int z, bool last)
        {
            var d = Drift;
            if (d.StepInX && d.InX[z] > 0f) Take(d.InX[z], true, z, -ssx);
            if (d.OutX[z] > 0f) Give(d.OutX[z], true, z, ssx);
            for (int x = z; x < d.Nx && (x == z || last); x++)
            {
                if (d.StepInZ && d.InZ[x] > 0f) Take(d.InZ[x], false, x, -ssz);
                if (d.OutZ[x] > 0f) Give(d.OutZ[x], false, x, ssz);
            }
        }
        // PERF-1 (e): the band walks take cached delegates, not new closures each row (they allocated every frame in wind)
        System.Action<int, int> sumBandF, takeF, giveF; float takeShare, giveEach;
        System.Action<int, int> SumBandF => sumBandF ?? (sumBandF = SumBand);
        void Band(bool xAxis, int k, int side, System.Action<int, int> f) { if (xAxis) BandX(k, side, f); else BandZ(k, side, f); }
        // amount: m of depth of one drift cell (x K x K points of snow)
        void Take(float amount, bool xAxis, int k, int side)
        {
            float mass = amount * K * K;
            bandSum = 0f; bandPoints = 0; Band(xAxis, k, side, SumBandF);
            if (bandSum <= 0f) { Shortfall += amount; return; }
            takeShare = Mathf.Min(1f, mass / bandSum); if (mass > bandSum) Shortfall += (mass - bandSum) / (K * K);
            if (takeF == null) takeF = (lx, lz) => { float m = LooseSum(lx, lz, out int c); if (m > 0f && c > 0) AddToCell(lx, lz, -m / c * takeShare, true); };
            Band(xAxis, k, side, takeF);
        }
        void Give(float amount, bool xAxis, int k, int side)
        {
            bandSum = 0f; bandPoints = 0; Band(xAxis, k, side, SumBandF);
            if (bandPoints == 0) { Shortfall += amount; return; }
            giveEach = amount * K * K / bandPoints;
            if (giveF == null) giveF = (lx, lz) => AddToCell(lx, lz, giveEach, true);
            Band(xAxis, k, side, giveF);
        }

        // ---- feet, shovel, fire (the layer, at once) ----
        // a footprint: the loose snow under it is pressed into packed snow keepShare as thick (never a deeper print than maxPress).
        // Returns m the surface dropped at the centre.
        public float Press(TrackSettings t, float x, float z)
        {
            float centre = 0f, keep = Mathf.Clamp01(t.keepShare), maxTake = t.maxPressM / Mathf.Max(0.01f, 1f - keep);
            ForDisc(x, z, t.radiusM, (i, j, n, w) =>
            {
                float take = Mathf.Min(Data.LooseLayer[n], maxTake) * w;
                if (take * (1f - keep) <= 0.002f) return;
                Data.PackSnow(i, j, take, keep); centre = Mathf.Max(centre, take * (1f - keep));
            });
            return centre;
        }

        // scoop snow off a disc (loose first, then packed); returns the volume taken (m3)
        public float Scoop(float x, float z, float r, float share)
        {
            float vol = 0f, a = Data.Cell * Data.Cell;
            ForDisc(x, z, r, (i, j, n, w) => { float take = DepthOf(n) * share * Mathf.Clamp01(w * 1.5f); if (take > 0f) vol -= Data.AddSnow(i, j, -take) * a; });
            return vol;
        }

        // put a volume (m3) down as a round heap (loose)
        public void Pile(float x, float z, float r, float vol)
        {
            float sum = 0f; ForDisc(x, z, r, (i, j, n, w) => { if (!NoSnow(n)) sum += w; });
            if (sum <= 0f) return; float a = Data.Cell * Data.Cell;
            ForDisc(x, z, r, (i, j, n, w) => { if (!NoSnow(n)) Data.AddSnow(i, j, vol / a * w / sum); });
        }

        // melt `m` of snow inside radius r (soft over the last 30 %); returns m3 melted
        // PERF-1: written quietly, then its box marked once (the chunks redraw it once it has moved past their threshold: fresh
        // snow landing on the melted patch and melting again every step no longer rebuilds the fire's chunk every step)
        public float Melt(float x, float z, float r, float m)
        {
            float vol = 0f, a = Data.Cell * Data.Cell; int i0 = int.MaxValue, j0 = int.MaxValue, i1 = -1, j1 = -1;
            ForDisc(x, z, r, (i, j, n, w) =>
            {
                float t = Mathf.Min(DepthOf(n), m * Mathf.Clamp01(w / 0.3f)); if (t <= 0f) return;
                vol -= Data.AddSnowQuiet(i, j, -t) * a;
                if (i < i0) i0 = i; if (j < j0) j0 = j; if (i > i1) i1 = i; if (j > j1) j1 = j;
            });
            if (i1 >= 0) Data.MarkSnowChanged(i0, j0, i1, j1);
            return vol;
        }

        // the ground points within r of (x, z), with a weight 1 at the centre falling to 0 at the edge
        void ForDisc(float x, float z, float r, System.Action<int, int, int, float> f)
        {
            int i0 = Mathf.Max(0, Mathf.FloorToInt((x - r - Data.Origin.x) / Data.Cell)), i1 = Mathf.Min(Data.Nx - 1, Mathf.CeilToInt((x + r - Data.Origin.x) / Data.Cell));
            int j0 = Mathf.Max(0, Mathf.FloorToInt((z - r - Data.Origin.y) / Data.Cell)), j1 = Mathf.Min(Data.Nz - 1, Mathf.CeilToInt((z + r - Data.Origin.y) / Data.Cell));
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++)
            {
                float dx = Data.Origin.x + i * Data.Cell - x, dz = Data.Origin.y + j * Data.Cell - z, d = Mathf.Sqrt(dx * dx + dz * dz);
                if (d > r) continue;
                f(i, j, Data.Index(i, j), Mathf.SmoothStep(0f, 1f, 1f - d / r));
            }
        }

        // ---- showing it (the layer is always current; these only redraw) ----
        // every point of the grid redrawn now (Play start, stills): O(grid)
        public void WriteAll(float step = 0f) { Data.MarkSnowChanged(0, 0, Data.Nx - 1, Data.Nz - 1); System.Array.Clear(unshown, 0, unshown.Length); }
        // kept for old callers: the layer writes redraw themselves now
        public int WriteAround(float x, float z, float r) => 0;
    }
}
