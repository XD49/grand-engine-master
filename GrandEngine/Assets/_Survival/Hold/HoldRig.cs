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
    // Keys: F grab at the crosshair / let go (the piece leaves with the hand's speed), Tab swap the mover (A physics / B stub),
    // M rest mode (a full physics / b physics until asleep, then a frozen rule pose), K shrink every resting piece to 70 %.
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
        public bool RuleRest { get; private set; }  // rest mode (b)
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
            movers = new IHoldMover[] { PhysicsMover, new RigidCarryStub() };
        }

        void OnDestroy() { if (one != null && one.Valley != null && one.Valley.Chunks != null) one.Valley.Chunks.Baked -= OnBaked; foreach (var m in new Object[] { wood, glow, stepMat }) if (m) Destroy(m); if (Player) Player.SetLoad(this, 0f); }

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
            shieldCol = sh.AddComponent<CapsuleCollider>(); shieldCol.radius = Player.Settings.radius + 0.08f; shieldCol.height = Player.Settings.height; shieldCol.center = Vector3.up * (Player.Settings.height * 0.5f);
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
            // the view may look down at the feet (as the fire scene does)
            Player.Place(StartAt, 0f); one.Valley.Camera.ResetView(0f); one.Valley.Camera.LookDownMin = 70f; lastHand = HandTarget(); haveHand = false;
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
            float bend = Mathf.Clamp01((cam.Pitch - 20f) / 35f);
            return p + rot * new Vector3(0.15f, Mathf.Lerp(1.05f, 0.4f, bend), 0.75f);
        }

        // what the crosshair is on (within reach of the chest), and where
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
            if (best && Vector3.Distance(point, Chest) <= ReachM) return best;
            // else the piece in reach whose axis passes nearest the crosshair's ray (within its radius + AimSlackM), nearer than what
            // the ray hits first: thin sticks and pieces at the feet are hard to put a single pixel on
            best = null; float bestMiss = float.MaxValue;
            foreach (var p in Pieces)
            {
                if (p.Held) continue;
                ClosestRaySegment(ray, p.A, p.B, out float t, out var onAxis, out var onRay);
                if (t <= 0f || t > bestD + 0.3f) continue;
                float miss = Vector3.Distance(onAxis, onRay); if (miss > p.RadiusM + AimSlackM || miss >= bestMiss) continue;
                if (Vector3.Distance(onAxis, Chest) > ReachM) continue;
                best = p; bestMiss = miss; point = onAxis;
            }
            return best;
        }
        public const float AimSlackM = 0.3f;
        public const float TetherM = 1.0f;
        // metres the piece has held the walker back (the take reads it)
        public float Tethered;

        // why F finds nothing (for the take's log): what the ray meets first and how far a piece is from the chest
        public string AimWhy(HoldPiece want)
        {
            if (!Cam) return "no camera";
            var ray = Cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f)); string first = "nothing"; float fd = float.MaxValue;
            foreach (var h in Physics.RaycastAll(ray, 12f, ~0, QueryTriggerInteraction.Ignore))
            { if (h.collider == Player.Controller || h.collider == shieldCol || h.distance >= fd) continue; fd = h.distance; first = $"{h.collider.name} at {h.distance:0.00} m"; }
            if (!want) return "ray meets " + first;
            ClosestRaySegment(ray, want.A, want.B, out float t, out var onAxis, out var onRay);
            return $"ray meets {first}; the {want.Kind}: ray passes {Vector3.Distance(onAxis, onRay):0.00} m from its axis at {t:0.00} m, that point {Vector3.Distance(onAxis, Chest):0.00} m from the chest (reach {ReachM})";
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
            if (!Mover.Grab(p, at)) return false;
            Physics.IgnoreCollision(p.Col, Player.Controller, true); Physics.IgnoreCollision(p.Col, shieldCol, false);
            letGo.Remove(p); haveHand = false;
            Say($"took the {p.Kind} ({p.Mass:0.##} kg) {(Vector3.Distance(at, p.A) < p.LengthM * 0.25f || Vector3.Distance(at, p.B) < p.LengthM * 0.25f ? "by its end" : "in the middle")}");
            return true;
        }
        public void LetGo()
        {
            var p = Mover.Piece; if (!p) return;
            // the keep-out capsule only holds the HELD piece off the body: a piece let go is out of it at once (else the capsule,
            // moving with the walker, shoves it along); the walker itself passes through it until it is clear (no shove either way)
            Physics.IgnoreCollision(p.Col, shieldCol, true);
            Mover.Release(handVel); letGo.Add(p); Say($"let go of the {p.Kind} at {handVel.magnitude:0.0} m/s");
        }
        public void SwapMover() { if (Mover.Piece) LetGo(); moverIx = (moverIx + 1) % movers.Length; Say(Mover.Name); }
        public void SetRuleRest(bool on)
        {
            RuleRest = on; if (!on) foreach (var p in Pieces) p.Thaw();
            Say(on ? "rest (b): physics until asleep, then a frozen rule pose" : "rest (a): full physics at rest");
        }
        void Say(string s) { LastSay = s; sayUntil = Time.time + 4f; Debug.Log("HOLD " + s); }

        void Update()
        {
            if (!Ready) { if (one && one.Ready && movers != null) Build(); return; }
            var kb = Keyboard.current;
            if (InputOn && kb != null)
            {
                if (kb.fKey.wasPressedThisFrame) { if (Mover.Piece) LetGo(); else GrabAimed(); }
                if (kb.tabKey.wasPressedThisFrame) SwapMover();
                if (kb.mKey.wasPressedThisFrame) SetRuleRest(!RuleRest);
                if (kb.kKey.wasPressedThisFrame) ShrinkResting(0.7f);
            }
            // the piece holds the walker back: past TetherM from the hand the walker is drawn back toward the grip (what a 120 kg
            // trunk does to you when you walk off with its end), so a heavy drag goes at the pace the pull can move it
            if (Mover.Piece)
            {
                var gp = Mover.GripPoint; var hnow = HandTarget(); var off = hnow - gp; off.y = 0f; float over = off.magnitude - TetherM;
                if (over > 0f) { Player.Controller.Move(-off.normalized * over); Tethered += over; }
            }
            // the hand's speed over the last frame (the physics steps of one frame see one move of the view, so it is measured here)
            { var hu = HandTarget(); float fdt = Mathf.Max(1e-4f, Time.deltaTime); var v = haveHand ? (hu - lastHand) / fdt : Vector3.zero; handVel = Vector3.Lerp(handVel, v, 0.6f); lastHand = hu; haveHand = true; }
            // a piece dragged far behind the hand (a trunk by its end) weighs on the walker as half its mass at least
            var hp = Mover.Piece; float load = hp ? Mover.LiftKg : 0f;
            if (hp && Vector3.Distance(Mover.GripPoint, Hand) > 0.5f) load = Mathf.Max(load, hp.Mass * 0.5f);
            Player.SetLoad(this, load);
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
                Mover.Carry(h, handVel, dt);
                if (!Mover.Piece) { Physics.IgnoreCollision(held.Col, shieldCol, true); letGo.Add(held); Say($"the grip slipped off the {held.Kind}"); }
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
            if (RuleRest)
                foreach (var p in Pieces)
                {
                    if (p.Held || p.Frozen) continue;
                    bool quiet = p.Body.IsSleeping() || (p.Body.linearVelocity.sqrMagnitude < 0.0025f && p.Body.angularVelocity.sqrMagnitude < 0.01f);
                    p.QuietS = quiet ? p.QuietS + dt : 0f;
                    if (p.QuietS > 0.4f && Time.time - p.ReleasedAt > 0.3f) p.Freeze();
                }
            if (TimePhysics) { sw.Restart(); Physics.Simulate(dt); sw.Stop(); LastSimMs = (float)sw.Elapsed.TotalMilliseconds; }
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
            var aimed = Aimed(out _);
            GUI.color = Mover.Piece ? new Color(1f, 0.75f, 0.3f) : aimed ? new Color(0.5f, 1f, 0.5f) : new Color(1f, 1f, 1f, 0.8f);
            GUI.DrawTexture(new Rect(cx - 7f, cy - 1f, 14f, 2f), Texture2D.whiteTexture); GUI.DrawTexture(new Rect(cx - 1f, cy - 7f, 2f, 14f), Texture2D.whiteTexture);
            GUI.color = old;
            if (label == null) label = new GUIStyle(GUI.skin.label) { fontSize = 15, richText = true };
            var held = Mover.Piece;
            string s = $"<b>mover {Mover.Name}</b>   [Tab]\nrest {(RuleRest ? "(b) physics until asleep, then a rule pose" : "(a) full physics")}   [M]      shrink resting [K]\n" +
                       (held ? $"holding the {held.Kind} {held.Mass:0.##} kg, lifting {Mover.LiftKg:0} kg" : aimed ? $"F: take the {aimed.Kind} ({aimed.Mass:0.##} kg)" : "F: take what the crosshair is on") +
                       $"\npieces {Pieces.Count}: awake {Awake}, frozen {FrozenCount}" + (Time.time < sayUntil ? "\n" + LastSay : "");
            GUI.Label(new Rect(16f, Screen.height - 120f, 900f, 110f), s, label);
        }
    }
}
