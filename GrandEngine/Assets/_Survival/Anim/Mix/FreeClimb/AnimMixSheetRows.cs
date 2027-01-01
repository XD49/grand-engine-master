using System.Collections.Generic;
using UnityEngine;
using GE.Survival.Core;
using static GE.Survival.Core.SheetRows;
using static UnityEngine.Object;

[assembly: GE.Survival.Core.SheetRowsFrom(typeof(GE.Survival.AnimMix.AnimMixSheetRows))]

namespace GE.Survival.AnimMix
{
    // SHEET-READER-1: this area's rows of the balance sheet (numbers.csv) and its my-switches, moved here unchanged from CrashWatchSheet.
    // A new row: one H<Settings>("area.name", get, set) line below (and the row in numbers.csv); a new kind of thing: one Where<Kind>(...) line saying where it lives now. Who may edit this file: the folder's owner in OWNERS.md (a merge may, as OWNERS.md says).
    static class AnimMixSheetRows
    {
        static void Rows()
        {
            Where<FreeClimbSettings>(FreeClimbSettingsLive);
            H<FreeClimbSettings>("climb.steep_walk_x", s => s.steepWalk, (s, v) => s.steepWalk = v);
            Where<MixSettings>(MixSettingsLive);
            H<MixSettings>("anim.knee_hips_s", s => s.kneeHipS, (s, v) => s.kneeHipS = v);
            H<MixSettings>("anim.hunch_deg", s => s.hunchDeg, (s, v) => s.hunchDeg = v); // HUNCH-1, with anim.plain_walk
            H<MixSettings>("anim.hunch_rifle", s => s.hunchWithRifle, (s, v) => s.hunchWithRifle = v);
            H<MixSettings>("anim.swing_less", s => s.swingLess, (s, v) => s.swingLess = v); // WALK-HEAVY-1, with anim.plain_walk
        }
        static IEnumerable<MixSettings> MixSettingsLive() { var m = FindAnyObjectByType<MixBody>(FindObjectsInactive.Include); if (m && m.Settings) yield return m.Settings; else if (MixSettings.Source) yield return MixSettings.Source; }
        static IEnumerable<FreeClimbSettings> FreeClimbSettingsLive() { var f = FindAnyObjectByType<FreeClimber>(FindObjectsInactive.Include); if (f && f.S) yield return f.S; yield break; }
    }
}
