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

    // TERRAIN-1b step 4: a host whose ground is a moving window saves on the world's own anchor (the land's start from the seed),
    // not on the window: positions go into the save as world positions, and a load puts the window back where it stood.
    public interface IWindowSave
    {
        bool Windowed { get; }
        Vector3 WorldPos(Vector3 local);
        Vector3 LocalPos(Vector3 world);
        int WriteWindow(System.IO.BinaryWriter w);                    // returns the pages written
        bool ReadWindow(System.IO.BinaryReader r, out string why);   // false (and why): another land or window size; nothing changed
        bool SaveKeysTaken { get; set; }                              // a rig saves with F5 / F9 here: the host's own F5 stays off
    }
}
