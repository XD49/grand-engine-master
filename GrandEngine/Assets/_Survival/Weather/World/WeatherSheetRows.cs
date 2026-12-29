using GE.Survival.Core;
using static GE.Survival.Core.SheetRows;

[assembly: SheetRowsFrom(typeof(GE.Survival.Weather.WeatherSheetRows))]

namespace GE.Survival.Weather
{
    // WEATHER-WORLD-1: the living wind's rows (numbers.csv) and its switch (my-switches.csv)
    static class WeatherSheetRows
    {
        static void Rows()
        {
            Where<LivingWindSettings>(() => new[] { WorldWeather.Wind }); // one set, the world's own
            H<LivingWindSettings>("wind.swing_deg", s => s.swingDeg, (s, v) => s.swingDeg = v);
            H<LivingWindSettings>("wind.swing_s", s => s.swingS, (s, v) => s.swingS = v);
            H<LivingWindSettings>("wind.place_m", s => s.placeM, (s, v) => s.placeM = v);
            H<LivingWindSettings>("wind.turns_night", s => s.turnsNight, (s, v) => s.turnsNight = v);
            H<LivingWindSettings>("wind.turn_min_s", s => s.turnMinS, (s, v) => s.turnMinS = v);
            H<LivingWindSettings>("wind.turn_max_s", s => s.turnMaxS, (s, v) => s.turnMaxS = v);
            H<LivingWindSettings>("wind.turn_deg", s => s.turnDeg, (s, v) => s.turnDeg = v);
            H<LivingWindSettings>("wind.turn_over_s", s => s.turnOverS, (s, v) => s.turnOverS = v);
            H<LivingWindSettings>("wind.lull_min_s", s => s.lullMinS, (s, v) => s.lullMinS = v);
            H<LivingWindSettings>("wind.lull_max_s", s => s.lullMaxS, (s, v) => s.lullMaxS = v);
            H<LivingWindSettings>("wind.lull_share", s => s.lullShare, (s, v) => s.lullShare = v);
            H<LivingWindSettings>("wind.first_turn_min", s => s.turnNotFirstMin, (s, v) => s.turnNotFirstMin = v);
            H<LivingWindSettings>("wind.turn_spread_s", s => s.turnSpreadS, (s, v) => s.turnSpreadS = v);
            H<LivingWindSettings>("wind.drift_full_deg", s => s.driftFullDeg, (s, v) => s.driftFullDeg = v);
            H<LivingWindSettings>("wind.drift_none_deg", s => s.driftNoneDeg, (s, v) => s.driftNoneDeg = v);
            Where<StormSettings>(() => new[] { WorldWeather.Storm });
            H<StormSettings>("storm.quiet_min_min", s => s.quietMinMin, (s, v) => s.quietMinMin = v);
            H<StormSettings>("storm.quiet_max_min", s => s.quietMaxMin, (s, v) => s.quietMaxMin = v);
            H<StormSettings>("storm.front_min_min", s => s.frontMinMin, (s, v) => s.frontMinMin = v);
            H<StormSettings>("storm.front_max_min", s => s.frontMaxMin, (s, v) => s.frontMaxMin = v);
            H<StormSettings>("storm.blizzard_chance", s => s.blizzardChance, (s, v) => s.blizzardChance = v);
            H<StormSettings>("storm.snow_chance", s => s.snowChance, (s, v) => s.snowChance = v);
            H<StormSettings>("storm.front_top", s => s.frontTop, (s, v) => s.frontTop = v);
            H<StormSettings>("storm.blizzard_from", s => s.blizzardFrom, (s, v) => s.blizzardFrom = v);
            H<StormSettings>("storm.wind_ms", s => s.windMs, (s, v) => s.windMs = v);
            H<StormSettings>("storm.fall_cm_h", s => s.fallCmH, (s, v) => s.fallCmH = v);
            SwStatic("world.weather", () => WorldWeather.On, v => WorldWeather.On = v); // WEATHER-WORLD-1, off: one steady wind for the whole world, as before
        }
    }
}
