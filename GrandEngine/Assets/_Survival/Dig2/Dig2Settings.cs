using System;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Dig2
{
    // The three ground options of S0-DIG-2, switched live on F1/F2/F3 (same spot, same tools).
    //  A: the 0.5 m grid as today, the tools use a rounded brush whose edge slopes over one cell.
    //  B: a 0.25 m grid everywhere.
    //  C: the 0.5 m grid for the land + a fine edit layer (FineGround) that exists only where the ground was edited.
    public enum GroundOption { A = 0, B = 1, C = 2 }

    // CUT-1: Axe (key 5) swings like the pick but never digs: each strike goes to Dig2Rig.AxeHit (the wood scene answers it)
    public enum Dig2Tool { Shovel = 0, Pick = 1, Raise = 2, Level = 3, Axe = 4 }

    // Every tunable of the S0-DIG-2 test. Change it in the Inspector while playing: the rig reads it every frame.
    [CreateAssetMenu(menuName = "Survival/Dig2 Settings", fileName = "Dig2Settings")]
    public sealed class Dig2Settings : ScriptableObject
    {
        [Header("Options")]
        public GroundOption startOption = GroundOption.A;
        [Tooltip("Cell size of the land grid in A and C, m")] public float coarseCell = 0.5f;
        [Tooltip("Cell size of the land grid in B, m")] public float fineCellB = 0.25f;
        [Tooltip("Spacing of the fine layer (snow cuts in all options, the ground too in C), m. 0.125 = 4 per 0.5 m cell")] public float fineSpacing = 0.125f;
        [Tooltip("Snow hides the ground colour fully at this depth, m (Move-4 used 0.05)")] public float snowCoverDepth = 0.05f;

        public PickSettings pick = new PickSettings();
        public ShovelSettings shovel = new ShovelSettings();
        public ShapeSettings shape = new ShapeSettings();
        public FeelSettings feel = new FeelSettings();
        [Tooltip("S0-DIG-3: the new tool sizes (G flips old / new)")] public SizeSettings size = new SizeSettings();
        [Tooltip("S0-DIG-3: the stake and the level modes")] public LevelSettings level = new LevelSettings();

        [Header("Review light (F8)")]
        public bool reviewLightOnStart = true;
        public LookSettings reviewLook = ReviewLookDefaults();
        [Tooltip("Review light: sun height and its turn from the camera's view, deg")] public float reviewSunPitch = 40f, reviewSunYaw = 35f;

        [Header("Materials")]
        [Tooltip("See-through, vertex-coloured (GE/Survival/Ghost): the aim ring")] public Material ghostMaterial;
        [Tooltip("URP Lit grey: tools, debris cubes")] public Material toolMaterial;

        // the same review light as Survival_Move (S0-MOVE-4), by value
        public static LookSettings ReviewLookDefaults() => new LookSettings
        {
            sky = new Color(0.70f, 0.72f, 0.75f), fogStart = 400f, fogEnd = 600f,
            sunColor = new Color(1f, 0.98f, 0.95f), sunIntensity = 1.0f, sunAngles = new Vector2(55f, -35f), ambient = 0.75f, bloom = 0.15f, exposure = 0f,
            snow = new Color(0.86f, 0.87f, 0.89f), frozenSoil = new Color(0.36f, 0.35f, 0.34f), rubble = new Color(0.45f, 0.45f, 0.46f), rock = new Color(0.32f, 0.32f, 0.34f), ice = new Color(0.62f, 0.68f, 0.74f), snowCoverDepth = 0.05f,
        };

        public float CellFor(GroundOption o) => o == GroundOption.B ? fineCellB : coarseCell;
        public int DivFor(GroundOption o) => Mathf.Max(1, Mathf.RoundToInt(CellFor(o) / Mathf.Max(0.01f, fineSpacing)));
    }

    // GROUND: the pick / mattock. One slow heavy swing takes a rounded chunk.
    [Serializable]
    public sealed class PickSettings
    {
        [Tooltip("Radius of the bite, m (0.45-0.5 = a chunk 0.9-1.0 m wide)")] public float radius = 0.48f;
        [Tooltip("Depth of the bite at its centre on frozen soil, m")] public float depth = 0.3f;
        [Tooltip("Bowl shape: 0.5 = a round (spherical) bite, 1 = a softer dish")] [Range(0.2f, 2f)] public float bowl = 0.6f;
        [Tooltip("Snow this deep at the aim takes the whole swing (only snow is thrown aside); thinner snow takes its share of the swing, then the pick bites the ground")] public float snowEatsBite = 0.6f;
        [Tooltip("How hard each ground is (share of a full bite)")] [Range(0f, 2f)] public float frozenSoil = 1f, rubble = 1.3f, ice = 0.6f, rock = 0f;
        [Tooltip("Deepest the ground can be dug below where the world made it, m")] public float maxDepth = 2f;
        [Tooltip("Highest it can be raised above where the world made it, m")] public float maxRaise = 2f;
        [Tooltip("Dug ground steeper than this slumps, deg")] [Range(20f, 85f)] public float slumpDeg = 55f;
        [Tooltip("Share of the excess that moves per slump pass")] [Range(0.05f, 0.5f)] public float slumpRate = 0.35f;
        public float Hardness(GroundKind k) => k == GroundKind.Rock ? rock : k == GroundKind.Rubble ? rubble : k == GroundKind.Ice ? ice : frozenSoil;
    }

    // SNOW: the shovel. Fast, light, many small scoops; the snow lands in a pile beside the cut.
    [Serializable]
    public sealed class ShovelSettings
    {
        [Tooltip("Radius of one scoop, m")] public float radius = 0.3f;
        [Tooltip("Snow taken at the scoop centre, m")] public float depth = 0.22f;
        [Tooltip("Scoop shape (smaller = a flatter, square-ish cut)")] [Range(0.1f, 2f)] public float bowl = 0.25f;
        [Tooltip("JOB 3: share of the bite that comes away from packed crust (loose snow comes away whole); the pick is for hard ground")] [Range(0.05f, 1f)] public float packedTake = 0.25f;
        [Tooltip("The snow is thrown this far to the side (the player's right), m")] public float throwDistance = 1.15f;
        [Tooltip("Radius of the heap one scoop makes, m")] public float pileRadius = 0.55f;
        [Tooltip("SHOVEL-FIX: share of a thrown load that lands packed (firm, it bears the walker; slower to dig out). Only on a snow field that knows packed from loose (the one grid); 0 = all loose as before")] [Range(0f, 1f)] public float thrownPacked = 0.5f;
        [Tooltip("SHOVEL-PRESS (director 12-12): a thrown load presses the powder under its footprint into packed snow (shape.levelPackKeep of its depth; most under the heap's middle). Only on the one grid; off = the heap sits on the powder. OFF (Lead 12-12): it lowers the heap and slows the smother; the director decides whether it goes")] public bool pressUnder = false;
        [Header("SNOW-SMOTHER (director 12-13): no sharp snow")]
        [Tooltip("A thrown load fills the lowest points under it first, up to a round cap (on flat snow: the old heap), so loads thrown on a heap make a soft mound, never taller spikes. Off = the old heap laid on whatever is there")] public bool softLanding = true;
        [Tooltip("Where a load lands, this share of a quarter of the height step between neighbouring points is evened out, twice (loose snow, the landing disc and one ring round it); 0 = none")] [Range(0f, 1f)] public float landSmooth = 0f;
        [Tooltip("Lead 12-13: where a load lands, a point standing more than this over the mean of its four neighbours is rounded (spikes and ridges only; slopes stay, so the mound grows tall), m; 0 = off")] public float landRound = 0.3f;
        [Tooltip("Lead 12-13: how curved the cap a load fills up to is, x the plain heap of that load (1 = fills the whole landing disc level: a flat, wide mound; 4 = it sits on the top: a tall round mound)")] [Range(1f, 8f)] public float landCap = 6f;
        [Tooltip("Old footprints under a load fill first: their drawn depth drops by this x the snow that landed there (it runs off their rims into them)")] public float fillPrints = 2f;
        [Header("S0-DIG-3: press = scoop, release = throw")]
        [Tooltip("The throw lands at the crosshair, at most this far from the body (flat distance), m")] public float throwMaxDistance = 3f;
        [Tooltip("The throw takes this long after the release, s")] public float throwTime = 0.22f;
        [Tooltip("LEVEL-PACK: holding after the press grows the one scoop up to this many normal scoops (taken from where the press started)")] [Range(1f, 4f)] public float holdMaxScoops = 2.5f;
        [Tooltip("LEVEL-PACK: a hold this long grows the load to the most, s")] public float holdGrowTime = 0.8f;
        [Tooltip("LEVEL-PACK: the load grows in this many steps (each step is one edit of the ground)")] [Range(1, 8)] public int holdGrowSteps = 4;
        [Tooltip("After a scoop or a throw, the next press waits this long, s")] public float rescoopPause = 0.05f;
    }

    // S0-DIG-3: the new tool sizes. "Big" multiplies the width (radius) and the depth / height of the pick, shovel and raise.
    // Width x2 and depth x2 = about 8x the volume per swing.
    [Serializable]
    public sealed class SizeSettings
    {
        [Tooltip("Start with the new (big) sizes")] public bool startBig = true;
        [Tooltip("Width (radius) multiplier of the big sizes")] public float width = 2f;
        [Tooltip("Depth (pick, shovel) and height (raise) multiplier of the big sizes")] public float depth = 2f;
    }

    public enum LevelMode { Stake = 0, FirstHit = 1 }

    // S0-DIG-3: level to a stake, or to the first hit (as in S0-DIG-2); a large brush to try flattening a base by hand.
    [Serializable]
    public sealed class LevelSettings
    {
        public LevelMode startMode = LevelMode.Stake;
        [Tooltip("Levelling uses the stake's height anywhere within this flat distance of it, m (a base 50 m across)")] public float stakeReach = 25f;
        [Tooltip("One wheel click on the stake moves its height by this much, m")] public float stakeNudge = 0.05f;
        [Tooltip("The stake's height can be moved at most this far from the ground it was driven into, m")] public float stakeNudgeMax = 2f;
        [Tooltip("Wheel nudges the stake when the crosshair passes this close to it, m")] public float stakeGrab = 0.4f;
        [Tooltip("Radius of the large level brush (B), m")] public float largeRadius = 4f;
        [Tooltip("Spacing of the cut-and-fill preview points, m (larger on the large brush)")] public float previewSpacing = 0.25f;
    }

    // RAISE and LEVEL (carried over from S0-DIG), with what the pick dug (the carried soil).
    [Serializable]
    public sealed class ShapeSettings
    {
        [Tooltip("Brush radius of raise / level at the start, m (wheel changes it)")] public float radius = 0.8f;
        public float minRadius = 0.4f, maxRadius = 1.6f;
        [Tooltip("Soil put down per raise swing, m3")] public float raiseVolume = 0.12f;
        [Tooltip("Most a point moves toward the level height per swing, m")] public float levelPerSwing = 0.15f;
        [Tooltip("Share of the radius cut at full strength by level")] [Range(0f, 0.95f)] public float levelFlatCore = 0.55f;
        [Tooltip("LEVEL-PACK: level presses the loose snow on its patch into packed snow this share of the loose depth (the same snow, denser), flat; 0 = the old rule (thrown aside)")] [Range(0f, 1f)] public float levelPackKeep = 0.33f;
    }

    // Swing timing and impact feel.
    [Serializable]
    public sealed class FeelSettings
    {
        [Header("Pick (slow, heavy)")]
        [Tooltip("Lift the pick over the shoulder, s")] public float pickWindUp = 1.0f;
        [Tooltip("The fall into the ground, s")] public float pickStrike = 0.08f;
        [Tooltip("Pull it out and get ready, s (wind-up + strike + recover = one swing, about 1.2-1.5 s)")] public float pickRecover = 0.34f;
        [Tooltip("CUT-1: the axe (tool 5): lift, s (one swing about 1 s: a 40 cm tree's ~180 swings is about 3 min)")] public float axeWindUp = 0.62f;
        [Tooltip("CUT-1: the axe's fall into the wood, s")] public float axeStrike = 0.08f;
        [Tooltip("CUT-1: pull it free and get ready, s")] public float axeRecover = 0.3f;
        [Tooltip("Hit-stop at the impact (the world freezes), real s")] public float hitStop = 0.07f;
        [Tooltip("Camera nudge at the impact, m")] public float pickNudge = 0.09f;
        public float nudgeTime = 0.2f;
        [Tooltip("Debris cubes thrown by a pick bite")] public int pickDebris = 16;

        [Header("Shovel (fast, light)")]
        public float shovelWindUp = 0.12f, shovelStrike = 0.05f, shovelRecover = 0.18f;
        public float shovelNudge = 0.015f;
        public int shovelDebris = 6;

        [Header("Raise / level")]
        public float shapeWindUp = 0.3f, shapeStrike = 0.06f, shapeRecover = 0.3f;

        [Tooltip("Reach of the tools from the chest, m")] public float reach = 4f;
        [Tooltip("LEVEL-PACK2: with a dig tool the camera looks down at most this far, deg (keeps the over-the-shoulder framing; the nearest aim is then ~1.6 m ahead)")] public float camPitchCapDeg = 40f;
        [Tooltip("The body turns to face the swing at this speed, deg/s")] public float faceTurnDeg = 540f;
    }
}
