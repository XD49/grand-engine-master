using System.Collections.Generic;
using UnityEngine;
using GE.Survival.Core;
using static GE.Survival.Core.SheetRows;
using static UnityEngine.Object;

[assembly: GE.Survival.Core.SheetRowsFrom(typeof(GE.Survival.One.OneSheetRows))]

namespace GE.Survival.One
{
    // SHEET-READER-1: this area's rows of the balance sheet (numbers.csv) and its my-switches, moved here unchanged from CrashWatchSheet.
    // A new row: one H<Settings>("area.name", get, set) line below (and the row in numbers.csv); a new kind of thing: one Where<Kind>(...) line saying where it lives now. Who may edit this file: the folder's owner in OWNERS.md (a merge may, as OWNERS.md says).
    static class OneSheetRows
    {
        static void Rows()
        {
            Where<DayClockSettings>(DayClockSettingsLive);
            H<DayClockSettings>("world.day_min", s => s.dayMin, (s, v) => s.dayMin = v);
            H<DayClockSettings>("world.night_min", s => s.nightMin, (s, v) => s.nightMin = v);
            H<DayClockSettings>("world.turn_min", s => s.turnMin, (s, v) => s.turnMin = v);
        }
        static IEnumerable<DayClockSettings> DayClockSettingsLive() { var one = FindAnyObjectByType<OneRig>(); if (one) { if (one.DaySettings) yield return one.DaySettings.clock; if (one.Clock != null && (!one.DaySettings || one.Clock.S != one.DaySettings.clock)) yield return one.Clock.S; } yield break; }
    }
}
