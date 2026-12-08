using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace GrandEngine.MasterBody
{
    // CHAR-1: the player character (the Master, a Tripo model, Humanoid) as one component a host holds, like Raider4Body.
    // The HOST owns the position: each frame SetMove(speed, turnDps, aiming) and Tick(dt). Idle / walk / run blend by speed with
    // one shared step phase (the clips play at the rate that keeps the planted foot still); the walk is fixed by knobs on top of the
    // clip (spine tipped forward, hips lower, a shorter step); aiming lays the standing `fire` clip on the arms and head and turns
    // the upper body toward AimPoint by code. Actions (dig, chop, lift, hit, fall) play over everything. No root motion.
    public class MasterBody : MonoBehaviour
    {
        static float K(string k) => Knobs.Get("master_" + k, 0f);
        public MasterKit Kit; public Animator Anim; public Transform Model;
        public float Speed, Aim, Phase; public bool Aiming, Dead; public Vector3 AimPoint;
        public readonly float[] W = new float[3]; // idle, walk, run weights
        PlayableGraph g; AnimationMixerPlayable loco, act; AnimationLayerMixerPlayable top;
        AnimationClipPlayable idle, walk, run, fire, action; float actW, actT, fireT = -1f; bool actHold, actLoop;
        Transform hips, spine, chest, upper, lArm, rArm; Quaternion[] legRest; Transform[] legs;
        public Transform Gun; Transform[] arm; // CAM-1: a grey box gun in the right hand; arm = right upper, lower, hand, then the left

        public static MasterBody Attach(GameObject host, MasterKit kit)
        {
            var b = host.AddComponent<MasterBody>(); b.Kit = kit;
            b.Model = Instantiate(kit.model, host.transform).transform; b.Model.localPosition = Vector3.zero; b.Model.localRotation = Quaternion.identity;
            b.Anim = b.Model.GetComponent<Animator>(); b.Anim.applyRootMotion = false; b.Anim.runtimeAnimatorController = null;
            b.Anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            b.Build();
            // the model's chest does not face its own +z: turn it so it faces the host's forward
            b.Model.rotation = Quaternion.FromToRotation(b.ChestFacing, Vector3.ProjectOnPlane(host.transform.forward, Vector3.up)) * b.Model.rotation;
            b.Tick(0f); return b;
        }

        void Build()
        {
            Transform B(HumanBodyBones h) => Anim.GetBoneTransform(h);
            hips = B(HumanBodyBones.Hips); spine = B(HumanBodyBones.Spine); chest = B(HumanBodyBones.Chest); upper = B(HumanBodyBones.UpperChest);
            lArm = B(HumanBodyBones.LeftUpperArm); rArm = B(HumanBodyBones.RightUpperArm);
            legs = new[] { B(HumanBodyBones.LeftUpperLeg), B(HumanBodyBones.RightUpperLeg), B(HumanBodyBones.LeftLowerLeg), B(HumanBodyBones.RightLowerLeg) };
            legRest = System.Array.ConvertAll(legs, t => t.localRotation); // bind pose: legs straight down, the "no step" pose
            arm = new[] { rArm, B(HumanBodyBones.RightLowerArm), B(HumanBodyBones.RightHand), lArm, B(HumanBodyBones.LeftLowerArm), B(HumanBodyBones.LeftHand) };
            Gun = new GameObject("Gun (grey box placeholder)").transform; Gun.SetParent(arm[2], false); Gun.localScale = Vector3.one / arm[2].lossyScale.x;
            void Box(Vector3 at, Vector3 size)
            {
                var c = GameObject.CreatePrimitive(PrimitiveType.Cube); c.transform.SetParent(Gun, false); c.transform.localPosition = at; c.transform.localScale = size;
                if (Application.isPlaying) Destroy(c.GetComponent<Collider>()); else DestroyImmediate(c.GetComponent<Collider>());
            }
            float gl = K("gun_len_m"); Box(new Vector3(0f, 0.05f, gl * 0.25f), new Vector3(0.06f, 0.09f, gl)); Box(new Vector3(0f, -0.04f, 0f), new Vector3(0.04f, 0.14f, 0.05f));
            g = PlayableGraph.Create("Master"); g.SetTimeUpdateMode(DirectorUpdateMode.Manual);
            AnimationClipPlayable C(AnimationClip c) { var p = AnimationClipPlayable.Create(g, c); p.SetSpeed(0); return p; }
            loco = AnimationMixerPlayable.Create(g, 3);
            g.Connect(idle = C(Kit.idle), 0, loco, 0); g.Connect(walk = C(Kit.walk), 0, loco, 1); g.Connect(run = C(Kit.run), 0, loco, 2);
            act = AnimationMixerPlayable.Create(g, 2); g.Connect(loco, 0, act, 0);
            top = AnimationLayerMixerPlayable.Create(g, 2); g.Connect(act, 0, top, 0); g.Connect(fire = C(Kit.fire), 0, top, 1);
            var mask = new AvatarMask();
            for (var p = AvatarMaskBodyPart.Root; p < AvatarMaskBodyPart.LastBodyPart; p++)
                mask.SetHumanoidBodyPartActive(p, p == AvatarMaskBodyPart.Head || p == AvatarMaskBodyPart.LeftArm || p == AvatarMaskBodyPart.RightArm);
            top.SetLayerMaskFromAvatarMask(1, mask); top.SetInputWeight(0, 1f);
            AnimationPlayableOutput.Create(g, "Master", Anim).SetSourcePlayable(top);
            Tick(0f);
        }
        void OnDestroy() { if (g.IsValid()) g.Destroy(); }

        public void SetMove(float speed, float turnDps, bool aiming) { Speed = Dead ? 0f : Mathf.Max(0f, speed); Aiming = aiming && !Dead; }
        public void Fire() { if (Aim > 0.5f) fireT = 0f; }
        public void Hit() => Play(Kit.hit, false, false);
        public void Fall() { Play(Kit.fall, false, true); Dead = true; }
        public void Chop() => Play(Kit.chop, false, false);
        public void Lift() => Play(Kit.lift, false, false);
        public void Dig(bool held) { if (held && !actLoop) Play(Kit.dig, true, false); if (!held && actLoop) actLoop = false; }
        public void Revive() { Dead = false; actHold = actLoop = false; actW = 0f; }

        void Play(AnimationClip c, bool loop, bool hold)
        {
            if (Dead) return;
            if (action.IsValid()) { g.Disconnect(act, 1); action.Destroy(); }
            action = AnimationClipPlayable.Create(g, c); action.SetSpeed(0); g.Connect(action, 0, act, 1);
            actT = 0f; actLoop = loop; actHold = hold; actW = Mathf.Max(actW, 0.01f);
        }

        // idle / walk / run weights for a ground speed (walk at master_walk_v, run at master_run_v)
        public static void Blend(float s, float[] w)
        {
            float wv = K("walk_v"), rv = K("run_v");
            if (s <= wv) { w[1] = s / wv; w[0] = 1f - w[1]; w[2] = 0f; }
            else { w[2] = Mathf.Clamp01((s - wv) / (rv - wv)); w[1] = 1f - w[2]; w[0] = 0f; }
        }

        public void Tick(float dt)
        {
            Blend(Speed, W);
            float stride = Mathf.Lerp(1f, K("walk_stride"), W[1]); // the walk's shorter step, faded out toward the run
            // one step phase for walk and run: a cycle covers clip-speed x length metres (shorter with the stride)
            float cyc = W[1] * K("walk_clip_v") * stride * Kit.walk.length + W[2] * K("run_clip_v") * Kit.run.length;
            if (cyc > 1e-4f) Phase = Mathf.Repeat(Phase + Speed * dt / cyc * (W[1] + W[2]), 1f);
            walk.SetTime(Phase * Kit.walk.length); run.SetTime(Phase * Kit.run.length); idle.SetTime(idle.GetTime() + dt);
            for (int i = 0; i < 3; i++) loco.SetInputWeight(i, W[i]);
            if (action.IsValid())
            {
                actT += dt; float len = action.GetAnimationClip().length;
                bool done = !actHold && !actLoop && actT >= len - K("blend_s");
                actW = Mathf.MoveTowards(actW, done ? 0f : 1f, dt / K("blend_s"));
                action.SetTime(actLoop ? Mathf.Repeat(actT, len) : Mathf.Min(actT, len));
                if (actW <= 0f) { g.Disconnect(act, 1); action.Destroy(); }
            }
            act.SetInputWeight(0, 1f - actW); act.SetInputWeight(1, action.IsValid() ? actW : 0f);
            Aim = Mathf.MoveTowards(Aim, Aiming && actW < 0.5f ? 1f : 0f, dt * K("aim_rate"));
            if (fireT >= 0f && (fireT += dt) > Kit.fire.length) fireT = -1f;
            fire.SetTime(fireT >= 0f ? fireT : K("aim_pose_s")); top.SetInputWeight(1, Aim);
            g.Evaluate(dt);
            // the walk fix, on top of the clip and faded with the walk weight
            float ww = W[1] * (1f - actW);
            for (int i = 0; i < 4; i++) legs[i].localRotation = Quaternion.SlerpUnclamped(legRest[i], legs[i].localRotation, Mathf.Lerp(1f, K("walk_stride"), ww));
            hips.position += Vector3.down * K("walk_hip_drop_m") * ww;
            spine.rotation = Quaternion.AngleAxis(K("walk_lean_deg") * ww, transform.right) * spine.rotation;
            if (Aim > 0f) // turn the upper body so the chest faces the aim point (measured from the shoulders), up to master_aim_twist_max
            {
                float sum = 0f, max = K("aim_twist_max");
                for (int it = 0; it < 2; it++) // twice: the shoulders do not turn 1:1 with the spine
                {
                    var to = AimPoint - upper.position; to.y = 0f;
                    float d = Mathf.Clamp(sum + Vector3.SignedAngle(ChestFacing, to, Vector3.up) * Aim, -max, max) - sum; sum += d;
                    spine.rotation = Quaternion.AngleAxis(d * 0.5f, Vector3.up) * spine.rotation;
                    upper.rotation = Quaternion.AngleAxis(d * 0.5f, Vector3.up) * upper.rotation;
                }
            }
            // CAM-1 stance: gun down across the body when moving, up at the shoulder when aiming. The right hand goes to the grip point
            // and the left to the fore-end by two-bone IK; the gun sits in the right hand and points along the barrel line. Put away
            // (hidden) during actions and death.
            var h = transform; float ik = 1f - actW; Gun.gameObject.SetActive(ik > 0.5f);
            Vector3 P(string k) => h.TransformPoint(new Vector3(K(k + "_right_m"), K(k + "_up_m"), K(k + "_fwd_m")));
            Vector3 grip = Vector3.Lerp(P("gun_low"), P("gun_aim"), Aim), low = h.rotation * Quaternion.Euler(K("gun_low_pitch_deg"), K("gun_low_yaw_deg"), 0f) * Vector3.forward;
            GunDir = Vector3.Slerp(low, (AimPoint - grip).normalized, Aim);
            if (ik > 0f)
            {
                Reach(arm[0], arm[1], arm[2], grip, grip + h.right * 0.5f - h.up, ik); // elbow down and a little out
                // CAM-2: the left hand's hold slides back along the gun until the arm reaches it (the hold moves, not the arm)
                float reach = ((arm[4].position - arm[3].position).magnitude + (arm[5].position - arm[4].position).magnitude) * K("gun_reach");
                for (Fore = K("gun_fore_m"); Fore > K("gun_fore_min_m") && (grip + GunDir * Fore - arm[3].position).magnitude > reach;) Fore -= 0.01f;
                Reach(arm[3], arm[4], arm[5], grip + GunDir * Fore, grip - h.right - h.up, ik);
            }
            Gun.rotation = Quaternion.LookRotation(GunDir);
        }
        public Vector3 GunDir { get; private set; }
        public float Fore { get; private set; } // where the left hand holds the gun, ahead of the grip (m)
        public Vector3 Hand(bool left) => arm[left ? 5 : 2].position;

        // two-bone IK: turn a (shoulder) and b (elbow) so c (hand) reaches t; the elbow bends toward hint; w fades it in
        static void Reach(Transform a, Transform b, Transform c, Vector3 t, Vector3 hint, float w)
        {
            Quaternion a0 = a.localRotation, b0 = b.localRotation;
            float ab = (b.position - a.position).magnitude, bc = (c.position - b.position).magnitude;
            var to = t - a.position; float at = Mathf.Clamp(to.magnitude, 0.01f, (ab + bc) * 0.999f); to = to.normalized;
            float x = (ab * ab - bc * bc + at * at) / (2f * at);
            var e = a.position + to * x + Vector3.ProjectOnPlane(hint - a.position, to).normalized * Mathf.Sqrt(Mathf.Max(0f, ab * ab - x * x));
            a.rotation = Quaternion.FromToRotation(b.position - a.position, e - a.position) * a.rotation;
            b.rotation = Quaternion.FromToRotation(c.position - b.position, a.position + to * at - b.position) * b.rotation;
            a.localRotation = Quaternion.Slerp(a0, a.localRotation, w); b.localRotation = Quaternion.Slerp(b0, b.localRotation, w);
        }

        public Vector3 ChestFacing { get { var r = rArm.position - lArm.position; r.y = 0f; return Vector3.Cross(r, Vector3.up).normalized; } }
        public Vector3 Foot(bool left) => Anim.GetBoneTransform(left ? HumanBodyBones.LeftToes : HumanBodyBones.RightToes).position;
    }
}
