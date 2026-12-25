using GE.Survival.Fire;
using GE.Survival.Snow;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // FIRE step 4: the one snow grid behind the wood fire's IWoodSnow. The snow that falls and drifts onto the fire is the same layer
    // the walker sinks into and the chunks draw; the fire melts it there, so a pit shows round a strong fire and a weak one is covered.
    public sealed class GridWoodSnow : IWoodSnow, IWoodSnowRing, IWoodSnowRim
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
        // SOFT-RIM (Lead 12-17): grid points in r < d <= r + rimM are lowered (never raised) to the snow just outside the band (the mean
        // of the points in r + rimM < d <= r + rimM + one cell) x smoothstep over the band; the pit's own clear (ClearRing) is untouched
        public void FeatherRim(Vector2 xz, float r, float rimM)
        {
            var D = field.Data; float c = D.Cell, r2 = r + rimM, r3 = r2 + c * 1.01f;
            int i0 = Mathf.Max(0, Mathf.FloorToInt((xz.x - r3 - D.Origin.x) / c)), i1 = Mathf.Min(D.Nx - 1, Mathf.CeilToInt((xz.x + r3 - D.Origin.x) / c));
            int j0 = Mathf.Max(0, Mathf.FloorToInt((xz.y - r3 - D.Origin.y) / c)), j1 = Mathf.Min(D.Nz - 1, Mathf.CeilToInt((xz.y + r3 - D.Origin.y) / c));
            float sum = 0f; int n = 0;
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++)
            {
                float dx = D.Origin.x + i * c - xz.x, dz = D.Origin.y + j * c - xz.y, d = Mathf.Sqrt(dx * dx + dz * dz);
                if (d > r2 && d <= r3) { sum += field.DepthOf(D.Index(i, j)); n++; }
            }
            if (n == 0) return; float outside = sum / n; if (outside <= 0.005f) return;
            int a0 = int.MaxValue, b0 = int.MaxValue, a1 = -1, b1 = -1;
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++)
            {
                float dx = D.Origin.x + i * c - xz.x, dz = D.Origin.y + j * c - xz.y, d = Mathf.Sqrt(dx * dx + dz * dz);
                if (d <= r || d > r2) continue;
                float t = field.DepthOf(D.Index(i, j)), want = outside * Mathf.SmoothStep(0f, 1f, (d - r) / rimM);
                if (t <= want + 0.002f) continue;
                D.AddSnowQuiet(i, j, want - t); if (i < a0) a0 = i; if (j < b0) b0 = j; if (i > a1) a1 = i; if (j > b1) b1 = j;
            }
            if (a1 >= 0) D.MarkSnowChanged(a0, b0, a1, b1);
        }
        // the drift window's own shelter (the upwind horizon: a wall, a bank, a rise); outside the window: open
        public float ShelterAt(Vector2 xz)
        {
            var d = field.Drift; if (d == null) return 0f; float c = field.Data.Cell;
            int lx = Mathf.FloorToInt((xz.x - field.Data.Origin.x + c * 0.5f) / d.Cell) - field.WinX0, lz = Mathf.FloorToInt((xz.y - field.Data.Origin.y + c * 0.5f) / d.Cell) - field.WinZ0;
            float sh = lx >= 0 && lz >= 0 && lx < d.Nx && lz < d.Nz ? d.Shelter[d.Index(lx, lz)] : 0f;
            return RayShelter == null ? sh : Mathf.Max(sh, RayCached(xz));
        }
        // WIND-1 (director 12-18): walls (the lean-to, the start's rock bank, a snow wall) shelter the burning wood too: the snow rig's
        // fire rays, cached per 1 m cell for 2 s (set by WindShelter; null = the drift's shelter alone, as before)
        public System.Func<Vector3, float> RayShelter;
        readonly System.Collections.Generic.Dictionary<long, (float t, float v)> rayCache = new System.Collections.Generic.Dictionary<long, (float, float)>();
        // WIND-RAYS-1 (Lead 12-26: compare only, off): a place's rays are asked anew 2 s after the last time, and places first asked in one step stay
        // together for good. SpreadRays > 0: RayPlan spreads them, at least this many a step, no answer older than 2 s. 0 = as it was
        public int SpreadRays; RayPlan plan; public RayPlan Plan => plan; public System.Func<float> Clock; public int RaysAsked { get; private set; } public float OldestS;   // OldestS: the oldest answer given so far (the comparison reads and clears it)
        float RayCached(Vector2 xz)
        {
            int cx = Mathf.FloorToInt(xz.x), cz = Mathf.FloorToInt(xz.y); long k = ((long)cx << 32) ^ (uint)cz; float now = Clock != null ? Clock() : Time.time;
            if (SpreadRays > 0)
            {
                if (plan == null) plan = new RayPlan((x, z) => { RaysAsked++; return Mathf.Clamp01(RayShelter(new Vector3(x + 0.5f, SurfaceAt(new Vector2(x + 0.5f, z + 0.5f)), z + 0.5f))); }); plan.Least = SpreadRays;
                float a = plan.At(cx, cz, now); OldestS = Mathf.Max(OldestS, plan.OldestS); return a;
            }
            if (rayCache.TryGetValue(k, out var e))
            {
                if (now - e.t < 2f) { OldestS = Mathf.Max(OldestS, now - e.t); return e.v; }
            }
            RaysAsked++;
            if (rayCache.Count > 4096) rayCache.Clear();
            float v = Mathf.Clamp01(RayShelter(new Vector3(cx + 0.5f, SurfaceAt(new Vector2(cx + 0.5f, cz + 0.5f)), cz + 0.5f))); rayCache[k] = (now, v); return v;
        }
    }
}
