using System.Collections.Generic;
using UnityEngine;
using GE.Survival.Core;
using static GE.Survival.Core.SheetRows;
using static UnityEngine.Object;

[assembly: GE.Survival.Core.SheetRowsFrom(typeof(GE.Survival.Loop.GunPlay.LoopSheetRows))]

namespace GE.Survival.Loop.GunPlay
{
    // SHEET-READER-1: this area's rows of the balance sheet (numbers.csv) and its my-switches, moved here unchanged from CrashWatchSheet.
    // A new row: one H<Settings>("area.name", get, set) line below (and the row in numbers.csv); a new kind of thing: one Where<Kind>(...) line saying where it lives now. Who may edit this file: the folder's owner in OWNERS.md (a merge may, as OWNERS.md says).
    static class LoopSheetRows
    {
        static void Rows()
        {
            Where<LoopGun>(LoopGunLive);
            H<LoopGun>("rifle.damage", g => g.rifleDamage, (g, v) => g.rifleDamage = v);
            H<LoopGun>("rifle.rounds_per_s", g => g.rifleRps, (g, v) => g.rifleRps = v);
            H<LoopGun>("rifle.magazine", g => g.Frames[3].MagSize, (g, v) => { g.rifleMag = R(v); g.Frames[3].MagSize = g.Frames[3].Mag = R(v); }); // the gun filled its magazine as it woke
            H<LoopGun>("rifle.reload_s", g => g.rifleReloadS, (g, v) => { g.rifleReloadS = v; g.Frames[3].ReloadS = v; });
            H<LoopGun>("axe.damage", g => g.axeDmg, (g, v) => g.axeDmg = v);
        }
        static IEnumerable<LoopGun> LoopGunLive() { foreach (var g in FindObjectsByType<LoopGun>(FindObjectsSortMode.None)) if (g.Frames[3] != null) yield return g; yield break; }
    }
}
