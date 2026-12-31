using static GE.Survival.Core.SheetRows;

[assembly: GE.Survival.Core.SheetRowsFrom(typeof(GE.Survival.WeatherLook.LookSheetRows))]

namespace GE.Survival.WeatherLook
{
    // SHEET-READER-1: this area's rows of the balance sheet (numbers.csv) and its my-switches.
    static class LookSheetRows
    {
        static void Rows()
        {
            SwStatic("look.day_dim", () => DayDim.On, v => DayDim.On = v); // DAY-DIM-1, off: the day as bright as before
            Where<DayDimSettings>(() => new[] { DayDim.S });
            H<DayDimSettings>("look.day_dim_x", s => s.x, (s, v) => s.x = v);
            H<DayDimSettings>("look.day_dim_blizzard", s => s.blizzard, (s, v) => s.blizzard = v);
        }
    }
}
