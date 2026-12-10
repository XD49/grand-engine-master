using System;
using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Dig2
{
    // One thing the player did, kept so a switch of the ground option can do it all again on the new grid (same spot, same tools).
    [Serializable]
    public struct DigOp
    {
        public Dig2Tool Tool; public Vector2 At; public Vector2 Throw; public float Radius, Target, Depth;
    }

    // S0-DIG-2: snow (shovel) and ground (pick) on three ground options, switched live. On the S0-CORE valley (SurvivalValley in
    // the same scene). Keys: 1 shovel, 2 pick, 3 raise, 4 level; F1/F2/F3 ground option A/B/C (your work is done again on the new
    // grid); R start over; F8 review light; H help. Hold the left mouse to keep swinging; wheel = raise/level brush size.
    [DefaultExecutionOrder(-50)]
    public sealed class Dig2Rig : MonoBehaviour
    {
        [SerializeField] Dig2Settings settings;
        [SerializeField] SurvivalValley valley;
        public Dig2Settings Settings => settings;
        public SurvivalValley Valley => valley;
#if UNITY_EDITOR
        public void EditorSet(Dig2Settings s, SurvivalValley v) { settings = s; valley = v; } // the scene maker only
#endif

        [Header("State (read only, or set by the checks)")]
        public GroundOption Option;
        public Dig2Tool Tool = Dig2Tool.Pick;
        public float ShapeRadius;
        public bool UseInput = true, Hold, ShowHelp = true;
        public bool HasAimOverride; public Vector3 AimOverride;
        public float Soil, SnowMoved;
        public int Swings, Strikes;
        public bool HasAim, AimInReach; public Vector3 AimPoint;
        public bool LevelSet; public float LevelTarget;
        public string Status = ""; float statusLeft;
        public bool Ready { get; private set; }
        public float BoundAt { get; private set; }
        public FineGround Fine { get; private set; }
        public FineMesh FineMesh { get; private set; }
        public Plan LastPlan { get; private set; }
        public readonly List<DigOp> Ops = new List<DigOp>();

        // the cost of the last strike, all in its frame (measures)
        public float LastRulesMs, LastChunkMs, LastFineMs, LastStrikeMs, WorstStrikeMs; public int LastTris, LastChunksRebuilt;
        public float ReplayMs { get; private set; }
        public float WorstFrameMs;

        GroundData bound; Transform root; ValleySettings runtimeValley; GE.Survival.Dig.CameraKick kick; Walker player;
        float swingT = -1f; bool struck; Vector3 swingAt; Vector2 swingThrow; Dig2Tool swingTool;
        float hitStopLeft; bool reviewOn; LookSettings reviewCopy;
        bool havePose; Vector3 keepPos; float keepYaw, keepCamYaw, keepCamPitch;
        Transform pick, shovel; Material toolMat;
        Mesh ringMesh, discMesh; GameObject ring, disc; Material ringMat, discMat;

        // ---------------- start, options ----------------
        void Start()
        {
            if (!settings || !valley) { Debug.LogError("Dig2Rig: settings or valley missing"); enabled = false; return; }
            ShapeRadius = settings.shape.radius; reviewOn = settings.reviewLightOnStart;
            runtimeValley = Instantiate(valley.Settings); // a copy: the cell size changes live, the asset is never written
            valley.UseSettings(runtimeValley);
            root = new GameObject("Dig2").transform; root.SetParent(transform, false);
            toolMat = settings.toolMaterial;
            ringMesh = new Mesh { name = "Aim ring" }; ringMesh.MarkDynamic(); discMesh = new Mesh { name = "Level disc" }; discMesh.MarkDynamic();
            ringMat = new Material(settings.ghostMaterial); discMat = new Material(settings.ghostMaterial);
            ring = MeshObject("Aim ring", ringMesh, ringMat); disc = MeshObject("Level height", discMesh, discMat);
            SetOption(settings.startOption);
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
            foreach (var o in new UnityEngine.Object[] { ringMesh, discMesh, ringMat, discMat, runtimeValley }) if (o) Destroy(o);
        }
        void OnDisable() { if (Time.timeScale == 0f) Time.timeScale = 1f; }

        // switch the ground option: the valley is made again with that grid and everything done so far is done again on it
        public void SetOption(GroundOption o)
        {
            if (Ready && player) { havePose = true; keepPos = player.transform.position; keepYaw = player.transform.eulerAngles.y; keepCamYaw = valley.Camera.Yaw; keepCamPitch = valley.Camera.Pitch; }
            Option = o; Ready = false;
            runtimeValley.generation.cellSize = settings.CellFor(o);
            runtimeValley.look.snowCoverDepth = settings.snowCoverDepth;
            valley.Rebuild();
        }

        public void StartOver() { Ops.Clear(); havePose = Ready; if (Ready) { keepPos = player.transform.position; keepYaw = player.transform.eulerAngles.y; keepCamYaw = valley.Camera.Yaw; keepCamPitch = valley.Camera.Pitch; } SetOption(Option); }

        void Bind()
        {
            bound = valley.Ground; BoundAt = Time.realtimeSinceStartup; player = valley.Player;
            if (FineMesh) Destroy(FineMesh.gameObject);
            Fine = new FineGround(bound, settings.DivFor(Option), Option == GroundOption.C);
            var fm = new GameObject("Fine layer"); fm.transform.SetParent(root, false);
            FineMesh = fm.AddComponent<FineMesh>();
            ApplyLook(false);
            FineMesh.Bind(Fine, valley.Chunks, CurrentLook(), runtimeValley.groundMaterial, settings.snowCoverDepth);
            player.Ground = new Dig2Ground(Fine);
            valley.Camera.SnowTop = Fine.SurfaceHeight;
            if (!kick) kick = valley.Camera.gameObject.AddComponent<Dig.CameraKick>();
            if (!pick) { pick = MakePick(player.transform); shovel = MakeShovel(player.transform); }
            Soil = 0f; SnowMoved = 0f; swingT = -1f; LevelSet = false; WorstStrikeMs = 0f; WorstFrameMs = 0f;
            var sw = System.Diagnostics.Stopwatch.StartNew();
            foreach (var op in Ops) Do(op);
            valley.Chunks.Flush(); FineMesh.Flush();
            ReplayMs = (float)sw.Elapsed.TotalMilliseconds;
            if (havePose) { player.Place(keepPos, keepYaw); valley.Camera.Yaw = keepCamYaw; valley.Camera.Pitch = keepCamPitch; }
            Physics.SyncTransforms();
            Ready = true;
            Debug.Log($"DIG2 option {Option}: cell {bound.Cell} m, fine {Fine.Fine:0.000} m (owns ground {Fine.OwnsGround}), {Ops.Count} ops done again in {ReplayMs:0} ms");
        }

        // ---------------- review light ----------------
        LookSettings CurrentLook() => reviewOn ? (reviewCopy ??= JsonUtility.FromJson<LookSettings>(JsonUtility.ToJson(settings.reviewLook))) : runtimeValley.look;
        public bool ReviewLight => reviewOn;
        public void SetReviewLight(bool on) { reviewOn = on; if (Ready) ApplyLook(true); }
        void ApplyLook(bool rehook)
        {
            var ls = CurrentLook(); ls.snowCoverDepth = settings.snowCoverDepth;
            var look = valley.GetComponentInChildren<SurvivalLook>(); if (look) { look.Settings = ls; look.Apply(); }
            valley.Chunks.Build(valley.Ground, runtimeValley.generation.chunkSize, ls, runtimeValley.groundMaterial);
            if (rehook && FineMesh) { FineMesh.Rehook(valley.Chunks); FineMesh.SetLook(ls, settings.snowCoverDepth); for (int j = 0; j < bound.Nz; j++) for (int i = 0; i < bound.Nx; i++) if (Fine.IsHidden(i, j)) valley.Chunks.Touch(i, j); valley.Chunks.Flush(); }
            Physics.SyncTransforms();
        }

        // ---------------- the frame ----------------
        void Update()
        {
            if (hitStopLeft > 0f) { hitStopLeft -= Time.unscaledDeltaTime; if (hitStopLeft <= 0f) Time.timeScale = 1f; }
            if (!valley || !valley.Ready) return;
            if (valley.Ground != bound) Bind();
            if (!Ready) return;
            ShapeRadius = Mathf.Clamp(ShapeRadius, settings.shape.minRadius, settings.shape.maxRadius);
            if (UseInput) ReadInput();
            Aim();
            SwingUpdate();
            Debris();
            Mantle();
            if (statusLeft > 0f && (statusLeft -= Time.unscaledDeltaTime) <= 0f) Status = "";
            if (Time.unscaledDeltaTime < 0.5f) WorstFrameMs = Mathf.Max(WorstFrameMs, Time.unscaledDeltaTime * 1000f);
        }

        void LateUpdate()
        {
            if (!Ready) return;
            if (reviewOn && reviewCopy != null && valley.Camera)
            {
                var f = Vector3.ProjectOnPlane(valley.Camera.transform.forward, Vector3.up); if (f.sqrMagnitude < 1e-4f) f = Vector3.forward;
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
            bool locked = Cursor.lockState == CursorLockMode.Locked;
            if (kb != null)
            {
                if (kb.digit1Key.wasPressedThisFrame) SelectTool(Dig2Tool.Shovel);
                if (kb.digit2Key.wasPressedThisFrame) SelectTool(Dig2Tool.Pick);
                if (kb.digit3Key.wasPressedThisFrame) SelectTool(Dig2Tool.Raise);
                if (kb.digit4Key.wasPressedThisFrame) SelectTool(Dig2Tool.Level);
                if (kb.f1Key.wasPressedThisFrame) SetOption(GroundOption.A);
                if (kb.f2Key.wasPressedThisFrame) SetOption(GroundOption.B);
                if (kb.f3Key.wasPressedThisFrame) SetOption(GroundOption.C);
                if (kb.rKey.wasPressedThisFrame) StartOver();
                if (kb.f8Key.wasPressedThisFrame) SetReviewLight(!reviewOn);
                if (kb.hKey.wasPressedThisFrame) ShowHelp = !ShowHelp;
            }
            if (mouse == null) return;
            float wheel = mouse.scroll.ReadValue().y;
            if (Mathf.Abs(wheel) > 0.01f && locked && Tool >= Dig2Tool.Raise)
                ShapeRadius = Mathf.Clamp(ShapeRadius + 0.1f * Mathf.Sign(wheel), settings.shape.minRadius, settings.shape.maxRadius);
            bool down = mouse.leftButton.isPressed && locked;
            if (mouse.leftButton.wasPressedThisFrame && !locked) pressed = false;
            bool clicked = down && !pressed; pressed = down;
            if (Tool == Dig2Tool.Level && clicked) SetLevelHere();
            if (!down) LevelSet = false;
            Hold = down;
        }

        public void SelectTool(Dig2Tool t) { Tool = t; LevelSet = false; Hold = false; }
        public void SetLevelHere()
        {
            if (!HasAim) return;
            LevelTarget = Fine.GroundHeight(AimPoint.x, AimPoint.z); LevelSet = true; Say($"level to {LevelTarget:0.00} m");
        }

        // ---------------- aim ----------------
        static readonly RaycastHit[] hits = new RaycastHit[16];
        void Aim()
        {
            var chest = player.transform.position + Vector3.up * 1.2f;
            if (HasAimOverride) { HasAim = true; AimPoint = AimOverride; AimInReach = Vector3.Distance(chest, AimPoint) <= settings.feel.reach; return; }
            var ray = valley.Camera.Cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
            int n = Physics.RaycastNonAlloc(ray, hits, 60f, ~0, QueryTriggerInteraction.Ignore);
            float best = float.MaxValue; HasAim = false;
            for (int k = 0; k < n; k++)
            {
                var h = hits[k]; if (h.distance >= best) continue;
                if (h.transform == player.transform || h.transform.IsChildOf(player.transform)) continue;
                best = h.distance; AimPoint = h.point; HasAim = true;
            }
            AimInReach = HasAim && Vector3.Distance(chest, AimPoint) <= settings.feel.reach;
        }

        // ---------------- the swing ----------------
        void Timing(Dig2Tool t, out float up, out float strike, out float back)
        {
            var f = settings.feel;
            if (t == Dig2Tool.Pick) { up = f.pickWindUp; strike = f.pickStrike; back = f.pickRecover; }
            else if (t == Dig2Tool.Shovel) { up = f.shovelWindUp; strike = f.shovelStrike; back = f.shovelRecover; }
            else { up = f.shapeWindUp; strike = f.shapeStrike; back = f.shapeRecover; }
        }
        public float SwingSeconds(Dig2Tool t) { Timing(t, out var a, out var b, out var c); return a + b + c; }

        void SwingUpdate()
        {
            if (swingT < 0f)
            {
                if (!Hold) return;
                if (!HasAim || !AimInReach) { if (HasAim) Say("too far"); return; }
                if (Tool == Dig2Tool.Level && !LevelSet) SetLevelHere();
                swingT = 0f; struck = false; swingAt = AimPoint; swingTool = Tool; Swings++;
                var right = valley.Camera.transform.right; swingThrow = new Vector2(right.x, right.z).normalized;
                if (swingThrow.sqrMagnitude < 0.5f) swingThrow = Vector2.right;
            }
            var to = swingAt - player.transform.position; to.y = 0f;
            if (to.sqrMagnitude > 0.01f) player.transform.rotation = Quaternion.RotateTowards(player.transform.rotation, Quaternion.LookRotation(to), settings.feel.faceTurnDeg * Time.deltaTime);
            Timing(swingTool, out var up, out var strike, out var back);
            swingT += Time.deltaTime;
            if (!struck && swingT >= up + strike) { struck = true; Strike(); }
            if (swingT >= up + strike + back) swingT = -1f;
        }

        public DigOp OpHere(Dig2Tool t, Vector3 at, Vector2 throwDir) => new DigOp
        {
            Tool = t, At = new Vector2(at.x, at.z), Throw = throwDir, Radius = t >= Dig2Tool.Raise ? ShapeRadius : 0f,
            Target = t == Dig2Tool.Level ? (LevelSet ? LevelTarget : Fine.GroundHeight(at.x, at.z)) : 0f, Depth = -1f
        };

        // what an op would do on the current ground (the ghost, and Do)
        public Plan PlanFor(DigOp op)
        {
            var s = settings;
            switch (op.Tool)
            {
                case Dig2Tool.Shovel: return Dig2Rules.Shovel(Fine.SnowField, op.At, op.Throw, s.shovel);
                case Dig2Tool.Pick: return Dig2Rules.Pick(Fine.GroundField, Fine.SnowField, op.At, op.Throw, s.pick, op.Depth);
                case Dig2Tool.Raise: return Dig2Rules.Raise(Fine.GroundField, op.At, op.Radius, s.shape, s.pick, Soil);
                default: return Dig2Rules.Level(Fine.GroundField, Fine.SnowField, op.At, op.Radius, op.Target, op.Throw, s.shape, s.pick, Soil);
            }
        }

        // do an op now (a strike, a replay, the checks): plan, apply, slump, write the land grid's summary
        public Plan Do(DigOp op)
        {
            var p = PlanFor(op);
            if (p.Empty) return p;
            p.Apply();
            if (op.Tool != Dig2Tool.Shovel && p.SoilGained + p.SoilSpent > 0f)
            {
                float r = (op.Tool == Dig2Tool.Pick ? settings.pick.radius : op.Radius) + 1.2f;
                Dig2Rules.SlumpUntilStable(Fine.GroundField, op.At, r, settings.pick);
            }
            Fine.Commit();
            Soil = Mathf.Max(0f, Soil + p.NetSoil); SnowMoved += p.SnowTaken;
            return p;
        }

        // the checks: do an op as a player strike (recorded, measured, with the feel)
        public Plan StrikeOp(DigOp op) => StrikeNow(op);

        void Strike()
        {
            var at = swingAt;
            if (swingTool == Dig2Tool.Level && LevelSet == false) SetLevelHere();
            StrikeNow(OpHere(swingTool, at, swingThrow));
        }

        Plan StrikeNow(DigOp op)
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            int chunkRebuilds = valley.Chunks.Rebuilds;
            var p = Do(op); LastPlan = p; Strikes++;
            LastRulesMs = (float)sw.Elapsed.TotalMilliseconds;
            valley.Chunks.Flush(); LastChunkMs = (float)sw.Elapsed.TotalMilliseconds - LastRulesMs;
            FineMesh.Flush(); LastFineMs = FineMesh.LastFlushMs;
            LastStrikeMs = (float)sw.Elapsed.TotalMilliseconds;
            LastChunksRebuilt = valley.Chunks.Rebuilds - chunkRebuilds;
            int perChunk = valley.Chunks.CellsPerChunk * valley.Chunks.CellsPerChunk * 2;
            LastTris = LastChunksRebuilt * perChunk + FineMesh.LastTrisBuilt;
            if (!p.Empty) { Ops.Add(op); WorstStrikeMs = Mathf.Max(WorstStrikeMs, LastStrikeMs); }
            Physics.SyncTransforms();
            Feel(op, p);
            return p;
        }

        void Feel(DigOp op, Plan p)
        {
            var f = settings.feel; var at = new Vector3(op.At.x, Fine.SurfaceHeight(op.At.x, op.At.y), op.At.y);
            var toCam = (valley.Camera.transform.position - at).normalized; var look = CurrentLook();
            if (p.Empty)
            {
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
            else if (op.Tool == Dig2Tool.Shovel)
            {
                kick.Kick(f.shovelNudge, 0.1f, Vector3.down);
                Throw(at, f.shovelDebris, look.snow, 2f, 0.05f, p.PileAt);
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
        void Throw(Vector3 at, int n, Color col, float speed, float size, Vector2? toward = null)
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
                    var d = new Vector3(toward.Value.x - at.x, 0f, toward.Value.y - at.z);
                    v = d / 0.55f + Vector3.up * (2.7f + UnityEngine.Random.Range(-0.4f, 0.4f)) + UnityEngine.Random.insideUnitSphere * 0.5f;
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

        // ---------------- the aim ring ----------------
        readonly List<Vector3> rv = new List<Vector3>(); readonly List<Color> rc = new List<Color>(); readonly List<int> rt = new List<int>();
        void Ghost()
        {
            ring.SetActive(HasAim); disc.SetActive(HasAim && Tool == Dig2Tool.Level);
            if (!HasAim) return;
            float R = Tool == Dig2Tool.Pick ? settings.pick.radius : Tool == Dig2Tool.Shovel ? settings.shovel.radius : ShapeRadius;
            Color col = Tool == Dig2Tool.Pick ? new Color(1f, 0.62f, 0.25f) : Tool == Dig2Tool.Shovel ? new Color(0.85f, 0.92f, 1f) : Tool == Dig2Tool.Raise ? new Color(0.55f, 0.8f, 1f) : new Color(0.55f, 1f, 0.6f);
            if (Tool == Dig2Tool.Pick && settings.pick.Hardness(Fine.Data.Kind(AimPoint.x, AimPoint.z)) <= 0f) col = new Color(1f, 0.25f, 0.2f);
            if (!AimInReach) col = new Color(0.6f, 0.6f, 0.6f);
            col.a = AimInReach ? 0.8f : 0.4f;
            rv.Clear(); rc.Clear(); rt.Clear(); const int seg = 48;
            for (int k = 0; k <= seg; k++)
            {
                float a = k * Mathf.PI * 2f / seg; var d = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                foreach (float rr in new[] { R - 0.035f, R + 0.035f })
                {
                    var q = new Vector2(AimPoint.x, AimPoint.z) + d * rr;
                    rv.Add(new Vector3(q.x, Fine.SurfaceHeight(q.x, q.y) + 0.03f, q.y)); rc.Add(col);
                }
                if (k < seg) { int b = k * 2; rt.Add(b); rt.Add(b + 1); rt.Add(b + 2); rt.Add(b + 1); rt.Add(b + 3); rt.Add(b + 2); }
            }
            ringMesh.Clear(); ringMesh.SetVertices(rv); ringMesh.SetColors(rc); ringMesh.SetTriangles(rt, 0); ringMesh.RecalculateBounds();
            if (Tool == Dig2Tool.Level)
            {
                float y = LevelSet ? LevelTarget : Fine.GroundHeight(AimPoint.x, AimPoint.z);
                rv.Clear(); rc.Clear(); rt.Clear(); rv.Add(new Vector3(AimPoint.x, y + 0.01f, AimPoint.z)); rc.Add(new Color(0.55f, 1f, 0.6f, 0.15f));
                for (int k = 0; k <= seg; k++) { float a = k * Mathf.PI * 2f / seg; rv.Add(new Vector3(AimPoint.x + Mathf.Cos(a) * R, y + 0.01f, AimPoint.z + Mathf.Sin(a) * R)); rc.Add(new Color(0.55f, 1f, 0.6f, LevelSet ? 0.55f : 0.3f)); }
                for (int k = 1; k <= seg; k++) { rt.Add(0); rt.Add(k + 1); rt.Add(k); }
                discMesh.Clear(); discMesh.SetVertices(rv); discMesh.SetColors(rc); discMesh.SetTriangles(rt, 0); discMesh.RecalculateBounds();
            }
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
            return pv;
        }
        void Part(Transform parent, Vector3 at, Vector3 size)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube); Destroy(g.GetComponent<Collider>());
            g.transform.SetParent(parent, false); g.transform.localPosition = at; g.transform.localScale = size;
            if (toolMat) g.GetComponent<Renderer>().sharedMaterial = toolMat;
        }
        void ToolPose()
        {
            if (!pick) return;
            bool usePick = (swingT >= 0f ? swingTool : Tool) != Dig2Tool.Shovel;
            pick.gameObject.SetActive(usePick); shovel.gameObject.SetActive(!usePick);
            var t = swingT >= 0f ? swingTool : Tool; Timing(t, out var up, out var strike, out var back);
            float rest = usePick ? 30f : 25f, top = usePick ? -120f : -20f, hit = usePick ? 75f : 55f, a;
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
            if (move.sqrMagnitude < 0.25f || progress > 0.6f) { stuckT = 0f; return; }
            stuckT += Time.deltaTime; if (stuckT < 0.25f) return;
            for (float k = 0.35f; k <= 2.2f; k += 0.15f)
            {
                var ahead = pos + dir * k; float top = Fine.SurfaceHeight(ahead.x, ahead.z), rise = top - pos.y;
                if (rise > settings.pick.maxDepth + 1f) return;
                if (rise < 0.2f) continue;
                mantleFrom = pos; mantleTo = new Vector3(ahead.x, top + 0.05f, ahead.z); mantleT = 0f; mantleTime = 0.25f + 0.22f * rise; player.enabled = false; stuckT = 0f;
                return;
            }
        }

        // ---------------- HUD ----------------
        void Say(string s) { Status = s; statusLeft = 1.8f; }
        public static string OptionName(GroundOption o) => o == GroundOption.A ? "A  0.5 m grid, rounded brush" : o == GroundOption.B ? "B  0.25 m grid everywhere" : "C  0.5 m grid + fine edit layer";

        GUIStyle st, hi, big;
        void OnGUI()
        {
            if (!Ready) return;
            if (st == null)
            {
                st = new GUIStyle(GUI.skin.label) { fontSize = 15 }; st.normal.textColor = new Color(0.1f, 0.1f, 0.12f);
                hi = new GUIStyle(st) { fontStyle = FontStyle.Bold }; big = new GUIStyle(hi) { fontSize = 20 };
                if (!reviewOn) { st.normal.textColor = new Color(0.9f, 0.9f, 0.93f); hi.normal.textColor = Color.white; big.normal.textColor = Color.white; }
            }
            float x = 16f, y = 10f;
            GUI.Label(new Rect(x, y, 700f, 28f), "Ground " + OptionName(Option), big); y += 30f;
            string[] names = { "1 shovel (snow)", "2 pick (ground)", "3 raise", "4 level" };
            for (int k = 0; k < names.Length; k++)
            {
                var s = (int)Tool == k ? hi : st; var size = s.CalcSize(new GUIContent(names[k]));
                if ((int)Tool == k) GUI.Box(new Rect(x - 4f, y - 1f, size.x + 8f, size.y + 2f), GUIContent.none);
                GUI.Label(new Rect(x, y, size.x + 4f, size.y), names[k], s); x += size.x + 16f;
            }
            y += 24f;
            GUI.Label(new Rect(16f, y, 900f, 22f), $"soil carried {Soil:0.00} m³    snow moved {SnowMoved:0.00} m³" + (Tool >= Dig2Tool.Raise ? $"    brush {ShapeRadius * 2f:0.0} m" : ""), st); y += 22f;
            GUI.Label(new Rect(16f, y, 900f, 22f), $"last swing: {LastStrikeMs:0.0} ms (rules {LastRulesMs:0.0}, land {LastChunkMs:0.0}, fine {LastFineMs:0.0}), {LastTris} tris rebuilt    worst {WorstStrikeMs:0.0} ms", st); y += 22f;
            if (!string.IsNullOrEmpty(Status)) GUI.Label(new Rect(16f, y, 700f, 24f), Status, hi);
            if (ShowHelp)
            {
                string help = "H help    WASD + mouse, Shift run, click to lock the cursor (Esc frees it)\n" +
                              "1 shovel: fast scoops of snow, thrown to your right in a heap\n" +
                              "2 pick: slow heavy swing, takes a round chunk of ground (thin snow is thrown aside, deep snow eats the swing)\n" +
                              "3 raise: put the dug soil down    4 level: hold, the first swing sets the height    wheel: raise/level size\n" +
                              "F1 / F2 / F3: ground option A / B / C (everything you did is done again on the new grid)\n" +
                              "R start over    F8 review light";
                GUI.Box(new Rect(12f, Screen.height - 140f, 820f, 128f), GUIContent.none);
                var hs = new GUIStyle(st); hs.normal.textColor = Color.white;
                GUI.Label(new Rect(20f, Screen.height - 134f, 810f, 124f), help, hs);
            }
            float cx = Screen.width * 0.5f, cy = Screen.height * 0.5f;
            GUI.Label(new Rect(cx - 6f, cy - 11f, 14f, 22f), "+", AimInReach ? hi : st);
        }
    }
}
