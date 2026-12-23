using GE.Survival.Move;
using UnityEngine;

namespace GE.Survival.AnimMix
{
    /// <summary>What his arms do besides the rifle (ANIM-FOOD-1)</summary>
    public enum ArmAct { None, Eat, Inject, SetDown, PickUp, Search }

    // ANIM-FOOD-1 (the director, 12-23): eating, the injector, a tin set down or picked up, a container searched. The rules (Coder 4, Coder 3) own the time and
    // the thing; this shows it. The injector has no clip: his left hand goes to his belt, jabs his upper chest and goes back to the rifle; the legs know nothing of it.
    // The others play a clip on one of two layers under 'Hands (all fours)'; without its clip a kind is refused (Act gives false) and the rule goes on without a movement.
    public sealed partial class MixBody
    {
        public const string ActUpper = "Act (upper body)", ActWhole = "Act (whole body)";
        ArmAct actKind; float actU, actS = 1f, actW, actClipW, actOutS = 0.3f; bool actOut, actTouched, actHeard; Vector3? actAt; int actLayer = -1; Transform actHand; Vector3 palmMid; bool actBroken;
        /// <summary>The movement that is on now (None once his hand is on its way back)</summary>
        public ArmAct Acting => actOut ? ArmAct.None : actKind;
        public float ActU => actU; public float ActW => Mathf.Max(actW, actClipW);
        /// <summary>His hand touches the thing: the injector goes in, the tin is taken or let go</summary>
        public event System.Action<ArmAct> ActTouch;
        /// <summary>Where the thing in his left hand hangs: the middle of his palm; forward = out past the little finger (the injector's needle), up = out of the palm</summary>
        public Transform ActHand
        {
            get
            {
                if (actHand || !handL || !haveHandL) return actHand; var s = handL.lossyScale.x; palmMid = knuckleL * 0.75f + palmL * (Settings.act.palmOff / Mathf.Max(1e-4f, s));
                actHand = new GameObject("act hand").transform; actHand.SetParent(handL, false); actHand.localPosition = palmMid; actHand.localRotation = Quaternion.LookRotation(-Vector3.Cross(fingerL, palmL), palmL); return actHand;
            }
        }
        static bool Stows(ArmAct k) => k == ArmAct.Eat || k == ArmAct.Search;
        bool ActStow => actKind != ArmAct.None && !actOut && Stows(actKind);
        /// <summary>He can begin one now</summary>
        public bool CanAct => !Dead && climb == null && !exiting && study == null && !rolling && !falling && !MoveAct.Busy && HandsLayerW < 0.05f && Acting == ArmAct.None;

        /// <summary>Begin a movement. seconds: how long it takes (under 0: the setting's own; 0: no movement, the touch comes at once). target: the thing on the ground, if any. False: nothing is shown, the rule goes on alone</summary>
        public bool Act(ArmAct kind, float seconds = -1f, Vector3? target = null)
        {
            if (kind == ArmAct.None) return false; var a = Settings.act;
            if (seconds < 0f) seconds = kind == ArmAct.Eat ? a.eatS : kind == ArmAct.Inject ? a.injS : kind == ArmAct.Search ? a.searchS : a.reachS;
            if (seconds <= 0f) { ActTouch?.Invoke(kind); return false; }
            if (!CanAct || !ActHand) return false; int layer = -1;
            if (kind != ArmAct.Inject) { layer = Anim.GetLayerIndex(kind == ArmAct.Eat ? ActUpper : ActWhole); if (layer < 0 || !Anim.HasState(layer, Animator.StringToHash("Act " + kind))) return false; }
            if (actClipW > 0f && layer != actLayer && actLayer >= 0) { Anim.SetLayerWeight(actLayer, 0f); actClipW = 0f; }
            actKind = kind; actS = seconds; actU = 0f; actAt = target; actLayer = layer; actOut = actTouched = actBroken = false; actHeard = true; return true;
        }
        /// <summary>How far the rule is, 0 to 1, each frame: its own clock leads. Not called: the movement goes by its seconds</summary>
        public void ActShare(float share) { if (Acting == ArmAct.None) return; actU = Mathf.Clamp01(share); actHeard = true; }
        /// <summary>Broken off: it fades out</summary>
        public void ActStop() { if (Acting == ArmAct.None) return; actOut = actBroken = true; actOutS = Settings.act.stopS; }

        void ActStep(float dt)
        {
            if (actKind == ArmAct.None) return; var a = Settings.act;
            if (!actOut)
            {
                if (Dead || climb != null || exiting || rolling || MoveAct.Busy || handsOn) ActStop();
                else
                {
                    if (!actHeard) actU = Mathf.Min(1f, actU + dt / actS); actHeard = false;
                    if (!actTouched && actU >= (actKind == ArmAct.Inject ? a.jabAt : a.touchAt)) { actTouched = true; ActTouch?.Invoke(actKind); }
                    if (actU >= (actKind == ArmAct.Inject ? a.jabEnd : 0.999f) && actKind != ArmAct.Search || actU >= 0.999f) { actOut = true; actOutS = a.outS; }
                }
            }
            float inS = Mathf.Max(0.05f, a.inS); bool clip = actKind != ArmAct.Inject;
            actW = Mathf.MoveTowards(actW, !actOut && !clip ? 1f : 0f, dt / (actOut ? Mathf.Max(0.05f, actOutS) : inS)); actClipW = Mathf.MoveTowards(actClipW, !actOut && clip ? 1f : 0f, dt / (actOut ? Mathf.Max(0.05f, actOutS) : inS));
            if (ActStow) StowKeepUntil = Mathf.Max(StowKeepUntil, Time.time + 0.05f); // on his back; it comes back as after a climb, in one reach
            if (clip && actLayer >= 0) { Anim.SetLayerWeight(actLayer, Mathf.SmoothStep(0f, 1f, actClipW)); Anim.Play(Animator.StringToHash("Act " + actKind), actLayer, Mathf.Min(actU, 0.999f)); }
            if (actOut && actW <= 0f && actClipW <= 0f) actKind = ArmAct.None;
        }

        /// <summary>For the gate: how deep the rifle is in his body now, m, and in which part</summary>
        public float RifleInBody(out string part) { part = ""; if (!Rifle || !handR) return 0f; GunDepths(); part = ClimbBodyPart; return ClimbInBody; }

        float ActEase => Mathf.SmoothStep(0f, 1f, actW);
        Quaternion ChestLevel() { var f = Vector3.ProjectOnPlane(chestB.rotation * chestBind * Vector3.forward, Vector3.up); return Quaternion.LookRotation(f.sqrMagnitude > 0.01f ? f : transform.forward, Vector3.up); }

        /// <summary>The injector: the rifle goes low in his right hand, one-handed, before the near-wall check looks at it</summary>
        void ActRifle()
        {
            float w = ActEase; if (w <= 0f || !chestB || !handR || Dead || !RifleOn) return; var s = Settings; var a = s.act; var frame = ChestLevel();
            var q0 = handR.rotation * s.gripRot; var rq = Quaternion.Slerp(q0, frame * Quaternion.LookRotation(a.lowBarrel.normalized, Vector3.up), w);
            TwoBone(armR, foreR, handR, Vector3.Lerp(handR.position, chestB.position + frame * a.lowPos, w)); handR.rotation = rq * Quaternion.Inverse(s.gripRot);
        }

        /// <summary>The injector: his left hand, after it was put on the rifle: belt, jab, and back</summary>
        void ActLeft()
        {
            float w = ActEase; if (w <= 0f || !chestB || !hips || !ActHand || Dead) return; var a = Settings.act; var lv = ChestLevel(); var c = chestB.rotation * chestBind;
            Quaternion Hand(Quaternion r, Vector3 fingers, Vector3 palm) => r * Quaternion.LookRotation(fingers.normalized, palm) * Quaternion.Inverse(Quaternion.LookRotation(fingerL, palmL));
            Vector3 Wrist(Quaternion q, Vector3 palm) => palm - q * Vector3.Scale(palmMid, handL.lossyScale);
            var qb = Hand(lv, new Vector3(0f, -1f, 0.25f), Vector3.right); var pb = Wrist(qb, hips.position + lv * a.belt);
            var qj = Hand(c, new Vector3(1f, 0.1f, 0f), new Vector3(0f, 1f, -Mathf.Tan(a.needleDown * Mathf.Deg2Rad))); var needle = qj * -Vector3.Cross(fingerL, palmL); var pj = Wrist(qj, chestB.position + c * a.jab - needle * a.needle); var pre = pj - needle * a.jabFrom;
            float up = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(a.beltOff, a.jabGo, actU)), jab = Mathf.InverseLerp(a.jabGo, a.jabAt, actU); jab *= jab;
            var p = Vector3.Lerp(Vector3.Lerp(pb, pre, up), pj, jab) + lv * Vector3.forward * (a.bow * Mathf.Sin(up * Mathf.PI)); var q = Quaternion.Slerp(qb, qj, up);
            var rot = Quaternion.Slerp(handL.rotation, q, w); TwoBone(armL, foreL, handL, Vector3.Lerp(handL.position, p, w));
            // the elbow hangs down and a little out
            var ax = handL.position - armL.position; if (ax.sqrMagnitude > 1e-6f)
            {
                ax.Normalize(); var e = Vector3.ProjectOnPlane(foreL.position - armL.position, ax); var want = Vector3.ProjectOnPlane(lv * a.elbow, ax);
                if (e.sqrMagnitude > 1e-6f && want.sqrMagnitude > 1e-6f) armL.rotation = Quaternion.AngleAxis(Vector3.SignedAngle(e, want, ax) * w, ax) * armL.rotation;
            }
            handL.rotation = rot;
        }
    }

    /// <summary>ANIM-FOOD-1: the times and places of the arm movements</summary>
    [System.Serializable]
    public sealed class ActSettings
    {
        [Tooltip("Seconds when the rule gives none: eating, the injector, searching")] public float eatS = 3f, injS = 1f, searchS = 3f;
        [Tooltip("Setting down and picking up, s. 0 = at once, no movement (till the director has seen it)")] public float reachS = 0f;
        [Tooltip("In, out, and out when broken off, s")] public float inS = 0.22f, outS = 0.35f, stopS = 0.15f;
        [Tooltip("The clips: his hand touches the thing at this share")] public float touchAt = 0.5f;
        [Tooltip("The injector, shares of its time: the hand leaves the belt, the jab begins, the needle is in, the hand goes back")] public float beltOff = 0.3f, jabGo = 0.5f, jabAt = 0.6f, jabEnd = 0.8f;
        [Tooltip("The belt from the hips (right, up, forward, m); where the needle goes in, from the chest bone; the needle's end from the middle of the palm; the jab's run-up; how far the way up bows out")] public Vector3 belt = new Vector3(-0.21f, 0.02f, 0.08f), jab = new Vector3(0.03f, 0.03f, 0.14f); public float needle = 0.07f, jabFrom = 0.1f, bow = 0.08f, palmOff = 0.03f;
        [Tooltip("The needle points this far down from the chest bone's own forward, deg (the skin of the upper chest leans back from it)")] public float needleDown = 28f;
        [Tooltip("Which way the left elbow points")] public Vector3 elbow = new Vector3(-0.6f, -1f, 0f);
        [Tooltip("The rifle low in the right hand: the hand from the chest, the barrel's way")] public Vector3 lowPos = new Vector3(0.24f, -0.36f, 0.16f), lowBarrel = new Vector3(-0.1f, -0.5f, 0.85f);
    }
}
