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
            SwStatic("world.weather", () => WorldWeather.On, v => WorldWeather.On = v); // WEATHER-WORLD-1, off: one steady wind for the whole world, as before
        }
    }
}
