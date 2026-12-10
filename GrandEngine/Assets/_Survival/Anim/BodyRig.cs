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
        public System.Action<Vector3, float> Press;        // press a print this deep at a planted foot

        public static readonly int GaitId = Animator.StringToHash("Gait");

        [Header("Read only")]
        public float BodySpeed, GaitParam, Rate, Warp = 1f, HipDrop, SinkHere, LeanDeg, SlopeAlong, LegLength, BodyLift;
        public float GroundL, GroundR;   // the ground each foot was put on, world y
        public bool LockedL, LockedR, IkRan;
        public int LockFrames, LockedFrames; // per foot-frame, how often a foot was held (check numbers)

        struct FootLock { public bool Planted; public Vector3 Pos; public float W; }
        FootLock lockL, lockR;
        Animator anim; float rate = 1f, warp = 1f, hip, sink, lean, liftL, liftR, smoothY; bool haveY; Vector3 lastWalker;
        public Animator Anim => anim ? anim : anim = GetComponent<Animator>();

        void OnEnable() { Anim.applyRootMotion = false; hip = sink = lean = 0f; rate = warp = 1f; haveY = false; lockL = lockR = default; }

        void Start()
        {
            var a = Anim; var ul = a.GetBoneTransform(HumanBodyBones.LeftUpperLeg); var ll = a.GetBoneTransform(HumanBodyBones.LeftLowerLeg); var f = a.GetBoneTransform(HumanBodyBones.LeftFoot);
            LegLength = ul && ll && f ? Vector3.Distance(ul.position, ll.position) + Vector3.Distance(ll.position, f.position) : 0.9f;
        }

        // a placed walker jumps: the body jumps with it (no smoothing across a teleport)
        public void Snap() { haveY = false; hip = 0f; lockL = lockR = default; }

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
                sinkTarget = Mathf.Max(FreshSink(root.x, root.z), FreshSink(ahead.x, ahead.z));
            }
            sink = LocoMath.Damp(sink, sinkTarget, s.snow.damp, dt); SinkHere = sink;
            // layer 4: lean with the slope along the way we go; layer 3: a little forward in deep snow
            SlopeAlong = LocoMath.SlopeAlong(Ground, root, fwd, s.lean.span);
            float leanTarget = (L.lean ? LocoMath.Lean(SlopeAlong, s.lean) : 0f) + (L.snow ? sink * s.snow.leanPerSink : 0f);
            lean = LocoMath.Damp(lean, leanTarget, s.lean.damp, dt); LeanDeg = lean;

            // the animated pose: feet goals and the body (centre of mass)
            var body0 = a.bodyPosition;
            var pl = a.GetIKPosition(AvatarIKGoal.LeftFoot); var pr = a.GetIKPosition(AvatarIKGoal.RightFoot);
            var rl = a.GetIKRotation(AvatarIKGoal.LeftFoot); var rr = a.GetIKRotation(AvatarIKGoal.RightFoot);
            float plantL = a.leftFeetBottomHeight, plantR = a.rightFeetBottomHeight;
            float swingL = LocoMath.SwingShare(pl.y - rootY - plantL), swingR = LocoMath.SwingShare(pr.y - rootY - plantR);

            // layer 1: stride length. Each foot moves along the way we go by (warp - 1) x its distance ahead of the body;
            // the hips drop so the planted leg still reaches the longer step
            float alongL = Vector3.Dot(pl - body0, fwd), alongR = Vector3.Dot(pr - body0, fwd);
            pl += fwd * alongL * (warp - 1f); pr += fwd * alongR * (warp - 1f);
            float warpDrop = Mathf.Max(LocoMath.WarpDrop(LegLength, alongL, warp) * (1f - swingL), LocoMath.WarpDrop(LegLength, alongR, warp) * (1f - swingR));

            // layer 1b: foot locking. A planted foot stays where it landed (in the world) until it lifts or is pulled too far
            if (L.lockFeet) { pl = Lock(ref lockL, pl, swingL, swingR, dt); pr = Lock(ref lockR, pr, swingR, swingL, dt); }
            else { lockL = lockR = default; }
            LockedL = lockL.Planted; LockedR = lockR.Planted;

            float gl, gr, hipTarget;
            if (L.feet)
            {
                // layer 2: each foot on its own ground; the hips drop so the lower foot's bare ground reaches (in snow the
                // body stays up and the legs stand in the snow: only a share of the sink goes to the hips)
                float bareL = Ground.SurfaceHeight(pl.x, pl.z), bareR = Ground.SurfaceHeight(pr.x, pr.z);
                gl = bareL - FootSink(pl); gr = bareR - FootSink(pr);
                hipTarget = LocoMath.HipDrop(rootY, bareL, bareR, s.feet.maxHipDrop) + SnowHip() + warpDrop;
            }
            else
            {
                // no foot placement: the feet stay on the flat plane under the body (sunk with it into snow)
                gl = gr = rootY - sink; hipTarget = sink + warpDrop;
            }
            GroundL = gl; GroundR = gr;
            hip = LocoMath.Damp(hip, hipTarget, s.feet.hipDamp, dt); HipDrop = hip;
            a.bodyPosition = body0 + Vector3.down * hip;
            a.bodyRotation = Quaternion.AngleAxis(lean, Vector3.Cross(Vector3.up, fwd)) * a.bodyRotation;

            Foot(a, AvatarIKGoal.LeftFoot, pl, rl, gl, rootY, swingL, ref liftL);
            Foot(a, AvatarIKGoal.RightFoot, pr, rr, gr, rootY, swingR, ref liftR);
        }

        float SnowHip() => Settings.layers.snow ? Mathf.Min(sink * Settings.snow.hipShare, Settings.snow.maxHipForSnow) : 0f;
        float FreshSink(float x, float z) => Pressed != null && Pressed(x, z) ? 0f : LocoMath.Sink(Ground.SnowDepth(x, z), Settings.snow);
        float FootSink(Vector3 p) => Settings.layers.snow ? FreshSink(p.x, p.z) : 0f;

        // planted = low (under plantSwing of the 0.15 m swing scale) and not clearly higher than the other foot
        Vector3 Lock(ref FootLock k, Vector3 animated, float swing, float otherSwing, float dt)
        {
            var f = Settings.feet;
            bool down = swing < f.plantSwing && swing <= otherSwing + 0.1f && Walker.Speed > 0.05f;
            LockFrames++; if (k.Planted) LockedFrames++;
            if (down && !k.Planted) { k.Planted = true; k.Pos = animated; k.W = 1f; OnPlant(animated); }
            var flat = k.Pos - animated; flat.y = 0f;
            if (k.Planted && (!down || flat.magnitude > f.lockReleaseDist)) k.Planted = false;
            if (!k.Planted) k.W = Mathf.MoveTowards(k.W, 0f, dt / Mathf.Max(0.01f, f.lockBlendOut));
            if (k.W <= 0f) return animated;
            return Vector3.Lerp(animated, new Vector3(k.Pos.x, animated.y, k.Pos.z), k.W);
        }

        // a foot lands: press its print into fresh snow (the leg then stands in a hole that stays)
        void OnPlant(Vector3 p)
        {
            if (!Settings.layers.snow || !Settings.snow.pressPrints || Press == null) return;
            float d = FreshSink(p.x, p.z); if (d > 0.02f) Press(p, d);
        }

        void Foot(Animator a, AvatarIKGoal goal, Vector3 animated, Quaternion animRot, float groundY, float rootY, float swing, ref float lift)
        {
            var s = Settings;
            // layer 3: a swinging foot comes up high to clear the fresh snow (high knees)
            float liftTarget = s.layers.snow ? s.snow.kneeLiftPerSink * sink * swing : 0f;
            lift = LocoMath.Damp(lift, liftTarget, 0.05f, Time.deltaTime);
            float y = LocoMath.FootY(rootY, animated.y, groundY, lift, s.feet.maxFootLift + (s.layers.snow ? sink : 0f));
            a.SetIKPosition(goal, new Vector3(animated.x, y, animated.z)); a.SetIKPositionWeight(goal, 1f);
            if (!s.layers.feet) { a.SetIKRotationWeight(goal, 0f); return; }
            // tilt the sole to the ground while it is down (in snow the sole sits in a flat-bottomed print: no tilt)
            var n = LocoMath.Normal(Ground, animated.x, animated.z, s.feet.normalSpan);
            float tiltShare = s.feet.soleTilt * (1f - swing) * (s.layers.snow ? 1f - Mathf.Clamp01(sink / 0.15f) : 1f);
            a.SetIKRotation(goal, LocoMath.SoleTilt(n, s.feet.maxSoleDeg, tiltShare) * animRot); a.SetIKRotationWeight(goal, 1f);
        }
    }
}
