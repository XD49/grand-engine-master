using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Anim
{
    // On the body (a Humanoid model with an Animator, a child of the Walker). The Walker decides where the character is;
    // this only shows it: picks the gait, cadence and stride length from the Walker's real speed, then in the IK pass places
    // the feet (further along for a longer stride, held where they landed while planted, on the real ground, sunk into
    // snow), drops the hips so the legs reach and leans the body. Root motion is off: the body never moves the mover.
    [RequireComponent(typeof(Animator))]
    public sealed class BodyRig : MonoBehaviour
    {
        public AnimSettings Settings;
        public Walker Walker;
        public IGroundQuery Ground;
        public System.Func<float, float, bool> Pressed;   // is there a foot print here already (no more sinking)
        public System.Action<Vector3, Vector3> Press;      // press a sole's print at a planted foot (ankle, ball of the foot)
        public System.Action<Vector3, Vector3, float> PloughPress; // 3b: a ploughing foot cuts the trench (ankle, ball, sole height)
        public TorsoShape Torso;                           // this body's torso, measured from its mesh (AnimRig)
        public float ArmL, ArmR, ArmMaxL, ArmMaxR;         // read only: how far each upper arm is turned out now / at most (degrees)

        public static readonly int GaitId = Animator.StringToHash("Gait"), PloughId = Animator.StringToHash("Plough");

        [Header("Read only")]
        public float BodySpeed, GaitParam, Rate, Warp = 1f, HipDrop, SinkHere, LeanDeg, SlopeAlong, LegLength, BodyLift;
        public float GroundL, GroundR;   // the ground each foot was put on, world y
        // measured from this body's legs (rest pose): the knee bone and the ankle over the sole (no typed per-body numbers)
        public float KneeHeight, AnkleHeight;
        // 3b deep snow: plough share now (0 = step over, 1 = plough), the share of running now (6), and for the check: the most
        // a knee rose over its hip (m), the most a swinging sole rose over its ground (share of the knee height)
        public System.Func<float> PushLoose; // S0-MOVE: the loose snow the mover pushes through (null without its rules)
        public float Plough, RunShare, KneeOverHipMax = -9f, SoleOverKneeMax;
        public void ResetLegMeasure() { KneeOverHipMax = -9f; SoleOverKneeMax = 0f; RunFrames = FlightFrames = 0; RunSoleMax = 0f; PitchSum = 0f; PitchMax = -90f; PitchN = 0; }
        // 6, for the check: the torso's lean (hips to neck) forward of the rest pose, degrees, now / summed / most; running frames,
        // frames with both soles off their ground (flight), the highest a running sole rose (share of the knee height)
        public float RestPitch, TorsoPitch, HeadUp, PitchSum, PitchMax = -90f, RunSoleMax; public int PitchN, RunFrames, FlightFrames;
        public bool LockedL, LockedR, IkRan;
        public int LockFrames, LockedFrames, Releases, PullReleases; public float ReleaseOffSum, ReleaseOffMax; // per foot-frame, how often a foot was held (check numbers)

        // a held foot: the toe (ball of the foot) stays where it came down; the ankle is put back from it along the foot,
        // so at heel-off the foot rolls over the toe instead of the toe sweeping back. Plant = the clip's own toe is low and
        // hardly moving over the ground (the clip's contact, read from its foot curves as they play); release = it lifts or
        // moves off. After release the held offset fades while the foot follows its swing (no drag back, no pop).
        struct FootLock { public bool Planted, HavePrev; public Vector3 Toe, Prev, Off; public float W, Speed; }
        FootLock lockL, lockR;
        Vector3 toeOffL, toeOffR; bool haveToeOff; float minToeL = float.MaxValue, minToeR = float.MaxValue; // the clip's lowest toe over its plane (the toe on the ground) // toe from the ankle, in the IK goal's frame (measured from the bones)
        Quaternion setRotL = Quaternion.identity, setRotR = Quaternion.identity; Vector3 setPosL, setPosR; public float ReachErrL, ReachErrR, ReachSum; public int ReachN;
        float bobMid, lead; bool haveBob;
        Animator anim; float rate = 1f, warp = 1f, hip, sink, lean, liftL, liftR, smoothY; bool haveY; Vector3 lastWalker;
        public Animator Anim => anim ? anim : anim = GetComponent<Animator>();

        void OnEnable() { Anim.applyRootMotion = false; hip = sink = lean = 0f; rate = warp = 1f; haveY = false; lockL = lockR = default; minToeL = minToeR = float.MaxValue; twistF.Reset(); ResetTwistMeasure(); }

        void Start()
        {
            var a = Anim; var ul = a.GetBoneTransform(HumanBodyBones.LeftUpperLeg); var ll = a.GetBoneTransform(HumanBodyBones.LeftLowerLeg); var f = a.GetBoneTransform(HumanBodyBones.LeftFoot);
            LegLength = ul && ll && f ? Vector3.Distance(ul.position, ll.position) + Vector3.Distance(ll.position, f.position) : 0.9f;
            // the sole: the lowest of the foot and toe bones in the rest pose (the toe bone sits at the ball, near the floor)
            var t = a.GetBoneTransform(HumanBodyBones.LeftToes); float sole = f ? (t ? Mathf.Min(f.position.y, t.position.y) : f.position.y - 0.08f) : 0f;
            KneeHeight = ll && f ? ll.position.y - sole : LegLength * 0.5f; AnkleHeight = f ? f.position.y - sole : 0.08f;
            if (KneeHeight < LegLength * 0.3f) KneeHeight = LegLength * 0.5f; // a rest pose that is not standing: fall back on the leg's half
            // the torso's own lean in the rest pose (hips to neck): the run's lean cap is counted from it
            var hp = a.GetBoneTransform(HumanBodyBones.Hips); var nk = a.GetBoneTransform(HumanBodyBones.Neck) ?? a.GetBoneTransform(HumanBodyBones.Head);
            RestPitch = hp && nk ? LocoMath.Pitch(nk.position - hp.position, transform.forward) : 0f;
        }

        // a placed walker jumps: the body jumps with it (no smoothing across a teleport)
        public void Snap() { haveY = false; hip = 0f; lockL = lockR = default; }

        // after the IK: the toe's place relative to the ankle goal (fixed by the skeleton), and how far the ankle missed its goal
        void LateUpdate()
        {
            var a = Anim; if (!IkRan) return;
            var fl = a.GetBoneTransform(HumanBodyBones.LeftFoot); var fr = a.GetBoneTransform(HumanBodyBones.RightFoot);
            var tl = a.GetBoneTransform(HumanBodyBones.LeftToes); var tr = a.GetBoneTransform(HumanBodyBones.RightToes);
            if (!fl || !fr || !tl || !tr) return;
            var ol = Quaternion.Inverse(setRotL) * (tl.position - fl.position); var or = Quaternion.Inverse(setRotR) * (tr.position - fr.position);
            if (!haveToeOff) { toeOffL = ol; toeOffR = or; haveToeOff = true; }
            else { toeOffL = Vector3.Lerp(toeOffL, ol, 0.05f); toeOffR = Vector3.Lerp(toeOffR, or, 0.05f); }
            ReachErrL = Vector3.Distance(fl.position, setPosL); ReachErrR = Vector3.Distance(fr.position, setPosR); ReachSum += Mathf.Max(ReachErrL, ReachErrR); ReachN++;
            LegMeasure(fl, fr);
            UpperBody();
            ArmsClear();
        }

        void Update()
        {
            if (!Settings || !Walker) return;
            var a = Anim; a.applyRootMotion = false; var st = Settings.stride; bool on = Settings.layers.stride;
            // the capsule steps up and down over prints and pit edges in jumps; the body follows its height smoothly
            var wp = Walker.transform.position; float py = wp.y;
            if ((wp - lastWalker).sqrMagnitude > 1f) Snap(); // placed somewhere else
            lastWalker = wp;
            if (!haveY) { smoothY = py; haveY = true; }
            smoothY = Mathf.Clamp(LocoMath.Damp(smoothY, py, 0.1f, Time.deltaTime), py - 0.3f, py + 0.3f);
            BodyLift = smoothY - py; transform.localPosition = new Vector3(0f, BodyLift, 0f);

            // Humanoid clip speeds are in body units (divided by the body's scale): compare like with like
            float speed = Walker.Speed / Mathf.Max(0.1f, a.humanScale); BodySpeed = speed;
            var g = LocoMath.GaitFor(speed, st, on);
            a.SetFloat(GaitId, g.Param, st.gaitDamp, Time.deltaTime);
            GaitParam = a.GetFloat(GaitId);
            // cadence and stride follow what the blend tree shows now (the damped parameter), so stride x cadence = speed
            var now = on ? LocoMath.Split(speed, GaitParam, st) : new LocoMath.Gait { Param = GaitParam, Rate = 1f, Warp = 1f };
            // in deep snow the steps shorten (wading); the cadence makes up the speed
            if (on && Settings.layers.snow && SinkHere > 0f)
            {
                float k = Mathf.Clamp(1f - Settings.snow.strideShortPerSink * SinkHere, 0.5f, 1f);
                now.Warp *= k; now.Rate = Mathf.Min(now.Rate / k, st.maxRate * 1.4f);
            }
            // 3c: ploughing, the walk blends into the plough clip; it covers less ground per cycle, so the steps are placed further
            float clipShare = Settings.layers.ploughClip && Settings.layers.snow ? Plough : 0f; a.SetFloat(PloughId, clipShare);
            if (on && clipShare > 0f) { float w = Mathf.Clamp01(1f - Mathf.Abs(GaitParam - 1f)); now.Warp *= st.walkClipSpeed / Mathf.Max(0.1f, Mathf.Lerp(st.walkClipSpeed, st.ploughClipSpeed, clipShare * w)); }
            // 3b plough, 6 heavy run, the load: shorter steps, the cadence makes up the speed (stride x cadence = speed)
            if (on)
            {
                var L = Settings.layers; var fe = Settings.feel; RunShare = Mathf.Clamp01(GaitParam - 1f);
                float k = (L.plough && L.snow ? Mathf.Lerp(1f, Settings.snow.ploughStride, Plough) : 1f) * (L.heavyRun ? Mathf.Lerp(1f, fe.runStride, RunShare) : 1f) * (1f - fe.load * fe.loadStrideShort);
                now.Warp *= k; now.Rate = Mathf.Min(now.Rate / k, st.maxRate * 1.4f);
            }
            if (speed < 0.05f) { now.Rate = 1f; now.Warp = 1f; } // standing: the idle at its own pace
            rate = LocoMath.Damp(rate, now.Rate, 0.06f, Time.deltaTime); warp = LocoMath.Damp(warp, now.Warp, 0.06f, Time.deltaTime);
            a.speed = rate; Rate = rate; Warp = warp;
        }

        void OnAnimatorIK(int layer)
        {
            IkRan = true;
            var a = Anim; var s = Settings; if (!s || Ground == null) return;
            float dt = Time.deltaTime; var L = s.layers;
            Vector3 root = transform.position; float rootY = root.y;
            var vel = Walker.Controller.velocity; vel.y = 0f;
            var fwd = vel.sqrMagnitude > 0.04f ? vel.normalized : transform.forward;

            // layer 3: how deep the fresh snow is here and just ahead (where the next step goes)
            float sinkTarget = 0f;
            if (L.snow)
            {
                var ahead = root + fwd * s.snow.lookAhead;
                sinkTarget = Mathf.Max(SnowSink(root.x, root.z), SnowSink(ahead.x, ahead.z));
                // with S0-MOVE's rules on the mover, the snow under the body is already packed by its own pass: the legs wade
                // through what the mover pushes into (its loose read under the footprint and ahead), the same number that slows it
                if (PushLoose != null) sinkTarget = Mathf.Max(sinkTarget, PushLoose());
            }
            sink = LocoMath.Damp(sink, sinkTarget, s.snow.damp, dt); SinkHere = sink;
            // 3b: deeper than the foot can clear (loose depth over the knee height): plough instead of stepping over
            Plough = L.plough && L.snow && KneeHeight > 0.05f ? Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(s.snow.ploughStart, s.snow.ploughFull, sink / KneeHeight)) : 0f;
            // layer 4: lean with the slope along the way we go; layer 3: a little forward in deep snow
            SlopeAlong = LocoMath.SlopeAlong(Ground, root, fwd, s.lean.span);
            float leanTarget = (L.lean ? LocoMath.Lean(SlopeAlong, s.lean) : 0f) + (L.snow ? sink * s.snow.leanPerSink : 0f) + Plough * s.snow.ploughLeanDeg;
            lean = LocoMath.Damp(lean, leanTarget, s.lean.damp, dt); LeanDeg = lean;

            // the animated pose: feet goals and the body (centre of mass)
            var body0 = a.bodyPosition;
            // 6: heavy run: the clip's up-down bounce is scaled about its middle (less air time)
            float bob = body0.y - rootY; bobMid = haveBob ? LocoMath.Damp(bobMid, bob, 0.35f, dt) : bob; haveBob = true;
            if (L.heavyRun) body0.y -= (bob - bobMid) * (1f - s.feel.runBounceKeep) * RunShare;
            var pl = a.GetIKPosition(AvatarIKGoal.LeftFoot); var pr = a.GetIKPosition(AvatarIKGoal.RightFoot);
            var rl = a.GetIKRotation(AvatarIKGoal.LeftFoot); var rr = a.GetIKRotation(AvatarIKGoal.RightFoot);
            float plantL = a.leftFeetBottomHeight, plantR = a.rightFeetBottomHeight;
            float swingL = LocoMath.SwingShare(pl.y - rootY - plantL), swingR = LocoMath.SwingShare(pr.y - rootY - plantR);

            // layer 1: stride length. Each foot moves along the way we go by (warp - 1) x its distance ahead of the body;
            // the hips drop so the planted leg still reaches the longer step
            float alongL = Vector3.Dot(pl - body0, fwd), alongR = Vector3.Dot(pr - body0, fwd); lead = alongL - alongR;
            pl += fwd * alongL * (warp - 1f); pr += fwd * alongR * (warp - 1f);
            float warpDrop = Mathf.Max(LocoMath.WarpDrop(LegLength, alongL, warp) * (1f - swingL), LocoMath.WarpDrop(LegLength, alongR, warp) * (1f - swingR));

            // the soles' turn (tilt to the ground while down): the lock puts the ankle back from the held toe along it
            var ql = SoleRot(pl, rl, swingL, out float wl); var qr = SoleRot(pr, rr, swingR, out float wr);
            // the clip's own lowest toe height (its toe on the ground), slowly forgotten so a new gait finds its own
            minToeL = Mathf.Min(minToeL + dt * 0.02f, (pl + rl * toeOffL).y - rootY); minToeR = Mathf.Min(minToeR + dt * 0.02f, (pr + rr * toeOffR).y - rootY);
            // layer 1b: foot locking. A planted toe stays where it came down (in the world) until it lifts or moves off
            if (L.lockFeet) { pl = Lock(ref lockL, pl, rl, ql, toeOffL, minToeL, rootY, dt); pr = Lock(ref lockR, pr, rr, qr, toeOffR, minToeR, rootY, dt); }
            else { lockL = lockR = default; }
            LockedL = lockL.Planted; LockedR = lockR.Planted;

            float gl, gr, hipTarget;
            if (L.feet)
            {
                // layer 2: each foot on its own ground; the hips drop so the lower foot's bare ground reaches (in snow the
                // body stays up and the legs stand in the snow: only a share of the sink goes to the hips)
                float bareL = StandY(pl.x, pl.z), bareR = StandY(pr.x, pr.z);
                gl = SoleY(pl.x, pl.z); gr = SoleY(pr.x, pr.z);
                hipTarget = LocoMath.HipDrop(rootY, bareL, bareR, s.feet.maxHipDrop) + SnowHip() + warpDrop;
            }
            else
            {
                // no foot placement: the feet stay on the flat plane under the body (sunk with it into snow)
                float under = CoreFirm ? 0f : sink; // on Core's firm ground the mover itself is already down in the snow
                gl = gr = rootY - under; hipTarget = under + warpDrop;
            }
            // 6 + load: hips lower running and under a load
            hipTarget += LegLength * ((L.heavyRun ? s.feel.runHipShare * RunShare : 0f) + s.feel.load * s.feel.loadHipShare);
            GroundL = gl; GroundR = gr;
            hip = LocoMath.Damp(hip, hipTarget, s.feet.hipDamp, dt); HipDrop = hip;
            a.bodyPosition = body0 + Vector3.down * hip;
            var leanRot = Quaternion.AngleAxis(lean, Vector3.Cross(Vector3.up, fwd));
            a.bodyRotation = leanRot * a.bodyRotation;

            setPosL = Foot(a, AvatarIKGoal.LeftFoot, pl, ref ql, ref wl, toeOffL, minToeL, lockL.Planted, gl, rootY, swingL, ref liftL); setRotL = wl > 0f ? ql : rl;
            setPosR = Foot(a, AvatarIKGoal.RightFoot, pr, ref qr, ref wr, toeOffR, minToeR, lockR.Planted, gr, rootY, swingR, ref liftR); setRotR = wr > 0f ? qr : rr;
            // 3b: ploughing, each foot cuts the trench as it drags (a fresh cut every few cm of travel)
            if (Plough > 0.05f && L.snow && s.snow.pressPrints && s.snow.ploughTrench && PloughPress != null && haveToeOff)
            {
                Trench(setPosL, setRotL * toeOffL, ref trenchL); Trench(setPosR, setRotR * toeOffR, ref trenchR);
            }
        }

        // Snow (S0-MOVE-2): on Core's firm ground the mover already stands on the firm support (ground + packed snow) and the
        // legs stand in the loose snow on top, as deep as Core says; the hips need no snow drop. Off (or a ground without firm
        // heights): the old way, the body on the snow surface and a foot sinking its own share of the snow depth.
        public bool CoreFirm => Settings.snow.coreFirm && Walker && Walker.SinkInLooseSnow && Ground is IFirmGround;
        // how deep a foot goes into snow here, m
        public float SnowSink(float x, float z) => CoreFirm ? ((IFirmGround)Ground).LooseDepth(x, z) : Pressed != null && Pressed(x, z) ? 0f : LocoMath.Sink(Ground.SnowDepth(x, z), Settings.snow);
        // the ground the mover stands on here
        float StandY(float x, float z) => CoreFirm ? ((IFirmGround)Ground).FirmHeight(x, z) : Ground.SurfaceHeight(x, z);
        // the height a sole stands on here
        public float SoleY(float x, float z) => CoreFirm ? StandY(x, z) : Ground.SurfaceHeight(x, z) - (Settings.layers.snow ? SnowSink(x, z) : 0f);
        float SnowHip() => Settings.layers.snow && !CoreFirm ? Mathf.Min(sink * Settings.snow.hipShare, Settings.snow.maxHipForSnow) : 0f;

        // animated = the ankle goal from the clip (after the stride layer); toe = its toe in the world. Returns the ankle goal.
        Vector3 Lock(ref FootLock k, Vector3 animated, Quaternion animRot, Quaternion rot, Vector3 toeOff, float minToe, float rootY, float dt)
        {
            var f = Settings.feet;
            var toe = animated + animRot * toeOff;            // where the clip puts the toe now
            float h = toe.y - rootY;                           // its height over the body's plane (the clip's own height)
            var v = k.HavePrev ? toe - k.Prev : Vector3.zero; v.y = 0f; k.Speed = dt > 0f ? v.magnitude / dt : 0f;
            k.Prev = toe; bool had = k.HavePrev; k.HavePrev = true;
            float body = Walker.Speed, slow = Mathf.Max(f.plantSpeedMin, f.plantSpeedShare * body);
            bool moving = body > 0.05f && had;
            // plant: low and slow; stay planted with a little give (hysteresis) so a noisy frame does not drop it
            bool low = h < minToe + f.plantBand, lowHeld = h < minToe + f.plantBand * 1.6f;
            LockFrames++;
            if (!k.Planted && moving && low && k.Speed < slow) { k.Planted = true; k.Toe = toe; k.W = 1f; OnPlant(animated, toe); }
            var pull = k.Toe - toe; pull.y = 0f;
            if (k.Planted && (!moving || !lowHeld || k.Speed > slow * 2.5f || pull.magnitude > f.lockReleaseDist))
            {   // release: keep the offset held -> animated, fade it while the foot follows the clip
                k.Planted = false; k.Off = pull; k.W = 1f;
                Releases++; if (pull.magnitude > f.lockReleaseDist) PullReleases++; ReleaseOffSum += pull.magnitude; ReleaseOffMax = Mathf.Max(ReleaseOffMax, pull.magnitude);
            }
            if (k.Planted)
            {
                LockedFrames++;
                // the ankle back from the held toe along the foot as it is turned now (rolls over the toe at heel-off)
                var heldToe = new Vector3(k.Toe.x, toe.y, k.Toe.z); var ankle = heldToe - rot * toeOff;
                return new Vector3(ankle.x, animated.y, ankle.z);
            }
            if (k.W <= 0f) return animated;
            k.W = Mathf.MoveTowards(k.W, 0f, dt / Mathf.Max(0.01f, f.lockBlendOut));
            float e = Mathf.SmoothStep(0f, 1f, k.W);
            return animated + k.Off * e;
        }

        // layer 5: arms clear the coat. The clips' arm swing was made for the slim reference body; on a bulky coat the hand and
        // forearm pass through the torso at the hips. After the animation (and the IK) each upper arm turns out at the shoulder
        // only as far as needed for the elbow, forearm, wrist and fist to clear this body's torso (measured from its own mesh),
        // and only while the hand passes beside it: in front of or behind the body the turn fades to 0. The elbow stays
        // bent as the clip has it (no IK push of the hand, which flared the elbow). Rises at once, eases back after the pass.
        Transform hipsB, neckB, uaL, uaR, laL, laR, hL, hR; bool armBones; float holdL, holdR;
        void ArmsClear()
        {
            var a = Anim; var s = Settings;
            if (!armBones)
            {
                hipsB = a.GetBoneTransform(HumanBodyBones.Hips); neckB = a.GetBoneTransform(HumanBodyBones.Neck) ?? a.GetBoneTransform(HumanBodyBones.Head);
                uaL = a.GetBoneTransform(HumanBodyBones.LeftUpperArm); uaR = a.GetBoneTransform(HumanBodyBones.RightUpperArm);
                laL = a.GetBoneTransform(HumanBodyBones.LeftLowerArm); laR = a.GetBoneTransform(HumanBodyBones.RightLowerArm);
                hL = a.GetBoneTransform(HumanBodyBones.LeftHand); hR = a.GetBoneTransform(HumanBodyBones.RightHand); armBones = true;
            }
            if (!s.layers.arms || !Torso.Valid || !hipsB || !neckB || !uaL || !uaR || !laL || !laR || !hL || !hR || !Walker) { ArmL = ArmR = holdL = holdR = 0f; return; }
            var up = (neckB.position - hipsB.position).normalized; var right = Vector3.ProjectOnPlane(Walker.transform.right, up).normalized;
            ArmL = Arm(uaL, laL, hL, -1f, ref holdL, up, right); ArmR = Arm(uaR, laR, hR, 1f, ref holdR, up, right);
            ArmMaxL = Mathf.Max(ArmMaxL, ArmL); ArmMaxR = Mathf.Max(ArmMaxR, ArmR);
        }
        float Arm(Transform upper, Transform lower, Transform hand, float side, ref float hold, Vector3 up, Vector3 right)
        {
            var A = Settings.arms; Vector3 sh = upper.position, el = lower.position, wr = hand.position, outward = right * side;
            var fist = wr + (wr - el) * A.fistShare;
            float need = 0f;
            foreach (var q in new[] { el, Vector3.Lerp(el, wr, 0.5f), wr, fist })
            {
                float push = Torso.Clearance(q, hipsB.position, up, right, side, A.margin, A.fade, A.maxPush); if (push <= 0f) continue;
                var v = q - sh; float lever = (v - Vector3.Project(v, outward)).magnitude; // how far the point hangs from the shoulder, across the push
                need = Mathf.Max(need, Mathf.Atan2(push, Mathf.Max(0.1f, lever)) * Mathf.Rad2Deg);
            }
            need = Mathf.Min(need, A.maxDeg);
            hold = need >= hold ? need : LocoMath.Damp(hold, need, A.release, Time.deltaTime);
            if (hold > 0.01f)
            {
                var axis = Vector3.Cross(wr - sh, outward); // turning about it takes the hand toward the outside
                if (axis.sqrMagnitude > 1e-6f) upper.rotation = Quaternion.AngleAxis(hold, axis.normalized) * upper.rotation;
            }
            return hold;
        }

        // for the check: how high each knee came over its hip, how high a swinging sole came over its ground (share of knee)
        void LegMeasure(Transform fl, Transform fr)
        {
            var a = Anim;
            var ul = a.GetBoneTransform(HumanBodyBones.LeftUpperLeg); var ur = a.GetBoneTransform(HumanBodyBones.RightUpperLeg);
            var kl = a.GetBoneTransform(HumanBodyBones.LeftLowerLeg); var kr = a.GetBoneTransform(HumanBodyBones.RightLowerLeg);
            if (!ul || !ur || !kl || !kr || KneeHeight <= 0f) return;
            KneeOverHipMax = Mathf.Max(KneeOverHipMax, kl.position.y - ul.position.y, kr.position.y - ur.position.y);
            float soleL = fl.position.y - AnkleHeight - GroundL, soleR = fr.position.y - AnkleHeight - GroundR;
            SoleOverKneeMax = Mathf.Max(SoleOverKneeMax, soleL / KneeHeight, soleR / KneeHeight);
            if (RunShare > 0.5f && Walker && Walker.Speed > 0.3f)
            {
                RunFrames++; if (Mathf.Min(soleL, soleR) > 0.03f) FlightFrames++;
                RunSoleMax = Mathf.Max(RunSoleMax, soleL / KneeHeight, soleR / KneeHeight);
            }
        }

        // 6, the load and 3b: the upper body. Leans forward from the spine (running, under a load), the shoulders twist
        // against the leading leg while ploughing, and the arms swing less (scaled about the middle of their swing)
        Transform spineB, chestB, neckB2, headB, hipsB2; bool spineBones; Quaternion midL = Quaternion.identity, midR = Quaternion.identity; bool haveMid;
        void UpperBody()
        {
            var a = Anim; var s = Settings; var fe = s.feel; var L = s.layers; if (!Walker) return;
            if (!spineBones)
            {
                spineB = a.GetBoneTransform(HumanBodyBones.Spine); chestB = a.GetBoneTransform(HumanBodyBones.Chest);
                neckB2 = a.GetBoneTransform(HumanBodyBones.Neck); headB = a.GetBoneTransform(HumanBodyBones.Head); hipsB2 = a.GetBoneTransform(HumanBodyBones.Hips); spineBones = true;
            }
            TorsoTwist();
            float leanDeg = (L.heavyRun ? fe.runLeanDeg * RunShare : 0f) + fe.load * fe.loadLeanDeg;
            // 6: running, the torso (clip + run + load lean) stays within the cap over its rest pose; the slope's lean comes on top.
            // The cap can take back the clip's own lean too (a sprint clip dives far more than a loaded man runs)
            var top = neckB2 ? neckB2 : headB; var fwd0 = Walker.transform.forward;
            float pitch0 = hipsB2 && top ? LocoMath.Pitch(top.position - hipsB2.position, fwd0) : RestPitch;
            if (L.heavyRun && RunShare > 0f) leanDeg = LocoMath.CapLean(pitch0, leanDeg, RestPitch + fe.runLeanCapDeg + (L.lean ? lean : 0f), RunShare);
            float overRest = pitch0 + leanDeg - RestPitch;
            float twist = Plough * s.snow.ploughTwistDeg * Mathf.Clamp(lead / Mathf.Max(0.1f, 0.4f * LegLength), -1f, 1f);
            var right = Walker.transform.right; right.y = 0f; right.Normalize();
            if (spineB && (Mathf.Abs(leanDeg) > 0.01f || Mathf.Abs(twist) > 0.01f))
            {
                var turn = Quaternion.AngleAxis(twist * 0.5f, Vector3.up) * Quaternion.AngleAxis(leanDeg * 0.5f, right);
                spineB.rotation = turn * spineB.rotation; if (chestB) chestB.rotation = turn * chestB.rotation; else spineB.rotation = turn * spineB.rotation;
            }
            // the head turns back up by a share of the torso's lean over its rest pose: eyes ahead, not on the ground
            HeadUp = Mathf.Max(0f, overRest) * fe.headUpShare;
            if (HeadUp > 0.01f)
            {
                var back = Quaternion.AngleAxis(-HeadUp * 0.5f, right);
                if (neckB2) neckB2.rotation = back * neckB2.rotation; else if (headB) headB.rotation = back * headB.rotation;
                if (headB) headB.rotation = back * headB.rotation;
            }
            TorsoPitch = (hipsB2 && top ? LocoMath.Pitch(top.position - hipsB2.position, fwd0) : pitch0 + leanDeg) - RestPitch;
            if (Walker.Speed > 0.3f) { PitchSum += TorsoPitch; PitchN++; PitchMax = Mathf.Max(PitchMax, TorsoPitch); }
            if (!armBones) return; // bones found by ArmsClear (first frame: next frame)
            float k = (L.heavyRun ? Mathf.Lerp(1f, fe.runArmSwing, RunShare) : 1f) * (1f - fe.load * fe.loadArmCalm);
            float m = 1f - Mathf.Exp(-Time.deltaTime / Mathf.Max(0.05f, fe.armMidSeconds));
            if (!haveMid) { midL = uaL.localRotation; midR = uaR.localRotation; haveMid = true; }
            midL = Quaternion.Slerp(midL, uaL.localRotation, m); midR = Quaternion.Slerp(midR, uaR.localRotation, m);
            if (k < 0.999f) { uaL.localRotation = Quaternion.Slerp(midL, uaL.localRotation, k); uaR.localRotation = Quaternion.Slerp(midR, uaR.localRotation, k); }
        }

        // ANIM-FIX-1: the clips' shoulder swing, cut and slowed (Y). The twist is the shoulder line's turn over the hip line
        // (both flattened, so no bone axes are assumed). After the Animator the spine and chest turn back about the up axis by
        // the difference to what the filter shows; the neck turns the other way, so the head keeps the clip's gaze. Read only:
        // the twist now as the clip has it / as shown, and for the check each one's swing about the slow middle (min / max)
        public float TwistRaw, TwistShown, TwistRawLo, TwistRawHi, TwistShownLo, TwistShownHi;
        public void ResetTwistMeasure() { TwistRawLo = TwistShownLo = 999f; TwistRawHi = TwistShownHi = -999f; }
        LocoMath.TwistFilter twistF; Transform legL, legR, armL, armR; bool twistBones;
        void TorsoTwist()
        {
            var a = Anim; var t = Settings.torso;
            if (!twistBones)
            {
                legL = a.GetBoneTransform(HumanBodyBones.LeftUpperLeg); legR = a.GetBoneTransform(HumanBodyBones.RightUpperLeg);
                armL = a.GetBoneTransform(HumanBodyBones.LeftUpperArm); armR = a.GetBoneTransform(HumanBodyBones.RightUpperArm); twistBones = true;
            }
            if (!legL || !legR || !armL || !armR || !spineB) return;
            float dt = Time.deltaTime;
            TwistRaw = LocoMath.YawBetween(legR.position - legL.position, armR.position - armL.position);
            TwistShown = twistF.Step(TwistRaw, dt, t.strong ? t.strongKeep : t.twistKeep, t.twistSmooth, t.twistMidSeconds);
            if (!t.on) TwistShown = TwistRaw; // off: measured and filtered on, shown as the clip has it (the switch does not jump)
            float mid = twistF.Mid;
            if (Walker && Walker.Speed > 0.3f)
            {
                TwistRawLo = Mathf.Min(TwistRawLo, TwistRaw - mid); TwistRawHi = Mathf.Max(TwistRawHi, TwistRaw - mid);
                TwistShownLo = Mathf.Min(TwistShownLo, TwistShown - mid); TwistShownHi = Mathf.Max(TwistShownHi, TwistShown - mid);
            }
            float cut = TwistShown - TwistRaw; if (Mathf.Abs(cut) < 0.01f) return;
            var turn = Quaternion.AngleAxis(cut * 0.5f, Vector3.up);
            spineB.rotation = turn * spineB.rotation; if (chestB) chestB.rotation = turn * chestB.rotation; else spineB.rotation = turn * spineB.rotation;
            var back = Quaternion.AngleAxis(-cut * t.headCounter, Vector3.up);
            if (neckB2) neckB2.rotation = back * neckB2.rotation; else if (headB) headB.rotation = back * headB.rotation;
        }

        Vector3 trenchL = Vector3.one * 1e6f, trenchR = Vector3.one * 1e6f;
        void Trench(Vector3 ankle, Vector3 toeOff, ref Vector3 last)
        {
            var d = ankle - last; d.y = 0f; if (d.sqrMagnitude < 0.04f * 0.04f) return;
            last = ankle; if (SnowSink(ankle.x, ankle.z) <= 0.02f) return;
            PloughPress(ankle, ankle + toeOff, ankle.y - AnkleHeight);
        }

        // a foot lands: press its print into fresh snow (the leg then stands in a hole that stays)
        void OnPlant(Vector3 ankle, Vector3 toe)
        {
            if (!Settings.layers.snow || !Settings.snow.pressPrints || Press == null) return;
            if (SnowSink(ankle.x, ankle.z) > PrintMinLooseM) Press(ankle, toe);
        }
        // the least loose snow a landing foot prints in, m (Lead 12-13: Night1 sets 1 cm so every step prints in a thin fresh layer;
        // the 2 cm that slows the body is elsewhere and stays)
        [System.NonSerialized] public float PrintMinLooseM = 0.02f;

        // the sole's turn: the clip's, tilted to the ground while the foot is down (in snow the sole sits in a flat print)
        Quaternion SoleRot(Vector3 animated, Quaternion animRot, float swing, out float weight)
        {
            var s = Settings; weight = 0f;
            if (!s.layers.feet) return animRot;
            var n = LocoMath.Normal(Ground, animated.x, animated.z, s.feet.normalSpan);
            float tiltShare = s.feet.soleTilt * (1f - swing) * (s.layers.snow ? 1f - Mathf.Clamp01(sink / 0.15f) : 1f);
            weight = 1f; return LocoMath.SoleTilt(n, s.feet.maxSoleDeg, tiltShare) * animRot;
        }

        Vector3 Foot(Animator a, AvatarIKGoal goal, Vector3 animated, ref Quaternion rot, ref float rotWeight, Vector3 toeOff, float minToe, bool held, float groundY, float rootY, float swing, ref float lift)
        {
            var s = Settings;
            // layer 3: a swinging foot comes up high to clear the fresh snow (high knees)
            bool cap = s.layers.plough && s.layers.snow;
            float liftTarget = s.layers.snow ? s.snow.kneeLiftPerSink * sink * swing * (cap ? 1f - Plough : 1f) : 0f;
            lift = LocoMath.Damp(lift, liftTarget, 0.05f, Time.deltaTime);
            float y = LocoMath.FootY(rootY, animated.y, groundY, lift, s.feet.maxFootLift + (s.layers.snow ? sink : 0f));
            // 3b: the sole never rises over the standing leg's knee height; ploughing, it stays under the snow's surface
            if (cap) y = Mathf.Min(y, groundY + AnkleHeight + Mathf.Lerp(KneeHeight * s.snow.footCapShare, sink * s.snow.ploughFootShare, Plough));
            // 6: a loaded run is close to a shuffle: the feet rise only a share of the clip's height and never kick high behind
            if (s.layers.heavyRun && RunShare > 0f) y = groundY + AnkleHeight + LocoMath.RunFoot(y - groundY - AnkleHeight, KneeHeight, s.feel.runFootFreeShare, s.feel.runFootLift, s.feel.runFootCapShare, RunShare);
            var p = new Vector3(animated.x, y, animated.z);
            // a foot that is down may not push its toe into the ground (on slopes the clip's foot turn does): pitch it up about
            // the ankle until the toe sits on its ground at the clip's own toe height (the heel stays, the sole lies on the slope)
            if (s.layers.feet && swing < 0.6f && haveToeOff)
            {
                var v = rot * toeOff; var toe = p + v;
                float want = SoleY(toe.x, toe.z) + minToe, dy = want - toe.y, len = v.magnitude;
                var axis = Vector3.Cross(v, Vector3.up);
                if (dy > 0.002f && len > 0.02f && axis.sqrMagnitude > 1e-6f)
                {
                    float ang = (Mathf.Asin(Mathf.Clamp((v.y + dy) / len, -1f, 1f)) - Mathf.Asin(Mathf.Clamp(v.y / len, -1f, 1f))) * Mathf.Rad2Deg;
                    rot = Quaternion.AngleAxis(Mathf.Min(ang, s.feet.maxSoleDeg), axis.normalized) * rot; rotWeight = 1f;
                    // a held foot keeps its toe where it is: the ankle moves instead
                    if (held) { var moved = toe - (p + rot * toeOff); p.x += moved.x; p.z += moved.z; }
                }
            }
            a.SetIKPosition(goal, p); a.SetIKPositionWeight(goal, 1f);
            a.SetIKRotation(goal, rot); a.SetIKRotationWeight(goal, rotWeight);
            return p;
        }
    }
}
