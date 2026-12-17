using System.Reflection;
using GE.Survival.Dig2;
using GE.Survival.One;
using UnityEngine;

namespace GE.Survival.Loop
{
    // LOOP (director 12-17): the body shows the swing. He did not know he could break a tree because the player did not move.
    // Grey-box, no new art, no camera motion: after the animation (and the body's own arm fixes) the upper body is turned a little
    // per frame, timed off the swing that already hits:
    //   the fist (LoopRig.Hands, left mouse held at a tree): the right arm draws back and the chest winds over the swing time, the
    //     punch comes fast at the end and is fully out on the contact frame (FistHitAt), then eases back;
    //   the axe (Dig2Rig: wind-up, strike, recover): both arms rise over the head and the chest leans back, the strike brings them
    //     down and forward to the contact (Strike() at up + strike), the recover takes them back.
    // Read-only on the dig rig (its swing clock by reflection; Dig2 is not this folder's).
    [DefaultExecutionOrder(30000)] // after the animator, BodyRig (0), AnimRig (100), HandAim (200), LoopRig (10000)
    public sealed class LoopSwing : MonoBehaviour
    {
        [Tooltip("The fist: the arm drawn back (deg), punched forward (deg), the chest's wind (deg)")] public float fistBack = 35f, fistOut = 85f, fistWind = 18f;
        [Tooltip("The fist: the share of the swing spent drawing back (the rest is the punch)")] [Range(0.3f, 0.95f)] public float fistDraw = 0.75f;
        [Tooltip("The fist: seconds to ease back after the contact")] public float fistRecover = 0.22f;
        [Tooltip("The axe: the arms over the head (deg), at the hit (deg); the chest back (deg) and forward at the hit (deg)")] public float axeTop = 150f, axeHit = 70f, axeLeanBack = 10f, axeLeanIn = 22f;

        LoopRig loop; OneRig one; Animator anim; Transform chest, uaL, uaR, body;
        static FieldInfo fT, fTool; static MethodInfo mTiming;
        public float FistPose { get; private set; } // gates: the right arm's angle off its animated pose this frame (+ forward)
        public float AxePose { get; private set; }  // gates: both arms' angle this frame
        public bool AxeSwing { get; private set; }
        // gates: one line a contact: the pose then, against the swing's most (did the hit land at the swing's far end), and how far the
        // hand travelled (body-local, m) since the last contact
        public struct Contact { public bool Axe; public float Pose, MaxPose, HandTravel, HandFwdAt, HandFwdMax; public float At; }
        public readonly System.Collections.Generic.List<Contact> Contacts = new System.Collections.Generic.List<Contact>();
        float lastFist = -10f, lastAxeT = -1f, maxPose, fwdMax = -9f; Vector3 hMin = Vector3.one * 9f, hMax = -Vector3.one * 9f; Transform hand;

        void Awake() { loop = GetComponent<LoopRig>(); }
        bool Bones()
        {
            if (!one) one = FindAnyObjectByType<OneRig>(); if (!one || one.Valley == null || !one.Valley.Player) return false;
            if (anim && anim.isActiveAndEnabled && anim.isHuman) return chest && uaR;
            anim = null; foreach (var a in one.Valley.Player.GetComponentsInChildren<Animator>()) if (a.isActiveAndEnabled && a.isHuman) { anim = a; break; }
            if (!anim) return false;
            chest = anim.GetBoneTransform(HumanBodyBones.UpperChest) ?? anim.GetBoneTransform(HumanBodyBones.Chest) ?? anim.GetBoneTransform(HumanBodyBones.Spine);
            uaL = anim.GetBoneTransform(HumanBodyBones.LeftUpperArm); uaR = anim.GetBoneTransform(HumanBodyBones.RightUpperArm); body = one.Valley.Player.transform;
            hand = anim.GetBoneTransform(HumanBodyBones.RightHand);
            return chest && uaR;
        }
        // the dig rig's own swing clock: -1 when not swinging
        bool AxeClock(Dig2Rig d, out float t, out float up, out float strike, out float back)
        {
            t = -1f; up = strike = back = 0f;
            if (fT == null) { var ty = typeof(Dig2Rig); fT = ty.GetField("swingT", BindingFlags.NonPublic | BindingFlags.Instance); fTool = ty.GetField("swingTool", BindingFlags.NonPublic | BindingFlags.Instance); mTiming = ty.GetMethod("Timing", BindingFlags.NonPublic | BindingFlags.Instance); }
            if (fT == null || fTool == null || mTiming == null) return false;
            t = (float)fT.GetValue(d); if (t < 0f || (Dig2Tool)fTool.GetValue(d) != Dig2Tool.Axe) { t = -1f; return false; }
            var args = new object[] { Dig2Tool.Axe, 0f, 0f, 0f }; mTiming.Invoke(d, args); up = (float)args[1]; strike = (float)args[2]; back = (float)args[3];
            return true;
        }

        void LateUpdate()
        {
            FistPose = AxePose = 0f; AxeSwing = false;
            if (!loop || !Bones()) return;
            var right = body.right; var upAx = body.up;
            // the axe (the dig rig's swing)
            if (one.Dig && AxeClock(one.Dig, out float t, out float up, out float strike, out float back))
            {
                float a, lean;
                if (t < up) { float k = Mathf.SmoothStep(0f, 1f, t / Mathf.Max(0.01f, up)); a = axeTop * k; lean = -axeLeanBack * k; }
                else if (t < up + strike) { float k = (t - up) / Mathf.Max(0.01f, strike); k *= k; a = Mathf.Lerp(axeTop, axeHit, k); lean = Mathf.Lerp(-axeLeanBack, axeLeanIn, k); }
                else { float k = Mathf.SmoothStep(0f, 1f, Mathf.Min(1f, (t - up - strike) / Mathf.Max(0.01f, back))); a = Mathf.Lerp(axeHit, 0f, k); lean = Mathf.Lerp(axeLeanIn, 0f, k); }
                AxeSwing = true; AxePose = a;
                Turn(chest, right, lean); Turn(uaR, right, -a); if (uaL) Turn(uaL, right, -a);
                bool hitNow = lastAxeT >= 0f && lastAxeT < up + strike && t >= up + strike; lastAxeT = t;
                Track(a, true, hitNow); return;
            }
            // the fist (the loop's hands)
            float since = Time.time - loop.FistHitAt, ph = loop.FistPhase, arm = 0f, wind = 0f;
            if (ph > 0f)
            {
                if (ph < fistDraw) { float k = Mathf.SmoothStep(0f, 1f, ph / fistDraw); arm = -fistBack * k; wind = fistWind * k; }
                else { float k = (ph - fistDraw) / (1f - fistDraw); k *= k; arm = Mathf.Lerp(-fistBack, fistOut, k); wind = Mathf.Lerp(fistWind, -fistWind, k); }
            }
            if (since >= 0f && since < fistRecover) // just landed: out, easing back to where the next draw is
            {
                float k = Mathf.SmoothStep(0f, 1f, since / fistRecover); arm = Mathf.Lerp(fistOut, arm, k); wind = Mathf.Lerp(-fistWind, wind, k);
            }
            lastAxeT = -1f;
            bool landed = loop.FistHitAt != lastFist && since == 0f; lastFist = loop.FistHitAt;
            if (arm == 0f && wind == 0f) return;
            FistPose = arm;
            Turn(chest, upAx, wind); Turn(uaR, right, -arm);
            Track(arm, false, landed);
        }
        void Track(float pose, bool axe, bool contact)
        {
            if (!hand || !chest) return;
            var h = body.InverseTransformPoint(hand.position); hMin = Vector3.Min(hMin, h); hMax = Vector3.Max(hMax, h);
            float fwd = Vector3.Dot(hand.position - chest.position, body.forward); fwdMax = Mathf.Max(fwdMax, fwd); maxPose = Mathf.Max(maxPose, pose);
            if (!contact) return;
            Contacts.Add(new Contact { Axe = axe, Pose = pose, MaxPose = maxPose, HandTravel = (hMax - hMin).magnitude, HandFwdAt = fwd, HandFwdMax = fwdMax, At = Time.time });
            maxPose = -999f; fwdMax = -9f; hMin = Vector3.one * 9f; hMax = -Vector3.one * 9f;
        }
        static void Turn(Transform b, Vector3 axis, float deg) { if (b && deg != 0f) b.rotation = Quaternion.AngleAxis(deg, axis) * b.rotation; }
    }
}
