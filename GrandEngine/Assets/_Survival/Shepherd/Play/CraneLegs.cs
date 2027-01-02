using System;
using UnityEngine;

namespace GE.Survival.Shepherd
{
    // THE CRANE'S LEGS ON REAL GROUND. Art's clip moves the body; the feet are set here: a foot that stands stays where it stands, the other swings to the
    // next place on the land. A high step: the foot goes up first and then forward; down: forward first and then down. The hips ride between both feet
    // and never higher than the lower leg can reach. Two bones a leg, the knee bends the way the clip bends it.
    public sealed class CraneLegs
    {
        public const float StrideM = 3.2f, FirstPhase = 49f / 168f; /* Art's heavy walk: two steps of 1.6 m; a foot is in the air for AirShare of them */ const float AirShare = 59f / 168f, AnkleM = 0.22f, HipM = 0.65f, LandM = 0.97f, LiftM = 0.5f, ReachM = 2.3f, Over = 1.6f; /// <summary>Seconds of a step while it stands or turns</summary>
        public float StepS = 0.5f;
        sealed class Foot { public Vector3 At, From, To, Normal = Vector3.up; public float U, Lift, Yaw; public Vector3 Fwd => new Vector3(Mathf.Sin(Yaw * Mathf.Deg2Rad), 0f, Mathf.Cos(Yaw * Mathf.Deg2Rad)); public bool Air, Timed, Set, Even, Tilt; public int Side; }
        readonly Foot[] feet = { new Foot { Side = -1 }, new Foot { Side = 1 } }; readonly Func<Vector3, float, float> ground; float rootY, rootV, dropped, lastDt; bool set;
        /// <summary>A foot came down here; its heel and toe</summary>
        public event Action<Vector3> Stepped; public event Action<Vector3, Vector3> Trod;
        public CraneLegs(Func<Vector3, float, float> groundAt) { ground = groundAt; }
        public Vector3 Sole(int i) => feet[i].At; public bool InAir(int i) => feet[i].Air; public float RootY => rootY;
        /// <summary>m the worst standing sole is off the ground now, and m a leg is too short for its foot (read-outs)</summary>
        public float OffGround { get; private set; } public float TooShort { get; private set; }

        float G(Vector3 at, float y) { at.y = y; return ground(at, Over); }
        // held: how it came down: 0 not yet, 1 along the slope, 2 level over an edge; a foot that stands does not change that, or it would jump
        // what a flat sole rests on at a place: on an even slope it lies along it, over an edge it stays level on the highest part
        float Rest(Vector3 at, float y, Vector3 fwd, out Vector3 normal, int held = 0)
        {
            var right = new Vector3(fwd.z, 0f, -fwd.x); float h = G(at - fwd * 0.4f, y), m = G(at + fwd * 0.2f, y), t = G(at + fwd * 0.8f, y), l = G(at - right * 0.28f, y), r = G(at + right * 0.28f, y); normal = Vector3.up;
            float p = (t - h) / 1.2f, q = (r - l) / 0.56f, line = h + (t - h) / 3f; float steep = held == 1 ? 1.2f : 0.85f; if (held != 2 && Mathf.Abs(p) < steep && Mathf.Abs(q) < steep && Mathf.Abs(m - (h + t) * 0.5f) < (held == 1 ? 0.25f : 0.1f)) { normal = (Vector3.up - fwd * p - right * q).normalized; return Mathf.Max(line, (l + r) * 0.5f - 0.05f); }
            return Mathf.Max(Mathf.Max(h, m), t);
        }
        static float Smooth(float u) { u = Mathf.Clamp01(u); return u * u * (3f - 2f * u); }

        /// <summary>at: where the rules say it is. phase 0..1 of the walk, or below 0 when it does not walk. homeZ: where the clip has each foot, m ahead of its middle</summary>
        public void Step(float dt, Vector3 at, float yaw, float phase, float homeL, float homeR)
        {
            var q = Quaternion.Euler(0f, yaw, 0f); var fwd = q * Vector3.forward; OffGround = 0f; lastDt = dt;
            for (int i = 0; i < 2; i++)
            {
                var f = feet[i]; var home = at + q * new Vector3(f.Side * HipM, 0f, i == 0 ? homeL : homeR);
                if (!f.Set || Flat.Dist(f.At, home) > 3f) { f.Set = true; f.Air = false; f.Yaw = yaw; f.At = home; f.At.y = Rest(home, at.y, fwd, out f.Normal); f.Even = f.Normal != Vector3.up; } // put down somewhere new
                if (phase >= 0f)
                {
                    float u = Mathf.Repeat(phase - (i == 0 ? FirstPhase + 0.5f : FirstPhase), 1f) / AirShare;
                    if (u < 1f) { if (!f.Air) { f.Air = true; f.From = f.At; f.U = 0f; } f.Timed = false; f.U = Mathf.Max(f.U, u); f.To = at + fwd * ((1f - u) * StrideM * AirShare) + q * new Vector3(f.Side * HipM, 0f, LandM); }
                    else if (f.Air) Land(f, fwd); else if (Flat.Dist(f.At, home) > 0.7f) { var d = Flat.Dir(f.At, home) * (Flat.Dist(f.At, home) - 0.7f); f.At += new Vector3(d.x, 0f, d.z); }
                }
                else
                {
                    if (f.Air) f.Timed = true; else if ((Flat.Dist(f.At, home) > 0.25f || Mathf.Abs(Mathf.DeltaAngle(f.Yaw, yaw)) > 20f) && !feet[1 - i].Air) { f.Air = f.Timed = true; f.From = f.At; f.U = 0f; } // it stands or turns: one foot after the other
                    if (f.Air) { f.U += dt / StepS; f.To = home; if (f.U >= 1f) { f.To.y = Rest(f.To, at.y, fwd, out var on); f.Tilt = on != Vector3.up; Land(f, fwd); } }
                }
                if (f.Air) { f.Yaw = yaw; Swing(f, at.y, fwd); } else { float y = Rest(f.At, f.At.y, f.Fwd, out var nm, f.Even ? 1 : 2); f.Normal = Vector3.Slerp(f.Normal, nm, dt * 6f); f.At.y = Mathf.MoveTowards(f.At.y, y, Mathf.Max(0.5f, Mathf.Abs(y - f.At.y) * 5f) * dt); OffGround = Mathf.Max(OffGround, Mathf.Abs(f.At.y - y)); }
            }
            float a = Base(feet[0]), b = Base(feet[1]), want = Mathf.Min((a + b) * 0.5f, Mathf.Min(a, b) + 0.6f); if (!set) { set = true; rootY = want; } rootY = Mathf.SmoothDamp(rootY, want, ref rootV, 0.28f, 10f, Mathf.Max(dt, 1e-4f));
        }
        static float Base(Foot f) => f.Air ? Mathf.Lerp(f.From.y, f.To.y, f.U) : f.At.y;
        void Swing(Foot f, float y, Vector3 fwd)
        {
            f.To.y = Rest(f.To, y, fwd, out var nm); f.Tilt = nm != Vector3.up; float u = Mathf.Clamp01(f.U), rise = f.To.y - f.From.y, e, h, over = Mathf.Max(f.From.y, f.To.y), top = over; for (int k = 1; k < 4; k++) top = Mathf.Max(top, G(Vector3.Lerp(f.From, f.To, k * 0.25f) + fwd * 0.3f, y));
            if (rise > 0.3f) { h = Smooth(u / 0.5f); e = Smooth((u - 0.25f) / 0.75f); } else if (rise < -0.3f) { h = Smooth((u - 0.5f) / 0.5f); e = Smooth(u / 0.7f); } else { h = u; e = u; }
            f.Lift = Mathf.Sin(Mathf.PI * u) * (LiftM * (Mathf.Abs(rise) > 0.3f ? 0.6f : 1f)) + (top - over) * Mathf.Sqrt(Mathf.Sin(Mathf.PI * u)); f.At = new Vector3(Mathf.Lerp(f.From.x, f.To.x, e), Mathf.Lerp(f.From.y, f.To.y, h) + f.Lift, Mathf.Lerp(f.From.z, f.To.z, e)); f.Normal = Vector3.Slerp(f.Normal, u > 0.6f ? nm : Vector3.up, 0.15f);
        }
        void Land(Foot f, Vector3 fwd) { f.Air = f.Timed = false; f.At = f.To; f.Even = f.Tilt; Stepped?.Invoke(f.At); Trod?.Invoke(f.At - fwd * 0.35f, f.At + fwd * 0.75f); }

        /// <summary>After the clip's pose is set: the hips at the height the legs allow, then both legs to their feet</summary>
        public void Pose(Transform root, Transform[] tr, int hips, int legL, int legR, float yaw)
        {
            var p = root.position; p.y = rootY; root.position = p; float drop = 0f;
            for (int i = 0; i < 2; i++) { var hip = tr[i == 0 ? legL : legR].position; var a = Ankle(feet[i]); float h = Flat.Dist(hip, a), v = Mathf.Sqrt(Mathf.Max(0.04f, ReachM * ReachM - h * h)); if (!feet[i].Air) drop = Mathf.Max(drop, hip.y - a.y - v); }
            dropped = Mathf.Max(Mathf.MoveTowards(dropped, drop, 2.5f * lastDt), drop - 0.15f); drop = dropped; // the hips sink, they do not jump
            if (drop > 0f) { p.y -= drop; root.position = p; } TooShort = Mathf.Max(0f, drop - 0.7f);
            Leg(tr, legL, feet[0], yaw); Leg(tr, legR, feet[1], yaw);
        }
        static Vector3 Ankle(Foot f) => f.At + f.Normal * AnkleM;
        static void Leg(Transform[] tr, int thigh, Foot f, float yaw)
        {
            Transform a = tr[thigh], b = tr[thigh + 1], c = tr[thigh + 2]; var hip = a.position; var knee = b.position - hip; var to = Ankle(f) - hip; float la = knee.magnitude, lb = (c.position - b.position).magnitude, d = Mathf.Clamp(to.magnitude, Mathf.Abs(la - lb) + 0.05f, la + lb - 0.01f); var dir = to.normalized; to = dir * d;
            var bend = Vector3.ProjectOnPlane(knee, dir); if (bend.sqrMagnitude < 1e-4f) bend = Vector3.ProjectOnPlane(-(Quaternion.Euler(0f, yaw, 0f) * Vector3.forward), dir); bend.Normalize();
            float x = (la * la - lb * lb + d * d) / (2f * d), y = Mathf.Sqrt(Mathf.Max(0f, la * la - x * x)); a.rotation = Quaternion.FromToRotation(knee, dir * x + bend * y) * a.rotation;
            b.rotation = Quaternion.FromToRotation(c.position - b.position, hip + to - b.position) * b.rotation; c.rotation = Quaternion.FromToRotation(Vector3.up, f.Normal) * Quaternion.Euler(0f, f.Yaw, 0f);
        }
    }
}
