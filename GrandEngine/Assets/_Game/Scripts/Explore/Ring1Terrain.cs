using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine.Explore
{
    // TERR-1 (Coder 3): the REAL Engineer (real third-person camera, real gun, the Feel layer) on the explore terrain.
    // Scene: Scenes/Ring1_Terrain.unity (one object with this on it). Open the scene and press Play.
    // From the bench, as they are: the terrain, fog, landmarks, the cold and the braziers. From the game: the player, camera, gun.
    // Three ring 1 raiders stand near the start as targets (they do not walk: raiders on hills are a later step).
    // No buildings, no heat field, no save. The scene turns ring1_ground_on on for itself (in memory only) and off when it ends.
    [DefaultExecutionOrder(20000)] // after the game's camera, so the bench's fog and snow use where the camera really is
    public class Ring1Terrain : MonoBehaviour
    {
        public static Ring1Terrain I;
        public ExploreBench Bench; public readonly List<Raider> Targets = new List<Raider>(); public bool Ready;
        static float K(string k, float d) => Knobs.Get("terrain_" + k, d);

        void Awake()
        {
            I = this;
            Knobs.Reload(); Knobs.Set("ring1_ground_on", 1f);
            Layout.BeginWorld(); GameState.Reset(); Layers.Setup();
            Random.InitState(System.Environment.TickCount); GameState.SessionStart = Time.time; Time.timeScale = 1;
            foreach (var c in FindObjectsByType<Camera>(FindObjectsSortMode.None)) Destroy(c.gameObject); // the game makes its own camera
            if (!FindAnyObjectByType<Light>()) { var sun = new GameObject("Sun").AddComponent<Light>(); sun.type = LightType.Directional; }
            Grid.Clear(); Deposit.All.Clear();
            Fight.Make(); Fight.Quiet = true; Fight.On = true; Fight.Yaw = 0f; Fight.Pitch = Fight.RestPitch;
            var en = Engineer.Make(new Vector3(0f, 500f, 0f)); // moved onto the ground once the world is made
            Tech.Reset(); Quick.Reset(); Craft.Queue.Clear(); Craft.T = 0;
            Tutorial.Off(); Tutorial.Line = ""; Tutorial.HintNow = "";
            Telemetry.Begin(); Power.Reset();
            IsoCamera.BuildZoom = -1f;
            var cam = IsoCamera.Make(en.transform); cam.gameObject.tag = "MainCamera";
            Bootstrap.PostFx(cam.GetComponent<Camera>());
            { var al = cam.GetComponent<AudioListener>(); if (al && !al.GetComponent<MasterLimiter>()) al.gameObject.AddComponent<MasterLimiter>(); }
            if (K("hud", 1f) > 0.5f) new GameObject("HUD").AddComponent<Hud>();
            var cc = en.GetComponent<CharacterController>(); if (cc) { cc.enabled = false; cc.slopeLimit = Knobs.Get("explore_walk_slope_deg", 35f); cc.stepOffset = K("step_m", 0.35f); }
            Bench = new GameObject("Explore world").AddComponent<ExploreBench>();
            Bench.Guest = en.transform; Bench.cam = cam.GetComponent<Camera>();
        }

        void OnDestroy()
        {
            if (I == this) I = null;
            Knobs.Set("ring1_ground_on", 0f); Ground.Clear(); Time.timeScale = 1f;
        }

        void Update()
        {
            if (Ready || !Bench || Bench.W == null || !Engineer.I) return;
            // the world is made: put the player by the start fire and stand the targets on the ground in front
            var at = Bench.Walker.position; Bench.GuestPut(at + Vector3.up * 0.2f);
            var cc = Engineer.I.GetComponent<CharacterController>(); if (cc) cc.enabled = true;
            GrandEngine.Raider4Bench.Raider4Rig.GroundY = p => Ground.Y(p.x, p.z);
            int n = Mathf.Max(0, (int)K("raiders", 3f)); float d = K("raider_m", 14f);
            for (int i = 0; i < n; i++)
            {
                // spread in a fan to the +z side of the start; each on a spot the bench says is free
                float a = (i - (n - 1) * 0.5f) * 0.5f; var p = at + new Vector3(Mathf.Sin(a) * d, 0f, Mathf.Cos(a) * d);
                for (int k = 0; k < 12 && !Bench.W.Free(p.x, p.z, 1.5f); k++) p += new Vector3(1.5f, 0f, 0.7f);
                Targets.AddRange(Ring1Enemy.Spawn(1, p));
            }
            Ready = true;
        }

        // one round of the real gun along a line (the batch check uses it: no mouse there)
        public static bool TestShot(Vector3 from, Vector3 dir) => Fight.HostShoot(from, dir, from);

        void LateUpdate()
        {
            if (Bench && IsoCamera.I) Bench.GuestLook(IsoCamera.I.GetComponent<Camera>());
        }
    }
}
