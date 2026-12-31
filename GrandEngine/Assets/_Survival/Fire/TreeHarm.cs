using UnityEngine;

namespace GE.Survival.Fire
{
    [System.Serializable]
    public sealed class TreeHarmSettings
    {
        // tree.stroke_harm: what one stroke of the axe takes from wood. Its own number, NOT axe.damage: tuning the axe against machines leaves the trees alone (Lead 1 Jan)
        public float strokeHarm = 30f;
    }

    // TREE-HARM (the director 1 Jan: "tree health ... the idea of harm we talked about"; the page: office mail 20261231-194030). One health a
    // tree, one count for all that hurts it, in place of the three counts of today (the axe's strokes, the fists' blows, the haul's big tree).
    // Health = the strokes TODAY'S formula gives (WoodCut.FellSwings, rounded, never a new formula) x the harm of one stroke on wood, so every
    // tree falls to the same number of strokes as before, whatever that harm is set to.
    // What is kept for a tree is only the SHARE of its health that is gone, 0 to 1: world state, no player's. Two players' strokes both add to it.
    // It says the same whatever the numbers are tuned to later, and a tree nobody touched is 0: nothing to keep.
    // Pure rules, no scene: WoodAxe, the fists, the haul, a bullet, a blast and the Charger will ask here. A stump is the same thing with fewer strokes.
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
    }
}
