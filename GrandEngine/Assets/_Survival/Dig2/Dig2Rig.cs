using System;
using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Dig2
{
    // One thing the player did, kept so a switch of the ground option can do it all again on the new grid (same spot, same tools).
    // Act: a swing (pick, raise, level, a shovel scoop) or the shovel's throw (S0-DIG-3). Radius/Depth are the sizes used then
    // (0 / -1 = the settings' own, as S0-DIG-2 wrote them); a scoop keeps the blade's capacity in Target; a throw lands at At.
    public enum DigAct { Swing = 0, Throw = 1 }

    [Serializable]
    public struct DigOp
    {
        public Dig2Tool Tool; public Vector2 At; public Vector2 Throw; public float Radius, Target, Depth; public DigAct Act;
    }

    // S0-DIG-3 (on the S0-DIG-2 rig): the hit lands at the crosshair at the impact; shovel press = scoop, release = throw to the
    // crosshair; G old/new sizes; level to a stake (E, wheel nudges) or the first hit (T); B large level brush; F5/F9 save/load.
    // S0-DIG-2: snow (shovel) and ground (pick) on three ground options, switched live. On the S0-CORE valley (SurvivalValley in
    // the same scene). Keys: 1 shovel, 2 pick, 3 raise, 4 level; F1/F2/F3 ground option A/B/C (your work is done again on the new
    // grid); R start over; F8 review light; H help. Hold the left mouse to keep swinging (shovel: one scoop a press, hold grows it); wheel = raise/level brush size.
    [DefaultExecutionOrder(-50)]
    public sealed class Dig2Rig : MonoBehaviour
    {
        [SerializeField] Dig2Settings settings;
        [SerializeField] SurvivalValley valley;
        public Dig2Settings Settings => settings;
        public SurvivalValley Valley => valley;
        // TERRAIN-1b: any ground host (TerrainOne's sliding window) instead of the valley; on a host the rig digs its one grid
        // (OneGrid) and moves what it keeps in world positions when the window shifts
        [SerializeField] MonoBehaviour hostRef;
        IGroundHost H => hostRef is IGroundHost h ? h : (valley ? valley : null);
        public IGroundHost Host => H;
#if UNITY_EDITOR
        public void EditorSet(Dig2Settings s, SurvivalValley v) { settings = s; valley = v; } // the scene maker only
        public void EditorSetHost(Dig2Settings s, MonoBehaviour h) { settings = s; hostRef = h; OneGrid = true; }
#endif

        [Header("State (read only, or set by the checks)")]
        public GroundOption Option;
        public Dig2Tool Tool = Dig2Tool.Pick;
        public float ShapeRadius;
        public bool UseInput = true, Hold, ShowHelp = true;
        public bool DigitKeysOff; // TOOL-1: set by the tool bar while it owns the number keys
        public bool Stowed; // FIRE2-GATE (opt-in): the hands hold something else: the tool hangs on the back, no swing pose
        public bool BigKeyOff; // FIRE2-HOLD (opt-in): G is the hold's throw there, not the big tool
        public bool StowIdle; // FIRE2-HOLD (opt-in, Fire2 + Hold): the tool also hangs on the back when no dig is in use (a dig takes it out)
        public const float StowAfterS = 1.5f; float lastUseT = -99f;
        public bool OnBack => Stowed || (StowIdle && Time.time - lastUseT > StowAfterS);
        public bool HideHud; // TRUNK8 (Survival_Fire): hides the dig panel and aim ring; false = unchanged
        // S0-SNOW-MERGE (Survival_One): dig the one grid as it is. The valley is not made again (no options, its own settings),
        // the tools work on the land grid's own snow and ground (FineGround.OnTheGrid), nothing is replayed, the walker's ground
        // and the camera's snow top stay the scene's, and only the tool keys are read (the scene's rig owns R, H, F-keys, saves).
        public bool OneGrid;
        public bool HasAimOverride; public Vector3 AimOverride;
        // CUT-1: the axe's strike (tool 5): the impact point goes here; true = it hit wood. Unset or false: the swing only misses
        public System.Func<Vector3, bool> AxeHit;
        /// <summary>CRAFT-SLICE-1: a strike of the axe that wood and machines did not take is offered here before the ice (the wreck's big scrap). True = taken</summary>
        public static System.Func<Vector3, bool> AxeAlso;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetAxeAlso() { AxeAlso = null; }
        public System.Func<Vector3, bool> IceHit; // ENV-1: the axe's hit point when it met no wood, the shovel's when it met no snow; true = it was ice (unset outside the ice scene)
        // CUT-1b: the wood the axe is on (the wood scene's held target, where its guide line shows), or null. While it is set the
        // axe swings at it with the crosshair anywhere; AxeTimeMul slows the axe's whole swing (the director's 1.5)
        public System.Func<Vector3?> AxeTarget; public float AxeTimeMul = 1f;
        public System.Func<bool> AxeWoodTooFar; public System.Func<bool> AxeOtherTarget; /* something else the axe would hit now (the gun rig: an enemy in its arc); it comes before "wood too far" */ public int AxeTooFarHolds; // AXE-MIX-1 (Lead 12-25): the crosshair is on wood the axe does not reach: no swing, no words, no sound (the count is for the gate)
        public float Soil, SnowMoved;
        public int Swings, Strikes;
        public bool HasAim, AimInReach; public Vector3 AimPoint;
        public bool LevelSet; public float LevelTarget;
        [Header("S0-DIG-3")]
        public bool Big;                  // the new sizes (G flips)
        public LevelMode Mode;            // stake / first hit (T flips)
        public bool LargeBrush;           // the large level brush (B)
        public Stake Stake;               // E plants it at the crosshair; wheel on it nudges its height
        public float Load;                // snow on the shovel's blade, m3
        public Vector3 LastImpact;        // where the last swing landed (the crosshair at the impact)
        public float LevelCut, LevelFill, LevelFlat; public bool LevelOk; public string LevelWhy = "";
        public string Status = ""; float statusLeft;
        public bool Ready { get; private set; }
        public float BoundAt { get; private set; }
        public FineGround Fine { get; private set; }
        public FineMesh FineMesh { get; private set; }
        public Plan LastPlan { get; private set; }
        public readonly List<DigOp> Ops = new List<DigOp>();

        // ---------------- S0-DIG-3 sizes: G flips the old and the new (x2 wide, x2 deep) ----------------
        public float W => Big ? settings.size.width : 1f;
        public float D => Big ? settings.size.depth : 1f;
        public float PickRadius => settings.pick.radius * W;
        public float PickDepth => settings.pick.depth * D;
        public float ShovelRadius => settings.shovel.radius * W;
        public float ShovelDepth => settings.shovel.depth * D;
        public float PileRadius => settings.shovel.pileRadius * W;
        public float ScoopVolume => ShovelDepth * Dig2Rules.BowlVolume(ShovelRadius, settings.shovel.bowl); // one normal scoop (G scales it)
        public float BladeCapacity => Mathf.Max(1f, settings.shovel.holdMaxScoops) * ScoopVolume;            // LEVEL-PACK: the most a hold grows to
        public readonly ShovelPress Press = new ShovelPress();
        public float RaiseVolume => settings.shape.raiseVolume * W * W * D;
        public float BrushRadius => Tool == Dig2Tool.Level && LargeBrush ? settings.level.largeRadius : ShapeRadius;
        public void SetBig(bool on)
        {
            if (on == Big) return;
            float w0 = W; Big = on; ShapeRadius *= W / w0;
            Say(Big ? $"new sizes: x{settings.size.width:0.#} wide, x{settings.size.depth:0.#} deep" : "old sizes (S0-DIG-2)");
        }

        // the cost of the last strike, all in its frame (measures)
        public float LastRulesMs, LastChunkMs, LastFineMs, LastStrikeMs, WorstStrikeMs; public int LastTris, LastChunksRebuilt;
        public float ReplayMs { get; private set; }
        public float WorstFrameMs;

        GroundData bound; Transform root; ValleySettings runtimeValley; GE.Survival.Dig.CameraKick kick; Walker player;
        float swingT = -1f; bool struck; Dig2Tool swingTool;
        float hitStopLeft; bool reviewOn; LookSettings reviewCopy;
        bool havePose; Vector3 keepPos; float keepYaw, keepCamYaw, keepCamPitch;
        Transform pick, shovel; Material toolMat;
        Mesh ringMesh, discMesh, reachMesh; GameObject ring, disc, reach; Material ringMat, discMat, reachMat;
        Transform stakeT, stakeBand, bladeLoad;

        // ---------------- start, options ----------------
        void Start()
        {
            if (!settings || H == null || (!OneGrid && !valley)) { Debug.LogError("Dig2Rig: settings or ground host missing"); enabled = false; return; }
            Big = settings.size.startBig; Mode = settings.level.startMode;
            ShapeRadius = settings.shape.radius * W; reviewOn = settings.reviewLightOnStart;
            if (OneGrid) { Option = GroundOption.A; runtimeValley = valley ? valley.Settings : null; } // the scene's own valley, never copied or written
            else
            {
                runtimeValley = Instantiate(valley.Settings); // a copy: the cell size changes live, the asset is never written
                valley.UseSettings(runtimeValley);
            }
            root = new GameObject("Dig2").transform; root.SetParent(transform, false);
            toolMat = settings.toolMaterial;
            ringMesh = new Mesh { name = "Aim ring" }; ringMesh.MarkDynamic(); discMesh = new Mesh { name = "Level disc" }; discMesh.MarkDynamic();
            ringMat = new Material(settings.ghostMaterial); discMat = new Material(settings.ghostMaterial);
            ring = MeshObject("Aim ring", ringMesh, ringMat); disc = MeshObject("Level cut and fill", discMesh, discMat);
            reachMesh = new Mesh { name = "Stake reach" }; reachMesh.MarkDynamic(); reachMat = new Material(settings.ghostMaterial);
            reach = MeshObject("Stake reach", reachMesh, reachMat);
            if (!OneGrid) SetOption(settings.startOption);
        }

        GameObject MeshObject(string n, Mesh m, Material mat)
        {
            var g = new GameObject(n); g.transform.SetParent(root, false);
            g.AddComponent<MeshFilter>().sharedMesh = m; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = mat;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; return g;
        }

        void OnDestroy()
        {
            if (Time.timeScale == 0f) Time.timeScale = 1f;
            foreach (var o in new UnityEngine.Object[] { ringMesh, discMesh, ringMat, discMat, reachMesh, reachMat, OneGrid ? null : runtimeValley }) if (o) Destroy(o);
        }
        void OnDisable() { if (Time.timeScale == 0f) Time.timeScale = 1f; }

        // switch the ground option: the valley is made again with that grid and everything done so far is done again on it
        public void SetOption(GroundOption o)
        {
            if (OneGrid) { Say("one grid: no ground options here"); return; }
            if (Ready && player) { havePose = true; keepPos = player.transform.position; keepYaw = player.transform.eulerAngles.y; keepCamYaw = H.Camera.Yaw; keepCamPitch = H.Camera.Pitch; }
            Option = o; Ready = false;
            runtimeValley.generation.cellSize = settings.CellFor(o);
            runtimeValley.look.snowCoverDepth = settings.snowCoverDepth;
            valley.Rebuild();
        }

        public void StartOver() { if (OneGrid) { Ops.Clear(); Stake = default; Ready = false; if (valley) valley.Rebuild(); return; } Ops.Clear(); Stake = default; havePose = Ready; if (Ready) { keepPos = player.transform.position; keepYaw = player.transform.eulerAngles.y; keepCamYaw = H.Camera.Yaw; keepCamPitch = H.Camera.Pitch; } SetOption(Option); }

        void Bind()
        {
            bound = H.Ground; BoundAt = Time.realtimeSinceStartup; player = H.Player;
            if (FineMesh) Destroy(FineMesh.gameObject);
            Fine = OneGrid ? FineGround.OnTheGrid(bound) : new FineGround(bound, settings.DivFor(Option), Option == GroundOption.C);
            var fm = new GameObject("Fine layer"); fm.transform.SetParent(root, false);
            FineMesh = fm.AddComponent<FineMesh>();
            if (!OneGrid) ApplyLook(false);
            FineMesh.Bind(Fine, H.Chunks, CurrentLook(), runtimeValley ? runtimeValley.groundMaterial : H.GroundMaterial, settings.snowCoverDepth);
            if (!OneGrid) { player.Ground = new Dig2Ground(Fine); H.Camera.SnowTop = Fine.SurfaceHeight; }
            if (!kick) kick = H.Camera.gameObject.AddComponent<Dig.CameraKick>();
            if (!pick) { pick = MakePick(player.transform); shovel = MakeShovel(player.transform); }
            Soil = 0f; SnowMoved = 0f; Load = 0f; swingT = -1f; throwT = -1f; Press.Reset(); LevelSet = false; WorstStrikeMs = 0f; WorstFrameMs = 0f;
            var sw = System.Diagnostics.Stopwatch.StartNew();
            if (OneGrid) Ops.Clear(); // the grid is the record here: nothing is done again
            foreach (var op in Ops) Do(op);
            H.Chunks.Flush(); FineMesh.Flush();
            ReplayMs = (float)sw.Elapsed.TotalMilliseconds;
            if (havePose) { player.Place(keepPos, keepYaw); H.Camera.Yaw = keepCamYaw; H.Camera.Pitch = keepCamPitch; }
            Physics.SyncTransforms();
            Ready = true;
            Debug.Log($"DIG2 option {Option}: cell {bound.Cell} m, fine {Fine.Fine:0.000} m (owns ground {Fine.OwnsGround}), {Ops.Count} ops done again in {ReplayMs:0} ms");
        }

        // ---------------- review light ----------------
        LookSettings CurrentLook() => reviewOn ? (reviewCopy ??= JsonUtility.FromJson<LookSettings>(JsonUtility.ToJson(settings.reviewLook))) : runtimeValley ? runtimeValley.look : H.Look;
        public bool ReviewLight => reviewOn;
        public void SetReviewLight(bool on) { if (OneGrid) return; reviewOn = on; if (Ready) ApplyLook(true); }
        void ApplyLook(bool rehook)
        {
            var ls = CurrentLook(); ls.snowCoverDepth = settings.snowCoverDepth;
            var look = valley.GetComponentInChildren<SurvivalLook>(); if (look) { look.Settings = ls; look.Apply(); }
            H.Chunks.Build(H.Ground, runtimeValley.generation.chunkSize, ls, runtimeValley.groundMaterial);
            if (rehook && FineMesh) { FineMesh.Rehook(H.Chunks); FineMesh.SetLook(ls, settings.snowCoverDepth); for (int j = 0; j < bound.Nz; j++) for (int i = 0; i < bound.Nx; i++) if (Fine.IsHidden(i, j)) H.Chunks.Touch(i, j); H.Chunks.Flush(); }
            Physics.SyncTransforms();
        }

        // ---------------- the frame ----------------
        void Update()
        {
            if (hitStopLeft > 0f) { hitStopLeft -= Time.unscaledDeltaTime; if (hitStopLeft <= 0f) Time.timeScale = 1f; }
            if (H == null || !H.Ready) return;
            if (H.Ground != bound) Bind();
            if (!Ready) return;
            ShapeRadius = Mathf.Clamp(ShapeRadius, settings.shape.minRadius * W, settings.shape.maxRadius * W);
            if (UseInput) ReadInput();
            if (H != null && H.Camera) H.Camera.PitchCap = UseInput ? settings.feel.camPitchCapDeg : 999f; // LEVEL-PACK2
            Aim();
            SwingUpdate();
            LevelPreview();
            Debris();
            Mantle();
            if (statusLeft > 0f && (statusLeft -= Time.unscaledDeltaTime) <= 0f) Status = "";
            if (Time.unscaledDeltaTime < 0.5f) WorstFrameMs = Mathf.Max(WorstFrameMs, Time.unscaledDeltaTime * 1000f);
        }

        void LateUpdate()
        {
            if (!Ready) return;
            if (reviewOn && reviewCopy != null && H.Camera)
            {
                var f = Vector3.ProjectOnPlane(H.Camera.transform.forward, Vector3.up); if (f.sqrMagnitude < 1e-4f) f = Vector3.forward;
                reviewCopy.sunAngles = new Vector2(settings.reviewSunPitch, Quaternion.LookRotation(f).eulerAngles.y + settings.reviewSunYaw);
            }
            Ghost();
            ToolPose();
        }

        // ---------------- input ----------------
        bool pressed;
        void ReadInput()
        {
            var kb = Keyboard.current; var mouse = Mouse.current;
            bool locked = GE.Survival.Core.CursorGate.Locked;
            if (kb != null)
            {
                if (!DigitKeysOff) { // TOOL-1: the tool bar owns 1-7 where it is up (Night1)
                if (kb.digit1Key.wasPressedThisFrame) SelectTool(Dig2Tool.Shovel);
                if (kb.digit2Key.wasPressedThisFrame) SelectTool(Dig2Tool.Pick);
                if (kb.digit3Key.wasPressedThisFrame) SelectTool(Dig2Tool.Raise);
                if (kb.digit4Key.wasPressedThisFrame) SelectTool(Dig2Tool.Level);
                if (kb.digit5Key.wasPressedThisFrame) SelectTool(Dig2Tool.Axe); }
                if (!BigKeyOff && kb.gKey.wasPressedThisFrame) SetBig(!Big);
                // KEYS-1: on the window host T is the snow rig's time; the stake / first-hit switch is Y there
                if ((H is IWindowSave ? kb.yKey : kb.tKey).wasPressedThisFrame) { Mode = Mode == LevelMode.Stake ? LevelMode.FirstHit : LevelMode.Stake; LevelSet = false; Say(Mode == LevelMode.Stake ? "level to the stake" : "level to the first hit"); }
                if (kb.bKey.wasPressedThisFrame) { LargeBrush = !LargeBrush; Say(LargeBrush ? $"large level brush ({settings.level.largeRadius * 2f:0} m)" : "normal level brush"); }
                if (kb.eKey.wasPressedThisFrame) PlantStake();
                if (!OneGrid) SceneKeys(kb);
            }
            ReadMouse(mouse, locked);
        }

        // the Dig scenes' own keys (Survival_One's rig owns these)
        void SceneKeys(Keyboard kb)
        {
            if (kb.f1Key.wasPressedThisFrame) SetOption(GroundOption.A);
            if (kb.f2Key.wasPressedThisFrame) SetOption(GroundOption.B);
            if (kb.f3Key.wasPressedThisFrame) SetOption(GroundOption.C);
            if (kb.f5Key.wasPressedThisFrame) SaveTo(SavePath);
            if (kb.f9Key.wasPressedThisFrame) LoadFrom(SavePath);
            if (kb.rKey.wasPressedThisFrame) StartOver();
            if (kb.f8Key.wasPressedThisFrame) SetReviewLight(!reviewOn);
            if (kb.hKey.wasPressedThisFrame) ShowHelp = !ShowHelp;
        }

        void ReadMouse(Mouse mouse, bool locked)
        {
            if (mouse == null) return;
            float wheel = WheelGate.SizeStep(locked && !Stowed); // WHEEL-BAR-1: the wheel, or with play.wheel_bar on the size keys Z less / X more (one rule, Core WheelGate)
            if (Mathf.Abs(wheel) > 0.01f && locked && !Stowed) // HOLD-FEEL 3: hands full, the wheel turns the held piece instead
            {
                if (Tool == Dig2Tool.Level && Stake.Planted && LookingAtStake()) NudgeStake(Mathf.Sign(wheel));
                else if (Tool == Dig2Tool.Raise || (Tool == Dig2Tool.Level && !LargeBrush))
                    ShapeRadius = Mathf.Clamp(ShapeRadius + 0.1f * W * Mathf.Sign(wheel), settings.shape.minRadius * W, settings.shape.maxRadius * W);
            }
            bool down = mouse.leftButton.isPressed && locked;
            if (mouse.leftButton.wasPressedThisFrame && !locked) pressed = false;
            pressed = down;
            if (!down) LevelSet = false;
            Hold = down;
        }

        public void SelectTool(Dig2Tool t)
        {
            if (t != Dig2Tool.Shovel && Load > 1e-4f && Ready) { throwT = -1f; StrikeNow(ThrowOp(ThrowTarget())); } // the blade is emptied first
            Tool = t; LevelSet = false; Hold = false; Press.Reset();
        }

        // ---------------- the stake ----------------
        public void PlantStake()
        {
            if (!HasAim || !AimInReach) { Say("aim at the ground within reach to drive the stake in"); return; }
            Stake = Stake.Plant(Fine, new Vector2(AimPoint.x, AimPoint.z));
            Say($"stake in: level to {Stake.Target:0.00} m within {settings.level.stakeReach:0} m");
        }
        public void NudgeStake(float clicks)
        {
            Stake = Stake.Nudged(clicks * settings.level.stakeNudge, settings.level.stakeNudgeMax);
            Say($"stake height {Stake.Offset * 100f:+0;-0;0} cm ({Stake.Target:0.00} m)");
        }
        // the crosshair's ray passes within stakeGrab of the post (from 0.5 m under its base to 2 m over it)
        public bool LookingAtStake()
        {
            if (!Stake.Planted || !H.Camera) return false;
            var ray = H.Camera.Cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            float g = settings.level.stakeGrab;
            for (float t = 0f; t < 30f; t += 0.05f)
            {
                var q = ray.GetPoint(t);
                if (q.y < Stake.Base - 0.5f || q.y > Stake.Base + 2f) continue;
                if ((new Vector2(q.x, q.z) - Stake.At).sqrMagnitude <= g * g) return true;
            }
            return false;
        }

        // ---------------- save (F5) / load (F9): the op log and the stake ----------------
        public static string SavePath => System.IO.Path.Combine(Application.persistentDataPath, "dig3_save.json");
        public DigSave MakeSave() => new DigSave { Option = Option, Big = Big, Mode = Mode, Stake = Stake, Ops = new List<DigOp>(Ops) };
        public void SaveTo(string path) { System.IO.File.WriteAllText(path, MakeSave().ToJson()); Say($"saved: {Ops.Count} swings and the stake"); }
        public void LoadFrom(string path)
        {
            if (!System.IO.File.Exists(path)) { Say("no save yet (F5)"); return; }
            Restore(DigSave.FromJson(System.IO.File.ReadAllText(path)));
            Say("loaded");
        }
        public void Restore(DigSave sv)
        {
            Ops.Clear(); Ops.AddRange(sv.Ops); Stake = sv.Stake; Mode = sv.Mode;
            float w0 = W; Big = sv.Big; ShapeRadius *= W / w0;
            if (Ready && player) { havePose = true; keepPos = player.transform.position; keepYaw = player.transform.eulerAngles.y; keepCamYaw = H.Camera.Yaw; keepCamPitch = H.Camera.Pitch; }
            SetOption(sv.Option);
        }

        // ---------------- aim ----------------
        static readonly RaycastHit[] hits = new RaycastHit[16];
        void Aim()
        {
            var chest = player.transform.position + Vector3.up * 1.2f;
            if (HasAimOverride) { HasAim = true; AimPoint = AimOverride; AimInReach = Vector3.Distance(chest, AimPoint) <= settings.feel.reach; return; }
            var ray = H.Camera.Cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            int n = Physics.RaycastNonAlloc(ray, hits, 60f, ~0, QueryTriggerInteraction.Ignore);
            float best = float.MaxValue; HasAim = false;
            for (int k = 0; k < n; k++)
            {
                var h = hits[k]; if (h.distance >= best) continue;
                if (h.transform == player.transform || h.transform.IsChildOf(player.transform)) continue;
                best = h.distance; AimPoint = h.point; HasAim = true;
            }
            // SHOVEL-FIX: on the one grid the snow surface is walked too (loose snow has no collider) and the nearer hit wins; the
            // fine benches (Survival_Dig2) collide with their snow and are left as they were
            if (OneGrid && SurfaceHit(ray, Mathf.Min(best, 20f), out var sh)) { AimPoint = sh; HasAim = true; }
            AimInReach = HasAim && Vector3.Distance(chest, AimPoint) <= settings.feel.reach;
        }

        // SHOVEL-FIX: the first point along the ray (before maxD) where it goes from above the snow surface to under it; 0.1 m
        // steps, then halved four times. A ray that starts under the surface (the camera in a drift) counts from where it comes out.
        bool SurfaceHit(Ray ray, float maxD, out Vector3 at)
        {
            at = Vector3.zero; bool above = false; float prev = 0f;
            for (float d = 0.1f; d <= maxD; d += 0.1f)
            {
                var q = ray.GetPoint(d); if (!Fine.Data.Contains(q.x, q.z)) { above = false; prev = d; continue; }
                bool over = q.y > Fine.SurfaceHeight(q.x, q.z);
                if (!over && above)
                {
                    float lo = prev, hi = d;
                    for (int k = 0; k < 4; k++) { float m = 0.5f * (lo + hi); var r = ray.GetPoint(m); if (r.y > Fine.SurfaceHeight(r.x, r.z)) lo = m; else hi = m; }
                    at = ray.GetPoint(hi); at.y = Fine.SurfaceHeight(at.x, at.z); return true;
                }
                above = over; prev = d;
            }
            return false;
        }

        // ---------------- the swing ----------------
        void Timing(Dig2Tool t, out float up, out float strike, out float back)
        {
            var f = settings.feel;
            if (t == Dig2Tool.Axe) { float k = Mathf.Max(0.05f, AxeTimeMul); up = f.axeWindUp * k; strike = f.axeStrike * k; back = f.axeRecover * k; }
            else if (t == Dig2Tool.Pick) { up = f.pickWindUp; strike = f.pickStrike; back = f.pickRecover; }
            else if (t == Dig2Tool.Shovel) { up = f.shovelWindUp; strike = f.shovelStrike; back = f.shovelRecover; }
            else { up = f.shapeWindUp; strike = f.shapeStrike; back = f.shapeRecover; }
        }
        public float SwingSeconds(Dig2Tool t) { Timing(t, out var a, out var b, out var c); return a + b + c; }

        // STAM-1: the body's stamina (the player's MoveBody, when there is one): each swing spends it; exhausted, swings are slower
        IStamina stamina; bool staminaLooked;
        IStamina Stam { get { if (!staminaLooked && player) { stamina = player.GetComponent<IStamina>(); staminaLooked = stamina != null; } return stamina; } }
        float SwingMul => Stam != null ? Mathf.Max(1f, Stam.SwingTimeMul) : 1f;
        void SpendSwing(Dig2Tool t) { var s = Stam; if (s != null) s.Swing(SwingSeconds(t) * SwingMul); }

        void SwingUpdate()
        {
            if (Stowed && swingT < 0f && throwT < 0f) return; // FIRE2-GATE: no new swing with the tool on the back
            if (Tool == Dig2Tool.Shovel || throwT >= 0f || (swingT >= 0f && swingTool == Dig2Tool.Shovel)) { ShovelUpdate(); return; }
            if (swingT < 0f)
            {
                if (!Hold) return;
                if (Tool == Dig2Tool.Axe && (AxeOtherTarget == null || !AxeOtherTarget()) && AxeWoodTooFar != null && AxeWoodTooFar()) { AxeTooFarHolds++; return; }
                bool onWood = Tool == Dig2Tool.Axe && AxeTarget?.Invoke() != null;
                if (!onWood && (!HasAim || !AimInReach)) { if (HasAim) Say("too far"); return; }
                swingT = 0f; struck = false; swingTool = Tool; Swings++; SpendSwing(Tool);
            }
            FaceAim();
            Timing(swingTool, out var up, out var strike, out var back);
            swingT += Time.deltaTime / SwingMul;
            if (!struck && swingT >= up + strike) { struck = true; Strike(); }
            if (swingT >= up + strike + back) swingT = -1f;
        }

        // the body turns to the crosshair as it is NOW (S0-DIG-3: the player turns with the mouse during the swing)
        void FaceAim()
        {
            var wood = swingTool == Dig2Tool.Axe ? AxeTarget?.Invoke() : null;
            if (!HasAim && wood == null) return;
            var to = (wood ?? AimPoint) - player.transform.position; to.y = 0f;
            if (to.sqrMagnitude > 0.01f) player.transform.rotation = Quaternion.RotateTowards(player.transform.rotation, Quaternion.LookRotation(to), settings.feel.faceTurnDeg * Time.deltaTime);
        }
        Vector2 CameraRight() { var r = H.Camera.transform.right; var v = new Vector2(r.x, r.z); return v.sqrMagnitude < 1e-4f ? Vector2.right : v.normalized; }
        Vector3 Chest => player.transform.position + Vector3.up * 1.2f;

        // the hit point is the crosshair at the impact, not at the click
        void Strike()
        {
            if (swingTool == Dig2Tool.Axe && AxeTarget?.Invoke() is Vector3 wood) { LastImpact = wood; Strikes++; if (AxeHit == null || !AxeHit(wood)) Say("the axe bites only wood: aim at a tree, a trunk or a round"); return; }
            if (!Dig2Rules.ImpactPoint(Chest, HasAim, AimPoint, settings.feel.reach, out var at)) { Say("nothing in reach: the swing misses"); return; }
            LastImpact = at; var at2 = new Vector2(at.x, at.z);
            if (swingTool == Dig2Tool.Axe) { Strikes++; if ((AxeHit == null || !AxeHit(at)) && (AxeAlso == null || !AxeAlso(at)) && (IceHit == null || !IceHit(at))) Say("the axe bites only wood: aim at a tree, a trunk or a round"); return; }
            if (swingTool == Dig2Tool.Level)
            {
                if (!Dig2Rules.LevelTarget(Mode, Stake, settings.level.stakeReach, at2, LevelSet, LevelTarget, Fine.GroundHeight(at.x, at.z), out float target, out string why)) { Say(why); return; }
                if (Mode == LevelMode.FirstHit && !LevelSet) { LevelSet = true; LevelTarget = target; Say($"level to {target:0.00} m"); }
                StrikeNow(OpHere(swingTool, at, CameraRight(), target));
                return;
            }
            StrikeNow(OpHere(swingTool, at, CameraRight()));
        }

        // ---------------- the shovel (LEVEL-PACK): press = one scoop, hold = that load grows and is carried, release = throw ----------------
        float throwT = -1f, rescoopWait; Vector2 throwAt;
        public bool Throwing => throwT >= 0f;
        public Vector2 ThrowTarget()
        {
            var pos = player.transform.position; var fwd = H.Camera.transform.forward;
            return Dig2Rules.ThrowPoint(new Vector2(pos.x, pos.z), HasAim, new Vector2(AimPoint.x, AimPoint.z), new Vector2(fwd.x, fwd.z), settings.shovel.throwMaxDistance);
        }
        // LEVEL-PACK: the held load grows to `target` m3 from the press's spot: a wider bowl of the same depth (its rim, as the
        // centre is already empty), never more than target in all
        public DigOp GrowOp(float target) => new DigOp { Tool = Dig2Tool.Shovel, At = Press.At, Throw = CameraRight(), Radius = ShovelRadius * Mathf.Sqrt(Mathf.Max(1f, target / Mathf.Max(1e-6f, ScoopVolume))), Depth = ShovelDepth, Target = target };
        DigOp ThrowOp(Vector2 at) => new DigOp { Tool = Dig2Tool.Shovel, Act = DigAct.Throw, At = at, Radius = PileRadius, Depth = -1f };

        void ShovelUpdate()
        {
            var f = settings.feel; float dt = Time.deltaTime / SwingMul; // STAM-1: exhausted, the scoop and throw are slower too
            if (throwT >= 0f || swingT >= 0f || rescoopWait > 0f) Press.Step(Hold, true, false, dt, out _); // track presses/releases meanwhile
            if (throwT >= 0f)
            {
                var to = new Vector3(throwAt.x, 0f, throwAt.y) - player.transform.position; to.y = 0f;
                if (to.sqrMagnitude > 0.01f) player.transform.rotation = Quaternion.RotateTowards(player.transform.rotation, Quaternion.LookRotation(to), settings.feel.faceTurnDeg * dt);
                throwT += dt;
                if (throwT >= settings.shovel.throwTime) { throwT = -1f; StrikeNow(ThrowOp(throwAt)); rescoopWait = settings.shovel.rescoopPause; }
                return;
            }
            if (swingT >= 0f)
            {
                FaceAim(); swingT += dt;
                if (!struck && swingT >= f.shovelWindUp + f.shovelStrike)
                {
                    struck = true;
                    if (!Dig2Rules.ImpactPoint(Chest, HasAim, AimPoint, f.reach, out var at)) { Say("nothing in reach"); Press.Struck(Vector2.zero, false); }
                    else
                    {
                        LastImpact = at; var op = OpHere(Dig2Tool.Shovel, at, CameraRight()); op.Target = ScoopVolume; // the press: one normal scoop
                        var p = StrikeNow(op); Press.Struck(op.At, !p.Empty); if (p.Empty && (IceHit == null || !IceHit(at))) Say("no snow here"); // ENV-1: snow comes off first; on bare ice the blade opens it
                    }
                }
                if (swingT >= f.shovelWindUp + f.shovelStrike + f.shovelRecover) { swingT = -1f; rescoopWait = settings.shovel.rescoopPause; }
                return;
            }
            if (rescoopWait > 0f) { rescoopWait -= dt; return; }
            // LEVEL-PACK: press = one scoop; hold = that load grows (from the press's spot) and is carried; release = throw
            Press.Scoop = ScoopVolume; Press.CapScoops = settings.shovel.holdMaxScoops; Press.GrowTime = settings.shovel.holdGrowTime; Press.Steps = settings.shovel.holdGrowSteps;
            switch (Press.Step(Hold, false, HasAim && AimInReach, dt, out float target))
            {
                case ShovelPress.Act.Swing: swingT = 0f; struck = false; swingTool = Dig2Tool.Shovel; Swings++; SpendSwing(Dig2Tool.Shovel); break;
                case ShovelPress.Act.TooFar: if (HasAim) Say("too far"); break;
                case ShovelPress.Act.Grow: StrikeNow(GrowOp(target)); break;
                case ShovelPress.Act.Throw: if (Load > 1e-4f) { throwAt = ThrowTarget(); throwT = 0f; } break; // lands at the crosshair NOW (at most 3 m away)
            }
        }

        public DigOp OpHere(Dig2Tool t, Vector3 at, Vector2 throwDir, float levelTarget = 0f)
        {
            var op = new DigOp { Tool = t, At = new Vector2(at.x, at.z), Throw = throwDir, Depth = -1f };
            switch (t)
            {
                case Dig2Tool.Pick: op.Radius = PickRadius; op.Depth = PickDepth; break;
                case Dig2Tool.Shovel: op.Radius = ShovelRadius; op.Depth = ShovelDepth; op.Target = BladeCapacity; break;
                case Dig2Tool.Raise: op.Radius = ShapeRadius; op.Depth = RaiseVolume; break;
                default: op.Radius = BrushRadius; op.Target = levelTarget; break;
            }
            return op;
        }

        // what an op would do on the current ground (the ghost, and Do)
        public Plan PlanFor(DigOp op)
        {
            var s = settings;
            switch (op.Tool)
            {
                case Dig2Tool.Shovel:
                    if (op.Act == DigAct.Throw) return Dig2Rules.Throw(Fine.SnowField, op.At, Load, op.Radius > 0f ? op.Radius : s.shovel.pileRadius, s.shovel.thrownPacked, s.shovel.pressUnder ? s.shape.levelPackKeep : 0f, s.shovel.softLanding ? s.shovel.landSmooth : -1f, s.shovel.landRound, s.shovel.landCap);
                    if (op.Radius <= 0f) return Dig2Rules.Shovel(Fine.SnowField, op.At, op.Throw, s.shovel); // S0-DIG-2 one-shot (its checks)
                    return Dig2Rules.Scoop(Fine.SnowField, op.At, op.Radius, op.Depth, s.shovel.bowl, op.Target - Load, s.shovel.packedTake);
                case Dig2Tool.Pick:
                    return Dig2Rules.Pick(Fine.GroundField, Fine.SnowField, op.At, op.Throw, s.pick, op.Radius > 0f ? op.Radius : s.pick.radius, op.Depth > 0f ? op.Depth : s.pick.depth);
                case Dig2Tool.Raise: return Dig2Rules.Raise(Fine.GroundField, op.At, op.Radius, op.Depth > 0f ? op.Depth : s.shape.raiseVolume, s.pick, Soil);
                default: return Dig2Rules.Level(Fine.GroundField, Fine.SnowField, op.At, op.Radius, op.Target, op.Throw, s.shape, s.pick, Soil);
            }
        }

        // do an op now (a strike, a replay, the checks): plan, apply, slump, write the land grid's summary
        public Plan Do(DigOp op)
        {
            var p = PlanFor(op);
            if (p.Empty) return p;
            p.Apply();
            if (op.Tool == Dig2Tool.Shovel && op.Act == DigAct.Throw && p.Landed.Count > 0) FillPrints(p);
            if (op.Tool != Dig2Tool.Shovel && p.SoilGained + p.SoilSpent > 0f)
            {
                float r = (op.Tool == Dig2Tool.Pick ? (op.Radius > 0f ? op.Radius : settings.pick.radius) : op.Radius) + 1.2f;
                Dig2Rules.SlumpUntilStable(Fine.GroundField, op.At, r, settings.pick);
            }
            Fine.Commit();
            Soil = Mathf.Max(0f, Soil + p.NetSoil); SnowMoved += p.SnowTaken;
            if (op.Tool == Dig2Tool.Shovel && op.Radius > 0f) { if (op.Act == DigAct.Throw) Load = 0f; else Load += p.SnowTaken; }
            return p;
        }

        // SNOW-SMOTHER: a load fills the footprints it lands on first (the fine print layer on this ground, if there is one)
        SnowPrints prints; public int PrintsFilled { get; private set; }
        void FillPrints(Plan p)
        {
            if (!Fine.OnGrid || settings.shovel.fillPrints <= 0f) return;
            if (!prints || prints.Data != Fine.Data) { prints = null; foreach (var sp in FindObjectsByType<SnowPrints>(FindObjectsSortMode.None)) if (sp.Data == Fine.Data) prints = sp; }
            if (prints) PrintsFilled += prints.Fill(p.Landed, settings.shovel.fillPrints);
        }

        // the checks: do an op as a player strike (recorded, measured, with the feel)
        public Plan StrikeOp(DigOp op) => StrikeNow(op);

        Plan StrikeNow(DigOp op)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            int chunkRebuilds = H.Chunks.Rebuilds;
            H.Chunks.BeginTrack(); // SMOOTH-1: rebuild only the chunks this strike changed; the drift's queue keeps its budget
            var p = Do(op); LastPlan = p; Strikes++;
            LastRulesMs = (float)sw.Elapsed.TotalMilliseconds;
            H.Chunks.FlushTracked(); LastChunkMs = (float)sw.Elapsed.TotalMilliseconds - LastRulesMs;
            FineMesh.Flush(); LastFineMs = FineMesh.LastFlushMs;
            LastStrikeMs = (float)sw.Elapsed.TotalMilliseconds;
            LastChunksRebuilt = H.Chunks.Rebuilds - chunkRebuilds;
            int perChunk = H.Chunks.CellsPerChunk * H.Chunks.CellsPerChunk * 2;
            LastTris = LastChunksRebuilt * perChunk + FineMesh.LastTrisBuilt;
            if (!p.Empty) { Ops.Add(op); WorstStrikeMs = Mathf.Max(WorstStrikeMs, LastStrikeMs); }
            Physics.SyncTransforms();
            Feel(op, p);
            return p;
        }

        void Feel(DigOp op, Plan p)
        {
            var f = settings.feel; var at = new Vector3(op.At.x, Fine.SurfaceHeight(op.At.x, op.At.y), op.At.y);
            var toCam = (H.Camera.transform.position - at).normalized; var look = CurrentLook();
            if (p.Empty)
            {
                if (op.Tool == Dig2Tool.Level && p.Blocked == 0 && p.Limited == 0) { Say(p.NoSoil ? "no soil to fill with: dig with the pick first" : "flat here"); return; }
                if (p.HitRock || p.Blocked > 0) { Say("rock: the pick rings off it"); kick.Kick(f.pickNudge, f.nudgeTime, toCam); Throw(at, 4, look.rock, 3f, 0.06f); }
                else if (p.NoSoil) Say("no soil to put down: dig with the pick first");
                else if (p.Limited > 0) Say(op.Tool == Dig2Tool.Raise ? "as high as it goes here" : "as deep as it goes here");
                else if (op.Tool == Dig2Tool.Shovel) Say("no snow here");
                return;
            }
            if (op.Tool == Dig2Tool.Pick)
            {
                if (f.hitStop > 0f) { Time.timeScale = 0f; hitStopLeft = f.hitStop; }
                float big = Mathf.Clamp01((p.SoilGained + p.SnowTaken * 0.3f) / 0.08f);
                kick.Kick(f.pickNudge * (0.5f + 0.5f * big), f.nudgeTime, Vector3.down * 0.8f + toCam * 0.2f);
                var col = p.SoilGained > 0f ? GroundChunks.KindColour(look, p.Softest) : look.snow;
                Throw(at, Mathf.RoundToInt(f.pickDebris * (0.4f + 0.6f * big)), col, 3.2f, 0.07f);
                if (p.SnowTaken > 0f) Throw(at, 6, look.snow, 2.4f, 0.05f, p.PileAt);
                if (p.SnowOnly) Say("deep snow: the pick only throws snow (the shovel is quicker)");
                else if (p.HitRock) Say("mostly rock here");
            }
            else if (op.Tool == Dig2Tool.Shovel && op.Act == DigAct.Throw)
            {
                var blade = player.transform.position + player.transform.forward * 0.9f + Vector3.up * 0.9f;
                kick.Kick(f.shovelNudge, 0.1f, Vector3.down);
                Throw(blade, f.shovelDebris + 4, look.snow, 2f, 0.06f, p.PileAt);
            }
            else if (op.Tool == Dig2Tool.Shovel)
            {
                kick.Kick(f.shovelNudge, 0.1f, Vector3.down);
                if (op.Radius <= 0f) Throw(at, f.shovelDebris, look.snow, 2f, 0.05f, p.PileAt);
                else Throw(at, 3, look.snow, 1.2f, 0.04f);
            }
            else
            {
                kick.Kick(f.shovelNudge * 1.5f, 0.12f, Vector3.down);
                Throw(at, 5, look.frozenSoil, 1.5f, 0.05f);
                if (p.NoSoil) Say("out of soil");
            }
        }

        // ---------------- debris: plain cubes, thrown and fallen on the ground (no physics) ----------------
        sealed class Bit { public Transform T; public Renderer R; public Vector3 V; public float Life, Size; public bool Rest; }
        readonly List<Bit> bits = new List<Bit>(); int nextBit; MaterialPropertyBlock mpb;
        void Throw(Vector3 at, int n, Color col, float speed, float size, Vector2? toward = null, float flight = 0.55f)
        {
            mpb ??= new MaterialPropertyBlock();
            for (int k = 0; k < n; k++)
            {
                if (bits.Count < 80)
                {
                    var g = GameObject.CreatePrimitive(PrimitiveType.Cube); Destroy(g.GetComponent<Collider>()); g.name = "Debris";
                    g.transform.SetParent(root, false); var r = g.GetComponent<Renderer>(); if (toolMat) r.sharedMaterial = toolMat;
                    r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    bits.Add(new Bit { T = g.transform, R = r });
                }
                var b = bits[nextBit++ % bits.Count];
                var v = UnityEngine.Random.insideUnitSphere; v.y = Mathf.Abs(v.y) + 0.9f; v *= speed * UnityEngine.Random.Range(0.45f, 1f);
                if (toward.HasValue)
                {
                    // a lob that lands at `toward` after `flight` s: v = d/t + g t/2 (up), the drop from `at` to the ground there folded in
                    var d = new Vector3(toward.Value.x - at.x, 0f, toward.Value.y - at.z);
                    float drop = at.y - Fine.SurfaceHeight(toward.Value.x, toward.Value.y);
                    v = d / flight + Vector3.up * (7f * flight - drop / flight + UnityEngine.Random.Range(-0.4f, 0.4f)) + UnityEngine.Random.insideUnitSphere * 0.4f;
                }
                b.Size = size * UnityEngine.Random.Range(0.6f, 1.5f); b.Life = 1.4f; b.Rest = false; b.V = v;
                b.T.position = at + UnityEngine.Random.insideUnitSphere * 0.15f + Vector3.up * 0.06f;
                b.T.rotation = UnityEngine.Random.rotationUniform; b.T.localScale = Vector3.one * b.Size; b.T.gameObject.SetActive(true);
                mpb.SetColor("_BaseColor", Color.Lerp(col, Color.black, UnityEngine.Random.Range(0f, 0.2f))); b.R.SetPropertyBlock(mpb);
            }
        }
        void Debris()
        {
            float dt = Time.deltaTime;
            foreach (var b in bits)
            {
                if (!b.T.gameObject.activeSelf) continue;
                b.Life -= dt; if (b.Life <= 0f) { b.T.gameObject.SetActive(false); continue; }
                if (!b.Rest)
                {
                    b.V += Vector3.down * 14f * dt; var p = b.T.position + b.V * dt;
                    float floor = Fine.SurfaceHeight(p.x, p.z) + b.Size * 0.5f;
                    if (p.y < floor) { p.y = floor; if (b.V.y < -2f) { b.V = new Vector3(b.V.x * 0.3f, -b.V.y * 0.2f, b.V.z * 0.3f); } else b.Rest = true; }
                    b.T.position = p; b.T.Rotate(b.V * 40f * dt, Space.World);
                }
                if (b.Life < 0.4f) b.T.localScale = Vector3.one * b.Size * (b.Life / 0.4f);
            }
        }

        // ---------------- the aim ring, the throw spot, the level's cut-and-fill preview, the stake ----------------
        readonly List<Vector3> rv = new List<Vector3>(); readonly List<Color> rc = new List<Color>(); readonly List<int> rt = new List<int>();
        static readonly Color CutCol = new Color(1f, 0.55f, 0.2f), FillCol = new Color(0.35f, 0.65f, 1f), FlatCol = new Color(0.55f, 1f, 0.6f);

        // the level's target and what the patch under the brush needs (the HUD reads it; the preview draws it)
        public float PreviewTarget { get; private set; }
        void LevelPreview()
        {
            LevelOk = false; LevelWhy = ""; LevelCut = LevelFill = LevelFlat = 0f;
            if (Tool != Dig2Tool.Level || !HasAim) return;
            var at2 = new Vector2(AimPoint.x, AimPoint.z);
            LevelOk = Dig2Rules.LevelTarget(Mode, Stake, settings.level.stakeReach, at2, LevelSet, LevelTarget, Fine.GroundHeight(AimPoint.x, AimPoint.z), out float t, out LevelWhy);
            if (!LevelOk) return;
            PreviewTarget = t;
            Dig2Rules.CutFill(Fine.GroundField, at2, BrushRadius, t, out LevelCut, out LevelFill, out LevelFlat);
        }

        void Ghost()
        {
            bool shovelThrow = Tool == Dig2Tool.Shovel && (Load > 1e-4f || throwT >= 0f);
            ring.SetActive(!HideHud && Tool != Dig2Tool.Axe && (HasAim || shovelThrow)); disc.SetActive(!HideHud && HasAim && Tool == Dig2Tool.Level && LevelOk);
            StakeView();
            if (!HasAim && !shovelThrow) return;
            float R = Tool == Dig2Tool.Pick ? PickRadius : Tool == Dig2Tool.Shovel ? ShovelRadius : BrushRadius;
            Color col = Tool == Dig2Tool.Pick ? new Color(1f, 0.62f, 0.25f) : Tool == Dig2Tool.Shovel ? new Color(0.85f, 0.92f, 1f) : Tool == Dig2Tool.Raise ? new Color(0.55f, 0.8f, 1f) : FlatCol;
            if (Tool == Dig2Tool.Pick && HasAim && settings.pick.Hardness(Fine.Data.Kind(AimPoint.x, AimPoint.z)) <= 0f) col = new Color(1f, 0.25f, 0.2f);
            if (Tool == Dig2Tool.Level && !LevelOk) col = new Color(1f, 0.35f, 0.3f);
            if (!AimInReach) col = new Color(0.6f, 0.6f, 0.6f);
            col.a = AimInReach ? 0.8f : 0.4f;
            var c = new Vector2(AimPoint.x, AimPoint.z);
            if (shovelThrow) { c = throwT >= 0f ? throwAt : ThrowTarget(); R = PileRadius; col = new Color(1f, 1f, 1f, 0.85f); } // where the throw lands
            rv.Clear(); rc.Clear(); rt.Clear();
            RingOnSurface(c, R, 0.035f, col, 48);
            if (shovelThrow && HasAim && AimInReach) RingOnSurface(new Vector2(AimPoint.x, AimPoint.z), ShovelRadius, 0.025f, new Color(0.85f, 0.92f, 1f, 0.45f), 32);
            SetMesh(ringMesh);
            if (Tool == Dig2Tool.Level && LevelOk) CutFillPreview(new Vector2(AimPoint.x, AimPoint.z), BrushRadius, PreviewTarget);
        }

        void RingOnSurface(Vector2 c, float R, float half, Color col, int seg)
        {
            int b0 = rv.Count;
            for (int k = 0; k <= seg; k++)
            {
                float a = k * Mathf.PI * 2f / seg; var d = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                foreach (float rr in new[] { R - half, R + half })
                {
                    var q = c + d * rr;
                    rv.Add(new Vector3(q.x, Fine.SurfaceHeight(q.x, q.y) + 0.03f, q.y)); rc.Add(col);
                }
                if (k < seg) { int b = b0 + k * 2; rt.Add(b); rt.Add(b + 1); rt.Add(b + 2); rt.Add(b + 1); rt.Add(b + 3); rt.Add(b + 2); }
            }
        }
        void SetMesh(Mesh m)
        {
            m.Clear(); m.indexFormat = rv.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
            m.SetVertices(rv); m.SetColors(rc); m.SetTriangles(rt, 0); m.RecalculateBounds();
        }
        void Quad(Vector3 c, float h, Color col)
        {
            int b = rv.Count;
            rv.Add(c + new Vector3(-h, 0f, -h)); rv.Add(c + new Vector3(h, 0f, -h)); rv.Add(c + new Vector3(h, 0f, h)); rv.Add(c + new Vector3(-h, 0f, h));
            for (int k = 0; k < 4; k++) rc.Add(col);
            rt.Add(b); rt.Add(b + 2); rt.Add(b + 1); rt.Add(b); rt.Add(b + 3); rt.Add(b + 2);
        }

        // a flat sheet at the target height: orange where the ground stands above it (cut, drawn on the surface), blue where it
        // lies below (fill, drawn at the target height, floating), green where it is already flat; a white outline at the target
        void CutFillPreview(Vector2 c, float R, float target)
        {
            rv.Clear(); rc.Clear(); rt.Clear();
            float sp = Mathf.Max(settings.level.previewSpacing, R / 12f), h = sp * 0.42f;
            for (float z = -R; z <= R; z += sp) for (float x = -R; x <= R; x += sp)
            {
                if (x * x + z * z > R * R) continue;
                float wx = c.x + x, wz = c.y + z, g = Fine.GroundHeight(wx, wz), d = g - target;
                if (d > 0.03f) { var k = CutCol; k.a = Mathf.Lerp(0.35f, 0.75f, Mathf.Clamp01(d / 0.5f)); Quad(new Vector3(wx, Fine.SurfaceHeight(wx, wz) + 0.03f, wz), h, k); }
                else if (d < -0.03f) { var k = FillCol; k.a = Mathf.Lerp(0.3f, 0.7f, Mathf.Clamp01(-d / 0.5f)); Quad(new Vector3(wx, target + 0.01f, wz), h, k); }
                else { var k = FlatCol; k.a = 0.35f; Quad(new Vector3(wx, target + 0.02f, wz), h, k); }
            }
            int seg = Mathf.Clamp(Mathf.RoundToInt(R * 24f), 48, 160), b0 = rv.Count; var w = new Color(1f, 1f, 1f, 0.85f);
            for (int k = 0; k <= seg; k++)
            {
                float a = k * Mathf.PI * 2f / seg; var d = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
                rv.Add(new Vector3(c.x, target + 0.02f, c.y) + d * (R - 0.03f)); rc.Add(w);
                rv.Add(new Vector3(c.x, target + 0.02f, c.y) + d * (R + 0.03f)); rc.Add(w);
                if (k < seg) { int b = b0 + k * 2; rt.Add(b); rt.Add(b + 1); rt.Add(b + 2); rt.Add(b + 1); rt.Add(b + 3); rt.Add(b + 2); }
            }
            SetMesh(discMesh);
        }

        // the stake: a grey post driven into the ground with an orange band at its height; its reach drawn on the ground while levelling
        void StakeView()
        {
            if (!Stake.Planted) { if (stakeT) stakeT.gameObject.SetActive(false); reach.SetActive(false); return; }
            if (!stakeT)
            {
                stakeT = new GameObject("Stake").transform; stakeT.SetParent(root, false);
                Part(stakeT, new Vector3(0f, 0.6f, 0f), new Vector3(0.07f, 2.0f, 0.07f));          // the post, 1.6 m out of the ground
                var tip = GameObject.CreatePrimitive(PrimitiveType.Cube); Destroy(tip.GetComponent<Collider>()); tip.transform.SetParent(stakeT, false);
                tip.transform.localPosition = new Vector3(0f, 1.65f, 0.1f); tip.transform.localScale = new Vector3(0.02f, 0.18f, 0.22f); // a flag to see it from afar
                stakeBand = GameObject.CreatePrimitive(PrimitiveType.Cube).transform; Destroy(stakeBand.GetComponent<Collider>()); stakeBand.SetParent(stakeT, false);
                stakeBand.localScale = new Vector3(0.22f, 0.035f, 0.22f);
                var bandMat = new Material(toolMat ? toolMat : stakeBand.GetComponent<Renderer>().sharedMaterial); bandMat.SetColor("_BaseColor", new Color(1f, 0.45f, 0.1f));
                stakeBand.GetComponent<Renderer>().sharedMaterial = bandMat; tip.GetComponent<Renderer>().sharedMaterial = bandMat;
                if (toolMat) foreach (var r in stakeT.GetComponentsInChildren<Renderer>()) if (r.transform != stakeBand && r.transform != tip.transform) r.sharedMaterial = toolMat;
            }
            stakeT.gameObject.SetActive(true);
            stakeT.position = new Vector3(Stake.At.x, Stake.Base, Stake.At.y);
            stakeBand.localPosition = new Vector3(0f, Stake.Offset, 0f);
            bool show = Tool == Dig2Tool.Level && Mode == LevelMode.Stake; reach.SetActive(show);
            if (!show) return;
            rv.Clear(); rc.Clear(); rt.Clear();
            RingOnSurface(Stake.At, settings.level.stakeReach, 0.08f, new Color(1f, 0.55f, 0.2f, 0.5f), 160);
            SetMesh(reachMesh);
        }

        // ---------------- tools in the hand (grey boxes) ----------------
        Transform MakePick(Transform body)
        {
            var pv = new GameObject("Pick").transform; pv.SetParent(body, false); pv.localPosition = new Vector3(0.3f, 1.3f, 0.05f);
            Part(pv, new Vector3(0f, 0f, 0.45f), new Vector3(0.05f, 0.05f, 0.9f));
            Part(pv, new Vector3(0f, -0.02f, 0.9f), new Vector3(0.06f, 0.5f, 0.07f));   // the head across the handle
            Part(pv, new Vector3(0f, -0.3f, 0.86f), new Vector3(0.04f, 0.14f, 0.05f)); // the point
            return pv;
        }
        Transform MakeShovel(Transform body)
        {
            var pv = new GameObject("Shovel").transform; pv.SetParent(body, false); pv.localPosition = new Vector3(0.28f, 1.05f, 0.1f);
            Part(pv, new Vector3(0f, 0f, 0.5f), new Vector3(0.04f, 0.04f, 1.0f));
            Part(pv, new Vector3(0f, 0f, 1.12f), new Vector3(0.26f, 0.03f, 0.3f));
            // the snow on the blade (S0-DIG-3): grows with the load
            // LEVEL-PACK2: a white mound (not a grey slab) big enough to see over the shoulder from the normal camera
            var lump = GameObject.CreatePrimitive(PrimitiveType.Sphere); Destroy(lump.GetComponent<Collider>()); lump.name = "Load";
            lump.transform.SetParent(pv, false); lump.transform.localPosition = new Vector3(0f, 0.06f, 1.12f);
            var lm = new Material(toolMat ? toolMat : lump.GetComponent<Renderer>().sharedMaterial); lm.SetColor("_BaseColor", new Color(0.94f, 0.95f, 0.97f));
            if (lm.HasProperty("_Smoothness")) lm.SetFloat("_Smoothness", 0.15f);
            lump.GetComponent<Renderer>().sharedMaterial = lm; bladeLoad = lump.transform; lump.SetActive(false);
            return pv;
        }
        void Part(Transform parent, Vector3 at, Vector3 size)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube); Destroy(g.GetComponent<Collider>());
            g.transform.SetParent(parent, false); g.transform.localPosition = at; g.transform.localScale = size;
            if (toolMat) g.GetComponent<Renderer>().sharedMaterial = toolMat;
        }
        Vector3 shovelHome, pickHome;
        void ToolPose()
        {
            if (!pick) return;
            bool usePick = (swingT >= 0f ? swingTool : Tool) != Dig2Tool.Shovel && throwT < 0f;
            if (shovelHome == Vector3.zero) { shovelHome = shovel.localPosition; pickHome = pick.localPosition; }
            if (Hold || swingT >= 0f || throwT >= 0f || Load > 0f) lastUseT = Time.time;
            if (OnBack)
            {   // on the back: handle up, the blade's face to the back above the right shoulder, whichever tool is chosen
                pick.gameObject.SetActive(usePick); shovel.gameObject.SetActive(!usePick); if (bladeLoad) bladeLoad.gameObject.SetActive(false);
                var tl = usePick ? pick : shovel; tl.localPosition = new Vector3(-0.12f, 0.62f, -0.4f); tl.localRotation = Quaternion.Euler(-90f, 0f, -22f); return;
            }
            shovel.localPosition = shovelHome; pick.localPosition = pickHome;
            pick.gameObject.SetActive(usePick); shovel.gameObject.SetActive(!usePick);
            if (bladeLoad)
            {
                float k = BladeCapacity > 0f ? Mathf.Clamp01(Load / BladeCapacity) : 0f; bladeLoad.gameObject.SetActive(k > 0.01f && throwT < 0f);
                // LEVEL-PACK2: width 0.35 -> 0.9 m, height 0.22 -> 0.6 m with the load; it sits on the blade
                float wd = 0.35f + 0.55f * k, ht = 0.22f + 0.38f * k;
                bladeLoad.localScale = new Vector3(wd, ht, wd * 0.95f);
                bladeLoad.localPosition = new Vector3(0f, 0.015f + ht * 0.4f, 1.12f);
            }
            if (throwT >= 0f) // the toss: the blade comes up and forward
            {
                float k = Mathf.Clamp01(throwT / Mathf.Max(0.01f, settings.shovel.throwTime));
                shovel.localRotation = Quaternion.Euler(Mathf.Lerp(25f, -55f, k * k), 0f, 0f); return;
            }
            var t = swingT >= 0f ? swingTool : Tool; Timing(t, out var up, out var strike, out var back);
            float rest = usePick ? 30f : (Load > 1e-4f ? 0f : 25f), top = usePick ? -120f : -20f, hit = usePick ? 75f : 55f, a; // LEVEL-PACK2: a loaded blade is carried level, up where the camera sees it
            if (swingT < 0f) a = rest;
            else if (swingT < up) a = Mathf.Lerp(rest, top, Mathf.SmoothStep(0f, 1f, swingT / Mathf.Max(0.01f, up)));
            else if (swingT < up + strike) { float k = (swingT - up) / Mathf.Max(0.01f, strike); a = Mathf.Lerp(top, hit, k * k); }
            else a = Mathf.Lerp(hit, rest, Mathf.SmoothStep(0f, 1f, (swingT - up - strike) / Mathf.Max(0.01f, back)));
            (usePick ? pick : shovel).localRotation = Quaternion.Euler(a, 0f, usePick ? 0f : (swingT >= up ? -25f : 0f));
        }

        // ---------------- climbing out of a hole (there is no jump) ----------------
        float mantleT = -1f, mantleTime, stuckT; Vector3 mantleFrom, mantleTo, lastPos;
        public bool Mantling => mantleT >= 0f;
        void Mantle()
        {
            var t = player.transform;
            if (mantleT >= 0f)
            {
                mantleT += Time.deltaTime / mantleTime; float k = Mathf.SmoothStep(0f, 1f, Mathf.Min(1f, mantleT));
                var p = Vector3.Lerp(mantleFrom, mantleTo, k); p.y = Mathf.Lerp(mantleFrom.y, mantleTo.y, Mathf.Sqrt(Mathf.Min(1f, mantleT * 1.6f)));
                t.position = p;
                if (mantleT >= 1f) { mantleT = -1f; player.enabled = true; player.Place(mantleTo, t.eulerAngles.y); }
                return;
            }
            var move = player.Move; var pos = t.position;
            var dir = Quaternion.Euler(0f, player.Yaw, 0f) * new Vector3(move.x, 0f, move.y).normalized;
            float progress = Time.deltaTime > 0f ? Vector3.Dot(pos - lastPos, dir) / Time.deltaTime : 0f; lastPos = pos;
            // DIG2-MANTLE: blocked against the walker's own wanted speed (snow, slope, wind, load are already in it), not a fixed
            // 0.6 m/s; never while held back (a taut trunk); and only a real step close ahead, measured on the support, not the powder
            float wanted = Vector3.Dot(player.FlatVelocity, dir);
            if (move.sqrMagnitude < 0.25f || !MantleRules.Blocked(wanted, progress, BodyHold.HeldBack(player))) { stuckT = 0f; return; }
            stuckT += Time.deltaTime; if (stuckT < 0.25f) return;
            float here = player.SupportHeight(pos.x, pos.z);
            if (!MantleRules.FindStep(k => { var a = pos + dir * k; return player.SupportHeight(a.x, a.z) - here; }, player.Controller.slopeLimit, settings.pick.maxDepth + 1f, out float atK, out float rise)) return;
            var ahead = pos + dir * atK;
            mantleFrom = pos; mantleTo = new Vector3(ahead.x, here + rise + 0.05f, ahead.z); mantleT = 0f; mantleTime = 0.25f + 0.22f * rise; player.enabled = false; stuckT = 0f;
        }

        // ---------------- HUD ----------------
        void Say(string s) { Status = s; statusLeft = 1.8f; if (HideHud) Echo?.Invoke(s); }
        public System.Action<string> Echo; // AUDIT 12-17: with the dig panel hidden, its words (an axe miss, "too far") go to the host's top line
        public static string OptionName(GroundOption o) => o == GroundOption.A ? "A  0.5 m grid, rounded brush" : o == GroundOption.B ? "B  0.25 m grid everywhere" : "C  0.5 m grid + fine edit layer";

        GUIStyle st, hi, big;
        void OnGUI()
        {
            if (!Ready || HideHud || !GE.Survival.Core.OldHud.Tests) return;
            if (st == null)
            {
                st = new GUIStyle(GUI.skin.label) { fontSize = 15 }; st.normal.textColor = new Color(0.1f, 0.1f, 0.12f);
                hi = new GUIStyle(st) { fontStyle = FontStyle.Bold }; big = new GUIStyle(hi) { fontSize = 20 };
                if (!reviewOn) { st.normal.textColor = new Color(0.9f, 0.9f, 0.93f); hi.normal.textColor = Color.white; big.normal.textColor = Color.white; }
            }
            // JOB 3: in the one-grid scenes the centre top holds "feels like" + wind (y 18-100) and the scene messages (to y ~152);
            // the dig lines run up to ~700 px wide, so they start below that block instead of under it
            float x = 16f, y = OneGrid ? 160f : 10f;
            GUI.Label(new Rect(x, y, 700f, 28f), "Ground " + (OneGrid ? "one grid (0.5 m)" : OptionName(Option)), big); y += 30f;
            string[] names = { "1 shovel (snow)", "2 pick (ground)", "3 raise", "4 level" };
            for (int k = 0; k < names.Length; k++)
            {
                var s = (int)Tool == k ? hi : st; var size = s.CalcSize(new GUIContent(names[k]));
                if ((int)Tool == k) GUI.Box(new Rect(x - 4f, y - 1f, size.x + 8f, size.y + 2f), GUIContent.none);
                GUI.Label(new Rect(x, y, size.x + 4f, size.y), names[k], s); x += size.x + 16f;
            }
            y += 24f;
            string sizes = Big ? $"NEW sizes (x{settings.size.width:0.#} wide, x{settings.size.depth:0.#} deep)" : "OLD sizes";
            GUI.Label(new Rect(16f, y, 1100f, 22f), $"{sizes}    soil carried {Soil:0.00} m³    snow moved {SnowMoved:0.00} m³" + (Tool == Dig2Tool.Shovel ? $"    on the blade {Load:0.00}/{BladeCapacity:0.00} m³" : "") + (Tool == Dig2Tool.Raise || Tool == Dig2Tool.Level ? $"    brush {BrushRadius * 2f:0.0} m" : ""), st); y += 22f;
            if (Tool == Dig2Tool.Level)
            {
                string mode = Mode == LevelMode.Stake ? (Stake.Planted ? $"to the STAKE {Stake.Target:0.00} m ({Stake.Offset * 100f:+0;-0;0} cm), {(HasAim ? Vector2.Distance(Stake.At, new Vector2(AimPoint.x, AimPoint.z)) : 0f):0} of {settings.level.stakeReach:0} m" : "to the STAKE: none yet (E)") : (LevelSet ? $"to the FIRST HIT {LevelTarget:0.00} m" : "to the FIRST HIT (the first swing sets it)");
                GUI.Label(new Rect(16f, y, 1100f, 22f), "level " + mode + (LevelOk ? $"    this patch: cut {LevelCut:0.00} m³, fill {LevelFill:0.00} m³, {LevelFlat * 100f:0}% flat" : (LevelWhy != "" ? "    " + LevelWhy : "")), st); y += 22f;
            }
            GUI.Label(new Rect(16f, y, 1100f, 22f), $"last swing: {LastStrikeMs:0.0} ms (rules {LastRulesMs:0.0}, land {LastChunkMs:0.0}, fine {LastFineMs:0.0}), {LastTris} tris rebuilt    worst {WorstStrikeMs:0.0} ms", st); y += 22f;
            if (!string.IsNullOrEmpty(Status)) GUI.Label(new Rect(16f, y, 900f, 24f), Status, hi);
            if (ShowHelp && (!(H is IWindowSave) || ViewOptions.HelpShown)) // KEYS-1: H hides it with the snow rig's help
            {
                string help = "H help    WASD + mouse, Shift run, click to lock the cursor (Esc frees it).  Every swing lands where the crosshair is AT THE HIT\n" +
                              "1 shovel: press = one scoop, hold = a bigger load (up to 2-3 scoops) you carry, let go = throw to the crosshair (3 m max)\n" +
                              "2 pick: slow heavy swing, a round chunk of ground (thin snow is thrown aside, deep snow eats the swing)\n" +
                              $"3 raise: put the dug soil down    {WheelGate.SizeWord}: raise/level brush size\n" +
                              "4 level (cut gives soil, fill uses it; loose snow is packed flat in place):  T stake / first hit    E drive the stake in at the crosshair\n" +
                              $"      {WheelGate.SizeWord} while looking at the stake: its height +-5 cm    B large brush (8 m)\n" +
                              (OneGrid ? "G old / new tool sizes" : "G old / new tool sizes    F1 / F2 / F3 ground A / B / C    F5 save  F9 load    R start over    F8 review light");
                if (H is IWindowSave) help = help.Replace("T stake / first hit", "Y stake / first hit").Replace("H help    ", ""); // KEYS-1
                GUI.Box(new Rect(12f, Screen.height - 176f, 940f, 164f), GUIContent.none);
                var hs = new GUIStyle(st); hs.normal.textColor = Color.white;
                GUI.Label(new Rect(20f, Screen.height - 170f, 930f, 160f), help, hs);
            }
            float cx = Screen.width * 0.5f, cy = Screen.height * 0.5f;
            GUI.Label(new Rect(cx - 6f, cy - 11f, 14f, 22f), "+", AimInReach ? hi : st);
        }
    }
}
