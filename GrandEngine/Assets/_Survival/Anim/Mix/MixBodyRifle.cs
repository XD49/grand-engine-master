using GE.Survival.Move;
using UnityEngine;

namespace GE.Survival.AnimMix
{
    // ANIM-3 (director 12-23: "a lot of the time the gun is not in the hand after the climb ... acting like he is holding a gun, but no gun in hand"). Every walk, run and fall clip holds
    // a rifle. While it is kept on his back off a climb (StowKeepUntil) his arms hang and swing instead, and it comes back in one move: the right hand reaches behind him, takes it
    // (the swap, one moment), and brings it round to the front. The rifle's place and his arms are one thing, driven from here.
    public sealed partial class MixBody
    {
        float relaxW, relaxFrom, reachFar = 1f, reachT = -1f, tookW, runArm; bool tookIt; Vector3 backP, tookP; Quaternion backQ = Quaternion.identity, tookQ = Quaternion.identity;
        Quaternion bArmL, bForeL, bHandL, bArmR, bForeR, bHandR; Vector3 dArmL, dForeL, dArmR, dForeR; bool haveRest;
        /// <summary>How far his arms hang instead of holding the rifle, 0 to 1; his hand is on its way to the rifle or back with it</summary>
        public float RelaxW => relaxW; public bool Reaching => reachT >= 0f; /// <summary>How far his hand was from the rifle when it set off, m</summary>
        public float ReachM { get; private set; }
        bool OffWall => climb == null || climb.name == "climb crouch to stand rifle"; // the last clip of the gear climb's way over the edge: he stands up in it
        bool Kept => OffWall && !Dead && RifleOn && (!Aiming || ActStow || MoveAct.KnockedUntil > Time.time /* knocked down he takes nothing */) && !rolling && Time.time < StowKeepUntil;

        void RestBind()
        {   // the pose he is built in (arms out to the sides), as seen from the body
            haveRest = armL && foreL && handL && armR && foreR && handR; if (!haveRest) return; var q = Quaternion.Inverse(transform.rotation);
            bArmL = q * armL.rotation; bForeL = q * foreL.rotation; bHandL = q * handL.rotation; bArmR = q * armR.rotation; bForeR = q * foreR.rotation; bHandR = q * handR.rotation;
            dArmL = (q * (foreL.position - armL.position)).normalized; dForeL = (q * (handL.position - foreL.position)).normalized; dArmR = (q * (foreR.position - armR.position)).normalized; dForeR = (q * (handR.position - foreR.position)).normalized;
        }

        /// <summary>Before the bones are written: where the rifle was shown on his back in the last frame, from the chest (the gear climb lays it its own way)</summary>
        void RifleWas() { if (Rifle && chestB) { backP = chestB.InverseTransformPoint(Rifle.position); backQ = Quaternion.Inverse(chestB.rotation) * Rifle.rotation; } }

        void RifleArms()
        {
            var s = Settings; float dt = Time.deltaTime; bool kept = Kept; if (!haveRest) return;
            // off every climb, also the quick ways out (his arms are not hanging yet: they go there while he reaches) and when he aims at once
            if (reachT < 0f && !kept && stowW > 0.95f && climb == null && !handsOn && handsLayerW <= 0f && !Dead && !rolling && RifleOn) { reachT = 0f; tookIt = false; relaxFrom = relaxW; ReachM = Vector3.Distance(handR.position, chestB.TransformPoint(backP)); reachFar = Mathf.Clamp(ReachM / Mathf.Max(0.1f, s.reachFarM) + s.reachHigh * Mathf.Max(0f, handR.position.y - armR.position.y), exiting ? s.reachExit : 1f, 2.1f); /* from over his head it has further to go; while the way out still carries him the two add up */ }
            if (reachT >= 0f)
            {
                if (climb != null || Dead || rolling || !RifleOn) reachT = -1f;
                else { reachT += dt / Mathf.Max(0.05f, (Aiming ? s.reachAimS : s.reachS) * (tookIt ? 1f : reachFar)); if (!tookIt && kept) reachT = -1f; else if (reachT >= 1f) reachT = -1f; }
            }
            if (reachT >= 0f && tookIt) relaxW = 1f - Mathf.SmoothStep(0f, 1f, (reachT - 0.5f) / 0.5f);
            else if (reachT >= 0f) relaxW = Mathf.Lerp(relaxFrom, 1f, Mathf.SmoothStep(0f, 1f, reachT / 0.5f));
            else relaxW = Mathf.MoveTowards(relaxW, kept ? 1f : 0f, dt / (kept ? Mathf.Max(0.05f, s.restArmS) : 0.15f));
            if (relaxW > 0f) Hang((reachT >= 0f ? relaxW : Mathf.SmoothStep(0f, 1f, relaxW)) * (1f - Mathf.SmoothStep(0f, 1f, actClipW)) * (1f - ChopW) * SwingMath.HangShare(PlainW * Mathf.SmoothStep(0f, 1f, emptyW), Settings.swingLess) /* WALK-UNARMED-1: empty hands: the plain clips swing his arms; WALK-HEAVY-1: all but this share of it */, SwingMath.OwnSwing(PlainW * Mathf.SmoothStep(0f, 1f, emptyW), Settings.swingLess)); // AXE-MIX: a chop clip has his arms (the hanging arms lay over it whole: the clip's arms were never on him)
            if (reachT < 0f) return;
            var rp = chestB.TransformPoint(backP); var rq = chestB.rotation * backQ;
            if (!tookIt)
            {   // to it
                float w = Mathf.SmoothStep(0f, 1f, reachT / 0.5f); var hq = rq * Quaternion.Inverse(s.gripRot); var hp = rp - hq * Vector3.Scale(s.gripPos, handR.lossyScale);
                handAtBack = chestB.InverseTransformPoint(hp); handQBack = Quaternion.Inverse(chestB.rotation) * hq; Reach(w);
                if (reachT >= 0.5f) { tookIt = true; stowW = 0f; tookW = 1f; tookP = handR.InverseTransformPoint(rp) - s.gripPos; tookQ = Quaternion.Inverse(handR.rotation * s.gripRot) * rq; StowKeepUntil = 0f; }
            }
            else Reach(1f - Mathf.SmoothStep(0f, 1f, (reachT - 0.5f) / 0.5f)); // and back to the front with it
        }
        bool ownGo; float ownT; Vector3 ownP, latP; Quaternion ownQ, latQ = Quaternion.identity;
        Vector3 handAtBack; Quaternion handQBack = Quaternion.identity;
        void Reach(float w)
        {
            var side = chestB.rotation * chestBind * Vector3.right; var goal = chestB.TransformPoint(handAtBack); var q = Quaternion.Slerp(handR.rotation, chestB.rotation * handQBack, w);
            TwoBone(armR, foreR, handR, Vector3.Lerp(handR.position, goal, w) + side * (Settings.reachOut * Mathf.Sin(w * Mathf.PI))); handR.rotation = q; // round his side, not through him
        }

        /// <summary>His arms hang by his sides and swing against his legs; faster, the elbows bend; in the air they are out</summary>
        void Hang(float w, float own = 1f)
        {
            var s = Settings; bool air = State == "Fall" || State == "JumpUp"; runArm = Mathf.MoveTowards(runArm, Mathf.InverseLerp(2.5f, 6f, Speed), Time.deltaTime / 0.25f); airArm = Mathf.MoveTowards(airArm, air ? 1f : 0f, Time.deltaTime / 0.25f);
            var c = chestB.rotation * chestBind; var f = Vector3.ProjectOnPlane(c * Vector3.forward, Vector3.up); if (f.sqrMagnitude < 0.05f) f = transform.forward; var root = Quaternion.Slerp(c, Quaternion.LookRotation(f, Vector3.up), 0.6f);
            float Leg(Transform a, Transform b) { var d = Quaternion.Inverse(transform.rotation) * (b.position - a.position); return Mathf.Atan2(d.z, -d.y) * Mathf.Rad2Deg; }
            float mid = upL && upR ? (Leg(upL, loL) - Leg(upR, loR)) * 0.5f : 0f, swing = Mathf.Clamp(mid * s.restArmSwing, -35f, 35f) * (1f - airArm) * own;
            void Arm(Transform a, Transform b, Transform h, Quaternion qa, Quaternion qb, Quaternion qh, Vector3 da, Vector3 db, float sideX, float sw)
            {
                float outA = Mathf.Lerp(s.restArmOut, 40f, airArm), bend = Mathf.Lerp(Mathf.Lerp(s.restElbow, 75f, runArm), 45f, airArm); // swung forward from straight down, out to its side
                var up = Quaternion.AngleAxis(-sw + 6f * runArm, Vector3.right) * Quaternion.AngleAxis(sideX * outA, Vector3.forward); var upper = up * Vector3.down; var fore = up * (Quaternion.AngleAxis(-bend, Vector3.right) * Vector3.down);
                var ra = Quaternion.FromToRotation(da, Vector3.down); var rb = Quaternion.FromToRotation(db, Vector3.down); Quaternion bq = up * Quaternion.AngleAxis(-bend, Vector3.right);
                var ta = root * up * ra * qa; var tb = root * bq * rb * qb; var th = root * bq * rb * qh; Quaternion wa = a.rotation, wb = b.rotation, wh = h.rotation;
                a.rotation = Quaternion.Slerp(wa, ta, w); b.rotation = Quaternion.Slerp(wb, tb, w); h.rotation = Quaternion.Slerp(wh, th, w);
            }
            Arm(armL, foreL, handL, bArmL, bForeL, bHandL, dArmL, dForeL, -1f, -swing); Arm(armR, foreR, handR, bArmR, bForeR, bHandR, dArmR, dForeR, 1f, swing);
        }
        float airArm;

        // ANIM-3 (Coder 2, 12-23: after a let-go the left hand went 15 to 27 cm into the block): the fall clip reaches forward for the rifle, and he falls close along the face. Till he is down and clear of it both hands stay in front of it
        Vector3 facePt, faceInto; float faceT = -9f;
        /// <summary>He let go of an edge: crest = a point on it, into = into the wall</summary>
        public void FallAlong(Vector3 crest, Vector3 into) { facePt = crest; faceInto = into; faceT = Time.time; }
        void OffFace(Transform a, Transform b, Transform h)
        {
            float t = Time.time - faceT; if (t > Settings.fallFaceS || climb != null || Dead || !h) return; float w = Mathf.InverseLerp(Settings.fallFaceS, Settings.fallFaceS - 0.4f, t); var p = h.position; if (p.y > facePt.y + 0.02f) return;
            float d = Vector3.Dot(p - facePt, faceInto) + 0.06f; if (d <= 0f) return; w *= Mathf.InverseLerp(0.02f, -0.12f, p.y - facePt.y); var q = h.rotation; TwoBone(a, b, h, p - faceInto * (d * w)); h.rotation = q;
        }

        /// <summary>The body has the last word: once his hand has it, it is in his hand (the gear climb brings it back on its own clock); what the hand was off it by is gone in a moment</summary>
        void RifleTaken()
        {
            if (Rifle && chestB && reachT >= 0f && !tookIt) { Rifle.SetPositionAndRotation(chestB.TransformPoint(backP), chestB.rotation * backQ); return; } // it lies still till his hand has it (the gear climb starts it on its way as soon as the wait is over)
            if (Rifle && ownGo && OffWall && !Dead && RifleOn) Rifle.SetPositionAndRotation(ownP, ownQ); // on its way back with no reach (he aims at once, he dodges): the same clock as his arms
            if (tookW <= 0f || !Rifle || climb != null || Dead || stowW > 0f) { tookW = 0f; return; }
            tookW = Mathf.MoveTowards(tookW, 0f, Time.deltaTime / 0.6f); float e = Mathf.InverseLerp(0.7f, 1f, tookW); e = e * e * (3f - 2f * e); var s = Settings; // eased in over 0.18 s; held to the hand 0.6 s in all
            Rifle.SetPositionAndRotation(handR.TransformPoint(s.gripPos + tookP * e), handR.rotation * s.gripRot * Quaternion.Slerp(Quaternion.identity, tookQ, e));
        }
    }
}
