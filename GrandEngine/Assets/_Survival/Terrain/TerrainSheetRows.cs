using static GE.Survival.Core.SheetRows;

[assembly: GE.Survival.Core.SheetRowsFrom(typeof(GE.Survival.Terrain.TerrainSheetRows))]

namespace GE.Survival.Terrain
{
    // This area's rows of the balance sheet and its my-switches (Core/SheetRows.cs). The land's own tables are in StreamingAssets/Tables
    static class TerrainSheetRows
    {
        static void Rows()
        {
            SwStatic("land.biomes_by_land", () => LandGeo.On, v => LandGeo.On = v); // FOREST-GEO-1, off: the forest is a circle round home, the start is home
        }
    }
}
