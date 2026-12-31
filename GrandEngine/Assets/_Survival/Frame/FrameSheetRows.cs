using static GE.Survival.Core.SheetRows;

[assembly: GE.Survival.Core.SheetRowsFrom(typeof(GE.Survival.Frame.FrameSheetRows))]

namespace GE.Survival.Frame
{
    // BUILD-1: the director's switch for the new build system (reports/gate/SWITCHES.md, "The frame").
    // OFF by default, and today NOTHING reads it: GridBuild, GridWall and GridFloor are untouched, so on or off the game builds as it does today.
    // Step 1 of the plan makes GridBuild ask FrameSwitch.On; until then the switch only exists, so his file may already name it.
    public static class FrameSwitch
    {
        public static bool On;
    }

    static class FrameSheetRows
    {
        static void Rows()
        {
            SwStatic("grid.frame", () => FrameSwitch.On, v => FrameSwitch.On = v);
        }
    }
}
