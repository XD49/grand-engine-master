using UnityEngine;

namespace GE.Survival.Core
{
    // The S0-CORE scene root (Survival_Valley): makes the valley from the settings' seed, draws it in chunks, puts a walker on the
    // floor with a camera behind it, and sets the look. Everything it makes hangs under it, so leaving Play leaves nothing behind
    // and entering Play twice gives the same valley. A new seed, cell size or snow numbers in the Inspector rebuild the valley.
    public sealed class SurvivalValley : MonoBehaviour, IGroundHost
    {
        [SerializeField] ValleySettings settings;
        public ValleySettings Settings => settings;
#if UNITY_EDITOR
        public void EditorSetSettings(ValleySettings s) => settings = s; // the scene maker only
#endif
        // S0-DIG-2: a scene rig swaps in its own runtime copy (to change the cell size live without writing the asset); the next
        // Rebuild (or the Update key check) uses it. Camera/walker settings stay as made in Awake.
        public void UseSettings(ValleySettings s) { if (s) settings = s; }

        public ValleyGen Gen { get; private set; }
        public GroundData Ground { get; private set; }
        public GroundChunks Chunks { get; private set; }
        public Walker Player { get; private set; }
        public FollowCamera Camera { get; private set; }
        public WalkerInput Input { get; private set; }
        public Vector3 StartPoint { get; private set; }
        public float GenerateMs { get; private set; }
        public float MeshMs { get; private set; }
        public bool Ready { get; private set; }
        event System.Action<Vector3> IGroundHost.WorldShifted { add { } remove { } } // one fixed grid: never shifts
        LookSettings IGroundHost.Look => settings ? settings.look : null;
        Material IGroundHost.GroundMaterial => settings ? settings.groundMaterial : null;

        Transform worldRoot; string builtKey;

        void Awake()
        {
            if (!settings) { Debug.LogError("SurvivalValley: no ValleySettings asset"); enabled = false; return; }
            // camera, sun, look, player: made once
            var camGo = new GameObject("Camera"); camGo.transform.SetParent(transform, false); camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<UnityEngine.Camera>();
            Camera = camGo.AddComponent<FollowCamera>(); Camera.Settings = settings.camera;
            camGo.AddComponent<AudioListener>();
            var look = new GameObject("Look").AddComponent<SurvivalLook>(); look.transform.SetParent(transform, false);
            look.Settings = settings.look; look.Cam = cam; look.Sun = SurvivalLook.MakeSun(look.transform); look.Apply();

            var body = new GameObject("Player"); body.transform.SetParent(transform, false);
            body.AddComponent<CharacterController>();
            Player = body.AddComponent<Walker>(); Player.Settings = settings.walker; Player.ApplyBody();
            var shape = UnityEngine.GameObject.CreatePrimitive(PrimitiveType.Capsule); shape.name = "Body";
            Destroy(shape.GetComponent<Collider>()); shape.transform.SetParent(body.transform, false);
            shape.transform.localPosition = new Vector3(0f, settings.walker.height * 0.5f, 0f);
            shape.transform.localScale = new Vector3(settings.walker.radius * 2f, settings.walker.height * 0.5f, settings.walker.radius * 2f);
            if (settings.bodyMaterial) shape.GetComponent<Renderer>().sharedMaterial = settings.bodyMaterial;
            Camera.Target = Player;

            Input = gameObject.AddComponent<WalkerInput>(); Input.Walker = Player; Input.Cam = Camera;
            Rebuild();
        }

        string Key() => $"{settings.generation.seed}|{settings.generation.cellSize}|{settings.generation.chunkSize}|{JsonUtility.ToJson(settings.snow)}";

        void Update()
        {
            if (Ready && Key() != builtKey) Rebuild();
        }

        public void Rebuild()
        {
            Ready = false;
            if (worldRoot) Destroy(worldRoot.gameObject);
            worldRoot = new GameObject("World").transform; worldRoot.SetParent(transform, false);
            var g = settings.generation;
            float t0 = Time.realtimeSinceStartup;
            Gen = new ValleyGen(g.seed, g.cellSize); Ground = Gen.Build(settings.snow);
            GenerateMs = (Time.realtimeSinceStartup - t0) * 1000f;
            t0 = Time.realtimeSinceStartup;
            Chunks = new GameObject("Ground").AddComponent<GroundChunks>(); Chunks.transform.SetParent(worldRoot, false);
            Chunks.Build(Ground, g.chunkSize, settings.look, settings.groundMaterial);
            MeshMs = (Time.realtimeSinceStartup - t0) * 1000f;
            EdgeWalls();
            Player.Ground = Ground;
            // start on the floor near the south end, looking up the valley
            var s = new Vector2(Gen.Centre(18f), 18f);
            StartPoint = new Vector3(s.x, Ground.SurfaceHeight(s.x, s.y), s.y);
            Player.Place(StartPoint, 0f); Camera.ResetView(0f);
            builtKey = Key(); Ready = true;
            Debug.Log($"SURV valley seed {g.seed}, cell {g.cellSize} m: {Ground.Nx}x{Ground.Nz} points, generated in {GenerateMs:0} ms, {Chunks.ChunksX * Chunks.ChunksZ} chunks meshed in {MeshMs:0} ms" + (Gen.Born ? $"; snow born drifted: {Gen.BornReport}" : ""));
        }

        // the valley ends at the data edge: tall invisible walls a little inside it
        void EdgeWalls()
        {
            var d = Ground; float x0 = d.Origin.x + 2f, x1 = d.Origin.x + d.SizeX - 2f, z0 = d.Origin.y + 2f, z1 = d.Origin.y + d.SizeZ - 2f;
            float cx = (x0 + x1) * 0.5f, cz = (z0 + z1) * 0.5f;
            Wall(new Vector3(x0, 30f, cz), new Vector3(1f, 120f, z1 - z0)); Wall(new Vector3(x1, 30f, cz), new Vector3(1f, 120f, z1 - z0));
            Wall(new Vector3(cx, 30f, z0), new Vector3(x1 - x0, 120f, 1f)); Wall(new Vector3(cx, 30f, z1), new Vector3(x1 - x0, 120f, 1f));
        }
        void Wall(Vector3 at, Vector3 size)
        {
            var w = new GameObject("Edge wall"); w.transform.SetParent(worldRoot, false); w.transform.position = at;
            w.AddComponent<BoxCollider>().size = size;
        }
    }
}
