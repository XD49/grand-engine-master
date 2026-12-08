using System;
using System.Collections.Generic;
using UnityEngine;

namespace GrandEngine.Raider4Bench
{
    // RAID-1: the four-legged raider moved by rules only (a port of tools/art/raider4_gallop_test.py). Rigid parts, no animation,
    // no skinning. Drive it with Speed (m/s, forward) and Turn (deg/s, + = right); call Step(dt). Every number is a raider4_* knob.
    // Work space: "frame" = the body's Unity frame (y up, +z forward); rest points are kept in it, captured once from the model.
    public class Raider4Rig : MonoBehaviour
    {
        public static Func<Vector3, float> GroundY = p => 0f; // one place for the ground height (y = 0 on the bench)
        static float K(string k, float d) => Knobs.Get("raider4_" + k, d);

        public class Leg
        {
            public string tag; public Transform u, l; public Leg[] adj;
            public Vector3 hip, knee0, tip0;       // rest, frame space
            public Quaternion uRest, lRest;        // rest rotations, frame space
            public float L1, L2, footY;           // footY: the tip's rest height above the ground
            public Vector3 pos;                    // the foot, world
            public bool inAir; public float st, sdur, slift, slead; public Vector3 sa;
            public float Reach => L1 + L2;
        }

        public Transform body, head;
        public readonly Leg[] legs = new Leg[4];
        public Leg FL => legs[0]; public Leg FR => legs[1]; public Leg BL => legs[2]; public Leg BR => legs[3];
        public float Speed, Turn;                  // inputs
        public Vector3 Pos; public float Yaw;      // ground point under the body, heading (deg)
        public Transform Target;                   // the head tracks it; the stab goes at it
        public float MaxStretch, GallopMix, HeadYaw;
        public int Steps;
        public bool Gallop, Dead;
        public Vector3 Vel;
        public event Action<Vector3> OnStabHit;    // where the tip struck: the real enemy calls Sides.Hit here
        Quaternion bodyRest, headRest; float baseY, bob, pitch, roll, prevV, gph, rear, rearBack;
        float stabT = -1f; Leg stabLeg; Vector3 stabAt; bool stabHit;

        public bool Stabbing => stabT >= 0f;
        public Vector3 StabTip => stabLeg != null ? TipWorld(stabLeg) : TipWorld(FL);
        public Vector3 TipWorld(Leg L) => L.l.TransformPoint(TipLocal(L.l));
        public int AirCount { get { int n = 0; foreach (var L in legs) if (L.inAir) n++; return n; } }

        // the model's root is Body (Unity names it after the file); a lower leg's ground point is its "tip" property, X mirrored by the import
        static Vector3 TipLocal(Transform lower)
        {
            var t = lower.GetComponent<Raider4Tip>();
            if (t && t.found) return new Vector3(-t.raw.x, t.raw.y, t.raw.z);
            var mf = lower.GetComponent<MeshFilter>(); var b = mf && mf.sharedMesh ? mf.sharedMesh.bounds : new Bounds();
            return new Vector3(b.center.x, b.center.y, b.min.z); // fallback: the bottom of the mesh bounds
        }

        public static Raider4Rig Make(GameObject model, Vector3 at, float yaw = 0f)
        {
            var go = new GameObject("Raider4");
            var m = Instantiate(model); m.name = "Body";
            m.transform.SetParent(go.transform, false);
            var r = go.AddComponent<Raider4Rig>(); r.Init(m.transform, at, yaw);
            return r;
        }

        public void Init(Transform bodyT, Vector3 at, float yaw)
        {
            body = bodyT; head = Find(body, "Head");
            baseY = body.position.y - GroundY(body.position);
            Quaternion fi = Quaternion.Inverse(Quaternion.Euler(0f, transform.eulerAngles.y, 0f)); Vector3 o = body.position;
            Vector3 F(Vector3 w) => fi * (w - o);
            bodyRest = fi * body.rotation; headRest = Quaternion.Inverse(body.rotation) * head.rotation;
            string[] tags = { "FL", "FR", "BL", "BR" };
            for (int i = 0; i < 4; i++)
            {
                var L = legs[i] = new Leg { tag = tags[i], u = Find(body, $"Leg_{tags[i]}_Upper") };
                L.l = Find(L.u, $"Leg_{tags[i]}_Lower");
                L.hip = F(L.u.position); L.knee0 = F(L.l.position); L.tip0 = F(L.l.TransformPoint(TipLocal(L.l)));
                L.uRest = fi * L.u.rotation; L.lRest = fi * L.l.rotation;
                L.footY = L.tip0.y + baseY; L.L1 = (L.knee0 - L.hip).magnitude; L.L2 = (L.tip0 - L.knee0).magnitude;
            }
            FL.adj = new[] { FR, BL }; FR.adj = new[] { FL, BR }; BL.adj = new[] { FL, BR }; BR.adj = new[] { FR, BL };
            Place(at, yaw);
        }

        public void Place(Vector3 at, float yaw)
        {
            Pos = new Vector3(at.x, 0f, at.z); Yaw = yaw; Speed = 0f; Turn = 0f; bob = pitch = roll = prevV = gph = GallopMix = HeadYaw = rear = rearBack = 0f;
            stabT = -1f; MaxStretch = 0f; Steps = 0;
            foreach (var L in legs) { L.inAir = false; L.pos = Home0(L); }
            Pose();
        }

        static Transform Find(Transform t, string n) { if (t.name == n) return t; foreach (Transform c in t) { var f = Find(c, n); if (f) return f; } return null; }
        Quaternion YawQ => Quaternion.Euler(0f, Yaw, 0f);
        Vector3 Home0(Leg L) { var p = Pos + YawQ * L.tip0; p.y = GroundY(p) + L.footY; return p; }

        public void Step(float dt)
        {
            if (Dead) return;
            int n = Mathf.Max(1, Mathf.CeilToInt(dt * K("substep_hz", 120f))); float h = dt / n;
            for (int i = 0; i < n; i++) Sub(h);
            Pose();
        }

        void Sub(float dt)
        {
            float v = Speed, w = Turn * Mathf.Deg2Rad; Yaw += Turn * dt;
            Vel = YawQ * Vector3.forward * v; Pos += Vel * dt;
            float acc = (v - prevV) / dt; prevV = v;
            Gallop = v >= K("gallop_v", 3f);
            GallopMix += ((Gallop ? 1f : 0f) - GallopMix) * Mathf.Min(1f, dt * K("gmix_rate", 6f));
            float T = K("g_cycle_s", 0.5f) - K("g_cycle_per_v", 0.02f) * v, duty = K("g_duty", 0.32f);
            if (Gallop) gph = (gph + dt / T) % 1f;
            float dur = Mathf.Max(K("step_s_min", 0.1f), K("step_s", 0.24f) - K("step_s_per_v", 0.028f) * v), thr = K("step_thr", 0.22f) + K("step_thr_per_v", 0.05f) * v;
            var order = new List<Leg>(legs); order.Sort((a, b) => (Home0(b) - b.pos).sqrMagnitude.CompareTo((Home0(a) - a.pos).sqrMagnitude));
            foreach (var L in order)
            {
                if (L == stabLeg && Stabbing) continue;
                Vector3 home = Home0(L) + Vel * K("home_lead_s", 0.12f);
                if (!L.inAir)
                {
                    if (Gallop)
                    {
                        float ph = ((gph - K("g_off_" + L.tag.ToLower(), 0f)) % 1f + 1f) % 1f;
                        if (ph >= duty && ph < duty + K("g_window", 0.12f)) Begin(L, (1f - ph) * T, K("g_lift", 0.3f), duty * T * 0.5f - K("g_lead_back", 0.12f));
                    }
                    else if ((home - L.pos).magnitude > thr && !L.adj[0].inAir && !L.adj[1].inAir)
                        Begin(L, dur, K("step_lift", 0.16f) + K("step_lift_per_v", 0.02f) * v, K("step_lead", 0.55f) * dur);
                }
                if (L.inAir)
                {
                    L.st += dt; float k = Mathf.Min(1f, L.st / L.sdur);
                    Vector3 target = home + Vel * (L.sdur * (1f - k) + L.slead);
                    var p = Vector3.Lerp(L.sa, target, k * k * (3f - 2f * k));
                    p.y = GroundY(p) + L.footY + Mathf.Sin(Mathf.PI * k) * L.slift;
                    L.pos = p;
                    if (k >= 1f) { L.pos.y = GroundY(p) + L.footY; L.inAir = false; }
                }
            }
            StabTick(dt);
            float gm = GallopMix, air = AirCount;
            bob += (-K("walk_bob", 0.035f) * air * (1f - gm) - bob) * Mathf.Min(1f, dt * K("bob_rate", 14f));
            pitch += (K("pitch_per_v", 0.012f) * v + K("pitch_per_acc", 0.006f) * acc - pitch) * Mathf.Min(1f, dt * K("pitch_rate", 6f));
            roll += (-K("roll_per_turn", 0.25f) * w * Mathf.Min(1f, v / K("roll_full_v", 1.5f)) - roll) * Mathf.Min(1f, dt * K("roll_rate", 5f));
            float want = 0f;
            if (Target) { var d = Target.position - Pos; want = Mathf.DeltaAngle(Yaw, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg); }
            float hs = K("head_turn_dps", 120f) * dt; HeadYaw += Mathf.Clamp(Mathf.DeltaAngle(HeadYaw, want), -hs, hs);
        }

        void Begin(Leg L, float dur, float lift, float lead) { L.inAir = true; L.st = 0f; L.sdur = dur; L.slift = lift; L.slead = lead; L.sa = L.pos; Steps++; }

        // K: rear back for the windup, then drive the front foot nearest the target to the target's ground point, hit, and back
        public bool Stab()
        {
            if (Stabbing || Dead) return false;
            Vector3 at = Target ? Target.position : Pos + YawQ * Vector3.forward * (FL.Reach + FL.hip.z);
            stabLeg = (TipWorld(FL) - at).sqrMagnitude <= (TipWorld(FR) - at).sqrMagnitude ? FL : FR;
            stabAt = at; stabAt.y = GroundY(at) + stabLeg.footY; stabT = 0f; stabHit = false; stabLeg.inAir = false;
            return true;
        }

        void StabTick(float dt)
        {
            float wu = K("stab_windup_s", 0.3f), sk = K("stab_strike_s", 0.12f), rt = K("stab_return_s", 0.25f);
            float rearTo = 0f;
            if (Stabbing)
            {
                stabT += dt; var L = stabLeg; Vector3 home = Home0(L);
                if (stabT < wu) { rearTo = 1f; }
                else if (stabT < wu + sk) { rearTo = 1f; float k = (stabT - wu) / sk; L.pos = Vector3.Lerp(home, stabAt, k * k); L.pos.y += Mathf.Sin(Mathf.PI * k) * K("stab_lift", 0.25f); }
                else
                {
                    if (!stabHit) { stabHit = true; L.pos = stabAt; OnStabHit?.Invoke(TipWorld(L)); }
                    float k = Mathf.Min(1f, (stabT - wu - sk) / rt); L.pos = Vector3.Lerp(stabAt, home, k * k * (3f - 2f * k));
                    if (k >= 1f) stabT = -1f;
                }
            }
            rear += (rearTo - rear) * Mathf.Min(1f, dt * K("stab_rear_rate", 12f));
        }

        Vector3 bodyAt; Quaternion bodyQ;
        void Pose()
        {
            float gm = GallopMix;
            float gb = K("g_bob", 0.09f) * Mathf.Sin(2f * Mathf.PI * (gph - K("g_bob_phase", 0.2f))) * gm;
            float gp = K("g_pitch", 0.13f) * Mathf.Sin(2f * Mathf.PI * (gph - K("g_pitch_phase", 0.02f))) * gm;
            float pDeg = (pitch + gp) * Mathf.Rad2Deg - rear * K("stab_rear_deg", 12f);
            bodyQ = YawQ * Quaternion.Euler(pDeg, 0f, roll * Mathf.Rad2Deg);
            bodyAt = Pos + Vector3.up * (GroundY(Pos) + baseY + bob + gb) - YawQ * Vector3.forward * (rear * K("stab_rear_back_m", 0.15f));
            body.SetPositionAndRotation(bodyAt, bodyQ * bodyRest);
            head.rotation = body.rotation * Quaternion.Inverse(bodyRest) * Quaternion.AngleAxis(HeadYaw, Vector3.up) * bodyRest * headRest;
            foreach (var L in legs) SolveLeg(L);
        }

        void SolveLeg(Leg L)
        {
            Vector3 tl = Quaternion.Inverse(bodyQ) * (L.pos - bodyAt) - L.hip;
            var hz = new Vector3(tl.x, 0f, tl.z); float dx = hz.magnitude; Vector3 h = dx > 1e-4f ? hz / dx : Flat(L.knee0 - L.hip);
            float s = SolvePlane(L.L1, L.L2, new Vector2(dx, tl.y), out var kn, out var ft, K("reach_clamp", 0.999f));
            MaxStretch = Mathf.Max(MaxStretch, s);
            Vector3 knee = L.hip + h * kn.x + Vector3.up * kn.y, foot = L.hip + h * ft.x + Vector3.up * ft.y;
            var ry = Quaternion.AngleAxis(Vector3.SignedAngle(Flat(L.knee0 - L.hip), h, Vector3.up), Vector3.up);
            var rup = Quaternion.FromToRotation(ry * (L.knee0 - L.hip), knee - L.hip) * ry;
            var rlo = Quaternion.FromToRotation(rup * (L.tip0 - L.knee0), foot - knee) * rup;
            L.u.rotation = bodyQ * rup * L.uRest; L.l.rotation = bodyQ * rlo * L.lRest;
        }

        static Vector3 Flat(Vector3 v) { v.y = 0f; return v.normalized; }

        // the two-bone solve in the leg's plane: t = (out, up) from the hip; knee above the line. Returns the stretch d / reach.
        public static float SolvePlane(float L1, float L2, Vector2 t, out Vector2 knee, out Vector2 foot, float clamp = 0.999f)
        {
            float reach = L1 + L2, d0 = t.magnitude, d = Mathf.Clamp(d0, Mathf.Abs(L1 - L2) + 1e-4f, reach * clamp), phi = Mathf.Atan2(t.y, t.x);
            float c = (L1 * L1 + d * d - L2 * L2) / (2f * L1 * d), e1 = phi + Mathf.Acos(Mathf.Clamp(c, -1f, 1f));
            knee = new Vector2(L1 * Mathf.Cos(e1), L1 * Mathf.Sin(e1)); foot = new Vector2(d * Mathf.Cos(phi), d * Mathf.Sin(phi));
            return d0 / reach;
        }

        // X: every part becomes a loose piece, thrown out with part of the body's speed (half the Blender test's throw)
        public int Die()
        {
            if (Dead) return 0; Dead = true;
            var parts = new List<Transform>();
            foreach (var r in body.GetComponentsInChildren<MeshRenderer>()) parts.Add(r.transform);
            Vector3 c = body.position; int n = 0;
            foreach (var t in parts) t.SetParent(null, true);
            foreach (var t in parts)
            {
                var mf = t.GetComponent<MeshFilter>(); var b = mf && mf.sharedMesh ? mf.sharedMesh.bounds : new Bounds(Vector3.zero, Vector3.one * 0.2f);
                var bc = t.gameObject.AddComponent<BoxCollider>(); bc.center = b.center; bc.size = Vector3.Max(b.size, Vector3.one * 0.05f);
                var rb = t.gameObject.AddComponent<Rigidbody>(); rb.mass = Mathf.Max(0.5f, b.size.x * b.size.y * b.size.z * 40f); rb.linearDamping = K("piece_drag", 2f); rb.angularDamping = K("piece_spin_drag", 2f);
                var o = t.TransformPoint(b.center) - c; o.y = 0f;
                o = o.sqrMagnitude > 1e-4f ? o.normalized : Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f) * Vector3.forward;
                rb.linearVelocity = Vel * K("die_vel_share", 0.7f) + o * UnityEngine.Random.Range(K("die_out_min", 0.75f), K("die_out_max", 2.25f))
                                    + Vector3.up * UnityEngine.Random.Range(K("die_up_min", 1.25f), K("die_up_max", 2.75f));
                rb.angularVelocity = UnityEngine.Random.onUnitSphere * UnityEngine.Random.Range(K("die_spin_min", 4f), K("die_spin_max", 12f));
                Raider4Pieces.Add(t.gameObject); n++;
            }
            return n;
        }
    }

    // the loose pieces of dead raiders: removed after raider4_piece_life_s; at most raider4_piece_cap at once (oldest go first)
    public static class Raider4Pieces
    {
        static readonly List<(GameObject g, float born)> all = new List<(GameObject, float)>();
        public static int Count { get { Tick(0f); return all.Count; } }
        static float now;
        public static void Add(GameObject g)
        {
            all.Add((g, now));
            int cap = Mathf.Max(0, Knobs.GetI("raider4_piece_cap", 60));
            while (all.Count > cap) { Kill(all[0].g); all.RemoveAt(0); }
        }
        public static void Tick(float dt)
        {
            now += dt; float life = Knobs.Get("raider4_piece_life_s", 8f);
            for (int i = all.Count - 1; i >= 0; i--) if (!all[i].g || now - all[i].born > life) { Kill(all[i].g); all.RemoveAt(i); }
        }
        public static void Clear() { foreach (var p in all) Kill(p.g); all.Clear(); now = 0f; }
        static void Kill(GameObject g) { if (!g) return; if (Application.isPlaying) UnityEngine.Object.Destroy(g); else UnityEngine.Object.DestroyImmediate(g); }
    }
}
