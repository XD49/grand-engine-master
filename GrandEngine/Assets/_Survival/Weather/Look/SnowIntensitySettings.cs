using UnityEngine;

namespace GE.Survival.WeatherLook
{
    // SNOW-LADDER (the Lead 12-13, the director: "it looks like mild snow drop all the time"): one 0..1 intensity from the sim's
    // snowfall and wind drives the falling snow's amount, motion and layers. Calm = the scene's falling flakes (SnowRig's),
    // worse weather adds wind streaks on top (the director's yes to the mix). Ground-blown snow follows the WIND alone.
    [CreateAssetMenu(menuName = "GE Survival/Snow intensity (ladder)", fileName = "SnowIntensity")]
    public sealed class SnowIntensitySettings : ScriptableObject
    {
        [Header("The intensity (0..1) = fallShare x snowfall part + (1 - fallShare) x wind part")]
        [Tooltip("Snowfall at the bottom of the snowfall part, cm per game hour (the start zone's floor snow)")] public float fallLowCmH = 0.2f;
        [Tooltip("... and at the top (read on a log scale between the two)")] public float fallHighCmH = 10f;
        [Tooltip("Wind at the bottom of the wind part, m/s")] public float windLowMs = 4f;
        [Tooltip("... and at the top")] public float windHighMs = 20f;
        [Range(0f, 1f)] public float fallShare = 0.5f;
        [Tooltip("Seconds the shown intensity takes to follow the weather")] public float easeS = 4f;

        [Header("(a) The falling flakes (the scene's own system): flakes a second over the intensity")]
        [Tooltip("At intensity 0 (today's mild: the snowfall preset's 900)")] public float flakesLow = 900f;
        [Tooltip("At intensity 1")] public float flakesHigh = 3000f;
        [Tooltip("The flake system's particle cap (the scene makes it 8000)")] public int flakesCap = 20000;

        [Header("(a, b, e) Wind streaks on top: fade in from this intensity, count far more than linear at the top")]
        [Tooltip("Streaks start at this intensity (0 = streaks everywhere, the L look; 1 = never)")] [Range(0f, 1f)] public float streaksFrom = 0.2f;
        [Tooltip("Streaks a second at intensity 1")] public float streaksHigh = 26000f;
        [Tooltip("The streak count's curve: (share past streaksFrom) ^ this (1 = linear, 2.5 = far more at the top)")] public float streaksPow = 2.2f;
        public Vector2 streakSize = new Vector2(0.008f, 0.016f);
        [Tooltip("Streak length per m/s of speed (stretched billboard velocity scale); grows with the wind by itself")] public float streakStretch = 0.03f;
        [Tooltip("Largest a streak may draw, share of the screen")] public float streakMaxScreen = 0.006f;
        [Range(0f, 1f)] public float streakAlpha = 0.6f;
        [Tooltip("The streak box round the camera, m (x/z wide, y tall)")] public Vector3 streakBox = new Vector3(34f, 14f, 34f);
        public Vector2 streakLife = new Vector2(1.3f, 2.0f);
        [Tooltip("The wind carries flakes and streaks at this share of its speed")] [Range(0f, 1.5f)] public float carry = 1f;
        [Tooltip("Falling speed, m/s (min..max)")] public Vector2 fallMs = new Vector2(1.3f, 1.9f);

        [Header("(c) The near layer: big fast flakes crossing the view (steps 3-5)")]
        [Tooltip("Starts at this intensity")] [Range(0f, 1f)] public float nearFrom = 0.45f;
        [Tooltip("Near flakes a second at intensity 1")] public float nearHigh = 450f;
        public Vector2 nearSize = new Vector2(0.025f, 0.05f);
        [Tooltip("The near box in front of the camera, m")] public Vector3 nearBox = new Vector3(7f, 4f, 5f);
        [Tooltip("The box's centre this far in front of the camera, m")] public float nearAhead = 3.5f;
        [Tooltip("Near flakes travel this x the wind")] public float nearSpeed = 1.3f;
        [Tooltip("Largest a near flake may draw, share of the screen")] public float nearMaxScreen = 0.03f;

        [Header("(d) Gusts: density and angle pulse over seconds")]
        [Tooltip("Gust pulse period, s")] public float gustPeriodS = 3.5f;
        [Tooltip("At intensity 1 the counts swing +- this share")] [Range(0f, 1f)] public float gustCount = 0.6f;
        [Tooltip("... and the speed +- this share")] [Range(0f, 1f)] public float gustSpeed = 0.35f;
        [Tooltip("... and the direction +- this, deg")] public float gustYawDeg = 18f;

        [Header("(f) View distance from the intensity (only while no weather sim drives the scene; the sim's own otherwise)")]
        [Tooltip("Sight past the player by day at intensity 0, 0.25, 0.5, 0.75, 1, m")] public float[] daySightM = { 90f, 60f, 35f, 18f, 9f };
        [Tooltip("Fog full at night, at the same intensities, m")] public float[] nightFogM = { 45f, 35f, 24f, 13f, 7f };
        [Tooltip("Night: fog start = fog end x this")] [Range(0f, 0.5f)] public float fogStartShare = 0.12f;
        [Tooltip("Day: the fog starts this far from the camera at intensity 0 .. 1, m (WX-0: 3, a blizzard 0.5)")] public Vector2 dayFogStartM = new Vector2(3f, 0.5f);

        [Header("(g) Ground-blown snow: the WIND alone (snowfall does not matter)")]
        [Tooltip("Nothing below this wind, m/s")] public float blowFromMs = 6f;
        [Tooltip("Low sheets sliding over the surface are full at this wind")] public float sheetFullMs = 12f;
        [Tooltip("Snow lifted into the air (plumes off crests and edges) from this wind")] public float liftFromMs = 11f;
        [Tooltip("... full at this wind")] public float liftFullMs = 19f;
        [Tooltip("Sheet puffs a second at full")] public float sheetRate = 900f;
        [Tooltip("Lifted puffs a second at full")] public float liftRate = 700f;
        [Tooltip("Puffs start within this of the camera, m (set upwind by their drift)")] public float blowRadiusM = 26f;
        [Tooltip("Only where at least this much loose snow lies, m (no blow off ice, a melted pit or bare ground)")] public float looseMinM = 0.02f;
        [Tooltip("A crest: the ground drops this much in 1.5 m downwind, m (lifts a plume there)")] public float crestDropM = 0.12f;
        [Tooltip("No blow under a roof: a ray up this far (points within roofCheckM only)")] public float roofRayM = 4f;
        public float roofCheckM = 14f;
        public Vector2 sheetSize = new Vector2(0.35f, 0.9f);
        public Vector2 liftSize = new Vector2(0.6f, 1.8f);
        [Range(0f, 1f)] public float sheetAlpha = 0.16f;
        [Range(0f, 1f)] public float liftAlpha = 0.14f;
        public Vector2 sheetLife = new Vector2(1.2f, 2.4f);
        public Vector2 liftLife = new Vector2(1.6f, 3.2f);
        [Tooltip("Lifted snow rises at this x the wind, m/s (min..max)")] public Vector2 liftRise = new Vector2(0.05f, 0.16f);
        [Tooltip("Ground puffs travel this x the wind")] public float blowCarry = 0.8f;

        [Header("(h) Wind sound")]
        [Tooltip("No wind sound exists in the survival scenes yet: SnowIntensity.Value is the hook (0..1) for one")] public bool soundNote = true;
    }
}
