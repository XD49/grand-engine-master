using UnityEngine;

namespace GE.Survival.AnimMix
{
    // WALK-HEAVY-1 (the order of 1 Jan 2027: the walk without the rifle has the heavy, loaded feel): the plain clips swing his arms and shoulders
    // like a man out for a stroll. One number, MixSettings.swingLess (the sheet's anim.swing_less), takes a share of both away; 0: nothing here runs.
    // The arms: MixBodyRifle lays the still hanging arms over the clip's by that share. The shoulders: here. Only bones above the hips turn.
    public static class SwingMath
    {
        /// <summary>How much of his arms the code's hanging arms have: all of them (1) with the rifle set or a thing in the hand, and the share taken away when the plain clip swings them (plain 1)</summary>
        public static float HangShare(float plain, float less) => 1f - plain * (1f - Mathf.Clamp01(less));
        /// <summary>How far those hanging arms swing by themselves: not at all where they calm the clip's swing</summary>
        public static float OwnSwing(float plain, float less) => less > 0f ? 1f - plain : 1f;
        /// <summary>The middle his shoulders swing about, followed over tau s, so a turn into a side step stays and only the swing is calmed</summary>
        public static float Middle(float middle, float yaw, float dt, float tau) => middle + Mathf.DeltaAngle(middle, yaw) * (1f - Mathf.Exp(-dt / tau));
        /// <summary>The turn that takes a share of the swing away, deg</summary>
        public static float Back(float middle, float yaw, float less, float most) => -Mathf.Clamp(Mathf.DeltaAngle(middle, yaw), -most, most) * Mathf.Clamp01(less);
    }

    public sealed partial class MixBody
    {
        // the middle follows over this long (a walking step pair takes about 1.1 s); a swing past SteadyMost is a turn, not a swing
        const float SteadyTau = 0.8f, SteadyMost = 25f;
        float steadyMid, steadyW; bool steadyOn;

        void Steady(bool off)
        {
            var s = Settings; bool want = PlainWalkOn && s.swingLess > 0f && !off && PlainW > 0f && armL && armR;
            if (!want) { steadyOn = false; steadyW = 0f; return; }
            var across = Vector3.ProjectOnPlane(armR.position - armL.position, Vector3.up); if (across.sqrMagnitude < 1e-4f) return;
            float yaw = Vector3.SignedAngle(transform.right, across, Vector3.up);
            if (!steadyOn) { steadyOn = true; steadyMid = yaw; }
            steadyMid = SwingMath.Middle(steadyMid, yaw, Time.deltaTime, SteadyTau);
            steadyW = Mathf.MoveTowards(steadyW, 1f, Time.deltaTime / HunchInS);
            float turn = SwingMath.Back(steadyMid, yaw, s.swingLess, SteadyMost) * steadyW * PlainW * (1f - AimW) * (1f - ChopW) * (1f - HandsLayerW);
            var b = upper ? upper : chest; if (!b) return;
            // his head keeps looking where it looked
            var head = headB ? headB.rotation : Quaternion.identity;
            b.rotation = Quaternion.AngleAxis(turn, Vector3.up) * b.rotation;
            if (headB) headB.rotation = head;
        }
    }
}
