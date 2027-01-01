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
        [Serializable] sealed class Part { public string name, mat; public int parent; public float[] v, p, r; public int[] t; }
        static Doc doc; [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { doc = null; }
        const int Body = 2, Cage = 3, Core = 4, ArmDrive = 5, Hood = 6, ArmFirst = 13, ArmLast = 18, WalkDrive = 20; const float StrideM = 58f / 24f * 0.75f;
        /// <summary>The box round the core in the Body's axes (the four plates' faces)</summary>
        static readonly Vector3 boxMiddle = new Vector3(0f, 0.68f, 0.52f), boxHalf = new Vector3(0.5f, 0.74f, 0.7f);
        static string IdOf(string n)
        {
            switch (n)
            {
                case "Core": return "shepherd_core"; case "Cage": return "shepherd_body"; case "Module_ArmDrive": return "shepherd_arm_drive"; case "Module_WalkDrive": return "shepherd_walk_drive"; case "Plate_1_Hood": return "shepherd_hood";
                case "Plate_2_BodyFront": return "shepherd_front"; case "Plate_3_BodyBack": return "shepherd_back"; case "Plate_4_FlankRight": return "shepherd_right"; case "Plate_5_FlankLeft": return "shepherd_left"; case "Plate_6_ShoulderGuard": return "shepherd_shoulder"; case "Plate_7_HipGuardLeft": return "shepherd_hip";
                case "Rags": case "Censer_Fire": return ""; default: return "shepherd_iron";
            }
        }

        Transform[] tr; Renderer[] rend; Collider[] cols; Mesh[] mesh; string[] ids; readonly Dictionary<string, int> at = new Dictionary<string, int>();
        Vector3[] pNow, pWas; Quaternion[] qNow, qWas; float blend = 1f, walked, clock, yaw, tip, tipMs, still; int clip = -1, foot; bool down; Vector3 tipAxis; float[] flash; Light coreLight, fireLight; MaterialPropertyBlock mpb;
        PatrolSquad squad; ShepherdNumbers n; readonly HashSet<string> off = new HashSet<string>();
        public event Action<Vector3> Stepped, Fell; public Transform Torso => tr[Body]; public Vector3 CoreAt => tr[Core].position; public Vector3 WeightAt => tr[ArmLast].position; public float Yaw => yaw;
        public Vector3 StaffFoot { get { var w = tr[ArmLast].position; return new Vector3(w.x, transform.position.y, w.z); } }

        public static CraneBody Make(Transform parent, PatrolSquad squad, ShepherdNumbers n, Action<CranePart, float, Vector3> struck)
        {
            if (doc == null) { var t = Resources.Load<TextAsset>("Shepherd/crane"); if (!t) { Debug.LogError("SHEPHERD no Resources/Shepherd/crane.json"); return null; } doc = JsonUtility.FromJson<Doc>(t.text); }
            var go = new GameObject("Shepherd") { layer = FightBits.Layer }; go.transform.SetParent(parent, false); var b = go.AddComponent<CraneBody>(); b.Build(squad, n, struck); return b;
        }
        void Build(PatrolSquad s, ShepherdNumbers numbers, Action<CranePart, float, Vector3> struck)
        {
            squad = s; n = numbers; int k = doc.parts.Length; tr = new Transform[k]; rend = new Renderer[k]; cols = new Collider[k]; mesh = new Mesh[k]; ids = new string[k]; flash = new float[k]; pNow = new Vector3[k]; pWas = new Vector3[k]; qNow = new Quaternion[k]; qWas = new Quaternion[k]; mpb = new MaterialPropertyBlock();
            var rb = gameObject.AddComponent<Rigidbody>(); rb.isKinematic = true; yaw = Flat.Yaw(s.Face); transform.SetPositionAndRotation(s.At, Quaternion.Euler(0f, yaw, 0f));
            for (int i = 0; i < k; i++)
            {
                var d = doc.parts[i]; var g = new GameObject(d.name) { layer = FightBits.Layer }; tr[i] = g.transform; tr[i].SetParent(d.parent < 0 ? transform : tr[d.parent], false); ids[i] = IdOf(d.name); if (ids[i].Length > 0 && ids[i] != "shepherd_iron") at[ids[i]] = i; if (d.v.Length == 0) continue;
                var v = new Vector3[d.t.Length]; var t = new int[v.Length]; for (int q = 0; q < v.Length; q++) { int a = d.t[q] * 3; v[q] = new Vector3(d.v[a], d.v[a + 1], d.v[a + 2]); t[q] = q; } // each face its own corners: hard edges
                var m = mesh[i] = new Mesh { name = "crane " + d.name }; m.vertices = v; m.triangles = t; m.RecalculateNormals(); m.RecalculateBounds(); g.AddComponent<MeshFilter>().sharedMesh = m; rend[i] = g.AddComponent<MeshRenderer>(); rend[i].sharedMaterial = MatOf(d.mat);
                if (ids[i].Length == 0) continue; var c = g.AddComponent<MeshCollider>(); c.sharedMesh = m; if (i != Cage) c.convex = true; cols[i] = c; var part = g.AddComponent<CranePart>(); part.Id = ids[i]; part.Struck = struck;
            }
            coreLight = Lamp(tr[Core], new Color(1f, 0.45f, 0.15f), 7f); coreLight.enabled = false; fireLight = Lamp(tr[15], new Color(1f, 0.6f, 0.25f), 9f); fireLight.intensity = 6f;
            Sample(0f, pNow, qNow); for (int i = 0; i < k; i++) tr[i].SetLocalPositionAndRotation(pNow[i], qNow[i]);
        }
        static Light Lamp(Transform on, Color c, float m) { var l = new GameObject("lamp").AddComponent<Light>(); l.transform.SetParent(on, false); l.type = LightType.Point; l.color = c; l.range = m; l.intensity = 8f; l.shadows = LightShadows.None; return l; }
        static Material MatOf(string m) => m == "M_Crane_Plate" ? FightBits.Mat("plate", new Color(0.36f, 0.38f, 0.41f), 0.35f, 0.5f) : m == "M_Crane_Module" ? FightBits.Mat("module", new Color(0.5f, 0.3f, 0.16f), 0.4f, 0.6f) : m == "M_Crane_Core" ? FightBits.Mat("core", new Color(0.5f, 0.18f, 0.06f), 0.5f) : m == "M_Crane_Fire" ? FightBits.Mat("fire", new Color(0.6f, 0.25f, 0.08f)) : FightBits.Mat("frame", new Color(0.13f, 0.13f, 0.145f), 0.3f, 0.5f);

        void Sample(float f, Vector3[] p, Quaternion[] q, int from = 0, int to = int.MaxValue)
        {
            f = Mathf.Clamp(f, 0f, doc.frames - 1); int a = Mathf.FloorToInt(f), b = Mathf.Min(a + 1, doc.frames - 1); float u = f - a; to = Mathf.Min(to, doc.parts.Length - 1);
            for (int i = from; i <= to; i++) { var d = doc.parts[i]; p[i] = d.p.Length == 3 ? V(d.p, 0) : Vector3.Lerp(V(d.p, a), V(d.p, b), u); q[i] = d.r.Length == 4 ? Q(d.r, 0) : Quaternion.Slerp(Q(d.r, a), Q(d.r, b), u); }
        }
        static Vector3 V(float[] x, int i) => new Vector3(x[i * 3], x[i * 3 + 1], x[i * 3 + 2]); static Quaternion Q(float[] x, int i) => new Quaternion(x[i * 4], x[i * 4 + 1], x[i * 4 + 2], x[i * 4 + 3]);

        /// <summary>After the rules' step: where it stands, its pose, what glows</summary>
        public void Pose(float dt)
        {
            clock += dt; if (squad.State == ShepherdState.Dead) { TipOver(dt); Glow(dt); return; }
            var was = transform.position; transform.position = squad.At; float moved = Flat.Dist(was, squad.At); if (moved < 2f) walked += moved;
            // its staff stands in the ground: the body keeps its heading and only the hood looks round
            yaw = Mathf.MoveTowardsAngle(yaw, Flat.Yaw(squad.Face), (squad.State == ShepherdState.Stands ? n.plantedTurnDegS : n.turnDegS) * dt); transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            bool arm = squad.Life.Works("blows") > 0, leg = squad.Life.Works("walk") > 0; int c; float f;
            switch (squad.State)
            {
                case ShepherdState.Plants: if (squad.PlantT < n.windupS) { c = 2; f = 61f + 36f * squad.PlantT / Mathf.Max(0.05f, n.windupS); } else { c = 3; f = 98f + 29f * Mathf.Clamp01((squad.PlantT - n.windupS) / Mathf.Max(0.05f, n.swingPlantS)); } break;
                case ShepherdState.Stands: { float e = squad.WakeEvery; c = 4; f = e > 0f ? 154f + 48f * Mathf.Repeat((squad.BeatT - squad.WinchS) / e, 1f) : 154f; break; } // frame 154 and 202: the weight strikes
                case ShepherdState.Walks: c = 1; f = 2f + 58f * Mathf.Repeat(walked / StrideM, 1f); Feet(f); break;
                default: if (leg) { c = 0; f = 0f; } else { c = 5; f = 228f; } break;
            }
            if (!arm) c += 10; if (c != clip && clip >= 0 && !(clip == 2 && c == 3)) { Array.Copy(pNow, pWas, pNow.Length); Array.Copy(qNow, qWas, qNow.Length); blend = 0f; } clip = c;
            Sample(f, pNow, qNow); if (!arm) Sample(203f + Mathf.Repeat(clock * doc.fps, 24f), pNow, qNow, ArmFirst, ArmLast); // the arm hangs, whatever the legs do
            blend = Mathf.Min(1f, blend + dt / 0.3f); float k = blend * blend * (3f - 2f * blend);
            if (blend < 1f) for (int i = 0; i < tr.Length; i++) { pNow[i] = Vector3.Lerp(pWas[i], pNow[i], k); qNow[i] = Quaternion.Slerp(qWas[i], qNow[i], k); }
            for (int i = 1; i < tr.Length; i++) tr[i].SetLocalPositionAndRotation(pNow[i], qNow[i]);
            float look = Mathf.Clamp(Mathf.DeltaAngle(yaw, Flat.Yaw(squad.Face)), -100f, 100f); if (Mathf.Abs(look) > 0.5f) tr[Hood].RotateAround(tr[Body].TransformPoint(new Vector3(0f, 1.3f, 0.9f)), Vector3.up, look);
            Glow(dt);
        }
        void Feet(float f) { int now = f < 12f || f >= 41f ? 0 : 1; if (now == foot) return; foot = now; Stepped?.Invoke(tr[now == 1 ? 24 : 27].position); }

        void TipOver(float dt)
        {
            if (down) return; tipMs += 75f * dt; tip = Mathf.Min(82f, tip + tipMs * dt); transform.rotation = Quaternion.AngleAxis(tip, tipAxis) * Quaternion.Euler(0f, yaw, 0f); if (tip >= 82f) { down = true; Fell?.Invoke(CoreAt); }
        }
        /// <summary>It is dead: it falls away from there</summary>
        public void Die(Vector3 from) { var away = Flat.Dir(from, transform.position); tipAxis = Vector3.Cross(Vector3.up, away); tipMs = 8f; }

        void Glow(float dt)
        {
            bool open = false; foreach (var s in new[] { "shepherd_front", "shepherd_back", "shepherd_left", "shepherd_right" }) open |= off.Contains(s); bool dead = squad.Life.Dead;
            coreLight.enabled = open && !dead; coreLight.intensity = 9f + 4f * Mathf.Sin(clock * 5f); fireLight.enabled = !dead;
            for (int i = 0; i < tr.Length; i++)
            {
                if (!rend[i] || !rend[i].enabled) continue; flash[i] = Mathf.Max(0f, flash[i] - dt * 5f); var e = Color.white * flash[i] * 1.5f; var d = doc.parts[i].mat; var c = rend[i].sharedMaterial.GetColor("_BaseColor");
                if (i == Core && !dead) e += new Color(3.2f, 0.9f, 0.2f) * (open ? 1.6f + 0.5f * Mathf.Sin(clock * 5f) : 0.5f); else if (d == "M_Crane_Fire" && !dead) e += new Color(3f, 1.2f, 0.3f) * (0.8f + 0.2f * Mathf.Sin(clock * 13f));
                if (ids[i].Length > 0 && ids[i] != "shepherd_iron") { var p = squad.Life.Kind[ids[i]]; if (p.Health > 0f) { float left = squad.Life.Left(ids[i]) / p.Health; c *= squad.Life.Lost(ids[i]) ? 0.25f : left < 0.5f ? 0.6f : 1f; if (squad.Life.Lost(ids[i])) e += new Color(1f, 0.25f, 0.05f) * 0.25f; } }
                mpb.SetColor("_BaseColor", c); mpb.SetColor("_EmissionColor", e); rend[i].SetPropertyBlock(mpb);
            }
            if (dt > 0f && !dead) foreach (var m in new[] { "shepherd_arm_drive", "shepherd_walk_drive" }) if (squad.Life.Lost(m) && UnityEngine.Random.value < dt * 6f) { FightBits.Burst(FightBits.Puff.Spark, tr[at[m]].position, Vector3.up, 6, 3f, 0.035f); if (UnityEngine.Random.value < 0.3f) Sfx.Play("bullet_hit_metal", tr[at[m]].position, 0.25f, 1.7f); }
        }
        public void Flash(string id) { if (id != null && at.TryGetValue(id, out int i)) flash[i] = 1f; }
        public Vector3 PlaceOf(string id) => at.TryGetValue(id, out int i) ? rend[i].bounds.center : CoreAt;
        /// <summary>A plate comes off and falls. A module stays, dark and sparking</summary>
        public void Broke(string id, Vector3 from)
        {
            if (!at.TryGetValue(id, out int i) || !off.Add(id)) return; var p = squad.Life.Kind[id]; if (p.Kind != EnemyPart.Plate) return;
            var away = rend[i].bounds.center - tr[Body].TransformPoint(boxMiddle); away.y = 0f; away = away.sqrMagnitude > 0.01f ? away.normalized : Flat.Dir(transform.position, from); FightBits.Loose("plate " + id, mesh[i], rend[i].sharedMaterial, tr[i], away * 3.5f + Vector3.up * 2f, 80f, 120f); rend[i].enabled = false; cols[i].enabled = false;
        }
        /// <summary>The side a line comes in by, in the body's own axes: the opening turns with the machine</summary>
        public string SideOf(Vector3 from, Vector3 to) { var b = tr[Body]; return HitSide.Of(b.InverseTransformPoint(from), b.InverseTransformDirection((to - from).normalized), boxMiddle, boxHalf); }
    }
}
