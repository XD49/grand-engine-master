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
        [Tooltip("the hands' strongest pull, N (both hands leaning into it). A 120 kg trunk needs ~590 N up at one end plus ~220 N along to drag it on frozen ground; ~1180 N in the middle")]
        public float maxPullN = 900f;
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
        [Tooltip("HOLD-A2: the grip stops a held piece rolling about its own axis: the roll speed left after one second (0 = none)")]
        [Range(0f, 1f)] public float rollKeptPerS = 0.0005f;
        [Tooltip("HOLD-A2: the energy a throw gives, J (arm and body together); speed = sqrt(2 E / (piece kg + arm kg))")]
        public float throwJ = 55f;
        [Tooltip("the arms' own moving mass in a throw, kg (why a twig does not leave at 100 m/s)")]
        public float armKg = 2f;
        [Tooltip("HOLD-A3: a piece lighter than this, taken near an end, is carried like a torch: the hand holds its angle, kg")]
        public float torchMaxKg = 4f;
        [Tooltip("torch: the far end this far above level, deg, and this far out from straight ahead, deg")]
        public float torchUpDeg = 35f, torchOutDeg = 10f;
        [Tooltip("torch: how stiffly the hand holds the angle, Hz, and the strongest twist, N m")]
        public float torchHz = 2.5f, torchMaxNm = 45f;
        [Tooltip("torch: how fast the far end follows a turn of the body, deg/s (it swings a little behind)")]
        public float torchTurnDeg = 220f;
        // HOLD-FEEL 5b: pointing (right mouse held) the stick is held by A with soft caps: the grip's pull over its own weight, N, and
        // the twist that turns it toward the crosshair, Nm. Blocked, it stops and bends away; free, it springs back
        // HOLD-FEEL 9 (the director 12-12: pointing "too floaty, I like the old version better"): pointing the stick follows the
        // crosshair this stiffly, Hz (both where it is and its angle). 2.5 was the floaty one; the old kinematic point turned at
        // 400 deg/s. The caps stay: it cannot shove a stack harder than its weight + pokePushN, or twist harder than pokeMaxNm
        [Tooltip("pointing (right mouse): how stiffly the stick follows the crosshair, Hz (it closes the gap in 1/(2 pi Hz) s). 1-2 = soft, 5 = stiff, 10+ = snaps")]
        public float pointStiffHz = 5f;
        [Tooltip("pointing: the strongest push over the stick's own weight, N, and the strongest twist, N m (a stiff stick cannot bulldoze)")]
        public float pokePushN = 12f, pokeMaxNm = 8f;
        [Tooltip("take: the fastest a piece moves from where it lay to the hands, m/s (fast, it flings what it passes)")]
        public float takeTravelMS = 2.5f;
        // HOLD-FEEL 9c (the director 12-12: the nudge from weight): on contact the touched piece gets the held piece's momentum at
        // the contact (its mass x the contact point's speed along the push), at the contact point, capped; while the player keeps
        // pushing, a steady lean capped at an arm's force. Neither may take the touched piece past pointMaxPushMS
        [Tooltip("locked pointing (mode B): the most one contact's knock can be, N s (held mass x contact speed, capped)")]
        public float pointImpulseCapNs = 2f;
        [Tooltip("locked pointing (mode B): the steady lean per kg held while the player keeps pushing against a piece, N/kg (a 0.5 kg stick 15 N, a 3 kg branch 90 N)")]
        public float pointLeanPerKg = 30f;
        [Tooltip("locked pointing (mode B): the most the lean can be, N (an arm)")]
        public float pointLeanN = 150f;
        [Tooltip("locked pointing (mode B): the fastest the knock or the lean may move the touched piece, m/s")]
        public float pointMaxPushMS = 1f;
        [Tooltip("take: the taken piece passes through the wood near it for at least this long, s; only then does it collide again with each piece it has left")]
        public float takeApartS = 1.5f;
        [Tooltip("take: the wood near a take is pushed out of overlaps no faster than this, m/s, until it rests again (Unity's default is 10)")]
        public float takeDepenMS = 0.5f;
        [Tooltip("a piece heavier than this is dragged at the side, not carried in front, kg")]
        public float dragFromKg = 40f;
        [Tooltip("drag: the pull at which the walk is halved, N (speed share = 1 / (1 + pull / this))")]
        public float dragHalfN = 250f;
        [Tooltip("drag: wood sliding on frozen ground / packed snow (the friction a dragged end meets)")]
        public float dragMu = 0.35f;
        [Tooltip("drag: extra friction per metre of loose snow the dragged part ploughs (0.45 m -> +0.9)")]
        public float ploughPerM = 2f;
        [Tooltip("drag: the walk never goes under this share")]
        public float dragFloor = 0.12f;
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
        Vector3 local; float far, angWas, yawOff; public float LiftKg { get; private set; }
        // HOLD-A2: the hands' facing, deg (the rig sets it each step; NaN = do not turn the piece with the body, as in a drag)
        public float HandYaw = float.NaN;
        public bool Slipped { get; private set; }
        public Vector3 GripPoint => Piece ? Piece.transform.TransformPoint(local) : Vector3.zero;
        // HOLD-A3: carried like a torch (a light piece taken near an end): the hand holds the angle as well as the point
        public bool Torch { get; private set; }
        public float TorchErrDeg { get; private set; }
        float torchYaw;
        // looking down to set it down (the rig's bend, 0..1) the torch comes level
        public float TorchBend;
        // HOLD-FEEL 5b (the rig sets these): pointing, the wanted line runs from the hand to PointAt, under the soft poke caps
        public bool Pointing; public Vector3 PointAt;
        // pointing or just after it (the stick finds its way back to the torch line under the same soft caps)
        public bool Soft;
        public Vector3 TorchWant => Pointing && (PointAt - lastHand).sqrMagnitude > 1e-4f ? (PointAt - lastHand).normalized : TorchWantHeld;
        Vector3 lastHand;
        public Vector3 TorchWantHeld => Quaternion.Euler(-s.torchUpDeg * (1f - TorchBend), torchYaw + s.torchOutDeg * (1f - TorchBend), 0f) * Vector3.forward;
        // taken within 30 % of its length from an end (pure; tested)
        public static bool IsTorch(float kg, float lengthM, float gripFromNearEnd, float maxKg) => kg < maxKg && lengthM > 0.35f && gripFromNearEnd < lengthM * 0.3f;

        public bool Grab(HoldPiece p, Vector3 point)
        {
            if (!p || p.Held) return false;
            p.Thaw(); Piece = p; p.Held = true; Slipped = false; far = 0f;
            local = p.transform.InverseTransformPoint(p.NearestOnAxis(point));
            angWas = p.Body.angularDamping; p.Body.angularDamping = s.heldAngularDamping; p.Body.WakeUp();
            // held, a thin piece gets the same inertia about its own axis as across it: a stick's own-axis inertia is so small that
            // its dragged end, rolling on the ground, spun it at hundreds of rad/s (HOLD-A2 takes 1-4); released, it gets its own back
            var it = p.Body.inertiaTensor; p.Body.inertiaTensor = Vector3.one * Mathf.Max(it.x, Mathf.Max(it.y, it.z));
            yawOff = float.IsNaN(HandYaw) ? 0f : Mathf.DeltaAngle(HandYaw, FlatYaw(p.Axis));
            p.Col.sharedMaterial = HoldPiece.HeldWood;
            var gp = p.NearestOnAxis(point);
            Torch = IsTorch(p.Mass, p.LengthM, Mathf.Min(Vector3.Distance(gp, p.A), Vector3.Distance(gp, p.B)), s.torchMaxKg);
            torchYaw = float.IsNaN(HandYaw) ? FlatYaw(p.Axis) : HandYaw; TorchErrDeg = 0f;
            return true;
        }

        // the pull at the grip (pure; tested): a damped spring on the gap, scaled by the piece's mass, capped
        public static Vector3 Pull(Vector3 gap, Vector3 relVel, float massKg, float hz, float zeta, float capN)
        {
            float w = 2f * Mathf.PI * hz;
            var f = massKg * (w * w * gap + 2f * zeta * w * relVel);
            return f.sqrMagnitude > capN * capN ? f.normalized * capN : f;
        }

        // HOLD-A2: a heavy piece held near an end is pinned to the hands by a joint (the rig makes it): the end goes where the
        // hands go and the rest drags; the joint's own force says what the hands lift. Null = the capped spring as before.
        public ConfigurableJoint Pin;
        public const float MaxHeldRoll = 4f;
        // the ground's height under a point (the rig sets it): a pinned piece's far end on it carries the rest of the weight
        public System.Func<float, float, float> GroundY;
        // what the hands lift of a piece pinned at grip with its far end on the ground: the share of its weight on the grip by the
        // lever (its centre's distance from the far end over the grip's); all of it when the far end is off the ground (pure; tested)
        public static float PinnedLiftKg(HoldPiece p, Vector3 grip, System.Func<float, float, float> groundY)
        {
            var far = Vector3.Distance(p.A, grip) > Vector3.Distance(p.B, grip) ? p.A : p.B;
            if (groundY != null && far.y - p.RadiusM > groundY(far.x, far.z) + 0.05f) return p.Mass;
            return LeverLiftKg(p.Mass, Flat(p.transform.position - far).magnitude, Flat(grip - far).magnitude);
        }
        public static float LeverLiftKg(float kg, float comFromFar, float gripFromFar) => gripFromFar < 1e-3f ? 0f : Mathf.Clamp(kg * comFromFar / gripFromFar, 0f, kg);
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        public void Carry(Vector3 hand, Vector3 handVel, float dt)
        {
            if (!Piece) return;
            if (Pin) { LiftKg = Mathf.Lerp(LiftKg, PinnedLiftKg(Piece, GripPoint, GroundY), 1f - Mathf.Exp(-dt * 6f)); far = 0f; return; }
            var b = Piece.Body; var g = GripPoint;
            var gap = hand - g; var rel = handVel - b.GetPointVelocity(g);
            if (Torch && !float.IsNaN(HandYaw)) { CarryTorch(b, g, gap, hand, handVel, dt); return; }
            // the spring sees the whole mass at the grip, plus the weight it has to hold (else a heavy piece sags under the hand)
            var f = Pull(gap, rel, b.mass, s.springHz, s.damping, float.MaxValue) + Vector3.up * (b.mass * -Physics.gravity.y * 0.5f);
            if (f.sqrMagnitude > s.maxPullN * s.maxPullN) f = f.normalized * s.maxPullN;
            b.AddForceAtPosition(f, g, ForceMode.Force);
            LiftKg = Mathf.Lerp(LiftKg, Mathf.Clamp(f.y / -Physics.gravity.y, 0f, b.mass), 1f - Mathf.Exp(-dt * 6f));
            // the hands keep the piece level (across the body as it was taken), within what a grip can twist
            // the inertia across the piece (PhysX may order the principal axes either way: the largest is across a long piece)
            float across = Mathf.Max(b.inertiaTensor.x, Mathf.Max(b.inertiaTensor.y, b.inertiaTensor.z));
            b.AddTorque(Level(Piece.Axis, b.angularVelocity, across, s.levelHz, s.damping, s.maxLevelNm), ForceMode.Force);
            // the hands turn the piece with the body (it keeps lying the way it was taken, against the hands), within the twist cap
            // (only as much as it lies level: a piece hanging down has no line to turn)
            float lying = 1f - Mathf.Clamp01((Mathf.Abs(Piece.Axis.y) - 0.3f) / 0.4f);
            if (!float.IsNaN(HandYaw) && lying > 0f) b.AddTorque(Vector3.ProjectOnPlane(Vector3.up, Piece.Axis) * (lying * Turn(FlatYaw(Piece.Axis), HandYaw + yawOff, b.angularVelocity.y, across, s.levelHz, s.damping, s.maxLevelNm)), ForceMode.Force);
            // the grip holds the piece from rolling about its own axis (a hand round a log does not let it spin in the fingers)
            {
                var ax = Piece.Axis; float wa = Vector3.Dot(b.angularVelocity, ax); float kept = wa * Mathf.Pow(s.rollKeptPerS, dt);
                kept = Mathf.Clamp(kept, -MaxHeldRoll, MaxHeldRoll); b.angularVelocity += ax * (kept - wa);
            }
            far = gap.magnitude > s.slipM ? far + dt : 0f;
            if (far > s.slipS) { Slipped = true; Release(handVel); }
        }

        // HOLD-A3: a torch. Its centre is driven to where it should be (out from the hand along the wanted line), with its whole
        // weight held, and its line is turned to the wanted line about its centre: the angle is the hand's, not gravity's. It
        // swings only as the wanted line lags a quick turn of the body.
        void CarryTorch(Rigidbody b, Vector3 g, Vector3 gap, Vector3 hand, Vector3 handVel, float dt)
        {
            torchYaw = Mathf.MoveTowardsAngle(torchYaw, HandYaw, s.torchTurnDeg * dt); lastHand = hand;
            var want = TorchWant; var com = b.worldCenterOfMass;
            float capN = Soft ? b.mass * -Physics.gravity.y + s.pokePushN : s.maxPullN, capNm = Soft ? s.pokeMaxNm : s.torchMaxNm;
            float outM = Vector3.Distance(g, com); var comWant = hand + want * outM;
            // HOLD-FEEL 9: pointing is a velocity servo (it closes the gap within 1 / (2 pi pointStiffHz) s, never overshooting; a
            // spring that stiff on a half-kilo stick shook at 50 steps a second); the torch carry keeps its spring
            float tau = Soft ? Mathf.Max(dt, 1f / (2f * Mathf.PI * Mathf.Max(0.1f, s.pointStiffHz))) : 0f;
            var f = Soft ? b.mass * ((comWant - com) / tau + handVel - b.linearVelocity) / dt + Vector3.up * (b.mass * -Physics.gravity.y)
                : Pull(comWant - com, handVel - b.linearVelocity, b.mass, s.springHz, s.damping, float.MaxValue) + Vector3.up * (b.mass * -Physics.gravity.y);
            if (f.sqrMagnitude > capN * capN) f = f.normalized * capN;
            b.AddForce(f, ForceMode.Force);
            LiftKg = Mathf.Lerp(LiftKg, Mathf.Clamp(f.y / -Physics.gravity.y, 0f, b.mass), 1f - Mathf.Exp(-dt * 6f));
            var cur = com - g; if (cur.sqrMagnitude < 1e-6f) cur = Piece.Axis; cur.Normalize();
            var c = Vector3.Cross(cur, want); float ang = Mathf.Atan2(c.magnitude, Vector3.Dot(cur, want)); TorchErrDeg = ang * Mathf.Rad2Deg;
            var err = c.sqrMagnitude > 1e-10f ? c.normalized * ang : Vector3.zero;
            var wv = b.angularVelocity; wv -= cur * Vector3.Dot(wv, cur);
            float across = Mathf.Max(b.inertiaTensor.x, Mathf.Max(b.inertiaTensor.y, b.inertiaTensor.z));
            float w = 2f * Mathf.PI * s.torchHz;
            var t = Soft ? across * (err / tau - wv) / dt : across * (w * w * err - 2f * s.damping * w * wv);
            if (t.sqrMagnitude > capNm * capNm) t = t.normalized * capNm;
            b.AddTorque(t, ForceMode.Force);
            { float wa = Vector3.Dot(b.angularVelocity, cur); float kept = Mathf.Clamp(wa * Mathf.Pow(s.rollKeptPerS, dt), -MaxHeldRoll, MaxHeldRoll); b.angularVelocity += cur * (kept - wa); }
            // pointing, a stick pressed against what will not move stays in the hand (it bends away, it does not slip out)
            far = gap.magnitude > s.slipM && !Soft ? far + dt : 0f;
            if (far > s.slipS) { Slipped = true; Release(handVel); }
        }

        // the yaw of a piece's line, deg (a line: 0..180)
        public static float FlatYaw(Vector3 axis) => Mathf.Repeat(Mathf.Atan2(axis.x, axis.z) * Mathf.Rad2Deg, 180f);
        // the twist about up that turns a line at yaw toward want (either way along it), capped (pure; tested)
        public static float Turn(float yaw, float want, float angVelY, float inertia, float hz, float zeta, float capNm)
        {
            float err = Mathf.DeltaAngle(yaw, want); if (err > 90f) err -= 180f; else if (err < -90f) err += 180f;
            float w = 2f * Mathf.PI * hz;
            float t = inertia * (w * w * err * Mathf.Deg2Rad - 2f * zeta * w * angVelY);
            return Mathf.Clamp(t, -capNm, capNm);
        }

        // the twist that tips a piece's axis back to level (pure; tested): a damped spring on the tilt, capped
        public static Vector3 Level(Vector3 axis, Vector3 angVel, float inertia, float hz, float zeta, float capNm)
        {
            var flat = new Vector3(axis.x, 0f, axis.z); if (flat.sqrMagnitude < 1e-4f) flat = Vector3.forward; flat.Normalize();
            var err = Vector3.Cross(axis.normalized, flat);
            var ax = axis.normalized;
            // the roll about its own axis is left out: the piece's inertia about its axis is tiny, and a damping twist sized for
            // the tumble (inertia across it) would throw the roll about (it ran to PhysX's 50 rad/s cap in HOLD-A)
            var tilt = angVel - Vector3.up * angVel.y; tilt -= ax * Vector3.Dot(tilt, ax);
            float w = 2f * Mathf.PI * hz;
            var t = inertia * (w * w * err - 2f * zeta * w * tilt); t -= ax * Vector3.Dot(t, ax);
            return t.sqrMagnitude > capNm * capNm ? t.normalized * capNm : t;
        }

        public void Release(Vector3 handVel)
        {
            if (!Piece) return;
            var b = Piece.Body; var g = GripPoint;
            // the grabbed point leaves at the hand's speed (a quick turn throws it)
            b.linearVelocity += handVel - b.GetPointVelocity(g);
            b.angularDamping = angWas; b.ResetInertiaTensor(); Piece.Col.sharedMaterial = HoldPiece.Wood; Piece.Held = false; Piece.ReleasedAt = Time.time; Piece = null; LiftKg = 0f;
        }
    }

    // HOLD-A2 rules for what the arms can do (pure; tested)
    public static class HoldRules
    {
        // the speed a throw gives a piece of this mass, m/s: the same energy for every piece, shared with the arms' own mass
        public static float ThrowSpeed(HoldSettings s, float kg) => Mathf.Sqrt(2f * s.throwJ / (Mathf.Max(0f, kg) + s.armKg));
        // the pull a dragged piece needs along the ground, N: its weight left on the ground x (friction + plough) plus the slope
        public static float DragPullN(HoldSettings s, float groundKg, float looseM, float slopeSin)
        {
            float mu = s.dragMu + s.ploughPerM * Mathf.Clamp(looseM, 0f, 0.6f);
            float cos = Mathf.Sqrt(Mathf.Max(0f, 1f - slopeSin * slopeSin));
            return Mathf.Max(0f, groundKg * 9.81f * (mu * cos + slopeSin));
        }
        // the walk's share while dragging with this pull
        public static float DragShare(HoldSettings s, float pullN) => Mathf.Max(s.dragFloor, 1f / (1f + Mathf.Max(0f, pullN) / Mathf.Max(1f, s.dragHalfN)));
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
