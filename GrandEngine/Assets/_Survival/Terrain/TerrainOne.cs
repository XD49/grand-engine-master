using GE.Survival.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Terrain
{
    // TERRAIN-1 step 1 scene root (Survival_Terrain1): grey ground from the seed. The generator fills one 0.5 m grid for the
    // patch; the ground is drawn and collided only in a ring around the player; the far land is drawn coarse from the same
    // rules out to farRadius. Everything made hangs under the World root (the moving zero point's stub: today it never moves;
    // a true position is World.position + local, and new code reads positions through it).
    //
    // Keys (judging view):
    //   F1  fog: far haze (default) / the game's fog / off        F2  high view (mouse turns it) / back to the walker
    //   F3  map picture on screen on / off (also saved to reports/playtest/2026-12-14_terrain1)   F4  fast walk x5 on / off
    //   F5  a new seed (a new land)    Home  back to the start
    //   Shape settings are live: change them in the TerrainSettings asset in Play and the land is made again.
    public sealed class TerrainOne : MonoBehaviour, IGroundHost, IWindowSave, IColdFloor
    {
        [SerializeField] TerrainSettings settings;
        [SerializeField] bool forceWindow;    // TERRAIN-1b hand scene: the window whatever the shared settings say
        [SerializeField] float bornSnowM;     // TERRAIN-1b hand scene: loose snow made with the land, m (0 = bare, step 1)
        [SerializeField] ValleySettings body; // the walker, camera, look and materials (shared with S0-CORE)
        public TerrainSettings Settings => settings;
#if UNITY_EDITOR
        public void EditorSet(TerrainSettings t, ValleySettings v) { settings = t; body = v; }
        public void EditorSet1b(bool window, float snowM) { forceWindow = window; bornSnowM = snowM; } // the TERRAIN-1b hand scene
#endif
        public TerrainGen Gen { get; private set; }
        public int WaterBodies { get; private set; }
        public ThinIce Ice { get; private set; }
        public GroundData Ground { get; private set; }
        public GroundWindow Window { get; private set; }   // TERRAIN-1b (settings.streamWindow): null = the one patch
        // where the player really is (metres from the land's start): ONE-WORLD-1 1b, the scene's own position (kept for the save)
        public Vector3 WorldPos(Vector3 local) => local;
        public GroundChunks Chunks { get; private set; }
        public FarLand Far { get; private set; }
        public Walker Player { get; private set; }
        public FollowCamera Camera { get; private set; }
        /// <summary>ONE-1: set before the scene loads (null = this scene builds its own camera, walker and keys, as before). It builds them on the given object and returns them</summary>
        public static System.Func<GameObject, (FollowCamera cam, Walker player)> PlayerMaker;
        public Transform World => worldRoot;
        public int Seed { get; private set; }
        /// <summary>asked as every land begins, before anything reads the seed (the kept land, its key, the map, a save): the seed to make in its place, so no land is made only to be thrown away. Nobody asking = the seed as it is</summary>
        public static System.Func<TerrainOne, int> SeedAsk;
        public float GenerateMs { get; private set; }
        public float RingMs { get; private set; }
        public bool Ready { get; private set; }
        // where the land started (0, 0)
        // CAP-A: on the river net, the start's ground (the land's start is world (0, 0)); the hand-built valley keeps the settings'
        public Vector3 ZeroSite => Gen != null && Gen.CrashAt.HasValue ? new Vector3(Gen.CrashAt.Value.x, 0f, Gen.CrashAt.Value.y) : StartSite; // LAND-12K-1: the crash's own place when its maker names one
        public float ColdFloorY { get; private set; } = float.NaN;
        public Vector3 StartPoint => new Vector3(0f, Ground != null ? Ground.SurfaceHeight(0f, 0f) : 0f, 0f);
        public int FogMode { get; private set; }   // 0 far haze, 1 the game's fog, 2 off
        public bool HighView { get; private set; }
        public bool Fast { get; private set; }
        public int Builds { get; private set; }

        Transform worldRoot; SurvivalLook look; LookSettings judge, judgeClear; WalkerSettings walk, walkFast; string builtKey; float keyChangedAt = -1f; string pendingKey;

        void Awake()
        {
            if (!settings || !body) { Debug.LogError("TerrainOne: settings missing"); enabled = false; return; }
            settings = settings.ForSwitches(); // FOREST-GEO-1: the switch file alone turns the 12 km land and its forest on
            GE.Survival.Core.SizeLook.Set(settings.sizeC, settings.sizeCWood, settings.sizeCTall, settings.sizeCRock); // SIZE-C
            // ONE-1: the one player (PlayerRig) builds the camera, the walker and the keys in place of this scene's own
            var made = PlayerMaker != null ? PlayerMaker(gameObject) : default; bool onePlayer = made.cam && made.player;
            UnityEngine.Camera cam;
            if (onePlayer) { Camera = made.cam; cam = Camera.GetComponent<UnityEngine.Camera>(); }
            else
            {
                var camGo = new GameObject("Camera"); camGo.transform.SetParent(transform, false); camGo.tag = "MainCamera";
                cam = camGo.AddComponent<UnityEngine.Camera>();
                Camera = camGo.AddComponent<FollowCamera>(); Camera.Settings = body.camera;
                camGo.AddComponent<AudioListener>();
            }
            look = new GameObject("Look").AddComponent<SurvivalLook>(); look.transform.SetParent(transform, false);
            judge = JudgeLook(false); judgeClear = JudgeLook(true);
            look.Settings = judge; look.Cam = cam; look.Sun = SurvivalLook.MakeSun(look.transform); look.Apply();

            walk = JsonUtility.FromJson<WalkerSettings>(JsonUtility.ToJson(body.walker));
            walkFast = JsonUtility.FromJson<WalkerSettings>(JsonUtility.ToJson(body.walker)); walkFast.walkSpeed *= 5f; walkFast.sprintSpeed *= 5f;
            if (onePlayer) { Player = made.player; walk = Player.Settings; }
            else
            {
                var go = new GameObject("Player"); go.transform.SetParent(transform, false);
                go.AddComponent<CharacterController>();
                Player = go.AddComponent<Walker>(); Player.Settings = walk; Player.ApplyBody();
                var shape = GameObject.CreatePrimitive(PrimitiveType.Capsule); shape.name = "Body";
                Destroy(shape.GetComponent<Collider>()); shape.transform.SetParent(go.transform, false);
                shape.transform.localPosition = new Vector3(0f, walk.height * 0.5f, 0f);
                shape.transform.localScale = new Vector3(walk.radius * 2f, walk.height * 0.5f, walk.radius * 2f);
                if (body.bodyMaterial) shape.GetComponent<Renderer>().sharedMaterial = body.bodyMaterial;
                Camera.Target = Player;
                var input = gameObject.AddComponent<WalkerInput>(); input.Walker = Player; input.Cam = Camera;
                Players.Add(Players.LocalId, Player, new PlayerView { Cam = Camera, Keys = input });
            }

            Seed = settings.newSeedEachPlay ? Random.Range(1, 1000000) : settings.seed;
            ViewOptions.Reset(); SetFogStep(settings.startSiteOn ? settings.fogStepAtStart : 0); // PULL-1: Night1's fog by default where the settings say
            Trees = new GameObject("Ruler trees").AddComponent<TerrainTrees>(); Trees.transform.SetParent(transform, false); Trees.Bind(this);
            Rebuild(true, settings.keepLandOnRestart, settings.keepNetOnDisk);
            SetFog(0);
        }

        // the live key: the seed and every shape number and curve key (a change makes the land again)
        string Key() => Seed + "|" + WorldScale.ToString("0.00") + "/" + KeepFloorM.ToString("0") + "|" + JsonUtility.ToJson(settings.shape);
        // TERRAIN-GARBAGE-1: Update asked Key() every frame: the whole shape written out as text, 20 KB of garbage a frame, to notice a live
        // change of the shape. Now the seed and the scale are looked at every frame as before (they cost nothing) and the text is written four
        // times a second: a live change of a curve is seen up to 0.25 s later. Every Rebuild forgets the kept text (liveKey = null), so the first
        // build, a new world, a load and F6 are read in the very next frame, as before
        string liveKey; float liveKeyNext, liveScale, liveFloor; int liveSeed; const float LiveKeyEveryS = 0.25f;
        string LiveKey()
        {
            float now = Time.unscaledTime, sc = WorldScale, fl = KeepFloorM;
            if (liveKey == null || now >= liveKeyNext || Seed != liveSeed || sc != liveScale || fl != liveFloor) { liveKey = Key(); liveKeyNext = now + LiveKeyEveryS; liveSeed = Seed; liveScale = sc; liveFloor = fl; }
            return liveKey;
        }
        // SCALE-1 (director 12-14): F6 world scale x1 / x0.75 / x0.5 (horizontal only, heights kept), F8 fog distance (the weather's,
        // 120, 250, 500 m), F9 falling snow (the weather's, light = 30 %, off); the ruler trees (Night1's spacing at the start) never scale
        // SCALE-2 (director 12-14: "I like the 0.5 scale horizontal"): x0.5 is the default; one more step keeps the home floor
        // (KeepFloorM round the start at x1, only the land beyond shrinks)
        // director 12-14 later, walking with Night1's snow: "with the new speed.. I think I like 0.75 more": x0.75 the default; the
        // home-floor step left out of F6 (TerrainGen.KeepFloorM stays for a later pick)
        public static readonly float[] Scales = { 0.75f, 1f, 0.5f }; public static readonly float[] ScaleKeepFloorM = { 0f, 0f, 0f };
        // START-1: the first fog step is Night1's (clear to 4 m, full at 38 m: NightSettings.fog), the default
        public static readonly float[] FogSteps = { 38f, 120f, 250f, 500f, 0f }, FlakeSteps = { 1f, 0.3f, 0f };
        public float WorldScale => Land12kOn ? 1f : Scales[scaleStep]; // LAND-12K-1: only the old wedge land reads this; the river net land is always 1:1
        public bool Land12kOn => settings && settings.shape.valley.land12k && settings.shape.valley.fromNet;
        public float KeepFloorM => Land12kOn ? 0f : ScaleKeepFloorM[scaleStep];
        int scaleStep;
        public string ScaleName => $"x{WorldScale:0.##}{(KeepFloorM > 0f ? $", home floor kept ({KeepFloorM:0} m)" : "")}";
        public TerrainTrees Trees { get; private set; }
        public DeadForestView ForestView { get; private set; } // LAND-12K-1 stage 3; null without a forest
        int fogStep, flakeStep;
        public void SetScaleStep(int k) { scaleStep = ((k % Scales.Length) + Scales.Length) % Scales.Length; Rebuild(true); }
        // FOG-DAY 2 (director 12-17): with the two-part day fog on (Camp/DayFog draws it), F8 swaps it with Night1's 4-38 m only
        bool DayFog => settings != null && settings.dayFogOn;
        public bool DayFogSet => DayFog && FogMode != 2; // F1 "no fog" (2) still clears it
        public int FogStepNow => fogStep;
        // PULL-1: where a fresh land puts the walker (the world's middle unless a site is set)
        public Vector3 StartSite { get { if (!settings || !settings.startSiteOn) return Vector3.zero; var p = settings.StartPlaceM(Seed); return new Vector3(p.x, 0f, p.y); } }
        public void SetFogStep(int k)
        {
            if (DayFog) { fogStep = k % 2; ApplyDayFog(); return; }
            fogStep = k % FogSteps.Length; ViewOptions.FogEndM = FogSteps[fogStep]; ViewOptions.FogStartM = fogStep == 0 ? 4f : -1f;
        }
        void ApplyDayFog() { ViewOptions.FogEndM = fogStep == 0 ? Mathf.Max(settings.fogKneeM + 1f, settings.tailFarM) : settings.stepFogM.y; ViewOptions.FogStartM = fogStep == 0 ? settings.fogKneeM : settings.stepFogM.x; }
        public void SetFlakeStep(int k) { flakeStep = k % FlakeSteps.Length; ViewOptions.FlakeMul = FlakeSteps[flakeStep]; }
        static string Curve(AnimationCurve c)
        {
            if (c == null) return "-"; var sb = new System.Text.StringBuilder();
            foreach (var k in c.keys) sb.Append(k.time.ToString("0.###")).Append(',').Append(k.value.ToString("0.###")).Append(',').Append(k.inTangent.ToString("0.##")).Append(',').Append(k.outTangent.ToString("0.##")).Append(';');
            return sb.ToString();
        }

        // make the land from the seed and shape; `toStart` puts the walker at the start, else it keeps its place (live shaping)
        public void Rebuild(bool toStart) => Rebuild(toStart, false);
        // LAND-KEEP-1: everything the kept parts are made from
        string KeepKey() => Key() + "|" + bornSnowM + "|" + ValleyMap.SpruceIslands + ValleyMap.NoHangCut + ValleyMap.NoCrossCut + FarLand.FarSnow + "|" + JsonUtility.ToJson(settings) + "|" + JsonUtility.ToJson(judge) + "|" + LandStamps.KeyNow() + LandGeo.KeyNow(); // the last part: what the landmarks' stamps depend on (CRASH-REBUILD-1)
        // keepLand: a scene's first land only (Awake): the keys that make the land again (End, F6, Home) and live shaping make it as before
        void Rebuild(bool toStart, bool keepLand, bool keepNet = false)
        {
            if (SeedAsk != null) Seed = SeedAsk(this);
            keepLand &= settings.shape.form == LandShape.Valley; bool have = keepLand && LandKeep.Open(KeepKey());
            Ready = false;
            var keep = Player.transform.position;
            if (worldRoot) Destroy(worldRoot.gameObject);
            worldRoot = new GameObject("World").transform; worldRoot.SetParent(transform, false);
            float t0 = Time.realtimeSinceStartup;
            NetKeep.On = keepNet && settings.shape.valley.land12k && !have; // cut 2: a start's own land may take its river net from the disk, the 12 km land only (Lead 29 Dec): today's land makes its net at every start, as before
            Gen = new TerrainGen(Seed, settings.shape, have ? LandKeep.Valley : null) { BornSnowM = settings.bornSnowM > 0f ? settings.bornSnowM : bornSnowM, BornPackedM = settings.bornSnowM > 0f ? settings.bornPackedM : 0f, Scale = WorldScale, KeepFloorM = KeepFloorM };
            NetKeep.On = false; settings.WithForest(Gen); if (Gen.Valley?.Forest != null) { if (!ForestView) { ForestView = new GameObject("Dead forest").AddComponent<DeadForestView>(); ForestView.transform.SetParent(transform, false); ForestView.Bind(this); } if (Gen.Valley.Geo != null) Debug.Log(Gen.Valley.Geo.Summary()); Debug.Log(Gen.Valley.Forest.Summary()); DeadForest.Tell(); }
            LandStamps.Fill(Gen, StartSite); // CRASH-REBUILD-1 (Coder 3, the Lead's grant 12-28): the landmarks' stamps go into the land before anything is made from it
            // LAND-12K-1 cut 1: the water's sheets are counted on other threads while the ground is made (they read the valley's numbers alone, never the stamps)
            WaterOnTheWay = !have && Gen.Valley != null && Application.isPlaying && !WaterAtOnce ? WaterSurfaces.Later(Gen.Valley, new Vector2(toStart ? StartSite.x : keep.x, toStart ? StartSite.z : keep.z)) : null;
            if (Trees) Trees.Clear();
            Window?.Dispose();
            if (settings.streamWindow || forceWindow)
            {
                int page = Mathf.RoundToInt(settings.chunkSize / settings.cellSize);
                // FOREST-GEO-1: a start by the land's own rule lies far from the middle: its window is made there once, not made at the middle and moved
                float pm = page * settings.cellSize; bool there = !have && toStart && Gen.Valley?.Geo != null; int ai = there ? Mathf.RoundToInt(StartSite.x / pm) * page : 0, aj = there ? Mathf.RoundToInt(StartSite.z / pm) * page : 0;
                Window = new GroundWindow(Gen, page, Mathf.Max(8, settings.windowChunks), settings.cellSize, have ? LandKeep.Ground : null, ai, aj); Ground = Window.Data;
            }
            else { Window = null; Ground = have ? LandKeep.Ground.Into(new GroundData(LandKeep.Ground.Origin, LandKeep.Ground.N, LandKeep.Ground.N, LandKeep.Ground.Cell)) : Gen.Fill(Vector2.zero, settings.patchSize, settings.cellSize); }
            SnowSoot.Begin(Ground); // SOOT-1: clean snow on a new land
            // PULL-1: a start away from the middle: the window is moved round it before anything stands on it (whole pages)
            if (!have && Window != null && toStart && StartSite != Vector3.zero && Window.Shifts == 0)
            {
                float pm = Window.Page * settings.cellSize; int si = Mathf.RoundToInt(StartSite.x / pm), sj = Mathf.RoundToInt(StartSite.z / pm);
                if (si != 0 || sj != 0) Window.Shift(si * Window.Page, sj * Window.Page);
            }
            if (keepLand && !have) { LandKeep.Valley = Gen.Valley; LandKeep.Ground = Window != null ? Window.CopyBase() : LandKeep.GroundCopy.Of(Ground); }
            GenerateMs = (Time.realtimeSinceStartup - t0) * 1000f;

            var at = toStart ? StartSite : keep; at.y = Ground.SurfaceHeight(at.x, at.z);
            t0 = Time.realtimeSinceStartup;
            Chunks = new GameObject("Ground").AddComponent<GroundChunks>(); Chunks.transform.SetParent(worldRoot, false);
            Chunks.RingNear = settings.drawRadius; Chunks.RingFar = settings.dropRadius; Chunks.Focus = at; Chunks.MaxRebuildsPerFrame = 4;
            Chunks.Build(Ground, settings.chunkSize, judge, body.groundMaterial);
            RingMs = (Time.realtimeSinceStartup - t0) * 1000f;
            Far = new GameObject("Far land").AddComponent<FarLand>(); Far.transform.SetParent(worldRoot, false);
            Far.Build(Gen, settings.patchSize, settings.farRadius, judge, body.groundMaterial, Chunks, have ? LandKeep.Far : null, keepLand && !have);
            GE.Survival.Core.ViewOptions.FarClipMinM = Gen.Valley != null ? settings.farRadius + 10f : 0f; // BIOME-1: the walls read through the haze
            var sk = new GameObject("Ring skirts").AddComponent<Skirts>(); sk.transform.SetParent(worldRoot, false); sk.Build(Chunks, judge, body.groundMaterial);
            if (Window == null) EdgeWalls();
            keepWater = keepLand && !have;
            if (WaterOnTheWay != null) HangWater(int.MaxValue);
            else
            {
                WaterBodies = have ? WaterSurfaces.Put(LandKeep.Water, worldRoot) : Gen.Valley != null ? WaterSurfaces.Build(Gen.Valley, worldRoot) : 0;
                if (keepWater) LandKeep.Water = WaterSurfaces.Sheets(worldRoot);
            }
            Player.Ground = Ground;
            Ice = Gen.Valley != null ? ThinIce.Make(worldRoot, Player, Ground) : null; // ICE-CRACK-1
            float axisYaw = Mathf.Atan2(Gen.Axis.x, Gen.Axis.y) * Mathf.Rad2Deg; // look up the valley
            Player.Place(at, toStart ? axisYaw : Player.transform.eulerAngles.y);
            if (toStart) Camera.ResetView(axisYaw);
            ColdFloorY = Gen.Valley != null && settings.shape.valley.fromNet ? Gen.Height(ZeroSite.x, ZeroSite.z) : float.NaN; // PULL-1: the cold floor at the start (the camp feels as before)
            builtKey = Key(); liveKey = null; pendingKey = null; Builds++; Ready = true;
            if (Gen.Valley != null) Debug.Log("BIOME " + Gen.Valley.Describe());
            Debug.Log($"TERRAIN seed {Seed}: {Ground.Nx}x{Ground.Nz} points ({settings.patchSize:0} m at {settings.cellSize} m) generated in {GenerateMs:0} ms; " +
                      $"ring {Chunks.Shown} of {Chunks.ChunksX * Chunks.ChunksZ} chunks drawn in {RingMs:0} ms; far land {Far.Tiles} tiles in {Far.BuildMs:0} ms; the land is {(keepLand ? LandKeep.LastSaid : "made, not kept")}{(have ? "" : "; its river net " + NetKeep.LastSaid)}");
        }

        // LAND-12K-1 cut 1: the sheets hang as they come, the nearest first; the ones not ready when the land is come in the frames after
        public static bool WaterAtOnce = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-waterAtOnce") >= 0; // the old way, for comparison
        public WaterSurfaces.WaterLater WaterOnTheWay { get; private set; } bool keepWater;
        void HangWater(int most)
        {
            if (WaterOnTheWay == null) return; bool all = WaterOnTheWay.Put(worldRoot, most); WaterBodies = WaterOnTheWay.Made; if (!all) return;
            if (keepWater && LandKeep.Valley == Gen.Valley) LandKeep.Water = WaterOnTheWay.Sheets(); // a restart before this finds a part missing and makes the land again
            WaterOnTheWay = null;
        }

        void EdgeWalls()
        {
            float h = settings.patchSize * 0.5f - 2f, top = 2000f;
            Wall(new Vector3(-h, 0f, 0f), new Vector3(1f, top, 2f * h)); Wall(new Vector3(h, 0f, 0f), new Vector3(1f, top, 2f * h));
            Wall(new Vector3(0f, 0f, -h), new Vector3(2f * h, top, 1f)); Wall(new Vector3(0f, 0f, h), new Vector3(2f * h, top, 1f));
        }
        void Wall(Vector3 at, Vector3 size)
        {
            var w = new GameObject("Edge wall"); w.transform.SetParent(worldRoot, false); w.transform.localPosition = at;
            w.AddComponent<BoxCollider>().size = size;
        }

        void Update()
        {
            if (!Ready) return;
            HangWater(1);
            if (DayFog) ApplyDayFog(); // live
            var kb = Keyboard.current;
            if (kb != null && GE.Survival.Core.ViewOptions.DebugOk(kb)) // KEYS-2: Alt in play; fast is Alt+F10 there (Alt+F4 closes the window)
            {
                if (kb.f1Key.wasPressedThisFrame) SetFog((FogMode + 1) % 3);
                if (kb.f2Key.wasPressedThisFrame) SetHighView(!HighView);
                if (kb.f3Key.wasPressedThisFrame) SetMapShown(!MapShown);
                if ((GE.Survival.Core.ViewOptions.DebugKeysNeedAlt ? kb.f10Key : kb.f4Key).wasPressedThisFrame) SetFast(!Fast);
                HoldKeys(kb);
                if (kb.f8Key.wasPressedThisFrame) SetFogStep(fogStep + 1);
                if (kb.f9Key.wasPressedThisFrame && GE.Survival.Core.OldHud.Tests) SetFlakeStep(flakeStep + 1);
            }
            // live shaping: wait for the numbers to settle (dragging a curve), then make the land again where the walker stands
            var k = LiveKey();
            if (k != builtKey)
            {
                if (k != pendingKey) { pendingKey = k; keyChangedAt = Time.unscaledTime; }
                else if (Time.unscaledTime - keyChangedAt > 0.4f) Rebuild(false);
            }
            Chunks.Focus = Player.transform.position;
            if (Window != null) Ground.PlayTime += Time.deltaTime;
            // ONE-WORLD-1 1b (director 12-14: "cap the world at 5km"): a plain hard stop at EdgeM from the start until the edge has a
            // design; the walker is pushed back onto the circle (a controller move: no teleport, its fall kept)
            if (Window != null) KeepInside();
            // TERRAIN-1b: the window follows the player (ONE-WORLD-1 1b: nothing in the world moves)
            if (Window != null && Window.Follow(Player.transform.position)) Moved();
        }

        public event System.Action WindowMoved;

        public const float EdgeM = 5000f;
        public int EdgeStops { get; private set; }
        // LAND-12K-1: the 12 km land is round about its own middle, not about home. Off: home and EdgeM, as before
        public Vector2 LandMiddle => Land12kOn && Gen != null && Gen.Valley != null ? new Vector2(0.5f * Land12k.WorldM, 0.5f * Land12k.WorldM) - Gen.Valley.SpawnM : Vector2.zero;
        public float LandEdgeM => Land12kOn ? Land12k.EdgeM : EdgeM;
        public bool InsideEdge(Vector3 p) { var m = LandMiddle; float ex = p.x - m.x, ez = p.z - m.y, e = LandEdgeM; return ex * ex + ez * ez <= e * e; }
        void KeepInside()
        {
            var mid = LandMiddle; var p = Player.transform.position; float ex = p.x - mid.x, ez = p.z - mid.y, r = Mathf.Sqrt(ex * ex + ez * ez), edge = LandEdgeM; if (r <= edge) return;
            float k = edge / r - 1f; var c = Player.Controller;
            if (c && c.enabled) c.Move(new Vector3(ex * k, 0f, ez * k)); else Player.transform.position = new Vector3(p.x + ex * k, p.y, p.z + ez * k);
            EdgeStops++;
        }

        // HOLD-1 (director 12-14: a slip on F5/F6 froze the game and put him back at the start with his path gone): the keys that make
        // the land again act only after a 1 s hold, with a line while held and one after
        public const float HoldS = 1f;
        UnityEngine.InputSystem.Key holding = UnityEngine.InputSystem.Key.None; float heldFor; string doneLine; float doneUntil;
        public string HoldLine { get; private set; }
        public void HoldKeys(Keyboard kb)
        {
            UnityEngine.InputSystem.Key k = UnityEngine.InputSystem.Key.None; string what = null;
            bool homeRebuilds = Window != null && Window.Shifts > 0;
            // BIOME-1: hold End = a new land everywhere (OneRig keeps F5 for saving); F5 still does it where saving is not on F5
            if (kb.endKey.isPressed || (kb.f5Key.isPressed && !SaveKeysTaken)) { k = UnityEngine.InputSystem.Key.F5; what = "a new land"; }
            else if (kb.f6Key.isPressed) { k = UnityEngine.InputSystem.Key.F6; what = $"land width {NextScaleName}"; }
            else if (kb.homeKey.isPressed) { k = UnityEngine.InputSystem.Key.Home; what = homeRebuilds ? "back to the start (the land is made again, paths and digging go)" : "back to the start"; }
            if (k != holding) { holding = k; heldFor = 0f; }
            if (k == UnityEngine.InputSystem.Key.None) { HoldLine = null; return; }
            if (k == UnityEngine.InputSystem.Key.Home && !homeRebuilds) { if (kb.homeKey.wasPressedThisFrame) { var s = new Vector3(0f, Ground.SurfaceHeight(0f, 0f), 0f); Chunks.Focus = s; Chunks.UpdateRing(true); Player.Place(s, 0f); } HoldLine = null; return; }
            if (heldFor < 0f) return;
            heldFor += Time.unscaledDeltaTime;
            HoldLine = $"hold {k}: {what} ... {Mathf.Max(0f, HoldS - heldFor):0.0} s";
            if (heldFor < HoldS) return;
            heldFor = -1f; HoldLine = null;
            if (k == UnityEngine.InputSystem.Key.F5) NewSeed(Random.Range(1, 1000000)); else if (k == UnityEngine.InputSystem.Key.F6) SetScaleStep(scaleStep + 1); else Rebuild(true);
            doneLine = k == UnityEngine.InputSystem.Key.F6 ? $"land rebuilt at width {ScaleName}, back at the start" : "land rebuilt, back at the start"; doneUntil = Time.unscaledTime + 4f;
        }
        string NextScaleName { get { int k = (scaleStep + 1) % Scales.Length; return $"x{Scales[k]:0.##}{(ScaleKeepFloorM[k] > 0f ? ", home floor kept" : "")}"; } }

        // ---- TERRAIN-1b step 4: the save on the world's anchor (IWindowSave) ----
        public bool Windowed => Window != null;
        public bool SaveKeysTaken { get; set; }
        public Vector3 LocalPos(Vector3 world) => world;
        const int WindowSaveVersion = 1;
        public int WriteWindow(System.IO.BinaryWriter w)
        {
            w.Write(WindowSaveVersion); w.Write(Seed); w.Write(Key()); w.Write(Window.Page); w.Write(Window.Pages); w.Write(settings.cellSize);
            return Window.WriteTo(w);
        }
        public bool ReadWindow(System.IO.BinaryReader r, out string why)
        {
            why = "";
            if (Window == null) { why = "the ground here is not a window"; return false; }
            if (r.ReadInt32() != WindowSaveVersion) { why = "not a window save of this version"; return false; }
            int seed = r.ReadInt32(); string key = r.ReadString(); int page = r.ReadInt32(), pages = r.ReadInt32(); float cell = r.ReadSingle();
            if (seed != Seed || key != Key()) { why = "the save is for another land (seed or shape changed)"; return false; }
            if (page != Window.Page || pages != Window.Pages || cell != settings.cellSize) { why = "the window's size changed"; return false; }
            var (oi, oj, t, kept) = GroundWindow.ReadFrom(r);
            Window.Jump(oi, oj, kept); Ground.PlayTime = t;
            Moved();
            return true;
        }
        // gate probe: the rigs' part of the last shift (WindowMoved), ms; the sync part is 0 since ONE-WORLD-1 1b (nothing moves)
        public float LastShiftWorldMs { get; private set; }
        public float LastShiftSyncMs { get; private set; }
        void Moved()
        {
            float t0 = Time.realtimeSinceStartup;
            Chunks.Focus = Player.transform.position;
            WindowMoved?.Invoke();
            LastShiftWorldMs = (Time.realtimeSinceStartup - t0) * 1000f;
        }

        public void NewSeed(int seed) { Seed = seed; Rebuild(true); }
        public string SaveMap() => TerrainMap.Save(Gen, settings.patchSize * 2f, 1024, settings.patchSize, TerrainMap.DefaultPath(Seed));

        // F3: the map picture on screen (made and saved when shown; made again if the land changed meanwhile)
        public bool MapShown { get; private set; }
        Texture2D mapTex; string mapKey; float MapMetres => settings.patchSize * 2f;
        public void SetMapShown(bool on)
        {
            MapShown = on;
            if (!on) return;
            if (mapTex != null && mapKey == builtKey) return;
            if (mapTex != null) Destroy(mapTex);
            mapTex = TerrainMap.Save(Gen, MapMetres, 1024, settings.patchSize, Gen.Valley != null ? TerrainMap.ValleyPath(Seed) : TerrainMap.DefaultPath(Seed), true); mapKey = builtKey;
        }
        void OnDestroy() { Shader.SetGlobalVector(idRock, Vector4.zero); if (mapTex != null) Destroy(mapTex); Window?.Dispose(); GE.Survival.Core.ViewOptions.FarClipMinM = 0f; }

        void DrawMap()
        {
            if (!MapShown || mapTex == null) return;
            if (mapKey != builtKey) { SetMapShown(true); if (mapTex == null) return; }
            float size = Mathf.Round(Screen.height * 0.25f), x0 = Screen.width - size - 10f, y0 = 10f;
            GUI.DrawTexture(new Rect(x0, y0, size, size), mapTex, ScaleMode.StretchToFill, false);
            // the walker: a dot and a short line the way the camera faces (north up)
            var p = WorldPos(Player.transform.position); float half = MapMetres * 0.5f;
            float u = (p.x + half) / MapMetres, v = (p.z + half) / MapMetres;
            var at = new Vector2(x0 + u * size, y0 + (1f - v) * size);
            float yaw = Camera.Yaw * Mathf.Deg2Rad; var dir = new Vector2(Mathf.Sin(yaw), -Mathf.Cos(yaw));
            var was = GUI.color; GUI.color = new Color(0.1f, 0.9f, 1f);
            for (int k = 0; k <= 8; k++) { var q = at + dir * k * 2f; GUI.DrawTexture(new Rect(q.x - 1.5f, q.y - 1.5f, 3f, 3f), Texture2D.whiteTexture); }
            GUI.DrawTexture(new Rect(at.x - 4f, at.y - 4f, 8f, 8f), Texture2D.whiteTexture);
            GUI.color = was;
            // a small legend under it: the landform tints
            float ly = y0 + size + 2f, lx = x0;
            void Key(Color c, string t) { var w0 = GUI.color; GUI.color = c; GUI.DrawTexture(new Rect(lx, ly + 5f, 10f, 10f), Texture2D.whiteTexture); GUI.color = w0; GUI.Label(new Rect(lx + 13f, ly, 90f, 20f), t); lx += 13f + GUI.skin.label.CalcSize(new GUIContent(t)).x + 8f; }
            if (Gen.Valley != null) { for (int b = 0; b < 8; b++) { Key(TerrainMap.SubTints[b], TerrainMap.SubNames[b]); if (b == 3) { lx = x0; ly += 16f; } } ly += 2f; }
            else { Key(TerrainMap.Basin, "home basin"); Key(TerrainMap.Foot, "foot"); Key(TerrainMap.Cliff, "cliff"); Key(TerrainMap.Wide, "valley"); Key(TerrainMap.Pass, "pass"); }
            GUI.Label(new Rect(x0, ly + 18f, size + 40f, 20f), $"seed {Seed}, {MapMetres:0} m, north up");
        }
        public void SetFast(bool on) { Fast = on; Player.Settings = on ? walkFast : walk; Player.TestSpeedX = on ? 5f : 1f; }
        LookSettings IGroundHost.Look => judge;
        Material IGroundHost.GroundMaterial => body ? body.groundMaterial : null;

        // the judging light (step 1 is grey shape only): bright overcast, light grey ground, soft shadow, so slopes read.
        // 0 = with a far haze, 2 = no fog at all; 1 = the game's own dusk look and fog (the ground stays the judging grey)
        LookSettings JudgeLook(bool clear)
        {
            var l = JsonUtility.FromJson<LookSettings>(JsonUtility.ToJson(settings.gameLook ? settings.look : body.look));
            if (settings.gameLook) { l.fogStart = clear ? settings.farRadius * 3f : 350f; l.fogEnd = clear ? settings.farRadius * 3f + 1f : settings.farRadius * 1.5f; return l; } // LOOK-N1: Night1's look, the judging fog distances
            l.sky = new Color(0.8f, 0.82f, 0.85f);
            l.fogStart = clear ? settings.farRadius * 3f : 350f; l.fogEnd = clear ? settings.farRadius * 3f + 1f : settings.farRadius * 1.5f;
            l.sunColor = new Color(1f, 0.98f, 0.95f); l.sunIntensity = 1.0f; l.sunAngles = new Vector2(38f, 135f);
            l.ambient = 0.75f; l.bloom = 0.05f; l.exposure = 0.1f;
            l.frozenSoil = settings.bareSoil; l.rubble = new Color(0.68f, 0.67f, 0.65f); l.rock = new Color(0.56f, 0.55f, 0.54f);
            return l;
        }

        public void SetFog(int mode)
        {
            FogMode = mode;
            look.Settings = mode == 1 ? body.look : mode == 2 ? judgeClear : judge; look.Apply();
            look.Sun.shadows = LightShadows.Soft;
        }

        public void SetHighView(bool on) { HighView = on; Camera.enabled = !on; }
        static readonly int idRock = Shader.PropertyToID("_GE_Rock"), idRockCol = Shader.PropertyToID("_GE_RockCol");
        void LateUpdate()
        {
            // ROCK-1: the ground shader's bare rock on steep ground (globals: off unless this land says so)
            if (settings) { Shader.SetGlobalVector(idRock, settings.rockOn && settings.startSiteOn ? new Vector4(Mathf.Cos(settings.rockFromDeg * Mathf.Deg2Rad), Mathf.Cos(settings.rockFullDeg * Mathf.Deg2Rad), 1f, settings.rockKeepDark) : Vector4.zero); Shader.SetGlobalColor(idRockCol, settings.rockColour); }
            if (!HighView || !Ready) return;
            // above and behind the walker, 900 m out, looking down at it; the mouse turns it (FollowCamera's yaw)
            var p = Player.transform.position; var yaw = Quaternion.Euler(0f, Camera.Yaw, 0f);
            Camera.transform.position = p - yaw * Vector3.forward * 650f + Vector3.up * 520f;
            Camera.transform.LookAt(p);
        }

        public static bool DebugHud = true; // FAST-1: a human play of Survival_Loop hides the debug lines (Insert shows them)
        void OnGUI()
        {
            if (!Ready || !DebugHud || !GE.Survival.Core.OldHud.Tests) return;
            var p = Player.transform.position; float slope = Ground.Slope(p.x, p.z);
            string fog = FogMode == 0 ? "haze" : FogMode == 1 ? "game fog" : "no fog";
            GUI.Label(new Rect(10, 10, 900, 22), $"seed {Seed}   {WorldPos(p).x:0} / {WorldPos(p).z:0}{(Window != null ? $" (window shifts {Window.Shifts}, kept pages {Window.KeptPages})" : "")}   height {p.y:0.0} m   slope {slope:0} deg   {Ground.KindAt(Mathf.Clamp(Mathf.RoundToInt((p.x - Ground.Origin.x) / Ground.Cell), 0, Ground.Nx - 1), Mathf.Clamp(Mathf.RoundToInt((p.z - Ground.Origin.y) / Ground.Cell), 0, Ground.Nz - 1))}   {(Gen.Valley != null ? TerrainMap.SubNames[(int)Gen.Valley.Sub(WorldPos(p).x, WorldPos(p).z)] + (Player.WaterHere > 0f ? $"   wading {Player.WaterHere:0.00} m" : "") : Gen.Sample(WorldPos(p).x, WorldPos(p).z).Id.ToString())}");
            DrawMap();
            if (ViewOptions.HelpShown) {
            GUI.Label(new Rect(10, 30, 900, 22), $"F1 {fog}   F2 high view   F3 map {(MapShown ? "on" : "off")}   F4 fast {(Fast ? "on" : "off")}   hold End new land   hold Home start");
            string fogD = DayFog ? (fogStep == 0 ? $"day: near {settings.fogClearM:0}-{settings.fogNinetyM:0} m, tail to {settings.tailNearM:0}-{settings.tailFarM:0} m" : "Night1's 4-38 m") : fogStep == 0 ? "Night1's 4-38 m" : FogSteps[fogStep] > 0f ? $"{FogSteps[fogStep]:0} m" : "weather's", snowD = FlakeSteps[flakeStep] >= 1f ? "weather's" : FlakeSteps[flakeStep] > 0f ? "light" : "off";
            GUI.Label(new Rect(10, 50, 900, 22), $"hold F6 land width {ScaleName} (now; sideways only)   F8 fog {fogD}   F9 falling snow {snowD}   trees: Night1 spacing at the start (snags 8-28 m, stand 40-52 m), never scaled");
            }
            var big = new GUIStyle(GUI.skin.label) { fontSize = 22 };
            if (HoldLine != null) GUI.Label(new Rect(10, 80, 1200, 34), HoldLine, big);
            else if (doneLine != null && Time.unscaledTime < doneUntil) GUI.Label(new Rect(10, 80, 1200, 34), doneLine, big);
        }
    }
}
