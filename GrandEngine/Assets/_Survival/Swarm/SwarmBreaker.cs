using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.FireScene;
using UnityEngine;

namespace GE.Survival.Swarm
{
    // SWARM-1d (Lead 12-19 sprint): the wall breaker. One big machine (grey box), not part of the swarm's arrays.
    //   walk: plods at the player. Within chargeFromM it stops and winds up.
    //   wind-up (windS): it lowers on its legs, the vent on its brow opens and glows brighter and brighter, a rising whine
    //     (breaker_windup). Only now is the vent open: a hit there ("eye" collider) does full damage, ventHits kill it. The shell
    //     shrugs off almost everything (armourX of a hit).
    //   charge: a straight run at where the player was, chargeMs fast, turning only turnDeg a second (it turns badly). The first
    //     standing wall cell it runs into is smashed (whatever its strength) and the charge ends there; a hit on the player =
    //     a hard knock-down (thrown back, on the ground downS, no walking) and heavy damage. Past chargeM it skids to a stop.
    //   recover (recoverS): it stands, then walks again.
    // Every number is a start value.
    [System.Serializable]
    public sealed class BreakerSettings
    {
        [Tooltip("HARM-1: what the charger is made of (a row of Tables/materials.csv): its share of each kind of hit, with harm.materials on; the shell share stays on top")] public string material = "metal";
        [Tooltip("LOOT-1: what it leaves with the switch loot.parts on: the lists of this source (Tables/drop_lists.csv)")] public string dropSource = "charger";
        [Tooltip("Walk speed, m/s; it winds up when the player is within this, m")] public float walkMs = 2.2f, chargeFromM = 20f;
        [Tooltip("Wind-up time, s (killable only now: the vent is open)")] public float windS = 2.4f;
        [Tooltip("Charge speed, m/s; turn rate in the charge, deg/s (it turns badly); the charge ends after this far, m")] public float chargeMs = 12f, turnDeg = 14f, chargeM = 34f;
        [Tooltip("After the charge (or a smash) it stands this long, s")] public float recoverS = 2.2f;
        [Tooltip("Health; a shot on the shell does this share of its damage (the vent: all)")] public float hp = 100f, armourX = 0.08f;
        [Tooltip("ENV-1: in open water it wades: this share of its speed (walk and charge)")] public float wadeX = 0.35f;
        [Tooltip("ENEMY-GROUND-1 office (0 = as before: the ground does not slow it): the share of the player's snow slowing and of his uphill slowing it gets, walk and charge. Sheet rows enemy.charger_snow_share, enemy.charger_slope_share")] public float snowShare = 0f, slopeShare = 0f;
        [Tooltip("ENEMY-GROUND-1 (home 12-29): open water deeper than this, m, is closed to it (its belly height: a stand-in), only while the swarm's own switch enemy.water_closes is on; 0 = never. Sheet row enemy.charger_wade_m")] public float waterCloseM = 0.6f;
        [Tooltip("ENEMY-GROUND-1 (director 12-29: it packs the snow for him): the share of the loose snow one pass of it presses down (his own pass 0.55), only with the switch enemy.packs_snow on. Sheet row enemy.charger_pack_share")] [Range(0f, 1f)] public float packShare = 0.9f;
        [Tooltip("The lane is pressed in steps this long, m, so the ground is redrawn once a step and not every frame; under half the body's length the step stays hidden under it; 0 = every frame")] public float packEveryM = 1.5f;
        [Tooltip("A hit on the player: health (or warmth) points; thrown back this far, m; down for this long, s")] public float hurt = 45f, throwM = 4f, downS = 1.8f;
        [Tooltip("SIEGE-DEATH: after it lost him (he went down) it picks him up again within this, m, or when shot; it never winds up on him for this long after he wakes, s; it stands this near the lit fire, m")] public float noticeM = 20f, wokeGraceS = 8f, homeM = 8f;
        [Tooltip("MOVE-1: the charge keeps the line it had at the end of the wind-up (off: it turns turnDeg a second toward him)")] public bool lockLine = true;
        [Tooltip("MOVE-1: a charge that runs into a wall, a rock face or a sleeper crashes: stunned this long, s, the vent open (eye exposed); a rise of half this within half a metre ahead is a rock face, m")] public float stunS = 2.5f, crashRiseM = 0.9f;
        [Tooltip("A charge knocks a standing tree down and runs on if its trunk is thinner than this, cm; a thicker one stops it like a rock (Lead 12-23)")] public float treeSmashCm = 15f;
        [Tooltip("WAKE-LOOP: after he wakes it walks this far past the swarm's reach from the wake spot, then stands, m")] public float wakeClearM = 10f;
        [Tooltip("The body (x across, y up, z long), m")] public Vector3 bodyM = new Vector3(2.0f, 1.3f, 3.0f);
    }

    public static class SwarmTune // the Alt+T value, kept for breakers born later
    {
        const float StunS = 2.5f; public static float BreakerStunS = StunS;
        // TWO-PLAYS (12-23): Play starts without a domain reload: a static lives into the next Play
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { BreakerStunS = StunS; }
    }

    public sealed class SwarmBreaker : MonoBehaviour, IHit
    {
        public BreakerSettings settings = new BreakerSettings();
        public enum State { Walk, WindUp, Charge, Recover, Dead, Stunned }
        public State Now { get; private set; } = State.Walk;
        public float Hp { get; private set; }
        public int Smashed { get; private set; }          // wall cells smashed
        public int PlayerHits { get; private set; }
        public int Crashes { get; private set; }           // MOVE-1 read-outs (gates): charges that ended in a crash, and on what
        public string LastCrash { get; private set; } = "";
        public string LastCrashOn { get; private set; } = ""; // the collider it hit (gates)
        public bool EyeOpen => ventCol && ventCol.enabled; // MOVE-1 read-out: the vent can be shot for full damage
        public float StunnedFor { get; private set; } // how long the last stun lasted, s
        public float ChargeTurned { get; private set; }   // how far the last charge turned, deg
        public float ChargeRan { get; private set; }      // how far the last charge ran, m
        public Vector3 ChargeFrom { get; private set; }
        public float WindT { get; private set; } = -1f;   // Time.time the last wind-up began
        public float Lowered { get; private set; }        // 0..1 how low it crouches (seen)
        public float Glow { get; private set; }           // 0..1 the vent's glow (seen)
        public AudioSource Whine { get; private set; }    // the wind-up whine (heard)
        public bool LostDown => lostDown; // read-out (gates)
        public bool Hunting { get; private set; } = true;
        public static SwarmBreaker HuntsHim; // SWARM-5: the one breaker hunting the player now (co-op: one per player, later)
        public static int Deferred;          // read-out (gates): frames a second breaker left him to the first  // false: it lost him (he went down) and walks back to the lit fire
        public int LostHim { get; private set; }           // read-outs (gates)
        public static readonly List<SwarmBreaker> All = new List<SwarmBreaker>();
        ColdBody cbody; Vector3 wakeSpot, holdAt; bool clearOfWake = true, holding; public int Wakes { get; private set; } public bool ClearOfWake => clearOfWake; int deathsSeen = -1; float wokeT = -99f, huntTo; bool lostDown; // lostDown: it lost him when he fell: it walks home and only a shot turns it before it is there (the SIEGE-DEATH rule kept)
        public static System.Action<SwarmBreaker> Died;
        public bool FromRaid; public Vector3 Born { get; private set; } public Vector3? LeaveTo; // SYS-WATCH-1 (SwarmLeave): sent by the raid clock; where it was born; on its way out

        IGroundHost host; Transform body, vent; Collider ventCol; Material shellMat, ventMat; Light ventLight, groundLight;
        readonly List<Transform> legs = new List<Transform>();
        float stateT, yaw, stepT, gait; Vector3 chargeDir; float chargeYaw0;
        static readonly Color glowC = new Color(1f, 0.38f, 0.1f);

        public static SwarmBreaker Make(Vector3 at, Vector3 face)
        {
            var go = new GameObject("wall breaker"); go.transform.position = at;
            var b = go.AddComponent<SwarmBreaker>(); b.Born = at; b.settings.stunS = SwarmTune.BreakerStunS; face.y = 0f; b.yaw = face.sqrMagnitude > 1e-4f ? Mathf.Atan2(face.x, face.z) * Mathf.Rad2Deg : 0f; OnMade?.Invoke(b.settings); return b;
        }
        public static event System.Action<object> OnMade; // SHEET-LOAD-1: told of its numbers before its Start (none listening: as before)

        // TWO-PLAYS (12-23): Play starts without a domain reload: a static lives into the next Play
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { OnMade = null; HuntsHim = null; Deferred = 0; Died = null; All.Clear(); System.Array.Clear(near, 0, near.Length); }
        void OnEnable() => All.Add(this);
        void OnDisable() => All.Remove(this);

        void Start()
        {
            var S = settings; var b = S.bodyM; Hp = S.hp; gait = Random.value * 10f;
            var bc = gameObject.AddComponent<BoxCollider>(); bc.center = new Vector3(0f, 0.6f + b.y * 0.5f, 0f); bc.size = b;
            body = new GameObject("breaker body").transform; body.SetParent(transform, false);
            shellMat = Mat(new Color(0.2f, 0.2f, 0.21f), Color.black, 0.3f);
            var legMat = Mat(new Color(0.12f, 0.12f, 0.13f), Color.black, 0.2f);
            Box(body, "shell", new Vector3(0f, b.y * 0.5f, 0f), b, shellMat);
            Box(body, "ram", new Vector3(0f, b.y * 0.42f, b.z * 0.5f + 0.18f), new Vector3(b.x * 1.1f, b.y * 0.8f, 0.36f), shellMat); // the ram plate
            Box(body, "hump", new Vector3(0f, b.y + 0.2f, -0.3f), new Vector3(b.x * 0.6f, 0.4f, b.z * 0.5f), shellMat);
            // the vent on the brow: shut (dark) while walking, open and glowing in the wind-up
            vent = GameObject.CreatePrimitive(PrimitiveType.Sphere).transform; vent.name = "eye"; vent.SetParent(body, false);
            vent.localPosition = new Vector3(0f, b.y * 0.9f, b.z * 0.5f + 0.2f); vent.localScale = new Vector3(0.6f, 0.36f, 0.3f);
            ventMat = Mat(new Color(0.25f, 0.12f, 0.06f), Color.black, 0.6f); vent.GetComponent<Renderer>().sharedMaterial = ventMat;
            ventCol = vent.GetComponent<Collider>(); ventCol.enabled = false;
            ventLight = new GameObject("vent light").AddComponent<Light>(); ventLight.transform.SetParent(vent, false); ventLight.transform.localPosition = Vector3.forward * 1.5f;
            ventLight.type = LightType.Point; ventLight.color = glowC; ventLight.range = 10f; ventLight.intensity = 0f; ventLight.shadows = LightShadows.None;
            // FIRST-RAID-1b: a light on the snow in front of it (a lit patch reads through near fog where a small glowing eye does not)
            groundLight = new GameObject("ground light").AddComponent<Light>(); groundLight.transform.SetParent(body, false); groundLight.transform.localPosition = new Vector3(0f, 1.6f, b.z * 0.5f + 0.6f); groundLight.transform.localRotation = Quaternion.Euler(70f, 0f, 0f);
            groundLight.type = LightType.Spot; groundLight.spotAngle = 80f; groundLight.color = glowC; groundLight.range = 6f; groundLight.intensity = 0f; groundLight.shadows = LightShadows.None;
            for (int i = 0; i < 4; i++)
            {
                float sx = i % 2 == 0 ? -1f : 1f, sz = i < 2 ? 1f : -1f;
                legs.Add(Box(transform, "leg", new Vector3(sx * (b.x * 0.5f + 0.1f), 0.45f, sz * b.z * 0.32f), new Vector3(0.28f, 1.1f, 0.28f), legMat));
            }
            Whine = gameObject.AddComponent<AudioSource>(); Whine.playOnAwake = false; Whine.spatialBlend = 1f; Whine.rolloffMode = AudioRolloffMode.Linear; Whine.maxDistance = 70f; Whine.minDistance = 4f; GE.Survival.Core.Sfx.Own(Whine, "breaker_windup"); // SND-PULSE-2: the whine obeys the machines' factor in the 8 s after a blast
            Whine.clip = Resources.Load<AudioClip>("Sfx/breaker_windup_01");
        }

        void Update()
        {
            if (Now == State.Dead) return;
            if (host == null) { var r = SwarmRig.I; if (r) host = r.Host; else { var h = FindAnyObjectByType<SwarmHost>(); if (h) host = h; } }
            if (host == null || !host.Ready || !host.Player) return;
            PressMs = 0f; if (trail.On && Time.frameCount - trod > 1) PressedMs(false, default); // it stopped: the rest of its lane
            var S = settings; float dt = Time.deltaTime, now = Time.time; var pl = host.Player.transform;
            if (throwT0 > 0f) { float u = Mathf.Clamp01((now - throwT0) / SwarmRig.ThrowFlightS); Move(Vector3.Lerp(throwA, throwB, u)); if (u < 1f) transform.position += Vector3.up * (4f * 0.9f * u * (1f - u)); else { throwT0 = -9f; Sfx.Play("breaker_thrown_land", throwB, 1f, 1f); } }
            var to = pl.position - transform.position; to.y = 0f; float dist = to.magnitude;
            // SIEGE-DEATH (Lead 12-20): it came for the heat, not for him. When he goes down it loses him (a wind-up or charge stops) and
            // walks back to the lit sleeper's fire; it picks him up again only inside noticeM or when shot, and never winds up on him
            // in the first wokeGraceS after he wakes
            if (!cbody) cbody = FindAnyObjectByType<ColdBody>();
            bool down = cbody && cbody.Dying;
            if (cbody) { if (deathsSeen < 0) deathsSeen = cbody.Deaths; if (cbody.Deaths != deathsSeen) { deathsSeen = cbody.Deaths; wokeT = now; wakeSpot = pl.position; clearOfWake = false; holding = false; Wakes++; } }
            if (down) wokeT = now; // WAKE-LOOP (12-19): the grace runs from when he is on his feet, not from the moment he is moved
            if (down && Hunting) { Hunting = false; LostHim++; if (Now == State.WindUp || Now == State.Charge) Go(State.Recover); }
            var home = SwarmSleeper.LitSite() ?? transform.position; var toHome = home - transform.position; toHome.y = 0f;
            // SWARM-2 (director 12-20): the player first. Within the swarm's reach (SwarmLife.reachM, the Alt+T slider) it hunts him; out of
            // it for reachHoldS it walks back to the fire. Down = lost (above); the dropped core: it guards it
            if (down) lostDown = true; else if (lostDown && toHome.magnitude < S.homeM + 1f) lostDown = false; // the fallen rule kept: home again, then the reach
            { var lf = SwarmLife.I; float reach = lostDown ? -1f : lf ? lf.settings.reachM : S.noticeM, hold = lf ? lf.settings.reachHoldS : 3f;
              if (!down && dist <= reach && !SwarmSleeper.Guarding(pl.position)) huntTo = Mathf.Max(huntTo, now + hold);
              if (down || SwarmSleeper.Guarding(pl.position)) huntTo = 0f;
              // SWARM-5: one breaker hunts a player at a time; another goes for the walls and the fire (the run home), even when shot
              if (HuntsHim && HuntsHim != this && HuntsHim.Now != State.Dead && HuntsHim.Hunting) { huntTo = 0f; Deferred++; }
              bool was = Hunting; Hunting = !down && now < huntTo; if (was && !Hunting && (Now == State.WindUp)) Go(State.Recover); }
            if (Hunting) HuntsHim = this; else if (HuntsHim == this) HuntsHim = null;
            bool fresh = now - wokeT < S.wokeGraceS || down;
            if (!Hunting)
            {
                to = toHome; dist = to.magnitude;
                if (Now == State.Walk && dist <= S.homeM) to = Vector3.zero; // there: it stands by the heat
            }
            // WAKE-LOOP (Lead 12-19, the laptop log: hit -> dead -> wake -> hit, over and over): he wakes by the fire it calls home. After a
            // wake it leaves the wake spot till it is wakeClearM past the reach, hunting nothing on the way (only a shot turns it), then
            // stands there: it does not walk back to the fire by him. He must come to it (the reach) or shoot it
            if (!clearOfWake)
            {
                var lf2 = SwarmLife.I; float need = (lf2 ? lf2.settings.reachM : S.noticeM) + S.wakeClearM; var aw = transform.position - wakeSpot; aw.y = 0f;
                if (aw.magnitude >= need) { clearOfWake = true; holding = true; holdAt = transform.position; lostDown = false; }
                else { Hunting = false; huntTo = 0f; if (Now == State.WindUp || Now == State.Charge) Go(State.Recover); to = (aw.sqrMagnitude > 0.01f ? aw.normalized : transform.forward) * need; dist = to.magnitude; }
            }
            if (Hunting) holding = false;
            else if (holding && clearOfWake) { to = holdAt - transform.position; to.y = 0f; if (to.magnitude < 1f) to = Vector3.zero; dist = to.magnitude; }
            if (!Hunting && clearOfWake && LeaveTo != null) { to = LeaveTo.Value - transform.position; to.y = 0f; dist = to.magnitude; }
            switch (Now)
            {
                case State.Walk:
                    {
                        Lowered = Mathf.MoveTowards(Lowered, 0f, dt * 2f); Glow = Mathf.MoveTowards(Glow, 0f, dt * 2f);
                        if (to == Vector3.zero) break;
                        bool wary = WaterOn && !InDeep, over = wary && !Dry(to, Mathf.Max(0f, dist - FrontM)); // over: deep water between it and what it wants
                        if (wary) { var w = Shore(to, dist, now); if (w == Vector3.zero) { yaw = Mathf.MoveTowardsAngle(yaw, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg, 60f * dt); break; } to = w; } else way.Clear(); // no way in reach: it stands at the edge, facing him
                        float want = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg; yaw = Mathf.MoveTowardsAngle(yaw, want, 60f * dt);
                        if (Hunting && !fresh && !over && dist <= S.chargeFromM) { Go(State.WindUp); WindT = now; if (Whine.clip) { Whine.pitch = 1f; Whine.volume = 1f; Whine.Play(); } break; }
                        var fwd = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward; var next = transform.position + fwd * S.walkMs * Wade * Feet(fwd) * dt;
                        if (wary && CellAt(next + fwd * (S.bodyM.z * 0.5f)) == null && !Dry(fwd, S.walkMs * dt)) break; // still turning at the edge: no step into it (a wall ahead is met as before)
                        if (CellAt(next + fwd * (S.bodyM.z * 0.5f)) == null) { var was0 = transform.position; Move(next); Tread(was0); Steps(S.walkMs * Wade * Feet(fwd) * dt, 0.55f); }
                        else if (Hunting && !fresh && dist <= S.chargeFromM * 1.6f) { Go(State.WindUp); WindT = now; if (Whine.clip) Whine.Play(); } // a wall in the way: it winds up to smash it
                        break;
                    }
                case State.WindUp:
                    {
                        float u = Mathf.Clamp01((now - stateT) / S.windS);
                        Lowered = u; Glow = Mathf.Lerp(0.35f, 1f, u); /* FIRST-RAID-1b: it reads from the first frame of the wind-up (was u*u: dark at the start) */ ventCol.enabled = true;
                        float want = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg; yaw = Mathf.MoveTowardsAngle(yaw, want, 90f * dt); // it aims while it winds up
                        if (u >= 1f)
                        {
                            ventCol.enabled = false; Go(State.Charge); chargeDir = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward; chargeYaw0 = yaw;
                            ChargeFrom = transform.position; ChargeRan = 0f; ChargeTurned = 0f; Sfx.Play("breaker_step", transform.position, 1f, 0.7f);
                        }
                        break;
                    }
                case State.Charge:
                    {
                        Lowered = Mathf.MoveTowards(Lowered, 0.5f, dt * 3f); Glow = Mathf.MoveTowards(Glow, 0.6f, dt);
                        if (!S.lockLine) { float want = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg; yaw = Mathf.MoveTowardsAngle(yaw, want, S.turnDeg * dt); } // MOVE-1: the line is locked at the end of the wind-up
                        ChargeTurned = Mathf.Abs(Mathf.DeltaAngle(chargeYaw0, yaw));
                        var fwd = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward; float step = S.chargeMs * Wade * Feet(fwd) * dt;
                        var nose = transform.position + fwd * (S.bodyM.z * 0.5f + 0.4f + step);
                        var cell = CellAt(nose);
                        if (cell != null)
                        {
                            Bounds cb = cell.Bounds; cell.Damage(Mathf.Max(1e6f, GE.Survival.Items.Harm.Take(1e6f, cell, GE.Survival.Items.Harm.Crush))); Smashed++; /* HARM-2: a smash crushes and stays a sure break */ Sfx.Play("breaker_hit", cb.center, 1f, 0.85f); Sfx.Play("wall_smash_wood", cb.center, 1f, 0.8f);
                            if (SwarmRig.I) SwarmRig.I.Debris(cb.center, 10, fwd * 4f + Vector3.up * 2f, 3f);
                            Debug.Log($"BREAKER smashed a wall cell at {cb.center.x:0.0},{cb.center.z:0.0} after a {ChargeRan:0.0} m charge");
                            Crash("a wall", cb.center, fwd, false); break; // MOVE-1: it smashes it (as before) and the crash stuns it
                        }
                        { // MOVE-1: a sleeper, a rock face or any solid thing ahead (across its whole front): it crashes into it
                            string what = Ahead(nose, fwd, out var at);
                            if (what != null) { Crash(what, at, fwd, true); break; }
                        }
                        if (WaterOn && !InDeep && !Dry(fwd, step)) { EdgeStops++; Sfx.Play("breaker_step", transform.position, 0.9f, 0.6f); Go(State.Recover); break; } // deep water ahead: it digs in at the edge, as at the end of a charge
                        var was1 = transform.position; Move(was1 + fwd * step); Tread(was1); ChargeRan += step; Steps(step, 1f);
                        var toP = pl.position - transform.position; toP.y = 0f;
                        if (toP.magnitude < S.bodyM.z * 0.5f + 0.7f && Vector3.Dot(toP.normalized, fwd) > 0.2f)
                        {   // KNOCK-FIX: down, getting up or just up: it runs over him without a second knock-down (no chain-lock)
                            var kd0 = host.Player.GetComponent<KnockDown>(); if (kd0 && kd0.Guarded) { if (!sparedNow) { sparedNow = true; Spared++; } }
                            else { HitPlayer(fwd); Go(State.Recover); break; }
                        }
                        if (ChargeRan >= S.chargeM) { Sfx.Play("breaker_step", transform.position, 0.9f, 0.6f); Go(State.Recover); }
                        break;
                    }
                case State.Stunned:
                    { // seen: it staggers, the vent open and glowing (the eye exposed: shots there do full damage)
                        float k = now - stateT; Lowered = Mathf.MoveTowards(Lowered, 0.85f, dt * 4f); Glow = Mathf.MoveTowards(Glow, 0.9f, dt * 4f); ventCol.enabled = true;
                        if (k >= (stunFor > 0f ? stunFor : S.stunS)) { StunnedFor = k; stunFor = 0f; ventCol.enabled = false; Go(State.Recover); }
                        break;
                    }
                case State.Recover:
                    Lowered = Mathf.MoveTowards(Lowered, 0f, dt); Glow = Mathf.MoveTowards(Glow, 0f, dt * 1.5f);
                    if (now - stateT >= S.recoverS) Go(State.Walk);
                    break;
            }
            // seen: it crouches, the vent glows; heard: the whine rises with the wind-up
            body.localPosition = new Vector3(0f, 0.6f - 0.35f * Lowered, 0f); body.localRotation = Quaternion.Euler(6f * Lowered, 0f, 0f);
            if (Now == State.Stunned) { float k = Time.time - stateT; float shake = Mathf.Exp(-k * 1.6f); body.localRotation *= Quaternion.Euler(-14f * shake + Mathf.Sin(k * 9f) * 3f * shake, 0f, Mathf.Sin(k * 6.5f) * 9f * shake); } // the stagger
            ventMat.SetColor("_EmissionColor", SwarmGlow.Hdr(glowC) * (Glow * 24f)); ventLight.color = groundLight.color = SwarmGlow.Lamp(glowC); ventLight.intensity = Glow * 10f; // FIRST-RAID-1b: brighter (was x9: lost in the fog from the front)
            groundLight.intensity = Now == State.WindUp || Now == State.Charge ? Glow * 16f : Glow * 4f; // FIRST-RAID-1b: the snow in front of it lights up orange as it winds up
            vent.localScale = new Vector3(0.6f, Mathf.Lerp(0.12f, 0.36f, Now == State.WindUp ? 1f : Glow), 0.3f); if (SwarmGlow.IceBlue) SwarmGlow.Ring(vent.localToWorldMatrix, Glow * 2f);
            if (Whine.isPlaying && Now != State.WindUp) Whine.volume = Mathf.MoveTowards(Whine.volume, 0f, dt * 2f);
            if (Whine.isPlaying && Now == State.WindUp) Whine.pitch = 0.8f + 0.5f * Lowered;
            transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        }

        void Go(State s) { Now = s; stateT = Time.time; sparedNow = false; }
        // PULSE-1 (director 12-20): the last pulse's blast throws it back by push and downs it (stunned, the vent open) for downS; it lives
        float throwT0 = -9f, stunFor; Vector3 throwA, throwB; public int Blasted { get; private set; }
        public void Blast(Vector3 push, float downS)
        {
            if (Now == State.Dead) return; push.y = 0f; throwA = transform.position; throwB = throwA + push; throwT0 = Time.time;
            if (Whine && Whine.isPlaying) Whine.volume = 0f; Go(State.Stunned); stunFor = SwarmRig.ThrowFlightS + Mathf.Max(0.1f, downS); Blasted++;
        }
        bool sparedNow; public int Spared { get; private set; } // KNOCK-FIX read-out: charges that met him guarded and did not knock him down
        static readonly Collider[] near = new Collider[16];
        string Ahead(Vector3 nose, Vector3 fwd, out Vector3 at)
        {
            var S = settings; at = nose; LastCrashOn = ""; var side = Vector3.Cross(Vector3.up, fwd); float half = S.bodyM.x * 0.5f;
            foreach (var sl in SwarmSleeper.All) if (sl) for (int k = -1; k <= 1; k++) if (sl.Blocks(nose + side * half * k)) { at = sl.Front; return "a sleeper"; }
            if (host.Ground != null) for (int k = -1; k <= 1; k++)
            {   // a face, not a slope: this much rise within the last half metre
                var n = nose + side * half * 0.8f * k; var b = n - fwd * 0.5f; if (host.Ground.WaterDepth(b.x, b.z) > 0.05f || Wade < 1f) continue; // ENV-1: the edge of a hole in the ice, from the water, is no rock face
                if (host.Ground.SurfaceHeight(n.x, n.z) - host.Ground.SurfaceHeight(b.x, b.z) > S.crashRiseM * 0.5f) { at = n; return "a rock face"; }
            }
            float gy = host.Ground != null ? host.Ground.SurfaceHeight(nose.x, nose.z) : transform.position.y; // a solid thing: a rock, a block, a crate, at its chest height
            var c = new Vector3(nose.x, gy + 0.85f, nose.z); int hits = Physics.OverlapBoxNonAlloc(c, new Vector3(half * 0.9f, 0.4f, 0.25f), near, Quaternion.LookRotation(fwd), ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < hits; i++)
            {
                var h = near[i]; if (!h || h.attachedRigidbody || h.transform.IsChildOf(transform) || h is CharacterController || h is TerrainCollider || h.GetComponentInParent<GroundChunks>() || h.GetComponentInParent<Walker>()) continue; // the ground itself is no rock (a side slope reaches into this box): its faces are found above
                if (SwarmRig.I && h.transform.IsChildOf(SwarmRig.I.transform)) continue;
                var tr = TreeOf(h); if (tr != null && (tr.Falling || tr.ButtCm < S.treeSmashCm)) { if (!tr.Falling) SmashTree(tr, fwd); continue; } // 12-23: a thin tree goes down, it charges on
                if (h.GetComponentInParent<SwarmWallCell>()) continue; // (anything with a rigidbody is skipped above: loose wood, a held piece, the hold's body keep-out that follows him) // wall cells: smashed (above), not crashed into whole
                at = h is MeshCollider mc && !mc.convex ? c : h.ClosestPoint(transform.position); /* ClosestPoint takes no non-convex mesh */ LastCrashOn = h.name;
                if (h.GetComponentInParent<SwarmSleeper>()) return "a sleeper";
                return tr != null || h.name.ToLower().Contains("tree") || h.name.ToLower().Contains("trunk") ? "a tree" : "a rock";
            }
            return null;
        }
        // the standing tree (the axe's own list) this collider is the trunk of, or null
        GE.Survival.FireScene.WoodAxe axe; public int TreesSmashed { get; private set; }
        GE.Survival.FireScene.WoodAxe.Standing TreeOf(Collider h)
        {
            if (!(h is CapsuleCollider)) return null; if (!axe) axe = FindAnyObjectByType<GE.Survival.FireScene.WoodAxe>(); if (!axe) return null;
            foreach (var t in axe.Trees) if (t.Go && t.Go == h.transform) return t;
            return null;
        }
        // it falls the way he charges, by the axe's own fall: the wood it leaves is the wood a felled one leaves
        void SmashTree(GE.Survival.FireScene.WoodAxe.Standing t, Vector3 fwd)
        {
            t.Falling = true; t.FallT = 0f; t.FallDir = fwd; TreesSmashed++; var at = t.At + Vector3.up * 0.8f;
            Sfx.Play("wall_smash_wood", at, 1f, 1.1f); if (SwarmRig.I) SwarmRig.I.Debris(at, 8, fwd * 4f + Vector3.up * 2f, 2.5f);
            Debug.Log($"BREAKER smashed a tree ({t.Name}, {t.ButtCm:0} cm) after a {ChargeRan:0.0} m charge");
        }
        // MOVE-1: the charge ran into something hard: impact, snow and debris, a crash sound, then stunned with the eye open
        void Crash(string what, Vector3 at, Vector3 fwd, bool hard)
        {
            Crashes++; LastCrash = what;
            if (hard) Sfx.Play("breaker_crash", at, 1f, Random.Range(0.92f, 1.03f)); // SOUND-6 (placeholder)
            if (SwarmRig.I) SwarmRig.I.Debris(at + Vector3.up * 0.6f, 14, -fwd * 2.5f + Vector3.up * 3f, 3.5f);
            Debug.Log($"BREAKER crashed into {what} ({LastCrashOn}) after a {ChargeRan:0.0} m charge: stunned {settings.stunS:0.0} s");
            Go(State.Stunned);
        }
        // ENEMY-GROUND-1 office G5: the player's own snow and uphill rules at its feet, by its shares (both 0 = 1, as before)
        readonly SwarmGround ground = new SwarmGround(); public float LastFeet { get; private set; } = 1f;
        public GroundFeet FeetData => new GroundFeet { SnowShare = settings.snowShare, SlopeShare = settings.slopeShare, Stretch = true, WaterCloseM = WaterOn ? settings.waterCloseM : 0f, PackShare = PackOn ? settings.packShare : 0f, PackEveryM = settings.packEveryM }; // what it is to the ground (the shared ground call reads it)
        float Feet(Vector3 fwd)
        {
            var f = FeetData; if ((f.SnowShare <= 0f && f.SlopeShare <= 0f) || host == null || host.Ground == null) return LastFeet = 1f;
            ground.Host = host; if (!ground.HasRules) return LastFeet = 1f;
            var p = transform.position; return LastFeet = ground.Speed(p.x, p.z, fwd.x, fwd.z, 1f, f);
        }
        // ENEMY-GROUND-1 (home 12-29): deep water stops it too, by the shared ground call's one rule; walls, rocks and trees stay its own (above)
        static bool WaterOn { get { var r = SwarmRig.I; return r && r.settings.groundRules && r.settings.waterCloses; } } // the swarm's switch: one for every machine
        static bool PackOn { get { var r = SwarmRig.I; return r && r.settings.groundRules && r.settings.packsSnow; } }
        static int made; readonly int packId = 9000 + made++ % 20000; public int PointsPressed { get; private set; } public float PressMs { get; private set; } // read-outs (gates): this frame's pressing, ms
        void Tread(Vector3 from) { trod = Time.frameCount; PressedMs(true, from); }
        PackTrail trail; int trod; public float PressDiscMs => ground.DiscMs;
        void PressedMs(bool moving, Vector3 from)
        {
            if (!PackOn) { trail.On = false; return; } var sw = System.Diagnostics.Stopwatch.StartNew(); ground.Host = host; float half = settings.bodyM.x * 0.5f;
            PointsPressed += moving ? ground.Tread(ref trail, from, transform.position, half, FeetData, packId) : ground.TreadEnd(ref trail, half, FeetData, packId); PressMs = (float)sw.Elapsed.TotalMilliseconds;
        }
        const float FrontM = 1f; // its front feet, m ahead of its middle
        public int EdgeStops { get; private set; } public int WaySearches { get; private set; } public float WayMs { get; private set; } public bool OnWay => way.Count > 0; // read-outs (gates)
        bool DeepAt(Vector3 p) { ground.Host = host; return host.Ground != null && ground.WaterCloses(p.x, p.z, FeetData); }
        bool InDeep => DeepAt(transform.position); // it already stands in it (thrown in, or the switch came on): nothing holds it, it walks out as before
        // no closed water from its middle to ahead m past its front feet, along dir (a corner of the pool between the two counts too)
        bool Dry(Vector3 dir, float ahead)
        {
            dir.y = 0f; dir.Normalize(); var p = transform.position; float far = FrontM + ahead; int n = Mathf.Max(1, Mathf.CeilToInt(far / 0.35f)); for (int i = 1; i <= n; i++) if (DeepAt(p + dir * (far * i / n))) return false; return true;
        }
        // deep water between it and him: it looks once for a dry way within WayR m (to a spot with a clear line to him) and walks it. None: it goes to the
        // edge, turns to him and waits. It looks again when he has moved 2 m, when it has come to the edge, or after 10 s (ice may have closed). zero = stand
        const int WayR = 24; readonly List<Vector3> way = new List<Vector3>(); Vector3 wayTo, wayFrom, wayPos; float wayT = -99f, wayPosT; bool atEdge;
        Vector3 Shore(Vector3 to, float dist, float now)
        {
            var me = transform.position; var d = to.normalized; if (Dry(to, Mathf.Max(0f, dist - FrontM))) { way.Clear(); atEdge = false; return d; }
            float Flat(Vector3 v) { v.y = 0f; return v.magnitude; }
            bool edge = !Dry(d, 0.5f), look = Flat(me + to - wayTo) > 2f || now - wayT >= 10f || (edge && way.Count == 0 && Flat(me - wayFrom) > 3f);
            if (look && now - wayT >= 1f) { var sw = System.Diagnostics.Stopwatch.StartNew(); FindWay(me, me + to); wayTo = me + to; wayFrom = wayPos = me; wayT = wayPosT = now; WaySearches++; WayMs = Mathf.Max(WayMs, (float)sw.Elapsed.TotalMilliseconds); }
            if (way.Count > 0)
            {
                if (Flat(me - wayPos) > 0.5f) { wayPos = me; wayPosT = now; } else if (now - wayPosT > 5f) way.Clear(); // something else holds it: it waits instead
                while (way.Count > 1 && (Flat(way[0] - me) < 0.8f || Dry(way[1] - me, Mathf.Max(0f, Flat(way[1] - me) - FrontM)))) way.RemoveAt(0);
                if (way.Count == 1 && Flat(way[0] - me) < 0.8f) way.Clear();
                if (way.Count > 0) { atEdge = false; var w = way[0] - me; w.y = 0f; return w.normalized; }
            }
            if (atEdge ? Dry(d, 1.5f) : !edge) { atEdge = false; return d; } atEdge = true; return Vector3.zero;
        }
        // the squares (1 m) round it that its feet can use, from its own outward; the first whose straight line to him is dry ends the way
        void FindWay(Vector3 me, Vector3 goal)
        {
            way.Clear(); const int n = WayR * 2 + 1; var deep = new bool[n * n]; var from = new int[n * n]; Vector3 At(int c) => new Vector3(me.x + c % n - WayR, 0f, me.z + c / n - WayR);
            for (int c = 0; c < deep.Length; c++) { var p = At(c); deep[c] = !host.Ground.Contains(p.x, p.z) || DeepAt(p); from[c] = -1; }
            bool Near(int c) { int x = c % n, z = c / n; for (int dz = -1; dz <= 1; dz++) for (int dx = -1; dx <= 1; dx++) { int a = x + dx, b = z + dz; if (a >= 0 && b >= 0 && a < n && b < n && deep[b * n + a]) return true; } return false; }
            int s0 = WayR * n + WayR; var q = new Queue<int>(); q.Enqueue(s0); from[s0] = s0;
            while (q.Count > 0)
            {
                int c = q.Dequeue(), x = c % n, z = c / n; var p = At(c);
                if (c != s0 && x % 2 == 0 && z % 2 == 0 && !Near(c))
                {
                    var l = goal - p; l.y = 0f; float len = l.magnitude; bool dry = true; for (float s = 0f; s <= len && dry; s += 0.7f) dry = !DeepAt(p + l * (s / Mathf.Max(0.01f, len)));
                    if (dry) { for (int k = c; k != s0; k = from[k]) way.Add(At(k)); way.Reverse(); return; }
                }
                for (int i = 0; i < 4; i++)
                {
                    int a = x + (i == 0 ? 1 : i == 1 ? -1 : 0), b = z + (i == 2 ? 1 : i == 3 ? -1 : 0); if (a < 0 || b < 0 || a >= n || b >= n) continue; int k = b * n + a; if (from[k] >= 0 || deep[k]) continue;
                    if (Near(k) && Mathf.Abs(a - WayR) + Mathf.Abs(b - WayR) > 3) continue; from[k] = c; q.Enqueue(k); // a square beside deep water only to get away from the edge it stands at
                }
            }
        }
        float Wade { get { var p = transform.position; return host.Ground != null && host.Ground.WaterDepth(p.x, p.z) > 0.2f ? settings.wadeX : 1f; } } // ENV-1: open water only slows it
        void Move(Vector3 p) { if (host.Ground != null) p.y = host.Ground.SurfaceHeight(p.x, p.z); transform.position = p; }
        void Steps(float m, float loud)
        {
            gait += m * 1.4f; for (int i = 0; i < legs.Count; i++) { var l = legs[i]; var lp = l.localPosition; lp.y = 0.45f + Mathf.Max(0f, Mathf.Sin(gait * Mathf.PI + (i == 0 || i == 3 ? 0f : Mathf.PI))) * 0.25f; l.localPosition = lp; }
            stepT += m; if (stepT > 1.6f) { stepT = 0f; Sfx.Play("breaker_step", transform.position, loud, Random.Range(0.8f, 0.95f)); }
        }
        // the first standing wall cell the point (grown by the body's half width) is in
        IBreakCell CellAt(Vector3 p)
        {
            float half = settings.bodyM.x * 0.5f; var all = BreakCells.All; IBreakCell best = null; float bd = float.MaxValue;
            for (int i = 0; i < all.Count; i++)
            {
                var c = all[i]; if (c == null || !c.Blocking) continue; var b = c.Bounds; b.Expand(new Vector3(half * 2f, 4f, 0.2f));
                if (!b.Contains(new Vector3(p.x, b.center.y, p.z))) continue;
                var d = c.Bounds.center - p; d.y = 0f; if (d.sqrMagnitude < bd) { bd = d.sqrMagnitude; best = c; } // the one dead ahead of the ram
            }
            return best;
        }
        void HitPlayer(Vector3 fwd)
        {
            var S = settings; PlayerHits++;
            var cb = FindAnyObjectByType<ColdBody>();
            if (cb)
            {
                if (cb.Cold.healthOn) { cb.Health = Mathf.Max(0f, cb.Health - S.hurt); if (cb.Health <= 0f) cb.Kill("a breaker ran you down"); }
                else { cb.Warmth = Mathf.Max(0f, cb.Warmth - S.hurt); if (cb.Warmth <= 0f) cb.Kill("a breaker ran you down"); }
            }
            Sfx.Play("breaker_hit", host.Player.transform.position + Vector3.up, 1f, 1f);
            var kd = host.Player.GetComponent<KnockDown>() ?? host.Player.gameObject.AddComponent<KnockDown>();
            kd.Begin(fwd, S.throwM, S.downS);
            Debug.Log($"BREAKER hit the player: -{S.hurt:0}, thrown {S.throwM:0} m, down {S.downS:0.0} s");
        }

        public static float Takes(BreakerSettings S, float dmg, bool open) => open ? dmg : dmg * S.armourX; // the health one hit costs it
        public void Hit(float dmg, Vector3 point, bool weakPoint, string kind) => Hit(GE.Survival.Items.Harm.Take(dmg, settings.material, kind), point, weakPoint); // HARM-1: off, the hit as it came
        public void Hit(float dmg, Vector3 point, bool weakPoint)
        {
            if (Now == State.Dead) return; var S = settings;
            bool open = weakPoint && (Now == State.WindUp || Now == State.Stunned); Hunting = true; clearOfWake = true; holding = false; lostDown = false; huntTo = Mathf.Max(huntTo, Time.time + 8f); // shot: it has him again (8 s, then reach decides)
            Hp -= Takes(S, dmg, open);
            // the hit sound is the gun's (bullet_hit_b); the breaker adds none (Lead 12-19)
            if (Hp <= 0f) Die();
        }
        void Die()
        {
            Now = State.Dead; ventCol.enabled = false; Glow = 0f; ventMat.SetColor("_EmissionColor", Color.black); ventLight.intensity = 0f; groundLight.intensity = 0f; if (Whine) Whine.Stop();
            Sfx.Play("machine_die", transform.position + Vector3.up, 1f, 0.6f);
            if (SwarmRig.I) SwarmRig.I.Debris(transform.position + Vector3.up, 16, Vector3.up * 3f, 4f);
            shellMat.SetColor("_BaseColor", new Color(0.09f, 0.09f, 0.09f)); body.localPosition = new Vector3(0f, 0.1f, 0f); body.localRotation = Quaternion.Euler(4f, 0f, 8f);
            foreach (var c in GetComponentsInChildren<Collider>()) c.enabled = false;
            if (GroundDrops.On) GroundDrops.From(settings.dropSource, transform.position, host); // LOOT-1: it left nothing before
            Died?.Invoke(this); Debug.Log("BREAKER died");
            Destroy(gameObject, 12f);
        }

        static Transform Box(Transform parent, string name, Vector3 at, Vector3 size, Material m)
        {
            var t = GameObject.CreatePrimitive(PrimitiveType.Cube).transform; t.name = name; t.SetParent(parent, false); t.localPosition = at; t.localScale = size;
            Destroy(t.GetComponent<Collider>()); t.GetComponent<Renderer>().sharedMaterial = m; return t;
        }
        static Material Mat(Color c, Color glow, float smooth)
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")); m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", smooth);
            m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", glow); return m;
        }
    }

    // the player run down: thrown back along the hit, flat on the ground for downS (the body tips over), no walking and no gun till
    // he is up. KNOCK-FIX (director's play 12-19): the tip was laid on top of the body's own rotation every frame and nothing put it
    // back, so it piled up and he never stood again (the gun hand stayed at the floor). Now the tip is from the pose he had at the
    // hit and the pose is put back when he is up; the down time is fixed (downS, whatever else hits him); while down, getting up and
    // graceS after it a breaker cannot knock him down again (no chain-lock)
    public sealed class KnockDown : MonoBehaviour
    {
        public const float GraceS = 1f;
        public bool Down => on;                                   // on the ground or getting up: no walking, no gun (MoveAct.Busy)
        public bool Guarded => on || Time.time < until + GraceS;  // a breaker runs past him, no second knock-down
        public float DownUntil => until;
        public float Thrown { get; private set; }
        public int Downs { get; private set; }                    // read-outs (gates)
        public int GetUps { get; private set; }
        public int Refused { get; private set; }                  // knock-downs refused while guarded
        public float LastDownS { get; private set; }
        public float TipNow { get; private set; }                 // 0..1 how far over he is (seen)
        public static readonly List<string> Heard = new List<string>();
        // TWO-PLAYS (12-23): Play starts without a domain reload: a static lives into the next Play
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { Heard.Clear(); }
        float until = -9f, t0, throwM, downS; bool on, rose; Vector3 dir, from; Walker w; CharacterController cc; Transform look; Quaternion lookBase; bool held;
        public bool Begin(Vector3 along, float m, float s)
        {
            if (Guarded) { Refused++; return false; }
            w = GetComponent<Walker>(); cc = GetComponent<CharacterController>();
            var ma = GetComponent<GE.Survival.Move.MoveAct>(); if (ma) ma.Cancel(); // a dive or a climb ends here: he is thrown
            if (!look) { var an = GetComponentInChildren<Animator>(); look = an ? an.transform : transform.Find("Body"); }
            if (look && !held) { lookBase = look.localRotation; held = true; }
            along.y = 0f; dir = along.sqrMagnitude > 1e-4f ? along.normalized : -transform.forward; throwM = m; downS = Mathf.Max(0.3f, s); t0 = Time.time; until = t0 + downS; from = transform.position; Thrown = 0f;
            on = true; rose = false; Downs++; GE.Survival.Move.MoveAct.KnockedUntil = until;
            if (w) w.SetSpeedShare(this, 0f);
            return true;
        }
        void Say(string id, float vol, float pitch) { Sfx.Play(id, transform.position + Vector3.up * 0.5f, vol, pitch); Heard.Add(id); if (Heard.Count > 64) Heard.RemoveAt(0); }
        void Update()
        {
            if (!on) return; float u = Time.time - t0;
            if (u < 0.35f) { var step = dir * (throwM / 0.35f) * Time.deltaTime + Vector3.down * 2f * Time.deltaTime; if (cc && cc.enabled) cc.Move(step); else transform.position += step; }
            var d = transform.position - from; d.y = 0f; Thrown = d.magnitude;
            if (!rose && u >= downS * 0.7f) { rose = true; Say("getup_snow_rustle", 0.8f, Random.Range(0.95f, 1.05f)); Say("effort_breath", 0.7f, Random.Range(0.9f, 1f)); } // heard: he gets up
            if (Time.time >= until) Up();
        }
        void Up()
        {
            on = false; TipNow = 0f; LastDownS = Time.time - t0; GetUps++; if (w) w.SetSpeedShare(this, 1f);
            if (look && held) look.localRotation = lookBase; held = false;
        }
        void OnDisable() { if (on) Up(); }
        void LateUpdate()
        {
            if (!on || !look || !held) return; float u = (Time.time - t0) / downS;
            float tip = u < 0.15f ? u / 0.15f : u > 0.7f ? Mathf.Clamp01((1f - u) / 0.3f) : 1f; TipNow = tip; // seen: down, then up over the last 30%
            var side = Vector3.Cross(Vector3.up, dir); var baseW = (look.parent ? look.parent.rotation : Quaternion.identity) * lookBase;
            look.rotation = Quaternion.AngleAxis(80f * tip, side) * baseW; // from the pose at the hit, never on top of last frame's
        }
    }
}
