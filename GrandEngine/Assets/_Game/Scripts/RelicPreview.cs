using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace GrandEngine
{
    // A test bench for the director's relic arm, separate from the game. Open the RelicPreview scene and press Play.
    // Hold SPACE to rev, 0-4 sets the fire tier, Q/E orbits the camera, W/S zooms.
    // With AllSides the south model is copied to all four sides of the 31 m square.
    public class RelicPreview : MonoBehaviour
    {
        RelicRig rig;                                       // the south arm; the others copy its rev and tier
        readonly System.Collections.Generic.List<RelicRig> rigs = new System.Collections.Generic.List<RelicRig>();
        public static bool AllSides = true;                 // the south model copied to all four sides
        Camera cam;
        Vector3 focus;
        float yaw = 35f, dist = 26f, pitch = 28f;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (SceneManager.GetActiveScene().name == "RelicPreview") new GameObject("RelicPreview").AddComponent<RelicPreview>().Build();
        }

        public RelicRig Build()
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground"; ground.transform.localScale = new Vector3(3.1f, 1f, 3.1f);   // 31 x 31 m, the engine square
            ground.GetComponent<Renderer>().sharedMaterial = Prim.Mat(new Color(0.24f, 0.25f, 0.27f), 0.2f);
            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional; sun.intensity = 1.6f; sun.transform.rotation = Quaternion.Euler(45f, 30f, 0f);
            RenderSettings.ambientLight = new Color(0.35f, 0.37f, 0.42f);

            var prefab = Resources.Load<GameObject>("Relic/RelicArm_S");
            if (prefab == null) { Debug.LogError("RelicPreview: Resources/Relic/RelicArm_S not found"); return null; }
            // Blender FBX lands turned 180 deg about up in Unity (Blender -Y south shows up at +Z); turn it back.
            // Keep the FBX root's own axis-conversion rotation and add the turn on top of it.
            // Sides S, W, N, E: each copy is the south arm turned a further 90 deg about the centre.
            string[] names = { "S", "W", "N", "E" };
            var b = new Bounds(Vector3.zero, Vector3.zero);
            for (int i = 0; i < (AllSides ? 4 : 1); i++)
            {
                var arm = Instantiate(prefab, Vector3.up * (0.004f * i), Quaternion.Euler(0f, 180f + 90f * i, 0f) * prefab.transform.rotation);
                arm.name = "RelicArm_" + names[i];    // the small lift keeps overlapping decks from flickering
                var r = arm.AddComponent<RelicRig>();
                r.UseEngine = false;
                r.Init();
                if (i > 0) r.Step(0.9f * i);           // start each arm a quarter turn apart so they don't fire in lockstep
                rigs.Add(r);
                foreach (var rr in arm.GetComponentsInChildren<Renderer>()) b.Encapsulate(rr.bounds);
            }
            rig = rigs[0];
            focus = AllSides ? new Vector3(0f, 4f, 0f) : b.center;
            if (AllSides) dist = 40f;
            cam = Camera.main != null ? Camera.main : new GameObject("Camera").AddComponent<Camera>();
            cam.tag = "MainCamera";
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.1f, 0.11f, 0.13f);
            Place();
            return rig;
        }

        public void Place(float yawDeg = float.NaN, float d = float.NaN, float pitchDeg = float.NaN)
        {
            if (!float.IsNaN(pitchDeg)) pitch = pitchDeg;
            if (!float.IsNaN(yawDeg)) yaw = yawDeg;
            if (!float.IsNaN(d)) dist = d;
            var dir = Quaternion.Euler(pitch, yaw, 0f) * Vector3.back;
            cam.transform.position = focus + dir * dist;
            cam.transform.LookAt(focus);
        }

        void Update()
        {
            if (rig == null) return;
            var k = Keyboard.current;
            if (k == null) return;
            rig.Rev = Mathf.MoveTowards(rig.Rev, k.spaceKey.isPressed ? 1f : 0f, Time.deltaTime * (k.spaceKey.isPressed ? 0.6f : 0.9f));
            if (k.digit0Key.wasPressedThisFrame) rig.Tier = 0;
            if (k.digit1Key.wasPressedThisFrame) rig.Tier = 1;
            if (k.digit2Key.wasPressedThisFrame) rig.Tier = 2;
            if (k.digit3Key.wasPressedThisFrame) rig.Tier = 3;
            if (k.digit4Key.wasPressedThisFrame) rig.Tier = 4;
            foreach (var r in rigs) { r.Rev = rig.Rev; r.Tier = rig.Tier; }
            if (k.qKey.isPressed) yaw += 60f * Time.deltaTime;
            if (k.eKey.isPressed) yaw -= 60f * Time.deltaTime;
            if (k.wKey.isPressed) dist = Mathf.Max(6f, dist - 12f * Time.deltaTime);
            if (k.sKey.isPressed) dist = Mathf.Min(120f, dist + 20f * Time.deltaTime);
            Place();
        }

        void OnGUI()
        {
            if (rig == null) return;
            GUI.Label(new Rect(12, 10, 600, 22), $"Hold SPACE to rev   rev {rig.Rev:0.00}   fire tier {rig.Tier} (0-4)   Q/E orbit, W/S zoom");
        }
    }
}
