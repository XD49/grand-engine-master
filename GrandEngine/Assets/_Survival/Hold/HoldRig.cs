using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Dig2;
using GE.Survival.One;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Hold
{
    // HOLD-A: the physics-hold bench (scene Survival_Hold). Survival_One's walker, camera, grid and snow, with a bench stamped
    // into the grid in front of the start: a flat pad, a 20 deg ramp up and down, a knee-deep snow patch, a knee-high step box.
    // Grey wood with real mass lies on the pad: twig 0.05 kg, stick 0.5 kg / 1 m (burning end), branch 3 kg / 2 m,
    // log 15 kg / 1 m, trunk 120 kg / 4 m; six more by the pile spot.
    // Keys: F take what is lit (the piece nearest the crosshair in reach, gripped at the point nearest the crosshair's ray) /
    // set it down (rest (b): into the shown rule pose when there is one, else it drops with the hand's speed), HOLD-FEEL 8: F is the only
    // let-go key: beyond the hands' reach it tosses onto the crosshair point, F3 debug: then Tab overrides the mover (HOLD-FEEL 1: by weight, carried B / dragged A), M rest mode (a full physics / b physics until asleep, then a frozen
    // rule pose; (b) is the default), K shrink every resting piece to 70 %.
    // HOLD-A2: a piece over Hold.dragFromKg is dragged at the left side, not carried: the walk slows by what the hands lift and
    // by the pull the dragged part needs (ground, loose snow, slope); nothing pulls the walker back.
    [DefaultExecutionOrder(5200)]
    public sealed class HoldRig : MonoBehaviour
    {
        [SerializeField] OneRig one;
        public HoldSettings Hold = new HoldSettings();
        /// <summary>ONE-WEIGHT remainder (home 12-30): wood's density, the row wood in Tables/materials.csv (500 as before). Read-only, so the 500 once saved in Survival_Hold.unity no longer counts</summary>
        public float WoodKgM3 => Density("wood", 500f);
        static float Density(string material, float before) // ONE-WEIGHT remainder (home 12-30): the density from Tables/materials.csv, as Fire/Materials.KgM3 reads it; a missing row keeps the number before
        {
            try { var t = TableReader.Get("materials"); if (t.Has(material) && t[material].Has("density")) return t[material].Number("density"); }
            catch (System.Collections.Generic.KeyNotFoundException) { }
            if (told.Add(material)) Debug.LogWarning($"MATERIALS: no density for {material} in Tables/materials.csv; {before} kg/m3 as before");
            return before;
        }
        static readonly System.Collections.Generic.HashSet<string> told = new System.Collections.Generic.HashSet<string>();
        public void EditorSet(OneRig o) { one = o; } // the scene maker only

        public OneRig One => one;
        public bool Ready { get; private set; }
        public bool InputOn = true;
        // FIRE2-HOLD (Coder 4): false = hosted in another scene (Survival_Fire2): no bench stamped, no pieces laid, no camera or
        // place change, no keys, no HUD, no load on the walker (the host reads the keys, sums the load and draws its own strip);
        // the host makes its own pieces (NewPiece) and drives the hold with GrabAt / LetGo / Throw / Stow / LetFall / SwapMoverKeep
        public bool Bench = true;
        public static bool CamClipOn = true; // CAM-CLIP (director 12-17): tuned on the bench first
        public readonly List<HoldPiece> Pieces = new List<HoldPiece>();
        public IHoldMover Mover => movers[moverIx];
        public PhysicsHold PhysicsMover { get; private set; }
        public SlideHold SlideMover { get; private set; }   // HOLD-B (Coder 3)
        // HOLD-FEEL 5: right mouse held with a torch-held stick or branch (mover B): its tip points at the crosshair and shoves
        // light pieces (a resting piece it touches wakes); the set-down ghost is off while pointing
        public bool Pointing { get; private set; }
        public Vector3 PointAt { get; private set; }
        public int PokedWoken { get; private set; }
        public const float PointReachM = 0.45f;
        public bool RuleRest { get; private set; } = true;  // rest mode (b), the default since HOLD-A2
        public string LastSay = ""; float sayUntil;

        // the bench, in valley coordinates (x = the floor's centre line + u, z up the valley)
        public const float PadZ0 = 10f, PadZ1 = 32f, Half = 9f, RampDeg = 20f, RampRise = 3f, TopRun = 4f, SnowRun = 10f, SnowDepth = 0.45f;
        public static float RampRun => RampRise / Mathf.Tan(RampDeg * Mathf.Deg2Rad);
        public static float UpZ0 => PadZ1;
        public static float TopZ0 => UpZ0 + RampRun;
        public static float DownZ0 => TopZ0 + TopRun;
        public static float SnowZ0 => DownZ0 + RampRun;
        public static float SnowZ1 => SnowZ0 + SnowRun;
        public float PadY { get; private set; }
        public Vector3 StartAt => At(0f, 13f);
        public Vector3 PileSpot => At(-4f, 27f);
        public Vector3 StepAt => At(5f, 27.5f);
        public const float StepH = 0.5f, StepSize = 3f;

        IHoldMover[] movers; int moverIx; Transform root; Material wood, glow, stepMat;
        Rigidbody shield; CapsuleCollider shieldCol; Vector3 lastHand; bool haveHand; Vector3 handVel;
        public Collider KeepOut => shieldCol;
        Transform gripMark, ghost; Material markMat, ghostMat; HoldPiece lit;
        readonly List<HoldPiece> letGo = new List<HoldPiece>();

        public Vector3 At(float u, float z) { var v = one.FixedValley; float x = v.Gen.Centre(z) + u; return new Vector3(x, v.Ground.SurfaceHeight(x, z), z); }
        public Walker Player => one.Valley.Player;
        public Camera Cam => one.Valley.Camera.Cam;
        // HOLD-FEEL 8b: what F takes is named along the crosshair as the damped boom will rest (FollowCamera.AimRay), so a take
        // right after a quick look does not name the neighbour the crosshair is passing over while the boom settles
        public Ray TakeRay() { var r = one.Valley.Camera.AimRay; return r.direction.sqrMagnitude > 0.5f ? r : Cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f)); }
        public Vector3 Chest => Player.transform.position + Vector3.up * 1.2f;
        public Vector3 Hand { get; private set; }
        public Vector3 HandVelocity => handVel;

        void Start()
        {
            if (!one) { Debug.LogError("HoldRig: needs the OneRig"); enabled = false; return; }
            StartCoroutine(CapAfterStep());
            PhysicsMover = new PhysicsHold(Hold);
            SlideMover = new SlideHold(Hold);
            movers = new IHoldMover[] { PhysicsMover, SlideMover };
        }

        void OnDestroy() { HookSupport(false); if (one != null && one.Valley != null && one.Valley.Chunks != null) one.Valley.Chunks.Baked -= OnBaked; foreach (var m in new Object[] { wood, glow, stepMat, markMat, ghostMat }) if (m) Destroy(m); if (one != null && one.Valley != null && Player) { Player.SetLoad(this, 0f); Player.SetSpeedShare(this, 1f); } }

        void Build()
        {
            if (!Bench) { BuildHosted(); return; }
            var v = one.FixedValley; var d = v.Ground; var gen = v.Gen;
            // the pad's height: the mean of the floor under it
            double sum = 0; int cnt = 0;
            for (float z = PadZ0; z <= PadZ1; z += 1f) for (float u = -Half; u <= Half; u += 1f) { float x = gen.Centre(z) + u; d.Nearest(x, z, out int i, out int j); sum += d.BaseGroundAt(i, j); cnt++; }
            PadY = (float)(sum / Mathf.Max(1, cnt));
            float tan = Mathf.Tan(RampDeg * Mathf.Deg2Rad);
            int touched = 0;
            for (int j = 0; j < d.Nz; j++)
            {
                float z = d.Origin.y + j * d.Cell; if (z < PadZ0 - 2f || z > SnowZ1 + 2f) continue;
                for (int i = 0; i < d.Nx; i++)
                {
                    float x = d.Origin.x + i * d.Cell, u = x - gen.Centre(z); if (Mathf.Abs(u) > Half + 2f) continue;
                    float y = BenchY(z, tan) + PadY; float sn = z >= SnowZ0 && z <= SnowZ1 && Mathf.Abs(u) <= Half ? SnowDepth : 0f;
                    // a 2 m band round the bench blends into the valley floor
                    float edge = Mathf.Max(Mathf.Max(0f, Mathf.Abs(u) - Half), Mathf.Max(0f, PadZ0 - z), Mathf.Max(0f, z - SnowZ1)) / 2f;
                    float g = Mathf.Lerp(y, d.BaseGroundAt(i, j), Mathf.SmoothStep(0f, 1f, edge));
                    if (edge > 0f) sn = Mathf.Lerp(sn, d.BaseSnowAt(i, j), Mathf.SmoothStep(0f, 1f, edge));
                    d.SetGenerated(i, j, g, sn, GroundKind.FrozenSoil, 0f);
                    v.Chunks.Touch(i, j); touched++;
                }
            }
            v.Chunks.Flush(); if (one.Dig && one.Dig.FineMesh) one.Dig.FineMesh.Flush();
            d.Nearest(gen.Centre(PadZ0) - Half - 2f, PadZ0 - 2f, out int a0, out int b0); d.Nearest(gen.Centre(SnowZ1) + Half + 2f, SnowZ1 + 2f, out int a1, out int b1);
            d.MarkSnowChanged(Mathf.Min(a0, a1), b0, Mathf.Max(a0, a1), b1);

            root = new GameObject("Hold bench").transform; root.SetParent(transform, false);
            wood = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = new Color(0.46f, 0.45f, 0.43f) };
            glow = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { color = new Color(1f, 0.45f, 0.1f) };
            stepMat = new Material(Shader.Find("Universal Render Pipeline/Lit")) { color = new Color(0.55f, 0.55f, 0.58f) };

            var step = GameObject.CreatePrimitive(PrimitiveType.Cube); step.name = "knee-high step"; step.transform.SetParent(root, false);
            step.transform.position = StepAt + Vector3.up * (StepH * 0.5f); step.transform.localScale = new Vector3(StepSize, StepH, StepSize);
            step.GetComponent<Renderer>().sharedMaterial = stepMat;

            // the body keep-out: a kinematic capsule on the walker that only the held piece meets (the walker itself never does)
            var sh = new GameObject("body keep-out"); sh.transform.SetParent(root, false);
            shield = sh.AddComponent<Rigidbody>(); shield.isKinematic = true; shield.interpolation = RigidbodyInterpolation.None;
            shieldCol = sh.AddComponent<CapsuleCollider>(); shieldCol.radius = Player.Settings.radius + 0.08f;
            // from the knee up: a long piece hanging from the hands drags its low end on the ground, and a capsule down to the feet
            // squeezed that end against the ground (the stick spun at hundreds of rad/s in HOLD-A2 take 3)
            shieldCol.height = Player.Settings.height - KeepOutFromM; shieldCol.center = Vector3.up * (KeepOutFromM + shieldCol.height * 0.5f);
            Physics.IgnoreCollision(shieldCol, Player.Controller, true);
            shield.position = Player.transform.position;

            // the five pieces, lying across the pad in front of the start
            Lay("twig", 0.4f, 0.05f, At(-6f, 19f), Vector3.right);
            var st = Lay("stick", 1f, 0.5f, At(-3.5f, 19f), Vector3.right); st.SetBurningEnd(true, glow);
            Lay("branch", 2f, 3f, At(-0.5f, 19f), Vector3.right);
            Lay("log", 1f, 15f, At(2.5f, 19f), Vector3.right);
            Lay("trunk", 4f, 120f, At(6.5f, 19f), Vector3.forward);
            // six for the hand-built pile, two metres from the pile spot
            for (int k = 0; k < 6; k++)
            {
                string kind = k < 2 ? "pile log" : k < 4 ? "pile branch" : "pile stick";
                float len = k < 2 ? 1f : k < 4 ? 2f : 1f, kg = k < 2 ? 15f : k < 4 ? 3f : 0.5f;
                Lay(kind, len, kg, At(-7.5f, 24f + k * 1.1f), Vector3.right);
            }
            // the view may look down at the feet (as the fire scene does); the camera sits a little further right and back than
            // the valley's (a copy: the shared settings stay as they are), so the body hides less of what the hands do
            var cam = one.Valley.Camera; if (cam.Settings != null) { var cs = JsonUtility.FromJson<CameraSettings>(JsonUtility.ToJson(cam.Settings)); cs.right = CameraRight; cs.back = Mathf.Max(cs.back, CameraBack); cam.Settings = cs; }
            if (one.Dig) one.Dig.HideHud = true;
            if (one.Snow) { one.Snow.SetHelp(""); one.Snow.InfoRowsShown = DebugOn; }
            Player.Place(StartAt, 0f); cam.ResetView(0f); cam.LookDownMin = 70f; cam.Boom = BenchBoom(cam.Settings); if (CamClipOn) cam.Clip = new CamClip(); lastHand = HandTarget(); haveHand = false;
            // (FIRE2-GATE, Coder 4: the boom drops looking down; HOLD-FEEL 2: the bench's own, gentler boom)
            BuildMarks();
            Debug.Log($"HOLD bench stamped: pad y {PadY:0.00}, ramp {RampDeg} deg up {RampRise} m over {RampRun:0.0} m, snow {SnowDepth} m over z {SnowZ0:0.0}..{SnowZ1:0.0}; {touched} cells; {Pieces.Count} pieces");
            one.Valley.Chunks.Baked += OnBaked;
            HookSupport(true);
            Ready = true;
        }
        // hosted: only the keep-out, the marks and the ghost (FIRE2-HOLD). The camera stays as the host set it (CAM-CALM: no boom
        // change here), and the host's own rest rule (WoodBodies) wakes its wood, so no support hook either
        void BuildHosted()
        {
            root = new GameObject("Hold (hosted)").transform; root.SetParent(transform, false);
            glow = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { color = new Color(1f, 0.45f, 0.1f) };
            var sh = new GameObject("body keep-out"); sh.transform.SetParent(root, false);
            shield = sh.AddComponent<Rigidbody>(); shield.isKinematic = true; shield.interpolation = RigidbodyInterpolation.None;
            shieldCol = sh.AddComponent<CapsuleCollider>(); shieldCol.radius = Player.Settings.radius + 0.08f;
            shieldCol.height = Player.Settings.height - KeepOutFromM; shieldCol.center = Vector3.up * (KeepOutFromM + shieldCol.height * 0.5f);
            Physics.IgnoreCollision(shieldCol, Player.Controller, true);
            shield.position = Player.transform.position;
            lastHand = HandTarget(); haveHand = false;
            BuildMarks();
            one.Valley.Chunks.Baked += OnBaked;
            Ready = true;
        }
        void BuildMarks()
        {
            // what F will take: the piece is lit and a small ball shows the grip; the rule pose a set-down goes to is a ghost
            markMat = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { color = new Color(1f, 0.85f, 0.35f) };
            var gm = GameObject.CreatePrimitive(PrimitiveType.Sphere); gm.name = "grip mark"; Destroy(gm.GetComponent<Collider>()); gm.transform.SetParent(root, false);
            gm.transform.localScale = Vector3.one * 0.07f; gm.GetComponent<Renderer>().sharedMaterial = markMat; gm.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; gripMark = gm.transform; gm.SetActive(false);
            ghostMat = Ghostly(GhostDrop);
            // the set-down ghost: where F lets it go (HOLD-FEEL 6)
            var gh = GameObject.CreatePrimitive(PrimitiveType.Cylinder); gh.name = "set-down ghost"; Destroy(gh.GetComponent<Collider>()); gh.transform.SetParent(root, false);
            gh.GetComponent<Renderer>().sharedMaterial = ghostMat; gh.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; ghost = gh.transform; gh.SetActive(false);
        }

        // "the ground rose" rule: a re-baked collider (packed snow, a raised cell) can come up through a resting piece, and a
        // one-sided MeshCollider then lets it fall out of the world. On each bake, pieces in that box are lifted to sit on the
        // new firm surface (5 points along the axis). Off = what PhysX alone does (the snow-lag test shows both).
        public bool LiftOnRise = true; public int Lifted { get; private set; }
        void OnBaked(float x0, float z0, float x1, float z1)
        {
            if (!LiftOnRise) return;
            var firm = (IFirmGround)one.Valley.Ground;
            foreach (var p in Pieces)
            {
                if (!p || p.Held) continue; var c = p.transform.position; float m = p.LengthM * 0.5f + 0.5f;
                if (c.x < x0 - m || c.x > x1 + m || c.z < z0 - m || c.z > z1 + m) continue;
                float need = 0f;
                for (int k = 0; k <= 4; k++) { var q = Vector3.Lerp(p.A, p.B, k / 4f); need = Mathf.Max(need, firm.FirmHeight(q.x, q.z) + p.RadiusM - q.y); }
                if (need <= 0.01f) continue;
                p.Body.position += Vector3.up * (need + 0.005f); p.transform.position = p.Body.position;
                if (!p.Frozen) p.Body.WakeUp();
                Lifted++;
            }
        }

        public float CameraRight = 0.85f, CameraBack = 2.3f;
        // HOLD-FEEL 2 (the director, 12-12: the low camera made him motion sick): the drop is spread from 10 to 60 deg with an
        // eased curve (no visible start or end), damped in time (0.25 s) so a fast look does not whip it; CAM-CALM: the shared
        // CalmBoom (two thirds of the old drop's way: 1.8 -> 1.26 m up, 2.3 -> 1.35 m back), HalfBoom = the first calm camera
        public static LowBoom OldBoom() => new LowBoom();
        public static LowBoom BenchBoom(CameraSettings s) => CalmBoom.For(s);
        public static LowBoom HalfBoom(CameraSettings s) => CalmBoom.For(s, 0.5f);
        public const float KeepOutFromM = 0.5f;
        public static Material Ghostly(Color c) // public for the one put-down path (HAUL-ONE-PUTDOWN-1): the same ghost colours
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            m.SetFloat("_Surface", 1f); m.SetFloat("_Blend", 0f); m.SetFloat("_ZWrite", 0f);
            m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent; m.SetColor("_BaseColor", c); m.color = c;
            return m;
        }

        public HoldPiece Lay(string kind, float len, float kg, Vector3 ground, Vector3 dir, float extraUp = 0f)
        {
            float r = HoldPiece.RadiusFor(len, kg, WoodKgM3);
            var p = HoldPiece.Make(kind, len, kg, WoodKgM3, ground + Vector3.up * (r + 0.01f + extraUp), dir, wood, root);
            Physics.IgnoreCollision(p.Col, shieldCol, true);
            Pieces.Add(p); return p;
        }
        public void Remove(HoldPiece p) { if (!p) return; if (Mover != null && Mover.Piece == p) { Unpin(); Mover.Release(Vector3.zero); } Pieces.Remove(p); letGo.Remove(p); Rest.Forget(p); gliding.Remove(p); Destroy(p.gameObject); }

        // ---- FIRE2-HOLD: the host's calls ----
        // a piece with no look of its own (the host draws it), lying frozen at a..b with this radius and mass; the walker walks through it
        public HoldPiece NewPiece(string kind, Vector3 a, Vector3 b, float radius, float kg)
        {
            float len = Mathf.Max(0.02f, Vector3.Distance(a, b));
            var p = HoldPiece.Make(kind, len, kg, kg / (Mathf.PI * radius * radius * len), (a + b) * 0.5f, b - a, null, root);
            p.HideLook(); Physics.IgnoreCollision(p.Col, shieldCol, true); Physics.IgnoreCollision(p.Col, Player.Controller, true);
            p.Freeze(); Pieces.Add(p); return p;
        }
        // into the arms (an armful's lower piece): out of the mover, frozen, no collider; posed by the host
        public void Stow(HoldPiece p)
        {
            if (!p) return; if (Mover.Piece == p) { Unpin(); Mover.Release(Vector3.zero); }
            letGo.Remove(p); gliding.Remove(p); p.Freeze(); p.Col.enabled = false; p.Held = true;
        }
        // out of the arms, all at once: falls as a physics piece from where it is, then rests by the rule (rest b)
        public void LetFall(HoldPiece p, Vector3 v)
        {
            if (!p) return; if (Mover.Piece == p) { Unpin(); Mover.Release(v); }
            p.Col.enabled = true; p.Held = false; p.Settle(); p.Body.linearVelocity = v; p.Flying = false;
            Physics.IgnoreCollision(p.Col, shieldCol, true); if (!letGo.Contains(p)) letGo.Add(p);
        }
        public bool IsGliding(HoldPiece p) => gliding.ContainsKey(p);
        public bool IsLetGo(HoldPiece p) => letGo.Contains(p);
        // Tab with a piece in the hand: the other mover takes it at the same grip (no let-go); HOLD-FEEL 1: it is the override
        // (MoverOverride) every later take keeps, as the bench's F3 Tab
        public void SwapMoverKeep(Vector3 grip)
        {
            var p = Mover.Piece; if (p) { Unpin(); Mover.Release(Vector3.zero); }
            moverIx = (moverIx + 1) % movers.Length; MoverOverride = moverIx;
            if (p) { p.Col.enabled = true; GrabAt(p, grip); }
            Say(Mover.Name + " (override)");
        }

        static float BenchY(float z, float tan)
        {
            if (z <= UpZ0) return 0f;
            if (z <= TopZ0) return (z - UpZ0) * tan;
            if (z <= DownZ0) return RampRise;
            if (z <= SnowZ0) return RampRise - (z - DownZ0) * tan;
            return 0f;
        }

        // the hand: in front of the chest, turned with the view; looking down (past 20 deg) bends to set things down, to 0.4 m
        public Vector3 HandTarget()
        {
            var cam = one.Valley.Camera; var p = Player.transform.position; var rot = Quaternion.Euler(0f, cam.Yaw, 0f);
            // dragging: both hands low at the left hip, a little behind, so the piece trails beside the walker, not through it
            if (Dragging) return p + Quaternion.Euler(0f, dragYaw, 0f) * DragHand;
            float bend = Mathf.Clamp01((cam.Pitch - 20f) / 35f);
            var h = p + rot * new Vector3(0.15f, Mathf.Lerp(1.05f, 0.4f, bend), Hold.handInReach ? Hold.handForwardM : 0.75f); // HAND-HOLD: in arm reach (Hold.handInReach; off = the old 0.75 m)
            // TORCH-1: the hand jerks back and up from the flame
            if (HandPull > 0f) h += rot * new Vector3(0f, 0.5f * HandPull, -HandPull);
            // HOLD-FEEL 5: pointing, the arm reaches toward the crosshair (up to PointReachM) so the tip lands on it when it can
            if (Pointing && Mover.Piece)
            {
                var hp = Mover.Piece; var g = Mover.GripPoint; float stick = Mathf.Max(Vector3.Distance(hp.A, g), Vector3.Distance(hp.B, g));
                var to = PointAt - h; float m = to.magnitude;
                if (m > 1e-3f) h += to * (Mathf.Clamp(m - stick, 0f, PointReachM) / m);
            }
            return h;
        }
        // TORCH-1: how far the hand is pulled back now, m (0: not)
        public static float HandPull;
        public static readonly Vector3 DragHand = new Vector3(-0.62f, 0.75f, -0.1f);
        // dragging, the hands turn with the view only as fast as the trunk can follow (a 4 m trunk does not swing round in a
        // flick of the mouse): at most DragTurnDeg a second, and not while the grip already lags
        float dragYaw; public const float DragTurnDeg = 50f;
        public bool Dragging => Mover != null && Mover.Piece && Mover.Piece.Mass > Hold.dragFromKg && !Across(Mover.Piece);
        bool Across(HoldPiece p) => AcrossArms != null && p && AcrossArms(p); // LOOP-G: carried across the arms, never dragged
        // the drag now: its pull, N, and the walk's share (the take reads them)
        public float DragN { get; private set; }
        public float DragWalkShare { get; private set; } = 1f;

        // what F takes (HOLD-A2 context grab): a piece the crosshair is on within reach, else the piece in reach nearest the
        // crosshair inside a wide cone (ConeDeg), nearer ones first. The grip is the point on its axis nearest the crosshair's ray.
        public HoldPiece Aimed(out Vector3 point)
        {
            point = default; if (!Cam) return null;
            var ray = TakeRay();
            var hits = Physics.RaycastAll(ray, 12f, ~0, QueryTriggerInteraction.Ignore); HoldPiece best = null; float bestD = float.MaxValue;
            foreach (var h in hits)
            {
                if (h.collider == Player.Controller || h.collider == shieldCol) continue;
                if (h.distance >= bestD) continue;
                var p = h.collider.GetComponent<HoldPiece>();
                bestD = h.distance; best = p; point = h.point; // the nearest thing the ray meets (ground blocks)
            }
            if (best && !best.Held && Vector3.Distance(best.NearestOnAxis(point), Chest) <= ReachM) { point = GripOn(best, ray); return best; }
            best = null; float bestScore = float.MaxValue;
            foreach (var p in Pieces)
            {
                if (p.Held) continue;
                ClosestRaySegment(ray, p.A, p.B, out float t, out var onAxis, out var onRay);
                if (t <= 0f) continue;
                float reach = Vector3.Distance(onAxis, Chest); if (reach > ReachM) continue;
                float ang = Vector3.Angle(ray.direction, onAxis - ray.origin); if (ang > ConeDeg) continue;
                float score = ang + 6f * reach;
                if (score < bestScore) { bestScore = score; best = p; point = onAxis; }
            }
            return best;
        }
        static Vector3 GripOn(HoldPiece p, Ray ray) { ClosestRaySegment(ray, p.A, p.B, out _, out var onAxis, out _); return onAxis; }
        public const float ConeDeg = 22f;
        public const float AimSlackM = 0.3f;

        // why F finds nothing (for the take's log): what the ray meets first and how far a piece is from the chest
        public string AimWhy(HoldPiece want)
        {
            if (!Cam) return "no camera";
            var ray = TakeRay(); string first = "nothing"; float fd = float.MaxValue;
            foreach (var h in Physics.RaycastAll(ray, 12f, ~0, QueryTriggerInteraction.Ignore))
            { if (h.collider == Player.Controller || h.collider == shieldCol || h.distance >= fd) continue; fd = h.distance; first = $"{h.collider.name} at {h.distance:0.00} m"; }
            if (!want) return "ray meets " + first;
            ClosestRaySegment(ray, want.A, want.B, out float t, out var onAxis, out var onRay);
            return $"ray meets {first}; the {want.Name}: ray passes {Vector3.Distance(onAxis, onRay):0.00} m from its axis at {t:0.00} m ({Vector3.Angle(ray.direction, onAxis - ray.origin):0} deg off, cone {ConeDeg}), that point {Vector3.Distance(onAxis, Chest):0.00} m from the chest (reach {ReachM})";
        }

        // the closest points of a ray and a segment (t along the ray)
        public static void ClosestRaySegment(Ray ray, Vector3 a, Vector3 b, out float t, out Vector3 onSeg, out Vector3 onRay)
        {
            Vector3 d1 = ray.direction, d2 = b - a, r = ray.origin - a;
            float aa = Vector3.Dot(d1, d1), e = Vector3.Dot(d2, d2), f = Vector3.Dot(d2, r), c = Vector3.Dot(d1, r), bb = Vector3.Dot(d1, d2);
            float den = aa * e - bb * bb, s;
            if (den > 1e-8f) s = Mathf.Clamp01((aa * f - bb * c) / den); else s = 0f;
            t = (bb * s - c) / aa;
            onSeg = a + d2 * s; onRay = ray.origin + d1 * t;
            // re-project the segment point from the ray point (the clamp may have moved it)
            float s2 = e > 1e-8f ? Mathf.Clamp01(Vector3.Dot(onRay - a, d2) / e) : 0f; onSeg = a + d2 * s2;
        }
        public const float ReachM = 2.4f;

        public bool GrabAimed()
        {
            var p = Aimed(out var at); if (!p) { Say("nothing in reach under the crosshair"); return false; }
            return GrabAt(p, at);
        }
        public bool GrabAt(HoldPiece p, Vector3 at)
        {
            if (Mover.Piece) return false;
            // the support rule: what rests on it is woken before it leaves; they do not collide with it while it is held (B's hold
            // is kinematic: lifted through them it flung one 10 m) until they are apart
            wokeNow.Clear(); if (Bench) WakeAbove(p, "a piece under it was taken", wokeNow); // (hosted: the host's rest rule wakes its own wood)
            // HOLD-FEEL 9 (the director 12-12: "turn off its collision only at the moment we press F, and when it is in our hand turn
            // the collision back on"): the taken piece passes through every piece near it (what rested on it, what lies beside it)
            // on its way to the hands; each pair collides again only once the two no longer overlap (ApartStep), not on a timer
            float near = p.LengthM * 0.5f + 2.5f; var pc = p.transform.position;
            apartFrom = Time.time;
            if (!PassThroughOnTake) foreach (var q in wokeNow) { Physics.IgnoreCollision(p.Col, q.Col, true); apart.Add((p, q)); }
            else foreach (var q in Pieces)
            {
                if (!q || q == p || q.Held || Vector3.Distance(q.transform.position, pc) > near + q.LengthM * 0.5f || apart.Contains((p, q))) continue;
                Physics.IgnoreCollision(p.Col, q.Col, true); apart.Add((p, q)); TakeThrough++;
            }
            StartTakeWatch(p, near);
            bool across = Across(p);
            moverIx = MoverOverride >= 0 ? MoverOverride : across ? 0 : AutoMoverFor(p, at);
            PhysicsMover.HandYaw = p.Mass > Hold.dragFromKg && !across ? float.NaN : one.Valley.Camera.Yaw;
            SlideMover.HandYaw = PhysicsMover.HandYaw; { var sg = one.Valley.Ground as IFirmGround; SlideMover.GroundY = sg != null ? (System.Func<float, float, float>)sg.FirmHeight : one.Valley.Ground.SurfaceHeight; }
            if (!Mover.Grab(p, at)) return false;
            // a heavy piece taken within a quarter of its length from an end: the end is pinned to the hands, the rest drags
            if (Mover == PhysicsMover && !across && p.Mass > Hold.dragFromKg && Mathf.Min(Vector3.Distance(at, p.A), Vector3.Distance(at, p.B)) < p.LengthM * 0.25f)
            {
                dragYaw = one.Valley.Camera.Yaw;
                if (!handBody) { var hb = new GameObject("hands (drag pin)"); hb.transform.SetParent(root, false); handBody = hb.AddComponent<Rigidbody>(); handBody.isKinematic = true; }
                handBody.position = HandTarget(); handBody.transform.position = handBody.position;
                var j = p.gameObject.AddComponent<ConfigurableJoint>(); j.autoConfigureConnectedAnchor = false;
                j.anchor = p.transform.InverseTransformPoint(p.NearestOnAxis(at)); j.connectedBody = handBody; j.connectedAnchor = Vector3.zero;
                // the end goes to the hands over a short pull (a soft linear drive, not a snap), then holds there
                j.xMotion = j.yMotion = j.zMotion = ConfigurableJointMotion.Free;
                var drive = new JointDrive { positionSpring = 60000f, positionDamper = 4000f, maximumForce = 3000f };
                j.xDrive = j.yDrive = j.zDrive = drive; j.targetPosition = Vector3.zero;
                Physics.IgnoreCollision(p.Col, shieldCol, true);
                PhysicsMover.Pin = j; var fg = one.Valley.Ground as IFirmGround; PhysicsMover.GroundY = fg != null ? (System.Func<float, float, float>)fg.FirmHeight : one.Valley.Ground.SurfaceHeight;
            }
            Physics.IgnoreCollision(p.Col, Player.Controller, true); Physics.IgnoreCollision(p.Col, shieldCol, false);
            letGo.Remove(p); gliding.Remove(p); p.StopSettling(); p.Flying = false; haveHand = false; SetDownYawDeg = 0f; wheelAcc = 0f; snapKeep = Vector3.zero;
            Say($"took the {p.Name} ({p.Mass:0.##} kg) {(Vector3.Distance(at, p.A) < p.LengthM * 0.25f || Vector3.Distance(at, p.B) < p.LengthM * 0.25f ? "by its end" : "in the middle")}");
            return true;
        }
        void Unpin() { if (PhysicsMover != null && PhysicsMover.Pin) { Destroy(PhysicsMover.Pin); PhysicsMover.Pin = null; } }
        Rigidbody handBody;
        public void LetGo()
        {
            var p = Mover.Piece; if (!p) return; Unpin();
            EndApart(p);
            // HOLD-FEEL 6 (the director: "softly toss it onto the ground, so it can roll down if it doesn't hold its place, and when
            // it stops, that's when it stops simulation"): a set-down over a ghost is let go from the ghost's pose, a few cm up, with
            // no speed, and left to physics until it is still; then it is frozen exactly where it lies
            // HOLD-FEEL 8 (one key): the crosshair point beyond the hands' reach: a toss that lands there (capped by the arm's throw)
            if (!Dragging && Tossing) { Toss(p); return; }
            bool place = RuleRest && !Dragging && HasGhost;
            var pos = ghostPos; var rot = ghostRot;
            // the keep-out capsule only holds the HELD piece off the body: a piece let go is out of it at once (else the capsule,
            // moving with the walker, shoves it along); the walker itself passes through it until it is clear (no shove either way)
            Physics.IgnoreCollision(p.Col, shieldCol, true);
            // a let-go keeps the hand's swing, but no more than half a throw of this piece
            var v = Vector3.ClampMagnitude(handVel, 0.5f * HoldRules.ThrowSpeed(Hold, p.Mass));
            Mover.Release(place ? Vector3.zero : v); letGo.Add(p); p.Flying = !place && v.magnitude > 1.5f;
            if (place)
            {
                var b = p.Body; b.isKinematic = false; p.transform.SetPositionAndRotation(pos, rot); b.position = pos; b.rotation = rot;
                b.linearVelocity = Vector3.zero; b.angularVelocity = Vector3.zero; p.Settle(); SoftDrops++;
                Say($"set the {p.Name} down: let go {DropM * 100f:0} cm up ({ghostWhy}{(GhostSnapped ? ", squared" : ", as aimed")}), it settles");
            }
            else Say($"let go of the {p.Name} at {v.magnitude:0.0} m/s");
            CapOverlaps(p);
        }
        // PLAY-FIX-17 (hold.q_lets_go): out of the hands from where they hold it, on the arc to the crosshair, a falling body from then on
        public int LetRolls { get; private set; }
        public void LetRoll()
        {
            var p = Mover.Piece;
            if (!p) return;
            Unpin();
            EndApart(p);
            var v = Vector3.ClampMagnitude(handVel, 0.5f * HoldRules.ThrowSpeed(Hold, p.Mass));
            if (!Dragging && CrossPoint(p, out var cross)) v = ArcTo(p, cross);
            Mover.Release(v);
            LetFall(p, v);
            LetRolls++;
            CapOverlaps(p);
            Say($"let the {p.Name} go at {v.magnitude:0.0} m/s: it falls and rolls");
        }
        // the speed that carries a piece from where it is to a point, as hard as the arms throw it at the most
        public Vector3 ArcTo(HoldPiece p, Vector3 target)
        {
            TossPlan(p, target, out var v, out _, out _);
            return v;
        }
        public const float DropM = 0.03f;
        public int SoftDrops { get; private set; }
        // HOLD-FEEL 8 (the Lead, 12-12: one key, F; G retired): the strength comes from how far the crosshair point is from the
        // hands. Within SetReachM: the soft drop from the ghost's pose (the ghost under the crosshair point). Beyond it: a toss just
        // strong enough to land on the crosshair point, on the lowest-energy arc, capped by the arm's throw (Hold.throwJ); past the
        // cap it falls short and the ghost sits where it will really land. The ghost never pops at the line: inside, it lies at
        // the crosshair point; just past it the toss lands on that same point; only its colour turns (blue -> amber) over 2 x BlendM.
        public const float SetReachM = 1.4f, BlendM = 0.15f;
        public bool Tossing { get; private set; }
        // F held beyond reach: the toss waits for the release, and only now is its landing ghost shown
        public bool TossArmed { get; private set; }
        public bool HasCross { get; private set; }
        public Vector3 CrossPt { get; private set; }
        public float CrossFromHandsM { get; private set; }
        public float TossShare { get; private set; }
        public float TossShortM { get; private set; }
        public Vector3 TossLand { get; private set; }
        Vector3 tossV;
        public Vector3 LastThrowV { get; private set; }
        public int Tosses { get; private set; }
        void Toss(HoldPiece p)
        {
            Physics.IgnoreCollision(p.Col, shieldCol, true);
            Mover.Release(Vector3.zero); letGo.Add(p); p.Flying = true;
            var b = p.Body; b.isKinematic = false; b.linearVelocity = tossV; b.angularVelocity = Vector3.zero;
            LastThrowV = tossV; Tosses++;
            Say($"tossed the {p.Name} ({p.Mass:0.##} kg) at {tossV.magnitude:0.0} m/s{(TossShortM > 0.05f ? $", {TossShortM:0.0} m short of the crosshair (as hard as the arms throw it)" : ", onto the crosshair")}");
        }
        // FIRE2-HOLD: the host's throw (WoodFireRig G -> ThrowTop): the HOLD-FEEL 8 toss onto the crosshair point whatever the
        // reach, on the lowest-energy arc, capped by the arm's throw. The bench has no G (HOLD-FEEL 8: F is the only let-go key)
        public void Throw()
        {
            var p = Mover.Piece; if (!p || Dragging) return;
            if (!CrossPoint(p, out var cp)) cp = Cam.transform.position + Cam.transform.forward * 3f;
            Unpin(); EndApart(p);
            TossPlan(p, cp, out tossV, out var land, out float sh); TossLand = land; TossShortM = sh;
            Toss(p);
        }
        // the point under the crosshair (the held piece, the walker and the keep-out capsule ignored)
        readonly RaycastHit[] crossHits = new RaycastHit[32];
        // FIRE2-HOLD: a host with its own crosshair (Fire2 / Night1: its wood and its ground) gives the point instead
        public System.Func<Vector3> CrosshairOf;
        bool CrossPoint(HoldPiece held, out Vector3 pt)
        {
            pt = default; if (!Cam) return false;
            if (CrosshairOf != null) { pt = CrosshairOf(); return true; }
            var ray = new Ray(Cam.transform.position, Cam.transform.forward); float best = 60f; bool hit = false;
            int n = Physics.RaycastNonAlloc(ray, crossHits, 60f, ~0, QueryTriggerInteraction.Ignore);
            for (int k = 0; k < n; k++)
            {
                var h = crossHits[k]; if (h.distance >= best || h.collider == shieldCol || h.collider is CharacterController || held && h.collider == held.Col) continue;
                if (h.transform.IsChildOf(Player.transform)) continue;
                best = h.distance; pt = h.point; hit = true;
            }
            return hit;
        }
        // the toss from where the piece is now to land its centre one radius over the point: the lowest-energy arc (v^2 = g (dy +
        // sqrt(dx^2 + dy^2))), then refined by flying it (the body's air damping, what it would hit on the way) up to 3 times
        readonly RaycastHit[] flyHits = new RaycastHit[16];
        void TossPlan(HoldPiece p, Vector3 target, out Vector3 v, out Vector3 land, out float shortM)
        {
            var s0 = p.transform.position; var t = target + Vector3.up * p.RadiusM; float g = -Physics.gravity.y;
            var flat = Flat(t - s0); float dx = flat.magnitude, dy = t.y - s0.y; var fd = dx > 1e-3f ? flat / dx : Flat(Cam.transform.forward).normalized;
            float hyp = Mathf.Sqrt(dx * dx + dy * dy), ang = Mathf.Atan2(dy + hyp, Mathf.Max(1e-3f, dx));
            float need = Mathf.Sqrt(Mathf.Max(0.01f, g * (dy + hyp))), cap = HoldRules.ThrowSpeed(Hold, p.Mass), sp = Mathf.Min(need, cap);
            var dir = Mathf.Cos(ang) * fd + Mathf.Sin(ang) * Vector3.up; land = t;
            for (int it = 0; it < 3; it++)
            {
                land = Fly(p, s0, dir * sp);
                float got = Flat(land - s0).magnitude; if (sp >= cap - 1e-3f || got < 0.05f || Mathf.Abs(got - dx) < 0.03f) break;
                sp = Mathf.Min(cap, sp * Mathf.Sqrt(dx / got));
            }
            v = dir * sp; shortM = Mathf.Max(0f, dx - Flat(land - s0).magnitude);
        }
        Vector3 Fly(HoldPiece p, Vector3 pos, Vector3 vel)
        {
            float dt = Time.fixedDeltaTime, damp = p.Body.linearDamping, r = p.RadiusM * 0.9f;
            for (int k = 0; k < 300; k++)
            {
                vel += Physics.gravity * dt; vel *= 1f / (1f + dt * damp); var step = vel * dt; float m = step.magnitude;
                if (m > 1e-5f)
                {
                    int n = Physics.SphereCastNonAlloc(pos, r, step / m, flyHits, m, ~0, QueryTriggerInteraction.Ignore); float best = float.MaxValue; Vector3 at = default;
                    for (int q = 0; q < n; q++) { var h = flyHits[q]; if (h.distance <= 0f || h.collider == p.Col || h.collider == shieldCol || h.collider is CharacterController || h.transform.IsChildOf(Player.transform)) continue; if (h.distance < best) { best = h.distance; at = h.point; } }
                    if (best < float.MaxValue) return at;
                }
                pos += step;
            }
            return pos;
        }
        // HOLD-FEEL 1 (the director, 12-12): no Tab needed: a piece carried whole in the hands goes to B (the slide hold), one too
        // heavy to lift, taken by one end and dragged, to A (physics: the weight hangs from the hands). The line is Hold.dragFromKg.
        // Tab is a debug override (F3 debug on): it picks the other mover for every take until F3 is switched off.
        public int MoverOverride = -1;
        public bool DebugOn { get; private set; }
        // the director's line (12-12, after playing A): physics ONLY for a piece dragged by one end with the other end on the ground
        // (a heavy piece taken within a quarter of its length from an end: A pins that end, the rest drags). Anything lifted whole is
        // B, however heavy; a heavy piece taken in the middle cannot be lifted and B shoves it along.
        public int AutoMoverFor(HoldPiece p, Vector3 at) => p != null && p.Mass > Hold.dragFromKg && ByAnEnd(p, at) ? 0 : 1;
        public static bool ByAnEnd(HoldPiece p, Vector3 at) => Mathf.Min(Vector3.Distance(at, p.A), Vector3.Distance(at, p.B)) < p.LengthM * 0.25f;
        public void SwapMover() { if (Mover.Piece) LetGo(); moverIx = (moverIx + 1) % movers.Length; MoverOverride = moverIx; Say(Mover.Name + " (debug override)"); }
        public void SetDebug(bool on) { DebugOn = on; if (!on) MoverOverride = -1; if (one && one.Snow) one.Snow.InfoRowsShown = on; Say(on ? "debug on: Tab overrides the mover, M rest mode, K shrink" : "debug off: the hold picks the mover by weight"); }
        public void SetRuleRest(bool on)
        {
            RuleRest = on; if (!on) foreach (var p in Pieces) { p.Thaw(); gliding.Remove(p); }
            Say(on ? "rest (b): physics until asleep, then a frozen rule pose" : "rest (a): full physics at rest");
        }
        // HANDS-1 (director 12-13): the fire scenes host the hold with its own keys (WoodFireHold) but the wheel and the right-mouse
        // poke are the bench's: on with HostInput
        public bool HostInput;
        // WHEEL-BAR-1 (the director 1 Jan), switch play.wheel_bar (Core WheelGate), off: on, the wheel steps the bar and carried wood no longer
        // turns: it is laid as it is held, the ghost follows, the squaring to a neighbour stays
        void WheelTurn()
        {
            if (GE.Survival.Core.WheelGate.BarOnly) { wheelAcc = 0f; return; } // WHEEL-BAR-1: the notch is the bar's, never the held piece's
            // HOLD-FEEL 3: the wheel turns where a held piece will be set down (the ghost follows), WheelStepDeg a notch
            var ms = Mouse.current; if (ms == null || !Mover.Piece || Dragging) return;
            float w = GE.Survival.Core.WheelGate.Tool(); // WHEEL-BAR-1: the one wheel reader
            // a notch is 120 on some set-ups and 1 on others (the Input System's scroll setting): either reads as one notch
            if (Mathf.Abs(w) > 1e-3f) wheelAcc += Mathf.Abs(w) >= 10f ? w / 120f : w;
            while (Mathf.Abs(wheelAcc) >= 0.999f) { float n = Mathf.Sign(wheelAcc); wheelAcc -= n; SetDownYawDeg = Mathf.Repeat(SetDownYawDeg + n * WheelStepDeg + 180f, 360f) - 180f; }
        }
        void Say(string s) { LastSay = s; sayUntil = Time.time + 4f; Debug.Log("HOLD " + s); }

        void Update()
        {
            if (Bench && one && one.Dig) one.Dig.Stowed = movers != null && Mover != null && Mover.Piece; // FIRE2-GATE (Coder 4): the tool on the back while a hand holds wood
            if (!Ready) { if (one && one.Ready && movers != null) Build(); return; }
            var kb = Keyboard.current;
            if (Bench && InputOn && kb != null)
            {
                // HOLD-FEEL 8b (the Lead, 12-12): in reach F sets down at once; beyond reach F arms the toss (the amber landing ghost
                // shows while F is held) and the release tosses (a tap tosses at once). Moved back into reach while held: a set-down.
                if (kb.fKey.wasPressedThisFrame) { if (!Mover.Piece) GrabAimed(); else if (Tossing) TossArmed = true; else LetGo(); }
                if (TossArmed && (!kb.fKey.isPressed || !Mover.Piece)) { TossArmed = false; if (Mover.Piece) LetGo(); }
                if (GE.Survival.Core.OldHud.Tests && kb.f3Key.wasPressedThisFrame) SetDebug(!DebugOn);
                if (DebugOn && kb.tabKey.wasPressedThisFrame) SwapMover();
                if (DebugOn && kb.mKey.wasPressedThisFrame) SetRuleRest(!RuleRest);
                if (DebugOn && kb.kKey.wasPressedThisFrame) ShrinkResting(0.7f);
                // HOLD-FEEL 3: the wheel turns where a held piece will be set down (the ghost follows), WheelStepDeg a notch
                WheelTurn();
            }
            if (!Bench && HostInput) WheelTurn(); // HANDS-1 (director 12-13): the wheel turns the held piece in the fire scenes too
            {
                // HOLD-FEEL 5 (the first pass, back 12-13): right mouse held with a torch-held stick or branch (B) points its tip at
                // the crosshair; let go, the wood near it passes through it for Hold.takeApartS, then collides again once clear
                var ms5 = Mouse.current; bool was = Pointing;
                Pointing = (InputOn || HostInput) && ms5 != null && ms5.rightButton.isPressed && Mover == (IHoldMover)SlideMover && SlideMover.Piece && SlideMover.Torch && !Dragging;
                if (Pointing) PointAt = CrosshairPoint(SlideMover.Piece);
                if (was && !Pointing && SlideMover.Piece) ReleaseApart(SlideMover.Piece);
            }
            // the hand's speed over the last frame (the physics steps of one frame see one move of the view, so it is measured here)
            { var hu = HandTarget(); float fdt = Mathf.Max(1e-4f, Time.deltaTime); var v = haveHand ? (hu - lastHand) / fdt : Vector3.zero; handVel = Vector3.Lerp(handVel, v, 0.6f); lastHand = hu; haveHand = true; }
            // what the hands lift is carried (the walker's load rules slow it); a dragged piece also needs a pull along the ground
            // for the part still on it: friction, the loose snow it ploughs, the slope. That pull sets the walk's share (no tether:
            // the walker never goes faster than the piece can follow, so the grip stays at the hands)
            var hp = Mover.Piece; if (Bench) Player.SetLoad(this, hp ? Mover.LiftKg : 0f);
            DragN = 0f; DragWalkShare = 1f;
            if (hp && Dragging)
            {
                var c = hp.transform.position; var firm = one.Valley.Ground as IFirmGround; float loose = firm != null ? firm.LooseDepth(c.x, c.z) : 0f;
                var dir = Player.FlatVelocity; dir.y = 0f; float sin = 0f;
                if (dir.sqrMagnitude > 0.01f) { dir.Normalize(); var g = one.Valley.Ground; float ah = g.SurfaceHeight(c.x + dir.x * 0.5f, c.z + dir.z * 0.5f) - g.SurfaceHeight(c.x - dir.x * 0.5f, c.z - dir.z * 0.5f); sin = ah / Mathf.Sqrt(1f + ah * ah); }
                if (firm != null) { float ah2 = firm.FirmHeight(c.x + dir.x * 0.5f, c.z + dir.z * 0.5f) - firm.FirmHeight(c.x - dir.x * 0.5f, c.z - dir.z * 0.5f); if (dir.sqrMagnitude > 0.01f) sin = ah2 / Mathf.Sqrt(1f + ah2 * ah2); }
                DragN = HoldRules.DragPullN(Hold, Mathf.Max(0f, hp.Mass - Mover.LiftKg), loose, sin); DragWalkShare = HoldRules.DragShare(Hold, DragN);
            }
            // the walk never runs away from what the hands hold: a grip lagging past 0.4 m slows it more, to a stop at 1.2 m
            if (hp && Dragging)
            {
                float lag = Vector3.Distance(Mover.GripPoint, HandTarget());
                DragWalkShare *= Mathf.Lerp(1f, 0.3f, Mathf.Clamp01((lag - 0.3f) / 0.6f));
                float turn = DragTurnDeg * Time.deltaTime * Mathf.Clamp01(1f - (lag - 0.3f) / 0.5f);
                dragYaw = Mathf.MoveTowardsAngle(dragYaw, one.Valley.Camera.Yaw, turn);
            }
            else dragYaw = one.Valley.Camera.Yaw;
            if (Bench) Player.SetSpeedShare(this, DragWalkShare);
            UpdateAim();
        }

        // LOOP-F (the Lead 12-17): a log is carried the way a person carries one: level, across both arms in front of the chest,
        // turning with the body; not hung from one hand. The host says which pieces (null: none). Driven by velocity each physics
        // step (it still collides on its way; gravity is held by the arms).
        public System.Func<HoldPiece, bool> AcrossArms;
        [Tooltip("A piece carried across the arms: its axis at this height of the body (share of the walker's height)")] public float acrossHeightShare = 0.55f;
        public bool CarryingAcross { get; private set; }
        void CarryAcross(HoldPiece p, float dt)
        {
            var b = p.Body; if (!b) return; CarryingAcross = true;
            float yaw = one.Valley.Camera.Yaw; var fwd = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward; var right = Quaternion.Euler(0f, yaw, 0f) * Vector3.right;
            float d = Player.Settings.radius + 0.08f + p.RadiusM + 0.12f;
            var want = Player.transform.position + Vector3.up * (Player.Settings.height * acrossHeightShare) + fwd * d;
            b.linearVelocity = Vector3.ClampMagnitude((want - b.worldCenterOfMass) * (0.5f / dt), 12f);
            var ax = p.Axis; var wantAx = Vector3.Dot(ax, right) >= 0f ? right : -right;
            (Quaternion.FromToRotation(ax, wantAx)).ToAngleAxis(out float ang, out var rAx);
            if (ang > 180f) ang -= 360f;
            b.angularVelocity = float.IsNaN(rAx.x) || Mathf.Abs(ang) < 0.01f ? Vector3.zero : Vector3.ClampMagnitude(rAx * (ang * Mathf.Deg2Rad * 0.5f / dt), 20f);
        }

        // physics by hand (the perf numbers time Physics.Simulate): off = Unity steps it as always
        public bool TimePhysics; public float LastSimMs { get; private set; }
        readonly System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();

        void FixedUpdate()
        {
            if (!Ready) return;
            float dt = Time.fixedDeltaTime;
            var h = HandTarget();
            Hand = h;
            shield.MovePosition(Player.transform.position);
            CarryingAcross = false;
            if (Mover.Piece)
            {
                var held = Mover.Piece;
                PhysicsMover.HandYaw = Dragging ? float.NaN : one.Valley.Camera.Yaw;
                PhysicsMover.TorchBend = Mathf.Clamp01((one.Valley.Camera.Pitch - 20f) / 35f);
                SlideMover.HandYaw = PhysicsMover.HandYaw; SlideMover.TorchBend = PhysicsMover.TorchBend;
                SlideMover.Pointing = Pointing; SlideMover.PointAt = PointAt;
                if (handBody) handBody.MovePosition(h);
                if (Across(held)) CarryAcross(held, dt); else Mover.Carry(h, handVel, dt);
                if (!Mover.Piece) { Unpin(); Physics.IgnoreCollision(held.Col, shieldCol, true); letGo.Add(held); Say($"the grip slipped off the {held.Name}"); }
                else
                {
                    if (Pointing) Poke(held);
                    if (Mover == (IHoldMover)SlideMover) CapTouched(held);
                }
            }
            CapStep();
            // pieces let go stay out of the walker until they are clear of the body
            for (int k = letGo.Count - 1; k >= 0; k--)
            {
                var p = letGo[k]; if (!p) { letGo.RemoveAt(k); continue; }
                var c = Player.transform.position + Vector3.up * (Player.Settings.height * 0.5f);
                var n = p.NearestOnAxis(c); var flat = n - c; flat.y = 0f;
                if (flat.magnitude > Player.Settings.radius + p.RadiusM + 0.25f || Time.time - p.ReleasedAt > 3f)
                { if (Bench) Physics.IgnoreCollision(p.Col, Player.Controller, false); Physics.IgnoreCollision(p.Col, shieldCol, true); letGo.RemoveAt(k); }
            }
            Glide(dt);
            SupportStep(); ApartStep(); TakeWatchStep();
            if (RuleRest)
                foreach (var p in Pieces)
                {
                    if (p.Held || p.Frozen || gliding.ContainsKey(p)) continue;
                    bool down = OnGround(p);
                    // HOLD-A3: a piece thrown or let go fast bites into the ground where it first comes down (earth and snow do
                    // not let wood skate on): most of its sliding speed and spin are gone at the first touch
                    if (p.Flying && down && Time.time - p.ReleasedAt > 0.1f)
                    {
                        p.Flying = false; var v = p.Body.linearVelocity;
                        p.Body.linearVelocity = new Vector3(v.x * LandingKeep, v.y * 0.5f, v.z * LandingKeep); p.Body.angularVelocity *= LandingKeep;
                    }
                    // HOLD-A3: let go on the ground (or come down there), once it is slow it lies where it is: a log let go on a
                    // slope does not roll away down it (on bare ground only: on other pieces the rule pose below settles it)
                    if (!p.Settling && down && !p.Flying && Time.time - p.ReleasedAt > 0.3f && Time.time - p.ReleasedAt < 30f
                        && p.Body.linearVelocity.sqrMagnitude < SlowRestMs * SlowRestMs && p.Body.angularVelocity.sqrMagnitude < 9f && !OnPieces(p))
                    { p.Freeze(); SlowRests++; continue; }
                    if (SpunInPlace(p)) { p.Freeze(); SpinRests++; continue; }
                    bool quiet = p.Body.IsSleeping() || (p.Body.linearVelocity.sqrMagnitude < 0.0025f && p.Body.angularVelocity.sqrMagnitude < 0.01f);
                    p.QuietS = quiet ? p.QuietS + dt : 0f;
                    // the one settle path (a soft set-down, a piece let go or thrown, one woken by the support rule): still for 0.4 s,
                    // it is frozen where it lies (no snap to a rule pose); one still creeping after 8 s at under 0.15 m/s too
                    bool creeping = p.Settling && Time.time - p.SettledFrom > 8f && p.Body.linearVelocity.sqrMagnitude < 0.0225f;
                    if (p.QuietS > 0.4f && Time.time - p.ReleasedAt > 0.3f || creeping) p.Freeze();
                }
            if (!RuleRest)
                foreach (var p in Pieces)
                {
                    if (p.Held || gliding.ContainsKey(p) || p.Body.isKinematic || p.Body.IsSleeping()) continue;
                    if (SpunInPlace(p)) { p.Body.linearVelocity = Vector3.zero; p.Body.angularVelocity = Vector3.zero; p.Body.Sleep(); SpinRests++; }
                }
            if (TimePhysics) { sw.Restart(); Physics.Simulate(dt); sw.Stop(); LastSimMs = (float)sw.Elapsed.TotalMilliseconds; }
        }

        // HOLD-A3: the share of its sliding speed a piece keeps at its first touch of the ground, and the speed under which a
        // piece on the ground is laid to rest where it is, m/s
        public const float LandingKeep = 0.3f, SlowRestMs = 0.5f;
        public int SlowRests { get; private set; }
        // the Lead 12-13: a piece whose centre has not moved 1 cm for 1 s while it still turns, mostly about its own axis, is put to rest:
        // a round stick wedged in a heap (pushed out of the wood a little every step) turned that into spin for ever, and one on flat
        // ground rolled on at under 1 cm/s for good (no rolling resistance in the physics). 1 mm caught the first, not the second
        public const float SpinStillM = 0.01f, SpinStillS = 1f;
        public int SpinRests { get; private set; }
        public static bool SpinRestOn = true;   // off only for the bench's before/after
        bool SpunInPlace(HoldPiece p)
        {
            if (!SpinRestOn) return false;
            var c = p.transform.position;
            if ((c - p.StillAt).sqrMagnitude > SpinStillM * SpinStillM) { p.StillAt = c; p.StillFrom = Time.time; return false; }
            if (Time.time - p.StillFrom < SpinStillS || Time.time - p.ReleasedAt < 0.3f) return false;
            var w = p.Body.angularVelocity; float wm = w.magnitude; if (wm < 0.05f) return false;
            return Mathf.Abs(Vector3.Dot(w, (p.B - p.A).normalized)) > 0.7f * wm;
        }
        // its lowest end (or its middle) within 6 cm of the firm ground under it
        public bool OnGround(HoldPiece p)
        {
            float r = p.RadiusM + 0.06f; var c = p.transform.position;
            return p.A.y - r <= GroundAt(p.A.x, p.A.z) || p.B.y - r <= GroundAt(p.B.x, p.B.z) || c.y - r <= GroundAt(c.x, c.z);
        }
        public bool Gliding(HoldPiece p) => gliding.ContainsKey(p);
        public bool OnPieces(HoldPiece p)
        {
            foreach (var q in Pieces)
            {
                if (q == p || q.Held) continue;
                SegSeg(p.A, p.B, q.A, q.B, out var a, out var b);
                if ((a - b).magnitude < p.RadiusM + q.RadiusM + 0.03f) return true;
            }
            return false;
        }

        // ---- HOLD-A2: what F takes, and where a set-down goes ----
        public HoldPiece Lit => lit;
        public bool HasGhost { get; private set; }
        Vector3 ghostPos; Quaternion ghostRot; string ghostWhy = ""; public string GhostWhy => ghostWhy;
        public Vector3 GhostPos => ghostPos;
        public string NoGhostWhy { get; private set; } = "";
        // the ghost's colour: blue = set down where it shows, amber = tossed, lands where it shows
        public static readonly Color GhostDrop = new Color(0.55f, 0.85f, 1f, 0.35f), GhostToss = new Color(1f, 0.72f, 0.35f, 0.35f);
        // HOLD-FEEL 3 (the director, 12-12: "it always snaps to 90"): the wheel turns the set-down, and the rule pose snaps only
        // inside SnapDeg of square to the piece under it or of parallel to a piece it touches; outside that it stays as aimed
        public float SetDownYawDeg { get; private set; }
        float wheelAcc;
        public const float WheelStepDeg = 5f, SnapDeg = 7f;
        public Quaternion GhostRot => ghostRot;
        public bool GhostSnapped { get; private set; }
        // HOLD-FEEL 3c: the line the ghost last squared to; kept while the aim stays inside its SnapDeg window (no hop between neighbours)
        Vector3 snapKeep;
        Vector3 SetDownAxis(HoldPiece p) => Quaternion.Euler(0f, SetDownYawDeg, 0f) * p.Axis;
        void UpdateAim()
        {
            HoldPiece want = null; Vector3 at = default;
            if (!Mover.Piece && Bench) want = Aimed(out at);
            if (lit != want) { if (lit) lit.SetHighlight(false); lit = want; if (lit) lit.SetHighlight(true); }
            gripMark.gameObject.SetActive(want); if (want) gripMark.position = at;
            // holding in rest (b): where letting go now would put it (only over other pieces: on bare ground it just drops)
            HasGhost = false;
            var hp = Mover.Piece;
            // (only when looking down to set it down: walking with it, looking ahead, there is no ghost in the way)
            Tossing = false; HasCross = false; TossShare = 0f; TossShortM = 0f;
            if (hp && !Dragging && !Pointing && CrossPoint(hp, out var cp))
            {
                HasCross = true; CrossPt = cp; CrossFromHandsM = Vector3.Distance(HandTarget(), cp);
                TossShare = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(SetReachM - BlendM, SetReachM + BlendM, CrossFromHandsM));
                var over = cp;
                if (CrossFromHandsM > SetReachM) { Tossing = true; TossPlan(hp, cp, out tossV, out var land, out float sh); TossLand = land; TossShortM = sh; over = land; }
                if (RuleRest)
                {
                    GhostSnapped = false;
                    bool any = DropPose(hp, SetDownAxis(hp), over, out var pos, out var rot, out string why);
                    if (any) { HasGhost = true; ghostPos = pos; ghostRot = rot; ghostWhy = why; }
                    snapKeep = HasGhost && GhostSnapped ? Flat(ghostRot * Vector3.up) : Vector3.zero;
                    NoGhostWhy = HasGhost ? "" : why;
                }
            }
            else if (hp) NoGhostWhy = Dragging ? "dragging" : Pointing ? "pointing" : "no crosshair point";
            if (Tossing && !TossArmed) HasGhost = false; // beyond reach the landing ghost shows only while F is held
            // PLAY-FIX-17 (hold.q_lets_go): a piece falls where it falls, so no place is shown for it
            ghost.gameObject.SetActive(HasGhost && !QLetsGo.On);
            if (HasGhost) { var gc = Color.Lerp(GhostDrop, GhostToss, TossShare); ghostMat.SetColor("_BaseColor", gc); ghostMat.color = gc; }
            if (HasGhost) { ghost.SetPositionAndRotation(ghostPos, ghostRot); ghost.localScale = new Vector3(hp.RadiusM * 2.05f, hp.LengthM * 0.5f, hp.RadiusM * 2.05f); }
        }
        // HOLD-FEEL 6: the let-go pose: level, on the line the wheel aims (squared within SnapDeg of the piece under it or a
        // neighbour, the only help left), straight under where it is held, DropM above the first thing it would touch coming down
        public bool DropPose(HoldPiece p, Vector3 axis, out Vector3 pos, out Quaternion rot, out string why) => DropPose(p, axis, p.transform.position, out pos, out rot, out why);
        // HOLD-FEEL 8: the same pose centred over a point (the crosshair point in reach, the landing point of a toss)
        public bool DropPose(HoldPiece p, Vector3 axis, Vector3 over, out Vector3 pos, out Quaternion rot, out string why)
        {
            float r = p.RadiusM, half = p.LengthM * 0.5f; var c = new Vector3(over.x, Mathf.Max(p.transform.position.y, over.y + r + 0.02f), over.z);
            var flat = Flat(axis); if (flat.sqrMagnitude < 1e-4f) flat = Vector3.right; flat.Normalize();
            HoldPiece under = null; float underD = float.MaxValue;
            foreach (var q in Pieces)
            {
                if (q == p || q.Held) continue;
                SegSeg(Flat(c - flat * half), Flat(c + flat * half), Flat(q.A), Flat(q.B), out var a, out var b);
                float d = (a - b).magnitude; if (d > r + q.RadiusM + 0.12f || q.transform.position.y + q.RadiusM > c.y + 0.02f) continue;
                if (d < underD) { underD = d; under = q; }
            }
            var dir = SnapDir(p, c, flat, under);
            rot = Quaternion.FromToRotation(Vector3.up, dir); pos = c; why = "nothing under it";
            var top = c; top.y += 0.6f; float cr = r * 0.98f; var a0 = top - dir * Mathf.Max(0f, half - cr); var b0 = top + dir * Mathf.Max(0f, half - cr);
            float best = 4f; HoldPiece hitQ = null; bool hit = false;
            foreach (var h in Physics.CapsuleCastAll(a0, b0, cr, Vector3.down, 4f, ~0, QueryTriggerInteraction.Ignore))
            {
                if (h.collider is CharacterController || h.collider == shieldCol || h.collider == p.Col || h.distance <= 0f) continue;
                var hq = h.collider.GetComponentInParent<HoldPiece>(); if (hq && hq.Held) continue;
                if (h.distance < best) { best = h.distance; hitQ = hq; hit = true; }
            }
            if (!hit) return false;
            pos.y = top.y - best + DropM; why = hitQ ? $"onto the {hitQ.Name}" : "onto the ground";
            return true;
        }
        public float PointErrDeg => SlideMover.PointErrDeg;
        // HOLD-FEEL 10 (the director 12-13): the wood a held stick (B, kinematic) touches is capped in speed by its own weight, so
        // the stick moves a twig and barely a log and flings nothing: Rigidbody.maxLinearVelocity = clamp(pushCapK / kg) while it
        // touches and for 0.3 s after (its spin capped to match; short, so a piece knocked off a pile soon falls freely); then the old caps come back
        readonly Dictionary<HoldPiece, (float until, float lin, float ang)> capped = new Dictionary<HoldPiece, (float, float, float)>();
        public int CappedNow => capped.Count;
        public float PushCapMS(float kg) => Mathf.Clamp(Hold.pushCapK / Mathf.Max(0.01f, kg), Hold.pushCapMinMS, Hold.pushCapMaxMS);
        void CapTouched(HoldPiece held)
        {
            float half = held.LengthM * 0.5f; var ax = held.transform.up; var c = held.transform.position;
            // a hand's width ahead of the contact: the cap is on before the stick reaches the piece, not one step after
            int n = Physics.OverlapCapsuleNonAlloc(c - ax * half, c + ax * half, held.RadiusM + 0.3f, pokeHits, ~0, QueryTriggerInteraction.Ignore);
            for (int k = 0; k < n; k++)
            {
                var q = pokeHits[k].GetComponentInParent<HoldPiece>();
                if (!q || q == held || q.Held || q.Mass > Hold.dragFromKg) continue;
                Cap(q, 0.3f);
            }
        }
        void Cap(HoldPiece q, float forS)
        {
            var b = q.Body; float cap = PushCapMS(q.Mass);
            var was = capped.TryGetValue(q, out var e) ? e : (0f, b.maxLinearVelocity, b.maxAngularVelocity);
            capped[q] = (Mathf.Max(was.Item1, Time.time + forS), was.Item2, was.Item3);
            b.maxLinearVelocity = cap; b.maxAngularVelocity = Mathf.Min(was.Item3, cap / Mathf.Max(0.05f, q.LengthM * 0.5f));
        }
        // HOLD-FEEL 10b (the director 12-13: "the collision always exists right when we drop it"): set down or tossed, the piece
        // collides with all wood at once (the take's and the release's pass-through end here). Where it overlaps wood at that
        // instant nothing is flung: it and that wood are pushed apart no faster than Hold.takeDepenMS, and that wood is under its
        // weight's speed cap for a second
        public int DropOverlaps { get; private set; }
        public bool EndApartOnDrop = true;
        public bool IgnoringWith(HoldPiece p, HoldPiece q) { foreach (var (a, b) in apart) if ((a == p && b == q) || (a == q && b == p)) return true; return false; }
        void EndApart(HoldPiece p)
        {
            if (!EndApartOnDrop) return;
            for (int k = apart.Count - 1; k >= 0; k--)
            {
                var (a, b) = apart[k]; if (a != p && b != p) continue;
                var q = a == p ? b : a; apart.RemoveAt(k); EndedApart++;
                if (q && p.Col && q.Col) Physics.IgnoreCollision(p.Col, q.Col, false);
            }
        }
        public int EndedApart { get; private set; }
        // where it lies when let go (the set-down pose, or the hands' for a drop): the wood it overlaps
        void CapOverlaps(HoldPiece p)
        {
            bool any = false;
            foreach (var q in Pieces)
            {
                if (!q || q == p || q.Held) continue;
                SegSeg(p.A, p.B, q.A, q.B, out var x, out var y);
                if ((x - y).magnitude >= p.RadiusM + q.RadiusM + 0.005f) continue;
                any = true; DropOverlaps++;
                q.Body.maxDepenetrationVelocity = Hold.takeDepenMS; depenCapped.Add((q, Time.time + 1f));
                if (q.Mass <= Hold.dragFromKg) Cap(q, 1f);
            }
            if (any) { p.Body.maxDepenetrationVelocity = Hold.takeDepenMS; depenCapped.Add((p, Time.time + 1f)); if (p.Mass <= Hold.dragFromKg) Cap(p, 1f); }
        }
        // Rigidbody.maxLinearVelocity is applied before the contacts are solved, so a shove can leave a piece faster for a step:
        // right after each physics step the capped pieces are brought back under their cap
        readonly WaitForFixedUpdate afterStep = new WaitForFixedUpdate();
        System.Collections.IEnumerator CapAfterStep()
        {
            while (true)
            {
                yield return afterStep;
                foreach (var kv in capped)
                {
                    var q = kv.Key; if (!q || q.Body.isKinematic) continue;
                    var b = q.Body; float cap = b.maxLinearVelocity; var v = b.linearVelocity;
                    if (v.sqrMagnitude > cap * cap) b.linearVelocity = v * (cap / v.magnitude);
                }
            }
        }
        readonly List<HoldPiece> capDone = new List<HoldPiece>();
        void CapStep()
        {
            if (capped.Count == 0) return;
            capDone.Clear();
            foreach (var kv in capped) if (!kv.Key || Time.time > kv.Value.until) capDone.Add(kv.Key);
            foreach (var q in capDone) { var e = capped[q]; capped.Remove(q); if (q) { q.Body.maxLinearVelocity = e.lin; q.Body.maxAngularVelocity = e.ang; } }
        }
        // letting go of the right mouse: the stick swings back to the torch line through the wood near it (no fling on the way),
        // each pair colliding again once apart (the take's rule: ApartStep, after Hold.takeApartS)
        public int ReleaseThrough { get; private set; }
        void ReleaseApart(HoldPiece held)
        {
            float reach = held.LengthM * 0.5f + 0.5f;
            foreach (var q in Pieces)
            {
                if (!q || q == held || q.Held || apart.Contains((held, q))) continue;
                if (Vector3.Distance(q.NearestOnAxis(held.transform.position), held.transform.position) > reach + q.RadiusM) continue;
                Physics.IgnoreCollision(held.Col, q.Col, true); apart.Add((held, q)); ReleaseThrough++;
            }
            apartFrom = Time.time;
        }
        // HOLD-FEEL 5: where the crosshair meets the world (past the held piece itself), or 30 m out
        Vector3 CrosshairPoint(HoldPiece held)
        {
            var ray = Cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f)); float best = 30f; var at = ray.GetPoint(30f);
            foreach (var h in Physics.RaycastAll(ray, 30f, ~0, QueryTriggerInteraction.Ignore))
            {
                if (h.collider == held.Col || h.collider == Player.Controller || h.collider == shieldCol) continue;
                if (h.distance < best) { best = h.distance; at = h.point; }
            }
            return at;
        }
        // the pointed tip wakes a resting piece it touches (up to Hold.dragFromKg) so the kinematic stick can shove it
        readonly Collider[] pokeHits = new Collider[16];
        void Poke(HoldPiece held)
        {
            var g = Mover.GripPoint; var tip = Vector3.Distance(held.A, g) > Vector3.Distance(held.B, g) ? held.A : held.B;
            int n = Physics.OverlapSphereNonAlloc(tip, held.RadiusM + 0.06f, pokeHits, ~0, QueryTriggerInteraction.Ignore);
            for (int k = 0; k < n; k++)
            {
                var q = pokeHits[k].GetComponentInParent<HoldPiece>();
                if (!q || q == held || q.Held || q.Mass > Hold.dragFromKg) continue;
                if (q.Frozen) { gliding.Remove(q); q.Thaw(); PokedWoken++; Watch(q); }
                // pushed, it counts as just let go: once the tip leaves it and it is slow, it lies where it is (a poked log on a
                // slope does not roll on down it)
                q.ReleasedAt = Time.time;
            }
        }
        // HOLD-FEEL 3: the line a set-down takes: as aimed (flat), unless within SnapDeg of along or across the piece under it, or
        // of parallel to a piece it touches (beside it on the ground too: two logs laid side by side)
        Vector3 SnapDir(HoldPiece p, Vector3 centre, Vector3 flat, HoldPiece under)
        {
            float r = p.RadiusM, half = p.LengthM * 0.5f;
            var dir = flat; GhostSnapped = false; float bestAng = SnapDeg; bool keepOk = false;
            void Try(Vector3 c) { c.y = 0f; if (c.sqrMagnitude < 1e-6f) return; c.Normalize(); float d = Vector3.Dot(flat, c); float ang = Mathf.Acos(Mathf.Clamp01(Mathf.Abs(d))) * Mathf.Rad2Deg; if (ang <= bestAng) { bestAng = ang; dir = c * Mathf.Sign(d == 0f ? 1f : d); GhostSnapped = true; } }
            // the line kept from before wins while it is still one of the candidates and the aim is inside its window
            void Keep(Vector3 c) { c.y = 0f; if (c.sqrMagnitude < 1e-6f || snapKeep == Vector3.zero) return; c.Normalize(); if (Mathf.Abs(Vector3.Dot(c, snapKeep)) > 0.99996f && Mathf.Acos(Mathf.Clamp01(Mathf.Abs(Vector3.Dot(flat, c)))) * Mathf.Rad2Deg <= SnapDeg) keepOk = true; }
            if (under) { Keep(under.Axis); Keep(Vector3.Cross(Vector3.up, Flat(under.Axis))); }
            foreach (var q in Pieces)
            {
                if (q == p || q == under || q.Held) continue;
                SegSeg(Flat(centre - flat * half), Flat(centre + flat * half), Flat(q.A), Flat(q.B), out var na0, out var nb0);
                // a looser reach than a new neighbour's (0.05 m): the kept line does not drop out at the edge as the line turns
                if ((na0 - nb0).magnitude <= r + q.RadiusM + 0.25f) Keep(q.Axis);
            }
            if (keepOk) { GhostSnapped = true; return (Vector3.Dot(flat, snapKeep) >= 0f ? snapKeep : -snapKeep).normalized; }
            if (under) { Try(under.Axis); Try(Vector3.Cross(Vector3.up, Flat(under.Axis))); }
            foreach (var q in Pieces)
            {
                if (q == p || q == under || q.Held) continue;
                SegSeg(Flat(centre - flat * half), Flat(centre + flat * half), Flat(q.A), Flat(q.B), out var na, out var nb);
                if ((na - nb).magnitude <= r + q.RadiusM + 0.05f) Try(q.Axis);
            }
            return dir.normalized;
        }
        float GroundAt(float x, float z) => one.Valley.Ground is IFirmGround fg ? fg.FirmHeight(x, z) : one.Valley.Ground.SurfaceHeight(x, z);

        // a short kinematic glide into a rule pose, then frozen there
        readonly Dictionary<HoldPiece, (Vector3 from, Quaternion rfrom, Vector3 to, Quaternion rto, float t, float dur)> gliding = new Dictionary<HoldPiece, (Vector3, Quaternion, Vector3, Quaternion, float, float)>();
        readonly HashSet<HoldPiece> settleAfter = new HashSet<HoldPiece>();
        public int Placed { get; private set; }
        public void PlaceInto(HoldPiece p, Vector3 pos, Quaternion rot, bool settle = false)
        {
            if (settle) { settleAfter.Add(p); pos += Vector3.up * 0.03f; } else settleAfter.Remove(p);
            p.Body.linearVelocity = Vector3.zero; p.Body.angularVelocity = Vector3.zero; p.Body.isKinematic = true;
            float dur = Mathf.Clamp(Vector3.Distance(p.transform.position, pos) / 2.5f, 0.12f, 0.4f);
            gliding[p] = (p.transform.position, p.transform.rotation, pos, rot, 0f, dur); Placed++;
        }
        readonly List<HoldPiece> glideDone = new List<HoldPiece>();
        void Glide(float dt)
        {
            glideDone.Clear();
            foreach (var kv in new List<KeyValuePair<HoldPiece, (Vector3 from, Quaternion rfrom, Vector3 to, Quaternion rto, float t, float dur)>>(gliding))
            {
                var p = kv.Key; var g = kv.Value; if (!p || p.Held) { glideDone.Add(p); continue; }
                g.t += dt; float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(g.t / g.dur));
                p.Body.MovePosition(Vector3.Lerp(g.from, g.to, k)); p.Body.MoveRotation(Quaternion.Slerp(g.rfrom, g.rto, k));
                gliding[p] = g;
                if (g.t >= g.dur) { p.transform.SetPositionAndRotation(g.to, g.rto); p.Body.position = g.to; p.Body.rotation = g.rto; glideDone.Add(p); p.Body.isKinematic = false; if (settleAfter.Remove(p)) { if (!letGo.Contains(p)) letGo.Add(p); } else p.Freeze(); }
            }
            foreach (var p in glideDone) gliding.Remove(p);
        }

        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        // the closest points of two segments
        public static void SegSeg(Vector3 p1, Vector3 q1, Vector3 p2, Vector3 q2, out Vector3 c1, out Vector3 c2)
        {
            Vector3 d1 = q1 - p1, d2 = q2 - p2, r = p1 - p2; float a = Vector3.Dot(d1, d1), e = Vector3.Dot(d2, d2), f = Vector3.Dot(d2, r), s, t;
            if (a <= 1e-8f && e <= 1e-8f) { c1 = p1; c2 = p2; return; }
            if (a <= 1e-8f) { s = 0f; t = Mathf.Clamp01(f / e); }
            else
            {
                float c = Vector3.Dot(d1, r);
                if (e <= 1e-8f) { t = 0f; s = Mathf.Clamp01(-c / a); }
                else
                {
                    float b = Vector3.Dot(d1, d2), den = a * e - b * b;
                    s = den > 1e-8f ? Mathf.Clamp01((b * f - c * e) / den) : 0f;
                    t = (b * s + f) / e;
                    if (t < 0f) { t = 0f; s = Mathf.Clamp01(-c / a); } else if (t > 1f) { t = 1f; s = Mathf.Clamp01((b - c) / a); }
                }
            }
            c1 = p1 + d1 * s; c2 = p2 + d2 * t;
        }

        void LateUpdate()
        {
            if (!Ready || !Cam) return;
            // the camera never looks out through a piece: one near the eye is drawn as a shadow only
            var eye = Cam.transform.position;
            foreach (var p in Pieces)
            {
                if (!p.Held && !letGo.Contains(p)) { continue; }
                p.SetSeen(Vector3.Distance(p.NearestOnAxis(eye), eye) > p.RadiusM + 0.35f);
            }
        }

        // ---- the pile tests ----
        // every resting piece (not held) to this share of its start radius. Rest (a): only the collider changes (PhysX decides
        // what wakes). Rest (b): the rule pose is redone bottom-up: each frozen piece sweeps down to its new support.
        public int ShrinkResting(float share)
        {
            var list = new List<HoldPiece>(); foreach (var p in Pieces) if (!p.Held) list.Add(p);
            ShrinkSome(list, share); return list.Count;
        }
        public int ShrinkSome(List<HoldPiece> list, float share)
        {
            list.Sort((a, b) => a.transform.position.y.CompareTo(b.transform.position.y));
            int moved = 0;
            foreach (var p in list)
            {
                bool was = p.Frozen; p.ShrinkTo(share);
                // the support rule: thinner, it no longer touches what held it: it wakes, falls, settles (what rests on it follows)
                if (was && GapBelow(p, 1f) > SupportGapM) { Wake(p, "burned thinner"); moved++; }
            }
            Physics.SyncTransforms();
            Say($"shrunk {list.Count} resting pieces to {share * 100f:0} % ({(RuleRest ? moved + " woken by the support rule" : "physics decides")})");
            return moved;
        }

        // ---- HOLD-FEEL 7: the support rule (approved 12-12; the director dug under a pile and it floated) ----
        // When what holds a frozen piece changes, it wakes to physics, falls, settles and is frozen again where it lies; pieces
        // resting on a woken piece wake once it has moved 1 cm, so a pile slumps. One rule for every cause: the ground under it dug,
        // levelled or its snow gone (the ground grid's change events, checked once a step over the changed box), a piece under it
        // taken (GrabAt), burned thinner (ShrinkResting) or moved (a woken or poked piece). Nothing is checked every frame: a frozen
        // piece keeps the gaps under it (7 points along it) from when it froze; a change re-measures only the pieces over the box.
        public const float SupportGapM = RestRule<HoldPiece>.SupportGapM;
        // FIRE2-REST: the records and the step live in the shared RestRule (Core); the bench feeds it its pieces and the firm ground
        RestRule<HoldPiece> rest;
        RestRule<HoldPiece> Rest => rest ??= new RestRule<HoldPiece>(Pieces, GroundAt) { OnWake = p => gliding.Remove(p) };
        GroundData supportData; FineGround supportFine;
        public int SupportWoken => Rest.Woken;
        public int SupportChecked => Rest.Checked;
        public int SupportLifted => Rest.Lifted;
        public float SupportMs => Rest.Ms;
        public float SupportMsMax { get => Rest.MsMax; set => Rest.MsMax = value; }
        public string LastWakeWhy => Rest.LastWakeWhy;
        void HookSupport(bool on)
        {
            if (on)
            {
                supportFine = one && one.Dig ? one.Dig.Fine : null; supportData = supportFine != null ? supportFine.Data : null;
                Rest.Hook(supportData);
                if (supportFine != null && !supportFine.OnGrid) supportFine.Changed += OnFine;
            }
            else
            {
                Rest.Unhook();
                if (supportFine != null) supportFine.Changed -= OnFine;
                supportData = null; supportFine = null;
            }
        }
        void OnFine(int fi0, int fj0, int fi1, int fj1) { var d = supportData; float f = supportFine.Fine; MarkBox(d.Origin.x + (fi0 - 1) * f, d.Origin.y + (fj0 - 1) * f, d.Origin.x + (fi1 + 1) * f, d.Origin.y + (fj1 + 1) * f); }
        // a world xz box whose ground changed (checked at the next physics step)
        public void MarkBox(float x0, float z0, float x1, float z1) => Rest.MarkBox(x0, z0, x1, z1);
        void SupportStep() => Rest.Step();
        void Watch(HoldPiece p) => Rest.Watch(p);
        void Wake(HoldPiece p, string why) => Rest.Wake(p, why);
        readonly List<HoldPiece> wokeNow = new List<HoldPiece>();
        readonly List<(HoldPiece a, HoldPiece b)> apart = new List<(HoldPiece, HoldPiece)>();
        // pairs kept from colliding (a taken piece and the pieces near it at the take): together again once they are apart, held
        // or not (HOLD-FEEL 9: back on in the hand). TakeThrough counts pairs made, ApartBack pairs given back
        public int TakeThrough { get; private set; }
        // off = the take before HOLD-FEEL 9 (only what rested on it passes through, and only while neither is held)
        public bool PassThroughOnTake = true;
        public int ApartBack { get; private set; }
        public int ApartLeft => apart.Count;
        // HOLD-FEEL 9b (the director 12-12: "a moment of non-overlap during the transit turns collision back on too early"): after
        // a take no pair is given back before Hold.takeApartS has passed; only then the apart check starts
        float apartFrom = -99f;
        void ApartStep()
        {
            if (PassThroughOnTake && Time.time - apartFrom < Hold.takeApartS) return;
            for (int k = apart.Count - 1; k >= 0; k--)
            {
                var (a, b) = apart[k];
                if (!a || !b) { apart.RemoveAt(k); continue; }
                if (!PassThroughOnTake && (a.Held || b.Held)) continue;
                SegSeg(a.A, a.B, b.A, b.B, out var x, out var y);
                if ((x - y).magnitude > a.RadiusM + b.RadiusM + 0.03f) { Physics.IgnoreCollision(a.Col, b.Col, false); apart.RemoveAt(k); ApartBack++; }
            }
        }
        void WakeAbove(HoldPiece m, string why, List<HoldPiece> woke = null) => Rest.WakeAbove(m, why, woke);

        // HOLD-FEEL 9b (the Lead's suspect: frozen wood rests with small overlaps; woken by a take, the solver pushes them apart at
        // full depenetration speed): every piece near a take gets maxDepenetrationVelocity Hold.takeDepenMS until it rests again.
        // Each take is watched for TakeWatchS: the fastest other piece (sideways or up), whether the taken piece touched it at the
        // take, and how deep it overlapped any piece then. LastTake holds the line; it is also said in the log
        public const float TakeWatchS = 3f, DefaultDepenMS = 10f;
        readonly List<HoldPiece> takeNear = new List<HoldPiece>(); readonly HashSet<HoldPiece> takeTouch = new HashSet<HoldPiece>();
        readonly Dictionary<HoldPiece, float> takeDeep = new Dictionary<HoldPiece, float>(); readonly List<(HoldPiece p, float until)> depenCapped = new List<(HoldPiece, float)>();
        float takeUntil = -1f; HoldPiece takeFast; string takeWhat = "";
        public float LastTakeFastMS { get; private set; }
        public bool LastTakeFastTouched { get; private set; }
        public float LastTakeFastDeepM { get; private set; }
        public string LastTake { get; private set; } = "";
        public bool TakeWatching => takeUntil > 0f;
        void StartTakeWatch(HoldPiece p, float near)
        {
            takeNear.Clear(); takeTouch.Clear(); takeDeep.Clear(); takeFast = null; LastTakeFastMS = 0f; takeWhat = p.Kind;
            var pc = p.transform.position;
            foreach (var q in Pieces)
            {
                if (!q || q == p || q.Held || Vector3.Distance(q.transform.position, pc) > near + q.LengthM * 0.5f) continue;
                takeNear.Add(q);
                SegSeg(p.A, p.B, q.A, q.B, out var x, out var y); if ((x - y).magnitude < p.RadiusM + q.RadiusM + 0.01f) takeTouch.Add(q);
                if (PassThroughOnTake) { q.Body.maxDepenetrationVelocity = Hold.takeDepenMS; depenCapped.Add((q, Time.time + TakeWatchS)); }
            }
            foreach (var q in takeNear)
            {
                float deep = 0f;
                foreach (var o in takeNear) { if (o == q) continue; SegSeg(q.A, q.B, o.A, o.B, out var x, out var y); deep = Mathf.Max(deep, q.RadiusM + o.RadiusM - (x - y).magnitude); }
                takeDeep[q] = deep;
            }
            takeUntil = Time.time + TakeWatchS;
        }
        void TakeWatchStep()
        {
            for (int k = depenCapped.Count - 1; k >= 0; k--)
            {
                var (q, until) = depenCapped[k];
                if (!q) { depenCapped.RemoveAt(k); continue; }
                if (Time.time > until && (q.Frozen || q.Held || q.Body.IsSleeping() || Time.time > until + 10f)) { q.Body.maxDepenetrationVelocity = DefaultDepenMS; depenCapped.RemoveAt(k); }
            }
            if (takeUntil < 0f) return;
            foreach (var q in takeNear)
            {
                if (!q || q.Held || q.Body.isKinematic) continue; var v = q.Body.linearVelocity;
                float sp = Mathf.Max(new Vector2(v.x, v.z).magnitude, v.y);
                if (sp > LastTakeFastMS) { LastTakeFastMS = sp; takeFast = q; }
            }
            if (Time.time < takeUntil) return;
            takeUntil = -1f;
            LastTakeFastTouched = takeFast && takeTouch.Contains(takeFast); LastTakeFastDeepM = takeFast && takeDeep.TryGetValue(takeFast, out var dp) ? dp : 0f;
            LastTake = takeFast ? $"take of the {takeWhat}: fastest other piece the {takeFast.Name} at {LastTakeFastMS:0.00} m/s (sideways or up); it {(LastTakeFastTouched ? "touched" : "did not touch")} the taken piece at the take; it overlapped a piece by {LastTakeFastDeepM * 100f:0.0} cm then; {takeNear.Count} pieces near, {takeTouch.Count} touching"
                                : $"take of the {takeWhat}: nothing near moved ({takeNear.Count} pieces near)";
            Debug.Log("HOLD " + LastTake);
        }
        public int RestRecords => Rest.Records;
        // the worst gap under any frozen piece (a gap = it floats)
        public float WorstFloat(IEnumerable<HoldPiece> list, out HoldPiece worst) => RestRule<HoldPiece>.WorstFloat(list, out worst);

        // how far a piece is above what holds it, m (its own collider left out; the walker and the keep-out too): a gap = it floats
        public static float GapBelow(HoldPiece p, float max = 0.5f)
        {
            var c = p.Col; bool was = c.enabled; c.enabled = false;
            float r = p.RadiusM * 0.98f; Vector3 a = p.A + p.Axis * r, b = p.B - p.Axis * r; float lift = 0.01f;
            var hits = Physics.CapsuleCastAll(a + Vector3.up * lift, b + Vector3.up * lift, r, Vector3.down, max + lift, ~0, QueryTriggerInteraction.Ignore);
            c.enabled = was; float best = max;
            foreach (var h in hits)
            {
                if (h.collider is CharacterController || h.collider.name == "body keep-out") continue;
                if (h.distance <= 0f) { best = 0f; continue; }   // already touching (the start overlaps it)
                best = Mathf.Min(best, Mathf.Max(0f, h.distance - lift));
            }
            return best;
        }
        public int Awake { get { int n = 0; foreach (var p in Pieces) if (!p.Asleep) n++; return n; } }
        public int FrozenCount { get { int n = 0; foreach (var p in Pieces) if (p.Frozen) n++; return n; } }

        // ---- the HUD: crosshair and the mover label ----
        GUIStyle label;
        void OnGUI()
        {
            if (!Ready || !Bench) return;
            float cx = Screen.width * 0.5f, cy = Screen.height * 0.5f; var old = GUI.color;
            var aimed = lit;
            GUI.color = Mover.Piece ? new Color(1f, 0.75f, 0.3f) : aimed ? new Color(0.5f, 1f, 0.5f) : new Color(1f, 1f, 1f, 0.8f);
            GUI.DrawTexture(new Rect(cx - 7f, cy - 1f, 14f, 2f), Texture2D.whiteTexture); GUI.DrawTexture(new Rect(cx - 1f, cy - 7f, 2f, 14f), Texture2D.whiteTexture);
            GUI.color = old;
            if (label == null) label = new GUIStyle(GUI.skin.label) { fontSize = 15, richText = true };
            var held = Mover.Piece;
            // HOLD-FEEL 4 (the director asked what "shrink resting" was): the mover, rest mode, shrink and the piece counts are
            // debug lines, shown only with F3; the player sees what the hands do and the keys for it
            string dbg = DebugOn ? (held ? $"<b>mover {Mover.Name}</b>   " : "") + $"{(MoverOverride >= 0 ? "[Tab] override on" : "by weight   [Tab] override")}\nrest {(RuleRest ? "(b) physics until asleep, then a rule pose" : "(a) full physics")}   [M]      shrink resting [K]\n" : "";
            string s = dbg +
                       (held ? (Dragging ? $"dragging the {held.Name} {held.Mass:0} kg: lifting {Mover.LiftKg:0} kg, pulling {DragN:0} N, walk x{DragWalkShare:0.00}   F let go" : $"holding the {held.Name} {held.Mass:0.##} kg, lifting {Mover.LiftKg:0} kg   F let go") : aimed ? $"F: take the {aimed.Name} ({aimed.Mass:0.##} kg)" : "F: take what is lit (nothing in reach)") +
                       (held && !Dragging && !GE.Survival.Core.WheelGate.BarOnly ? "   wheel: turn" : "") +
                       (held && !Dragging && (Pointing || Mover == (IHoldMover)SlideMover && SlideMover.Torch) ? (Pointing ? "   pointing (right mouse)" : "   right mouse point it") : "") +
                       (DebugOn ? $"\npieces {Pieces.Count}: awake {Awake}, frozen {FrozenCount}" + (Time.time < sayUntil ? "\n" + LastSay : "") : "");
            GUI.Label(new Rect(16f, Screen.height - 120f, 900f, 110f), s, label);
        }
    }
}
