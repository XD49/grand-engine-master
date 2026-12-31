using static GE.Survival.Core.SheetRows;

[assembly: GE.Survival.Core.SheetRowsFrom(typeof(GE.Survival.Terrain.TerrainSheetRows))]

namespace GE.Survival.Terrain
{
    // This area's rows of the balance sheet and its my-switches (Core/SheetRows.cs). The land's own tables are in StreamingAssets/Tables
    static class TerrainSheetRows
    {
        static void Rows()
        {
            SwStatic("land.biomes_by_land", () => LandGeo.On, v => LandGeo.On = v); // FOREST-GEO-1, off: today's land. On: the 12 km land and its forest too (TerrainSettings.ForSwitches)
            SwStatic("land.biomes_kept", () => LandGeoKeep.On, v => LandGeoKeep.On = v); // FOREST-KEEP-1, off: the biome map is worked out at every start. On: kept on the disk, beside the river net
        }
    }
}
