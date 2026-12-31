using UnityEngine;

namespace GE.Survival.Fire
{
    [System.Serializable]
    public sealed class TreeHarmSettings
    {
        // tree.stroke_harm: what one stroke of the axe takes from wood. Its own number, NOT axe.damage: tuning the axe against machines leaves the trees alone (Lead 1 Jan)
        public float strokeHarm = 30f;
        // tree.stump_high_m: what a felled tree leaves standing
        public float stumpHighM = 0.3f;
        // tree.stump_share: a stump takes this share of its tree's strokes to take out
        public float stumpShare = 0.5f;
        // tree.stump_digs: this many digs of the shovel take a stump out, thick or thin
        public float stumpDigs = 8f;
        // tree.near_fall: from this share gone the tree creaks and is "about to fall"
        public float nearFall = 0.8f;
    }

    // TREE-HARM (the director 1 Jan: "tree health ... the idea of harm we talked about"; the page: office mail 20261231-194030). One health a
    // tree, one count for all that hurts it, in place of the three counts of today (the axe's strokes, the fists' blows, the haul's big tree).
    // Health = the strokes TODAY'S formula gives (WoodCut.FellSwings, rounded, never a new formula) x the harm of one stroke on wood, so every
    // tree falls to the same number of strokes as before, whatever that harm is set to.
    // What is kept for a tree is only the SHARE of its health that is gone, 0 to 1: world state, no player's. Two players' strokes both add to it.
    // It says the same whatever the numbers are tuned to later, and a tree nobody touched is 0: nothing to keep.
    // Pure rules, no scene: WoodAxe, the fists, the haul, a bullet, a blast and the Charger will ask here. A stump is the same thing with fewer strokes.
    /// <summary>What he may be told of a tree or a stump: a word, never a number or a bar (the look-at line itself is still open with the director)</summary>
    public enum TreeState { Whole = 0, Cut = 1, HalfThrough = 2, NearFall = 3, Down = 4 }

    public static class TreeHarm
    {
        /// <summary>tree.harm, OFF: nothing asks these rules and the three counts are today's</summary>
        public static bool On;
        /// <summary>One set, the game's own (numbers.csv)</summary>
        public static readonly TreeHarmSettings S = new TreeHarmSettings();
        public static float StrokeHarm => Mathf.Max(0.01f, S.strokeHarm);
        // n shares of 1/n do not add up to 1 to the last bit: this much from the end counts as the end. Far under one stroke on the thickest tree (1/96 at 80 cm)
        const float Slack = 1e-3f;

        /// <summary>A whole tree's health, from its strokes</summary>
        public static float Health(int strokes) => Mathf.Max(1, strokes) * StrokeHarm;
        /// <summary>The share gone after this much harm (after the material's share for the kind of hit: Items.Harm). Harm never heals</summary>
        public static float Take(float gone, float harm, int strokes) => Mathf.Clamp01(gone + Mathf.Max(0f, harm) / Health(strokes));
        /// <summary>One stroke of the axe</summary>
        public static float Stroke(float gone, int strokes) => Take(gone, StrokeHarm, strokes);
        /// <summary>One blow of the bare fists: a tree that takes this many blows loses one part of so many, not a fixed harm</summary>
        public static float Blow(float gone, int blows) => Mathf.Clamp01(gone + 1f / Mathf.Max(1, blows));
        /// <summary>Nothing left: it falls</summary>
        public static bool Down(float gone) => gone >= 1f - Slack;
        /// <summary>How many more strokes of the axe it takes (0: it is down)</summary>
        public static int StrokesLeft(float gone, int strokes) => Down(gone) ? 0 : Mathf.Max(1, Mathf.CeilToInt((1f - Slack - gone) * Mathf.Max(1, strokes)));
        /// <summary>The health left, for a line in the log or a gate</summary>
        public static float Left(float gone, int strokes) => Down(gone) ? 0f : (1f - gone) * Health(strokes);
        /// <summary>The blows bare fists need: this many times the axe's own time on the tree, in blows of swingS (LoopRig.FistStrikes of today, word for word)</summary>
        public static int FistBlows(int strokes, float axeTimeX, float axeSwingS, float swingS) => Mathf.Max(1, Mathf.CeilToInt(axeTimeX * strokes * axeSwingS / Mathf.Max(0.05f, swingS)));
        /// <summary>The state in one of five steps. Near its fall is the last stroke, or the share tree.near_fall: a thin tree of 4 strokes says it too</summary>
        public static TreeState State(float gone, int strokes) => Down(gone) ? TreeState.Down : gone <= 0f ? TreeState.Whole : gone >= S.nearFall || (strokes > 1 && StrokesLeft(gone, strokes) == 1) ? TreeState.NearFall : gone >= 0.5f - Slack ? TreeState.HalfThrough : TreeState.Cut;

        // ---- the stump: the same rule, with its own count. It is a thing of the world like the forest's old stumps ----
        /// <summary>The strokes that take out the stump of a tree of this many strokes</summary>
        public static int StumpStrokes(int treeStrokes) => Mathf.Max(1, Mathf.CeilToInt(Mathf.Clamp01(S.stumpShare) * Mathf.Max(1, treeStrokes) - 1e-3f));
        /// <summary>One dig of the shovel at a stump</summary>
        public static float Dig(float gone) => Blow(gone, Mathf.RoundToInt(S.stumpDigs));
        /// <summary>The wood in a stump, kg: its own size and the wood's weight, nothing made up (a 20 cm tree: about 5 kg)</summary>
        public static float StumpKg(WoodCutSettings w, float buttCm) => WoodCut.FrustumKg(w, buttCm, buttCm, Mathf.Max(0f, S.stumpHighM));
    }
}
