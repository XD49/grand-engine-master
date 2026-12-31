using System;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Move
{
    // One point of the snow curve: at loose snow this deep against the leg (depth / leg), this speed share and this effort.
    [Serializable]
    public struct SnowPoint
    {
        public float ratio, speed, effort;
        public SnowPoint(float r, float s, float e) { ratio = r; speed = s; effort = e; }
    }

    // One mover: the same rules, its own body. Leg = hip height for walkers, ground clearance for a sledge or wheeled box.
    [Serializable]
    public sealed class MoverSpec
    {
        public string name = "player";
        [Tooltip("Hip height (walkers) or ground clearance (box), m: snow depth is measured against this")] public float leg = 0.85f;
        [Tooltip("Firm-ground walk, m/s (people walk 1.4-1.6)")] public float walkSpeed = 1.5f;
        [Tooltip("Firm-ground run, m/s (people run 4-4.6; stamina-limited)")] public float sprintSpeed = 4.0f;
        public bool canSprint = true;
        public float height = 1.8f;
        public float radius = 0.35f;
        [Tooltip("Uphill steeper than this is refused, deg")] public float refuseUpDeg = 38f;
        [Tooltip("Wheels/runners: slope speed loss multiplied by this (1 = like legs)")] public float slopeLossMul = 1f;
        [Tooltip("Track packed: share of the body radius (over 1: the trench is wider than the body, as feet go out to the sides)")] public float trackShare = 1.25f;
        public bool usesStamina = true;
        [Tooltip("S0-MOVE-3 bearing: mass on the snow, kg (0 = not used: sinks to the firm support, as walkers do)")] public float massKg = 0f;
        [Tooltip("S0-MOVE-3 bearing: area it rests on, m2 (runners/base for a sledge, tyre patches for wheels)")] public float contactM2 = 0f;
        [Tooltip("S0-MOVE-4: half the width of what touches the snow (feet apart for walkers, wheel track, runner spread), m. The snow that slows the mover is averaged over this footprint, so brushing a trench wall costs only the share that is in it (0 = half the radius)")] public float footHalfWidth = 0.17f;
        [Tooltip("S0-MOVE-4: half the length of the footprint along the way it goes, m (0 = the half width)")] public float footHalfLength = 0.15f;
        public float FootHalfWidth => footHalfWidth > 0f ? footHalfWidth : radius * 0.5f;
        public float FootHalfLength => footHalfLength > 0f ? footHalfLength : FootHalfWidth;

        public MoverSpec Copy() => (MoverSpec)MemberwiseClone();
    }

    // S0-MOVE-3: how far a load sinks into loose snow by its ground pressure (one curve). Fresh loose snow bears about 1 kPa
    // before it gives much: a loaded pulk (60 kg on 0.8 m2, ~0.7 kPa) rides on top, snowshoes (~4 kPa) sink part way,
    // boots (~15-25 kPa) and small wheels (30+ kPa) go through to firm snow. Walkers keep sinking fully (no mass set).
    [Serializable]
    public sealed class BearingRules
    {
        [Tooltip("Share of the loose snow a load sinks through (0 = rides on top, 1 = down to the firm support) by ground pressure in kPa")]
        public AnimationCurve sinkByKPa = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0.05f), new Keyframe(3f, 0.3f), new Keyframe(8f, 0.75f), new Keyframe(15f, 1f));
    }

    [Serializable]
    public sealed class GroundRules
    {
        [Tooltip("Loose snow over this depth against the leg: no running")] public float runMaxRatio = 0.6f;
        [Tooltip("Speed share and effort by loose snow depth / leg (piecewise linear)")]
        public SnowPoint[] snow =
        {
            new SnowPoint(0f, 1f, 1f),        // firm ground, packed snow
            new SnowPoint(0.18f, 0.8f, 1.5f), // ankle (15 cm on a 0.85 m leg)
            new SnowPoint(0.53f, 0.5f, 4f),   // knee (45 cm)
            new SnowPoint(0.88f, 0.22f, 6.5f),// thigh (75 cm)
            new SnowPoint(1.2f, 0.1f, 9f),    // waist: wallowing
            new SnowPoint(1.6f, 0f, 10f),     // deeper than you are tall at the hip by half: stuck
        };
        [Tooltip("PLAY-FIX-4 (numbers.csv move.snow_loss_share): the share of the loose snow's speed loss that counts for him; 1 = all of it, 0 = none. Speed only: not the effort, not the running limit, not the machines")] [Range(0f, 1f)] public float snowLossShare = 1f;
        [Tooltip("Bare rubble: speed share, effort")] public float rubbleSpeed = 0.85f, rubbleEffort = 1.3f;
        [Tooltip("Bare rock: speed share, effort")] public float rockSpeed = 1f, rockEffort = 1.05f;
        [Tooltip("Under this loose snow the ground kind shows through (ice, rock), m")] public float bareUnder = 0.03f;
        [Tooltip("Firm ground: seconds to reach full speed / to stop")] public float accelTime = 0.18f;
        [Tooltip("Bare ice: seconds to reach full speed")] public float iceAccelTime = 1.6f;
        [Tooltip("Bare ice: seconds to stop from full speed")] public float iceStopTime = 2.4f;
        [Tooltip("Bare ice: body turn, deg/s (firm: the walker's own)")] public float iceTurnDeg = 120f;
        [Tooltip("Deep snow: seconds to reach speed (you push through it)")] public float deepAccelTime = 0.6f;
        [Tooltip("The snow that slows you is read this far past the edge of your own track, m (the next step: breaking trail)")] public float stepAhead = 0.4f;
        [Tooltip("S0-MOVE-4 plough: from this loose depth / leg the body stops stepping over the snow and starts pushing through it (Coder 3's ANIM bodies: 0.31-0.34)")] public float ploughFrom = 0.325f;
        [Tooltip("S0-MOVE-4 plough: fully ploughing from this depth / leg (ANIM: 0.51-0.56)")] public float ploughFull = 0.535f;
        [Tooltip("S0-MOVE-4 plough: extra speed share and effort when fully ploughing, on top of the snow curve (walkers only: legs plough, runners and wheels do not)")] public float ploughSpeed = 0.85f, ploughEffort = 1.2f;
        [Tooltip("S0-MOVE-4: read the loose snow as the average under the mover's footprint (feet width), at the fine layer's 0.1 m where it has a trail; off = one point at the centre and one ahead on the 0.5 m grid (S0-MOVE-3)")] public bool footprintRead = true;
    }

    [Serializable]
    public sealed class SlopeRules
    {
        [Tooltip("Tobler's hiking function strength (3.5 = Tobler): uphill speed share = exp(-k |g + 0.05|) / exp(-k 0.05)")] public float toblerK = 2f;
        [Tooltip("UPHILL-HALF (numbers.csv move.uphill_loss_share): the share of that uphill speed loss that counts, walking and running; 1 = all of it, 0 = none. Not the effort, not a scramble")] [Range(0f, 1f)] public float uphillLossShare = 0.5f;
        [Tooltip("Downhill a little faster: up to this share more")] public float downBonus = 0.15f;
        [Tooltip("Uphill effort per unit of grade (10% grade = +this x 0.1)")] public float upEffortPerGrade = 5f;
        [Tooltip("Downhill effort share")] public float downEffort = 0.8f;
        [Tooltip("Uphill from here it is a scramble, deg")] public float scrambleFromDeg = 32f;
        public float scrambleSpeed = 0.14f, scrambleEffortMul = 1.8f;
        [Tooltip("STAM-1: uphill steeper than this costs more on top: effort x (1 + steepEffortPerDeg x the deg over it)")] public float steepFromDeg = 30f, steepEffortPerDeg = 0.1f;
        [Tooltip("Slopes steeper than this make you slide (snow and soil), deg")] public float slideSnowDeg = 33f;
        public float slideRubbleDeg = 30f, slideRockDeg = 42f;
        [Tooltip("Bare ice slides from here, deg")] public float slideIceDeg = 9f;
        [Tooltip("Deep loose snow holds you: the slide angle rises by this many deg per 10 cm of loose snow")] public float slideHoldPer10cm = 3f;
        [Tooltip("Slide: acceleration down the fall line, m/s^2 per unit of sin(angle)")] public float slideAccel = 6f;
        [Tooltip("Slide: top speed, m/s")] public float slideTop = 9f;
        [Tooltip("Slide: how much of your asked-for move still counts")] public float slideControl = 0.25f;
        [Tooltip("SLOPE-50 (director 12-16): the player's hard uphill cap, deg. Every slope rule of the player (speed curve, scramble, refuse, slide; not bare ice) is stretched by walkCapDeg / the player's refuseUpDeg, so the slowness he had at the old cap is what he gets here and flatter ground is faster. 0 = the old rules")] public float walkCapDeg = 50f;
        [Tooltip("Grade is measured over this many m ahead and behind")] public float probe = 0.75f;
        [Tooltip("The fall line (slides) is measured over this many m each side, so a trench wall is not a slope")] public float fallProbe = 1f;
    }

    // PLAY-1 step 2 (director 12-16): climbing costs stamina by the height gained (flat stays free); the player walks a bit faster
    // to even out the rests; hands on steep rock and loose snow from handsFromDeg to handsToDeg (real degrees, not stretched).
    // Packed snow, ice and scree get no hands (packed snow keeps sliding from 39: spikes fix it later).
    [Serializable]
    public sealed class ClimbRules
    {
        [Tooltip("The player's walk and run speed x this (evens out the time lost resting)")] public float walkSpeedMul = 1.15f;
        [Tooltip("Stamina per metre of height gained (walking, scrambling); 0 = off. 0.5: 100 m up = half the bar")] public float staminaPerMetreUp = 0.5f;
        [Tooltip("Director 12-16: going up gentler than this is free (stamina refills as on the flat), deg")] public float freeDeg = 15f;
        [Tooltip("The height cost fades in from freeDeg (nothing) to this slope (the full staminaPerMetreUp), deg")] public float fullCostDeg = 25f;
        [Tooltip("Exhausted: uphill speed share on slopes over 10 deg (exhaustedSpeed covers the rest)")] public float exhaustedUpShare = 0.35f;
        [Tooltip("Hands on the ground from this slope, deg (real); 0 = no hands state")] public float handsFromDeg = 42f;
        [Tooltip("Hands top, deg (real): steeper is refused. Bare hands 50 (the land's no-gear cap); climbing gear raises it to 60")] public float handsToDeg = 50f;
        [Tooltip("Height gained on hands, m/min: handsRateFrom at handsFromDeg, falling to handsRateTo at handsRateToDeg")] public float handsRateFrom = 12f, handsRateTo = 3f, handsRateToDeg = 60f;
        [Tooltip("Stamina per metre of height on hands = staminaPerMetreUp x this")] public float handsStaminaMul = 2f;
        [Tooltip("ANIM-2e: on hands ground going straight down / level across costs this share of what the same metres along the slope cost going up (0 = free, as before)")] public float handsDownStaminaShare = 0.5f, handsAcrossStaminaShare = 0.5f;
        [Tooltip("Holding still on hands (42 to the hands top) refills at this share of the rest refill; below the hands angle, still = the normal refill")] public float handsRestRegen = 0.3f;
        [Tooltip("PLAY-1 bench snowshoes (G): the loose snow depth that slows you x this while they are on")] public float snowshoeDepthMul = 0.4f;
        [Tooltip("Snowshoes give no help on slopes steeper than this, deg (real snowshoes are poor on steep ground)")] public float snowshoeSlopeMaxDeg = 25f;
    }

    // FALL-1 (director 12-20, the floor that crumbles): a drop hurts. Nothing under freeM; from there it ramps to hurtAt2M at a 2 m
    // drop, then hurtPerM more each metre. Loose snow deeper than softSnowM under the landing takes softShare of it. A dive or a
    // climb (MoveAct busy) is not a fall.
    [Serializable]
    public sealed class FallRules
    {
        [Tooltip("FALL-1: a drop under this hurts nothing, m")] public float freeM = 1.5f;
        [Tooltip("FALL-1: health lost by a 2 m drop (ramps up from the free height)")] public float hurtAt2M = 10f;
        [Tooltip("FALL-1: more health lost for each metre past 2 m")] public float hurtPerM = 10f;
        [Tooltip("FALL-1: loose snow deeper than this under the landing, m, takes this share of the hurt")] public float softSnowM = 0.3f, softShare = 0.5f;
        public float Hurt(float dropM, float looseM)
        {
            if (dropM < freeM) return 0f;
            float h = dropM <= 2f ? hurtAt2M * Mathf.InverseLerp(freeM, 2f, dropM) : hurtAt2M + hurtPerM * (dropM - 2f);
            if (freeM >= 2f) h = hurtAt2M + hurtPerM * Mathf.Max(0f, dropM - 2f);
            return looseM > softSnowM ? h * softShare : h;
        }
    }

    [Serializable]
    public sealed class StaminaRules
    {
        public float max = 100f;
        [Tooltip("Effort you can keep up for ever (a firm walk = 1, ankle snow = 1.5)")] public float sustain = 1.6f;
        [Tooltip("Stamina spent per s per unit of effort over sustain")] public float drain = 0f;
        [Tooltip("Stamina spent per m moved per unit of effort over sustain (added to the per-s drain; 0 = off)")] public float drainPerMetre = 0f;
        [Tooltip("Refill per s standing still (STAM-2, director 12-14: x0.5)")] public float refillRest = 5f;
        [Tooltip("Refill per s while moving at or under sustain (STAM-2: x0.5)")] public float refillMoving = 2f;
        [Tooltip("STAM-2 (director 12-14): after any use (a run, effort or load that drains, a swing) no refill for this long, s; a fire does not skip it")] public float refillDelayS = 2f;
        [Tooltip("Sprint effort multiplier")] public float sprintEffort = 3f;
        [Tooltip("Empty: walk at this share of the speed, no sprint (STAM-1: 1 = a normal walk)")] public float exhaustedSpeed = 1f;
        [Tooltip("Empty until stamina is back to this")] public float recoverAt = 30f;
        [Header("STAM-1 (director 12-14)")]
        [Tooltip("Running costs this much a second, on top of what the ground and the slope cost by the metre (director 12-14: 6.666 = a run from full on flat firm ground lasts 15 s)")] public float runDrainPerS = 6.666f;
        [Tooltip("Carried weight up to this is free, kg")] public float freeKg = 10f;
        [Tooltip("... each kg over it costs this much per m walked")] public float loadPerKgM = 0.09f;
        [Tooltip("A work swing (axe, pick, shovel) costs this; no refill while the swing lasts")] public float swingCost = 9f;
        [Tooltip("Exhausted: work swings take this much longer (1.4 = 40% slower)")] public float exhaustedSwingTimeMul = 1.4f;
        [Tooltip("Near a fire the refill is this many times faster")] public float fireRefillMul = 2f;
        [Tooltip("... near = the fires' felt heat at the body is at least this, deg C (an 8 kW fire: about 2 m from its edge)")] public float fireRefillFromC = 5f;
        [Tooltip("The top of the bar as a share of max by the body's warmth 0..100 (the cold lowers it)")] public AnimationCurve topByWarmth = new AnimationCurve(new Keyframe(0f, 0.6f, 0f, 0.008f), new Keyframe(50f, 1f, 0.008f, 0f), new Keyframe(100f, 1f));
    }

    [Serializable]
    public sealed class PackRules
    {
        [Tooltip("Share of the loose snow pressed down by one pass")] [Range(0f, 1f)] public float passShare = 0.55f;
        [Tooltip("Packed snow thickness per m of loose snow pressed (density ratio)")] [Range(0.1f, 1f)] public float density = 0.4f;
        [Tooltip("The same mover packs the same point again only after this many s (one pass)")] public float passGap = 4f;
        [Tooltip("Snowfall in the test, cm per game hour (falls as loose snow on the packed paths)")] public float fallCmPerHour = 3f;
        [Tooltip("S0-MOVE-3: fine snow points per ground cell for the drawn trench and prints (5 = 0.1 m on the 0.5 m grid)")] [Range(1, 10)] public int fineDiv = 5;
    }

    // MOVE-LOAD: wind along the way you walk and the load you carry. Curves are (x, speed share) points.
    [Serializable]
    public sealed class WindLoadRules
    {
        [Tooltip("Headwind (m/s, the part blowing against the way you walk) -> speed share; a smooth curve through the points, flat past the ends")]
        public Vector2[] headwind = { new Vector2(5f, 1f), new Vector2(10f, 0.9f), new Vector2(15f, 0.7f), new Vector2(20f, 0.45f), new Vector2(25f, 0.3f) };
        [Tooltip("Tailwind (m/s, the part blowing the way you walk) -> speed share; never more than the last point")]
        public Vector2[] tailwind = { new Vector2(5f, 1f), new Vector2(15f, 1.05f) };
        [Tooltip("No running into a headwind this strong or stronger, m/s")] public float noRunHeadwindMs = 18f;
        [Tooltip("...and the run comes back only when the headwind drops under this, m/s (no flicker in gusts)")] public float runBackHeadwindMs = 16f;
        [Tooltip("Carried kg -> speed share; straight lines between the points, flat past the ends")]
        public Vector2[] load = { new Vector2(10f, 1f), new Vector2(30f, 0.75f), new Vector2(50f, 0.5f) };
        [Tooltip("PLAY-FIX-4 (numbers.csv haul.loss_share): the share of the speed loss from what he carries, pulls or drags that counts; 1 = all of it, 0 = none. Speed only: not the stamina, not the no-running weight")] [Range(0f, 1f)] public float lossShare = 1f;
        [Tooltip("No running when carrying more than this, kg")] public float noRunKg = 30f;
        [Tooltip("...and the run comes back only under this, kg")] public float runBackKg = 27f;
        [Tooltip("Snow x wind x load never goes under this share (the body never stops dead); it never makes you faster than the snow alone")] [Range(0.01f, 1f)] public float floor = 0.12f;
    }

    // S0-MOVE tunables. All numbers here; nothing in code.
    [CreateAssetMenu(menuName = "Survival/Move Settings", fileName = "MoveSettings")]
    public sealed class MoveSettings : ScriptableObject
    {
        public GroundRules ground = new GroundRules();
        public SlopeRules slope = new SlopeRules();
        public StaminaRules stamina = new StaminaRules();
        public ClimbRules climb = new ClimbRules(); // PLAY-1 step 2
        public FallRules fall = new FallRules(); // FALL-1
        public PackRules pack = new PackRules();
        public BearingRules bearing = new BearingRules();
        public MoverSpec player = new MoverSpec();
        public WindLoadRules windLoad = new WindLoadRules();
        [Header("S0-MOVE-4: review light")]
        [Tooltip("F8: a bright overcast light with no fog for judging the snow (as Survival_Anim's), else the valley's dusk look")] public bool reviewLightOnStart = true;
        public LookSettings reviewLook = ReviewLookDefaults();
        [Tooltip("Review light: the sun's height and its turn from the camera's view, deg (the sun comes from over the camera's shoulder)")] public float reviewSunPitch = 40f, reviewSunYaw = 35f;
        // Survival_Anim's review light (bright overcast, no fog), with the snow white: snow is white, a little greyer when trodden
        public static LookSettings ReviewLookDefaults() => new LookSettings
        {
            sky = new Color(0.70f, 0.72f, 0.75f), fogStart = 400f, fogEnd = 600f,
            sunColor = new Color(1f, 0.98f, 0.95f), sunIntensity = 1.0f, sunAngles = new Vector2(55f, -35f), ambient = 0.75f, bloom = 0.15f, exposure = 0f,
            snow = new Color(0.86f, 0.87f, 0.89f), frozenSoil = new Color(0.66f, 0.6f, 0.53f), rubble = new Color(0.67f, 0.64f, 0.6f), rock = new Color(0.6f, 0.58f, 0.55f), ice = new Color(0.62f, 0.68f, 0.74f), snowCoverDepth = 0.05f,
        };

        public MoverSpec tallWalker = new MoverSpec { name = "tall walker", leg = 1.6f, walkSpeed = 2.4f, sprintSpeed = 4f, canSprint = false, height = 3.2f, radius = 0.5f, refuseUpDeg = 34f, usesStamina = false , footHalfWidth = 0.3f, footHalfLength = 0.25f };
        public MoverSpec box = new MoverSpec { name = "wheeled box", leg = 0.28f, walkSpeed = 2.5f, sprintSpeed = 2.5f, canSprint = false, height = 1.0f, radius = 0.5f, refuseUpDeg = 22f, slopeLossMul = 1.6f, trackShare = 1f, usesStamina = false, massKg = 150f, contactM2 = 0.04f , footHalfWidth = 0.45f, footHalfLength = 0.25f };
        [Tooltip("S0-MOVE-3: a pulled sledge (pulk): wide and low, rides on loose snow up to its bearing limit")]
        public MoverSpec sledge = new MoverSpec { name = "sledge", leg = 0.3f, walkSpeed = 1.4f, sprintSpeed = 1.4f, canSprint = false, height = 0.45f, radius = 0.45f, refuseUpDeg = 25f, slopeLossMul = 1.6f, trackShare = 1f, usesStamina = false, massKg = 60f, contactM2 = 0.8f , footHalfWidth = 0.4f, footHalfLength = 0.3f };
        [Tooltip("Game time per real second for the snowfall (T cycles x1, x60, x600)")] public float timeScale = 1f;
        [Tooltip("S0-MOVE-2: movers stand on ground + packed snow and sink into loose snow (off = stand on the snow surface, as S0-MOVE)")] public bool sinkIntoLooseSnow = true;
        public Material tallMaterial, boxMaterial, trackMaterial;
        [Tooltip("Drawn over bare ice so it reads before you step on it (glossy, a little darker)")] public Material iceSheenMaterial;
    }
}
