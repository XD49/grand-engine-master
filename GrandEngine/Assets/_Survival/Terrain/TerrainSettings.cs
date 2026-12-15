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
    // BIOME-1 (12-15): the land is the LD's valley (land rules v03); the wedges of TERRAIN-1c stay as the other choice
    public enum LandShape { Valley = 0, Wedges = 1 }

    [System.Serializable]
    public sealed class TerrainShape
    {
        [Tooltip("Valley: the LD's valley with its river, pond and sub-biomes (BIOME-1). Wedges: TERRAIN-1c's wedges round a basin")] public LandShape form = LandShape.Valley;
        public ValleyShape valley = new ValleyShape();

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

    // BIOME-1: every number of the valley, live (change it in Play and the land is made again round the player). Start values are
    // the LD's (ld_land_rules_v02.py gen_valley), except the pond (the Lead: about 120 m long) and the wade water.
    [System.Serializable]
    public sealed class ValleyShape
    {
        [Header("The coarse map")]
        [Tooltip("The map made per seed round the pond, m across: the river, creeks, water and sub-biomes live inside it")] public float mapSize = 2048f;
        [Tooltip("Its cell, m")] public float mapCell = 4f;

        [Header("The valley")]
        [Tooltip("Half the floor's width, m")] public float floorHalfWidth = 250f;
        [Tooltip("How much the floor's half width wobbles, m")] public float floorWobble = 55f;
        [Tooltip("Over this length along the valley, m")] public float wobbleLength = 187f;
        [Tooltip("The floor's rise up the valley from the pond (m per m)")] public float riseUp = 0.011f;
        [Tooltip("The floor's rise down the valley past the pond (m per m)")] public float riseDown = 0.005f;
        [Tooltip("The wall: height per m past the floor")] public float wallLinear = 0.10f;
        [Tooltip("The wall: height per m squared past the floor (it steepens)")] public float wallSquare = 0.0016f;
        [Tooltip("The steeper wall's share (the seed picks between)")] public Vector2 steepSide = new Vector2(0.9f, 1.3f);
        [Tooltip("The gentler wall's share")] public Vector2 gentleSide = new Vector2(0.55f, 0.8f);
        [Tooltip("The walls level off toward this height, m (0 = never)")] public float wallTop = 380f;
        [Tooltip("Rolling hills, m (they grow on the walls)")] public float hillsM = 1.3f;
        [Tooltip("Their size, m")] public float hillsSize = 250f;
        [Tooltip("Rough detail on the walls, share of the wall height")] public float roughShare = 0.15f;
        [Tooltip("Its size, m")] public float roughSize = 90f;
        [Tooltip("BIOME-1: the rough and the hills stop growing with the wall this far past the floor's edge, m (the LD's rule covers their 1 km map; past it the wall goes on smooth to a plain rim)")] public float wallNoiseReachM = 250f;

        [Header("The river (frozen)")]
        [Tooltip("It starts this far up the valley from the pond, m")] public float riverTopU = 900f;
        [Tooltip("A point of its line every, m")] public float riverStep = 1.5f;
        [Tooltip("Its big bends: share of the floor's half width")] public float meanderShare = 0.4f;
        [Tooltip("Their length (per radian), m")] public float meanderLength = 75f;
        [Tooltip("Small wiggles, m")] public float wiggleM = 18f;
        [Tooltip("Their length (per radian), m")] public float wiggleLength = 31f;
        [Tooltip("The channel sits this far under the floor, m")] public float channelDepth = 1.5f;
        [Tooltip("Its flat (ice) half width, m")] public float channelFlatM = 6f;
        [Tooltip("The banks rise this much per m (to the power below)")] public float bankRise = 0.06f;
        [Tooltip("The banks' power")] public float bankPower = 1.3f;
        [Tooltip("The channel is carved within this distance, m")] public float carveWithin = 30f;
        [Tooltip("BIOME-1: it leaves the pond and ends this far down the valley, m (negative: past the pond)")] public float riverEndU = -900f;
        [Tooltip("Its water in the channel, m deep")] public float riverDepth = 0.6f;
        [Tooltip("Below the pond it falls this much per m from the pond's level (an outlet gorge into the rising floor)")] public float riverFall = 0.002f;
        [Tooltip("The outlet gorge's banks are carved within this distance, m")] public float gorgeWithin = 60f;
        [Tooltip("ICE-WET-1: the river frozen over between its open stretches (director 12-15: partly open)")] public bool riverIce = true;
        [Tooltip("Its ice, m thick")] public float riverIceThickness = 0.15f;
        [Tooltip("It stays open where it falls this steeply (m per m) or more: fast water")] public float riverOpenSlope = 0.02f;
        [Tooltip("Riffles: this share of its length is open (fast, shallow stretches)")] [Range(0f, 1f)] public float riffleShare = 0.25f;
        [Tooltip("Riffles: their size along the valley, m")] public float riffleSizeM = 60f;

        [Header("The big pond (the spawn's; open water, you wade)")]
        [Tooltip("Its centre along the valley from the valley's middle, m")] public Vector2 pondOffsetU = new Vector2(-90f, -40f);
        [Tooltip("...and across, m")] public Vector2 pondOffsetV = new Vector2(-50f, 50f);
        [Tooltip("Half its length, m (the seed picks between)")] public Vector2 pondRadiusLong = new Vector2(55f, 65f);
        [Tooltip("Half its width, m")] public Vector2 pondRadiusShort = new Vector2(28f, 36f);
        [Tooltip("How much its shore wobbles (share)")] public float pondEdgeWobble = 0.15f;
        [Tooltip("Its water level under the floor at its centre, m")] public float pondBelowFloor = 0.4f;
        [Tooltip("Its deepest water, m (wading depth)")] public float pondDepth = 0.9f;
        [Tooltip("The bank eases down to the water over this, m")] public float bankM = 8f;
        [Tooltip("The spawn stands this far out from the shore, m")] public float spawnFromShore = 12f;
        [Tooltip("ICE-WET-1: the pond frozen over (director 12-15: ponds frozen, thin at the edge)")] public bool pondIce = true;

        [Header("Oxbows and the beaver pond (open water)")]
        [Tooltip("Oxbow ponds: crescents outside river bends")] public int oxbows = 2;
        [Tooltip("An oxbow's radius, m")] public float oxbowRadius = 26f;
        [Tooltip("Half its width, m")] public float oxbowWidth = 5f;
        [Tooltip("Its centre stands this far out from the bend, m")] public float oxbowOut = 34f;
        [Tooltip("Its water under the floor, m")] public float oxbowBelowFloor = 0.6f;
        [Tooltip("Its deepest water, m")] public float oxbowDepth = 0.6f;
        [Tooltip("The beaver pond's radius, m (0 = none)")] public float beaverRadius = 16f;
        [Tooltip("Its water above the lowest ground there, m")] public float beaverAboveLow = 0.5f;
        [Tooltip("Its deepest water, m")] public float beaverDepth = 0.8f;
        [Tooltip("ICE-WET-1: the oxbows frozen over")] public bool oxbowIce = true;
        [Tooltip("ICE-WET-1: the beaver pond frozen over")] public bool beaverIce = true;
        [Tooltip("Ice in the middle of still water, m thick (real world: ~10 cm carries a walking person, under 5 cm does not)")] public float iceThickness = 0.3f;
        [Tooltip("At the shore it is this share of that")] [Range(0f, 1f)] public float iceEdgeShare = 0.25f;
        [Tooltip("Open water within this distance of where moving water enters or leaves, m")] public float iceMouthOpenM = 6f;
        [Tooltip("...then the ice thickens to full over this distance, m")] public float iceMouthThinM = 25f;
        [Tooltip("Snow on ice is this share of the land's (the wind sweeps the flat)")] [Range(0f, 1f)] public float iceSnowShare = 0.4f;
        [Tooltip("Wind-swept bare patches: this share of the ice (toward the middle)")] [Range(0f, 1f)] public float iceBareShare = 0.3f;
        [Tooltip("...their size, m")] public float iceBareSizeM = 18f;
        [Tooltip("Ice under the walkable 5 cm + this, m, carries no snow (thin ice reads dark)")] public float iceThinBareM = 0.05f;

        [Header("Side creeks (ravines down the walls)")]
        [Tooltip("How many")] public int creeks = 3;
        [Tooltip("They start this far past the floor's edge, m")] public float creekStartBeyondFloor = 230f;
        [Tooltip("A ravine's half width, m")] public float ravineWidth = 22f;
        [Tooltip("Its depth, m")] public float ravineDepth = 6f;
        [Tooltip("...plus this much per m up the wall")] public float ravineGrow = 0.08f;

        [Header("The wind field")]
        [Tooltip("The regional wind's bearing (toward), deg; -1 = the seed picks")] public float regionalWindDeg = -1f;
        [Tooltip("Near the floor it runs down the valley; this high above the floor it is the regional wind, m")] public float windBlendM = 60f;
        [Tooltip("Stronger by this share per 100 m above the floor")] public float windGainPer100m = 0.5f;
        [Tooltip("How much the weather's wind at the player bends toward the field (0 = the weather's own, 1 = the field's)")] [Range(0f, 1f)] public float windBend = 0.7f;

        [Header("The far land (BIOME-1: the valley read from its floor)")]
        [Tooltip("The far land never fogs out more than this share (1 = all the way): the walls stay as dark shapes through the haze")] [Range(0f, 1f)] public float farHazeMax = 0.8f;
        [Tooltip("Far land colour times this on the valley sides and ravines (dark wooded/rocky walls)")] [Range(0f, 1f)] public float farSideTone = 0.6f;
        [Tooltip("...on spruce islands")] [Range(0f, 1f)] public float farSpruceTone = 0.45f;
        [Tooltip("...on the burned forest")] [Range(0f, 1f)] public float farBurnedTone = 0.8f;

        public SubBiomeRules subs = new SubBiomeRules();
    }

    // BIOME-1: the sub-biome rules (land rules v03, Part B), live. Priority where they overlap: water, river, ravine, valley side,
    // wet flats, spruce island, open bog, burned forest (the default).
    [System.Serializable]
    public sealed class SubBiomeRules
    {
        [Header("R river and ice edge")]
        [Tooltip("Within this of the river line, m")] public float riverWithinM = 13f;
        [Tooltip("Wind share")] public float windRiver = 1.3f;
        [Header("G ravine and side creek")]
        [Tooltip("Within this of a creek, m")] public float ravineWithinM = 16f;
        [Tooltip("...and this far up the wall past the floor, m")] public float ravineFromWallM = 8f;
        [Tooltip("Wind share")] public float windRavine = 0.3f;
        [Header("V valley side and scree")]
        [Tooltip("Steeper than, deg")] public float sideFromDeg = 15f;
        [Tooltip("...or higher above the floor than, m")] public float sideAboveM = 25f;
        [Tooltip("Wind share")] public float windSide = 1.1f;
        [Header("W wet flats and ponds")]
        [Tooltip("Within this of open water, m")] public float wetWithinM = 55f;
        [Tooltip("...at most this above the floor, m")] public float wetMaxAboveM = 1.5f;
        [Tooltip("...flatter than, deg")] public float wetMaxDeg = 3f;
        [Tooltip("Wind share")] public float windWet = 0.9f;
        [Tooltip("Wind share on the open water")] public float windWater = 1.2f;
        [Header("S unburned spruce island")]
        [Tooltip("The share of the map that is NOT island-prone (the shelter field's cut)")] [Range(0f, 1f)] public float islandQuantile = 0.74f;
        [Tooltip("Blob size of the shelter field, m")] public float islandSize = 250f;
        [Tooltip("None within this of the spawn, m")] public float islandFromSpawnM = 36f;
        [Tooltip("The first island is this far from the spawn, m")] public float firstIslandM = 58f;
        [Tooltip("Flatter than, deg")] public float islandMaxDeg = 22f;
        [Tooltip("Wind share")] public float windSpruce = 0.4f;
        [Header("O open bog and meadow")]
        [Tooltip("Flatter than, deg")] public float openMaxDeg = 5f;
        [Tooltip("Further than this from the river, m")] public float openFromRiverM = 50f;
        [Tooltip("Further than this from open water, m")] public float openFromWaterM = 40f;
        [Tooltip("At least this far inside the floor's edge, m")] public float openInsideFloorM = 20f;
        [Tooltip("Wind share")] public float windOpen = 1.2f;
        [Header("B burned forest (the default)")]
        [Tooltip("Wind share")] public float windBurned = 0.8f;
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
