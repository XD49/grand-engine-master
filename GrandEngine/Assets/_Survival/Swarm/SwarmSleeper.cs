using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GE.Survival.Swarm
{
    // SWARM-1c (Lead 12-17 sprint): the sleeper. A big frozen machine block (grey box in an ice shell) beside a fire spot.
    //   thaw: the fire's warmth at the block's face (WoodFire.FeltC, the same pool the player feels) thaws it; full rate at fullC,
    //     none below stallC (a fire too weak = the thaw stalls; it never freezes back). thawS at full rate = 3 min.
    //   pulses: once it starts to thaw the core turns over. Each pulse is seen (the core flares through the ice, a ring of light runs
    //     out over the snow) and heard (a deep knock + a rising whine, placeholders), and calls a wave from the open ground round
    //     the site (a clump or a line, 40-55 m out, never nearer the player than 25 m). Pulses come faster as it thaws; the last fastest.
    //     At most maxAlive alive at once, total spawns at most totalMax. No HUD gauge: the ice clears and the core glows brighter.
    //   take: thawed, the ice cracks off; aimed at it within reach, "hold F to take the core". The core rides on the player's back and
    //     keeps pulsing, slower over carrySlowS; each pulse calls every live one within callM to the player.
    //   escape: the player's flat distance from the sleeper reaches escapeM = the pulse stops (the core goes dark, a falling whine),
    //     the swarm loses him (SwarmLife.Lost) and runs back to the sleeper.
    [System.Serializable]
    public sealed class SleeperSettings
    {
        [Tooltip("Thaw time at full warmth, s (Lead: 3 min)")] public float thawS = 180f;
        [Tooltip("Felt warmth at the block's face, C: none below stall (the thaw stalls), full rate at full")] public float stallC = 10f, fullC = 40f;
        [Tooltip("Pulses start at this thaw (0-1)")] public float pulseFrom = 0.08f;
        [Tooltip("Seconds between pulses at the first and at full thaw (shape: thaw^pulsePow, the last fastest)")] public float firstEveryS = 22f, lastEveryS = 3.5f, pulsePow = 1.5f;
        [Tooltip("A wave: this many at the first pulse, this many at the last (Lead 12-19: the end must overwhelm, 30-40 a wave); shape thaw^wavePow")] public Vector2 wave = new Vector2(2f, 16f); public float wavePow = 1.5f;
        [Tooltip("A wave splits into groups of at most this many (clumps and lines), from up to this many sides")] public int groupMax = 6, sidesMax = 4;
        [Tooltip("At most this many alive at once (SWARM-5: 80, bigger and harder; the swarm's budget is 200); at most this many spawned in all")] public int maxAlive = 80, totalMax = 240;
        [Tooltip("Wall breakers: from this thaw, one every this many pulses, at most this many alive (0 = none)")] public float breakerFrom = 0.5f; public int breakerEvery = 4, breakersMax = 1; // 1 (director 12-19: the second breaker is what kills a solo player; it returns later as a harder step)
        [Tooltip("Waves come from this far out round the site, m; never nearer the player than this, m")] public Vector2 spawnM = new Vector2(40f, 55f); public float notNearPlayerM = 25f;
        [Tooltip("Take: within this, m, aimed within this flat angle, deg; hold F this long, s")] public float takeM = 2.8f, takeDeg = 22f, takeHoldS = 1.2f;
        [Tooltip("SWARM-2: the fire counts as lit while a flame burns within this of the fire spot, m (embers alone = out)")] public float litM = 2.5f;
        [Tooltip("CORE-DROP: the swarm and the breakers on a dropped core guard it: they go for him only inside this of it, m (or when shot)")] public float dropGuardM = 8f;
        [Tooltip("Carried: seconds between pulses from the take to carrySlowS later (then stays)")] public Vector2 carryEveryS = new Vector2(6f, 20f); public float carrySlowS = 60f;
        [Tooltip("A carried pulse calls every live one within this, m")] public float callM = 120f;
        [Tooltip("Escaped at this flat distance from the sleeper, m (Lead: 150)")] public float escapeM = 150f;
        [Tooltip("The ring: out to this, m, in this, s")] public float ringM = 70f, ringS = 3f;
        [Tooltip("PULSE-1 (director 12-20): when the thaw completes, the last pulse is a blast (off = as before: no blast)")] public bool lastBlast = true;
        [Tooltip("PULSE-1: the blast kills every body within this, m; throws the rest within pushM back this far, m, and stuns them this long, s (no move, bite, gnaw, climb, raid) (breakers: thrown and downed, never killed)")] public float blastKillM = 8f, blastPushM = 16f, blastThrowM = 6f, blastDownS = 2f;
        [Tooltip("PULSE-1b (Lead 12-20): after the blast, no pulse and no new wave this long, s (his opening to run in and out); then the pulses go on as before (blast off = no quiet)")] public float blastQuietS = 10f;
        [Tooltip("The ring's curtain (read from eye level): high at the start, at the end, m")] public Vector2 curtainM = new Vector2(1.6f, 0.6f);
        [Tooltip("The block (x across, y up, z deep), m; the fire spot this far in front of its face, m")] public Vector3 blockM = new Vector3(3.2f, 2.2f, 2.4f); public float fireSpotM = 2.2f;
    }

    public sealed class SwarmSleeper : MonoBehaviour
    {
        // WATCH-PLAY-1 step 2 (Lead 12-24): the Watcher's raid. Off = today's raid. On: a beat is still seen and heard but makes no
        // wave and no breaker (the RaidClock sends them once the gaze has found him); a pulled or dropped core is silent: no beat, no
        // call, no pull of the swarm, no escape line.
        public static bool WatcherRaid;
        public static event System.Action<SwarmSleeper, Vector3, bool> Beat; // every beat, before any wave: the sleeper, where, is its fire lit
        public static event System.Action<SwarmSleeper> Blasted;             // the core's last blast went off (once)
        bool CorePulls => (Taken || Dropped) && !Escaped && !WatcherRaid;    // the swarm answers the core itself, off its sleeper
        bool claimedSwitch;
        public SleeperSettings settings = new SleeperSettings();
        public bool layFire = true; // lay a fire (kindling, sticks, split logs) at the spot and a log pile beside it, unlit
        public float Thaw { get; private set; }           // 0..1
        public float FaceC { get; private set; }          // the warmth at the face now, C
        public bool Thawed => Thaw >= 1f;
        public bool Taken { get; private set; }
        public bool Escaped { get; private set; }
        // CORE-DROP (Lead 12-20): he fell carrying it: the core lies where he fell (glowing, still pulsing), the swarm gathers on IT;
        // taken again by holding F on it. One core always: in its window, on his back, or on the snow, never two, never none.
        public bool Dropped { get; private set; }
        public Vector3 DropAt { get; private set; }
        public int Drops { get; private set; }
        public System.Action LoseCore; // the inventory: take the core row out of the pack (he dropped it); Coder 2 wires it with GiveCore
        public int Pulses { get; private set; }
        public int Spawned { get; private set; }
        public int MaxAliveSeen { get; private set; }
        public float TakeHold { get; private set; }
        public bool Aimed { get; private set; }
        public readonly List<float> PulseTimes = new List<float>(); // Time.time of each pulse (gates)
        public readonly List<int> WaveSizes = new List<int>();
        public Vector3 Front => transform.position + transform.forward * (settings.blockM.z * 0.5f);
        public Vector3 FireSpot => transform.position + transform.forward * (settings.blockM.z * 0.5f + settings.fireSpotM);
        public float TakenT { get; private set; } = -1f;
        // two or more in one scene (Lead 12-19, SiegePlay): every sleeper closes its own block; the swarm's site, flow target and chase go to the one that leads:
        // the carried core first, else the most thawed (only a lit fire thaws), else the first one armed. Waves come only from a thawing or carried one.
        public static readonly List<SwarmSleeper> All = new List<SwarmSleeper>();
        static SwarmSleeper claimant; static System.Func<float, float, bool> baseBlocked; static SwarmRig blockRig;
        // TWO-PLAYS (12-23): Play starts without a domain reload: a static lives into the next Play:
        // the last wave's cueUntil held the next Play's first cues back
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { All.Clear(); claimant = null; baseBlocked = null; blockRig = null; cueUntil = -99f; WaveHorn = BoomAlt = false; GateTake = GateBlastOff = false; WatcherRaid = false; Beat = null; Blasted = null; }
        void OnEnable() { if (!All.Contains(this)) All.Add(this); Swarm5(); }
        // SWARM-5: a scene saved with the old defaults (200 alive, 600 in all, waves 4-40, groups of 12) gets the new ones; a value
        // someone set by hand stays (the scene file is not touched)
        [SerializeField, HideInInspector] int swarm5, swarm5b;
        void Swarm5()
        {
            var S = settings; if (swarm5b == 0) { swarm5b = 1; if (S.breakersMax == 2) S.breakersMax = 1; } // the old default in saved scenes
            if (swarm5 != 0) return; swarm5 = 1;
            if (S.maxAlive == 200) S.maxAlive = 80; if (S.totalMax == 600) S.totalMax = 240; if (S.wave == new Vector2(4f, 40f)) S.wave = new Vector2(2f, 16f); if (S.groupMax == 12) S.groupMax = 6;
        }
        void OnDisable() { All.Remove(this); if (claimant == this) claimant = null; }
        public bool Leads => claimant == this;
        // SIEGE-DEATH: where the breakers go back to when they lose him: the leading (lit, thawing) sleeper's fire spot
        // CORE-DROP: they sit on the dropped core and leave him be unless he comes this near it (no death loop at a wake spot near it)
        public static bool Guarding(Vector3 me) { var l = Leader(); if (!l || !l.Dropped || l.Escaped) return false; if (WatcherRaid) return false; var d = me - l.DropAt; d.y = 0f; return d.magnitude > l.settings.dropGuardM; }
        public static Vector3? LitSite() { var l = Leader(); return l ? (l.Dropped && !WatcherRaid ? l.DropAt : l.FireSpot) : (Vector3?)null; }
        static SwarmSleeper Leader()
        {
            if (WatcherRaid && RaidClock.I && RaidClock.I.Running && RaidClock.I.Source && RaidClock.I.Source.setUp) return RaidClock.I.Source; // the raid's own place leads while it runs
            SwarmSleeper best = null; float bt = 0f;
            foreach (var s in All) { if (!s.setUp) continue; if (s.CorePulls) return s; if (s.Thaw > bt) { bt = s.Thaw; best = s; } }
            return best;
        }
        void Claim()
        {
            claimant = this; claimedSwitch = WatcherRaid; bool dropped = Dropped && !WatcherRaid; rig.SetSite(dropped ? DropAt : transform.position); rig.FollowPlayer = Taken && !Escaped && !WatcherRaid; rig.Target = dropped ? DropAt : FireSpot;
        }
        public bool Blocks(Vector3 p) => Inside(p.x, p.z); // MOVE-1: the breaker crashes into it
        bool Inside(float x, float z)
        {
            var S = settings; var l = transform.InverseTransformPoint(new Vector3(x, transform.position.y, z));
            return Mathf.Abs(l.x) < S.blockM.x * 0.5f + 0.4f && Mathf.Abs(l.z) < S.blockM.z * 0.5f + 0.4f;
        }
        public System.Func<bool> GiveCore; // the inventory item (null until the core row exists): true = taken into the pack
        public float GateFaceC = -1f;
        public int GateLit = -1;           // gates: 1 lit, 0 out, -1 = the real fire (GateFaceC set counts as lit)
        public bool FireLit { get; private set; }
        public void GateSetThaw(float t) { Thaw = Mathf.Clamp(t, 0f, 0.99f); Ice(); }
        // a flame (not embers) in a wood group by the fire spot, not a carried one
        bool Flame()
        {
            if (!fire || fire.W == null) return false; var fs = FireSpot;
            foreach (var g in fire.W.Groups) { if (g.Burning <= 0 || g.Held || g.Kw - g.CarriedKw <= 0.05f) continue; var d = g.At - fs; d.y = 0f; if (d.magnitude <= settings.litM + g.Radius) return true; }
            return false;
        }      // gates: hold the warmth at the face at this, C (-1 = the fire's own)
        public int Breakers { get; private set; }

        SwarmRig rig; SwarmLife life; WoodFireRig fire; GE.Survival.FireScene.ColdBody cbody; Vector3 coreHome; bool coreHomeSet;
        Transform block, ice, core, carried; Light coreLight; Material iceMat, coreMat, ringMat; Color coreGlow = new Color(1f, 0.42f, 0.12f);
        float nextPulse = -1f, flash, lookT = -9f; bool laid, setUp, blockedSet;
        readonly List<(float t0, Vector3 at)> rings = new List<(float, Vector3)>();
        Material ringDarkMat; readonly List<Mesh> ringMeshes = new List<Mesh>(); const int RingSeg = 96;
        Vector3[] rv; Color[] rc; int[] rt;

        void Start()
        {
            var S = settings; var b = S.blockM;
            var host = FindAnyObjectByType<SwarmHost>(); if (host && host.Ground != null) { var p0 = transform.position; p0.y = host.Ground.SurfaceHeight(p0.x, p0.z) - 0.1f; transform.position = p0; }
            var bc = gameObject.AddComponent<BoxCollider>(); bc.center = new Vector3(0f, b.y * 0.5f, 0f); bc.size = new Vector3(b.x + 0.4f, b.y, b.z + 0.4f);
            block = GameObject.CreatePrimitive(PrimitiveType.Cube).transform; block.name = "sleeper block"; block.SetParent(transform, false);
            block.localPosition = new Vector3(0f, b.y * 0.5f, 0f); block.localScale = b; Destroy(block.GetComponent<Collider>());
            block.GetComponent<Renderer>().sharedMaterial = Lit(new Color(0.22f, 0.22f, 0.23f), Color.black, 0.25f);
            // a few machine shapes on it so it reads as a machine, not a crate
            Part(new Vector3(0f, b.y + 0.25f, -0.2f), new Vector3(1.4f, 0.5f, 1.2f)); Part(new Vector3(-b.x * 0.5f - 0.15f, b.y * 0.4f, 0f), new Vector3(0.3f, 1.2f, 1.6f));
            Part(new Vector3(b.x * 0.5f + 0.15f, b.y * 0.4f, 0f), new Vector3(0.3f, 1.2f, 1.6f)); Part(new Vector3(0f, b.y * 0.55f, b.z * 0.5f + 0.06f), new Vector3(1.3f, 1.1f, 0.12f));
            // the core: a glowing ball behind a round window in the face
            core = GameObject.CreatePrimitive(PrimitiveType.Sphere).transform; core.name = "core"; core.SetParent(transform, false); Destroy(core.GetComponent<Collider>());
            core.localPosition = new Vector3(0f, b.y * 0.55f, b.z * 0.5f + 0.05f); core.localScale = Vector3.one * 0.55f;
            coreMat = Lit(new Color(0.35f, 0.2f, 0.12f), Color.black, 0.6f); core.GetComponent<Renderer>().sharedMaterial = coreMat;
            coreLight = new GameObject("core light").AddComponent<Light>(); coreLight.transform.SetParent(core, false); coreLight.transform.localPosition = Vector3.forward * 1.2f;
            coreLight.type = LightType.Point; coreLight.color = coreGlow; coreLight.range = 9f; coreLight.intensity = 0f; coreLight.shadows = LightShadows.None;
            // the ice shell
            ice = GameObject.CreatePrimitive(PrimitiveType.Cube).transform; ice.name = "ice"; ice.SetParent(transform, false); Destroy(ice.GetComponent<Collider>());
            iceMat = Clear(new Color(0.72f, 0.84f, 0.92f, 0.55f), false, 0.92f); ice.GetComponent<Renderer>().sharedMaterial = iceMat;
            Ice();
            // the ring: draped over the ground each frame; an orange band (bright at night) with a dark band trailing it (a shadow
            // of churned snow: reads on white snow by day). Both plain alpha blend, unlit.
            ringMat = Clear(new Color(1f, 0.42f, 0.08f, 1f), false, 0f, true); ringDarkMat = Clear(new Color(0.1f, 0.08f, 0.07f, 1f), false, 0f, true); curtainMat = Clear(Color.white, false, 0f, true);
            // the fire spot: a ring of stones
            var stoneMat = Lit(new Color(0.3f, 0.3f, 0.31f), Color.black, 0.1f);
            for (int i = 0; i < 8; i++)
            {
                float a = i * 45f * Mathf.Deg2Rad; var p = FireSpot + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.8f;
                var s = GameObject.CreatePrimitive(PrimitiveType.Cube).transform; s.name = "fire spot stone"; s.SetParent(transform, true); Destroy(s.GetComponent<Collider>());
                s.position = p + Vector3.up * 0.08f; s.rotation = Quaternion.Euler(Random.Range(-10f, 10f), Random.Range(0f, 360f), Random.Range(-10f, 10f)); s.localScale = new Vector3(0.28f, 0.18f, 0.22f);
                s.GetComponent<Renderer>().sharedMaterial = stoneMat;
            }
        }
        void Part(Vector3 at, Vector3 size)
        {
            var t = GameObject.CreatePrimitive(PrimitiveType.Cube).transform; t.name = "sleeper part"; t.SetParent(transform, false); t.localPosition = at; t.localScale = size;
            t.GetComponent<Renderer>().sharedMaterial = block.GetComponent<Renderer>().sharedMaterial;
        }

        void Find()
        {
            if (Time.time - lookT < 1f) return; lookT = Time.time;
            if (!rig) { rig = FindAnyObjectByType<SwarmRig>(); if (rig) life = rig.GetComponent<SwarmLife>(); }
            if (!fire) fire = FindAnyObjectByType<WoodFireRig>();
            if (!cbody) cbody = FindAnyObjectByType<GE.Survival.FireScene.ColdBody>();
        }

        void Update()
        {
            Find(); if (!rig || rig.Host == null || !rig.Host.Ready || !rig.Host.Player) return;
            var S = settings; float now = Time.time, dt = Time.deltaTime; var pl = rig.Host.Player.transform;
            if (!setUp) Arm();
            { var ld = Leader(); if (ld == this && (claimant != this || claimedSwitch != WatcherRaid)) Claim(); }
            // lay it once; again if the wood fire was set up anew (a new piece pool loses the laid fire: seen in the gate 12-19)
            if (layFire && fire && fire.Ready && (!laid || laidW != fire.W)) { laid = true; laidW = fire.W; laidSet.Clear(); LayFire(); }
            if (Taken && !Escaped && cbody && cbody.Dying) Drop(pl.position); // he fell with it
            Live(pl, now, dt);
        }
        void Drop(Vector3 at)
        {
            Taken = false; Dropped = true; Drops++; at.y = rig.Host.Ground.SurfaceHeight(at.x, at.z); DropAt = at;
            if (carried) Destroy(carried.gameObject); carried = null; LoseCore?.Invoke();
            if (!coreHomeSet) { coreHome = core.localPosition; coreHomeSet = true; }
            core.SetParent(null, true); core.position = at + Vector3.up * 0.3f; core.gameObject.SetActive(true); // on the snow
            if (Leads || Leader() == this) Claim(); // the flow, the site and the breakers' home: the core on the snow
            Sfx.Play("core_pulse_knock", core.position, 1f, 0.9f);
            Debug.Log($"SLEEPER the core dropped where he fell ({at.x:0.0},{at.z:0.0}); the swarm goes to it");
        }
        // the swarm's flow window round the sleeper, the block closed to it, the flow to the fire spot (a gate may call it again)
        public void Arm()
        {
            var S = settings;
            {
                setUp = true; blockedSet = true; RaidClock.Ensure();
                if (blockRig != rig) { blockRig = rig; var prev = rig.Blocked; baseBlocked = prev; } // what blocked the flow before any sleeper (kept once)
                var b0 = baseBlocked; rig.Blocked = (x, z) => { foreach (var s in All) if (s.setUp && s.Inside(x, z)) return true; return b0 != null && b0(x, z); };
                if (claimant == null || claimant == this || !claimant.isActiveAndEnabled) Claim();
            }
        }
        public static float ThawRate(SleeperSettings S, float faceC) => Mathf.Clamp01((faceC - S.stallC) / Mathf.Max(0.1f, S.fullC - S.stallC)) / Mathf.Max(1f, S.thawS); // the thaw a second at this warmth on its face
        void Live(Transform pl, float now, float dt)
        {
            var S = settings;

            // ---- the fire: lit = a flame at the fire spot (embers alone = out; the director 12-20 saw the fire out and the thaw going on) ----
            FireLit = GateLit >= 0 ? GateLit == 1 : GateFaceC >= 0f || Flame();
            // ---- thaw (only while it is lit; out = it stops at once, the progress held, never lost) ----
            if (!Thawed && !Taken && !Dropped)
            {
                FaceC = GateFaceC >= 0f ? GateFaceC : fire && fire.W != null ? fire.W.FeltC(Front + Vector3.up * (S.blockM.y * 0.45f)) : 0f;
                float rate = !FireLit ? 0f : ThawRate(S, FaceC);
                float was = Thaw; Thaw = Mathf.Min(1f, Thaw + rate * dt);
                if (Thawed && was < 1f) IceOff();
                Ice();
            }
            // ---- pulses ----
            if (!Escaped)
            {
                bool go = CorePulls || (!Taken && !Dropped && Thaw >= S.pulseFrom && FireLit); // the fire out: the pulses (and so the waves) stop with it
                if (!go) nextPulse = -1f;
                if (go && nextPulse < 0f) nextPulse = now;
                bool quiet = Quiet(now); if (!quiet && quietLog) { quietLog = false; Debug.Log($"SLEEPER the quiet after the blast is over ({S.blastQuietS:0.0} s): the pulses go on"); }
                if (go && !quiet && now >= nextPulse) { Pulse(pl); nextPulse = now + Every(now); }
            }
            if (rig.Alive > MaxAliveSeen) MaxAliveSeen = rig.Alive;
            AfterThaw(now);
            // ---- the take ----
            if ((Thawed || Dropped) && !Taken && !(cbody && cbody.Dying)) TakeIt(pl);
            // ---- carried: the escape line ----
            if (Taken && !Escaped && !WatcherRaid) { var d = pl.position - transform.position; d.y = 0f; if (d.magnitude >= S.escapeM) Escape(); }
            // ---- seen: the core's glow (brighter with the thaw), the flash of a pulse ----
            flash = Mathf.Max(0f, flash - dt / 0.8f);
            float asleep = Taken || Dropped || FireLit ? 1f : 0f; // the fire out: the core's glow goes out with it (the thaw kept)
            float glow = Escaped ? 0f : (Taken ? 0.5f : Dropped ? 1f : Thaw * asleep) * 0.6f + flash * 2.4f;
            coreMat.SetColor("_EmissionColor", coreGlow * (glow * 6f)); coreLight.intensity = Escaped ? 0f : (Taken ? 0f : (Dropped ? 1f : Thaw * asleep) * 2f + flash * 14f);
            if (carried) { var cm = carried.GetComponent<Renderer>().sharedMaterial; cm.SetColor("_EmissionColor", coreGlow * (Escaped ? 0f : 1.5f + flash * 10f)); var cl = carried.GetComponentInChildren<Light>(); if (cl) cl.intensity = Escaped ? 0f : 0.4f + flash * 8f; }
            Rings(now);
        }
        float Every(float now)
        {
            var S = settings;
            if (Dropped) return S.carryEveryS.y; // on the snow: the slow carried beat
            if (!Taken) { float x = Mathf.InverseLerp(S.pulseFrom, 1f, Thaw); return Mathf.Lerp(S.firstEveryS, S.lastEveryS, Mathf.Pow(x, S.pulsePow)); }
            return Mathf.Lerp(S.carryEveryS.x, S.carryEveryS.y, Mathf.Clamp01((now - TakenT) / Mathf.Max(1f, S.carrySlowS)));
        }

        void Pulse(Transform pl)
        {
            var S = settings; Pulses++; PulseTimes.Add(Time.time); flash = 1f;
            var at = Taken ? pl.position : Dropped ? DropAt : transform.position; at.y = rig.Host.Ground.SurfaceHeight(at.x, at.z) + 0.25f;
            Beat?.Invoke(this, at, FireLit);
            rings.Add((Time.time, at));
            // heard: the knock and the whine, 3D near, flat (and quieter) far, so the far player still hears it call
            var src = Taken ? pl.position + Vector3.up : core.position; /* dropped: the core on the snow */ float far = Vector3.Distance(src, rig.Host.Camera ? rig.Host.Camera.transform.position : pl.position);
            if (far < 40f) { Sfx.Play("core_pulse_knock", src, 1f, Random.Range(0.9f, 1f)); Sfx.Play("core_whine_rise", src, 0.55f, 0.9f + 0.25f * Thaw); }
            else { float v = Mathf.Lerp(0.8f, 0.25f, Mathf.InverseLerp(40f, 160f, far)); Sfx.Play2D("core_pulse_knock", v, 0.9f); Sfx.Play2D("core_whine_rise", v * 0.5f, 0.9f + 0.25f * Thaw); }
            int wave = 0;
            if (Taken) { if (life) life.Call(pl.position, S.callM); }
            else if (WatcherRaid) { } // the beat only calls the Watcher: the raid clock sends the machines
            else if (Dropped) { } // no call to him and no wave: they are already gathering on the core
            else
            {
                float x = Mathf.InverseLerp(S.pulseFrom, 1f, Thaw); wave = Mathf.RoundToInt(Mathf.Lerp(S.wave.x, S.wave.y, Mathf.Pow(x, S.wavePow)));
                wave = Mathf.Min(wave, S.maxAlive - rig.Alive, S.totalMax - Spawned);
                if (wave > 0) wave = SpawnWave(wave, pl.position);
                if (S.breakersMax > 0 && Thaw >= S.breakerFrom && Pulses % Mathf.Max(1, S.breakerEvery) == 0 && SwarmBreaker.All.Count < S.breakersMax) SpawnBreaker(pl.position);
            }
            WaveSizes.Add(wave);
            Debug.Log($"SLEEPER pulse {Pulses}: thaw {Thaw:0.00}, face {FaceC:0} C, wave {wave}, alive {rig.Alive}, spawned {Spawned}{(Taken ? ", carried" : "")}");
        }
        // a wave: split into groups of at most groupMax, the groups shared round up to sidesMax sides (a big wave comes from
        // several sides at once); clumps and lines by turns
        // FIRST-RAID-1b (Lead 12-20): a cue where a wave comes from (Sound's wave_cue_legs; the horn behind the Alt+T switch); one at a time
        public static bool WaveHorn; static float cueUntil = -99f; public int Cues { get; private set; } // read-out (gates)
        void Cue(Vector3 at) { if (Time.time < cueUntil) return; Cues++; CueAt(at); }
        int SpawnWave(int n, Vector3 player)
        {
            int made = SwarmWaves.Send(rig, settings, transform.position, FireSpot, n, player, Pulses, Cue);
            Spawned += made; return made;
        }
        void SpawnBreaker(Vector3 player)
        {
            var p = SwarmWaves.Spot(rig, settings, transform.position, Random.value * 360f, 8f, player); if (p == null) return;
            SwarmBreaker.Make(p.Value, player - p.Value); Breakers++; Debug.Log($"SLEEPER a wall breaker comes ({SwarmBreaker.All.Count + 1} alive)");
        }
        // the raid clock's waves carry the same cue
        internal static void CueAt(Vector3 at) { if (Time.time < cueUntil) return; cueUntil = Time.time + 8f; Sfx.Play(WaveHorn ? "wave_cue_horn" : "wave_cue_legs", at + Vector3.up, 1f); }
        // gates: freeze it again (the thaw, the ice, the core back in its window; the counts from zero)
        public void Refreeze()
        {
            if (Dropped || core.parent != transform) { core.SetParent(transform, false); if (coreHomeSet) core.localPosition = coreHome; core.localRotation = Quaternion.identity; }
            Dropped = false; Drops = 0; if (RaidClock.I) RaidClock.I.Forget(this);
            Thaw = 0f; Taken = false; Escaped = false; Pulses = 0; Spawned = 0; MaxAliveSeen = 0; Breakers = 0; nextPulse = -1f; flash = 0f; TakenT = -1f; ThawT = -1f; BlastT = -1f; FirstBackS = -1f;
            PulseTimes.Clear(); WaveSizes.Clear(); rings.Clear(); if (carried) Destroy(carried.gameObject); carried = null;
            core.gameObject.SetActive(true); ice.gameObject.SetActive(true); Ice(); if (life) life.Lost = false; if (Leads) { rig.FollowPlayer = false; rig.Target = FireSpot; }
        }

        void TakeIt(Transform pl)
        {
            var S = settings; Aimed = false;
            var cam = rig.Host.Camera ? rig.Host.Camera.transform : null; if (!cam) return;
            var d = core.position - pl.position; d.y = 0f; var cf = cam.forward; cf.y = 0f; var tc = core.position - cam.position; tc.y = 0f;
            if (d.magnitude > S.takeM || Vector3.Angle(cf, tc) > S.takeDeg) { TakeHold = 0f; return; }
            Aimed = true; var kb = Keyboard.current; bool hold = (kb != null && kb.fKey.isPressed) || GateTake;
            var say = GE.Survival.Core.OldHud.Off ? null : fire; // the top-line word, as the buried box and the frozen soldier; the one HUD has its own prompt for it
            if (!hold) { TakeHold = 0f; if (say) say.Say("the core: hold F to take it", 0.3f); return; }
            TakeHold += Time.deltaTime; if (say) say.Say("prying it loose...", 0.3f);
            if (TakeHold >= S.takeHoldS) TakeNow(pl);
        }
        public static bool GateTake;
        public void TakeNow(Transform pl)
        {
            if (Taken) return; Taken = true; Dropped = false; TakenT = Time.time; TakeHold = 0f; nextPulse = Time.time + settings.carryEveryS.x;
            bool inPack = GiveCore != null && GiveCore();
            Sfx.Play("ice_crack_big", core.position, 0.9f, 0.8f); Sfx.Play("core_pulse_knock", core.position, 1f, 1.1f);
            core.gameObject.SetActive(false); coreLight.intensity = 0f;
            // seen: the core rides on the back, glowing through the straps
            carried = GameObject.CreatePrimitive(PrimitiveType.Sphere).transform; carried.name = "carried core"; Destroy(carried.GetComponent<Collider>());
            carried.SetParent(pl, false); carried.localPosition = new Vector3(0f, 1.25f, -0.32f); carried.localScale = Vector3.one * 0.32f;
            carried.GetComponent<Renderer>().sharedMaterial = Lit(new Color(0.35f, 0.2f, 0.12f), coreGlow * 1.5f, 0.6f);
            var l = new GameObject("carried core light").AddComponent<Light>(); l.transform.SetParent(carried, false); l.type = LightType.Point; l.color = coreGlow; l.range = 6f; l.intensity = 0.4f; l.shadows = LightShadows.None;
            Claim(); rig.FollowPlayer = !WatcherRaid; // the swarm's flow now leads to him (this sleeper leads now)
            Debug.Log($"SLEEPER core taken{(ThawT > 0f ? $" {Time.time - ThawT:0.0} s after the thaw" : "")}{(inPack ? " into the pack" : " (no inventory row yet: carried flag only)")}");
        }
        void Escape()
        {
            Escaped = true; flash = 0f; rings.Clear();
            Sfx.Play2D("core_whine_rise", 0.35f, 0.45f); // heard: the whine falls away
            if (life) life.Lost = true; if (Leads) { rig.FollowPlayer = false; rig.Target = FireSpot; }
            for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && rig.Doing[k] == SwarmRig.Mode.Chase) rig.Doing[k] = SwarmRig.Mode.Run;
            Debug.Log("SLEEPER escaped: the core is dark, the swarm loses him");
        }

        // ---- seen: the ice thins and clears with the thaw; thawed, it cracks off ----
        void Ice()
        {
            if (!ice || !ice.gameObject.activeSelf) return; var b = settings.blockM; float th = Mathf.Lerp(0.55f, 0.06f, Thaw);
            ice.localPosition = new Vector3(0f, (b.y + th) * 0.5f, 0f); ice.localScale = new Vector3(b.x + th * 2f, b.y + th, b.z + th * 2f);
            var c = iceMat.GetColor("_BaseColor"); c.a = Mathf.Lerp(0.6f, 0.18f, Thaw); iceMat.SetColor("_BaseColor", c);
        }
        public Vector3 CorePos => core.position;           // gates
        public bool CarriedShown => carried != null;       // gates: the core on his back
        public bool CoreShown => core.gameObject.activeSelf; // gates: the core in its window or on the snow
        // PULSE-1 read-outs (gates): when the thaw completed, the blast's counts, the first body back within backM of the core after the thaw (on or off)
        public float ThawT { get; private set; } = -1f; public float BlastT { get; private set; } = -1f; public float FirstBackS { get; private set; } = -1f;
        public static bool BoomAlt; /* PULSE-1b: the other boom (SND-RAID-2 02) */
        public bool Quiet(float now) => BlastT > 0f && now - BlastT < settings.blastQuietS; bool quietLog;
        public int BlastKilled { get; private set; } public int BlastThrown { get; private set; } public int BlastBreakers { get; private set; }
        public static bool GateBlastOff; // gates: the bot siege with the blast off
        public const float BackM = 5f; Vector3 blastAt; float shakeK0; GE.Survival.Loop.GunPlay.LoopGun gun;
        readonly List<Mesh> blastMeshes = new List<Mesh>();
        void Blast()
        {
            var S = settings; var c = transform.position; var g = rig && rig.Host != null ? rig.Host.Ground : null; if (g != null) c.y = g.SurfaceHeight(c.x, c.z) + 0.25f;
            BlastT = Time.time; quietLog = S.blastQuietS > 0f; blastAt = c; BlastKilled = 0; BlastThrown = 0; BlastBreakers = 0; flash = 1.6f;
            if (RaidClock.I) RaidClock.I.Hold(S.blastQuietS); // no new wave from the Watcher's raid either
            float k2 = S.blastKillM * S.blastKillM, p2 = S.blastPushM * S.blastPushM;
            if (rig) for (int k = 0; k < rig.Count; k++)
            {
                if (!rig.IsAlive(k)) continue; var d = rig.Pos[k] - c; d.y = 0f; float m2 = d.sqrMagnitude;
                if (m2 < k2) { rig.Kill(k); BlastKilled++; }
                else if (m2 < p2) { rig.Throw(k, d, S.blastThrowM, S.blastDownS); BlastThrown++; }
            }
            foreach (var b in SwarmBreaker.All)
            {
                if (!b || b.Now == SwarmBreaker.State.Dead) continue; var d = b.transform.position - c; d.y = 0f; if (d.sqrMagnitude >= p2) continue;
                b.Blast((d.sqrMagnitude > 1e-3f ? d.normalized : transform.forward) * S.blastThrowM, S.blastDownS); BlastBreakers++;
            }
            GE.Survival.Loop.GunPlay.LoopGun.TellBlast(c, S.blastKillM); // ENV-1: ice opens under it
            // seen: the snow thrown up over the whole push ring (the ring racing out is drawn in Rings), the core flares
            var dust = rig ? rig.GetComponent<SwarmDust>() : null; if (dust) dust.Burst(c, 1.5f, S.blastPushM, 320, 8f, 3.5f);
            if (rig) for (int i = 0; i < 8; i++) rig.Debris(c + Random.insideUnitSphere * 1.5f + Vector3.up, 6, Vector3.up * 3f, 6f);
            // heard: a heavy boom, distinct from the pulse's knock (placeholders until Sound makes core_blast_boom): low crash + low knock + low ice crack
            var cam = rig && rig.Host != null && rig.Host.Camera ? rig.Host.Camera.transform.position : c; float far = Vector3.Distance(cam, c);
            float v = Mathf.Lerp(1f, 0.45f, Mathf.InverseLerp(20f, 160f, far));
            Sfx.Play2D(BoomAlt ? "core_blast_boom_alt" : "core_blast_boom", v, 1f); Sfx.Play("ice_crack_big", c, 1f, 0.6f); /* PULSE-1b: Sound's SND-RAID-2 boom (01, the deeper; 02 behind the Alt+T switch) */
            if (BlastKilled > 0) Sfx.Play("machine_die", c, 1f, 0.8f);
            // the view shakes (he is not hurt): hardest inside the push ring, none past 60 m
            shakeK0 = Mathf.Lerp(1f, 0f, Mathf.InverseLerp(S.blastPushM, 60f, far)); if (!gun) gun = FindAnyObjectByType<GE.Survival.Loop.GunPlay.LoopGun>();
            Debug.Log($"SLEEPER last pulse blast: killed {BlastKilled} within {S.blastKillM:0} m, threw {BlastThrown} out to {S.blastPushM:0} m back {S.blastThrowM:0} m (down {S.blastDownS:0.0} s), breakers thrown {BlastBreakers}; {rig?.Alive} alive after");
            Blasted?.Invoke(this);
        }
        void AfterThaw(float now)
        {
            if (BlastT > 0f && now - BlastT < 0.9f && gun) gun.Jolt((1f - (now - BlastT) / 0.9f) * shakeK0);
            if (ThawT < 0f || FirstBackS >= 0f || !rig) return; var c = transform.position; float b2 = BackM * BackM;
            for (int k = 0; k < rig.Count; k++) { if (!rig.IsAlive(k)) continue; var d = rig.Pos[k] - c; d.y = 0f; if (d.sqrMagnitude < b2) { FirstBackS = now - ThawT; break; } }
            if (FirstBackS < 0f) foreach (var b in SwarmBreaker.All) { if (!b || b.Now == SwarmBreaker.State.Dead) continue; var d = b.transform.position - c; d.y = 0f; if (d.sqrMagnitude < b2) { FirstBackS = now - ThawT; break; } }
            if (FirstBackS >= 0f) Debug.Log($"SLEEPER first body back within {BackM:0} m of the core {FirstBackS:0.0} s after the thaw (blast {(BlastT > 0f ? $"on: killed {BlastKilled}, thrown {BlastThrown}, breakers {BlastBreakers}, quiet {settings.blastQuietS:0.0} s" : "off")})");
        }
        public void GateThaw() { if (Thawed) return; Thaw = 1f; IceOff(); Ice(); } // gates: thawed at once
        void IceOff()
        {
            ice.gameObject.SetActive(false); Sfx.Play("ice_crack_big", core.position, 1f, 1f);
            if (rig) for (int i = 0; i < 4; i++) rig.Debris(transform.position + new Vector3(Random.Range(-1.5f, 1.5f), settings.blockM.y * Random.value, Random.Range(-1.2f, 1.2f)), 6, Vector3.up * 1.5f, 3f);
            Debug.Log("SLEEPER thawed: the ice cracks off");
            ThawT = Time.time; FirstBackS = -1f; if (settings.lastBlast && !GateBlastOff) Blast();
        }
        public float RingR { get; private set; } // the newest ring's radius now, m (gates)
        void Rings(float now)
        {
            var S = settings; var g = rig.Host.Ground; RingR = 0f; BlastRing(now, g);
            for (int i = rings.Count - 1; i >= 0; i--) if ((now - rings[i].t0) / S.ringS >= 1f) rings.RemoveAt(i);
            for (int i = 0; i < rings.Count; i++)
            {
                float u = (now - rings[i].t0) / S.ringS, r = Mathf.Lerp(1.5f, S.ringM, 1f - (1f - u) * (1f - u)), a = 1f - u * u;
                float w = Mathf.Lerp(0.5f, 2.4f, u); RingR = r; // the band widens as it runs out
                while (ringMeshes.Count <= i * 2 + 1) ringMeshes.Add(new Mesh { name = "pulse ring" });
                Band(ringMeshes[i * 2], rings[i].at, r, r + w, g, 0.9f * a);                     // the bright band
                Band(ringMeshes[i * 2 + 1], rings[i].at, Mathf.Max(0.5f, r - w * 1.6f), r, g, 0.55f * a); // the dark band behind it
                while (curtains.Count <= i) curtains.Add(new Mesh { name = "pulse curtain" });
                Curtain(curtains[i], rings[i].at, r + w * 0.5f, Mathf.Lerp(S.curtainM.x, S.curtainM.y, u), g, a); // seen from eye level: a low wall of snow dust, lit at the foot
                Graphics.RenderMesh(new RenderParams(ringMat) { shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = false, worldBounds = new Bounds(rings[i].at, Vector3.one * (r * 2f + 10f)) }, ringMeshes[i * 2], 0, Matrix4x4.identity);
                Graphics.RenderMesh(new RenderParams(curtainMat) { shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = false, worldBounds = new Bounds(rings[i].at, Vector3.one * (r * 2f + 10f)) }, curtains[i], 0, Matrix4x4.identity);
                Graphics.RenderMesh(new RenderParams(ringDarkMat) { shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = false, worldBounds = new Bounds(rings[i].at, Vector3.one * (r * 2f + 10f)) }, ringMeshes[i * 2 + 1], 0, Matrix4x4.identity);
            }
        }
        // PULSE-1, seen: the blast's ring races out over the snow (out past the push ring in 0.9 s), a broad bright band and a high curtain
        void BlastRing(float now, GroundData g)
        {
            var S = settings; if (BlastT < 0f) return; float u = (now - BlastT) / 0.9f; if (u >= 1f) return;
            float r = Mathf.Lerp(1f, S.blastPushM + 8f, 1f - (1f - u) * (1f - u)), a = 1f - u * u, w = Mathf.Lerp(1.2f, 3.5f, u);
            while (blastMeshes.Count < 3) blastMeshes.Add(new Mesh { name = "blast ring" });
            Band(blastMeshes[0], blastAt, r, r + w, g, 1f * a); Band(blastMeshes[1], blastAt, Mathf.Max(0.5f, r - w * 2f), r, g, 0.7f * a);
            Curtain(blastMeshes[2], blastAt, r + w * 0.5f, Mathf.Lerp(3.2f, 1f, u), g, a);
            var bb = new Bounds(blastAt, Vector3.one * (r * 2f + 10f));
            Graphics.RenderMesh(new RenderParams(ringMat) { shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = false, worldBounds = bb }, blastMeshes[0], 0, Matrix4x4.identity);
            Graphics.RenderMesh(new RenderParams(ringDarkMat) { shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = false, worldBounds = bb }, blastMeshes[1], 0, Matrix4x4.identity);
            Graphics.RenderMesh(new RenderParams(curtainMat) { shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off, receiveShadows = false, worldBounds = bb }, blastMeshes[2], 0, Matrix4x4.identity);
        }
        // the curtain: a ring wall from the ground up h; vertex colour orange at the foot, dark smoke at a third, clear at the top
        readonly List<Mesh> curtains = new List<Mesh>(); Material curtainMat; Vector3[] cv; Color[] cc; int[] ct;
        void Curtain(Mesh m, Vector3 c, float r, float h, GroundData g, float a)
        {
            int n = RingSeg * 3; if (cv == null) { cv = new Vector3[n]; cc = new Color[n]; ct = new int[RingSeg * 12]; }
            var foot = new Color(1f, 0.42f, 0.08f, 0.85f * a); var mid = new Color(0.16f, 0.12f, 0.1f, 0.6f * a); var top = new Color(0.16f, 0.12f, 0.1f, 0f);
            for (int i = 0; i < RingSeg; i++)
            {
                float ang = i * Mathf.PI * 2f / RingSeg; var p = c + new Vector3(Mathf.Cos(ang), 0f, Mathf.Sin(ang)) * r; float y = g.SurfaceHeight(p.x, p.z);
                cv[i * 3] = new Vector3(p.x, y - 0.05f, p.z); cv[i * 3 + 1] = new Vector3(p.x, y + h * 0.3f, p.z); cv[i * 3 + 2] = new Vector3(p.x, y + h, p.z);
                cc[i * 3] = foot; cc[i * 3 + 1] = mid; cc[i * 3 + 2] = top;
                int a0 = i * 3, b0 = (i + 1) % RingSeg * 3, t = i * 12;
                ct[t] = a0; ct[t + 1] = b0; ct[t + 2] = a0 + 1; ct[t + 3] = a0 + 1; ct[t + 4] = b0; ct[t + 5] = b0 + 1;
                ct[t + 6] = a0 + 1; ct[t + 7] = b0 + 1; ct[t + 8] = a0 + 2; ct[t + 9] = a0 + 2; ct[t + 10] = b0 + 1; ct[t + 11] = b0 + 2;
            }
            m.Clear(); m.vertices = cv; m.colors = cc; m.triangles = ct; m.RecalculateBounds();
        }
        // one band from r0 to r1 round c, each vertex on the ground (+ a hair), the alpha in the vertex colour (soft edges)
        void Band(Mesh m, Vector3 c, float r0, float r1, GroundData g, float alpha)
        {
            int n = RingSeg * 3; if (rv == null) { rv = new Vector3[n]; rc = new Color[n]; rt = new int[RingSeg * 12]; }
            for (int i = 0; i < RingSeg; i++)
            {
                float ang = i * Mathf.PI * 2f / RingSeg; var d = new Vector3(Mathf.Cos(ang), 0f, Mathf.Sin(ang)); float rm = (r0 + r1) * 0.5f;
                for (int k = 0; k < 3; k++)
                {
                    float r = k == 0 ? r0 : k == 1 ? rm : r1; var p = c + d * r; p.y = g.SurfaceHeight(p.x, p.z) + 0.12f;
                    rv[i * 3 + k] = p; rc[i * 3 + k] = new Color(1f, 1f, 1f, k == 1 ? alpha : 0f);
                }
                int a0 = i * 3, b0 = (i + 1) % RingSeg * 3, t = i * 12;
                rt[t] = a0; rt[t + 1] = b0; rt[t + 2] = a0 + 1; rt[t + 3] = a0 + 1; rt[t + 4] = b0; rt[t + 5] = b0 + 1;
                rt[t + 6] = a0 + 1; rt[t + 7] = b0 + 1; rt[t + 8] = a0 + 2; rt[t + 9] = a0 + 2; rt[t + 10] = b0 + 1; rt[t + 11] = b0 + 2;
            }
            m.Clear(); m.vertices = rv; m.colors = rc; m.triangles = rt; m.RecalculateBounds();
        }

        // ---- the laid fire (unlit) and a log pile beside it ----
        void LayFire()
        {
            var W = fire.W; var c = FireSpot; c.y = rig.Host.Ground.SurfaceHeight(c.x, c.z); int n0 = W.Pieces.Count;
            void Lay(string kind, float len, float angDeg, float off, float up)
            {
                var dir = new Vector3(Mathf.Cos(angDeg * Mathf.Deg2Rad), 0f, Mathf.Sin(angDeg * Mathf.Deg2Rad)); var at = c + dir * off + Vector3.up * up;
                var p = W.Make(kind, 0.02f, at - dir * len * 0.5f, at + dir * len * 0.5f); W.Pieces.Add(p); fire.PlaceAt(p, at, dir, true); laidSet.Add((p, at, dir));
            }
            for (int i = 0; i < 4; i++) Lay("twig", 0.5f, i * 90f + 20f, 0.12f, 0.05f);
            for (int i = 0; i < 4; i++) Lay("stick", 0.7f, i * 90f + 65f, 0.18f, 0.1f);
            for (int i = 0; i < 3; i++) Lay("log", 0.45f, i * 120f, 0.3f, 0.12f);
            var pile = c + transform.right * 2.4f;
            for (int i = 0; i < 8; i++) { var p = W.Make("log", 0.02f, pile + new Vector3(-0.22f, 0.1f + (i / 4) * 0.13f, (i % 4) * 0.14f), pile + new Vector3(0.22f, 0.1f + (i / 4) * 0.13f, (i % 4) * 0.14f)); W.Pieces.Add(p); fire.PlaceAt(p, p.Mid, Vector3.right, true); }
            LaidPieces = W.Pieces.Count - n0; Debug.Log($"SLEEPER laid the fire: {LaidPieces} pieces at {c.x:0.0},{c.z:0.0}");
        }
        public int LaidPieces { get; private set; }
        object laidW;
        readonly List<(GE.Survival.Fire.WoodPiece p, Vector3 at, Vector3 dir)> laidSet = new List<(GE.Survival.Fire.WoodPiece, Vector3, Vector3)>();
        // the laid fire (not the pile) put back where it was laid, the unlit ones still there; returns how far they had gone on average, m (gates)
        public float RelayFire()
        {
            if (!fire || fire.W == null) return 0f; float sum = 0f; int n = 0;
            foreach (var (p, at, dir) in laidSet) { if (p == null || !fire.W.Pieces.Contains(p) || p.AnyBurning) continue; var d = p.Mid - at; d.y = 0f; sum += d.magnitude; n++; fire.PlaceAt(p, at, dir, true); }
            return n > 0 ? sum / n : 0f;
        }

        // ---- small makers ----
        static Material Lit(Color c, Color glow, float smooth)
        {
            var m = new Material(Shader.Find("Universal Render Pipeline/Lit")); m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", smooth);
            m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", glow); return m;
        }
        // a see-through material: the ice (lit, alpha blend) or the ring (unlit, added light)
        static Material Clear(Color c, bool additive, float smooth, bool vertexAlpha = false)
        {
            if (vertexAlpha)
            {
                // URP's particle unlit shader multiplies the base colour by the vertex colour (the soft band edges)
                var pm = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit")); pm.SetFloat("_Surface", 1f); pm.SetFloat("_Blend", 0f); pm.SetFloat("_Cull", 0f);
                pm.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha); pm.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha); pm.SetFloat("_ZWrite", 0f);
                pm.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); pm.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent; pm.SetColor("_BaseColor", c); return pm;
            }
            var m = new Material(Shader.Find(additive ? "Universal Render Pipeline/Unlit" : "Universal Render Pipeline/Lit"));
            m.SetFloat("_Surface", 1f); m.SetFloat("_Blend", additive ? 2f : 0f); m.SetFloat("_ZWrite", 0f); m.SetFloat("_Cull", 0f);
            m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)(additive ? UnityEngine.Rendering.BlendMode.One : UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha));
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent;
            m.SetColor("_BaseColor", c); if (!additive) m.SetFloat("_Smoothness", smooth); return m;
        }
    }
}
