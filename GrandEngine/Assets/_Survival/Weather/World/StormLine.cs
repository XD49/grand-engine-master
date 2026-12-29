using System;
using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Weather
{
    // WEATHER-WORLD-1: how strong the world's weather is, from the world's seed alone. The fronts are WeatherSim's; every strength is a row (numbers.csv, storm.*)
    [Serializable]
    public sealed class StormSettings
    {
        [Tooltip("Quiet between fronts, from .. to, minutes of play")] public float quietMinMin = 4f, quietMaxMin = 12f;
        [Tooltip("A front lasts from .. to, minutes of play")] public float frontMinMin = 8f, frontMaxMin = 16f;
        [Tooltip("Chance a front is a blizzard")] public float blizzardChance = 1f / 12f;
        [Tooltip("Chance a front brings heavier snow")] public float snowChance = 0.5f;
        [Tooltip("The strongest a front that is no blizzard gets (a blizzard = 1)")] public float frontTop = 0.6f;
        [Tooltip("From this strength on it is a blizzard: its look and its sound")] public float blizzardFrom = 0.7f;
        [Tooltip("The wind at strength 1, in the open, m/s")] public float windMs = 15f;
        [Tooltip("The snow at strength 1, cm a game hour")] public float fallCmH = 8f;
        public int Hash() { unchecked { int h = 17; foreach (float f in new[] { quietMinMin, quietMaxMin, frontMinMin, frontMaxMin, blizzardChance, snowChance, frontTop }) h = h * 31 + f.GetHashCode(); return h; } }
    }

    // WeatherSim run once ahead of the clock and written down second by second, so "now" and "in two hours" are the same list: what the fire's words count on is what comes
    public sealed class StormLine
    {
        readonly WeatherSim sim; readonly StormSettings S; readonly List<float> line = new List<float>(); // + the strength of a front with snow, - of a dry one
        public WeatherSim Sim => sim;
        public StormLine(StormSettings s, int seed)
        {
            S = s; var p = ScriptableObject.CreateInstance<ClimateProfile>(); p.name = "world"; p.hideFlags = HideFlags.DontSave;
            p.quietMin = new Vector2(s.quietMinMin, Mathf.Max(s.quietMinMin, s.quietMaxMin)); p.frontMin = new Vector2(s.frontMinMin, Mathf.Max(s.frontMinMin, s.frontMaxMin)); p.blizzardChance = s.blizzardChance; p.snowChance = s.snowChance;
            sim = new WeatherSim(p, seed);
        }
        public float At(double playS, out bool snows)
        {
            double q = Math.Max(0.0, playS); int i = (int)q; while (line.Count < i + 2) Write(); float a = line[i], b = line[i + 1]; snows = a + b > 0f; return Mathf.Lerp(Mathf.Abs(a), Mathf.Abs(b), (float)(q - i));
        }
        void Write()
        {
            sim.StepSeconds(1); float k = sim.InFront ? Mathf.Sin(Mathf.PI * Mathf.Clamp01(sim.Phase)) * (sim.FrontBlizzard ? 1f : S.frontTop * sim.Strength) : 0f; line.Add(sim.FrontSnows ? k : -k);
        }
    }
}
