using System.Collections.Generic;
using UnityEngine;
using static GE.Survival.Core.SheetRows;
using static UnityEngine.Object;

[assembly: GE.Survival.Core.SheetRowsFrom(typeof(GE.Survival.Core.CoreSheetRows))]

namespace GE.Survival.Core
{
    // SHEET-READER-1: this area's rows of the balance sheet (numbers.csv) and its my-switches, moved here unchanged from CrashWatchSheet.
    // A new row: one H<Settings>("area.name", get, set) line below (and the row in numbers.csv); a new kind of thing: one Where<Kind>(...) line saying where it lives now. Who may edit this file: the folder's owner in OWNERS.md (a merge may, as OWNERS.md says).
    static class CoreSheetRows
    {
        static void Rows()
        {
            SwStatic("cam.tight", () => GE.Survival.Core.FollowCamera.TightOn, v => GE.Survival.Core.FollowCamera.TightOn = v); // CAM-TIGHT-1, off: his camera as before it
        }
    }
}
