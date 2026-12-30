using GE.Survival.Core;
using UnityEngine;

[assembly: TablesFrom(typeof(GE.Survival.Terrain.BiomeFogTables))]

namespace GE.Survival.Terrain
{
    // LAND-12K-1 (Lead 12-30): the day's fog by biome and weather: StreamingAssets/Tables/biome_fog.csv, one row a biome (LandBiome's words), two distances for each weather.
    // near: past it a thing is only a shape one is not sure of (half gone at half of it). far: gone. Read on the 12 km land only (DayFog); any other land has its fog as it was
    public static class BiomeFog
    {
        static readonly string[] Words = { "calm", "snowfall", "blizzard", "clear" }; // the order of Snow's WeatherKind
        public static bool Of(string biome, int weather, out Vector2 nearFar)
        {
            nearFar = default; var r = TableReader.Get("biome_fog")[biome]; if (r == null) return false; string w = Words[weather];
            nearFar = new Vector2(r.Number(w + "_near_m"), r.Number(w + "_far_m")); nearFar.y = Mathf.Max(nearFar.x + 1f, nearFar.y); return true;
        }
        internal static TableSpec Spec() { var s = new TableSpec("biome_fog"); foreach (var w in Words) s = s.Number(w + "_near_m", 5f, 2000f).Number(w + "_far_m", 6f, 6000f); return s; }
    }
    static class BiomeFogTables { static void Tables() => TableReader.Define(BiomeFog.Spec()); }
}
