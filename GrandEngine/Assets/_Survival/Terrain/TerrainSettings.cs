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

    // TERRAIN-1c (director 14 Dec): the land round the start is split into 4-5 uneven wedges by angle; the seed picks the widths
    // and which landform sits in each. Every seed has at least one open mountain foot, one cliff face and one valley, and at
    // least three wedges that lead out on foot. Each landform has its own few fields (the foldouts below).
    [System.Serializable]
    public sealed class TerrainShape
    {
        [Header("Wedges round the start")]
        [Tooltip("How many wedges (4-5)")] [Range(4, 5)] public int wedges = 5;
        [Tooltip("How uneven the wedge widths are (0 even .. 1 very uneven)")] [Range(0f, 1f)] public float wedgeUneven = 0.7f;
        [Tooltip("Width of the blend between two wedges, m (wider = softer meeting)")] public float borderWidth = 220f;
        [Tooltip("How far the wedge borders bend, m")] public float borderWarp = 300f;

        [Header("Rough detail and ground kinds")]
        [Tooltip("Rough detail height, m (each landform takes its own share)")] public float detailHeight = 6f;
        [Tooltip("Rough detail size, m")] public float detailSize = 110f;
        [Tooltip("Ground steeper than this is rock, deg")] public float rockFromDeg = 42f;
        [Tooltip("Ground steeper than this is rubble, deg")] public float rubbleFromDeg = 30f;

        public HomeBasin homeBasin = new HomeBasin();
        public MountainFoot mountainFoot = new MountainFoot();
        public CliffFace cliffFace = new CliffFace();
        public WideValley wideValley = new WideValley();
        public NarrowPass narrowPass = new NarrowPass();
    }

    [System.Serializable]
    public sealed class HomeBasin
    {
        [Tooltip("The home basin: the low sheltered start area. Its mean radius, m")] public float meanRadius = 160f;
        [Tooltip("How much the rim's distance changes by bearing (0 round .. 1 very uneven; 0.45 = about 70-90 m from the start on the near side, 250-300 m on the far side)")] [Range(0f, 1f)] public float rimIrregularity = 0.45f;
        [Tooltip("Swells and hollows on its floor, m (keep it buildable: mostly under 8 deg)")] public float floorUnevenness = 3f;
        [Tooltip("The start's offset from the basin's centre, share of the radius")] [Range(0f, 0.8f)] public float startOffset = 0.2f;
    }

    [System.Serializable]
    public sealed class MountainFoot
    {
        [Tooltip("The open mountain foot: a broad bare slope walkable from the floor to high ground. Its usual slope, deg")] public float bodyDeg = 15f;
        [Tooltip("The climb starts flat at the rim and reaches the body slope this far out, m")] public float climbFrom = 150f;
        [Tooltip("Steeper steps up the slope per 500 m")] public float stepsPer500 = 7f;
        [Tooltip("A step's steepest, deg (keep at or under 30: snow slides from 33)")] public float stepDeg = 27f;
        [Tooltip("A step's length up the slope, m (each varies about half either way)")] public float stepLength = 10f;
        [Tooltip("Share of step pieces that are there (the rest are gaps to walk round)")] [Range(0f, 1f)] public float stepCover = 0.6f;
        [Tooltip("A step piece's length along the contour, m (each varies half either way; ends taper)")] public float stepWidth = 45f;
        [Tooltip("The height it levels off at, m")] public float topHeight = 320f;
    }

    [System.Serializable]
    public sealed class CliffFace
    {
        [Tooltip("The cliff: height of its one face, m (varies 0.7-1.3 along it)")] public float faceHeight = 45f;
        [Tooltip("How sheer the face is on average, deg")] public float faceDeg = 75f;
        [Tooltip("The face stands this far beyond the floor, m (varies along it)")] public float faceFrom = 60f;
        [Tooltip("Width of the rubble apron at its foot, m")] public float apronWidth = 45f;
    }

    [System.Serializable]
    public sealed class WideValley
    {
        [Tooltip("The wide valley: floor width, m (it widens and narrows as it goes)")] public float width = 240f;
        [Tooltip("How its floor climbs, deg")] public float floorDeg = 2.5f;
        [Tooltip("Height of its sides, m")] public float sideHeight = 170f;
        [Tooltip("How far it bends from a straight line, m")] public float wander = 140f;
    }

    [System.Serializable]
    public sealed class NarrowPass
    {
        [Tooltip("The narrow valley / pass: floor width, m")] public float width = 45f;
        [Tooltip("How its floor climbs to the saddle, deg")] public float floorDeg = 5f;
        [Tooltip("Height of its sides, m")] public float sideHeight = 220f;
        [Tooltip("The saddle (its highest point) this far beyond the floor, m; past it the floor falls a little")] public float saddleAt = 650f;
    }
}
