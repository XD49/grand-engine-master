using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Snow;
using UnityEngine;

namespace GE.Survival.Swarm
{
    // SWARM-1b (Lead 12-19): what the plain swarm machine does besides running, on the SwarmRig's arrays.
    //   sight + melee: one that sees the player (in range, a clear line) chases him; in reach it lunges and bites (seen: the lunge,
    //     the hurt dark; heard: a bite clack, placeholder)
    //   the fire: some of them (biters) go to a burning piece nobody holds, grab its end and back away with it, dragging it off the
    //     fire, then drop it. Only the wood is moved (WoodFireRig.PlaceAt): no fire rule changes; the fire goes with the wood.
    //   walls: one the flow leads into a wall cell gnaws it (IBreakCell.Damage), bits fly, a gnaw sound now and then
    //   scrap: a kill sometimes leaves a scrap on the snow; walking over it takes it into the pack
    //   tracks: their feet stamp the snow (SnowRig.Footprint), a budget per frame
    //   heard: one swarm bed loop (many spike legs: hail on hard ground) at the middle of the near ones, louder with more of them (unjudged placeholder)
    [System.Serializable]
    public sealed class SwarmLifeSettings
    {
        [Tooltip("Sight, m (SWARM-2: unused, reachM replaces it); the core's call keeps them on him this long, s")] public float sightM = 24f, chaseS = 8f;
        [Tooltip("Sight checks per frame (round-robin)")] public int sightChecks = 24;
        [Tooltip("Bites in this reach, m; once per this, s; health (or warmth) points a bite takes")] public float meleeM = 1.35f, biteEveryS = 1.1f, biteHurt = 14f;
        // SWARM-5 (Lead 12-19, director approved): tickets, each player his own pools (co-op ready). Only a hunt-ticket holder goes
        // for him; only a bite-ticket holder may bite. Every number a start value (Alt+T); balance is the director's.
        [Tooltip("SWARM-5: hunt tickets per player (only holders chase him); a dead holder's ticket comes back after this, s (the nearest free one in reach takes it)")] public int huntTickets = 20; public float refillS = 1.5f;
        [Tooltip("SWARM-5: bite tickets per player (only holders bite); its wind-up, s; the ticket comes back this long after the bite, s; a holder that has not reached him in this gives it back, s")] public int biteTickets = 5; public float biteWindS = 0.4f, biteRestS2 = 0.6f, biteReachS = 3f;
        [Tooltip("SWARM-5: a bite ticket goes first to one in front of his camera (within this, deg, either side); one behind him waits this long first, s")] public float frontDeg = 70f, behindWaitS = 1.2f;
        [Tooltip("SWARM-5: a hunter hit and alive backs off this long, s (keeps its hunt ticket, gives back its bite ticket)")] public float backS = 1.2f;
        [Tooltip("SWARM-5: a shot while some are in reach cuts what is left of each ticket's refill wait to this share")] [Range(0f, 1f)] public float gunRefillX = 0.5f;
        [Tooltip("SWARM-5: the ones without a hunt ticket: shares that raid the fire (drag wood), gnaw walls, guard the site (the fire or a dropped core)")] public float fireW = 0.45f, wallW = 0.35f, guardW = 0.2f;
        [Tooltip("SWARM-5: a gnawer looks for a standing wall within this of the site, m; a guard walks round the site this far out, m, at this, deg/s")] public float wallSeekM = 40f, guardM = 7f, guardDegS = 10f;
        [Tooltip("SWARM-5: the call of one that takes a refilled hunt ticket: loudness (placeholder sound)")] public float callVol = 0.5f;
        [Tooltip("SWARM-5 (Lead 12-19): only biters come closer to him than this, m, measured to the body's edge; the other hunters circle outside it")] public float keepOutM = 2.5f;
        public float pressMOf(SwarmRig r) => keepOutM + (r ? r.BodyM.x * 0.5f : 0.5f) + 0.2f; // the ring's centre radius
        [Tooltip("CORE-DROP: after he wakes they neither pick him up nor bite for this long, s")] public float wokeGraceS = 8f;
        [Tooltip("SWARM-2: they go for the player (the nearest living one) within this, m, before the fire; keep on him this long after he leaves it, s")] public float reachM = 25f, reachHoldS = 3f;
        [Tooltip("SWARM-5: unused (the fire raiders are the fire role now). Was: one in this many is a biter (goes for the fire); notices a burning piece within this, m")] public int biterEvery = 3; public float fireNoticeM = 14f;
        [Tooltip("Drags a piece this far from the fire, m; at most this many dragged at once; a biter rests this long after, s")] public float dragM = 4.5f; public int dragsMax = 4; public float biteRestS = 10f;
        [Tooltip("Gnaw damage per second on a wall cell")] public float gnawDps = 6f;
        [Tooltip("Chance a kill leaves a scrap; at most this many lie about; taken within this, m")] [Range(0f, 1f)] public float scrapChance = 0.2f; public int scrapsMax = 40; public float scrapTakeM = 1.3f;
        [Tooltip("LOOT-1: what a kill leaves with the switch loot.parts on: the lists of this source (Tables/drop_lists.csv)")] public string dropSource = "small_machine";
        [Tooltip("Footprints per frame at most; one every this many metres walked")] public int stampsPerFrame = 40; public float stampEveryM = 0.7f;
        [Tooltip("The swarm bed: full loudness at this many near ones, within this, m")] public float bedFullAt = 20f, bedNearM = 45f, bedVol = 0.9f;
        [Tooltip("Under the legs: the insect bed, quietly, this share of the legs' loudness (Sound 12-19: layered)")] public float bedUnderX = 0.3f;
        // SWARM-1e (Lead 12-19): heard before seen. The far ones (beyond the near bed, out to farM) are heard from their bearing: four
        // quarters round him, each a legs loop placed toward the middle of that quarter's far ones, muffled, louder with more and nearer.
        [Tooltip("The far legs: heard out to this, m; full loudness at this many in a quarter; loudness (0 = off)")] public float farM = 80f, farFullAt = 25f; [Range(0f, 1.5f)] public float farVol = 0.7f;
        [Tooltip("The far legs: muffled below this, Hz")] public float farLowHz = 1400f;
    }

    public sealed class SwarmLife : MonoBehaviour
    {
        public SwarmLifeSettings settings = new SwarmLifeSettings();
        SwarmRig rig; ColdBody cb; SnowRig snow; WoodFireRig fire; public WoodFireRig Wood => fire; GE.Survival.Loop.LoopInventory inv; float lookT = -9f;
        readonly float[] chaseTo = new float[SwarmRig.Max], biteT = new float[SwarmRig.Max], restT = new float[SwarmRig.Max], stampAt = new float[SwarmRig.Max];
        readonly Vector3[] lastStep = new Vector3[SwarmRig.Max];
        readonly WoodPiece[] dragging = new WoodPiece[SwarmRig.Max]; readonly float[] dragT = new float[SwarmRig.Max];
        readonly HashSet<WoodPiece> taken = new HashSet<WoodPiece>();
        // SWARM-5 tickets: which player's pool a body holds a hunt / bite ticket of (-1 none), checked against the slot's birth (a slot reused after Clear)
        readonly int[] huntOf = new int[SwarmRig.Max], biteOf = new int[SwarmRig.Max], tGen = new int[SwarmRig.Max], nearOf = new int[SwarmRig.Max];
        readonly float[] biteT0 = new float[SwarmRig.Max], waitFrom = new float[SwarmRig.Max]; readonly bool[] landed = new bool[SwarmRig.Max];
        sealed class Pool { public Transform T; public int Hunt, Bite, Owed; public readonly List<float> Refill = new List<float>(); }
        readonly List<Pool> pools = new List<Pool>(); readonly List<Transform> plays = new List<Transform>();
        public int Hunters { get; private set; } public int Biting { get; private set; } public int MaxBiting { get; private set; } public int Refills { get; private set; } // read-outs (gates)
        public int HuntOf(int k) => k >= 0 && k < SwarmRig.Max && tGen[k] == rig.Gen[k] ? huntOf[k] : -1;
        public int BiteOf(int k) => k >= 0 && k < SwarmRig.Max && tGen[k] == rig.Gen[k] ? biteOf[k] : -1;
        public float BiteWind(int k) => BiteOf(k) >= 0 && biteT0[k] > 0f ? Mathf.Clamp01((Time.time - biteT0[k]) / Mathf.Max(0.05f, settings.biteWindS)) : 0f; // 0..1 while it winds up
        public void ResetMaxBiting() => MaxBiting = Biting;
        int sightNext, stampNext; AudioSource bed, bedUnder; float gnawSndT, hurtFlashT = -9f;
        // STEEL-PROTECTS (the director 12-28, the Lead's grant): a scene may name solids a bite cannot pass. Asked once, as a bite lands: true = something solid lies between this machine and him, so the bite does no harm. Not set = as before.
        public System.Func<Vector3, Vector3, bool> SolidBetween; public int BitesBlocked { get; private set; } public int LastBiter { get; private set; } = -1;
        public int Bites { get; private set; } public int Drags { get; private set; } public int Gnaws { get; private set; } public int ScrapsDropped { get; private set; } public int ScrapsTaken { get; private set; }
        public int Footprints { get; private set; }
        readonly List<GameObject> scraps = new List<GameObject>(); Material scrapMat;
        readonly RaycastHit[] rh = new RaycastHit[16];

        [SerializeField, HideInInspector] int swarm5; // SWARM-5: a scene saved with the old bite (7) gets the new one (14)
        void Awake() { if (swarm5 == 0) { swarm5 = 1; if (Mathf.Approximately(settings.biteHurt, 7f)) settings.biteHurt = 14f; } I = this; rig = GetComponent<SwarmRig>(); rig.Died += OnDied; rig.OnHit += OnHitBody; if (!GetComponent<SwarmDust>()) gameObject.AddComponent<SwarmDust>(); }
        void OnDestroy() { if (rig) { rig.Died -= OnDied; rig.OnHit -= OnHitBody; } Sfx.SetLoop(bed, 0f, Vector3.zero); Sfx.SetLoop(bedUnder, 0f, Vector3.zero); foreach (var a in far) Sfx.SetLoop(a, 0f, Vector3.zero); } // the loops outlive it: quiet
        // SWARM-5: a hunter hit and alive backs off (seen: it backs away facing him), keeps its hunt ticket, gives back its bite ticket
        public int BackOffs { get; private set; }
        void OnHitBody(int k, Vector3 at, bool weak, bool dead)
        {
            if (dead || !rig.IsAlive(k) || !Holds(k)) return;
            DropBite(k); rig.BackUntil[k] = Time.time + settings.backS; BackOffs++;
        }
        void Find()
        {
            if (Time.time - lookT < 1f) return; lookT = Time.time;
            if (!cb) cb = FindAnyObjectByType<ColdBody>(); if (!snow) snow = FindAnyObjectByType<SnowRig>(); if (!fire) fire = FindAnyObjectByType<WoodFireRig>();
            if (!inv) inv = FindAnyObjectByType<GE.Survival.Loop.LoopInventory>();
        }

        void Update()
        {
            if (!rig || rig.Host == null || !rig.Host.Ready || !rig.Host.Player) return;
            var sw = System.Diagnostics.Stopwatch.StartNew();
            Find(); var S = settings; float now = Time.time, dt = Time.deltaTime; var me = rig.Host.Player.transform.position;
            Sight(me, now);
            bool rolls = rig.Mover != null; // ROLLER-1: a roller leaps and eats wood by its own rules, and takes no burning wood
            if (!rolls) Melee(me, now);
            Gun(now);
            Roles(now, dt);
            Looks(now);
            if (!rolls) { Fire(now, dt); Gnaw(dt); }
            Scraps(me);
            Tracks();
            Bed(me);
            LifeMs = (float)sw.Elapsed.TotalMilliseconds;
            // SWARM-5 (Coder 2 12-19: one 320 ms frame a run on the laptop): any frame over 100 ms is logged with the swarm's share, so the
            // next run names it (not the swarm if rig + life are small; a GC collection or a first-use load if their counts moved)
            float fms = Time.unscaledDeltaTime * 1000f; int gc = System.GC.CollectionCount(0);
            if (fms > 100f && Time.frameCount > 30 && spikeN < 20) { spikeN++; Debug.Log($"SWARM-SPIKE {fms:0} ms frame {Time.frameCount} t {Time.time:0.0}: swarm rig {rig.UpdateMs:0.00} ms (flow slice {rig.FlowSliceMs:0.00}), life {LifeMs:0.00} ms, alive {rig.Alive}, gc0 +{gc - gcLast}, calls {Calls}, refills {Refills}, bites {Bites}"); }
            gcLast = gc;
        }
        int spikeN, gcLast; public float LifeMs { get; private set; } // read-out: this script's CPU this frame, ms

        // ---- sight: a clear line from its eye to the player's chest, round-robin; chase while seen lately ----
        // SWARM-1c: the core's pulse calls every live one within r to the player (as if it saw him); Lost (the core escaped) = none sees
        // or chases him any more, they go back to the run
        public bool Lost;
        int lastDeaths = -1; float wokeT = -99f; public float WokeT => wokeT; // read-out (gates)
        public int Call(Vector3 at, float r)
        {
            float r2 = r * r, now = Time.time; int n = 0;
            for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && (rig.Pos[k] - at).sqrMagnitude <= r2) { chaseTo[k] = Mathf.Max(chaseTo[k], now + settings.chaseS); n++; }
            return n;
        }
        // SWARM-2: co-op ready: every living player (one now: the host's); the nearest one to p, or null
        public static readonly List<Transform> Players = new List<Transform>();
        Vector3? NearestPlayer(Vector3 p)
        {
            Vector3? best = null; float bd = float.MaxValue;
            if (Players.Count == 0) { if (rig.Host.Player) return rig.Host.Player.transform.position; return null; }
            foreach (var t in Players) { if (!t) continue; float d = (t.position - p).sqrMagnitude; if (d < bd) { bd = d; best = t.position; } }
            return best;
        }
        public static SwarmLife I { get; private set; }
        // TWO-PLAYS (12-23): Play starts without a domain reload: a static lives into the next Play
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void ResetStatics() { I = null; Players.Clear(); dark = null; }
        void Sight(Vector3 me, float now)
        {
            var S = settings; int n = rig.Count; if (n == 0) return; float r2 = S.reachM * S.reachM;
            // SIEGE-DEATH (Lead 12-20): while he is down they lose him and go back to the run (to the heat); after the wake only sight
            // reach (SWARM-2) picks him up again
            if (cb && cb.Deaths != lastDeaths) { if (lastDeaths >= 0) wokeT = now; lastDeaths = cb.Deaths; }
            if (cb && cb.Dying && lastDeaths >= 0) wokeT = now; // WAKE-LOOP: the grace runs from when he is on his feet
            bool fresh = now - wokeT < S.wokeGraceS; // CORE-DROP: just woken, they do not pick him up
            if (Lost || (cb && cb.Dying) || fresh || SwarmSleeper.Guarding(me)) { for (int k = 0; k < n; k++) { chaseTo[k] = 0f; Drop(k, false); if (rig.IsAlive(k) && rig.Doing[k] == SwarmRig.Mode.Chase) rig.Doing[k] = SwarmRig.Mode.Run; } foreach (var pl in pools) { pl.Refill.Clear(); pl.Owed = 0; } Hunters = 0; Biting = 0; return; }
            // SWARM-2 (director 12-20: "the mob should always target you"): every one within reach of the nearest living player wants
            // him, seen or not; out of reach for reachHoldS (no flip-flop at the edge) it gives up. SWARM-5: wanting is not chasing:
            // only the holders of that player's hunt tickets chase; the rest go on with the run (the fire, the walls)
            Pools();
            for (int k = 0; k < n; k++)
            {
                if (!rig.IsAlive(k)) continue; var p = rig.Pos[k];
                int pi = NearestPool(p, out float d2); if (pi < 0) continue;
                if (d2 <= r2) { chaseTo[k] = Mathf.Max(chaseTo[k], now + S.reachHoldS); nearOf[k] = pi; }
            }
            Tickets(now);
        }
        // ---- SWARM-5 tickets ----
        /// <summary>The players the swarm knows, in the order HuntOf numbers them</summary>
        public void WhoPlays(List<Transform> into) { into.Clear(); foreach (var t in Players) if (t) into.Add(t); if (into.Count == 0 && rig.Host.Player) into.Add(rig.Host.Player.transform); }
        void Pools()
        {
            WhoPlays(plays);
            while (pools.Count < plays.Count) pools.Add(new Pool()); while (pools.Count > plays.Count) pools.RemoveAt(pools.Count - 1);
            for (int i = 0; i < pools.Count; i++) { if (pools[i].T != plays[i]) { pools[i].Refill.Clear(); } pools[i].T = plays[i]; }
        }
        int NearestPool(Vector3 p, out float best)
        {
            best = float.MaxValue; int bi = -1;
            for (int i = 0; i < pools.Count; i++) { var d = pools[i].T.position - p; d.y = 0f; float d2 = d.sqrMagnitude; if (d2 < best) { best = d2; bi = i; } }
            return bi;
        }
        bool Holds(int k) => tGen[k] == rig.Gen[k] && huntOf[k] >= 0;
        void Drop(int k, bool refill)
        {
            if (tGen[k] != rig.Gen[k]) { huntOf[k] = -1; biteOf[k] = -1; tGen[k] = rig.Gen[k]; return; }
            int pi = huntOf[k]; huntOf[k] = -1; DropBite(k);
            if (refill && pi >= 0 && pi < pools.Count) pools[pi].Refill.Add(Time.time + settings.refillS);
            rig.Ring[k] = 0f; if (rig.IsAlive(k) && rig.Doing[k] == SwarmRig.Mode.Chase) rig.Doing[k] = SwarmRig.Mode.Run;
        }
        void DropBite(int k) { if (biteOf[k] >= 0) { biteOf[k] = -1; biteT[k] = Time.time; if (huntOf[k] >= 0) { rig.Ring[k] = settings.pressMOf(rig); var b = rig.Pos[k] - (rig.Host != null && rig.Host.Player ? rig.Host.Player.transform.position : rig.Target); rig.RingDeg[k] = Slot(huntOf[k], Mathf.Atan2(b.x, b.z) * Mathf.Rad2Deg, k); } } /* back to the ring: a free place on it (its old one may be taken) */ waitFrom[k] = -1f; }
        readonly List<int> cand = new List<int>();
        // SWARM-5: its place on the ring: the bearing (in 10 deg steps) with the widest gap to the other hunters' places, not far round from where it is
        float Slot(int pi, float own, int self)
        {
            float best = own, bs = float.MinValue;
            for (int a = 0; a < 36; a++)
            {
                float ang = own + (a - 18) * 10f, gap = 180f;
                for (int k = 0; k < rig.Count; k++) if (k != self && Holds(k) && huntOf[k] == pi && biteOf[k] < 0 && rig.IsAlive(k)) gap = Mathf.Min(gap, Mathf.Abs(Mathf.DeltaAngle(ang, rig.RingDeg[k])));
                float sc = gap - 0.25f * Mathf.Abs(Mathf.DeltaAngle(ang, own));
                if (rig.CamKeepC > 0f && Vector3.Dot(Quaternion.Euler(0f, ang, 0f) * Vector3.forward, rig.CamBack) > rig.CamCos - 0.1f) sc -= 200f; // not in the camera's wedge
                if (sc > bs) { bs = sc; best = ang; }
            }
            return best;
        }
        void Tickets(float now)
        {
            var S = settings; int n = rig.Count;
            foreach (var pl in pools) { pl.Hunt = 0; pl.Bite = 0; int was = pl.Refill.Count; pl.Refill.RemoveAll(t => t <= now); pl.Owed += was - pl.Refill.Count; }
            for (int k = 0; k < n; k++)
            {
                if (tGen[k] != rig.Gen[k]) { huntOf[k] = -1; biteOf[k] = -1; tGen[k] = rig.Gen[k]; }
                if (huntOf[k] < 0) continue;
                if (!rig.IsAlive(k) || huntOf[k] >= pools.Count) { huntOf[k] = -1; biteOf[k] = -1; continue; }
                if (now >= chaseTo[k] || rig.Doing[k] == SwarmRig.Mode.Go || rig.Doing[k] == SwarmRig.Mode.Drag) { Drop(k, false); continue; } // out of reach (or taken by the fire): the ticket goes straight back
                pools[huntOf[k]].Hunt++; if (biteOf[k] >= 0) pools[huntOf[k]].Bite++;
            }
            int hunters = 0, biting = 0;
            for (int pi = 0; pi < pools.Count; pi++)
            {
                var pl = pools[pi]; int tickets = Mathf.Max(0, S.huntTickets);
                // the slider went down: the farthest give theirs back
                while (pl.Hunt > tickets) { int far = -1; float fd = -1f; for (int k = 0; k < n; k++) if (Holds(k) && huntOf[k] == pi) { float d = (rig.Pos[k] - pl.T.position).sqrMagnitude; if (d > fd) { fd = d; far = k; } } if (far < 0) break; Drop(far, false); pl.Hunt--; }
                int free = tickets - pl.Hunt - pl.Refill.Count;
                if (free > 0)
                {
                    cand.Clear(); var me = pl.T.position;
                    for (int k = 0; k < n; k++) if (rig.IsAlive(k) && huntOf[k] < 0 && now < chaseTo[k] && nearOf[k] == pi && (rig.Doing[k] == SwarmRig.Mode.Run || rig.Doing[k] == SwarmRig.Mode.Chase)) cand.Add(k);
                    if (cand.Count > free) cand.Sort((a, b) => (rig.Pos[a] - me).sqrMagnitude.CompareTo((rig.Pos[b] - me).sqrMagnitude));
                    for (int i = 0; i < cand.Count && i < free; i++)
                    {
                        int k = cand[i]; huntOf[k] = pi; biteOf[k] = -1; tGen[k] = rig.Gen[k]; waitFrom[k] = -1f; pl.Hunt++;
                        rig.Doing[k] = SwarmRig.Mode.Chase; rig.Ring[k] = S.pressMOf(rig); var b = rig.Pos[k] - me; rig.RingDeg[k] = Slot(pi, Mathf.Atan2(b.x, b.z) * Mathf.Rad2Deg, k); rig.RingDir[k] = 1; // all of one pool circle one way: the spread holds
                        if (pl.Owed > 0) { pl.Owed--; Refills++; Refilled(k); } // a dead holder's ticket, taken again
                    }
                }
                if (free > cand.Count) pl.Owed = 0; // nobody to take it: no refill owed
                hunters += pl.Hunt; biting += pl.Bite;
            }
            // the rest do not chase: back to the run (the fire, the walls)
            for (int k = 0; k < n; k++) if (rig.IsAlive(k) && rig.Doing[k] == SwarmRig.Mode.Chase && !Holds(k)) { rig.Doing[k] = SwarmRig.Mode.Run; rig.Ring[k] = 0f; }
            Hunters = hunters; Biting = biting; if (biting > MaxBiting) MaxBiting = biting;
        }
        // heard: a short call from the one that takes a refilled ticket (placeholder: the core's whine, high and short)
        public int Calls { get; private set; } float callT;
        void Refilled(int k)
        {
            if (settings.callVol <= 0f || Time.time - callT < 0.15f) return; callT = Time.time; Calls++;
            Sfx.Play("core_whine_rise", rig.Pos[k] + Vector3.up * 0.5f, settings.callVol, Random.Range(2.2f, 2.6f));
        }
        // gunfire: a shot while some are in reach of him speeds up the refills (each wait cut to gunRefillX of what is left)
        GE.Survival.Loop.GunPlay.LoopGun gun; int shotsSeen = -1; bool shotsListed; public int GunCuts { get; private set; }
        void Gun(float now)
        {
            bool listed = GE.Survival.Signals.Signals.On; if (listed != shotsListed) { shotsListed = listed; shotsSeen = -1; } // SIGNALS-1: the shots come from the signals list
            if (!listed && !gun) { if (Time.frameCount % 60 == 0) gun = FindAnyObjectByType<GE.Survival.Loop.GunPlay.LoopGun>(); if (!gun) return; }
            int shots = listed ? GE.Survival.Signals.Signals.Made(GE.Survival.Signals.SignalKind.Shot) : gun.Shots;
            if (shotsSeen < 0) { shotsSeen = shots; return; }
            if (shots == shotsSeen) return; shotsSeen = shots;
            bool anyIn = false; for (int k = 0; k < rig.Count && !anyIn; k++) if (rig.IsAlive(k) && now < chaseTo[k]) anyIn = true;
            if (!anyIn) return;
            foreach (var pl in pools) for (int i = 0; i < pl.Refill.Count; i++) { pl.Refill[i] = now + (pl.Refill[i] - now) * settings.gunRefillX; GunCuts++; }
        }
        // ---- SWARM-5 roles: the ones without a hunt ticket raid the fire, gnaw walls or guard the site, by weights ----
        readonly byte[] role = new byte[SwarmRig.Max]; readonly int[] roleGen = new int[SwarmRig.Max]; readonly float[] wallT = new float[SwarmRig.Max], guardDeg = new float[SwarmRig.Max];
        readonly IBreakCell[] wallOf = new IBreakCell[SwarmRig.Max];
        public int RoleOf(int k)
        {
            if (roleGen[k] != rig.Gen[k])
            {
                roleGen[k] = rig.Gen[k]; var S = settings; float sum = Mathf.Max(1e-4f, S.fireW + S.wallW + S.guardW), r = Random.value * sum;
                role[k] = (byte)(r < S.fireW ? 0 : r < S.fireW + S.wallW ? 1 : 2); wallOf[k] = null; wallT[k] = 0f; guardDeg[k] = Random.value * 360f;
            }
            return role[k];
        }
        public int[] RoleCount { get; } = new int[3]; // read-out (gates): the free ones by role now
        void Roles(float now, float dt)
        {
            var S = settings; var site = rig.Target; RoleCount[0] = RoleCount[1] = RoleCount[2] = 0; var all = BreakCells.All;
            for (int k = 0; k < rig.Count; k++)
            {
                if (!rig.IsAlive(k) || rig.Leaving[k]) continue; int r = RoleOf(k); if (rig.Mover != null) r = 1; /* ROLLER-1: raiders go for walls and him only */ else if (r == 1 && rig.Climber(k)) r = 0; /* SWARM-CLIMB-1: a climber does not gnaw */ rig.HasRunTo[k] = 0; // one that leaves: SwarmLeave says where
                if (rig.Doing[k] != SwarmRig.Mode.Run || Holds(k)) continue;
                if (r == 1)
                {
                    if (now >= wallT[k] || wallOf[k] == null || !wallOf[k].Blocking)
                    {   // the nearest standing wall within reach of the site
                        wallT[k] = now + 1f + Random.value * 0.5f; wallOf[k] = null; float bd = float.MaxValue, s2 = S.wallSeekM * S.wallSeekM;
                        for (int i = 0; i < all.Count; i++)
                        {
                            var w = all[i]; if (w == null || !w.Blocking) continue; var c = w.Bounds.center; var ds = c - site; ds.y = 0f; if (ds.sqrMagnitude > s2) continue;
                            var dd = c - rig.Pos[k]; dd.y = 0f; float d2 = dd.sqrMagnitude; if (d2 < bd) { bd = d2; wallOf[k] = w; }
                        }
                    }
                    if (wallOf[k] != null) { rig.RunTo[k] = wallOf[k].Bounds.ClosestPoint(rig.Pos[k] + Vector3.up * 0.5f); rig.HasRunTo[k] = 1; RoleCount[1]++; continue; }
                    if (rig.Mover != null) { var near = NearestPlayer(rig.Pos[k]); if (near != null && rig.FromRaid[k]) { rig.RunTo[k] = near.Value; rig.HasRunTo[k] = 1; } continue; } // ROLLER-1: no wall: him
                    r = 0; // no wall: it raids the fire
                }
                if (r == 2) { guardDeg[k] += S.guardDegS * dt; rig.RunTo[k] = site + Quaternion.Euler(0f, guardDeg[k], 0f) * Vector3.forward * S.guardM; rig.HasRunTo[k] = 1; RoleCount[2]++; continue; }
                RoleCount[0]++;
            }
        }
        // seen: hunters and biters read apart from the raiders (the rig draws it); the bite wind-up
        readonly int[] ringN = new int[8];
        void Looks(float now)
        {
            // the keep-out: centre distance the non-biters keep (the slider is to the shell's edge); the ring widens so its hunters fit
            // side by side without overlapping (n x keep-apart round it)
            rig.KeepOutC = settings.keepOutM > 0f ? settings.keepOutM + rig.BodyM.x * 0.5f : 0f;
            // the camera's wedge (Lead 12-19: from his view they stood over the camera): behind him, out to past the camera
            var cam = rig.Host != null && rig.Host.Camera ? rig.Host.Camera.transform : (Camera.main ? Camera.main.transform : null);
            if (cam && rig.Host.Player && rig.KeepOutC > 0f)
            {
                var cb2 = cam.position - rig.Host.Player.transform.position; cb2.y = 0f; float cd = cb2.magnitude;
                if (cd > 0.3f) { rig.CamBack = cb2 / cd; rig.CamKeepC = cd + rig.BodyM.x * 0.5f + 0.4f; } else rig.CamKeepC = 0f;
            }
            else rig.CamKeepC = 0f;
            System.Array.Clear(ringN, 0, ringN.Length);
            for (int k = 0; k < rig.Count; k++) if (rig.IsAlive(k) && Holds(k) && biteOf[k] < 0 && huntOf[k] < ringN.Length) ringN[huntOf[k]]++;
            for (int k = 0; k < rig.Count; k++)
            {
                if (!rig.IsAlive(k)) { rig.Look[k] = 0; rig.Wind[k] = 0f; continue; }
                bool h = Holds(k); rig.Look[k] = (byte)(!h ? 0 : biteOf[k] >= 0 ? 2 : now < rig.BackUntil[k] ? 3 : 1);
                if (h && biteOf[k] < 0 && rig.Ring[k] > 0f && huntOf[k] < ringN.Length) rig.Ring[k] = Mathf.Max(settings.pressMOf(rig), ringN[huntOf[k]] * rig.ApartM / (2f * Mathf.PI));
                rig.Wind[k] = h && biteOf[k] >= 0 && biteT0[k] > 0f && !landed[k] ? Mathf.Clamp01((now - biteT0[k]) / Mathf.Max(0.05f, settings.biteWindS)) : 0f;
            }
        }
        bool Clear(Vector3 a, Vector3 b)
        {
            var d = b - a; float len = d.magnitude; if (len < 0.01f) return true;
            int h = Physics.RaycastNonAlloc(a, d / len, rh, len, ~0, QueryTriggerInteraction.Ignore);
            var pl = rig.Host.Player.transform;
            for (int i = 0; i < h; i++) { var t = rh[i].collider.transform; if (t.IsChildOf(transform) || t.IsChildOf(pl)) continue; if (rh[i].collider.attachedRigidbody && !rh[i].collider.attachedRigidbody.isKinematic) continue; return false; }
            return true;
        }

        // ---- melee (SWARM-5): only a bite-ticket holder bites. It goes in, winds up (seen: it rears and the eye flares), the bite lands
        // if he is still in reach; the ticket comes back a short rest later. One in front of his camera gets a ticket first ----
        void Melee(Vector3 me0, float now)
        {
            var S = settings; float r2 = S.meleeM * S.meleeM; bool blocked = (cb && cb.Dying) || now - wokeT < S.wokeGraceS;
            for (int pi = 0; pi < pools.Count; pi++)
            {
                var pl = pools[pi]; var me = pl.T.position; int tickets = Mathf.Max(0, S.biteTickets);
                var cam = pi == 0 && rig.Host.Camera ? rig.Host.Camera.transform.forward : pl.T.forward; cam.y = 0f; cam = cam.sqrMagnitude > 1e-4f ? cam.normalized : Vector3.forward;
                float frontCos = Mathf.Cos(S.frontDeg * Mathf.Deg2Rad);
                for (int k = 0; k < rig.Count; k++)
                {
                    if (!Holds(k) || huntOf[k] != pi || !rig.IsAlive(k)) continue;
                    if (rig.Downed(k)) { if (biteOf[k] >= 0) DropBite(k); continue; } /* PULSE-1: stunned by the blast: no bite */
                    var d = me - rig.Pos[k]; d.y = 0f; float dd = d.sqrMagnitude; bool inReach = dd <= r2 && Mathf.Abs(me.y - rig.Pos[k].y) < 1.5f;
                    if (biteOf[k] >= 0)
                    {
                        if (blocked) { DropBite(k); continue; }
                        if (biteT0[k] < 0f) // going in
                        {
                            if (inReach) { biteT0[k] = now; Wind(k); }
                            else if (now - waitFrom[k] > S.biteReachS) DropBite(k); // never got to him: give it back
                            continue;
                        }
                        float t = now - biteT0[k];
                        if (!landed[k] && t >= S.biteWindS)
                        {
                            landed[k] = true; rig.LungeT[k] = now;
                            if (dd <= r2 * 1.6f && Mathf.Abs(me.y - rig.Pos[k].y) < 1.5f) { if (SolidBetween != null && SolidBetween(rig.Pos[k], me)) BitesBlocked++; else { LastBiter = k; Bite(pi, me, now, S.biteHurt); } }
                        }
                        if (landed[k] && t >= S.biteWindS + S.biteRestS2) DropBite(k);
                        continue;
                    }
                    // waiting for a ticket: on the ring, rested
                    bool ready = !blocked && now - biteT[k] >= S.biteEveryS && dd <= (S.pressMOf(rig) + 1.5f) * (S.pressMOf(rig) + 1.5f);
                    if (!ready) { waitFrom[k] = -1f; continue; }
                    if (waitFrom[k] < 0f) waitFrom[k] = now;
                }
                // hand out the free bite tickets: the longest waiting first, one in front of his camera at once, one behind after behindWaitS
                int held = 0; for (int k = 0; k < rig.Count; k++) if (Holds(k) && huntOf[k] == pi && biteOf[k] >= 0) held++;
                int free = tickets - held; if (free <= 0) continue;
                cand.Clear();
                for (int k = 0; k < rig.Count; k++)
                {
                    if (!Holds(k) || huntOf[k] != pi || biteOf[k] >= 0 || waitFrom[k] < 0f) continue;
                    var b = rig.Pos[k] - me; b.y = 0f; bool front = b.sqrMagnitude < 1e-4f || Vector3.Dot(b.normalized, cam) >= frontCos;
                    if (front || now - waitFrom[k] >= S.behindWaitS) cand.Add(k);
                }
                if (cand.Count > free) cand.Sort((a, b) => waitFrom[a].CompareTo(waitFrom[b]));
                for (int i = 0; i < cand.Count && i < free; i++) { int k = cand[i]; biteOf[k] = pi; biteT0[k] = -1f; landed[k] = false; waitFrom[k] = now; rig.Ring[k] = 0f; }
            }
            int bn = 0; for (int k = 0; k < rig.Count; k++) if (Holds(k) && biteOf[k] >= 0) bn++; Biting = bn; if (bn > MaxBiting) MaxBiting = bn;
        }
        public int WindUps { get; private set; } // read-out (gates)
        void Wind(int k) { WindUps++; }
        GE.Survival.Loop.GunPlay.LoopGun gunJ;
        /// <summary>ROLLER-1: agent k's leap meets this player. False: steel or a wall lies between, it does no harm</summary>
        public bool LeapHits(int k, int player, Vector3 him, float harm)
        {
            if (rig.IsAlive(k) && SolidBetween != null && SolidBetween(rig.Pos[k], him)) { BitesBlocked++; return false; }
            LastBiter = k; Bite(player, him, Time.time, harm); return true;
        }
        /// <summary>ROLLER-1: a wall for one without a ticket: its own, standing, within reach; null = none</summary>
        public IBreakCell OwnWall(int k, float reach, out Vector3 at)
        {
            at = default; var w = roleGen[k] == rig.Gen[k] && rig.Doing[k] == SwarmRig.Mode.Run && !rig.Leaving[k] && !Holds(k) ? wallOf[k] : null; if (w == null || !w.Blocking) return null;
            at = w.Bounds.ClosestPoint(rig.Pos[k] + Vector3.up * 0.5f); var d = at - rig.Pos[k]; d.y = 0f; return d.magnitude < reach ? w : null;
        }
        /// <summary>ROLLER-1: spikes on a built piece, by the same harm rule as the gnawing; what rests on a broken one falls with it. True: it broke</summary>
        public bool Eaten(IBreakCell w, Vector3 at, float harm) { w.Damage(GE.Survival.Items.Harm.Take(harm, w, GE.Survival.Items.Harm.Crush)); Gnaws++; if (w.Blocking) return false; BreakAbove(w, at); return true; }
        // player: whom it meets. The harm itself goes to the one cold body there is today (the host's)
        void Bite(int player, Vector3 me, float now, float harm)
        {
            if (!GE.Survival.Core.Dodge.Lands(player, me, "bite")) return; // his roll's safe window; nobody says Rolled in this world while roller.on is off
            var S = settings; Bites++;
            Sfx.Play("bite", me + Vector3.up, 0.9f); // FIRST-RAID-1b: Sound's bite (was a stone_clack stand-in)
            hurtFlashT = now;
            // FIRST-RAID-1: a bite jolts his view (the gun's own jolt, the strength of a near blast's)
            if (!gunJ) gunJ = FindAnyObjectByType<GE.Survival.Loop.GunPlay.LoopGun>(); if (gunJ) gunJ.Jolt(0.55f);
            if (cb && !cb.Dying && !cb.Hold && now - wokeT >= S.wokeGraceS)
            {
                if (cb.Cold.healthOn) { cb.Health = Mathf.Max(0f, cb.Health - harm); if (cb.Health <= 0f) cb.Kill("the machines tore you down"); }
                else { cb.Warmth = Mathf.Max(0f, cb.Warmth - harm); if (cb.Warmth <= 0f) cb.Kill("the machines tore you down"); }
            }
        }
        // seen: a short dark flash on a bite (no red: the hurt read is dark)
        static Texture2D dark;
        void OnGUI()
        {
            float a = Mathf.Clamp01(1f - (Time.time - hurtFlashT) / 0.25f) * 0.45f; if (a <= 0.01f) return;
            if (!dark) { dark = new Texture2D(1, 1); dark.SetPixel(0, 0, new Color(0.02f, 0.015f, 0.02f, 1f)); dark.Apply(); }
            var old = GUI.color; GUI.color = new Color(1f, 1f, 1f, a); GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), dark); GUI.color = old;
        }

        // ---- the fire: biters drag burning wood off it ----
        float fireScanT;
        readonly List<WoodPiece> burning = new List<WoodPiece>();
        void Fire(float now, float dt)
        {
            var S = settings; if (!fire || !fire.Ready || fire.W == null) return;
            if (now - fireScanT > 0.25f)
            {
                fireScanT = now; burning.Clear();
                foreach (var p in fire.W.Pieces) if (p != null && p.AnyBurning && !p.Held && !p.Carried && !p.Fixed && !taken.Contains(p)) burning.Add(p);
                if (taken.Count < S.dragsMax && burning.Count > 0)
                    for (int k = 0; k < rig.Count; k++)
                    {
                        if (!rig.IsAlive(k) || rig.Leaving[k] || RoleOf(k) != 0 || rig.Doing[k] != SwarmRig.Mode.Run || now < restT[k] || rig.Downed(k)) continue;
                        WoodPiece best = null; float bd = S.fireNoticeM * S.fireNoticeM;
                        foreach (var p in burning) { float d = (End(p, rig.Pos[k]) - rig.Pos[k]).sqrMagnitude; if (d < bd) { bd = d; best = p; } }
                        if (best == null) continue;
                        rig.Doing[k] = SwarmRig.Mode.Go; dragging[k] = best; taken.Add(best); burning.Remove(best);
                        if (taken.Count >= S.dragsMax || burning.Count == 0) break;
                    }
            }
            for (int k = 0; k < rig.Count; k++)
            {
                var p = dragging[k]; if (p == null) continue;
                if (!rig.IsAlive(k) || p.Held || p.Carried || p.AllAsh) { Let(k); continue; }
                var m = rig.Doing[k];
                if (m == SwarmRig.Mode.Go)
                {
                    var end = End(p, rig.Pos[k]); rig.Goal[k] = end;
                    var d = end - rig.Pos[k]; d.y = 0f;
                    if (d.sqrMagnitude < 0.7f * 0.7f * rig.SizeK * rig.SizeK) // SWARM-5: the bigger body's mouth is further from its middle
                    {
                        var away = p.Mid - FireAt(p.Mid); away.y = 0f; if (away.sqrMagnitude < 0.01f) away = -(p.Mid - rig.Pos[k]); away.y = 0f;
                        rig.Doing[k] = SwarmRig.Mode.Drag; rig.Goal[k] = rig.Pos[k] + away.normalized * S.dragM; dragT[k] = now; Drags++; rig.LungeT[k] = now;
                        Sfx.Play("stone_clack", end, 0.7f, 0.8f); // placeholder grab
                    }
                }
                else if (m == SwarmRig.Mode.Drag)
                {
                    // the piece hangs from its jaws, trailing behind it (it backs away facing the fire)
                    var fwd = Quaternion.Euler(0f, rig.Yaw(k), 0f) * Vector3.forward;
                    var mouth = rig.Pos[k] + fwd * 0.45f * rig.SizeK; var mid = mouth + fwd * (p.Len * 0.5f);
                    fire.PlaceAt(p, mid, fwd, false);
                    var d = rig.Goal[k] - rig.Pos[k]; d.y = 0f;
                    if (d.sqrMagnitude < 0.4f * 0.4f || now - dragT[k] > 6f) { fire.PlaceAt(p, mid, fwd, true); Let(k); }
                }
            }
        }
        Vector3 End(WoodPiece p, Vector3 from) => (p.A - from).sqrMagnitude < (p.B - from).sqrMagnitude ? p.A : p.B;
        Vector3 FireAt(Vector3 near)
        {
            Vector3 best = near; float bd = float.MaxValue;
            foreach (var g in fire.W.Groups) { if (g.Kw <= 0f) continue; float d = (g.At - near).sqrMagnitude; if (d < bd) { bd = d; best = g.At; } }
            return best;
        }
        void Let(int k)
        {
            var p = dragging[k]; dragging[k] = null; if (p != null) taken.Remove(p);
            restT[k] = Time.time + settings.biteRestS; if (rig.IsAlive(k) && (rig.Doing[k] == SwarmRig.Mode.Go || rig.Doing[k] == SwarmRig.Mode.Drag)) rig.Doing[k] = SwarmRig.Mode.Run;
        }

        // ---- walls: gnaw the cell the flow leads into ----
        public int GnawingNow { get; private set; } // SWARM-CLIMB-1 read-out (the panel)
        void Gnaw(float dt)
        {
            GnawingNow = 0; if (BreakCellsEmpty()) return;
            for (int k = 0; k < rig.Count; k++)
            {
                if (!rig.IsAlive(k) || rig.Doing[k] == SwarmRig.Mode.Drag || rig.Downed(k)) continue; /* PULSE-1: stunned by the blast: no gnaw */
                var w = rig.WallAhead(k, out var at);
                if (w == null && wallOf[k] != null && roleGen[k] == rig.Gen[k] && role[k] == 1 && wallOf[k].Blocking && rig.Doing[k] == SwarmRig.Mode.Run && !Holds(k))
                {   // SWARM-5: a gnawer at its own wall
                    var c = wallOf[k].Bounds.ClosestPoint(rig.Pos[k] + Vector3.up * 0.5f); var d = c - rig.Pos[k]; d.y = 0f;
                    if (d.magnitude < 1.4f * rig.SizeK) { w = wallOf[k]; at = c; }
                }
                if (w == null) continue;
                w.Damage(GE.Survival.Items.Harm.Take(settings.gnawDps * dt, w, GE.Survival.Items.Harm.Crush)); Gnaws++; GnawingNow++; // HARM-2: gnawing crushes; off, as it came
                if (!w.Blocking) BreakAbove(w, at);
                if (Random.value < dt * 2f) rig.Debris(at, 1, Vector3.zero, 1.2f);
                if (Time.time - gnawSndT > 0.45f) { gnawSndT = Time.time; Sfx.Play("wall_smash_wood", at, 0.25f, Random.Range(1.6f, 2f)); } // placeholder gnaw
            }
        }
        // a gnawed piece broke: the pieces resting on it break with it (Lead 12-19: no piece left hanging over the gap; Grid has no support rule)
        readonly List<IBreakCell> under = new List<IBreakCell>();
        public int CascadeBreaks { get; private set; } // read-out (gates)
        void BreakAbove(IBreakCell w, Vector3 at)
        {
            under.Clear(); under.Add(w); var all = GE.Survival.Core.BreakCells.All;
            for (int i = 0; i < under.Count && i < 32; i++)
            {
                var ub = under[i].Bounds;
                for (int j = 0; j < all.Count; j++)
                {
                    var c = all[j]; if (c == null || !c.Blocking || under.Contains(c)) continue; var b = c.Bounds;
                    bool overXZ = b.min.x < ub.max.x - 0.05f && b.max.x > ub.min.x + 0.05f && b.min.z < ub.max.z - 0.05f && b.max.z > ub.min.z + 0.05f;
                    if (!overXZ || b.min.y < ub.max.y - 0.15f || b.min.y > ub.max.y + 0.15f) continue; // rests on it
                    c.Damage(GE.Survival.Items.Harm.Take(1e6f, c, GE.Survival.Items.Harm.Crush)); under.Add(c); CascadeBreaks++; // HARM-2: the cascade crushes
                    rig.Debris(b.center, 4, Vector3.zero, 1.6f);
                }
            }
            if (under.Count > 1) { Sfx.Play("wall_smash_wood", at + Vector3.up * 1f, 0.8f, Random.Range(0.85f, 1f)); GE.Survival.Core.BreakCells.Changed(); }
        }
        static bool BreakCellsEmpty() => GE.Survival.Core.BreakCells.All.Count == 0;

        // ---- scrap: a kill sometimes leaves one; walking over it takes it ----
        void OnDied(int k, Vector3 at)
        {
            if (tGen[k] == rig.Gen[k] && huntOf[k] >= 0) Drop(k, true);
            chaseTo[k] = 0f; nearOf[k] = -1; // the slot's next body starts out of reach // SWARM-5: a dead holder's hunt ticket comes back after refillS
            if (dragging[k] != null) { var p = dragging[k]; if (fire) fire.PlaceAt(p, p.Mid, p.B - p.A, true); Let(k); }
            if (GroundDrops.On) { GroundDrops.From(settings.dropSource, at, rig.Host); return; } // LOOT-1: the parts, in the scrap's place
            if (Random.value >= settings.scrapChance || scraps.Count >= settings.scrapsMax) return;
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube); go.name = "scrap (swarm)"; Destroy(go.GetComponent<Collider>());
            if (!scrapMat) { scrapMat = new Material(Shader.Find("Universal Render Pipeline/Lit")); scrapMat.SetColor("_BaseColor", new Color(0.30f, 0.29f, 0.27f)); scrapMat.SetFloat("_Metallic", 0.6f); scrapMat.SetFloat("_Smoothness", 0.45f); }
            go.GetComponent<MeshRenderer>().sharedMaterial = scrapMat;
            go.transform.SetParent(transform, false); go.transform.position = at + Vector3.up * 0.05f; go.transform.rotation = Quaternion.Euler(Random.Range(-20f, 20f), Random.value * 360f, Random.Range(-20f, 20f));
            go.transform.localScale = new Vector3(0.22f, 0.05f, 0.14f); scraps.Add(go); ScrapsDropped++;
        }
        public const string MachineScrap = "machine_scrap"; // never "scrap": that is the frozen soldiers' cloth (ItemTable, Camp/FrozenDead), which the bench makes clothes of
        void Scraps(Vector3 me)
        {
            float r2 = settings.scrapTakeM * settings.scrapTakeM;
            for (int i = scraps.Count - 1; i >= 0; i--)
            {
                var s = scraps[i]; if (!s) { scraps.RemoveAt(i); continue; }
                var d = s.transform.position - me; d.y = 0f; if (d.sqrMagnitude > r2) continue;
                if (!inv || inv.Inv == null || inv.Inv.Add(MachineScrap, MachineScrap) < 0) { if (fire) fire.Say("no room in the pack for the machine scrap", 1f); continue; }
                Sfx.Play("stone_clack", s.transform.position, 0.6f, 1.4f); if (fire) fire.Say("machine scrap", 1.5f);
                Destroy(s); scraps.RemoveAt(i); ScrapsTaken++;
            }
        }

        // ---- tracks: their feet stamp the snow, a few per frame ----
        void Tracks()
        {
            if (!snow) return; int n = rig.Count; if (n == 0) return; var S = settings; int done = 0, looked = 0;
            while (done < S.stampsPerFrame && looked < n)
            {
                int k = stampNext = (stampNext + 1) % n; looked++; if (!rig.IsAlive(k)) continue;
                var p = rig.Pos[k]; var d = p - lastStep[k]; d.y = 0f; if (d.sqrMagnitude < S.stampEveryM * S.stampEveryM) continue;
                lastStep[k] = p; snow.Footprint(p); done++; Footprints++;
            }
        }

        // ---- heard: one bed loop, louder with more near ----
        readonly List<int> nearL = new List<int>();
        public float BedLoud { get; private set; } public Vector3 BedAt { get; private set; } // read-outs (gates): the near bed's loudness and where it sounds
        void Bed(Vector3 me)
        {
            if (!bed) bed = Sfx.Loop("swarm_legs_loop", "swarm bed"); // hail on hard ground (Sound 12-19: better than the insect bed, no short repeat)
            if (!bedUnder) bedUnder = Sfx.Loop("swarm_bed_loop", "swarm bed under"); // the insect bed 02, layered quietly under it
            var S = settings; float r2 = S.bedNearM * S.bedNearM; int c = 0; Vector3 mid = Vector3.zero;
            for (int k = 0; k < rig.Count; k++) { if (!rig.IsAlive(k)) continue; var p = rig.Pos[k]; if ((p - me).sqrMagnitude > r2) continue; c++; mid += p; }
            if (c > 0) mid /= c; else mid = me;
            float v = S.bedVol * Mathf.Clamp01(c / Mathf.Max(1f, S.bedFullAt)); Sfx.SetLoop(bed, v, mid); Sfx.SetLoop(bedUnder, v * S.bedUnderX, mid);
            BedLoud = v; BedAt = mid;
            Far(me);
        }
        readonly AudioSource[] far = new AudioSource[4]; readonly Vector3[] farSum = new Vector3[4]; readonly int[] farN = new int[4]; readonly float[] farNear = new float[4];
        public float[] FarLoud { get; } = new float[4]; // read-outs (gates): each quarter's loudness now
        void Far(Vector3 me)
        {
            var S = settings; float n2 = S.bedNearM * S.bedNearM, f2 = S.farM * S.farM;
            for (int q = 0; q < 4; q++) { farSum[q] = Vector3.zero; farN[q] = 0; farNear[q] = S.farM; }
            if (S.farVol > 0f)
                for (int k = 0; k < rig.Count; k++)
                {
                    if (!rig.IsAlive(k)) continue; var d = rig.Pos[k] - me; d.y = 0f; float d2 = d.sqrMagnitude; if (d2 <= n2 || d2 > f2) continue;
                    float dd = Mathf.Sqrt(d2); var u = d / dd; int q = Mathf.Abs(u.x) > Mathf.Abs(u.z) ? (u.x > 0f ? 1 : 3) : (u.z > 0f ? 0 : 2);
                    farSum[q] += u; farN[q]++; farNear[q] = Mathf.Min(farNear[q], dd);
                }
            for (int q = 0; q < 4; q++)
            {
                if (!far[q]) { far[q] = Sfx.Loop("swarm_legs_loop", "swarm far " + q); if (far[q]) { var lp = far[q].GetComponent<AudioLowPassFilter>(); if (!lp) lp = far[q].gameObject.AddComponent<AudioLowPassFilter>(); /* the loops are kept by name: a second swarm in the scene gets the first one's, filter and all */ lp.cutoffFrequency = S.farLowHz; } }
                if (!far[q]) continue;
                float near = 1f - 0.6f * Mathf.InverseLerp(S.bedNearM, S.farM, farNear[q]); // nearer = louder
                float v = farN[q] == 0 ? 0f : S.farVol * Mathf.Clamp01(farN[q] / Mathf.Max(1f, S.farFullAt)) * near; FarLoud[q] = v;
                var dir = farN[q] > 0 ? farSum[q].normalized : Vector3.forward; Sfx.SetLoop(far[q], v, me + dir * 6f + Vector3.up * 0.5f); // 6 m out on its bearing: the pan carries the bearing
            }
        }
        public int ScrapsLying => scraps.Count;
    }
}
