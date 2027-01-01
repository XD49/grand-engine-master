using System.Collections.Generic;
using UnityEngine;
using GE.Survival.Core;
using GE.Survival.Fire;
using static GE.Survival.Core.SheetRows;
using static UnityEngine.Object;

[assembly: GE.Survival.Core.SheetRowsFrom(typeof(GE.Survival.FireScene.FireSceneSheetRows))]

namespace GE.Survival.FireScene
{
    // SHEET-READER-1: this area's rows of the balance sheet (numbers.csv) and its my-switches, moved here unchanged from CrashWatchSheet.
    // A new row: one H<Settings>("area.name", get, set) line below (and the row in numbers.csv); a new kind of thing: one Where<Kind>(...) line saying where it lives now. Who may edit this file: the folder's owner in OWNERS.md (a merge may, as OWNERS.md says).
    static class FireSceneSheetRows
    {
        static void Rows()
        {
            Where<NightSettings>(NightSettingsLive);
            Where<ColdSettings>(ColdSettingsLive);
            Where<WoodFireSettings>(WoodFireSettingsLive);
            Where<FireRocksSettings>(() => new[] { FireRocks.S }); // FIRE-ROCKS-1: one set, the game's own
            Where<HotStonesSettings>(() => new[] { HotStones.S }); // HEAT-1: one set, the game's own
            Where<FireLightSettings>(() => new[] { FireLight.S }); // FIRE-LIGHT-1: one set, the game's own
            H<NightSettings>("world.day_air_c", s => s.mild.dayAirC, (s, v) => s.mild.dayAirC = v);
            H<NightSettings>("world.dusk_air_c", s => s.mild.nightDuskC, (s, v) => s.mild.nightDuskC = v);
            H<NightSettings>("world.dawn_air_c", s => s.mild.nightDawnC, (s, v) => s.mild.nightDawnC = v);
            H<NightSettings>("world.wind_day_ms", s => s.mild.windMs, (s, v) => s.mild.windMs = v);
            H<NightSettings>("world.wind_dusk_ms", s => s.duskWindMs, (s, v) => s.duskWindMs = v);
            H<NightSettings>("world.dusk_calm_min", s => s.duskCalmMin, (s, v) => s.duskCalmMin = v);
            H<ColdSettings>("cold.rate", s => s.zeroK, (s, v) => s.zeroK = v);
            H<ColdSettings>("cold.health_drain_x", s => s.healthDrainX, (s, v) => s.healthDrainX = v);
            H<ColdSettings>("cold.health_back", s => s.healthBackPerS, (s, v) => s.healthBackPerS = v);
            H<ColdSettings>("cold.health_back_from", s => s.healthBackFromW, (s, v) => s.healthBackFromW = v);
            H<ColdSettings>("cold.wake_warmth", s => s.wakeWarmth, (s, v) => s.wakeWarmth = v);
            H<ColdSettings>("cold.wake_health", s => s.wakeHealth, (s, v) => s.wakeHealth = v);
            H<WoodFireSettings>("fire.burn_speed", s => s.burnSpeed, (s, v) => s.burnSpeed = v);
            H<WoodFireSettings>("fire.wood_lasts_x", s => s.fuelLastsMul, (s, v) => s.fuelLastsMul = v); // the camp copied it into the fire as it woke, before the file was read
            H<WoodFireSettings>("fire.life_s", s => s.lifeS, (s, v) => s.lifeS = v);
            H<WoodFireSettings>("fire.life_pow", s => s.lifePow, (s, v) => s.lifePow = v);
            H<WoodFireSettings>("fire.ember_share", s => s.emberShare, (s, v) => s.emberShare = v);
            H<WoodFireSettings>("fire.ember_life_share", s => s.emberLifeShare, (s, v) => s.emberLifeShare = v);
            H<WoodFireSettings>("fire.wind_eats", s => s.windEatPerMs, null); // read back only: WindShelter writes it each frame from the line above
            H<WoodFireSettings>("fire.warm_edge_m", s => s.warmEdgeM.x, (s, v) => s.warmEdgeM.x = v);
            H<WoodFireSettings>("fire.warm_edge_per_kw", s => s.warmEdgeM.y, (s, v) => s.warmEdgeM.y = v);
            SwStatic("fire.roof", () => WoodFireRig.RoofOn, v => WoodFireRig.RoofOn = v); // ROOF-1, off: snow falls under roofs as before
            SwStatic("fire.words", () => WoodFireRig.FireWordsOn, v => WoodFireRig.FireWordsOn = v); // FIRE-WORDS-1, off: no fire words; on: they show when he looks at a fire
            SwStatic("fire.words_coarse", () => WoodFireRig.FireWordsCoarseOn, v => WoodFireRig.FireWordsCoarseOn = v); // FIRE-WORDS-COARSE-1, off: the count steps as before; on: coarser steps far from anything that decides
            SwStatic("fire.words_hold", () => WoodFireRig.FireWordsHoldOn, v => WoodFireRig.FireWordsHoldOn = v); // FIRE-WORDS-HOLD-1, off: the words count as before; on: a change drops the count under way, a finished count holds until something real changes
            SwStatic("fire.log_turn", () => WoodBodies.LogTurnOn, v => WoodBodies.LogTurnOn = v); // LOG-SIDE-1, off: a log's body laid from straight up, as before
            Sw<WoodFireSettings>("fire.cold_wood_sleeps", s => s.coldWoodSleeps, (s, v) => s.coldWoodSleeps = v); // LAG-MEND-A, on by the home Lead's ruling of 29 Dec
            H<FireRocksSettings>("fire.rock_lasts_each", s => s.lastsEach, (s, v) => s.lastsEach = v); // FIRE-ROCKS-1: burn time added per cobble, share
            H<FireRocksSettings>("fire.rock_reach_m", s => s.reachM, (s, v) => s.reachM = v);
            H<FireRocksSettings>("fire.rocks_most", s => s.most, (s, v) => s.most = R(v));
            H<FireRocksSettings>("fire.rocks_at_start", s => s.atStart, (s, v) => s.atStart = R(v));
            H<FireRocksSettings>("fire.rocks_shield_each", s => s.shieldEach, (s, v) => s.shieldEach = v); // FIRE-ROCKS-2: wind shield per upwind cobble
            H<WoodFireSettings>("fire.match_cm", s => s.fatMatchCm, (s, v) => s.fatMatchCm = v); // FIRE-FAT-STICKS-1: read only with fire.fat_sticks on
            SwStatic("fire.fat_sticks", () => WoodFire.FatSticksOn, v => WoodFire.FatSticksOn = v); // FIRE-FAT-STICKS-1, off: the fire counts sticks and kindling as before
            H<FireLightSettings>("fire.light_range_x", s => s.rangeX, (s, v) => s.rangeX = v); // FIRE-LIGHT-1: the far light's range = its distance to the warm edge x this
            H<FireLightSettings>("fire.light_edge_seen", s => s.edgeLight, (s, v) => s.edgeLight = v); // FIRE-LIGHT-1: the light on the snow at the warm edge (lamp units): the least he sees
            H<FireLightSettings>("fire.light_far_height_x", s => s.farHeightX, (s, v) => s.farHeightX = v); // FIRE-LIGHT-1: the falloff: the far light's height = the warm edge x this
            H<FireLightSettings>("fire.light_near_most", s => s.nearMost, (s, v) => s.nearMost = v); // FIRE-LIGHT-1: the near strength: at most this share of today's light at 0.5 / 1 / 2 m
            H<FireLightSettings>("fire.light_max_intensity", s => s.maxIntensity, (s, v) => s.maxIntensity = v);
            SwStatic("fire.light_follows_warmth", () => FireLight.On, v => FireLight.On = v); // FIRE-LIGHT-1, off: the fire's light as before
            SwStatic("fire.away_wind", () => WoodFireRig.AwayWind, v => WoodFireRig.AwayWind = v); // FIRE-AWAY-WIND: off, the away fire as before
            SwStatic("fire.burn_signs", () => BurnSigns.On, v => BurnSigns.On = v); // BURN-SIGN-1, off: no edge and no burn sound, as before
            SwStatic("fire.small_hollow", () => FirePits.SmallOn, v => FirePits.SmallOn = v); // SMALL-HOLLOW-1, off: a small fire melts a 1 m pit at once, as before
            H<WoodFireSettings>("fire.hollow_kw", s => s.hollowKw, (s, v) => s.hollowKw = v);
            H<WoodFireSettings>("fire.hollow_start_m", s => s.hollowStartM, (s, v) => s.hollowStartM = v);
            H<WoodFireSettings>("fire.hollow_m", s => s.hollowM, (s, v) => s.hollowM = v);
            H<WoodFireSettings>("fire.hollow_grow_s", s => s.hollowGrowS, (s, v) => s.hollowGrowS = v);
            H<WoodFireSettings>("fire.hollow_sink_s", s => s.hollowSinkS, (s, v) => s.hollowSinkS = v);
            H<WoodFireSettings>("fire.hollow_edge_m", s => s.hollowEdgeM, (s, v) => s.hollowEdgeM = v);
            H<WoodFireSettings>("fire.hollow_hang_m", s => s.hollowHangM, (s, v) => s.hollowHangM = v);
            H<WoodFireSettings>("fire.hollow_to_pit_s", s => s.hollowToPitS, (s, v) => s.hollowToPitS = v);
            SwStatic("fire.rocks", () => FireRocks.On, v => FireRocks.On = v); // FIRE-ROCKS-1, off: no cobble is asked for, laid or counted; the fire as before
            H<HotStonesSettings>("fire.stone_edge_m", s => s.edgeM, (s, v) => s.edgeM = v); // HEAT-1: read only with fire.hot_stones on
            H<HotStonesSettings>("fire.heat_kw_at_high", s => s.kwAtHigh, (s, v) => s.kwAtHigh = v);
            H<HotStonesSettings>("fire.stone_step_s", s => s.stepS, (s, v) => s.stepS = v); // HOT-STONES-SPEED-1
            SwStatic("fire.hot_stones", () => HotStones.On, v => HotStones.On = v); // HEAT-1, off: no cobble takes or gives heat; the warmth is the wood's alone
        }
        static IEnumerable<NightSettings> NightSettingsLive() { var ns = FindAnyObjectByType<NightScene>(); if (ns && ns.Settings) yield return ns.Settings; yield break; }
        static IEnumerable<ColdSettings> ColdSettingsLive() { var ns = FindAnyObjectByType<NightScene>(); if (ns && ns.Settings) yield return ns.Settings.cold; foreach (var b in FindObjectsByType<ColdBody>(FindObjectsSortMode.None)) yield return b.Cold; yield break; }
        static IEnumerable<WoodFireSettings> WoodFireSettingsLive() { var f = FindAnyObjectByType<WoodFireRig>(); if (f) { yield return f.Fire; if (f.W != null && f.W.Set != f.Fire) yield return f.W.Set; } yield break; }
    }
}
