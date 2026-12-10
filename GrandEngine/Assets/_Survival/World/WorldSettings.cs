using System;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.World
{
    // Every S0-WORLD tunable on one asset; change it in the Inspector while playing (a new seed, cell size, shape, snow or
    // placement number regrows the world around the player).
    [CreateAssetMenu(menuName = "GE Survival/World Settings", fileName = "WorldSettings")]
    public sealed class WorldSettings : ScriptableObject
    {
        public WorldGenSettings generation = new WorldGenSettings();
        public ShapeSettings shape = new ShapeSettings();
        public SnowSettings snow = new SnowSettings();
        public ThingSettings things = new ThingSettings();
        public LakeSettings lake = new LakeSettings();
        public BornSnowSettings bornSnow = new BornSnowSettings();
        public WorldDriftSettings worldDrift = new WorldDriftSettings(); // WORLD-DRIFT: the slow coarse drift over the born square
        public StreamSettings stream = new StreamSettings();
        public SaveSettings save = new SaveSettings();
        public WalkerSettings walker = new WalkerSettings();
        public CameraSettings camera = new CameraSettings();
        public LookSettings look = new LookSettings();
        [Tooltip("Ground vertex-colour material (GE/Survival/GroundVertexLit)")] public Material groundMaterial;
        [Tooltip("Trees and rocks (vertex colour, instanced)")] public Material thingMaterial;
        [Tooltip("Open lake water")] public Material waterMaterial;
        [Tooltip("The far land past the loaded pieces")] public Material farMaterial;
        public Material bodyMaterial;
    }

    [Serializable]
    public sealed class WorldGenSettings
    {
        [Min(1)] public int seed = 1;
        [Tooltip("Ground cell size, m")] [Range(0.25f, 2f)] public float cellSize = 0.5f;
        [Tooltip("A piece is made on its own from the seed and its place, m")] [Min(16f)] public float pieceSize = 64f;
        [Tooltip("Meshes inside a piece (one collider each, rebuilt on an edit), m")] [Min(8f)] public float chunkSize = 32f;
        [Tooltip("The world is this wide and long, centred on 0, m")] [Min(256f)] public float worldSize = 2048f;
    }

    [Serializable]
    public sealed class ShapeSettings
    {
        [Tooltip("Valleys running north-south (2 or 3)")] [Range(2, 3)] public int valleys = 3;
        [Tooltip("Ridge top over the valley floor, m")] public float ridgeHeight = 70f;
        [Tooltip("Ridge top wander, m")] public float ridgeNoise = 18f;
        [Tooltip("Valley floor half width, m (varies by noise up to +60%)")] public float floorHalfWidth = 26f;
        [Tooltip("Gentle side width, m")] public float gentleWidth = 190f;
        [Tooltip("Steep side width, m")] public float steepWidth = 75f;
        [Tooltip("Steep side bench height, m")] public float benchStep = 6f;
        [Tooltip("Valley floor rise from south to north end, m")] public float floorRise = 22f;
        [Tooltip("Meander of a valley's line, m")] public float meander = 160f;
        [Tooltip("The mountain wall at the map edge: how wide, m")] public float wallWidth = 220f;
        [Tooltip("The mountain wall: how high, m")] public float wallHeight = 150f;
        [Tooltip("Small ground detail, m")] public float detail = 1.2f;
        [Tooltip("Rock from this slope, degrees")] public float rockFromDeg = 42f;
        [Tooltip("Rubble from this slope, degrees")] public float rubbleFromDeg = 26f;
    }

    [Serializable]
    public sealed class ThingSettings
    {
        [Tooltip("One tree may stand in each square this wide, m")] [Min(1.5f)] public float treeSpacing = 4f;
        [Tooltip("Tree chance in the best sheltered low ground")] [Range(0f, 1f)] public float treeDensity = 0.75f;
        [Tooltip("No tree on a slope steeper than this, degrees")] public float treeMaxSlopeDeg = 30f;
        [Tooltip("One rock may lie in each square this wide, m")] [Min(2f)] public float rockSpacing = 7f;
        [Tooltip("Rock chance on rubble ground")] [Range(0f, 1f)] public float rockDensity = 0.35f;
        [Tooltip("Reach of the fell key (E), m")] public float reach = 3f;
        [Tooltip("Seconds a felled tree takes to fall")] public float fallSeconds = 1.2f;
    }

    [Serializable]
    public sealed class LakeSettings
    {
        [Tooltip("Lake length along its valley, m (half)")] public float halfLength = 110f;
        [Tooltip("Lake water over the valley floor there, m")] public float level = 3.2f;
        [Tooltip("Lake depth in the middle, m")] public float depth = 4.5f;
        [Tooltip("Thinnest ice, m")] public float iceMin = 0.1f;
        [Tooltip("Thickest ice, m")] public float iceMax = 0.6f;
        [Tooltip("Snow on the ice, m")] public float snowOnIce = 0.08f;
        [Tooltip("Hole radius of the break key (B), m")] public float holeRadius = 1.4f;
        [Tooltip("Open water freezes this many metres per minute")] public float refreezePerMinute = 0.04f;
        [Tooltip("Speed-up for the refreeze (to watch it)")] [Min(0f)] public float refreezeSpeed = 1f;
    }

    [Serializable]
    public sealed class StreamSettings
    {
        [Tooltip("Pieces with any part this close are loaded, m")] public float loadRadius = 128f;
        [Tooltip("Pieces wholly farther than this are dropped, m")] public float unloadRadius = 200f;
        [Tooltip("Ready pieces put into the scene per frame (main-thread work)")] [Range(1, 8)] public int integratePerFrame = 1;
        [Tooltip("Pieces made at once on worker threads")] [Range(1, 8)] public int workers = 3;
        [Tooltip("Far land cell, m (the cheap silhouette past the loaded pieces)")] public float farCell = 16f;
        [Tooltip("The far land sits this much under the real ground, m")] public float farDrop = 2.5f;
    }

    [Serializable]
    public sealed class SaveSettings
    {
        [Tooltip("File name under the persistent data folder")] public string slot = "world";
        [Tooltip("Load the slot on entering Play")] public bool loadOnStart = true;
        [Tooltip("Save the slot on leaving Play")] public bool saveOnExit = true;
    }
}
