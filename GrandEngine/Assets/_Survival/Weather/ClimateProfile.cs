using UnityEngine;

namespace GE.Survival.Weather
{
    // WX-SIM (Lead 12-13, director): one zone's climate. The weather sim draws its fronts from it. Times are PLAY minutes: minutes of
    // play at normal speed (a 30 min day), so Y (time faster) runs the weather faster too. Defaults = the start zone (Coder 4's numbers).
    [CreateAssetMenu(menuName = "Survival/Climate profile", fileName = "Climate_Start")]
    public sealed class ClimateProfile : ScriptableObject
    {
        [Header("Air")]
        [Tooltip("Warmest air of the day (mid-afternoon), deg C")] public float dayHighC = -10f;
        [Tooltip("Coldest air of the night under a CLEAR sky, deg C (a clear calm night is the coldest)")] public float nightLowClearC = -26f;
        [Tooltip("How much full cloud keeps the night warmer, deg C (-26 clear -> -18 under full cloud)")] public float cloudNightWarmC = 8f;
        [Tooltip("The day clock's own day-night swing in calm weather, deg C (DayClock dayC - nightC: -12 - -24 = 12); the sim scales it")] public float clockSwingC = 12f;

        [Header("Wind (m/s in the open)")]
        public float windMeanMs = 3f;
        [Tooltip("Wind range, m/s: min between fronts, max at a strong front's peak")] public Vector2 windRangeMs = new Vector2(1f, 7f);
        [Tooltip("Gusts, +- m/s around the base wind")] public float gustMs = 2f;
        [Tooltip("Gust noise period, play s")] public float gustPeriodS = 12f;
        [Tooltip("Where the wind blows TOWARD between fronts, compass deg (0 = +z, 90 = +x)")] public float windTowardDeg = 90f;
        [Tooltip("A passing front veers the wind by this much, deg (drawn per front, either way)")] public Vector2 veerDeg = new Vector2(30f, 60f);

        [Header("Fronts (play minutes)")]
        [Tooltip("Quiet spell between fronts, min..max play minutes")] public Vector2 quietMin = new Vector2(4f, 12f);
        [Tooltip("A front's length, min..max play minutes")] public Vector2 frontMin = new Vector2(8f, 16f);
        [Tooltip("The first front starts after this share of a quiet spell (so a run does not start mid-front)")] [Range(0f, 1f)] public float firstQuietShare = 0.5f;
        [Tooltip("Cloud follows the front with this lag, play minutes (the sky greys before the first flakes; 2.5 = cloud past 0.3 to the first flakes in 2.2-3.4 min, a model run over 300 seeds)")] public float cloudLagMin = 2.5f;
        [Tooltip("Snow falls only above this cloud")] [Range(0f, 1f)] public float snowCloud = 0.7f;

        [Header("Snow")]
        [Tooltip("Chance a front brings snow")] [Range(0f, 1f)] public float snowChance = 0.5f;
        [Tooltip("Snowfall at a full front, cm per game hour")] public float snowMaxCmH = 2f;

        [Header("Blizzard (the same numbers driven harder)")]
        [Tooltip("Chance a front is a blizzard (start zone: about 1 front in 12)")] [Range(0f, 1f)] public float blizzardChance = 1f / 12f;
        public float blizzardWindMs = 15f;
        public float blizzardSnowCmH = 8f;
        [Tooltip("A blizzard's length, min..max play minutes")] public Vector2 blizzardMin = new Vector2(6f, 10f);

        [Header("Look (fog clear-to / full-at, m; flakes per second)")]
        public Vector2 fogClear = new Vector2(80f, 650f);
        public Vector2 fogOvercast = new Vector2(11f, 77f);
        public Vector2 fogSnow = new Vector2(6f, 45f);
        public Vector2 fogBlizzard = new Vector2(1f, 14f);
        [Tooltip("Flakes per second per cm/h of snowfall")] public float flakesPerCmH = 300f;
        public float blizzardFlakes = 3500f;

        // a copy (for the map's blends)
        public ClimateProfile Copy() { var c = Instantiate(this); c.name = name; return c; }
    }
}
