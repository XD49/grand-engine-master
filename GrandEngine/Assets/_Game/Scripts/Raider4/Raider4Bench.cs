using UnityEngine;
using UnityEngine.InputSystem;

namespace GrandEngine.Raider4Bench
{
    // RAID-1 bench: flat ground with a 1 m checker, the raider on keys (W/S speed 0..raider4_max_v, A/D turn, T target, K stab,
    // X die, R reset), a chase camera, the speed on screen. Scene: Assets/_Game/Scenes/Bench_Raider4.unity.
    public class Raider4Bench : MonoBehaviour
    {
        public GameObject model;   // Art/Raider4/Raider4_s0_v04_spike.fbx
        public Camera cam;
        public Raider4Rig Rig;
        public Transform target;
        public int Hits; public Vector3 LastHit;
        float speed;

        void Start() => Build();

        public void Build()
        {
            if (!cam) cam = Camera.main;
            if (!GameObject.Find("Bench ground"))
            {
                var g = GameObject.CreatePrimitive(PrimitiveType.Plane); g.name = "Bench ground"; g.transform.localScale = Vector3.one * 20f; // 200 m
                var tex = new Texture2D(2, 2) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Repeat };
                Color a = new Color(0.78f, 0.8f, 0.84f), b = new Color(0.55f, 0.57f, 0.62f);
                tex.SetPixels(new[] { a, b, b, a }); tex.Apply();
                var r = g.GetComponent<Renderer>(); var m = new Material(r.sharedMaterial); m.mainTexture = tex; m.mainTextureScale = Vector2.one * 100f; // 2 cells a texture = 1 m cells
                if (m.HasProperty("_BaseMap")) { m.SetTexture("_BaseMap", tex); m.SetTextureScale("_BaseMap", Vector2.one * 100f); }
                r.sharedMaterial = m;
            }
            if (!target)
            {
                target = GameObject.CreatePrimitive(PrimitiveType.Cube).transform; target.name = "Bench target";
                target.localScale = new Vector3(0.6f, 1.8f, 0.6f); target.position = new Vector3(-6f, 0.9f, 10f); target.gameObject.SetActive(false);
                Kill(target.GetComponent<Collider>());
            }
            ResetRig();
        }

        public void ResetRig()
        {
            if (Rig) Kill(Rig.gameObject);
            Raider4Pieces.Clear();
            Rig = Raider4Rig.Make(model, Vector3.zero);
            Rig.OnStabHit += p => { Hits++; LastHit = p; };
            speed = 0f; Follow(1f);
        }

        static void Kill(Object o) { if (Application.isPlaying) Destroy(o); else DestroyImmediate(o); }

        void Update()
        {
            var kb = Keyboard.current; float dt = Time.deltaTime;
            if (kb != null)
            {
                float acc = Knobs.Get("raider4_bench_accel", 4f);
                if (kb.wKey.isPressed) speed += acc * dt;
                if (kb.sKey.isPressed) speed -= acc * dt;
                speed = Mathf.Clamp(speed, 0f, Knobs.Get("raider4_max_v", 6f));
                float turn = Knobs.Get("raider4_bench_turn_dps", 60f);
                Rig.Turn = (kb.dKey.isPressed ? turn : 0f) - (kb.aKey.isPressed ? turn : 0f);
                Rig.Speed = speed;
                if (kb.tKey.wasPressedThisFrame) { target.gameObject.SetActive(!target.gameObject.activeSelf); }
                if (kb.kKey.wasPressedThisFrame) Rig.Stab();
                if (kb.xKey.wasPressedThisFrame) Rig.Die();
                if (kb.rKey.wasPressedThisFrame) ResetRig();
            }
            Rig.Target = target.gameObject.activeSelf ? target : null;
            Rig.Step(dt);
            Raider4Pieces.Tick(dt);
            Follow(dt);
        }

        public void Follow(float dt)
        {
            if (!cam || !Rig) return;
            var q = Quaternion.Euler(0f, Rig.Yaw, 0f);
            var want = Rig.Pos + q * new Vector3(Knobs.Get("raider4_cam_side_m", 3.5f), Knobs.Get("raider4_cam_up_m", 2.8f), -Knobs.Get("raider4_cam_back_m", 6f));
            cam.transform.position = Vector3.Lerp(cam.transform.position, want, Mathf.Min(1f, dt * Knobs.Get("raider4_cam_rate", 4f)));
            cam.transform.LookAt(Rig.Pos + Vector3.up * Knobs.Get("raider4_cam_look_up_m", 0.7f));
        }

        void OnGUI()
        {
            if (!Rig) return;
            GUI.Label(new Rect(12, 12, 900, 22), $"RAIDER4 BENCH  speed {Rig.Speed:0.0} m/s  {(Rig.Gallop ? "GALLOP" : "walk")}  turn {Rig.Turn:0}  stretch max {Rig.MaxStretch:0.00}  steps {Rig.Steps}  pieces {Raider4Pieces.Count}  stab hits {Hits}");
            GUI.Label(new Rect(12, 32, 900, 22), "W/S speed  A/D turn  T target  K stab  X die  R reset");
        }
    }
}
