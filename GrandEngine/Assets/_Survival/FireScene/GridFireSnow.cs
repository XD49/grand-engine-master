using GE.Survival.Fire;
using GE.Survival.Snow;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // S0-FIRE stage 2: the one snow grid behind the fire's IFireSnow. The fire melts the same snow layer the drift moves, the walker
    // sinks into and the chunks draw, so its pit shows and fills again when the wind blows snow into it.
    public sealed class GridFireSnow : IFireSnow
    {
        readonly SnowField field;
        public GridFireSnow(SnowField f) { field = f; }
        public float DepthAt(Vector2 xz) => field.DepthAt(xz.x, xz.y);
        public float Melt(Vector2 xz, float radius, float metres)
        {
            float before = field.DepthAt(xz.x, xz.y);
            // the grid is 0.5 m: a 0.5 m disc would touch only the one point under the fire. 1.5 cells takes the four round it
            // as well, at about the same melted area as the fire's base (energy kept within ~40 %)
            field.Melt(xz.x, xz.y, Mathf.Max(radius, 1.5f * field.Data.Cell), metres);
            return Mathf.Max(0f, before - field.DepthAt(xz.x, xz.y));
        }
    }
}
