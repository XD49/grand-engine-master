using UnityEngine;

namespace GE.Survival.Hold
{
    // HOLD-A seam: how a held piece follows the hand. The rig owns F (grab/release), the hand point and Tab (which mover).
    // HOLD-A = PhysicsHold (a capped spring at the grabbed point); HOLD-B (Coder 3) plugs in its own mover here.
    public interface IHoldMover
    {
        string Name { get; }
        HoldPiece Piece { get; }
        // take the piece at this world point (the crosshair hit); false = refused
        bool Grab(HoldPiece p, Vector3 point);
        // one physics step: the hand is at hand, moving at handVel (m/s)
        void Carry(Vector3 hand, Vector3 handVel, float dt);
        // let go; the piece leaves with the hand's velocity at the grabbed point
        void Release(Vector3 handVel);
        // what the hands lift now, kg (the walker carries it as a load)
        float LiftKg { get; }
        // the grabbed point, world (null piece = hand)
        Vector3 GripPoint { get; }
    }

    [System.Serializable]
    public sealed class HoldSettings
    {
        [Tooltip("the hands' strongest pull, N (both hands, short of a strain). A 120 kg trunk needs ~590 N at one end, ~1180 N in the middle")]
        public float maxPullN = 700f;
        [Tooltip("spring natural frequency, Hz: how stiffly the grabbed point follows the hand")]
        public float springHz = 2.2f;
        [Tooltip("damping ratio of the spring (1 = critical)")]
        public float damping = 0.9f;
        [Tooltip("the grip slips when the grabbed point stays this far from the hand, m (over the rig's 1 m tether plus a lifted end)")]
        public float slipM = 1.8f;
        [Tooltip("...for this long, s")]
        public float slipS = 0.6f;
        [Tooltip("angular damping on a held piece (it still swings; it does not spin forever)")]
        public float heldAngularDamping = 1.5f;
        [Tooltip("the hands' strongest twist to keep a held piece level, N m (two hands ~0.3 m apart). A 3 kg branch by its end needs ~30, a 15 kg log ~75 (it droops), a trunk ~2400 (it drags)")]
        public float maxLevelNm = 60f;
        [Tooltip("how stiffly the hands level the piece, Hz")]
        public float levelHz = 1.5f;
    }

    // HOLD-A: the piece is a free rigidbody pulled at the grabbed point toward the hand by a damped spring whose force is capped
    // (maxPullN). Light pieces follow and swing; a heavy one is only lifted where the cap allows (a trunk by its end, the other
    // end dragging). Turning and walking swing it, because the pull acts at one point, not at the centre.
    public sealed class PhysicsHold : IHoldMover
    {
        readonly HoldSettings s;
        public PhysicsHold(HoldSettings settings) { s = settings; }
        public string Name => "A: physics hold (spring at the grip, capped pull)";
        public HoldPiece Piece { get; private set; }
        Vector3 local; float far, angWas; public float LiftKg { get; private set; }
        public bool Slipped { get; private set; }
        public Vector3 GripPoint => Piece ? Piece.transform.TransformPoint(local) : Vector3.zero;

        public bool Grab(HoldPiece p, Vector3 point)
        {
            if (!p || p.Held) return false;
            p.Thaw(); Piece = p; p.Held = true; Slipped = false; far = 0f;
            local = p.transform.InverseTransformPoint(p.NearestOnAxis(point));
            angWas = p.Body.angularDamping; p.Body.angularDamping = s.heldAngularDamping; p.Body.WakeUp();
            return true;
        }

        // the pull at the grip (pure; tested): a damped spring on the gap, scaled by the piece's mass, capped
        public static Vector3 Pull(Vector3 gap, Vector3 relVel, float massKg, float hz, float zeta, float capN)
        {
            float w = 2f * Mathf.PI * hz;
            var f = massKg * (w * w * gap + 2f * zeta * w * relVel);
            return f.sqrMagnitude > capN * capN ? f.normalized * capN : f;
        }

        public void Carry(Vector3 hand, Vector3 handVel, float dt)
        {
            if (!Piece) return;
            var b = Piece.Body; var g = GripPoint;
            var gap = hand - g; var rel = handVel - b.GetPointVelocity(g);
            // the spring sees the whole mass at the grip, plus the weight it has to hold (else a heavy piece sags under the hand)
            var f = Pull(gap, rel, b.mass, s.springHz, s.damping, float.MaxValue) + Vector3.up * (b.mass * -Physics.gravity.y * 0.5f);
            if (f.sqrMagnitude > s.maxPullN * s.maxPullN) f = f.normalized * s.maxPullN;
            b.AddForceAtPosition(f, g, ForceMode.Force);
            LiftKg = Mathf.Lerp(LiftKg, Mathf.Clamp(f.y / -Physics.gravity.y, 0f, b.mass), 1f - Mathf.Exp(-dt * 6f));
            // the hands keep the piece level (across the body as it was taken), within what a grip can twist
            b.AddTorque(Level(Piece.Axis, b.angularVelocity, b.inertiaTensor.x, s.levelHz, s.damping, s.maxLevelNm), ForceMode.Force);
            far = gap.magnitude > s.slipM ? far + dt : 0f;
            if (far > s.slipS) { Slipped = true; Release(handVel); }
        }

        // the twist that tips a piece's axis back to level (pure; tested): a damped spring on the tilt, capped
        public static Vector3 Level(Vector3 axis, Vector3 angVel, float inertia, float hz, float zeta, float capNm)
        {
            var flat = new Vector3(axis.x, 0f, axis.z); if (flat.sqrMagnitude < 1e-4f) flat = Vector3.forward; flat.Normalize();
            var err = Vector3.Cross(axis.normalized, flat);
            var tilt = angVel - Vector3.up * angVel.y;
            float w = 2f * Mathf.PI * hz;
            var t = inertia * (w * w * err - 2f * zeta * w * tilt);
            return t.sqrMagnitude > capNm * capNm ? t.normalized * capNm : t;
        }

        public void Release(Vector3 handVel)
        {
            if (!Piece) return;
            var b = Piece.Body; var g = GripPoint;
            // the grabbed point leaves at the hand's speed (a quick turn throws it)
            b.linearVelocity += handVel - b.GetPointVelocity(g);
            b.angularDamping = angWas; Piece.Held = false; Piece.ReleasedAt = Time.time; Piece = null; LiftKg = 0f;
        }
    }

    // A stand-in for HOLD-B so Tab has a second mover to swap to: the piece rides the hand rigidly (kinematic, no physics while
    // held). Coder 3 replaces this with the rule mover.
    public sealed class RigidCarryStub : IHoldMover
    {
        public string Name => "B: rule carry (stub, rides the hand rigidly; HOLD-B goes here)";
        public HoldPiece Piece { get; private set; }
        Vector3 local; Quaternion rot; Vector3 lastHand;
        public float LiftKg => Piece ? Piece.Mass : 0f;
        public Vector3 GripPoint => Piece ? Piece.transform.TransformPoint(local) : Vector3.zero;
        public bool Grab(HoldPiece p, Vector3 point)
        {
            if (!p || p.Held) return false;
            p.Thaw(); Piece = p; p.Held = true; local = p.transform.InverseTransformPoint(p.NearestOnAxis(point));
            p.Body.isKinematic = true; rot = p.transform.rotation; lastHand = point; return true;
        }
        public void Carry(Vector3 hand, Vector3 handVel, float dt)
        {
            if (!Piece) return;
            var b = Piece.Body; var want = hand - (rot * local);
            b.MovePosition(want); b.MoveRotation(rot); lastHand = hand;
        }
        public void Release(Vector3 handVel)
        {
            if (!Piece) return;
            Piece.Body.isKinematic = false; Piece.Body.linearVelocity = handVel; Piece.Held = false; Piece.ReleasedAt = Time.time; Piece = null;
        }
    }
}
