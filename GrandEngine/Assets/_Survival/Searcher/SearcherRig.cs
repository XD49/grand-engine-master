using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.One;
using GE.Survival.Swarm;
using GE.Survival.Terrain;
using GE.Survival.WatchBeam;
using GE.Survival.WatchGaze;
using UnityEngine;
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
        public float flyMs = 2.7f, climbMs = 3f;           // along the ground, a little under his run in the forest's snow; up and down
        public float lightM = 24f, slant = 0.65f;          // the searching light's width; how far it hangs back, a share of its height (the light is slanted by it)
        public float swayM = 8f, swayS = 9f;               // the searching light swings this far to each side, there and back in this long
        public float seenS = 1f;                           // in the light and in its sight for this long = found
        public float reachM = 90f, startM = 200f;          // it looks at places within this of the nearest player; a new one comes from this far off
        public float health = 675f, backS = 300f;          // 1.5 magazines (45 rounds of 10); a new one comes after this long
        public float dropN = 1f;                           // components it drops
        public float loud = 1f, blow = 1f;                 // the sound's and the blown snow's strength
    }

    static class SearcherRows
    {
        static void Rows()
        {
            Where<SearcherSettings>(() => new[] { SearcherRig.S });
            H<SearcherSettings>("searcher.high_m", s => s.highM, (s, v) => s.highM = v);
            H<SearcherSettings>("searcher.low_m", s => s.lowM, (s, v) => s.lowM = v);
            H<SearcherSettings>("searcher.size_m", s => s.sizeM, (s, v) => s.sizeM = v);
            H<SearcherSettings>("searcher.fly_ms", s => s.flyMs, (s, v) => s.flyMs = v);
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
        // ---- each player ----
        public readonly Dictionary<Transform, float> SeenS = new Dictionary<Transform, float>(); // how long each has stood in the searching light

        public int Downs { get; private set; } public int Finds { get; private set; } public Vector3 Pool { get; private set; } public float TopM { get; private set; } public float HeightOverTops => transform.position.y - TopM;
        public Vector3 DropAt { get; private set; } public Vector3 Velocity => vel;
        CrashWatchRig cw; OneRig one; GazeRig gaze; SearcherBody body; Transform him; Vector3 vel, goal, middle; float topT = -9f, topNow, yaw, spin; System.Random rng; bool set, beamWas, glowWas, held; float pale = 1f; Vector3? gazeLand;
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
        public float MoveMs => S.flyMs;
        public void Light(Vector3 land, float widthM, bool small, bool locked)
        {
            if (!WatchBeamRig.I) return; if (!Up) { WatchBeamRig.Release(); return; }
            WatchBeamRig.Set(Eye, land, widthM, WatchBeamRig.I.S.white, pale * body.LampShare, true, locked);
        }

        // ---- the players: the living ones' list; empty today, then the one the world has ----
        readonly List<Transform> plays = new List<Transform>();
        List<Transform> Players() { plays.Clear(); foreach (var t in SwarmLife.Players) if (t) plays.Add(t); if (plays.Count == 0) plays.Add(one.Valley.Player.transform); return plays; }
        Transform Nearest(Vector3 p) { Transform best = null; float bd = float.MaxValue; foreach (var t in Players()) { float d = Flat(t.position - p).sqrMagnitude; if (d < bd) { bd = d; best = t; } } return best; }

        void Update()
        {
            if (!cw || !cw.Built || !one || !one.Ready || !one.Valley.Player) return; if (!gaze) { gaze = GazeRig.I; if (!gaze) return; }
            if (!set) { set = true; Tune(); OldEye(true); Come(); }
            float dt = Time.deltaTime; if (dt <= 0f) return;
            if (!Up && !Falling) { if (NextAtS >= 0f && Time.time >= NextAtS) Come(); else return; }
            if (Falling) { Fall(dt); return; }
            bool free = gaze.State == GazeState.Wandering; if (free || !him) him = Nearest(Pool);
            if (free) { Search(dt); Look(dt); } else { Pool = middle = gaze.LandAt; goal = Pool; SeenS.Clear(); }
            Fly(dt, gaze.Found);
        }

        // the gaze's own numbers, in its Play copy: it follows and searches no faster than it flies, and finds at once where it already looks
        void Tune()
        {
            var g = gaze.S; g.raidInCrash = true; g.settleS = g.foundAfterS = 0.4f; g.followMs = g.searchMs = S.flyMs; g.searchReachM = 35f; g.relockS = S.seenS; g.blindDriftMs = S.flyMs;
            if (WatchBeamRig.I) WatchBeamRig.I.S.blocker = false; // from near, a trunk throws its shadow on him; the whole light does not go out
        }
        // the far eye on the summit: its beam and its glow are not drawn while the searcher is there. Nothing of it is taken away
        void OldEye(bool away) { if (away == held) return; held = away; if (away) { beamWas = CrashWatchRig.HideBeam; glowWas = CrashWatchRig.HideGlow; CrashWatchRig.HideBeam = CrashWatchRig.HideGlow = true; } else { CrashWatchRig.HideBeam = beamWas; CrashWatchRig.HideGlow = glowWas; } }

        // ---- it comes: from startM off, out of the forest where there is one ----
        void Come()
        {
            Serial++; Id = $"searcher/{cw.T.Seed}/{Serial}"; rng = new System.Random(cw.T.Seed * 7919 + Serial * 104729); var near = Nearest(transform.position).position; float a = (float)rng.NextDouble() * 360f; var best = near + Dir(a) * S.startM;
            for (int k = 0; k < 24; k++) { var p = near + Dir(a + k * 15f) * S.startM; if (InForest(p)) { best = p; break; } }
            Pool = middle = goal = Ground(best); var back = Flat(best - near).normalized; topNow = Top(best); transform.position = new Vector3(best.x, topNow + S.highM, best.z) + back * S.highM * S.slant; yaw = Mathf.Atan2(-back.x, -back.z) * Mathf.Rad2Deg; vel = Vector3.zero;
            if (body) Destroy(body.gameObject); body = SearcherBody.Make(this, S); Health = S.health; Up = true; Falling = false; NextAtS = -1f; SeenS.Clear(); Debug.Log($"SEARCHER {Id} comes, {S.startM:0} m from the nearest player");
        }
        static Vector3 Dir(float deg) => Quaternion.Euler(0f, deg, 0f) * Vector3.forward;
        Vector3 Ground(Vector3 p) { p.y = cw.GroundY(p.x, p.z); return p; }
        DeadForest Forest => cw.T.Gen.Valley != null ? cw.T.Gen.Valley.Forest : null;
        bool InForest(Vector3 p) { var f = Forest; return f == null || f.Share(p.x, p.z) > 0.5f; }

        // ---- searching: from place to place near the nearest player, in the forest, in an order of its own seed. It is not told where he is, only which part of the forest to look in ----
        void Search(float dt)
        {
            if (Flat(goal - middle).magnitude < 1f || Flat(goal - him.position).magnitude > S.reachM * 1.5f) Next();
            middle = Vector3.MoveTowards(Flat(middle), Flat(goal), S.flyMs * dt); var along = Flat(goal - middle); if (along.sqrMagnitude < 0.01f) along = Dir(yaw); along.Normalize();
            Pool = Ground(middle + Vector3.Cross(Vector3.up, along) * (S.swayM * Mathf.Sin(Time.time * 2f * Mathf.PI / Mathf.Max(1f, S.swayS))));
        }
        void Next()
        {
            for (int k = 0; k < 24; k++) { var p = him.position + Dir((float)rng.NextDouble() * 360f) * (S.reachM * Mathf.Sqrt((float)rng.NextDouble())); if (InForest(p) && Flat(p - middle).magnitude > 15f) { goal = Ground(p); return; } }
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
                SeenS.TryGetValue(p, out float s); SeenS[p] = s = lit ? s + dt : 0f; if (lit && s >= S.seenS && !found) found = p;
            }
            him = was; if (!found) return; him = found; var at = found.position; if (!gaze.Calls || !gaze.Calls.Beat(at)) { him = was; return; }
            Finds++; SeenS.Clear(); Debug.Log($"SEARCHER {Id} has seen a player at ({at.x:0},{at.z:0})");
        }

        // ---- flying: behind its light, over the treetops ----
        void Fly(float dt, bool low)
        {
            if (Time.time - topT > 0.5f) { topT = Time.time; var p0 = transform.position; var ahead = vel.sqrMagnitude > 0.1f ? Flat(vel).normalized * 12f : Vector3.zero; TopM = Mathf.Max(Top(p0), Top(p0 + ahead)); }
            topNow = Mathf.MoveTowards(topNow, TopM, S.climbMs * dt);
            var p = transform.position; var away = Flat(p - Pool); if (away.sqrMagnitude < 0.25f) away = -Dir(yaw); var want = Flat(Pool) + away.normalized * (Mathf.Max(0f, p.y - Pool.y) * S.slant);
            var flat = Vector3.SmoothDamp(Flat(p), want, ref vel, 1.2f, S.flyMs, dt); float y = Mathf.MoveTowards(p.y, topNow + (low ? S.lowM : S.highM), S.climbMs * dt); y = Mathf.Max(y, topNow + Mathf.Min(S.lowM, S.highM) * 0.5f);
            var to = Flat(Pool - p); if (to.sqrMagnitude > 1f) yaw = Mathf.MoveTowardsAngle(yaw, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg, 40f * dt);
            var local = Quaternion.Euler(0f, -yaw, 0f) * vel; transform.SetPositionAndRotation(new Vector3(flat.x, y, flat.z), Quaternion.Euler(local.z * 2f + Mathf.Sin(Time.time * 0.7f), yaw, -local.x * 3f + Mathf.Sin(Time.time * 0.9f) * 1.2f));
        }
        // the highest thing under it: the ground and the standing trees as they are drawn
        readonly List<ForestTree> trees = new List<ForestTree>();
        float Top(Vector3 p)
        {
            float r = S.sizeM * 0.5f + 4f, top = cw.GroundY(p.x, p.z); for (int a = 0; a < 8; a++) { var q = p + Dir(a * 45f) * r; top = Mathf.Max(top, cw.GroundY(q.x, q.z)); }
            var f = Forest; if (f == null) return top; trees.Clear(); f.Near(p.x, p.z, r, trees);
            foreach (var t in trees) if (t.Kind == ForestTreeKind.Pole || t.Kind == ForestTreeKind.Snag) top = Mathf.Max(top, cw.GroundY(t.Pos.x, t.Pos.y) + t.HeightM * SizeLook.Tall); return top;
        }

        // ---- shot: the gun's one way in ----
        public void Hit(float dmg, Vector3 point, bool weakPoint) { if (!Up || dmg <= 0f) return; Health -= dmg; body.Struck(Mathf.Clamp01(Health / Mathf.Max(1f, S.health))); if (Health <= 0f) Down(); }
        void Down()
        {
            Health = 0f; Up = false; Falling = true; Downs++; spin = 0f; vel = new Vector3(vel.x, 1f, vel.z); body.Dead(); WatchBeamRig.Release(); gaze.LetGo(); // no light to follow: the raid ends the way it ends when he gets free
            NextAtS = Time.time + S.backS; Debug.Log($"SEARCHER {Id} is shot down; the next in {S.backS:0} s");
        }
        void Fall(float dt)
        {
            vel.y -= 9.81f * dt; spin = Mathf.Min(spin + 120f * dt, 200f); var p = transform.position + vel * dt; transform.rotation = Quaternion.Euler(Mathf.Sin(Time.time * 2f) * 18f, yaw += spin * dt, 20f); float g = cw.GroundY(p.x, p.z) + S.sizeM * 0.05f;
            if (p.y > g) { transform.position = p; return; }
            p.y = g; transform.position = p; transform.rotation = Quaternion.Euler(7f, yaw, 13f); Falling = false; vel = Vector3.zero; var to = Flat(Nearest(p).position - p); body.Crashed(to.magnitude > S.sizeM * 0.6f);
            DropAt = Ground(p + (to.sqrMagnitude > 0.01f ? to.normalized : Vector3.forward) * (S.sizeM * 0.5f + 1.5f)); GroundDrops.Lay("component", R(S.dropN), DropAt, one.Valley, Vector3.zero); Debug.Log($"SEARCHER {Id} lies at ({p.x:0},{p.z:0})");
        }
        void OnDestroy() { OldEye(false); WatchBeamRig.Release(); if (I == this) { I = null; GazeRig.MakeHost = null; } }
        public CrashWatchRig Crash => cw; public OneRig One => one;
    }
}
