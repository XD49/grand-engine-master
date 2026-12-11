using UnityEngine;

namespace GE.Survival.Core
{
    // A third-person camera behind and a little right of the walker (the old CAM-1 framing by value). Yaw and pitch come from
    // Look (the mouse); a sphere cast keeps it out of the ground. A sprint pulls it back and opens the view a little.
    [RequireComponent(typeof(Camera))]
    public sealed class FollowCamera : MonoBehaviour
    {
        public CameraSettings Settings;
        public Walker Target;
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

        Camera cam;
        public Camera Cam => cam ? cam : cam = GetComponent<Camera>();

        public void Look(Vector2 mouseDelta)
        {
            if (Settings == null) return;
            Yaw += mouseDelta.x * Settings.mouseSens;
            Pitch = Mathf.Clamp(Pitch - mouseDelta.y * Settings.mouseSens, Settings.minPitchDeg, Mathf.Min(Settings.maxPitchDeg, Mathf.Max(Cap, Pitch)));
        }

        public void ResetView(float yaw) { Yaw = yaw; Pitch = Settings != null ? Settings.startPitchDeg : 12f; }

        void LateUpdate()
        {
            var s = Settings; if (s == null || !Target) return;
            float run = Target.SprintShare;
            if (Pitch > Cap) Pitch = Mathf.MoveTowards(Pitch, Cap, 120f * Time.deltaTime);
            var rot = Quaternion.Euler(Pitch, Yaw, 0f);
            var pivot = Target.transform.position + Vector3.up * s.up + Quaternion.Euler(0f, Yaw, 0f) * Vector3.right * s.right;
            float back = s.back * (1f + s.sprintBack * run);
            var head = Target.transform.position + Vector3.up * Mathf.Min(s.up, Target.Settings != null ? Target.Settings.height * 0.9f : 1.6f);
            // keep the camera out of the ground: cast from the head to the pivot, then from the pivot backwards
            var dir = pivot - head; float len = dir.magnitude;
            if (len > 0.01f && Physics.SphereCast(head, s.castRadius, dir / len, out var hit, len, ~0, QueryTriggerInteraction.Ignore) && hit.transform != Target.transform)
                pivot = head + dir / len * Mathf.Max(0f, hit.distance - 0.05f);
            var want = pivot - rot * Vector3.forward * back;
            var bdir = want - pivot;
            if (Physics.SphereCast(pivot, s.castRadius, bdir.normalized, out hit, back, ~0, QueryTriggerInteraction.Ignore) && hit.transform != Target.transform)
                want = pivot + bdir.normalized * Mathf.Max(0.2f, hit.distance - 0.05f);
            if (SnowTop != null) want.y = Mathf.Max(want.y, SnowTop(want.x, want.z) + s.castRadius + SnowClear);
            transform.SetPositionAndRotation(want, rot);
            Cam.fieldOfView = s.fov + s.sprintFov * run;
        }
    }
}
