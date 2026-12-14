using UnityEngine;

namespace GE.Survival.Hold
{
    // HOLD-B: no physics while held. The piece is kinematic and placed by rules every step; physics takes it back on release.
    //   torch (a light piece taken near an end, HOLD-A3's rule): the hand holds the angle: the far end torchUpDeg above level and
    //     torchOutDeg out from ahead, following a turn of the body at torchTurnDeg a second; looking down brings it level.
    //   carried (up to dragFromKg): the grip follows the hand on a critically damped spring whose stiffness and top acceleration
    //     fall with the mass (the arms' maxPullN), so a stick snaps to the hand and a log heaves late. The piece lies as it was
    //     taken, turned with the hands, level, except the droop rule: when the weight's lever about the grip is more than the
    //     wrists can twist (maxLevelNm) the free end hangs, up to DroopMaxDeg. No part goes into the ground.
    //   dragged (heavier): the grip goes to the hands; the far end is towed on the ground along the line to the grip (a tow rope
    //     of the piece's own reach): walking straight pulls it straight, turning swings it round behind, a ramp lifts it. What
    //     the hands lift is the lever share of the weight (the same rule as A's pin).
    // Cons: nothing it carries can hit anything (a kinematic piece shoves other pieces aside and passes through the ground
    // between the points checked); no slip; no swing of its own.
    public sealed class SlideHold : IHoldMover
    {
        readonly HoldSettings s;
        public SlideHold(HoldSettings settings) { s = settings; }
        public void Shift(Vector3 d) { grip += d; far += d; PointAt += d; } // TERRAIN-1b: the world moved by d
        public string Name => "B: slide hold (rules, no physics while held)";
        public HoldPiece Piece { get; private set; }
        public float LiftKg { get; private set; }
        public Vector3 GripPoint => Piece ? grip : Vector3.zero;
        // the rig sets these each step: the hands' facing (deg), the bend to set down (0..1), the firm ground's height
        public float HandYaw = float.NaN, TorchBend;
        public System.Func<float, float, float> GroundY;
        public bool Torch { get; private set; }
        // the torch's line off the one the hand wants now (the rule follows it exactly unless the ground is in the way), deg
        public float TorchErrDeg { get; private set; }
        // HOLD-FEEL 5 (the rig sets these each step): pointing, the tip of a torch-held piece turns toward PointAt instead of the
        // torch angle; PointErrDeg = its line off the one to PointAt (more only where the ground is in the way, or while it turns)
        public bool Pointing; public Vector3 PointAt;
        public float PointErrDeg { get; private set; }
        Vector3 pointDir, lastToward; bool wasPointing;
        public const float DroopMaxDeg = 55f;
        public const float TrailDegPerM = 45f;

        float along, yawOff, torchYaw; Vector3 grip, vel, far; bool drag, shove, travel;
        // a take's grip still on its way to the hands (HOLD-FEEL 9 takeTravelMS)
        public bool Travelling => Piece && travel;

        public bool Grab(HoldPiece p, Vector3 point)
        {
            if (!p || p.Held) return false;
            p.Thaw(); Piece = p; p.Held = true;
            p.Body.isKinematic = true; p.Col.sharedMaterial = HoldPiece.HeldWood;
            var on = p.NearestOnAxis(point); along = p.transform.InverseTransformPoint(on).y; grip = on; vel = Vector3.zero; travel = true;
            drag = p.Mass > s.dragFromKg;
            far = along >= 0f ? p.A : p.B;
            // a heavy piece taken away from its ends cannot be lifted there: it stays on the ground and is shoved along
            shove = drag && p.LengthM * 0.5f - Mathf.Abs(along) > p.LengthM * 0.25f;
            Torch = !drag && PhysicsHold.IsTorch(p.Mass, p.LengthM, p.LengthM * 0.5f - Mathf.Abs(along), s.torchMaxKg);
            yawOff = float.IsNaN(HandYaw) ? 0f : Mathf.DeltaAngle(HandYaw, PhysicsHold.FlatYaw(p.Axis));
            torchYaw = float.IsNaN(HandYaw) ? PhysicsHold.FlatYaw(p.Axis) : HandYaw; TorchErrDeg = 0f;
            LiftKg = shove ? 0f : drag ? PhysicsHold.LeverLiftKg(p.Mass, p.LengthM * 0.5f, p.LengthM * 0.5f + Mathf.Abs(along)) : p.Mass;
            return true;
        }

        // how fast the grip follows, Hz: a light piece at twice the arms' spring, a heavy one at 0.6 of it (pure; tested)
        public static float FollowHz(HoldSettings s, float kg) => s.springHz * Mathf.Clamp(Mathf.Sqrt(4f / Mathf.Max(0.01f, kg)), 0.6f, 2f);
        // the droop of the free end, deg: none while the wrists can hold the lever, more as the lever outgrows them (pure; tested)
        public static float DroopDeg(HoldSettings s, float kg, float leverM)
        {
            float need = kg * 9.81f * Mathf.Abs(leverM); if (need <= s.maxLevelNm) return 0f;
            return DroopMaxDeg * Mathf.Clamp01(1f - s.maxLevelNm / need);
        }

        public void Carry(Vector3 hand, Vector3 handVel, float dt)
        {
            if (!Piece || dt <= 0f) return;
            var p = Piece; float kg = drag ? Mathf.Max(1f, LiftKg) : p.Mass;
            // the grip: a critically damped follow, its acceleration capped by the arms' pull over the mass
            float w = 2f * Mathf.PI * FollowHz(s, kg);
            var acc = w * w * (hand - grip) + 2f * w * (handVel - vel);
            float amax = s.maxPullN / Mathf.Max(0.5f, kg);
            if (acc.sqrMagnitude > amax * amax) acc = acc.normalized * amax;
            vel += acc * dt;
            // HOLD-FEEL 9: on its way from where it lay to the hands the piece moves no faster than takeTravelMS (a kinematic
            // grip swept fast through a pile flings what it meets); the cap ends once the grip has reached the hands
            if (travel) { if (vel.sqrMagnitude > s.takeTravelMS * s.takeTravelMS) vel = vel.normalized * s.takeTravelMS; if ((hand - grip).sqrMagnitude < 0.01f) travel = false; }
            grip += vel * dt;
            float gy = Ground(grip); if (grip.y < gy + p.RadiusM) { grip.y = gy + p.RadiusM; if (vel.y < 0f) vel.y = 0f; }

            // toward = from the grip toward the far end, unit
            Vector3 toward;
            if (shove)
            {
                // shoved along on the ground, lying as it lies: the grip stays at the piece's own height over the ground
                var lie = Flat(p.Axis); var c = grip - lie * along; float cy = Mathf.Max(Ground(c), Mathf.Max(Ground(c + lie * p.LengthM * 0.5f), Ground(c - lie * p.LengthM * 0.5f))) + p.RadiusM;
                grip.y = cy; if (vel.y > 0f) vel.y = 0f; LiftKg = 0f;
                p.Body.MovePosition(new Vector3(c.x, cy, c.z)); p.Body.MoveRotation(Quaternion.FromToRotation(p.transform.up, lie) * p.transform.rotation);
                return;
            }
            if (drag)
            {
                float reach = p.LengthM * 0.5f + Mathf.Abs(along);
                var flat = new Vector3(far.x - grip.x, 0f, far.z - grip.z); if (flat.sqrMagnitude < 1e-6f) flat = Flat(-p.transform.up); flat.Normalize();
                // walking, the hands swing the trunk round to trail straight behind, as fast as its far end can be dragged sideways
                // (TrailDegPerM of turn per metre walked): walked into, it comes round behind within a few metres
                var mv = new Vector3(vel.x, 0f, vel.z); float sp = mv.magnitude;
                if (sp > 0.05f)
                {
                    var behind = -mv / sp; float off = Vector3.SignedAngle(flat, behind, Vector3.up);
                    float turn = Mathf.Min(Mathf.Abs(off), TrailDegPerM * sp * dt) * Mathf.Sign(off);
                    flat = Quaternion.AngleAxis(turn, Vector3.up) * flat;
                }
                for (int k = 0; k < 3; k++)
                {
                    float fy = Ground(far) + p.RadiusM; float dy = Mathf.Clamp(fy - grip.y, -reach * 0.95f, reach * 0.95f);
                    float fl = Mathf.Sqrt(reach * reach - dy * dy);
                    far = new Vector3(grip.x + flat.x * fl, grip.y + dy, grip.z + flat.z * fl);
                }
                toward = (far - grip).normalized;
                LiftKg = Mathf.Lerp(LiftKg, PhysicsHold.PinnedLiftKg(p, grip, GroundY), 1f - Mathf.Exp(-dt * 6f));
            }
            else if (Torch && !float.IsNaN(HandYaw) && Pointing)
            {
                var want = PointAt - grip; want = want.sqrMagnitude > 1e-4f ? want.normalized : lastToward;
                if (!wasPointing) pointDir = lastToward.sqrMagnitude > 0.5f ? lastToward : want;
                pointDir = Vector3.RotateTowards(pointDir, want, s.pointTurnDeg * Mathf.Deg2Rad * dt, 0f);
                toward = Clear(p, pointDir, 0f, true);
                PointErrDeg = Vector3.Angle(toward, want); TorchErrDeg = 0f;
                torchYaw = PhysicsHold.FlatYaw(toward);
                LiftKg = p.Mass;
            }
            else if (Torch && !float.IsNaN(HandYaw))
            {
                torchYaw = Mathf.MoveTowardsAngle(torchYaw, HandYaw, s.torchTurnDeg * dt);
                var want = Quaternion.Euler(-s.torchUpDeg * (1f - TorchBend), torchYaw + s.torchOutDeg * (1f - TorchBend), 0f) * Vector3.forward;
                toward = Clear(p, want, 0f);
                TorchErrDeg = Vector3.Angle(toward, want);
                LiftKg = p.Mass;
            }
            else
            {
                // level along the hands' facing (as taken), the free end drooping by the lever rule
                float yaw = (float.IsNaN(HandYaw) ? PhysicsHold.FlatYaw(p.Axis) : HandYaw + yawOff) * Mathf.Deg2Rad;
                var d = new Vector3(Mathf.Sin(yaw), 0f, Mathf.Cos(yaw));
                var cur = Flat(p.transform.position - grip); if (Mathf.Abs(along) < 1e-3f) cur = Flat(p.Axis);
                if (Vector3.Dot(d, cur) < 0f) d = -d;
                float droop = DroopDeg(s, p.Mass, along);
                toward = Clear(p, Quaternion.AngleAxis(droop, Vector3.Cross(Vector3.up, d)) * d, droop);
                LiftKg = p.Mass;
            }
            wasPointing = Pointing && Torch && !drag; lastToward = toward;
            // the piece's own axis: +up points from A to B; the grip sits at local y = along
            var up = along >= 0f ? -toward : toward;
            if (Mathf.Abs(along) < 1e-3f) up = toward;
            var rot = Quaternion.FromToRotation(p.transform.up, up) * p.transform.rotation;
            p.Body.MovePosition(grip - up * along); p.Body.MoveRotation(rot);
        }

        // the line toward the far end, lifted (in steps) until the whole piece is clear of the ground
        // fine (HOLD-FEEL 5, pointing): after the 8 deg steps, halve back toward the last line that touched, so the tip can rest
        // on the ground instead of up to 8 deg above it
        Vector3 Clear(HoldPiece p, Vector3 want, float droopDeg, bool fine = false)
        {
            var dir = want.normalized; float reach = p.LengthM * 0.5f + Mathf.Abs(along), back = p.LengthM * 0.5f - Mathf.Abs(along);
            float Lo(Vector3 d)
            {
                var e1 = grip + d * reach; var e0 = grip - d * back; var c = grip + d * (reach - p.LengthM * 0.5f);
                return Mathf.Min(e1.y - Ground(e1), Mathf.Min(e0.y - Ground(e0), c.y - Ground(c))) - p.RadiusM;
            }
            var touched = Vector3.zero;
            for (int k = 0; k < 8; k++)
            {
                if (Lo(dir) >= 0f)
                {
                    if (fine && touched != Vector3.zero)
                        for (int i = 0; i < 5; i++) { var m = Vector3.Slerp(touched, dir, 0.5f); if (Lo(m) >= 0f) dir = m; else touched = m; }
                    break;
                }
                touched = dir;
                // tip the far end up 8 deg at a time
                var flat = Flat(dir); float el = Mathf.Asin(Mathf.Clamp(dir.y, -1f, 1f)) * Mathf.Rad2Deg + 8f;
                dir = Quaternion.AngleAxis(-Mathf.Min(el, 80f), Vector3.Cross(Vector3.up, flat).normalized) * flat;
            }
            return dir;
        }

        public void Release(Vector3 handVel)
        {
            if (!Piece) return;
            var p = Piece; var b = p.Body;
            b.isKinematic = false; p.Col.sharedMaterial = HoldPiece.Wood;
            b.linearVelocity = drag ? Vector3.zero : handVel; b.angularVelocity = Vector3.zero; b.WakeUp();
            p.Held = false; p.ReleasedAt = Time.time; Piece = null; LiftKg = 0f; vel = Vector3.zero; Torch = false;
        }

        float Ground(Vector3 at) => GroundY != null ? GroundY(at.x, at.z) : -1e4f;
        static Vector3 Flat(Vector3 v) { v.y = 0f; return v.sqrMagnitude > 1e-8f ? v.normalized : Vector3.forward; }
    }
}
