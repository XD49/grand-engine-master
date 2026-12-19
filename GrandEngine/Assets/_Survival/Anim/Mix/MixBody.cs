using GE.Survival.Core;
using GE.Survival.Move;
using UnityEngine;

namespace GE.Survival.AnimMix
{
    // ANIM-1: drives the Mixamo rifle set on the new mannequin from the walker's REAL velocity (never from the keys). It sits on
    // the body (the Animator's object), a child of the Walker. The clips play in place; the walker moves the body.
    //   stride: the gait (walk..run..sprint) is the blend whose feet cover the real speed at playback 1; the playback rate takes
    //           up what is left (MixSettings.Natural, from each clip's measured speed and length).
    //   facing: the walker turns itself to its velocity; this body faces the AIM (camera yaw) instead, so the 8-way blend strafes.
    //           Standing, the feet stay and the spine twists, till the aim is turnAtDeg round: then a turn step.
    //   aim:    spine, chest and upper chest pitch with the camera; the rifle rides the right hand; the left hand is put on the
    //           fore-end by a two-bone IK.
    // States are cross-faded from here (the controller holds the states and blend trees, no transition web).
    [DefaultExecutionOrder(200)]
    public sealed class MixBody : MonoBehaviour
    {
        public MixSettings Settings; public Walker Walker; public FollowCamera Cam; public Animator Anim;
        public bool Aiming, Crouched, FaceAim = true, RifleOn = true, TurnSteps = true;
        public bool Dead { get; private set; }
        public int DeathKind { get; private set; }
        public Transform Rifle { get; private set; }

        // read (bench readout, gates)
        public float Speed { get; private set; }
        public float Gait { get; private set; }
        public float Rate { get; private set; } = 1f;
        public float Natural { get; private set; }
        public float DirDeg { get; private set; }
        public float BodyYaw { get; private set; }
        public float Twist { get; private set; }
        public float AimW { get; private set; }
        public float Lift { get; private set; }
        public string State { get; private set; } = "";
        public int Turns { get; private set; }
        public bool Falling => falling;
        public float LeftHandError { get; private set; } // m between the left wrist and its place on the rifle, after the IK
        public GE.Survival.Anim.FootSlideMeter Meter; public System.Func<float, float, float> MeterGround; // sampled after the pose is final
        public void Snap(float yaw) { BodyYaw = yaw; turnT = -1f; haveY = false; dir = new Vector2(0f, 1f); transform.rotation = Quaternion.Euler(0f, yaw, 0f); }

        static readonly int pDirX = Animator.StringToHash("DirX"), pDirY = Animator.StringToHash("DirY"), pGait = Animator.StringToHash("Gait"), pRate = Animator.StringToHash("Rate"), pAim = Animator.StringToHash("Aim"), pGripL = Animator.StringToHash("GripL"), pGripR = Animator.StringToHash("GripR");
        Transform spine, chest, upper, handR, handL, armL, foreL;
        Vector2 dir = new Vector2(0f, 1f); float gaitNow, smoothY; bool haveY, wasBusy;
        string aimState = "";
        float turnT = -1f, turnDur, turnFrom, settleT; int turnSign;
        float airT, hopT = -1f, landUntil = -1f; bool falling;
        float ikW, gripL, gripR; int layerL = -1, layerR = -1;
        public float GripL => gripL; public float GripR => gripR; public bool HandLayers => layerL >= 0 && layerR >= 0;
        object deadKey = new object();

        public void Bind(MixSettings s, Walker w, FollowCamera cam, Material rifleMat)
        {
            Settings = s; Walker = w; Cam = cam; Anim = GetComponent<Animator>();
            Anim.applyRootMotion = false; Anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            spine = Anim.GetBoneTransform(HumanBodyBones.Spine); chest = Anim.GetBoneTransform(HumanBodyBones.Chest); upper = Anim.GetBoneTransform(HumanBodyBones.UpperChest);
            handR = Anim.GetBoneTransform(HumanBodyBones.RightHand); handL = Anim.GetBoneTransform(HumanBodyBones.LeftHand);
            armL = Anim.GetBoneTransform(HumanBodyBones.LeftUpperArm); foreL = Anim.GetBoneTransform(HumanBodyBones.LeftLowerArm);
            Rifle = BuildRifle(s.rifleLength, rifleMat).transform; Rifle.SetParent(transform, false);
            layerL = Anim.GetLayerIndex("Hand L (fingers)"); layerR = Anim.GetLayerIndex("Hand R (fingers)");
            BodyYaw = cam ? cam.Yaw : w.transform.eulerAngles.y;
            State = "Idle";
        }

        // the grey proxy: +z the muzzle, the origin in the right palm, the fore-end on the z axis ahead of it
        public static GameObject BuildRifle(float len, Material m)
        {
            var root = new GameObject("Rifle (proxy)"); float k = len / 0.9f;
            void Box(string n, Vector3 c, Vector3 size, float tiltX = 0f)
            {
                var b = GameObject.CreatePrimitive(PrimitiveType.Cube); b.name = n; var col = b.GetComponent<Collider>(); if (col) { if (Application.isPlaying) Destroy(col); else DestroyImmediate(col); }
                b.transform.SetParent(root.transform, false); b.transform.localPosition = c * k; b.transform.localScale = size * k; b.transform.localRotation = Quaternion.Euler(tiltX, 0f, 0f);
                if (m) b.GetComponent<Renderer>().sharedMaterial = m;
            }
            Box("receiver", new Vector3(0f, 0.055f, 0.04f), new Vector3(0.05f, 0.075f, 0.30f));
            Box("handguard", new Vector3(0f, 0.05f, 0.29f), new Vector3(0.046f, 0.055f, 0.22f));
            Box("barrel", new Vector3(0f, 0.06f, 0.52f), new Vector3(0.022f, 0.022f, 0.26f));
            Box("stock", new Vector3(0f, 0.035f, -0.18f), new Vector3(0.04f, 0.10f, 0.14f));
            Box("grip", new Vector3(0f, -0.03f, -0.035f), new Vector3(0.034f, 0.10f, 0.04f), 18f);
            Box("magazine", new Vector3(0f, -0.055f, 0.09f), new Vector3(0.03f, 0.13f, 0.06f), -8f);
            return root;
        }

        // ---- the bench's (later the game's) calls ----
        public void Die(int kind) { if (Dead) return; Dead = true; DeathKind = Mathf.Clamp(kind, 0, 5); if (Crouched) DeathKind = 5; Walker.SetSpeedShare(deadKey, 0f); Go("Death " + DeathKind, 0.12f); }
        public void Revive() { if (!Dead) return; Dead = false; Walker.SetSpeedShare(deadKey, 1f); Go(Crouched ? "CrouchIdle" : "Idle", 0.35f); }
        public void Hop() { if (Dead || hopT >= 0f || falling || !Walker.Grounded) return; hopT = 0f; }

        void Go(string state, float fade) { if (State == state) return; State = state; Anim.CrossFadeInFixedTime(state, fade, 0); }
        float Len(string clip) { var c = Settings.Find(clip); return c != null && c.length > 0.05f ? c.length : 0.8f; }

        void Update()
        {
            if (!Anim || !Walker || Settings == null) return;
            var s = Settings; float dt = Time.deltaTime; if (dt <= 0f) return;
            Walker.SetSpeedShare(this, Crouched && !Dead ? s.crouchShare : 1f);
            var v = Walker.Controller.velocity; v.y = 0f; Speed = v.magnitude; bool moving = Speed > s.moveFrom && !Dead;
            float aimYaw = Cam ? Cam.Yaw : Walker.Yaw; bool busy = MoveAct.Busy;

            // ---- facing ----
            if (busy) { wasBusy = true; }
            else
            {
                if (wasBusy) { wasBusy = false; BodyYaw = transform.eulerAngles.y; }
                if (Dead) { }
                else if (!FaceAim) { BodyYaw = Walker.transform.eulerAngles.y; turnT = -1f; }
                else if (moving || hopT >= 0f || falling) { BodyYaw = Mathf.MoveTowardsAngle(BodyYaw, aimYaw, s.faceDegS * dt); turnT = -1f; }
                else if (turnT >= 0f)
                {
                    turnT += dt; float u = Mathf.Clamp01(turnT / turnDur); u = u * u * (3f - 2f * u);
                    BodyYaw = Mathf.LerpAngle(turnFrom, aimYaw, u);
                    if (turnT >= turnDur) { turnT = -1f; BodyYaw = aimYaw; }
                }
                else
                {
                    float d = Mathf.DeltaAngle(BodyYaw, aimYaw);
                    settleT = Mathf.Abs(d) > s.settleDeg ? settleT + dt : 0f;
                    if (Mathf.Abs(d) > s.turnAtDeg || settleT > s.settleS)
                    {
                        settleT = 0f;
                        if (TurnSteps) { turnSign = d < 0f ? -1 : 1; string clip = (Crouched ? "crouching turn 90 " : "turn 90 ") + (turnSign < 0 ? "left" : "right"); turnDur = Len(clip) * Mathf.Clamp(s.turnShare, 0.2f, 1f); turnFrom = BodyYaw; turnT = 0f; Turns++; }
                        else BodyYaw = Mathf.Abs(d) > s.turnAtDeg ? aimYaw - Mathf.Sign(d) * s.turnAtDeg : BodyYaw;
                    }
                }
                transform.rotation = Quaternion.Euler(0f, BodyYaw, 0f);
            }
            Twist = Dead || !FaceAim ? 0f : Mathf.DeltaAngle(BodyYaw, aimYaw);

            // ---- the air: a real fall (the capsule is off the ground), or the bench's hop (the body only) ----
            airT = Walker.Grounded ? 0f : airT + dt;
            bool wasFalling = falling;
            if (hopT >= 0f) { hopT += dt; float u = hopT / Mathf.Max(0.1f, s.hopS); Lift = u >= 1f ? 0f : 4f * s.hopM * u * (1f - u); if (u >= 1f) hopT = -1f; }
            else Lift = 0f;
            falling = !Dead && (hopT >= 0f || airT > s.fallAfterS);
            if (wasFalling && !falling && !Dead) landUntil = Time.time + Mathf.Min(0.45f, Len("jump down") * 0.6f);

            // ---- stride ----
            if (moving)
            {
                var local = Quaternion.Euler(0f, -BodyYaw, 0f) * v; var want = new Vector2(local.x, local.z).normalized;
                float a = 1f - Mathf.Exp(-dt / Mathf.Max(0.01f, s.dirSmoothS));
                float ang = Mathf.LerpAngle(Mathf.Atan2(dir.x, dir.y) * Mathf.Rad2Deg, Mathf.Atan2(want.x, want.y) * Mathf.Rad2Deg, a) * Mathf.Deg2Rad; // by angle: a blend of two opposite ways would never turn round
                dir = new Vector2(Mathf.Sin(ang), Mathf.Cos(ang));
            }
            DirDeg = Mathf.Atan2(dir.x, dir.y) * Mathf.Rad2Deg;
            float gaitWant = Crouched ? 0f : s.GaitFor(Speed, DirDeg);
            gaitNow = Mathf.Lerp(gaitNow, gaitWant, 1f - Mathf.Exp(-dt / Mathf.Max(0.01f, s.gaitSmoothS))); Gait = gaitNow;
            Natural = s.Natural(Crouched ? 3f : gaitNow, DirDeg);
            Rate = moving && Natural > 0.05f ? Mathf.Clamp(Speed / Natural, s.minRate, s.maxRate) : 1f;
            Anim.SetFloat(pDirX, dir.x); Anim.SetFloat(pDirY, dir.y); Anim.SetFloat(pGait, gaitNow); Anim.SetFloat(pRate, Rate);

            // ---- the state ----
            if (!Dead)
            {
                if (hopT >= 0f) Go(hopT < Mathf.Min(s.hopS * 0.4f, Len("jump up")) ? "JumpUp" : "Fall", 0.1f);
                else if (falling) Go("Fall", 0.15f);
                else if (Time.time < landUntil && !(moving && Time.time > landUntil - 0.2f)) Go("Land", 0.06f);
                else if (moving) Go(Crouched ? "CrouchMove" : "Move", s.fadeS);
                else if (turnT >= 0f) Go((Crouched ? "CrouchTurn " : "Turn ") + (turnSign < 0 ? "L" : "R"), 0.1f);
                else Go(Crouched ? "CrouchIdle" : "Idle", s.fadeS);
            }

            // ---- aim ----
            AimW = Mathf.MoveTowards(AimW, Aiming && !Dead ? 1f : 0f, dt / Mathf.Max(0.02f, s.aimS));
            Anim.SetFloat(pAim, AimW);
            string wantAim = Crouched ? "CrouchAim" : "Aim";
            if (aimState != wantAim) { aimState = wantAim; Anim.CrossFadeInFixedTime(wantAim, 0.2f, 1); }
            bool legsOnly = State == "Move" || State == "CrouchMove" || State == "Fall" || State == "Land" || State == "JumpUp";
            Anim.SetLayerWeight(1, Dead ? 0f : AimW * (legsOnly ? s.aimLayer : 1f));

            // ---- fingers: the right hand grips while it holds the rifle; the left while it is held on the fore-end; else relaxed ----
            float gs = dt / Mathf.Max(0.02f, s.gripS);
            gripR = Mathf.MoveTowards(gripR, RifleOn ? 1f : 0f, gs); gripL = Mathf.MoveTowards(gripL, RifleOn && !Dead && !busy && s.leftHand > 0.5f ? 1f : 0f, gs);
            if (layerL >= 0) { Anim.SetFloat(pGripL, gripL); Anim.SetLayerWeight(layerL, s.handPose); }
            if (layerR >= 0) { Anim.SetFloat(pGripR, gripR); Anim.SetLayerWeight(layerR, s.handPose); }

            // ---- height: the capsule snaps up a step; the body follows it softly ----
            float wy = Walker.transform.position.y;
            if (!haveY) { smoothY = wy; haveY = true; }
            smoothY = Mathf.Lerp(smoothY, wy, 1f - Mathf.Exp(-dt / Mathf.Max(0.005f, s.ySmoothS)));
            if (!Walker.Grounded || busy) smoothY = wy;
            smoothY = Mathf.Clamp(smoothY, wy - 0.3f, wy + 0.3f);
            transform.localPosition = new Vector3(0f, smoothY - wy + Lift, 0f);
        }

        void LateUpdate()
        {
            if (!Anim || Settings == null) return;
            var s = Settings; bool busy = MoveAct.Busy; bool off = Dead || busy;
            if (!off)
            {
                float aimYaw = Cam ? Cam.Yaw : BodyYaw;
                float pitch = (Cam ? Cam.Pitch : 0f) * Mathf.Lerp(s.pitchRelaxed, 1f, AimW) * (FaceAim ? 1f : AimW);
                float yaw = Twist * s.twistShare + s.aimYawFix * AimW;
                var right = Quaternion.Euler(0f, aimYaw, 0f) * Vector3.right;
                float total = (spine ? s.pitchSpine : 0f) + (chest ? s.pitchChest : 0f) + (upper ? s.pitchUpper : 0f); if (total < 1e-3f) total = 1f;
                void Bend(Transform b, float share) { if (!b) return; float k = share / total; b.rotation = Quaternion.AngleAxis(yaw * k, Vector3.up) * Quaternion.AngleAxis(pitch * k, right) * b.rotation; }
                Bend(spine, s.pitchSpine); Bend(chest, s.pitchChest); Bend(upper, s.pitchUpper);
            }
            if (Rifle)
            {
                if (Rifle.gameObject.activeSelf != RifleOn) Rifle.gameObject.SetActive(RifleOn);
                if (handR) Rifle.SetPositionAndRotation(handR.TransformPoint(s.gripPos), handR.rotation * s.gripRot);
            }
            ikW = Mathf.MoveTowards(ikW, off || !RifleOn ? 0f : s.leftHand, Time.deltaTime / 0.2f);
            if (Rifle && handL && armL && foreL && ikW > 0.001f)
            {
                var goal = Rifle.TransformPoint(s.leftPos + Vector3.down * s.leftDown); var rot = Rifle.rotation * s.leftRot;
                TwoBone(armL, foreL, handL, Vector3.Lerp(handL.position, goal, ikW));
                handL.rotation = Quaternion.Slerp(handL.rotation, rot, ikW);
                LeftHandError = Vector3.Distance(handL.position, goal);
            }
            else LeftHandError = Rifle && handL ? Vector3.Distance(handL.position, Rifle.TransformPoint(s.leftPos + Vector3.down * s.leftDown)) : 0f;
            if (Meter != null && MeterGround != null) { var f = Walker.Controller.velocity; f.y = 0f; if (f.sqrMagnitude > 1e-4f) Meter.Forward = f; Meter.Sample(MeterGround, Time.deltaTime); }
        }

        // analytic two-bone IK: the elbow keeps its own bend plane, the wrist goes to the target (or as far as the arm reaches)
        public static void TwoBone(Transform a, Transform b, Transform c, Vector3 target)
        {
            Vector3 ap = a.position, bp = b.position, cp = c.position;
            float ab = Vector3.Distance(ap, bp), bc = Vector3.Distance(bp, cp), ac = Vector3.Distance(ap, cp);
            float at = Mathf.Clamp(Vector3.Distance(ap, target), Mathf.Abs(ab - bc) + 1e-3f, ab + bc - 1e-3f);
            float Angle(float opp) => Mathf.Acos(Mathf.Clamp((ab * ab + bc * bc - opp * opp) / (2f * ab * bc), -1f, 1f)) * Mathf.Rad2Deg;
            var axis = Vector3.Cross(bp - ap, cp - bp);
            if (axis.sqrMagnitude < 1e-8f) axis = Vector3.Cross(target - ap, Vector3.up);
            if (axis.sqrMagnitude < 1e-8f) axis = Vector3.right;
            b.rotation = Quaternion.AngleAxis(Angle(ac) - Angle(at), axis.normalized) * b.rotation;
            var now = c.position - ap; var want = target - ap;
            if (now.sqrMagnitude > 1e-8f && want.sqrMagnitude > 1e-8f) a.rotation = Quaternion.FromToRotation(now, want) * a.rotation;
        }
    }
}
