using System.Collections.Generic;
using UnityEngine;
using GE.Survival.Core;
using static GE.Survival.Core.SheetRows;
using static UnityEngine.Object;

[assembly: GE.Survival.Core.SheetRowsFrom(typeof(GE.Survival.Swarm.SwarmSheetRows))]

namespace GE.Survival.Swarm
{
    // SHEET-READER-1: this area's rows of the balance sheet (numbers.csv) and its my-switches, moved here unchanged from CrashWatchSheet.
    // A new row: one H<Settings>("area.name", get, set) line below (and the row in numbers.csv); a new kind of thing: one Where<Kind>(...) line saying where it lives now. Who may edit this file: the folder's owner in OWNERS.md (a merge may, as OWNERS.md says).
    static class SwarmSheetRows
    {
        static void Rows()
        {
            Where<SwarmLife>(SwarmLifeLive);
            Where<SwarmRig>(SwarmRigLive);
            Where<RaidClockSettings>(RaidClockSettingsLive);
            Where<BreakerSettings>(BreakerSettingsLive);
            H<SwarmLife>("swarm.bite_wind_s", l => l.settings.biteWindS, (l, v) => l.settings.biteWindS = v);
            H<SwarmRig>("swarm.speed_low", r => r.settings.walkShare.x, (r, v) => r.settings.walkShare.x = v);
            H<SwarmRig>("swarm.speed_high", r => r.settings.walkShare.y, (r, v) => r.settings.walkShare.y = v);
            H<SwarmRig>("enemy.snow_slow_share", r => r.settings.snowSlowShare, (r, v) => r.settings.snowSlowShare = v); // ENEMY-GROUND-1
            H<SwarmRig>("enemy.slope_slow_share", r => r.settings.slopeSlowShare, (r, v) => r.settings.slopeSlowShare = v); // ENEMY-GROUND-1
            H<SwarmRig>("enemy.sink_share", r => r.settings.sinkShare, (r, v) => r.settings.sinkShare = v); // ENEMY-GROUND-1
            H<SwarmRig>("enemy.snow_cost_share", r => r.settings.snowCostShare, (r, v) => r.settings.snowCostShare = v); // ENEMY-GROUND-1
            H<BreakerSettings>("enemy.charger_snow_share", s => s.snowShare, (s, v) => s.snowShare = v); // ENEMY-GROUND-1 step B
            H<BreakerSettings>("enemy.charger_slope_share", s => s.slopeShare, (s, v) => s.slopeShare = v); // ENEMY-GROUND-1 step B
            H<BreakerSettings>("enemy.charger_pack_share", s => s.packShare, (s, v) => s.packShare = v); // ENEMY-GROUND-1: only with enemy.packs_snow on
            Sw<SwarmRig>("enemy.packs_snow", r => r.settings.packsSnow, (r, v) => r.settings.packsSnow = v);
            H<BreakerSettings>("enemy.charger_wade_m", s => s.waterCloseM, (s, v) => s.waterCloseM = v); // ENEMY-GROUND-1: only with enemy.water_closes on
            Sw<SwarmRig>("enemy.slope_every_frame", r => r.settings.slopeEveryFrame, (r, v) => r.settings.slopeEveryFrame = v);
            Sw<SwarmRig>("enemy.slope_stretch", r => r.settings.slopeStretch, (r, v) => r.settings.slopeStretch = v);
            Sw<SwarmRig>("enemy.steady_way", r => r.settings.steadyWay, (r, v) => r.settings.steadyWay = v); // SWARM-FLIP-1
            SwStatic("roller.on", () => SwarmRig.RollerOn, v => SwarmRig.RollerOn = v); // ROLLER-1, off: the small machines as before
            // SWARM-CLIMB-1 step 1
            Sw<SwarmRig>("enemy.climb_high", r => r.settings.climbHigh, (r, v) => r.settings.climbHigh = v);
            H<SwarmRig>("enemy.climb_share", r => r.settings.climbShare, (r, v) => r.settings.climbShare = v);
            H<SwarmRig>("enemy.climb_speed_ms", r => r.settings.climbSpeedMs, (r, v) => r.settings.climbSpeedMs = v);
            H<SwarmRig>("enemy.climb_down_speed_ms", r => r.settings.climbDownMs, (r, v) => r.settings.climbDownMs = v);
            H<SwarmRig>("enemy.climb_lip_m", r => r.settings.climbLipM, (r, v) => r.settings.climbLipM = v);
            H<SwarmRig>("enemy.climb_max_m", r => r.settings.climbMaxM, (r, v) => r.settings.climbMaxM = v);
            H<SwarmRig>("enemy.map_read_ms", r => r.settings.siteReadMs, (r, v) => r.settings.siteReadMs = v); // MAP-READ-1
            Sw<SwarmRig>("enemy.trail_reread", r => r.settings.trailReread, (r, v) => r.settings.trailReread = v);
            Sw<SwarmRig>("enemy.water_closes", r => r.settings.waterCloses, (r, v) => { if (r.settings.waterCloses == v) return; r.settings.waterCloses = v; r.ReadGround(); }); // the map is read again
            SwStatic("enemy.ice_blue_glow", () => SwarmGlow.IceBlue, v => SwarmGlow.IceBlue = v); // ICE-BLUE, off: the orange glows as before
            H<SwarmRig>("enemy.glow_ring_share", _ => SwarmGlow.RingShare, (_, v) => SwarmGlow.RingShare = v); // ICE-BLUE ring: these four only with enemy.ice_blue_glow on
            H<SwarmRig>("enemy.glow_size", _ => SwarmGlow.GlowSize, (_, v) => SwarmGlow.GlowSize = v);
            H<SwarmRig>("enemy.glow_strength", _ => SwarmGlow.GlowStrength, (_, v) => SwarmGlow.GlowStrength = v);
            H<SwarmRig>("enemy.glow_ring_bright", _ => SwarmGlow.RingBright, (_, v) => SwarmGlow.RingBright = v);
            H<BreakerSettings>("charger.health", s => s.hp, (s, v) => s.hp = v);
            H<BreakerSettings>("charger.shell_share", s => s.armourX, (s, v) => s.armourX = v);
            H<BreakerSettings>("charger.hit", s => s.hurt, (s, v) => s.hurt = v);
            H<BreakerSettings>("charger.wind_s", s => s.windS, (s, v) => s.windS = v);
            H<BreakerSettings>("charger.speed", s => s.chargeMs, (s, v) => s.chargeMs = v);
            H<RaidClockSettings>("raid.most_alive", s => s.maxAlive, (s, v) => s.maxAlive = R(v));
            H<SwarmRig>("raid.roller_part", _ => SwarmRig.RaidPart, (_, v) => SwarmRig.RaidPart = v); // ROLLER-1: only with roller.on
            H<RaidClockSettings>("raid.charger_wave", s => s.breakerWave, (s, v) => s.breakerWave = R(v));
            H<SleeperSettings>("raid.group", s => s.groupMax, (s, v) => s.groupMax = R(v));
            H<SleeperSettings>("raid.sides", s => s.sidesMax, (s, v) => s.sidesMax = R(v));
            H<SleeperSettings>("raid.spawn_near_m", s => s.spawnM.x, (s, v) => s.spawnM.x = v);
            H<SleeperSettings>("raid.spawn_far_m", s => s.spawnM.y, (s, v) => s.spawnM.y = v);
            H<SleeperSettings>("sleeper.heat_none_c", s => s.stallC, (s, v) => s.stallC = v);
            SwStatic("harm.materials", () => GE.Survival.Items.Harm.On, v => GE.Survival.Items.Harm.On = v); // HARM-1, off: every hit as before; on: the target takes its material's share (all 1 today)
            H<SleeperSettings>("core.blast_kill_m", s => s.blastKillM, (s, v) => s.blastKillM = v); // HARM-1: the core blast's rings, today's numbers (no damage number: inside, a machine dies)
            H<SleeperSettings>("core.blast_throw_m", s => s.blastPushM, (s, v) => s.blastPushM = v);
            H<SleeperSettings>("core.blast_throw_dist_m", s => s.blastThrowM, (s, v) => s.blastThrowM = v);
            H<SleeperSettings>("core.blast_down_s", s => s.blastDownS, (s, v) => s.blastDownS = v);
            H<SleeperSettings>("sleeper.heat_full_c", s => s.fullC, (s, v) => s.fullC = v);
            H<SleeperSettings>("sleeper.take_s", s => s.takeHoldS, (s, v) => s.takeHoldS = v);
            H<SwarmRig>("enemy.glow_near_m", _ => SwarmGlow.NearM, (_, v) => SwarmGlow.NearM = v);
            H<SwarmRig>("enemy.glow_near_size", _ => SwarmGlow.NearSize, (_, v) => SwarmGlow.NearSize = v);
            H<SwarmRig>("enemy.glow_near_bright", _ => SwarmGlow.NearBright, (_, v) => SwarmGlow.NearBright = v);
            H<SleeperSettings>("sleeper.carried_core_warm", s => s.carriedCoreWarm, (s, v) => s.carriedCoreWarm = v); // ICE-BLUE: only with enemy.ice_blue_glow on
            H<SleeperSettings>("sleeper.carried_glow_m", s => s.carriedGlowM, (s, v) => s.carriedGlowM = v); // these two only with enemy.ice_blue_glow on
            H<SleeperSettings>("sleeper.carried_glow_strength", s => s.carriedGlowStrength, (s, v) => s.carriedGlowStrength = v);
            for (int w = 0; w < 9; w++)
            {
                int i = w; H<RaidClockSettings>($"raid.wave{i + 1}_at_s", s => i < s.atS.Length ? s.atS[i] : float.NaN, (s, v) => { if (i < s.atS.Length) s.atS[i] = v; });
                H<RaidClockSettings>($"raid.wave{i + 1}_machines", s => i < s.machines.Length ? s.machines[i] : float.NaN, (s, v) => { if (i < s.machines.Length) s.machines[i] = R(v); });
            }
        }
        static IEnumerable<SwarmLife> SwarmLifeLive() { foreach (var l in FindObjectsByType<SwarmLife>(FindObjectsSortMode.None)) yield return l; yield break; }
        static IEnumerable<SwarmRig> SwarmRigLive() { if (SwarmRig.I) yield return SwarmRig.I; yield break; }
        static IEnumerable<RaidClockSettings> RaidClockSettingsLive() { if (RaidClock.I) yield return RaidClock.I.settings; yield break; }
        static IEnumerable<BreakerSettings> BreakerSettingsLive() { foreach (var b in SwarmBreaker.All) if (b) yield return b.settings; yield break; }
    }
}
