using UnityEngine;

namespace GE.Survival.FireScene
{
    // PILE-1 (Coder 4, 2026-12-11; director: "twigs should stack, not overlap at the same place, that's how a fire grows"):
    // where each piece of wood sits in a fire. Cheap rules, no physics: the bed is cut into cells on rings (ring 0 the middle,
    // ring i has 6i cells, Step apart). Each cell keeps a height (the pieces in it, in the order they came, each adds its
    // thickness). A new piece:
    //   - a round (thick, lies flat) goes low: the innermost ring that still has a cell near the ground (log cabin on the bed);
    //   - anything else goes as high in the middle as the pile's slope allows: the innermost ring where it keeps the pile no
    //     steeper than Slope over the next ring out (a cone at about 35 deg); in that ring, the lowest cell, so a ring fills
    //     round before it grows; when the middle is full the pile spreads outward.
    // A round covers the cells under its footprint (its radius): it lies on the highest of them and lifts them all to its
    // top, so rounds lie beside each other, never through each other, and sticks put there lie on the round.
    // A piece keeps its cell for life. Its height is redone every frame from the pieces under it (their burned-down size),
    // so a burned piece shrinks and those above it settle. Pure: same pieces in, same pile out.
    public static class FirePile
    {
        public const int Rings = 9;
        public const float Step = 0.15f;      // ring spacing, m
        public const float Slope = 0.7f;      // tan 35 deg: the pile's steepest side
        public const float FlatLowM = 0.06f;  // a round goes where the cell is no higher than this, m (on the bed, not on the kindling)
        public static readonly int CellCount = 1 + 3 * Rings * (Rings - 1);

        public static int RingOf(int cell) { if (cell <= 0) return 0; int i = 1, first = 1; while (cell >= first + 6 * i) { first += 6 * i; i++; } return i; }
        static int FirstOf(int ring) => ring == 0 ? 0 : 1 + 3 * ring * (ring - 1);
        public static int CellsIn(int ring) => ring == 0 ? 1 : 6 * ring;

        // the cell's middle on the bed (fire-local, m); rings are turned against each other so the piles do not line up
        public static Vector2 CellXZ(int cell)
        {
            int i = RingOf(cell); if (i == 0) return Vector2.zero;
            int j = cell - FirstOf(i); float a = (j + 0.5f * (i % 2)) * Mathf.PI * 2f / CellsIn(i) + i * 0.37f;
            return new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (i * Step);
        }

        // the cell nearest a bed point (fire-local, m)
        public static int Nearest(Vector2 xz)
        {
            int ring = Mathf.Min(Rings - 1, Mathf.RoundToInt(xz.magnitude / Step)); int a = FirstOf(ring), n = CellsIn(ring), best = a; float bd = float.MaxValue;
            for (int c = a; c < a + n; c++) { float d = (CellXZ(c) - xz).sqrMagnitude; if (d < bd) { bd = d; best = c; } }
            return best;
        }
        // the highest cell under a footprint of radius r round the cell (r under half a Step: the cell alone)
        public static float Under(float[] h, int cell, float r)
        {
            if (r < Step * 0.5f) return h[cell];
            var m = CellXZ(cell); float top = 0f; float rr = (r + Step * 0.5f) * (r + Step * 0.5f);
            for (int c = 0; c < CellCount; c++) if ((CellXZ(c) - m).sqrMagnitude <= rr) top = Mathf.Max(top, h[c]);
            return top;
        }
        // a round laid there: every cell under its footprint rises to its top
        public static void Lay(float[] h, int cell, float r, float top)
        {
            if (r < Step * 0.5f) { h[cell] = Mathf.Max(h[cell], top); return; }
            var m = CellXZ(cell); float rr = (r + Step * 0.5f) * (r + Step * 0.5f);
            for (int c = 0; c < CellCount; c++) if ((CellXZ(c) - m).sqrMagnitude <= rr) h[c] = Mathf.Max(h[c], top);
        }

        // the cell for a new piece; h = the cells' heights now (m), thick = its height in the pile (m), flat = a round (r its
        // footprint's radius); seq spreads ties round the ring (the n-th piece starts its search at a different cell)
        public static int Choose(float[] h, float thick, bool flat, int seq, float r = 0f)
        {
            float[] mean = new float[Rings + 1];
            for (int i = 0; i < Rings; i++) { float s = 0f; int a = FirstOf(i), n = CellsIn(i); for (int c = a; c < a + n; c++) s += h[c]; mean[i] = s / n; }
            for (int i = 0; i < Rings; i++)
            {
                int a = FirstOf(i), n = CellsIn(i), best = -1; float bh = float.MaxValue;
                for (int q = 0; q < n; q++)
                {
                    int c = a + (q + seq * 5) % n; float hc = flat ? Under(h, c, r) : h[c];
                    bool fits = flat ? hc <= FlatLowM : i == Rings - 1 || hc + thick <= mean[i + 1] + Step * Slope + thick * 0.5f;
                    if (fits && hc < bh - 1e-4f) { bh = hc; best = c; }
                }
                if (best >= 0) return best;
            }
            // nothing fits (a huge pile): the lowest cell of the outer ring
            { int a = FirstOf(Rings - 1), n = CellsIn(Rings - 1), best = a; for (int c = a; c < a + n; c++) if (Under(h, c, r) < Under(h, best, r)) best = c; return best; }
        }
    }
}
