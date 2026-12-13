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

        [Header("Wind (m/s in the open)")]
        public float windMeanMs = 5f;
        [Tooltip("Wind range, m/s: never below min (director 12-13: no calm day; calm only in shelter), max at a strong front's peak. Tell Coder 4 before changing: the cold tuning leans on it")] public Vector2 windRangeMs = new Vector2(3f, 9f);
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
        [Tooltip("Snow always falls (director 12-13): never less than this, cm per game hour; fronts only raise it. 0.2 = 4.8 cm a game day")] public float snowFloorCmH = 0.2f;
        [Tooltip("Chance a front brings heavier snow (above the floor)")] [Range(0f, 1f)] public float snowChance = 0.5f;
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

        [Header("Sky look (the Lead 12-13: the look is apart from the temperature)")]
        [Tooltip("The sky never opens (director 12-13): cloud 0 is the thinnest cloud over the falling snow and the fog (white sky, no sun disc, no stars, clear sky 0), view fogQuiet (less the floor snow's share). Cloud still sets the night low (-26 at cloud 0). Off = cloud 0 is the open blue sky (fogClear)")] public bool whiteQuiet = true;
        [Tooltip("Fog clear-to / full-at under the thinnest cloud, before the snow closes it, m")] public Vector2 fogQuiet = new Vector2(40f, 200f);
        [Tooltip("The rare clear day (blue sky, sun, the whole valley in view): the chance per qualifying front end; it lasts the quiet spell after it. 0 = never")] [Range(0f, 1f)] public float clearDayChance = 0f;
        [Tooltip("A clear day only follows a blizzard (the morning after a long strong blizzard); the floor snow stops for it")] public bool clearAfterBlizzardOnly = true;
        [Tooltip("No clear day in the first game day")] public bool notFirstDay = true;
        [Tooltip("One game day, play minutes (for notFirstDay)")] public float dayMin = 30f;

        [Header("Day sight (WX-0 white day, the Lead 12-13): how far past the player the day shows, m. Night keeps the fog above")]
        [Tooltip("The far read on the calmest thinnest cloud (a long quiet spell): about 6% of the time")] public float daySightThinM = 300f;
        [Tooltip("An ordinary day (the WX-0 sheet): most of the time")] public float daySightOrdinaryM = 90f;
        [Tooltip("Under full cloud")] public float daySightOvercastM = 60f;
        [Tooltip("At a snowing front's peak")] public float daySightFrontM = 35f;
        [Tooltip("In a blizzard's peak")] public float daySightBlizzardM = 15f;
        [Tooltip("Cloud at or under this = the thin far read")] [Range(0f, 1f)] public float daySightThinCloud = 0.005f;
        [Tooltip("Cloud from this = the ordinary day (eased in from the thin read)")] [Range(0f, 1f)] public float daySightOrdinaryCloud = 0.05f;
        [Tooltip("Cloud past this closes toward the overcast sight")] [Range(0f, 1f)] public float daySightOvercastFrom = 0.75f;
        [Tooltip("By day the fog starts this far from the camera, m (WX-0: 3; a blizzard 0.5)")] public float dayFogStartM = 3f;
        public float dayFogStartBlizzardM = 0.5f;

        // a copy (for the map's blends)
        public ClimateProfile Copy() { var c = Instantiate(this); c.name = name; return c; }
    }
}
