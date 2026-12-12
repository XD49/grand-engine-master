using System.Collections.Generic;
using GE.Survival.Core;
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
    // set it down (rest (b): into the shown rule pose when there is one, else it drops with the hand's speed), G throw at the
    // crosshair, F3 debug: then Tab overrides the mover (HOLD-FEEL 1: by weight, carried B / dragged A), M rest mode (a full physics / b physics until asleep, then a frozen
    // rule pose; (b) is the default), K shrink every resting piece to 70 %.
    // HOLD-A2: a piece over Hold.dragFromKg is dragged at the left side, not carried: the walk slows by what the hands lift and
    // by the pull the dragged part needs (ground, loose snow, slope); nothing pulls the walker back.
    [DefaultExecutionOrder(5200)]
    public sealed class HoldRig : MonoBehaviour
    {
        [SerializeField] OneRig one;
        public HoldSettings Hold = new HoldSettings();
        public float WoodKgM3 = 500f;
        public void EditorSet(OneRig o) { one = o; } // the scene maker only

        public OneRig One => one;
        public bool Ready { get; private set; }
        public bool InputOn = true;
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
        Transform gripMark, ghost; Material markMat, ghostMat, fallMat; HoldPiece lit;
        readonly List<HoldPiece> letGo = new List<HoldPiece>();

        public Vector3 At(float u, float z) { var v = one.Valley; float x = v.Gen.Centre(z) + u; return new Vector3(x, v.Ground.SurfaceHeight(x, z), z); }
        public Walker Player => one.Valley.Player;
        public Camera Cam => one.Valley.Camera.Cam;
        public Vector3 Chest => Player.transform.position + Vector3.up * 1.2f;
        public Vector3 Hand { get; private set; }
        public Vector3 HandVelocity => handVel;

        void Start()
        {
            if (!one) { Debug.LogError("HoldRig: needs the OneRig"); enabled = false; return; }
            PhysicsMover = new PhysicsHold(Hold);
            SlideMover = new SlideHold(Hold);
            movers = new IHoldMover[] { PhysicsMover, SlideMover };
        }

        void OnDestroy() { if (one != null && one.Valley != null && one.Valley.Chunks != null) one.Valley.Chunks.Baked -= OnBaked; foreach (var m in new Object[] { wood, glow, stepMat, markMat, ghostMat }) if (m) Destroy(m); if (Player) { Player.SetLoad(this, 0f); Player.SetSpeedShare(this, 1f); } }

        void Build()
        {
            var v = one.Valley; var d = v.Ground; var gen = v.Gen;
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
            Player.Place(StartAt, 0f); cam.ResetView(0f); cam.LookDownMin = 70f; cam.Boom = BenchBoom(cam.Settings); lastHand = HandTarget(); haveHand = false;
            // (FIRE2-GATE, Coder 4: the boom drops looking down; HOLD-FEEL 2: the bench's own, gentler boom)
            // what F will take: the piece is lit and a small ball shows the grip; the rule pose a set-down goes to is a ghost
            markMat = new Material(Shader.Find("Universal Render Pipeline/Unlit")) { color = new Color(1f, 0.85f, 0.35f) };
            var gm = GameObject.CreatePrimitive(PrimitiveType.Sphere); gm.name = "grip mark"; Destroy(gm.GetComponent<Collider>()); gm.transform.SetParent(root, false);
            gm.transform.localScale = Vector3.one * 0.07f; gm.GetComponent<Renderer>().sharedMaterial = markMat; gm.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; gripMark = gm.transform; gm.SetActive(false);
            ghostMat = Ghostly(new Color(0.55f, 0.85f, 1f, 0.35f));
            // HOLD-FEEL 3c: a set-down that would not hold still shows where it would go, dim grey (F drops it, it will fall)
            fallMat = Ghostly(new Color(0.6f, 0.6f, 0.6f, 0.12f));
            var gh = GameObject.CreatePrimitive(PrimitiveType.Cylinder); gh.name = "set-down ghost"; Destroy(gh.GetComponent<Collider>()); gh.transform.SetParent(root, false);
            gh.GetComponent<Renderer>().sharedMaterial = ghostMat; gh.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; ghost = gh.transform; gh.SetActive(false);
            Debug.Log($"HOLD bench stamped: pad y {PadY:0.00}, ramp {RampDeg} deg up {RampRise} m over {RampRun:0.0} m, snow {SnowDepth} m over z {SnowZ0:0.0}..{SnowZ1:0.0}; {touched} cells; {Pieces.Count} pieces");
            one.Valley.Chunks.Baked += OnBaked;
            Ready = true;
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
        // eased curve (no visible start or end), half of the old drop in height and distance (1.8 -> 1.4 m up, 2.3 -> 1.6 m back;
        // was 1.0 and 0.9 by 32 deg), the side as it was, and damped in time (0.25 s) so a fast look does not whip it
        public static LowBoom OldBoom() => new LowBoom();
        public static LowBoom BenchBoom(CameraSettings s)
        {
            float up = s != null ? s.up : 1.8f, back = s != null ? s.back : 2.3f, right = s != null ? s.right : 0.85f;
            var o = new LowBoom();
            return new LowBoom { fromDeg = 10f, fullDeg = 60f, up = Mathf.Lerp(up, o.up, 0.5f), back = Mathf.Lerp(back, o.back, 0.5f), right = o.right, smoothS = 0.25f };
        }
        public const float KeepOutFromM = 0.5f;
        static Material Ghostly(Color c)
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
        public void Remove(HoldPiece p) { if (!p) return; Pieces.Remove(p); letGo.Remove(p); Destroy(p.gameObject); }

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
            var h = p + rot * new Vector3(0.15f, Mathf.Lerp(1.05f, 0.4f, bend), 0.75f);
            // HOLD-FEEL 5: pointing, the arm reaches toward the crosshair (up to PointReachM) so the tip lands on it when it can
            if (Pointing && Mover.Piece)
            {
                var hp = Mover.Piece; var g = Mover.GripPoint; float stick = Mathf.Max(Vector3.Distance(hp.A, g), Vector3.Distance(hp.B, g));
                var to = PointAt - h; float m = to.magnitude;
                if (m > 1e-3f) h += to * (Mathf.Clamp(m - stick, 0f, PointReachM) / m);
            }
            return h;
        }
        public static readonly Vector3 DragHand = new Vector3(-0.62f, 0.75f, -0.1f);
        // dragging, the hands turn with the view only as fast as the trunk can follow (a 4 m trunk does not swing round in a
        // flick of the mouse): at most DragTurnDeg a second, and not while the grip already lags
        float dragYaw; public const float DragTurnDeg = 50f;
        public bool Dragging => Mover != null && Mover.Piece && Mover.Piece.Mass > Hold.dragFromKg;
        // the drag now: its pull, N, and the walk's share (the take reads them)
        public float DragN { get; private set; }
        public float DragWalkShare { get; private set; } = 1f;

        // what F takes (HOLD-A2 context grab): a piece the crosshair is on within reach, else the piece in reach nearest the
        // crosshair inside a wide cone (ConeDeg), nearer ones first. The grip is the point on its axis nearest the crosshair's ray.
        public HoldPiece Aimed(out Vector3 point)
        {
            point = default; if (!Cam) return null;
            var ray = Cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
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
            var ray = Cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f)); string first = "nothing"; float fd = float.MaxValue;
            foreach (var h in Physics.RaycastAll(ray, 12f, ~0, QueryTriggerInteraction.Ignore))
            { if (h.collider == Player.Controller || h.collider == shieldCol || h.distance >= fd) continue; fd = h.distance; first = $"{h.collider.name} at {h.distance:0.00} m"; }
            if (!want) return "ray meets " + first;
            ClosestRaySegment(ray, want.A, want.B, out float t, out var onAxis, out var onRay);
            return $"ray meets {first}; the {want.Kind}: ray passes {Vector3.Distance(onAxis, onRay):0.00} m from its axis at {t:0.00} m ({Vector3.Angle(ray.direction, onAxis - ray.origin):0} deg off, cone {ConeDeg}), that point {Vector3.Distance(onAxis, Chest):0.00} m from the chest (reach {ReachM})";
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
            moverIx = MoverOverride >= 0 ? MoverOverride : AutoMoverFor(p, at);
            PhysicsMover.HandYaw = p.Mass > Hold.dragFromKg ? float.NaN : one.Valley.Camera.Yaw;
            SlideMover.HandYaw = PhysicsMover.HandYaw; { var sg = one.Valley.Ground as IFirmGround; SlideMover.GroundY = sg != null ? (System.Func<float, float, float>)sg.FirmHeight : one.Valley.Ground.SurfaceHeight; }
            if (!Mover.Grab(p, at)) return false;
            // a heavy piece taken within a quarter of its length from an end: the end is pinned to the hands, the rest drags
            if (Mover == PhysicsMover && p.Mass > Hold.dragFromKg && Mathf.Min(Vector3.Distance(at, p.A), Vector3.Distance(at, p.B)) < p.LengthM * 0.25f)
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
            letGo.Remove(p); gliding.Remove(p); p.SettleTries = 0; p.Flying = false; haveHand = false; SetDownYawDeg = 0f; wheelAcc = 0f; snapKeep = Vector3.zero;
            Say($"took the {p.Kind} ({p.Mass:0.##} kg) {(Vector3.Distance(at, p.A) < p.LengthM * 0.25f || Vector3.Distance(at, p.B) < p.LengthM * 0.25f ? "by its end" : "in the middle")}");
            return true;
        }
        void Unpin() { if (PhysicsMover != null && PhysicsMover.Pin) { Destroy(PhysicsMover.Pin); PhysicsMover.Pin = null; } }
        Rigidbody handBody;
        public void LetGo()
        {
            var p = Mover.Piece; if (!p) return; Unpin();
            // rest (b): a set-down with a rule pose under it goes there (what the ghost showed)
            bool place = RuleRest && !Dragging && HasGhost;
            var pos = ghostPos; var rot = ghostRot;
            // the keep-out capsule only holds the HELD piece off the body: a piece let go is out of it at once (else the capsule,
            // moving with the walker, shoves it along); the walker itself passes through it until it is clear (no shove either way)
            Physics.IgnoreCollision(p.Col, shieldCol, true);
            // a let-go keeps the hand's swing, but no more than half a throw of this piece
            var v = Vector3.ClampMagnitude(handVel, 0.5f * HoldRules.ThrowSpeed(Hold, p.Mass));
            Mover.Release(v); letGo.Add(p); p.Flying = !place && v.magnitude > 1.5f;
            if (place) { PlaceInto(p, pos, rot); Say($"set the {p.Kind} down into a rule pose ({ghostWhy}{(GhostSnapped ? ", squared" : ", as aimed")})"); }
            else Say($"let go of the {p.Kind} at {v.magnitude:0.0} m/s");
        }
        // G: throw at the crosshair, a little above it, at the speed the arms give this mass; a slow end-over-end turn
        public Vector3 LastThrowV { get; private set; }
        public void Throw()
        {
            var p = Mover.Piece; if (!p || !Cam) return;
            if (Dragging) { Say($"the {p.Kind} is too heavy to throw"); return; }
            Unpin();
            Physics.IgnoreCollision(p.Col, shieldCol, true);
            Mover.Release(Vector3.zero); letGo.Add(p); p.Flying = true;
            var f = Cam.transform.forward; float elev = Mathf.Clamp(Mathf.Asin(f.y) * Mathf.Rad2Deg + ThrowLiftDeg, -5f, 50f);
            var flat = new Vector3(f.x, 0f, f.z).normalized;
            var dir = Mathf.Cos(elev * Mathf.Deg2Rad) * flat + Mathf.Sin(elev * Mathf.Deg2Rad) * Vector3.up;
            float sp = HoldRules.ThrowSpeed(Hold, p.Mass);
            p.Body.linearVelocity = dir * sp + new Vector3(Player.FlatVelocity.x, 0f, Player.FlatVelocity.z);
            p.Body.angularVelocity = Vector3.Cross(Vector3.up, flat).normalized * -Mathf.Min(6f, 1.5f / Mathf.Max(0.2f, p.LengthM) * 2f);
            LastThrowV = p.Body.linearVelocity;
            Say($"threw the {p.Kind} ({p.Mass:0.##} kg) at {sp:0.0} m/s, {elev:0} deg up");
        }
        public const float ThrowLiftDeg = 12f;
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
        void Say(string s) { LastSay = s; sayUntil = Time.time + 4f; Debug.Log("HOLD " + s); }

        void Update()
        {
            if (one && one.Dig) one.Dig.Stowed = movers != null && Mover != null && Mover.Piece; // FIRE2-GATE (Coder 4): the tool on the back while a hand holds wood
            if (!Ready) { if (one && one.Ready && movers != null) Build(); return; }
            var kb = Keyboard.current;
            if (InputOn && kb != null)
            {
                if (kb.fKey.wasPressedThisFrame) { if (Mover.Piece) LetGo(); else GrabAimed(); }
                if (kb.gKey.wasPressedThisFrame && Mover.Piece) Throw();
                if (kb.f3Key.wasPressedThisFrame) SetDebug(!DebugOn);
                if (DebugOn && kb.tabKey.wasPressedThisFrame) SwapMover();
                if (DebugOn && kb.mKey.wasPressedThisFrame) SetRuleRest(!RuleRest);
                if (DebugOn && kb.kKey.wasPressedThisFrame) ShrinkResting(0.7f);
                // HOLD-FEEL 3: the wheel turns where a held piece will be set down (the ghost follows), WheelStepDeg a notch
                var ms = Mouse.current;
                if (ms != null && Mover.Piece && !Dragging)
                {
                    float w = ms.scroll.ReadValue().y;
                    // a notch is 120 on some set-ups and 1 on others (the Input System's scroll setting): either reads as one notch
                    if (Mathf.Abs(w) > 1e-3f) wheelAcc += Mathf.Abs(w) >= 10f ? w / 120f : w;
                    while (Mathf.Abs(wheelAcc) >= 0.999f) { float n = Mathf.Sign(wheelAcc); wheelAcc -= n; SetDownYawDeg = Mathf.Repeat(SetDownYawDeg + n * WheelStepDeg + 180f, 360f) - 180f; }
                }
            }
            {
                var ms5 = Mouse.current;
                if (!Mover.Piece || Dragging) { Pointing = false; PointBack = false; PhysicsMover.Pointing = false; PhysicsMover.Soft = false; }
                bool inA = Pointing || PointBack;
                bool can = Mover.Piece && !Dragging && (inA ? Mover == (IHoldMover)PhysicsMover : Mover == (IHoldMover)SlideMover && SlideMover.Torch);
                bool want = InputOn && ms5 != null && ms5.rightButton.isPressed && can;
                if (want && !inA) SetPointing(true);
                else if (want && PointBack) { PointBack = false; Pointing = true; }
                else if (!want && Pointing) { Pointing = false; PointBack = true; pointClearS = 0f; }
                if (Pointing) PointAt = CrosshairPoint(Mover.Piece);
            }
            // the hand's speed over the last frame (the physics steps of one frame see one move of the view, so it is measured here)
            { var hu = HandTarget(); float fdt = Mathf.Max(1e-4f, Time.deltaTime); var v = haveHand ? (hu - lastHand) / fdt : Vector3.zero; handVel = Vector3.Lerp(handVel, v, 0.6f); lastHand = hu; haveHand = true; }
            // what the hands lift is carried (the walker's load rules slow it); a dragged piece also needs a pull along the ground
            // for the part still on it: friction, the loose snow it ploughs, the slope. That pull sets the walk's share (no tether:
            // the walker never goes faster than the piece can follow, so the grip stays at the hands)
            var hp = Mover.Piece; Player.SetLoad(this, hp ? Mover.LiftKg : 0f);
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
            Player.SetSpeedShare(this, DragWalkShare);
            UpdateAim();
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
            if (Mover.Piece)
            {
                var held = Mover.Piece;
                PhysicsMover.HandYaw = Dragging ? float.NaN : one.Valley.Camera.Yaw;
                PhysicsMover.TorchBend = Mathf.Clamp01((one.Valley.Camera.Pitch - 20f) / 35f);
                SlideMover.HandYaw = PhysicsMover.HandYaw; SlideMover.TorchBend = PhysicsMover.TorchBend;
                PhysicsMover.Pointing = Pointing; PhysicsMover.PointAt = PointAt;
                if (handBody) handBody.MovePosition(h);
                Mover.Carry(h, handVel, dt);
                if (!Mover.Piece) { Unpin(); Physics.IgnoreCollision(held.Col, shieldCol, true); letGo.Add(held); Say($"the grip slipped off the {held.Kind}"); }
                else if (Pointing || PointBack) Poke(held);
                // back from pointing: the stick stays in the physics hold until it is near the torch line and clear of every
                // other piece, then B takes it (B's hold is kinematic: handed back while touching, it flung a poked log)
                if (PointBack && Mover.Piece)
                {
                    pointClearS = PhysicsMover.TorchErrDeg < 12f && !TouchesPiece(held) ? pointClearS + dt : 0f;
                    if (pointClearS > 0.1f) SetPointing(false);
                }
            }
            // pieces let go stay out of the walker until they are clear of the body
            for (int k = letGo.Count - 1; k >= 0; k--)
            {
                var p = letGo[k]; if (!p) { letGo.RemoveAt(k); continue; }
                var c = Player.transform.position + Vector3.up * (Player.Settings.height * 0.5f);
                var n = p.NearestOnAxis(c); var flat = n - c; flat.y = 0f;
                if (flat.magnitude > Player.Settings.radius + p.RadiusM + 0.25f || Time.time - p.ReleasedAt > 3f)
                { Physics.IgnoreCollision(p.Col, Player.Controller, false); Physics.IgnoreCollision(p.Col, shieldCol, true); letGo.RemoveAt(k); }
            }
            Glide(dt);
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
                    if (down && !p.Flying && Time.time - p.ReleasedAt > 0.3f && Time.time - p.ReleasedAt < 30f
                        && p.Body.linearVelocity.sqrMagnitude < SlowRestMs * SlowRestMs && p.Body.angularVelocity.sqrMagnitude < 9f && !OnPieces(p))
                    { p.Freeze(); SlowRests++; continue; }
                    bool quiet = p.Body.IsSleeping() || (p.Body.linearVelocity.sqrMagnitude < 0.0025f && p.Body.angularVelocity.sqrMagnitude < 0.01f);
                    p.QuietS = quiet ? p.QuietS + dt : 0f;
                    if (p.QuietS > 0.4f && Time.time - p.ReleasedAt > 0.3f)
                    {
                        // come to rest on other pieces (thrown, dropped): settle into the rule pose if it is near; a pose that
                        // does not hold (it would tip off) is left to physics a second time, then frozen where it lies
                        // (physics already found it at rest, so a pose the rule calls unstable is simply left as physics put it)
                        if (p.SettleTries < 1 && RulePose(p, p.transform.position, p.Axis, out var rp, out var rr, out bool stable, out _))
                        {
                            p.SettleTries++;
                            if (stable && Vector3.Distance(rp, p.transform.position) < 0.3f) { PlaceInto(p, rp, rr); continue; }
                        }
                        p.Freeze();
                    }
                }
            if (TimePhysics) { sw.Restart(); Physics.Simulate(dt); sw.Stop(); LastSimMs = (float)sw.Elapsed.TotalMilliseconds; }
        }

        // HOLD-A3: the share of its sliding speed a piece keeps at its first touch of the ground, and the speed under which a
        // piece on the ground is laid to rest where it is, m/s
        public const float LandingKeep = 0.3f, SlowRestMs = 0.5f;
        public int SlowRests { get; private set; }
        // its lowest end (or its middle) within 6 cm of the firm ground under it
        public bool OnGround(HoldPiece p)
        {
            float r = p.RadiusM + 0.06f; var c = p.transform.position;
            return p.A.y - r <= GroundAt(p.A.x, p.A.z) || p.B.y - r <= GroundAt(p.B.x, p.B.z) || c.y - r <= GroundAt(c.x, c.z);
        }
        // its capsule at that pose clear of every other piece (1 cm of touch allowed)
        bool FitsAt(HoldPiece p, Vector3 pos, Quaternion rot)
        {
            var d = rot * Vector3.up * (p.LengthM * 0.5f);
            foreach (var q in Pieces)
            {
                if (q == p || q.Held) continue;
                SegSeg(pos - d, pos + d, q.A, q.B, out var a, out var b);
                if ((a - b).magnitude < p.RadiusM + q.RadiusM - 0.01f) return false;
            }
            return true;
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
        Vector3 ghostPos; Quaternion ghostRot; string ghostWhy = "";
        public Vector3 GhostPos => ghostPos;
        public string NoGhostWhy { get; private set; } = "";
        public const float GhostFromPitch = 25f;
        // HOLD-FEEL 3 (the director, 12-12: "it always snaps to 90"): the wheel turns the set-down, and the rule pose snaps only
        // inside SnapDeg of square to the piece under it or of parallel to a piece it touches; outside that it stays as aimed
        public float SetDownYawDeg { get; private set; }
        float wheelAcc;
        public const float WheelStepDeg = 5f, SnapDeg = 7f;
        public Quaternion GhostRot => ghostRot;
        public bool GhostSnapped { get; private set; }
        // HOLD-FEEL 3c: the pose shown dim because it would tip off (no rule pose holds there)
        public bool GhostFalls { get; private set; }
        Vector3 fallPos; Quaternion fallRot;
        // HOLD-FEEL 3c: the line the ghost last squared to; kept while the aim stays inside its SnapDeg window (no hop between neighbours)
        Vector3 snapKeep;
        Vector3 SetDownAxis(HoldPiece p) => Quaternion.Euler(0f, SetDownYawDeg, 0f) * p.Axis;
        void UpdateAim()
        {
            HoldPiece want = null; Vector3 at = default;
            if (!Mover.Piece) want = Aimed(out at);
            if (lit != want) { if (lit) lit.SetHighlight(false); lit = want; if (lit) lit.SetHighlight(true); }
            gripMark.gameObject.SetActive(want); if (want) gripMark.position = at;
            // holding in rest (b): where letting go now would put it (only over other pieces: on bare ground it just drops)
            HasGhost = false; GhostFalls = false;
            var hp = Mover.Piece;
            // (only when looking down to set it down: walking with it, looking ahead, there is no ghost in the way)
            if (hp && RuleRest && !Dragging && one.Valley.Camera.Pitch > GhostFromPitch)
            {
                var sax = SetDownAxis(hp); GhostSnapped = false;
                bool over = RulePose(hp, hp.transform.position, sax, out var pos, out var rot, out bool stable, out string why);
                // nothing under it but the ground: laid level on it where it is, when the ground is level enough under both ends
                if (!over) over = GroundPose(hp, sax, out pos, out rot, out stable, out why);
                // a rule pose that will not hold (it caught the side of a neighbour): laid on the ground beside it, if it fits there
                else if (!stable && BesidePose(hp, sax, out var gpos, out var grot, out string gwhy))
                { pos = gpos; rot = grot; stable = true; why = gwhy + ", beside the pile"; }
                if (over && stable && !Pointing && pos.y < hp.transform.position.y + 0.05f) { HasGhost = true; ghostPos = pos; ghostRot = rot; ghostWhy = why; }
                else if (over && !stable && !Pointing && pos.y < hp.transform.position.y + 0.05f) { GhostFalls = true; fallPos = pos; fallRot = rot; }
                snapKeep = HasGhost && GhostSnapped ? Flat(ghostRot * Vector3.up) : Vector3.zero;
                NoGhostWhy = HasGhost ? "" : !over ? "nothing under it" : !stable ? why : $"the pose is above the piece ({pos.y - hp.transform.position.y:+0.00} m)";
            }
            ghost.gameObject.SetActive(HasGhost || GhostFalls);
            var gr = ghost.GetComponent<Renderer>(); var gm = HasGhost ? ghostMat : fallMat; if (gr.sharedMaterial != gm) gr.sharedMaterial = gm;
            if (GhostFalls && !HasGhost) { ghost.SetPositionAndRotation(fallPos, fallRot); ghost.localScale = new Vector3(hp.RadiusM * 1.9f, hp.LengthM * 0.5f, hp.RadiusM * 1.9f); }
            if (HasGhost) { ghost.SetPositionAndRotation(ghostPos, ghostRot); ghost.localScale = new Vector3(hp.RadiusM * 2.05f, hp.LengthM * 0.5f, hp.RadiusM * 2.05f); }
        }

        public bool GroundPose(HoldPiece p, out Vector3 pos, out Quaternion rot, out bool stable, out string why) => GroundPose(p, p.Axis, out pos, out rot, out stable, out why);
        // a rule pose that would tip off: laid level on the ground beside the pile where it is, or (HOLD-FEEL 3) nudged sideways up
        // to BesideNudgeM, nearest first, until it is clear of its neighbours (a log let go just against another lies beside it)
        public const float BesideNudgeM = 0.15f;
        bool BesidePose(HoldPiece p, Vector3 axis, out Vector3 pos, out Quaternion rot, out string why)
        {
            var c0 = p.transform.position; var side = Vector3.Cross(Vector3.up, Flat(axis)).normalized; pos = c0; rot = Quaternion.identity; why = "";
            for (int k = 0; k <= 10; k++)
            {
                float off = BesideNudgeM * ((k + 1) / 2) / 5f * (k % 2 == 1 ? 1f : -1f); if (k == 0) off = 0f;
                if (GroundPoseAt(p, c0 + side * off, axis, out pos, out rot, out bool st, out why) && st && FitsAt(p, pos, rot))
                { if (off != 0f) why += $", {Mathf.Abs(off) * 100f:0} cm over"; return true; }
            }
            return false;
        }
        // HOLD-FEEL 5b (the director: "the stick push needs its own physics"): pointing hands the stick from the rules hold B to the
        // physics hold A at the same grip, under the soft poke caps; letting the right mouse go hands it back to B's torch carry
        public bool PointBack { get; private set; }
        float pointClearS;
        void SetPointing(bool on)
        {
            var from = on ? (IHoldMover)SlideMover : PhysicsMover; var to = on ? (IHoldMover)PhysicsMover : SlideMover;
            var p = from.Piece; Pointing = false; PointBack = false; PhysicsMover.Pointing = false; PhysicsMover.Soft = false;
            if (!p) return;
            var g = from.GripPoint; var cy = one.Valley.Camera.Yaw;
            from.Release(Vector3.zero);
            PhysicsMover.HandYaw = cy; SlideMover.HandYaw = cy;
            if (!to.Grab(p, g)) { from.Grab(p, g); return; }
            moverIx = on ? 0 : 1; Pointing = on;
            if (on) { PointAt = CrosshairPoint(p); PhysicsMover.Pointing = true; PhysicsMover.Soft = true; PhysicsMover.PointAt = PointAt; }
        }
        // the held piece's capsule (2 cm fatter) overlaps another piece
        bool TouchesPiece(HoldPiece held)
        {
            float half = Mathf.Max(0f, held.LengthM * 0.5f);
            int n = Physics.OverlapCapsuleNonAlloc(held.transform.TransformPoint(Vector3.down * half), held.transform.TransformPoint(Vector3.up * half), held.RadiusM + 0.02f, pokeHits, ~0, QueryTriggerInteraction.Ignore);
            for (int k = 0; k < n; k++) { var q = pokeHits[k].GetComponentInParent<HoldPiece>(); if (q && q != held && !q.Held) return true; }
            return false;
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
                if (q.Frozen) { gliding.Remove(q); q.Thaw(); PokedWoken++; }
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
                if ((na0 - nb0).magnitude <= r + q.RadiusM + 0.05f) Keep(q.Axis);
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
        public bool GroundPose(HoldPiece p, Vector3 axis, out Vector3 pos, out Quaternion rot, out bool stable, out string why) => GroundPoseAt(p, p.transform.position, axis, out pos, out rot, out stable, out why);
        public bool GroundPoseAt(HoldPiece p, Vector3 c, Vector3 axis, out Vector3 pos, out Quaternion rot, out bool stable, out string why)
        {
            var flat = Flat(axis); if (flat.sqrMagnitude < 1e-4f) flat = Vector3.right; flat.Normalize();
            flat = SnapDir(p, c, flat, null);
            var a = c - flat * (p.LengthM * 0.5f); var b = c + flat * (p.LengthM * 0.5f);
            float ya = GroundAt(a.x, a.z), yb = GroundAt(b.x, b.z), yc = GroundAt(c.x, c.z), top = Mathf.Max(ya, Mathf.Max(yb, yc));
            pos = new Vector3(c.x, top + p.RadiusM, c.z); rot = Quaternion.FromToRotation(Vector3.up, flat);
            stable = top - Mathf.Min(ya, Mathf.Min(yb, yc)) < 0.06f; why = stable ? "lies on the ground" : "the ground under it is not level";
            return true;
        }
        float GroundAt(float x, float z) => one.Valley.Ground is IFirmGround fg ? fg.FirmHeight(x, z) : one.Valley.Ground.SurfaceHeight(x, z);

        // a short kinematic glide into a rule pose, then frozen there
        readonly Dictionary<HoldPiece, (Vector3 from, Quaternion rfrom, Vector3 to, Quaternion rto, float t, float dur)> gliding = new Dictionary<HoldPiece, (Vector3, Quaternion, Vector3, Quaternion, float, float)>();
        public int Placed { get; private set; }
        public void PlaceInto(HoldPiece p, Vector3 pos, Quaternion rot)
        {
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
                if (g.t >= g.dur) { p.transform.SetPositionAndRotation(g.to, g.rto); p.Body.position = g.to; p.Body.rotation = g.rto; glideDone.Add(p); p.Body.isKinematic = false; p.Freeze(); }
            }
            foreach (var p in glideDone) gliding.Remove(p);
        }

        // The stack rule (pure geometry on what is there; no simulation): a piece let go over other pieces lies level, turned
        // along or across the piece under it (whichever is nearer), at the height it first touches coming straight down. It
        // holds if what it touches spans its centre along its length (else it tips: left to physics) and across it (else it
        // rolls a little to the open side and is tried again: into the groove between two, or down beside). False = nothing
        // under it but the ground (no rule: it just drops).
        public bool RulePose(HoldPiece p, Vector3 centre, Vector3 axis, out Vector3 pos, out Quaternion rot, out bool stable, out string why)
        {
            pos = centre; rot = Quaternion.identity; stable = false; why = "";
            float r = p.RadiusM, half = p.LengthM * 0.5f;
            var flat = new Vector3(axis.x, 0f, axis.z); if (flat.sqrMagnitude < 1e-4f) flat = Vector3.right; flat.Normalize();
            // the pieces under it: near its line, their top below its centre
            HoldPiece under = null; float underD = float.MaxValue;
            foreach (var q in Pieces)
            {
                if (q == p || q.Held || gliding.ContainsKey(q) && !q.Frozen) continue;
                SegSeg(Flat(centre - flat * half), Flat(centre + flat * half), Flat(q.A), Flat(q.B), out var a, out var b);
                float d = (a - b).magnitude; if (d > r + q.RadiusM + 0.12f) continue;
                if (q.transform.position.y + q.RadiusM > centre.y + 0.02f) continue;
                if (d < underD) { underD = d; under = q; }
            }
            if (!under) return false;
            // HOLD-FEEL 3: as aimed, unless within SnapDeg of along or across the piece under it, or of parallel to a piece beside
            // it that it touches (before: always along or across the piece under it, whichever was nearer)
            var qf = new Vector3(under.Axis.x, 0f, under.Axis.z); if (qf.sqrMagnitude < 1e-4f) qf = flat; qf.Normalize();
            var dir = SnapDir(p, centre, flat, under);
            // (HOLD-A3 tried a set-down that would tip off turned 90 deg the other way; HOLD-FEEL 3 drops that: it was a snap far
            // outside the window, and the wheel now turns it. A pose that would tip off shows no ghost.)
            PoseAlong(p, centre, dir, out pos, out rot, out stable, out why);
            return true;
        }
        bool PoseAlong(HoldPiece p, Vector3 centre, Vector3 dir, out Vector3 pos, out Quaternion rot, out bool stable, out string why)
        {
            pos = centre; stable = false; why = "";
            float r = p.RadiusM, half = p.LengthM * 0.5f;
            var side = Vector3.Cross(Vector3.up, dir);
            rot = Quaternion.FromToRotation(Vector3.up, dir);
            var c = centre; bool wasOn = p.Col.enabled; p.Col.enabled = false;
            try
            {
                for (int step = 0; step < 10; step++)
                {
                    // straight down from above its centre: where it first touches
                    var top = c; top.y = centre.y + 0.6f; float cr = r * 0.98f; var a0 = top - dir * Mathf.Max(0f, half - cr); var b0 = top + dir * Mathf.Max(0f, half - cr);
                    float best = 3f; Vector3 hitAt = default; bool any = false;
                    foreach (var h in Physics.CapsuleCastAll(a0, b0, cr, Vector3.down, 3f, ~0, QueryTriggerInteraction.Ignore))
                    {
                        if (h.collider is CharacterController || h.collider == shieldCol) continue;
                        var hq = h.collider.GetComponent<HoldPiece>(); if (hq && (hq.Held || hq == p)) continue;
                        if (h.distance <= 0f) continue;
                        if (h.distance < best) { best = h.distance; hitAt = h.point; any = true; }
                    }
                    if (!any) { why = "nothing under it"; return true; }
                    c.y = top.y - best + 0.002f;
                    // what it touches there: pieces (their axes within the two radii), the ground under its axis, what the cast hit
                    float sMin = float.MaxValue, sMax = float.MinValue, lMin = float.MaxValue, lMax = float.MinValue; int touch = 0; bool cross = false; string on = "";
                    // a touch at this point (along its length), holding it across between lo and hi (none: a crossing piece)
                    void Add(Vector3 at, bool holdsAcross, float lo, float hi) { float sa = Vector3.Dot(at - c, dir); sMin = Mathf.Min(sMin, sa); sMax = Mathf.Max(sMax, sa); if (holdsAcross) { lMin = Mathf.Min(lMin, lo); lMax = Mathf.Max(lMax, hi); } touch++; }
                    Vector3 pa = c - dir * half, pb = c + dir * half;
                    foreach (var q in Pieces)
                    {
                        if (q == p || q.Held) continue;
                        SegSeg(pa, pb, q.A, q.B, out var x, out var y); if ((x - y).magnitude > r + q.RadiusM + 0.012f) continue;
                        if (y.y > c.y) continue;
                        // across a piece: it can roll along that piece's top but not off it (neutral, it stays)
                        bool across = Mathf.Abs(Vector3.Dot(dir, new Vector3(q.Axis.x, 0f, q.Axis.z).normalized)) < 0.7071f; cross |= across;
                        float la = Vector3.Dot(y - c, side); Add(x, !across, la, la);
                        on += (on.Length > 0 ? "+" : "") + q.Kind;
                    }
                    var firm = one.Valley.Ground as IFirmGround;
                    for (int k = 0; k <= 6; k++)
                    {
                        var q = Vector3.Lerp(pa, pb, k / 6f); float gy = firm != null ? firm.FirmHeight(q.x, q.z) : one.Valley.Ground.SurfaceHeight(q.x, q.z);
                        if (q.y - r <= gy + 0.02f) { Add(q, true, -r * 0.6f, r * 0.6f); if (!on.Contains("ground")) on += (on.Length > 0 ? "+" : "") + "ground"; }
                    }
                    if (touch == 0) { float la = Vector3.Dot(hitAt - c, side); Add(hitAt, true, la, la); on = "the cast's touch"; }
                    // along its length: the touches must span its centre (a margin of a twentieth of its length)
                    // (a hand setting it down centres it over what holds it, when that spans at least 10 cm)
                    float m = Mathf.Min(0.02f, p.LengthM * 0.05f);
                    if (!(sMin <= -m && sMax >= m))
                    {
                        if (sMax - sMin >= 0.1f && step < 9) { c += dir * ((sMin + sMax) * 0.5f); continue; }
                        pos = c; why = $"tips off ({on})"; stable = false; return true;
                    }
                    // across: crossing pieces hold it (it may roll along them, it stays); on pieces lying the same way the touches
                    // must be on both sides of its centre, else it rolls toward the open side
                    float tol = r * 0.25f;
                    if (cross && lMin > -tol && lMax < tol) { lMin = -1f; lMax = 1f; }
                    if (lMin <= tol && lMax >= -tol && (lMin < -tol || lMax > tol || cross)) { pos = c; stable = true; why = $"rests on {on}"; return true; }
                    float sign = lMin > -tol ? -1f : 1f; if (Mathf.Abs(lMin) < tol && Mathf.Abs(lMax) < tol) sign = Vector3.Dot(centre - c, side) >= 0f ? 1f : -1f;
                    c += side * sign * Mathf.Max(0.02f, r * 0.5f);
                }
                pos = c; why = "kept rolling"; stable = false; return true;
            }
            finally { p.Col.enabled = wasOn; }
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
            list.Sort((a, b) => a.transform.position.y.CompareTo(b.transform.position.y));
            int moved = 0;
            foreach (var p in list)
            {
                p.ShrinkTo(share);
                if (!p.Frozen) continue;
                float gap = GapBelow(p, 1f);
                if (gap > 0.002f) { p.transform.position += Vector3.down * (gap - 0.002f); Physics.SyncTransforms(); moved++; }
            }
            Physics.SyncTransforms();
            Say($"shrunk {list.Count} resting pieces to {share * 100f:0} % ({(RuleRest ? moved + " rule poses dropped to their support" : "physics decides")})");
            return list.Count;
        }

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
            if (!Ready) return;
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
                       (held ? (Dragging ? $"dragging the {held.Kind} {held.Mass:0} kg: lifting {Mover.LiftKg:0} kg, pulling {DragN:0} N, walk x{DragWalkShare:0.00}   F let go" : $"holding the {held.Kind} {held.Mass:0.##} kg, lifting {Mover.LiftKg:0} kg   F {(HasGhost ? "set it down (ghost)" : GhostFalls ? "drop (it will fall)" : "drop")}   G throw") : aimed ? $"F: take the {aimed.Kind} ({aimed.Mass:0.##} kg)" : "F: take what is lit (nothing in reach)") +
                       (held && !Dragging ? "   wheel: turn" : "") +
                       (held && !Dragging && (Pointing || Mover == (IHoldMover)SlideMover && SlideMover.Torch) ? (Pointing ? "   pointing (right mouse)" : "   right mouse point it") : "") +
                       (DebugOn ? $"\npieces {Pieces.Count}: awake {Awake}, frozen {FrozenCount}" + (Time.time < sayUntil ? "\n" + LastSay : "") : "");
            GUI.Label(new Rect(16f, Screen.height - 120f, 900f, 110f), s, label);
        }
    }
}
