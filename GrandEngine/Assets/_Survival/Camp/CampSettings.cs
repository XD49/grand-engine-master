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
        public float[] thinDeadM = { 31f, 36f, 42f, 48f, 54f, 60f };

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

        [Header("The scorch in a fire's melt pit (PitScorch, drawing only)")]
        [Tooltip("The pit's middle is darkened to this (multiplied; white = none) (guess)")] public Color scorchShade = new Color(0.55f, 0.53f, 0.5f);
        [Tooltip("The scorch stops this far inside the pit's edge, m")] public float scorchInsetM = 0.1f;
    }
}
