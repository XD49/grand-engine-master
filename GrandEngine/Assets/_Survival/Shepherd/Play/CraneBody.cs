using System;
using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    /// <summary>One piece of the Shepherd that a round can meet</summary>
    public sealed class CranePart : MonoBehaviour, IHit
    {
        public string Id; public Action<CranePart, float, Vector3> Struck; /// <summary>A piece of the glass canister on its head: a round that meets it may go into the weak place</summary>
        public bool Canister;
        public void Hit(float dmg, Vector3 point, bool weakPoint) => Struck?.Invoke(this, dmg, point);
    }

    // THE CRANE'S BODY: Art's block model and clips (Resources/Shepherd/crane.json, made by Tools~/crane_to_text.py), posed from the rules' clock.
    // It decides nothing: PatrolSquad says what it does, EnemyLife what is broken. Every plate, both modules and the core are their own hit shapes.
    public sealed class CraneBody : MonoBehaviour
    {
        [Serializable] sealed class Doc { public float fps, homeL, homeR; public int first, frames; public CraneClip[] clips; public CraneHits hits; public float[] cable, slack, glow; public Part[] parts; }
        [Serializable] sealed class Part { public string name, mat; public int parent; public float[] v, p, r, n, uv, c; /* n, uv, c: one for each corner of each triangle */ public int[] t, m; public string[] mats; /* more than one material: m = each triangle's */ }
        sealed class File { public Doc Read; } static readonly File file = new File(); static Doc doc => file.Read; [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { file.Read = null; } // Art's file, read once
        // parts by name: a later model may bring them in another order. ArmEnd: the last part that hangs on the arm
        int Hips, Body, Cage, Core, ArmDrive, Hood, Head, Arm, ArmEnd, StaffPart, Weight, GroundMark, LegL, LegR, WalkDrive, Lens, LampHead, LampHinge, Spin, Glows; int[] cable; CraneClips clips;
        static int Find(string name) => Array.FindIndex(doc.parts, q => q.name == name); static int Must(string name) { int i = Find(name); if (i < 0) Debug.LogError("SHEPHERD its model has no part " + name); return Mathf.Max(0, i); }
        void Names()
        {
            Hips = Must("Hips"); Body = Must("Body"); Cage = Must("Cage"); Core = Must("Core"); ArmDrive = Must("Module_ArmDrive"); WalkDrive = Must("Module_WalkDrive"); Hood = Must("Plate_1_Hood"); Head = Must("Head"); Arm = Must("UpperArm"); StaffPart = Must("Staff"); Weight = Must("Weight"); GroundMark = Must("FX_Staff_Ground"); LegL = Must("Thigh_L"); LegR = Must("Thigh_R"); Lens = Must("Lamp_Lens"); LampHead = Must("Lamp_Head"); LampHinge = Mathf.Max(0, doc.parts[LampHead].parent); Spin = Find("Weight_Spinner"); Glows = Find("Weight_ChargeGlow");
            Shoulder = Find("Plate_6_ShoulderGuard"); { var sv = doc.parts[StaffPart].v; for (int i = 0; i + 2 < sv.Length; i += 3) { var q = new Vector3(sv[i], sv[i + 1], sv[i + 2]); if (i == 0) staffTop = staffFoot = q; if (q.z > staffTop.z) staffTop = q; if (q.z < staffFoot.z) staffFoot = q; } } ArmEnd = Arm; bool Hangs(int i) { for (; i >= 0; i = doc.parts[i].parent) if (i == Arm) return true; return false; } while (ArmEnd + 1 < doc.parts.Length && Hangs(ArmEnd + 1)) ArmEnd++;
            cable = doc.cable != null && doc.cable.Length == 9 ? new[] { Must("Cable_Hoist_Run"), Must("Cable_Hoist_Drop_A"), Must("Cable_Hoist_Drop_B") } : null; clips = new CraneClips(doc.clips, doc.hits, doc.fps);
        }
        const float StrideM = CraneLegs.StrideM;
        /// <summary>The box round the core in the Body's axes (the four plates' faces)</summary>
        static readonly Vector3 boxMiddle = new Vector3(0f, 0.68f, 0.52f), boxHalf = new Vector3(0.57f, 0.74f, 0.77f);
        static string IdOf(string n)
        {
            switch (n)
            {
                case "Core": return "shepherd_core"; case "Cage": return "shepherd_body"; case "Module_ArmDrive": return "shepherd_arm_drive"; case "Module_WalkDrive": return "shepherd_walk_drive"; case "Plate_1_Hood": return "shepherd_hood"; case "Head": return "shepherd_head"; /* what sits under the cowl, cut out of the Cage's mesh by crane_to_text.py */
                case "Plate_2_BodyFront": return "shepherd_front"; case "Plate_3_BodyBack": return "shepherd_back"; case "Plate_4_FlankRight": return "shepherd_right"; case "Plate_5_FlankLeft": return "shepherd_left"; case "Plate_6_ShoulderGuard": return "shepherd_shoulder"; case "Plate_7_HipGuardLeft": return "shepherd_hip"; case "Plate_8_HipGuardRight": return "shepherd_hip_right";
                case "Lamp_Head": return "shepherd_lamp"; /* its work light */ case "Lamp_Lens": case "Weight_Spinner": case "Weight_ChargeGlow": case "Cable_Hoist_Run": case "Cable_Hoist_Drop_A": case "Cable_Hoist_Drop_B": case "Stack_WalkDrive": case "Brain": case "Brain_Base": case "Brain_Fluid": case "Brain_Wires": case "Brain_WiresIn": case "Brain_Glass": case "Brain_Cradle": /* the last two get theirs from Head() */ return ""; default: return "shepherd_iron";
            }
        }

        /// <summary>While its weight goes up and falls it goes through a player: the rule (GroundStrikes) says what a strike does to him, and a moving collider would throw him up. It is solid to him again once it no longer touches him</summary>
        public void Through(IReadOnlyList<Collider> players)
        {
            bool on = squad.State == ShepherdState.Stands || squad.State == ShepherdState.Charges; var c = cols[Weight]; if (!c) return; if (!on && through) foreach (var p in players) if (p && p.enabled && p.bounds.Intersects(c.bounds)) on = true;
            if (on == through) return; through = on; foreach (var p in players) if (p) Physics.IgnoreCollision(c, p, on);
        }
        /// <summary>The straight line from here through there goes through the core, or past it by less than near</summary>
        public bool LineMeetsCore(Vector3 from, Vector3 there, float near)
        {
            var c = cols[Core]; if (!c) return false; var dir = (there - from).normalized; var b = c.bounds; if (c.Raycast(new Ray(from, dir), out _, 200f)) return true;
            float along = Vector3.Dot(b.center - from, dir); return along > 0f && Vector3.Distance(from + dir * along, c.ClosestPoint(from + dir * along)) <= near;
        }
        bool through;
        Transform[] tr; Renderer[] rend; Collider[] cols; Mesh[] mesh; string[] ids; readonly Dictionary<string, int> at = new Dictionary<string, int>();
        Vector3[] pNow, pWas; Quaternion[] qNow, qWas; float blend = 1f, walked, clock, yaw, tip, tipMs; bool down; Vector3 tipAxis; float[] flash; Light coreLight, fireLight; MaterialPropertyBlock mpb;
        PatrolSquad squad; ShepherdNumbers n; readonly HashSet<string> off = new HashSet<string>();
        Func<Vector3, float, float> ground, under; CraneLegs legs; float staffY; /// <summary>Degrees about the world's axes it leans (the wind)</summary>
        public Vector3 Lean; public CraneLegs Legs => legs; public CraneVitals Vitals { get; private set; } bool winds, hauls;
        public event Action<Vector3> Stepped, Fell; public event Action<Vector3, Vector3> Trod; public Transform Torso => tr[Body]; public Vector3 CoreAt => tr[Core].position; public Vector3 WeightAt => tr[Weight].position; public float Yaw => yaw;
        public Vector3 StaffFoot { get { var w = tr[GroundMark].position; w.y = squad.At.y; w.y = ground(w, 1.6f); return w; } }

        public static CraneBody Make(Transform parent, PatrolSquad squad, ShepherdNumbers n, Action<CranePart, float, Vector3> struck, Func<Vector3, float, float> ground, Func<Vector3, float, float> under)
        {
            if (doc == null) { var t = Resources.Load<TextAsset>("Shepherd/crane"); if (!t) { Debug.LogError("SHEPHERD no Resources/Shepherd/crane.json"); return null; } file.Read = JsonUtility.FromJson<Doc>(t.text); }
            var go = new GameObject("Shepherd") { layer = FightBits.Layer }; go.transform.SetParent(parent, false); var b = go.AddComponent<CraneBody>(); b.ground = ground; b.under = under; b.legs = new CraneLegs(ground); b.legs.Stepped += p => b.Stepped?.Invoke(p); b.legs.Trod += (x, y) => b.Trod?.Invoke(x, y); b.Build(squad, n, struck); return b;
        }
        void Build(PatrolSquad s, ShepherdNumbers numbers, Action<CranePart, float, Vector3> struck)
        {
            squad = s; n = numbers; Names(); int k = doc.parts.Length; tr = new Transform[k]; rend = new Renderer[k]; cols = new Collider[k]; mesh = new Mesh[k]; ids = new string[k]; flash = new float[k]; pNow = new Vector3[k]; pWas = new Vector3[k]; qNow = new Quaternion[k]; qWas = new Quaternion[k]; mpb = new MaterialPropertyBlock();
            var rb = gameObject.AddComponent<Rigidbody>(); rb.isKinematic = true; yaw = Flat.Yaw(s.Face); transform.SetPositionAndRotation(s.At, Quaternion.Euler(0f, yaw, 0f));
            for (int i = 0; i < k; i++)
            {
                var d = doc.parts[i]; var g = new GameObject(d.name) { layer = FightBits.Layer }; tr[i] = g.transform; tr[i].SetParent(d.parent < 0 ? transform : tr[d.parent], false); ids[i] = IdOf(d.name); if (ids[i].Length > 0 && ids[i] != "shepherd_iron") at[ids[i]] = i; if (d.v.Length == 0) continue;
                var v = new Vector3[d.t.Length]; var t = new int[v.Length]; for (int q = 0; q < v.Length; q++) { int a = d.t[q] * 3; v[q] = new Vector3(d.v[a], d.v[a + 1], d.v[a + 2]); t[q] = q; } // each face its own corners: hard edges
                var m = mesh[i] = new Mesh { name = "crane " + d.name }; m.vertices = v; int subs = d.mats == null ? 0 : d.mats.Length; if (subs < 2) m.triangles = t; else { m.subMeshCount = subs; for (int u = 0; u < subs; u++) { var of = new List<int>(); for (int q = 0; q < d.m.Length; q++) if (d.m[q] == u) { of.Add(q * 3); of.Add(q * 3 + 1); of.Add(q * 3 + 2); } m.SetTriangles(of, u); } } if (d.n != null && d.n.Length == v.Length * 3) { var nn = new Vector3[v.Length]; for (int q = 0; q < nn.Length; q++) nn[q] = V(d.n, q); m.normals = nn; } else m.RecalculateNormals(); if (d.uv != null && d.uv.Length == v.Length * 2) { var uv = new Vector2[v.Length]; for (int q = 0; q < uv.Length; q++) uv[q] = new Vector2(d.uv[q * 2], d.uv[q * 2 + 1]); m.uv = uv; } if (d.c != null && d.c.Length == v.Length * 3) { var cc = new Color[v.Length]; for (int q = 0; q < cc.Length; q++) cc[q] = new Color(d.c[q * 3], d.c[q * 3 + 1], d.c[q * 3 + 2]); m.colors = cc; } m.RecalculateBounds(); g.AddComponent<MeshFilter>().sharedMesh = m; rend[i] = g.AddComponent<MeshRenderer>(); if (subs < 2) rend[i].sharedMaterial = MatOf(d.mat); else { var ms = new Material[subs]; for (int u = 0; u < subs; u++) ms[u] = MatOf(d.mats[u]); rend[i].sharedMaterials = ms; }
                if (ids[i].Length == 0) continue; if (i == Hood) { var box = new GameObject("Cowl_Box") { layer = FightBits.Layer }; box.transform.SetParent(tr[i], false); box.transform.localPosition = CowlAt; box.transform.localRotation = Quaternion.Euler(CowlDeg, 0f, 0f); var bc = box.AddComponent<BoxCollider>(); bc.size = CowlSize; cols[i] = bc; g = box; } else { var c = g.AddComponent<MeshCollider>(); c.sharedMesh = m; if (i != Cage) c.convex = true; cols[i] = c; } var part = g.AddComponent<CranePart>(); part.Id = ids[i]; part.Struck = struck;
            }
            Canister(struck); coreLight = Lamp(tr[Core], new Color(1f, 0.45f, 0.15f), 7f); coreLight.enabled = false; fireLight = Lamp(tr[Lens], new Color(1f, 0.93f, 0.62f), 9f); fireLight.transform.localPosition = Vector3.forward * 0.15f + mesh[Lens].bounds.center; fireLight.intensity = 6f;
            Sample(doc.clips[Array.FindIndex(doc.clips, q => q.name == "WalkHeavy")].first, pNow, qNow); for (int i = 0; i < k; i++) tr[i].SetLocalPositionAndRotation(pNow[i], qNow[i]);
            { var w = tr[Body].InverseTransformPoint(tr[LampHinge].position); clipArm = tr[LampHinge].parent; hookIn = new Vector3(n.lampRootLeftM < 0f ? Mathf.Abs(w.x) : -Mathf.Abs(w.x), w.y, w.z); hook = new GameObject("Lamp_Hook").transform; hook.SetParent(tr[Body], false); tr[LampHinge].SetParent(hook, false); Hook(); }
            { var iron = new List<(Transform, Renderer, Mesh)>(); for (int i = 0; i < k; i++) if (mesh[i] && i != LampHead && i != LampHinge && i != Lens && i != Spin && (cable == null || Array.IndexOf(cable, i) < 0)) iron.Add((tr[i], rend[i], mesh[i])); Swing = new CraneLamp(transform, tr[LampHinge], tr[LampHead], mesh[LampHead], iron) { Rule = squad.LampHead, lens = tr[Lens] }; squad.LampHead.HangM = (hookIn - RootIn).magnitude + (doc.parts[LampHead].p.Length >= 3 ? V(doc.parts[LampHead].p, 0).magnitude : 1.78f); Swing.Segments(NeckParts(struck), rend[LampHinge], cols[LampHinge]); }
            Transform By(string name) => tr[Must(name)]; coreLight.transform.SetParent(By("Emit_Core"), false); Vitals = new CraneVitals(this, s.Life, n, By("Emit_ArmDrive"), By("Emit_WalkDrive"), Vector3.zero, coreLight); { var wb = new Bounds(mesh[Body] ? mesh[Body].bounds.center : Vector3.up, mesh[Body] ? mesh[Body].bounds.size : Vector3.one); Vitals.Wounds = new CraneWounds(s.Life, n, tr[Body], wb, CraneVitals.Smoke(transform)); } legs.Stepped += _ => Vitals.Footfall();
        }
        // on the walk the lamp hangs from the end of its neck, a place fixed to the body: the clip's old hook on the right arm, carried over to the post's side. It hangs straight down and keeps the clip's swing, 20 degrees at most
        Transform hook, clipArm, post; Vector3 hookIn; Vector3 RootIn => new Vector3(-n.lampRootLeftM, n.lampRootUpM, n.lampRootAheadM);
        void Hook() { hook.SetPositionAndRotation(tr[Body].TransformPoint(hookIn), transform.rotation); tr[LampHinge].localPosition = Vector3.zero; tr[LampHinge].localRotation = Quaternion.RotateTowards(Quaternion.identity, Quaternion.Inverse(transform.rotation) * clipArm.rotation * qNow[LampHinge], 20f); if (post) post.localPosition = RootIn - Vector3.up * 0.7f; }
        // the stand-in neck: each segment a tapered steel tube with a collar at both ends, 1 m long, stretched to its length
        Transform[] NeckParts(Action<CranePart, float, Vector3> struck)
        {
            var ring = new[] { (0f, 0.15f), (0.1f, 0.17f), (0.16f, 0.1f), (0.8f, 0.085f), (0.86f, 0.13f), (1f, 0.12f) }; const int N = 8; var v = new List<Vector3>(); Vector3 At(int r, int a) { float w = a * Mathf.PI * 2f / N; return new Vector3(Mathf.Sin(w) * ring[r].Item2, ring[r].Item1, Mathf.Cos(w) * ring[r].Item2); } void Tri(Vector3 a, Vector3 b, Vector3 c) { v.Add(a); v.Add(b); v.Add(c); }
            for (int a = 0; a < N; a++) { for (int r = 0; r + 1 < ring.Length; r++) { Tri(At(r, a), At(r, a + 1), At(r + 1, a)); Tri(At(r, a + 1), At(r + 1, a + 1), At(r + 1, a)); } Tri(new Vector3(0f, 1f, 0f), At(ring.Length - 1, a), At(ring.Length - 1, a + 1)); Tri(Vector3.zero, At(0, a + 1), At(0, a)); }
            var m = new Mesh { name = "crane neck (stand-in)" }; m.SetVertices(v); var t = new int[v.Count]; for (int i = 0; i < t.Length; i++) t[i] = i; m.triangles = t; m.RecalculateNormals(); m.RecalculateBounds(); var all = new Transform[GE.Survival.Shepherd.LampHead.Joints];
            for (int i = 0; i < all.Length; i++) { var g = new GameObject("Lamp_Neck_" + (i + 1) + " (stand-in)") { layer = FightBits.Layer }; g.transform.SetParent(transform, false); g.AddComponent<MeshFilter>().sharedMesh = m; g.AddComponent<MeshRenderer>().sharedMaterial = MatOf("M_Crane_Frame"); var c = g.AddComponent<CapsuleCollider>(); c.radius = 0.13f; c.height = 1f; c.center = Vector3.up * 0.5f; var part = g.AddComponent<CranePart>(); part.Id = "shepherd_iron"; part.Struck = struck; all[i] = g.transform; } post = Instantiate(all[0].gameObject, tr[Body], false).transform; post.name = "Lamp_Neck_Post (stand-in)"; post.localScale = new Vector3(1f, 0.7f, 1f); post.localPosition = RootIn - Vector3.up * 0.7f; { var q = post.GetComponent<CranePart>(); q.Id = "shepherd_iron"; q.Struck = struck; } return all;
        }
        // where its neck stands and the iron it must keep clear of, as the model has them now: the staff with its weight, the two halves of the arm, the cowl, the body with the core, the shoulder's plate
        void NeckIron()
        {
            var h = squad.LampHead; Vector3 In(Vector3 w) => transform.InverseTransformPoint(w); h.Root = In(tr[Body].TransformPoint(RootIn)); h.Hook = In(hook.position); h.Port = In(PortAt); Vector3 arm = In(tr[Arm].position), elbow = In(tr[StaffPart].parent.position), top = In(tr[StaffPart].TransformPoint(staffTop)), foot = In(tr[StaffPart].TransformPoint(staffFoot)), hood = In(tr[Hood].TransformPoint(new Vector3(0f, 0.1606f, 0.0215f))) /* the middle of the head block with its cowl, as the neck was tuned to keep clear of it */, ahead = transform.InverseTransformDirection(tr[Hood].forward) * 0.35f;
            h.Iron[0] = new GE.Survival.Shepherd.LampHead.Rod(foot, top, 0.5f); h.Iron[1] = new GE.Survival.Shepherd.LampHead.Rod(elbow, In(tr[StaffPart].position), 0.25f); h.Iron[2] = new GE.Survival.Shepherd.LampHead.Rod(arm, Vector3.Lerp(arm, elbow, 0.85f), 0.35f); h.Iron[3] = new GE.Survival.Shepherd.LampHead.Rod(hood - ahead, hood + ahead, 0.5f); var body = tr[Body]; h.Iron[4] = new GE.Survival.Shepherd.LampHead.Rod(In(body.TransformPoint(new Vector3(0f, 0.5f, 0.5f))), In(body.TransformPoint(new Vector3(0f, 1.2f, 0.5f))), 0.95f);
            int p = Shoulder; if (p >= 0 && rend[p] && rend[p].enabled) { var b = mesh[p].bounds; var c = In(tr[p].TransformPoint(b.center)); h.Iron[5] = new GE.Survival.Shepherd.LampHead.Rod(c - Vector3.forward * 0.4f, c + Vector3.forward * 0.4f, 0.65f); } else h.Iron[5] = h.Iron[4];
        }
        Vector3 staffTop, staffFoot; int Shoulder = -1;
        static Light Lamp(Transform on, Color c, float m) { var l = new GameObject("lamp").AddComponent<Light>(); l.transform.SetParent(on, false); l.type = LightType.Point; l.color = c; l.range = m; l.intensity = 8f; l.shadows = LightShadows.None; return l; }
        // Art 2's flat colours (his numbers are linear light, Unity's are not); what glows has its dark colour here and its light from Glow()
        static Material MatOf(string m) => CraneBrain.Is(m) ? CraneBrain.MatOf(m) : m == "M_Brain_Wire" ? FightBits.Mat("brain wire", new Color(0.015f, 0.015f, 0.017f).gamma, 0.5f) : m == "M_Crane_Armour" ? FightBits.Mat("armour", new Color(0.62f, 0.595f, 0.52f).gamma, 0.25f) : m == "M_Crane_Frame" ? FightBits.Mat("frame", new Color(0.075f, 0.078f, 0.085f).gamma, 0.25f) : m == "M_Crane_Plate" ? FightBits.Mat("plate", new Color(0.36f, 0.38f, 0.41f), 0.35f, 0.5f) : m == "M_Crane_Module" ? FightBits.Mat("module", new Color(0.5f, 0.3f, 0.16f), 0.4f, 0.6f) : m == "M_Crane_Core" ? FightBits.Mat("core", new Color(0.5f, 0.18f, 0.06f), 0.5f) : m == "M_Crane_Frost" ? FightBits.Mat("frost", new Color(0.55f, 0.58f, 0.62f), 0.3f) : m == "M_Crane_Glow" ? FightBits.Mat("glow", new Color(0.12f, 0.05f, 0.03f), 0.3f) : m == "M_Crane_Fire" ? FightBits.Mat("fire", new Color(0.6f, 0.25f, 0.08f)) : m == "M_Crane_ChargeGlow" ? FightBits.Mat("charge glow", new Color(0.12f, 0.05f, 0.03f), 0.25f) : FightBits.Mat("other", new Color(0.13f, 0.13f, 0.145f), 0.3f, 0.5f);

        void Sample(float f, Vector3[] p, Quaternion[] q, int from = 0, int to = int.MaxValue)
        {
            f = Mathf.Clamp(f - doc.first, 0f, doc.frames - 1); int a = Mathf.FloorToInt(f), b = Mathf.Min(a + 1, doc.frames - 1); float u = f - a; to = Mathf.Min(to, doc.parts.Length - 1);
            for (int i = from; i <= to; i++) { var d = doc.parts[i]; p[i] = d.p.Length == 3 ? V(d.p, 0) : Vector3.Lerp(V(d.p, a), V(d.p, b), u); q[i] = d.r.Length == 4 ? Q(d.r, 0) : Quaternion.Slerp(Q(d.r, a), Q(d.r, b), u); }
        }
        static Vector3 V(float[] x, int i) => new Vector3(x[i * 3], x[i * 3 + 1], x[i * 3 + 2]); static Quaternion Q(float[] x, int i) => new Quaternion(x[i * 4], x[i * 4 + 1], x[i * 4 + 2], x[i * 4 + 3]);

        /// <summary>After the rules' step: where it stands, its pose, what glows</summary>
        public void Pose(float dt)
        {
            clock += dt; if (squad.State == ShepherdState.Dead) { if (endSet) { endSet = false; DragEnded?.Invoke(); } if (squad.BurstLeft <= 0f) TipOver(dt); else { float u = 1f - squad.BurstLeft / Mathf.Max(0.05f, n.deathBurstS); transform.rotation = Quaternion.AngleAxis((1f + 2.5f * u) * (Mathf.PerlinNoise(clock * 14f, 0.1f) - 0.5f) * 2f, tipAxis) * Quaternion.Euler(0f, yaw, 0f); } /* it shakes until its core bursts */ foreach (int i in new[] { LampHinge, LampHead }) tr[i].SetLocalPositionAndRotation(pNow[i], qNow[i]); Swing.Pose(squad, n); Glow(dt); return; }
            var was = transform.position; transform.position = new Vector3(squad.At.x, legs.RootY, squad.At.z); float moved = Flat.Dist(was, squad.At); if (moved < 2f) walked += moved;
            // its staff stands in the ground: the body keeps its heading and only the hood looks round
            yaw = Mathf.MoveTowardsAngle(yaw, Flat.Yaw(squad.Face), (squad.HoodOnly || squad.State == ShepherdState.Charges || squad.State == ShepherdState.Pulls || squad.State == ShepherdState.Plants && squad.PlantT >= n.WindS ? 0f : squad.State == ShepherdState.Stands ? n.plantedTurnDegS : squad.Search.On ? Mathf.Min(n.searchTurnDegS, n.TurnS) : n.TurnS) * dt); transform.rotation = Quaternion.Euler(0f, yaw, 0f); squad.BodyFace = transform.forward;
            bool arm = squad.Life.Works("blows") > 0, leg = squad.Life.Works("walk") > 0, walks = squad.State == ShepherdState.Walks; if (walks && !walked0) walked = CraneLegs.FirstPhase * StrideM; walked0 = walks; /* it sets out with the right foot, as it stands */ float stride = Mathf.Repeat(walked / StrideM, 1f);
            bool other = clips.Step(squad, n, dt, stride, leg); winds = clips.Winds; hauls = clips.Hauls; if (arm != armWas) { armWas = arm; other = true; } if (other && posed) { Array.Copy(pNow, pWas, pNow.Length); Array.Copy(qNow, qWas, qNow.Length); blend = 0f; } posed = true;
            Sample(clips.Frame, pNow, qNow); if (!arm) Sample(clips.ArmDead, pNow, qNow, Arm, ArmEnd); // the arm hangs, whatever the legs do
            blend = Mathf.Min(1f, blend + dt / 0.3f); float k = blend * blend * (3f - 2f * blend);
            if (blend < 1f) for (int i = 0; i < tr.Length; i++) { pNow[i] = Vector3.Lerp(pWas[i], pNow[i], k); qNow[i] = Quaternion.Slerp(qWas[i], qNow[i], k); }
            for (int i = 1; i < tr.Length; i++) tr[i].SetLocalPositionAndRotation(pNow[i], qNow[i]);
            float hz(int k) => (pNow[Hips] + qNow[Hips] * (pNow[k] + qNow[k] * (pNow[k + 1] + qNow[k + 1] * pNow[k + 2]))).z; bool still = clips.Now == CraneClips.Kind.Idle; // where the clip has the feet; standing about it has both on the ground
            legs.StepS = n.Slowed(0.5f); legs.Step(dt, squad.At, yaw, walks ? stride : -1f, still ? doc.homeL : hz(LegL), still ? doc.homeR : hz(LegR)); legs.Pose(transform, tr, Hips, LegL, LegR, yaw);
            if (Lean.sqrMagnitude > 0.01f) tr[Body].Rotate(Lean, Space.World); hurt = Mathf.MoveTowards(hurt, squad.Hurt / 3f, dt * 0.5f); if (hurt > 0f && walks) tr[Body].Rotate(transform.forward, n.hurtLimpDeg * hurt * Mathf.Max(0f, Mathf.Sin(walked / StrideM * 2f * Mathf.PI)), Space.World); /* it limps: at each stride it drops to one side */ Staff(dt, arm);
            float look = Mathf.Clamp(Mathf.DeltaAngle(yaw, Flat.Yaw(squad.Face)), -100f, 100f); var neck = tr[Body].TransformPoint(new Vector3(0f, 1.3f, 0.9f)); // the cowl and the head under it look round together
            if (Mathf.Abs(look) > 0.5f) { tr[Hood].RotateAround(neck, Vector3.up, look); tr[Head].RotateAround(neck, Vector3.up, look); }
            if (hurt > 0f) { var ax = tr[Hood].right; tr[Hood].RotateAround(neck, ax, n.hurtHoodDeg * hurt); tr[Head].RotateAround(neck, ax, n.hurtHoodDeg * hurt); } // its head hangs
            Cable(); Hook(); NeckIron(); Swing.Pose(squad, n);
            Glow(dt);
        }
        /// <summary>What rounds do to its lamp</summary>
        public CraneLamp Swing { get; private set; } float hurt; bool walked0, armWas = true, posed;
        // the hoist cable: from the winch at its shoulder to the staff's head and down to the weight. Strung here each frame, for the staff follows the land; how far it bows out when slack comes from the clip
        void Cable()
        {
            if (cable == null) return; Vector3 At(int i, int k) => tr[i].TransformPoint(new Vector3(doc.cable[k], doc.cable[k + 1], doc.cable[k + 2])); Vector3 a = At(Body, 0), h = At(StaffPart, 3), w = At(Weight, 6), m = (h + w) * 0.5f + transform.rotation * (V(doc.slack, Mathf.Clamp(Mathf.RoundToInt(clips.Frame) - doc.first, 0, doc.frames - 1)) * blend);
            void Bar(int i, Vector3 from, Vector3 to) { var d = to - from; float l = d.magnitude; if (l < 1e-3f) return; tr[i].SetPositionAndRotation(from, Quaternion.LookRotation(d)); tr[i].localScale = new Vector3(1f, 1f, l); } Bar(cable[0], a, h); Bar(cable[1], h, m); Bar(cable[2], m, w);
        }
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
            var s = tr[StaffPart]; var st = squad.State; bool planted = clips.Planted, lies = !arm || st != ShepherdState.Pulls && st != ShepherdState.Charges && st != ShepherdState.Stands && st != ShepherdState.Plants && squad.Life.Works("walk") > 0;
            staffY = Mathf.MoveTowards(staffY, arm && planted ? Mathf.Clamp(StaffFoot.y - transform.position.y, -1.6f, 1.2f) : 0f, dt * 4f); if (Mathf.Abs(staffY) > 1e-3f) s.position += Vector3.up * staffY;
            dragW = Mathf.MoveTowards(dragW, lies ? 1f : 0f, dt * 3f); if (dragW <= 0f) { drag.Off(); endSet = false; return; }
            var hand = s.position; var to = s.TransformPoint(endLocal) - hand; float len = to.magnitude; var flat = new Vector3(to.x, 0f, to.z); float m = flat.magnitude; if (m < 0.3f) return; flat /= m; float now = -to.y / m;
            float tan = drag.Step(dt, (x, y) => { var p = hand + flat * x; p.y = Mathf.Max(y + 1.3f, hand.y - x * drag.Tan + 0.8f); float g = under(p, 0f); p.y = g; return Sink != null ? g - Sink(p) : g; }, hand.y, len, ThickM, now); tan = Mathf.Lerp(now, tan, dragW);
            s.rotation = Quaternion.FromToRotation(to, flat - Vector3.up * tan) * s.rotation; StaffEnd = s.TransformPoint(endLocal); { var p = StaffEnd; p.y += 0.3f; float g = under(p, 1.3f); p.y = g; EndOver = StaffEnd.y - ThickM - g + (Sink != null ? Sink(p) : 0f); } OnEdge = !drag.AtEnd || drag.Falls;
            if (dragW < 1f) { if (endSet) DragEnded?.Invoke(); endSet = false; return; } var at = drag.AtEnd ? StaffEnd : hand + flat * drag.TouchM + Vector3.down * (drag.TouchM * tan); var v = endSet ? at - endAt : Vector3.zero; if (drag.AtEnd != dragLog) v = Vector3.zero; endSet = true; endAt = at; dragLog = drag.AtEnd; v.y = 0f;
            if (drag.Landed > 0f) StaffFell?.Invoke(at, drag.Landed); if (!drag.Falls && dt > 0f) Dragged?.Invoke(at, v.sqrMagnitude > 1e-8f ? v.normalized : -flat, v.magnitude / dt, drag.AtEnd);
        }

        /// <summary>How far it has gone over, degrees; it lies</summary>
        public float Tip => tip; public bool Lies => down;
        void TipOver(float dt)
        {
            if (down) return; tipMs += tipAcc * dt; tip = Mathf.Min(82f, tip + tipMs * dt); transform.rotation = Quaternion.AngleAxis(tip, tipAxis) * Quaternion.Euler(0f, yaw, 0f); if (tip >= 82f) { down = true; Fell?.Invoke(CoreAt); }
        }
        /// <summary>It is dead: it falls away from there</summary>
        void OnDestroy() => DragEnded?.Invoke();
        public void Die(Vector3 from, bool byCore) { tipAcc = byCore ? 75f : 26f; var away = Flat.Dir(from, transform.position); tipAxis = Vector3.Cross(Vector3.up, away); tipMs = byCore ? 30f : 1f; } float tipAcc = 75f; // thrown over by the blast, or it gives way slowly

        readonly List<Material> mats = new List<Material>();
        Color Ember(Vital v) => v == Vital.Dead ? Color.black : new Color(2.4f, 0.8f, 0.2f) * (v == Vital.Damaged ? 0.3f + 1.2f * Mathf.PerlinNoise(clock * 11f, 0.7f) : 0.7f);
        void Glow(float dt)
        {
            if (glassBox) { glassBox.enabled = off.Contains("shepherd_hood"); if (glassBox.transform.localPosition != portAt) { glassBox.transform.localPosition = portAt; glassBox.transform.localRotation = Quaternion.Euler(n.headWeakDownDeg, n.headWeakTurnDeg, 0f); } } // while the cowl is on, a round meets the cowl
            Brain?.Step(dt, squad.Life.Dead, !off.Contains("shepherd_hood"), n.cowlGlow, n.brainGlow); bool spins = n.chargeLook > 0.5f; if (Spin >= 0) rend[Spin].enabled = spins; if (Glows >= 0) rend[Glows].enabled = !spins; float glows = squad.State == ShepherdState.Dead || doc.glow == null ? 0f : doc.glow[Mathf.Clamp(Mathf.RoundToInt(clips.Frame) - doc.first, 0, doc.frames - 1)];
            bool open = false; foreach (var s in new[] { "shepherd_front", "shepherd_back", "shepherd_left", "shepherd_right" }) open |= off.Contains(s); bool dead = squad.Life.Dead;
            Vitals.UntilBurst = squad.BurstLeft; Vitals.BurstS = n.deathBurstS; Vitals.Step(dt, winds && !dead, hauls && !dead, open); bool lamp = !dead && !squad.Life.Lost("shepherd_lamp"); fireLight.enabled = lamp;
            for (int i = 0; i < tr.Length; i++)
            {
                if (!rend[i] || !rend[i].enabled || CraneBrain.Is(doc.parts[i].mat)) continue; flash[i] = Mathf.Max(0f, flash[i] - dt * 5f); var hit = Color.white * flash[i] * 1.5f; var part = doc.parts[i]; float worn = 1f;
                if (ids[i].Length > 0 && ids[i] != "shepherd_iron") { var p = squad.Life.Kind[ids[i]]; if (p.Health > 0f) { float left = squad.Life.Left(ids[i]) / p.Health; worn = squad.Life.Lost(ids[i]) ? 0.25f : left < 0.5f ? 0.6f : 1f; } }
                rend[i].GetSharedMaterials(mats); for (int u = 0; u < mats.Count; u++)
                {
                    var d = mats.Count > 1 ? part.mats[u] : part.mat; var e = hit; if (d == "M_Crane_ChargeGlow") e += new Color(4.5f, 1.35f, 0.25f) * glows; else if (d == "M_Crane_Core") e += new Color(4.5f, 0.35f, 0.12f) * (0.15f + 1.4f * Vitals.Beat); else if (d == "M_Crane_Fire") e += !lamp ? Color.black : new Color(3f, 2.8f, 1.7f);
                    else if (d == "M_Crane_Glow") e += i == ArmDrive ? Ember(Vitals.Arm) : i == WalkDrive ? Ember(Vitals.Walk) : Vitals.Core == Vital.Dead && Vitals.UntilBurst <= 0f ? Color.black : new Color(2.5f, 0.25f, 0.1f) * (0.1f + 0.9f * Vitals.Beat); // each seam dies with what burns behind it
                    mpb.SetColor("_BaseColor", (d == "M_Crane_Armour" ? Armour(mats[u]) : mats[u].GetColor("_BaseColor")) * worn); mpb.SetColor("_EmissionColor", e); rend[i].SetPropertyBlock(mpb, u);
                }
            }
        }
        // THE WEAK PLACE ON ITS HEAD (the director 2 Jan): a ball in the glass canister with its brain, shepherd.head_weak_m across. Its place and the way it looks: rows shepherd.head_weak_*, in the head's own axes
        Vector3 portAt => new Vector3(n.headWeakRightM, n.headWeakUpM, n.headWeakAheadM); Vector3 portLooks => Quaternion.Euler(n.headWeakDownDeg, n.headWeakTurnDeg, 0f) * Vector3.forward;
        public Vector3 PortAt => tr[Head].TransformPoint(portAt); public Vector3 PortLooks => tr[Head].TransformDirection(portLooks).normalized; public bool PortOpen => off.Contains("shepherd_hood") && n.headWeakM > 0f;
        /// <summary>A round from there met the canister here: does its line go on through the weak place?</summary>
        public bool IntoPort(Vector3 from, Vector3 point) => PortOpen && HeadPort.Meets(from, point, PortAt, n.headWeakM);
        public CraneBrain Brain { get; private set; } Collider glassBox;
        // the short cowl's hit shape (Art's note, v16): a box, for its own mesh is open behind and has a window; in the plate's own axes
        static readonly Vector3 CowlAt = new Vector3(0f, -0.0905f, 0.4008f), CowlSize = new Vector3(0.42f, 0.383f, 0.41f); const float CowlDeg = 39.73f; /// <summary>m from this place to the cowl's box, 0 = inside</summary>
        public float ToCowl(Vector3 w) { var p = Quaternion.Inverse(tr[Hood].rotation * Quaternion.Euler(CowlDeg, 0f, 0f)) * (w - tr[Hood].TransformPoint(CowlAt)); return new Vector3(Mathf.Max(0f, Mathf.Abs(p.x) - CowlSize.x * 0.5f), Mathf.Max(0f, Mathf.Abs(p.y) - CowlSize.y * 0.5f), Mathf.Max(0f, Mathf.Abs(p.z) - CowlSize.z * 0.5f)).magnitude; }
        void Canister(Action<CranePart, float, Vector3> struck)
        {
            var seen = new List<Renderer>(); for (int i = 0; i < tr.Length; i++) if (rend[i] && CraneBrain.Is(doc.parts[i].mat)) seen.Add(rend[i]); Brain = new CraneBrain(seen.ToArray(), tr[Head], new Vector3(0f, 1.2904f, 2.1286f));
            CranePart On(GameObject g) { var q = g.AddComponent<CranePart>(); q.Id = "shepherd_head"; q.Struck = struck; q.Canister = true; return q; }
            int cradle = Find("Brain_Cradle"), glass = Find("Brain_Glass"); if (cradle >= 0) { var c = tr[cradle].gameObject.AddComponent<MeshCollider>(); c.sharedMesh = mesh[cradle]; cols[cradle] = c; On(tr[cradle].gameObject); } // its bars as they are: between them lies the glass
            if (glass >= 0) { var g = new GameObject("Brain_Glass_Hit") { layer = FightBits.Layer }; g.transform.SetParent(tr[Head], false); var c = g.AddComponent<MeshCollider>(); c.sharedMesh = mesh[glass]; c.convex = true; glassBox = cols[glass] = c; On(g); } // it goes with the rows, so the place can be moved
        }
        Color Armour(Material m) => (m.GetColor("_BaseColor").linear * n.armourBright).gamma;
        public void Flash(string id) { if (id != null && at.TryGetValue(id, out int i)) flash[i] = 1f; }
        public Vector3 PlaceOf(string id) => at.TryGetValue(id, out int i) ? rend[i].bounds.center : CoreAt;
        /// <summary>The core is destroyed: nothing of it is left in the cage</summary>
        public void CoreGone() { rend[Core].enabled = false; cols[Core].enabled = false; }
        /// <summary>A plate comes off and falls. A module stays, dark and dead: no smoke, no sparks</summary>
        public void Broke(string id, Vector3 from)
        {
            if (!at.TryGetValue(id, out int i) || !off.Add(id)) return; var p = squad.Life.Kind[id]; if (p.Kind != EnemyPart.Plate) return;
            var away = rend[i].bounds.center - tr[Body].TransformPoint(boxMiddle); away.y = 0f; away = away.sqrMagnitude > 0.01f ? away.normalized : Flat.Dir(transform.position, from); var loose = FightBits.Loose("plate " + id, mesh[i], rend[i].sharedMaterial, tr[i], away * 3.5f + Vector3.up * 2f, 80f, 120f); var lr = loose.GetComponent<MeshRenderer>(); lr.sharedMaterials = rend[i].sharedMaterials; for (int u = 0; u < lr.sharedMaterials.Length; u++) { var mb = new MaterialPropertyBlock(); mb.SetColor("_BaseColor", Armour(lr.sharedMaterials[u])); lr.SetPropertyBlock(mb, u); } var fell = loose.GetComponent<Collider>(); foreach (var c in cols) if (c) Physics.IgnoreCollision(fell, c); /* it falls clear: caught on the hip and the staff it would hang there and take the rounds */ rend[i].enabled = false; cols[i].enabled = false;
        }
        /// <summary>The side a line comes in by, in the body's own axes: the opening turns with the machine</summary>
        public string SideOf(Vector3 from, Vector3 to) { var b = tr[Body]; return HitSide.Of(b.InverseTransformPoint(from), b.InverseTransformDirection((to - from).normalized), boxMiddle, boxHalf); }
    }
}
