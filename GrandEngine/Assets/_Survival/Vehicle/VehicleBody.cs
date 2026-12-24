using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Vehicle
{
    // VEH-1: one drive model for everything that rolls or slides. A physics body stands on 4 to 8 sprung places that read the game's own ground (firm height, loose snow, what it is made of)
    // instead of rays: the snow under it changes every step and its colliders follow late.
    //   Each place: a spring holds it up, then grip pushes it. Grip wants two things: the engine or brake along the way it points, and no sliding sideways. It gives at most grip x the weight on it.
    //   Turning is one rule for wheels, tracks and skis: the driver asks for a turn rate, and the grip under every place pushes toward it. Too little grip = it slides on by itself.
    //   The hull is a solid box: rocks, posts and walls stop it.
    [RequireComponent(typeof(Rigidbody))]
    public sealed class VehicleBody : MonoBehaviour
    {
        public sealed class Place
        {
            public Vector3 At;              // on the vehicle; y = 0 is the ground it stands on when level
            public bool Pulls, Steers;
            public float HalfWide;          // the width of its mark in the snow, half, m
            public bool Down;               // it touches
            public float Load, Give;        // N on it; how far it is pushed in, m
            public float Loose, SinkM;      // loose snow here, how much of it it sinks through, m
            public GroundKind Kind; public bool OnSnow;
            public Vector3 Point, Normal = Vector3.up;
            public Vector2 Stick;           // how far the grip is stretched: x sideways, y along, m
            public Transform Shown;
        }

        public VehicleSpec S { get; private set; }
        public GroundData Ground;
        public Rigidbody Rb { get; private set; }
        public BoxCollider Hull { get; private set; }
        public readonly List<Place> Places = new List<Place>();
        // the driver
        public float Throttle, Steer;       // -1..1
        public bool Brake;
        /// <summary>Nobody at the wheel: the brake is on</summary>
        public bool Parked = true;
        /// <summary>It rolls freely, whoever drives (the towed sledge)</summary>
        public bool Free;
        /// <summary>Off, W and S do nothing: it only rolls, steers and brakes (VehicleEngine switches it)</summary>
        public bool EngineOn = true;

        // read-outs
        public float Speed { get; private set; }        // along the way it points, m/s
        public float SideSpeed { get; private set; }
        public float DownShare { get; private set; }    // share of the places that touch
        public float LooseNow { get; private set; }
        public bool Spinning { get; private set; }      // the engine wants more than the grip gives
        public bool Sliding { get; private set; }       // sideways grip is used up
        public string On { get; private set; } = "-";
        public float SlopeDeg => Mathf.Asin(Mathf.Clamp(transform.forward.y, -1f, 1f)) * Mathf.Rad2Deg;
        public bool Upright => transform.up.y > 0.35f;
        public float SteerNow => steerNow;
        public Vector3 HitchBack => new Vector3(0f, 0.3f, -S.lengthM * 0.5f);
        public const float HeadRoomM = 1.45f; // the stand-in's head over his seat, and a little air
        public bool Roofed => S.runs == Runs.Wheels || S.runs == Runs.Tracks;
        public Vector3 Seat => Roofed ? new Vector3(0f, Mathf.Max(0.1f, Mathf.Min(S.seatM, S.heightM - HeadRoomM)), S.lengthM * 0.12f) : new Vector3(0f, S.seatM, -S.lengthM * 0.12f);

        const float Gravity = 9.81f, StickHz = 2.2f, SlipPerS = 14f;
        float steerNow, sinceDriven;

        public void Set(VehicleSpec spec)
        {
            S = spec;
            Rb = GetComponent<Rigidbody>();
            Rb.mass = spec.massKg;
            Rb.interpolation = RigidbodyInterpolation.Interpolate;
            Rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            Rb.solverIterations = 20;
            Rb.solverVelocityIterations = 6;
            Rb.linearDamping = 0f;
            Rb.angularDamping = 0.2f;
            Rb.maxAngularVelocity = 6f;
            Rb.automaticCenterOfMass = false;
            Rb.automaticInertiaTensor = false;
            Rb.centerOfMass = new Vector3(0f, spec.weightUpM, 0f);
            // a little more than the bare box has: the springs at its corners stay calm at 50 steps a second
            float l = spec.lengthM * 1.2f, w = spec.widthM * 1.4f, h = Mathf.Max(spec.heightM, spec.weightUpM * 2f) * 1.2f, m = spec.massKg / 12f;
            Rb.inertiaTensor = new Vector3(m * (l * l + h * h), m * (l * l + w * w), m * (w * w + h * h));
            Rb.inertiaTensorRotation = Quaternion.identity;
            if (!Hull)
            {
                Hull = gameObject.AddComponent<BoxCollider>();
                Hull.sharedMaterial = new PhysicsMaterial("vehicle hull") { dynamicFriction = 0.15f, staticFriction = 0.15f, bounciness = 0f, frictionCombine = PhysicsMaterialCombine.Minimum, bounceCombine = PhysicsMaterialCombine.Minimum };
                SolidBodies.Add(Hull);
            }
            float top = Mathf.Max(spec.heightM, spec.bellyM + 0.2f);
            Hull.size = new Vector3(spec.widthM, top - spec.bellyM, spec.lengthM);
            Hull.center = new Vector3(0f, (top + spec.bellyM) * 0.5f, 0f);
            MakePlaces();
        }

        void OnEnable() { if (Hull) SolidBodies.Add(Hull); }
        void OnDisable() => SolidBodies.Remove(Hull);
        void MakePlaces()
        {
            var old = Places.Count;
            Places.Clear();
            float x = S.widthM * 0.5f, z = S.lengthM * 0.5f;
            void Add(float px, float pz, bool pulls, bool steers, float half) => Places.Add(new Place { At = new Vector3(px, 0f, pz), Pulls = pulls, Steers = steers, HalfWide = half });
            switch (S.runs)
            {
                case Runs.Wheels:
                    foreach (float s in new[] { -1f, 1f }) { Add(s * x * 0.85f, z * 0.68f, true, true, 0.2f); Add(s * x * 0.85f, -z * 0.68f, true, false, 0.2f); }
                    break;
                case Runs.Tracks:
                    foreach (float s in new[] { -1f, 1f }) for (int k = 0; k < 4; k++) Add(s * x * 0.75f, Mathf.Lerp(z * 0.85f, -z * 0.85f, k / 3f), true, false, Mathf.Clamp(x * 0.25f, 0.15f, 0.5f));
                    break;
                case Runs.SkisAndTrack:
                    foreach (float s in new[] { -1f, 1f }) { Add(s * x * 0.85f, z * 0.7f, false, true, 0.12f); Add(s * 0.2f, -z * 0.1f, true, false, 0.2f); Add(s * 0.2f, -z * 0.85f, true, false, 0.2f); }
                    break;
                default:
                    foreach (float s in new[] { -1f, 1f }) for (int k = 0; k < 3; k++) Add(s * x * 0.8f, Mathf.Lerp(z * 0.85f, -z * 0.85f, k / 2f), false, false, 0.12f);
                    break;
            }
        }

        // what holds a place up at (x, z): the firm ground, and as much of the loose snow as it does not sink through
        float Top(float x, float z, float sinkShare) => Ground.FirmHeight(x, z) + Ground.LooseDepth(x, z) * (1f - sinkShare);

        // the ground's points are half a metre apart, so bumps under about a metre are solid objects: a place also stands on one it can roll over (lower than the belly)
        static readonly RaycastHit[] hits = new RaycastHit[12];
        bool Solid(Vector3 p, out RaycastHit best)
        {
            best = default;
            float up = S.bellyM + 0.1f, low = float.MaxValue;
            int n = Physics.RaycastNonAlloc(p + Vector3.up * up, Vector3.down, hits, up + S.travelM, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++)
            {
                var c = hits[i].collider;
                if (hits[i].distance >= low || c.attachedRigidbody || c is CharacterController || c.GetComponentInParent<GroundChunks>()) continue;
                low = hits[i].distance;
                best = hits[i];
            }
            return low < float.MaxValue;
        }

        /// <summary>Puts it on the ground at (x, z), standing still, tilted as the ground is</summary>
        public void Put(Vector3 at, float yaw)
        {
            float r = 0.6f;
            var n = new Vector3(Ground.FirmHeight(at.x - r, at.z) - Ground.FirmHeight(at.x + r, at.z), 2f * r, Ground.FirmHeight(at.x, at.z - r) - Ground.FirmHeight(at.x, at.z + r)).normalized;
            var fwd = Vector3.ProjectOnPlane(Quaternion.Euler(0f, yaw, 0f) * Vector3.forward, n).normalized;
            var p = new Vector3(at.x, Top(at.x, at.z, S.sink) + 0.05f, at.z);
            var q = Quaternion.LookRotation(fwd, n);
            transform.SetPositionAndRotation(p, q);
            Rb.position = p;
            Rb.rotation = q;
            Still();
        }
        public void Still()
        {
            Rb.linearVelocity = Vector3.zero;
            Rb.angularVelocity = Vector3.zero;
            steerNow = 0f;
            foreach (var c in Places) c.Stick = Vector2.zero;
        }
        /// <summary>R: back on its feet where it lies</summary>
        public void Right()
        {
            var f = Vector3.ProjectOnPlane(transform.forward, Vector3.up);
            if (f.sqrMagnitude < 0.01f) f = Vector3.ProjectOnPlane(transform.up, Vector3.up);
            var p = transform.position;
            float high = p.y;
            Put(p, Quaternion.LookRotation(f).eulerAngles.y);
            // on something solid (a block, a rock): stay on it
            var q = transform.position;
            if (high > q.y + 0.4f) { q.y = high + 0.4f; transform.position = q; Rb.position = q; }
        }

        void FixedUpdate()
        {
            if (S == null || Ground == null || Rb.isKinematic) return;
            float dt = Time.fixedDeltaTime;
            var up = transform.up;
            var v0 = Rb.linearVelocity;
            Speed = Vector3.Dot(v0, transform.forward);
            SideSpeed = Vector3.Dot(v0, transform.right);
            float share = Mathf.Clamp01(Mathf.Abs(Speed) / Mathf.Max(0.5f, S.topMs));
            steerNow = Mathf.MoveTowards(steerNow, Mathf.Clamp(Steer, -1f, 1f), S.steerS <= 0.01f ? 2f : dt / S.steerS);

            // ---- the springs ----
            float sinkShare = Mathf.Clamp01(S.sink * (1f - S.lift * share));
            float w2 = 2f * Mathf.PI * S.springHz; w2 *= w2;
            float mi = S.massKg / Places.Count, stand = mi * Gravity;
            int down = 0;
            float all = 0f, pulling = 0f, loose = 0f;
            var nSum = Vector3.zero;
            bool standing = up.y > 0.25f;
            foreach (var c in Places)
            {
                var p = transform.TransformPoint(c.At);
                c.Down = false;
                c.Load = 0f;
                if (!standing || !Ground.Contains(p.x, p.z)) { c.Stick = Vector2.zero; c.Give = -S.travelM; continue; }
                float h = Top(p.x, p.z, sinkShare);
                const float r = 0.35f;
                bool solid = Solid(p, out var rock) && rock.point.y > h;
                c.Normal = new Vector3(Top(p.x - r, p.z, sinkShare) - Top(p.x + r, p.z, sinkShare), 2f * r, Top(p.x, p.z - r, sinkShare) - Top(p.x, p.z + r, sinkShare)).normalized;
                c.Loose = Ground.LooseDepth(p.x, p.z);
                c.SinkM = c.Loose * sinkShare;
                Ground.Nearest(p.x, p.z, out int gi, out int gj);
                c.Kind = Ground.KindAt(gi, gj);
                c.OnSnow = Ground.SnowDepth(p.x, p.z) > 0.03f;
                if (solid)
                {
                    h = rock.point.y;
                    c.Normal = Vector3.Slerp(Vector3.up, rock.normal, 0.7f);
                    c.Loose = c.SinkM = 0f;
                    c.Kind = GroundKind.Rock;
                    c.OnSnow = false;
                }
                float give = (h - p.y) * c.Normal.y;
                c.Give = Mathf.Max(give, -S.travelM);
                var v = Rb.GetPointVelocity(p);
                float force = stand + mi * w2 * give - mi * 2f * S.damping * Mathf.Sqrt(w2) * Vector3.Dot(v, c.Normal);
                if (give > S.travelM) force += mi * w2 * 5f * (give - S.travelM);
                if (give < -S.travelM) force = 0f;
                force = Mathf.Clamp(force, 0f, stand * 9f);
                if (force <= 0f) { c.Stick = Vector2.zero; continue; }
                c.Down = true;
                c.Load = force;
                c.Point = p;
                down++;
                all += force;
                if (c.Pulls) pulling += force;
                loose += c.Loose;
                nSum += c.Normal;
            }
            DownShare = (float)down / Places.Count;
            LooseNow = down > 0 ? loose / down : 0f;
            Spinning = Sliding = false;

            // ---- what the driver asks for ----
            float gas = Parked || !EngineOn ? 0f : Mathf.Clamp(Throttle, -1f, 1f);
            bool against = gas * Speed < 0f && Mathf.Abs(Speed) > 0.6f; // S while it rolls forward is the brake
            bool still = Mathf.Abs(gas) < 0.05f && Mathf.Abs(Speed) < 0.35f && Mathf.Abs(steerNow * S.turnOnSpot) < 0.05f;
            bool hold = !Free && (Brake || Parked || against || still);
            float topNow = gas < 0f ? S.topMs * S.reverse : S.topMs, r1 = Mathf.Clamp01(Mathf.Abs(Speed) / Mathf.Max(0.3f, topNow));
            float engine = hold ? 0f : S.engineN * gas * (gas * Speed > 0f ? 1f - r1 * r1 : 1f);
            float moving = Mathf.Lerp(Mathf.Clamp01(Mathf.Abs(Speed) / 2f), 1f, S.turnOnSpot);
            float turn = Parked || Free ? 0f : steerNow * Mathf.Lerp(S.turnSlow, S.turnFast, share) * Mathf.Deg2Rad * moving * (Speed < -0.3f && S.turnOnSpot < 0.5f ? -1f : 1f);
            var about = transform.TransformPoint(new Vector3(0f, 0f, S.turnAbout * S.lengthM));

            // ---- the grip ----
            float ks = Mathf.Pow(2f * Mathf.PI * StickHz, 2f);
            foreach (var c in Places)
            {
                if (!c.Down) continue;
                var fwd = Vector3.ProjectOnPlane(transform.forward, c.Normal).normalized;
                var side = Vector3.Cross(c.Normal, fwd);
                var want = Vector3.Cross(up * turn, c.Point - about);
                var v = Rb.GetPointVelocity(c.Point) - want;
                float vf = Vector3.Dot(v, fwd), vs = Vector3.Dot(v, side), m = Mathf.Min(c.Load / Gravity, mi * 2f);
                float grip = c.OnSnow ? S.gripSnow : c.Kind == GroundKind.Ice ? S.gripIce : S.gripRock;
                float gripSide = c.OnSnow ? S.sideSnow : c.Kind == GroundKind.Ice ? S.sideIce : S.sideRock;
                // sideways: a stretched spring that lets go as it rolls on, and past its most it slides
                float maxS = Mathf.Max(1f, gripSide * c.Load);
                c.Stick.x += (vs - Mathf.Abs(vf) / 0.4f * c.Stick.x) * dt;
                c.Stick.x = Mathf.Clamp(c.Stick.x, -maxS / (m * ks), maxS / (m * ks));
                float fs = -m * (ks * c.Stick.x + SlipPerS * vs);
                if (Mathf.Abs(fs) > maxS) { fs = Mathf.Sign(fs) * maxS; if (Mathf.Abs(vs) > 0.8f) Sliding = true; }
                // along: the engine, or the brake that also holds it on a slope
                float ff = 0f;
                if (hold)
                {
                    float maxF = Mathf.Max(1f, Mathf.Min(grip, Parked ? Mathf.Max(S.brake, grip) : S.brake) * c.Load);
                    c.Stick.y = Mathf.Abs(vf) < 0.6f ? Mathf.Clamp(c.Stick.y + vf * dt, -maxF / (m * ks), maxF / (m * ks)) : 0f;
                    ff = Mathf.Clamp(-m * (ks * c.Stick.y + SlipPerS * vf), -maxF, maxF);
                }
                else
                {
                    c.Stick.y = 0f;
                    if (c.Pulls && pulling > 1f)
                    {
                        // the places that pull use the grip of the whole weight, so "grip" means the same for wheels, tracks and skis
                        float most = grip * c.Load * (all / pulling), ask = engine * (c.Load / pulling);
                        if (Mathf.Abs(ask) > most) { ask = Mathf.Sign(ask) * most; Spinning = true; }
                        ff = ask;
                    }
                    if (!Free && Mathf.Abs(gas) < 0.05f) ff -= Mathf.Clamp(vf / 0.3f, -1f, 1f) * S.coast * c.Load;
                }
                // both at once share one grip
                float maxAlong = Mathf.Max(1f, grip * c.Load * (hold || pulling <= 1f ? 1f : all / pulling));
                float used = Mathf.Sqrt(ff / maxAlong * (ff / maxAlong) + fs / maxS * (fs / maxS));
                if (used > 1f) { ff /= used; fs /= used; }
                // the drag of the ground and of the snow it ploughs through
                float real = Vector3.Dot(Rb.GetPointVelocity(c.Point), fwd);
                ff -= Mathf.Clamp(real / 0.25f, -1f, 1f) * (S.drag + S.snowDrag * c.Loose) * c.Load;
                Rb.AddForceAtPosition(c.Normal * c.Load + fwd * ff + side * fs, c.Point);
            }

            // ---- it helps itself upright ----
            if (S.upright > 0f && down > 0)
            {
                var n = nSum.normalized;
                var lean = Vector3.Cross(up, n);
                var spin = Rb.angularVelocity - up * Vector3.Dot(Rb.angularVelocity, up);
                Rb.AddTorque((lean * 30f - spin * 4f) * S.upright, ForceMode.Acceleration);
            }
            On = down == 0 ? "in the air" : Name(Places.Find(c => c.Down));
        }
        static string Name(Place c) => c.OnSnow ? c.Loose > 0.05f ? $"loose snow {c.Loose * 100f:0} cm, in it {c.SinkM * 100f:0} cm" : "packed snow" : c.Kind == GroundKind.Ice ? "ICE" : c.Kind == GroundKind.Rock ? "rock" : "bare ground";
    }
}
