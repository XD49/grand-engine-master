using UnityEngine;

namespace GE.Survival.Loop
{
    // LOOP-C (first loop, tier 0, Lead 12-17): hands only by a dying fire. All live.
    [CreateAssetMenu(menuName = "Survival/Loop Settings")]
    public sealed class LoopSettings : ScriptableObject
    {
        [Header("CAM-CLIP (director 12-17): the camera against the world (fast in, slow out; thin things see-through and dithered; the lens corners; side feelers; never in the body; the snow top)")]
        [Tooltip("On in Survival_Loop (off = the camera as before)")] public bool camClip = true;
        public GE.Survival.Core.CamClip camClipSettings = new GE.Survival.Core.CamClip();
        [Header("TIER-0 (Lead 12-17): a thin dead or burnt tree punched down falls WHOLE, as the axe fells it (no shattering)")]
        [Tooltip("Bare hands take this many times the axe's own time on the same tree (its swings x the axe's swing time); one strike every swingS")] public float fistAxeTimeX = 3f;
        [Tooltip("Bare hands only on a tree this thick at the butt or thinner, cm (thicker: too strong)")] public float fistMaxButtCm = 16f;
        [Tooltip("The first strike of a hold starts near the peak of the draw: the draw-back is played in this long, s (the punch and the follow-through as before)")] public float fistQuickDrawS = 0.12f;
        [Tooltip("TIER-0 point 6: the axe's first swing of a press (side and overhead alike) plays its wind-up in this long, s (the strike, the contact frame and the follow-through as before)")] public float axeQuickDrawS = 0.12f;
        [Tooltip("FIX-PLAY 4 (director 12-17: \"do not cut the anticipation, it is not combat\"): the axe, press to the hit, s: the wind-up is timed from the press so the strike lands this long after it (the drawn head reads the same clock). 0 = the old quick draw (axeQuickDrawS)")] public float axePressToHitS = 0.58f;
        [Tooltip("FIX-PLAY 5 (director 12-17, the world is big): a burning stick (3 cm or thinner, or a burning piece by its cold end) can be taken and carried as a torch, as before NIGHT1-FIX-2; it lights nothing while held, set down it burns as any wood. Off = burning wood stays in the fire")] public bool carryFire = true;
        [Header("CAMP-ANYWHERE-1: matches")]
        [Tooltip("Matches in the pack at the start of a run")] public int startMatches = 3;
        [Tooltip("Matches given by LoopInventory.LoseAllOnDeath (Coder 4's death/respawn calls it)")] public int matchesOnRespawn = 1;
        [Tooltip("On dying the old LOOP-D way: what he carried is dropped where he fell (off: LoseAllOnDeath decides)")] public bool dropOnDeath = true;
        [Tooltip("Matches one bar place holds")] public int stackMatches = 20;
        [Tooltip("Left mouse held this long with the matches selected strikes one, s")] public float matchHoldS = 0.4f;
        [Tooltip("The strike flare in the hand: how long it shows, s")] public float matchFlareS = 0.7f;
        [Tooltip("CAMP-ANYWHERE-1: the fire words (embers / dead / catches) follow the live fire nearest him within this, m; else the start camp")] public float fireNearM = 40f;
        [Tooltip("TIER-0 point 8: a top-line word (craft, bench, sledge, a refused action, the fire, out of breath) stays this long, s")] public float wordS = 2f;
        [Tooltip("TIER-0 point 8: a tree landing within landKickM kicks the camera down this far at most, deg, for this long, s (less with distance)")] public float landKickDeg = 1.2f, landKickS = 0.35f, landKickM = 30f;
        [Tooltip("TIER-0: off = only the first swing of a press is quick (the click); on = every swing of a held button")] public bool quickEverySwing;
        [Tooltip("Stamina each strike costs")] public float staminaPerStrike = 4f;
        [Tooltip("One strike takes this long, s (x the body's swing time share when exhausted)")] public float swingS = 1.6f;
        [Tooltip("Reach to a tree, m (flat, from the body's centre to the bark)")] public float reachM = 2.0f;
        [Tooltip("The tree must be within this angle of where the camera looks, deg (from the camera; the trunk's width adds to it)")] public float aimDeg = 30f;
        [Tooltip("Holding the mouse on a tree in view out of reach but within this, m: \"closer\" in the help line")] public float closerM = 10f;
        [Tooltip("A strike that lands shakes the trunk: this far, deg, for this long, s")] public float shakeDeg = 1.0f, shakeS = 0.45f; // 2.5 -> 1.0 (Lead 12-17: at night the trunk's shadow swung in the flashlight and read as the picture shaking; the body's swing carries the feedback)
        [Tooltip("Wood of a felled thin tree longer than this reads \"thin tree\" on screen (dragged whole, burnt whole, or cut by length), m")] public float wholeTreeMinM = 2f;
        [Header("TIER-0: the fallen thin dead tree by the camp (a stand-in: 0 when the host lays its own with LoopRig.LayFallen)")]
        [Tooltip("How many lie round the camp at the start and on R")] public int fallenCount = 1;
        [Tooltip("From / to this far from the fire, m")] public float fallenFromM = 9f, fallenToM = 14f;
        [Tooltip("Its butt and top thickness, cm, and height, m (Night1's snag: 15, 6, 4)")] public float fallenButtCm = 15f, fallenTopCm = 6f, fallenH = 4f;

        [Header("Dead wood lying about in general (director 12-17: always some near him, many more under trees; Items/WoodScatter)")]
        public GE.Survival.Items.WoodScatterSettings scatter = new GE.Survival.Items.WoodScatterSettings();
        [Header("BUILD-PLAY-1: the wood rules (director 12-18: LOG, STICK, KINDLING)")]
        [Tooltip("Split: the axe strike counts as a split when the crosshair is this near a log's END, m (along the middle: cut across)")] public float splitEndM = 0.25f;
        [Tooltip("Split: sticks from one metre of log")] public float sticksPerM = 8f;
        [Tooltip("Split: one strike opens this many cm of the log's thickness (strikes = cm / this, 1..8)")] public float splitCmPerStrike = 6f;
        [Tooltip("Split: logs thinner than this are not split, cm")] public float splitMinCm = 5f;
        [Tooltip("Split: logs shorter than this are not split, m")] public float splitMinLenM = 0.4f;
        [Tooltip("Split: the two halves falling apart, s")] public float splitOpenS = 0.35f;
        [Tooltip("A split stick: thickness, cm (a stick is 2-5 cm)")] public float stickCm = 2.5f;
        [Tooltip("A split stick: length, m (no longer than the log)")] public float stickLenM = 1.0f;
        [Tooltip("Shave: the key held on a stick (R restarts the run)")] public string shaveKey = "V";
        [Tooltip("Shave: hold this long, s")] public float shaveHoldS = 0.6f;
        [Tooltip("Shave: kindling from one stick")] public int shaveKindling = 3;
        [Tooltip("Shave: the sound when no 'shave' recording is in a Resources/Sfx folder (pitched up)")] public string shaveFallbackSfx = "pickup_rustle";
        [Tooltip("The bench costs this many sticks, F on its ghost with sticks in the pack or the hand (0: the old pieces of thin wood)")] public int benchSticks = 12;
        [Tooltip("BUILD-PLAY-1: the scatter waits until the trees have stood unchanged this many frames (a new forest, a host swapping trees)")] [Min(1)] public int scatterWaitFrames = 3;
        [Header("The burnt patch (test scene; Coder 4's camp placer sets Burnt on the real land)")]
        [Tooltip("Burnt trees planted by the test scene round the camp (0 = none: someone else places them)")] public int burntCount = 7;
        [Tooltip("From / to this far from the fire, m")] public float burntFromM = 7f, burntToM = 26f;
        [Tooltip("Spread either side of upwind, deg")] public float burntSpreadDeg = 80f;
        [Tooltip("Butt / top thickness, cm; height, m")] public float burntButtCm = 9f, burntTopCm = 4f, burntH = 3.5f;
        [Tooltip("The burnt look (bark colour)")] public Color burntColor = new Color(0.07f, 0.065f, 0.06f);

        [Header("The inventory (step D): weightless, one-hand things only")]
        [Tooltip("Places on the bar (keys 1-0)")] public int barSlots = 10;
        [Tooltip("Places in the pack (Tab shows it)")] public int packSlots = 30;
        [Tooltip("Twigs one place holds")] public int stackTwig = 20;
        [Tooltip("Sticks one place holds")] public int stackStick = 10;
        [Tooltip("BUILD-PLAY-1: sticks one place holds where the wood rules are on (the building unit)")] public int stackStickBuild = 50;
        [Tooltip("BUILD-PLAY-1 (director 12-18): a stick is drawn and collided this many times its wood thickness (look only: kg, burn, stacks as they are)")] public float stickLookK = 2f;
        [Tooltip("BUILD-PLAY-1 (director 12-18): a kindling item is a handful: drawn and collided as a bundle this thick, cm (its kg and burn as they are)")] public float kindlingBundleCm = 4f;
        [Tooltip("BUILD-PLAY-1 note 4 (director 12-18): loose sticks lying in a burning hearth become one bundle piece (one body, one fire; its kg the sum, a stick's thickness for the burn): 50 sticks cost what one does")] public bool stickBundles = true;
        [Tooltip("BUILD-PLAY-1 note 4: a stick within this of a burning fire's middle (flat, m; or the fire's own radius if larger) joins its bundle")] public float bundleHearthM = 0.6f;
        [Tooltip("BUILD-PLAY-1 note 4: the bundle is drawn (and collided) this x a drawn stick x the root of the sticks in it")] public float bundleLookK = 0.75f;
        [Tooltip("BUILD-PLAY-1 note 4: bundles kept in one fire (2+ feed each other's flames: a lone piece burns at the fire model's aloneBurn rate)")] public int bundlesPerFire = 3;
        [Tooltip("Kindling one place holds")] public int stackKindling = 20;
        [Tooltip("Anything else one place holds (a burnt piece, a cobble)")] public int stackOther = 5;
        [Tooltip("One hand: wood no longer than this, m (longer: hauled)")] public float oneHandMaxLenM = 1.0f;
        [Tooltip("One hand: wood (with its water) no heavier than this, kg (heavier: hauled)")] public float oneHandMaxKg = 1.5f;
        [Tooltip("Coder 4 (river-land camp): true = this scene lays the frozen-stream stand-in and its stones (LOOP-C as before); false = none laid and ItemsRig.ClearByHand not called on start / R (the host's own by-hand stones stay; hook LoopCraft.Replanted to lay them again)")] public bool streamStandIn = true;
        [Tooltip("CAM-DROP: a piece in his hands, or let go this long ago, s, does not collide with his body, and the camera looks through it")] public float releaseGraceS = 1.5f;
        [Tooltip("The help line's size, times the snow rig's own (12-17: 1.6, readable at 720p)")] public float helpScale = 1.6f;
        [Tooltip("Gap between the help block's right end and the bar's left edge, px (the help wraps there: more lines, never under the bar)")] public float helpGapPx = 16f;
        [Tooltip("The bar's bottom edge above the screen's, px (Lead 12-17: bottom centre, never on the character)")] public float barFromBottomPx = 64f;
        [Tooltip("Q with a stone (cobble, flake) in the hand: laid this far at most along the crosshair, m")] public float stoneDownM = 2f;
        [Tooltip("CAM-DROP: the next piece from the bar is laid this far ahead of his centre for the two frames before the hand takes it (clear of his capsule: 0.43 m), m")] public float barSpawnM = 1.0f;
        [Tooltip("F held this long takes every one-hand thing of that kind in reach, s")] public float holdFS = 0.35f;
        [Tooltip("Hold F's reach, m (flat, from the body)")] public float gatherReachM = 2.5f;

        [Header("Step E: the stones, the axe, the bench (Lead 12-17)")]
        [Tooltip("The frozen stream stand-in: this far from the fire, m (crosswind)")] public float streamFromM = 70f;
        [Tooltip("... this long and this wide, m")] public Vector2 streamSize = new Vector2(40f, 3f);
        [Tooltip("Edge rocks on its water line, cobbles on its bar, reed tufts beside it")] public int edgeRocks = 2, cobbles = 5, reedTufts = 8;
        [Tooltip("TIER-0: the axe by hand, one step: sticks and stones (cobbles) it takes; no flake")] public int axeSticks = 1, axeStones = 1;
        [Tooltip("TIER-0 point 7: a new tool's strikes before it breaks (each landed strike costs 1; the fist has none): the stone axe")] public int axeDurability = 120;
        [Tooltip("The bench: pieces of thin dead wood it needs (FIX-PLAY 6, director 12-17: about one thin log cut in four)")] public int benchPieces = 4;
        [Tooltip("A bench piece: cold dead wood (not burnt) this thick, cm (min, max)")] public Vector2 benchPieceCm = new Vector2(4f, 18f);
        [Tooltip("... and at least this long, m")] public float benchPieceMinLenM = 0.6f;
        [Tooltip("The bench ghost guides the axe's cut to this length, m")] public float benchPieceLenM = 1.0f;
        [Tooltip("The bench ghost goes this far ahead, m")] public float benchPlaceM = 2.6f;
        [Tooltip("F reaches the bench (ghost or built) this far, m")] public float benchReachM = 2.8f;
        [Tooltip("The sledge (shown on the bench, not made in E): big-wood logs and cord (reeds) it needs")] public int sledgeLogs = 4, sledgeCord = 6;
        [Tooltip("The reach proof: fire sizes the gate measures, kW")] public float[] reachKw = { 5f, 25f, 60f };

        [Header("Step F: big trees, logs, the sledge (LOOP-F)")]
        [Tooltip("Big trees past the dead forest, upwind: how many, and how far from the fire (from, to), m")] public int bigTrees = 2;
        public Vector2 bigFromM = new Vector2(125f, 145f);
        [Tooltip("Big trees only on ground he can walk to: this far inside the edge walls, m")] public float bigEdgeM = 12f;
        [Tooltip("... and no steeper than this on the straight line from the fire, deg")] public float bigWalkDeg = 22f;
        [Tooltip("Their butt and top thickness (min, max), cm, and height (min, max), m")] public Vector2 bigButtCm = new Vector2(32f, 38f), bigTopCm = new Vector2(10f, 13f), bigH = new Vector2(12f, 14f);
        [Tooltip("Axe strikes to fell a big tree (the axe's own count is mapped onto this; rests come from stamina)")] public int bigFellStrikes = 50;
        [Tooltip("A log: cold, unburnt, at least this thick, cm")] public float logMinCm = 18f;
        [Tooltip("... and about this long (the axe's cut ring offers it on a big stem), m")] public float logLenM = 1.0f;
        [Tooltip("WOOD-4: the arms carry a round up to this, kg with its water (the rig's handsMaxKg in the loop; a round is carried or sledged, not dragged)")] public float carryMaxKg = 40f;
        [Tooltip("No run with a log in the arms or dragged, or the sledge's rope in the hand")] public bool haulNoRun = true;
        [Tooltip("The bench counts logs this near it for the sledge, m")] public float benchLogReachM = 4.5f;
        [Tooltip("The sledge: logs it carries, its own weight (kg), rope length (m), F reach (m)")] public int sledgeCap = 4;
        public float sledgeKg = 15f, ropeM = 2.0f, sledgeReachM = 2.6f;
        [Tooltip("The pull on the walker = (sledge + load kg) x (this friction + sledgeMuPerM x loose snow under it, m + the uphill share)")] public float sledgeMu = 0.06f, sledgeMuPerM = 0.3f;
        [Tooltip("Let go on ground this steep or more, it slides back down, deg")] public float sledgeSlideDeg = 12f;

        [Header("The run")]
        [Tooltip("The starter fire dead (no flame, no ember within 1.6 m of the camp) ends the run. Off = easier mode: Night1's wake lays it again")] public bool runEndsWhenFireDies = true;
        [Tooltip("Wait this long after a start before the fire can end the run, s")] public float graceS = 3f;
    }
}
