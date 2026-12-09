using UnityEngine;

namespace GrandEngine.Explore
{
    // TERRAIN-1 (Coder 2): terrace test bench. Grey boxes only. Scene: Scenes/Bench_Terrace.unity (one object with this on it).
    // Three flat shelves 4 m apart (60 x 55 m each, stacked along +z), a gentle ramp (~15 deg, 6 m wide) from shelf 0 to 1, a steep
    // ramp (~30 deg, 3 m wide) from 1 to 2, cliffs everywhere else, a walled rim. A "climb later" ledge with a broken ladder.
    // The real player (CharacterController, third-person camera, fog), a hooked sledge, one lit campfire on the middle shelf, a
    // drill + belt + chest on the middle shelf, a belt up the gentle ramp, and a hanging line (two pylons, a bucket) over a cliff.
    // Ring 1 rules are on for the scene only (Ring1.OnForTest); the ground height source (Ground.Use) is set while it lives.
    // Knob ring1_terrain_bench (ships 0): 1 = pressing Play in the game scene (Graybox) opens this bench instead (editor only).
    [DefaultExecutionOrder(20000)]
    public class TerraceBench : MonoBehaviour
    {
        public static TerraceBench I;
        static float K(string k, float d) => Knobs.Get("terrace_" + k, d);
        public const float Step = 4f, ShelfW = 60f, ShelfD = 55f, Cell = 0.5f, X0 = -20f, Z0 = -20f;
        public static float GentleDeg => K("gentle_deg", 15f); public static float SteepDeg => K("steep_deg", 30f);
        public static Rect Gentle => new Rect(10f, ShelfD - Step / Mathf.Tan(GentleDeg * Mathf.Deg2Rad), K("gentle_w_m", 6f), Step / Mathf.Tan(GentleDeg * Mathf.Deg2Rad));
        public static Rect Steep => new Rect(44f, 2f * ShelfD - Step / Mathf.Tan(SteepDeg * Mathf.Deg2Rad), K("steep_w_m", 3f), Step / Mathf.Tan(SteepDeg * Mathf.Deg2Rad));
        public static readonly Vector2Int FireTile = new Vector2Int(30, 58); // (the drill below sits inside its 4 m warmth) // middle shelf, 3 m in from the cliff down to shelf 0
        public static Vector3 Mid => new Vector3(30f, Step, 82f);
        public Transform Root, Bucket; public Campfire Fire; public Camera Cam; public bool Ready;
        float[,] h; int nx, nz; Vector3 pylonA, pylonB; float bucketT;

        // the analytic shape (the mesh and Ground.Y both sample it on the same 0.5 m grid)
        public static float Shape(float x, float z)
        {
            float cz = Mathf.Clamp(z, 0f, 3f * ShelfD - 0.01f), y = Mathf.Floor(cz / ShelfD) * Step;
            var g = Gentle; if (x >= g.xMin && x <= g.xMax && z >= g.yMin && z < g.yMax) y = Step * (z - g.yMin) / g.height;
            var s = Steep; if (x >= s.xMin && x <= s.xMax && z >= s.yMin && z < s.yMax) y = Step + Step * (z - s.yMin) / s.height;
            if (x < 0f || x > ShelfW || z < 0f || z > 3f * ShelfD) y += K("rim_m", 6f); // the walled rim
            return y;
        }
        public float Y(float x, float z)
        {
            float fx = Mathf.Clamp((x - X0) / Cell, 0f, nx - 1.001f), fz = Mathf.Clamp((z - Z0) / Cell, 0f, nz - 1.001f);
            int i = (int)fx, j = (int)fz; float u = fx - i, v = fz - j;
            return Mathf.Lerp(Mathf.Lerp(h[i, j], h[i + 1, j], u), Mathf.Lerp(h[i, j + 1], h[i + 1, j + 1], u), v);
        }

        void Awake()
        {
            I = this;
            Knobs.Reload(); Knobs.Set("ring1_ground_on", 1f); Knobs.Set("ring1_campfire_on", 1f); Ring1.OnForTest = 1;
            Layout.BeginWorld(); GameState.Reset(); Layers.Setup(); Sim.Reset(); Sledge.Reset();
            Random.InitState(1); GameState.SessionStart = Time.time; Time.timeScale = 1;
            foreach (var c in FindObjectsByType<Camera>(FindObjectsSortMode.None)) Destroy(c.gameObject);
            Root = new GameObject("Terraces").transform;
            BuildGround();
            Ground.Use(Y); GrandEngine.Raider4Bench.Raider4Rig.GroundY = p => Y(p.x, p.z);
            var sun = new GameObject("Sun").AddComponent<Light>(); sun.type = LightType.Directional; sun.intensity = 1.1f; sun.shadows = LightShadows.Soft; sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.4f, 0.42f, 0.46f);
            Ring1Mood.Make(sun, Root.GetComponentInChildren<Renderer>());
            Grid.Clear(); Deposit.All.Clear(); Heat.Points.Clear(); Stove.Stoves.Clear();
            new GameObject("Factory").AddComponent<Factory>();
            Fight.Make(); Fight.Quiet = true; Fight.On = true; Fight.Yaw = 0f; Fight.Pitch = Fight.RestPitch;
            var en = Engineer.Make(new Vector3(30f, 0.2f, 20f)); Engineer.I = en;
            Tech.Reset(); Quick.Reset(); Craft.Queue.Clear(); Craft.T = 0; Tutorial.Off(); Tutorial.Line = ""; Tutorial.HintNow = "";
            Telemetry.Begin(); Power.Reset();
            IsoCamera.BuildZoom = -1f;
            var cam = IsoCamera.Make(en.transform); cam.gameObject.tag = "MainCamera"; Cam = cam.GetComponent<Camera>();
            Bootstrap.PostFx(Cam);
            // no HUD: the game HUD needs EngineCore, which the bench does not make
            Builder.Make();
            BuildLedge(); BuildFactory(); BuildRamp(); BuildLine();
            // the sledge, hooked, behind the player
            Sledge.All.Add(new Sledge.Sled { pos = new Vector3(30f, 0f, 17.8f), hookedBy = en.id }); Sledge.Version++; SledgeView.Make(Root);
            Ready = true;
        }

        void OnDestroy()
        {
            if (I == this) I = null;
            Knobs.Set("ring1_ground_on", 0f); Knobs.Set("ring1_campfire_on", 0f); Ring1.OnForTest = -1; Ground.Clear(); Time.timeScale = 1f;
        }

        void BuildGround()
        {
            nx = Mathf.RoundToInt((ShelfW - 2f * X0) / Cell) + 1; nz = Mathf.RoundToInt((3f * ShelfD - 2f * Z0) / Cell) + 1; h = new float[nx, nz];
            var vs = new Vector3[nx * nz]; var uv = new Vector2[nx * nz]; var tri = new int[(nx - 1) * (nz - 1) * 6];
            for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++)
            {
                float x = X0 + i * Cell, z = Z0 + j * Cell, y = h[i, j] = Shape(x, z);
                vs[j * nx + i] = new Vector3(x, y, z); uv[j * nx + i] = new Vector2(x, z + y) * 0.25f;
            }
            int t = 0;
            for (int j = 0; j < nz - 1; j++) for (int i = 0; i < nx - 1; i++)
            {
                int a = j * nx + i; tri[t++] = a; tri[t++] = a + nx; tri[t++] = a + 1; tri[t++] = a + 1; tri[t++] = a + nx; tri[t++] = a + nx + 1;
            }
            var m = new Mesh { indexFormat = UnityEngine.Rendering.IndexFormat.UInt32, vertices = vs, uv = uv, triangles = tri }; m.RecalculateNormals(); m.RecalculateBounds();
            var g = new GameObject("Terrace ground"); g.transform.SetParent(Root, false); g.layer = 0;
            g.AddComponent<MeshFilter>().sharedMesh = m; g.AddComponent<MeshCollider>().sharedMesh = m;
            var tex = new Texture2D(2, 2) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Repeat };
            Color a0 = new(0.62f, 0.64f, 0.68f), b0 = new(0.52f, 0.54f, 0.58f); tex.SetPixels(new[] { a0, b0, b0, a0 }); tex.Apply();
            var mat = Mat(Color.white); mat.SetTexture("_BaseMap", tex); g.AddComponent<MeshRenderer>().sharedMaterial = mat;
        }

        static Material Mat(Color c) { var m = new Material(Shader.Find("Universal Render Pipeline/Lit")); m.SetColor("_BaseColor", c); return m; }
        Transform Box(string name, Vector3 at, Vector3 size, Color c, bool solid = true, Quaternion? rot = null)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube); g.name = name; g.transform.SetParent(Root, false);
            g.transform.SetPositionAndRotation(at, rot ?? Quaternion.identity); g.transform.localScale = size; g.GetComponent<Renderer>().sharedMaterial = Mat(c);
            if (!solid) Destroy(g.GetComponent<Collider>()); return g.transform;
        }

        // "climb later": a ledge half way up the cliff from shelf 1 to 2, a broken ladder under it (not usable: no colliders)
        void BuildLedge()
        {
            float x = 26f, zc = 2f * ShelfD; var grey = new Color(0.45f, 0.42f, 0.38f);
            Box("Ledge", new Vector3(x, Step + 2f - 0.15f, zc - 0.6f), new Vector3(3f, 0.3f, 1.2f), new Color(0.5f, 0.5f, 0.52f));
            Box("Ladder rail L", new Vector3(x - 0.3f, Step + 0.7f, zc - 0.25f), new Vector3(0.08f, 1.4f, 0.08f), grey, false);
            Box("Ladder rail R (snapped)", new Vector3(x + 0.3f, Step + 0.35f, zc - 0.25f), new Vector3(0.08f, 0.7f, 0.08f), grey, false);
            Box("Ladder rail R (fallen)", new Vector3(x + 0.9f, Step + 0.05f, zc - 1.2f), new Vector3(0.08f, 0.08f, 1.1f), grey, false, Quaternion.Euler(0f, 35f, 0f));
            foreach (float y in new[] { 0.25f, 0.55f }) Box("Rung", new Vector3(x, Step + y, zc - 0.25f), new Vector3(0.6f, 0.06f, 0.06f), grey, false);
            Box("Rung (hanging)", new Vector3(x - 0.15f, Step + 1.2f, zc - 0.25f), new Vector3(0.35f, 0.06f, 0.06f), grey, false, Quaternion.Euler(0f, 0f, -35f));
        }

        // a lit campfire, a drill on an ore patch, a belt and a chest on the middle shelf, with the real Make calls
        public BurnerDrill Drill; public Chest Box1, TopChest;
        void BuildFactory()
        {
            Fire = Campfire.Make(FireTile); Fire.SetFuelS(K("fire_fuel_s", 3600f));
            var o = new Vector2Int(30, 59);
            OrePatches.Clear(); var patch = new OrePatch(OreType.Iron, o.x, o.y, 4, 4, 400); for (int i = 0; i < patch.amt.Length; i++) patch.amt[i] = 400; OrePatches.All.Add(patch); OrePatchView.Make(Root); // ore under the drill (drills read ore patches)
            Drill = BurnerDrill.Make(o + new Vector2Int(1, 1), 1, false);
            for (int i = 0; i < 4; i++) BeltTile.Make(o + new Vector2Int(3 + i, 2), 1);
            Box1 = Chest.Make(o + new Vector2Int(7, 2));
        }

        // the belt ramp mock-up: plain belt tiles up the gentle ramp (each tile sits at its own ground height), a chest on top
        public Chest RampChest; public Vector2Int RampFoot, RampTop;
        void BuildRamp()
        {
            var g = Gentle; int x = Mathf.RoundToInt(g.center.x); RampFoot = new Vector2Int(x, Mathf.FloorToInt(g.yMin) - 2); RampTop = new Vector2Int(x, Mathf.CeilToInt(g.yMax) + 1);
            for (int z = RampFoot.y; z < RampTop.y; z++) BeltTile.Make(new Vector2Int(x, z), 0);
            RampChest = Chest.Make(RampTop);
        }

        // the hanging line mock-up: a pylon on shelf 0 and one on shelf 2, a sagging cable over the cliffs, a bucket at a fixed speed
        void BuildLine()
        {
            float x = K("line_x", 52f), tall = K("line_pylon_m", 8f); var c = new Color(0.32f, 0.3f, 0.28f);
            Vector3 a = new Vector3(x, 0f, 2f * ShelfD - 70f), b = new Vector3(x, 2f * Step, 2f * ShelfD + 12f);
            foreach (var p in new[] { a, b })
            {
                Box("Pylon", p + Vector3.up * tall * 0.5f, new Vector3(0.5f, tall, 0.5f), c);
                Box("Pylon arm", p + Vector3.up * (tall - 0.2f), new Vector3(2.2f, 0.25f, 0.25f), c);
            }
            pylonA = a + Vector3.up * (tall - 0.3f); pylonB = b + Vector3.up * (tall - 0.3f);
            var lr = new GameObject("Cable").AddComponent<LineRenderer>(); lr.transform.SetParent(Root, false);
            lr.positionCount = 33; lr.widthMultiplier = K("line_cable_w_m", 0.06f); lr.sharedMaterial = new Material(Shader.Find("Universal Render Pipeline/Unlit")); lr.sharedMaterial.SetColor("_BaseColor", new Color(0.1f, 0.1f, 0.1f));
            for (int i = 0; i < 33; i++) lr.SetPosition(i, Cable(i / 32f));
            Bucket = Box("Bucket", Cable(0f), new Vector3(0.9f, 0.7f, 0.9f), new Color(0.55f, 0.35f, 0.15f), false);
        }
        public Vector3 Cable(float t) => Vector3.Lerp(pylonA, pylonB, t) + Vector3.down * K("line_sag_m", 3f) * 4f * t * (1f - t);
        public float LineLength { get { float L = 0f; for (int i = 0; i < 64; i++) L += (Cable((i + 1) / 64f) - Cable(i / 64f)).magnitude; return L; } }

        void Update()
        {
            if (!Bucket) return; // the bucket shuttles at a fixed speed, end to end
            bucketT += Time.deltaTime * K("line_mps", 2f) / Mathf.Max(1f, LineLength);
            float t = Mathf.PingPong(bucketT, 1f); Bucket.position = Cable(t) + Vector3.down * 0.9f;
        }
    }
}
