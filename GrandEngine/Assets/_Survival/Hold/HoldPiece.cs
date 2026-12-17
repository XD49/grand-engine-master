using GE.Survival.Core;
using UnityEngine;

namespace GE.Survival.Hold
{
    // HOLD-A: one piece of wood on the hold bench: a grey cylinder (capsule collider) with its real mass. Its axis is local Y;
    // A and B are its two end points (Coder 3's fire model reads a piece by A/B). A stick can carry a burning end (at A).
    // Rest mode (b): once asleep it is frozen into a rule pose (kinematic, no simulation) until a hand takes it again.
    public sealed class HoldPiece : MonoBehaviour, IRestPiece
    {
        public string Kind { get; set; } = "";
        public float LengthM = 1f, RadiusM = 0.05f, StartRadiusM = 0.05f, StartMassKg = 1f;
        public bool BurningEnd;           // the stick's lit end (at A)
        public bool Frozen { get; private set; }   // rest mode (b): held in a rule pose, not simulated
        public bool Held { get; set; }     // a mover has it
        public float ReleasedAt = -99f;    // Time.time of the last release
        public float QuietS;               // seconds below the sleep speeds (rest mode b freezes after a while)
        // the Lead 12-13 (a stick wedged in a heap spun on its axis for ever): where the centre was when it last moved over 1 mm, and when
        public Vector3 StillAt; public float StillFrom;
        // HOLD-FEEL 6: let go to settle by physics (a soft set-down, or woken by the support rule): frozen where it lies once still
        public bool Settling { get; private set; }
        public float SettledFrom { get; private set; }
        public void StopSettling() => Settling = false;
        public void Settle() { if (Frozen) Thaw(); Settling = true; SettledFrom = Time.time; QuietS = 0f; ReleasedAt = Time.time; Body.WakeUp(); }
        public bool Flying;                // HOLD-A3: thrown (or let go fast) and not yet down: its first touch of the ground bites

        public Rigidbody Body { get; private set; }
        public CapsuleCollider Col { get; private set; }
        Transform look, flame;

        // the end points, world space (the capsule's flat ends, radius left out)
        public Vector3 A => transform.TransformPoint(new Vector3(0f, -LengthM * 0.5f, 0f));
        public Vector3 B => transform.TransformPoint(new Vector3(0f, LengthM * 0.5f, 0f));
        public Vector3 Axis => transform.up;
        // WOOD-4: the word on screen for a kind (the host sets it: the wood's four names); identity by default
        public static System.Func<string, string> Words = k => k;
        public string Name => Words(Kind);
        public float Mass => Body ? Body.mass : StartMassKg;
        public bool Asleep => Frozen || (Body && Body.IsSleeping());
        // FIRE2-REST: the shared rest rule's view of it
        float IRestPiece.RadiusM => RadiusM;
        public Vector3 Pos => transform.position;
        public void Lift(float dy) { var at = transform.position + Vector3.up * dy; transform.position = at; if (Body) Body.position = at; }
        public float GapBelow(float max) => HoldRig.GapBelow(this, max);

        // a piece of this length, radius and mass at a place (lying: axis along dir)
        public static HoldPiece Make(string kind, float lengthM, float massKg, float woodKgM3, Vector3 at, Vector3 dir, Material mat, Transform parent)
        {
            float r = RadiusFor(lengthM, massKg, woodKgM3);
            var g = new GameObject(kind); g.transform.SetParent(parent, false);
            g.transform.SetPositionAndRotation(at, Quaternion.FromToRotation(Vector3.up, dir.sqrMagnitude > 1e-6f ? dir.normalized : Vector3.forward));
            var p = g.AddComponent<HoldPiece>(); p.Kind = kind; p.LengthM = lengthM; p.RadiusM = r; p.StartRadiusM = r; p.StartMassKg = massKg;
            var c = g.AddComponent<CapsuleCollider>(); c.direction = 1; c.radius = r; c.height = lengthM; c.sharedMaterial = Wood;
            var b = g.AddComponent<Rigidbody>(); b.mass = massKg; b.linearDamping = 0.05f; b.angularDamping = 0.2f;
            // thin pieces move far in one step when thrown: sweep them
            b.collisionDetectionMode = r < 0.04f ? CollisionDetectionMode.ContinuousDynamic : CollisionDetectionMode.Discrete;
            b.solverIterations = 12; b.solverVelocityIterations = 4; b.interpolation = RigidbodyInterpolation.Interpolate;
            b.sleepThreshold = 0.02f;
            // rolling resistance stand-in (bark, knots, not quite round): PhysX has none, so a free capsule on any slight slope
            // rolls on and never sleeps; this stops a set-down log within a few turns
            b.angularDamping = FreeAngularDamping;
            p.Body = b; p.Col = c;
            var v = GameObject.CreatePrimitive(PrimitiveType.Cylinder); v.name = "look"; Object.Destroy(v.GetComponent<Collider>());
            v.transform.SetParent(g.transform, false); p.look = v.transform; p.SetLook();
            if (mat) v.GetComponent<Renderer>().sharedMaterial = mat;
            return p;
        }

        // wood on frozen ground / packed snow: slides at 0.35, starts at 0.5 (PhysX default 0.6 / 0.6 held a dragged trunk too hard)
        static PhysicsMaterial wood;
        public const float FreeAngularDamping = 2f;
        // HOLD-FEEL 5b: rolling resistance while it touches something (bark, knots, not quite round): a torque against the roll about
        // its own axis, up to RollMu x weight x radius. A round log no longer rolls off under a light poke; a thin branch still rolls
        public const float RollMu = 0.25f;
        float touchedAt = -9f;
        void OnCollisionEnter(Collision c) { touchedAt = Time.fixedTime; }
        void OnCollisionStay(Collision c) { touchedAt = Time.fixedTime; }
        void FixedUpdate()
        {
            if (!Body || Body.isKinematic || Held || Time.fixedTime - touchedAt > 0.05f) return;
            var ax = Axis; float wa = Vector3.Dot(Body.angularVelocity, ax); if (Mathf.Abs(wa) < 1e-3f) return;
            var it = Body.inertiaTensor; float own = Mathf.Min(it.x, Mathf.Min(it.y, it.z));
            float t = Mathf.Min(RollMu * Body.mass * -Physics.gravity.y * RadiusM, own * Mathf.Abs(wa) / Time.fixedDeltaTime);
            Body.AddTorque(-Mathf.Sign(wa) * t * ax, ForceMode.Force);
        }
        // HOLD-A3: a held piece slides over others (the hands guide it; at the wood's own grip it snagged on a stack it brushed)
        static PhysicsMaterial heldWood;
        public static PhysicsMaterial HeldWood => heldWood ? heldWood : heldWood = new PhysicsMaterial("hold wood (held)") { dynamicFriction = 0.15f, staticFriction = 0.15f, bounciness = 0.05f, frictionCombine = PhysicsMaterialCombine.Minimum };
        public static PhysicsMaterial Wood => wood ? wood : wood = new PhysicsMaterial("hold wood") { dynamicFriction = 0.6f, staticFriction = 0.8f, bounciness = 0.05f, frictionCombine = PhysicsMaterialCombine.Average };

        // the radius a round piece of wood of this length and mass has (pure; tested)
        public static float RadiusFor(float lengthM, float massKg, float woodKgM3) => Mathf.Sqrt(massKg / Mathf.Max(1f, woodKgM3) / (Mathf.PI * Mathf.Max(0.01f, lengthM)));

        // FIRE2-HOLD: a piece the host draws itself (its look stays, unseen, for the keep-out code)
        public void HideLook() { if (look) look.GetComponent<Renderer>().enabled = false; }
        void SetLook() { if (look) look.localScale = new Vector3(RadiusM * 2f, LengthM * 0.5f, RadiusM * 2f); }

        public void SetBurningEnd(bool on, Material glow)
        {
            BurningEnd = on;
            if (on && !flame)
            {
                var f = GameObject.CreatePrimitive(PrimitiveType.Sphere); f.name = "burning end"; Object.Destroy(f.GetComponent<Collider>());
                f.transform.SetParent(transform, false); f.transform.localPosition = new Vector3(0f, -LengthM * 0.5f, 0f);
                if (glow) f.GetComponent<Renderer>().sharedMaterial = glow; flame = f.transform;
            }
            if (flame) { flame.gameObject.SetActive(on); flame.localScale = Vector3.one * Mathf.Max(0.06f, RadiusM * 3f); }
        }

        // shrink the cross-section to this share of the start (burning): radius and mass, length kept
        public void ShrinkTo(float share)
        {
            share = Mathf.Clamp(share, 0.05f, 1f);
            RadiusM = StartRadiusM * share; Col.radius = RadiusM; Body.mass = StartMassKg * share * share; SetLook();
            if (flame) flame.localScale = Vector3.one * Mathf.Max(0.06f, RadiusM * 3f);
        }

        // rest mode (b): freeze in place (kinematic) / let go of the rule pose
        public void Freeze()
        {
            if (Frozen) return;
            Body.isKinematic = true; Frozen = true; Settling = false;
        }
        public void Thaw()
        {
            if (!Frozen) return;
            Body.isKinematic = false; Frozen = false; QuietS = 0f; Body.WakeUp();
        }

        // HOLD-A2: what F will take is shown lighter (a property block on the look; null colour = as made)
        static MaterialPropertyBlock mpb; bool lit;
        public void SetHighlight(bool on)
        {
            if (!look || lit == on) return; lit = on; var r = look.GetComponent<Renderer>();
            if (mpb == null) mpb = new MaterialPropertyBlock();
            if (on) { mpb.Clear(); mpb.SetColor("_BaseColor", new Color(0.95f, 0.85f, 0.55f)); r.SetPropertyBlock(mpb); } else r.SetPropertyBlock(null);
        }

        // camera keep-out: drawn as a shadow only while the camera is inside or near it
        public void SetSeen(bool seen)
        {
            if (!look) return; var r = look.GetComponent<Renderer>();
            r.shadowCastingMode = seen ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
        }

        // the nearest point of the axis segment to p
        public Vector3 NearestOnAxis(Vector3 p)
        {
            Vector3 a = A, ab = B - A; float t = Mathf.Clamp01(Vector3.Dot(p - a, ab) / Mathf.Max(1e-6f, ab.sqrMagnitude));
            return a + ab * t;
        }
    }
}
