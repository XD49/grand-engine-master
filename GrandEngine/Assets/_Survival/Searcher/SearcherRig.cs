using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.FireScene;
using GE.Survival.One;
using GE.Survival.Swarm;
using GE.Survival.Terrain;
using GE.Survival.WatchBeam;
using GE.Survival.WatchGaze;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using static GE.Survival.Core.SheetRows;

[assembly: GE.Survival.Core.SheetRowsFrom(typeof(GE.Survival.Searcher.SearcherRows))]

namespace GE.Survival.Searcher
{
    // SEARCHER-1 (the director 1 Jan, a TEST to play): one big flying machine searches the dead forest with a light, in the place of the far
    // eye on the summit. Behind watch.searcher, OFF: nothing is made and the gaze keeps its old eye.
    // It adds no second mind and no second raid: it is the gaze's host (GazeRig.MakeHost), so found, locked, lost, blind, wanted, the nine
    // waves and the HUD are the Watcher's own. This file only flies, decides when somebody stands in the searching light, and is shot down.
    // Co-op: the machine is world state (Id, Health, Down, NextAtS, where it is); "seen" is kept for each player; damage comes by IHit.
    public sealed class SearcherSettings
    {
        public float highM = 20f, lowM = 8f, sizeM = 12f;  // over the treetops searching / when it has found him; across (the Lead's stand-ins)
        public float speedX = 1.3f, gatherS = 6f;          // its top speed, times HIS fastest sprint (on foot he cannot outrun it); how long it takes to reach it
        public float climbMs = 2f;                         // up and down at the most
        public float turnDegS = 15f, lampDegS = 40f;       // the body turns, the lamp turns: the lamp faster, so doubling back under it does not break the light
        public float lampReach = 1.6f;                     // the lamp reaches this far to the side, times its height
        public float flashS = 10f, flashStayS = 5f;        // a flash: blind this long; then its light stays this long where it stood before it searches
        public float hideFreesX = 0f;                      // once found: how much hiding alone frees him, 0 = only the flash does, 1 = as with the Watcher
        public float lostM = 40f, lostS = 15f, lostAfterS = 0.6f, noticeM = 40f;           // watch.searcher_last_seen: it has lost him: this long along the way he was moving, then turns this wide round where it last saw him
        public float washMs = 11f;                         // the wind it blows along the ground when it is low, m/s (the fire reads it)
        public float lightM = 24f, slant = 0.65f;          // the searching light's width; how far it hangs back, a share of its height (the light is slanted by it)
        public float swayM = 8f, swayS = 9f;               // the searching light swings this far to each side, there and back in this long
        public float seenS = 1f;                           // in the light and in its sight for this long = found
        public float reachM = 90f, startM = 200f;          // it looks at places within this of the nearest player; a new one comes from this far off
        public float health = 1800f, backS = 300f;         // 4 magazines (4 x 45 rounds of 10); a new one comes after this long
        public float dropN = 1f;                           // components it drops
        public float loud = 1f, blow = 1f;                 // the sound's and the blown snow's strength
        public float snowMs = 16f, snowM = 6f, snowFullM = 22f; // the wind it makes along the ground at the rim of its rotor, for the look of the snow there; that rim; up to this far over the ground it is at its full
        // watch.searcher_hears: heavy shooting calls it
        public float hearShot = 1f, hearBlast = 10f, hearBlastM = 2.5f; // what a shot and a blast add to the noise of their place; a smaller blast is a round's own burst and no noise of its own
        public float hearTrip = 40f, hearFade = 0.4f;      // at this it comes; what the noise loses each second. The noise is counted in rifle shots
        public float hearFarM = 20000f;                    // it hears nothing farther from it than this
        public float hearAgain = 10f;                      // new noise that moves it to a newer place while it is on its way or searching
        public float hearPlaceM = 60f;                     // shots within this of each other are one place
        public float hearSearchS = 90f, hearSearchM = 80f; // it searches round the place this long, this far out
        public float hearRestS = 180f;                     // nobody found there: its rounds stay away from the players this long
    }

    static class SearcherRows
    {
        static void Rows()
        {
            Where<SearcherSettings>(() => new[] { SearcherRig.S });
            H<SearcherSettings>("searcher.high_m", s => s.highM, (s, v) => s.highM = v);
            H<SearcherSettings>("searcher.low_m", s => s.lowM, (s, v) => s.lowM = v);
            H<SearcherSettings>("searcher.size_m", s => s.sizeM, (s, v) => s.sizeM = v);
            H<SearcherSettings>("searcher.speed_x", s => s.speedX, (s, v) => s.speedX = v);
            H<SearcherSettings>("searcher.gather_s", s => s.gatherS, (s, v) => s.gatherS = v);
            H<SearcherSettings>("searcher.turn_deg_s", s => s.turnDegS, (s, v) => s.turnDegS = v);
            H<SearcherSettings>("searcher.lamp_deg_s", s => s.lampDegS, (s, v) => s.lampDegS = v);
            H<SearcherSettings>("searcher.lamp_reach", s => s.lampReach, (s, v) => s.lampReach = v);
            H<SearcherSettings>("searcher.flash_s", s => s.flashS, (s, v) => s.flashS = v);
            H<SearcherSettings>("searcher.flash_stay_s", s => s.flashStayS, (s, v) => s.flashStayS = v);
            H<SearcherSettings>("searcher.hide_frees_x", s => s.hideFreesX, (s, v) => s.hideFreesX = v);
            H<SearcherSettings>("searcher.lost_after_s", s => s.lostAfterS, (s, v) => s.lostAfterS = v);
            H<SearcherSettings>("searcher.lost_notice_m", s => s.noticeM, (s, v) => s.noticeM = v);
            H<SearcherSettings>("searcher.lost_search_m", s => s.lostM, (s, v) => s.lostM = v);
            H<SearcherSettings>("searcher.lost_search_s", s => s.lostS, (s, v) => s.lostS = v);
            H<SearcherSettings>("searcher.wash_ms", s => s.washMs, (s, v) => s.washMs = v);
            H<SearcherSettings>("searcher.climb_ms", s => s.climbMs, (s, v) => s.climbMs = v);
            H<SearcherSettings>("searcher.light_m", s => s.lightM, (s, v) => s.lightM = v);
            H<SearcherSettings>("searcher.light_slant", s => s.slant, (s, v) => s.slant = v);
            H<SearcherSettings>("searcher.sway_m", s => s.swayM, (s, v) => s.swayM = v);
            H<SearcherSettings>("searcher.sway_s", s => s.swayS, (s, v) => s.swayS = v);
            H<SearcherSettings>("searcher.seen_s", s => s.seenS, (s, v) => s.seenS = v);
            H<SearcherSettings>("searcher.reach_m", s => s.reachM, (s, v) => s.reachM = v);
            H<SearcherSettings>("searcher.start_m", s => s.startM, (s, v) => s.startM = v);
            H<SearcherSettings>("searcher.health", s => s.health, (s, v) => s.health = v);
            H<SearcherSettings>("searcher.back_s", s => s.backS, (s, v) => s.backS = v);
            H<SearcherSettings>("searcher.drop_n", s => s.dropN, (s, v) => s.dropN = v);
            H<SearcherSettings>("searcher.sound_x", s => s.loud, (s, v) => s.loud = v);
            H<SearcherSettings>("searcher.blown_snow_x", s => s.blow, (s, v) => s.blow = v);
            H<SearcherSettings>("searcher.snow_wind_ms", s => s.snowMs, (s, v) => s.snowMs = v);
            H<SearcherSettings>("searcher.snow_wind_m", s => s.snowM, (s, v) => s.snowM = v);
            H<SearcherSettings>("searcher.snow_full_m", s => s.snowFullM, (s, v) => s.snowFullM = v);
            H<SearcherSettings>("searcher.hear_shot", s => s.hearShot, (s, v) => s.hearShot = v);
            H<SearcherSettings>("searcher.hear_blast", s => s.hearBlast, (s, v) => s.hearBlast = v);
            H<SearcherSettings>("searcher.hear_blast_m", s => s.hearBlastM, (s, v) => s.hearBlastM = v);
            H<SearcherSettings>("searcher.hear_calls_at_shots", s => s.hearTrip, (s, v) => s.hearTrip = v);
            H<SearcherSettings>("searcher.hear_fade_shots_s", s => s.hearFade, (s, v) => s.hearFade = v);
            H<SearcherSettings>("searcher.hear_moves_at_shots", s => s.hearAgain, (s, v) => s.hearAgain = v);
            H<SearcherSettings>("searcher.hear_place_m", s => s.hearPlaceM, (s, v) => s.hearPlaceM = v);
            H<SearcherSettings>("searcher.hear_search_s", s => s.hearSearchS, (s, v) => s.hearSearchS = v);
            H<SearcherSettings>("searcher.hear_search_m", s => s.hearSearchM, (s, v) => s.hearSearchM = v);
            H<SearcherSettings>("searcher.hear_rest_s", s => s.hearRestS, (s, v) => s.hearRestS = v);
            H<SearcherSettings>("searcher.hear_far_m", s => s.hearFarM, (s, v) => s.hearFarM = v);
            SwStatic("watch.searcher_last_seen", () => SearcherLost.On, v => SearcherLost.On = v);
            SwStatic("watch.searcher_hears", () => SearcherEars.On, v => SearcherEars.On = v);
            SwStatic("watch.searcher", () => SearcherRig.On, v => SearcherRig.On = v);
        }
    }

    [DefaultExecutionOrder(6890)] // before the gaze (6900), which puts the light down, and WatchBeamRig (7100), which draws it
    public sealed class SearcherRig : MonoBehaviour, IGazeHost, IGazeMover, IHit
    {
        public static readonly SearcherSettings S = new SearcherSettings();
        public static bool On;
        public static SearcherRig I { get; private set; }
        static bool hooked;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics() { I = null; hooked = false; }
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)] static void Install() { if (!On) return; if (!hooked) { hooked = true; SceneManager.sceneLoaded += Loaded; } Make(); }
        static void Loaded(Scene s, LoadSceneMode m) { if (On) Make(); }
        // one for each loaded world, as the gaze itself: a restart starts it over
        static void Make()
        {
            if (I || !GazeRig.SwitchedOn) return; I = new GameObject("Searcher (SEARCHER-1)").AddComponent<SearcherRig>();
            GazeRig.MakeHost = one => I && CrashWatchRig.I ? I.Bind(CrashWatchRig.I, one) : null; Debug.Log("SEARCHER: the switch is ON");
        }

        // ---- world state ----
        public string Id { get; private set; } = "";        // lasting: the world's seed and which one it is
        public int Serial { get; private set; }
        public float Health { get; private set; }
        public bool Up { get; private set; }                // it flies
        public bool Falling { get; private set; }
        public float NextAtS { get; private set; } = -1f;   // when the next one comes, in Time.time
        // watch.searcher_hears: the place it is called to (null: its rounds), and since when it searches there (-1: on its way). It is told the place of the sound, never where he is
        public Vector3? Called { get; private set; } public float ThereT { get; private set; } = -1f; public SearcherEars Ears { get; private set; }
        // after a search that found nobody: until RestUntil its rounds are round RestAt and not near a player, so that an escape is one
        public float RestUntil { get; private set; } = -1f; public Vector3 RestAt { get; private set; } public bool Rests => Time.time < RestUntil;
        void Rest(Vector3 place)
        {
            // it turns away once, from where the nearest player stands now; after that it is told nothing of him
            RestUntil = Time.time + S.hearRestS; var n = Nearest(place).position; var d = Flat(place - n); float gap = 2f * S.reachM; RestAt = Ground(place);
            if (d.magnitude < gap) { var away = d.sqrMagnitude > 1f ? d.normalized : Dir(yaw); var best = n + away * gap; for (int k = 0; k < 13; k++) { var p = n + Quaternion.Euler(0f, (k + 1) / 2 * 15f * (k % 2 == 0 ? 1f : -1f), 0f) * away * gap; if (InForest(p)) { best = p; break; } } RestAt = Ground(best); }
            Debug.Log($"SEARCHER {Id} found nobody: for {S.hearRestS:0} s its rounds are round ({RestAt.x:0},{RestAt.z:0}), {Flat(RestAt - n).magnitude:0} m from the nearest player");
        }
        public void CallTo(Vector3 at) { if (!Up) return; bool moved = Called.HasValue; Called = Ground(at); RestUntil = -1f; ThereT = -1f; goal = Ground(at); Debug.Log($"SEARCHER {Id} {(moved ? "turns to the newer noise" : "is called by the noise")} at ({at.x:0},{at.z:0}), {Flat(at - Pool).magnitude:0} m from its light"); }
        // ---- each player ----
        public readonly Dictionary<Transform, float> SeenS = new Dictionary<Transform, float>(); // how long each has stood in the searching light

        public int Downs { get; private set; } public int Finds { get; private set; } public Vector3 Pool { get; private set; } public float TopM { get; private set; } public float HeightOverTops => transform.position.y - TopM; public float HeightOverUnder => transform.position.y - Top(transform.position); // over the highest treetop on its way; over those right under it
        public const string DropItem = "lens"; // the component it drops: the lamp's lens, a row of the item table
        public Vector3 DropAt { get; private set; } public Vector3 Velocity => vel;
        CrashWatchRig cw; OneRig one; GazeRig gaze; SearcherBody body; WoodFireRig fire; Transform him; float vy, yawV; Vector3 vel, goal, middle; float topT = -9f, topNow, yaw, spin; System.Random rng; bool set, beamWas, glowWas, held; float pale = 1f; Vector3? gazeLand;
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);

        IGazeHost Bind(CrashWatchRig c, OneRig o) { cw = c; one = o; return this; }

        // ---- the gaze's questions ----
        public bool Ready => cw && cw.Built && one && one.Ready && one.Valley.Player && set;
        public Vector3 Eye => body ? body.Lamp : transform.position;
        public Transform Him => him ? him : one.Valley.Player.transform;
        public float Surface(float x, float z) => cw.GroundY(x, z);
        public Vector3 WanderAt => Pool;
        public bool DrawsWide => true;
        public float WideWidthM => S.lightM;
        public void Wide(Vector3? land) => gazeLand = land;
        public void Pale(float share) => pale = share;
        public bool FarBlocked(Vector3 eye, Vector3 at) => !cw.Sight(eye, at, out _);
        public bool Takes => Up;
        // its light is moved by the lamp; past the lamp's reach it goes no faster than the body carries it
        public float MoveMs { get { var at = gaze ? gaze.LandAt : Pool; var q = at - Eye; return Flat(q).magnitude > Reach ? Mathf.Max(0.5f, Flat(vel).magnitude) : S.lampDegS * Mathf.Deg2Rad * q.magnitude; } }
        float Reach => Mathf.Max(4f, (transform.position.y - Pool.y) * S.lampReach);
        bool flashed; public float FallX => flashed ? 1f : S.hideFreesX; // once it has found him only a flash shakes it (the director 1 Jan); from the flash until it has him again he can get free
        public float SprintMs { get { var m = one.Move.Settings; return m.player.sprintSpeed * m.climb.walkSpeedMul; } } // his fastest, on packed ground
        public float TopMs => S.speedX * SprintMs;
        float lockT = -99f;
        public void Light(Vector3 land, float widthM, bool small, bool locked)
        {
            if (!WatchBeamRig.I) return; if (!Up) { WatchBeamRig.Release(); return; }
            if (locked) lockT = Time.time; // the view stays dimmed while a trunk or two goes between: it does not blink
            WatchBeamRig.Near = true; WatchBeamRig.Set(Eye, land, widthM, WatchBeamRig.I.S.white, pale * body.LampShare, true, Time.time - lockT < 4f);
        }

        // ---- the players: the living ones' list; empty today, then the one the world has ----
        readonly List<Transform> plays = new List<Transform>();
        List<Transform> Players() { plays.Clear(); foreach (var t in SwarmLife.Players) if (t) plays.Add(t); if (plays.Count == 0) plays.Add(one.Valley.Player.transform); return plays; }
        Transform Nearest(Vector3 p) { Transform best = null; float bd = float.MaxValue; foreach (var t in Players()) { float d = Flat(t.position - p).sqrMagnitude; if (d < bd) { bd = d; best = t; } } return best; }

        void Update()
        {
            if (!cw || !cw.Built || !one || !one.Ready || !one.Valley.Player) return; if (!gaze) { gaze = GazeRig.I; if (!gaze) return; }
            if (!set) { set = true; Tune(); OldEye(true); Come(); }
            if (!OldHud.Tests && Keyboard.current != null && Keyboard.current.deleteKey.wasPressedThisFrame) gaze.Blind(); // the test flash for the director's play (no flashbang exists yet); with the test text up the gaze reads the key itself
            float dt = Time.deltaTime; if (dt <= 0f) return;
            if (SearcherEars.On) { Ears ??= new SearcherEars(this); Ears.Step(dt, gaze.Found); } else if (Ears != null) { Ears.Close(); Ears = null; Called = null; RestUntil = -1f; }
            if (gaze.Found) { Called = null; RestUntil = -1f; } // it has somebody: the call is over
            if (!Up && !Falling) { if (NextAtS >= 0f && Time.time >= NextAtS) Come(); else return; }
            if (Falling) { Fall(dt); return; }
            gaze.S.followMs = MoveMs; gaze.S.searchMs = TopMs; LostStep(dt); bool free = gaze.State == GazeState.Wandering; if (free || !him) him = Nearest(Pool);
            if (free) { Search(dt); Look(dt); } else { Pool = middle = gaze.LandAt; goal = Pool; SeenS.Clear(); }
            Fly(dt, gaze.Found); BlowGround();
        }

        // watch.searcher_last_seen: what it saw last of each player, and where it looks when it has lost him
        public SearcherLost Lost { get; private set; }
        void LostStep(float dt)
        {
            if (!SearcherLost.On) { if (Lost != null) { Lost = null; gaze.SearchNext = null; gaze.S.lostStayS = S.flashStayS; } return; }
            if (Lost == null) { Lost = new SearcherLost(S); gaze.SearchNext = first => flashed || !him ? (Vector3?)null : Lost.Next(him, first, gaze.LandAt, Time.time); }
            Lost.Track(Players(), dt, SprintMs); if (him && gaze.State == GazeState.Locked && gaze.LineFree) Lost.See(him, Time.time);
            gaze.S.lostStayS = flashed ? S.flashStayS : S.lostAfterS; /* a trunk between for one look (4 a second) is no loss: for this long the small light stands and takes him again at once */ if (!flashed && gaze.State == GazeState.Searching) gaze.S.searchMs = Lost.Ms(gaze.LandAt, TopMs, Time.time);
            if (!flashed && gaze.State == GazeState.Searching && Time.time - noticeT >= 0.25f) { noticeT = Time.time; Notice(); }
        }
        // while it searches: any player in plain sight near its light, the one it hunts first, then the nearest. Trees, roofs and the hull hide him as in the light (the gaze's own sight check)
        float noticeT = -9f;
        void Notice()
        {
            Transform seen = null; float bd = float.MaxValue; var was = him; foreach (var p in Players()) { float d = Flat(p.position - gaze.LandAt).magnitude; if (p == was) d = -1f; if (d < bd && InPlainSight(p)) { bd = d; seen = p; } } him = was; if (!seen) return;
            if (Lost.Noticed != seen || Time.time - Lost.NoticedT > 1f) Debug.Log($"SEARCHER {Id} notices player {Players().IndexOf(seen) + 1} '{seen.name}' {Flat(seen.position - gaze.LandAt).magnitude:0} m from its light{(seen == was ? "" : ", not the one it hunted: it hunts this one now")}");
            him = seen; Lost.Notice(seen, Time.time);
        }
        bool InPlainSight(Transform p)
        {
            float far = Flat(p.position - gaze.LandAt).magnitude; if (far > NoticeM || (gaze.Poorly != null && gaze.Poorly(p.position))) return false;
            him = p; return gaze.SightFree(p.position); // him: the sight check leaves out the body it looks at; the caller puts it back
        }
        /// <summary>How far from its light it notices him now: the row; at night or in fog, by the patrol machines' own rule (OwnDark), no farther than one of them sees then (patrol.sight_day_m, sight_fog_share, sight_night_m)</summary>
        public float NoticeM => (one.Clock != null && one.Clock.Night) || cw.FogShare(cw.S.sightDayM) >= cw.S.sightFogShare ? Mathf.Min(S.noticeM, cw.S.sightNightM) : S.noticeM;
        // the gaze's own numbers, in its Play copy: it follows and searches no faster than it flies, and finds at once where it already looks
        void Tune()
        {
            var g = gaze.S; g.raidInCrash = true; g.settleS = g.foundAfterS = 0.4f; g.searchReachM = 35f; g.relockS = S.seenS; g.blindDriftMs = 2f; g.blindS = S.flashS; g.lostStayS = S.flashStayS; gaze.OnBlinded += () => flashed = true; gaze.OnLocked += () => flashed = false; gaze.OnFreed += () => flashed = false;
            fire = FindAnyObjectByType<WoodFireRig>();
            if (WatchBeamRig.I) WatchBeamRig.I.S.blocker = false; // from near, a trunk throws its shadow on him; the whole light does not go out
        }
        // the far eye on the summit: its beam and its glow are not drawn while the searcher is there. Nothing of it is taken away
        void OldEye(bool away) { if (away == held) return; held = away; if (away) { beamWas = CrashWatchRig.HideBeam; glowWas = CrashWatchRig.HideGlow; CrashWatchRig.HideBeam = CrashWatchRig.HideGlow = true; } else { CrashWatchRig.HideBeam = beamWas; CrashWatchRig.HideGlow = glowWas; } }

        // ---- it comes: from startM off, out of the forest where there is one ----
        void Come()
        {
            Serial++; Id = $"searcher/{cw.T.Seed}/{Serial}"; rng = new System.Random(cw.T.Seed * 7919 + Serial * 104729); var near = Nearest(transform.position).position; float a = (float)rng.NextDouble() * 360f; var best = near + Dir(a) * S.startM;
            for (int k = 0; k < 24; k++) { var p = near + Dir(a + k * 15f) * S.startM; if (InForest(p)) { best = p; break; } }
            Pool = middle = goal = Ground(best); var back = Flat(best - near).normalized; topNow = Top(best); transform.position = new Vector3(best.x, topNow + S.highM, best.z) + back * S.highM * S.slant; yaw = Mathf.Atan2(-back.x, -back.z) * Mathf.Rad2Deg; vel = Vector3.zero; vy = yawV = 0f; flashed = false;
            if (body) Destroy(body.gameObject); body = SearcherBody.Make(this, S); Health = S.health; Up = true; Falling = false; NextAtS = -1f; SeenS.Clear(); Debug.Log($"SEARCHER {Id} comes, {S.startM:0} m from the nearest player");
        }
        static Vector3 Dir(float deg) => Quaternion.Euler(0f, deg, 0f) * Vector3.forward;
        Vector3 Ground(Vector3 p) { p.y = cw.GroundY(p.x, p.z); return p; }
        DeadForest Forest => cw.T.Gen.Valley != null ? cw.T.Gen.Valley.Forest : null;
        bool InForest(Vector3 p) { var f = Forest; return f == null || f.Share(p.x, p.z) > 0.5f; }

        // ---- searching: from place to place near the nearest player, in the forest, in an order of its own seed. It is not told where he is, only which part of the forest to look in ----
        void Search(float dt)
        {
            if (Called.HasValue && ThereT < 0f) goal = Called.Value;
            bool there = Flat(goal - middle).magnitude < 1f;
            if (Called.HasValue)
            {
                if (ThereT < 0f && there) { ThereT = Time.time; Debug.Log($"SEARCHER {Id} is at the place of the noise and searches round it"); }
                if (ThereT >= 0f && Time.time - ThereT > S.hearSearchS) { var place = Called.Value; Called = null; Rest(place); there = true; }
            }
            if (there || (!Called.HasValue && !Rests && Flat(goal - him.position).magnitude > S.reachM * 1.5f)) Next();
            if (Flat(middle - transform.position).magnitude < Reach * 0.8f || Vector3.Dot(Flat(goal - middle), Flat(transform.position - middle)) > 0f) middle = Vector3.MoveTowards(Flat(middle), Flat(goal), TopMs * dt); // the light waits for the heavy body
            var along = Flat(goal - middle); if (along.sqrMagnitude < 0.01f) along = Dir(yaw); along.Normalize();
            Pool = Ground(middle + Vector3.Cross(Vector3.up, along) * (S.swayM * Mathf.Sin(Time.time * 2f * Mathf.PI / Mathf.Max(1f, S.swayS))));
        }
        void Next()
        {
            var c = Called ?? (Rests ? RestAt : him.position); float far = Called.HasValue ? S.hearSearchM : S.reachM; bool any = (Called.HasValue || Rests) && !InForest(c); // round a noise outside the forest it searches the open
            for (int k = 0; k < 24; k++) { var p = c + Dir((float)rng.NextDouble() * 360f) * (far * Mathf.Sqrt((float)rng.NextDouble())); if ((any || InForest(p)) && Flat(p - middle).magnitude > 15f) { goal = Ground(p); return; } }
            if (Called.HasValue || Rests) { goal = Ground(c); return; }
            goal = Ground(middle + Dir((float)rng.NextDouble() * 360f) * 30f); if (!InForest(goal)) goal = Ground(him.position); // he has left the forest: it goes to its edge
            if (!InForest(goal)) goal = middle;
        }
        // each player on his own: in the light and nothing solid between
        void Look(float dt)
        {
            Transform found = null; var was = him;
            foreach (var p in Players())
            {
                bool lit = Flat(p.position - Pool).magnitude <= S.lightM * 0.5f; if (lit) { him = p; lit = gaze.SightFree(p.position); }
                SeenS.TryGetValue(p, out float s); SeenS[p] = s = lit ? s + dt : 0f; if (lit) Lost?.See(p, Time.time); if (lit && s >= S.seenS && !found) found = p;
            }
            him = was; if (!found) return; him = found; var at = found.position; if (!gaze.Calls || !gaze.Calls.Beat(at)) { him = was; return; }
            Finds++; SeenS.Clear(); Debug.Log($"SEARCHER {Id} has seen a player at ({at.x:0},{at.z:0})");
        }

        // ---- flying: behind its light, over the treetops ----
        // heavy: it gathers speed, turns, rises and sinks slowly, goes best the way it faces, and stands still when it is near enough
        void Fly(float dt, bool low)
        {
            var p = transform.position; var fwd = Dir(yaw);
            if (Time.time - topT > 0.5f) { topT = Time.time; var way = vel.sqrMagnitude > 0.1f ? Flat(vel).normalized : fwd; TopM = Mathf.Max(Top(p), Mathf.Max(Top(p + way * 12f), Top(p + way * 24f))); }
            topNow = Mathf.MoveTowards(topNow, TopM, S.climbMs * dt);
            var to = Flat(Pool - p); float dist = to.magnitude, gather = TopMs / Mathf.Max(0.2f, S.gatherS), over = dist - Mathf.Max(0f, p.y - Pool.y) * S.slant; var want = Vector3.zero;
            if (over > 0f) { var d = to / dist; want = d * Mathf.Min(TopMs * Mathf.Lerp(0.35f, 1f, Vector3.Dot(fwd, d)), Mathf.Sqrt(2f * gather * over)); }
            vel = Vector3.MoveTowards(vel, want, gather * dt); var flat = Flat(p) + vel * dt;
            float turn = dist > 4f ? Mathf.Clamp(Mathf.DeltaAngle(yaw, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg) * 0.8f, -S.turnDegS, S.turnDegS) : 0f; yawV = Mathf.MoveTowards(yawV, turn, S.turnDegS * 0.7f * dt); yaw += yawV * dt;
            float gap = topNow + (low ? S.lowM : S.highM) - p.y; vy = Mathf.MoveTowards(vy, Mathf.Clamp(gap * 0.5f, -S.climbMs, S.climbMs), S.climbMs * 0.5f * dt); float y = Mathf.Max(p.y + vy * dt, topNow + Mathf.Min(S.lowM, S.highM) * 0.5f);
            var local = Quaternion.Euler(0f, -yaw, 0f) * vel; transform.SetPositionAndRotation(new Vector3(flat.x, y, flat.z), Quaternion.Euler(local.z * 1.2f, yaw, -local.x * 1.2f - yawV * 0.25f));
            if (fire && fire.W != null && fire.W.WindHook == null) fire.W.WindHook = WindAt;
        }
        /// <summary>The wind it makes on the ground under it, told each frame to whoever draws the snow there; nobody listens = nothing happens. World state, no player in it:
        /// which searcher (its Id), where it is (x and z count), the rotor's rim in m, m/s along the ground at that rim. 0 m/s = it has stopped</summary>
        public static System.Action<string, Vector3, float, float> GroundWind;
        public float GroundWindMs { get; private set; } // full up to snowFullM over the ground (found, it hangs low), then less with its height
        void BlowGround()
        {
            float was = GroundWindMs, h = transform.position.y - cw.GroundY(transform.position.x, transform.position.z); GroundWindMs = Up && body ? S.snowMs * S.blow * Mathf.Min(1f, S.snowFullM / Mathf.Max(1f, h)) : 0f;
            if (GroundWindMs > 0f || was > 0f) GroundWind?.Invoke(Id, transform.position, S.snowM, GroundWindMs);
        }
        // the wind at a place for the burning wood: the world's, and under the machine its downwash along the ground, outward from under it
        public (Vector2 toward, float ms) WindAt(Vector3 q)
        {
            var w = fire.WindToward.normalized * fire.WindMs; if (!Up || !body) return (w, w.magnitude); var o = new Vector2(q.x - transform.position.x, q.z - transform.position.z); float r = o.magnitude;
            w += (r > 0.5f ? o / r : Vector2.right) * (S.washMs * body.BlowNow * (1f - Mathf.SmoothStep(0f, 1f, (r - S.sizeM) / (S.sizeM * 1.5f)))); return (w, w.magnitude);
        }
        // the highest thing under it: the ground and the standing trees as they are drawn
        readonly List<ForestTree> trees = new List<ForestTree>(); readonly List<TerrainTrees.TreeSpot> spots = new List<TerrainTrees.TreeSpot>();
        float Top(Vector3 p)
        {
            float r = S.sizeM * 0.5f + 4f, top = cw.GroundY(p.x, p.z); for (int a = 0; a < 8; a++) { var q = p + Dir(a * 45f) * r; top = Mathf.Max(top, cw.GroundY(q.x, q.z)); }
            spots.Clear(); foreach (var t in TerrainTrees.TreesNear(cw.T.Gen, p.x, p.z, r, spots)) top = Mathf.Max(top, cw.GroundY(t.Pos.x, t.Pos.y) + t.HeightM * SizeLook.Tall); // the land's scattered trees
            var f = Forest; if (f == null) return top; trees.Clear(); f.Near(p.x, p.z, r, trees);
            foreach (var t in trees) if (t.Kind == ForestTreeKind.Pole || t.Kind == ForestTreeKind.Snag) top = Mathf.Max(top, cw.GroundY(t.Pos.x, t.Pos.y) + t.HeightM * SizeLook.Tall); return top;
        }

        // ---- shot: the gun's one way in ----
        public void Hit(float dmg, Vector3 point, bool weakPoint) { if (!Up || dmg <= 0f) return; Health -= dmg; body.Struck(Mathf.Clamp01(Health / Mathf.Max(1f, S.health))); if (Health <= 0f) Down(); }
        void Down()
        {
            Called = null; RestUntil = -1f; Health = 0f; Up = false; Falling = true; Downs++; spin = 0f; vel = new Vector3(vel.x, 1f, vel.z); body.Dead(); BlowGround(); WatchBeamRig.Release(); gaze.LetGo(); // no light to follow: the raid ends the way it ends when he gets free
            NextAtS = Time.time + S.backS; Debug.Log($"SEARCHER {Id} is shot down; the next in {S.backS:0} s");
        }
        void Fall(float dt)
        {
            vel.y -= 9.81f * dt; spin = Mathf.Min(spin + 120f * dt, 200f); var p = transform.position + vel * dt; transform.rotation = Quaternion.Euler(Mathf.Sin(Time.time * 2f) * 18f, yaw += spin * dt, 20f); float g = cw.GroundY(p.x, p.z) + S.sizeM * 0.05f;
            if (p.y > g) { transform.position = p; return; }
            p.y = g; transform.position = p; transform.rotation = Quaternion.Euler(7f, yaw, 13f); Falling = false; vel = Vector3.zero; var to = Flat(Nearest(p).position - p); body.Crashed(to.magnitude > S.sizeM * 0.6f);
            DropAt = Ground(p + (to.sqrMagnitude > 0.01f ? to.normalized : Vector3.forward) * (S.sizeM * 0.5f + 1.5f)); GroundDrops.Lay(DropItem, R(S.dropN), DropAt, one.Valley, Vector3.zero); Debug.Log($"SEARCHER {Id} lies at ({p.x:0},{p.z:0})");
        }
        void OnDestroy() { if (GroundWindMs > 0f) { GroundWindMs = 0f; GroundWind?.Invoke(Id, transform.position, S.snowM, 0f); } Ears?.Close(); OldEye(false); WatchBeamRig.Near = false; if (fire && fire.W != null && fire.W.WindHook == WindAt) fire.W.WindHook = null; WatchBeamRig.Release(); if (I == this) { I = null; GazeRig.MakeHost = null; } }
        public CrashWatchRig Crash => cw; public OneRig One => one;
    }
}
