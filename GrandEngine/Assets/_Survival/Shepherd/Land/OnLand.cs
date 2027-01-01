using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    /// <summary>A Shepherd on the one world's land: the same for the room and for the crash world</summary>
    public static class OnLand
    {
        /// <summary>The number the snow layer knows its feet by; his own feet and the older machines use others</summary>
        public const int PackFrom = 8800;
        public static ShepherdDriver Make(int id, int seed, Vector3 at, int tier, IGroundHost host, WorldFeel feel, float coneDeg, float plateX, out LandFeel land)
        {
            var l = land = new LandFeel(host, feel, ShepherdNumbers.Now); var d = ShepherdDriver.Make(id, seed, at, tier, feel, coneDeg, plateX, l, l.Opens); d.Trod = (a, b) => l.Tread(a, b, PackFrom + id); d.Lean = l.Lean; d.Moves.Ease = l.RollerShare;
            var m = l.Marks = new StaffMarks(l, host, ShepherdNumbers.Now, id); d.Crane.Sink = l.Sink; d.Crane.Dragged += m.Drag; d.Crane.StaffFell += m.Fell; d.Crane.DragEnded += m.Rest; return d;
        }
    }
}
