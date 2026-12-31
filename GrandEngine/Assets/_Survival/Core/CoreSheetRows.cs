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
            SwStatic("snow.soot", () => SnowSoot.On, v => SnowSoot.On = v); // SOOT-1, off: no soot on the snow
            SwStatic("save.carried", () => SaveParts.On, v => SaveParts.On = v); // PACK-SAVE-1, off: nothing carried is saved, the save file as before
            Where<SootSettings>(() => new[] { SnowSoot.S });
            H<SootSettings>("snow.soot_fade_calm_day", s => s.fadeCalmDay, (s, v) => s.fadeCalmDay = v);
            H<SootSettings>("snow.soot_fade_blizzard_day", s => s.fadeBlizzardDay, (s, v) => s.fadeBlizzardDay = v);
            H<SootSettings>("snow.soot_darkest", s => s.dark, (s, v) => s.dark = v);
            H<SootSettings>("snow.soot_uneven", s => s.uneven, (s, v) => s.uneven = v);
            H<SootSettings>("snow.soot_on_bare_ground", s => s.onBare, (s, v) => s.onBare = v);
        }
    }
}
