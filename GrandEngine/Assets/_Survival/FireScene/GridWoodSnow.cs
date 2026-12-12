using GE.Survival.Fire;
using GE.Survival.Snow;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // FIRE step 4: the one snow grid behind the wood fire's IWoodSnow. The snow that falls and drifts onto the fire is the same layer
    // the walker sinks into and the chunks draw; the fire melts it there, so a pit shows round a strong fire and a weak one is covered.
    public sealed class GridWoodSnow : IWoodSnow
    {
        readonly SnowField field;
        public GridWoodSnow(SnowField f) { field = f; }
        public float SurfaceAt(Vector2 xz) => field.Data.SurfaceHeight(xz.x, xz.y);
        public float Melt(Vector2 xz, float radius, float metres) => field.Melt(xz.x, xz.y, Mathf.Max(radius, 1.5f * field.Data.Cell), metres);
        // the drift window's own shelter (the upwind horizon: a wall, a bank, a rise); outside the window: open
        public float ShelterAt(Vector2 xz)
        {
            var d = field.Drift; if (d == null) return 0f; float c = field.Data.Cell;
            int lx = Mathf.FloorToInt((xz.x - field.Data.Origin.x + c * 0.5f) / d.Cell) - field.WinX0, lz = Mathf.FloorToInt((xz.y - field.Data.Origin.y + c * 0.5f) / d.Cell) - field.WinZ0;
            return lx >= 0 && lz >= 0 && lx < d.Nx && lz < d.Nz ? d.Shelter[d.Index(lx, lz)] : 0f;
        }
    }
}
