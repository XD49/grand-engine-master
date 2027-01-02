using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    // ITS LAMP WHILE IT IS PLANTED: A NECK (the director 2 Jan: "when it is in raise position it is not lock. But it function as a robotoic neck. Where it turns realistically. Like a createure neck and the lamp is the head and the eye").
    // It stands on a post on its LEFT shoulder (the director 2 Jan: "So it doesnt hit the staffs and the weight"). Four segments and the head. The eye turns first; each joint has a motor (NeckMotor): it waits, gets up to speed, runs, brakes and settles on its stop. The one by the head starts soonest, the one on its back last. Its mood (NeckMood) says where it looks and how it holds itself. A few times a second it picks the pose that
    // brings the head where he can see it (high and bent over him from afar, low before him when he is close), inside the joints' stops and clear of its own iron. World state, of numbers alone: the model only tells where the hinge and the iron are.
    public sealed class LampHead
    {
        public const int Joints = 4; const float ChestM = 1.2f, ThinkS = 0.1f, NeckR = 0.16f, HeadR = 0.55f, FreeM = 0.7f;
        /// <summary>A rod of iron it may not go through, in the body's axes (right, up, ahead), m</summary>
        public struct Rod { public Vector3 A, B; public float R; public Rod(Vector3 a, Vector3 b, float r) { A = a; B = b; R = r; } }
        /// <summary>The post the neck stands on; where its second segment ends on the walk, so the lamp hangs from there; and the iron round it, in the body's axes. These are the model's planted pose; the model tells its own each frame</summary>
        public Vector3 Root = new Vector3(-0.5f, 4.3f, 0.55f), Hook = new Vector3(-0.5f, 4.75f, 2.3f); public Rod[] Iron = { new Rod(new Vector3(1.6f, 0f, 1.8f), new Vector3(1.6f, 5.8f, 1.7f), 0.55f), new Rod(new Vector3(1.15f, 5.35f, -0.3f), new Vector3(1.5f, 5.3f, 1.8f), 0.25f), new Rod(new Vector3(1.1f, 3.4f, 0.9f), new Vector3(0.9f, 5.2f, -0.1f), 0.35f), new Rod(new Vector3(0f, 3.9f, 1.1f), new Vector3(0f, 3.9f, 1.8f), 0.5f), new Rod(new Vector3(0f, 2.3f, 0.5f), new Vector3(0f, 3f, 0.5f), 0.95f), new Rod(new Vector3(1f, 3.4f, 0.4f), new Vector3(1f, 3.4f, 1.3f), 0.7f) };
        /// <summary>0 it hangs, 1 it is raised. It is never locked</summary>
        public float Up { get; private set; } public bool Raised => Up >= 1f;
        /// <summary>Where the eye looks, rounds not counted: degrees to the right of the body's front, and up</summary>
        public Vector2 Aim => Up <= 0f ? Vector2.zero : Turn(eye);
        /// <summary>The way each segment goes, from its back to the head, and the way the head looks: as they are now, the rounds' recoil in them. In the body's axes</summary>
        public readonly Vector3[] Way = new Vector3[Joints]; public Vector3 Looks { get; private set; } = Vector3.forward;
        /// <summary>m of neck out now: a little longer raised. HangM: on the walk</summary>
        public float LongM { get; private set; } public float HangM = 3.6f;
        /// <summary>A check's: how often it picked another pose; m from its skin to the iron rods (below 0: in one)</summary>
        public int Picks { get; private set; } public float Clear { get; private set; } = 9f;
        readonly bool[] runs = new bool[Joints]; readonly float[] waits = new float[Joints], fast = new float[Joints], stopT = { 99f, 99f, 99f, 99f }, hard = new float[Joints]; readonly Vector3[] ran = new Vector3[Joints]; float tilt, tiltV, shift, shiftV; Vector3 eyeV, saw = Vector3.forward; /// <summary>Degrees the head leans to its right now. Running: which joints have their motors on</summary>
        public float Tilt => tilt; public bool Running(int i) => runs[i]; /// <summary>The bare head's port, in the body's axes: the lamp does not hang before it</summary>
        public Vector3 Port = new Vector3(0f, 3.4f, 1.9f);
        readonly Vector3[] now = new Vector3[Joints], speed = new Vector3[Joints], goal = new Vector3[Joints], half = new Vector3[Joints], trial = new Vector3[Joints]; Vector3 eye = Vector3.forward, headTo; Vector3 preyWas, preyV; bool hadPrey; float think, pull; bool up0, dead0, dead1, rear0, set;

        public LampHead() { for (int i = 0; i < Joints; i++) Way[i] = now[i] = goal[i] = Hang(i); }
        /// <summary>On the walk: half of it goes out to the hook, the rest hangs</summary>
        Vector3 Hang(int i) => i < Joints / 2 ? Unit(Hook - Root, Vector3.forward) : Vector3.down;
        /// <summary>A joint's place: 0 the hinge, Joints the head</summary>
        public Vector3 Joint(int k) { var p = Root; for (int i = 0; i < k; i++) p += Way[i] * (LongM / Joints); return p; }

        /// <summary>up: it is planted or plants. works: the lamp is whole and it lives. front: the way its body faces. after: its lamp is on somebody, last known at to</summary>
        public void Step(float dt, bool up, bool works, Vector3 at, Vector3 front, bool after, Vector3 to, IReadOnlyList<LampKick> kicks, float clock, ShepherdNumbers n, in NeckPose pose = default)
        {
            Up = Mathf.MoveTowards(Up, up ? 1f : 0f, n.lampUpS <= 0f ? 1f : dt / n.lampUpS); LongM = Mathf.Lerp(HangM, Mathf.Max(HangM, n.lampNeckM), Mathf.SmoothStep(0f, 1f, Up));
            if (Up <= 0f) { for (int i = 0; i < Joints; i++) { Way[i] = now[i] = goal[i] = Hang(i); speed[i] = Vector3.zero; runs[i] = false; waits[i] = 0f; stopT[i] = 99f; } eye = Looks = Vector3.forward; eyeV = Vector3.zero; tilt = tiltV = shift = shiftV = 0f; up0 = set = false; Clear = 9f; return; }
            front.y = 0f; front = front.sqrMagnitude > 1e-6f ? front.normalized : Vector3.forward; var right = new Vector3(front.z, 0f, -front.x); Vector3 In(Vector3 w) => new Vector3(Vector3.Dot(w, right), w.y, Vector3.Dot(w, front));
            var prey = In(to + Vector3.up * ChestM - at); bool on = after && up && works, dead = !works; { var v = on && hadPrey && dt > 1e-4f ? (prey - preyWas) / dt : Vector3.zero; if (v.sqrMagnitude > 144f) v = Vector3.zero; preyV += (v - preyV) * Mathf.Min(1f, dt * 4f); preyWas = prey; hadPrey = on; }
            // how fast: a mood is slow, but he may not run out of its eye
            float turns = pose.DegS > 0f ? pose.DegS : n.lampTurnDegS; if (on) { var p2 = new Vector3(prey.x, 0f, prey.z); float m2 = Mathf.Max(1f, p2.magnitude), round = Vector3.Cross(p2 / m2, new Vector3(preyV.x, 0f, preyV.z)).magnitude / m2 * Mathf.Rad2Deg; turns = Mathf.Max(turns, Mathf.Min(n.lampTurnDegS, round * 2f)); }
            tilt = NeckMotor.Turn(tilt, ref tiltV, on ? pose.Tilt : 0f, n.lampTiltDegS, n.lampEaseS, dt); shift = NeckMotor.Turn(shift, ref shiftV, on ? pose.Aside : 0f, n.lampTiltDegS * 0.02f, n.lampEaseS, dt);
            think -= dt; if (think <= 0f || up != up0 || dead != dead0 || rear0 != pose.Rear) { think = ThinkS; up0 = up; dead0 = dead; rear0 = pose.Rear; if (!up) { for (int i = 0; i < Joints; i++) goal[i] = Hang(i); set = false; } else if (dead) Limp(n); else Pick(on ? Ahead(prey, preyV * (n.lampNeckDelayS * 1.5f), 30f) /* the neck is late, so it goes where he will be */ : new Vector3(0f, ChestM, 14f), n, pose); }
            // the joints. Alive: each has a motor. It starts when it is shepherd.lamp_start_deg off its place for a while (the one by the head first), and gives one knock on its stop. Dead: loose, they swing out
            float past = on ? Mathf.Max(0f, Vector3.Angle(now[Joints - 1], saw) - n.lampHeadDeg + 30f) : 0f;
            for (int i = 0; i < Joints; i++)
            {
                var w = goal[i]; if (Vector3.Dot(now[i], w) < -0.9f) w = (w + new Vector3(-0.7f, 0f, 0.7f)).normalized; /* from straight down to straight up it goes round by the free side */ stopT[i] += dt; if (on && !dead && i >= 2 && past > 0f) w = To(w, saw, past * 2f); /* his side of it is nearly past its head's stop: the last two joints bend over to him on the way */
                if (dead) { float om = 2f * Mathf.PI / Mathf.Max(0.3f, n.lampKickBeatS); runs[i] = false; for (float left = dt; left > 1e-5f;) { float h = Mathf.Min(left, 0.1f / om); left -= h; speed[i] += ((w - now[i]) * (om * om) - speed[i] * (0.44f * om)) * h; now[i] += speed[i] * h; } now[i] = Unit(now[i], w); speed[i] -= now[i] * Vector3.Dot(speed[i], now[i]); continue; }
                if (dead1) { speed[i] *= Mathf.Rad2Deg; } float off = Vector3.Angle(now[i], w); if (!runs[i]) { waits[i] = off > n.lampStartDeg ? waits[i] + dt : 0f; if (off > n.lampStartDeg && waits[i] >= n.lampNeckDelayS * (Joints - i) / Joints * (pose.Rear ? 0.5f : 1f) * (1f - 0.3f * pull)) { runs[i] = true; waits[i] = fast[i] = 0f; } }
                NeckMotor.Turn(ref now[i], ref speed[i], runs[i] ? w : now[i], (0.6f + 0.1f * i) * (1f + 0.7f * pull) * turns, n.lampEaseS * (1f - 0.5f * pull), dt); float v = speed[i].magnitude; if (v > fast[i]) fast[i] = v; if (v > 1f) ran[i] = speed[i] / v; if (runs[i] && off < 0.5f && v < 4f) { runs[i] = false; waits[i] = 0f; stopT[i] = 0f; hard[i] = Mathf.Clamp01(fast[i] / 40f); }
            }
            dead1 = dead;
            Stops(now, n); Off(now, LongM); Stops(now, n); for (int i = 0; i < Joints; i++) { float k = dead || n.lampSettleS <= 0f ? 0f : n.lampSettleDeg * hard[i] * LampSwing.Wave(stopT[i], n.lampSettleS * 0.6f, n.lampSettleS) * Mathf.Deg2Rad; Way[i] = k == 0f ? now[i] : Unit(now[i] + ran[i] * k, now[i]); } Recoil(kicks, clock, In, n); Off(Way, LongM); Stops(Way, n); Clear = Room(Way, LongM);
            // the eye: it leads. With nobody to look at it looks about; dead it hangs as its neck does
            var head = Root; for (int i = 0; i < Joints; i++) head += now[i] * (LongM / Joints); Vector3 see = dead ? Unit(now[Joints - 1] + Vector3.forward * 0.25f, Vector3.down) : on ? Beside(Unit(prey - head, eye), pose.Beside) : Vector3.forward; saw = see;
            if (dead) { eye = To(eye, see, 240f * dt); eyeV = Vector3.zero; } else NeckMotor.Turn(ref eye, ref eyeV, see, turns * (1f + 0.3f * pull), n.lampEaseS * (1f - 0.5f * pull), dt); eye = Held(eye, now[Joints - 1], n.lampHeadDeg); { float late = on ? Mathf.Clamp01((Vector3.Angle(eye, see) - 5f) / 20f) : 0f; pull = late > pull ? Mathf.MoveTowards(pull, late, dt / 0.5f) : late; } /* he is out of its eye for a while (its head is at its stop and he is further on): the neck hurries */ var f = Flinch(kicks, clock, eye.x * right + eye.z * front, n); if (!dead && pose.Tremble > 0f) f += new Vector2(Mathf.Sin(clock * 56f), 0.7f * Mathf.Sin(clock * 43f + 1f)) * pose.Tremble; Looks = f.sqrMagnitude > 1e-6f ? Of(Turn(eye) + f) : eye;
        }

        /// <summary>Where the head should be for a player there (his chest, in the body's axes): bent over him, never higher than shepherd.lamp_view_deg over the line his own eyes look along, never lower than lamp_low_m over his feet</summary>
        public Vector3 Place(Vector3 prey, ShepherdNumbers n, in NeckPose pose = default)
        {
            float feet = prey.y - ChestM, d = Mathf.Sqrt(prey.x * prey.x + prey.z * prey.z); var w = d > 0.05f ? new Vector3(prey.x / d, 0f, prey.z / d) : Vector3.forward; float out1 = Mathf.Clamp(Mathf.Clamp(0.35f * d, 0.9f, 2.4f) + pose.Reach, -1.2f, Mathf.Max(0.9f, d - 1.8f)), back = Mathf.Max(0f, d - out1) + n.lampViewBackM, high = feet + 1.6f + Mathf.Tan(n.lampViewDeg * Mathf.Deg2Rad) * back, top = Root.y + 0.62f * n.lampNeckM;
            high = pose.Rear ? Mathf.Min(Root.y + 0.85f * n.lampNeckM, feet + 1.6f + Mathf.Tan(30f * Mathf.Deg2Rad) * back) /* reared up, but still on his screen */ : pose.Low > 0f ? feet + pose.Low : Mathf.Clamp(high, feet + n.lampLowM, Mathf.Max(feet + n.lampLowM, top)) + pose.Higher;
            return new Vector3(w.x * out1 + w.z * shift + Root.x /* over the shoulder it stands on: beside its own head, not before it */, Mathf.Max(high, feet + Mathf.Min(n.lampLowM, pose.Low > 0f ? pose.Low : 99f)), w.z * out1 - w.x * shift);
        }
        static Vector3 Beside(Vector3 w, Vector2 deg) => deg.sqrMagnitude < 1e-6f ? w : Of(Turn(w) + deg);
        static readonly float[] first = { 110f, 85f, 60f, 35f, 10f }, last = { 60f, 35f, 10f, -15f, -40f, -65f, -88f }, aside = { 0f, -25f, 25f, -50f, 50f, -80f, 80f, -115f, 115f, 155f };
        void Pick(Vector3 prey, ShepherdNumbers n, in NeckPose pose)
        {
            var to = Place(prey, n, pose); var eyes = prey + new Vector3(prey.x, 0f, prey.z).normalized * n.lampViewBackM + Vector3.up * 0.5f; bool before = prey.z > 1f; // his own eyes, behind him
            float yaw = Mathf.Atan2(prey.x - Root.x, prey.z - Root.z), best = float.MaxValue, len = n.lampNeckM / Joints; Vector3 bestAt = headTo, was = headTo; var look = eye; bool any = false;
            for (int a = 0; a < aside.Length; a++) for (int b = 0; b < first.Length; b++) for (int c = 0; c < last.Length; c++)
            {
                if (Mathf.Abs(last[c] - first[b]) > (Joints - 1) * n.lampJointDeg * 0.95f) continue; Arc(trial, yaw + aside[a] * Mathf.Deg2Rad, first[b], last[c]); var h = Root; for (int i = 0; i < Joints; i++) h += trial[i] * len;
                var s = prey - h; float near = s.magnitude, cost = new Vector3(h.x - to.x, 2f * (h.y - to.y), h.z - to.z).magnitude /* the height is what keeps it on his screen */ + 0.004f * Mathf.Abs(aside[a]) + (set ? 0.5f * (h - was).magnitude : 0f) + 2f * Mathf.Max(0f, 1.8f - near); if (cost >= best) continue; float turn = Vector3.Angle(trial[Joints - 1], near > 0.1f ? s : look); if (turn > n.lampHeadDeg * 0.8f) continue; cost += 0.03f * Mathf.Max(0f, turn - 60f); if (cost >= best) continue; cost += 12f * Mathf.Max(0f, 0.12f - Room(trial, n.lampNeckM)); if (cost >= best) continue;
                cost += 2.5f * Mathf.Clamp01(1f - Sight(h, prey) / 0.25f); if (cost >= best) continue; /* its own iron in its light */ if (before) { cost += 1.2f * Mathf.Clamp01(1f - (Apart(h, h, eyes, Port, out _) - HeadR) / 0.3f); if (cost >= best) continue; } /* the lamp between his eyes and its port */
                if (set) { for (float u = 0.33f; u < 0.7f; u += 0.33f) { for (int i = 0; i < Joints; i++) half[i] = Unit(Vector3.Lerp(now[i], trial[i], u), Vector3.up); cost += 4f * Mathf.Max(0f, 0.05f - Room(half, LongM)); } if (cost >= best) continue; } // and the way there is free
                best = cost; bestAt = h; any = true; for (int i = 0; i < Joints; i++) keep[i] = trial[i];
            }
            if (!any) return; if (!set || (bestAt - was).magnitude > 0.05f) Picks++; headTo = bestAt; bool over = false;
            // iron in the way to it: it lifts its head over the iron first, and goes down on the other side
            if (set) for (float u = 0.2f; u < 0.9f && !over; u += 0.15f) { for (int i = 0; i < Joints; i++) half[i] = Unit(Vector3.Lerp(now[i], keep[i], u), Vector3.up); over = Room(half, LongM) < -0.02f; }
            set = true; for (int i = 0; i < Joints; i++) goal[i] = over ? Unit(now[i] + keep[i] + Vector3.up * (2.2f - 0.3f * i), Vector3.up) : keep[i];
        }
        // where he is after that step, as he goes round it: so many degrees at most, no nearer and no farther
        static Vector3 Ahead(Vector3 p, Vector3 step, float most) { var a = new Vector3(p.x, 0f, p.z); float m = a.magnitude; if (m < 0.3f) return p; var b = a + new Vector3(step.x, 0f, step.z); if (b.sqrMagnitude < 0.01f) return p; b = To(a / m, b.normalized, most) * m; return new Vector3(b.x, p.y, b.z); }
        readonly Vector3[] keep = new Vector3[Joints];
        /// <summary>Dead it falls over to the side it is on already, or the nearest where it hangs free</summary>
        void Limp(ShepherdNumbers n)
        {
            var o = now[Joints - 1] + now[1]; float yaw = o.x * o.x + o.z * o.z > 0.01f ? Mathf.Atan2(o.x, o.z) : -0.8f, best = float.MaxValue; for (int a = -8; a <= 8; a++) { float y = yaw + a * 22.5f * Mathf.Deg2Rad; Arc(trial, y, 15f, -88f); trial[2] = Ray(y, -75f); float cost = Mathf.Abs(a) * 0.05f + 6f * Mathf.Max(0f, 0.1f - Room(trial, n.lampNeckM)); if (cost < best) { best = cost; for (int i = 0; i < Joints; i++) goal[i] = trial[i]; } }
        }
        static void Arc(Vector3[] w, float yaw, float a, float b) { for (int i = 0; i < Joints; i++) w[i] = Ray(yaw, Mathf.Lerp(a, b, i / (Joints - 1f))); }
        static Vector3 Ray(float yaw, float upDeg) { float u = upDeg * Mathf.Deg2Rad, c = Mathf.Cos(u); return new Vector3(Mathf.Sin(yaw) * c, Mathf.Sin(u), Mathf.Cos(yaw) * c); }

        /// <summary>No segment bends further from the one before it than its joint lets it</summary>
        static void Stops(Vector3[] w, ShepherdNumbers n) { for (int i = 1; i < Joints; i++) w[i] = Held(w[i], w[i - 1], n.lampJointDeg); }
        // out of the iron: a segment that touches is turned away from it, those after it go along
        void Off(Vector3[] w, float m)
        {
            float len = m / Joints; for (int pass = 0; pass < 4; pass++) { bool hit = false; var p = Root; for (int i = 0; i < Joints; i++) { var q = p + w[i] * len; float gap = Gap(p, q, i == Joints - 1, i == 0, out var way); if (gap < 0f) { hit = true; w[i] = Unit(w[i] - way * (gap * 1.1f / len), w[i]); q = p + w[i] * len; } p = q; } if (!hit) return; }
        }
        float Room(Vector3[] w, float m) { float len = m / Joints, d = 9f; var p = Root; for (int i = 0; i < Joints; i++) { var q = p + w[i] * len; d = Mathf.Min(d, Gap(p, q, i == Joints - 1, i == 0, out _)); p = q; } return d; }
        /// <summary>m between one segment (the last with the head on it) and the nearest rod; way: out of it. The first part of the first one does not count: it stands on the iron</summary>
        float Gap(Vector3 p, Vector3 q, bool head, bool root, out Vector3 way)
        {
            float d = 9f; way = Vector3.up; if (root) { float l = (q - p).magnitude; if (l <= FreeM) return d; p = Vector3.Lerp(p, q, FreeM / l); } foreach (var r in Iron) { float g = Apart(p, q, r.A, r.B, out var o) - r.R - NeckR; if (g < d) { d = g; way = o; } if (!head) continue; g = Apart(q, q, r.A, r.B, out o) - r.R - HeadR; if (g < d) { d = g; way = o; } } return d;
        }
        /// <summary>m between the line from its eye to him and its own iron (the rods), 0 and below: the iron shades him</summary>
        public float Sight(Vector3 eye, Vector3 to) { float d = 9f; foreach (var r in Iron) d = Mathf.Min(d, Apart(eye, to, r.A, r.B, out _) - r.R); return d; }
        /// <summary>The least way between two lines a-b and c-d; way: from the second to the first</summary>
        public static float Apart(Vector3 a, Vector3 b, Vector3 c, Vector3 d, out Vector3 way)
        {
            Vector3 u = b - a, v = d - c, w = a - c; float A = Vector3.Dot(u, u), B = Vector3.Dot(u, v), C = Vector3.Dot(v, v), D = Vector3.Dot(u, w), E = Vector3.Dot(v, w), den = A * C - B * B, s = den > 1e-6f ? Mathf.Clamp01((B * E - C * D) / den) : 0f, t = C > 1e-6f ? Mathf.Clamp01((B * s + E) / C) : 0f; s = A > 1e-6f ? Mathf.Clamp01((B * t - D) / A) : 0f; var o = a + u * s - (c + v * t); float m = o.magnitude; way = m > 1e-4f ? o / m : Vector3.up; return m;
        }

        /// <summary>A round throws the whole neck: the head first, each joint towards its back a little later and less, and back. From the same facts as the swing (LampKick)</summary>
        void Recoil(IReadOnlyList<LampKick> kicks, float clock, System.Func<Vector3, Vector3> body, ShepherdNumbers n)
        {
            for (int k = 0; kicks != null && k < kicks.Count; k++) { var q = kicks[k]; var w = body(q.Way); for (int i = 0; i < Joints; i++) { float a = n.lampRecoilDeg * q.Hard * LampSwing.Wave(clock - q.T - (Joints - 1 - i) * 0.04f, n.lampRecoilS * 0.9f, n.lampRecoilS) * (i + 1) / Joints; if (a != 0f) { var x = new Vector3(w.z, 0f, -w.x); float r = a * Mathf.Deg2Rad, c = Mathf.Cos(r); Way[i] = Unit(Way[i] * c + Vector3.Cross(x, Way[i]) * Mathf.Sin(r) + x * (Vector3.Dot(x, Way[i]) * (1f - c)), Way[i]); } } } // about the level line across the shot
        }
        /// <summary>Seconds until nothing is left of a round</summary>
        public static float FlinchS(ShepherdNumbers n) => Mathf.Max(n.lampFlinchS, n.lampRecoilS + (Joints - 1) * 0.04f);
        /// <summary>What the rounds add to the head's turn and tilt at this clock, on top of the neck's recoil: knocked away from the shot, and back. look: the way the head faces, level</summary>
        public static Vector2 Flinch(IReadOnlyList<LampKick> kicks, float clock, Vector3 look, ShepherdNumbers n)
        {
            var o = Vector2.zero; look.y = 0f; look = Unit(look, Vector3.forward); var right = new Vector3(look.z, 0f, -look.x); for (int i = 0; kicks != null && i < kicks.Count; i++) { var k = kicks[i]; float w = n.lampFlinchDeg * k.Hard * LampSwing.Wave(clock - k.T, n.lampFlinchS * 0.8f, n.lampFlinchS); o += new Vector2(Vector3.Dot(k.Way, right), -Vector3.Dot(k.Way, look)) * w; } return o; // from the front: the face goes up
        }

        // ---- a way as degrees (right, up) and back; no engine call, so the rule tests can run it ----
        public static Vector2 Turn(Vector3 w) => new Vector2(Mathf.Atan2(w.x, w.z) * Mathf.Rad2Deg, Mathf.Asin(Mathf.Clamp(w.y, -1f, 1f)) * Mathf.Rad2Deg);
        public static Vector3 Of(Vector2 a) => Ray(a.x * Mathf.Deg2Rad, a.y);
        static Vector3 Unit(Vector3 v, Vector3 or) { float m = v.magnitude; return m > 1e-4f ? v / m : or; }
        /// <summary>a turned towards b by so many degrees at most</summary>
        public static Vector3 To(Vector3 a, Vector3 b, float most)
        {
            float g = Vector3.Angle(a, b); if (g <= most || g < 1e-3f) return b; var side = b - a * Vector3.Dot(a, b); if (side.sqrMagnitude < 1e-6f) { side = new Vector3(a.z, 0f, -a.x); if (side.sqrMagnitude < 1e-6f) side = Vector3.right; } side = side.normalized; float r = most * Mathf.Deg2Rad; return (a * Mathf.Cos(r) + side * Mathf.Sin(r)).normalized;
        }
        static Vector3 Held(Vector3 a, Vector3 by, float most) => Vector3.Angle(by, a) <= most ? a : To(by, a, most);
    }
}
