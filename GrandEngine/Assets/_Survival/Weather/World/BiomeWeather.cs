using GE.Survival.Core;
using GE.Survival.Terrain;
using UnityEngine;

[assembly: TablesFrom(typeof(GE.Survival.Weather.BiomeWeather))]

namespace GE.Survival.Weather
{
    // WEATHER-WORLD-1: what the one weather is like at a place. Table biome_weather (StreamingAssets/Tables): a row per biome; a new biome is a new row.
    // wind_day / wind_night: x the world's wind; worst_strength: the storm is never stronger here; air_add_c: warmer or colder; sound: x the wind that is heard.
    public static class BiomeWeather
    {
        public struct Here { public float Day, Night, Worst, AirC, Sound; public static Here Open => new Here { Day = 1f, Night = 1f, Worst = 1f, Sound = 1f }; }
        static void Tables() { TableReader.Define(new TableSpec("biome_weather").Number("wind_day", 0f, 3f).Number("wind_night", 0f, 3f).Number("worst_strength", 0f, 1f).Number("air_add_c", -30f, 30f).Number("sound", 0f, 2f)); }

        public const float BlendM = 60f; // the border between two biomes is this far either side: the rows are averaged over a disc of this radius
        static readonly string[] Ids = { "burned", "river", "wet", "spruce", "open", "side", "ravine", "water" }; // SubBiome's order
        static readonly Vector2[] Disc = MakeDisc();
        static Vector2[] MakeDisc()
        {
            const int N = 32; var d = new Vector2[N]; for (int i = 0; i < N; i++) { float r = Mathf.Sqrt((i + 0.5f) / N), a = i * 2.39996f; d[i] = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r; } return d;
        }
        static Here Row(Table t, string id)
        {
            var r = t[id]; return r == null ? Here.Open : new Here { Day = r.Number("wind_day"), Night = r.Number("wind_night"), Worst = r.Number("worst_strength"), AirC = r.Number("air_add_c"), Sound = r.Number("sound") };
        }
        public static Here Mix(Here a, Here b, float k) => new Here { Day = Mathf.Lerp(a.Day, b.Day, k), Night = Mathf.Lerp(a.Night, b.Night, k), Worst = Mathf.Lerp(a.Worst, b.Worst, k), AirC = Mathf.Lerp(a.AirC, b.AirC, k), Sound = Mathf.Lerp(a.Sound, b.Sound, k) };

        public static Here At(TerrainOne land, Vector3 at, string zone, float zoneShare)
        {
            var t = TableReader.Get("biome_weather"); var v = land && land.Land12kOn && land.Gen != null ? land.Gen.Valley : null; var h = Here.Open;
            if (v != null)
            {
                h = default; float w = 1f / Disc.Length;
                foreach (var o in Disc)
                {
                    float x = at.x + o.x * BlendM, z = at.z + o.y * BlendM; int k = (int)v.Sub(x, z); var r = Row(t, k < Ids.Length ? Ids[k] : Ids[0]);
                    float trees = v.Forest != null ? v.Forest.Alive(x, z) : 0f; if (trees > 0f) r = Mix(r, Row(t, "dead_forest"), trees);
                    h.Day += r.Day * w; h.Night += r.Night * w; h.Worst += r.Worst * w; h.AirC += r.AirC * w; h.Sound += r.Sound * w;
                }
            }
            return zone != null && zoneShare > 0f ? Mix(h, Row(t, zone), Mathf.Clamp01(zoneShare)) : h;
        }
        public static float Height(TerrainOne land, Vector3 at) => land && land.Land12kOn && land.Gen != null && land.Gen.Valley != null ? land.Gen.Valley.WindHeight(at.x, at.z) : 1f;
    }
}
