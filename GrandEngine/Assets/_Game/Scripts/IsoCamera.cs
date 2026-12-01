using UnityEngine;

namespace GrandEngine
{
    // Orthographic game camera: 35 degrees down, 45 degree yaw, turns in 90 degree steps (art spec).
    public class IsoCamera : MonoBehaviour
    {
        public static IsoCamera I;
        public Transform target;
        public float size = 10f;
        float yaw = 45f, yawTarget = 45f, kick, rumble, burnK;
        public static bool BurnCamOn = true; // T toggles
        Vector3 focus;
        Camera cam;

        public float Yaw => yaw;

        public static IsoCamera Make(Transform target)
        {
            var go = new GameObject("GameCamera_Iso");
            go.tag = "MainCamera";
            var c = go.AddComponent<Camera>();
            c.orthographic = true;
            c.nearClipPlane = 0.1f;
            c.farClipPlane = 300f;
            c.clearFlags = CameraClearFlags.SolidColor;
            c.backgroundColor = new Color(0.08f, 0.09f, 0.1f);
            go.AddComponent<AudioListener>();
            var ic = go.AddComponent<IsoCamera>();
            ic.cam = c;
            ic.target = target;
            ic.focus = target.position;
            I = ic;
            return ic;
        }

        public static void Kick(float amount) { if (I) I.kick = Mathf.Max(I.kick, amount); }
        public static void Rumble(float amount) { if (I) I.rumble = Mathf.Max(I.rumble, amount); }

        // v8 slice 2: Fight mode swoops from the iso view down to over the Diver's right shoulder (perspective).
        void FightView(Quaternion isoRot, Vector3 jitter)
        {
            float fb = Fight.Blend;
            if (fb <= 0f || !target) { cam.orthographic = true; return; }
            float fk = Mathf.SmoothStep(0f, 1f, fb);
            float ortho = cam.orthographicSize;
            cam.orthographic = false;
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, Fight.Aiming ? 42f : 60f, 1f - Mathf.Exp(-12f * Time.unscaledDeltaTime));
            float dIso = ortho / Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
            var isoPos = focus - isoRot * Vector3.forward * dIso;
            var frot = Quaternion.Euler(Fight.Pitch, Fight.Yaw, 0f);
            var pivot = target.position + Vector3.up * 1.6f + frot * Vector3.right * 1.0f;
            float dist = Fight.Aiming ? 2.2f : 3.8f;
            var back = -(frot * Vector3.forward);
            int mask = ~((1 << Layers.Player) | (1 << Layers.Debris) | (1 << Layers.Wall)); // wall v3: walls fade instead of pulling the camera in
            if (Physics.SphereCast(target.position + Vector3.up * 1.6f, 0.25f, (pivot + back * dist - (target.position + Vector3.up * 1.6f)).normalized, out var hit, dist + 0.6f, mask, QueryTriggerInteraction.Ignore)) dist = Mathf.Max(0.5f, hit.distance - 0.1f);
            var fpos = pivot + back * dist;
            transform.position = Vector3.Lerp(isoPos, fpos, fk) + transform.rotation * jitter * ShakeFight; // item 12: was 0.15
            transform.rotation = Quaternion.Slerp(isoRot, frot, fk);
        }

        // Playtest 1 item 12: shake in the close views, as a share of the iso view's shake (a closer camera needs less to feel the same)
        public static float ShakeRelic = 0.6f, ShakeFight = 0.5f;
        float relicK;
        const float RelicGlide = 1.1f;   // seconds to glide in or out
        public float RelicBlend => relicK;

        // Glides from the iso view to the director's camera (perspective), like the fight swoop.
        void RelicGlideView(Quaternion isoRot, Vector3 jitter)
        {
            if (relicK <= 0f || Fight.Blend > 0f || RelicView.ActiveSide < 0) return;
            float s = Mathf.SmoothStep(0f, 1f, relicK);
            float ortho = cam.orthographicSize;
            cam.orthographic = false;
            cam.fieldOfView = Mathf.Lerp(60f, RelicView.VFov(cam.aspect), s);
            float dIso = ortho / Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
            var isoPos = focus - isoRot * Vector3.forward * dIso;
            int side = RelicView.ActiveSide;
            transform.position = Vector3.Lerp(isoPos, RelicView.Pos(side), s) + transform.rotation * jitter * ShakeRelic; // Playtest 1 item 12: was 0.12, too small to feel
            transform.rotation = Quaternion.Slerp(isoRot, RelicView.Rot(side), s);
        }

        void LateUpdate()
        {
            if (In.Down(K.RotLeft)) yawTarget -= 90f;
            if (In.Down(K.RotRight)) yawTarget += 90f;
            yaw = Mathf.MoveTowardsAngle(yaw, yawTarget, 360f * Time.deltaTime);
            // Burn cam: during a burn at the engine, swoop in low and close; pull back out to build.
            if (In.Down(K.Cam)) BurnCamOn = !BurnCamOn;
            var e = EngineCore.I; var en = Engineer.I;
            bool burnView = BurnCamOn && !Fight.On && e && en && e.Running && e.InReach(en.transform.position);
            // Relic: the burn view is the director's Blender camera at the side you stand at, with that arm cut open.
            bool relic = RelicView.Has;
            if (relic && burnView && relicK <= 0f) RelicView.ActiveSide = RelicView.SideAt(en.transform.position);
            relicK = Mathf.MoveTowards(relicK, relic && burnView ? 1f : 0f, Time.deltaTime / RelicGlide);
            if (relic) RelicView.Xray(RelicView.Sides, relicK > 0.35f ? RelicView.ActiveSide : -1);
            if (relic && relicK <= 0f && !burnView) RelicView.ActiveSide = -1;
            burnK = Mathf.MoveTowards(burnK, burnView && !relic ? 1f : 0f, Time.deltaTime / 0.6f);
            float k = Mathf.SmoothStep(0, 1, burnK);
            var tp = target ? target.position : focus; var toEng = new Vector3(-tp.x, 0, -tp.z); var want = target ? Vector3.Lerp(tp, tp + (toEng.sqrMagnitude > 0.01f ? toEng.normalized * 2.5f : Vector3.zero) + Vector3.up * 2.2f, k) : focus; // v7.1: swoop toward the wall you stand at
            if (target && Layout.OnStairs(tp, out var outw)) want += outw * Knobs.Get("stair_cam_bias_m", 1.5f); // P2: on the stairs in the face slot, look from further out
            focus = Vector3.Lerp(focus, want, 1f - Mathf.Exp(-6f * Time.deltaTime));
            var rot = Quaternion.Euler(Mathf.Lerp(35f, 22f, k), yaw, 0f);
            float shake = kick + rumble;
            var jitter = shake > 0 ? (Vector3)(Random.insideUnitCircle * shake * 0.35f) : Vector3.zero;
            transform.rotation = rot;
            transform.position = focus - rot * Vector3.forward * 60f + rot * jitter;
            cam.orthographicSize = Mathf.Lerp(size, 6.8f, k) + shake * 0.15f;
            FightView(rot, jitter);
            RelicGlideView(rot, jitter);
            kick = Mathf.MoveTowards(kick, 0, 2.5f * Time.deltaTime);
            rumble = 0f;
            WallFade.Set(cam, target); // wall v3: dither walls between the camera and the Driver
        }
    }
}
