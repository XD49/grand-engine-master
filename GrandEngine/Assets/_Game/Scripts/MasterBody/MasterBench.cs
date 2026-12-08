using UnityEngine;
using UnityEngine.InputSystem;

namespace GrandEngine.MasterBody
{
    // CHAR-1 bench (Scenes/Bench_Master.unity): checker ground, the game camera (fight_cam_*), WASD walk, Shift run, mouse turns,
    // right mouse aims (left mouse fires while aiming), E hold dig, M chop, L lift, H hit, K fall, R reset. Speed on screen.
    public class MasterBench : MonoBehaviour
    {
        static float K(string k) => Knobs.Get("master_" + k, 0f);
        public MasterKit kit; public Camera cam;
        public MasterBody Body; public Transform Host; public float Yaw, Speed;
        Vector3 dir = Vector3.forward;

        void Start() => Build();

        public void Build()
        {
            if (Host) Kill(Host.gameObject);
            if (!cam) cam = Camera.main;
            if (!GameObject.Find("Bench ground"))
            {
                var g = GameObject.CreatePrimitive(PrimitiveType.Plane); g.name = "Bench ground"; g.transform.localScale = Vector3.one * 20f;
                var tex = new Texture2D(2, 2) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Repeat };
                Color a = new(0.78f, 0.8f, 0.84f), b = new(0.55f, 0.57f, 0.62f); tex.SetPixels(new[] { a, b, b, a }); tex.Apply();
                var m = new Material(g.GetComponent<Renderer>().sharedMaterial); m.SetTexture("_BaseMap", tex); m.SetTextureScale("_BaseMap", Vector2.one * 100f);
                g.GetComponent<Renderer>().sharedMaterial = m;
            }
            Host = new GameObject("Master").transform; Body = MasterBody.Attach(Host.gameObject, kit);
            Yaw = Speed = 0f; dir = Vector3.forward; Follow();
        }
        static void Kill(Object o) { if (Application.isPlaying) Destroy(o); else DestroyImmediate(o); }

        void Update()
        {
            var kb = Keyboard.current; var ms = Mouse.current; if (kb == null || ms == null) return;
            var mv = new Vector2((kb.dKey.isPressed ? 1 : 0) - (kb.aKey.isPressed ? 1 : 0), (kb.wKey.isPressed ? 1 : 0) - (kb.sKey.isPressed ? 1 : 0));
            if (ms.leftButton.wasPressedThisFrame) Body.Fire();
            if (kb.hKey.wasPressedThisFrame) Body.Hit();
            if (kb.kKey.wasPressedThisFrame) Body.Fall();
            if (kb.mKey.wasPressedThisFrame) Body.Chop();
            if (kb.lKey.wasPressedThisFrame) Body.Lift();
            if (kb.rKey.wasPressedThisFrame) { Build(); return; }
            Body.Dig(kb.eKey.isPressed);
            Step(Time.deltaTime, mv, kb.leftShiftKey.isPressed, ms.rightButton.isPressed, ms.delta.ReadValue().x * K("mouse_deg"));
        }

        public void Step(float dt, Vector2 mv, bool runKey, bool aim, float look)
        {
            Yaw += look;
            float want = mv.sqrMagnitude > 0f ? (runKey && !aim ? K("run_v") : K("walk_v")) : 0f;
            Speed = Mathf.MoveTowards(Speed, Body.Dead ? 0f : want, K("accel") * dt);
            if (mv.sqrMagnitude > 0f) dir = Quaternion.Euler(0f, Yaw, 0f) * new Vector3(mv.x, 0f, mv.y).normalized;
            Host.position += dir * Speed * dt;
            var face = aim ? Quaternion.Euler(0f, Yaw, 0f) : Speed > 0.05f ? Quaternion.LookRotation(dir) : Host.rotation;
            Host.rotation = Quaternion.RotateTowards(Host.rotation, face, K("turn_dps") * dt);
            Body.AimPoint = cam.transform.position + Quaternion.Euler(0f, Yaw, 0f) * Vector3.forward * K("aim_dist_m");
            Body.SetMove(Speed, 0f, aim); Body.Tick(dt); Follow();
        }

        public void Follow()
        {
            float a = Body ? Body.Aim : 0f;
            float back = Mathf.Lerp(Knobs.Get("fight_cam_back_m", 4f), Knobs.Get("fight_cam_aim_back_m", 2.8f), a);
            float right = Mathf.Lerp(Knobs.Get("fight_cam_right_m", 1f), Knobs.Get("fight_cam_aim_right_m", 0.9f), a);
            float up = Mathf.Lerp(Knobs.Get("fight_cam_up_m", 2.1f), Knobs.Get("fight_cam_aim_up_m", 1.75f), a);
            var q = Quaternion.Euler(0f, Yaw, 0f);
            cam.transform.SetPositionAndRotation(Host.position + q * new Vector3(right, up, -back), q * Quaternion.Euler(K("cam_pitch_deg"), 0f, 0f));
            cam.fieldOfView = Knobs.Get("fight_cam_fov", 60f) * Mathf.Lerp(1f, Knobs.Get("fight_ads_fov_mult", 0.75f), a);
        }

        void OnGUI()
        {
            if (!Body) return;
            string gait = Body.W[2] > 0.5f ? "run" : Body.W[1] > 0.5f ? "walk" : "idle";
            GUI.Label(new Rect(12, 12, 900, 22), $"MASTER BENCH  speed {Speed:0.0} m/s  {gait}  aim {Body.Aim:0.0}{(Body.Dead ? "  DEAD" : "")}");
            GUI.Label(new Rect(12, 32, 900, 22), "WASD walk  Shift run  mouse turn  right mouse aim  left mouse fire  E dig  M chop  L lift  H hit  K fall  R reset");
        }
    }
}
