using System.Collections.Generic;
using UnityEngine;
using GE.Survival.Core;
using static GE.Survival.Core.SheetRows;
using static UnityEngine.Object;

[assembly: GE.Survival.Core.SheetRowsFrom(typeof(GE.Survival.Camp.CampSheetRows))]

namespace GE.Survival.Camp
{
    // SHEET-READER-1: this area's rows of the balance sheet (numbers.csv) and its my-switches, moved here unchanged from CrashWatchSheet.
    // A new row: one H<Settings>("area.name", get, set) line below (and the row in numbers.csv); a new kind of thing: one Where<Kind>(...) line saying where it lives now. Who may edit this file: the folder's owner in OWNERS.md (a merge may, as OWNERS.md says).
    static class CampSheetRows
    {
        static void Rows()
        {
            Where<CampSettings>(CampSettingsLive);
            H<CampSettings>("world.cold_shift_c", s => s.frozen.coldShiftC, (s, v) => s.frozen.coldShiftC = v);
            H<CampSettings>("cold.clothes_c", s => s.frozen.clothesC, (s, v) => s.frozen.clothesC = v);
            H<CampSettings>("fire.wood_lasts_x", s => s.fuelLastsMul, (s, v) => s.fuelLastsMul = v);
            H<CampSettings>("fire.wind_eats", s => s.wind.eatPerMs, (s, v) => s.wind.eatPerMs = v);
            H<CampSettings>("fire.wind_heat_ms", s => s.wind.heatFallMs, (s, v) => s.wind.heatFallMs = v);
            H<CampSettings>("soldier.cloth_least", s => s.frozen.scrapsPerBody.x, (s, v) => s.frozen.scrapsPerBody.x = R(v));
            H<CampSettings>("soldier.cloth_most", s => s.frozen.scrapsPerBody.y, (s, v) => s.frozen.scrapsPerBody.y = R(v));
            H<CampSettings>("clothes.cloth", s => s.frozen.scrapsForClothes, (s, v) => s.frozen.scrapsForClothes = R(v));
            H<CampSettings>("clothes.cloth_no_coat", s => s.frozen.scrapsNoCoat, (s, v) => s.frozen.scrapsNoCoat = R(v));
            H<CampSettings>("box.steam_foot_x", s => s.steamFoot, (s, v) => s.steamFoot = v);
            H<CampSettings>("box.wreck_off_m", s => s.boxWreckOffM, (s, v) => s.boxWreckOffM = v);
            SwStatic("box.world_rules", () => BoxSites.WorldRules, v => BoxSites.WorldRules = v); // BOX-RULES-1, off: boxes keep crash_m off the crash; on: only off the wreck's own ground, and numbered by their place
            SwStatic("light.hand_from_start", () => Expedition.HandFromStart, v => Expedition.HandFromStart = v); // LIGHT-OFF-1, off: no hand light before the box lamp
            SwStatic("light.box_lamp", () => Expedition.BoxLamp, v => Expedition.BoxLamp = v); // LIGHT-OFF-1, off: the buried box gives no lamp
            SwStatic("forest.litter_back", () => ForestLitter.Back, v => ForestLitter.Back = v); // LITTER-BACK-1, off: a stick or a kindling he took from under a dead tree never comes back, and nothing of it is saved
            Where<ForestLitter.Numbers>(() => ForestLitter.Numbers.All);
            H<ForestLitter.Numbers>("forest.litter_back_days", _ => ForestLitter.BackDays, (_, v) => ForestLitter.BackDays = v);
            SwStatic("forest.rocks_back", () => GE.Survival.Items.ItemsRig.Back, v => GE.Survival.Items.ItemsRig.Back = v); // ROCKS-BACK-1, off: a hand rock he picked up never comes back
            Where<GE.Survival.Items.ItemsRig.BackNumbers>(() => GE.Survival.Items.ItemsRig.BackNumbers.All);
            H<GE.Survival.Items.ItemsRig.BackNumbers>("forest.rocks_back_days", _ => GE.Survival.Items.ItemsRig.BackDays, (_, v) => GE.Survival.Items.ItemsRig.BackDays = v);
            SwStatic("box.loot", () => LootBoxes.On, v => LootBoxes.On = v); // BOX-LOOT-1, off: the box opens and nothing is in it
        }
        static IEnumerable<CampSettings> CampSettingsLive() { var c = FindAnyObjectByType<CampRig>(); if (c && c.settings) yield return c.settings; yield break; }
    }
}
