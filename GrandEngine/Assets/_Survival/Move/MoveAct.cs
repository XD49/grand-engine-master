using System.Collections.Generic;
using GE.Survival.Core;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Move
{
    // MOVE-1 (director 12-20, "not jumping, but we can climb up the 1 metre"): heavy and loaded, not acrobatic.
    //   CLIMB: Space while moving toward a ledge 0.35-1.1 m high (FALL-1 12-20: was 1.0; a floor top on a 1-high piece is 1.08) (found by its shape: a face in front, a top within the height, room
    //     on top; a fence piece, a slab, a rock or a terrain step alike) = a pull up onto it, climbS, a little stamina. Higher: no.
    //     Space with no ledge does nothing on a single tap (there is no jump).
    //   DIVE: double-tap Space with a direction held, or Left Ctrl with a direction held: the body throws itself about diveM that
    //     way (shorter in deep snow, by the walk's own snow share), lands prone, gets up in getUpS. No invincibility: only the
    //     body moving keeps him safe. Not enough stamina: a stumble and a breath ("no"), never silent.
    //   Busy (climbing, diving, prone, stumbling): no shooting (the gun reads MoveAct.Busy).
    // It holds the Walker still (its speed share) and moves the controller itself; Core is untouched.
    [System.Serializable]
    public sealed class MoveActSettings
    {
        [Tooltip("Climb: a ledge from this high (lower: the walk steps it) up to this high, m; the pull takes this long, s; stamina")] public float climbMinM = 0.35f, climbMaxM = 1.1f, climbS = 1.0f, climbStamina = 8f;
        [Tooltip("Climb: the ledge's face must be within this of the body's front, m")] public float climbReachM = 1.0f;
        [Tooltip("Dive: this far on firm ground, m; in the air this long, s; stamina; prone, then up in this long, s")] public float diveM = 3f, diveS = 0.45f, diveStamina = 18f, getUpS = 0.8f;
        [Tooltip("Dive: deep snow shortens it by the walk's snow share, but never under this share")] public float diveSnowMin = 0.35f;
        [Tooltip("Double-tap Space: the second tap within this, s; a direction held counts from this much stick, 0..1")] public float tapS = 0.4f, dirMin = 0.3f;
        [Tooltip("Refused (no stamina): the stumble lasts this long, s")] public float refuseS = 0.5f;
        [Tooltip("ANIM-3 jump (Space with nothing to climb): this high, m (0 = no jump); not again within this of the last, s")] public float jumpM = 0.51f, jumpAgainS = 0.25f;
        [Tooltip("ANIM-3 (director 12-23): the jump is this long in the air on level ground, s: over what the walk's gravity alone gives (0.45 s for 0.51 m, 0.63 s for 1 m), he hangs at the top for the rest; under it, the jump is that much quicker up and down. 0 = the walk's gravity all the way (with jumpM 0.55: the old jump)")] public float jumpAirS = 0.65f;
        [Tooltip("ANIM-3: the hang begins this far through the way up, as a share of the time that the walk's gravity alone would take up (smaller = a longer and flatter arc, larger = a quick rise and a short, floating top)")] [Range(0.2f, 0.95f)] public float jumpHangFrom = 0.63f;
        [Tooltip("ANIM-3 jump: in the air he covers this much more ground than the walk alone would (1 = none): a running jump reaches further than a walk of the same time")] public float jumpReach = 1.3f; [Tooltip("ANIM-3 (Coder 2, 12-23: W let go in the air killed his speed, and he fell into the gap): with no move key held in the air of a jump he keeps his speed but for this much, m/s each second (under 0 = he stops at once, as on the ground)")] public float jumpBrake = 0.5f;
    }

    public sealed class MoveAct : MonoBehaviour
    {
        public MoveActSettings settings = new MoveActSettings();
        public enum Act { None, Climb, Dive, Prone, Refuse }
        public Act Now { get; private set; }
        public static readonly List<MoveAct> All = new List<MoveAct>();
        public static MoveAct I => All.Count > 0 ? All[0] : null;
        public static bool Busy { get { if (Time.time < KnockedUntil) return true; foreach (var a in All) if (a && a.Now != Act.None) return true; return false; } }
        public static float KnockedUntil = -9f; // KNOCK-FIX: a knock-down (Swarm.KnockDown) holds Busy till he is up: no gun on the ground
        // TWO-PLAYS (12-23): Play starts without a domain reload here, so a static lives into the next Play, whose clock starts at 0 again: KnockedUntil from a fall
        // in the Play before held Busy (no jump, no climb, no hold) till the new clock had passed it
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics()
        {
            KnockedUntil = -9f;
            All.Clear();
            puff = null;
            Puffs = 0;
            Heard.Clear();
        }
        public void Cancel() { if (Now != Act.None) End(); } // a knock-down ends a dive or climb
        [System.NonSerialized] public bool InputOn = true; // off: only the calls below act (the gates may still drive the keys)

        // read-outs (gates)
        public int Climbs { get; private set; }
        public int Dives { get; private set; }
        public int Jumps { get; private set; } /// <summary>ANIM-3: in the air from a jump (not from walking off an edge)</summary>
        public bool InJump => jumpAir;
        [System.NonSerialized] public bool NoJump; // the body is on a climb or on its hands (the animation driver sets it)
        float jumpT = -9f; bool jumpAir; Vector3 jumpPush; float jumpPushY;
        /// <summary>The speed up that carries a body this high against this gravity, m/s</summary>
        public static float JumpSpeed(float heightM, float gravity) => Mathf.Sqrt(2f * Mathf.Max(0f, heightM) * Mathf.Max(0.01f, gravity));
        /// <summary>ANIM-3: the jump heightM high and airS long: the speed up at the start, the speed under which he hangs and the gravity there. An airS under the walk's own time is one stronger gravity up and down; 0 is the walk's (pure; tested)</summary>
        public static void JumpArc(float heightM, float airS, float hangFrom, float gravity, out float up, out float softV, out float softG)
        {
            up = JumpSpeed(heightM, gravity); softV = 0f; softG = gravity; float rise = up / Mathf.Max(0.01f, gravity), half = airS * 0.5f; if (airS <= 0f || heightM <= 0f) return;
            if (half <= rise) { softG = 2f * heightM / (half * half); softV = up = softG * half; return; }
            float a = Mathf.Clamp(hangFrom, 0.05f, 0.98f) * rise, b = half - a; softG = (heightM - 0.5f * gravity * a * a) / (b * (a + 0.5f * b)); softV = softG * b; up = softV + gravity * a;
        }
        /// <summary>ANIM-3: how long the last jump goes up, s (the jump clip is shown that long), and how high, m</summary>
        public float JumpRiseS { get; private set; } public float JumpHighM { get; private set; }
        /// <summary>ANIM-3: a plain jump from the ground. The walk goes on in the air; the fall rules judge the landing as any other.</summary>
        /// <param name="heightM">over 0: this high instead of jumpM (a low top in front: just the lift it needs)</param> <param name="push">with no move key held he is carried this way in the air, m/s (onto the low top)</param> <param name="pushFromM">...once his feet are this far over where he jumped, m (else his toes go into the face of the top)</param>
        public bool Jump(string binding, float heightM = 0f, Vector3 push = default, float pushFromM = 0f)
        {
            if (!w || w.Swimming || KneeDeep || Now != Act.None || Held || NoJump || settings.jumpM <= 0f || !w.Grounded || Time.time - jumpT < settings.jumpAgainS || Time.time < KnockedUntil) return false;
            jumpT = Time.time; jumpAir = true; jumpPush = push; jumpPushY = transform.position.y + pushFromM; LastBinding = binding; Jumps++;
            float h = heightM > 0f ? heightM : settings.jumpM, g = w.Settings != null ? w.Settings.gravity : 20f; JumpHighM = h;
            if (settings.jumpAirS <= 0f) { float v = JumpSpeed(h, g); JumpRiseS = v / g; w.Jump(v); return true; }
            JumpArc(h, settings.jumpAirS * Mathf.Sqrt(h / Mathf.Max(0.05f, settings.jumpM)), settings.jumpHangFrom, g, out float up, out float softV, out float softG); JumpRiseS = (up - softV) / g + softV / softG; w.Jump(up, softV, softG); return true;
        }
        public int Refusals { get; private set; }
        public int ClimbTooHigh { get; private set; }  // Space at a face higher than climbMaxM: no climb
        public string LastBinding { get; private set; } = "";
        public float LastDiveM { get; private set; }   // flat distance the last dive moved, m
        public float LastDiveWant { get; private set; } // what it was asked to move (snow counted), m
        public float LastRise { get; private set; }    // the last climb's height, m
        public float LastProneS { get; private set; }  // how long he lay, s
        public string LedgeNote { get; private set; } = ""; // why the last Space found no ledge (gates)
        public float Tip { get; private set; }         // 0..1 the body's tip now (seen)

        Walker w; CharacterController cc; MoveBody body; Transform look; Quaternion lookBase; bool lookHeld;
        float t0, tapT = -9f; bool rustled; Vector3 dir, from, to; float want, rise;
        static ParticleSystem puff;

        void Awake() { w = GetComponent<Walker>(); cc = GetComponent<CharacterController>(); body = GetComponent<MoveBody>(); }
        void OnEnable() { if (!All.Contains(this)) All.Add(this); }
        void OnDisable() { All.Remove(this); if (w) w.AirBrake = -1f; End(); }

        Vector3 HeldDir()
        {
            if (!w) return Vector3.zero; var m = Vector2.ClampMagnitude(w.Move, 1f); if (m.magnitude < settings.dirMin) return Vector3.zero;
            var d = Quaternion.Euler(0f, w.Yaw, 0f) * new Vector3(m.x, 0f, m.y); d.y = 0f; return d.normalized;
        }
        bool KneeDeep => w && w.CanSwim && w.Settings != null && w.WaterHere > WaterSettings.Live.knee * w.Settings.height; // WATER-1 step B (Systems' own rule): no jump and no dodge past the knee
        bool Held => w && w.HeldSpeedShare < 0.05f && Now == Act.None; // something else holds him fully (a knock-down, a drag): no acts; a hurt or loaded walk does not stop them

        void Update()
        {
            if (!w) return;
            w.AirBrake = jumpAir && Now == Act.None ? settings.jumpBrake : -1f;
            if (Now != Act.None) { jumpAir = false; Step(); return; }
            if (jumpAir) { if ((w.Grounded && Time.time - jumpT > 0.1f) || Time.time - jumpT > 3f || NoJump) jumpAir = false; else if (cc && cc.enabled) { if (jumpPush != Vector3.zero && w.Move.sqrMagnitude < 0.01f) { if (jumpPushY > float.MinValue && transform.position.y >= jumpPushY) { jumpPushY = float.MinValue; } if (jumpPushY == float.MinValue) cc.Move(jumpPush * Time.deltaTime); } else if (settings.jumpReach > 1f) cc.Move(w.FlatVelocity * ((settings.jumpReach - 1f) * Time.deltaTime)); } }
            if (WaterOut(Time.deltaTime) || w.Swimming) return;
            var kb = Keyboard.current; if (!InputOn || kb == null || Held) return;
            if (kb.leftCtrlKey.wasPressedThisFrame) { var d = HeldDir(); if (d != Vector3.zero) Dive(d, "Left Ctrl"); return; }
            if (kb.spaceKey.wasPressedThisFrame) Space();
        }

        // ---- WATER-1: out of the water. He pushes toward a bank or an ice edge for a moment and climbs it: no key to find, and it is free
        // (a man with no breath left must still get out). Swimming: any edge near enough. Standing in water: only where the way is too steep to wade
        public int ClimbedOut { get; private set; }
        /// <summary>Gates: why the last push found no way out</summary>
        public string OutNote { get; private set; } = "";
        float outT;
        bool WaterOut(float dt)
        {
            if (!w.CanSwim || !(w.Ground is IWaterGround wg)) return false;
            var d = HeldDir(); var me = transform.position; var ws = WaterSettings.Live;
            if (d == Vector3.zero || Held || Time.time < KnockedUntil || w.WaterHere < 0.3f || (!w.Swimming && (w.Speed > 0.2f || !w.Grounded)) || !wg.WaterLevel(me.x, me.z, out float level)) { outT = 0f; return false; }
            OutNote = $"no edge within {ws.outReachM:0.0} m"; Vector3 top = default; bool found = false; float worst = 0f; var side = new Vector3(d.z, 0f, -d.x);
            for (float r = 0.3f; r <= ws.outReachM + (found ? 1f : 0f); r += 0.1f)
            {
                var q = me + d * r; if (wg.WaterDepth(q.x, q.z) > 0.02f) { if (found) break; continue; }
                q.y = w.SupportHeight(q.x, q.z); if (q.y < level - 0.08f) continue;
                if (q.y > level + ws.outHighM) { if (!found) OutNote = $"the edge at {r:0.0} m is {q.y - level:0.00} m over the water"; break; }
                var t = q + d * 0.3f; if (wg.WaterDepth(t.x, t.z) > 0.02f) { OutNote = $"a scrap at {r:0.0} m, water behind it"; continue; }
                t.y = w.SupportHeight(t.x, t.z); if (t.y > level + ws.outHighM + 0.3f) continue;
                if (Physics.CheckCapsule(t + Vector3.up * 0.9f, t + Vector3.up * (cc.height - cc.radius), cc.radius * 0.8f, ~0, QueryTriggerInteraction.Ignore)) { OutNote = $"no room at {r:0.0} m"; continue; }
                // where he can stand: half a metre round it nothing falls away or rises much (right at an ice edge the bed beside it reads as a slope, and he slid back in)
                float off = 0f; for (int k = 0; k < 4; k++) { var a = t + (k == 0 ? d : k == 1 ? -d : k == 2 ? side : -side) * 0.5f; off = Mathf.Max(off, Mathf.Abs(w.SupportHeight(a.x, a.z) - t.y)); }
                if (!found || off < worst) { top = t; worst = off; } found = true; if (off < 0.08f) break;
            }
            if (!found) { outT = 0f; return false; }
            outT += dt; if (outT < ws.outHoldS) return false;
            outT = 0f; top.y += 0.02f; Climb(top, top.y - me.y, true); w.SafeIceUntil = Time.time + settings.climbS + ws.outSafeS; ClimbedOut++; OutNote = $"out, {top.y - level:0.00} m over the water"; return true;
        }

        // Space: a climb at a ledge at once; else a jump (ANIM-3; the double-tap dive is gone)
        public void Space()
        {
            float now = Time.time; var d = HeldDir();
            if (d != Vector3.zero)
            {
                if (Ledge(d, out var top, out float r, out bool tooHigh)) { tapT = -9f; Climb(top, r); return; }
                if (tooHigh) ClimbTooHigh++;
            }
            Jump("Space"); // ANIM-3: no ledge: a jump (the dodge is on Left Ctrl only)
        }

        // the ledge in direction d: a face within reach, its top within the height, room for the body on it
        public bool Ledge(Vector3 d, out Vector3 top, out float r, out bool tooHigh)
        {
            top = Vector3.zero; r = 0f; tooHigh = false; if (!cc) return false;
            var S = settings; var feet = transform.position; float rad = cc.radius, h = cc.height; d.y = 0f; d.Normalize();
            RaycastHit face = default; bool hitFace = false;
            foreach (float y in new[] { S.climbMinM * 0.6f, S.climbMinM + 0.1f, Mathf.Max(S.climbMinM + 0.15f, S.climbMaxM * 0.8f) })
                if (Physics.Raycast(feet + Vector3.up * y, d, out var hf, rad + S.climbReachM, ~0, QueryTriggerInteraction.Ignore) && hf.collider != cc && !hf.collider.attachedRigidbody && Vector3.Dot(hf.normal, Vector3.up) < 0.6f) { face = hf; hitFace = true; break; }
            if (!hitFace) { LedgeNote = "no face within reach"; return false; }
            var over = face.point + d * 0.3f; over.y = feet.y + S.climbMaxM + 2f;
            if (!Physics.Raycast(over, Vector3.down, out var hTop, S.climbMaxM + 2f + 0.5f, ~0, QueryTriggerInteraction.Ignore) || hTop.collider == cc) { LedgeNote = $"face {face.collider.name} at {face.distance:0.00} m (y {face.point.y - feet.y:0.00} over his feet, normal {face.normal}): no top ({NoTopWhy(over, S.climbMaxM + 2.5f, feet.y)})"; return false; }
            r = hTop.point.y - feet.y;
            if (r > S.climbMaxM + 0.02f) { tooHigh = true; LedgeNote = $"face {face.collider.name}: top {r:0.00} m, too high"; return false; }
            if (r < S.climbMinM) { LedgeNote = $"face {face.collider.name}: top {r:0.00} m, a step"; return false; }
            var stand = face.point + d * (rad + 0.15f); stand.y = hTop.point.y + 0.02f;
            if (!Physics.Raycast(new Vector3(stand.x, hTop.point.y + 2f, stand.z), Vector3.down, out var hStand, 2.6f, ~0, QueryTriggerInteraction.Ignore) || Mathf.Abs(hStand.point.y - hTop.point.y) > 0.25f) { LedgeNote = "the top does not reach under his feet"; return false; } // the top reaches under where he stands
            stand.y = hStand.point.y + 0.02f;
            if (Physics.CheckCapsule(stand + Vector3.up * (rad + 0.08f), stand + Vector3.up * (h - rad), rad * 0.9f, ~0, QueryTriggerInteraction.Ignore)) { LedgeNote = "no room on top"; return false; } // no room on top
            top = stand; LedgeNote = "ok"; return true;
        }

        // FALL-1b: what the top ray met (all hits, his own capsule marked), for the ledge note
        string NoTopWhy(Vector3 o, float len, float feetY)
        {
            var hs = Physics.RaycastAll(o, Vector3.down, len, ~0, QueryTriggerInteraction.Ignore); System.Array.Sort(hs, (x, y) => x.distance.CompareTo(y.distance));
            var sb = new System.Text.StringBuilder($"from {o.y - feetY:0.00} m over his feet, {hs.Length} hits:");
            foreach (var h in hs) sb.Append($" {h.collider.name}{(h.collider == cc ? " (his own)" : "")} at {h.point.y - feetY:0.00}");
            return sb.ToString();
        }
        bool Pay(float cost)
        {
            if (!body || body.Spec == null || !body.Spec.usesStamina) return true;
            if (body.Stamina < cost) return false;
            body.Stamina -= cost; body.StaminaSpent += cost; return true;
        }
        void Refuse()
        {
            Refusals++; Begin(Act.Refuse); Say("effort_breath", transform.position + Vector3.up * 1.6f, 0.7f, 0.75f); Say("cant_thud", transform.position + Vector3.up, 0.35f, 0.9f);
        }

        public void Climb(Vector3 top, float r, bool free = false)
        {
            if (Now != Act.None) return; if (!free && !Pay(settings.climbStamina)) { Refuse(); return; }
            Climbs++; LastRise = r; rise = r; from = transform.position; to = top; dir = top - from; dir.y = 0f; dir.Normalize(); Begin(Act.Climb);
            Say("climb_ledge", from + Vector3.up * 1.2f, 0.85f, Random.Range(0.92f, 1.02f));
        }

        public void Dive(Vector3 d, string binding)
        {
            if (Now != Act.None || (w && (w.Swimming || KneeDeep))) return; d.y = 0f; if (d.sqrMagnitude < 0.01f) return; LastBinding = binding;
            if (!Pay(settings.diveStamina)) { Refuse(); return; }
            float snow = body ? body.SnowShare : w.SpeedFactor;
            Dives++; dir = d.normalized; from = transform.position; want = settings.diveM * Mathf.Clamp(snow, settings.diveSnowMin, 1f); LastDiveWant = want; LastDiveM = 0f;
            Begin(Act.Dive); Say("effort_breath", from + Vector3.up * 1.5f, 0.9f, Random.Range(0.95f, 1.05f));
        }

        void Begin(Act a)
        {
            Now = a; t0 = Time.time; if (w) w.SetSpeedShare(this, 0f);
            if (!look) { var an = GetComponentInChildren<Animator>(); look = an ? an.transform : transform.Find("Body"); }
            if (look && !lookHeld) { lookBase = look.localRotation; lookHeld = true; }
        }
        void End()
        {
            Now = Act.None; Tip = 0f; if (w) w.SetSpeedShare(this, 1f);
            if (look && lookHeld) { look.localRotation = lookBase; lookHeld = false; }
        }

        void Step()
        {
            var S = settings; float u = Time.time - t0;
            switch (Now)
            {
                case Act.Climb:
                    if (u >= S.climbS) { w.Teleport(to, transform.eulerAngles.y); End(); Say("footstep_packed", to, 0.7f, 0.9f); }
                    break;
                case Act.Dive:
                    {
                        float step = want / Mathf.Max(0.05f, S.diveS) * Time.deltaTime; if (LastDiveM + step > want) step = Mathf.Max(0f, want - LastDiveM);
                        var p0 = transform.position; if (cc && cc.enabled) cc.Move(dir * step + Vector3.down * 3f * Time.deltaTime);
                        var moved = transform.position - p0; moved.y = 0f; LastDiveM += moved.magnitude;
                        if (u >= S.diveS) { Now = Act.Prone; t0 = Time.time; rustled = false; Land(); }
                        break;
                    }
                case Act.Prone:
                    if (!rustled && u >= S.getUpS * 0.3f) { rustled = true; Say("getup_snow_rustle", transform.position + Vector3.up * 0.4f, 0.7f, Random.Range(0.95f, 1.05f)); } // he gets up: snow off the coat
                    if (u >= S.getUpS) { LastProneS = u; End(); }
                    break;
                case Act.Refuse:
                    if (u >= S.refuseS) End();
                    break;
            }
        }

        void Land()
        {
            var p = transform.position; Say("dive_snow", p, 0.95f, Random.Range(0.94f, 1.04f)); Say("effort_breath", p + Vector3.up * 0.4f, 0.6f, 0.85f);
            Puff(p + dir * 0.9f, 14);
        }

        // the climb's path, after the walk moved (the walk is held at speed 0; this sets where he is)
        void LateUpdate()
        {
            if (Now == Act.None) return; var S = settings; float u = Time.time - t0;
            if (Now == Act.Climb)
            {
                float k = Mathf.Clamp01(u / S.climbS); var p = from;
                float up = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(k / 0.65f)); float fwd = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((k - 0.35f) / 0.65f));
                p.y = Mathf.Lerp(from.y, to.y + 0.05f, up); var flat = Vector3.Lerp(new Vector3(from.x, 0f, from.z), new Vector3(to.x, 0f, to.z), fwd); p.x = flat.x; p.z = flat.z;
                transform.position = p; Physics.SyncTransforms();
                Tip = Mathf.Sin(Mathf.Clamp01(k / 0.8f) * Mathf.PI) * 0.35f; // hands up and on, the chest over the edge, then up
            }
            else if (Now == Act.Dive) Tip = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(u / (S.diveS * 0.7f)));
            else if (Now == Act.Prone) { float g = Mathf.Clamp01((u - S.getUpS * 0.35f) / (S.getUpS * 0.65f)); Tip = 1f - Mathf.SmoothStep(0f, 1f, g); }
            else if (Now == Act.Refuse) Tip = Mathf.Sin(Mathf.Clamp01(u / S.refuseS) * Mathf.PI) * 0.18f; // a stumble forward, caught
            if (look && lookHeld)
            {
                var side = Vector3.Cross(Vector3.up, dir.sqrMagnitude > 0.01f ? dir : transform.forward);
                var baseW = (look.parent ? look.parent.rotation : Quaternion.identity) * lookBase;
                look.rotation = Quaternion.AngleAxis(85f * Tip, side) * baseW; // the head goes the way he throws himself (seen: he lies along the dive)
            }
        }

        // the snow thrown up where he lands
        static void Puff(Vector3 at, int n)
        {
            if (!puff)
            {
                var go = new GameObject("dive snow puff"); puff = go.AddComponent<ParticleSystem>(); puff.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
                var m = puff.main; m.playOnAwake = false; m.loop = false; m.startLifetime = new ParticleSystem.MinMaxCurve(0.6f, 1.1f); m.startSpeed = new ParticleSystem.MinMaxCurve(0.8f, 2.4f);
                m.startSize = new ParticleSystem.MinMaxCurve(0.3f, 0.8f); m.startColor = new Color(0.93f, 0.94f, 0.96f, 0.8f); m.gravityModifier = 0.25f; m.simulationSpace = ParticleSystemSimulationSpace.World; m.maxParticles = 200;
                var e = puff.emission; e.enabled = false; var sh = puff.shape; sh.shapeType = ParticleSystemShapeType.Hemisphere; sh.radius = 0.5f;
                var col = puff.colorOverLifetime; col.enabled = true; var gr = new Gradient(); gr.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) }, new[] { new GradientAlphaKey(0.8f, 0f), new GradientAlphaKey(0f, 1f) }); col.color = gr;
                var sz = puff.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 0.7f, 1f, 1.8f));
                var tex = new Texture2D(32, 32, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, name = "dive puff" };
                for (int y = 0; y < 32; y++) for (int x = 0; x < 32; x++) { float d = Vector2.Distance(new Vector2(x, y), new Vector2(15.5f, 15.5f)) / 15.5f; tex.SetPixel(x, y, new Color(1f, 1f, 1f, Mathf.Clamp01(1f - d) * Mathf.Clamp01(1f - d))); }
                tex.Apply();
                var mat = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit")); mat.mainTexture = tex; mat.SetTexture("_BaseMap", tex);
                mat.SetFloat("_Surface", 1f); mat.SetFloat("_Blend", 0f); mat.SetOverrideTag("RenderType", "Transparent"); mat.renderQueue = 3000;
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha); mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha); mat.SetInt("_ZWrite", 0);
                mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                go.GetComponent<ParticleSystemRenderer>().sharedMaterial = mat;
            }
            puff.transform.position = at; puff.Emit(n); Puffs += n;
        }
        public static int Puffs { get; private set; } // read-out (gates)
        public static readonly List<string> Heard = new List<string>(); // the sound ids played (gates; cleared by them)
        static void Say(string id, Vector3 at, float vol, float pitch) { Sfx.Play(id, at, vol, pitch); if (Heard.Count < 200) Heard.Add(id); }
    }
}
