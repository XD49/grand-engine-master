using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Snow
{
    // The snow layer of one GroundData, kept live here at full resolution and written into the ground's edit layer a few chunks a
    // frame (each written chunk is a mesh + collider rebuild). The coarse DriftSim moves snow with the wind; feet, the shovel and the
    // fire work on the fine cells. Pure data apart from GroundData (the tests drive it by hand).
    public sealed class SnowField
    {
        public readonly GroundData Data; public readonly DriftSim Drift; public readonly int K; // ground cells per drift cell
        public readonly float[] Depth;   // live snow depth per ground point, m
        public readonly float[] Pressed; // how much feet pressed out here and new snow has not yet filled, m
        readonly float[] old; readonly float[] wallFine; readonly int[] count; int writeCursor;

        public SnowField(GroundData data, int cellsPerDrift)
        {
            Data = data; K = Mathf.Max(1, cellsPerDrift);
            int n = data.Nx * data.Nz; Depth = new float[n]; Pressed = new float[n]; wallFine = new float[n];
            for (int j = 0; j < data.Nz; j++) for (int i = 0; i < data.Nx; i++) Depth[data.Index(i, j)] = data.SnowAt(i, j);
            Drift = new DriftSim((data.Nx + K - 1) / K, (data.Nz + K - 1) / K, data.Cell * K);
            for (int k = 0; k < Drift.Ground.Length; k++) Drift.Ground[k] = 0f;
            var cnt = new int[Drift.Ground.Length];
            for (int j = 0; j < data.Nz; j++) for (int i = 0; i < data.Nx; i++) { int c = C(i, j); Drift.Ground[c] += data.GroundAt(i, j); cnt[c]++; }
            for (int k = 0; k < cnt.Length; k++) Drift.Ground[k] /= Mathf.Max(1, cnt[k]);
            Drift.FinishGround();
            old = new float[Drift.Snow.Length]; count = cnt;
        }

        public int C(int i, int j) => (j / K) * Drift.Nx + (i / K);
        public float DepthAt(float x, float z) { Data.Nearest(x, z, out int i, out int j); return Depth[Data.Index(i, j)]; }
        public double Total() { double s = 0; foreach (var d in Depth) s += d; return s; }

        // ---- the wall: its drift cells are blocked, the ground under it holds no snow ----
        public void SetWall(Vector3 centre, float yawDeg, float length, float thick, float top)
        {
            var rot = Quaternion.Euler(0f, -yawDeg, 0f); float hl = length * 0.5f, ht = thick * 0.5f;
            for (int cj = 0; cj < Drift.Nz; cj++) for (int ci = 0; ci < Drift.Nx; ci++)
            {
                var p = new Vector3(Data.Origin.x + (ci + 0.5f) * K * Data.Cell - Data.Cell * 0.5f, 0f, Data.Origin.y + (cj + 0.5f) * K * Data.Cell - Data.Cell * 0.5f);
                var l = rot * (p - new Vector3(centre.x, 0f, centre.z));
                if (Mathf.Abs(l.x) <= hl && Mathf.Abs(l.z) <= Mathf.Max(ht, Drift.Cell * 0.5f)) { int c = cj * Drift.Nx + ci; Drift.Blocked[c] = true; Drift.ObstacleTop[c] = top; }
            }
            for (int j = 0; j < Data.Nz; j++) for (int i = 0; i < Data.Nx; i++) if (Drift.Blocked[C(i, j)]) { Depth[Data.Index(i, j)] = 0f; wallFine[Data.Index(i, j)] = 1f; }
        }

        // ---- one drift step: fine -> coarse, step, the change back onto the fine cells ----
        public void Step(DriftSettings s, TrackSettings tr, float dt, Vector2 windToward, float windMs, float fallMs)
        {
            var snow = Drift.Snow; System.Array.Clear(snow, 0, snow.Length);
            for (int j = 0; j < Data.Nz; j++) for (int i = 0; i < Data.Nx; i++) snow[C(i, j)] += Depth[Data.Index(i, j)];
            for (int c = 0; c < snow.Length; c++) { snow[c] /= Mathf.Max(1, count[c]); old[c] = snow[c]; }
            Drift.Step(s, dt, windToward, windMs, fallMs);
            for (int j = 0; j < Data.Nz; j++) for (int i = 0; i < Data.Nx; i++)
            {
                int n = Data.Index(i, j); if (wallFine[n] > 0f) continue;
                float d = Delta(i, j);
                if (d > 0f)
                {
                    Depth[n] += d;
                    if (Pressed[n] > 0f) { float fill = Mathf.Min(Pressed[n], d * tr.fillFactor); Depth[n] += fill; Pressed[n] -= fill; }
                }
                else if (d < 0f) { Depth[n] = Mathf.Max(0f, Depth[n] + d); Pressed[n] = Mathf.Min(Pressed[n], Depth[n]); }
            }
        }

        // the coarse change at a fine point, bilinear between coarse cell centres (so drifts come out as slopes, not 1 m steps)
        float Delta(int i, int j)
        {
            var d = Drift; float fx = (i - (K - 1) * 0.5f) / K, fz = (j - (K - 1) * 0.5f) / K;
            int x0 = Mathf.Clamp(Mathf.FloorToInt(fx), 0, d.Nx - 1), z0 = Mathf.Clamp(Mathf.FloorToInt(fz), 0, d.Nz - 1);
            int x1 = Mathf.Min(x0 + 1, d.Nx - 1), z1 = Mathf.Min(z0 + 1, d.Nz - 1);
            float tx = Mathf.Clamp01(fx - x0), tz = Mathf.Clamp01(fz - z0);
            float a = D(x0, z0), b = D(x1, z0), c = D(x0, z1), e = D(x1, z1);
            return Mathf.Lerp(Mathf.Lerp(a, b, tx), Mathf.Lerp(c, e, tx), tz);
        }
        float D(int x, int z) { int c = Drift.Index(x, z); return Drift.Blocked[c] ? 0f : Drift.Snow[c] - old[c]; }

        // ---- feet, shovel, fire (fine cells; the caller writes the area to the ground at once) ----
        // a footprint: the snow under it packs down to keepShare of its depth (never more than maxPress). Returns m pressed at the centre.
        public float Press(TrackSettings t, float x, float z)
        {
            float centre = 0f;
            ForDisc(x, z, t.radiusM, (n, w) =>
            {
                float press = Mathf.Min(t.maxPressM, Depth[n] * (1f - t.keepShare)) * w;
                if (press <= 0.002f) return;
                Depth[n] -= press; Pressed[n] += press; centre = Mathf.Max(centre, press);
            });
            return centre;
        }

        // scoop snow off a disc; returns the volume taken (m3)
        public float Scoop(float x, float z, float r, float share)
        {
            float vol = 0f, a = Data.Cell * Data.Cell;
            ForDisc(x, z, r, (n, w) => { float take = Depth[n] * share * Mathf.Clamp01(w * 1.5f); Depth[n] -= take; Pressed[n] = Mathf.Min(Pressed[n], Depth[n]); vol += take * a; });
            return vol;
        }

        // put a volume (m3) down as a round heap
        public void Pile(float x, float z, float r, float vol)
        {
            float sum = 0f; ForDisc(x, z, r, (n, w) => sum += w);
            if (sum <= 0f) return; float a = Data.Cell * Data.Cell;
            ForDisc(x, z, r, (n, w) => { if (wallFine[n] == 0f) Depth[n] += vol / a * w / sum; });
        }

        // melt `m` of snow inside radius r (soft over the last 30 %); returns m3 melted
        public float Melt(float x, float z, float r, float m)
        {
            float vol = 0f, a = Data.Cell * Data.Cell;
            ForDisc(x, z, r, (n, w) => { float t = Mathf.Min(Depth[n], m * Mathf.Clamp01(w / 0.3f)); Depth[n] -= t; Pressed[n] = Mathf.Min(Pressed[n], Depth[n]); vol += t * a; });
            return vol;
        }

        // the ground points within r of (x, z), with a weight 1 at the centre falling to 0 at the edge
        void ForDisc(float x, float z, float r, System.Action<int, float> f)
        {
            int i0 = Mathf.Max(0, Mathf.FloorToInt((x - r - Data.Origin.x) / Data.Cell)), i1 = Mathf.Min(Data.Nx - 1, Mathf.CeilToInt((x + r - Data.Origin.x) / Data.Cell));
            int j0 = Mathf.Max(0, Mathf.FloorToInt((z - r - Data.Origin.y) / Data.Cell)), j1 = Mathf.Min(Data.Nz - 1, Mathf.CeilToInt((z + r - Data.Origin.y) / Data.Cell));
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++)
            {
                float dx = Data.Origin.x + i * Data.Cell - x, dz = Data.Origin.y + j * Data.Cell - z, d = Mathf.Sqrt(dx * dx + dz * dz);
                if (d > r) continue;
                f(Data.Index(i, j), Mathf.SmoothStep(0f, 1f, 1f - d / r));
            }
        }

        // ---- writing into the ground's edit layer ----
        // every point in the box whose live depth moved at least `step` from what the ground holds
        public int WriteBox(int i0, int j0, int i1, int j1, float step)
        {
            int written = 0;
            i0 = Mathf.Max(0, i0); j0 = Mathf.Max(0, j0); i1 = Mathf.Min(Data.Nx - 1, i1); j1 = Mathf.Min(Data.Nz - 1, j1);
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++)
            {
                int n = Data.Index(i, j); float want = Depth[n];
                if (Mathf.Abs(Data.SnowAt(i, j) - want) < step) continue;
                Data.Edits.TryGetValue(n, out var e); e.Snow = want - Data.BaseSnowAt(i, j);
                Data.SetEdit(i, j, e); written++;
            }
            return written;
        }
        public int WriteAround(float x, float z, float r) { Data.Nearest(x, z, out int i, out int j); int c = Mathf.CeilToInt(r / Data.Cell) + 1; return WriteBox(i - c, j - c, i + c, j + c, 0.001f); }

        // the next `chunks` blocks of chunkCells x chunkCells points, round robin over the whole grid
        public int WriteSome(int chunkCells, int chunks, float step)
        {
            int cx = (Data.Nx + chunkCells - 1) / chunkCells, cz = (Data.Nz + chunkCells - 1) / chunkCells, total = cx * cz, written = 0;
            for (int c = 0; c < chunks; c++)
            {
                int b = writeCursor++ % total; int bx = b % cx, bz = b / cx;
                written += WriteBox(bx * chunkCells, bz * chunkCells, bx * chunkCells + chunkCells - 1, bz * chunkCells + chunkCells - 1, step);
            }
            return written;
        }
        public void WriteAll(float step) => WriteBox(0, 0, Data.Nx - 1, Data.Nz - 1, step);
    }
}
