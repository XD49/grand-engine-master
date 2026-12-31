using GE.Survival.Core;
using UnityEngine;

[assembly: TablesFrom(typeof(GE.Survival.Terrain.ForestTables))]

namespace GE.Survival.Terrain
{
    // LAND-12K-1 (Lead 12-30: the forest's numbers are data): one row of StreamingAssets/Tables/forests.csv is one kind of forest. A second forest is a new row, no code. All first guesses.
    // The grid the trees are asked for by (DeadForest.CellM) is code, not a row: the drawing and the crash's lane count on it.
    public sealed class ForestRow
    {
        public readonly string Id;
        public readonly float AcrossM, StartOffShare, EdgeSoftM, EdgeWander, EdgeWanderM, Jitter, MinGapM, MaxSlopeDeg,
            WaterOffM, Thick, ThickVary, PatchM, ThickLo, ThickHi, PoleShare, SnagShare,
            PoleButtLo, PoleButtHi, PoleHighLo, PoleHighHi, LeanShare, LeanLo, LeanHi, SnagButtLo,
            SnagButtHi, SnagHighLo, SnagHighHi, StumpButtLo, StumpButtHi, StumpHighLo, StumpHighHi, BurntStandShare,
            BurntFadeM, StartClearM, StartBurntM, FullShelter, WindShare, SnowMul,
            FootFlare, StubLo, StubHi, StubLongLo, StubLongHi, FallenShare, FallenLongLo, FallenLongHi, FallenGapM,
            BrokenShare, BrokenLo, BrokenHi, LeanUsual, BarkDark, BarkLight, BarkBrown, LitterLo, LitterHi, LitterSkew, LitterOffM, LitterWideM, LitterBuried, LitterStick, LitterStickRate;
        public float PoleAndSnag; // the shares of poles and snags together: the rest are stumps
        // FOREST-ROCKS-1 (director 12-30, "someplace have like 20 sticks under 1 tree. It just too much. I think have some around"): at most this many sticks (twigs: their own cap,
        // 0 = off) in any circle of litter_area_m radius and within litter_area_m of one trunk, the sum of every tree's litter; what is over goes litter_spread_lo_m to _hi_m out
        // from its tree onto free forest ground, so the total stays. 0 = off (the litter as before). Not readonly: the count tool tries other caps
        public float LitterCapArea, LitterCapTree, LitterTwigCap, LitterAreaM, LitterSpreadLoM, LitterSpreadHiM;
        ForestRow(TableRow r)
        {
            Id = r.Id;
            AcrossM = r.Number("across_m"); StartOffShare = r.Number("start_off_share"); EdgeSoftM = r.Number("edge_soft_m"); EdgeWander = r.Number("edge_wander");
            EdgeWanderM = r.Number("edge_wander_m"); Jitter = r.Number("jitter"); MinGapM = r.Number("min_gap_m"); MaxSlopeDeg = r.Number("max_slope_deg");
            WaterOffM = r.Number("water_off_m"); Thick = r.Number("thick"); ThickVary = r.Number("thick_vary"); PatchM = r.Number("patch_m");
            ThickLo = r.Number("thick_lo"); ThickHi = r.Number("thick_hi"); PoleShare = r.Number("pole_share"); SnagShare = r.Number("snag_share");
            PoleButtLo = r.Number("pole_butt_lo_cm"); PoleButtHi = r.Number("pole_butt_hi_cm"); PoleHighLo = r.Number("pole_high_lo_m"); PoleHighHi = r.Number("pole_high_hi_m");
            LeanShare = r.Number("lean_share"); LeanLo = r.Number("lean_lo_deg"); LeanHi = r.Number("lean_hi_deg"); SnagButtLo = r.Number("snag_butt_lo_cm");
            SnagButtHi = r.Number("snag_butt_hi_cm"); SnagHighLo = r.Number("snag_high_lo_m"); SnagHighHi = r.Number("snag_high_hi_m"); StumpButtLo = r.Number("stump_butt_lo_cm");
            StumpButtHi = r.Number("stump_butt_hi_cm"); StumpHighLo = r.Number("stump_high_lo_m"); StumpHighHi = r.Number("stump_high_hi_m"); BurntStandShare = r.Number("burnt_stand_share");
            BurntFadeM = r.Number("burnt_fade_m"); StartClearM = r.Number("start_clear_m"); StartBurntM = r.Number("start_burnt_m"); FullShelter = r.Number("shelter");
            WindShare = r.Number("wind_share"); SnowMul = r.Number("snow_mul");
            FootFlare = r.Number("foot_flare"); StubLo = r.Number("stub_lo"); StubHi = r.Number("stub_hi"); StubLongLo = r.Number("stub_long_lo_m"); StubLongHi = r.Number("stub_long_hi_m");
            FallenShare = r.Number("fallen_share"); FallenLongLo = r.Number("fallen_long_lo"); FallenLongHi = r.Number("fallen_long_hi"); FallenGapM = r.Number("fallen_gap_m");
            BrokenShare = r.Number("broken_share"); BrokenLo = r.Number("broken_at_lo"); BrokenHi = r.Number("broken_at_hi"); LeanUsual = r.Number("lean_usual_deg");
            BarkDark = r.Number("bark_dark"); BarkLight = r.Number("bark_light"); BarkBrown = r.Number("bark_brown"); LitterLo = r.Number("litter_lo");
            LitterHi = r.Number("litter_hi"); LitterSkew = r.Number("litter_skew"); LitterOffM = r.Number("litter_off_m"); LitterWideM = r.Number("litter_wide_m");
            LitterBuried = r.Number("litter_buried"); LitterStick = r.Number("litter_stick_share"); LitterStickRate = r.Number("litter_stick_rate"); // FOREST-ROCKS-1 (director 12-30): the share of the ground's sticks that lie (1 = all, as before)
            float Opt(string c) => r.Has(c) ? r.Number(c) : 0f; LitterCapArea = Opt("litter_cap_area"); LitterCapTree = Opt("litter_cap_tree"); LitterTwigCap = Opt("litter_twig_cap"); LitterAreaM = Opt("litter_area_m"); LitterSpreadLoM = Opt("litter_spread_lo_m"); LitterSpreadHiM = Opt("litter_spread_hi_m");
            PoleAndSnag = PoleShare + SnagShare;
        }
        /// <summary>A forest's row, or null with an error in the log when the table has none: then no forest stands</summary>
        public static ForestRow Of(string id)
        {
            var r = TableReader.Get("forests")[id]; if (r == null) { Debug.LogError($"forests.csv has no row {id}: no forest stands"); return null; }
            return new ForestRow(r);
        }
    }

    static class ForestTables
    {
        static void Tables() => TableReader.Define(new TableSpec("forests")
            .Number("across_m", 100f, 6000f).Number("start_off_share", 0f, 1f).Number("edge_soft_m", 1f, 300f).Number("edge_wander", 0f, 1f)
            .Number("edge_wander_m", 10f, 2000f).Number("jitter", 0f, 0.5f).Number("min_gap_m", 0f, 3.4f).Number("max_slope_deg", 1f, 60f)
            .Number("water_off_m", 0f, 20f).Number("thick", 0f, 1f).Number("thick_vary", 0f, 1f).Number("patch_m", 5f, 500f)
            .Number("thick_lo", 0f, 1f).Number("thick_hi", 0f, 1f).Number("pole_share", 0f, 1f).Number("snag_share", 0f, 1f)
            .Number("pole_butt_lo_cm", 3f, 80f).Number("pole_butt_hi_cm", 3f, 80f).Number("pole_high_lo_m", 1f, 30f).Number("pole_high_hi_m", 1f, 30f)
            .Number("lean_share", 0.001f, 1f).Number("lean_lo_deg", 0f, 40f).Number("lean_hi_deg", 0f, 40f).Number("snag_butt_lo_cm", 3f, 80f)
            .Number("snag_butt_hi_cm", 3f, 80f).Number("snag_high_lo_m", 0.5f, 15f).Number("snag_high_hi_m", 0.5f, 15f).Number("stump_butt_lo_cm", 3f, 80f)
            .Number("stump_butt_hi_cm", 3f, 80f).Number("stump_high_lo_m", 0.1f, 2f).Number("stump_high_hi_m", 0.1f, 2f).Number("burnt_stand_share", 0f, 1f)
            .Number("burnt_fade_m", 1f, 200f).Number("start_clear_m", 0f, 200f).Number("start_burnt_m", 0f, 300f).Number("shelter", 0f, 1f)
            .Number("wind_share", 0f, 1f).Number("snow_mul", 1f, 4f)
            .Number("foot_flare", 0f, 2f).Number("stub_lo", 0f, 12f).Number("stub_hi", 0f, 12f).Number("stub_long_lo_m", 0.05f, 3f).Number("stub_long_hi_m", 0.05f, 3f)
            .Number("fallen_share", 0f, 1f).Number("fallen_long_lo", 0.1f, 1f).Number("fallen_long_hi", 0.1f, 1f).Number("fallen_gap_m", 0.1f, 2f)
            .Number("broken_share", 0f, 1f).Number("broken_at_lo", 0.1f, 1f).Number("broken_at_hi", 0.1f, 1f).Number("lean_usual_deg", 0f, 20f)
            .Number("bark_dark", 0.02f, 1f).Number("bark_light", 0.02f, 1f).Number("bark_brown", 0f, 1f).Number("litter_lo", 0f, 40f)
            .Number("litter_hi", 0f, 40f).Number("litter_skew", 0.2f, 8f).Number("litter_off_m", 0f, 6f).Number("litter_wide_m", 0.1f, 5f)
            .Number("litter_buried", 0f, 1f).Number("litter_stick_share", 0f, 1f).Number("litter_stick_rate", 0f, 1f)
            // FOREST-ROCKS-1 (director 12-30, "20 sticks under 1 tree"): the litter caps; empty = not set = 0 = off (the litter as before)
            .Optional("litter_cap_area", 0f, 40f, whole: true).Optional("litter_cap_tree", 0f, 40f, whole: true).Optional("litter_twig_cap", 0f, 40f, whole: true)
            .Optional("litter_area_m", 0f, 10f).Optional("litter_spread_lo_m", 0f, 30f).Optional("litter_spread_hi_m", 0f, 30f));
    }
}
