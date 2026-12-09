using UnityEngine;

namespace GE.Survival.Core
{
    // A minimal third-person walker on a CharacterController. It is told where to go (Move, relative to Yaw) and whether to
    // sprint; WalkerInput fills those from the keyboard, the play checks fill them by hand. Snow deeper than a knee slows it.
    [RequireComponent(typeof(CharacterController))]
    public sealed class Walker : MonoBehaviour
    {
        public WalkerSettings Settings;
        public IGroundQuery Ground;

        [Header("Asked for (input)")]
        public Vector2 Move;   // x = right, y = forward, length <= 1
        public bool Sprint;
        public float Yaw;      // the frame Move is in (the camera's yaw)

        [Header("Read only")]
        public float SnowHere;
        public float SpeedFactor = 1f;
        public float Speed;    // current flat speed, m/s
        public float SprintShare; // 0..1 how much of a sprint we are in (the camera reads it)

        CharacterController cc; Vector3 flatVel; float vy;
        public CharacterController Controller => cc ? cc : cc = GetComponent<CharacterController>();
        public bool Grounded => Controller.isGrounded;

        public void ApplyBody()
        {
            var c = Controller; var s = Settings; if (s == null) return;
            c.height = s.height; c.radius = s.radius; c.center = new Vector3(0f, s.height * 0.5f, 0f);
            c.slopeLimit = s.slopeLimitDeg; c.stepOffset = s.stepOffset; c.skinWidth = 0.04f; c.minMoveDistance = 0f;
        }

        // put the feet on the surface at (x, z), facing yaw
        public void Place(Vector3 p, float yaw)
        {
            if (Ground != null) p.y = Ground.SurfaceHeight(p.x, p.z) + 0.05f;
            Teleport(p, yaw);
        }
        // put it exactly there (it falls from there)
        public void Teleport(Vector3 p, float yaw)
        {
            var c = Controller; c.enabled = false;
            transform.SetPositionAndRotation(p, Quaternion.Euler(0f, yaw, 0f)); Yaw = yaw;
            Physics.SyncTransforms(); // else the controller moves on from where physics last saw it
            c.enabled = true; flatVel = Vector3.zero; vy = 0f;
        }

        // the speed share in snow of this depth: 1 up to the knee, down to deepFactor at the waist and deeper (pure; tested)
        public static float SnowSlow(float depth, float knee, float waist, float deepFactor)
        {
            if (depth <= knee) return 1f;
            float t = Mathf.InverseLerp(knee, Mathf.Max(knee + 0.01f, waist), depth);
            return Mathf.Lerp(1f, deepFactor, Mathf.SmoothStep(0f, 1f, t));
        }

        void Update()
        {
            var s = Settings; if (s == null) return;
            ApplyBody();
            var p = transform.position;
            SnowHere = Ground != null ? Ground.SnowDepth(p.x, p.z) : 0f;
            SpeedFactor = SnowSlow(SnowHere, s.kneeDepth, s.waistDepth, s.deepSnowFactor);
            var m = Vector2.ClampMagnitude(Move, 1f);
            bool sprinting = Sprint && m.y > 0.1f;
            float top = (sprinting ? s.sprintSpeed : s.walkSpeed) * SpeedFactor;
            var want = Quaternion.Euler(0f, Yaw, 0f) * new Vector3(m.x, 0f, m.y) * top;
            float rate = Mathf.Max(s.walkSpeed, s.sprintSpeed) / Mathf.Max(0.01f, s.accelTime);
            flatVel = Vector3.MoveTowards(flatVel, want, rate * Time.deltaTime);
            SprintShare = Mathf.MoveTowards(SprintShare, sprinting ? 1f : 0f, Time.deltaTime * 3f);

            var c = Controller;
            // on the ground: press down hard enough to follow the slope at this speed (else isGrounded flickers going downhill)
            if (c.isGrounded && vy < 0f) vy = -Mathf.Max(4f, flatVel.magnitude * 1.2f);
            vy -= s.gravity * Time.deltaTime;
            c.Move((flatVel + Vector3.up * vy) * Time.deltaTime);
            var v = c.velocity; v.y = 0f; Speed = v.magnitude;

            if (flatVel.sqrMagnitude > 0.04f)
            {
                var face = Quaternion.LookRotation(new Vector3(flatVel.x, 0f, flatVel.z));
                transform.rotation = Quaternion.RotateTowards(transform.rotation, face, s.turnSpeedDeg * Time.deltaTime);
            }
            // never below the ground (a rebuilt chunk can leave the feet under it for a frame)
            if (Ground != null && Ground.Contains(transform.position.x, transform.position.z))
            {
                float floor = Ground.SurfaceHeight(transform.position.x, transform.position.z);
                if (transform.position.y < floor - 0.3f) Place(transform.position, transform.eulerAngles.y);
            }
        }
    }
}
