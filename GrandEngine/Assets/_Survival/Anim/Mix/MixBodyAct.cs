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
        ArmAct actKind; float actU, actS = 1f, actW, actClipW, actOutS = 0.3f; bool actOut, actTouched, actHeard; Vector3? actAt; int actLayer = -1; Transform actHand; Vector3 palmMid; bool actBroken, actHigh; float actT; Vector3 footL, footR; Quaternion footQL, footQR; float feetKeep; bool feetFree; Vector3 freeL, freeR; public string ActDbg = "";
        /// <summary>He is turned to the thing he bends to: nobody else turns him back</summary>
        public bool ActFaces => Whole(Acting); Transform headB; Quaternion headBind = Quaternion.identity;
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
        static bool Whole(ArmAct k) => k == ArmAct.SetDown || k == ArmAct.PickUp || k == ArmAct.Search;
        static bool Stows(ArmAct k) => k == ArmAct.Eat || k == ArmAct.Search;
        bool ActStow => actKind != ArmAct.None && !actOut && Stows(actKind);
        /// <summary>He can begin one now</summary>
        public bool CanAct => !Dead && climb == null && !exiting && study == null && !rolling && !falling && OnGround && !MoveAct.Busy && HandsLayerW < 0.05f && Acting == ArmAct.None;

        /// <summary>Begin a movement. seconds: how long it takes (under 0: the setting's own; 0: no movement, the touch comes at once). target: the thing on the ground, if any. False: nothing is shown, the rule goes on alone</summary>
        public bool Act(ArmAct kind, float seconds = -1f, Vector3? target = null)
        {
            if (kind == ArmAct.None) return false; var a = Settings.act;
            if (seconds < 0f) seconds = kind == ArmAct.Eat ? a.eatS : kind == ArmAct.Inject ? a.injS : kind == ArmAct.Search ? a.searchS : a.reachS;
            if (seconds <= 0f) { ActTouch?.Invoke(kind); return false; }
            if (!CanAct || !ActHand) return false; int layer = -1; bool high = false;
            if (Whole(kind))
            {
                if (Walker.Move.sqrMagnitude > 0.01f) return false;
                if (target.HasValue) { var d = target.Value - transform.position; float up = d.y; d.y = 0f; if (d.magnitude > a.reachM || up < -0.5f || up > 1.6f) return false; high = kind == ArmAct.Search && up > a.highM; } // further off than he can reach: nothing is shown rather than a hand in the air
            }
            if (kind != ArmAct.Inject) { layer = Anim.GetLayerIndex(kind == ArmAct.Eat ? ActUpper : ActWhole); if (layer < 0 || !Anim.HasState(layer, Animator.StringToHash(ActState(kind, high)))) return false; }
            if (actClipW > 0f && layer != actLayer && actLayer >= 0) { Anim.SetLayerWeight(actLayer, 0f); actClipW = 0f; }
            actKind = kind; actS = seconds; actU = 0f; actAt = target; actHigh = high; actT = 0f; actLayer = layer; actOut = actTouched = actBroken = false; actHeard = true;
            feetKeep = 1f; feetFree = false;
            if (Whole(kind)) { float yaw = BodyYaw; if (target.HasValue) { var d = target.Value - transform.position; d.y = 0f; if (d.magnitude > 0.15f) yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; } TurnTo(yaw, Mathf.Lerp(0.05f, a.turnS, Mathf.Abs(Mathf.DeltaAngle(BodyYaw, yaw)) / 90f)); } // he faces the thing; his torso does not bend to the view meanwhile
            return true;
        }
        /// <summary>How far the rule is, 0 to 1, each frame: its own clock leads. Not called: the movement goes by its seconds</summary>
        public void ActShare(float share) { if (Acting == ArmAct.None) return; actU = Mathf.Clamp01(share); actHeard = true; }
        /// <summary>Broken off: it fades out</summary>
        public void ActStop() { if (Acting == ArmAct.None) return; ActOut(actKind == ArmAct.Inject ? Settings.act.stopS : Settings.act.stopWholeS); actBroken = true; }
        void ActOut(float s) { actOut = true; actOutS = s; if (Whole(actKind)) FaceFree(); }
        static string ActState(ArmAct k, bool high) => k == ArmAct.Search && high ? "Act SearchHigh" : "Act " + k;

        void ActStep(float dt)
        {
            if (actKind == ArmAct.None) return; var a = Settings.act;
            bool clip0 = actKind != ArmAct.Inject; if (!actOut)
            {
                if (Dead || climb != null || exiting || rolling || falling || MoveAct.Busy || handsOn) { ActOut(clip0 ? a.stopClipS : a.stopS); actBroken = true; }
                else if (Whole(actKind) && Walker.Move.sqrMagnitude > 0.01f) ActStop(); // he walks off
                else
                {
                    actT += dt; if (!actHeard) actU = Mathf.Min(1f, actU + dt / actS); actHeard = false;
                    if (!actTouched && (actKind == ArmAct.Search ? actT >= a.searchInS : actU >= (actKind == ArmAct.Inject ? a.jabAt : actKind == ArmAct.Eat ? a.eatTouch : a.touchAt))) { actTouched = true; ActTouch?.Invoke(actKind); }
                    if (actU >= (actKind == ArmAct.Inject ? a.jabEnd : 0.999f) && actKind != ArmAct.Search || actU >= 0.999f) ActOut(a.outS);
                }
            }
            float inS = Mathf.Max(0.05f, a.inS); bool clip = actKind != ArmAct.Inject;
            actW = Mathf.MoveTowards(actW, !actOut && !clip ? 1f : 0f, dt / (actOut ? Mathf.Max(0.05f, actOutS) : inS)); actClipW = Mathf.MoveTowards(actClipW, !actOut && clip ? 1f : 0f, dt / (actOut ? Mathf.Max(0.05f, actOutS) : inS));
            if (ActStow) StowKeepUntil = Mathf.Max(StowKeepUntil, Time.time + 0.05f); // on his back; it comes back as after a climb, in one reach
            if (clip && actLayer >= 0) { Anim.SetLayerWeight(actLayer, Mathf.SmoothStep(0f, 1f, actClipW)); Anim.Play(Animator.StringToHash(ActState(actKind, actHigh)), actLayer, Mathf.Clamp(ActClipAt(), 0f, 0.999f)); }
            if (actOut && actW <= 0f && actClipW <= 0f) actKind = ArmAct.None;
        }

        /// <summary>For the gate: how deep the rifle is in his body now, m, and in which part</summary>
        public float RifleInBody(out string part) { part = ""; if (!Rifle || !handR) return 0f; GunDepths(); part = ClimbBodyPart; return ClimbInBody; }

        /// <summary>Which part of the clip is shown now (0 to 1 of the whole take): the takes are 5 to 10 s long and stand about at both ends</summary>
        float ActClipAt()
        {
            var a = Settings.act; float Two(Vector3 k) => actU < a.touchAt ? Mathf.Lerp(k.x, k.y, actU / a.touchAt) : Mathf.Lerp(k.y, k.z, (actU - a.touchAt) / (1f - a.touchAt));
            switch (actKind)
            {
                case ArmAct.Eat: return Mathf.Lerp(a.eatClip.x, a.eatClip.y, actU);
                case ArmAct.PickUp: return Two(a.pickClip);
                case ArmAct.SetDown: return Two(a.downClip);
                default: return actHigh ? Mathf.PingPong(actT / 4.8f, 1f) : Mathf.Lerp(a.searchClip.x, a.searchClip.y, Mathf.SmoothStep(0f, 1f, actT / Mathf.Max(0.05f, a.searchInS))) + 0.015f * Mathf.Sin(Mathf.Max(0f, actT - a.searchInS) * 1.7f);
            }
        }
        /// <summary>How much the hand is pulled to the thing now</summary>
        float ActPull()
        {
            var a = Settings.act; float w = Mathf.SmoothStep(0f, 1f, actClipW); if (w <= 0f) return 0f; float S(float x, float y, float v) => Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(x, y, v));
            switch (actKind)
            {
                case ArmAct.Eat: return w * S(a.mouthIn.x, a.mouthIn.y, actU) * (1f - S(a.mouthOut.x, a.mouthOut.y, actU));
                case ArmAct.Search: return w * S(a.searchInS * 0.3f, a.searchInS, actT);
                default: return w * S(0f, a.touchAt * 0.95f, actU) * (1f - S(a.touchAt + 0.05f, 0.95f, actU));
            }
        }
        /// <summary>His mouth</summary>
        public Vector3 Mouth => headB ? headB.position + headB.rotation * headBind * Settings.act.mouth : transform.position + Vector3.up * 1.6f;

        /// <summary>Before the feet are set: the thing is further off than his arm is long, so his hips go toward it and his feet stay</summary>
        void ActHips()
        {
            if (!ftL || !ftR || !upL || !upR || !hips || !armL || !foreL || !handL) return;
            bool bent = Whole(actKind) && actClipW > 0f; if (!bent && !(feetFree && feetKeep > 0f)) { var iq = Quaternion.Inverse(transform.rotation); footL = iq * (ftL.position - transform.position); footR = iq * (ftR.position - transform.position); footQL = iq * ftL.rotation; footQR = iq * ftR.rotation; return; } // how his feet stand, before the ground moves them: they stay so (the clips have theirs side by side)
            if (Dead || climb != null) { feetKeep = 0f; return; } bool go = !feetFree && (MoveAct.Busy || Walker.Move.sqrMagnitude > 0.01f); if (feetFree) feetKeep = Mathf.MoveTowards(feetKeep, 0f, Time.deltaTime / Mathf.Max(0.05f, MoveAct.Busy ? Settings.act.stopClipS : Settings.act.walkOffS)); float k = bent && actAt.HasValue ? ActPull() : 0f;
            float arm = (foreL.position - armL.position).magnitude + (handL.position - foreL.position).magnitude; var to = (actAt ?? armL.position) - armL.position; float need = Mathf.Clamp(to.magnitude - arm * 0.97f, 0f, Settings.act.leanM); ActDbg = $"k {k:0.00} far {to.magnitude:0.00} arm {arm:0.00} yaw {BodyYaw:0}";
            float keep = Mathf.SmoothStep(0f, 1f, feetKeep); var tq = transform.rotation;
            if (go) { feetFree = true; var iq = Quaternion.Inverse(tq); freeL = footL - iq * (ftL.position - transform.position); freeR = footR - iq * (ftR.position - transform.position); } // he goes: what is left between his feet and the step under them runs out on top of the step
            Vector3 fl = feetFree ? ftL.position + tq * freeL * keep : transform.position + tq * footL, fr = feetFree ? ftR.position + tq * freeR * keep : transform.position + tq * footR; Quaternion ql = Quaternion.Slerp(ftL.rotation, tq * footQL, keep), qr = Quaternion.Slerp(ftR.rotation, tq * footQR, keep); hips.position += to.normalized * need * k;
            float Over(Transform u, Transform l, Transform f, Vector3 goal) { float leg = ((l.position - u.position).magnitude + (f.position - l.position).magnitude) * 0.985f; var d = goal - u.position; float flat = d.x * d.x + d.z * d.z; return -d.y - Mathf.Sqrt(Mathf.Max(0f, leg * leg - flat)); }
            hips.position += Vector3.down * Mathf.Clamp(Mathf.Max(Over(upL, loL, ftL, fl), Over(upR, loR, ftR, fr)) + Mathf.Min(0.04f, hip), 0f, 0.15f) * Mathf.SmoothStep(0f, 1f, actClipW) * keep; // the clip stands straighter than he does: his hips come down till both feet reach their place
            TwoBone(upL, loL, ftL, fl); TwoBone(upR, loR, ftR, fr); ftL.rotation = ql; ftR.rotation = qr;
        }

        /// <summary>The hand (both, when he searches) goes to the thing itself, whatever the clip's own height and place</summary>
        void ActReach()
        {
            float k = ActPull(); if (k <= 0f || !ActHand || Dead) return;
            void To(Transform a, Transform b, Transform h, Vector3 palm, Vector3 goal) { var q = h.rotation; TwoBone(a, b, h, h.position + (goal - palm) * k); h.rotation = q; }
            if (actKind == ArmAct.Eat) { To(armL, foreL, handL, ActHand.position, Mouth + headB.rotation * headBind * Vector3.forward * 0.05f); return; }
            if (!actAt.HasValue) return; var at = actAt.Value;
            if (actKind != ArmAct.Search) { To(armL, foreL, handL, ActHand.position, at); return; }
            var r = Quaternion.Euler(0f, BodyYaw, 0f); float t = Mathf.Max(0f, actT - Settings.act.searchInS); var m = Settings.act.rummage;
            Vector3 Round(float p) => r * new Vector3(m.x * Mathf.Sin(t * 5.3f + p), m.y * Mathf.Sin(t * 7.1f + p * 2f), m.z * Mathf.Sin(t * 4.1f + p * 1.3f)) * Mathf.Clamp01(t / 0.3f);
            To(armL, foreL, handL, ActHand.position, at + r * Vector3.left * 0.13f + Round(0f)); To(armR, foreR, handR, handR.TransformPoint(Settings.gripPos), at + r * Vector3.right * 0.13f + Round(2.4f));
        }

        float ActEase => Mathf.SmoothStep(0f, 1f, actW);
        Quaternion ChestLevel() { var f = Vector3.ProjectOnPlane(chestB.rotation * chestBind * Vector3.forward, Vector3.up); return Quaternion.LookRotation(f.sqrMagnitude > 0.01f ? f : transform.forward, Vector3.up); }

        /// <summary>The injector: the rifle goes low in his right hand, one-handed, before the near-wall check looks at it</summary>
        void ActRifle()
        {
            float w = Mathf.Max(ActEase, actKind == ArmAct.SetDown || actKind == ArmAct.PickUp ? Mathf.SmoothStep(0f, 1f, actClipW) : 0f); if (w <= 0f || !chestB || !handR || Dead || !RifleOn || actKind != ArmAct.Inject && stowW >= 1f) return; /* on his back: nothing in the right hand to keep out of the way */ var s = Settings; var a = s.act; var frame = ChestLevel(); bool inj = actKind == ArmAct.Inject; var pos = inj ? a.lowPos : a.sidePos; var barrel = inj ? a.lowBarrel : a.sideBarrel; if (!inj) frame = Quaternion.Euler(0f, BodyYaw, 0f);
            var q0 = handR.rotation * s.gripRot; var rq = Quaternion.Slerp(q0, frame * Quaternion.LookRotation(barrel.normalized, Vector3.up), w);
            TwoBone(armR, foreR, handR, Vector3.Lerp(handR.position, chestB.position + frame * pos, w)); handR.rotation = rq * Quaternion.Inverse(s.gripRot);
        }

        /// <summary>The injector: his left hand, after it was put on the rifle: belt, jab, and back</summary>
        void ActLeft()
        {
            ActReach(); float w = ActEase; if (w <= 0f || !chestB || !hips || !ActHand || Dead) return; var a = Settings.act; var lv = ChestLevel(); var c = chestB.rotation * chestBind;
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
        [Tooltip("In, out, and out when broken off, s")] public float inS = 0.22f, outS = 0.35f, stopS = 0.15f, stopWholeS = 0.3f, stopClipS = 0.24f, walkOffS = 0.4f;
        [Tooltip("The clips: his hand touches the thing at this share")] public float touchAt = 0.45f, eatTouch = 0.35f, searchInS = 0.7f;
        [Tooltip("What of each take is shown: eating from, to; picking up and setting down from, the touch, to; searching from, bent down")] public Vector2 eatClip = new Vector2(0.22f, 0.66f), searchClip = new Vector2(0.08f, 0.25f); public Vector3 pickClip = new Vector3(0.05f, 0.25f, 0.46f), downClip = new Vector3(0.3f, 0.55f, 0.76f);
        [Tooltip("Eating: the hand comes to the mouth and leaves it, shares; the mouth from the head bone")] public Vector2 mouthIn = new Vector2(0.12f, 0.3f), mouthOut = new Vector2(0.72f, 0.9f); public Vector3 mouth = new Vector3(0f, 0.03f, 0.155f);
        [Tooltip("The furthest thing he reaches for, m; how far his hips go toward it; the turn to it, s for 90 deg; a thing to search over this height: standing")] public float reachM = 1f, leanM = 0.3f, turnS = 0.3f, highM = 0.7f;
        [Tooltip("The hands go about in what he searches (right, up, forward, m)")] public Vector3 rummage = new Vector3(0.05f, 0.05f, 0.07f);
        [Tooltip("The injector, shares of its time: the hand leaves the belt, the jab begins, the needle is in, the hand goes back")] public float beltOff = 0.3f, jabGo = 0.5f, jabAt = 0.6f, jabEnd = 0.8f;
        [Tooltip("The belt from the hips (right, up, forward, m); where the needle goes in, from the chest bone; the needle's end from the middle of the palm; the jab's run-up; how far the way up bows out")] public Vector3 belt = new Vector3(-0.21f, 0.02f, 0.08f), jab = new Vector3(0.03f, 0.08f, 0.13f); public float needle = 0.07f, jabFrom = 0.1f, bow = 0.08f, palmOff = 0.03f;
        [Tooltip("The needle points this far down from the chest bone's own forward, deg (the skin of the upper chest leans back from it)")] public float needleDown = 28f;
        [Tooltip("Which way the left elbow points")] public Vector3 elbow = new Vector3(-0.6f, -1f, 0f);
        [Tooltip("The rifle low in the right hand: the hand from the chest, the barrel's way")] public Vector3 lowPos = new Vector3(0.24f, -0.36f, 0.16f), lowBarrel = new Vector3(-0.1f, -0.5f, 0.85f);
        [Tooltip("The rifle at his right side while he bends to the ground: the hand from the chest, the barrel's way")] public Vector3 sidePos = new Vector3(0.36f, -0.22f, -0.02f), sideBarrel = new Vector3(0.2f, 0.1f, 1f);
    }
}
