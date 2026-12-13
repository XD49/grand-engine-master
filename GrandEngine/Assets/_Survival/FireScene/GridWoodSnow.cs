using GE.Survival.Fire;
using GE.Survival.Snow;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // FIRE step 4: the one snow grid behind the wood fire's IWoodSnow. The snow that falls and drifts onto the fire is the same layer
    // the walker sinks into and the chunks draw; the fire melts it there, so a pit shows round a strong fire and a weak one is covered.
    public sealed class GridWoodSnow : IWoodSnow, IWoodSnowRing
    {
        readonly SnowField field;
        public GridWoodSnow(SnowField f) { field = f; }
        public float SurfaceAt(Vector2 xz) => field.Data.SurfaceHeight(xz.x, xz.y);
        public float Melt(Vector2 xz, float radius, float metres) => field.Melt(xz.x, xz.y, Mathf.Max(radius, 1.5f * field.Data.Cell), metres);
        // MELT-REACH (Coder 4, 12-13): the pit edge clears every grid point it moved past (r0 < d <= r1), all its snow, hard edge
        public void ClearRing(Vector2 xz, float r0, float r1)
        {
            var D = field.Data; float c = D.Cell; int i0 = Mathf.Max(0, Mathf.FloorToInt((xz.x - r1 - D.Origin.x) / c)), i1 = Mathf.Min(D.Nx - 1, Mathf.CeilToInt((xz.x + r1 - D.Origin.x) / c));
            int j0 = Mathf.Max(0, Mathf.FloorToInt((xz.y - r1 - D.Origin.y) / c)), j1 = Mathf.Min(D.Nz - 1, Mathf.CeilToInt((xz.y + r1 - D.Origin.y) / c));
            int a0 = int.MaxValue, b0 = int.MaxValue, a1 = -1, b1 = -1;
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++)
            {
                float dx = D.Origin.x + i * c - xz.x, dz = D.Origin.y + j * c - xz.y, d = Mathf.Sqrt(dx * dx + dz * dz);
                if (d <= r0 || d > r1) continue;
                float t = field.DepthOf(D.Index(i, j)); if (t <= 0f) continue;
                D.AddSnowQuiet(i, j, -t); if (i < a0) a0 = i; if (j < b0) b0 = j; if (i > a1) a1 = i; if (j > b1) b1 = j;
            }
            if (a1 >= 0) D.MarkSnowChanged(a0, b0, a1, b1);
        }
        // the drift window's own shelter (the upwind horizon: a wall, a bank, a rise); outside the window: open
        public float ShelterAt(Vector2 xz)
        {
            var d = field.Drift; if (d == null) return 0f; float c = field.Data.Cell;
            int lx = Mathf.FloorToInt((xz.x - field.Data.Origin.x + c * 0.5f) / d.Cell) - field.WinX0, lz = Mathf.FloorToInt((xz.y - field.Data.Origin.y + c * 0.5f) / d.Cell) - field.WinZ0;
            return lx >= 0 && lz >= 0 && lx < d.Nx && lz < d.Nz ? d.Shelter[d.Index(lx, lz)] : 0f;
        }
    }
}
