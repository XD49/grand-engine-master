using GE.Survival.Fire;
using UnityEngine;

namespace GE.Survival.FireScene
{
    // S0-FIRE stage 2: the numbers of the Survival_Fire scene. The fire's own rules are BurnSettings (stage 1, Coder 3);
    // everything here is the scene around them: the start, the wood lying about, the dead tree, the oil, the grey-box looks.
    [CreateAssetMenu(menuName = "Survival/Fire scene settings")]
    public sealed class FireSceneSettings : ScriptableObject
    {
        public BurnSettings burn = new BurnSettings();

        [Header("The start: dusk, beside a fire in embers, wind rising")]
        [Tooltip("Game seconds before the evening turn the scene starts at")] public float startBeforeDuskS = 60f;
        [Tooltip("Glowing coals in the dying fire, kg")] public float startCoalsKg = 0.35f;
        [Tooltip("The fire's output at the start, kW (embers)")] public float startKw = 1f;
        [Tooltip("The fire from the player's start, m")] public float fireAhead = 2.5f;
        [Tooltip("The wind at the start, m/s (on top of the calm weather's own)")] public float windStartMs = 0f;
        [Tooltip("The wind it rises to, m/s (on top of the weather's own)")] public float windRiseToMs = 7f;
        [Tooltip("Game seconds the wind takes to rise")] public float windRiseS = 360f;

        [Header("Wood (kg, cm thick, water / wood)")]
        [Tooltip("A twig piece is a handful of thin twigs: the mass of the handful and the thickness of one twig (fix c: one 0.4 cm twig 30 cm long is only about 1.5 g; the count follows from twigLenM and the wood's density)")]
        public Vector3 twig = new Vector3(0.05f, 0.4f, 0f);
        [Tooltip("Length of one twig in the handful, m")] [Min(0.05f)] public float twigLenM = 0.3f;
        [Tooltip("Axe blows to split a lying round into logs (log size above)")] [Min(1)] public int splitBlows = 2;
        public Vector3 branch = new Vector3(0.4f, 2.5f, 0f);
        public Vector3 log = new Vector3(2f, 8f, 0f);
        [Tooltip("Wetness of the branches lying round the fire (damp: over the burn limit, they must dry first)")] public float dampWet = 0.42f;
        [Tooltip("Damp branches round the fire")] public int dampBranches = 5;
        [Tooltip("Damp twigs round the fire")] public int dampTwigs = 3;
        [Tooltip("TRUNK7 Lead: dry twigs in a small pile beside the fire at the start (feed it before you leave; one relight)")] public int dryPileTwigs = 6;
        [Tooltip("TRUNK7 Lead: dry split logs in the same pile")] public int dryPileLogs = 6;
        [Tooltip("TRUNK8 Lead: dry rounds in the same pile (logs on, then the round once it flames)")] public int dryPileRounds = 1;
        [Tooltip("TRUNK8: one round (as the axe cuts off the tree): dry kg, cm across")] public Vector2 round = new Vector2(15f, 40f);
        [Header("TRUNK8 live start (off = the old dusk start with a fire in embers; the Fire check runs that one)")]
        public bool liveStart = true;
        [Tooltip("The clock at a live start, hours (dawn is 07:00)")] public float liveStartHour = 8f;
        [Tooltip("Dry logs burning in the fire at a live start")] public int liveLogs = 4;
        [Tooltip("Dry rounds burning in it (probe: 4 logs + 3 rounds hold 7+ kW for 7 min with the wind rising to 9 m/s, embers past 8)")] public int liveRounds = 3;
        [Tooltip("The dry pile lies this far from the fire, m (outside the 4 m where lying dry wood catches from the fire by itself)")] public float dryPileM = 4.5f;
        [Tooltip("Lying wood is spread this far from the fire, m")] public Vector2 lyingRing = new Vector2(2.5f, 7f);
        [Tooltip("Pieces the hands carry at once")] public int handsHold = 4;
        [Tooltip("ARMFUL (Lead 12-11): a round lighter than this carries like a log (stacks in the hands); heavier needs empty hands, kg")] public float armfulRoundKg = 2f;
        [Tooltip("Pick up within this, m")] public float reachM = 2f;
        [Tooltip("Put into the fire within this of its middle, m (a Small fire and below)")] public float fireReachM = 2f;
        [Tooltip("FIRE-PLAY-1: feed reach grows past Small by this per square root kW above smallKw (22 kW Big: about 3.75 m), m")] public float feedReachPerSqrtKw = 0.56f;
        [Tooltip("FIRE-PLAY-1: the feed reach never past this, m")] public float feedReachMaxM = 4.5f;
        [Tooltip("FIRE-PLAY-1: the piece flies into the fire for this long, s (looks only; it is in the fire at once)")] public float tossS = 0.35f;
        [Tooltip("FIRE-PLAY-1 (director 12-11): a burning piece in the hands goes out after this many game seconds, whatever it is")] public float brandMaxS = 30f;
        [Tooltip("FIRE-PLAY-1: the hands box says the flame is dying this many game seconds before the end")] public float brandHintS = 8f;
        [Tooltip("FIRE-PLAY-1: how much the carrier's body shields a burning piece in the hands from the wind (0 = open air, 1 = none)")] [Range(0f, 1f)] public float brandShelter = 0.6f;
        [Header("MATCH-AIM (the Lead 12-13): C lights the thinnest dry unburnt piece near the crosshair line; the label names the same piece")]
        [Tooltip("A piece counts if its surface is this close to the crosshair line (camera to the first ground hit), m")] public float matchLineM = 0.15f;
        [Tooltip("...and this close to the body (flat), m")] public float matchReachM = 2.6f;
        [Tooltip("FIRE-PLAY-1: in this scene the camera may look down this far (the valley's maxPitchDeg still caps it), deg")] public float lookDownDeg = 70f;
        [Tooltip("Snowfall caught by a piece lying in the open, m2")] public float pieceCatchM2 = 0.04f;

        [Header("The dead tree (the axe)")]
        [Tooltip("From the fire, m")] public float treeDistance = 40f;
        [Tooltip("Axe blows to fell it")] public int chopsToFell = 6;
        [Tooltip("FOREST-1: today's dead tree: thickness, m (chopsToFell is for this; other trees by their cross-section)")] public float treeDiaM = 0.4f;
        [Header("FOREST-1: the camp at the edge of a dead-tree stand (director 12-11)")]
        [Tooltip("Standing dead trees on one side of the camp (director's misty dead-spruce reference: 25)")] public int forestTrees = 25;
        [Tooltip("The nearest one from the fire, m")] public float forestNearM = 12f;
        [Tooltip("The farthest from the fire, about, m")] public float forestFarM = 30f;
        [Tooltip("Each tree this far from its nearest neighbour, m (min, max)")] public Vector2 forestGapM = new Vector2(2.5f, 6f);
        [Tooltip("None nearer the fire than this, m")] public float forestClearM = 8f;
        [Tooltip("Of the stand: thick ones and broken snags (shares); the rest thin poles")] public float thickShare = 0.2f, snagShare = 0.1f;
        [Tooltip("Broken snags: a standing stump, thickness and height, m")] public Vector2 snagDiaM = new Vector2(0.2f, 0.3f), snagLenM = new Vector2(1.5f, 3f);
        [Tooltip("This many stand trees lean, by these degrees (min, max)")] public int leaners = 3; public Vector2 leanDeg = new Vector2(5f, 15f);
        [Tooltip("Thin poles: thickness, m (min, max)")] public Vector2 poleDiaM = new Vector2(0.08f, 0.12f);
        [Tooltip("Thin poles: height, m")] public Vector2 poleLenM = new Vector2(4f, 6f);
        [Tooltip("Half thick like today's: thickness, m")] public Vector2 thickDiaM = new Vector2(0.34f, 0.44f);
        [Tooltip("Thick: height, m")] public Vector2 thickLenM = new Vector2(6f, 7.5f);
        [Tooltip("The stand's own seed: every run the same stand")] public int forestSeed = 5;
        [Tooltip("Real seconds between blows (holding F)")] public float chopEveryS = 0.9f;
        [Tooltip("Dead standing wood is dry: water / wood")] public float deadWet = 0.12f;
        [Tooltip("What the felled tree gives: twigs, branches, logs")] public Vector3Int treeGives = new Vector3Int(4, 4, 3);
        [Tooltip("Each of the first blows knocks down one dry twig")] public int twigBlows = 2;

        [Header("Night (JOB 3)")]
        [Tooltip("Sky fill added to the ambient at night (x how dark it is), so the snow's shape shows a few metres past the firelight")]
        public Color nightSkyFill = new Color(0.08f, 0.09f, 0.12f);

        [Header("Feels like (Lead call 12-11)")]
        [Tooltip("The fire's felt heat at the chest eases toward this cap, deg C (linear up to half of it). Only 'feels like': drying, melting and spread use the fire's real output")]
        public float feltFireMaxC = 35f;

        [Header("Oil and the metal plate")]
        [Tooltip("Oil in the can, litres")] public float canL = 3f;
        [Tooltip("Litres poured per press of O")] public float pourL = 1f;
        [Tooltip("FIRE-PLAY-2: O held pours this many litres a second where the crosshair points")] public float pourLps = 0.25f;
        [Tooltip("The pour lands at most this far from the player, m")] public float pourReachM = 3f;
        [Tooltip("A trail: a new patch of oil each time the aim moves this far, m")] public float trailStepM = 0.25f;
        [Tooltip("A flame jumps a gap between two patches up to this wide, m")] public float trailJumpM = 0.2f;
        [Tooltip("The flame runs along oil on bare ground or wood this fast, m/s")] public float runMs = 1f;
        [Tooltip("The flame runs along oil on snow this fast (soaked in, wet), m/s")] public float runSnowMs = 0.3f;
        [Tooltip("A lying trunk feeds a fire with its part inside the fire place when that part is at least this long, m")] public float trunkMinChordM = 0.15f;
        [Tooltip("The plate from the fire, m")] public float plateDistance = 10f;
        [Tooltip("A shot reaches this far, m")] public float shotRangeM = 60f;
        [Tooltip("A spark lights oil within this of where the shot struck, m (beyond the spill's edge)")] public float sparkReachM = 1.5f;
        public int seed = 11;

        [Header("Snow on the fire (V)")]
        [Tooltip("Scoop radius, m")] public float throwScoopR = 0.5f;
        [Tooltip("Share of the snow in the scoop taken")] public float throwShare = 0.6f;
        [Tooltip("Snow density for the thrown snow, kg/m3")] public float throwDensity = 200f;
        [Tooltip("One throw is at most one real shovelful, kg: a ~25 l blade of 100-200 kg/m3 snow is 3-5 kg (a dry shovelful weighs about 2.7 kg, a wet one up to 12-15 kg)")] [Min(0.1f)] public float throwMaxKg = 5f;

        [Header("New fire place (L; Shift+L with a base of stones)")]
        [Tooltip("Lay a new fire this far ahead, m")] public float newFireAhead = 1.8f;

        [Header("Looks (grey box: the fire shows its state, no gauges)")]
        public Color flameColor = new Color(1f, 0.55f, 0.18f);
        public Color coalHot = new Color(1f, 0.35f, 0.08f);
        public Color coalCold = new Color(0.12f, 0.1f, 0.09f);
        public Color smokeColor = new Color(0.55f, 0.55f, 0.56f, 0.55f);
        public Color sootColor = new Color(0.05f, 0.05f, 0.05f, 0.8f);
        public Color steamColor = new Color(0.95f, 0.96f, 1f, 0.55f);
        public Color wetWood = new Color(0.22f, 0.18f, 0.15f);
        public Color dryWood = new Color(0.5f, 0.4f, 0.3f);
        [Tooltip("FIRE-PLAY-1: a piece that has burned, lying out of a fire")] public Color charredWood = new Color(0.08f, 0.07f, 0.065f);
        [Header("Firelight (one unshadowed point light per fire)")]
        [Tooltip("Flame light intensity per kW^0.5")] public float lightPerSqrtKw = 0.9f;
        [Tooltip("Flame light range: base m + m per kW^0.5")] public Vector2 lightRange = new Vector2(3f, 2.2f);
        [Tooltip("Flame light colour")] public Color lightColor = new Color(1f, 0.62f, 0.3f);
        [Tooltip("Ember light colour (no flame: a faint red glow)")] public Color emberLightColor = new Color(0.9f, 0.2f, 0.05f);
        [Tooltip("Ember light intensity at full coal glow")] public float emberLightIntensity = 0.35f;
        [Tooltip("Ember light range, m")] public float emberLightRange = 2.5f;
        [Tooltip("Flame height (m) at which the light is all flame light")] public float lightFullFlameM = 0.5f;
        [Tooltip("Flicker: share of the intensity that wavers (range does not flicker)")] public float lightFlicker = 0.12f;
        public float smokeRate = 18f, steamRate = 40f;
        [Tooltip("Real seconds between spread checks")] public float spreadEveryS = 0.5f;
    }
}
