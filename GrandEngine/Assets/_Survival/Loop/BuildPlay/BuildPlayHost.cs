using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Loop.BuildPlay
{
    // BUILD-PLAY-1 (director 12-18): the one world with the world taken out. This is ONLY the ground: a small snow pad in place of
    // TerrainOne. The player (ValleySettings' walker, camera, body: the same assets TerrainOne makes him from), the hauling, pack,
    // axe, wood and fire are the game's own rigs on top, as Survival_Loop lists them.
    //   the pad: flat, padM across, packed snow on frozen soil, centred on the start
    //   east of it two slopes side by side, each laneW wide and slopeRunM long (horizontal), then a flat top: 15 deg and 30 deg
    //   around it: flat ground out to the grid edge (the dead stand of the night scene stands there as in the game)
    public sealed class BuildPlayHost : MonoBehaviour, IGroundHost
    {
        [SerializeField] ValleySettings settings;
#if UNITY_EDITOR
        public void EditorSet(ValleySettings s) => settings = s;
#endif
        public const float PadM = 40f, Cell = 0.5f, SnowM = 0.3f, SlopeRunM = 20f, TopM = 10f, LaneW = 12f;
        public static readonly float[] SlopeDeg = { 15f, 30f };
        public static float SlopeX0 => PadM * 0.5f + 1f;                                   // where the slopes start (east of the pad)
        public static float LaneZ(int k) => k == 0 ? -PadM * 0.25f : PadM * 0.25f;        // their centre lines
        public GroundData Ground { get; private set; }
        public GroundChunks Chunks { get; private set; }
        public Walker Player { get; private set; }
        public FollowCamera Camera { get; private set; }
        public Vector3 StartPoint { get; private set; }
        public bool Ready { get; private set; }
        event System.Action IGroundHost.WindowMoved { add { } remove { } }
        LookSettings IGroundHost.Look => settings ? settings.look : null;
        Material IGroundHost.GroundMaterial => settings ? settings.groundMaterial : null;

        // the firm ground under the snow at (x, z)
        public static float Firm(float x, float z)
        {
            for (int k = 0; k < SlopeDeg.Length; k++)
            {
                if (Mathf.Abs(z - LaneZ(k)) > LaneW * 0.5f) continue;
                float u = x - SlopeX0; if (u <= 0f) return 0f;
                float rise = SlopeRunM * Mathf.Tan(SlopeDeg[k] * Mathf.Deg2Rad);
                return u <= SlopeRunM ? u * Mathf.Tan(SlopeDeg[k] * Mathf.Deg2Rad) : u <= SlopeRunM + TopM ? rise : Mathf.Max(0f, rise - (u - SlopeRunM - TopM) * 1.0f); // the back side at 45 deg down
            }
            return 0f;
        }
        public static string Where(Vector3 p)
        {
            for (int k = 0; k < SlopeDeg.Length; k++) if (Mathf.Abs(p.z - LaneZ(k)) <= LaneW * 0.5f && p.x > SlopeX0) return $"the {SlopeDeg[k]:0} deg slope";
            return Mathf.Abs(p.x) <= PadM * 0.5f && Mathf.Abs(p.z) <= PadM * 0.5f ? "the flat pad" : "the flat ground";
        }

        void Awake()
        {
            if (!settings) { Debug.LogError("BuildPlayHost: no ValleySettings asset"); enabled = false; return; }
            var camGo = new GameObject("Camera"); camGo.transform.SetParent(transform, false); camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<UnityEngine.Camera>(); cam.farClipPlane = 1500f;
            Camera = camGo.AddComponent<FollowCamera>(); Camera.Settings = settings.camera;
            camGo.AddComponent<AudioListener>();
            var look = new GameObject("Look").AddComponent<SurvivalLook>(); look.transform.SetParent(transform, false);
            look.Settings = JsonUtility.FromJson<LookSettings>(JsonUtility.ToJson(settings.look)); look.Cam = cam; look.Sun = SurvivalLook.MakeSun(look.transform); look.Apply();

            var body = new GameObject("Player"); body.transform.SetParent(transform, false);
            body.AddComponent<CharacterController>();
            Player = body.AddComponent<Walker>(); Player.Settings = settings.walker; Player.ApplyBody();
            var shape = GameObject.CreatePrimitive(PrimitiveType.Capsule); shape.name = "Body";
            Destroy(shape.GetComponent<Collider>()); shape.transform.SetParent(body.transform, false);
            shape.transform.localPosition = new Vector3(0f, settings.walker.height * 0.5f, 0f);
            shape.transform.localScale = new Vector3(settings.walker.radius * 2f, settings.walker.height * 0.5f, settings.walker.radius * 2f);
            if (settings.bodyMaterial) shape.GetComponent<Renderer>().sharedMaterial = settings.bodyMaterial;
            Camera.Target = Player;
            var input = gameObject.AddComponent<WalkerInput>(); input.Walker = Player; input.Cam = Camera;

            float t0 = Time.realtimeSinceStartup;
            var origin = new Vector2(-60f, -60f); int nx = Mathf.CeilToInt(130f / Cell) + 1, nz = Mathf.CeilToInt(120f / Cell) + 1;
            var d = new GroundData(origin, nx, nz, Cell);
            for (int j = 0; j < nz; j++)
                for (int i = 0; i < nx; i++)
                {
                    float x = origin.x + i * Cell, z = origin.y + j * Cell;
                    d.SetGenerated(i, j, Firm(x, z), SnowM, GroundKind.FrozenSoil); d.SetGeneratedPacked(i, j, SnowM);
                }
            Ground = d;
            var root = new GameObject("World").transform; root.SetParent(transform, false);
            Chunks = new GameObject("Ground").AddComponent<GroundChunks>(); Chunks.transform.SetParent(root, false);
            Chunks.Build(Ground, settings.generation.chunkSize, settings.look, settings.groundMaterial);
            Player.Ground = Ground;
            StartPoint = new Vector3(0f, Ground.SurfaceHeight(0f, -6f), -6f);
            Player.Place(StartPoint, 0f); Camera.ResetView(0f);
            Ready = true;
            Debug.Log($"BUILDPLAY pad {Ground.Nx}x{Ground.Nz} points, pad {PadM:0} m, slopes {SlopeDeg[0]:0}/{SlopeDeg[1]:0} deg, built in {(Time.realtimeSinceStartup - t0) * 1000f:0} ms");
        }
    }
}
