using System;
using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    /// <summary>One piece of the Shepherd that a round can meet</summary>
    public sealed class CranePart : MonoBehaviour, IHit
    {
        public string Id; public Action<CranePart, float, Vector3> Struck;
        public void Hit(float dmg, Vector3 point, bool weakPoint) => Struck?.Invoke(this, dmg, point);
    }

    // THE CRANE'S BODY: Art's block model and clips (Resources/Shepherd/crane.json, made by Tools~/crane_to_text.py), posed from the rules' clock.
    // It decides nothing: PatrolSquad says what it does, EnemyLife what is broken. Every plate, both modules and the core are their own hit shapes.
    public sealed class CraneBody : MonoBehaviour
    {
        [Serializable] sealed class Doc { public float fps; public int frames; public Part[] parts; }
        [Serializable] sealed class Part { public string name, mat; public int parent; public float[] v, p, r; public int[] t, m; public string[] mats; /* more than one material: m = each triangle's */ }
        static Doc doc; [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { doc = null; }
        const int Body = 2, Cage = 3, Core = 4, ArmDrive = 5, Hood = 6, ArmFirst = 13, ArmLast = 18, WalkDrive = 20; const float StrideM = CraneLegs.StrideM;
        /// <summary>The box round the core in the Body's axes (the four plates' faces)</summary>
        static readonly Vector3 boxMiddle = new Vector3(0f, 0.68f, 0.52f), boxHalf = new Vector3(0.57f, 0.74f, 0.77f);
        static string IdOf(string n)
        {
            switch (n)
            {
                case "Core": return "shepherd_core"; case "Cage": return "shepherd_body"; case "Module_ArmDrive": return "shepherd_arm_drive"; case "Module_WalkDrive": return "shepherd_walk_drive"; case "Plate_1_Hood": return "shepherd_hood";
                case "Plate_2_BodyFront": return "shepherd_front"; case "Plate_3_BodyBack": return "shepherd_back"; case "Plate_4_FlankRight": return "shepherd_right"; case "Plate_5_FlankLeft": return "shepherd_left"; case "Plate_6_ShoulderGuard": return "shepherd_shoulder"; case "Plate_7_HipGuardLeft": return "shepherd_hip"; case "Plate_8_HipGuardRight": return "shepherd_hip_right";
                case "Rags": case "Censer_Fire": case "Stack_WalkDrive": return ""; default: return "shepherd_iron";
            }
        }

        /// <summary>While it swings, the arm and the staff go through a player: the rule (StaffCombo) says what a swing does to him, and a moving collider would throw him up. They are solid to him again once they no longer touch him</summary>
        public void Through(IReadOnlyList<Collider> players)
        {
            bool on = squad.State == ShepherdState.Swings; if (!on && through) for (int i = Arm; i <= Weight; i++) if (cols[i]) foreach (var p in players) if (p && p.enabled && p.bounds.Intersects(cols[i].bounds)) on = true;
            if (on == through) return; through = on; for (int i = Arm; i <= Weight; i++) if (cols[i]) foreach (var p in players) if (p) Physics.IgnoreCollision(cols[i], p, on);
        }
        /// <summary>The straight line from here through there goes through the core, or past it by less than near</summary>
        public bool LineMeetsCore(Vector3 from, Vector3 there, float near)
        {
            var c = cols[Core]; if (!c) return false; var dir = (there - from).normalized; var b = c.bounds; if (c.Raycast(new Ray(from, dir), out _, 200f)) return true;
            float along = Vector3.Dot(b.center - from, dir); return along > 0f && Vector3.Distance(from + dir * along, c.ClosestPoint(from + dir * along)) <= near;
        }
        bool through; const int Arm = 13, Weight = 18;
        Transform[] tr; Renderer[] rend; Collider[] cols; Mesh[] mesh; string[] ids; readonly Dictionary<string, int> at = new Dictionary<string, int>();
        Vector3[] pNow, pWas; Quaternion[] qNow, qWas; float blend = 1f, walked, clock, yaw, tip, tipMs, still; int clip = -1; bool down; Vector3 tipAxis; float[] flash; Light coreLight, fireLight; MaterialPropertyBlock mpb;
        PatrolSquad squad; ShepherdNumbers n; readonly HashSet<string> off = new HashSet<string>();
        Func<Vector3, float, float> ground, under; CraneLegs legs; float staffY; /// <summary>Degrees about the world's axes it leans (the wind)</summary>
        public Vector3 Lean; public CraneLegs Legs => legs; public CraneVitals Vitals { get; private set; } bool winds, hauls;
        public event Action<Vector3> Stepped, Fell; public event Action<Vector3, Vector3> Trod; public Transform Torso => tr[Body]; public Vector3 CoreAt => tr[Core].position; public Vector3 WeightAt => tr[ArmLast].position; public float Yaw => yaw;
        public Vector3 StaffFoot { get { var w = tr[ArmLast].position; w.y = squad.At.y; w.y = ground(w, 1.6f); return w; } }

        public static CraneBody Make(Transform parent, PatrolSquad squad, ShepherdNumbers n, Action<CranePart, float, Vector3> struck, Func<Vector3, float, float> ground, Func<Vector3, float, float> under)
        {
            if (doc == null) { var t = Resources.Load<TextAsset>("Shepherd/crane"); if (!t) { Debug.LogError("SHEPHERD no Resources/Shepherd/crane.json"); return null; } doc = JsonUtility.FromJson<Doc>(t.text); }
            var go = new GameObject("Shepherd") { layer = FightBits.Layer }; go.transform.SetParent(parent, false); var b = go.AddComponent<CraneBody>(); b.ground = ground; b.under = under; b.legs = new CraneLegs(ground); b.legs.Stepped += p => b.Stepped?.Invoke(p); b.legs.Trod += (x, y) => b.Trod?.Invoke(x, y); b.Build(squad, n, struck); return b;
        }
        void Build(PatrolSquad s, ShepherdNumbers numbers, Action<CranePart, float, Vector3> struck)
        {
            squad = s; n = numbers; int k = doc.parts.Length; tr = new Transform[k]; rend = new Renderer[k]; cols = new Collider[k]; mesh = new Mesh[k]; ids = new string[k]; flash = new float[k]; pNow = new Vector3[k]; pWas = new Vector3[k]; qNow = new Quaternion[k]; qWas = new Quaternion[k]; mpb = new MaterialPropertyBlock();
            var rb = gameObject.AddComponent<Rigidbody>(); rb.isKinematic = true; yaw = Flat.Yaw(s.Face); transform.SetPositionAndRotation(s.At, Quaternion.Euler(0f, yaw, 0f));
            for (int i = 0; i < k; i++)
            {
                var d = doc.parts[i]; var g = new GameObject(d.name) { layer = FightBits.Layer }; tr[i] = g.transform; tr[i].SetParent(d.parent < 0 ? transform : tr[d.parent], false); ids[i] = IdOf(d.name); if (ids[i].Length > 0 && ids[i] != "shepherd_iron") at[ids[i]] = i; if (d.v.Length == 0) continue;
                var v = new Vector3[d.t.Length]; var t = new int[v.Length]; for (int q = 0; q < v.Length; q++) { int a = d.t[q] * 3; v[q] = new Vector3(d.v[a], d.v[a + 1], d.v[a + 2]); t[q] = q; } // each face its own corners: hard edges
                var m = mesh[i] = new Mesh { name = "crane " + d.name }; m.vertices = v; int subs = d.mats == null ? 0 : d.mats.Length; if (subs < 2) m.triangles = t; else { m.subMeshCount = subs; for (int u = 0; u < subs; u++) { var of = new List<int>(); for (int q = 0; q < d.m.Length; q++) if (d.m[q] == u) { of.Add(q * 3); of.Add(q * 3 + 1); of.Add(q * 3 + 2); } m.SetTriangles(of, u); } } m.RecalculateNormals(); m.RecalculateBounds(); g.AddComponent<MeshFilter>().sharedMesh = m; rend[i] = g.AddComponent<MeshRenderer>(); if (subs < 2) rend[i].sharedMaterial = MatOf(d.mat); else { var ms = new Material[subs]; for (int u = 0; u < subs; u++) ms[u] = MatOf(d.mats[u]); rend[i].sharedMaterials = ms; }
                if (ids[i].Length == 0) continue; var c = g.AddComponent<MeshCollider>(); c.sharedMesh = m; if (i != Cage) c.convex = true; cols[i] = c; var part = g.AddComponent<CranePart>(); part.Id = ids[i]; part.Struck = struck;
            }
            coreLight = Lamp(tr[Core], new Color(1f, 0.45f, 0.15f), 7f); coreLight.enabled = false; fireLight = Lamp(tr[15], new Color(1f, 0.6f, 0.25f), 9f); fireLight.intensity = 6f;
            Sample(0f, pNow, qNow); for (int i = 0; i < k; i++) tr[i].SetLocalPositionAndRotation(pNow[i], qNow[i]);
            Transform By(string name) => tr[Array.FindIndex(doc.parts, q => q.name == name)]; coreLight.transform.SetParent(By("Emit_Core"), false); Vitals = new CraneVitals(this, s.Life, n, By("Emit_ArmDrive"), By("Emit_WalkDrive"), Vector3.zero, coreLight); { var wb = new Bounds(mesh[Body] ? mesh[Body].bounds.center : Vector3.up, mesh[Body] ? mesh[Body].bounds.size : Vector3.one); Vitals.Wounds = new CraneWounds(s.Life, n, tr[Body], wb, CraneVitals.Smoke(transform)); } legs.Stepped += _ => Vitals.Footfall();
        }
        static Light Lamp(Transform on, Color c, float m) { var l = new GameObject("lamp").AddComponent<Light>(); l.transform.SetParent(on, false); l.type = LightType.Point; l.color = c; l.range = m; l.intensity = 8f; l.shadows = LightShadows.None; return l; }
        static Material MatOf(string m) => m == "M_Crane_Plate" ? FightBits.Mat("plate", new Color(0.36f, 0.38f, 0.41f), 0.35f, 0.5f) : m == "M_Crane_Module" ? FightBits.Mat("module", new Color(0.5f, 0.3f, 0.16f), 0.4f, 0.6f) : m == "M_Crane_Core" ? FightBits.Mat("core", new Color(0.5f, 0.18f, 0.06f), 0.5f) : m == "M_Crane_Frost" ? FightBits.Mat("frost", new Color(0.55f, 0.58f, 0.62f), 0.3f) : m == "M_Crane_Glow" ? FightBits.Mat("glow", new Color(0.12f, 0.05f, 0.03f), 0.3f) : m == "M_Crane_Fire" ? FightBits.Mat("fire", new Color(0.6f, 0.25f, 0.08f)) : FightBits.Mat("frame", new Color(0.13f, 0.13f, 0.145f), 0.3f, 0.5f);

        void Sample(float f, Vector3[] p, Quaternion[] q, int from = 0, int to = int.MaxValue)
        {
            f = Mathf.Clamp(f, 0f, doc.frames - 1); int a = Mathf.FloorToInt(f), b = Mathf.Min(a + 1, doc.frames - 1); float u = f - a; to = Mathf.Min(to, doc.parts.Length - 1);
            for (int i = from; i <= to; i++) { var d = doc.parts[i]; p[i] = d.p.Length == 3 ? V(d.p, 0) : Vector3.Lerp(V(d.p, a), V(d.p, b), u); q[i] = d.r.Length == 4 ? Q(d.r, 0) : Quaternion.Slerp(Q(d.r, a), Q(d.r, b), u); }
        }
        static Vector3 V(float[] x, int i) => new Vector3(x[i * 3], x[i * 3 + 1], x[i * 3 + 2]); static Quaternion Q(float[] x, int i) => new Quaternion(x[i * 4], x[i * 4 + 1], x[i * 4 + 2], x[i * 4 + 3]);

        /// <summary>After the rules' step: where it stands, its pose, what glows</summary>
        public void Pose(float dt)
        {
            clock += dt; if (squad.State == ShepherdState.Dead) { if (endSet) { endSet = false; DragEnded?.Invoke(); } TipOver(dt); Glow(dt); return; }
            var was = transform.position; transform.position = new Vector3(squad.At.x, legs.RootY, squad.At.z); float moved = Flat.Dist(was, squad.At); if (moved < 2f) walked += moved;
            // its staff stands in the ground: the body keeps its heading and only the hood looks round
            yaw = Mathf.MoveTowardsAngle(yaw, Flat.Yaw(squad.Face), (squad.HoodOnly || squad.State == ShepherdState.Swings ? 0f : squad.State == ShepherdState.Stands ? n.plantedTurnDegS : squad.Search.On ? Mathf.Min(n.searchTurnDegS, n.TurnS) : n.TurnS) * dt); if (squad.State == ShepherdState.Swings) yaw = Flat.Yaw(squad.Combo.Way); transform.rotation = Quaternion.Euler(0f, yaw, 0f); squad.BodyFace = transform.forward;
            bool arm = squad.Life.Works("blows") > 0, leg = squad.Life.Works("walk") > 0; int c; float f;
            switch (squad.State)
            {
                case ShepherdState.Plants: if (squad.PlantT < n.WindS) { c = 2; f = 61f + 36f * squad.PlantT / Mathf.Max(0.05f, n.WindS); } else { c = 3; f = 98f + 29f * Mathf.Clamp01((squad.PlantT - n.WindS) / Mathf.Max(0.05f, n.SwingS)); } break;
                case ShepherdState.Stands: { float e = squad.WakeEvery; c = 4; f = e > 0f ? 154f + 48f * Mathf.Repeat((squad.BeatT - squad.WinchS) / e, 1f) : 154f; break; } // frame 154 and 202: the weight strikes
                case ShepherdState.Walks: c = 1; if (clip % 10 != 1) walked = CraneLegs.FirstPhase * StrideM; f = 2f + 58f * Mathf.Repeat(walked / StrideM, 1f); break; // it sets out with the right foot, as it stands
                case ShepherdState.Swings: c = 6; f = 0f; break; // its feet stand; the arm and the staff are Strike()'s
                default: if (leg) { c = 0; f = 0f; } else { c = 5; f = 228f; } break;
            }
            winds = c == 2 || c == 3 && f < 126f; hauls = c == 4 && f >= 161f && f <= 190f; if (!arm) c += 10; if (c != clip && clip >= 0 && !(clip == 2 && c == 3)) { Array.Copy(pNow, pWas, pNow.Length); Array.Copy(qNow, qWas, qNow.Length); blend = 0f; } clip = c;
            Sample(f, pNow, qNow); if (!arm) Sample(203f + Mathf.Repeat(clock * doc.fps * n.clipSpeed, 24f), pNow, qNow, ArmFirst, ArmLast); // the arm hangs, whatever the legs do
            blend = Mathf.Min(1f, blend + dt / 0.3f); float k = blend * blend * (3f - 2f * blend);
            if (blend < 1f) for (int i = 0; i < tr.Length; i++) { pNow[i] = Vector3.Lerp(pWas[i], pNow[i], k); qNow[i] = Quaternion.Slerp(qWas[i], qNow[i], k); }
            for (int i = 1; i < tr.Length; i++) tr[i].SetLocalPositionAndRotation(pNow[i], qNow[i]);
            float hz(int k) => (pNow[1] + qNow[1] * (pNow[k] + qNow[k] * (pNow[k + 1] + qNow[k + 1] * pNow[k + 2]))).z; bool walks = c % 10 == 1; // where the clip has the feet
            legs.StepS = n.Slowed(0.5f); legs.Step(dt, squad.At, yaw, walks ? Mathf.Repeat(walked / StrideM, 1f) : -1f, hz(LegL), hz(LegR)); legs.Pose(transform, tr, 1, LegL, LegR, yaw);
            if (Lean.sqrMagnitude > 0.01f) tr[Body].Rotate(Lean, Space.World); hurt = Mathf.MoveTowards(hurt, squad.Hurt / 3f, dt * 0.5f); if (hurt > 0f && walks) tr[Body].Rotate(transform.forward, n.hurtLimpDeg * hurt * Mathf.Max(0f, Mathf.Sin(walked / StrideM * 2f * Mathf.PI)), Space.World); /* it limps: at each stride it drops to one side */ Strike(dt); Staff(dt, arm);
            float look = Mathf.Clamp(Mathf.DeltaAngle(yaw, Flat.Yaw(squad.Face)), -100f, 100f); if (Mathf.Abs(look) > 0.5f) tr[Hood].RotateAround(tr[Body].TransformPoint(new Vector3(0f, 1.3f, 0.9f)), Vector3.up, look);
            if (hurt > 0f) tr[Hood].RotateAround(tr[Body].TransformPoint(new Vector3(0f, 1.3f, 0.9f)), tr[Hood].right, n.hurtHoodDeg * hurt); // its head hangs
            Glow(dt);
        }
        // THE CLOSE ATTACK on this block model: the staff and its weight go where Art's clip has them (StaffCombo: what hits), the two parts of the arm reach for it, the body winds and unwinds
        float hurt; float swingW; StaffAt sw; static readonly Vector3 longWay = new Vector3(0f, -3f, -5.2f).normalized; public Vector3 StaffTip => tr[StaffPart].TransformPoint(endLocal);
        void Strike(float dt)
        {
            bool on = squad.State == ShepherdState.Swings; swingW = Mathf.MoveTowards(swingW, on ? 1f : 0f, dt / (on ? 0.5f : 1.2f)); if (swingW <= 0f) return; if (on) sw = squad.Combo.Now(); var swDir = sw.Dir; float w = swingW * swingW * (3f - 2f * swingW);
            tr[Body].Rotate(Vector3.up, Mathf.Clamp(Mathf.Atan2(swDir.x, Mathf.Max(0.2f, swDir.z)) * Mathf.Rad2Deg, -90f, 90f) * 0.25f * w, Space.World);
            Transform a = tr[ArmFirst], b = tr[16], s = tr[StaffPart]; Quaternion qa = a.localRotation, qb = b.localRotation; Vector3 s0 = s.position; var q0 = s.rotation; var hand = Vector3.Lerp(s0, squad.Combo.World(new Vector3(squad.At.x, squad.At.y, squad.At.z), sw.Hand), w); var hung = tr[Weight].position;
            Vector3 S = a.position, E = b.position; float l1 = (E - S).magnitude, l2 = (s0 - E).magnitude; var to = hand - S; float d = Mathf.Clamp(to.magnitude, Mathf.Abs(l1 - l2) + 0.05f, l1 + l2 - 0.01f); var dir = to.normalized; var pole = Vector3.ProjectOnPlane(Vector3.up + transform.forward * 0.3f, dir).normalized; float x = (l1 * l1 - l2 * l2 + d * d) / (2f * d), h = Mathf.Sqrt(Mathf.Max(0f, l1 * l1 - x * x)); var elbow = S + dir * x + pole * h;
            a.rotation = Quaternion.FromToRotation(E - S, elbow - S) * a.rotation; a.localRotation = Quaternion.Slerp(qa, a.localRotation, w); b.rotation = Quaternion.FromToRotation(s.position - b.position, hand - b.position) * b.rotation;
            var way = squad.Combo.World(Vector3.zero, swDir); var up = Mathf.Abs(way.y) > 0.95f ? transform.forward : Vector3.up; var want = Quaternion.LookRotation(way, up) * Quaternion.Inverse(Quaternion.LookRotation(longWay, Vector3.up)); s.SetPositionAndRotation(hand, Quaternion.Slerp(q0, want, w)); tr[Weight].position = Vector3.Lerp(hung, squad.Combo.World(squad.At, sw.Weight), w);
        }
        const int LegL = 22, LegR = 25, StaffPart = 17;
        // the staff and the land. Planted, it slides down or up through the hand until it stands in the ground there. Else it drags: its end lies on the land behind (StaffDrag), in the furrow it cuts
        readonly StaffDrag drag = new StaffDrag(); Vector3 endAt; bool endSet, dragLog; float dragW;
        /// <summary>How deep its end sinks here, m (the scene's snow); null = not</summary>
        public Func<Vector3, float> Sink;
        /// <summary>Each frame it drags: where it touches, which way, how fast (m/s), whether its end or its shaft over an edge. And when its end has fallen back onto the ground: where, how hard (m/s)</summary>
        public event Action<Vector3, Vector3, float, bool> Dragged; public event Action<Vector3, float> StaffFell; public event Action DragEnded;
        public bool Drags => dragW > 0.99f; public Vector3 StaffEnd { get; private set; } public Vector3 StaffHand => tr[StaffPart].position; public bool StaffFalls => drag.Falls; /// <summary>A check's numbers: m its end is over the ground it rests on (below 0: in it), and whether it lies on an edge or falls instead</summary>
        public float EndOver { get; private set; } public bool OnEdge { get; private set; }
        static readonly Vector3 endLocal = new Vector3(0f, -3.0f, -5.2f); const float ThickM = 0.05f;
        void Staff(float dt, bool arm)
        {
            var s = tr[StaffPart]; var st = squad.State; bool planted = st == ShepherdState.Stands || st == ShepherdState.Plants && squad.PlantT > n.WindS + n.SwingS * 0.6f, lies = !arm || swingW <= 0f && st != ShepherdState.Swings && st != ShepherdState.Stands && st != ShepherdState.Plants && squad.Life.Works("walk") > 0;
            staffY = Mathf.MoveTowards(staffY, arm && planted ? Mathf.Clamp(StaffFoot.y - transform.position.y, -1.6f, 1.2f) : 0f, dt * 4f); if (Mathf.Abs(staffY) > 1e-3f) s.position += Vector3.up * staffY;
            dragW = Mathf.MoveTowards(dragW, lies ? 1f : 0f, dt * 3f); if (dragW <= 0f) { drag.Off(); endSet = false; return; }
            var hand = s.position; var to = s.TransformPoint(endLocal) - hand; float len = to.magnitude; var flat = new Vector3(to.x, 0f, to.z); float m = flat.magnitude; if (m < 0.3f) return; flat /= m; float now = -to.y / m;
            float tan = drag.Step(dt, (x, y) => { var p = hand + flat * x; p.y = Mathf.Max(y + 1.3f, hand.y - x * drag.Tan + 0.8f); float g = under(p, 0f); p.y = g; return Sink != null ? g - Sink(p) : g; }, hand.y, len, ThickM, now); tan = Mathf.Lerp(now, tan, dragW);
            s.rotation = Quaternion.FromToRotation(to, flat - Vector3.up * tan) * s.rotation; StaffEnd = s.TransformPoint(endLocal); { var p = StaffEnd; p.y += 0.3f; float g = under(p, 1.3f); p.y = g; EndOver = StaffEnd.y - ThickM - g + (Sink != null ? Sink(p) : 0f); } OnEdge = !drag.AtEnd || drag.Falls;
            if (dragW < 1f) { if (endSet) DragEnded?.Invoke(); endSet = false; return; } var at = drag.AtEnd ? StaffEnd : hand + flat * drag.TouchM + Vector3.down * (drag.TouchM * tan); var v = endSet ? at - endAt : Vector3.zero; if (drag.AtEnd != dragLog) v = Vector3.zero; endSet = true; endAt = at; dragLog = drag.AtEnd; v.y = 0f;
            if (drag.Landed > 0f) StaffFell?.Invoke(at, drag.Landed); if (!drag.Falls && dt > 0f) Dragged?.Invoke(at, v.sqrMagnitude > 1e-8f ? v.normalized : -flat, v.magnitude / dt, drag.AtEnd);
        }

        void TipOver(float dt)
        {
            if (down) return; tipMs += 75f * dt; tip = Mathf.Min(82f, tip + tipMs * dt); transform.rotation = Quaternion.AngleAxis(tip, tipAxis) * Quaternion.Euler(0f, yaw, 0f); if (tip >= 82f) { down = true; Fell?.Invoke(CoreAt); }
        }
        /// <summary>It is dead: it falls away from there</summary>
        void OnDestroy() => DragEnded?.Invoke();
        public void Die(Vector3 from) { var away = Flat.Dir(from, transform.position); tipAxis = Vector3.Cross(Vector3.up, away); tipMs = 8f; }

        readonly List<Material> mats = new List<Material>();
        Color Ember(Vital v) => v == Vital.Dead ? Color.black : new Color(2.4f, 0.8f, 0.2f) * (v == Vital.Damaged ? 0.3f + 1.2f * Mathf.PerlinNoise(clock * 11f, 0.7f) : 0.7f);
        void Glow(float dt)
        {
            bool open = false; foreach (var s in new[] { "shepherd_front", "shepherd_back", "shepherd_left", "shepherd_right" }) open |= off.Contains(s); bool dead = squad.Life.Dead;
            Vitals.Step(dt, winds && !dead, hauls && !dead, open); fireLight.enabled = !dead;
            for (int i = 0; i < tr.Length; i++)
            {
                if (!rend[i] || !rend[i].enabled) continue; flash[i] = Mathf.Max(0f, flash[i] - dt * 5f); var hit = Color.white * flash[i] * 1.5f; var part = doc.parts[i]; float worn = 1f;
                if (ids[i].Length > 0 && ids[i] != "shepherd_iron") { var p = squad.Life.Kind[ids[i]]; if (p.Health > 0f) { float left = squad.Life.Left(ids[i]) / p.Health; worn = squad.Life.Lost(ids[i]) ? 0.25f : left < 0.5f ? 0.6f : 1f; } }
                rend[i].GetSharedMaterials(mats); for (int u = 0; u < mats.Count; u++)
                {
                    var d = mats.Count > 1 ? part.mats[u] : part.mat; var e = hit; if (i == Core) e += new Color(4.5f, 0.35f, 0.12f) * (0.15f + 1.4f * Vitals.Beat); else if (d == "M_Crane_Fire") e += dead ? Color.black : new Color(3f, 1.2f, 0.3f) * (0.8f + 0.2f * Mathf.Sin(clock * 13f));
                    else if (d == "M_Crane_Glow") e += i == ArmDrive ? Ember(Vitals.Arm) : i == WalkDrive ? Ember(Vitals.Walk) : Vitals.Core == Vital.Dead ? Color.black : new Color(2.5f, 0.25f, 0.1f) * (0.1f + 0.9f * Vitals.Beat); // each seam dies with what burns behind it
                    mpb.SetColor("_BaseColor", mats[u].GetColor("_BaseColor") * worn); mpb.SetColor("_EmissionColor", e); rend[i].SetPropertyBlock(mpb, u);
                }
            }
        }
        public void Flash(string id) { if (id != null && at.TryGetValue(id, out int i)) flash[i] = 1f; }
        public Vector3 PlaceOf(string id) => at.TryGetValue(id, out int i) ? rend[i].bounds.center : CoreAt;
        /// <summary>The core is destroyed: nothing of it is left in the cage</summary>
        public void CoreGone() { rend[Core].enabled = false; cols[Core].enabled = false; }
        /// <summary>A plate comes off and falls. A module stays, dark and dead: no smoke, no sparks</summary>
        public void Broke(string id, Vector3 from)
        {
            if (!at.TryGetValue(id, out int i) || !off.Add(id)) return; var p = squad.Life.Kind[id]; if (p.Kind != EnemyPart.Plate) return;
            var away = rend[i].bounds.center - tr[Body].TransformPoint(boxMiddle); away.y = 0f; away = away.sqrMagnitude > 0.01f ? away.normalized : Flat.Dir(transform.position, from); var loose = FightBits.Loose("plate " + id, mesh[i], rend[i].sharedMaterial, tr[i], away * 3.5f + Vector3.up * 2f, 80f, 120f); loose.GetComponent<MeshRenderer>().sharedMaterials = rend[i].sharedMaterials; var fell = loose.GetComponent<Collider>(); foreach (var c in cols) if (c) Physics.IgnoreCollision(fell, c); /* it falls clear: caught on the hip and the staff it would hang there and take the rounds */ rend[i].enabled = false; cols[i].enabled = false;
        }
        /// <summary>The side a line comes in by, in the body's own axes: the opening turns with the machine</summary>
        public string SideOf(Vector3 from, Vector3 to) { var b = tr[Body]; return HitSide.Of(b.InverseTransformPoint(from), b.InverseTransformDirection((to - from).normalized), boxMiddle, boxHalf); }
    }
}
