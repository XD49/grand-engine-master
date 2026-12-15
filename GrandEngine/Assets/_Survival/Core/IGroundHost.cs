using System;
using UnityEngine;

namespace GE.Survival.Core
{
    // TERRAIN-1b: what a rig (the snow, ...) needs of the scene that owns the ground. SurvivalValley (one fixed grid) and
    // TerrainOne (one grid, or the window that follows the player) both give it, so a rig works on either.
    //   WindowMoved: the ground window took in new pages (after GroundData.Shifted and the pages' fill). ONE-WORLD-1 1b: the world
    //   never moves (fixed coordinates); this is only for rigs that put things back on pages that came in. A fixed grid never raises it.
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
        event Action WindowMoved;
    }

    // CAP-A (director 12-15: never warmer anywhere than the start): a host that sets the cold's floor, the height the air and the
    // wind are measured up from, to the start's ground when its world is built (NaN: the snow settings' floorY, as before)
    public interface IColdFloor { float ColdFloorY { get; } }

    // TERRAIN-1b step 4: a host whose ground is a moving window saves the window's pages and where it stands; a load puts the
    // window back. ONE-WORLD-1 1b: positions are world positions already (WorldPos and LocalPos are the identity, kept for the
    // save format: older saves wrote world positions too).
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
