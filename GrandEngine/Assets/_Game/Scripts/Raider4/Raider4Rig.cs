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
        // the raider4_* knobs, read once per Knobs.Version (no string building or lookups per sub-step)
        public static class KN
        {
            static int ver = int.MinValue;
            public static readonly float[] goff = new float[4];   // gallop phase offset by leg index: FL FR BL BR
            public static float bob_rate;
            public static float die_out_max;
            public static float die_out_min;
            public static float die_spin_max;
            public static float die_spin_min;
            public static float die_up_max;
            public static float die_up_min;
            public static float die_vel_share;
            public static float g_bob;
            public static float g_bob_phase;
            public static float g_cycle_per_v;
            public static float g_cycle_s;
            public static float g_duty;
            public static float g_lead_back;
            public static float g_lift;
            public static float g_pitch;
            public static float g_pitch_phase;
            public static float g_window;
            public static float gallop_v;
            public static float gmix_rate;
            public static float head_turn_dps;
            public static float home_lead_s;
            public static float piece_drag;
            public static float piece_spin_drag;
            public static float pitch_per_acc;
            public static float pitch_per_v;
            public static float pitch_rate;
            public static float reach_clamp;
            public static float roll_full_v;
            public static float roll_per_turn;
            public static float roll_rate;
            public static float stab_lift;
            public static float stab_rear_back_m;
            public static float stab_rear_deg;
            public static float stab_rear_rate;
            public static float stab_return_s;
            public static float stab_strike_s;
            public static float stab_windup_s;
            public static float step_lead;
            public static float step_lift;
            public static float step_lift_per_v;
            public static float step_s;
            public static float step_s_min;
            public static float step_s_per_v;
            public static float step_thr;
            public static float step_thr_per_v;
            public static float substep_hz;
            public static float walk_bob;
            public static float snap_m;
            public static float flinch_deg, flinch_back_m; // FUN-1
            public static float vel_rate, stab_settle_rate, ik_pole, stab_follow, leg_max_dps, roll_max_deg; // RAID-FIX-1
            public static void Refresh()
            {
                if (ver == Knobs.Version) return; ver = Knobs.Version;
                bob_rate = Knobs.Get("raider4_bob_rate", 14f); die_out_max = Knobs.Get("raider4_die_out_max", 2.25f); die_out_min = Knobs.Get("raider4_die_out_min", 0.75f); die_spin_max = Knobs.Get("raider4_die_spin_max", 12f); die_spin_min = Knobs.Get("raider4_die_spin_min", 4f); die_up_max = Knobs.Get("raider4_die_up_max", 2.75f); die_up_min = Knobs.Get("raider4_die_up_min", 1.25f); die_vel_share = Knobs.Get("raider4_die_vel_share", 0.7f); g_bob = Knobs.Get("raider4_g_bob", 0.09f); g_bob_phase = Knobs.Get("raider4_g_bob_phase", 0.2f); g_cycle_per_v = Knobs.Get("raider4_g_cycle_per_v", 0.02f); g_cycle_s = Knobs.Get("raider4_g_cycle_s", 0.5f); g_duty = Knobs.Get("raider4_g_duty", 0.32f); g_lead_back = Knobs.Get("raider4_g_lead_back", 0.12f); g_lift = Knobs.Get("raider4_g_lift", 0.3f); g_pitch = Knobs.Get("raider4_g_pitch", 0.13f); g_pitch_phase = Knobs.Get("raider4_g_pitch_phase", 0.02f); g_window = Knobs.Get("raider4_g_window", 0.12f); gallop_v = Knobs.Get("raider4_gallop_v", 3f); gmix_rate = Knobs.Get("raider4_gmix_rate", 6f); head_turn_dps = Knobs.Get("raider4_head_turn_dps", 120f); home_lead_s = Knobs.Get("raider4_home_lead_s", 0.12f); piece_drag = Knobs.Get("raider4_piece_drag", 2f); piece_spin_drag = Knobs.Get("raider4_piece_spin_drag", 2f); pitch_per_acc = Knobs.Get("raider4_pitch_per_acc", 0.006f); pitch_per_v = Knobs.Get("raider4_pitch_per_v", 0.012f); pitch_rate = Knobs.Get("raider4_pitch_rate", 6f); reach_clamp = Knobs.Get("raider4_reach_clamp", 0.999f); roll_full_v = Knobs.Get("raider4_roll_full_v", 1.5f); roll_per_turn = Knobs.Get("raider4_roll_per_turn", 0.25f); roll_rate = Knobs.Get("raider4_roll_rate", 5f); stab_lift = Knobs.Get("raider4_stab_lift", 0.25f); stab_rear_back_m = Knobs.Get("raider4_stab_rear_back_m", 0.15f); stab_rear_deg = Knobs.Get("raider4_stab_rear_deg", 12f); stab_rear_rate = Knobs.Get("raider4_stab_rear_rate", 12f); stab_return_s = Knobs.Get("raider4_stab_return_s", 0.25f); stab_strike_s = Knobs.Get("raider4_stab_strike_s", 0.12f); stab_windup_s = Knobs.Get("raider4_stab_windup_s", 0.3f); step_lead = Knobs.Get("raider4_step_lead", 0.55f); step_lift = Knobs.Get("raider4_step_lift", 0.16f); step_lift_per_v = Knobs.Get("raider4_step_lift_per_v", 0.02f); step_s = Knobs.Get("raider4_step_s", 0.24f); step_s_min = Knobs.Get("raider4_step_s_min", 0.1f); step_s_per_v = Knobs.Get("raider4_step_s_per_v", 0.028f); step_thr = Knobs.Get("raider4_step_thr", 0.22f); step_thr_per_v = Knobs.Get("raider4_step_thr_per_v", 0.05f); substep_hz = Knobs.Get("raider4_substep_hz", 120f); walk_bob = Knobs.Get("raider4_walk_bob", 0.035f);
                snap_m = Knobs.Get("raider4_snap_m", 3f);
                vel_rate = Knobs.Get("raider4_vel_rate", 8f); stab_settle_rate = Knobs.Get("raider4_stab_settle_rate", 10f); ik_pole = Knobs.Get("raider4_ik_pole", 1f); stab_follow = Knobs.Get("raider4_stab_follow", 1f); leg_max_dps = Knobs.Get("raider4_leg_max_dps", 1800f); roll_max_deg = Knobs.Get("raider4_roll_max_deg", 20f);
                flinch_deg = Knobs.Get("ring1_enemy_flinch_deg", 9f); flinch_back_m = Knobs.Get("ring1_enemy_flinch_back_m", 0.12f);
                goff[0] = Knobs.Get("raider4_g_off_fl", 0.48f); goff[1] = Knobs.Get("raider4_g_off_fr", 0.56f); goff[2] = Knobs.Get("raider4_g_off_bl", 0f); goff[3] = Knobs.Get("raider4_g_off_br", 0.08f);
            }
        }

        public class Leg
        {
            public string tag; public int i; public Transform u, l; public Leg[] adj;
            public Vector3 hip, knee0, tip0;       // rest, frame space
            public Quaternion uRest, lRest;        // rest rotations, frame space
            public float L1, L2, footY;           // footY: the tip's rest height above the ground
            public Vector3 pos;                    // the foot, world
            public bool inAir; public float st, sdur, slift, slead; public Vector3 sa;
            public Quaternion uLast, lLast; public bool hasLast; // RAID-FIX-1: last frame's leg rotations (the turn cap)
            public float Reach => L1 + L2;
        }

        public Transform body, head;
        public readonly Leg[] legs = new Leg[4];
        readonly Leg[] order = new Leg[4]; readonly float[] far = new float[4];
        public Leg FL => legs[0]; public Leg FR => legs[1]; public Leg BL => legs[2]; public Leg BR => legs[3];
        public float Speed, Turn;                  // inputs
        public Vector3 Pos; public float Yaw;      // ground point under the body, heading (deg)
        public Transform Target;                   // the head tracks it; the stab goes at it
        public float MaxStretch, GallopMix, HeadYaw;
        public int Steps;
        public bool Gallop, Dead;
        public Vector3 Vel;
        public float Jerk; // FUN-1 flinch: 0..1 set by the host; the body tips back ring1_enemy_flinch_deg and slides back ring1_enemy_flinch_back_m
        public event Action<Vector3> OnStabHit;    // where the tip struck: the real enemy calls Sides.Hit here
        Quaternion bodyRest, headRest; float baseY, bob, pitch, roll, prevV, gph, rear, rearBack;
        float stabT = -1f; Leg stabLeg; Vector3 stabAt, stabFrom, stabLocal; bool stabHit;
        // RAID-FIX-1 (director 12-09 "wonky ... rotates upside down"): a hosted raider that stops and starts each sim step (at its
        // strike reach) gave the rig a speed of 7 then 0 then 7: the feet's lead (Vel x lead time) and the body pitch (from the
        // acceleration) jumped every frame, the swinging feet lurched ~1.3 m a frame and the knees whipped 80-160 deg. The gait now
        // reads a velocity and speed smoothed at raider4_vel_rate (1/s; 0 = the raw ones, as before).
        Vector3 velS; float vS;

        public bool Stabbing => stabT >= 0f;
        public float StabT => stabT;               // RAID-5b: seconds into the stab (the ring spins up over the windup)
        public Raider5Look R5;                     // RAID-5b: the Raider5 model's ring and eye; null = Raider4
        public Vector3 StabTip => stabLeg != null ? TipWorld(stabLeg) : TipWorld(FL);
        public Vector3 TipWorld(Leg L) => L.l.TransformPoint(TipLocal(L.l));
        public int AirCount { get { int n = 0; foreach (var L in legs) if (L.inAir) n++; return n; } }

        // the model's root is Body (Unity names it after the file); a lower leg's ground point is its "tip" property, X mirrored by the import
        static Vector3 TipLocal(Transform lower)
        {
            foreach (Transform c in lower) if (c.name.EndsWith("_Foot")) return c.localPosition; // RAID-5b: Raider5's Leg_*_Foot empty
            var t = lower.GetComponent<Raider4Tip>();
            if (t && t.found) return new Vector3(-t.raw.x, t.raw.y, t.raw.z);
            var mf = lower.GetComponent<MeshFilter>(); var b = mf && mf.sharedMesh ? mf.sharedMesh.bounds : new Bounds();
            return new Vector3(b.center.x, b.center.y, b.min.z); // fallback: the bottom of the mesh bounds
        }

        public static Raider4Rig Make(GameObject model, Vector3 at, float yaw = 0f)
        {
            bool r5 = model.name.StartsWith("Raider5"); // RAID-5b: Art's Raider5 model (its root is an empty on the ground; the body is the child "Body")
            var go = new GameObject(r5 ? "Raider5" : "Raider4");
            var m = Instantiate(model); m.name = r5 ? "Raider5" : "Body";
            m.transform.SetParent(go.transform, false);
            Transform bt = m.transform; Raider5Look look = null;
            if (r5) { bt = Find(m.transform, "Body") ?? m.transform; look = Raider5Look.Make(m.transform); }
            else if (Raider4Skin.On) Raider4Skin.Apply(m.transform); // RAID-5
            var r = go.AddComponent<Raider4Rig>(); r.R5 = look; r.Init(bt, at, yaw);
            return r;
        }

        public void Init(Transform bodyT, Vector3 at, float yaw)
        {
            body = bodyT; head = Find(body, "Head");
            baseY = body.position.y - transform.position.y; // TERR-1: the body's rest height over its own root (was: over the ground at the world origin, wrong on hills; the same number on flat ground)
            Quaternion fi = Quaternion.Inverse(Quaternion.Euler(0f, transform.eulerAngles.y, 0f)); Vector3 o = body.position;
            Vector3 F(Vector3 w) => fi * (w - o);
            bodyRest = fi * body.rotation; headRest = Quaternion.Inverse(body.rotation) * head.rotation;
            string[] tags = { "FL", "FR", "BL", "BR" };
            for (int i = 0; i < 4; i++)
            {
                var L = legs[i] = new Leg { tag = tags[i], i = i, u = Find(body, $"Leg_{tags[i]}_Upper") };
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
            KN.Refresh();
            Pos = new Vector3(at.x, 0f, at.z); Yaw = yaw; Speed = 0f; Turn = 0f; bob = pitch = roll = prevV = gph = GallopMix = HeadYaw = rear = rearBack = 0f;
            stabT = -1f; MaxStretch = 0f; Steps = 0; velS = Vector3.zero; vS = 0f;
            foreach (var L in legs) { L.inAir = false; L.pos = Home0(L); L.hasLast = false; }
            Pose();
        }

        static Transform Find(Transform t, string n) { if (t.name == n) return t; foreach (Transform c in t) { var f = Find(c, n); if (f) return f; } return null; }
        Quaternion YawQ => Quaternion.Euler(0f, Yaw, 0f);
        Vector3 Home0(Leg L) { var p = Pos + YawQ * L.tip0; p.y = GroundY(p) + L.footY; return p; }

        public void Step(float dt)
        {
            if (Dead || dt <= 0f) return;
            KN.Refresh();
            int n = Mathf.Max(1, Mathf.CeilToInt(dt * KN.substep_hz)); float h = dt / n;
            Vector3 dp = default; float dy = 0f;
            if (hosted)
            {
                var to = new Vector3(hostPos.x, 0f, hostPos.z);
                if ((to - Pos).magnitude > KN.snap_m) { Place(to, hostYaw); return; } // a jump (spawn, teleport): no stride across it
                dp = (to - Pos) / n; dy = Mathf.DeltaAngle(Yaw, hostYaw) / n;
            }
            for (int i = 0; i < n; i++) Sub(h, dp, dy);
            Pose(dt);
            R5?.Tick(dt, this);
        }

        // the host owns the position: the rig follows it (sub-steps spread the move); Speed and Turn still pick the gait and lean
        bool hosted; Vector3 hostPos; float hostYaw;
        public void Follow(Vector3 pos, float yawDeg) { hosted = true; hostPos = pos; hostYaw = yawDeg; }

        void Sub(float dt, Vector3 dp, float dy)
        {
            float w = Turn * Mathf.Deg2Rad;
            if (hosted) { Yaw += dy; Vel = dp / dt; Pos += dp; }
            else { Yaw += Turn * dt; Vel = YawQ * Vector3.forward * Speed; Pos += Vel * dt; }
            float sk = KN.vel_rate > 0f ? Mathf.Min(1f, dt * KN.vel_rate) : 1f; // RAID-FIX-1
            velS += (Vel - velS) * sk; vS += (Speed - vS) * sk;
            float v = vS; Vector3 vel = velS;
            float acc = (v - prevV) / dt; prevV = v;
            Gallop = v >= KN.gallop_v;
            GallopMix += ((Gallop ? 1f : 0f) - GallopMix) * Mathf.Min(1f, dt * KN.gmix_rate);
            float T = KN.g_cycle_s - KN.g_cycle_per_v * v, duty = KN.g_duty;
            if (Gallop) gph = (gph + dt / T) % 1f;
            float dur = Mathf.Max(KN.step_s_min, KN.step_s - KN.step_s_per_v * v), thr = KN.step_thr + KN.step_thr_per_v * v;
            for (int i = 0; i < 4; i++) { order[i] = legs[i]; far[i] = (Home0(legs[i]) - legs[i].pos).sqrMagnitude; }
            for (int i = 1; i < 4; i++) for (int j = i; j > 0 && far[j] > far[j - 1]; j--) { (far[j], far[j - 1]) = (far[j - 1], far[j]); (order[j], order[j - 1]) = (order[j - 1], order[j]); }
            for (int oi = 0; oi < 4; oi++)
            {
                var L = order[oi];
                if (L == stabLeg && Stabbing) continue;
                Vector3 home = Home0(L) + vel * KN.home_lead_s;
                if (!L.inAir)
                {
                    if (Gallop)
                    {
                        float ph = ((gph - KN.goff[L.i]) % 1f + 1f) % 1f;
                        if (ph >= duty && ph < duty + KN.g_window) Begin(L, (1f - ph) * T, KN.g_lift, duty * T * 0.5f - KN.g_lead_back);
                    }
                    else if ((home - L.pos).magnitude > thr && !L.adj[0].inAir && !L.adj[1].inAir)
                        Begin(L, dur, KN.step_lift + KN.step_lift_per_v * v, KN.step_lead * dur);
                }
                if (L.inAir)
                {
                    L.st += dt; float k = Mathf.Min(1f, L.st / L.sdur);
                    Vector3 target = home + vel * (L.sdur * (1f - k) + L.slead);
                    var p = Vector3.Lerp(L.sa, target, k * k * (3f - 2f * k));
                    p.y = GroundY(p) + L.footY + Mathf.Sin(Mathf.PI * k) * L.slift;
                    L.pos = p;
                    if (k >= 1f) { L.pos.y = GroundY(p) + L.footY; L.inAir = false; }
                }
            }
            StabTick(dt);
            float gm = GallopMix, air = AirCount;
            bob += (-KN.walk_bob * air * (1f - gm) - bob) * Mathf.Min(1f, dt * KN.bob_rate);
            pitch += (KN.pitch_per_v * v + KN.pitch_per_acc * acc - pitch) * Mathf.Min(1f, dt * KN.pitch_rate);
            roll += (-KN.roll_per_turn * w * Mathf.Min(1f, v / KN.roll_full_v) - roll) * Mathf.Min(1f, dt * KN.roll_rate);
            if (KN.roll_max_deg > 0f) { float rm = KN.roll_max_deg * Mathf.Deg2Rad; roll = Mathf.Clamp(roll, -rm, rm); } // RAID-FIX-1: a lean, never a roll-over
            float want = 0f;
            if (Target) { var d = Target.position - Pos; want = Mathf.DeltaAngle(Yaw, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg); }
            float hs = KN.head_turn_dps * dt; HeadYaw += Mathf.Clamp(Mathf.DeltaAngle(HeadYaw, want), -hs, hs);
        }

        void Begin(Leg L, float dur, float lift, float lead) { L.inAir = true; L.st = 0f; L.sdur = dur; L.slift = lift; L.slead = lead; L.sa = L.pos; Steps++; }

        // K: rear back for the windup, then drive the front foot nearest the target to the target's ground point, hit, and back
        public bool Stab()
        {
            if (Stabbing || Dead) return false;
            KN.Refresh();
            Vector3 at = Target ? Target.position : Pos + YawQ * Vector3.forward * (FL.Reach + FL.hip.z);
            stabLeg = (TipWorld(FL) - at).sqrMagnitude <= (TipWorld(FR) - at).sqrMagnitude ? FL : FR;
            stabAt = at; stabAt.y = GroundY(at) + stabLeg.footY; stabT = 0f; stabHit = false; stabLeg.inAir = false;
            stabLocal = Quaternion.Inverse(YawQ) * new Vector3(at.x - Pos.x, 0f, at.z - Pos.z); // RAID-FIX-1: kept in the body's heading
            return true;
        }

        void StabTick(float dt)
        {
            float wu = KN.stab_windup_s, sk = KN.stab_strike_s, rt = KN.stab_return_s;
            float rearTo = 0f;
            if (Stabbing)
            {
                float t0 = stabT; stabT += dt; var L = stabLeg; Vector3 home = Home0(L);
                // RAID-FIX-1: the stab point turns with the body (it stayed fixed in the world: a raider that turned while it stabbed
                // dragged the planted spike foot across under its body to the other side, a crossed, over-stretched leg that read as the
                // body rolling over). raider4_stab_follow 0 = fixed in the world, as before.
                if (KN.stab_follow > 0f) { stabAt = Pos + YawQ * stabLocal; stabAt.y = GroundY(stabAt) + L.footY; }
                // RAID-FIX-1: the stab foot was frozen through the windup wherever it was (even mid-step), then the strike's first frame
                // snapped it to its home spot (a 117-164 deg flip of that leg). It now settles home over the windup (raider4_stab_settle_rate,
                // 0 = frozen as before) and the strike drives from wherever the foot really is.
                if (stabT < wu) { rearTo = 1f; if (KN.stab_settle_rate > 0f) L.pos = Vector3.Lerp(L.pos, home, Mathf.Min(1f, dt * KN.stab_settle_rate)); }
                else if (stabT < wu + sk)
                {
                    if (t0 < wu) stabFrom = KN.stab_settle_rate > 0f ? L.pos : home;
                    rearTo = 1f; float k = (stabT - wu) / sk; L.pos = Vector3.Lerp(stabFrom, stabAt, k * k); L.pos.y += Mathf.Sin(Mathf.PI * k) * KN.stab_lift;
                }
                else
                {
                    if (!stabHit) { stabHit = true; L.pos = stabAt; OnStabHit?.Invoke(TipWorld(L)); }
                    float k = Mathf.Min(1f, (stabT - wu - sk) / rt); L.pos = Vector3.Lerp(stabAt, home, k * k * (3f - 2f * k));
                    if (k >= 1f) stabT = -1f;
                }
            }
            rear += (rearTo - rear) * Mathf.Min(1f, dt * KN.stab_rear_rate);
        }

        Vector3 bodyAt; Quaternion bodyQ;
        void Pose(float dt = 0f)
        {
            float gm = GallopMix;
            float gb = KN.g_bob * Mathf.Sin(2f * Mathf.PI * (gph - KN.g_bob_phase)) * gm;
            float gp = KN.g_pitch * Mathf.Sin(2f * Mathf.PI * (gph - KN.g_pitch_phase)) * gm;
            float pDeg = (pitch + gp) * Mathf.Rad2Deg - rear * KN.stab_rear_deg - Jerk * KN.flinch_deg;
            bodyQ = YawQ * Quaternion.Euler(pDeg, 0f, roll * Mathf.Rad2Deg);
            bodyAt = Pos + Vector3.up * (GroundY(Pos) + baseY + bob + gb) - YawQ * Vector3.forward * (rear * KN.stab_rear_back_m + Jerk * KN.flinch_back_m);
            body.SetPositionAndRotation(bodyAt, bodyQ * bodyRest);
            head.rotation = body.rotation * Quaternion.Inverse(bodyRest) * Quaternion.AngleAxis(HeadYaw, Vector3.up) * bodyRest * headRest;
            // RAID-FIX-1: a leg bone turns at most raider4_leg_max_dps (1800: 30 deg a 60 fps frame; every real stride measured stays
            // under it): the last guard against a whip (Raider5's short upper legs swing fast near a full fold). 0 = no cap; a placing has none.
            float cap = KN.leg_max_dps * dt;
            foreach (var L in legs)
            {
                SolveLeg(L);
                if (cap > 0f && L.hasLast) { L.u.rotation = Quaternion.RotateTowards(L.uLast, L.u.rotation, cap); L.l.rotation = Quaternion.RotateTowards(L.lLast, L.l.rotation, cap); }
                L.uLast = L.u.rotation; L.lLast = L.l.rotation; L.hasLast = dt > 0f || L.hasLast;
            }
        }

        void SolveLeg(Leg L)
        {
            Vector3 tl = Quaternion.Inverse(bodyQ) * (L.pos - bodyAt) - L.hip;
            if (KN.ik_pole > 0f) { SolveLegPole(L, tl); return; }
            var hz = new Vector3(tl.x, 0f, tl.z); float dx = hz.magnitude; Vector3 h = dx > 1e-4f ? hz / dx : Flat(L.knee0 - L.hip);
            float s = SolvePlane(L.L1, L.L2, new Vector2(dx, tl.y), out var kn, out var ft, KN.reach_clamp);
            MaxStretch = Mathf.Max(MaxStretch, s);
            Vector3 knee = L.hip + h * kn.x + Vector3.up * kn.y, foot = L.hip + h * ft.x + Vector3.up * ft.y;
            var ry = Quaternion.AngleAxis(Vector3.SignedAngle(Flat(L.knee0 - L.hip), h, Vector3.up), Vector3.up);
            var rup = Quaternion.FromToRotation(ry * (L.knee0 - L.hip), knee - L.hip) * ry;
            var rlo = Quaternion.FromToRotation(rup * (L.tip0 - L.knee0), foot - knee) * rup;
            L.u.rotation = bodyQ * rup * L.uRest; L.l.rotation = bodyQ * rlo * L.lRest;
        }

        // RAID-FIX-1: the old solve bent the knee in the vertical plane through the foot; when the foot's sideways offset from the hip
        // swung across (a foot near or under the hip, the stab drive, a stride that crossed), that plane turned half round in one frame
        // and the knee snapped to the other side: the 100-160 deg leg flips the director saw as the body turning over. Here the knee
        // bends toward its own rest side (the pole: the rest knee off the hip-to-foot line, fixed in the body), which is continuous
        // everywhere a leg can reach. raider4_ik_pole 0 = the old planar solve.
        void SolveLegPole(Leg L, Vector3 tl)
        {
            Vector3 v0 = L.tip0 - L.hip, k0 = L.knee0 - L.hip, vn0 = v0.normalized;
            Vector3 pole = k0 - Vector3.Dot(k0, vn0) * vn0; if (pole.sqrMagnitude < 1e-8f) pole = Vector3.up; pole.Normalize();
            float reach = L.L1 + L.L2, d0 = tl.magnitude, d = Mathf.Clamp(d0, Mathf.Abs(L.L1 - L.L2) + 1e-4f, reach * KN.reach_clamp);
            MaxStretch = Mathf.Max(MaxStretch, d0 / reach);
            Vector3 vn = d0 > 1e-5f ? tl / d0 : vn0;
            Vector3 side = pole - Vector3.Dot(pole, vn) * vn;
            if (side.sqrMagnitude < 1e-6f) side = Vector3.Cross(vn, Vector3.Cross(Vector3.up, vn)); // the pole along the leg (never in reach): any bend
            side.Normalize();
            float a = (L.L1 * L.L1 - L.L2 * L.L2 + d * d) / (2f * d), b = Mathf.Sqrt(Mathf.Max(0f, L.L1 * L.L1 - a * a));
            Vector3 knee = L.hip + vn * a + side * b, foot = L.hip + vn * d;
            Vector3 n0 = Vector3.Cross(vn0, pole), n = Vector3.Cross(vn, side);
            var rup = Quaternion.LookRotation(knee - L.hip, n) * Quaternion.Inverse(Quaternion.LookRotation(k0, n0));
            var rlo = Quaternion.LookRotation(foot - knee, n) * Quaternion.Inverse(Quaternion.LookRotation(L.tip0 - L.knee0, n0));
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
        // FUN-1 (ring1_enemy_break_on 1): plates still on and the lantern ride on the part they sit on, so a death is at most
        // 10 physics pieces (body, head, 8 leg parts), thrown ring1_enemy_break_speed times harder; they sink away at the end of
        // their life (Raider4Pieces). 0 = RAID-3 as it was: every part loose (up to 20).
        public static bool BreakOn => Knobs.GetI("ring1_enemy_break_on", 1) == 1;
        static bool Rides(Transform t) => t.name.StartsWith("Armor_") || t.name == "Lantern";
        public int Die()
        {
            if (Dead) return 0; Dead = true; KN.Refresh();
            bool brk = BreakOn; float mult = brk ? Mathf.Max(0f, Knobs.Get("ring1_enemy_break_speed", 1.6f)) : 1f;
            var parts = new List<Transform>();
            foreach (var r in body.GetComponentsInChildren<MeshRenderer>()) if (!brk || !(Rides(r.transform) || (R5 != null && r.name == "Eye")) || r.transform.parent == null || r.transform == body) parts.Add(r.transform); // RAID-5b: the eye rides on the head
            Vector3 c = body.position; int n = 0;
            foreach (var t in parts) t.SetParent(null, true);
            foreach (var t in parts) { Throw(t, c, mult); n++; }
            return n;
        }

        // RAID-4: armour parts (Armor_*) fall off as loose pieces until keepShare (0..1) of them is left: the head plate first, then
        // the upper leg plates, then the lower. Returns how many fell now.
        int armourAll = -1;
        public int ArmourOn { get { int n = 0; foreach (var r in body.GetComponentsInChildren<MeshRenderer>()) if (r.name.StartsWith("Armor_")) n++; return n; } }
        public int Shed(float keepShare)
        {
            if (Dead) return 0; KN.Refresh();
            var on = new List<Transform>();
            foreach (var r in body.GetComponentsInChildren<MeshRenderer>()) if (r.name.StartsWith("Armor_")) on.Add(r.transform);
            if (armourAll < 0) armourAll = on.Count;
            int Rank(Transform t) => t.name.EndsWith("Head") ? 0 : t.name.EndsWith("Upper") ? 1 : 2;
            on.Sort((a, b) => Rank(a) != Rank(b) ? Rank(a).CompareTo(Rank(b)) : string.CompareOrdinal(a.name, b.name));
            int keep = Mathf.Clamp(Mathf.FloorToInt(armourAll * Mathf.Clamp01(keepShare) + 0.5f), 0, on.Count), n = 0; Vector3 c = body.position;
            for (int i = 0; i < on.Count - keep; i++) { on[i].SetParent(null, true); Throw(on[i], c); n++; }
            return n;
        }

        void Throw(Transform t, Vector3 c, float mult = 1f)
        {
            {
                var mf = t.GetComponent<MeshFilter>(); var b = mf && mf.sharedMesh ? mf.sharedMesh.bounds : new Bounds(Vector3.zero, Vector3.one * 0.2f);
                var bc = t.gameObject.AddComponent<BoxCollider>(); bc.center = b.center; bc.size = Vector3.Max(b.size, Vector3.one * 0.05f);
                var rb = t.gameObject.AddComponent<Rigidbody>(); rb.mass = Mathf.Max(0.5f, b.size.x * b.size.y * b.size.z * 40f); rb.linearDamping = KN.piece_drag; rb.angularDamping = KN.piece_spin_drag;
                var o = t.TransformPoint(b.center) - c; o.y = 0f;
                o = o.sqrMagnitude > 1e-4f ? o.normalized : Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f) * Vector3.forward;
                rb.linearVelocity = Vel * KN.die_vel_share + (o * UnityEngine.Random.Range(KN.die_out_min, KN.die_out_max)
                                    + Vector3.up * UnityEngine.Random.Range(KN.die_up_min, KN.die_up_max)) * mult;
                rb.angularVelocity = UnityEngine.Random.onUnitSphere * UnityEngine.Random.Range(KN.die_spin_min, KN.die_spin_max) * Mathf.Max(1f, mult);
                Raider4Pieces.Add(t.gameObject, rb);
            }
        }
    }

    // the loose pieces of dead raiders: removed after their life; at most raider4_piece_cap at once (oldest go first).
    // FUN-1 (ring1_enemy_break_on 1): life ring1_enemy_break_life_s; for the last ring1_enemy_break_sink_s the piece stops being
    // physics and sinks ring1_enemy_break_sink_m into the snow, then it is gone (no pop).
    public static class Raider4Pieces
    {
        sealed class P { public GameObject g; public Rigidbody rb; public float born, offT = -1f; public bool sinking; public Vector3 scale0; }
        static readonly List<P> all = new List<P>();
        public static int Count { get { Tick(0f); return all.Count; } }
        public static int Physics { get { int n = 0; foreach (var p in all) if (p.g && p.rb && !p.rb.isKinematic) n++; return n; } }
        static float now;
        public static void Add(GameObject g, Rigidbody rb = null)
        {
            all.Add(new P { g = g, rb = rb, born = now });
            if (Raider4Rig.BreakOn) // FUN-1: at most ring1_enemy_break_phys_max pieces tumble at once; the oldest one still tumbling rests where it is
            {
                int max = Mathf.Max(1, Knobs.GetI("ring1_enemy_break_phys_max", 12)), on = Physics;
                for (int i = 0; i < all.Count && on > max; i++) if (all[i].rb && !all[i].rb.isKinematic) { Rest(all[i]); on--; }
            }
            int cap = Mathf.Max(0, Knobs.GetI("raider4_piece_cap", 60));
            while (all.Count > cap) { Kill(all[0].g); all.RemoveAt(0); }
        }
        public static void Tick(float dt)
        {
            now += dt; bool brk = Raider4Rig.BreakOn;
            float life = brk ? Knobs.Get("ring1_enemy_break_life_s", 8f) : Knobs.Get("raider4_piece_life_s", 8f);
            float sinkS = brk ? Mathf.Clamp(Knobs.Get("ring1_enemy_break_sink_s", 1.5f), 0f, life) : 0f, sinkM = Knobs.Get("ring1_enemy_break_sink_m", 0.6f);
            for (int i = all.Count - 1; i >= 0; i--)
            {
                var p = all[i]; float age = now - p.born;
                if (!p.g || age > life) { Kill(p.g); all.RemoveAt(i); continue; }
                if (p.offT >= 0f) // FUN-1b: it came to rest on a building: it shrinks away early
                {
                    p.offT += dt; float k = 1f - p.offT / Mathf.Max(0.01f, Knobs.Get("ring1_enemy_break_off_s", 0.4f));
                    if (k <= 0f) { Kill(p.g); all.RemoveAt(i); continue; }
                    p.g.transform.localScale = p.scale0 * k; continue;
                }
                if (brk && p.rb && !p.rb.isKinematic && age > Knobs.Get("ring1_enemy_break_rest_s", 2.5f)) Rest(p); // FUN-1: landed: no more physics cost
                if (sinkS <= 0f || age < life - sinkS) continue;
                if (!p.sinking) { p.sinking = true; if (p.rb) { p.rb.isKinematic = true; } var col = p.g.GetComponent<Collider>(); if (col) col.enabled = false; }
                p.g.transform.position += Vector3.down * (sinkM / Mathf.Max(0.01f, sinkS)) * dt;
            }
        }
        static void Rest(P p) { p.rb.linearVelocity = Vector3.zero; p.rb.angularVelocity = Vector3.zero; p.rb.isKinematic = true; Settle(p); }
        // FUN-1b: a resting piece lies on the snow. Over a building (something solid more than ring1_enemy_break_roof_m above the snow
        // under it) it is taken away early; otherwise it is put on the snow: not floating (a capped piece rests mid-air) and not half under.
        public static int Settled, TakenOff; // tests / Play checks
        static readonly RaycastHit[] hits = new RaycastHit[8];
        static void Settle(P p)
        {
            if (!p.g || !Raider4Rig.BreakOn) return;
            var rs = p.g.GetComponentsInChildren<Renderer>(); if (rs.Length == 0) return;
            var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds);
            float g = Raider4Rig.GroundY(b.center), roof = Knobs.Get("ring1_enemy_break_roof_m", 0.3f);
            int n = UnityEngine.Physics.RaycastNonAlloc(new Vector3(b.center.x, b.max.y + 0.05f, b.center.z), Vector3.down, hits, b.size.y + 4f, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
            {
                var c = hits[i].collider; if (!c || c.attachedRigidbody || c.transform.IsChildOf(p.g.transform)) continue;
                if (hits[i].point.y > g + roof) { p.offT = 0f; p.scale0 = p.g.transform.localScale; TakenOff++; return; }
            }
            float want = g - Knobs.Get("ring1_enemy_break_bed_m", 0.03f); // bedded a little into the snow
            if (Mathf.Abs(b.min.y - want) > 0.02f) { p.g.transform.position += Vector3.up * (want - b.min.y); Settled++; }
        }
        public static void Clear() { foreach (var p in all) Kill(p.g); all.Clear(); now = 0f; Settled = TakenOff = 0; }
        static void Kill(GameObject g) { if (!g) return; if (Application.isPlaying) UnityEngine.Object.Destroy(g); else UnityEngine.Object.DestroyImmediate(g); }
    }
}
