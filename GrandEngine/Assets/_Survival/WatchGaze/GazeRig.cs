using GE.Survival.CrashWatch;
using GE.Survival.One;
using GE.Survival.WatchBeam;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace GE.Survival.WatchGaze
{
    public enum GazeState { Wandering, Turning, Holding, Locked, Lost, Searching, Blind, Returning }
    public enum GazeSees { Not, Poorly, Well }

    // WATCH-GAZE step 1 (Lead 12-24; Systems' SYS-WATCH-1 v6): the Watcher's mind. Its slow search is called to a place (Call), turns
    // there, holds, and then he is FOUND: wanted 60. In the open it locks: the wide white light narrows to the 6 m pool on his feet and
    // follows him. Out of the pool or behind something solid it loses him, waits on the spot, then searches wide round it. He is free
    // only when wanted has run down to 0: it rises while he is seen well and falls while he is not. A flash (Blind) breaks the lock.
    // The light itself is Coder 2's (WatchBeamRig.Set); the wide search ribbon is the crash world's own, untouched.
    // It makes no machines: it says Found / Locked / LostHim / Freed / Blinded and the raid's owner listens.
    [DefaultExecutionOrder(6900)] // before CrashWatchRig (7000) aims its ribbon and WatchBeamRig (7100) draws
    public sealed class GazeRig : MonoBehaviour
    {
        public const string FieldScene = "Survival_SiegePlay";
        public static bool ForceOn; // a probe's switch (the asset stays off)
        public static GazeRig I { get; private set; }
        static bool hooked;
        public static bool SwitchedOn { get { var s = Resources.Load<WatchGazeSettings>("WatchGaze/WatchGazeSettings"); return ForceOn || (s && s.on) || System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-watchGaze") >= 0; } }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { hooked = false; I = null; MakeHost = null; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)] static void LightOn() { if (SwitchedOn) WatchBeamRig.ForceOn = true; } // the gaze needs the light
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Install() { if (!hooked) { hooked = true; SceneManager.sceneLoaded += Loaded; } Attach(); }
        static void Loaded(Scene s, LoadSceneMode m) => Attach();
        static void Attach()
        {
            if (!SwitchedOn || I) return; var s = Resources.Load<WatchGazeSettings>("WatchGaze/WatchGazeSettings"); if (!s) s = ScriptableObject.CreateInstance<WatchGazeSettings>();
            var go = new GameObject("Watcher gaze (WATCH-GAZE)"); I = go.AddComponent<GazeRig>(); I.Calls = go.AddComponent<GazeCalls>(); I.Calls.Gaze = I; I.S = Instantiate(s); I.S.name = "WatchGazeSettings (Play copy)";
            Debug.Log("WATCHGAZE: the switch is ON");
        }

        public WatchGazeSettings S;
        public GazeCalls Calls { get; private set; } // step 2: a core's beat calls it
        public IGazeHost Host { get; private set; }
        public static System.Func<OneRig, IGazeHost> MakeHost; // SEARCHER-1: another eye in the Watcher's place (watch.searcher); null, as before, or it answers null = the hosts below
        public bool Ready => Host != null && Host.Ready;

        // ---- read-outs ----
        public GazeState State { get; private set; } = GazeState.Wandering;
        public float Wanted { get; private set; }
        public bool Found { get; private set; }       // from the settle until wanted is 0
        public bool Free => !Found;
        public GazeSees Sees { get; private set; }
        public bool LineFree { get; private set; }    // nothing solid between the eye and his head or hips (the last check)
        public bool InLight { get; private set; }
        public Vector3 LandAt { get; private set; }   // where the light lands
        public float WidthM { get; private set; }
        public float Narrow { get; private set; }     // 0 the wide search light .. 1 the pool
        public Vector3 LostAt { get; private set; }
        public int Locks { get; private set; }
        public float StateS => Time.time - stateT;
        // ---- what it says ----
        public event System.Action<Vector3> OnFound;  // the gaze has settled: where it looks
        public event System.Action OnLocked, OnLostHim, OnFreed, OnBlinded;
        // another eye may name the next place to search (true = the search begins now); null, or it answers null = the widening turn below (watch.searcher_last_seen)
        public System.Func<bool, Vector3?> SearchNext;
        // seen only poorly where he stands (a blizzard, trees): the scene tells; null = never (step 3)
        public System.Func<Vector3, bool> Poorly;

        Vector3 dir; float stateT, openT, blindUntil = -99f, restUntil = -99f, sightT = -9f, lockT; Vector3 target, lockFrom, searchTo, drift; int searchN; bool released = true, fromBlind; float pale = 1f; float turnT = -1f; public string LostBy { get; private set; } = "";
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        float landedFor = -1f; float callT = -999f; // when the last call was taken: "found" comes S.foundAfterS after it at the soonest
        void Go(GazeState s) { if (s != GazeState.Lost) fromBlind = false; Debug.Log($"WATCHGAZE {State} -> {s} at {Time.time:0.00} s, frame {Time.frameCount} (wanted {Wanted:0}; it lands {Vector3.Distance(LandAt, target):0} m from the called place)"); State = s; stateT = Time.time; }
        float SearchW => Host.DrawsWide && Host.WideWidthM > 0f ? Host.WideWidthM : S.searchWidthM;
        Vector3 OnGround(Vector3 p) { p.y = Host.Surface(p.x, p.z); return p; }

        // ---- the calls ----
        // a beat (or the test key) calls it to a place. Only while he is free and it is not already coming
        public bool Call(Vector3 at)
        {
            if (!Ready || Found || State == GazeState.Turning || State == GazeState.Holding || State == GazeState.Blind) return false; if (Host is IGazeMover mv && !mv.Takes) return false;
            if (State == GazeState.Wandering) LandAt = Host.WanderAt;
            target = OnGround(at); callT = Time.time; Go(GazeState.Turning); return true;
        }
        // the fire went out before the gaze had settled: it turns back
        public bool CallOff() { if (State != GazeState.Turning && State != GazeState.Holding) return false; Go(GazeState.Returning); return true; }
        // a flash: blind, the lock broken. free: the core's own last blast (no rest before or after). False: it is resting
        public bool Blind(bool free = false)
        {
            if (!Ready || State == GazeState.Wandering || State == GazeState.Returning) return false; if (!free && Time.time < restUntil) return false;
            // a flash while it turns or holds stops the call: he is not found, and a new beat must call it again from zero (SYS-WATCH-1)
            blindUntil = Time.time + S.blindS; if (!free) restUntil = Time.time + S.blindS + S.blindRestS; LostAt = LandAt; var d = Flat(LandAt - Host.Him.position); drift = d.sqrMagnitude > 0.01f ? d.normalized : Vector3.forward;
            Go(GazeState.Blind); OnBlinded?.Invoke(); return true;
        }
        // he died, or a test: free at once
        public void LetGo() { if (!Found && State == GazeState.Wandering) return; Wanted = 0f; if (Found) { Found = false; OnFreed?.Invoke(); } Go(GazeState.Returning); }
        public void AddWanted(float n) { if (Found) Wanted = Mathf.Clamp(Wanted + n, 0f, 100f); }

        // nothing solid between the eye and his head or his hips
        static readonly RaycastHit[] hits = new RaycastHit[16];
        // crouching helps him hide (director 12-24): the two test points come down. CrouchForce: -1 = the body says, 0 / 1 = a gate forces it
        public static int CrouchForce = -1; GE.Survival.AnimMix.MixBody mixBody; Transform mixOf;
        public bool IsCrouched { get { if (CrouchForce >= 0) return CrouchForce == 1; var him = Host != null ? Host.Him : null; if (!him) return false; if (mixOf != him) { mixOf = him; mixBody = him.GetComponentInChildren<GE.Survival.AnimMix.MixBody>(); } return mixBody && mixBody.Crouched; } }
        bool L0(Vector3 feet, float h, Transform him) { int n = Physics.RaycastNonAlloc(feet + Vector3.up * 0.1f, Vector3.up, hits, h - 0.1f, ~0, QueryTriggerInteraction.Ignore); for (int i = 0; i < n; i++) if (hits[i].collider is MeshCollider && !hits[i].collider.transform.IsChildOf(him)) return false; return true; }
        public bool SightFree(Vector3 feet)
        {
            var eye = Host.Eye; Transform him = Host.Him; bool low = IsCrouched, near = Host is IGazeMover; // a near eye: the line ends at it, what lies behind it hides nobody
            foreach (float h in low ? new[] { S.crouchHeadM, S.crouchBodyM } : new[] { 1.6f, 0.9f })
            {
                // the line starts AT him, so a rock he is pressed against or under counts (ART-ROCK-1, con 11). In the first 0.4 m only a solid
                // shape of the world (a mesh: rock, hull, ground) hides him: what he holds or wears does not
                // rock between his feet and this point (a low overhang he is pressed under): that part of him is in the rock's shadow, not in the eye's view
                if (!L0(feet, h, him)) continue;
                var p = feet + Vector3.up * h; var dir = (eye - p).normalized; int n = Physics.RaycastNonAlloc(p, dir, hits, near ? Mathf.Min(400.4f, (eye - p).magnitude - 0.5f) : 400.4f, ~0, QueryTriggerInteraction.Ignore); bool blocked = false;
                for (int i = 0; i < n && !blocked; i++) if (!hits[i].collider.transform.IsChildOf(him) && (hits[i].distance > 0.4f || hits[i].collider is MeshCollider)) blocked = true;
                // a point INSIDE a rock sees out through it (a mesh has no inner faces): a line back from 12 m out toward him finds the rock's outer face
                if (!blocked) { int m = Physics.RaycastNonAlloc(p + dir * 12f, -dir, hits, 11.95f, ~0, QueryTriggerInteraction.Ignore); for (int i = 0; i < m && !blocked; i++) if (hits[i].collider is MeshCollider && !hits[i].collider.name.StartsWith("Chunk") && !hits[i].collider.transform.IsChildOf(him)) blocked = true; }
                if (!blocked && !Host.FarBlocked(eye, p)) return true;
            }
            return false;
        }

        void Update()
        {
            if (Host == null)
            {
                var one = FindAnyObjectByType<OneRig>(); if (!one) return;
                if (MakeHost != null) Host = MakeHost(one);
                if (Host != null) { } else if (CrashWatchRig.I) Host = new CrashGazeHost(CrashWatchRig.I, one); else if (SceneManager.GetActiveScene().name == FieldScene) Host = new FieldGazeHost(one, S); else return;
            }
            if (!Host.Ready) return;
            float dt = Time.deltaTime; var feet = Host.Him.position; var eye = Host.Eye; float wide = SearchW;
            if (S.testKeys && GE.Survival.Core.OldHud.Tests && Keyboard.current != null) { var kb = Keyboard.current; if (kb.insertKey.wasPressedThisFrame) { if (Calls) Calls.Beat(feet); else Call(feet); } if (kb.deleteKey.wasPressedThisFrame) Blind(); if (kb.pageDownKey.wasPressedThisFrame) LetGo(); }
            if (Time.time - sightT >= 1f / Mathf.Max(1f, S.sightHz)) { sightT = Time.time; LineFree = State != GazeState.Wandering && SightFree(feet); }

            // the light's width: the pool when locked or waiting on the lost spot, wide otherwise
            bool small = State == GazeState.Locked || State == GazeState.Lost;
            Narrow = Mathf.MoveTowards(Narrow, small ? 1f : 0f, dt / Mathf.Max(0.05f, S.narrowS)); float e = Mathf.SmoothStep(0f, 1f, Narrow); WidthM = Mathf.Lerp(wide, S.lockedWidthM, e);
            bool poorly = Poorly != null && Poorly(feet);

            switch (State)
            {
                case GazeState.Wandering: LandAt = Host.WanderAt; break;
                case GazeState.Turning: if (Turn(eye, target, dt)) Go(GazeState.Holding); break;
                case GazeState.Holding: if (StateS >= S.settleS && Time.time - callT >= S.foundAfterS) Settle(feet, poorly); break;
                case GazeState.Locked:
                {
                    // it narrows from where the wide light stood onto him; then it follows at its own speed
                    float k = Mathf.SmoothStep(0f, 1f, (Time.time - lockT) / Mathf.Max(0.05f, S.narrowS));
                    if (k < 1f) LandAt = Vector3.Lerp(lockFrom, feet, k);
                    else if (landedFor != lockT) { landedFor = lockT; LandAt = feet; } // the narrowing ends ON him: on a long frame its last step stopped short (1.9 m once) and the rest was closed at the slow follow speed
                    else { var p = Vector3.MoveTowards(Flat(LandAt), Flat(feet), S.followMs * dt); float off = (p - Flat(feet)).magnitude; p.y = off < 1f ? Mathf.Lerp(feet.y, Host.Surface(p.x, p.z), off) : Host.Surface(p.x, p.z); LandAt = p; }
                    bool inPool = Flat(feet - LandAt).magnitude <= Mathf.Max(WidthM, S.lockedWidthM) * 0.5f;
                    if (k >= 1f && !(inPool && LineFree)) { LostBy = !inPool ? "he left the pool" : "something solid came between"; LostAt = LandAt; Go(GazeState.Lost); OnLostHim?.Invoke(); }
                    break;
                }
                case GazeState.Lost:
                    if (!fromBlind && Flat(feet - LandAt).magnitude <= S.lockedWidthM * 0.5f && LineFree && !poorly) { lockFrom = LandAt; lockT = Time.time - S.narrowS; Go(GazeState.Locked); OnLocked?.Invoke(); } // he stepped back into it
                    else if (StateS >= S.lostStayS) StartSearch();
                    break;
                case GazeState.Searching:
                {
                    var p = Vector3.MoveTowards(Flat(LandAt), Flat(searchTo), S.searchMs * dt); if ((p - Flat(searchTo)).sqrMagnitude < 0.01f) NextSearch(); LandAt = OnGround(p);
                    bool open = Flat(feet - LandAt).magnitude <= wide * 0.5f && LineFree && !poorly; openT = open ? openT + dt : 0f;
                    if (open && openT >= S.relockS) Lock(true);
                    break;
                }
                case GazeState.Blind:
                    LandAt = OnGround(LandAt + drift * S.blindDriftMs * dt);
                    if (Time.time >= blindUntil) { if (!Found) Go(GazeState.Returning); else { if (!(Host is IGazeMover)) LandAt = OnGround(LostAt); fromBlind = true; Go(GazeState.Lost); } } // then the 5 s on the lost spot, then the wide search: 10 + 5 + 3 = 18 s to a new lock
                    break;
                case GazeState.Returning: if (Turn(eye, Host.WanderAt, dt)) Go(GazeState.Wandering); break;
            }

            // how well it sees him, and wanted
            InLight = State != GazeState.Wandering && State != GazeState.Returning && State != GazeState.Blind && Flat(feet - LandAt).magnitude <= WidthM * 0.5f;
            Sees = InLight && LineFree ? (poorly ? GazeSees.Poorly : GazeSees.Well) : GazeSees.Not;
            if (Found)
            {
                Wanted = Mathf.Clamp(Wanted + (Sees == GazeSees.Well ? S.riseWell : Sees == GazeSees.Poorly ? -S.fallPoor : Host is IGazeMover fm ? -S.fallNot * fm.FallX : -S.fallNot) * dt, 0f, 100f);
                if (Wanted <= 0f) { Found = false; OnFreed?.Invoke(); Go(GazeState.Returning); }
            }

            // drawn: the wide search light is the host's own where it has one; the pool (and all of it on a bare field) is Coder 2's
            Host.Wide(State == GazeState.Wandering ? (Vector3?)null : LandAt);
            pale = Mathf.MoveTowards(pale, State == GazeState.Blind ? S.blindPale : 1f, dt * 2f); Host.Pale(pale); // blind: the wide light goes pale and drifts
            if (Host is IGazeMover lm) { lm.Light(LandAt, WidthM, small, State == GazeState.Locked); return; }
            // white only (the director 12-24). found = the lock: pool, shaft and dimming; without it the light fades and the search ribbon is alone
            if (e > 0f && WatchBeamRig.I) { WatchBeamRig.Set(eye, LandAt, WidthM, WatchBeamRig.I.S.white, e, small, State == GazeState.Locked /* dims only while on him, not on the lost spot */); released = false; }
            else if (!released) { WatchBeamRig.Release(); released = true; }
        }

        // the gaze swings toward a place at its turn speed; true: it is there
        Vector3 dir0; float ang0, turned;
        bool Turn(Vector3 eye, Vector3 to, float dt)
        {
            if (Host is IGazeMover mv) { var p = Vector3.MoveTowards(Flat(LandAt), Flat(to), mv.MoveMs * dt); LandAt = OnGround(p); return (p - Flat(to)).sqrMagnitude < 0.01f; }
            if (turnT != stateT) { turnT = stateT; dir = (LandAt - eye).normalized; dir0 = dir; ang0 = Vector3.Angle(dir, (to - eye).normalized); turned = 0f; Debug.Log($"WATCHGAZE the turn starts: {Vector3.Angle(dir, (to - eye).normalized):0.0} degrees to go at {S.turnDegS:0} a second; it lands at {LandAt}, the slow search at {Host.WanderAt}, called to {to}"); } // the way it looks is kept through the turn: the landing point on rough ground does not steer it
            // the degrees turned are counted, not measured each frame: at a high frame rate a small angle between two near lines
            // is below what Vector3.Angle can tell, and the turn crawled (the siege field at 250 frames a second: 1 degree took 9.6 s)
            var b = (to - eye).normalized; turned += S.turnDegS * dt;
            if (turned >= ang0) { LandAt = to; return true; }
            dir = Vector3.Slerp(dir0, b, turned / Mathf.Max(0.0001f, ang0)).normalized;
            // where that line meets the ground: walk it, then halve in
            float far = Vector3.Distance(eye, to) + 1500f, lo = 0f, hi = -1f;
            for (float d = 32f; d <= far; d += 32f) { var q = eye + dir * d; if (q.y <= Host.Surface(q.x, q.z)) { hi = d; break; } lo = d; }
            if (hi < 0f) hi = lo = far; else for (int i = 0; i < 7; i++) { float m = (lo + hi) * 0.5f; var q = eye + dir * m; if (q.y <= Host.Surface(q.x, q.z)) hi = m; else lo = m; }
            LandAt = eye + dir * hi; return false;
        }
        void Settle(Vector3 feet, bool poorly)
        {
            Found = true; Wanted = S.wantedFound; OnFound?.Invoke(LandAt); LineFree = SightFree(feet); sightT = Time.time;
            if (Flat(feet - LandAt).magnitude <= SearchW * 0.5f && LineFree && !poorly) Lock(false); else { LostAt = LandAt; StartSearch(); } // behind cover: straight to the wide search
        }
        void Lock(bool again) { if (again) Wanted = Mathf.Min(100f, Wanted + S.lockAdds); lockFrom = LandAt; lockT = Time.time; Locks++; Go(GazeState.Locked); OnLocked?.Invoke(); }
        void StartSearch() { searchN = 0; openT = 0f; NextSearch(); Go(GazeState.Searching); }
        // round the lost spot, never knowing where he is: a widening turn of points, out to the reach
        void NextSearch() { searchN++; var own = SearchNext?.Invoke(searchN == 1); if (own.HasValue) { searchTo = own.Value; return; } float r = S.searchReachM * Mathf.Sqrt(((searchN - 1) % 8 + 1) / 8f), a = searchN * 137.5f * Mathf.Deg2Rad; searchTo = LostAt + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * r; }

        void OnDestroy() { if (Host != null) { Host.Wide(null); Host.Pale(1f); } if (!released) WatchBeamRig.Release(); if (I == this) I = null; }
        void OnGUI()
        {
            if (!S || !S.readout || !Ready || !GE.Survival.Core.OldHud.Tests) return;
            GUI.Label(new Rect(12f, Screen.height - 54f, 700f, 22f), $"GAZE {State} | wanted {Wanted:0} | sees him {Sees} | light {WidthM:0} m{(Calls ? $" | beats {Calls.Beats}, called {Calls.Taken}" : "")}" + (S.testKeys ? "   [Insert = a core beat where he stands, Delete flash, PgDn let go]" : ""));
        }
    }
}
