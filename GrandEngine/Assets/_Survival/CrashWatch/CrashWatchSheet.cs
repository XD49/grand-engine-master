using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using GE.Survival.AnimMix;
using GE.Survival.Camp;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop.GunPlay;
using GE.Survival.Move;
using GE.Survival.One;
using GE.Survival.Snow;
using GE.Survival.Swarm;
using UnityEngine;

namespace GE.Survival.CrashWatch
{
    // SHEET-LOAD-1 (Lead 12-25): the balance sheet's file, read into the game at the start of Play. The form of the file and the home of
    // each number are Systems' (reports/systems/sys-sheet-1: LOADER-FORMAT.md, homes.csv). The game reads
    // StreamingAssets/Balance/numbers.csv, a copy of numbers.csv there.
    //   WHEN   as the crash world is switched on (after the scene's Awakes, before its Starts); what is made later gets its numbers where it is made (Made).
    //   HOW    one table (Homes): a name, how to read it, how to write it. A number that is already the file's is not written at all.
    //   FAULTS a bad row refuses the whole file: the game takes the last good file of this PC instead (none yet: its own numbers), a red band across the screen says so for the whole play (Warning), and the F12 panel names the rows.
    //          The last good file is a copy in Application.persistentDataPath, made whenever the game's own file loads. A test file (-sheetFile) is never kept there.
    //   BACK   one second in, every number is read back from where the game uses it; the check.* rows are worked out with the game's own functions.
    // Only the crash world uses it: the other scenes and playgrounds keep their own numbers. Nothing is saved: a shared asset gets its own numbers back at the end of Play.
    public sealed class CrashWatchSheet : MonoBehaviour
    {
        public const string FileName = "Balance/numbers.csv";
        public static CrashWatchSheet I { get; private set; } public bool FlameDone { get; private set; } public bool NoFlameCheck => Data == null || Data.Refused; // START-FREEZE: the black waits for the flame check
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { I = null; }

        // ---------------- the file ----------------
        public sealed class Row { public string Name, Text, Unit; public float Value, Lo, Hi; public bool Ok; }
        public sealed class Sheet
        {
            public string Date = "?"; public bool Refused; public readonly List<string> Faults = new List<string>(), Unknown = new List<string>(), NotInSheet = new List<string>();
            public readonly Dictionary<string, Row> Numbers = new Dictionary<string, Row>(), Checks = new Dictionary<string, Row>();
        }
        static bool Num(string s, out float v) => float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out v) && !float.IsNaN(v) && !float.IsInfinity(v);
        // reads the text and judges it. Fresh: the names the game has that no file has had yet (none now); any other missing name refuses the file
        public static readonly HashSet<string> Fresh = new HashSet<string> { "zone.start.wind_night_ms", "zone.start.trees_n", "zone.start.trees_min_m", "zone.start.trees_max_m", "zone.start.trees_near_n", "zone.start.trees_near_m", "zone.start.lying_n", "zone.start.lying_min_m", "zone.start.lying_max_m", "zone.start.hull_fire_flame_h", "zone.start.near_fire_flame_h", "zone.start.fires_flame_min_h", "zone.start.fires_flame_max_h", "patrol.night_visits", "patrol.visit_stay_h", "patrol.sight_cone_deg", "patrol.sight_day_m", "patrol.sight_night_m", "patrol.sight_fog_share", "patrol.sight_fire_bonus_m", "patrol.sight_fire_near_m", "patrol.notice_s", "patrol.lose_s", "patrol.hear_shot_m", "patrol.look_s", "patrol.fire_see_m", "patrol.fire_near_m", "patrol.fire_look_s", "patrol.fire_search_m", "patrol.fire_search_min", "patrol.fire_search_max", "patrol.fire_search_look_s", "patrol.fire_visit_s", "patrol.fire_strength", "patrol.shot_strength", "patrol.shot_valid_s", "patrol.shot_near_m", "patrol.shot_search_m", "patrol.shot_search_min", "patrol.shot_search_max", "patrol.shot_search_look_s", "patrol.shot_visit_s", "patrol.route_points", "patrol.route_min_m", "patrol.route_max_m", "patrol.spawn_min_m", "patrol.spawn_max_m", "enemy.snow_slow_share", "enemy.slope_slow_share", "enemy.sink_share", "enemy.snow_cost_share", "patrol.alive_max", "patrol.remove_far_m", "patrol.remove_unseen_s", "zone.start.finds_near_m", "zone.start.finds_x" }; // NIGHT-FIX-1 (12-27): a last good file from before it is not refused for lacking it
        static float WindOut(NightSettings s) => CrashWatchRig.ZoneWindOn ? CrashWatchRig.WindOutMs : s.nightWindMs;
        public static Sheet Parse(string text)
        {
            var sh = new Sheet(); var seen = new HashSet<string>(); var lines = text.TrimStart('\uFEFF').Replace("\r", "").Split('\n');
            if (lines.Length == 0 || lines[0].Trim() != "name,value,unit,lowest,highest") sh.Faults.Add("the first line is not name,value,unit,lowest,highest");
            for (int i = 1; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0) continue; var c = lines[i].Split(',');
                if (c.Length != 5) { sh.Faults.Add($"line {i + 1} has {c.Length} cells, not 5"); continue; }
                string n = c[0].Trim(); if (!seen.Add(n)) { sh.Faults.Add($"{n} is there twice"); continue; }
                if (n == "sheet.date") { sh.Date = c[1].Trim(); continue; }
                var r = new Row { Name = n, Text = c[1].Trim(), Unit = c[2].Trim() }; bool check = n.StartsWith("check.", StringComparison.Ordinal);
                if (!check && !names.Contains(n)) { sh.Unknown.Add(n); continue; }
                if (check && !checkNames.Contains(n)) { sh.Unknown.Add(n); continue; }
                if (!Num(r.Text, out r.Value)) sh.Faults.Add($"{n} is {(r.Text.Length == 0 ? "empty" : r.Text)}");
                else if (!Num(c[3], out r.Lo) || !Num(c[4], out r.Hi)) sh.Faults.Add($"{n} has no lowest or highest");
                else if (r.Value < r.Lo || r.Value > r.Hi) sh.Faults.Add($"{n} {r.Text} is outside {c[3]} to {c[4]}");
                else r.Ok = true;
                (check ? sh.Checks : sh.Numbers)[n] = r;
            }
            if (!seen.Contains("sheet.date")) sh.Faults.Add("sheet.date is gone");
            foreach (var n in names) if (!seen.Contains(n)) { if (Fresh.Contains(n)) sh.NotInSheet.Add(n); else sh.Faults.Add($"{n} is gone"); }
            foreach (var n in checkNames) if (!seen.Contains(n)) sh.Faults.Add($"{n} is gone");
            sh.Refused = sh.Faults.Count > 0; return sh;
        }

        // ---------------- the table: each number and its home ----------------
        sealed class Home { public string Name; public Type On; public Func<object, float> Get; public Action<object, float> Set; }
        static readonly List<Home> homes = new List<Home>(); static readonly HashSet<string> names = new HashSet<string>(); static readonly HashSet<string> checkNames;
        static void H<T>(string name, Func<T, float> get, Action<T, float> set) { homes.Add(new Home { Name = name, On = typeof(T), Get = o => get((T)o), Set = set == null ? (Action<object, float>)null : (o, v) => set((T)o, v) }); names.Add(name); }
        static int R(float v) => Mathf.RoundToInt(v);
        public static int HomeCount => homes.Count; public static int NameCount => names.Count;
        static CrashWatchSheet()
        {
            // the day, the air, the wind
            H<DayClockSettings>("world.day_min", s => s.dayMin, (s, v) => s.dayMin = v);
            H<DayClockSettings>("world.night_min", s => s.nightMin, (s, v) => s.nightMin = v);
            H<DayClockSettings>("world.turn_min", s => s.turnMin, (s, v) => s.turnMin = v);
            H<CrashWatchSettings>("world.start_hour", s => s.startHour, (s, v) => s.startHour = v); // the crash's own hour (Systems, START-HOUR.md): Begin runs before the start is laid. The noon switch for tests (DayStartHour) sets the clock after it and is not the sheet's
            H<NightSettings>("world.day_air_c", s => s.mild.dayAirC, (s, v) => s.mild.dayAirC = v);
            H<NightSettings>("world.dusk_air_c", s => s.mild.nightDuskC, (s, v) => s.mild.nightDuskC = v);
            H<NightSettings>("world.dawn_air_c", s => s.mild.nightDawnC, (s, v) => s.mild.nightDawnC = v);
            H<CampSettings>("world.cold_shift_c", s => s.frozen.coldShiftC, (s, v) => s.frozen.coldShiftC = v);
            H<NightSettings>("world.wind_day_ms", s => s.mild.windMs, (s, v) => s.mild.windMs = v);
            H<NightSettings>("world.wind_dusk_ms", s => s.duskWindMs, (s, v) => s.duskWindMs = v);
            H<NightSettings>("world.wind_night_ms", s => WindOut(s), (s, v) => s.nightWindMs = v); // NIGHT-FIX-1: the wind of the zones outside the starting zone; while the rig writes the zone's wind into the night scene's number, the world's own is read from the rig
            H<CrashWatchSettings>("zone.start.wind_night_ms", s => s.startZoneNightWindMs, (s, v) => s.startZoneNightWindMs = v); // NIGHT-FIX-1: one row per zone; the starting zone is the first
            H<CrashWatchSettings>("zone.start.trees_n", s => s.hullTreesN, (s, v) => s.hullTreesN = v); // PLAY-FIX-1 (5)
            H<CrashWatchSettings>("zone.start.trees_min_m", s => s.hullTreeMinM, (s, v) => s.hullTreeMinM = v); // PLAY-FIX-1 (5)
            H<CrashWatchSettings>("zone.start.trees_max_m", s => s.hullTreeMaxM, (s, v) => s.hullTreeMaxM = v); // PLAY-FIX-1 (5)
            H<CrashWatchSettings>("zone.start.trees_near_n", s => s.hullTreesNearN, (s, v) => s.hullTreesNearN = v); // PLAY-FIX-1 (5)
            H<CrashWatchSettings>("zone.start.trees_near_m", s => s.hullTreesNearM, (s, v) => s.hullTreesNearM = v); // PLAY-FIX-1 (5)
            H<CrashWatchSettings>("zone.start.lying_n", s => s.hullLyingN, (s, v) => s.hullLyingN = v); // PLAY-FIX-1 (5)
            H<CrashWatchSettings>("zone.start.lying_min_m", s => s.hullLyingMinM, (s, v) => s.hullLyingMinM = v); // PLAY-FIX-1 (5)
            H<CrashWatchSettings>("zone.start.lying_max_m", s => s.hullLyingMaxM, (s, v) => s.hullLyingMaxM = v); // PLAY-FIX-1 (5)
            H<CrashWatchSettings>("zone.start.finds_near_m", s => s.findsNearM, (s, v) => s.findsNearM = v); // PLAY-FIX-6 (6)
            H<CrashWatchSettings>("zone.start.finds_x", s => s.findsNearMul, (s, v) => s.findsNearMul = v); // PLAY-FIX-6 (6)
            H<CrashWatchSettings>("zone.start.hull_fire_flame_h", s => s.hullFireFlameH, (s, v) => s.hullFireFlameH = v); // PLAY-FIX-6 (1)
            H<CrashWatchSettings>("zone.start.near_fire_flame_h", s => s.nearFireFlameH, (s, v) => s.nearFireFlameH = v); // PLAY-FIX-6 (1)
            H<CrashWatchSettings>("zone.start.fires_flame_min_h", s => s.firesFlameMinH, (s, v) => s.firesFlameMinH = v); // PLAY-FIX-6 (2)
            H<CrashWatchSettings>("zone.start.fires_flame_max_h", s => s.firesFlameMaxH, (s, v) => s.firesFlameMaxH = v); // PLAY-FIX-6 (2)
            H<NightSettings>("world.dusk_calm_min", s => s.duskCalmMin, (s, v) => s.duskCalmMin = v);
            // the cold
            H<ColdSettings>("cold.rate", s => s.zeroK, (s, v) => s.zeroK = v);
            H<ColdSettings>("cold.health_drain_x", s => s.healthDrainX, (s, v) => s.healthDrainX = v);
            H<ColdSettings>("cold.health_back", s => s.healthBackPerS, (s, v) => s.healthBackPerS = v);
            H<ColdSettings>("cold.health_back_from", s => s.healthBackFromW, (s, v) => s.healthBackFromW = v);
            H<CrashWatchSettings>("cold.coat_c", s => s.coatC, (s, v) => s.coatC = v);
            H<CampSettings>("cold.clothes_c", s => s.frozen.clothesC, (s, v) => s.frozen.clothesC = v);
            H<FeltSettings>("cold.wall_stops", s => s.shelterCut, (s, v) => s.shelterCut = v);
            H<ColdSettings>("cold.wake_warmth", s => s.wakeWarmth, (s, v) => s.wakeWarmth = v);
            H<ColdSettings>("cold.wake_health", s => s.wakeHealth, (s, v) => s.wakeHealth = v);
            // the fire
            H<WoodFireSettings>("fire.burn_speed", s => s.burnSpeed, (s, v) => s.burnSpeed = v);
            H<CampSettings>("fire.wood_lasts_x", s => s.fuelLastsMul, (s, v) => s.fuelLastsMul = v);
            H<WoodFireSettings>("fire.wood_lasts_x", s => s.fuelLastsMul, (s, v) => s.fuelLastsMul = v); // the camp copied it into the fire as it woke, before the file was read
            H<WoodFireSettings>("fire.life_s", s => s.lifeS, (s, v) => s.lifeS = v);
            H<WoodFireSettings>("fire.life_pow", s => s.lifePow, (s, v) => s.lifePow = v);
            H<WoodFireSettings>("fire.ember_share", s => s.emberShare, (s, v) => s.emberShare = v);
            H<WoodFireSettings>("fire.ember_life_share", s => s.emberLifeShare, (s, v) => s.emberLifeShare = v);
            H<CampSettings>("fire.wind_eats", s => s.wind.eatPerMs, (s, v) => s.wind.eatPerMs = v);
            H<WoodFireSettings>("fire.wind_eats", s => s.windEatPerMs, null); // read back only: WindShelter writes it each frame from the line above
            H<CampSettings>("fire.wind_heat_ms", s => s.wind.heatFallMs, (s, v) => s.wind.heatFallMs = v);
            H<WoodFireSettings>("fire.warm_edge_m", s => s.warmEdgeM.x, (s, v) => s.warmEdgeM.x = v);
            H<WoodFireSettings>("fire.warm_edge_per_kw", s => s.warmEdgeM.y, (s, v) => s.warmEdgeM.y = v);
            // what he carries and finds
            H<LoopGun>("rifle.damage", g => g.rifleDamage, (g, v) => g.rifleDamage = v);
            H<LoopGun>("rifle.rounds_per_s", g => g.rifleRps, (g, v) => g.rifleRps = v);
            H<LoopGun>("rifle.magazine", g => g.Frames[3].MagSize, (g, v) => { g.rifleMag = R(v); g.Frames[3].MagSize = g.Frames[3].Mag = R(v); }); // the gun filled its magazine as it woke
            H<LoopGun>("rifle.reload_s", g => g.rifleReloadS, (g, v) => { g.rifleReloadS = v; g.Frames[3].ReloadS = v; });
            H<CrashWatchSettings>("rifle.start_spare", s => s.startSpareMags, (s, v) => s.startSpareMags = R(v));
            H<CrashWatchSettings>("rifle.most_spare", s => s.spareMagsMax, (s, v) => s.spareMagsMax = R(v));
            H<LoopGun>("axe.damage", g => g.axeDmg, (g, v) => g.axeDmg = v);
            H<CrashWatchSettings>("crash.ammo_cases", Cases, SetCases);
            H<CrashWatchSettings>("crash.case_magazines", CaseMags, SetCaseMags);
            H<CrashWatchSettings>("sleeper.box_magazines", s => s.sleeperBoxMags, (s, v) => s.sleeperBoxMags = R(v));
            H<CrashWatchSettings>("crash.injectors", s => s.wreckInjectors, (s, v) => s.wreckInjectors = R(v));
            H<CrashWatchSettings>("pack.most_injectors", s => s.injectorsMost, (s, v) => s.injectorsMost = R(v));
            H<CrashWatchSettings>("soldier.injector_share", s => s.soldierInjector, (s, v) => s.soldierInjector = v);
            H<CrashWatchSettings>("soldier.food_share", s => s.soldierBar, (s, v) => s.soldierBar = v);
            H<CampSettings>("soldier.cloth_least", s => s.frozen.scrapsPerBody.x, (s, v) => s.frozen.scrapsPerBody.x = R(v));
            H<CampSettings>("soldier.cloth_most", s => s.frozen.scrapsPerBody.y, (s, v) => s.frozen.scrapsPerBody.y = R(v));
            H<CampSettings>("clothes.cloth", s => s.frozen.scrapsForClothes, (s, v) => s.frozen.scrapsForClothes = R(v));
            H<CrashWatchSettings>("craft.on", s => s.craftOn ? 1f : 0f, (s, v) => s.craftOn = v > 0.5f); // CRAFT-SLICE-1
            H<CrashWatchSettings>("craft.bench_metal", s => s.craftBenchMetal, (s, v) => s.craftBenchMetal = R(v));
            H<CrashWatchSettings>("craft.bench_build_m", s => s.craftBenchBuildM, (s, v) => s.craftBenchBuildM = v);
            H<CrashWatchSettings>("craft.clothes_metal", s => s.craftClothesMetal, (s, v) => s.craftClothesMetal = R(v));
            H<CrashWatchSettings>("craft.ammo_powder", s => s.craftAmmoPowder, (s, v) => s.craftAmmoPowder = R(v));
            H<CrashWatchSettings>("craft.ammo_metal", s => s.craftAmmoMetal, (s, v) => s.craftAmmoMetal = R(v));
            H<CrashWatchSettings>("craft.ammo_rounds", s => s.craftAmmoRounds, (s, v) => s.craftAmmoRounds = R(v));
            H<CrashWatchSettings>("craft.near_bench_m", s => s.craftNearBenchM, (s, v) => s.craftNearBenchM = v);
            H<CrashWatchSettings>("craft.hand_axe_bench_only", s => s.craftHandAxeBenchOnly ? 1f : 0f, (s, v) => s.craftHandAxeBenchOnly = v > 0.5f);
            H<CrashWatchSettings>("craft.metal_small_n", s => s.craftMetalSmallN, (s, v) => s.craftMetalSmallN = R(v));
            H<CrashWatchSettings>("craft.metal_big_n", s => s.craftMetalBigN, (s, v) => s.craftMetalBigN = R(v));
            H<CrashWatchSettings>("craft.metal_big_gives", s => s.craftMetalBigGives, (s, v) => s.craftMetalBigGives = R(v));
            H<CrashWatchSettings>("craft.metal_big_strikes", s => s.craftMetalBigStrikes, (s, v) => s.craftMetalBigStrikes = R(v));
            H<CampSettings>("clothes.cloth_no_coat", s => s.frozen.scrapsNoCoat, (s, v) => s.frozen.scrapsNoCoat = R(v));
            // the small machines
            H<CrashWatchSettings>("swarm.health", s => s.raidHp, (s, v) => s.raidHp = v);
            H<CrashWatchSettings>("swarm.health", s => s.patrolHp, (s, v) => s.patrolHp = v); // one machine, one health (director 12-25): raid and patrol
            H<SwarmLife>("swarm.bite", RaidBite, (l, v) => l.settings.biteHurt = v);
            H<CrashWatchSettings>("patrol.bite", s => s.patrolBiteHurt, (s, v) => s.patrolBiteHurt = v);
            H<SwarmLife>("swarm.bite_every_s", RaidBiteEvery, (l, v) => l.settings.biteEveryS = v);
            H<CrashWatchSettings>("swarm.bite_every_s", s => s.patrolBiteEveryS, (s, v) => s.patrolBiteEveryS = v);
            H<SwarmLife>("swarm.bite_wind_s", l => l.settings.biteWindS, (l, v) => l.settings.biteWindS = v);
            H<SwarmRig>("swarm.speed_low", r => r.settings.walkShare.x, (r, v) => r.settings.walkShare.x = v);
            H<SwarmRig>("swarm.speed_high", r => r.settings.walkShare.y, (r, v) => r.settings.walkShare.y = v);
            H<SwarmRig>("enemy.snow_slow_share", r => r.settings.snowSlowShare, (r, v) => r.settings.snowSlowShare = v); // ENEMY-GROUND-1
            H<SwarmRig>("enemy.slope_slow_share", r => r.settings.slopeSlowShare, (r, v) => r.settings.slopeSlowShare = v); // ENEMY-GROUND-1
            H<SwarmRig>("enemy.sink_share", r => r.settings.sinkShare, (r, v) => r.settings.sinkShare = v); // ENEMY-GROUND-1
            H<SwarmRig>("enemy.snow_cost_share", r => r.settings.snowCostShare, (r, v) => r.settings.snowCostShare = v); // ENEMY-GROUND-1
            H<MoveSettings>("player.walk", s => s.player.walkSpeed, (s, v) => s.player.walkSpeed = v);
            H<MoveSettings>("player.walk_x", s => s.climb.walkSpeedMul, (s, v) => s.climb.walkSpeedMul = v);
            // STEP-OVER-1: one angle: walking ends, climbing begins, and with it the walk limit, the slide on loose snow and rock, the ledge tops and the full arms
            H<MoveSettings>("climb.from_deg", s => s.climb.handsFromDeg, (s, v) => { s.climb.handsFromDeg = v; s.climb.handsToDeg = Mathf.Max(50f, v); });
            H<FreeClimbSettings>("climb.steep_walk_x", s => s.steepWalk, (s, v) => s.steepWalk = v);
            H<MoveSettings>("player.run", s => s.player.sprintSpeed, (s, v) => s.player.sprintSpeed = v);
            H<CrashWatchSettings>("swarm.hunters", s => s.raidHuntTickets, (s, v) => s.raidHuntTickets = R(v));
            H<CrashWatchSettings>("swarm.biters", s => s.raidBiteTickets, (s, v) => s.raidBiteTickets = R(v));
            // the charger
            H<BreakerSettings>("charger.health", s => s.hp, (s, v) => s.hp = v);
            H<BreakerSettings>("charger.shell_share", s => s.armourX, (s, v) => s.armourX = v);
            H<BreakerSettings>("charger.hit", s => s.hurt, (s, v) => s.hurt = v);
            H<BreakerSettings>("charger.wind_s", s => s.windS, (s, v) => s.windS = v);
            H<BreakerSettings>("charger.speed", s => s.chargeMs, (s, v) => s.chargeMs = v);
            // the raid, the patrol, the sleeper
            H<RaidClockSettings>("raid.most_alive", s => s.maxAlive, (s, v) => s.maxAlive = R(v));
            H<RaidClockSettings>("raid.charger_wave", s => s.breakerWave, (s, v) => s.breakerWave = R(v));
            H<SleeperSettings>("raid.group", s => s.groupMax, (s, v) => s.groupMax = R(v));
            H<SleeperSettings>("raid.sides", s => s.sidesMax, (s, v) => s.sidesMax = R(v));
            H<SleeperSettings>("raid.spawn_near_m", s => s.spawnM.x, (s, v) => s.spawnM.x = v);
            H<SleeperSettings>("raid.spawn_far_m", s => s.spawnM.y, (s, v) => s.spawnM.y = v);
            H<CrashWatchSettings>("patrol.machines", s => s.patrolN, (s, v) => s.patrolN = R(v));
            H<CrashWatchSettings>("patrol.after_wake_s", s => s.patrolAfterWakeS, (s, v) => s.patrolAfterWakeS = v);
            H<CrashWatchSettings>("patrol.after_axe_s", s => s.patrolAfterAxeS, (s, v) => s.patrolAfterAxeS = v);
            H<CrashWatchSettings>("patrol.night_visits", s => s.nightVisits, (s, v) => s.nightVisits = R(v)); // PLAY-FIX-6 (4)
            H<CrashWatchSettings>("patrol.visit_stay_h", s => s.visitStayH, (s, v) => s.visitStayH = v); // PLAY-FIX-6 (4)
            H<CrashWatchSettings>("patrol.sight_cone_deg", s => s.sightConeDeg, (s, v) => s.sightConeDeg = v); // OWN-JOB-1
            H<CrashWatchSettings>("patrol.sight_day_m", s => s.sightDayM, (s, v) => s.sightDayM = v); // OWN-JOB-1
            H<CrashWatchSettings>("patrol.sight_night_m", s => s.sightNightM, (s, v) => s.sightNightM = v); // OWN-JOB-1
            H<CrashWatchSettings>("patrol.sight_fog_share", s => s.sightFogShare, (s, v) => s.sightFogShare = v); // OWN-JOB-1
            H<CrashWatchSettings>("patrol.sight_fire_bonus_m", s => s.sightFireBonusM, (s, v) => s.sightFireBonusM = v); // OWN-JOB-1
            H<CrashWatchSettings>("patrol.sight_fire_near_m", s => s.sightFireNearM, (s, v) => s.sightFireNearM = v); // OWN-JOB-1
            H<CrashWatchSettings>("patrol.notice_s", s => s.noticeS, (s, v) => s.noticeS = v); // OWN-JOB-1
            H<CrashWatchSettings>("patrol.lose_s", s => s.loseS, (s, v) => s.loseS = v); // OWN-JOB-1
            H<CrashWatchSettings>("patrol.hear_shot_m", s => s.hearShotM, (s, v) => s.hearShotM = v); // OWN-JOB-1
            H<CrashWatchSettings>("patrol.look_s", s => s.lookS, (s, v) => s.lookS = v); // OWN-JOB-1
            H<CrashWatchSettings>("patrol.fire_strength", s => s.fireStrength, (s, v) => s.fireStrength = v); // OWN-JOB-1 points of interest
            H<CrashWatchSettings>("patrol.shot_strength", s => s.shotStrength, (s, v) => s.shotStrength = v); // OWN-JOB-1 points of interest
            H<CrashWatchSettings>("patrol.shot_valid_s", s => s.shotValidS, (s, v) => s.shotValidS = v); // OWN-JOB-1 points of interest
            H<CrashWatchSettings>("patrol.shot_near_m", s => s.shotNearM, (s, v) => s.shotNearM = v); // OWN-JOB-1 points of interest
            H<CrashWatchSettings>("patrol.shot_search_m", s => s.shotSearchM, (s, v) => s.shotSearchM = v); // OWN-JOB-1 points of interest
            H<CrashWatchSettings>("patrol.shot_search_min", s => s.shotSearchMin, (s, v) => s.shotSearchMin = R(v)); // OWN-JOB-1 points of interest
            H<CrashWatchSettings>("patrol.shot_search_max", s => s.shotSearchMax, (s, v) => s.shotSearchMax = R(v)); // OWN-JOB-1 points of interest
            H<CrashWatchSettings>("patrol.shot_search_look_s", s => s.shotSearchLookS, (s, v) => s.shotSearchLookS = v); // OWN-JOB-1 points of interest
            H<CrashWatchSettings>("patrol.shot_visit_s", s => s.shotVisitS, (s, v) => s.shotVisitS = v); // OWN-JOB-1 points of interest
            H<CrashWatchSettings>("patrol.fire_see_m", s => s.fireSeeM, (s, v) => s.fireSeeM = v); // OWN-JOB-1
            H<CrashWatchSettings>("patrol.fire_near_m", s => s.fireNearM, (s, v) => s.fireNearM = v); // OWN-JOB-1
            H<CrashWatchSettings>("patrol.fire_look_s", s => s.fireLookS, (s, v) => s.fireLookS = v); // OWN-JOB-1
            H<CrashWatchSettings>("patrol.fire_search_m", s => s.fireSearchM, (s, v) => s.fireSearchM = v); // OWN-JOB-1
            H<CrashWatchSettings>("patrol.fire_search_min", s => s.fireSearchMin, (s, v) => s.fireSearchMin = R(v)); // OWN-JOB-1
            H<CrashWatchSettings>("patrol.fire_search_max", s => s.fireSearchMax, (s, v) => s.fireSearchMax = R(v)); // OWN-JOB-1
            H<CrashWatchSettings>("patrol.fire_search_look_s", s => s.fireSearchLookS, (s, v) => s.fireSearchLookS = v); // OWN-JOB-1
            H<CrashWatchSettings>("patrol.fire_visit_s", s => s.fireVisitS, (s, v) => s.fireVisitS = v); // OWN-JOB-1
            H<CrashWatchSettings>("patrol.route_points", s => s.routePoints, (s, v) => s.routePoints = R(v)); // OWN-JOB-1
            H<CrashWatchSettings>("patrol.route_min_m", s => s.routeMinM, (s, v) => s.routeMinM = v); // OWN-JOB-1
            H<CrashWatchSettings>("patrol.route_max_m", s => s.routeMaxM, (s, v) => s.routeMaxM = v); // OWN-JOB-1
            H<CrashWatchSettings>("patrol.spawn_min_m", s => s.spawnMinM, (s, v) => s.spawnMinM = v); // OWN-JOB-1
            H<CrashWatchSettings>("patrol.spawn_max_m", s => s.spawnMaxM, (s, v) => s.spawnMaxM = v); // OWN-JOB-1
            H<CrashWatchSettings>("patrol.remove_far_m", s => s.removeFarM, (s, v) => s.removeFarM = v); // OWN-JOB-1
            H<CrashWatchSettings>("patrol.alive_max", s => s.patrolAliveMax, (s, v) => s.patrolAliveMax = Mathf.RoundToInt(v)); // OWN-JOB-1 cap
            H<CrashWatchSettings>("patrol.remove_unseen_s", s => s.removeUnseenS, (s, v) => s.removeUnseenS = v); // OWN-JOB-1
            H<CrashWatchSettings>("sleeper.count", s => s.sleeperN, (s, v) => s.sleeperN = R(v));
            H<CrashWatchSettings>("sleeper.thaw_s", s => s.sleeperThawS, (s, v) => s.sleeperThawS = v);
            H<SleeperSettings>("sleeper.heat_none_c", s => s.stallC, (s, v) => s.stallC = v);
            H<SleeperSettings>("sleeper.heat_full_c", s => s.fullC, (s, v) => s.fullC = v);
            H<SleeperSettings>("sleeper.take_s", s => s.takeHoldS, (s, v) => s.takeHoldS = v);
            H<CrashWatchSettings>("sleeper.most_alive", s => s.sleeperMaxAlive, (s, v) => s.sleeperMaxAlive = R(v));
            H<CrashWatchSettings>("sleeper.charger_from", s => s.sleeperBreakerFrom, (s, v) => s.sleeperBreakerFrom = v);
            H<CrashWatchSettings>("sleeper.chargers", s => s.sleeperBreakersMax, (s, v) => s.sleeperBreakersMax = R(v));
            for (int w = 0; w < 9; w++)
            {
                int i = w; H<RaidClockSettings>($"raid.wave{i + 1}_at_s", s => i < s.atS.Length ? s.atS[i] : float.NaN, (s, v) => { if (i < s.atS.Length) s.atS[i] = v; });
                H<RaidClockSettings>($"raid.wave{i + 1}_machines", s => i < s.machines.Length ? s.machines[i] : float.NaN, (s, v) => { if (i < s.machines.Length) s.machines[i] = R(v); });
            }
            MySwitches();
            checkNames = new HashSet<string> { "check.day_air_c", "check.night_air_c", "check.day_felt_c", "check.day_empty_s", "check.night_felt_c", "check.night_empty_s", "check.night_death_s", "check.night_hull_felt_c", "check.log_flame_still_min", "check.log_flame_hull_min", "check.warm_edge_10kw_m",
                "check.rounds_start", "check.rounds_crash", "check.hits_small", "check.walk_ms", "check.run_ms", "check.swarm_fast_ms", "check.charger_hits_open", "check.raid_total", "check.raid_last_s", "check.thaw_25c_s" };
        }
        // the patrol writes its own bite over the machines' while no raid is on; the raid's is what it puts back
        static float RaidBite(SwarmLife l) { var p = CrashWatchPatrol.I; return p && p.Life == l ? p.RaidBiteHurt : l.settings.biteHurt; }
        static float RaidBiteEvery(SwarmLife l) { var p = CrashWatchPatrol.I; return p && p.Life == l ? p.RaidBiteEveryS : l.settings.biteEveryS; }
        // the ammo cases are rows of the finds table: fewer = the last ones left out; what a case holds is a word there ("magazine x2, powder tin")
        static bool IsCase(CrashWatchSettings.Find f) => f != null && f.model == CrashWatchSettings.FindModel.AmmoCase;
        static float Cases(CrashWatchSettings s) { int n = 0; if (s.finds != null) foreach (var f in s.finds) if (IsCase(f)) n++; return n; }
        static void SetCases(CrashWatchSettings s, float v) { var l = new List<CrashWatchSettings.Find>(s.finds); int n = R(Cases(s)); for (int i = l.Count - 1; i >= 0 && n > R(v); i--) if (IsCase(l[i])) { l.RemoveAt(i); n--; } s.finds = l.ToArray(); }
        static int Mags(string holds) { int n = 0; foreach (var (w, k) in CrashWatchSearch.Parse(holds)) if (w == "magazine") n += k; return n; }
        static float CaseMags(CrashWatchSettings s) { float n = float.NaN; if (s.finds != null) foreach (var f in s.finds) if (IsCase(f)) { int k = Mags(f.holds); if (!float.IsNaN(n) && n != k) return float.NaN; n = k; } return n; } // NaN: no case, or the cases are not alike
        static void SetCaseMags(CrashWatchSettings s, float v)
        {
            foreach (var f in s.finds)
            {
                if (!IsCase(f)) continue; var keep = new List<string>(); if (R(v) > 0) keep.Add(R(v) == 1 ? "magazine" : $"magazine x{R(v)}");
                foreach (var part in f.holds.Split(',')) { var p = part.Trim(); if (p.Length > 0 && p != "magazine" && !p.StartsWith("magazine x")) keep.Add(p); }
                f.holds = string.Join(", ", keep);
            }
        }

        // where each kind lives now
        static IEnumerable<object> Live(Type t)
        {
            var one = FindAnyObjectByType<OneRig>();
            if (t == typeof(StaticSwitch)) yield break; // a switch on a static: set before the scene loads (EarlyStatics), not here
            if (t == typeof(DayClockSettings)) { if (one) { if (one.DaySettings) yield return one.DaySettings.clock; if (one.Clock != null && (!one.DaySettings || one.Clock.S != one.DaySettings.clock)) yield return one.Clock.S; } }
            else if (t == typeof(CrashWatchRig)) { if (CrashWatchRig.I) yield return CrashWatchRig.I; }
            else if (t == typeof(CrashWatchSettings)) { if (CrashWatchRig.I) yield return CrashWatchRig.I.S; }
            else if (t == typeof(NightSettings)) { var ns = FindAnyObjectByType<NightScene>(); if (ns && ns.Settings) yield return ns.Settings; }
            else if (t == typeof(ColdSettings)) { var ns = FindAnyObjectByType<NightScene>(); if (ns && ns.Settings) yield return ns.Settings.cold; foreach (var b in FindObjectsByType<ColdBody>(FindObjectsSortMode.None)) yield return b.Cold; }
            else if (t == typeof(CampSettings)) { var c = FindAnyObjectByType<CampRig>(); if (c && c.settings) yield return c.settings; }
            else if (t == typeof(FeltSettings)) { var s = FindAnyObjectByType<SnowRig>(); if (s && s.Settings) yield return s.Settings.felt; }
            else if (t == typeof(WoodFireSettings)) { var f = FindAnyObjectByType<WoodFireRig>(); if (f) { yield return f.Fire; if (f.W != null && f.W.Set != f.Fire) yield return f.W.Set; } }
            else if (t == typeof(MoveSettings)) { var m = FindAnyObjectByType<MoveRig>(); if (m && m.Settings) yield return m.Settings; }
            else if (t == typeof(FreeClimbSettings)) { var f = FindAnyObjectByType<FreeClimber>(FindObjectsInactive.Include); if (f && f.S) yield return f.S; }
            else if (t == typeof(LoopGun)) { foreach (var g in FindObjectsByType<LoopGun>(FindObjectsSortMode.None)) if (g.Frames[3] != null) yield return g; }
            else if (t == typeof(SwarmLife)) { foreach (var l in FindObjectsByType<SwarmLife>(FindObjectsSortMode.None)) yield return l; }
            else if (t == typeof(SwarmRig)) { if (SwarmRig.I) yield return SwarmRig.I; }
            else if (t == typeof(SleeperSettings)) { foreach (var s in CrashWatchSleepers.Made) if (s) yield return s.settings; if (RaidClock.Plain != null) yield return RaidClock.Plain; }
            else if (t == typeof(RaidClockSettings)) { if (RaidClock.I) yield return RaidClock.I.settings; }
            else if (t == typeof(BreakerSettings)) { foreach (var b in SwarmBreaker.All) if (b) yield return b.settings; }
        }

        // every home as it is now, with or without a file (gates): name -> its value in each place it lives, one after the other
        public static SortedDictionary<string, string> Snapshot()
        {
            var d = new SortedDictionary<string, string>(StringComparer.Ordinal); var live = new Dictionary<Type, List<object>>();
            foreach (var h in homes)
            {
                if (!live.TryGetValue(h.On, out var l)) live[h.On] = l = new List<object>(Live(h.On)); string v = ""; foreach (var o in l) v += (v.Length > 0 ? " " : "") + h.Get(o).ToString("R", CultureInfo.InvariantCulture);
                d[h.Name] = d.TryGetValue(h.Name, out var was) ? was + " | " + v : v;
            }
            return d;
        }

        // ---------------- the load ----------------
        public Sheet Data; public string From = ""; public int Written { get; private set; } readonly List<Action> undo = new List<Action>();
        static string Arg(string name) { var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, name); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        public static bool SwitchedOff => Array.IndexOf(Environment.GetCommandLineArgs(), "-sheetOff") >= 0; // gates: the game without the file
        public static void Begin(CrashWatchRig r)
        {
            if (I || SwitchedOff) return; I = r.gameObject.AddComponent<CrashWatchSheet>(); I.r = r; I.Load(); I.LoadMine();
        }
        CrashWatchRig r; public readonly List<string> FileFaults = new List<string>(); public bool LastGood { get; private set; } public string NoLast = ""; // the file was refused: why; the last good one is in use, or why not
        void Load()
        {
            From = Arg("-sheetFile") ?? Path.Combine(Application.streamingAssetsPath, FileName);
            if (!File.Exists(From)) { Data = new Sheet { Refused = true }; Data.Faults.Add("no file at " + From); }
            else try { Data = Parse(File.ReadAllText(From)); } catch (Exception e) { Data = new Sheet { Refused = true }; Data.Faults.Add("the file cannot be read: " + e.Message); }
            string last = Arg("-sheetLast"), keep = last ?? Path.Combine(Application.persistentDataPath, "Balance", "numbers_last_good.csv");
            if (Data.Refused)
            {
                FileFaults.AddRange(Data.Faults); Debug.LogError($"SHEET REFUSED: {From}. {string.Join("; ", FileFaults)}"); Sheet old = null; string why = "there is none on this PC yet";
                try { if (File.Exists(keep)) { old = Parse(File.ReadAllText(keep)); if (old.Refused) why = "it does not fit this game any more: " + string.Join("; ", old.Faults); } } catch (Exception e) { old = null; why = "it cannot be read: " + e.Message; }
                if (old != null && !old.Refused) { Data = old; LastGood = true; Debug.LogWarning($"SHEET the last good file is used instead, of {Data.Date}: {keep}"); } else { NoLast = why; Debug.LogWarning($"SHEET no last good file ({why}): the game keeps its own numbers"); return; }
            }
            else if (last != null || Arg("-sheetFile") == null) try { Directory.CreateDirectory(Path.GetDirectoryName(keep)); File.Copy(From, keep, true); } catch (Exception e) { Debug.LogWarning("SHEET the last good file could not be kept: " + e.Message); }
            foreach (var u in Data.Unknown) Debug.LogWarning($"SHEET a name the game does not know: {u}");
            foreach (var u in Data.NotInSheet) Debug.LogWarning($"SHEET not in the sheet, the game keeps its own: {u}");
            RaidClock.OnMade += Apply; RaidClock.OnPlain += Apply; SwarmBreaker.OnMade += Apply; hooked = true;
            var done = new HashSet<Type>(); foreach (var h in homes) if (done.Add(h.On)) foreach (var o in Live(h.On)) Write(o, true);
            Debug.Log($"SHEET {Data.Date} loaded: {Data.Numbers.Count} numbers, {Written} of them written (the others were the file's already); {(LastGood ? keep : From)}");
        }
        bool hooked;
        void Write(object o, bool keepUndo)
        {
            if (o == null || Data == null || Data.Refused) return; var t = o.GetType();
            foreach (var h in homes)
            {
                if (h.On != t || h.Set == null || !Data.Numbers.TryGetValue(h.Name, out var row)) continue; float was = h.Get(o); if (was == row.Value) continue;
                h.Set(o, row.Value); if (h.Get(o) == was) { Debug.Log($"SHEET {h.Name}: not written, the game holds its own {was.ToString(CultureInfo.InvariantCulture)} (a gate set it); the file says {row.Text}"); continue; } Written++; var hh = h; if (keepUndo && !float.IsNaN(was) && t != typeof(CrashWatchSettings)) undo.Add(() => hh.Set(o, was));
                Debug.Log($"SHEET {h.Name}: {was.ToString(CultureInfo.InvariantCulture)} -> {row.Text}");
            }
        }
        // a thing made later: its numbers, before it is used
        void Apply(object o) { Write(o, false); WriteMine(o); late.Add((o, Time.time + 1f)); }
        public static void Made(object o) { if (I) I.Apply(o); }
        // read once more a second from now (the raid has begun: SwarmLife holds the raid's bite now, not the patrol's); writes nothing
        public static void Again(object o) { if (I && I.Data != null && !I.Data.Refused) { I.late.Add((o, Time.time + 1f)); I.AgainN++; } } public int AgainN { get; private set; }
        // the settings a new one would have (for the check rows)
        T New<T>() where T : new() { var o = new T(); Write(o, false); return o; }
        void OnDestroy()
        {
            if (hooked) { RaidClock.OnMade -= Apply; RaidClock.OnPlain -= Apply; SwarmBreaker.OnMade -= Apply; hooked = false; }
            for (int i = undo.Count - 1; i >= 0; i--) undo[i](); undo.Clear(); if (I == this) I = null;
        }

        // ---------------- MY-SWITCHES: the director's own switches ----------------
        // GrandEngine/my-switches.csv, on his PC only (git ignores it; his fetch, checkout -f, leaves it alone). Read after numbers.csv, every start
        // of the crash world (not with -sheetOff). A row: name,value (the sheet's five cells are taken too; the rest is not read). 1, on, yes or true
        // turns a switch on; 0, off, no or false off. A name that is not in Switches, or a value that is none of those, is refused with one log line
        // and the start goes on. No file: every switch at its default. The list below is the only list (reports/gate/SWITCHES.md must name the same).
        public const string MineFile = "my-switches.csv";
        static readonly List<Home> switches = new List<Home>();
        sealed class StaticSwitch { public static readonly StaticSwitch One = new StaticSwitch(); }
        static void SwStatic(string name, Func<bool> get, Action<bool> set) => Sw<StaticSwitch>(name, _ => get(), (_, v) => set(v));
        static void Sw<T>(string name, Func<T, bool> get, Action<T, bool> set) => switches.Add(new Home { Name = name, On = typeof(T), Get = o => get((T)o) ? 1f : 0f, Set = (o, v) => set((T)o, v > 0.5f) });
        static void MySwitches()
        {
            SwStatic("cam.tight", () => GE.Survival.Core.FollowCamera.TightOn, v => GE.Survival.Core.FollowCamera.TightOn = v); // CAM-TIGHT-1, off: his camera as before it
            SwStatic("fire.roof", () => WoodFireRig.RoofOn, v => WoodFireRig.RoofOn = v); // ROOF-1, off: snow falls under roofs as before
            SwStatic("fire.words", () => WoodFireRig.FireWordsOn, v => WoodFireRig.FireWordsOn = v); // FIRE-WORDS-1, off: no fire words (F12)
            SwStatic("craft.slice", () => CraftSlice.SwitchOn, v => CraftSlice.SwitchOn = v); // CRAFT-SLICE-1, off: the old bench (ghost by cloth, F on it)
            SwStatic("fire.log_turn", () => WoodBodies.LogTurnOn, v => WoodBodies.LogTurnOn = v); // LOG-SIDE-1, off: a log's body laid from straight up, as before
            Sw<WoodFireSettings>("fire.cold_wood_sleeps", s => s.coldWoodSleeps, (s, v) => s.coldWoodSleeps = v); // LAG-MEND-A, on by the home Lead's ruling of 29 Dec
        }
        public static IEnumerable<string> Switches { get { foreach (var h in switches) yield return h.Name; } }
        public readonly Dictionary<string, float> Mine = new Dictionary<string, float>(); public readonly List<string> MineRefused = new List<string>(); public string MineFrom = "";
        // the rows of the file: what is taken (name -> 1 or 0), and one line for each row refused; allowed: the switch names
        public static Dictionary<string, float> ParseMine(string text, ICollection<string> allowed, List<string> refused)
        {
            var got = new Dictionary<string, float>(); var lines = text.TrimStart('\uFEFF').Replace("\r", "").Split('\n');
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim().TrimStart('\uFEFF'); if (line.Length == 0 || line.StartsWith("#", StringComparison.Ordinal) || line.StartsWith("name,", StringComparison.Ordinal)) continue;
                var c = line.Split(','); string n = c[0].Trim(), v = c.Length > 1 ? c[1].Trim().ToLowerInvariant() : "";
                if (!allowed.Contains(n)) { refused.Add($"line {i + 1} \"{line}\": {n} is not a switch"); continue; }
                if (v == "1" || v == "on" || v == "yes" || v == "true") got[n] = 1f;
                else if (v == "0" || v == "off" || v == "no" || v == "false") got[n] = 0f;
                else refused.Add($"line {i + 1} \"{line}\": {(v.Length == 0 ? "no value" : v)} is not 1 or 0");
            }
            return got;
        }
        static string MinePath() { string f = Arg("-mySwitches") ?? Path.Combine(Path.GetDirectoryName(Application.dataPath), MineFile); return !File.Exists(f) && File.Exists(f + ".txt") ? f + ".txt" : f; } // Notepad may add .txt
        // the switches on a static (SwStatic) are read once as Play starts, before the scene loads: what they change is made before the crash world
        // reads the file (the crash's land cut is made with the land), and they hold through restarts. Only rows in the file change them; Play's end puts back what was.
        static readonly List<Action> earlyUndo = new List<Action>(); static bool earlyHooked;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void EarlyStatics()
        {
            EarlyUndo(); if (SwitchedOff) return; string f = MinePath(); if (!File.Exists(f)) return;
            Dictionary<string, float> rows; try { rows = ParseMine(File.ReadAllText(f), new HashSet<string>(Switches), new List<string>()); } catch (Exception) { return; } // the refused lines are said at the crash world's start
            foreach (var h in switches)
            {
                if (h.On != typeof(StaticSwitch) || !rows.TryGetValue(h.Name, out var v)) continue; float was = h.Get(StaticSwitch.One);
                if (was == v) { Debug.Log($"MY-SWITCHES {h.Name}: already {(v > 0.5f ? "on" : "off")} (before the scene)"); continue; }
                h.Set(StaticSwitch.One, v); var hh = h; earlyUndo.Add(() => hh.Set(StaticSwitch.One, was)); Debug.Log($"MY-SWITCHES {h.Name}: {(was > 0.5f ? "on" : "off")} -> {(v > 0.5f ? "on" : "off")} (before the scene)");
            }
            if (!earlyHooked) { Application.quitting += EarlyUndo; earlyHooked = true; }
        }
        static void EarlyUndo() { for (int i = earlyUndo.Count - 1; i >= 0; i--) earlyUndo[i](); earlyUndo.Clear(); }
        void LoadMine()
        {
            MineFrom = MinePath();
            if (!File.Exists(MineFrom)) { Debug.Log($"MY-SWITCHES none ({MineFrom} is not there): every switch at its default"); return; }
            var allowed = new HashSet<string>(Switches);
            try { foreach (var kv in ParseMine(File.ReadAllText(MineFrom), allowed, MineRefused)) Mine[kv.Key] = kv.Value; }
            catch (Exception e) { MineRefused.Add("the file cannot be read: " + e.Message); }
            foreach (var why in MineRefused) Debug.LogWarning($"MY-SWITCHES refused: {why}");
            var done = new HashSet<Type>(); foreach (var h in switches) if (Mine.ContainsKey(h.Name) && done.Add(h.On)) foreach (var o in Live(h.On)) WriteMine(o);
            Debug.Log($"MY-SWITCHES {MineFrom}: {Mine.Count} taken, {MineRefused.Count} refused");
        }
        void WriteMine(object o)
        {
            if (o == null || Mine.Count == 0) return; var t = o.GetType();
            foreach (var h in switches)
            {
                if (h.On != t || !Mine.TryGetValue(h.Name, out var v)) continue; float was = h.Get(o); if (was == v) { Debug.Log($"MY-SWITCHES {h.Name}: already {(v > 0.5f ? "on" : "off")}"); continue; }
                h.Set(o, v); var hh = h; undo.Add(() => hh.Set(o, was)); Debug.Log($"MY-SWITCHES {h.Name}: {(was > 0.5f ? "on" : "off")} -> {(v > 0.5f ? "on" : "off")}");
            }
        }

        // ---------------- reading back, one second in ----------------
        readonly List<(object o, float at)> late = new List<(object, float)>(); bool readBack; float t0 = -1f;
        public readonly SortedDictionary<string, string> Off = new SortedDictionary<string, string>();   // a number that is not the file's where the game uses it
        public readonly SortedDictionary<string, float> ReadAs = new SortedDictionary<string, float>();  // every number read back
        public bool ReadDone => readBack;
        void ReadOne(object o)
        {
            if (o == null || (o is UnityEngine.Object u && !u)) return; var t = o.GetType();
            foreach (var h in homes)
            {
                if (h.On != t || !Data.Numbers.TryGetValue(h.Name, out var row)) continue; float v = h.Get(o); if (!ReadAs.ContainsKey(h.Name) || v != row.Value) ReadAs[h.Name] = v;
                if (v == row.Value || (h.Name == "crash.case_magazines" && float.IsNaN(v) && Cases((CrashWatchSettings)o) == 0f)) continue;
                if (!Off.ContainsKey(h.Name)) Debug.LogWarning($"SHEET {h.Name}: the file says {row.Text}, the game uses {v.ToString(CultureInfo.InvariantCulture)} ({t.Name})"); Off[h.Name] = $"file {row.Text}, game {v.ToString("0.###", CultureInfo.InvariantCulture)}";
            }
        }
        void Update()
        {
            if (Data == null || Data.Refused) return; if (t0 < 0f) t0 = Time.time;
            if (!readBack && Time.time - t0 >= 1f)
            {
                readBack = true; var done = new HashSet<Type>(); foreach (var h in homes) if (done.Add(h.On)) foreach (var o in Live(h.On)) ReadOne(o);
                StartCoroutine(Checks());
            }
            for (int i = late.Count - 1; i >= 0; i--) if (Time.time >= late[i].at) { var o = late[i].o; late.RemoveAt(i); ReadOne(o); }
        }
        // the numbers whose home is not made yet (a charger, the raid clock)
        public List<string> Waiting() { var l = new List<string>(); foreach (var n in names) if (!ReadAs.ContainsKey(n)) l.Add(n); return l; }

        // ---------------- the check rows ----------------
        public readonly SortedDictionary<string, float> Results = new SortedDictionary<string, float>(); public readonly SortedDictionary<string, string> Wrong = new SortedDictionary<string, string>(); public bool ChecksDone { get; private set; }
        void Res(string name, float v)
        {
            name = "check." + name; Results[name] = v; Debug.Log($"SHEET {name},{v.ToString("0.###", CultureInfo.InvariantCulture)}");
            if (!Data.Checks.TryGetValue(name, out var row) || (v >= row.Lo && v <= row.Hi)) return;
            Wrong[name] = $"sheet {row.Text}, game {v.ToString("0.###", CultureInfo.InvariantCulture)} {row.Unit}"; Debug.LogWarning($"SHEET {name}: the sheet says {row.Text}, the game gives {v.ToString("0.###", CultureInfo.InvariantCulture)} (allowed {row.Lo} to {row.Hi})");
        }
        static T First<T>() where T : class { foreach (var o in Live(typeof(T))) return (T)o; return null; }
        System.Collections.IEnumerator Checks()
        {
            var S = r.S; var clock = First<DayClockSettings>(); var ns = First<NightSettings>(); var cold = First<ColdSettings>(); var camp = First<CampSettings>(); var felt = First<FeltSettings>(); var fire = First<WoodFireSettings>(); var move = First<MoveSettings>();
            { foreach (var b in FindObjectsByType<ColdBody>(FindObjectsSortMode.None)) cold = b.Cold; } // the one he freezes by
            if (clock != null && ns != null && camp != null && felt != null && cold != null)
            {
                float day = NightScene.AreaAirC(ns.mild, clock, CrashWatchRig.HourToT(clock, 12f), out _) + camp.frozen.coldShiftC, night = NightScene.AreaAirC(ns.mild, clock, DayClock.CycleS(clock) - DayClock.TurnS(clock), out _) + camp.frozen.coldShiftC;
                Res("day_air_c", day); Res("night_air_c", night);
                float fd = Felt.At(felt, day, ns.mild.windMs, 0f, 0f, 0f, 0f).FeltC, fn = Felt.At(felt, night, WindOut(ns), 0f, 0f, 0f, 0f).FeltC; Res("day_felt_c", fd); Res("night_felt_c", fn);
                Res("night_hull_felt_c", Felt.At(felt, night, WindOut(ns), 0f, 1f, 0f, 0f).FeltC + camp.frozen.clothesC);
                float rn = Cold.ZeroRate(cold, fn); Res("day_empty_s", -100f / Cold.ZeroRate(cold, fd)); Res("night_empty_s", -100f / rn); Res("night_death_s", -100f / rn - 100f / Cold.HealthRate(cold, 0f, rn));
            }
            if (fire != null) Res("warm_edge_10kw_m", WoodFire.WarmEdgeM(fire, 10f));
            if (move != null)
            {
                float w = move.player.walkSpeed * move.climb.walkSpeedMul; Res("walk_ms", w); Res("run_ms", move.player.sprintSpeed * move.climb.walkSpeedMul);
                Res("swarm_fast_ms", w * (SwarmRig.I ? SwarmRig.I.settings : new SwarmSettings { walkShare = new Vector2(Val("swarm.speed_low"), Val("swarm.speed_high")) }).walkShare.y);
            }
            var rc = RaidClock.I ? RaidClock.I.settings : New<RaidClockSettings>(); { float n = 0f; int k = Mathf.Min(rc.atS.Length, rc.machines.Length); for (int i = 0; i < k; i++) n += Mathf.RoundToInt(rc.machines[i] * rc.size); Res("raid_total", n); Res("raid_last_s", rc.atS[k - 1]); }
            { var st = New<SleeperSettings>(); CrashWatchSleepers.Numbers(st, S); Res("thaw_25c_s", 1f / SwarmSleeper.ThawRate(st, 25f)); }
            float dmg = Val("rifle.damage"); { var g = First<LoopGun>(); if (g) dmg = g.rifleDamage; }
            { float raid = Hits(S.raidHp, h => SwarmRig.HpAfter(h, dmg, false)), pat = Hits(S.patrolHp, h => SwarmRig.HpAfter(h, dmg, false)); Res("hits_small", raid); if (pat != raid) { Wrong["check.hits_small"] = $"raid {raid:0}, patrol {pat:0}: one machine must take the same"; Debug.LogWarning("SHEET check.hits_small: " + Wrong["check.hits_small"]); } }
            { var b = New<BreakerSettings>(); Res("charger_hits_open", Hits(b.hp, h => h - SwarmBreaker.Takes(b, dmg, true))); }
            yield return null;
            if (fire != null && ns != null)
            {
                float still = 0f, hull = 0f; yield return LogFlame(fire, camp ? camp.wind.eatPerMs : fire.windEatPerMs, 0f, 0f, v => still = v); Res("log_flame_still_min", still);
                yield return LogFlame(fire, camp ? camp.wind.eatPerMs : fire.windEatPerMs, WindOut(ns), 1f, v => hull = v); Res("log_flame_hull_min", hull); FlameDone = true;
            }
            while (startRounds < 0) yield return null; // once he has the rifle
            Res("rounds_start", startRounds);
            { int mags = startMags; foreach (var f in S.finds) if (IsCase(f)) mags = Mathf.Min(Mathf.Max(1, S.spareMagsMax), mags + Mags(f.holds)); Res("rounds_crash", startRounds + (mags - startMags) * magSize); }
            ChecksDone = true; Debug.Log($"SHEET checks done: {Results.Count} worked out, {Wrong.Count} not as the sheet says");
        }
        float Val(string n) => Data.Numbers.TryGetValue(n, out var row) ? row.Value : float.NaN;
        static float Hits(float hp, Func<float, float> hit) { hp = Mathf.Max(1f, hp); int n = 0; while (hp > 0f && n < 9999) { float was = hp; hp = hit(hp); n++; if (hp >= was) return float.PositiveInfinity; } return n; }
        int startRounds = -1, startMags, magSize;
        // as he gets the rifle (in his hands at the start, or picked up in the hull): what is in it and the spares that came with it, not what a case gave him before
        public static void RifleGiven(LoopGun g, int spares) { if (I) { I.magSize = g.Frames[3].MagSize; I.startMags = spares; I.startRounds = g.Frames[3].Mag + spares * I.magSize; } }
        // bare flat ground with one shelter everywhere: the fire takes the wind off its wood by its own rule (SYS-SHEET-2)
        sealed class FlatGround : IWoodSnow { public float Shelter; public float SurfaceAt(Vector2 xz) => 0f; public float Melt(Vector2 xz, float radius, float metres) => 0f; public float ShelterAt(Vector2 xz) => Shelter; }
        // one log lit whole among four that are held burning as at their start (a steady fire: the game burns a log at its full speed only when the others give it twice the heat that keeps it alight; two neighbours are too few, a log between two lasts 61 min, not 57), in the fire's own steps, until its flame ends; some steps a frame
        System.Collections.IEnumerator LogFlame(WoodFireSettings live, float eat, float windMs, float shelter, Action<float> done)
        {
            var set = JsonUtility.FromJson<WoodFireSettings>(JsonUtility.ToJson(live)); set.windEatPerMs = eat; var W = new WoodFire(set) { Snow = new FlatGround { Shelter = shelter } }; float cm = 11f, len = 0.45f; foreach (var k in WoodFire.Kinds) if (k.kind == "log") { cm = k.cm; len = k.len; }
            WoodPiece Lay(float z, float up = 0f) { var p = W.MakeOf("log", cm, len, 0f, new Vector3(-len * 0.5f, cm / 200f + up, z), new Vector3(len * 0.5f, cm / 200f + up, z)); for (int i = 0; i < p.S.Length; i++) { var s = p.S[i]; s.S = SegState.Burning; s.Heat = 1f; s.Charred = true; p.S[i] = s; } W.Pieces.Add(p); return p; }
            float gap = cm / 100f + 0.005f; var log = Lay(0f); var beds = new[] { Lay(-gap), Lay(gap), Lay(-gap * 0.5f, gap * 0.87f), Lay(gap * 0.5f, gap * 0.87f) }; var full = beds[0].S[0];
            float t = 0f; const float dt = WoodFireRig.StepS; int n = 0;
            while (t < 6f * 3600f)
            {
                W.Step(dt, new Vector2(1f, 0f), windMs); t += dt; // the wind runs along the logs: neither neighbour is upwind
                foreach (var b in beds) for (int i = 0; i < b.S.Length; i++) { var s = b.S[i]; s.S = SegState.Burning; s.Heat = 1f; s.Kg = full.Kg0; b.S[i] = s; }
                bool flame = false; foreach (var s in log.S) flame |= s.S == SegState.Burning; if (!flame) break;
                if (++n % 400 == 0) yield return null;
            }
            LogLine += $"wind {windMs:0.##} m/s, shelter {shelter:0.##}: {t / 60f:0.00} min, neighbours give {log.S[0].QOther:0.00} kW (full speed needs {2f * W.KeepNeed(cm):0.00}); "; done(t / 60f);
        }
        public string LogLine = "";

        // ---------------- the test panel (F12) ----------------
        // F12 is the one switch of the test lines (the HUD's OldHud.ShowTests)
        public bool Open => GE.Survival.Core.OldHud.ShowTests; GUIStyle st; string text = ""; float textT = -9f;
        public string Text()
        {
            var b = new System.Text.StringBuilder(); b.Append("balance sheet ").Append(Data.Date).Append("   (F12)\n");
            if (FileFaults.Count > 0) { b.Append("THE FILE IS REFUSED: ").Append(LastGood ? "the last good one is in use, of " + Data.Date : "the game keeps its own numbers (no last good file: " + NoLast + ")").Append('\n'); Some(b, FileFaults); } if (Data.Refused) return b.ToString();
            b.Append($"{Data.Numbers.Count} numbers loaded, {ReadAs.Count - Off.Count} read back right"); int w = Waiting().Count; if (w > 0) b.Append($", {w} wait for their machine"); b.Append('\n');
            if (Off.Count > 0) { b.Append("NOT the file's number in the game:\n"); Some(b, Pairs(Off)); }
            if (Data.Unknown.Count > 0) { b.Append("names the game does not know:\n"); Some(b, Data.Unknown); }
            if (Data.NotInSheet.Count > 0) { b.Append("not in the sheet:\n"); Some(b, Data.NotInSheet); }
            b.Append($"{Results.Count} of {checkNames.Count} results worked out, {Results.Count - Wrong.Count} as the sheet says\n"); if (Wrong.Count > 0) { b.Append("NOT as the sheet says:\n"); Some(b, Pairs(Wrong)); }
            return b.ToString();
        }
        static List<string> Pairs(SortedDictionary<string, string> d) { var l = new List<string>(); foreach (var k in d) l.Add(k.Key + ": " + k.Value); return l; }
        static void Some(System.Text.StringBuilder b, List<string> l) { for (int i = 0; i < l.Count && i < 8; i++) b.Append("   ").Append(l[i]).Append('\n'); if (l.Count > 8) b.Append($"   and {l.Count - 8} more, in the log\n"); }
        // SHEET-PROOF-1 (Lead 12-27): a missing or broken file is LOUD: a red band across the screen for the whole play, F12 or not. Empty = the file is in use
        public bool WarningOn => isActiveAndEnabled && Data != null && FileFaults.Count > 0; string warning = ""; public int WarningDrawn { get; private set; } GUIStyle big, small;
        /// <summary>The words of the band; empty = no band. OnGUI draws exactly this, so a gate can read it where nothing is drawn (-batchmode)</summary>
        public string Warning => !WarningOn ? "" : warning.Length > 0 ? warning : warning = (File.Exists(From) ? $"{Path.GetFileName(From)} is broken: {FileFaults[0]}{(FileFaults.Count > 1 ? $", and {FileFaults.Count - 1} more" : "")}" : $"{Path.GetFileName(From)} is missing") + "\n" + (LastGood ? $"The game is running on the last good file, of {Data.Date}. New changes are NOT in." : "There is no last good file. The game is running on the numbers built into it.");
        void DrawWarning()
        {
            float k = Screen.height / 1080f; if (big == null) { big = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontStyle = FontStyle.Bold, wordWrap = false, normal = { textColor = Color.white } }; small = new GUIStyle(big) { fontStyle = FontStyle.Normal, wordWrap = true }; }
            big.fontSize = Mathf.RoundToInt(34f * k); small.fontSize = Mathf.RoundToInt(22f * k); float y = 140f * k;
            GUI.color = new Color(0.62f, 0.05f, 0.04f, 0.92f); GUI.DrawTexture(new Rect(0f, y, Screen.width, 128f * k), Texture2D.whiteTexture); GUI.color = Color.white;
            GUI.Label(new Rect(0f, y + 6f * k, Screen.width, 44f * k), "BALANCE FILE NOT IN USE", big); GUI.Label(new Rect(Screen.width * 0.08f, y + 50f * k, Screen.width * 0.84f, 72f * k), Warning, small); WarningDrawn++;
        }
        void OnGUI()
        {
            if (Data == null || Event.current.type != EventType.Repaint) return; if (WarningOn) DrawWarning(); if (!Open) return; if (st == null) st = new GUIStyle(GUI.skin.label) { fontSize = 15, wordWrap = false, normal = { textColor = Color.white } };
            if (Time.unscaledTime - textT > 0.5f) { textT = Time.unscaledTime; text = Text(); }
            var size = st.CalcSize(new GUIContent(text)); var box = new Rect(10f, (FileFaults.Count > 0 ? 176f + 128f * Screen.height / 1080f : 176f), size.x + 20f, size.y + 12f); GUI.color = new Color(0f, 0f, 0f, 0.7f); GUI.DrawTexture(box, Texture2D.whiteTexture); GUI.color = Color.white;
            GUI.Label(new Rect(20f, (FileFaults.Count > 0 ? 182f + 128f * Screen.height / 1080f : 182f), size.x + 4f, size.y + 4f), text, st);
        }
    }
}
