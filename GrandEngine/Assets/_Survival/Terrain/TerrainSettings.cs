using UnityEngine;

namespace GE.Survival.Terrain
{
    // TERRAIN-1 (director's starter terrain plan, 14 Dec): the settings of the generated ground. Everything under "Shape" is live:
    // change it in Play and the land is made again (a short pause). The generator has no map size: the patch is only how much of
    // it is held in the one 0.5 m grid now; the far land beyond it comes from the same rules.
    [CreateAssetMenu(menuName = "Survival/Terrain settings", fileName = "TerrainSettings")]
    public sealed class TerrainSettings : ScriptableObject
    {
        [Header("Seed")]
        [Tooltip("The land's seed. The same seed always makes the same land (gates and his A/B walks use fixed seeds)")] public int seed = 1;
        [Tooltip("Play: a new seed each time Play starts (off = the seed above)")] public bool newSeedEachPlay;

        [Header("The patch held in the grid (not live)")]
        [Tooltip("Metres across, centred on the start; the walkable land (the grid). The far land goes on past it")] public float patchSize = 1024f;
        [Tooltip("Ground cell, m")] public float cellSize = 0.5f;
        [Tooltip("Drawn chunk, m")] public float chunkSize = 32f;
        [Tooltip("Ground chunks are drawn and collided within this distance of the player, m")] public float drawRadius = 128f;
        [Tooltip("...and dropped past this distance, m")] public float dropRadius = 176f;
        [Tooltip("The far land is drawn to this distance from the start, m")] public float farRadius = 3000f;
        [Tooltip("TERRAIN-1b: the ground is a window that follows the player (any distance; changes kept when you leave and come back). Off = the one patch above")] public bool streamWindow;
        [Tooltip("TERRAIN-1b: the window is this many chunks a side (16 x 32 m = 512 m)")] public int windowChunks = 16;

        public TerrainShape shape = new TerrainShape();
    }

    [System.Serializable]
    public sealed class TerrainShape
    {
        [Header("The valley floor (the start is its centre and lowest point)")]
        [Tooltip("Half the floor's width, m (100 = a floor about 200 m across)")] public float floorRadius = 100f;
        [Tooltip("The floor is this many times longer along the valley than across it")] [Range(1f, 3f)] public float floorStretch = 1.6f;
        [Tooltip("How far the floor's edge wanders in and out, m")] public float floorWobble = 45f;
        [Tooltip("How uneven the floor's outline is (bays and points), share of its width")] [Range(0f, 0.6f)] public float floorOutline = 0.3f;
        [Tooltip("The start sits this far below the floor's edge, m (the bowl)")] public float bowlDepth = 3f;
        [Tooltip("Floor swells and hollows: height from the lowest hollow to the highest swell, m (none right at the start)")] public float rollHeight = 6f;
        [Tooltip("Floor swells and hollows: spacing, m (smaller ones of half and a quarter come with them)")] public float rollSize = 45f;

        [Header("The climb out (walls)")]
        [Tooltip("Height gained over the climb range, m")] public float climbHeight = 260f;
        [Tooltip("Some directions climb higher (mountains), some lower (passes, other valleys): the climb varies by this share")] [Range(0f, 1f)] public float climbVariety = 0.45f;
        [Tooltip("Distance beyond the floor over which the climb happens, m")] public float climbRange = 900f;
        [Tooltip("Climb shape: x = share of the climb range walked, y = share of the climb height. Steep early = walls that rise suddenly")]
        public AnimationCurve climbCurve = new AnimationCurve(new Keyframe(0f, 0f, 0f, 0.5f), new Keyframe(0.03f, 0.05f, 3f, 3f), new Keyframe(0.15f, 0.42f, 1.4f, 1.4f), new Keyframe(0.45f, 0.7f, 0.6f, 0.6f), new Keyframe(1f, 1f, 0.5f, 0.3f));

        [Tooltip("Share of the floor's edge that is a steep wall; the rest climbs gradually (side valleys, ramps, fans)")] [Range(0f, 1f)] public float wallShare = 0.5f;
        [Tooltip("Gradual ways out on foot (side valleys / ramps) around the floor")] [Range(0, 6)] public int waysOut = 3;
        [Tooltip("On a way out the land climbs this share as fast as on a wall")] [Range(0.1f, 1f)] public float rampGentle = 0.28f;
        [Tooltip("The low outlet (where water will leave): width of its notch, m (0 = none). Its floor stays above the start")] public float outletWidth = 34f;
        [Tooltip("Far from the floor the land keeps rising and gets rougher: ridges and detail grow by this share per climb range")] [Range(0f, 2f)] public float reliefGrowth = 0.8f;

        [Header("Ridges (the ridge map)")]
        [Tooltip("Ridge height as a share of the climb height")] [Range(0f, 1f)] public float ridgeAmount = 0.4f;
        [Tooltip("Spacing of ridges, m")] public float ridgeSize = 650f;
        [Tooltip("x = ridge value (0 valley line .. 1 ridge crest), y = height share. Pull the right end up for sharper crests")]
        public AnimationCurve ridgeCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.6f, 0.25f), new Keyframe(1f, 1f, 2.5f, 2.5f));

        [Header("Rough or worn (the erosion map)")]
        [Tooltip("Size of the worn and rough areas, m")] public float erosionSize = 700f;
        [Tooltip("x = erosion (0 rough .. 1 worn smooth), y = how much rough detail shows")]
        public AnimationCurve erosionCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(0.5f, 0.6f), new Keyframe(1f, 0.1f));
        [Tooltip("Rough detail height, m")] public float detailHeight = 9f;
        [Tooltip("Rough detail size, m")] public float detailSize = 110f;

        [Header("Cliffs and rock")]
        [Tooltip("How much of the slopes break into cliff bands (0 none .. 1 most)")] [Range(0f, 1f)] public float cliffAmount = 0.4f;
        [Tooltip("Height of one cliff band, m")] public float cliffStep = 16f;
        [Tooltip("How sheer the cliff faces are (higher = steeper faces, flatter ledges)")] [Range(1f, 8f)] public float cliffSharpness = 4f;
        [Tooltip("Ground steeper than this is rock, deg")] public float rockFromDeg = 42f;
        [Tooltip("Ground steeper than this is rubble, deg")] public float rubbleFromDeg = 30f;

        [Header("Pockets on the way up: flat shelves (plateaus, hanging valleys) and lower hollows (other valleys)")]
        [Tooltip("How often pockets appear (0 never .. 1 often)")] [Range(0f, 1f)] public float pocketFrequency = 0.4f;
        [Tooltip("Size of a pocket, m")] public float pocketSize = 260f;
        [Tooltip("How deep a lower pocket sinks, m")] public float pocketDepth = 30f;
        [Tooltip("Share of pockets that are flat shelves (the rest are lower hollows)")] [Range(0f, 1f)] public float shelfShare = 0.55f;
        [Tooltip("Flat shelves settle to steps of this height, m")] public float shelfStep = 12f;
    }
}
