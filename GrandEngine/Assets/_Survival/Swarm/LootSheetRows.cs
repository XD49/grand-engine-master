using GE.Survival.Core;
using static GE.Survival.Core.SheetRows;

[assembly: GE.Survival.Core.SheetRowsFrom(typeof(GE.Survival.Swarm.LootSheetRows))]

namespace GE.Survival.Swarm
{
    // LOOT-1: the rows of the things machines drop, and their switch. What drops and how often is not here: Tables/drop_lists.csv and drops.csv
    static class LootSheetRows
    {
        static void Rows()
        {
            Where<GroundDropSettings>(() => new[] { GroundDrops.S });
            H<GroundDropSettings>("loot.light_strength", s => s.lightStrength, (s, v) => s.lightStrength = v);
            H<GroundDropSettings>("loot.light_range_m", s => s.lightRangeM, (s, v) => s.lightRangeM = v);
            H<GroundDropSettings>("loot.seen_m", s => s.seenM, (s, v) => s.seenM = v);
            H<GroundDropSettings>("loot.glint_min_px", s => s.glintPx, (s, v) => s.glintPx = v);
            H<GroundDropSettings>("loot.glint_far_strength", s => s.glintFar, (s, v) => s.glintFar = v);
            H<GroundDropSettings>("loot.glint_core", s => s.glintCore, (s, v) => s.glintCore = v);
            H<GroundDropSettings>("loot.glint_twinkle", s => s.twinkle, (s, v) => s.twinkle = v);
            H<GroundDropSettings>("loot.most_lying", s => s.mostLying, (s, v) => s.mostLying = R(v));
            H<GroundDropSettings>("loot.take_m", s => s.takeM, (s, v) => s.takeM = v);
            SwStatic("loot.parts", () => GroundDrops.On, v => GroundDrops.On = v);
        }
    }
}
