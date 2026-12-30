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
        [Header("SIZE-C (director 12-17: the 2.5 look; drawn + collided only, the play numbers unchanged; read at Play start)")]
        [Tooltip("On: trees, wood and rocks drawn and collided at the factors below (off = as before)")] public bool sizeC;
        [Tooltip("Wood thickness x (standing trees, every wood piece: drawn, rested, collided)")] public float sizeCWood = 2f;
        [Tooltip("Standing trees' height x (drawn + collided; 1 = the fall matches the wood it leaves, Lead 12-17; the felled wood keeps the sim's length)")] public float sizeCTall = 1f;
        [Tooltip("Edge rocks + boulders x (drawn + collided; cobbles stay)")] public float sizeCRock = 2.5f;
        [Header("The ground's look")]
        [Header("ROCK-1 (Lead 12-17, PULL-1 ruling 1): steep ground draws as dark bare rock (the ground shader, by slope); guesses")]
        public bool rockOn;
        [Tooltip("Bare rock starts at / is full at this slope, deg (Lead: above ~40)")] public float rockFromDeg = 36f, rockFullDeg = 46f;
        public Color rockColour = new Color(0.27f, 0.26f, 0.25f);
        [Tooltip("How much of the day air's lift the rock keeps off (1 = stays its own dark)")] [Range(0f, 1f)] public float rockKeepDark = 0.85f;
        [Header("PULL-1 (director 12-17): the start at a scouted site, the fog it starts with")]
        [Tooltip("THE PULL-1 SWITCH (menu Survival/Loop/Start: ...): on = the new site at startSiteM with its rock, fog step, clear-day look and expedition; off = the old camp at the world's middle, the e12f993e game")] public bool startSiteOn;
        public Vector2 startSiteM = new Vector2(-264f, -128f);
        [Tooltip("New site only, the LOW fog: its floor over the start's ground height, m (full below), and the metres over that it thins to nothing; guesses")] public float siteFogFloorM = -10f, siteFogThinM = 110f;
        [Tooltip("New site only: Unity's distance haze start / end, m (far ridges tint toward the sky colour by distance, still a shape at 3 km); guess")] public Vector2 siteHazeM = new Vector2(150f, 5200f);
        [Tooltip("New site only: the day fog's distances times this (Lead 12-17: clear day = a thin haze growing with distance, no close fog); guess")] public float siteSightMul = 3f;
        [Tooltip("FAST-1 (director 12-17: more fog up high, on the sky too): the sky's veil share; the least share the low fog keeps high up (ridges paler); guesses")] public float siteSkyVeil = 0.45f, siteRidgeVeil = 0.35f;
        [Tooltip("The fog step at the start (F8 still steps it): 0 = the day fog below, 1 = the plain fog of stepFogM")] public int fogStepAtStart;
        [Tooltip("F8's second step: a plain linear fog, start / full white, m (Night1's was 4-38; Lead 12-17 PULL-1: full white at ~90-120 m)")] public Vector2 stepFogM = new Vector2(4f, 38f);
        [Header("Day fog (FOG-DAY 2, director 12-17; Camp/DayFog draws it; all live)")]
        [Tooltip("On: the two-part day fog below (off = the weather's own sight)")] public bool dayFogOn;
        [Tooltip("Near fade: the fog starts here, m (0 = at the eye: the body keeps a light fog)")] public float fogClearM = 0f;
        [Tooltip("Near fade: the low start reaches fogLowShare here, m (straight from fogClearM)")] public float fogLowM = 10f;
        [Tooltip("Near fade: the share at fogLowM (0.10 = 10 %; about 3 % at the body, 3 m)")] [Range(0f, 0.45f)] public float fogLowShare = 0.10f;
        [Tooltip("Near fade: half gone here, m")] public float fogHalfM = 30f;
        [Tooltip("Near fade: 90 % gone here, m")] public float fogNinetyM = 45f;
        [Tooltip("Near fade: the tail's level is reached here, m (the tail starts)")] public float fogKneeM = 60f;
        [Tooltip("The tail's fog share (0.98 = shapes you are not sure of)")] [Range(0.9f, 1f)] public float tailFog = 0.98f;
        [Tooltip("The tail end drifts between this ...")] public float tailNearM = 60f;
        [Tooltip("... and this, m (fully gone past it)")] public float tailFarM = 250f;
        [Tooltip("The drifting banks' size, m (the wind carries them over the player: banks come from windward)")] public float tailDriftM = 600f;
        [Tooltip("The banks' own slow change with no wind, s (a full change takes about this x 2-3)")] public float tailDriftS = 100f;
        [Tooltip("Lifts a game day (1 = one; below 1 = that chance a day)")] public float liftsPerDay = 1f;
        [Tooltip("A lift lasts this long, s (ramps included)")] public float liftS = 50f;
        [Tooltip("... ramping in and out over this, s")] public float liftRampS = 12f;
        [Tooltip("In a lift the far land shows through this fog share (never a clear horizon)")] [Range(0.9f, 1f)] public float liftHaze = 0.975f;
        [Tooltip("Weather: the weather's own day sight at which the curve is as set, m (the start's snowfall)")] public float weatherRefSightM = 35f;
        [Tooltip("Weather: at this sight (the worst blizzard) the curve is worstScale and there is no tail, m")] public float weatherWorstSightM = 15f;
        [Tooltip("Weather: the curve's scale at the worst (0.31: gone by about 15 m)")] [Range(0.1f, 1f)] public float worstScale = 0.31f;
        [Header("LOOK-N1 (director 12-17): the game's look instead of the judging look (Survival_Loop; the test scenes keep the judging one)")]
        [Tooltip("On: the land is lit and graded by 'look' below (Night1's values); the fog distances stay the judging ones (FOG-DAY 2 works on them)")] public bool gameLook = false;
        public GE.Survival.Core.LookSettings look = new GE.Survival.Core.LookSettings();
        [Tooltip("SNOW-N1 (Lead 12-17): born snow on open ground, m, all of it (0 = the scene's own, 0.2 loose)")] public float bornSnowM = 0f;
        [Tooltip("SNOW-N1: of that, the packed crust at the bottom, m (Night1: 0.15 under 0.20 loose)")] public float bornPackedM = 0f;
        [Tooltip("PIT-LIGHT (director 12-17): by day bare ground takes this share of the snow's air-colour lift (0 = the old dark soil)")] [Range(0f, 1f)] public float bareDayShare = 0.7f;
        [Tooltip("Bare frozen soil's colour, where no snow covers it (Lead 12-17: dark cold grey-brown, was a judging pale 0.76); read when the land is drawn")] public Color bareSoil = new Color(0.22f, 0.21f, 0.20f);

        [Header("The patch held in the grid (not live)")]
        [Tooltip("Metres across, centred on the start; the walkable land (the grid). The far land goes on past it")] public float patchSize = 1024f;
        [Tooltip("Ground cell, m")] public float cellSize = 0.5f;
        [Tooltip("Drawn chunk, m")] public float chunkSize = 32f;
        [Tooltip("Ground chunks are drawn and collided within this distance of the player, m")] public float drawRadius = 128f;
        [Tooltip("...and dropped past this distance, m")] public float dropRadius = 176f;
        [Tooltip("The far land is drawn to this distance from the start, m")] public float farRadius = 3000f;
        [Tooltip("FAR-1: by day the haze is total at farRadius x this (the far land's edge never shows; under 1 for a walker away from the start)")] [Range(0.5f, 1f)] public float farFogShut = 0.85f;
        [Tooltip("TERRAIN-1b: the ground is a window that follows the player (any distance; changes kept when you leave and come back). Off = the one patch above")] public bool streamWindow;
        [Tooltip("TERRAIN-1b: the window is this many chunks a side (16 x 32 m = 512 m)")] public int windowChunks = 16;
        [Tooltip("LAND-KEEP-1: a restart (Alt+R, a death) with the same seed and shape keeps the land's seed-made part (valley map, base ground, water sheets, far land); snow, digging, trails, trees, fires and all else are fresh. Off: the land is made again each time, as before")] public bool keepLandOnRestart = false; // OFF in the trunk (Lead 12-29) until one real window restart test on the home desktop
        [Tooltip("LAND-12K-1 cut 2, only with land12k on (today's land never keeps a net): a start takes its river net from this PC's disk when this very net was made here before (the same numbers, checked), else makes it and keeps it (about 35 MB, the newest 4). Off: the net is made at every start")] public bool keepNetOnDisk = true;

        public TerrainShape shape = new TerrainShape();

        // LAND-12K-1: the start place for a seed, the one place everything asks (the walker, the crash, the camp's cold floor). Never keep it across seeds
        public Vector2 StartPlaceM(int seed) => !startSiteOn ? Vector2.zero : shape.valley.land12k ? LandGeo.On && shape.valley.deadForest && shape.valley.fromNet ? LandGeo.StartOf(seed, ValleyMap.WindTowardOf(shape.valley, seed)) : Land12k.StartM(seed) : startSiteM;
        /// <summary>The bare land the game makes from a seed: the shape at the game's own scale. For tools and gates, so none keeps its own copy of the scale</summary>
        /// <summary>The settings a start plays with: these, or with land.biomes_by_land on a copy with the 12 km land and its forest on. The asset itself is never changed</summary>
        public TerrainSettings ForSwitches()
        {
            var v = shape.valley; if (!LandGeo.On || !v.fromNet || (v.land12k && v.deadForest)) return this;
            var c = Instantiate(this); c.name = name; c.shape.valley.land12k = c.shape.valley.deadForest = true; Debug.Log("LAND GEO: the switch land.biomes_by_land puts him on the 12 km land with its forest"); return c;
        }
        public TerrainGen GameLand(int seed) => WithForest(new TerrainGen(seed, shape) { Scale = shape.valley.land12k ? 1f : TerrainOne.Scales[0], KeepFloorM = shape.valley.land12k ? 0f : TerrainOne.ScaleKeepFloorM[0] });
        /// <summary>The dead forest on a land, when its switch is on (made once; the game's land and the tools' go through here)</summary>
        public TerrainGen WithForest(TerrainGen g) { if (g.Valley != null) { if (!shape.valley.deadForest) g.Valley.Forest = null; else if (g.Valley.Forest == null) { var row = ForestRow.Of("dead_tree"); if (row != null) g.Valley.Forest = new DeadForest(g.Valley, g.Seed, StartPlaceM(g.Seed), row, g.Valley.Geo); } } return g; }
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
        [Header("VALLEY-NET-1 stage B: the land from the river net (off = the hand-built valley; numbers are guesses)")]
        [Tooltip("Make the land from the river net (5 km, rivers cutting rising ground, then the glacier rule) instead of the hand-built valley")] public bool fromNet = false;
        [Tooltip("MOUNTAIN-1: the numbers block copied from the land tuner page (Copy settings), pasted here; empty = the built-in numbers. Only the net part is read (the seed and walk cap stay where they are)")]
        [TextArea(2, 8)] public string netJson = "";
        [Header("LAND-12K-1: the 12 km land (Land12k.cs). Off = today's land, bit for bit")]
        [Tooltip("The Level Designer's round 12 km land with the one massif, in place of the 5 km land. Its numbers are in Land12k.cs; netJson is not read. Needs fromNet")] public bool land12k = false;
        [Tooltip("The detailed map with land12k on, m across (water, creeks and sub-biomes live inside it)")] public float land12kMapM = 4096f;
        [Header("LAND-12K-1 stage 3: the dead tree forest (DeadForest.cs). Off = no forest, any land as it was")]
        [Tooltip("The dead tree forest stands round the start, placed by rule and seed; works on today's land and on the 12 km one")] public bool deadForest = false;
        [Tooltip("The start pond's half length, m (the seed picks between)")] public Vector2 netPondLong = new Vector2(30f, 60f);
        [Tooltip("...its half width, m")] public Vector2 netPondShort = new Vector2(14f, 28f);
        [Tooltip("A river's meander, a share of its flat floor's half width")] public float netMeanderShare = 0.35f;
        [Tooltip("...its wavelength, times that half width")] public float netMeanderWave = 2.2f;
        [Tooltip("...the wavelength kept between, m (no run straight for more than about half the top)")] public Vector2 netMeanderWaveM = new Vector2(60f, 200f);
        [Tooltip("...it eases in over this from each end of a line (a junction), m")] public float netMeanderEndsM = 80f;
        [Tooltip("Net lakes: water deeper than this, m")] public float netLakeMinDepth = 0.4f;
        [Tooltip("WIDTH-1 (director 12-15): a line's half width, channel and water grow with sqrt(drained area) through the river's at netRiverArea, never narrower downstream; river/creek/ravine are labels by area only (off: B2's classes)")] public bool netWidthFromArea = true;
        [Tooltip("B2 (guess): a net line is the river where it is its valley's main line and drains this much, m2")] public float netRiverArea = 8e6f;
        [Tooltip("B2 (guess): ...a creek where it drains this much (main line or one step off it), m2; less = a dry ravine")] public float netCreekArea = 1.5e6f;
        [Tooltip("B2 (guess): a creek's flat half width, m (small to big)")] public Vector2 netCreekHalfM = new Vector2(1f, 2f);
        [Tooltip("B2 (guess): a creek's channel under its floor, m")] public float netCreekDepth = 0.8f;
        [Tooltip("B2 (guess): a creek's water, m deep")] public float netCreekWater = 0.3f;
        [Tooltip("B2 (guess): a dry ravine's half width, m")] public float netRavineHalfM = 10f;
        [Tooltip("B2 (guess): a dry ravine's depth, m")] public float netRavineDepth = 3f;
        [Tooltip("B2 (guess): no water where the bed falls this steeply or more (m per m): an iced ravine")] public float netDrySlope = 0.12f;
        [Tooltip("B2 (guess): the start pond stays this far from the river, m (past its own radius)")] public float netPondFromRiverM = 60f;
        [Tooltip("B2 (guess): ...and no further than this past that, m (the pond stays by the main valley)")] public float netPondRiverBandM = 200f;

        [Header("The valley")]
        [Tooltip("Half the floor's width, m")] public float floorHalfWidth = 170f;
        [Tooltip("How much the floor's half width wobbles, m")] public float floorWobble = 55f;
        [Tooltip("Over this length along the valley, m")] public float wobbleLength = 187f;
        [Tooltip("The floor's rise up the valley from the pond (m per m)")] public float riseUp = 0.011f;
        [Tooltip("The floor's rise down the valley past the pond (m per m)")] public float riseDown = 0.005f;
        [Tooltip("The wall: height per m past the floor")] public float wallLinear = 0.10f;
        [Tooltip("The wall: height per m squared past the floor (it steepens)")] public float wallSquare = 0.0016f;
        [Tooltip("The steeper wall's share (the seed picks between; and picks which side is steep)")] public Vector2 steepSide = new Vector2(0.9f, 1.3f);
        [Tooltip("The gentler wall's share")] public Vector2 gentleSide = new Vector2(0.55f, 0.8f);
        [Tooltip("The walls level off toward this height, m (0 = never)")] public float wallTop = 380f;
        [Header("VALLEY-NATURAL-1: a glacial valley, not a channel")]
        [Tooltip("The valley's middle line bends off straight by up to this, m (so the view up and down it closes)")] public float bendM = 150f;
        [Tooltip("...over this length, m")] public float bendLength = 700f;
        [Tooltip("The floor pinches and opens by this share of its width")] [Range(0f, 0.6f)] public float pinchShare = 0.3f;
        [Tooltip("...over this length, m")] public float pinchLength = 600f;
        [Tooltip("...not within this of the pond (eased in), m")] public float pinchClearM = 250f;
        [Tooltip("A basin round the pond: the floor this much wider each side there, m")] public float basinM = 50f;
        [Tooltip("...fading over this along the valley, m")] public float basinLengthM = 350f;
        [Tooltip("Each wall's foot wanders in lobes and bays by up to this, m (its own per side)")] public float lobeM = 110f;
        [Tooltip("...the broad lobes this long, m")] public float lobeLengthM = 550f;
        [Tooltip("Spurs: one chance per this much of the valley on each side, m")] public float spurEveryM = 280f;
        [Tooltip("...the chance")] [Range(0f, 1f)] public float spurChance = 0.55f;
        [Tooltip("...how far one pushes the wall's foot into the floor, m")] public Vector2 spurInM = new Vector2(50f, 120f);
        [Tooltip("...its half width along the valley, m")] public Vector2 spurHalfWidthM = new Vector2(40f, 80f);
        [Tooltip("The steep wall's cliff bands: band height, m")] public float cliffBandM = 28f;
        [Tooltip("...the cliff's share of a band (the rest a ledge)")] [Range(0.05f, 1f)] public float cliffShare = 0.3f;
        [Tooltip("...how strongly (0 = smooth wall)")] [Range(0f, 1f)] public float cliffAmount = 0.7f;
        [Tooltip("The gentle wall's benches: band height, m")] public float benchBandM = 40f;
        [Tooltip("...the riser's share of a band (the rest a bench)")] [Range(0.05f, 1f)] public float benchShare = 0.5f;
        [Tooltip("...how strongly")] [Range(0f, 1f)] public float benchAmount = 0.55f;
        [Tooltip("Bands come and go in stretches this long, m")] public float bandStretchM = 400f;
        [Tooltip("...and tilt by this share of a band")] public float bandTilt = 0.6f;
        [Tooltip("Floor relief: knolls up to this high, m")] public float knollM = 12f;
        [Tooltip("...their size, m")] public float knollSizeM = 140f;
        [Tooltip("...the share of the floor they rise on")] [Range(0f, 1f)] public float knollShare = 0.3f;
        [Tooltip("An old river terrace: the floor steps up this much away from the river, m")] public float terraceM = 2.5f;
        [Tooltip("...this far from the river (it wanders between), m")] public Vector2 terraceFromRiverM = new Vector2(55f, 140f);
        [Tooltip("...its riser's width, m")] public float terraceRiserM = 10f;
        [Tooltip("A moraine hump across the valley, m high")] public float moraineM = 6f;
        [Tooltip("...its half width, m")] public float moraineWidthM = 30f;
        [Tooltip("...where along the valley (the seed picks), m")] public Vector2 moraineU = new Vector2(380f, 650f);
        [Tooltip("Broad rolling on the floor, up to this high, m")] public float rollM = 6f;
        [Tooltip("...its size, m")] public float rollSizeM = 220f;
        [Tooltip("No relief within the pond's reach plus this, m (the start stays flat)")] public float reliefClearM = 90f;
        [Tooltip("Rolling hills, m (they grow on the walls)")] public float hillsM = 1.3f;
        [Tooltip("Their size, m")] public float hillsSize = 250f;
        [Tooltip("Rough detail on the walls, share of the wall height")] public float roughShare = 0.15f;
        [Tooltip("Its size, m")] public float roughSize = 90f;
        [Tooltip("BIOME-1: the rough and the hills stop growing with the wall this far past the floor's edge, m (the LD's rule covers their 1 km map; past it the wall goes on smooth to a plain rim)")] public float wallNoiseReachM = 250f;

        [Header("The river (frozen)")]
        [Tooltip("It starts this far up the valley from the pond, m")] public float riverTopU = 900f;
        [Tooltip("A point of its line every, m")] public float riverStep = 1.5f;
        [Tooltip("Its big bends: share of the floor's half width")] public float meanderShare = 0.55f;
        [Tooltip("Their length (per radian), m")] public float meanderLength = 110f;
        [Tooltip("VALLEY-NATURAL-1: its bends ease in over this from the pond, m (it curves in and out, no straight run)")] public float riverEaseM = 150f;
        [Tooltip("Small wiggles, m")] public float wiggleM = 5f;
        [Tooltip("Their length (per radian), m")] public float wiggleLength = 31f;
        [Tooltip("The channel sits this far under the floor, m")] public float channelDepth = 1.5f;
        [Tooltip("Its flat (ice) half width, m")] public float channelFlatM = 6f;
        [Tooltip("The banks rise this much per m (to the power below)")] public float bankRise = 0.06f;
        [Tooltip("The banks' power")] public float bankPower = 1.3f;
        [Tooltip("The channel is carved within this distance, m (its banks rise until they meet the floor; VALLEY-NATURAL-1: wide, so a raised floor never stands as a step)")] public float carveWithin = 150f;
        [Tooltip("BIOME-1: it leaves the pond and ends this far down the valley, m (negative: past the pond)")] public float riverEndU = -900f;
        [Tooltip("Its water in the channel, m deep")] public float riverDepth = 0.6f;
        [Tooltip("Below the pond it falls this much per m from the pond's level (an outlet gorge into the rising floor)")] public float riverFall = 0.002f;
        [Tooltip("The outlet gorge's banks are carved within this distance, m")] public float gorgeWithin = 150f;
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
        [Tooltip("The bank eases down to the water over this, m")] public float bankM = 14f;
        [Tooltip("VALLEY-NATURAL-1: by water the born snow thins to none at the waterline over this much rise of the bank, m (a lip, not a wall)")] public float shoreLipH = 0.3f;
        [Tooltip("The spawn stands this far out from the shore, m")] public float spawnFromShore = 12f;
        [Tooltip("START-W (Lead 12-16): the spawn stands at least this high over the start pond's water (it steps further out along its bearing, up to 40 m), m; a home at the water's level loses its snow to the shore lip")] public float spawnAboveWaterM = 1.5f;
        [Tooltip("HOME-A (Lead 12-17): the spawn is exactly the net's start (the page dot): no start pond is dug; the nearest water is the home lake or the main river")] public bool netHomeAtStart = false;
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
        [Tooltip("...their size, m")] public float iceBareSizeM = 35f;
        [Tooltip("...streaked along the wind: this many times longer than wide")] public float iceStreak = 3f;
        [Tooltip("Thin ice keeps this share of the ice's snow (a dusting: it does not read as open water)")] [Range(0f, 1f)] public float iceThinDust = 0.3f;
        [Tooltip("Ice under the walkable 5 cm + this, m, carries no snow (thin ice reads dark)")] public float iceThinBareM = 0.05f;

        [Header("Side creeks (ravines down the walls)")]
        [Tooltip("How many (the last below the pond when 3 or more; sides alternate)")] public int creeks = 4;
        [Tooltip("They start this far past the floor's edge, m (VALLEY-NATURAL-1: past the wall's top, so each runs down a side valley)")] public float creekStartBeyondFloor = 650f;
        [Tooltip("Each leans down the valley by this share of its length (it joins at a slant)")] public float creekLean = 0.3f;
        [Tooltip("...and bows sideways up to this, m")] public float creekBowM = 120f;
        [Tooltip("...and meanders by this, m")] public float creekMeanderM = 30f;
        [Tooltip("...per radian along it, m")] public float creekMeanderLengthM = 40f;
        [Tooltip("The side valley's half width at its mouth, m")] public float sideValleyHalfM = 60f;
        [Tooltip("...widening this much per m up it")] public float sideValleyGrow = 0.4f;
        [Tooltip("Its floor rises this much per m up it")] public float sideValleyRise = 0.09f;
        [Tooltip("Its flat floor: this share of its half width")] [Range(0f, 0.9f)] public float sideValleyFlatShare = 0.35f;
        [Tooltip("The ravine stops deepening this far up, m")] public float ravineGrowReachM = 150f;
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
