using System;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Fire;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace GE.Survival.FireScene
{
    // FIRE2-REST (Coder 4, the Lead's go 12-12): Fire2's wood rests by physics. Each piece is one rigid body with a capsule per
    // segment (its burned-down radius; an ash segment has none). A piece put down drops from just above where it would rest, settles
    // and is frozen (kinematic) where it lies; the shared rest rule (Core/RestRule) wakes it when what holds it changes: wood under
    // it burned thinner, burned away or taken, the snow under it melted or dug. So a crib burns down and slumps on its own.
    // The bodies live in their own physics scene, stepped by hand: the camera's spherecasts, the dig, the walker never touch them,
    // and the ground under them is the snow top by the rule (the snow melts and is dug, a baked collider would go stale), not a
    // collider: an awake piece below the snow top is lifted onto it and stops going down.
    // The model (WoodFire) keeps its own data: A, B are written from an awake body each physics step; a frozen body is posed from A, B.
    public sealed class WoodBody : IRestPiece
    {
        public readonly WoodPiece P; internal GameObject Go; internal Rigidbody Rb; internal MeshCollider[] Caps; internal float[] CapR;
        internal WoodBodies Owner; internal float QuietS, AwakeS, Y0; internal bool Rolling; /* PLAY-FIX-17: let go by Q and not at rest yet */ internal bool HeldNow, Loose; // Loose: the body is not kinematic (kept here: asking Unity for every body every step costs)
        public WoodBody(WoodPiece p) { P = p; }
        public string Kind => P.Kind;
        public Vector3 A => P.A;
        public Vector3 B => P.B;
        public float RadiusM => WoodFireRig.VisR(P);
        public bool Frozen => Rb && Rb.isKinematic && !HeldNow;
        public bool Held => HeldNow;
        public Vector3 Pos => (P.A + P.B) * 0.5f;
        public bool Awake => Loose && Rb && !Rb.isKinematic && !HeldNow;
        // a piece with any part under the snow is held by it (buried by snowfall or drift): it stays until dug free
        public void Settle() { if (P.Fixed) return; if (HeldNow || !Rb || (Rb.isKinematic && Owner.Buried(this))) return; Owner.PoseFromModel(this); Rb.isKinematic = false; Loose = true; Rb.WakeUp(); QuietS = 0f; AwakeS = 0f; }
        public void Lift(float dy) { if (P.Fixed) return; P.A.y += dy; P.B.y += dy; P.Layout(); Owner.PoseFromModel(this); }
        public float GapBelow(float max) => Owner.GapBelow(this, max);
    }

    public sealed class WoodBodies
    {
        public const float DropM = 0.03f;
        // the wake cascade (the Lead 12-12, tried): a strict one (1 cm touch, an end moved 8 mm) woke only ~15% fewer pieces in the
        // crib (it does stand on its tinder: pieces really move) and left pieces hanging up to 10 cm (old rule: 3.4 cm); 5 seeds each.
        // Kept the old reach until a better one is proven; CribProbeTests switches it per run
        public static float TouchM = 0.04f, MovedM = 0.01f; public static bool ByEnds = false;          // a piece put down drops from this far above its rest
        public const float QuietMs = 0.04f, QuietRad = 0.4f, QuietHoldS = 0.4f, CreepS = 8f;
        // split and branchy wood is not round: it barely rolls about its own length (a round, a sawn disc, rolls more); kept per step
        public const float RollKeep = 0.2f, RoundRollKeep = 0.9f;
        // the least a piece weighs while it settles, and how fast two pieces inside each other are taken apart
        public static float MinKg = 0.02f, ApartMs = 0.5f;
        public const float ShrinkM = 0.01f, ShrinkShare = 0.1f; // a capsule resized (and what rests on it woken) at this much burned off
        readonly WoodFire w; readonly Func<float, float, float> floor; readonly Func<WoodPiece> dragged;
        public readonly List<WoodBody> List = new List<WoodBody>();
        readonly Dictionary<WoodPiece, WoodBody> map = new Dictionary<WoodPiece, WoodBody>();
        readonly HashSet<WoodPiece> live = new HashSet<WoodPiece>(); // this frame's pieces (a list's Contains per body was pieces squared)
        public readonly RestRule<WoodBody> Rest;
        Scene scene; PhysicsScene phys; PhysicsMaterial mat; bool made;
        // edit-mode tests: a scene with its own physics made by the editor (CreateScene is Play only); null in the game
        public static Func<Scene> SceneMaker;
        // the cost: ms of the last physics step (bodies, the simulation, the rule) and the worst
        public float Ms { get; private set; }
        public float MsMax { get; set; }
        public double MsSum; public int MsN; // the gate's average (reset by it)
        public int AwakeN { get; private set; }
        public int Shrunk { get; private set; }
        public int FloorHits { get; private set; }
        // PhysX's default 6 lets a dropped log sink 1-2 cm into the one it lands on; a crib is a tall stack of crossed pieces
        public static int SolverIters = 16;
        static int made_n; // a fresh name per scene: the hash code could repeat while the old scene still unloads (async) on StartOver
        // the snow under awake wood as real colliders: a flat pad under each awake segment near the floor, at the snow top's height and
        // tilt, placed before every step. Lifting a piece onto the floor by hand (teleporting it) pushed it into what rested on it
        // without the simulation knowing, and the piece above sank through. The lift rule stays as a backstop (deep under the floor)
        readonly List<Rigidbody> pads = new List<Rigidbody>(); int padsUsed;
        public int PadsMax { get; private set; }
        public const float PadNearM = 0.4f, LiftBelowM = 0.015f;
        // loose snow takes wood a little: a pad's top this far under the snow top (under the 1.5 cm the lift rule allows)
        public static float BedM = 0.008f;
        // where an awake piece went up in one physics step: by the simulation (pushed out of another, bounced) or by the floor rule
        public int UpBySim, UpByFloor; public float UpSimMaxM, UpFloorMaxM; public string UpWhy = "";
        readonly System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();

        // snow (HULL-NIGHT-BUGS-1, the Lead 12-28): the snow top alone, where floor also names solid floors over the ground; "buried" is
        // measured against it. Not given = floor, as before
        readonly Func<float, float, float> snow;
        public WoodBodies(WoodFire w, Func<float, float, float> floor, Func<WoodPiece> dragged, Func<float, float, float> snow = null)
        {
            this.w = w; this.floor = floor; this.dragged = dragged; this.snow = snow ?? floor;
            Rest = new RestRule<WoodBody>(List, floor) { Snow = snow, Bury = true, TouchM = TouchM, MovedM = MovedM, ByEnds = ByEnds };
        }
        void Make()
        {
            if (made) return; made = true;
            scene = SceneMaker != null ? SceneMaker() : SceneManager.CreateScene("Wood bodies " + (++made_n), new CreateSceneParameters(LocalPhysicsMode.Physics3D));
            phys = scene.GetPhysicsScene();
            mat = new PhysicsMaterial("wood") { dynamicFriction = 0.7f, staticFriction = 0.9f, bounciness = 0f, frictionCombine = PhysicsMaterialCombine.Maximum, bounceCombine = PhysicsMaterialCombine.Minimum };
        }
        // unload false: Play is ending (Unity drops every scene itself)
        public void Dispose(bool unload = true)
        {
            Rest.Unhook();
            foreach (var b in List) if (b.Go) Kill(b.Go);
            List.Clear(); map.Clear(); foreach (var r in pads) if (r) Kill(r.gameObject); pads.Clear(); foreach (var b in stoneBoxes) if (b) Kill(b.gameObject); stoneBoxes.Clear(); foreach (var b in solidBoxes) if (b) Kill(b.gameObject); solidBoxes.Clear();
            if (unload && made && scene.IsValid() && scene.isLoaded) SceneManager.UnloadSceneAsync(scene);
            if (mat) Kill(mat); made = false;
        }
        readonly WoodFire.ListWatch same = new WoodFire.ListWatch(); WoodPiece lastDr; internal bool restDue; int restSkipped; const int RestEvery = 5;
        public WoodBody Of(WoodPiece p) => p != null && map.TryGetValue(p, out var b) ? b : null;

        WoodBody Add(WoodPiece p)
        {
            Make();
            var b = new WoodBody(p) { Owner = this };
            b.Go = new GameObject(p.Kind + " " + p.Id); SceneManager.MoveGameObjectToScene(b.Go, scene);
            b.Rb = b.Go.AddComponent<Rigidbody>(); b.Rb.isKinematic = true; b.Rb.interpolation = RigidbodyInterpolation.None;
            b.Rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative; b.Rb.maxDepenetrationVelocity = ApartMs; b.Rb.solverIterations = SolverIters; b.Rb.solverVelocityIterations = 4;
            b.Rb.linearDamping = 0.05f; b.Rb.angularDamping = 0.3f;
            int n = p.S.Length; b.Caps = new MeshCollider[n]; b.CapR = new float[n];
            for (int i = 0; i < n; i++)
            {
                var g = new GameObject("seg " + i); g.transform.SetParent(b.Go.transform, false);
                var c = g.AddComponent<MeshCollider>(); c.sharedMesh = Prism(); c.convex = true; c.sharedMaterial = mat; b.Caps[i] = c;
            }
            Shape(b, true); b.Rb.mass = Mathf.Max(MinKg, p.Kg); float side = p.Side; PoseFromModel(b); if (LogTurnOn) b.Rb.rotation = b.Go.transform.rotation = OnSide(b.Rb.rotation, side); p.Side = SideOf(b.Rb.rotation); // LOG-SIDE-1 turn behind fire.log_turn
            List.Add(b); map[p] = b; return b;
        }
        // the collider of one segment: an 8-sided prism along y, 1 long, its flats 0.5 from the axis (scaled to the segment). Not a capsule:
        // a capsule's rounded end inside the piece let crossed logs (a crib rests on the last few cm of each log) sink in and slide off;
        // the flats also keep split wood from rolling like a pipe
        static Mesh prism;
        internal static Mesh Prism()
        {
            if (prism) return prism;
            const int N = 8; float rv = 0.5f / Mathf.Cos(Mathf.PI / N); var v = new Vector3[N * 2]; var tri = new List<int>();
            for (int k = 0; k < N; k++) { float a = (k + 0.5f) * 2f * Mathf.PI / N; v[k] = new Vector3(Mathf.Cos(a) * rv, -0.5f, Mathf.Sin(a) * rv); v[k + N] = new Vector3(v[k].x, 0.5f, v[k].z); }
            for (int k = 0; k < N; k++) { int k1 = (k + 1) % N; tri.AddRange(new[] { k, k + N, k1, k1, k + N, k1 + N }); }
            for (int k = 1; k < N - 1; k++) { tri.AddRange(new[] { 0, k, k + 1, N, N + k + 1, N + k }); }
            prism = new Mesh { name = "wood prism", vertices = v, triangles = tri.ToArray() }; prism.RecalculateBounds(); return prism;
        }
        // each segment's collider: along the body's up axis, its burned-down radius; an ash segment none
        bool Shape(WoodBody b, bool force)
        {
            var p = b.P; int n = p.S.Length; float seg = p.Len / n; bool shrank = false;
            for (int i = 0; i < n; i++)
            {
                var c = b.Caps[i]; bool ash = p.S[i].S == SegState.Ash; float r = WoodFireRig.VisR(p, i);
                if (ash) { if (c.enabled) { c.enabled = false; shrank = true; } continue; }
                float d = b.CapR[i] - r;
                if (force || !c.enabled || d >= ShrinkM || (d >= b.CapR[i] * ShrinkShare && d >= 0.002f))
                {
                    c.enabled = true;
                    if (!force) shrank = true;
                    // the segment's prism: flat ends where the segment ends (the piece's ends exactly), its flats r from the axis
                    b.CapR[i] = r; var t = c.transform; t.localPosition = new Vector3(0f, -p.Len * 0.5f + (i + 0.5f) * seg, 0f); t.localRotation = Quaternion.identity;
                    t.localScale = new Vector3(2f * r, seg, 2f * r);
                }
            }
            return shrank;
        }
        // the turn that lays a body along the axis and keeps the side it lies on. Worked out from the axis alone, its side was lost at every wake:
        // the eight-sided wood stood up on an edge, tipped over onto a flat again and went 1 to 6 cm, each time a stick under it burnt thinner (WoodRollTests)
        // the director's switch fire.log_turn (my-switches.csv, off by default; reports/gate/SWITCHES.md). Off: a body is laid along its axis from straight up and not
        // turned onto its kept side, as before LOG-SIDE-1 (the side is still written and saved: it changes nothing while off)
        public static bool LogTurnOn;
        static Quaternion Along(Quaternion now, Vector3 axis) => LogTurnOn ? Quaternion.FromToRotation(now * Vector3.up, axis) * now : Quaternion.FromToRotation(Vector3.up, axis);
        // LOG-SIDE-1: a body made anew (a load, a page that comes back) lies on the side its log lay on, kept in the piece. On a slope or on
        // other wood that is seldom level: begun on a level flat it tipped downhill at its next wake (LogSideTests, WoodRollTests).
        // Not known (new wood, an old save): it begins on a level flat, not on an edge it would tip off
        static Quaternion OnSide(Quaternion q, float side)
        {
            float a = SideOf(q); if (a < 0f) return q; // it stands on its end
            return q * Quaternion.AngleAxis((side >= 0f ? side : Mathf.Round(a / 45f) * 45f) - a, Vector3.up);
        }
        // the angle about the body's length that points down, 0 .. 360; -1 when it stands on its end
        static float SideOf(Quaternion q)
        {
            var down = Quaternion.Inverse(q) * Vector3.down; if (down.x * down.x + down.z * down.z < 1e-4f) return -1f;
            return Mathf.Repeat(Mathf.Atan2(down.z, down.x) * Mathf.Rad2Deg, 360f);
        }
        internal void PoseFromModel(WoodBody b)
        {
            restDue = true; var axis = b.P.B - b.P.A; var rot = Along(b.Rb.rotation, axis.sqrMagnitude > 1e-8f ? axis : Vector3.right);
            var at = (b.P.A + b.P.B) * 0.5f;
            b.Go.transform.SetPositionAndRotation(at, rot); b.Rb.position = at; b.Rb.rotation = rot; b.P.Side = SideOf(rot);
            if (!b.Rb.isKinematic) { b.Rb.linearVelocity = Vector3.zero; b.Rb.angularVelocity = Vector3.zero; }
        }
        void ModelFromBody(WoodBody b)
        {
            var up = b.Rb.rotation * Vector3.up; var at = b.Rb.position; float h = b.P.Len * 0.5f;
            b.P.A = at - up * h; b.P.B = at + up * h; b.P.Side = SideOf(b.Rb.rotation); b.P.Layout();
            // PERF-1 (Coder 3): the model works out this piece's heat again on its next step (the rest moved it, maybe under 5 cm)
            w?.Moved(b.P);
        }
        void Freeze(WoodBody b)
        {
            if (b.Rb.isKinematic) return;
            b.Rb.linearVelocity = Vector3.zero; b.Rb.angularVelocity = Vector3.zero; b.Rb.isKinematic = true; b.Loose = false; restDue = true; ModelFromBody(b);
            b.Rolling = false;
        }
        // PLAY-FIX-17 (hold.q_lets_go): a piece Q let go of is not stopped by the clock while it still moves
        static bool StillRolls(WoodBody b) => b.Rolling && b.AwakeS < GE.Survival.Hold.QLetsGo.N.moveMaxS && b.Rb.linearVelocity.magnitude > GE.Survival.Hold.QLetsGo.N.stillMs;
        // a piece that comes in moving: it goes on with the speed and the spin it has
        public void PutMoving(WoodPiece p, Vector3 v, Vector3 spin)
        {
            Put(p, true);
            var b = Of(p);
            if (!b.Awake) return;
            b.Rolling = true;
            b.Rb.linearVelocity = v;
            b.Rb.angularVelocity = spin;
        }

        // a piece put down (or let go): it drops from just above its rest and settles; settle false = frozen where it was put
        public void Put(WoodPiece p, bool settle)
        {
            var b = Of(p) ?? Add(p);
            b.HeldNow = false; b.Rb.detectCollisions = true; Shape(b, true);
            if (settle) { b.Rb.isKinematic = true; b.Loose = false; PoseFromModel(b); b.Settle(); }
            else { Freeze(b); PoseFromModel(b); }
        }

        // ONE-WORLD-1 1b: a piece frozen with its page loses its body at once. Left to the next Sync, a physics step in between (the
        // rest rule freezing it) wrote the body's world pose over the piece's page-relative ends, and the piece came back one page off.
        public void Drop(WoodPiece p)
        {
            var b = Of(p); if (b == null) return;
            restDue = true; same.Forget(); Rest.WakeAbove(b, $"the {b.Kind} under it went with its page"); Rest.Forget(b);
            if (b.Go) Kill(b.Go); List.Remove(b); map.Remove(p);
        }

        // once a frame (before the model's steps): bodies made for new pieces, dropped for gone ones; the hands' pieces carried
        public void Sync()
        {
            // LAG-MEND-A: the list as it was at the last call: no body to drop; a sleeping piece nobody touched: its body lies as it lay
            bool on = w.SleepOn && same.Same(w.Pieces) && map.Count == w.Pieces.Count; if (!w.SleepOn) same.Forget();
            var dr = dragged(); if (dr != lastDr) { lastDr = dr; if (on) { on = false; restDue = true; } }
            live.Clear(); if (!on) foreach (var p in w.Pieces) live.Add(p);
            for (int k = on ? -1 : List.Count - 1; k >= 0; k--)
            {
                var b = List[k]; restDue = true; if (live.Contains(b.P)) continue;
                Rest.WakeAbove(b, $"the {b.Kind} under it burned away"); Rest.Forget(b);
                if (b.Go) Kill(b.Go); List.RemoveAt(k); map.Remove(b.P);
            }
            foreach (var p in w.Pieces)
            {
                if (on && p.Resting && p != dr) continue;
                var b = Of(p) ?? Add(p);
                bool held = p.Held || p == dr;
                if (held && !b.HeldNow)
                {
                    // taken: what rested on it wakes; it goes with the hands (no collisions: it passes through wood)
                    b.HeldNow = true; Rest.WakeAbove(b, $"the {b.Kind} under it was taken"); Rest.Forget(b);
                    b.Rb.isKinematic = true; b.Loose = false; b.Rb.detectCollisions = false;
                }
                // let go some other way than PlaceAt (a gate clearing Held): it drops where it is
                if (b.HeldNow && !held) { Put(p, true); continue; }
                if (b.HeldNow) { PoseFromModel(b); continue; }
                // a frozen piece moved by something else (a gate, a tool setting A, B): its body follows
                if (b.Frozen && (b.Rb.position - (p.A + p.B) * 0.5f).sqrMagnitude > 1e-6f) PoseFromModel(b);
            }
        }

        // after the model's step: burned-down segments shrink their capsules; what rested on a shrunk piece, and the piece, wake
        public void AfterModelStep()
        {
            foreach (var b in List)
            {
                if (WoodFire.OneWeightOn && b.Go && b.Rb) { float m = Mathf.Max(MinKg, b.P.Kg); if (b.Rb.mass != m) b.Rb.mass = m; } // FIRE-WEIGHT-1: the body weighs the fire's (drawn) wood, also when the fire gave it its drawn fuel after the body was made
                if (b.P.Resting || b.HeldNow || !b.Go) continue;
                if (!Shape(b, false)) continue;
                restDue = true;
                Shrunk++; b.Rb.mass = Mathf.Max(MinKg, b.P.Kg);
                if (b.Frozen) { Rest.Wake(b, "it burned thinner"); Rest.WakeAbove(b, $"the {b.Kind} under it burned thinner"); }
                else Rest.WakeAbove(b, $"the {b.Kind} under it burned thinner");
            }
        }

        // once a physics step
        public void Fixed(float dt)
        {
            if (!made) return; sw.Restart();
            int awake = 0;
            foreach (var b in List) if (b.Awake) awake++;
            AwakeN = awake;
            if (awake > 0)
            {
                padsUsed = 0;
                foreach (var b in List) if (b.Awake) { b.Y0 = b.Rb.position.y; NoRoll(b); Pads(b); }
                for (int k = padsUsed; k < pads.Count; k++) if (pads[k].gameObject.activeSelf) pads[k].gameObject.SetActive(false);
                PadsMax = Mathf.Max(PadsMax, padsUsed);
                phys.Simulate(dt);
                foreach (var b in List)
                {
                    if (!b.Awake) continue;
                    float y1 = b.Rb.position.y; OnFloor(b); float y2 = b.Rb.position.y;
                    if (y1 - b.Y0 > 0.002f) { UpBySim++; if (y1 - b.Y0 > UpSimMaxM) { UpSimMaxM = y1 - b.Y0; UpWhy = $"{b.Kind} {b.P.Id} pushed up {UpSimMaxM:0.000} m in one step by the simulation"; } }
                    if (y2 - y1 > 0.002f) { UpByFloor++; if (y2 - y1 > UpFloorMaxM) UpFloorMaxM = y2 - y1; }
                    ModelFromBody(b);
                    b.AwakeS += dt;
                    if (b.Rb.linearVelocity.magnitude < QuietMs && b.Rb.angularVelocity.magnitude < QuietRad) b.QuietS += dt; else b.QuietS = 0f;
                    if (b.QuietS > QuietHoldS || (b.AwakeS > CreepS && !StillRolls(b))) Freeze(b);
                }
            }
            // LAG-MEND-A: with nothing awake and nothing changed the rest rule only looks every RestEvery steps (a dug or melted ground, 0.1 s at the most)
            if (w == null || !w.SleepOn || awake > 0 || restDue || ++restSkipped >= RestEvery) { restDue = false; restSkipped = 0; Rest.Step(); }
            sw.Stop(); Ms = (float)sw.Elapsed.TotalMilliseconds; if (Ms > MsMax) MsMax = Ms; MsSum += Ms; MsN++;
        }

        // headless tests step the bodies in edit mode, where Destroy is not allowed
        static void Kill(UnityEngine.Object o) { if (Application.isPlaying) UnityEngine.Object.Destroy(o); else UnityEngine.Object.DestroyImmediate(o); }
        void Pads(WoodBody b)
        {
            var p = b.P; int n = p.S.Length; float seg = p.Len / n; var ax = b.Rb.rotation * Vector3.up; var pos = b.Rb.position;
            var flat = new Vector3(ax.x, 0f, ax.z); flat = flat.sqrMagnitude > 1e-6f ? flat.normalized : Vector3.forward;
            for (int i = 0; i < n; i++)
            {
                if (!b.Caps[i].enabled) continue;
                var c = pos + ax * (-p.Len * 0.5f + (i + 0.5f) * seg); float f = floor(c.x, c.z);
                if (c.y - b.CapR[i] - f > PadNearM) continue;
                // PC1 run H (dig, packed): the pad's tilt along the piece from its own segment's ends, across it from the broad slope
                // (25 cm each side: ruts and prints do not tip it); only as long as its own segment (one reaching over its neighbour's
                // dug hole held it up); lowered until its top is nowhere above the snow under the segment's middle line (a pad tilted on
                // a bowl's wall poked up out of the snow and lifted the wood)
                var side = Vector3.Cross(Vector3.up, flat); float r = b.CapR[i], half = seg * 0.5f, ea = Mathf.Max(half, 0.05f), eb = 0.25f;
                float sAlong = (floor(c.x + flat.x * ea, c.z + flat.z * ea) - floor(c.x - flat.x * ea, c.z - flat.z * ea)) / (2f * ea);
                float sSide = (floor(c.x + side.x * eb, c.z + side.z * eb) - floor(c.x - side.x * eb, c.z - side.z * eb)) / (2f * eb);
                var nrm = Vector3.Cross(flat + Vector3.up * sAlong, side + Vector3.up * sSide).normalized; if (nrm.y < 0f) nrm = -nrm;
                float over = 0f;
                for (int sa = -2; sa <= 2; sa++)
                {
                    var q = c + flat * (sa * half * 0.5f);
                    over = Mathf.Max(over, f + sAlong * (sa * half * 0.5f) - floor(q.x, q.z));
                }
                var pad = Pad(); var t = pad.transform;
                var rot = Quaternion.FromToRotation(Vector3.up, nrm) * Quaternion.LookRotation(flat, Vector3.up);
                t.SetPositionAndRotation(new Vector3(c.x, f - over - BedM, c.z), rot); pad.position = t.position; pad.rotation = rot;
                var box = (BoxCollider)pad.GetComponent<Collider>(); box.size = new Vector3(2f * r + 0.3f, 0.4f, seg + 0.01f); box.center = new Vector3(0f, -0.2f, 0f);
            }
        }
        // the deepest one piece's collider is inside another's (metres), measured on the colliders themselves (exact for the prisms)
        // how deep this piece sits inside any other now (the crib test's rise rule; the game does not ask)
        public float InsideOf(WoodPiece piece)
        {
            var p = Of(piece); float worst = 0f; if (p == null || p.HeldNow) return 0f;
            foreach (var q in List) if (q != p && !q.HeldNow) foreach (var ci in p.Caps) if (ci.enabled) foreach (var cj in q.Caps)
                if (cj.enabled && ci.bounds.Intersects(cj.bounds) && Physics.ComputePenetration(ci, ci.transform.position, ci.transform.rotation, cj, cj.transform.position, cj.transform.rotation, out _, out float d) && d > worst) worst = d;
            return worst;
        }
        public float Deepest(out string who, bool settledOnly = false)
        {
            float worst = 0f; who = "";
            for (int a = 0; a < List.Count; a++)
                for (int c = a + 1; c < List.Count; c++)
                {
                    var p = List[a]; var q = List[c]; if (p.HeldNow || q.HeldNow || (settledOnly && (!p.Frozen || !q.Frozen))) continue;
                    for (int i = 0; i < p.Caps.Length; i++)
                    {
                        var ci = p.Caps[i]; if (!ci.enabled) continue; var bi = ci.bounds;
                        for (int j = 0; j < q.Caps.Length; j++)
                        {
                            var cj = q.Caps[j]; if (!cj.enabled || !bi.Intersects(cj.bounds)) continue;
                            var ti = ci.transform; var tj = cj.transform;
                            if (Physics.ComputePenetration(ci, ti.position, ti.rotation, cj, tj.position, tj.rotation, out _, out float d) && d > worst)
                            { worst = d; who = $"{p.Kind} {p.P.Id} seg {i} in {q.Kind} {q.P.Id} seg {j}"; }
                        }
                    }
                }
            return worst;
        }
        // FIRE-ROCKS-1: the cobbles lying near (FireRocks, only with fire.rocks on), each a still box of its size on the floor here, so wood stops against it
        readonly List<BoxCollider> stoneBoxes = new List<BoxCollider>();
        /// <summary>FOUNDATION-1: is this collider one of the wood world's own stand-ins for a ring stone</summary>
        public bool StoneBox(Collider c) => c is BoxCollider bx && stoneBoxes.Contains(bx);
        public int StonesNow { get; private set; }
        public void SetStones(IList<FireRocks.Stone> stones)
        {
            Make(); int n = stones.Count;
            for (int i = 0; i < n; i++)
            {
                if (i == stoneBoxes.Count) { var g = new GameObject("cobble"); SceneManager.MoveGameObjectToScene(g, scene); var bx = g.AddComponent<BoxCollider>(); bx.sharedMaterial = mat; stoneBoxes.Add(bx); }
                var b = stoneBoxes[i]; var s = stones[i]; if (!b.gameObject.activeSelf) b.gameObject.SetActive(true);
                b.size = s.Size; b.transform.SetPositionAndRotation(new Vector3(s.At.x, floor(s.At.x, s.At.z) + s.Size.y * 0.5f, s.At.z), Quaternion.Euler(0f, s.Yaw, 0f));
            }
            for (int i = n; i < stoneBoxes.Count; i++) if (stoneBoxes[i] && stoneBoxes[i].gameObject.activeSelf) stoneBoxes[i].gameObject.SetActive(false);
            StonesNow = n; Physics.SyncTransforms();
        }
        // FOUNDATION-1 (the Lead 1 Jan: "what lies under a raised floor stays under it; what is dropped onto it stays on it"): a build's
        // stone blocks and floors stand in the wood's own physics scene as plain fixed boxes, so each body knows its side by itself. (The floor
        // height function cannot say that: it is one height at a spot.) A box that goes or moves wakes the wood that lay on it.
        readonly List<BoxCollider> solidBoxes = new List<BoxCollider>();
        public int SolidsNow { get; private set; }
        public void SetSolids(IList<Vector3> at, IList<Vector3> size, IList<float> yaw)
        {
            int n = at.Count; if (n == 0 && SolidsNow == 0) return;
            Make(); bool any = false;
            for (int i = 0; i < n; i++)
            {
                if (i == solidBoxes.Count) { var g = new GameObject("block or floor of a build"); SceneManager.MoveGameObjectToScene(g, scene); var bx = g.AddComponent<BoxCollider>(); bx.sharedMaterial = mat; g.SetActive(false); solidBoxes.Add(bx); }
                var b = solidBoxes[i]; var t = b.transform; var rot = Quaternion.Euler(0f, yaw[i], 0f); bool on = b.gameObject.activeSelf;
                if (on && (t.position - at[i]).sqrMagnitude < 1e-8f && (b.size - size[i]).sqrMagnitude < 1e-8f && Quaternion.Angle(t.rotation, rot) < 0.01f) continue;
                if (on) WakeOver(t.position, b.size);
                b.size = size[i]; t.SetPositionAndRotation(at[i], rot); if (!on) b.gameObject.SetActive(true); any = true;
            }
            for (int i = n; i < solidBoxes.Count; i++) { var b = solidBoxes[i]; if (!b || !b.gameObject.activeSelf) continue; WakeOver(b.transform.position, b.size); b.gameObject.SetActive(false); any = true; }
            SolidsNow = n; if (any) Physics.SyncTransforms();
        }
        void WakeOver(Vector3 at, Vector3 size)
        {
            float r = Mathf.Max(size.x, size.z) * 0.75f;
            for (int i = 0; i < List.Count; i++)
            {
                var b = List[i]; if (b.HeldNow || b.P.AllAsh) continue; var p = b.Pos; float reach = r + b.P.Len * 0.5f;
                if (p.y > at.y - 0.05f && p.y < at.y + 2f && Mathf.Abs(p.x - at.x) < reach && Mathf.Abs(p.z - at.z) < reach) Rest.Wake(b, "the floor under it went");
            }
        }
        Rigidbody Pad()
        {
            if (padsUsed < pads.Count) { var r = pads[padsUsed++]; if (!r.gameObject.activeSelf) r.gameObject.SetActive(true); return r; }
            var g = new GameObject("snow pad"); SceneManager.MoveGameObjectToScene(g, scene);
            var box = g.AddComponent<BoxCollider>(); box.sharedMaterial = mat;
            var rb = g.AddComponent<Rigidbody>(); rb.isKinematic = true; pads.Add(rb); padsUsed++; return rb;
        }
        // the spin about the piece's own length mostly taken away (before the step, so contacts do not set it rolling off what holds it)
        static void NoRoll(WoodBody b)
        {
            var ax = b.Rb.rotation * Vector3.up; var w = b.Rb.angularVelocity; float along = Vector3.Dot(w, ax);
            b.Rb.angularVelocity = w - ax * (along * (1f - (b.Rolling ? Mathf.Clamp01(GE.Survival.Hold.QLetsGo.N.rollKeep) : b.Kind == "round" ? RoundRollKeep : RollKeep)));
        }
        // the floor rule: no part of an awake piece below the snow top (the ground where there is none). Lifted onto it at each end
        // (and as a whole where the middle is lower), and the downward speed there stopped; sliding along it is slowed (friction)
        void OnFloor(WoodBody b)
        {
            var p = b.P; int n = p.S.Length; var rb = b.Rb;
            var up = rb.rotation * Vector3.up; var at = rb.position; float h = p.Len * 0.5f; var a = at - up * h; var bb = at + up * h;
            float ra = b.Caps[0].enabled ? b.CapR[0] : 0f, rbR = b.Caps[n - 1].enabled ? b.CapR[n - 1] : 0f;
            float dA = Mathf.Max(0f, floor(a.x, a.z) + ra - a.y - LiftBelowM), dB = Mathf.Max(0f, floor(bb.x, bb.z) + rbR - bb.y - LiftBelowM);
            for (int i = 0; i < n; i++)
            {
                if (!b.Caps[i].enabled) continue; float t = (i + 0.5f) / n; var c = Vector3.Lerp(a, bb, t);
                float pen = floor(c.x, c.z) + b.CapR[i] - c.y - LiftBelowM, have = dA * (1f - t) + dB * t;
                if (pen > have) { dA += pen - have; dB += pen - have; }
            }
            if (dA <= 0f && dB <= 0f) return;
            FloorHits++;
            a.y += dA; bb.y += dB; var axis = bb - a; float L = axis.magnitude; axis = L > 1e-6f ? axis / L : up;
            var mid = (a + bb) * 0.5f; rb.position = mid; rb.rotation = Along(rb.rotation, axis); rb.transform.SetPositionAndRotation(mid, rb.rotation);
            a = mid - axis * h; bb = mid + axis * h;
            for (int k = 0; k < 4; k++) { Contact(rb, a, dA > 0f); Contact(rb, bb, dB > 0f); }
        }
        // the speed changed now (an impulse added by force would only land in the next step, so the quiet check saw gravity's speed):
        // the impulse that stops the point going down (by the point's effective mass, so a rod's end does not overshoot), and friction
        static void Contact(Rigidbody rb, Vector3 at, bool on)
        {
            if (!on) return; var r = at - rb.worldCenterOfMass; var v = rb.linearVelocity + Vector3.Cross(rb.angularVelocity, r);
            if (v.y < 0f) Impulse(rb, Vector3.up * (-v.y / K(rb, r, Vector3.up)), r);
            v = rb.linearVelocity + Vector3.Cross(rb.angularVelocity, r); var flat = new Vector3(v.x, 0f, v.z); float f = flat.magnitude;
            if (f > 1e-5f) { var t = flat / f; Impulse(rb, -t * (0.3f * f / K(rb, r, t)), r); }
        }
        static Vector3 InvI(Rigidbody rb, Vector3 l)
        {
            var q = rb.rotation * rb.inertiaTensorRotation; var I = rb.inertiaTensor; l = Quaternion.Inverse(q) * l;
            return q * new Vector3(I.x > 1e-9f ? l.x / I.x : 0f, I.y > 1e-9f ? l.y / I.y : 0f, I.z > 1e-9f ? l.z / I.z : 0f);
        }
        static float K(Rigidbody rb, Vector3 r, Vector3 n) => 1f / rb.mass + Vector3.Dot(Vector3.Cross(InvI(rb, Vector3.Cross(r, n)), r), n);
        static void Impulse(Rigidbody rb, Vector3 j, Vector3 r) { rb.linearVelocity += j / rb.mass; rb.angularVelocity += InvI(rb, Vector3.Cross(r, j)); }

        // any (unburned) segment's underside more than 1 cm under the snow top
        public bool Buried(WoodBody b)
        {
            var p = b.P;
            for (int i = 0; i < p.S.Length; i++) { if (p.S[i].S == SegState.Ash) continue; var c = p.S[i].At; if (c.y - WoodFireRig.VisR(p, i) < snow(c.x, c.z) - RestRule<WoodBody>.BuriedM) return true; }
            return false;
        }
        // how far a piece is above what holds it: the snow top, or the nearest wood under it (the proof's float check), m
        public float GapBelow(WoodBody b, float max)
        {
            var p = b.P; int n = p.S.Length; float g = max;
            for (int i = 0; i < n; i++)
            {
                if (p.S[i].S == SegState.Ash) continue; var c = p.S[i].At;
                g = Mathf.Min(g, c.y - WoodFireRig.VisR(p, i) - floor(c.x, c.z));
            }
            // its two ends too: a straight piece over a dip (a dug bowl, a pressed print) rests on its ends, not on its middles
            if (p.S[0].S != SegState.Ash) g = Mathf.Min(g, p.A.y - WoodFireRig.VisR(p, 0) - floor(p.A.x, p.A.z));
            if (p.S[n - 1].S != SegState.Ash) g = Mathf.Min(g, p.B.y - WoodFireRig.VisR(p, n - 1) - floor(p.B.x, p.B.z));
            float my = b.Pos.y, r = b.RadiusM;
            foreach (var o in List)
            {
                if (o == b || o.HeldNow || o.P.AllAsh || o.Pos.y > my + 0.01f) continue;
                RestRule<WoodBody>.SegSeg(p.A, p.B, o.P.A, o.P.B, out var x, out var y);
                if (x.y < y.y - 0.01f) continue;
                g = Mathf.Min(g, (x - y).magnitude - r - o.RadiusM);
            }
            return Mathf.Max(0f, g);
        }
    }
}
