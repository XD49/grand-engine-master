using System;
using UnityEngine;

namespace GE.Survival.Core
{
    // Every tunable of the S0-CORE valley in one asset. Change it in the Inspector while playing:
    // the walker, camera and look read it every frame; a new seed, cell size or snow numbers rebuild the valley.
    [CreateAssetMenu(menuName = "Survival/Valley Settings", fileName = "ValleySettings")]
    public sealed class ValleySettings : ScriptableObject
    {
        public GenerationSettings generation = new GenerationSettings();
        public SnowSettings snow = new SnowSettings();
        public WalkerSettings walker = new WalkerSettings();
        public CameraSettings camera = new CameraSettings();
        public LookSettings look = new LookSettings();
        [Tooltip("The ground's vertex-colour material (GE/Survival/GroundVertexLit)")] public Material groundMaterial;
        [Tooltip("The stand-in body (URP Lit, grey)")] public Material bodyMaterial;
    }

    [Serializable]
    public sealed class GenerationSettings
    {
        [Min(1)] public int seed = 1;
        [Tooltip("Ground cell size in metres (0.5 or 1 to compare)")] [Range(0.25f, 2f)] public float cellSize = 0.5f;
        [Tooltip("Chunk size in metres: one mesh + collider each, rebuilt when its cells change")] [Min(4f)] public float chunkSize = 32f;
    }

    [Serializable]
    public sealed class SnowSettings
    {
        [Tooltip("Snow depth on flat frozen ground, m")] public float flatDepth = 0.35f;
        [Tooltip("Snow depth on rubble/scree before slope, m")] public float rubbleDepth = 0.15f;
        [Tooltip("Snow depth on rock before slope, m")] public float rockDepth = 0.03f;
        [Tooltip("Snow starts to slide off from this slope, degrees")] public float holdFromDeg = 25f;
        [Tooltip("No snow holds at or above this slope, degrees")] public float holdToDeg = 50f;
        [Tooltip("Hollows fill with this share of their depth below the smoothed land")] [Range(0f, 1.5f)] public float hollowFill = 0.8f;
        [Tooltip("How wide the land is smoothed to find hollows, m")] public float hollowRadius = 4f;
        [Tooltip("The most snow a hollow adds, m")] public float hollowMax = 1.2f;
        [Tooltip("Drift banks on the gentle side, m at most")] public float driftMax = 0.6f;
        // S0-SNOW-MERGE: born-drifted snow (Coder 3's BornDrift on this valley). On: the even cover by kind and slope is blown by
        // one prevailing wind for some hours before the player arrives, instead of the hand-made hollows and banks above.
        [Tooltip("Start with born-drifted snow (BornDrift); off = the hand-made hollows and drift banks")] public bool born = false;
        [Tooltip("Born snow: the prevailing wind blows TOWARD this compass yaw, deg (0 = +z, up the valley; 90 = +x)")] public float bornWindTowardDeg = 90f;
        [Tooltip("Born snow: the prevailing wind over open ground, m/s")] public float bornWindMs = 12f;
        public BornDriftSettings bornDrift = new BornDriftSettings { hours = 4f, packedBase = new PackedBaseSettings { depth = 0.15f } };
    }

    [Serializable]
    public sealed class WalkerSettings
    {
        public float walkSpeed = 2.6f;
        public float sprintSpeed = 4.6f;
        [Tooltip("Seconds to reach full speed / stop")] public float accelTime = 0.18f;
        public float gravity = 20f;
        public float turnSpeedDeg = 540f;
        [Tooltip("Snow under this depth does not slow you, m (a knee)")] public float kneeDepth = 0.5f;
        [Tooltip("At this snow depth and deeper you are at the slowest, m (a waist)")] public float waistDepth = 1.0f;
        [Tooltip("Speed share at waist-deep snow")] [Range(0.05f, 1f)] public float deepSnowFactor = 0.4f;
        [Tooltip("BIOME-1 wade: open water under this depth does not slow you, m")] public float wadeFreeDepth = 0.15f;
        [Tooltip("At this water depth and deeper you are at the slowest, m")] public float wadeDeepDepth = 0.8f;
        [Tooltip("Speed share wading at that depth")] [Range(0.05f, 1f)] public float wadeFactor = 0.35f;
        [Header("Wet (ICE-WET-1): any body in water gets wet; wet feels colder; it dries by heat, very slowly in the open")]
        [Tooltip("Standing in water this deep (or deeper: fallen in) soaks you fully, m; shallower water wets you by its share")] public float wetFullDepth = 1.2f;
        [Tooltip("How fast water soaks you, wet share per s")] public float wetInPerS = 0.5f;
        [Tooltip("Fully wet feels this much colder, deg C (a share of it when partly wet)")] public float wetChillC = 15f;
        [Tooltip("Drying in the open with no heat, wet share per s (0.0015: about 11 min from soaked)")] public float dryOpenPerS = 0.0015f;
        [Tooltip("Extra drying per deg C of heat at the body (a fire), wet share per s")] public float dryPerHeatC = 0.0015f;
        public float height = 1.8f;
        public float radius = 0.35f;
        public float slopeLimitDeg = 45f;
        public float stepOffset = 0.3f;
        [Tooltip("The way out (CLIMB-SPEED-1): when he asks to walk and Unity's controller holds him still although the way is free, the step is made once more without the controller's own push. Off: not in the game yet")] public bool wayOut;
    }

    [Serializable]
    public sealed class CameraSettings
    {
        // the old game's CAM-1 third-person framing, by value
        public float back = 1.85f;
        public float right = 0.4f;
        public float up = 1.8f;
        public float fov = 70f;
        public float startPitchDeg = 12f;
        public float minPitchDeg = -40f;
        public float maxPitchDeg = 70f;
        [Tooltip("Mouse degrees per pixel")] public float mouseSens = 0.12f;
        [Tooltip("At a full sprint the camera pulls back by this share")] public float sprintBack = 0.1f;
        [Tooltip("At a full sprint the field of view opens by this many degrees")] public float sprintFov = 5f;
        public float castRadius = 0.2f;
    }

    [Serializable]
    public sealed class LookSettings
    {
        // the old game's ring 1 dusk + fog, by value
        public Color sky = new Color(0.16f, 0.19f, 0.24f);
        [Tooltip("Fog is clear to here, m")] public float fogStart = 11f;
        [Tooltip("Everything is the sky colour from here, m")] public float fogEnd = 77f;
        public Color sunColor = new Color(0.72f, 0.8f, 1f);
        public float sunIntensity = 0.35f;
        public Vector2 sunAngles = new Vector2(40f, -30f);
        [Tooltip("Ambient = sky x this")] public float ambient = 1.2f;
        public float bloom = 1.2f;
        public float exposure = 0.55f;
        public Color snow = new Color(0.9f, 0.91f, 0.94f);
        public Color frozenSoil = new Color(0.66f, 0.6f, 0.53f);   // SMOOTH-1: grey-brown frozen earth, not near-black
        public Color rubble = new Color(0.67f, 0.64f, 0.6f);
        public Color rock = new Color(0.6f, 0.58f, 0.55f);
        public Color ice = new Color(0.6f, 0.66f, 0.72f);
        [Tooltip("Snow covers the ground colour fully at this depth, m")] public float snowCoverDepth = 0.2f;
    }
}
