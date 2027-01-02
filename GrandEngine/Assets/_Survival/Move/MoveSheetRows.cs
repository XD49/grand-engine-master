using System.Collections.Generic;
using UnityEngine;
using GE.Survival.Core;
using static GE.Survival.Core.SheetRows;
using static UnityEngine.Object;

[assembly: GE.Survival.Core.SheetRowsFrom(typeof(GE.Survival.Move.MoveSheetRows))]

namespace GE.Survival.Move
{
    // SHEET-READER-1: this area's rows of the balance sheet (numbers.csv) and its my-switches, moved here unchanged from CrashWatchSheet.
    // A new row: one H<Settings>("area.name", get, set) line below (and the row in numbers.csv); a new kind of thing: one Where<Kind>(...) line saying where it lives now. Who may edit this file: the folder's owner in OWNERS.md (a merge may, as OWNERS.md says).
    static class MoveSheetRows
    {
        static void Rows()
        {
            Where<MoveSettings>(MoveSettingsLive);
            // FIGHT-LEAP-1
            SwStatic("fight.leap", () => MoveAct.LeapOn, v => MoveAct.LeapOn = v);
            Where<LeapSettings>(LeapSettingsLive);
            H<LeapSettings>("leap.far_m", s => s.farM, (s, v) => s.farM = v);
            H<LeapSettings>("leap.air_s", s => s.airS, (s, v) => s.airS = v);
            H<LeapSettings>("leap.early_s", s => s.earlyS, (s, v) => s.earlyS = v);
            H<LeapSettings>("leap.late_s", s => s.lateS, (s, v) => s.lateS = v);
            H<LeapSettings>("leap.roll_s", s => s.rollS, (s, v) => s.rollS = v);
            H<LeapSettings>("leap.keep_share", s => s.keepShare, (s, v) => s.keepShare = v);
            H<LeapSettings>("leap.up_s", s => s.upS, (s, v) => s.upS = v);
            H<LeapSettings>("leap.no_key_back", s => s.noKeyBack, (s, v) => s.noKeyBack = v);
            H<LeapSettings>("leap.stamina", s => s.stamina, (s, v) => s.stamina = v);
            H<MoveSettings>("player.walk", s => s.player.walkSpeed, (s, v) => s.player.walkSpeed = v);
            H<MoveSettings>("player.walk_x", s => s.climb.walkSpeedMul, (s, v) => s.climb.walkSpeedMul = v);
            H<MoveSettings>("climb.from_deg", s => s.climb.handsFromDeg, (s, v) => { s.climb.handsFromDeg = v; s.climb.handsToDeg = Mathf.Max(50f, v); });
            H<MoveSettings>("player.run", s => s.player.sprintSpeed, (s, v) => s.player.sprintSpeed = v);
            H<MoveSettings>("move.uphill_loss_share", s => s.slope.uphillLossShare, (s, v) => s.slope.uphillLossShare = v); // UPHILL-HALF
            H<MoveSettings>("move.snow_loss_share", s => s.ground.snowLossShare, (s, v) => s.ground.snowLossShare = v); // PLAY-FIX-4
            H<MoveSettings>("haul.loss_share", s => s.windLoad.lossShare, (s, v) => s.windLoad.lossShare = v); // PLAY-FIX-4: here and not with haul.*: the walk owns the slowing of a load
        }
        static IEnumerable<LeapSettings> LeapSettingsLive() { foreach (var a in MoveAct.All) if (a) yield return a.leap; }
        static IEnumerable<MoveSettings> MoveSettingsLive() { var m = FindAnyObjectByType<MoveRig>(); if (m && m.Settings) yield return m.Settings; yield break; }
    }
}
