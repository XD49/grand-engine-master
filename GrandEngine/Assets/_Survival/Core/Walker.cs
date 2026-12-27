using UnityEngine;

namespace GE.Survival.Core
{
    // A minimal third-person walker on a CharacterController. It is told where to go (Move, relative to Yaw) and whether to
    // sprint; WalkerInput fills those from the keyboard, the play checks fill them by hand. Snow deeper than a knee slows it.
    // Optional movement rules (S0-MOVE). When a walker has Rules, they turn the asked-for direction into the flat velocity to reach
    // and how fast to get there (snow by leg length, slopes, ice, stamina). Without Rules the walker moves exactly as before.
    public interface IWalkRules
    {
        void Step(Walker w, Vector3 wantDir, bool sprintAsked, float dt, ref WalkStep step);
    }
    public struct WalkStep
    {
        public Vector3 Target;  // the flat velocity to move toward, m/s (may include a slide)
        public float Rate;      // how fast the velocity may change toward Target, m/s per s
        public float TurnDeg;   // how fast the body turns to face the movement, deg/s
        public bool Sprinting;  // read by the camera (SprintShare)
    }

    [RequireComponent(typeof(CharacterController))]
    public sealed class Walker : MonoBehaviour
    {
        public WalkerSettings Settings;
        public IGroundQuery Ground;
        public IWalkRules Rules; // optional (S0-MOVE); null = the plain walk below
        [Tooltip("S0-MOVE-2: stand on firm support (ground + packed snow) and sink into loose snow. Needs an IFirmGround and the chunks' CollideOnFirm. Off = as before (stand on the snow surface).")]
        public bool SinkInLooseSnow;
        [System.NonSerialized] public float TestTopSpeed = 0f; // WALK-15: a test-only top speed in m/s the walk rules honour (0 = off)
        [System.NonSerialized] public float TestSpeedX = 1f; // TERRAIN-1b F4: a test-only speed multiplier the walk rules honour too (1 = off)

        [Header("Asked for (input)")]
        public Vector2 Move;   // x = right, y = forward, length <= 1
        public bool Sprint;
        public float Yaw;      // the frame Move is in (the camera's yaw)

        [Header("Read only")]
        public float SnowHere; // loose snow the legs go into (with a firm ground); the packed crust under it is in CrustHere
        public float CrustHere;
        public float WaterHere; // BIOME-1: open water the legs wade through, m
        // ICE-WET-1: how wet this body is, 0 dry .. 1 soaked (any body: the same rule); the env sources make it feel colder
        public float Wet;
        // MOVE-LOAD: the air at the body, m/s toward where it blows (the weather sets it each frame, shelter counted; zero = still)
        public Vector2 Wind;
        // ENV-ALL: the world at this body this frame (air, wind, shelter, felt cold, heat, fire hurt), fed by WalkerEnv like every walker
        public EnvReading Env;
        // MOVE-LOAD: what the body carries, kg. Each system sets its own share by a key (0 removes it); CarriedKg is the sum.
        readonly System.Collections.Generic.Dictionary<object, float> loads = new System.Collections.Generic.Dictionary<object, float>();
        public void SetLoad(object who, float kg) { if (who == null) return; if (kg > 0f) loads[who] = kg; else loads.Remove(who); }
        public float CarriedKg { get { float s = 0f; foreach (var v in loads.Values) s += v; return s; } }
        // HOLD-A2: a share of the walked speed another system holds the body to (a dragged trunk: how hard the drag is), by key
        // like the loads (1 or less removes it); the lowest share wins. None = 1 (as before).
        readonly System.Collections.Generic.Dictionary<object, float> speedShares = new System.Collections.Generic.Dictionary<object, float>();
        public void SetSpeedShare(object who, float share) { if (who == null) return; if (share < 1f) speedShares[who] = Mathf.Max(0f, share); else speedShares.Remove(who); }
        public float HeldSpeedShare { get { float m = 1f; foreach (var v in speedShares.Values) m = Mathf.Min(m, v); return m; } }
        // MOVE-LOAD: why the body is slow, for the HUD ("snow x0.84 wind x0.70 load x0.90"); empty when the rules do not say
        public string MoveNote = "";
        public float SpeedFactor = 1f;
        public float Speed;    // current flat speed, m/s
        public float SprintShare; // 0..1 how much of a sprint we are in (the camera reads it)

        CharacterController cc; Vector3 flatVel; float vy, airTop; bool airSprint;
        /// <summary>ANIM-3: he hangs or climbs over a gap: the body stays where it is (no walk, no gravity). Without it the hidden body fell on under a climb begun in the air</summary>
        public bool Held; public int HeldFrames { get; private set; }
        public Vector3 FlatVelocity => flatVel; // the walked velocity before gravity
        public void Jump(float up) { vy = up; arc = false; }
        // ANIM-3 (director 12-23, a jump that hangs): this jump has its own gravity while he goes slower up or down than softV: softG
        // instead of the walk's. Faster than that (the take-off, the way down, a long fall) it is the walk's own. The step is exact, so
        // the height and the time are the same at any frame rate. It ends on the ground, at a ceiling and on a teleport
        /// <summary>ANIM-3: in the air of a jump with no move key held he keeps his speed and loses only this much of it, m/s each second (under 0: he stops as he does on the ground). The jump sets it</summary>
        public float AirBrake { get; set; } = -1f;
        bool arc; float arcV, arcG;
        public void Jump(float up, float softV, float softG) { vy = up; arc = true; arcV = Mathf.Max(0f, softV); arcG = Mathf.Max(0.1f, softG); }
        /// <summary>One step of the jump: v is the speed up, m/s, and goes on to the end of the step; returns the way up, m (pure; tested)</summary>
        public static float ArcStep(ref float v, float gravity, float softV, float softG, float dt)
        {
            float up = 0f;
            for (int i = 0; i < 3 && dt > 0f; i++)
            {
                bool fast = v > softV, soft = !fast && v > -softV; float a = soft ? softG : gravity, t = fast ? (v - softV) / a : soft ? (v + softV) / a : dt;
                bool whole = t >= dt; if (whole) t = dt; up += v * t - 0.5f * a * t * t; v = whole ? v - a * t : fast ? softV : -softV; dt -= t;
            }
            return up;
        }
        public CharacterController Controller => cc ? cc : cc = GetComponent<CharacterController>();
        public bool Grounded => Controller.isGrounded || riding;
        // WATER-1 (director 12-26): deeper than about his chest he floats and swims at the surface; he never walks under water. Held by the
        // water as loose snow holds a sledge (riding). Only bodies that can swim (the player); every number is in WaterSettings
        [System.NonSerialized] public bool CanSwim;
        public bool Swimming { get; private set; }
        /// <summary>While he swims: the water's surface at him, world height, m</summary>
        public float SwimLevel { get; private set; }
        // step B. Under: no strength left, his head goes under (his body's rules set it, ColdBody takes the health). It ends when he can stand or is out
        public bool Under { get; private set; }
        public void GoUnder() { if (Swimming && !Under) { Under = true; sinkT = 0f; Sinkings++; } }
        /// <summary>The current took him off his feet: he is in the swimming state in any depth over the knee</summary>
        public bool Swept { get; private set; }
        /// <summary>The flow at him, m/s, and how much of it moves him now (added to his own speed; not in FlatVelocity)</summary>
        public Vector2 FlowHere { get; private set; } public Vector3 Drift { get; private set; }
        /// <summary>How far he is toward being swept, 0..1 (he staggers)</summary>
        public float Stagger => Swept ? 1f : Mathf.Clamp01(sweepT / Mathf.Max(0.01f, WaterSettings.Live.sweepS));
        /// <summary>Thin ice does not crack under him before this time (he has just climbed out onto it)</summary>
        [System.NonSerialized] public float SafeIceUntil;
        public int Sweeps { get; private set; } public int Sinkings { get; private set; } public int LetGos { get; private set; } public string LetGoWhy { get; private set; } = "";
        float sinkT, sweepT, pushT;
        // what he cannot swim with (wood in his arms, a core): each system says if he has it and how it leaves him, by key like the loads
        readonly System.Collections.Generic.Dictionary<object, (System.Func<bool> has, System.Action drop)> cargo = new System.Collections.Generic.Dictionary<object, (System.Func<bool>, System.Action)>();
        public void SetCargo(object who, System.Func<bool> has, System.Action drop) { if (who == null) return; if (has == null) cargo.Remove(who); else cargo[who] = (has, drop); }
        public bool HasCargo { get { foreach (var c in cargo.Values) if (c.has()) return true; return false; } }
        void LetGo(string why)
        {
            bool any = false; foreach (var c in new System.Collections.Generic.List<(System.Func<bool> has, System.Action drop)>(cargo.Values)) if (c.has()) { c.drop(); any = true; }
            pushT = 0f; if (any) { LetGos++; LetGoWhy = why; }
        }
        /// <summary>The share of the flow that moves him at this depth: 0 to the knee, pushWaist at the waist, 1 where he swims (pure; tested)</summary>
        public static float PushShare(WaterSettings ws, float depthShare) => depthShare <= ws.knee ? 0f : depthShare < ws.waist ? ws.pushWaist * Mathf.InverseLerp(ws.knee, ws.waist, depthShare) : Mathf.Lerp(ws.pushWaist, 1f, Mathf.InverseLerp(ws.waist, ws.swimFrom, depthShare));
        // the current, before he moves
        void FlowStep(IWaterGround wg, Vector3 p)
        {
            FlowHere = Vector2.zero; Drift = Vector3.zero; if (!CanSwim || wg == null) { sweepT = 0f; return; }
            var ws = WaterSettings.Live; float share = WaterHere / Mathf.Max(0.1f, Settings.height); if (share <= ws.knee && !Swimming) { sweepT = 0f; return; }
            FlowHere = wg.Flow(p.x, p.z); float f = FlowHere.magnitude; if (Swimming || Grounded) { var d = FlowHere * (Swimming ? 1f : PushShare(ws, share)); Drift = new Vector3(d.x, 0f, d.y); }
            if (Swimming) { sweepT = 0f; if (f >= ws.sweepMs) Swept = true; return; }
            sweepT = Grounded && share > ws.waist && f >= ws.sweepMs ? sweepT + Time.deltaTime : 0f;
            if (sweepT >= ws.sweepS && sweepT > 0f) { sweepT = 0f; Swept = true; Sweeps++; }
        }
        // with wood or a core he stops where the next step would be over his chest; pushing on lets it go
        bool StopsHere(IWaterGround wg, Vector3 p, Vector3 want)
        {
            if (!CanSwim || wg == null || cargo.Count == 0 || Swimming || Swept || !Grounded || want.sqrMagnitude < 0.0025f) { pushT = 0f; return false; }
            var ws = WaterSettings.Live; var a = p + want.normalized * (0.35f + flatVel.sqrMagnitude / 40f);
            if (wg.WaterDepth(a.x, a.z) < ws.swimFrom * Settings.height - 0.03f || !HasCargo) { pushT = 0f; return false; }
            pushT += Time.deltaTime; if (pushT < ws.letGoS) return true; LetGo("he pushed on at the chest"); return false;
        }
        const float SlipOver = 0.15f; // m over his swimming height; a body on a bank it can walk stands lower than this
        /// <summary>Frames he slipped off something under the water (for the gate)</summary>
        public int Slips { get; private set; }
        void SwimStep()
        {
            bool was = Swimming; Swimming = false; if (!CanSwim || !(Ground is IWaterGround wg)) { Under = Swept = false; return; }
            var ws = WaterSettings.Live; var q = transform.position; float h = Settings.height, floats = ws.swimFrom * h, deep = wg.WaterDepth(q.x, q.z), stand = Mathf.Min(ws.standFrom, ws.swimFrom) * h;
            if (Swept && (deep < ws.knee * h || deep < stand && FlowHere.magnitude < ws.sweepMs)) Swept = false; // he finds his feet
            if (deep < (Swept ? ws.knee * h : was ? stand : floats) || !wg.WaterLevel(q.x, q.z, out float level)) { Under = Swept = false; return; }
            if (Under) { floats = h + ws.underM; sinkT += Time.deltaTime; }
            float hold = level - floats; if (Swept || Under) hold = Mathf.Max(hold, SupportHeight(q.x, q.z)); /* never into the bed */ bool caught = (was || Controller.isGrounded) && HeldSpeedShare > 0.05f && q.y < level - 0.05f; // his feet caught on the steep side of the ice under the water: he stood there and could not leave (seed 2)
            if (!caught && q.y > hold + (was ? 0.3f : 0f)) return; // still falling toward it, or climbed out over it
            Swimming = true; SwimLevel = level; riding = true; vy = 0f; arc = false; if (cargo.Count > 0 && HasCargo) LetGo(Swept ? "the current took him" : "he fell in");
            float up = Mathf.Max(hold - q.y, -2f * Time.deltaTime); if (Mathf.Abs(up) > 0.0005f) Controller.Move(Vector3.up * up); // up at once: his head is never under
            q = transform.position;
            if (hold - q.y > 0.1f && up > 0f) { q.y = hold; transform.position = q; Physics.SyncTransforms(); }
            else if (q.y > hold + SlipOver && !(Under && sinkT < 0.8f)) /* not while he is going down */ // something under the water holds him up (the steep side of the ice): he slips off it, toward the deeper water
            {
                Vector3 off = Vector3.zero; for (int k = 0; k < 8; k++) { var o = Quaternion.Euler(0f, k * 45f, 0f) * Vector3.forward; off += o * wg.WaterDepth(q.x + o.x * 0.5f, q.z + o.z * 0.5f); }
                if (off.sqrMagnitude > 1e-4f) { Slips++; Controller.Move(off.normalized * (ws.swimMs * 0.5f * Time.deltaTime)); }
            }
        }
        bool Sinks => SinkInLooseSnow && Ground is IFirmGround;
        // S0-MOVE-3: the share of the loose snow this body sinks through when it sinks. 1 (default) = down to the firm support, as
        // before; under 1 the loose snow holds it up (a wide low load: a sledge rides on top up to its bearing limit).
        public float SinkShare = 1f;
        bool riding; // held up by loose snow this frame (no collider under it there)
        // the height the feet stand on at (x, z): the firm support when sinking (less what the loose snow bears), else the snow surface
        public float SupportHeight(float x, float z)
        {
            if (Ground == null) return 0f;
            if (!Sinks) return Ground.SurfaceHeight(x, z);
            var f = (IFirmGround)Ground; float h = f.FirmHeight(x, z);
            return SinkShare < 1f ? h + f.LooseDepth(x, z) * (1f - Mathf.Clamp01(SinkShare)) : h;
        }
        // how deep the feet are in loose snow here (0 when not sinking)
        public float SunkDepth => Sinks && Ground != null ? Mathf.Max(0f, Ground.SurfaceHeight(transform.position.x, transform.position.z) - transform.position.y) : 0f;

        // SLOPE-50: the move rules may need a higher controller limit than the body settings give (0 = the settings' own)
        public float MinSlopeLimitDeg;
        public void ApplyBody()
        {
            var c = Controller; var s = Settings; if (s == null) return;
            c.height = s.height; c.radius = s.radius; c.center = new Vector3(0f, s.height * 0.5f, 0f);
            c.slopeLimit = Mathf.Max(s.slopeLimitDeg, MinSlopeLimitDeg); c.stepOffset = Swimming ? 0f : s.stepOffset; c.skinWidth = 0.04f; c.minMoveDistance = 0f;
        }

        // put the feet on the surface at (x, z), facing yaw
        public void Place(Vector3 p, float yaw)
        {
            if (Ground != null) p.y = SupportHeight(p.x, p.z) + 0.05f;
            Teleport(p, yaw);
        }
        // put it exactly there (it falls from there)
        public int Teleports { get; private set; } // ANIM-3: how often he was put somewhere (a climb in progress ends when it was not the climb that moved him)
        public void Teleport(Vector3 p, float yaw)
        { Teleports++;
            var c = Controller; c.enabled = false;
            transform.SetPositionAndRotation(p, Quaternion.Euler(0f, yaw, 0f)); Yaw = yaw;
            Physics.SyncTransforms(); // else the controller moves on from where physics last saw it
            c.enabled = true; flatVel = Vector3.zero; vy = 0f; arc = false; Under = Swept = false; sweepT = pushT = 0f; Drift = Vector3.zero;
        }

        // the speed share in snow of this depth: 1 up to the knee, down to deepFactor at the waist and deeper (pure; tested)
        public static float SnowSlow(float depth, float knee, float waist, float deepFactor)
        {
            if (depth <= knee) return 1f;
            float t = Mathf.InverseLerp(knee, Mathf.Max(knee + 0.01f, waist), depth);
            return Mathf.Lerp(1f, deepFactor, Mathf.SmoothStep(0f, 1f, t));
        }

        // ICE-WET-1: water soaks the body up to its depth's share; out of it the body dries, very slowly in the open, faster by heat
        public static float WetStep(WalkerSettings s, float wet, float waterDepth, float heatC, float dt)
        {
            float soak = Mathf.Clamp01(waterDepth / Mathf.Max(0.05f, s.wetFullDepth));
            if (wet < soak) return Mathf.MoveTowards(wet, soak, s.wetInPerS * dt);
            return Mathf.Max(soak, wet - (s.dryOpenPerS + s.dryPerHeatC * Mathf.Max(0f, heatC)) * dt);
        }
        static float WaterTop(IWaterGround wg, Vector3 p) => wg != null && wg.WaterLevel(p.x, p.z, out float l) ? l : float.MinValue;
        void OnEnable() { WalkerEnv.Join(this); }
        void OnDisable() { WalkerEnv.Leave(this); if (CanSwim) FKey.NoHands = false; }

        void Update()
        {
            var s = Settings; if (s == null) return;
            WalkerEnv.Feed(this); // ENV-ALL: the same world for every body, first
            ApplyBody();
            var p = transform.position;
            // CRUSTWALK: the packed crust is firm, walked on at full speed: only the loose snow above it slows you
            float all = Ground != null ? Ground.SnowDepth(p.x, p.z) : 0f;
            SnowHere = Ground is IFirmGround fg ? fg.LooseDepth(p.x, p.z) : all;
            CrustHere = Mathf.Max(0f, all - SnowHere); // packed snow (the crust + trodden paths)
            SpeedFactor = SnowSlow(SnowHere, s.kneeDepth, s.waistDepth, s.deepSnowFactor);
            var wg = Ground as IWaterGround; WaterHere = wg != null ? wg.WaterDepth(p.x, p.z) : 0f;
            if (WaterHere > 0f) SpeedFactor *= SnowSlow(WaterHere, s.wadeFreeDepth, s.wadeDeepDepth, s.wadeFactor);
            Wet = WetStep(s, Wet, WaterHere, Env.Fed ? Env.HeatC : 0f, Time.deltaTime);
            if (CanSwim && WaterHere > WaterSettings.Live.wetFrom * s.height && transform.position.y < WaterTop(wg, p) - 0.05f) Wet = 1f; // WATER-1 step B: past the knee, soaked at once (not on a jetty over it)
            var m = Vector2.ClampMagnitude(Move, 1f);
            // ANIM-6 (director 12-23: Shift in the air made him faster): a sprint begins and ends on the ground. In the air he keeps the one he left it with, at the speed he had, whatever Shift does
            bool ground = Controller.isGrounded || riding;
            if (ground) { airSprint = Sprint; airTop = flatVel.magnitude; }
            bool run = airSprint && m.y > 0.1f, sprinting = run;
            float top = (sprinting ? s.sprintSpeed : s.walkSpeed) * SpeedFactor;
            var want = Quaternion.Euler(0f, Yaw, 0f) * new Vector3(m.x, 0f, m.y) * top;
            if (Held) { HeldFrames++; Swimming = Under = Swept = false; Drift = Vector3.zero; flatVel = Vector3.zero; vy = 0f; arc = false; Speed = 0f; return; }
            float rate = Mathf.Max(s.walkSpeed, s.sprintSpeed) / Mathf.Max(0.01f, s.accelTime);
            float turn = s.turnSpeedDeg;
            if (Rules != null)
            {
                var dir = Quaternion.Euler(0f, Yaw, 0f) * new Vector3(m.x, 0f, m.y);
                var st = new WalkStep { Target = want, Rate = rate, TurnDeg = turn, Sprinting = sprinting };
                Rules.Step(this, dir, run, Time.deltaTime, ref st);
                want = st.Target; rate = st.Rate; turn = st.TurnDeg; sprinting = st.Sprinting;
            }
            if (!ground && run) want = Vector3.ClampMagnitude(want, Mathf.Max(airTop, s.walkSpeed)); // the run-up had not reached the full sprint: it is not reached in the air
            FlowStep(wg, p);
            if (Swimming) { var ws = WaterSettings.Live; want = Quaternion.Euler(0f, Yaw, 0f) * new Vector3(m.x, 0f, m.y) * (Under ? ws.underMs : ws.swimMs); rate = ws.swimMs / Mathf.Max(0.02f, ws.swimAccelS); sprinting = false; } // WATER-1: one speed, whatever he stands over
            if (speedShares.Count > 0) want *= HeldSpeedShare;
            if (StopsHere(wg, p, want)) { want = Vector3.zero; rate = Mathf.Max(rate, 20f); }
            if (AirBrake >= 0f && !Controller.isGrounded && !riding && m.sqrMagnitude < 1e-4f && HeldSpeedShare > 0.99f) { rate = AirBrake; want = Vector3.zero; }
            flatVel = Vector3.MoveTowards(flatVel, want, rate * Time.deltaTime);
            if (ground) SprintShare = Mathf.MoveTowards(SprintShare, sprinting ? 1f : 0f, Time.deltaTime * 3f);

            var c = Controller;
            // on the ground: press down hard enough to follow the slope at this speed (else isGrounded flickers going downhill)
            if (arc && vy < 0f && (c.isGrounded || riding)) arc = false;
            if (c.isGrounded && vy < 0f) vy = -Mathf.Max(4f, flatVel.magnitude * 1.2f);
            if (arc)
            {
                float up = ArcStep(ref vy, s.gravity, arcV, arcG, Time.deltaTime);
                if ((c.Move((flatVel + Drift) * Time.deltaTime + Vector3.up * up) & CollisionFlags.Above) != 0 && vy > 0f) { vy = 0f; arc = false; } // his head at a ceiling: down at once, no hanging under it
            }
            else { vy = Swimming ? 0f : vy - s.gravity * Time.deltaTime; c.Move((flatVel + Drift + Vector3.up * vy) * Time.deltaTime); }
            var v = c.velocity; v.y = 0f; Speed = Mathf.Min(v.magnitude, (v - Drift).magnitude); // his own speed: the current's is not his legs'
            // riding on loose snow: the collider is the firm support below, so the snow's bearing holds the body here instead
            riding = false;
            if (Sinks && SinkShare < 1f && Ground.Contains(transform.position.x, transform.position.z))
            {
                var q = transform.position; float hold = SupportHeight(q.x, q.z);
                if (q.y <= hold + 0.02f) { q.y = hold; transform.position = q; Physics.SyncTransforms(); if (vy < 0f) vy = 0f; riding = true; }
            }

            SwimStep(); /* WATER-1 */ if (CanSwim) FKey.NoHands = Swimming;

            if (flatVel.sqrMagnitude > 0.04f)
            {
                var face = Quaternion.LookRotation(new Vector3(flatVel.x, 0f, flatVel.z));
                transform.rotation = Quaternion.RotateTowards(transform.rotation, face, turn * Time.deltaTime);
            }
            // never below the ground (a rebuilt chunk can leave the feet under it for a frame)
            if (Ground != null && Ground.Contains(transform.position.x, transform.position.z))
            {
                float floor = SupportHeight(transform.position.x, transform.position.z);
                if (transform.position.y < floor - 0.3f) Place(transform.position, transform.eulerAngles.y);
            }
        }
    }
}
