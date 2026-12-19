using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Move
{
    // S0-MOVE: movement rules on the S0-CORE valley (SurvivalValley in the same scene), with the test course stamped in.
    // Three movers use the same rules: the player, a tall walker and a wheeled box; the two shuttle across the deep patch.
    // Keys: 1 lanes, 2 deep patch (wakes the shuttles), 3 ramps, 4 route start, 5 ice lane, 6 scoured side; P snowfall on/off; T game time x1/x60/x600;
    // R fresh course (forgets the paths); F8 review light (on at start); H help. WASD/Shift/mouse as S0-CORE. An autopilot (Drive) walks the checks.
    [DefaultExecutionOrder(-50)]
    public sealed class MoveRig : MonoBehaviour
    {
        [SerializeField] MoveSettings settings;
        [SerializeField] SurvivalValley valley;
        public MoveSettings Settings => settings;
        public SurvivalValley Valley => valley;
        // TERRAIN-1b: the ground the rig walks on: the valley (one fixed grid) or a host given by UseHost (TerrainOne, maybe a window)
        IGroundHost host;
        [SerializeField] MonoBehaviour hostRef; // a scene's host (TerrainOne), set by its scene maker
#if UNITY_EDITOR
        public void EditorSetHost(MonoBehaviour h, MoveSettings s) { hostRef = h; settings = s; OneScene = true; }
#endif
        public IGroundHost Host => host ?? (hostRef as IGroundHost) ?? (valley ? valley : null);
        bool OnValley => host == null && !(hostRef is IGroundHost) && valley;
        public void UseHost(IGroundHost h) { host = h; OneScene = true; bound = null; }
        public int ShiftsTaken { get; private set; }
#if UNITY_EDITOR
        public void EditorSet(MoveSettings s, SurvivalValley v) { settings = s; valley = v; } // the scene maker only
#endif

        public MoveCourse Course { get; private set; }
        public MovePack Pack { get; private set; }
        public SnowPrints Prints { get; private set; }
        public float WorstPrintsMs, WorstFlushMs; // one fine tile / the whole fine flush in one frame (S0-MOVE-4: budgeted)
        public float MinCamClear = float.PositiveInfinity; // lowest camera height over the drawn snow top while bound (the checks)
        public MoveBody PlayerBody { get; private set; }
        public Shuttle Tall { get; private set; }
        public Shuttle Box { get; private set; }
        public Shuttle Sledge { get; private set; }
        public uint CourseHash { get; private set; }
        public float BoundAt { get; private set; } // real time of the last bind (the checks tell Plays apart by it)
        public bool Ready { get; private set; }
        public bool Snowing; public bool ShowHelp = true; public float TimeScale = 1f;
        // S0-SNOW-MERGE: Survival_One uses only the body (sinking, packing, prints): no test course, no shuttles, no keys and no
        // path snowfall of its own (the snow rig's weather falls on the one layer). The scene maker sets it.
        public bool OneScene;
        public float GameHours { get; private set; }
        public float WorstFrameMs, WorstRebuildMs;

        GroundData bound; Transform root; float fallAcc, fallTimer; int seenRebuilds, seenPrints;

        // ---------------- binding ----------------
        void Update()
        {
            var H = Host;
            if (!settings || H == null || !H.Ready) return;
            if (H.Ground != bound) Bind();
            if (!OneScene) ReadKeys();
            Autopilot();
            if (!OneScene) Weather();
            if (Tall && Tall.isActiveAndEnabled) Tall.Tick(); if (Box && Box.isActiveAndEnabled) Box.Tick(); if (Sledge && Sledge.isActiveAndEnabled) Sledge.Tick();
            WorstFrameMs = Mathf.Max(WorstFrameMs, Time.unscaledDeltaTime * 1000f);
            if (Prints && H.Camera && H.Camera.enabled) { var cp = H.Camera.transform.position; MinCamClear = Mathf.Min(MinCamClear, cp.y - Prints.TopHeight(cp.x, cp.z)); }
            if (Prints && Prints.Rebuilds != seenPrints) { seenPrints = Prints.Rebuilds; WorstPrintsMs = Mathf.Max(WorstPrintsMs, Prints.LastRebuildMs); }
            if (Prints) { WorstFlushMs = Mathf.Max(WorstFlushMs, Prints.LastFlushMs); if (H.Camera) Prints.Focus = H.Camera.transform.position; }
            if (H.Chunks && H.Chunks.Rebuilds != seenRebuilds) { seenRebuilds = H.Chunks.Rebuilds; WorstRebuildMs = Mathf.Max(WorstRebuildMs, H.Chunks.LastRebuildMs); }
        }

        void Bind()
        {
            var H = Host;
            if (bound != null) bound.Shifted -= OnShifted;
            Ready = false; bound = H.Ground; BoundAt = Time.realtimeSinceStartup;
            if (root) Destroy(root.gameObject);
            root = new GameObject("Move").transform; root.SetParent(transform, false);
            Course = OneScene ? null : new MoveCourse(valley.Gen, valley.Ground);
            CourseHash = OneScene ? 0u : Course.Stamp();
            Sink = settings.sinkIntoLooseSnow;
            if (OnValley)
            {
                var g = valley.Settings.generation;
                valley.Chunks.SetCollideOnFirm(Sink, false); // Build below rebuilds every chunk anyway
                valley.Chunks.Build(valley.Ground, g.chunkSize, valley.Settings.look, valley.Settings.groundMaterial);
                IceSheen.Build(root, valley.Ground, settings.ground.bareUnder, settings.iceSheenMaterial);
            }
            else H.Chunks.SetCollideOnFirm(Sink); // the host drew its own chunks (rings, far land); only the collider rule changes. No ice sheen yet (TERRAIN-1b list)
            Pack = new MovePack(H.Ground);
            Prints = root.gameObject.AddComponent<SnowPrints>();
            Prints.Bind(H.Ground, H.Chunks, H.Look, H.GroundMaterial, settings.pack.fineDiv, (1f - settings.pack.density) / settings.pack.density);
            H.Camera.SnowTop = Prints.TopHeight;
            H.Ground.Shifted += OnShifted;

            var w = H.Player;
            PlayerBody = w.GetComponent<MoveBody>() ? w.GetComponent<MoveBody>() : w.gameObject.AddComponent<MoveBody>();
            if (settings.slope.walkCapDeg > 0f) { w.MinSlopeLimitDeg = settings.slope.walkCapDeg + 5f; w.ApplyBody(); } // SLOPE-50: the rules refuse, not the controller
            Plug(PlayerBody, w, settings.player, 0); // the player's walk/sprint/body come from the valley's walker settings (same numbers)
            if (!w.GetComponent<MoveAct>()) w.gameObject.AddComponent<MoveAct>(); // MOVE-1: climb (Space at a ledge) and dive (double-tap Space / Left Ctrl)
            if (!OneScene)
            {
                Tall = MakeMover(settings.tallWalker, 1, MoveCourse.TallU, settings.tallMaterial);
                Box = MakeMover(settings.box, 2, MoveCourse.BoxU, settings.boxMaterial);
                Sledge = MakeMover(settings.sledge, 3, MoveCourse.SledgeU, settings.boxMaterial);
                // the shuttles wait at the patch until it is visited (key 2, or the checks), so a fresh Play has packed nothing
                foreach (var sh in new[] { Tall, Box, Sledge }) sh.gameObject.SetActive(false);
            }
            GameHours = 0f; Snowing = false; WorstFrameMs = 0f; WorstRebuildMs = 0f; WorstPrintsMs = 0f; WorstFlushMs = 0f; seenPrints = 0; MinCamClear = float.PositiveInfinity; seenRebuilds = H.Chunks.Rebuilds;
            look = OnValley ? valley.GetComponentInChildren<SurvivalLook>() : null;
            SetReviewLight(reviewWanted);
            if (OneScene) { var sp = H.StartPoint; if (OnValley) Place(sp, 0f); Ready = true; Debug.Log("MOVE bound for the one scene (no course)"); return; }
            Spot(1);
            Ready = true;
            Debug.Log($"MOVE course stamped: hash {CourseHash:X8}; lanes z {MoveCourse.LaneZ0}..{MoveCourse.LaneZ1}, ramps from z {MoveCourse.RampZ0}, deep patch z {MoveCourse.PatchZ0}..{MoveCourse.PatchZ1}");
        }

        // ---------------- S0-MOVE-4: the review light (F8) ----------------
        SurvivalLook look; LookSettings reviewCopy; bool reviewWanted = true;
        public bool ReviewLight { get; private set; }
        void OnEnable() { if (settings) reviewWanted = settings.reviewLightOnStart; }
        public void SetReviewLight(bool on)
        {
            reviewWanted = on; ReviewLight = on;
            if (!look || !valley || valley.Ground == null) return;
            // a copy, so turning the sun with the camera never writes into the asset
            if (on && reviewCopy == null) reviewCopy = JsonUtility.FromJson<LookSettings>(JsonUtility.ToJson(settings.reviewLook));
            var ls = on ? reviewCopy : valley.Settings.look;
            look.Settings = ls; look.Apply();
            // the ground's and the fine layer's colours are in their vertices: draw them again in this look
            valley.Chunks.Build(valley.Ground, valley.Settings.generation.chunkSize, ls, valley.Settings.groundMaterial);
            if (Prints) Prints.SetLook(ls);
            Physics.SyncTransforms();
        }
        void LateUpdate() { using (pLate.Auto()) LateBody(); }
        static readonly Unity.Profiling.ProfilerMarker pLate = new("GE.MoveRig.Late");
        void LateBody()
        {
            // the sun from over the camera's shoulder, so the side we look at is lit (the look applies these after us)
            if (ReviewLight && reviewCopy != null && valley && valley.Camera)
            {
                var f = Vector3.ProjectOnPlane(valley.Camera.transform.forward, Vector3.up); if (f.sqrMagnitude < 1e-4f) f = Vector3.forward;
                reviewCopy.sunAngles = new Vector2(settings.reviewSunPitch, Quaternion.LookRotation(f).eulerAngles.y + settings.reviewSunYaw);
            }
        }

        void Plug(MoveBody b, Walker w, MoverSpec spec, int id)
        {
            b.Settings = settings; b.Spec = spec; b.Pack = Pack; b.Prints = Prints; b.Data = Host.Ground; b.Id = id; b.ResetStamina();
            w.Rules = b; w.SinkInLooseSnow = Sink;
        }

        Shuttle MakeMover(MoverSpec spec, int id, float u, Material mat)
        {
            var w = MakeBody(spec, id, mat, out var b);
            var s = w.gameObject.AddComponent<Shuttle>(); s.Init(this, w, b, u);
            return s;
        }
        // ENV-ALL: a walker that is not the player (an enemy or an animal stand-in): its own body and MoveBody rules from `spec`,
        // on this ground, fed by the same world as everyone (WalkerEnv). It goes nowhere unless told (Walker.Move / Yaw)
        public Walker MakeWalker(MoverSpec spec, Material mat = null) => MakeBody(spec, 1, mat ? mat : settings.tallMaterial, out _);
        Walker MakeBody(MoverSpec spec, int id, Material mat, out MoveBody b)
        {
            var go = new GameObject(spec.name); go.transform.SetParent(root, false);
            go.AddComponent<CharacterController>();
            var w = go.AddComponent<Walker>();
            w.Settings = new WalkerSettings { walkSpeed = spec.walkSpeed, sprintSpeed = spec.sprintSpeed, height = spec.height, radius = spec.radius, slopeLimitDeg = Mathf.Max(50f, settings && spec == settings.player ? settings.slope.walkCapDeg + 5f : 0f), stepOffset = Mathf.Min(0.4f, spec.height * 0.3f) };
            w.ApplyBody(); w.Ground = Host.Ground;
            var shape = GameObject.CreatePrimitive(id >= 2 ? PrimitiveType.Cube : PrimitiveType.Capsule); shape.name = "Body";
            Destroy(shape.GetComponent<Collider>()); shape.transform.SetParent(go.transform, false);
            shape.transform.localPosition = new Vector3(0f, spec.height * 0.5f, 0f);
            shape.transform.localScale = id == 3 ? new Vector3(spec.radius * 2f, spec.height, spec.radius * 3.2f) : id == 2 ? new Vector3(spec.radius * 2f, spec.height - spec.leg, spec.radius * 2.6f) : new Vector3(spec.radius * 2f, spec.height * 0.5f, spec.radius * 2f);
            if (id == 2) shape.transform.localPosition = new Vector3(0f, spec.leg + (spec.height - spec.leg) * 0.5f, 0f);
            if (mat) shape.GetComponent<Renderer>().sharedMaterial = mat;
            b = go.AddComponent<MoveBody>(); Plug(b, w, spec, id);
            return w;
        }

        // TERRAIN-1b: the window moved; the prints follow by themselves (SnowPrints), the pack's point lists are renumbered here
        // (ONE-WORLD-1 1b: nothing in the world moves).
        void OnShifted(int di, int dj) { ShiftsTaken++; if (Pack != null && bound != null) Pack.Shift(di, dj, bound.Nx, bound.Nz); }
        void OnDestroy() { if (bound != null) bound.Shifted -= OnShifted; }

        // ---------------- sinking (S0-MOVE-2) ----------------
        public bool Sink { get; private set; }
        // stand on firm support and sink into loose snow (on), or stand on the snow surface as S0-MOVE did (off); the checks flip it
        public void SetSink(bool on)
        {
            var H = Host; Sink = on; H.Chunks.SetCollideOnFirm(on);
            WorstRebuildMs = 0f; seenRebuilds = H.Chunks.Rebuilds; // a full switch is not a path rebuild; measure paths from here
            foreach (var w in new[] { H.Player, Tall ? Tall.Walker : null, Box ? Box.Walker : null, Sledge ? Sledge.Walker : null }) if (w) w.SinkInLooseSnow = on;
            Physics.SyncTransforms();
        }

        // ---------------- test spots ----------------
        public void Spot(int k)
        {
            var c = Course; Vector3 p; float yaw = 0f;
            switch (k)
            {
                case 2: p = c.At(MoveCourse.PlayerPatchU, MoveCourse.PatchZ0 - 6f); foreach (var sh in new[] { Tall, Box, Sledge }) if (sh && !sh.gameObject.activeSelf) { sh.gameObject.SetActive(true); sh.Restart(); } break;
                case 3: p = c.At(MoveCourse.Ramps[0].U, MoveCourse.RampZ0 - 4f); break;
                case 4: p = c.RouteA()[0]; break;
                case 5: p = c.At(MoveCourse.Lanes[5].U, MoveCourse.LaneZ0); break;
                case 6: p = c.RouteB()[4]; break;
                default: p = c.At(MoveCourse.Lanes[0].U, MoveCourse.LaneZ0); break;
            }
            Place(p, yaw);
        }
        public void Place(Vector3 p, float yaw)
        {
            Host.Player.Place(p, yaw); Host.Camera.ResetView(yaw); PlayerBody.ResetStamina();
        }

        void ReadKeys()
        {
            var kb = Keyboard.current; if (kb == null || Driving) return;
            if (kb.digit1Key.wasPressedThisFrame) Spot(1); if (kb.digit2Key.wasPressedThisFrame) Spot(2); if (kb.digit3Key.wasPressedThisFrame) Spot(3);
            if (kb.digit4Key.wasPressedThisFrame) Spot(4); if (kb.digit5Key.wasPressedThisFrame) Spot(5); if (kb.digit6Key.wasPressedThisFrame) Spot(6);
            if (kb.pKey.wasPressedThisFrame) Snowing = !Snowing;
            if (kb.tKey.wasPressedThisFrame) TimeScale = TimeScale < 2f ? 60f : TimeScale < 100f ? 600f : 1f;
            if (kb.rKey.wasPressedThisFrame) valley.Rebuild();
            if (kb.hKey.wasPressedThisFrame) ShowHelp = !ShowHelp;
            if (kb.f8Key.wasPressedThisFrame) SetReviewLight(!ReviewLight);
        }

        // ---------------- snowfall on the paths ----------------
        void Weather()
        {
            float gameDt = Time.deltaTime * TimeScale; GameHours += gameDt / 3600f;
            if (!Snowing) return;
            fallAcc += settings.pack.fallCmPerHour / 100f * gameDt / 3600f;
            if ((fallTimer += Time.deltaTime) < 1f) return; // in steps, not every frame (each step redraws the paths' chunks)
            fallTimer = 0f; Pack.Fall(fallAcc); fallAcc = 0f;
        }
        public void SnowFor(float hours) { Pack.Fall(settings.pack.fallCmPerHour / 100f * hours); GameHours += hours; }

        // ---------------- autopilot (the checks; also handy to watch) ----------------
        public sealed class Run
        {
            public string Name; public float Time, Dist, Spent, MinStamina = float.MaxValue, ExhaustedTime, T95 = -1f, MaxSpeed, MaxSlide, StopDist = -1f;
            public float LooseSum, EffortSum, MaxSide; public int Frames; // S0-MOVE-4: mean loose read and effort; most it strayed off its line, m
            public float MeanLoose => Frames > 0 ? LooseSum / Frames : 0f; public float MeanEffort => Frames > 0 ? EffortSum / Frames : 0f;
            public bool Refused, Scramble, Slid, TimedOut, Done; public float TopSpeed; public Vector3 From, EndAt;
        }
        public Run Current { get; private set; }
        public bool Driving => Current != null && !Current.Done;
        Vector3[] route; int next; bool sprintRun, stopPhase; float limit; Vector3 lastPos; float topWanted;

        public Run Drive(string name, Vector3[] points, bool sprint = false, float maxSeconds = 600f, bool measureStop = false)
        {
            route = points; next = 0; sprintRun = sprint; limit = maxSeconds; stopPhase = false; measuringStop = measureStop;
            var w = DriveWalker; var inp = DriveInput; if (inp) inp.enabled = false; PlayerBody.ResetStamina();
            lastPos = w.transform.position; topWanted = (sprint ? settings.player.sprintSpeed : settings.player.walkSpeed);
            Current = new Run { Name = name, From = lastPos };
            return Current;
        }
        bool measuringStop; Vector3 stopFrom;

        void Autopilot()
        {
            var r = Current; if (r == null || r.Done) return;
            var w = DriveWalker; if (!w) return; var p = w.transform.position; var b = PlayerBody;
            float dt = Time.deltaTime; r.Time += dt;
            var d = p - lastPos; d.y = 0f; if (d.magnitude < 3f) r.Dist += d.magnitude; lastPos = p;
            float sp = w.FlatVelocity.magnitude; r.MaxSpeed = Mathf.Max(r.MaxSpeed, sp);
            if (r.T95 < 0f && sp >= 0.95f * topWanted * Mathf.Max(0.05f, b.SpeedShare) && !stopPhase) r.T95 = r.Time;
            r.MinStamina = Mathf.Min(r.MinStamina, b.Stamina); if (b.Exhausted) r.ExhaustedTime += dt;
            r.Refused |= b.Refused; r.Scramble |= b.Scramble; if (b.Sliding) { r.Slid = true; r.MaxSlide = Mathf.Max(r.MaxSlide, sp); }
            r.Spent = b.StaminaSpent;
            if (!stopPhase && next < route.Length)
            {
                r.Frames++; r.LooseSum += b.Loose; r.EffortSum += b.Effort;
                var a = next > 0 ? route[next - 1] : r.From; var e = route[next] - a; e.y = 0f; var q = p - a; q.y = 0f;
                if (e.sqrMagnitude > 1e-4f) r.MaxSide = Mathf.Max(r.MaxSide, Vector3.Cross(e.normalized, q).magnitude);
            }
            if (stopPhase)
            {
                w.Move = Vector2.zero; w.Sprint = false;
                if (sp < 0.05f) { var e = p - stopFrom; e.y = 0f; r.StopDist = e.magnitude; Finish(r, p); }
                else if (r.Time > limit) { r.TimedOut = true; Finish(r, p); }
                return;
            }
            while (next < route.Length)
            {
                var to = route[next] - p; to.y = 0f;
                if (to.magnitude > 0.8f) break;
                next++;
            }
            if (next >= route.Length || r.Time > limit)
            {
                r.TimedOut = next < route.Length;
                if (measuringStop && !r.TimedOut) { stopPhase = true; stopFrom = p; r.TopSpeed = sp; return; }
                w.Move = Vector2.zero; Finish(r, p); return;
            }
            var t = route[next] - p; t.y = 0f;
            w.Yaw = Mathf.Atan2(t.x, t.z) * Mathf.Rad2Deg; w.Move = new Vector2(0f, 1f); w.Sprint = sprintRun;
            var cam = DriveCamera; if (cam) cam.Yaw = Mathf.LerpAngle(cam.Yaw, w.Yaw, 0.1f);
        }
        void Finish(Run r, Vector3 p) { r.Done = true; r.EndAt = p; var w = DriveWalker; if (w) { w.Move = Vector2.zero; w.Sprint = false; } }
        public void StopDriving() { if (Current != null) Current.Done = true; var w = DriveWalker; if (w) w.Move = Vector2.zero; var inp = DriveInput; if (inp) inp.enabled = true; }
        // Coder 4 (12-17): Drive on any ground host (the river-land scene has no old valley rig): the walker and camera are the host's,
        // the input the WalkerInput that drives that walker (the valley's when on the valley)
        Walker DriveWalker => Host != null ? Host.Player : null;
        FollowCamera DriveCamera => Host != null ? Host.Camera : null;
        WalkerInput driveInput;
        WalkerInput DriveInput
        {
            get
            {
                var w = DriveWalker; if (!w) return null;
                if (driveInput && driveInput.Walker == w) return driveInput;
                if (OnValley && valley.Input) return driveInput = valley.Input;
                foreach (var i in FindObjectsByType<WalkerInput>(FindObjectsInactive.Include)) if (i.Walker == w) return driveInput = i;
                return null;
            }
        }

        // ---------------- HUD (test only) ----------------
        void OnGUI()
        {
            if (!Ready || PlayerBody == null || OneScene) return; // Survival_One draws its own help
            var b = PlayerBody; var w = valley.Player;
            GUI.color = Color.white;
            var box = new Rect(12, 12, 470, ShowHelp ? 300 : 190);
            GUI.Box(box, GUIContent.none);
            float y = 18;
            void Line(string s) { GUI.Label(new Rect(20, y, 350, 22), s); y += 19; }
            Line($"speed {w.FlatVelocity.magnitude:0.00} m/s   ({b.SpeedShare * 100f:0}% of a walk)");
            Line($"snow under the feet: loose {b.Loose * 100f:0} cm, packed {b.Packed * 100f:0} cm  (x{b.Ratio:0.00} leg){(b.Plough > 0.01f ? $"  plough {b.Plough * 100f:0}%" : "")}");
            Line($"sunk {b.Sunk * 100f:0} cm into loose snow{(Sink ? "" : "  (sinking OFF)")}   ground {b.Kind}{(b.OnIce ? " - ICE" : "")}");
            Line($"slope {b.SlopeDeg:0} deg  fall line {b.FallDeg:0} deg");
            Line($"effort {b.Effort:0.0}{(b.Sprinting ? "  SPRINT" : "")}{(b.Scramble ? "  SCRAMBLE" : "")}{(b.Refused ? "  TOO STEEP" : "")}{(b.Sliding ? "  SLIDING" : "")}");
            GUI.Label(new Rect(20, y, 80, 22), "stamina");
            GUI.Box(new Rect(90, y + 3, 250, 14), GUIContent.none);
            GUI.color = b.Exhausted ? new Color(1f, 0.35f, 0.3f) : new Color(0.85f, 0.9f, 1f);
            GUI.DrawTexture(new Rect(91, y + 4, 248 * b.Stamina / settings.stamina.max, 12), Texture2D.whiteTexture);
            GUI.color = Color.white; y += 19;
            if (b.Exhausted) Line("EXHAUSTED: slow walk until 30% - standing still refills fastest");
            Line($"snowfall {(Snowing ? "ON" : "off")}  time x{TimeScale:0}  game {GameHours:0.00} h   path points {Pack.Points}");
            if (Tall && Box) Line($"deep patch crossings: tall walker {Tall.LastCrossing}   box {Box.LastCrossing}{(Sledge ? $"   sledge {Sledge.LastCrossing}" : "")}");
            if (ShowHelp)
            {
                y += 6;
                Line("1 lanes  2 deep patch  3 ramps  4 routes  5 ice  6 scoured side");
                Line($"P snowfall   T time x1/x60/x600   R fresh course   F8 review light {(ReviewLight ? "ON" : "off")}   H help");
                Line("lanes, left to right: firm, rock, 15, 45, 75 cm, ice");
                Line("ramps: 10, 20, 30, 40 deg (10 cm snow), 10 deg ice (glossy = bare ice)");
            }
        }
    }

    // A mover that walks back and forth across the deep patch on its own line and times each crossing (25 m).
    public sealed class Shuttle : MonoBehaviour
    {
        public Walker Walker; public MoveBody Body; MoveRig rig; float u; bool north = true; float enterT = -1f, stuckT; Vector3 lastP;
        public string LastCrossing = "-"; public readonly List<float> Crossings = new List<float>(); public string Stuck = "";
        public float A => MoveCourse.PatchZ0 - 8f; public float B => MoveCourse.PatchZ1 + 8f;

        public void Init(MoveRig r, Walker w, MoveBody b, float line) { rig = r; Walker = w; Body = b; u = line; Restart(); }
        public void Restart()
        {
            north = true; enterT = -1f; stuckT = 0f; Crossings.Clear(); LastCrossing = "-"; Stuck = "";
            Walker.Place(rig.Course.At(u, A), 0f); lastP = Walker.transform.position;
        }
        public void Tick()
        {
            var p = Walker.transform.position; float goal = north ? B : A;
            var to = rig.Course.At(u, goal) - p; to.y = 0f;
            if (to.magnitude < 1.2f) { north = !north; return; }
            // aim at the line a few m ahead, so it stays on it
            float z = Mathf.MoveTowards(p.z, goal, 3f); var aim = rig.Course.At(u, z) - p; aim.y = 0f;
            Walker.Yaw = Mathf.Atan2(aim.x, aim.z) * Mathf.Rad2Deg; Walker.Move = new Vector2(0f, 1f);
            bool inside = p.z > MoveCourse.PatchZ0 && p.z < MoveCourse.PatchZ1;
            if (inside && enterT < 0f) enterT = Time.time;
            if (!inside && enterT >= 0f)
            {
                float t = Time.time - enterT; enterT = -1f;
                if (t > 1f) { Crossings.Add(t); LastCrossing = $"{t:0.0} s (#{Crossings.Count})"; }
            }
            // stuck: no progress for 12 s -> turn back (a box in deep snow)
            if ((p - lastP).sqrMagnitude > 1f) { lastP = p; stuckT = 0f; }
            else if ((stuckT += Time.deltaTime) > 12f) { Stuck = $"stuck at z {p.z - MoveCourse.PatchZ0:0.0} m into the patch (loose {Body.Loose * 100f:0} cm = x{Body.Ratio:0.0} its clearance)"; LastCrossing = "STUCK"; north = !north; stuckT = 0f; enterT = -1f; }
        }
    }

    // Bare ice reads before you step on it: a glossy, slightly darker sheet drawn just over every cell whose four corners are bare ice
    // (no snow on it). Plain mesh, no collider, built once per course (the test never changes ice).
    public static class IceSheen
    {
        public static int Build(Transform parent, GroundData d, float bareUnder, Material mat)
        {
            if (!mat) return 0;
            var vs = new List<Vector3>(); var ns = new List<Vector3>(); var tris = new List<int>(); int cells = 0;
            bool Bare(int i, int j) => d.KindAt(i, j) == GroundKind.Ice && d.LooseAt(i, j) < bareUnder;
            for (int j = 0; j < d.Nz - 1; j++) for (int i = 0; i < d.Nx - 1; i++)
            {
                if (!Bare(i, j) || !Bare(i + 1, j) || !Bare(i, j + 1) || !Bare(i + 1, j + 1)) continue;
                int a = vs.Count;
                foreach (var (ii, jj) in new[] { (i, j), (i + 1, j), (i, j + 1), (i + 1, j + 1) })
                { var p = d.PointAt(ii, jj); p.y += 0.012f; vs.Add(p); ns.Add(d.SurfaceNormal(p.x, p.z)); }
                tris.Add(a); tris.Add(a + 2); tris.Add(a + 1); tris.Add(a + 1); tris.Add(a + 2); tris.Add(a + 3); cells++;
            }
            if (cells == 0) return 0;
            var mesh = new Mesh { name = "Ice sheen", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            mesh.SetVertices(vs); mesh.SetNormals(ns); mesh.SetTriangles(tris, 0); mesh.RecalculateBounds();
            var go = new GameObject("Ice sheen"); go.transform.SetParent(parent, false);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var r = go.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            go.AddComponent<MeshOwner>().Mesh = mesh;
            return cells;
        }
    }
    // destroys a runtime mesh with its object (leaving Play leaves nothing behind)
    public sealed class MeshOwner : MonoBehaviour { public Mesh Mesh; void OnDestroy() { if (Mesh) Destroy(Mesh); } }
}
