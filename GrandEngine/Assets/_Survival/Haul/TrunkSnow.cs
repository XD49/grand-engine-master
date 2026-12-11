using System;
using GE.Survival.Core;
using GE.Survival.Snow;
using UnityEngine;

namespace GE.Survival.Haul
{
    [Serializable]
    public sealed class TrunkSnowSettings
    {
        [Tooltip("Loose snow left under the trunk where it passes, m")] public float leaveM = 0.03f;
        [Tooltip("Share of the loose snow under it pressed into its bed (the rest is pushed aside)")] [Range(0f, 1f)] public float pressShare = 0.3f;
        [Tooltip("Pressed snow keeps this share of its depth (as a footprint's keepShare)")] [Range(0f, 1f)] public float keepShare = 0.5f;
        [Tooltip("The berm lies this far out from the trunk's side, m")] public float bermOutM = 0.3f;
        [Tooltip("A new groove stamp every this many m the trunk moves")] public float stampEveryM = 0.2f;
        [Tooltip("Shelter: the trunk's top is a low wall for the wind (window drift cells under it, not blocked)")] public bool shelter = true;
    }

    // TRUNK-1: the trunk and the snow. Dragged, it ploughs a groove: the loose snow under it is partly pressed into its bed and the
    // rest pushed aside into two berms (not lost: only the pressing squeezes, as a footprint does). Lying still, it is like any
    // obstacle: snow falls and drifts onto and around it (it is not a blocked cell), it does not rise with the new snow, so it gets
    // buried; and its top shelters the cells downwind like a low wall (the window drift's shelter rays see it through ObstacleTop,
    // set only on cells that are not walls, and cleared when it moves away).
    public sealed class TrunkSnow
    {
        readonly GroundData data; readonly Func<int, bool> wall;
        public double Pushed { get; private set; }    // m3 pushed aside into the berms
        public double Squeezed { get; private set; }  // m3 lost to pressing (depth, not mass: the pressed snow is denser)
        public double Pressed { get; private set; }   // m3 of loose snow pressed
        Vector2 lastStamp = new Vector2(float.NaN, float.NaN);

        public TrunkSnow(GroundData data, Func<int, bool> wallPoint = null) { this.data = data; wall = wallPoint; }

        // stamp the groove if the trunk moved far enough since the last stamp (or force)
        public bool Groove(TrunkSnowSettings s, in Trunk t, bool force = false)
        {
            var c = new Vector2(t.Centre.x, t.Centre.z);
            if (!force && !float.IsNaN(lastStamp.x) && Vector2.Distance(c, lastStamp) < s.stampEveryM) return false;
            lastStamp = c; Stamp(s, t); return true;
        }

        public void Stamp(TrunkSnowSettings s, in Trunk t)
        {
            var a = new Vector2(t.Tail.x, t.Tail.z); var b = new Vector2(t.Head.x, t.Head.z); var ab = b - a; float len = ab.magnitude;
            if (len < 1e-3f) return; var along = ab / len; var side = new Vector2(-along.y, along.x);
            // the furrow's half width: the trunk's radius, but never narrower than the grid can draw as one unbroken line (a band
            // of half width cell x 0.71 holds at least one point at every step along any direction: a furrow, not a row of pits)
            float r = Mathf.Max(t.Radius, data.Cell * 0.71f), reach = r + s.bermOutM + data.Cell, cellA = data.Cell * data.Cell;
            data.Nearest(Mathf.Min(a.x, b.x) - reach, Mathf.Min(a.y, b.y) - reach, out int i0, out int j0);
            data.Nearest(Mathf.Max(a.x, b.x) + reach, Mathf.Max(a.y, b.y) + reach, out int i1, out int j1);
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++)
            {
                int n = data.Index(i, j); if (wall != null && wall(n)) continue;
                var p = new Vector2(data.Origin.x + i * data.Cell, data.Origin.y + j * data.Cell) - a;
                float u = Vector2.Dot(p, along), v = Vector2.Dot(p, side);
                if (u < 0f || u > len || Mathf.Abs(v) > r) continue;
                float excess = data.LooseAt(i, j) - s.leaveM; if (excess <= 0f) continue;
                float press = excess * s.pressShare, aside = excess - press;
                // the berm: same place along the trunk, out past its side (the side the point is on; a point on the axis splits)
                float half = Mathf.Abs(v) < data.Cell * 0.25f ? 0.5f : 1f; float sv = v >= 0f ? 1f : -1f;
                float placed = 0f;
                for (int side2 = 0; side2 < (half < 1f ? 2 : 1); side2++)
                {
                    float sg = side2 == 0 ? sv : -sv; var bp = a + along * u + side * (sg * (r + s.bermOutM));
                    data.Nearest(bp.x, bp.y, out int bi, out int bj);
                    if (!data.InRange(bi, bj) || (wall != null && wall(data.Index(bi, bj))) || Inside(data.Origin + new Vector2(bi, bj) * data.Cell, a, along, side, len, r)) continue;
                    data.ShiftSnow(bi, bj, aside * half, 0f); placed += aside * half;
                }
                press += aside - placed; aside = placed; // nowhere to push: it goes into the bed
                data.ShiftSnow(i, j, -excess, press * s.keepShare);
                Pushed += aside * cellA; Pressed += press * cellA; Squeezed += press * (1f - s.keepShare) * cellA;
            }
        }
        static bool Inside(Vector2 q, Vector2 a, Vector2 along, Vector2 side, float len, float r)
        {
            var p = q - a; float u = Vector2.Dot(p, along), v = Vector2.Dot(p, side);
            return u >= 0f && u <= len && Mathf.Abs(v) <= r;
        }

        // ---- shelter: the trunk's top in the window's drift cells under it ----
        // CUT-1: several trunks share the window's cells: each clears only a cell still holding what it wrote, and writes the higher
        // of its top and another trunk's (so a piece never wipes its neighbour's shelter where they meet)
        int[] setCells = new int[0]; float[] setTop = new float[0]; int setCount; int setMoves = -1;
        public int ShelterCells => setCount;
        public void Shelter(TrunkSnowSettings s, SnowField f, in Trunk t)
        {
            if (f == null || f.Drift == null) return;
            var d = f.Drift; bool same = setMoves == f.WindowMoves;
            if (same) for (int k = 0; k < setCount; k++) { int c = setCells[k]; if (!d.Blocked[c] && d.ObstacleTop[c] == setTop[k]) d.ObstacleTop[c] = float.NaN; }
            setCount = 0; setMoves = f.WindowMoves;
            if (!s.shelter) return;
            var a = new Vector2(t.Tail.x, t.Tail.z); var b = new Vector2(t.Head.x, t.Head.z); float len = Vector2.Distance(a, b);
            float dc = d.Cell; int steps = Mathf.Max(1, Mathf.CeilToInt(len / (dc * 0.5f)));
            if (setCells.Length < steps + 1) { setCells = new int[steps + 1]; setTop = new float[steps + 1]; }
            for (int k = 0; k <= steps; k++)
            {
                var p = Vector2.Lerp(a, b, k / (float)steps);
                float hy = Mathf.Lerp(t.Tail.y, t.Head.y, k / (float)steps) + t.Radius;
                int lx = Mathf.FloorToInt((p.x - f.Data.Origin.x + f.Data.Cell * 0.5f) / dc) - f.WinX0, lz = Mathf.FloorToInt((p.y - f.Data.Origin.y + f.Data.Cell * 0.5f) / dc) - f.WinZ0;
                if (lx < 0 || lz < 0 || lx >= d.Nx || lz >= d.Nz) continue;
                int c = d.Index(lx, lz); if (d.Blocked[c]) continue;
                hy = Mathf.Max(hy, d.Ground[c] + d.Snow[c]); // buried: the snow over it is the top
                bool dup = false; for (int q = 0; q < setCount; q++) if (setCells[q] == c) { dup = true; break; }
                if (dup) { d.ObstacleTop[c] = Mathf.Max(d.ObstacleTop[c], hy); continue; }
                float was = d.ObstacleTop[c]; d.ObstacleTop[c] = float.IsNaN(was) ? hy : Mathf.Max(was, hy); setCells[setCount++] = c;
            }
            for (int k = 0; k < setCount; k++) setTop[k] = d.ObstacleTop[setCells[k]];
        }
        public void ClearShelter(SnowField f)
        {
            if (f == null || f.Drift == null || setMoves != f.WindowMoves) { setCount = 0; return; }
            for (int k = 0; k < setCount; k++) { int c = setCells[k]; if (!f.Drift.Blocked[c] && f.Drift.ObstacleTop[c] == setTop[k]) f.Drift.ObstacleTop[c] = float.NaN; }
            setCount = 0;
        }
    }
}
