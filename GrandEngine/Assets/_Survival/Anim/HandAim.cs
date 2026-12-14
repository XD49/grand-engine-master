using UnityEngine;

namespace GE.Survival.Anim
{
    // COLD-1 (director 12-13): a Humanoid body aims a held thing (a torch, later a stick or a gun) at a world point. The head turns
    // first (up to headYawMax), the right arm holds the thing along the aim, the spine follows a little; each with its own lag.
    // Past turnFromDeg the body asks to turn (TurnRate, deg/s, eased in and out) until the aim is back inside turnStopDeg; whoever
    // owns the mover applies it (standing still only: walking, the mover faces the way it goes). Read Lamp after LateUpdate: the
    // point a held lamp shines from (just past the fist, never inside the body) and its direction. Reusable: nothing here knows
    // about lamps or sticks; the glue sets Aim each frame and reads Lamp / TurnRate.
    [DefaultExecutionOrder(200)]
    public sealed class HandAim : MonoBehaviour
    {
        [System.Serializable]
        public sealed class HandAimSettings
        {
            [Tooltip("NIGHT1-TOUCH (Lead 12-14): the right hand reaches along the aim holding the flashlight (IK). Off: the arm plays its clips and the lamp sits at the shoulder (the old lamp)")] public bool handIK = false;
            [Tooltip("The head turns this far toward the aim, deg left/right of the body")] public float headYawMax = 75f;
            [Tooltip("... and this far up / down, deg")] public float headPitchUp = 35f, headPitchDown = 55f;
            [Tooltip("Lag, s (time to cover ~63% of a change): head, arm, spine")] public float headLag = 0.07f, armLag = 0.16f, spineLag = 0.35f;
            [Tooltip("How much of the turn the spine takes (Unity look-at body weight)")] [Range(0f, 1f)] public float spineShare = 0.3f;
            [Tooltip("The arm reaches this share of its length toward the aim")] [Range(0.5f, 1f)] public float reach = 0.8f;
            [Tooltip("The hand this far below the shoulder line, m (a torch held at the chest, not at eye level)")] public float handDrop = 0.12f;
            [Tooltip("The arm follows the aim within this many deg of the body forward (the rest is the body's turn)")] public float armYawMax = 80f;
            [Tooltip("Past this aim angle the body turns, deg")] public float turnFromDeg = 70f;
            [Tooltip("... until the aim is back inside this, deg")] public float turnStopDeg = 15f;
            [Tooltip("Top turn speed, deg/s, and its ease (s to get to speed)")] public float turnSpeed = 220f, turnEase = 0.18f;
            [Tooltip("The body's radius: a lamp is never nearer the body's axis than this + lampClear, m")] public float bodyRadius = 0.28f;
            public float lampClear = 0.08f;
            [Tooltip("The lamp sits this far past the wrist along the fingers, m")] public float lampPastWrist = 0.12f;
        }

        public HandAimSettings Settings = new HandAimSettings();
        [Tooltip("Off: the body plays its clips as they are")] public bool On = true;
        // asked for: the point to aim at (world)
        [System.NonSerialized] public Vector3 Aim; [System.NonSerialized] public bool HasAim;
        // read: the body turn asked for (deg/s, + = to the right), the aim angle off the body now (deg), the held lamp's pose
        public float TurnRate { get; private set; }
        public float AimYaw { get; private set; }
        public bool Turning { get; private set; }
        public Pose Lamp { get; private set; }
        public bool HasLamp { get; private set; }

        Animator a; Transform head, shoulder, elbow, hand, mid; Vector3 fingerLocal = Vector3.right; float armLen = 0.55f;
        Vector3 headDir, armDir, spineDir; bool started; float turnVel;

        void OnEnable()
        {
            a = GetComponent<Animator>(); started = false; TurnRate = turnVel = 0f; HasLamp = false;
            if (!a || !a.isHuman) { Debug.LogWarning("HandAim: needs a Humanoid Animator"); enabled = false; return; }
            head = a.GetBoneTransform(HumanBodyBones.Head); shoulder = a.GetBoneTransform(HumanBodyBones.RightUpperArm);
            elbow = a.GetBoneTransform(HumanBodyBones.RightLowerArm); hand = a.GetBoneTransform(HumanBodyBones.RightHand);
            mid = a.GetBoneTransform(HumanBodyBones.RightMiddleProximal);
            if (shoulder && elbow && hand) armLen = Vector3.Distance(shoulder.position, elbow.position) + Vector3.Distance(elbow.position, hand.position);
            // the way the fingers point, in the hand's own frame (rigs differ): to the middle finger, else elbow -> hand
            var f = mid && hand ? mid.position - hand.position : hand && elbow ? hand.position - elbow.position : Vector3.forward;
            if (hand && f.sqrMagnitude > 1e-6f) fingerLocal = hand.InverseTransformDirection(f.normalized);
        }

        Vector3 Body => transform.parent ? transform.parent.forward : transform.forward;
        static Vector3 Flat(Vector3 v) { v.y = 0f; return v.sqrMagnitude > 1e-6f ? v.normalized : Vector3.forward; }
        static float K(float lag, float dt) => lag <= 1e-4f ? 1f : 1f - Mathf.Exp(-dt / lag);
        Vector3 Eye => head ? head.position : transform.position + Vector3.up * 1.6f;

        // the aim, clamped to what a head (or an arm) can reach off the body's forward
        Vector3 Clamp(Vector3 dir, float yawMax, float up, float down)
        {
            var f = Flat(Body); var flat = Flat(dir); float yaw = Vector3.SignedAngle(f, flat, Vector3.up);
            float pitch = Mathf.Asin(Mathf.Clamp(dir.normalized.y, -1f, 1f)) * Mathf.Rad2Deg;
            yaw = Mathf.Clamp(yaw, -yawMax, yawMax); pitch = Mathf.Clamp(pitch, -down, up);
            return Quaternion.AngleAxis(yaw, Vector3.up) * Quaternion.AngleAxis(-pitch, Vector3.Cross(Vector3.up, f)) * f;
        }

        void Update()
        {
            if (!On || !HasAim) { TurnRate = Mathf.MoveTowards(TurnRate, 0f, Settings.turnSpeed * Time.deltaTime * 4f); Turning = false; return; }
            var s = Settings; float dt = Time.deltaTime; var want = Aim - Eye; if (want.sqrMagnitude < 1e-4f) want = Body;
            AimYaw = Vector3.SignedAngle(Flat(Body), Flat(want), Vector3.up);
            if (!started) { headDir = armDir = spineDir = Clamp(want, s.headYawMax, s.headPitchUp, s.headPitchDown); started = true; }
            headDir = Vector3.Slerp(headDir, Clamp(want, s.headYawMax, s.headPitchUp, s.headPitchDown), K(s.headLag, dt));
            armDir = Vector3.Slerp(armDir, Clamp(want, s.armYawMax, 70f, 70f), K(s.armLag, dt));
            spineDir = Vector3.Slerp(spineDir, headDir, K(s.spineLag, dt));
            // the body's turn: starts past turnFromDeg, stops inside turnStopDeg, eased so it never snaps
            if (!Turning && Mathf.Abs(AimYaw) > s.turnFromDeg) Turning = true; else if (Turning && Mathf.Abs(AimYaw) < s.turnStopDeg) Turning = false;
            float target = Turning ? Mathf.Sign(AimYaw) * Mathf.Min(s.turnSpeed, Mathf.Abs(AimYaw) * 6f) : 0f;
            TurnRate = Mathf.SmoothDamp(TurnRate, target, ref turnVel, s.turnEase);
        }

        void OnAnimatorIK(int layer)
        {
            if (!On || !HasAim || !started || layer != 0) { if (a) { a.SetLookAtWeight(0f); a.SetIKPositionWeight(AvatarIKGoal.RightHand, 0f); a.SetIKRotationWeight(AvatarIKGoal.RightHand, 0f); a.SetIKHintPositionWeight(AvatarIKHint.RightElbow, 0f); } return; }
            var s = Settings; var eye = Eye;
            // head first, the spine a little (its own, slower direction)
            var look = Vector3.Slerp(spineDir, headDir, 0.75f);
            a.SetLookAtWeight(1f, s.spineShare, 1f, 0f, 0.25f); a.SetLookAtPosition(eye + look * 6f);
            if (!s.handIK || !shoulder || !hand) { a.SetIKPositionWeight(AvatarIKGoal.RightHand, 0f); a.SetIKRotationWeight(AvatarIKGoal.RightHand, 0f); a.SetIKHintPositionWeight(AvatarIKHint.RightElbow, 0f); return; }
            var f = Flat(Body); var right = Vector3.Cross(Vector3.up, f);
            var sh = shoulder.position; var target = sh + armDir * (armLen * s.reach) + Vector3.down * s.handDrop;
            // the fist never inside the body: out of the body's cylinder
            target = OutOfBody(target, s.bodyRadius + 0.05f);
            a.SetIKPosition(AvatarIKGoal.RightHand, target); a.SetIKPositionWeight(AvatarIKGoal.RightHand, 1f);
            var fingers = hand.rotation * fingerLocal; var rot = Quaternion.FromToRotation(fingers, armDir) * hand.rotation;
            a.SetIKRotation(AvatarIKGoal.RightHand, rot); a.SetIKRotationWeight(AvatarIKGoal.RightHand, 1f);
            a.SetIKHintPosition(AvatarIKHint.RightElbow, sh + right * 0.3f + Vector3.down * 0.35f - f * 0.1f); a.SetIKHintPositionWeight(AvatarIKHint.RightElbow, 0.7f);
        }

        Vector3 OutOfBody(Vector3 p, float r)
        {
            var axis = transform.parent ? transform.parent.position : transform.position; var d = p - axis; d.y = 0f;
            if (d.magnitude >= r) return p; var push = d.sqrMagnitude > 1e-6f ? d.normalized : Flat(Body); return new Vector3(axis.x, p.y, axis.z) + push * r;
        }

        void LateUpdate()
        {
            HasLamp = false; if (!On || !HasAim || !hand || !Settings.handIK) return;
            var s = Settings; var fingers = (hand.rotation * fingerLocal).normalized;
            var at = OutOfBody(hand.position + fingers * s.lampPastWrist, s.bodyRadius + s.lampClear);
            var dir = Aim - at; dir = dir.sqrMagnitude > 0.25f ? dir.normalized : armDir;
            // never shine back into the body: at most 80 deg off the arm's own direction
            if (Vector3.Angle(dir, armDir) > 80f) dir = Vector3.RotateTowards(armDir, dir, 80f * Mathf.Deg2Rad, 0f);
            Lamp = new Pose(at, Quaternion.LookRotation(dir)); HasLamp = true;
        }
    }
}
