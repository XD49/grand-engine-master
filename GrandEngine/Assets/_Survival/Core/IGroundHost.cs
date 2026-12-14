using System;
using UnityEngine;

namespace GE.Survival.Core
{
    // TERRAIN-1b: what a rig (the snow, ...) needs of the scene that owns the ground. SurvivalValley (one fixed grid) and
    // TerrainOne (one grid, or the window that follows the player) both give it, so a rig works on either.
    //   WorldShifted(back): the world's zero point moved; everything the rig placed in the world moves by `back` (the ground data
    //   has already moved and said so through GroundData.Shifted). A fixed grid never raises it.
    public interface IGroundHost
    {
        bool Ready { get; }
        GroundData Ground { get; }
        GroundChunks Chunks { get; }
        Walker Player { get; }
        FollowCamera Camera { get; }
        Vector3 StartPoint { get; }
        LookSettings Look { get; }          // the look the ground is drawn in (the fine snow layers match it)
        Material GroundMaterial { get; }
        event Action<Vector3> WorldShifted;
    }
}
