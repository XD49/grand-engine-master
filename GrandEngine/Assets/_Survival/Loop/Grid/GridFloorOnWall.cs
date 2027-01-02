using GE.Survival.Core;
using UnityEngine;
using static GE.Survival.Core.SheetRows;

[assembly: SheetRowsFrom(typeof(GE.Survival.Loop.Grid.FloorOnWallSheetRows))]

namespace GE.Survival.Loop.Grid
{
    // PLAY-FIX-17, mend 1 (the director 2 Jan 2027: "I cant seem to be able to remove floor.. long held right click").
    // The switch grid.take_floor_on_wall, OFF by default. Off: right mouse held on a wall with a floor on it is refused, as before.
    // On: the floor that rests on that wall is taken instead (on a stair: the floor on its top step). The next hold takes the wall.
    // Everything else about taking a floor stays: the hammer, the hold time, the sticks back, and the floor's own refusals
    // (an ammo box on it, a floor beyond it that would lose its hold).
    public static class FloorOnWall
    {
        public static bool On;
        /// <summary>Floors taken by a hold on the wall under them (read by the checks)</summary>
        public static int Taken;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() => Taken = 0;
    }

    static class FloorOnWallSheetRows
    {
        static void Rows() => SwStatic("grid.take_floor_on_wall", () => FloorOnWall.On, v => FloorOnWall.On = v);
    }

    public sealed partial class GridBuild
    {
        /// <summary>The floor that keeps a wall piece from being taken down: on its top, or on a stair's top step. Null: none</summary>
        public GridFloor FloorRestingOn(GridWall w)
        {
            if (w == null || w.S == null || !w.Blocking)
                return null;
            var s = w.S;
            int over = w.Level + Up(s);
            var top = FloorAt(s, w.K, over);
            if (top != null)
                return top;
            if (!w.Stair)
                return null;
            var step = FloorAt(s, w.K + GridWall.D4[w.Face], over);
            bool byStair = step != null && step.Dist == 0 && !PieceAt(s, step.K, step.Level - Up(s));
            return byStair ? step : null;
        }
    }
}
