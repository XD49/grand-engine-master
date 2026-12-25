using UnityEngine;

namespace GE.Survival.AnimMix
{
    // AXE-MIX (the director, 12-25: "Please fix axe chopping too. Animation is really bad. Try mixamo ?"): the two axe cuts are clips now, on two layers
    // under 'Hands (all fours)': one for the upper body, one for all of him. The swing's clock is not here (Dig2Rig has it, Loop/LoopSwing.cs reads it):
    // each frame the caller says which moment of the clip is shown, so the clip follows the clock and never the other way round. The states stand still
    // on their own (speed 0).
    public sealed partial class MixBody
    {
        public const string ChopUpper = "Chop (upper body)", ChopWhole = "Chop (whole body)", ChopSeamUpper = "Chop seam (upper body)", ChopSeamWhole = "Chop seam (whole body)", ChopSideClip = "act chop side", ChopOverClip = "act chop over";
        int chopUp = -2, chopAll = -2, seamUp = -1, seamAll = -1; float chopSideLen, chopOverLen; static readonly int hChopSide = Animator.StringToHash("Chop Side"), hChopOver = Animator.StringToHash("Chop Over");
        /// <summary>How much of him the cut has now (0 to 1), and which moment of its clip is shown, s</summary>
        public float ChopW { get; private set; } public float ChopClipS { get; private set; }
        /// <summary>Show this moment of a cut (seconds into its clip), before the animator runs this frame. weight: his upper body; legs: his legs' share of it
        /// (0 while he walks). False: this body has no such clips, nothing is shown</summary>
        /// <summary>One swing into the next: the two seam layers lie over the cut and hold the moment the last swing ended on (which cut, s into its clip), by this
        /// share (1 = all the old pose, 0 = none). Call before ChopShow each frame; 0 when there is no seam</summary>
        public void ChopSeam(bool side, float clipS, float share) { seamSide = side; seamS = clipS; seamW = Mathf.Clamp01(share); }
        bool seamSide; float seamS, seamW;
        public bool ChopShow(bool side, float clipS, float weight, float legs)
        {
            if (chopUp == -2)
            {
                chopUp = Anim ? Anim.GetLayerIndex(ChopUpper) : -1; chopAll = Anim ? Anim.GetLayerIndex(ChopWhole) : -1; seamUp = Anim ? Anim.GetLayerIndex(ChopSeamUpper) : -1; seamAll = Anim ? Anim.GetLayerIndex(ChopSeamWhole) : -1;
                if (Anim && Anim.runtimeAnimatorController) foreach (var c in Anim.runtimeAnimatorController.animationClips) { if (c.name == ChopSideClip) chopSideLen = c.length; else if (c.name == ChopOverClip) chopOverLen = c.length; }
                if (chopSideLen <= 0f || chopOverLen <= 0f) chopUp = chopAll = -1;
            }
            if (chopUp < 0 || chopAll < 0) return false;
            if (Dead || climb != null || rolling || falling) weight = 0f;
            ChopW = weight; ChopClipS = clipS; Anim.SetLayerWeight(chopUp, weight); Anim.SetLayerWeight(chopAll, weight * Mathf.Clamp01(legs));
            float sw = weight > 0f ? seamW * weight : 0f;
            if (seamUp >= 0 && seamAll >= 0)
            {
                Anim.SetLayerWeight(seamUp, sw); Anim.SetLayerWeight(seamAll, sw * Mathf.Clamp01(legs));
                if (sw > 0f) { float sa = Mathf.Clamp(seamS / (seamSide ? chopSideLen : chopOverLen), 0f, 0.999f); int sh = seamSide ? hChopSide : hChopOver; Anim.Play(sh, seamUp, sa); Anim.Play(sh, seamAll, sa); }
            }
            if (weight <= 0f) return true;
            float at = Mathf.Clamp(clipS / (side ? chopSideLen : chopOverLen), 0f, 0.999f); int h = side ? hChopSide : hChopOver;
            Anim.Play(h, chopUp, at); Anim.Play(h, chopAll, at);
            return true;
        }
    }
}
