using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Swarm
{
    // SWARM-1 (Lead 12-19): the swarm playground's ground: the one world with the world taken out, as BUILD-PLAY-1's pad (the same
    // player, camera, look and snow from the same ValleySettings) but a wide flat field, so the swarm has room to come from every
    // side and the core's escape line (150 m from the sleeper) fits: x -WestM..EastM, z -HalfZ..HalfZ, packed snow on frozen soil.
    public sealed class SwarmHost : MonoBehaviour, IGroundHost
    {
        [SerializeField] ValleySettings settings;
#if UNITY_EDITOR
        public void EditorSet(ValleySettings s) => settings = s;
#endif
        public const float Cell = 1f, SnowM = 0.3f, WestM = 60f, EastM = 200f, HalfZ = 90f;
        public GroundData Ground { get; private set; }
        public GroundChunks Chunks { get; private set; }
        public Walker Player { get; private set; }
        public FollowCamera Camera { get; private set; }
        public Vector3 StartPoint { get; private set; }
        public bool Ready { get; private set; }
        event System.Action IGroundHost.WindowMoved { add { } remove { } }
        LookSettings IGroundHost.Look => settings ? settings.look : null;
        Material IGroundHost.GroundMaterial => settings ? settings.groundMaterial : null;

        // the test ground (Lead 12-19: the swarm must cope with slopes and a rock face): north of the start a plateau PlateauM high
        // (z PlateauZ0..PlateauZ1, |x| <= PlateauHalfX) with rock faces all round, but for two ramps up its south side: 15 deg at
        // x -35..-15 and 30 deg at x 15..35. Between them (|x| < 15) the south edge is a bare rock face.
        public const float PlateauM = 4f, PlateauZ0 = 30f, PlateauZ1 = 60f, PlateauHalfX = 40f;
        public static float Firm(float x, float z)
        {
            if (z >= PlateauZ0 && z <= PlateauZ1 && Mathf.Abs(x) <= PlateauHalfX) return PlateauM;
            if (z < PlateauZ0 && x >= -35f && x <= -15f) return Mathf.Max(0f, PlateauM - (PlateauZ0 - z) * Mathf.Tan(15f * Mathf.Deg2Rad));
            if (z < PlateauZ0 && x >= 15f && x <= 35f) return Mathf.Max(0f, PlateauM - (PlateauZ0 - z) * Mathf.Tan(30f * Mathf.Deg2Rad));
            return 0f;
        }
        public static string Where(Vector3 p)
        {
            if (p.z >= PlateauZ0 && p.z <= PlateauZ1 && Mathf.Abs(p.x) <= PlateauHalfX) return "the plateau";
            if (p.z < PlateauZ0 && Firm(p.x, p.z) > 0.2f) return p.x < 0f ? "the 15 deg ramp" : "the 30 deg ramp";
            return "the flat";
        }

        void Awake()
        {
            if (!settings) { Debug.LogError("SwarmHost: no ValleySettings asset"); enabled = false; return; }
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
            var origin = new Vector2(-WestM, -HalfZ); int nx = Mathf.CeilToInt((WestM + EastM) / Cell) + 1, nz = Mathf.CeilToInt(2f * HalfZ / Cell) + 1;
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
            StartPoint = new Vector3(0f, Ground.SurfaceHeight(0f, -8f), -8f);
            Player.Place(StartPoint, 0f); Camera.ResetView(0f);
            Ready = true;
            Debug.Log($"SWARM field {Ground.Nx}x{Ground.Nz} points ({WestM + EastM:0} x {2f * HalfZ:0} m) built in {(Time.realtimeSinceStartup - t0) * 1000f:0} ms");
        }
    }
}
