using System.Collections.Generic;
using UnityEngine;
using GE.Survival.Core;
using static GE.Survival.Core.SheetRows;
using static UnityEngine.Object;

[assembly: GE.Survival.Core.SheetRowsFrom(typeof(GE.Survival.Snow.SnowSheetRows))]

namespace GE.Survival.Snow
{
    // SHEET-READER-1: this area's rows of the balance sheet (numbers.csv) and its my-switches, moved here unchanged from CrashWatchSheet.
    // A new row: one H<Settings>("area.name", get, set) line below (and the row in numbers.csv); a new kind of thing: one Where<Kind>(...) line saying where it lives now. Who may edit this file: the folder's owner in OWNERS.md (a merge may, as OWNERS.md says).
    static class SnowSheetRows
    {
        static void Rows()
        {
            Where<FeltSettings>(FeltSettingsLive);
            H<FeltSettings>("cold.wall_stops", s => s.shelterCut, (s, v) => s.shelterCut = v);
            SwStatic("wind.by_place", () => PlaceWind.On, v => PlaceWind.On = v); // WIND BY PLACE, off: the world's one wind everywhere, as before
        }
        static IEnumerable<FeltSettings> FeltSettingsLive() { var s = FindAnyObjectByType<SnowRig>(); if (s && s.Settings) yield return s.Settings.felt; yield break; }
    }
}
