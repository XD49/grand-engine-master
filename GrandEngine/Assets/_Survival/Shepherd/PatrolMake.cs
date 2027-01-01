using System.Collections.Generic;
using GE.Survival.Core;
using static GE.Survival.Core.SheetRows;

[assembly: SheetRowsFrom(typeof(GE.Survival.Shepherd.ShepherdSheetRows))]

namespace GE.Survival.Shepherd
{
    // PATROL-MAKE-1 (the director 1 Jan 2027): the Shepherd's patrol as rules only. Nothing in this folder draws, moves a body or reads a scene:
    // the game tells it who stands where and what was hit, and it answers who wakes, who piles and where. So it is tested without Unity.
    // Co-op: all state here is the WORLD's (one Shepherd, its rollers, its wall, its shells). Players come in by their id; a hit names who shot.
    // Nobody reads the switch yet: the hooks in the patrol and the swarm come after joint-17. Until then on and off are both today.
    public static class PatrolMake
    {
        /// <summary>patrol.make, OFF: today's patrol</summary>
        public static bool On;
    }

    /// <summary>Every single number of the Shepherd, its shells, the pile and the guard wall: rows of numbers.csv, all stand-ins for the director
    /// to tune. What goes with a tier is in Tables/shepherd_tiers.csv; health and parts in enemies.csv and enemy_parts.csv</summary>
    public sealed class ShepherdNumbers
    {
        public static ShepherdNumbers Now = new ShepherdNumbers();

        public float winchS = 1.2f, railUpS = 3f, railUpHurtS = 6f, loseS = 5f, plantMaxM = 60f, walkMs = 1.2f, hoistBrokenWakeS = 0f, swarmLostS = 3f;
        public float shellCellM = 3f, shellFill = 1f, shellNearM = 6f, shellFarM = 12f, shellFromPlayerM = 6f, shellRiseS = 1f, shellBackDays = 3f, shellEndless = 1f;
        public float pileUnitM = 0.9f, pileLayerM = 0.78f, pileJoinS = 1.5f;
        public float guardJoinS = 1.5f, guardNearM = 12f, guardPlayerM = 10f, guardFrontM = 3f, guardHoldS = 6f, guardAgainS = 10f, guardTurnDeg = 45f, guardSideS = 3f, guardKeepAttacking = 2f, guardArriveM = 2f;
    }

    static class ShepherdSheetRows
    {
        static void Rows()
        {
            Where<ShepherdNumbers>(() => new[] { ShepherdNumbers.Now });
            SwStatic("patrol.make", () => PatrolMake.On, v => PatrolMake.On = v);
            H<ShepherdNumbers>("shepherd.winch_s", n => n.winchS, (n, v) => n.winchS = v);
            H<ShepherdNumbers>("shepherd.rail_up_s", n => n.railUpS, (n, v) => n.railUpS = v);
            H<ShepherdNumbers>("shepherd.rail_up_hurt_s", n => n.railUpHurtS, (n, v) => n.railUpHurtS = v);
            H<ShepherdNumbers>("shepherd.lose_s", n => n.loseS, (n, v) => n.loseS = v);
            H<ShepherdNumbers>("shepherd.plant_max_m", n => n.plantMaxM, (n, v) => n.plantMaxM = v);
            H<ShepherdNumbers>("shepherd.walk_ms", n => n.walkMs, (n, v) => n.walkMs = v);
            H<ShepherdNumbers>("shepherd.hoist_broken_wake_s", n => n.hoistBrokenWakeS, (n, v) => n.hoistBrokenWakeS = v);
            H<ShepherdNumbers>("shepherd.swarm_lost_s", n => n.swarmLostS, (n, v) => n.swarmLostS = v);
            H<ShepherdNumbers>("shell.cell_m", n => n.shellCellM, (n, v) => n.shellCellM = v);
            H<ShepherdNumbers>("shell.fill", n => n.shellFill, (n, v) => n.shellFill = v);
            H<ShepherdNumbers>("shell.near_m", n => n.shellNearM, (n, v) => n.shellNearM = v);
            H<ShepherdNumbers>("shell.far_m", n => n.shellFarM, (n, v) => n.shellFarM = v);
            H<ShepherdNumbers>("shell.from_player_m", n => n.shellFromPlayerM, (n, v) => n.shellFromPlayerM = v);
            H<ShepherdNumbers>("shell.rise_s", n => n.shellRiseS, (n, v) => n.shellRiseS = v);
            H<ShepherdNumbers>("shell.back_days", n => n.shellBackDays, (n, v) => n.shellBackDays = v);
            H<ShepherdNumbers>("shell.endless", n => n.shellEndless, (n, v) => n.shellEndless = v);
            H<ShepherdNumbers>("pile.unit_m", n => n.pileUnitM, (n, v) => n.pileUnitM = v);
            H<ShepherdNumbers>("pile.layer_m", n => n.pileLayerM, (n, v) => n.pileLayerM = v);
            H<ShepherdNumbers>("pile.join_s", n => n.pileJoinS, (n, v) => n.pileJoinS = v);
            H<ShepherdNumbers>("guard.join_s", n => n.guardJoinS, (n, v) => n.guardJoinS = v);
            H<ShepherdNumbers>("guard.near_m", n => n.guardNearM, (n, v) => n.guardNearM = v);
            H<ShepherdNumbers>("guard.player_m", n => n.guardPlayerM, (n, v) => n.guardPlayerM = v);
            H<ShepherdNumbers>("guard.front_m", n => n.guardFrontM, (n, v) => n.guardFrontM = v);
            H<ShepherdNumbers>("guard.hold_s", n => n.guardHoldS, (n, v) => n.guardHoldS = v);
            H<ShepherdNumbers>("guard.again_s", n => n.guardAgainS, (n, v) => n.guardAgainS = v);
            H<ShepherdNumbers>("guard.turn_deg", n => n.guardTurnDeg, (n, v) => n.guardTurnDeg = v);
            H<ShepherdNumbers>("guard.side_s", n => n.guardSideS, (n, v) => n.guardSideS = v);
            H<ShepherdNumbers>("guard.keep_attacking", n => n.guardKeepAttacking, (n, v) => n.guardKeepAttacking = v);
            H<ShepherdNumbers>("guard.arrive_m", n => n.guardArriveM, (n, v) => n.guardArriveM = v);
        }
    }

    /// <summary>A roll that is the same on every machine and after every load: from the world's seed and whole numbers only</summary>
    static class Roll
    {
        public static uint Of(int a, int b, int c, int d = 0)
        {
            unchecked
            {
                uint h = 2166136261u;
                foreach (int x in new[] { a, b, c, d }) { h ^= (uint)x; h *= 16777619u; h ^= h >> 13; h *= 0x5bd1e995u; h ^= h >> 15; }
                return h;
            }
        }
        public static float Share(int a, int b, int c, int d = 0) => (Of(a, b, c, d) >> 8) / 16777216f; // 0 up to, never, 1
    }
}
