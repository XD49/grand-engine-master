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

        readonly bool[] wallPoint;                               // ground points under a wall: no snow
        readonly float[] clock;                                  // per lattice cell: Fallen when it was last up to date
        readonly List<Wall> walls = new List<Wall>();
        float[] old, unshown; int[] count; int catchCursor; bool haveWindow;
        struct Wall { public Vector3 Centre; public float Yaw, Length, Thick, Top; }

        public SnowField(GroundData data, int cellsPerDrift, float windowRadius = 0f)
        {
            Data = data; K = Mathf.Max(1, cellsPerDrift); WindowRadius = Mathf.Max(0f, windowRadius);
            LatticeX = (data.Nx + K - 1) / K; LatticeZ = (data.Nz + K - 1) / K;
            wallPoint = new bool[data.Nx * data.Nz]; clock = new float[LatticeX * LatticeZ];
            SetFocus(new Vector3(data.Origin.x + data.SizeX * 0.5f, 0f, data.Origin.y + data.SizeZ * 0.5f));
        }

        public int C(int i, int j) => (j / K) * LatticeX + (i / K);
        public float DepthAt(float x, float z) { Data.Nearest(x, z, out int i, out int j); return Data.SnowAt(i, j); }
        public float DepthOf(int n) => Data.LooseLayer[n] + Data.PackedLayer[n];
        public float[] DepthSnapshot() { var a = new float[Data.Nx * Data.Nz]; for (int n = 0; n < a.Length; n++) a[n] = DepthOf(n); return a; }
        public double Total() { double s = 0; for (int n = 0; n < wallPoint.Length; n++) s += DepthOf(n); return s; } // tests / checks only
        public bool WholeGrid => WindowRadius <= 0f;

        // ---- the window ----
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
            WinX0 = x0; WinZ0 = z0; haveWindow = true; WindowMoves++;
            Drift.OpenXMin = x0 > 0; Drift.OpenXMax = x0 + wx < LatticeX; Drift.OpenZMin = z0 > 0; Drift.OpenZMax = z0 + wz < LatticeZ;
            for (int z = 0; z < wz; z++) for (int x = 0; x < wx; x++) CatchUp(x0 + x, z0 + z, 0f);
            foreach (var w in walls) RasterWall(w);
        }

        // the window cell (x, z) -> its ground points [i0, i1) x [j0, j1)
        void Points(int lx, int lz, out int i0, out int j0, out int i1, out int j1)
        {
            i0 = lx * K; j0 = lz * K; i1 = Mathf.Min(i0 + K, Data.Nx); j1 = Mathf.Min(j0 + K, Data.Nz);
        }

        // ---- snowfall outside the window: catch up ----
        // bring lattice cell (lx, lz) up to date if it is at least `min` m behind. Returns true if it changed.
        bool CatchUp(int lx, int lz, float min)
        {
            int c = lz * LatticeX + lx; float add = (float)(Fallen - clock[c]);
            if (add <= 0f) return false;
            if (add < min) return false;
            clock[c] = (float)Fallen;
            Points(lx, lz, out int i0, out int j0, out int i1, out int j1);
            float holdTan = Mathf.Tan(Mathf.Clamp(HoldDeg, 1f, 89f) * Mathf.Deg2Rad);
            var loose = Data.LooseLayer;
            for (int j = j0; j < j1; j++) for (int i = i0; i < i1; i++)
            {
                int n = Data.Index(i, j); if (wallPoint[n] || PointSlopeTan(i, j) >= holdTan) continue;
                loose[n] += add;
            }
            Data.MarkSnowChanged(i0, j0, i1 - 1, j1 - 1); CaughtUp++;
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
                if (InWindow(lx, lz)) continue;
                if (CatchUp(lx, lz, min)) done++;
            }
            return done;
        }
        public bool InWindow(int lx, int lz) => lx >= WinX0 && lz >= WinZ0 && lx < WinX0 + Drift.Nx && lz < WinZ0 + Drift.Nz;
        public bool InWindow(float x, float z)
        {
            float dc = Data.Cell * K; return InWindow(Mathf.FloorToInt((x - Data.Origin.x) / dc), Mathf.FloorToInt((z - Data.Origin.y) / dc));
        }

        // ---- the wall: its drift cells are blocked, the ground under it holds no snow ----
        public void SetWall(Vector3 centre, float yawDeg, float length, float thick, float top)
        {
            var w = new Wall { Centre = centre, Yaw = yawDeg, Length = length, Thick = thick, Top = top }; walls.Add(w);
            var rot = Quaternion.Euler(0f, -yawDeg, 0f); float hl = length * 0.5f, ht = Mathf.Max(thick * 0.5f, Data.Cell * K * 0.5f), reach = hl + ht + Data.Cell * K;
            Data.Nearest(centre.x - reach, centre.z - reach, out int ia, out int ja); Data.Nearest(centre.x + reach, centre.z + reach, out int ib, out int jb);
            for (int j = ja; j <= jb; j++) for (int i = ia; i <= ib; i++)
            {
                // the same test as the drift cells: the centre of the point's drift cell
                var p = CellCentre(i / K, j / K); var l = rot * (p - new Vector3(centre.x, 0f, centre.z));
                if (Mathf.Abs(l.x) > hl || Mathf.Abs(l.z) > ht) continue;
                int n = Data.Index(i, j); wallPoint[n] = true; Data.SetSnow(i, j, 0f, 0f);
            }
            RasterWall(w);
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
            HoldDeg = s.fallHoldDeg;
            var d = Drift; var snow = d.Snow; var loose = Data.LooseLayer; var packed = Data.PackedLayer;
            for (int z = 0; z < d.Nz; z++) for (int x = 0; x < d.Nx; x++)
            {
                int c = d.Index(x, z); Points(WinX0 + x, WinZ0 + z, out int i0, out int j0, out int i1, out int j1);
                float sn = 0f, gr = 0f; int cnt = 0, all = 0;
                for (int j = j0; j < j1; j++) for (int i = i0; i < i1; i++)
                {
                    int n = Data.Index(i, j); gr += Data.GroundAt(i, j) + packed[n]; all++;
                    if (wallPoint[n]) continue; sn += loose[n]; cnt++;
                }
                count[c] = cnt; d.Ground[c] = gr / Mathf.Max(1, all);
                snow[c] = cnt > 0 ? sn / cnt : 0f; old[c] = snow[c];
            }
            d.FinishGround();
            d.Step(s, dt, windToward, windMs, fallMs);
            Fallen += fallMs * dt;
            for (int z = 0; z < d.Nz; z++) for (int x = 0; x < d.Nx; x++)
            {
                int c = d.Index(x, z); clock[(WinZ0 + z) * LatticeX + WinX0 + x] = (float)Fallen;
                if (d.Blocked[c] || count[c] == 0) continue;
                float nw = snow[c], o = old[c], delta = nw - o;
                if (delta == 0f) continue;
                Points(WinX0 + x, WinZ0 + z, out int i0, out int j0, out int i1, out int j1);
                float ratio = o > 0f ? Mathf.Max(0f, nw) / o : 0f;
                for (int j = j0; j < j1; j++) for (int i = i0; i < i1; i++)
                {
                    int n = Data.Index(i, j); if (wallPoint[n]) continue;
                    if (delta > 0f) loose[n] += delta; else loose[n] *= ratio;
                }
                unshown[c] += Mathf.Abs(delta);
                if (unshown[c] >= writeStep) { unshown[c] = 0f; Data.MarkSnowChanged(i0, j0, i1 - 1, j1 - 1); }
            }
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
            float sum = 0f; ForDisc(x, z, r, (i, j, n, w) => { if (!wallPoint[n]) sum += w; });
            if (sum <= 0f) return; float a = Data.Cell * Data.Cell;
            ForDisc(x, z, r, (i, j, n, w) => { if (!wallPoint[n]) Data.AddSnow(i, j, vol / a * w / sum); });
        }

        // melt `m` of snow inside radius r (soft over the last 30 %); returns m3 melted
        public float Melt(float x, float z, float r, float m)
        {
            float vol = 0f, a = Data.Cell * Data.Cell;
            ForDisc(x, z, r, (i, j, n, w) => { float t = Mathf.Min(DepthOf(n), m * Mathf.Clamp01(w / 0.3f)); if (t > 0f) vol -= Data.AddSnow(i, j, -t) * a; });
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
