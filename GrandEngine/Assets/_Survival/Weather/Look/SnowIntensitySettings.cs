using UnityEngine;

namespace GE.Survival.WeatherLook
{
    // SNOW-LADDER (the Lead 12-13, the director: "it looks like mild snow drop all the time"): one 0..1 intensity from the sim's
    // snowfall and wind drives the falling snow's amount, motion and layers, ALL from the Cold1 wind streaks (the director 12-13:
    // "develop from the wind streak, not the flakes"): calm = the Cold1 streaks, worse weather = faster, flatter, longer, denser,
    // a near layer, gusts. Ground-blown snow follows the WIND alone, in the same particle look.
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

        [Header("(a) The scene's falling flakes (SnowRig): their LOOK is out (the director 12-13: 'the flakes are not working'); the sim's snowfall stays")]
        [Tooltip("Hide SnowRig's flake renderer in the survival scenes, day and night (its code and the snowfall number stay)")] public bool hideSceneFlakes = true;

        [Header("(b, e) Wind streaks: the Cold1 night look at intensity 0 (the base he likes), growing to the top")]
        [Tooltip("Streaks a second at intensity 0 (Cold1 at 5 m/s: 5100)")] public float streakRateLow = 5100f;
        [Tooltip("Streaks a second at intensity 1")] public float streakRateHigh = 30000f;
        [Tooltip("The count's curve: intensity ^ this (1 = linear, 2.2 = far more at the top)")] public float streakRatePow = 2.2f;
        [Tooltip("Size at intensity 0 (Cold1: 8-16 mm) ...")] public Vector2 streakSize = new Vector2(0.008f, 0.016f);
        [Tooltip("... and at 1")] public Vector2 streakSizeHigh = new Vector2(0.012f, 0.024f);
        [Tooltip("Length per m/s of speed at intensity 0 (Cold1: 0.012) ...")] public float streakStretch = 0.012f;
        [Tooltip("... and at 1 (longer: a blizzard draws lines)")] public float streakStretchHigh = 0.04f;
        [Tooltip("Largest a streak may draw, share of the screen, at 0 (Cold1: 0.006) and at 1")] public Vector2 streakMaxScreen = new Vector2(0.006f, 0.008f);
        [Tooltip("Cold1: 0.55")] [Range(0f, 1f)] public float streakAlpha = 0.55f;
        [Tooltip("The streak box round the camera, m (Cold1: 34 x 14 x 34)")] public Vector3 streakBox = new Vector3(34f, 14f, 34f);
        [Tooltip("Cold1: 1.3-2.0 s")] public Vector2 streakLife = new Vector2(1.3f, 2.0f);
        [Tooltip("The wind carries the streaks at this share of its speed (Cold1: 1)")] [Range(0f, 1.5f)] public float carry = 1f;
        [Header("Light (Cold1: lit only by the local lights; gain 2.2, forward 3, colour 0.3)")]
        public float gain = 2.2f;
        [Tooltip("Brighter looking toward a light (forward scattering)")] public float forward = 3f;
        [Tooltip("Share of the light's colour kept (0 white .. 1 the light's colour)")] [Range(0f, 1f)] public float colour = 0.3f;
        [Tooltip("By day a streak is the air colour x this (under 1: it reads darker than the grey-white air)")] [Range(0f, 1.5f)] public float dayShade = 0.8f;
        [Tooltip("By day, its opacity")] [Range(0f, 1f)] public float dayAlpha = 0.9f;
        [Tooltip("LOOK-D (Lead 12-13: snow always falls, seen at every step by day): the smallest a streak draws, share of the screen, by day / by night. Day 8-16 mm streaks drew under 2 px and vanished; night stays small (the lights show them)")] public Vector2 minScreenDayNight = new Vector2(0.003f, 0.0028f);
        [Header("LOOK-D streak fix (the director 12-13, a real blizzard photo): a flake is as bright as the lit snow on the ground")]
        [Tooltip("Snow albedo: a flake = this x (ambient + sun on flat ground), never darker than the air")] [Range(0f, 1f)] public float snowAlbedo = 0.9f;
        [Tooltip("By day the lit ground snow measured 1.2x the air on screen (0.72 vs 0.60, grey 0.5): a flake is never under the air x this")] [Range(1f, 1.6f)] public float flakeOverAir = 1.25f;
        [Tooltip("By day, the fog share already on the body (camera-to-body distance): x at the ladder bottom, y at the top. The fog end stays (director 12-13: 8-10 % .. 30 %)")] public Vector2 bodyFog = new Vector2(0.09f, 0.30f);
        [Tooltip("By night, the same: the fog share on the body, a flat near veil on top of the exp2 far look (approved night C untouched; exp2 0.05 alone gives 2.2 % at 3 m)")] public Vector2 bodyFogNight = new Vector2(0.09f, 0.30f);
        [Tooltip("By day a flake is this much brighter than the lit ground snow: lit from all sides (sky dome + bounce), the ground from above only (Lead 12-13 strip)")] [Range(1f, 1.6f)] public float flakeOverGround = 1.22f;
        [Tooltip("The sky term's opacity")] [Range(0f, 1f)] public float skyAlpha = 0.85f;
        [Tooltip("By day, near streaks a second at any intensity in the camera-to-body space, so some always cross the body (few, small)")] public float nearDayRate = 900f;
        [Tooltip("The mass of flakes veils the distance white: the air goes this share toward the flake colour at intensity 1 (by day; 0 at the bottom)")] [Range(0f, 1f)] public float veilWhite = 0.45f;
        [Header("Near soft flakes (out of focus, the director 12-13)")]
        [Tooltip("A second at intensity 0 and 1")] public Vector2 softRate = new Vector2(40f, 500f);
        [Tooltip("Size, m")] public Vector2 softSize = new Vector2(0.025f, 0.05f);
        [Tooltip("Opacity")] [Range(0f, 1f)] public float softAlpha = 0.35f;
        [Tooltip("The box in front of the camera, m, and its centre this far ahead")] public Vector3 softBox = new Vector3(3f, 2f, 1.6f);
        public float softAhead = 1.3f;
        [Tooltip("Largest on screen")] public float softMaxScreen = 0.06f;
        [Tooltip("Solid core share by day / by night (a 2-3 px streak needs a solid core to read)")] public Vector2 hardDayNight = new Vector2(0.6f, 0.5f);
        [Tooltip("Dim lights compress up (0 off): a small fire or the head light shows its streaks")] public float litK = 2.5f;
        [Tooltip("... a bright light tops out at this")] public float litMax = 1.6f;
        [Tooltip("No streak within x m of the camera, full at y m (no warp lines at the lens)")] public Vector2 nearFadeM = new Vector2(0.5f, 1.5f);
        [Tooltip("Each streak's own drift off the wind, share of the wind, sideways and along (breaks the 'warp speed' burst)")] [Range(0f, 1f)] public float spread = 0.3f;
        [Tooltip("Near streaks cross the view: +- this share of their speed to the camera's right")] [Range(0f, 1.5f)] public float nearCross = 1.1f;
        [Tooltip("No streak draws longer than this in the world, m (a 20 m/s blizzard drew 0.8 m lines: the warp burst)")] public float streakMaxLenM = 0.15f;
        [Tooltip("Near streaks a second at any intensity, scaled by the dark (1 - day): the lights (head light, fire) need snow close by to show")] public float nearDarkRate = 1800f;
        [Header("Snow inside the sight (the Lead 12-13: the blizzard looked emptiest; snow spread over 40 m in 14 m of fog vanishes)")]
        [Tooltip("From this intensity the streak box shrinks toward the visible distance, so the same count falls where it can be seen")] [Range(0f, 1f)] public float sightFrom = 0.5f;
        [Tooltip("At intensity 1 the box spans this x the fog end, m (x/z); never wider than its own box")] public float sightBoxMul = 2.2f;

        [Header("(c) The near layer: the same streaks, nearer and faster, crossing the view (steps 3-5)")]
        [Tooltip("Starts at this intensity")] [Range(0f, 1f)] public float nearFrom = 0.45f;
        [Tooltip("Near streaks a second at intensity 1")] public float nearHigh = 2500f;
        public Vector2 nearSize = new Vector2(0.012f, 0.024f);
        [Tooltip("The near box in front of the camera, m")] public Vector3 nearBox = new Vector3(7f, 4f, 5f);
        [Tooltip("The box's centre this far in front of the camera, m")] public float nearAhead = 3.5f;
        [Tooltip("Near streaks travel this x the wind")] public float nearSpeed = 1.3f;
        [Tooltip("Largest a near streak may draw, share of the screen (no discs)")] public float nearMaxScreen = 0.012f;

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
        [Tooltip("Sheet streaks a second at full")] public float sheetRate = 4000f;
        [Tooltip("Lifted streaks a second at full")] public float liftRate = 3000f;
        [Tooltip("They start within this of the camera, m (set upwind by their drift)")] public float blowRadiusM = 26f;
        [Tooltip("Only where at least this much loose snow lies, m (no blow off ice, a melted pit or bare ground)")] public float looseMinM = 0.02f;
        [Tooltip("A crest: the ground drops this much in 1.5 m downwind, m (lifts a plume there)")] public float crestDropM = 0.12f;
        [Tooltip("No blow under a roof: a ray up this far (points within roofCheckM only)")] public float roofRayM = 4f;
        public float roofCheckM = 14f;
        public Vector2 sheetSize = new Vector2(0.01f, 0.02f);
        public Vector2 liftSize = new Vector2(0.012f, 0.025f);
        [Range(0f, 1f)] public float sheetAlpha = 0.5f;
        [Range(0f, 1f)] public float liftAlpha = 0.45f;
        public Vector2 sheetLife = new Vector2(0.8f, 1.6f);
        public Vector2 liftLife = new Vector2(1.2f, 2.4f);
        [Tooltip("Lifted snow rises at this x the wind, m/s (min..max)")] public Vector2 liftRise = new Vector2(0.05f, 0.16f);
        [Tooltip("Ground-blown streaks travel this x the wind")] public float blowCarry = 0.8f;

        [Header("(h) Wind sound")]
        [Tooltip("No wind sound exists in the survival scenes yet: SnowIntensity.Value is the hook (0..1) for one")] public bool soundNote = true;
    }
}
