using System.Collections.Generic;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    // ITS LAMP WHILE IT IS PLANTED: A NECK (the director 2 Jan: "when it is in raise position it is not lock. But it function as a robotoic neck. Where it turns realistically. Like a createure neck and the lamp is the head and the eye").
    // It stands on a post on its LEFT shoulder (the director 2 Jan: "So it doesnt hit the staffs and the weight"). Four segments and the head. The eye turns first, at its own speed; the segments come after it, the one by the head soonest, the one on its back last. A few times a second it picks the pose that
    // brings the head where he can see it (high and bent over him from afar, low before him when he is close), inside the joints' stops and clear of its own iron. World state, of numbers alone: the model only tells where the hinge and the iron are.
    // While it just WATCHES it moves as he approved it (Tests/LampHeadApproved.cs holds it to that). A mood (NeckMood, NeckPose) adds: another pose, another speed, an eye that gets up to speed and brakes, a knock as a joint stops, a lean of the head.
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
        readonly Vector3[] now = new Vector3[Joints], speed = new Vector3[Joints], want = new Vector3[Joints], goal = new Vector3[Joints], half = new Vector3[Joints], trial = new Vector3[Joints]; Vector3 eye = Vector3.forward, headTo; Vector3 preyWas, preyV; bool hadPrey; float think, pull; bool up0, dead0, set;
        // what only a mood uses
        readonly bool[] runs = new bool[Joints]; readonly float[] fast = new float[Joints], stopT = { 99f, 99f, 99f, 99f }, hard = new float[Joints]; readonly Vector3[] ran = new Vector3[Joints]; float tilt, tiltV, shift, shiftV; Vector3 eyeV; bool rear0; /// <summary>Degrees the head leans to its right now (a mood)</summary>
        public float Tilt => tilt; /// <summary>The bare head's weak place, in the body's axes: with shepherd.lamp_off_port the lamp does not hang before it</summary>
        public Vector3 Port = new Vector3(0f, 3.4f, 1.9f);

        /// <summary>The cowl is off its head: only then is there anything to keep clear of. As long as it is on, the neck is as he approved it</summary>
        public bool Bare; /// <summary>The side of the line it settles to now: -1 its left, 1 its right of the way to him, 0 none</summary>
        public int Side { get; private set; } float bias; const float BiasS = 2f;
        // LAMP-OFF-PORT (the director 3 Jan: "make sure it is not too obvious.. make it natural"). The line from his eyes to the glass on its head. Nothing is closed to the lamp: the place it WANTS lies to one side of that line, by the side of the shoulder it stands on, so it comes to rest there and its moods
        // play round that place. How far: shepherd.lamp_off_cone_deg of his sight beside the lamp's own size, less the more it is over or under the line; shepherd.lamp_off_strength of that. It is the line of the one it looks at; of anybody else it knows nothing here
        static Vector3 Eyes(Vector3 prey, ShepherdNumbers n) => prey + new Vector3(prey.x, 0f, prey.z).normalized * n.lampViewBackM + Vector3.up * 0.5f; // his screen's, behind him
        /// <summary>0 clear of the line, 1 the middle of the lamp on it. o: from the line to there</summary>
        float InLine(Vector3 h, Vector3 eyes, ShepherdNumbers n, out Vector3 o, out float c)
        {
            var l = Port - eyes; float u = Mathf.Clamp01(Vector3.Dot(h - eyes, l) / Mathf.Max(1e-4f, l.sqrMagnitude)); o = h - eyes - l * u; c = HeadR + Mathf.Tan(Mathf.Max(0.1f, n.lampOffConeDeg) * Mathf.Deg2Rad) * u * l.magnitude; return Mathf.Clamp01(1f - o.magnitude / c);
        }
        // how much of it counts now: it comes in by and by once the cowl is off, and only for somebody who stands before it (from behind the glass is hidden anyhow)
        float Biased(Vector3 prey, ShepherdNumbers n) { float m = Mathf.Sqrt(prey.x * prey.x + prey.z * prey.z); return bias <= 0f || m < 1f ? 0f : Mathf.SmoothStep(0f, 1f, bias) * Mathf.SmoothStep(0f, 1f, (prey.z / m - 0.05f) / 0.35f); }
        Vector3 Beside(Vector3 to, Vector3 prey, float k, ShepherdNumbers n)
        {
            if (k <= 0f) return to; InLine(to, Eyes(prey, n), n, out var o, out float c); var r = new Vector3(prey.z, 0f, -prey.x).normalized; float root = Vector3.Dot(Root - Port, r); if (Side == 0 || (Mathf.Abs(root) > 0.4f && root > 0f != Side > 0)) Side = root > 0f ? 1 : -1; // it changes over only when he has walked well round
            float lat = Vector3.Dot(o, r), up = (o - r * lat).magnitude; if (up >= c) return to; float want = c * (1f - up * up / (c * c)); return to + r * (Side * Mathf.Max(Side * lat, want) - lat) * Mathf.Clamp01(n.lampOffStrength) * k;
        }

        public LampHead() { for (int i = 0; i < Joints; i++) Way[i] = now[i] = want[i] = goal[i] = Hang(i); }
        /// <summary>On the walk: half of it goes out to the hook, the rest hangs</summary>
        Vector3 Hang(int i) => i < Joints / 2 ? Unit(Hook - Root, Vector3.forward) : Vector3.down;
        /// <summary>A joint's place: 0 the hinge, Joints the head</summary>
        public Vector3 Joint(int k) { var p = Root; for (int i = 0; i < k; i++) p += Way[i] * (LongM / Joints); return p; }

        /// <summary>up: it is planted or plants. works: the lamp is whole and it lives. front: the way its body faces. after: its lamp is on somebody, last known at to</summary>
        public void Step(float dt, bool up, bool works, Vector3 at, Vector3 front, bool after, Vector3 to, IReadOnlyList<LampKick> kicks, float clock, ShepherdNumbers n, in NeckPose pose = default)
        {
            Up = Mathf.MoveTowards(Up, up ? 1f : 0f, n.lampUpS <= 0f ? 1f : dt / n.lampUpS); LongM = Mathf.Lerp(HangM, Mathf.Max(HangM, n.lampNeckM), Mathf.SmoothStep(0f, 1f, Up));
            if (Up <= 0f) { for (int i = 0; i < Joints; i++) { Way[i] = now[i] = want[i] = goal[i] = Hang(i); speed[i] = Vector3.zero; } eye = Looks = Vector3.forward; up0 = set = false; Clear = 9f; eyeV = Vector3.zero; tilt = tiltV = shift = shiftV = 0f; for (int i = 0; i < Joints; i++) { runs[i] = false; stopT[i] = 99f; hard[i] = 0f; } bias = 0f; Side = 0; return; }
            front.y = 0f; front = front.sqrMagnitude > 1e-6f ? front.normalized : Vector3.forward; var right = new Vector3(front.z, 0f, -front.x); Vector3 In(Vector3 w) => new Vector3(Vector3.Dot(w, right), w.y, Vector3.Dot(w, front));
            var prey = In(to + Vector3.up * ChestM - at); bool on = after && up && works, dead = !works; { var v = on && hadPrey && dt > 1e-4f ? (prey - preyWas) / dt : Vector3.zero; if (v.sqrMagnitude > 144f) v = Vector3.zero; preyV += (v - preyV) * Mathf.Min(1f, dt * 4f); preyWas = prey; hadPrey = on; }
            // how fast: a mood is slow, but he may not run out of its eye
            float turns = n.lampTurnDegS; if (pose.DegS > 0f) { turns = pose.DegS; if (on) { var p2 = new Vector3(prey.x, 0f, prey.z); float m2 = Mathf.Max(1f, p2.magnitude), round = Vector3.Cross(p2 / m2, new Vector3(preyV.x, 0f, preyV.z)).magnitude / m2 * Mathf.Rad2Deg; turns = Mathf.Max(turns, Mathf.Min(n.lampTurnDegS, round * 2f)); } }
            tilt = NeckMotor.Turn(tilt, ref tiltV, on ? pose.Tilt : 0f, n.lampTiltDegS, n.lampEaseS, dt); shift = NeckMotor.Turn(shift, ref shiftV, on ? pose.Aside : 0f, n.lampTiltDegS * 0.02f, n.lampEaseS, dt);
            bias = Mathf.MoveTowards(bias, n.lampOffPort > 0.5f && Bare && up && works ? 1f : 0f, dt / BiasS);
            think -= dt; if (think <= 0f || up != up0 || dead != dead0 || rear0 != pose.Rear) { think = ThinkS; up0 = up; dead0 = dead; rear0 = pose.Rear; if (!up) { for (int i = 0; i < Joints; i++) goal[i] = Hang(i); set = false; } else if (dead) Limp(n); else Pick(on ? Ahead(prey, preyV * (n.lampNeckDelayS * 1.5f), 30f) /* the neck is late, so it goes where he will be */ : new Vector3(0f, ChestM, 14f), n, pose); }
            for (int i = 0; i < Joints; i++) { if (Vector3.Dot(want[i], goal[i]) < -0.9f) want[i] = (want[i] + new Vector3(-0.7f, 0f, 0.7f)).normalized; want[i] = To(want[i], goal[i], (0.55f + 0.1f * i) * (1f + 0.3f * pull) * turns * dt); } // it goes over to another pose, it does not snap to it
            // the segments: each a spring towards its place. Alive: they come to rest and no further, later the nearer they are to its back. Dead: loose, they swing out
            for (int i = 0; i < Joints; i++)
            {
                var w = want[i]; if (up && !dead && !pose.Mood && n.lampSwayDeg > 0f) { float a = n.lampSwayDeg * Mathf.Deg2Rad * (i + 1) / Joints; w = (w + new Vector3(Mathf.Sin(clock * 1.1f + i * 0.7f), 0.6f * Mathf.Sin(clock * 0.73f + i * 0.9f), 0.5f * Mathf.Cos(clock * 0.9f + i * 0.5f)) * a).normalized; } // it breathes
                if (Vector3.Dot(now[i], w) < -0.9f) w = (w + new Vector3(-0.7f, 0f, 0.7f)).normalized; /* from straight down to straight up it goes round by the free side */ float late = Mathf.Max(0.03f, n.lampNeckDelayS * (Joints - i) / Joints), om = dead ? 2f * Mathf.PI / Mathf.Max(0.3f, n.lampKickBeatS) : 2f / late, z = dead ? 0.22f : 1f;
                for (float left = dt; left > 1e-5f;) { float h = Mathf.Min(left, 0.1f / om); left -= h; speed[i] += ((w - now[i]) * (om * om) - speed[i] * (2f * z * om)) * h; now[i] += speed[i] * h; } now[i] = Unit(now[i], w); speed[i] -= now[i] * Vector3.Dot(speed[i], now[i]);
            }
            Stops(now, n); Off(now, LongM); Stops(now, n); for (int i = 0; i < Joints; i++)
            {
                // a knock as a joint stops, in a mood only
                stopT[i] += dt; float off = Vector3.Angle(now[i], goal[i]), v = speed[i].magnitude * Mathf.Rad2Deg; if (!pose.Mood || dead) runs[i] = false; else if (!runs[i]) { if (off > n.lampStartDeg) { runs[i] = true; fast[i] = 0f; } } else { if (v > fast[i]) fast[i] = v; if (v > 1f) ran[i] = speed[i].normalized; if (off < 1f) { runs[i] = false; stopT[i] = 0f; hard[i] = Mathf.Clamp01(fast[i] / 40f); } }
                float k = dead || hard[i] == 0f || stopT[i] >= n.lampSettleS ? 0f : n.lampSettleDeg * hard[i] * LampSwing.Wave(stopT[i], n.lampSettleS * 0.6f, n.lampSettleS) * Mathf.Deg2Rad; Way[i] = k == 0f ? now[i] : Unit(now[i] + ran[i] * k, now[i]);
            }
            Recoil(kicks, clock, In, n); Off(Way, LongM); Stops(Way, n); Clear = Room(Way, LongM);
            // the eye: it leads. With nobody to look at it looks about; dead it hangs as its neck does
            var head = Root; for (int i = 0; i < Joints; i++) head += now[i] * (LongM / Joints); Vector3 see = dead ? Unit(now[Joints - 1] + Vector3.forward * 0.25f, Vector3.down) : on ? Beside(Unit(prey - head, eye), pose.Beside) : up ? new Vector3(0.75f * Mathf.Sin(clock * 0.8f), -0.3f, 1f).normalized : Vector3.forward;
            if (pose.Mood && !dead) NeckMotor.Turn(ref eye, ref eyeV, see, turns * (1f + 0.3f * pull), n.lampEaseS, dt); else { eyeV = Vector3.zero; eye = To(eye, see, (dead ? 240f : n.lampTurnDegS) * dt); } eye = Held(eye, now[Joints - 1], n.lampHeadDeg); pull = on ? Mathf.Clamp01((Vector3.Angle(eye, see) - 3f) / 20f) : 0f; /* its head is at its stop and he is further on: the neck hurries */ var f = Flinch(kicks, clock, eye.x * right + eye.z * front, n); if (!dead && pose.Tremble > 0f) f += new Vector2(Mathf.Sin(clock * 56f), 0.7f * Mathf.Sin(clock * 43f + 1f)) * pose.Tremble; Looks = f.sqrMagnitude > 1e-6f ? Of(Turn(eye) + f) : eye;
        }

        /// <summary>Where the head should be for a player there (his chest, in the body's axes): bent over him, never higher than shepherd.lamp_view_deg over the line his own eyes look along, never lower than lamp_low_m over his feet</summary>
        public Vector3 Place(Vector3 prey, ShepherdNumbers n, in NeckPose pose = default)
        {
            float feet = prey.y - ChestM, d = Mathf.Sqrt(prey.x * prey.x + prey.z * prey.z); var w = d > 0.05f ? new Vector3(prey.x / d, 0f, prey.z / d) : Vector3.forward; float out1 = Mathf.Clamp(0.35f * d, 0.9f, 2.4f); if (pose.Reach != 0f) out1 = Mathf.Clamp(out1 + pose.Reach, -1.2f, Mathf.Max(0.9f, d - 1.8f)); float high = feet + 1.6f + Mathf.Tan(n.lampViewDeg * Mathf.Deg2Rad) * (Mathf.Max(0f, d - out1) + n.lampViewBackM);
            if (pose.Rear || pose.Low > 0f || pose.Higher != 0f)
            {
                float top = Root.y + 0.62f * n.lampNeckM, back = Mathf.Max(0f, d - out1) + n.lampViewBackM; high = pose.Rear ? Mathf.Min(Root.y + 0.85f * n.lampNeckM, feet + 1.6f + Mathf.Tan(30f * Mathf.Deg2Rad) * back) /* reared up, but still on his screen */ : pose.Low > 0f ? feet + pose.Low : Mathf.Max(feet + n.lampLowM, Mathf.Clamp(high, feet + n.lampLowM, Mathf.Max(feet + n.lampLowM, top)) + pose.Higher); return new Vector3(w.x * out1 + w.z * shift + Root.x, high, w.z * out1 - w.x * shift);
            }
            return new Vector3(w.x * out1 + w.z * shift + Root.x /* over the shoulder it stands on: beside its own head, not before it */, Mathf.Clamp(high, feet + n.lampLowM, Mathf.Max(feet + n.lampLowM, Root.y + 0.62f * n.lampNeckM)), w.z * out1 - w.x * shift);
        }
        static readonly float[] first = { 110f, 85f, 60f, 35f, 10f }, last = { 60f, 35f, 10f, -15f, -40f, -65f, -88f }, aside = { 0f, -25f, 25f, -50f, 50f, -80f, 80f, -115f, 115f, 155f };
        static Vector3 Beside(Vector3 w, Vector2 deg) => deg.sqrMagnitude < 1e-6f ? w : Of(Turn(w) + deg);
        void Pick(Vector3 prey, ShepherdNumbers n, in NeckPose pose)
        {
            float off = Biased(prey, n); var to = Beside(Place(prey, n, pose), prey, off, n); var eyes = Eyes(prey, n); bool before = off > 0f; float yaw = Mathf.Atan2(prey.x - Root.x, prey.z - Root.z), best = float.MaxValue, len = n.lampNeckM / Joints; Vector3 bestAt = headTo, was = headTo; var look = eye; bool any = false;
            for (int a = 0; a < aside.Length; a++) for (int b = 0; b < first.Length; b++) for (int c = 0; c < last.Length; c++)
            {
                if (Mathf.Abs(last[c] - first[b]) > (Joints - 1) * n.lampJointDeg * 0.95f) continue; Arc(trial, yaw + aside[a] * Mathf.Deg2Rad, first[b], last[c]); var h = Root; for (int i = 0; i < Joints; i++) h += trial[i] * len;
                var s = prey - h; float near = s.magnitude, cost = new Vector3(h.x - to.x, 2f * (h.y - to.y), h.z - to.z).magnitude /* the height is what keeps it on his screen */ + 0.004f * Mathf.Abs(aside[a]) + (set ? 0.5f * (h - was).magnitude : 0f) + 2f * Mathf.Max(0f, 1.8f - near); if (cost >= best) continue; float turn = Vector3.Angle(trial[Joints - 1], near > 0.1f ? s : look); if (turn > n.lampHeadDeg * 0.8f) continue; cost += 0.03f * Mathf.Max(0f, turn - 60f); if (cost >= best) continue; cost += 12f * Mathf.Max(0f, 0.12f - Room(trial, n.lampNeckM)); if (cost >= best) continue;
                cost += 2.5f * Mathf.Clamp01(1f - Sight(h, prey) / 0.25f); if (cost >= best) continue; /* its own iron in its light */ if (before) { cost += 1.5f * off * Mathf.Clamp01(n.lampOffStrength) * InLine(h, eyes, n, out _, out _); if (cost >= best) continue; } /* the lamp between his eyes and its port */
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
