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
        public readonly WoodPiece P; internal GameObject Go; internal Rigidbody Rb; internal CapsuleCollider[] Caps; internal float[] CapR;
        internal WoodBodies Owner; internal float QuietS, AwakeS; internal bool HeldNow;
        public WoodBody(WoodPiece p) { P = p; }
        public string Kind => P.Kind;
        public Vector3 A => P.A;
        public Vector3 B => P.B;
        public float RadiusM => WoodFireRig.VisR(P);
        public bool Frozen => Rb && Rb.isKinematic && !HeldNow;
        public bool Held => HeldNow;
        public Vector3 Pos => (P.A + P.B) * 0.5f;
        public bool Awake => Rb && !Rb.isKinematic && !HeldNow;
        // a piece with any part under the snow is held by it (buried by snowfall or drift): it stays until dug free
        public void Settle() { if (HeldNow || !Rb || (Rb.isKinematic && Owner.Buried(this))) return; Owner.PoseFromModel(this); Rb.isKinematic = false; Rb.WakeUp(); QuietS = 0f; AwakeS = 0f; }
        public void Lift(float dy) { P.A.y += dy; P.B.y += dy; P.Layout(); Owner.PoseFromModel(this); }
        public float GapBelow(float max) => Owner.GapBelow(this, max);
    }

    public sealed class WoodBodies
    {
        public const float DropM = 0.03f;          // a piece put down drops from this far above its rest
        public const float QuietMs = 0.04f, QuietRad = 0.4f, QuietHoldS = 0.4f, CreepS = 8f;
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
        readonly System.Diagnostics.Stopwatch sw = new System.Diagnostics.Stopwatch();

        public WoodBodies(WoodFire w, Func<float, float, float> floor, Func<WoodPiece> dragged)
        {
            this.w = w; this.floor = floor; this.dragged = dragged;
            Rest = new RestRule<WoodBody>(List, floor) { Bury = true };
        }
        void Make()
        {
            if (made) return; made = true;
            scene = SceneMaker != null ? SceneMaker() : SceneManager.CreateScene("Wood bodies " + GetHashCode(), new CreateSceneParameters(LocalPhysicsMode.Physics3D));
            phys = scene.GetPhysicsScene();
            mat = new PhysicsMaterial("wood") { dynamicFriction = 0.7f, staticFriction = 0.9f, bounciness = 0f, frictionCombine = PhysicsMaterialCombine.Maximum, bounceCombine = PhysicsMaterialCombine.Minimum };
        }
        // unload false: Play is ending (Unity drops every scene itself)
        public void Dispose(bool unload = true)
        {
            Rest.Unhook();
            foreach (var b in List) if (b.Go) UnityEngine.Object.Destroy(b.Go);
            List.Clear(); map.Clear();
            if (unload && made && scene.IsValid() && scene.isLoaded) SceneManager.UnloadSceneAsync(scene);
            if (mat) UnityEngine.Object.Destroy(mat); made = false;
        }
        public WoodBody Of(WoodPiece p) => p != null && map.TryGetValue(p, out var b) ? b : null;

        WoodBody Add(WoodPiece p)
        {
            Make();
            var b = new WoodBody(p) { Owner = this };
            b.Go = new GameObject(p.Kind + " " + p.Id); SceneManager.MoveGameObjectToScene(b.Go, scene);
            b.Rb = b.Go.AddComponent<Rigidbody>(); b.Rb.isKinematic = true; b.Rb.interpolation = RigidbodyInterpolation.None;
            b.Rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative; b.Rb.maxDepenetrationVelocity = 0.5f;
            b.Rb.linearDamping = 0.05f; b.Rb.angularDamping = 0.3f;
            int n = p.S.Length; b.Caps = new CapsuleCollider[n]; b.CapR = new float[n];
            for (int i = 0; i < n; i++) { var c = b.Go.AddComponent<CapsuleCollider>(); c.direction = 1; c.sharedMaterial = mat; b.Caps[i] = c; }
            Shape(b, true); b.Rb.mass = Mathf.Max(0.02f, p.Kg); PoseFromModel(b);
            List.Add(b); map[p] = b; return b;
        }
        // each segment's capsule: along the body's up axis, its burned-down radius; an ash segment none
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
                    // the rounded ends inside the piece's length: an end segment's capsule stops at the piece's end, inner ones overlap by r
                    float lo = -p.Len * 0.5f + i * seg - (i > 0 ? r : 0f), hi = -p.Len * 0.5f + (i + 1) * seg + (i < n - 1 ? r : 0f);
                    b.CapR[i] = r; c.radius = r; c.height = Mathf.Max(2f * r, hi - lo); c.center = new Vector3(0f, (lo + hi) * 0.5f, 0f);
                }
            }
            return shrank;
        }
        internal void PoseFromModel(WoodBody b)
        {
            var axis = b.P.B - b.P.A; var rot = Quaternion.FromToRotation(Vector3.up, axis.sqrMagnitude > 1e-8f ? axis : Vector3.right);
            var at = (b.P.A + b.P.B) * 0.5f;
            b.Go.transform.SetPositionAndRotation(at, rot); b.Rb.position = at; b.Rb.rotation = rot;
            if (!b.Rb.isKinematic) { b.Rb.linearVelocity = Vector3.zero; b.Rb.angularVelocity = Vector3.zero; }
        }
        void ModelFromBody(WoodBody b)
        {
            var up = b.Rb.rotation * Vector3.up; var at = b.Rb.position; float h = b.P.Len * 0.5f;
            b.P.A = at - up * h; b.P.B = at + up * h; b.P.Layout();
        }
        void Freeze(WoodBody b)
        {
            if (b.Rb.isKinematic) return;
            b.Rb.linearVelocity = Vector3.zero; b.Rb.angularVelocity = Vector3.zero; b.Rb.isKinematic = true; ModelFromBody(b);
        }

        // a piece put down (or let go): it drops from just above its rest and settles; settle false = frozen where it was put
        public void Put(WoodPiece p, bool settle)
        {
            var b = Of(p) ?? Add(p);
            b.HeldNow = false; b.Rb.detectCollisions = true; Shape(b, true);
            if (settle) { b.Rb.isKinematic = true; PoseFromModel(b); b.Settle(); }
            else { Freeze(b); PoseFromModel(b); }
        }

        // once a frame (before the model's steps): bodies made for new pieces, dropped for gone ones; the hands' pieces carried
        public void Sync()
        {
            live.Clear(); foreach (var p in w.Pieces) live.Add(p);
            for (int k = List.Count - 1; k >= 0; k--)
            {
                var b = List[k]; if (live.Contains(b.P)) continue;
                Rest.WakeAbove(b, $"the {b.Kind} under it burned away"); Rest.Forget(b);
                if (b.Go) UnityEngine.Object.Destroy(b.Go); List.RemoveAt(k); map.Remove(b.P);
            }
            var dr = dragged();
            foreach (var p in w.Pieces)
            {
                var b = Of(p) ?? Add(p);
                bool held = p.Held || p == dr;
                if (held && !b.HeldNow)
                {
                    // taken: what rested on it wakes; it goes with the hands (no collisions: it passes through wood)
                    b.HeldNow = true; Rest.WakeAbove(b, $"the {b.Kind} under it was taken"); Rest.Forget(b);
                    b.Rb.isKinematic = true; b.Rb.detectCollisions = false;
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
                if (b.HeldNow || !b.Go) continue;
                if (!Shape(b, false)) continue;
                Shrunk++; b.Rb.mass = Mathf.Max(0.02f, b.P.Kg);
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
                phys.Simulate(dt);
                foreach (var b in List)
                {
                    if (!b.Awake) continue;
                    OnFloor(b);
                    ModelFromBody(b);
                    b.AwakeS += dt;
                    if (b.Rb.linearVelocity.magnitude < QuietMs && b.Rb.angularVelocity.magnitude < QuietRad) b.QuietS += dt; else b.QuietS = 0f;
                    if (b.QuietS > QuietHoldS || b.AwakeS > CreepS) Freeze(b);
                }
            }
            Rest.Step();
            sw.Stop(); Ms = (float)sw.Elapsed.TotalMilliseconds; if (Ms > MsMax) MsMax = Ms; MsSum += Ms; MsN++;
        }

        // the floor rule: no part of an awake piece below the snow top (the ground where there is none). Lifted onto it at each end
        // (and as a whole where the middle is lower), and the downward speed there stopped; sliding along it is slowed (friction)
        void OnFloor(WoodBody b)
        {
            var p = b.P; int n = p.S.Length; var rb = b.Rb;
            var up = rb.rotation * Vector3.up; var at = rb.position; float h = p.Len * 0.5f; var a = at - up * h; var bb = at + up * h;
            float ra = b.Caps[0].enabled ? b.CapR[0] : 0f, rbR = b.Caps[n - 1].enabled ? b.CapR[n - 1] : 0f;
            float dA = Mathf.Max(0f, floor(a.x, a.z) + ra - a.y), dB = Mathf.Max(0f, floor(bb.x, bb.z) + rbR - bb.y);
            for (int i = 0; i < n; i++)
            {
                if (!b.Caps[i].enabled) continue; float t = (i + 0.5f) / n; var c = Vector3.Lerp(a, bb, t);
                float pen = floor(c.x, c.z) + b.CapR[i] - c.y, have = dA * (1f - t) + dB * t;
                if (pen > have) { dA += pen - have; dB += pen - have; }
            }
            if (dA <= 0f && dB <= 0f) return;
            FloorHits++;
            a.y += dA; bb.y += dB; var axis = bb - a; float L = axis.magnitude; axis = L > 1e-6f ? axis / L : up;
            var mid = (a + bb) * 0.5f; rb.position = mid; rb.rotation = Quaternion.FromToRotation(Vector3.up, axis); rb.transform.SetPositionAndRotation(mid, rb.rotation);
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
            for (int i = 0; i < p.S.Length; i++) { if (p.S[i].S == SegState.Ash) continue; var c = p.S[i].At; if (c.y - WoodFireRig.VisR(p, i) < floor(c.x, c.z) - RestRule<WoodBody>.BuriedM) return true; }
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
