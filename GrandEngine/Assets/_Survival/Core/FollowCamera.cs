using UnityEngine;

namespace GE.Survival.Core
{
    // A third-person camera behind and a little right of the walker (the old CAM-1 framing by value). Yaw and pitch come from
    // Look (the mouse); a sphere cast keeps it out of the ground. A sprint pulls it back and opens the view a little.
    [RequireComponent(typeof(Camera))]
    public sealed partial class FollowCamera : MonoBehaviour
    {
        public CameraSettings Settings;
        public Walker Target;
        // ANIM-1m (opt-in): where the target is for the camera, when its body is carried away from the walker (a climb clip). Null = the walker's own place, as before.
        public System.Func<Vector3> Follow;
        Vector3 TargetAt => Follow != null ? Follow() : Target.transform.position;
        public float Yaw, Pitch;
        // S0-MOVE-3 (opt-in): the drawn snow top. The sphere casts hit colliders only, and a sinking walker's collider is the firm
        // support under the loose snow, so without this the camera can sit inside the snow. Null (default) = as before.
        public System.Func<float, float, float> SnowTop;
        public float SnowClear = 0.15f; // metres between the snow top and the camera's near sphere
        // LEVEL-PACK2 (opt-in): a lower limit on how far down it may look (a dig tool sets it so aiming close does not tip the
        // camera top-down); 999 = none. Above it, the pitch eases back down to it.
        public float PitchCap = 999f;
        // FIRE-PLAY-1 (opt-in): a scene may let it look down at least this far whatever PitchCap says (the fire scene: aim at the
        // ground at the feet); -999 = none
        public float LookDownMin = -999f;
        float Cap => Mathf.Max(PitchCap, LookDownMin);
        // FIRE2-GATE (opt-in, Survival_Fire2 + Survival_Hold): looking down, the boom drops toward the chest and pulls in, so
        // aiming at the ground 1.5 m ahead (a fire being fed) is about -30 deg from about 2.5 m, not -51 deg from 4 m. Null = as before.
        public LowBoom Boom;

        // HAUL-WEIGHT-1 (opt-in): while a load is in his hand the camera sits further back and higher and looks further down.
        // All 0 (default) = as before.
        [System.NonSerialized] public float HaulBack, HaulUp, HaulDown;

        Camera cam;
        public Camera Cam => cam ? cam : cam = GetComponent<Camera>();

        public void Look(Vector2 mouseDelta)
        {
            if (Settings == null) return;
            if (Clip != null) ClipLook(mouseDelta); // CAM-CLIP: the side swing folds into the view when the mouse turns it
            Yaw += mouseDelta.x * Settings.mouseSens;
            Pitch = Mathf.Clamp(Pitch - mouseDelta.y * Settings.mouseSens, Settings.minPitchDeg, Mathf.Min(Settings.maxPitchDeg, Mathf.Max(Cap, Pitch)));
        }

        public void ResetView(float yaw) { Yaw = yaw; Pitch = Settings != null ? Settings.startPitchDeg : 12f; haveK = false; }
        float kNow; bool haveK;
        public float BoomNow => kNow; // 0 = the usual boom, 1 = fully dropped

        void LateUpdate()
        {
            var s = Settings; if (s == null || !Target) return;
            float run = Target.SprintShare;
            if (Pitch > Cap) Pitch = Mathf.MoveTowards(Pitch, Cap, 120f * Time.deltaTime);
            var rot = Quaternion.Euler(Pitch + HaulDown, Yaw, 0f);
            float k = Boom != null ? Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(Boom.fromDeg, Boom.fullDeg, Pitch)) : 0f, kGoal = k;
            // HOLD-FEEL 2 (opt-in, Boom.smoothS > 0): the drop follows the pitch over time, so a fast look up and down does not
            // whip the camera's position (the view still turns at once)
            if (Boom != null && Boom.smoothS > 0f && haveK) k = Mathf.Lerp(kNow, k, 1f - Mathf.Exp(-Time.deltaTime / Boom.smoothS));
            kNow = k; haveK = true;
            Vector3 want;
            if (Clip != null) { want = ClipPose(k, run, s, out var rotC); transform.SetPositionAndRotation(want, rotC); ClipAfter(want); }
            else { want = PoseFor(k, rot, run, s); transform.SetPositionAndRotation(want, rot); }
            Cam.fieldOfView = s.fov + s.sprintFov * run;
            // HOLD-FEEL 8b: the aim ray from where the damped boom is heading (it lands there within SmoothS): what F takes is named
            // by the crosshair as it will rest, not mid-settle. The camera itself moves exactly as before.
            // ONE-1 sha 3: on the one player (PlayerRig) the clip camera does not sit where the plain boom would rest (1.3 m apart looking down
            // at a fire): there the crosshair is the picture's own middle, so F, C and the build keys name what the player sees under it
            if (AimFromView) AimRay = new Ray(transform.position, transform.forward); else
            AimRay = Mathf.Abs(kGoal - k) > 1e-4f ? new Ray(PoseFor(kGoal, rot, run, s), rot * Vector3.forward) : new Ray(want, transform.forward); // (the camera's own facing: the same as rot unless CAM-CLIP swings it aside)
        }
        public Ray AimRay { get; private set; }
        [System.NonSerialized] public bool AimFromView;
        // the last collider a cast pulled the camera in for (probes: what made it jump)
        [System.NonSerialized] public Collider LastHit;
        // NIGHT1-FIX-2 bug 2 (director 12-14: the picture jumps when setting sticks down): a scene may name colliders the camera's
        // keep-out casts look through (loose wood, so a stick set down behind or beside you does not pull the camera in for a frame).
        // Null = every collider but the player stops the camera, as before.
        [System.NonSerialized] public System.Func<Collider, bool> SeeThrough;
        static readonly RaycastHit[] castHits = new RaycastHit[32];

        bool Cast(Vector3 from, float radius, Vector3 dir, out RaycastHit hit, float len)
        {
            if (SeeThrough == null) return Physics.SphereCast(from, radius, dir, out hit, len, ~0, QueryTriggerInteraction.Ignore) && hit.transform != Target.transform;
            int n = Physics.SphereCastNonAlloc(from, radius, dir, castHits, len, ~0, QueryTriggerInteraction.Ignore);
            hit = default; float best = float.MaxValue;
            for (int i = 0; i < n; i++)
            {
                var h = castHits[i];
                if (h.transform == Target.transform || SeeThrough(h.collider) || h.distance >= best) continue;
                best = h.distance; hit = h;
            }
            return best < float.MaxValue;
        }
        Vector3 PoseFor(float k, Quaternion rot, float run, CameraSettings s)
        {
            float up = Mathf.Lerp(s.up, Boom != null ? Boom.up : s.up, k) + HaulUp, right = Clip != null && TightOn ? s.right : Mathf.Lerp(s.right, Boom != null ? Boom.right : s.right, k); // CAM-TIGHT-2: with cam.tight on the side is one number
            var pivot = TargetAt + Vector3.up * up + Quaternion.Euler(0f, Yaw, 0f) * Vector3.right * right;
            float back = Mathf.Lerp(s.back, Boom != null ? Boom.back : s.back, k) * (1f + s.sprintBack * run) + HaulBack;
            var head = TargetAt + Vector3.up * Mathf.Min(up, Target.Settings != null ? Target.Settings.height * 0.9f : 1.6f);
            // keep the camera out of the ground: cast from the head to the pivot, then from the pivot backwards
            var dir = pivot - head; float len = dir.magnitude;
            if (len > 0.01f && Cast(head, s.castRadius, dir / len, out var hit, len))
                { pivot = head + dir / len * Mathf.Max(0f, hit.distance - 0.05f); LastHit = hit.collider; }
            var want = pivot - rot * Vector3.forward * back;
            var bdir = want - pivot;
            if (Cast(pivot, s.castRadius, bdir.normalized, out hit, back))
                { want = pivot + bdir.normalized * Mathf.Max(0.2f, hit.distance - 0.05f); LastHit = hit.collider; }
            if (SnowTop != null) want.y = Mathf.Max(want.y, SnowTop(want.x, want.z) + s.castRadius + SnowClear);
            return want;
        }
    }
    [System.Serializable]
    // CAM-CALM (the director 12-12: the low camera made him motion sick; after the calm bench camera "the sickness is gone ... we
    // can zoom a bit more"): the one number set for the calm boom, used by Survival_Hold and Survival_Fire2. The drop is spread
    // over FromDeg..FullDeg with an eased curve, damped in time (SmoothS), and goes Travel of the old drop's way (the old: up to
    // 1.0 m, back to 0.9 m by 32 deg; 0.5 = the first calm bench camera, 1 = all of it); the side slides to Right over the same
    // range. Ask for more or less zoom: Travel.
    public static class CalmBoom
    {
        public static float FromDeg = 10f, FullDeg = 60f, Travel = 0.68f, SmoothS = 0.25f, Right = 0.85f;
        public static LowBoom For(CameraSettings s, float travel = -1f)
        {
            float up = s != null ? s.up : 1.8f, back = s != null ? s.back : 2.3f, t = travel >= 0f ? travel : Travel; var o = new LowBoom();
            return new LowBoom { fromDeg = FromDeg, fullDeg = FullDeg, up = Mathf.Lerp(up, o.up, t), back = Mathf.Lerp(back, o.back, t), right = Right, smoothS = SmoothS };
        }
    }

    public sealed class LowBoom
    {
        [Tooltip("The boom starts to drop at this pitch down, deg")] public float fromDeg = 18f;
        [Tooltip("Fully dropped at this pitch down, deg")] public float fullDeg = 32f;
        [Tooltip("Pivot height when fully dropped, m (the usual is 1.8)")] public float up = 1.0f;
        [Tooltip("Boom length when fully dropped, m (the usual is 1.85)")] public float back = 0.9f;
        [Tooltip("Pivot to the right when fully dropped, m (the usual is 0.4): clears the body")] public float right = 0.85f;
        [Tooltip("HOLD-FEEL 2: the drop follows the pitch with this time constant, s (0 = at once, as before)")] public float smoothS = 0f;
    }
}
