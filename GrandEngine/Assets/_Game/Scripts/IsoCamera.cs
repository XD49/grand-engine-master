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

        void LateUpdate()
        {
            if (In.Down(K.RotLeft)) yawTarget -= 90f;
            if (In.Down(K.RotRight)) yawTarget += 90f;
            yaw = Mathf.MoveTowardsAngle(yaw, yawTarget, 360f * Time.deltaTime);
            // Burn cam: during a burn at the engine, swoop in low and close; pull back out to build.
            if (In.Down(K.Cam)) BurnCamOn = !BurnCamOn;
            var e = EngineCore.I; var en = Engineer.I;
            bool burnView = BurnCamOn && e && en && e.Running && e.InReach(en.transform.position);
            burnK = Mathf.MoveTowards(burnK, burnView ? 1f : 0f, Time.deltaTime / 0.6f);
            float k = Mathf.SmoothStep(0, 1, burnK);
            var tp = target ? target.position : focus; var toEng = new Vector3(-tp.x, 0, -tp.z); var want = target ? Vector3.Lerp(tp, tp + (toEng.sqrMagnitude > 0.01f ? toEng.normalized * 2.5f : Vector3.zero) + Vector3.up * 2.2f, k) : focus; // v7.1: swoop toward the wall you stand at
            focus = Vector3.Lerp(focus, want, 1f - Mathf.Exp(-6f * Time.deltaTime));
            var rot = Quaternion.Euler(Mathf.Lerp(35f, 22f, k), yaw, 0f);
            float shake = kick + rumble;
            var jitter = shake > 0 ? (Vector3)(Random.insideUnitCircle * shake * 0.35f) : Vector3.zero;
            transform.rotation = rot;
            transform.position = focus - rot * Vector3.forward * 60f + rot * jitter;
            cam.orthographicSize = Mathf.Lerp(size, 6.8f, k) + shake * 0.15f;
            kick = Mathf.MoveTowards(kick, 0, 2.5f * Time.deltaTime);
            rumble = 0f;
        }
    }
}
