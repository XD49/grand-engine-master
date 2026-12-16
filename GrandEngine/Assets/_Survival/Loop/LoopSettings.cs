using UnityEngine;

namespace GE.Survival.Loop
{
    // LOOP-C (first loop, tier 0, Lead 12-17): hands only by a dying fire. All live.
    [CreateAssetMenu(menuName = "Survival/Loop Settings")]
    public sealed class LoopSettings : ScriptableObject
    {
        [Header("Breaking a thin burnt tree by hand (only WoodAxe.Standing.Burnt; thin dead and bigger: no)")]
        [Tooltip("Strikes to bring a burnt tree down")] public int strikesToFell = 12;
        [Tooltip("Stamina each strike costs")] public float staminaPerStrike = 4f;
        [Tooltip("One strike takes this long, s (x the body's swing time share when exhausted)")] public float swingS = 1.6f;
        [Tooltip("Reach to a tree, m (flat, from the body's centre to the bark)")] public float reachM = 1.4f;
        [Tooltip("The tree must be within this angle of where the camera looks, deg")] public float aimDeg = 30f;
        [Tooltip("A felled burnt tree breaks into pieces this long, m (it falls and breaks by itself)")] public float pieceLenM = 0.7f;
        [Tooltip("The pieces' lengths vary by this share either way (0 = all equal)")] [Range(0f, 0.6f)] public float pieceLenJitter = 0.3f;
        [Tooltip("Each piece turns up to this far off the fallen line, deg")] public float scatterDeg = 30f;
        [Tooltip("Each piece is pushed up to this far off the fallen line, m")] public float scatterM = 0.25f;

        [Header("The burnt patch (test scene; Coder 4's camp placer sets Burnt on the real land)")]
        [Tooltip("Burnt trees planted by the test scene round the camp (0 = none: someone else places them)")] public int burntCount = 7;
        [Tooltip("From / to this far from the fire, m")] public float burntFromM = 7f, burntToM = 26f;
        [Tooltip("Spread either side of upwind, deg")] public float burntSpreadDeg = 80f;
        [Tooltip("Butt / top thickness, cm; height, m")] public float burntButtCm = 9f, burntTopCm = 4f, burntH = 3.5f;
        [Tooltip("The burnt look (bark colour)")] public Color burntColor = new Color(0.07f, 0.065f, 0.06f);

        [Header("The inventory (step D): weightless, one-hand things only")]
        [Tooltip("Places on the bar (keys 1-0)")] public int barSlots = 10;
        [Tooltip("Places in the pack (B shows it)")] public int packSlots = 20;
        [Tooltip("Twigs one place holds")] public int stackTwig = 20;
        [Tooltip("Sticks one place holds")] public int stackStick = 10;
        [Tooltip("Kindling one place holds")] public int stackKindling = 20;
        [Tooltip("Anything else one place holds (a branch, a burnt piece, a flake, a cobble)")] public int stackOther = 5;
        [Tooltip("One hand: wood no longer than this, m (longer: hauled)")] public float oneHandMaxLenM = 1.0f;
        [Tooltip("One hand: wood (with its water) no heavier than this, kg (heavier: hauled)")] public float oneHandMaxKg = 1.5f;
        [Tooltip("F held this long takes every one-hand thing of that kind in reach, s")] public float holdFS = 0.35f;
        [Tooltip("Hold F's reach, m (flat, from the body)")] public float gatherReachM = 2.5f;

        [Header("Step E: the stones, the axe, the bench (Lead 12-17)")]
        [Tooltip("The frozen stream stand-in: this far from the fire, m (crosswind)")] public float streamFromM = 70f;
        [Tooltip("... this long and this wide, m")] public Vector2 streamSize = new Vector2(40f, 3f);
        [Tooltip("Edge rocks on its water line, cobbles on its bar, reed tufts beside it")] public int edgeRocks = 2, cobbles = 5, reedTufts = 8;
        [Tooltip("Flakes one edge rock gives (struck with a cobble, F)")] public int flakesPerRock = 3;
        [Tooltip("The axe by hand: sticks and flakes it takes")] public int axeSticks = 1, axeFlakes = 1;
        [Tooltip("A burnt tree with the axe: strikes to fell it")] public int burntAxeStrikes = 3;
        [Tooltip("The bench: pieces of thin dead wood it needs")] public int benchPieces = 8;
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
        [Tooltip("Their butt and top thickness (min, max), cm, and height (min, max), m")] public Vector2 bigButtCm = new Vector2(32f, 38f), bigTopCm = new Vector2(10f, 13f), bigH = new Vector2(12f, 14f);
        [Tooltip("Axe strikes to fell a big tree (the axe's own count is mapped onto this; rests come from stamina)")] public int bigFellStrikes = 50;
        [Tooltip("A log: cold, unburnt, at least this thick, cm")] public float logMinCm = 18f;
        [Tooltip("... and about this long (the axe's cut ring offers it on a big stem), m")] public float logLenM = 1.0f;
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
