using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace GrandEngine
{
    // A test bench for the director's relic, separate from the game. Open the RelicPreview scene and press Play.
    // Hold SPACE to rev, 0-4 sets the fire tier, Q/E orbits the camera, W/S zooms,
    // C jumps to the director's camera at the south side, X toggles the x-ray cut there.
    // Built by the same RelicBuild the game uses.
    public class RelicPreview : MonoBehaviour
    {
        RelicRig rig;                                       // the south arm; the others copy its rev and tier
        readonly System.Collections.Generic.List<RelicRig> rigs = new System.Collections.Generic.List<RelicRig>();
        public static bool AllSides = true;                 // the south model copied to all four sides
        public RelicSide[] Sides;
        Camera cam;
        Vector3 focus;
        float yaw = 35f, dist = 26f, pitch = 28f;
        bool director;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (SceneManager.GetActiveScene().name == "RelicPreview") new GameObject("RelicPreview").AddComponent<RelicPreview>().Build();
        }

        public RelicRig Build()
        {
            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Ground"; ground.transform.localScale = new Vector3(4f, 1f, 4f);
            ground.GetComponent<Renderer>().sharedMaterial = Prim.Mat(new Color(0.24f, 0.25f, 0.27f), 0.2f);
            var sun = new GameObject("Sun").AddComponent<Light>();
            sun.type = LightType.Directional; sun.intensity = 1.6f; sun.transform.rotation = Quaternion.Euler(45f, 30f, 0f);
            RenderSettings.ambientLight = new Color(0.35f, 0.37f, 0.42f);
            // a 1.8 m stand-in for the player at the south lever box
            var p = Prim.Shape(PrimitiveType.Capsule, "Player", transform, new Vector3(0.7f, 0.9f, 0.7f), new Vector3(1.5f, 0.9f, -16.2f), new Color(0.8f, 0.5f, 0.2f));

            Sides = RelicBuild.Make(transform, false, AllSides);
            if (Sides == null) return null;
            foreach (var s in Sides) if (s != null) rigs.Add(s.rig);
            rig = Sides[2].rig;
            focus = AllSides ? new Vector3(0f, 4f, 0f) : new Vector3(0f, 4f, -9f);
            if (AllSides) dist = 40f;
            cam = Camera.main != null ? Camera.main : new GameObject("Camera").AddComponent<Camera>();
            cam.tag = "MainCamera";
            cam.nearClipPlane = 0.1f;
            cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.1f, 0.11f, 0.13f);
            Place();
            return rig;
        }

        public void Place(float yawDeg = float.NaN, float d = float.NaN, float pitchDeg = float.NaN)
        {
            director = false;
            RelicView.NoLens(cam);
            cam.fieldOfView = 60f;
            if (!float.IsNaN(pitchDeg)) pitch = pitchDeg;
            if (!float.IsNaN(yawDeg)) yaw = yawDeg;
            if (!float.IsNaN(d)) dist = d;
            var dir = Quaternion.Euler(pitch, yaw, 0f) * Vector3.back;
            cam.transform.position = focus + dir * dist;
            cam.transform.LookAt(focus);
        }

        // The director's Blender camera at a side (default south).
        public void Director(int side = 2)
        {
            director = true;
            cam.transform.SetPositionAndRotation(RelicView.Pos(side), RelicView.Rot(side));
            RelicView.Lens(cam, RelicView.RevHFov, RelicView.RevShift); // the game's F REV view (v2)
        }

        public void Xray(int side) => RelicView.Xray(Sides, side);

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
            if (k.xKey.wasPressedThisFrame) Xray(Sides[2].Xray ? -1 : 2);
            if (k.cKey.wasPressedThisFrame) { if (director) Place(); else Director(); }
            if (director) return;
            if (k.qKey.isPressed) yaw += 60f * Time.deltaTime;
            if (k.eKey.isPressed) yaw -= 60f * Time.deltaTime;
            if (k.wKey.isPressed) dist = Mathf.Max(6f, dist - 12f * Time.deltaTime);
            if (k.sKey.isPressed) dist = Mathf.Min(120f, dist + 20f * Time.deltaTime);
            Place();
        }

        void OnGUI()
        {
            if (rig == null) return;
            GUI.Label(new Rect(12, 10, 900, 22), $"Hold SPACE to rev   rev {rig.Rev:0.00}   fire tier {rig.Tier} (0-4)   Q/E orbit, W/S zoom   C director camera   X x-ray ({(Sides[2].Xray ? "on" : "off")})");
        }
    }
}
