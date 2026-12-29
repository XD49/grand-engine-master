using System.Collections.Generic;
using static GE.Survival.Core.SheetRows;

[assembly: GE.Survival.Core.SheetRowsFrom(typeof(GE.Survival.Loop.HaulSheetRows))]

namespace GE.Survival.Loop
{
    // HAUL-WEIGHT-1: hauling's rows of the balance sheet (numbers.csv), the SHEET-READER-1 way.
    // The names and their homes are HaulRules.Rows: a new haul number is one line there and one row in numbers.csv.
    static class HaulSheetRows
    {
        static void Rows()
        {
            Where<HaulRules>(HaulRulesLive);
            foreach (var r in HaulRules.Rows) H<HaulRules>(r.Name, r.Get, r.Set);
        }

        static IEnumerable<HaulRules> HaulRulesLive()
        {
            yield return HaulRules.Live;
        }
    }
}
