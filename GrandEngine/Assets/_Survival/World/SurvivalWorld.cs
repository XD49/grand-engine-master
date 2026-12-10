using GE.Survival.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.World
{
    // The S0-WORLD scene root (Survival_World): a 2 km world from one seed, streamed in 64 m pieces around a third-person walker.
    // Keys: WASD + Shift + mouse (as S0-CORE), E fell the tree / break the rock in front, B break the ice in front, G dig,
    // F5 save, F9 load, N new world (forget every change). The save is loaded on entering Play and written on leaving it.
    // Everything it makes hangs under it; entering Play twice gives the same world.
    public sealed class SurvivalWorld : MonoBehaviour
    {
        [SerializeField] WorldSettings settings;
        public WorldSettings Settings => settings;
#if UNITY_EDITOR
        public void EditorSetSettings(WorldSettings s) => settings = s; // the scene maker only
#endif
        public WorldGen Gen { get; private set; }
        public WorldStreamer Stream { get; private set; }
        public Walker Player { get; private set; }
        public FollowCamera Camera { get; private set; }
        public WalkerInput Input { get; private set; }
        public bool Ready { get; private set; }
        public float StartMs { get; private set; }
        public int LastSaveBytes { get; private set; }
        public string LastMessage { get; private set; } = "";
        public bool LoadedSave { get; private set; }

        string builtKey; Transform worldRoot; float messageUntil;

        // ---- born-drifted snow (S0-SNOW-MERGE step 2): made once on a worker for the current settings, J cycles it ----
        // PACKED-BASE: born with a packed base (the default) -> born all loose (BORN-DRIFT, to compare) -> flat (as generated before)
        public enum BornMode { Packed, AllLoose, Flat }
        public BornMode Mode { get; private set; }
        public bool BornOn => Mode != BornMode.Flat;
        public BornSnowMap BornMap { get; private set; }
        public bool BornBusy => bornTask != null && !bornTask.IsCompleted;
        System.Threading.Tasks.Task<BornSnowMap> bornTask; string bornKey, bornTaskKey;
        readonly System.Collections.Generic.Dictionary<string, BornSnowMap> bornMade = new System.Collections.Generic.Dictionary<string, BornSnowMap>(); // both modes' maps, so J back is instant
        string BornKey() => $"{settings.generation.seed}|{JsonUtility.ToJson(settings.generation)}|{JsonUtility.ToJson(settings.shape)}|{JsonUtility.ToJson(settings.snow)}|{LakeKey()}|{JsonUtility.ToJson(settings.bornSnow)}|{(Mode == BornMode.AllLoose ? "all loose" : "packed")}";
        void StartBorn()
        {
            string key = BornKey(); if (key == bornKey || key == bornTaskKey) return;
            if (bornMade.TryGetValue(key, out var made)) { BornMap = made; bornKey = key; return; }
            var g = settings.generation; var gen = new WorldGen(g.seed, g, settings.shape, settings.snow, settings.things, settings.lake);
            var b = JsonUtility.FromJson<BornSnowSettings>(JsonUtility.ToJson(settings.bornSnow)); // own copy for the worker
            bornTaskKey = key; bool allLoose = Mode == BornMode.AllLoose;
            var bp = DriftParams.Default; bp.shelterMinDeg = settings.worldDrift.bornShelterMinDeg; // the born snow sees shelter as the world drift does
            bornTask = System.Threading.Tasks.Task.Run(() => gen.MakeBornSnow(b, bp, allLoose));
        }
        void PollBorn()
        {
            if (bornTask == null || !bornTask.IsCompleted) return;
            var t = bornTask; bornTask = null;
            if (t.IsFaulted) { Debug.LogError("SURV born snow failed: " + t.Exception); bornTaskKey = null; return; }
            if (bornTaskKey != BornKey()) { bornTaskKey = null; return; } // the settings moved on: StartBorn makes a new one
            BornMap = t.Result; bornKey = bornTaskKey; bornTaskKey = null;
            if (bornMade.Count > 4) bornMade.Clear(); bornMade[bornKey] = BornMap;
            var r = BornMap.Report;
            Debug.Log($"SURV born snow ready: {settings.bornSnow.size:0} m square + {settings.bornSnow.margin:0} m margin ({BornMap.N}x{BornMap.N} points), heights {BornMap.HeightsMs:0} ms, {r}");
            if (BornOn) Say("snow: " + ModeName());
        }
        public void SetBorn(bool on) => SetMode(on ? BornMode.Packed : BornMode.Flat);
        public void SetMode(BornMode m)
        {
            Mode = m;
            if (m != BornMode.Flat && BornKey() != bornKey) { BornMap = null; StartBorn(); } // the map for this mode is made on the worker
            Say("snow: " + ModeName() + (BornOn && BornMap == null ? " (still being made)" : ""));
        }
        public string ModeName() => Mode == BornMode.Packed ? "born drifted, packed base" : Mode == BornMode.AllLoose ? "born drifted, all loose" : "flat (as generated before)";

        void Awake()
        {
            if (!settings) { Debug.LogError("SurvivalWorld: no WorldSettings asset"); enabled = false; return; }
            var camGo = new GameObject("Camera"); camGo.transform.SetParent(transform, false); camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<UnityEngine.Camera>(); cam.farClipPlane = 1500f;
            Camera = camGo.AddComponent<FollowCamera>(); Camera.Settings = settings.camera;
            camGo.AddComponent<AudioListener>();
            var look = new GameObject("Look").AddComponent<SurvivalLook>(); look.transform.SetParent(transform, false);
            look.Settings = settings.look; look.Cam = cam; look.Sun = SurvivalLook.MakeSun(look.transform); look.Apply();

            var body = new GameObject("Player"); body.transform.SetParent(transform, false);
            body.AddComponent<CharacterController>();
            Player = body.AddComponent<Walker>(); Player.Settings = settings.walker; Player.ApplyBody();
            var shape = GameObject.CreatePrimitive(PrimitiveType.Capsule); shape.name = "Body";
            Destroy(shape.GetComponent<Collider>()); shape.transform.SetParent(body.transform, false);
            shape.transform.localPosition = new Vector3(0f, settings.walker.height * 0.5f, 0f);
            shape.transform.localScale = new Vector3(settings.walker.radius * 2f, settings.walker.height * 0.5f, settings.walker.radius * 2f);
            if (settings.bodyMaterial) shape.GetComponent<Renderer>().sharedMaterial = settings.bodyMaterial;
            Camera.Target = Player;
            Input = gameObject.AddComponent<WalkerInput>(); Input.Walker = Player; Input.Cam = Camera;
            Mode = settings.bornSnow.on ? BornMode.Packed : BornMode.Flat; StartBorn();
            Build(settings.save.loadOnStart);
        }

        string Key() => $"{settings.generation.seed}|{JsonUtility.ToJson(settings.generation)}|{JsonUtility.ToJson(settings.shape)}|{JsonUtility.ToJson(settings.snow)}|{JsonUtility.ToJson(settings.things)}|{LakeKey()}|{settings.stream.farCell}|{settings.stream.farDrop}|born {(BornOn && BornMap != null ? bornKey : "off")}";

        string LakeKey() { var l = settings.lake; return $"{l.halfLength}|{l.level}|{l.depth}|{l.iceMin}|{l.iceMax}|{l.snowOnIce}"; } // not the refreeze numbers

        // (re)grow the world from the settings; with `load`, put back the saved changes and the player
        public void Build(bool load)
        {
            Ready = false; var sw = System.Diagnostics.Stopwatch.StartNew();
            if (Stream) Stream.DropAll();
            if (worldRoot) Destroy(worldRoot.gameObject);
            worldRoot = new GameObject("World").transform; worldRoot.SetParent(transform, false);
            var g = settings.generation;
            Gen = new WorldGen(g.seed, g, settings.shape, settings.snow, settings.things, settings.lake);
            if (BornOn && BornMap != null && bornKey == BornKey()) Gen.Born = BornMap;
            MakeWorldDrift();
            Stream = worldRoot.gameObject.AddComponent<WorldStreamer>(); Stream.Init(Gen, settings);
            EdgeWalls();
            Player.Ground = Stream;
            Vector3 at = new Vector3(Gen.Start.x, 0f, Gen.Start.y); float yaw = 0f; LoadedSave = false;
            if (load && WorldSave.TryRead(SavePath, out var data))
            {
                if (data.Seed == g.seed && Mathf.Approximately(data.Cell, Gen.Cell) && Mathf.Approximately(data.PieceSize, Gen.PieceSize))
                { Stream.Restore(data); at = data.Player; yaw = data.Yaw; LoadedSave = true; }
                else Debug.LogWarning($"SURV world save is for seed {data.Seed} (cell {data.Cell}), the settings say seed {g.seed}: not loaded");
            }
            Stream.LoadNow(at, Mathf.Min(settings.stream.loadRadius, 72f));
            if (LoadedSave) Player.Teleport(at + Vector3.up * 0.05f, yaw); else Player.Place(at, yaw);
            Camera.ResetView(yaw);
            builtKey = Key(); Ready = true; StartMs = (float)sw.Elapsed.TotalMilliseconds;
            Debug.Log($"SURV world seed {g.seed}: {Gen.Pieces}x{Gen.Pieces} pieces of {Gen.PieceSize} m ({Gen.Size} m), start area {Stream.LoadedCount} pieces in {StartMs:0} ms, save {(LoadedSave ? "loaded" : "none")}");
        }

        public string SavePath => WorldSave.PathFor($"{settings.save.slot}_seed{settings.generation.seed}"); // one file per seed

        void EdgeWalls()
        {
            float h = -Gen.Min - 30f;
            Wall(new Vector3(-h, 100f, 0f), new Vector3(2f, 600f, 2f * h)); Wall(new Vector3(h, 100f, 0f), new Vector3(2f, 600f, 2f * h));
            Wall(new Vector3(0f, 100f, -h), new Vector3(2f * h, 600f, 2f)); Wall(new Vector3(0f, 100f, h), new Vector3(2f * h, 600f, 2f));
        }
        void Wall(Vector3 at, Vector3 size)
        {
            var w = new GameObject("Edge wall"); w.transform.SetParent(worldRoot, false); w.transform.position = at;
            w.AddComponent<BoxCollider>().size = size;
        }

        void Update()
        {
            if (!Ready) return;
            PollBorn(); StartBorn();
            if (Key() != builtKey) { Save(); Build(true); return; }
            Stream.Focus = Player.transform.position;
            TickWorldDrift();
            var kb = Keyboard.current; if (kb == null || !Input.enabled) return;
            if (kb.tKey.wasPressedThisFrame) NextTimeScale();
            if (kb.eKey.wasPressedThisFrame) Fell();
            if (kb.bKey.wasPressedThisFrame) BreakIce();
            if (kb.gKey.wasPressedThisFrame) Dig();
            if (kb.f5Key.wasPressedThisFrame) Save();
            if (kb.f9Key.wasPressedThisFrame) Build(true);
            if (kb.nKey.wasPressedThisFrame) NewWorld();
            if (kb.jKey.wasPressedThisFrame) SetMode((BornMode)(((int)Mode + 1) % 3));
        }

        // ---- WORLD-DRIFT: the slow coarse drift over the born square (T: time scale) ----
        public WorldDrift WorldDrift { get; private set; }
        public float TimeScale { get; private set; } = 1f;
        public float RefreshMs { get; private set; }    // this frame's redraw of loaded pieces, ms
        public float WorstRefreshMs;                    // the checks reset it
        public float WorstRowMs; public string WorstRowWhat = "";
        public int RefreshedPieces { get; private set; }
        BornSnowMap driftMap; int scaleIx; PieceView refreshing; int refreshRow, refreshVersion;
        readonly System.Diagnostics.Stopwatch refreshSw = new System.Diagnostics.Stopwatch();

        void MakeWorldDrift()
        {
            var map = Gen.Born;
            if (map == null || !settings.worldDrift.on) { WorldDrift = null; driftMap = null; Gen.Drift = null; return; }
            if (map != driftMap || WorldDrift == null) { WorldDrift = map.MakeWorldDrift(settings.worldDrift.cell); WorldDrift.Prepare(settings.bornSnow.WindToward()); driftMap = map; }
            Gen.Drift = WorldDrift.View; refreshing = null;
        }
        public void SetTimeScale(float s) { TimeScale = Mathf.Max(0f, s); }
        void NextTimeScale()
        {
            var t = settings.worldDrift.timeScales; if (t == null || t.Length == 0) return;
            scaleIx = (scaleIx + 1) % t.Length; SetTimeScale(t[scaleIx]); Say($"wind time x{TimeScale:0}");
        }
        void TickWorldDrift()
        {
            if (WorldDrift == null) return;
            var b = settings.bornSnow;
            var dp = DriftParams.Default; dp.windwardBoost = settings.worldDrift.windwardBoost; dp.shelterMinDeg = settings.worldDrift.shelterMinDeg; dp.shelterSmooth = settings.worldDrift.shelterSmooth; WorldDrift.SmoothView = settings.worldDrift.smoothView; WorldDrift.Calm = settings.worldDrift.calm; WorldDrift.CalmFlatDeg = settings.worldDrift.calmFlatDeg; WorldDrift.CalmSteepDeg = settings.worldDrift.calmSteepDeg; WorldDrift.CalmDownwind = settings.worldDrift.calmDownwind;
            WorldDrift.Tick(dp, settings.worldDrift, Time.deltaTime * TimeScale, Time.unscaledDeltaTime, b.WindToward(), b.windMs, 0f);
            if (Gen.Drift != WorldDrift.View) Gen.Drift = WorldDrift.View;
            RefreshPieces(settings.worldDrift.budgetMs);
        }
        // the loaded pieces follow the latest view, a row at a time, inside the budget
        public void RefreshPieces(float budgetMs)
        {
            var v = Gen.Drift; RefreshMs = 0f; if (v == null) return;
            refreshSw.Restart(); float step = settings.worldDrift.writeStep; double rowT0 = 0;
            while (refreshSw.Elapsed.TotalMilliseconds < budgetMs)
            {
                if (refreshing == null || !refreshing.Live)
                {
                    refreshing = null;
                    foreach (var p in Stream.Loaded) if (p.Live && p.Data.DriftVersion != v.Version) { refreshing = p; break; }
                    rowT0 = refreshSw.Elapsed.TotalMilliseconds;
                    if (refreshing == null) break;
                    refreshRow = 0; refreshVersion = v.Version;
                }
                var d = refreshing.Data; var g = d.Ground; int j = refreshRow++, i0 = int.MaxValue, i1 = -1;
                for (int i = 0; i < g.Nx; i++)
                {
                    if (g.HasWater(i, j)) continue;
                    float x = g.Origin.x + i * g.Cell, z = g.Origin.y + j * g.Cell; if (!v.Covers(x, z)) continue;
                    int n = g.Index(i, j);
                    if (g.RegenerateLoose(n, v.Loose(x, z, d.BaseLoose[n]), step)) { if (i < i0) i0 = i; i1 = i; }
                }
                double tm = refreshSw.Elapsed.TotalMilliseconds;
                if (i1 >= 0) g.MarkSnowChanged(i0, j, i1, j);
                double te = refreshSw.Elapsed.TotalMilliseconds;
                if (te - rowT0 > WorstRowMs) { WorstRowMs = (float)(te - rowT0); WorstRowWhat = $"row {(tm - rowT0):0.000} + mark {(te - tm):0.000} ms, {(i1 >= 0 ? i1 - i0 + 1 : 0)} points changed"; }
                rowT0 = te;
                if (refreshRow >= g.Nz) { d.DriftVersion = refreshVersion; refreshing = null; RefreshedPieces++; }
            }
            RefreshMs = (float)refreshSw.Elapsed.TotalMilliseconds; WorstRefreshMs = Mathf.Max(WorstRefreshMs, RefreshMs);
        }
        public string DriftLine()
        {
            var w = WorldDrift; if (w == null) return "world drift off";
            return $"T wind x{TimeScale:0}: {w.GameSeconds / 3600.0:0.0} game h in {w.Passes} passes, {w.FrameMs + RefreshMs:0.00} ms this frame";
        }

        Vector3 Forward() { var f = Quaternion.Euler(0f, Camera ? Camera.Yaw : Player.transform.eulerAngles.y, 0f) * Vector3.forward; return f; }

        // ---- the player's actions (the checks call them too) ----
        public bool Fell() => Fell(out _, out _);
        public bool Fell(out long id, out Vector3 at)
        {
            var p = Player.transform.position; at = default;
            if (!Stream.FindThing(p, Forward(), settings.things.reach, out id, out var go)) { Say("nothing to fell in reach"); return false; }
            at = go.transform.position;
            Stream.RemoveThing(id);
            var fall = go.AddComponent<Felled>(); fall.Seconds = settings.things.fallSeconds; fall.Away = (go.transform.position - p);
            Say(go.name == "Tree" ? "tree felled" : "rock broken");
            return true;
        }

        // open the ice in a disc in front: no ice and no snow there (you fall to the lake bed for now); it freezes back with time
        public int BreakIce()
        {
            var c = Player.transform.position + Forward() * 2f; float r = settings.lake.holeRadius; int n = 0;
            ForCells(c, r, (gx, gz, d, i, j) =>
            {
                if (!d.HasWater(i, j)) return;
                float ice = d.IceAt(i, j), snow = d.SnowAt(i, j);
                if (ice <= 0f && snow <= 0f) return;
                Stream.ChangeEdit(gx, gz, e => { e.Ice -= ice; e.Snow -= snow; return e; }); n++;
            });
            Say(n > 0 ? $"ice broken ({n} cells)" : "no ice here");
            return n;
        }

        // dig a small pit in front: clear the snow, take 0.3 m of ground
        public int Dig()
        {
            var c = Player.transform.position + Forward() * 1.5f; int n = 0;
            ForCells(c, 0.9f, (gx, gz, d, i, j) =>
            {
                if (d.HasWater(i, j)) return;
                float snow = d.SnowAt(i, j);
                Stream.ChangeEdit(gx, gz, e => { e.Snow -= snow; e.Ground -= 0.3f; return e; }); n++;
            });
            Say($"dug {n} cells");
            return n;
        }

        delegate void CellAction(int gx, int gz, GroundData d, int i, int j);
        void ForCells(Vector3 c, float r, CellAction act)
        {
            float cell = Gen.Cell; int rc = Mathf.CeilToInt(r / cell);
            if (!Stream.GlobalPoint(c.x, c.z, out int cx, out int cz)) return;
            for (int dz = -rc; dz <= rc; dz++) for (int dx = -rc; dx <= rc; dx++)
            {
                if ((dx * dx + dz * dz) * cell * cell > r * r) continue;
                int gx = cx + dx, gz = cz + dz;
                if (Stream.TryPoint(gx, gz, out var d, out int i, out int j)) act(gx, gz, d, i, j);
            }
        }

        public int Save()
        {
            if (!Ready) return 0;
            var data = Stream.Capture(Player.transform.position, Camera ? Camera.Yaw : 0f);
            LastSaveBytes = WorldSave.Write(SavePath, data);
            Say($"saved: {data.Edits.Count} cells, {data.Removed.Count} things, {LastSaveBytes} bytes");
            Debug.Log($"SURV world saved to {SavePath}: {data.Edits.Count} changed cells, {data.Removed.Count} removed things, {LastSaveBytes} bytes");
            return LastSaveBytes;
        }

        public void NewWorld()
        {
            Stream.ClearChanges();
            if (System.IO.File.Exists(SavePath)) System.IO.File.Delete(SavePath);
            Build(false); Say("new world");
        }

        void Say(string m) { LastMessage = m; messageUntil = Time.unscaledTime + 3f; }

        void OnGUI()
        {
            if (!Ready) return;
            var p = Player.transform.position;
            GUI.Label(new Rect(10, 10, 900, 22), $"E fell   B break ice   G dig   F5 save   F9 load   N new world   J snow: {ModeName()}{(BornOn && (BornMap == null || Gen.Born == null) ? " (making...)" : "")}      x {p.x:0} z {p.z:0} y {p.y:0.0}   pieces {Stream.LoadedCount}");
            if (Time.unscaledTime < messageUntil) GUI.Label(new Rect(10, 32, 600, 22), LastMessage);
            GUI.Label(new Rect(10, 54, 900, 22), DriftLine());
        }

        void OnDisable()
        {
            if (Ready && settings && settings.save.saveOnExit) Save();
            if (Stream) Stream.DropAll();
            Ready = false;
        }
    }

    // a felled tree tips over away from the player and is gone; a broken rock sinks and is gone
    public sealed class Felled : MonoBehaviour
    {
        public float Seconds = 1.2f; public Vector3 Away;
        float t; Vector3 axis; Quaternion start; Vector3 startPos;
        void Start()
        {
            foreach (var c in GetComponents<Collider>()) c.enabled = false;
            Away.y = 0f; if (Away.sqrMagnitude < 0.01f) Away = Vector3.forward;
            axis = Vector3.Cross(Vector3.up, Away.normalized); start = transform.rotation; startPos = transform.position;
        }
        void Update()
        {
            t += Time.deltaTime / Mathf.Max(0.05f, Seconds);
            if (name == "Tree") transform.rotation = Quaternion.AngleAxis(88f * t * t, axis) * start;
            else transform.position = startPos + Vector3.down * t * transform.localScale.y * 1.2f;
            if (t >= 1f) Destroy(gameObject);
        }
    }
}
