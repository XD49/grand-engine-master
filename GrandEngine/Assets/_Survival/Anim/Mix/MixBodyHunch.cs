using UnityEngine;

namespace GE.Survival.AnimMix
{
    // HUNCH-1 (the director, 1 Jan 2027: "can we try hunching forward alittle bit"): cold and loaded, he leans forward while he goes in the plain
    // set. One number, MixSettings.hunchDeg (the sheet's anim.hunch_deg); 0: nothing here runs. Only bones above the hips turn, so the feet and
    // the stride are the clips' own.
    public sealed partial class MixBody
    {
        // the lean's shares: the low back (over the hips), the chest, the upper back. They add up to more than 1 so that the line from his hips to
        // his neck tips by about the number itself (measured by CwProbe -cwPlainClip)
        const float HunchLow = 0.9f, HunchMid = 0.15f, HunchHigh = 0.4f;
        // of the lean: how much the head lifts again, how much the arms hang back to straight down, how far each shoulder comes forward
        const float HunchHead = 1f, HunchArms = 1.3f, HunchRound = 0.8f;
        const float HunchInS = 0.35f;
        // running, the clip itself leans about 19 deg: only this share is added there
        const float HunchRun = 0.5f;

        float hunchT, armsT = 1f;
        Transform clavL, clavR;
        Animator clavOf;
        /// <summary>How far he leans forward now by the hunch, deg</summary>
        public float HunchNow { get; private set; }

        void Hunch(bool off)
        {
            var s = Settings;
            float want = off ? 0f : Mathf.Max(PlainW, RifleOn && !Crouched ? s.hunchWithRifle * (1f - PlainW) : 0f) * (1f - AimW) * (1f - ChopW) * (1f - HandsLayerW);
            hunchT = Mathf.MoveTowards(hunchT, want, Time.deltaTime / HunchInS);
            HunchNow = PlainWalkOn ? s.hunchDeg * Mathf.SmoothStep(0f, 1f, hunchT) * Mathf.Lerp(1f, HunchRun, Gait) : 0f;
            if (HunchNow <= 0.001f) return;

            if (clavOf != Anim)
            {
                clavOf = Anim;
                clavL = Anim.GetBoneTransform(HumanBodyBones.LeftShoulder);
                clavR = Anim.GetBoneTransform(HumanBodyBones.RightShoulder);
            }
            var right = transform.right;
            void Lean(Transform b, float deg) { if (b) b.rotation = Quaternion.AngleAxis(deg, right) * b.rotation; }
            void Round(Transform b, float deg) { if (b) b.rotation = Quaternion.AngleAxis(deg, Vector3.up) * b.rotation; }
            Lean(spine, HunchNow * HunchLow);
            Lean(chest, HunchNow * HunchMid);
            Lean(upper, HunchNow * HunchHigh);
            Lean(headB, -HunchNow * HunchHead);
            // with the rifle in both hands the arms stay as they hold it
            armsT = Mathf.MoveTowards(armsT, !RifleOn || PlainW > 0.5f ? 1f : 0f, Time.deltaTime / HunchInS);
            float arms = HunchNow * Mathf.SmoothStep(0f, 1f, armsT);
            Round(clavL, arms * HunchRound);
            Round(clavR, -arms * HunchRound);
            Lean(armL, -arms * HunchArms);
            Lean(armR, -arms * HunchArms);
        }
    }
}
