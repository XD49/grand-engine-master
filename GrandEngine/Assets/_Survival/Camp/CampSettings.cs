using UnityEngine;

namespace GE.Survival.Camp
{
    // CAMP-B (Lead 12-17): the camp round home on the river land, all live. Distances from the fire unless said.
    [CreateAssetMenu(menuName = "GE/Survival/Camp Settings")]
    public sealed class CampSettings : ScriptableObject
    {
        [Header("The land side (the camp never across the water)")]
        [Tooltip("Bearings tried round home for the land side")] public int bearings = 36;
        [Tooltip("Each bearing is walked this far out for water, m")] public float landLookM = 160f;
        [Tooltip("Ground steeper than this along a bearing ends it, deg")] public float landSteepDeg = 25f;

        [Header("The burnt patch (hands-only tier 0)")]
        public int burntCount = 7;
        [Tooltip("Past the fire, from / to, m")] public float burntFromM = 6f, burntToM = 15f;
        [Tooltip("Spread either side of the land side, deg")] public float burntSpreadDeg = 50f;

        [Header("The thin dead trees (the night's snags), from the fire, m (Lead 12-17: from 30 m)")]
        public float[] thinDeadM = { 31f, 36f, 42f, 48f, 54f, 60f, 68f, 78f, 90f, 104f, 120f, 138f }; // FAST-1 (director 12-17): x2 thin trees within 150 m
        [Tooltip("FAST-1: the pieces lying under each snag and stand tree, times this")] public int piecesMul = 2;
        [Tooltip("WOOD-PLENTY-1 (director 12-17): wood lasts x this in the fire for the same warmth (WoodFireSettings.fuelLastsMul; 1 = the fire model as measured 12-12)")] public float fuelLastsMul = 3f;

        [Tooltip("WIND-1 (director 12-18): wind steals the fire's heat and eats its wood unless blocked; the start's rock bank; heard/seen shelter")] public WindSettings wind = new WindSettings();
        [Tooltip("FROZEN-1 (director 12-18): the world 4 colder, the first clothes from frozen dead soldiers (off: FREE-DAY-1's warm day)")] public FrozenSettings frozen = new FrozenSettings();

        [Header("The big trees (director 12-17: two near, the way the burnt arc goes)")]
        [Tooltip("One big tree at each of these distances from the fire, m")] public float[] bigAtM = { 20f, 35f };
        [Tooltip("Each one's distance may be off by up to this, m")] public float bigBandM = 3f;
        [Tooltip("Spread either side of the burnt arc's middle (upwind), deg")] public float bigSpreadDeg = 25f;
        [Tooltip("No closer than this to a burnt tree, a thin dead tree or the other big tree, m (guess)")] public float bigClearM = 4f;
        [Tooltip("Butt / top thickness, cm; height, m (guess)")] public float bigButtCm = 30f, bigTopCm = 8f, bigH = 14f;

        [Header("Tier 0 (director 12-17): one thin dead tree lying whole by the fire, the first haul")]
        public bool lyingTree = true;
        [Tooltip("PLAIN-BODY (director 12-17): the player drawn as the plain grey mannequin (AnimSettings' \"Mannequin\": no hood, no pack mesh, one flat grey material; the same skeleton, clips and code), not the hooded figure. Off = AnimSettings.defaultBody")]
        public bool plainBody = true;
        public string plainBodyName = "Mannequin";
        [Tooltip("CATCH-3 (Lead 12-17): a dragged stem let go with an end this far past a live fire pit's edge (or nearer) slides its end onto the hot wood in the pit, m (0 off)")]
        public float pitPullM = 0.5f;
        [Tooltip("The whole lying tree keeps between these distances from the fire, m")] public float lyingFromM = 5f, lyingToM = 8f;
        [Tooltip("Its size: the night's thin dead tree (a snag) when there is one, else these: butt / top cm, length m (guess)")] public float lyingButtCm = 15f, lyingTopCm = 5f, lyingLenM = 7f;
        [Tooltip("No closer than this to a burnt tree's foot, m")] public float lyingClearM = 1.5f;

        [Header("Tier 0: the cobbles by the fire (the first is 2-3 m from it, the rest within cobblesNearM)")]
        public float firstCobbleFromM = 2f, firstCobbleToM = 3f, cobblesNearM = 10f;

        [Header("The stones by home (set by hand through ItemsRig; the cobbles go by the fire, above)")]
        [Tooltip("From / to home, m")] public float stonesFromM = 18f, stonesToM = 38f;
        public int cobbles = 3, edgeRocks = 1, reedTufts = 3;
        [Tooltip("Item rows")] public string cobbleId = "cobble", edgeRockId = "edge_rock", reedsId = "reeds";
        [Tooltip("Kept this far from water, m")] public float stonesDryM = 3f;

        [Header("The first frame")]
        [Tooltip("Camera pitch at the start (down, deg; the usual start is the camera's own startPitchDeg)")] public float startPitchDeg = 22f;
        [Tooltip("The start: he stands this far back from the fire along the wind line, m")] public float startBackM = 2.3f;
        [Tooltip("... and this far to the side, so the fire shows beside his body, m")] public float startSideM = 1.3f;
        [Tooltip("Items of these ids are hidden in this scene (boughs hang on spruces the land draws as bare poles: a floating blob; the boulder stand-in, a flat grey sphere, reads as a disc in the air until its art comes)")] public string[] hideItemIds = { "boughs" }; // the boulder shows since SIZE-C (Lead 12-17): x2.5, sunk a third

        [Header("PULL-1 (Lead 12-17): the expedition test round the camp (Expedition.cs); guesses unless said")]
        public bool expedition = true;
        [Tooltip("Boulders in the maze (Lead: 12-20)")] public int mazeCount = 16;
        [Tooltip("The maze boulders' grey (the rock's family) and how tall their snow cap is, share of the boulder's height; guesses")] public Color boulderGrey = new Color(0.45f, 0.445f, 0.44f);
        [Range(0.1f, 0.9f)] public float capShare = 0.45f;
        [Tooltip("Their flat light lift (emission share of the colour), so they sit in the grey day like the ground; guess")] public float boulderLift = 0.55f;
        [Tooltip("The maze's middle from the fire, toward the nearest wall, m")] public float mazeAtM = 22f;
        [Tooltip("Gap between neighbours, min / max, m (Lead: 0.8-1.5)")] public Vector2 mazeGapM = new Vector2(0.8f, 1.5f);
        [Tooltip("Each boulder's scale on top of the x2.5 row (Lead: x1.5-x3.5 = 0.6-1.4); each is also squashed / stretched and tilted")] public Vector2 mazeScale = new Vector2(0.6f, 1.4f);
        [Tooltip("A x2.5 boulder's half width before that, m (its collider: 4.8 x 4.4)")] public float mazeHalfM = 2.3f;
        [Tooltip("Dead-end pockets, their distance from the maze middle and their floor's half width, m; the cluster's width, m (Lead: 15-20)")] public int mazePockets = 3;
        public float mazePocketM = 8f, mazeFloorM = 1.0f, mazeAcrossM = 26f;
        [Tooltip("The far light: nearest / wanted / farthest from the fire, m (Lead: 150-250)")] public Vector3 lightM = new Vector3(150f, 200f, 250f);
        [Tooltip("Its pole, m")] public float lightPoleM = 6f;
        [Tooltip("The blink: on, then off, s (Lead 12-17: ~2 on / 3 off)")] public float blinkOnS = 2f, blinkOffS = 3f;
        [Tooltip("The glow's strength and size (world m per m away: it keeps about the same size on screen)")] public float glowAlpha = 0.9f, glowSizePerM = 0.06f; // x5 (Lead 12-17)
        public Color lightColour = new Color(1f, 0.78f, 0.5f);
        [Tooltip("Its point light at night (lights the pole's foot)")] public float lightIntensity = 4f;
        [Tooltip("The buried box: nearest / wanted / farthest from the fire, m (Lead: 60-100)")] public Vector3 boxM = new Vector3(60f, 80f, 100f);
        [Tooltip("BOX-LOOT-1: which kind of box (the word in box_pools.csv and box_items.csv) the one buried by the crash is")] public string boxKind = "first";
        [Tooltip("BOX-RULES-1: a box keeps this far off the wreck's pieces, its fires and the ring its finds lie in, m (stand-in)")] public float boxWreckOffM = 15f;
        [Tooltip("BOX-LOOT-1: when no spot passes in boxM, the ring is widened by this much at a time, at most to the second number, m (guesses)")] public Vector2 boxWidenM = new Vector2(50f, 300f);
        public Vector3 boxSize = new Vector3(1.0f, 0.45f, 0.7f);
        [Tooltip("Snow over its top, m (Lead: 0.4-0.6); the hump feathers out over this, m")] public float buryM = 0.5f, humpFeatherM = 2f;
        [Tooltip("The hum: Sound's clip id (Resources/Sfx), and the stand-in until it lands (a real recording, pitched)")] public string humClip = "hum_buried_loop", humStandIn = "wind_light_loop";
        public float humStandInPitch = 0.45f, humVol = 0.9f;
        [Tooltip("Heard out to, m (Lead: ~40); muffled to this low-pass while buried, Hz")] public float humHeardM = 40f, humBuriedHz = 700f;
        [Tooltip("Hand dig (hold Z): one scoop every s, this deep, over this radius, m")] public float scoopS = 0.35f, scoopM = 0.07f, scoopRadiusM = 0.6f;
        [Tooltip("PLAY-FIX 12-19: aim at the box within this many degrees of the camera's flat heading and this many m (flat) to get its hint; hold F digs it out, then opens it")] public float boxAimDeg = 16f; public float boxReachM = 2.6f;
        [Tooltip("PLAY-FIX: the cobbles lie this far to the box's sides, m (not in its aim)")] public float landmarkSideM = 1.9f;
        [Tooltip("PLAY-FIX 12-19: hold F this long on the dug-out box to open it (the lid swings up, the lamp comes to the hands), s")] public float boxOpenHoldS = 0.8f;
        [Tooltip("The lamp: range m (Lead: 8-10), intensity, colour")] public float lampRangeM = 9f, lampIntensity = 3f;
        public Color lampColour = new Color(1f, 0.86f, 0.62f);
        [Tooltip("FREE-DAY-1: the things lying on the snow by the buried box on arrival (item ids)")] public string[] landmarkItems = { "cobble", "cobble", "cobble" };
        [Tooltip("FREE-DAY-1 (Lead 12-17): the box's end stands this far out of the snow, m, tilted by boxTiltDeg")] public float boxOutM = 0.25f, boxTiltDeg = 18f;
        [Tooltip("FREE-DAY-1: the churned snow over the box: width, m; its lumps and hollows, m; the colour goes to the thrown clods")] public float patchM = 2.2f, patchLiftM = 0.07f;
        public Color patchColour = new Color(0.64f, 0.67f, 0.72f);
        [Tooltip("FREE-DAY-1 (Lead 12-17): the steam wisp from the box's slit: puffs a second, colour (alpha = how thick), share of the wind it leans with; the slit's light at night")]
        public float steamRate = 14f; public Color steamColour = new Color(0.98f, 0.99f, 1f, 0.26f); public float steamWindShare = 0.5f, slitNightLight = 0.8f, steamNightOver = 1.8f, steamNightLeft = 0.6f, steamNightM = 110f, steamFoot = 2f; /* the boxes of the world: this many times thicker at the foot, 1 = as thin as the first box's wisp */ // Lead 12-17: light, small, a tight group (the edge rock read as a black ball)
        [Tooltip("FAST-1 (director 12-17): the weak hand light owned from the start (U): range m, cone deg, intensity; the box lamp is the better one; guesses")] public float handRangeM = 7f, handConeDeg = 32f, handIntensity = 2.2f;

        [Header("The scorch in a fire's melt pit (PitScorch, drawing only)")]
        [Tooltip("The pit's middle is darkened to this (multiplied; white = none) (guess)")] public Color scorchShade = new Color(0.55f, 0.53f, 0.5f);
        [Tooltip("The scorch stops this far inside the pit's edge, m")] public float scorchInsetM = 0.1f;
    }
}
