using System.Collections.Generic;
using GE.Survival.FireScene;
using GE.Survival.Swarm;
using UnityEngine;

namespace GE.Survival.CrashWatch
{
    // OWN-JOB-1 (the director 12-28, via the Lead: "the enemy spawn and have it own behaviour.. now all come to us.. but some just to what they need to do..
    // patrol or walk to fire and observe fire.. and if they see us they try to kill us"; "let the player choose if they want to fight or not").
    // Behind CrashWatchSettings.ownJobOn. The patrol's machines (never a raid's) no longer walk at him:
    //   the job     they walk a route of a few points picked by seed round the crash; when a fire burns in their view they walk up to it, look at it a few seconds, then
    //               search round it (the director 12-28: "check the fire and check area around it.. like curious and looking around"): a few places within reach of it,
    //               things near it first (his wood pile, a find, an ammo case, a dead soldier), a stop and a look round at each; then back to the route. They touch no fire and no wood. All living patrol machines share ONE job at a time: the swarm (Coder 4's, not edited
    //               here) has one shared way-finding map and one goal, so a goal per machine would have to be a straight line through rocks and wreck.
    //   sight       each machine by itself: he is inside its front cone, within the sight distance, the line clear. Then it stops and turns to him (a call is heard),
    //               and after noticeS it attacks as before (the swarm's own chase, held on him by the swarm's own Call for that one machine). Not seen for loseS: back to the job.
    //   a shot      a rifle shot within hearShotM of a machine on its job: they walk to where it came from and look; no attack unless one then sees him.
    //   coming      a visit appears only out of his sight, spawnMinM to spawnMaxM from him; never more alive than one visit had before (the cap).
    //   going       none is taken away by the clock. One farther than removeFarM from him and unseen for removeUnseenS is taken out of the world.
    // Every number is a setting with a row in the balance sheet (Lead stand-ins). One log line per machine per change.
    public sealed partial class CrashWatchPatrol
    {
        public static bool ProbeShot;                     // a probe: one shot is "heard" from his place 60 s after the first visit
        enum Own : byte { Job, Notice, Attack }
        enum Squad : byte { Route, ToFire, AtFire, ToSpot, AtSpot }
        readonly Own[] own = new Own[SwarmRig.Max]; readonly int[] ownGen = new int[SwarmRig.Max];
        readonly float[] seenT = new float[SwarmRig.Max], noticeT = new float[SwarmRig.Max], sightT = new float[SwarmRig.Max], nearT = new float[SwarmRig.Max];
        readonly List<Vector3> beat = new List<Vector3>(), burning = new List<Vector3>(); int beatAt, sinceWatch; Squad squad; float squadT, burnT = -9f; Vector3 squadGoal, watchFire; readonly List<(Vector3 at, string what)> spots = new List<(Vector3, string)>(); int spotAt; float visitT0, hullNearM; bool lookers; readonly float[] lookT = new float[SwarmRig.Max], lookDeg = new float[SwarmRig.Max];
        public float OwnHullNearM { get; private set; } = -1f; // read-out: the nearest a machine on a fire visit came to his place by the hull fire, m (-1: no visit there yet)
        int shotsWas = -1, ownPendN, ownPendRoute, probeShotN; float probeShotT; bool ownPendSaid, probeShotDone, squadBegun; float ownPendT;
        static readonly RaycastHit[] sightHits = new RaycastHit[24];
        public int OwnSaw { get; private set; } public int OwnLost { get; private set; } public int OwnHeard { get; private set; } public int OwnWatches { get; private set; } public int OwnRemoved { get; private set; } public int OwnHeld { get; private set; }
        public int PatrolAlive { get { int n = 0; if (Swarm) for (int k = 0; k < Swarm.Count; k++) if (Swarm.IsAlive(k) && !Swarm.FromRaid[k]) n++; return n; } }
        public int PatrolCap => Mathf.Max(1, S.patrolAliveMax); // the director 12-28 ('Yes, add more'): later visits still bring new machines, up to this many alive; raid machines are not counted

        // ---- points of interest (OWN-JOB-1, the Lead's structure rule 12-28): the curious search is ONE behaviour, and things in the world trigger it.
        // A source raises a point: CrashWatchPatrol.Raise(kind, where). A kind carries its own numbers (how strong, how far it carries, seen or heard, how long it stays, how the search runs).
        // Machines on their job notice points in range and run the one search on the strongest: go there, look, check a few places round it, back to the job.
        // A NEW SOURCE is two lines and no change to the machine code: a kind (like Fire and Shot below, its numbers read from the settings) and one Raise(kind, at) where the thing happens
        public struct InterestN { public float strength, carryM, validS, nearM, lookS, searchM, spotLookS, visitS; public int min, max; }
        public sealed class Interest
        {
            public readonly string Name, Place, Job; public readonly bool Seen; public readonly System.Func<CrashWatchSettings, InterestN> N;
            public Interest(string name, string place, string job, bool seen, System.Func<CrashWatchSettings, InterestN> n) { Name = name; Place = place; Job = job; Seen = seen; N = n; }
        }
        public static readonly Interest Fire = new Interest("fire", "the fire", "fire watcher", true, s => new InterestN { strength = s.fireStrength, carryM = s.fireSeeM, validS = 2f, nearM = s.fireNearM, lookS = s.fireLookS, searchM = s.fireSearchM, min = s.fireSearchMin, max = s.fireSearchMax, spotLookS = s.fireSearchLookS, visitS = s.fireVisitS });
        public static readonly Interest Shot = new Interest("shot", "the shot's place", "shot searcher", false, s => new InterestN { strength = s.shotStrength, carryM = s.hearShotM, validS = s.shotValidS, nearM = s.shotNearM, lookS = s.lookS, searchM = s.shotSearchM, min = s.shotSearchMin, max = s.shotSearchMax, spotLookS = s.shotSearchLookS, visitS = s.shotVisitS });
        readonly List<(Interest kind, Vector3 at, float until, bool said)> points = new List<(Interest, Vector3, float, bool)>(); Interest cur = Fire; InterestN curN;
        public static void Raise(Interest kind, Vector3 at) { var p = I; if (!p || kind == null) return; float until = Time.time + Mathf.Max(0.1f, kind.N(p.S).validS); for (int i = 0; i < p.points.Count; i++) if (p.points[i].kind == kind && Flat(p.points[i].at - at).magnitude < 1f) { p.points[i] = (kind, p.points[i].at, until, p.points[i].said); return; } p.points.Add((kind, at, until, false)); }
        // the strongest point a machine on its job notices now: a heard one by any of them within its carry, at once; a seen one within its carry of the group, when the job lets them look up (seenToo)
        bool Strongest(Vector3 mid, bool seenToo, float over, out Interest kind, out Vector3 at)
        {
            kind = null; at = mid; float best = over, bd = float.MaxValue; float now = Time.time; points.RemoveAll(x => now > x.until);
            for (int i = 0; i < points.Count; i++)
            {
                var x = points[i]; var n = x.kind.N(S); float d;
                if (x.kind.Seen) { if (!seenToo) continue; d = Flat(x.at - mid).magnitude; if (d > n.carryM) continue; }
                else
                {
                    d = float.MaxValue; for (int k = 0; k < Swarm.Count; k++) { if (!Swarm.IsAlive(k) || Swarm.FromRaid[k] || own[k] != Own.Job) continue; float dk = Flat(Swarm.Pos[k] - x.at).magnitude; if (dk > n.carryM) continue; d = Mathf.Min(d, dk); if (!x.said) { OwnHeard++; Debug.Log($"CW own job: machine {k} heard {x.kind.Name} at {dk:0} m, walks to where it came from ({x.at.x:0}, {x.at.z:0}) (clock {one.Clock.Face})"); } }
                    if (d == float.MaxValue) continue; points[i] = (x.kind, x.at, x.until, true);
                }
                if (n.strength > best || (n.strength == best && kind != null && d < bd)) { best = n.strength; bd = d; kind = x.kind; at = x.at; }
            }
            return kind != null;
        }
        void BeginSearch(Interest kind, Vector3 at, Vector3 mid, float now)
        {
            if (lookers) LookRound(false); cur = kind; curN = kind.N(S); watchFire = at; var o = Flat(mid - at); o = o.sqrMagnitude > 0.01f ? o.normalized : Vector3.forward; var goal = at + o * curN.nearM; goal.y = G(goal.x, goal.z);
            squadGoal = goal; squad = Squad.ToFire; squadT = now; visitT0 = now; hullNearM = float.MaxValue; if (kind == Fire) OwnWatches++; else points.RemoveAll(x => x.kind == kind && Flat(x.at - at).magnitude < 1f); PickSpots(at);
            SayAll(kind == Fire ? $"job fire watcher: walks up to the burning fire at ({at.x:0}, {at.z:0}), {Flat(at - mid).magnitude:0} m off{(r.HullNightLaid && Flat(at - r.HullFireAt).magnitude < 1f ? " (THE HULL FIRE)" : "")}" : $"job {kind.Job}: walks to {kind.Place} at ({at.x:0}, {at.z:0}), {Flat(at - mid).magnitude:0} m off");
        }

        Vector3 Me() => one != null && one.Valley != null && one.Valley.Player ? one.Valley.Player.transform.position : r.SiteAt;
        void OwnBegin() { beat.Clear(); spots.Clear(); lookers = false; OwnHullNearM = -1f; burning.Clear(); points.Clear(); cur = Fire; curN = Fire.N(S); beatAt = 0; sinceWatch = 0; squad = Squad.Route; squadBegun = false; shotsWas = -1; ownPendN = 0; ownPendSaid = false; probeShotDone = false; probeShotN = 0; probeShotT = 0f; burnT = -9f; OwnSaw = OwnLost = OwnHeard = OwnWatches = OwnRemoved = OwnHeld = 0; for (int k = 0; k < ownGen.Length; k++) ownGen[k] = -1; }
        // a raid begins (or the patrol is cleared): no machine stays held by me
        void OwnRelease() { if (!Swarm) return; for (int k = 0; k < Swarm.Count; k++) { if (Swarm.IsAlive(k) && !Swarm.FromRaid[k] && ownGen[k] == Swarm.Gen[k]) { Swarm.Leaving[k] = false; Swarm.HasRunTo[k] = 0; } own[k] = Own.Job; } lookers = false; if (squad != Squad.Route) { squad = Squad.Route; squadT = Time.time; } }

        // a gate's: with one site the list gives the same fire points in the same order as the rig's own fields, which the patrol read before
        public static readonly bool ProbePlaces = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwPlaces") >= 0; public static int PlacesAsked, PlacesWrong;
        void PlacesSame()
        {
            var was = new List<Vector3>(r.FirePoints); if (r.HullNightLaid) was.Add(r.HullFireAt); int i = 0; bool ok = true; foreach (var p in r.Places) if (p.Kind == PlaceKind.CrashFire || p.Kind == PlaceKind.HullFire) { ok &= i < was.Count && was[i] == p.At; i++; } ok &= i == was.Count;
            if (r.HullNightLaid) ok &= r.PlaceNear(PlaceKind.Opening, r.HullBodyAt, out var o) && o.At == r.HullBodyAt && o.Out == Flat(r.WakeView).normalized;
            PlacesAsked++; if (!ok) PlacesWrong++; if (!ok || PlacesAsked == 1 || PlacesAsked % 60 == 0) Debug.Log($"CWPROBE   PLACES: {(PlacesWrong == 0 ? "PASS" : "FAIL")} asked {PlacesAsked} times, {PlacesWrong} not the same as the rig's own fields; {r.Places.Count} entries, {was.Count} fires");
        }
        // the fires that burn now (a crash fire or the hull fire with more than half a kW of wood within 2 m), read once a second
        void Burning(bool fresh = false)
        {
            if (!fresh && Time.time - burnT < 1f) return; burnT = Time.time; burning.Clear(); if (!fire || fire.W == null) return;
            bool listed = FireSignals.Listed && !fresh; float now = Time.time; // SIGNALS-1 (signals.list): the same questions, asked of the list; off, the wood itself is asked as before (and when fresh: the list may be a second old)
            void Ask(Vector3 at) { float kw = 0f; if (listed) kw = FireSignals.KwNear(at, 2f, now); else foreach (var g in fire.W.Groups) if (Flat(g.At - at).magnitude < 2f) kw += g.Kw; if (kw > 0.5f) { burning.Add(at); Raise(Fire, at); /* the source: a burning fire is a point of interest, seen */ } }
            foreach (var p in r.Places) if (p.Kind == PlaceKind.CrashFire || p.Kind == PlaceKind.HullFire) Ask(p.At); // CRASH-KINDS: every site's fires, from the rig's one list
            if (ProbePlaces) PlacesSame();
            if (SearchOn && listed) { int n = burning.Count; FireSignals.AddOthers(0.5f, 2f, now, burning); for (int i = n; i < burning.Count; i++) Raise(Fire, burning[i]); }
            else if (SearchOn) foreach (var g in fire.W.Groups) if (!g.Held && g.Kw > 0.5f && !FireWithin(g.At, 2f, out _)) { burning.Add(g.At); Raise(Fire, g.At); } // PATROL-SEARCH-1: any fire is a signal, his own too, not only the wreck's
        }
        // SIGNALS-1: his shots so far, from the list when it is on, else the gun's own count. Turned during play, the count begins afresh, so old shots are not heard as a new one
        bool shotsListed;
        int ShotCount() { bool l = FireSignals.Listed; if (l != shotsListed) { shotsListed = l; shotsWas = -1; } return FireSignals.Shots(Gun.Shots); }
        bool FireWithin(Vector3 p, float m, out Vector3 at) { at = p; float bd = m; bool any = false; foreach (var f in burning) { float d = Flat(f - p).magnitude; if (d < bd) { bd = d; at = f; any = true; } } return any; }
        public bool OwnDark => (one != null && one.Clock != null && one.Clock.Night) || (r && r.FogShare(S.sightDayM) >= S.sightFogShare);
        // FOREST-SIGHT-1 (director 31 Dec): in the forest a patrol machine sees him from less far, by day and at night. The forest is asked where HE stands. Off: the land is not asked at all
        public static bool ForestSight; Vector3 woodsAt = new Vector3(float.NaN, 0f, 0f); bool woods;
        public bool InWoods(Vector3 me) { if (!ForestSight || !r || r.T == null || r.T.Gen == null) return false; if (me != woodsAt) { woodsAt = me; woods = r.T.Gen.InForest(me.x, me.z); } return woods; }
        float DayM(Vector3 me) => InWoods(me) ? S.sightForestDayM : S.sightDayM;
        float NightM(Vector3 me) => InWoods(me) ? S.sightForestNightM : S.sightNightM;
        public float OwnSightM(Vector3 me) { Burning(); float m = OwnDark ? NightM(me) : DayM(me); if (FireWithin(me, S.sightFireNearM, out _)) m += S.sightFireBonusM; return m; }
        // a clear line from its eye to his chest: no ground over it, no solid thing as high as half a metre across it (his own body and the machines do not count)
        string blockedBy = ""; readonly float[] whyT = new float[SwarmRig.Max];
        bool LineClear(Vector3 eye, Vector3 chest)
        {
            for (int i = 1; i < 8; i++) { var q = Vector3.Lerp(eye, chest, i / 8f); if (G(q.x, q.z) > q.y + 0.05f) { blockedBy = $"the ground or snow, {G(q.x, q.z) - q.y:0.0} m over the line"; return false; } }
            var d = chest - eye; float len = d.magnitude; if (len < 0.1f) return true; var pl = one.Valley.Player.transform;
            int n = Physics.RaycastNonAlloc(eye, d / len, sightHits, len, ~0, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < n; i++) { var c = sightHits[i].collider; if (!c) continue; var t = c.transform; if (t.IsChildOf(pl) || c is CharacterController || c.name == "body keep-out" /* the hold's capsule that follows him: not a thing */ || t.IsChildOf(Swarm.transform) || c.bounds.size.y < 0.5f) continue; blockedBy = $"'{c.name}' ({c.bounds.size.y:0.0} m high)"; return false; }
            return true;
        }
        bool OwnSees(int k, Vector3 me, float sightM, bool cone)
        {
            var p = Swarm.Pos[k]; var to = Flat(me - p); float d = to.magnitude; blockedBy = "too far"; if (d > sightM) return false;
            if (cone && d > 0.5f) { float off = Vector3.Angle(Quaternion.Euler(0f, Swarm.Yaw(k), 0f) * Vector3.forward, to); if (off > S.sightConeDeg * 0.5f) { blockedBy = $"he is {off:0} deg off its front (the cone is {S.sightConeDeg * 0.5f:0} each side)"; return false; } }
            return LineClear(p + Vector3.up * 0.6f, me + Vector3.up * 1.1f);
        }
        void SayAll(string what) { for (int k = 0; k < Swarm.Count; k++) if (Swarm.IsAlive(k) && !Swarm.FromRaid[k] && own[k] == Own.Job) Debug.Log($"CW own job: machine {k} {what} (clock {one.Clock.Face})"); }
        string JobNow => squad == Squad.Route ? (beat.Count == 0 ? "job patrol" : $"job patrol, to route point {beatAt + 1} of {beat.Count}") : squad == Squad.ToFire ? $"job {cur.Job}, walking up to {cur.Place}" : squad == Squad.AtFire ? $"job {cur.Job}, looking at {cur.Place}" : $"job {cur.Job}, searching round {cur.Place} (place {spotAt + 1} of {spots.Count})";

        // on the swarm's way-finding map (a square round its site), 4 m in from its edge. Not the swarm's own answer: that is 'no' until its map is first read
        bool OnMap(Vector3 p) { float half = Swarm.settings.windowM * 0.5f - 4f; return Mathf.Abs(p.x - Swarm.Site.x) < half && Mathf.Abs(p.z - Swarm.Site.z) < half; }
        void MakeBeat()
        {
            beat.Clear(); var rng = new System.Random(r.T.Seed * 977 + 31); int n = Mathf.Clamp(S.routePoints, 2, 8); float a0 = (float)rng.NextDouble() * 360f, lo = Mathf.Min(S.routeMinM, S.routeMaxM), hi = Mathf.Max(S.routeMinM, S.routeMaxM);
            for (int i = 0; i < n; i++)
                for (int t = 0; t < 10; t++)
                {
                    float ang = a0 + i * 360f / n + ((float)rng.NextDouble() - 0.5f) * 50f, m = Mathf.Lerp(lo, hi, (float)rng.NextDouble()); var p = r.SiteAt + Quaternion.Euler(0f, ang, 0f) * Vector3.forward * m;
                    if (!OnMap(p) || UnderRock(p.x, p.z)) continue; p.y = G(p.x, p.z); beat.Add(p); break;
                }
            if (beat.Count == 0) beat.Add(r.SiteAt + Vector3.forward * lo);
            string s = ""; foreach (var p in beat) s += $" ({p.x:0}, {p.z:0}) {Flat(p - r.SiteAt).magnitude:0} m;"; Debug.Log($"CW own job: the route, {beat.Count} points round the crash by seed {r.T.Seed}:{s}");
        }
        float NearestTo(Vector3 w) { float near = float.MaxValue; for (int k = 0; k < Swarm.Count; k++) if (Swarm.IsAlive(k) && !Swarm.FromRaid[k]) near = Mathf.Min(near, Flat(Swarm.Pos[k] - w).magnitude); return near; }

        // a shot (or a probe's) is a point of interest, heard: the source's one line
        public void OwnHear(Vector3 at) => Raise(Shot, at);

        // where a visit may appear: out of his sight, spawnMinM to spawnMaxM from him, on the fine ground. The plan's routes' far ends (and on outward from them) first, then a ring round him
        /// <summary>what a patrol made there goes to without patrol.by_player: the strongest thing it sees or hears from there, else the crash (as SearchTick asks once it is made)</summary>
        public Vector3 OldGoal(Vector3 c) { var at = Wreck(); float bs = -1f, bd = 0f; foreach (var x in points) { var i = x.kind.N(S); float d = Flat(x.at - c).magnitude; if (Time.time > x.until || d > i.carryM || i.strength < bs || (i.strength == bs && d >= bd)) continue; at = x.at; bs = i.strength; bd = d; } return at; }
        bool OwnSpawnPlace(int route, Vector3 me, out Vector3 at, out Vector3 toward)
        {
            waysAsked = 0;
            var g = r.T.Ground; float lo = SearchOn ? S.routeFarM * 0.7f : Mathf.Min(S.spawnMinM, S.spawnMaxM), hi = SearchOn ? S.routeFarM * 1.15f : Mathf.Max(S.spawnMinM, S.spawnMaxM); /* PATROL-SEARCH-1: on its far route */
            bool Ok(Vector3 c) { float d = Flat(c - me).magnitude; if (d < lo || d > hi) return false; if (g != null && !(g.Contains(c.x - 6f, c.z - 6f) && g.Contains(c.x + 6f, c.z + 6f))) return false; c.y = G(c.x, c.z); return !SeesAt(c) && !UnderRock(c.x, c.z) && (!StartHasWay || HasWays(c, OldGoal(c), r.SiteAt)); }
            for (int i = 0; i < Routes.Length; i++)
            {
                var e = Ld(Routes[(route + i) % Routes.Length][0]); var o = Flat(e - r.SiteAt); o = o.sqrMagnitude > 1f ? o.normalized : Vector3.forward;
                for (float ext = 0f; ext <= 60f; ext += 15f) { var c = e + o * ext; if (Ok(c)) { c.y = G(c.x, c.z); at = c; toward = Flat(r.SiteAt - c).normalized; return true; } }
            }
            float a0 = (r.T.Seed * 53 + Spawned * 97) % 360;
            for (int ring = 0; ring < 3; ring++) for (int a = 0; a < 16; a++)
            {
                var c = me + Quaternion.Euler(0f, a0 + a * 22.5f, 0f) * Vector3.forward * Mathf.Lerp(lo, hi, 0.25f + ring * 0.25f);
                if (Ok(c)) { c.y = G(c.x, c.z); at = c; toward = Flat(r.SiteAt - c).normalized; return true; }
            }
            at = me; toward = Vector3.forward; return false;
        }
        int OwnSpawn(int n, int route)
        {
            if (Rule) return RuleSpawn(n); // PATROL-PLAYER-1
            var me = Me(); int alive = PatrolAlive, room = PatrolCap - alive, want = Mathf.Min(n, room);
            if (want <= 0) { Debug.Log($"CW own job: a visit is due at {one.Clock.Face}, none made: {alive} patrol machines are alive, the most is {PatrolCap}"); ownPendN = 0; return 0; }
            if (!OwnSpawnPlace(route, me, out var at, out var toward))
            {
                ownPendN = n; ownPendRoute = route; ownPendT = Time.time + 2f;
                if (!ownPendSaid) { ownPendSaid = true; OwnHeld++; Debug.Log($"CW own job: a visit is due at {one.Clock.Face}, HELD: no place {S.spawnMinM:0} to {S.spawnMaxM:0} m from him that is out of his sight and on the fine ground{NoWaySay()}; asked again every 2 s"); }
                return 0;
            }
            ownPendN = 0; ownPendSaid = false; LastSpawnAt = at;
            int made = Swarm.SpawnGroup(at, toward, want, SwarmRig.Shape.Line); Spawned += made; Left = false; Life.Lost = false; UnmarkWalkedOff();
            if (S.patrolCueVol > 0f) { var d = Flat(at - me); if (d.sqrMagnitude > 1f) { GE.Survival.Core.Sfx.Play("wave_cue_legs", me + d.normalized * Mathf.Min(20f, d.magnitude) + Vector3.up, S.patrolCueVol); Cues++; } }
            Debug.Log($"CW own job: {made} of {n} appear at ({at.x:0}, {at.z:0}), {Flat(at - me).magnitude:0} m from him and out of his sight, {Flat(at - r.SiteAt).magnitude:0} m from the wake spot, at {one.Clock.Face}; {alive + made} patrol machines alive (the most is {PatrolCap})");
            return made;
        }

        // the places a fire visit looks at: things within fireSearchM of the fire first (nearest first), then ring points by seed, fireSearchMin to fireSearchMax of them
        void PickSpots(Vector3 f)
        {
            spots.Clear(); spotAt = 0; var rng = new System.Random(r.T.Seed * 613 + OwnWatches * 7 + 5); int want = rng.Next(Mathf.Min(curN.min, curN.max), Mathf.Max(curN.min, curN.max) + 1);
            var things = new List<(Vector3 at, string what)>();
            void Thing(Vector3 at, string what) { float d = Flat(at - f).magnitude; if (d < 1.5f || d > curN.searchM || !OnMap(at)) return; foreach (var t in things) if (Flat(t.at - at).magnitude < 2.5f) return; things.Add((at, what)); }
            if (r.HullNightLaid) Thing(r.PileAt, "his wood pile");
            foreach (var c in Cases) if (c.Root) Thing(c.At, $"the ammo case ({c.Name})");
            var se = CrashWatchSearch.I; if (se) foreach (var x in se.Spots) if (x.Root) Thing(x.At, $"a find ({(x.Row != null ? x.Row.name : "-")})");
            var fd = GE.Survival.Camp.FrozenDead.I; if (fd) foreach (var b in fd.Bodies) Thing(b.At, "a dead soldier");
            things.Sort((a, b) => Flat(a.at - f).sqrMagnitude.CompareTo(Flat(b.at - f).sqrMagnitude));
            for (int i = 0; i < things.Count && spots.Count < want; i++) spots.Add(things[i]);
            float a0 = (float)rng.NextDouble() * 360f;
            for (int i = 0; spots.Count < want && i < 24; i++) { var p = f + Quaternion.Euler(0f, a0 + i * 137f, 0f) * Vector3.forward * Mathf.Lerp(Mathf.Min(5f, curN.searchM), curN.searchM, (float)rng.NextDouble()); if (!OnMap(p) || UnderRock(p.x, p.z)) continue; p.y = G(p.x, p.z); spots.Add((p, $"open ground by {cur.Place}")); }
            string s = ""; foreach (var x in spots) s += $" {x.what} at ({x.at.x:0}, {x.at.z:0}), {Flat(x.at - f).magnitude:0} m from {cur.Place}{(r.HullNightLaid ? $", {Flat(x.at - r.HullBodyAt).magnitude:0.0} m from his hull place" : "")};";
            Debug.Log($"CW own job: the {cur.Name} visit will look at {spots.Count} places within {curN.searchM:0} m of {cur.Place}:{s}");
        }
        void NextSpot(float now)
        {
            LookRound(false);
            if (spotAt >= spots.Count || now - visitT0 >= curN.visitS)
            {
                squad = Squad.Route; squadT = now; sinceWatch = 0; bool hull = cur == Fire && r.HullNightLaid && Flat(watchFire - r.HullFireAt).magnitude < 1f; if (hull) OwnHullNearM = OwnHullNearM < 0f ? hullNearM : Mathf.Min(OwnHullNearM, hullNearM);
                SayAll($"has looked round {cur.Place} ({Mathf.Min(spotAt, spots.Count)} of {spots.Count} places in {now - visitT0:0} s{(hull ? $"; THE HULL FIRE: the nearest one of them came to his place by it was {hullNearM:0.0} m" : "")}); back to job patrol, route point {beatAt + 1} of {beat.Count}"); return;
            }
            squadGoal = spots[spotAt].at; squad = Squad.ToSpot; squadT = now; SayAll($"searches round {cur.Place}: walks to {spots[spotAt].what} at ({squadGoal.x:0}, {squadGoal.z:0}) (place {spotAt + 1} of {spots.Count})");
        }
        // stopped at the fire or at a place: each one on its job turns on the spot, a new way every 0.8 s (a body turns only as it steps, so it takes half a step each way)
        void LookRound(bool on) { lookers = on; for (int k = 0; k < Swarm.Count; k++) { if (!Swarm.IsAlive(k) || Swarm.FromRaid[k] || own[k] != Own.Job) continue; if (on) { lookT[k] = 0f; lookDeg[k] = Swarm.Yaw(k); } else { Swarm.Leaving[k] = false; Swarm.HasRunTo[k] = 0; } } }
        void LookTick(int k, Vector3 p, float now)
        {
            if (now >= lookT[k]) { lookT[k] = now + 0.8f; lookDeg[k] += (Random.value < 0.5f ? -1f : 1f) * Random.Range(50f, 110f); Swarm.RunTo[k] = p + Quaternion.Euler(0f, lookDeg[k], 0f) * Vector3.forward * 0.5f; }
            Swarm.Leaving[k] = true; Swarm.HasRunTo[k] = 1;
        }

        void OwnJobTick()
        {
            var me = Me(); float now = Time.time;
            if (ownPendN > 0 && now >= ownPendT) OwnSpawn(ownPendN, ownPendRoute);
            if (Gun) { int shots = ShotCount(); if (shotsWas < 0 || shots < shotsWas) shotsWas = shots; else if (shots != shotsWas) { shotsWas = shots; Raise(Shot, me); /* the source: his shot is a point of interest, heard */ } }
            if (ProbeShot && !probeShotDone && Patrol1AtS >= 0f && now - WokeAt - Patrol1AtS > 60f && now >= probeShotT) { probeShotT = now + 20f; probeShotDone = OwnHeard > 0 || ++probeShotN > 60; if (!probeShotDone) { Debug.Log($"CW own job: PROBE a shot from his place (number {probeShotN}; again every 20 s until one on its job hears it)"); OwnHear(me); } }
            float sightM = OwnSightM(me); bool down = cb && cb.Dying; int alive = 0; Vector3 mid = Vector3.zero;
            for (int k = 0; k < Swarm.Count; k++)
            {
                if (!Swarm.IsAlive(k) || Swarm.FromRaid[k]) continue; var p = Swarm.Pos[k]; float d = Flat(p - me).magnitude;
                if (ownGen[k] != Swarm.Gen[k]) { ownGen[k] = Swarm.Gen[k]; own[k] = Own.Job; seenT[k] = -99f; sightT[k] = now + (k % 5) * 0.04f; nearT[k] = now; Debug.Log($"CW own job: machine {k} begins, {JobNow}; {d:0} m from him (clock {one.Clock.Face})"); }
                // going: far from him and unseen long enough
                if (d <= S.removeFarM || SeesAt(p)) nearT[k] = now;
                else if (now - nearT[k] >= S.removeUnseenS) { if (own[k] == Own.Notice) { Swarm.Leaving[k] = false; Swarm.HasRunTo[k] = 0; } own[k] = Own.Job; Swarm.Remove(k); OwnRemoved++; Debug.Log($"CW own job: machine {k} is taken out of the world, {d:0} m from him and unseen for {S.removeUnseenS:0} s (clock {one.Clock.Face})"); continue; }
                alive++; mid += p;
                bool sees = false; if (now >= sightT[k]) { sightT[k] = now + 0.2f; sees = !down && OwnSees(k, me, sightM, own[k] != Own.Attack); if (sees) seenT[k] = now; else if (!down && own[k] == Own.Job && d < 10f && now - whyT[k] >= 5f) { whyT[k] = now; Debug.Log($"CW own job: machine {k} is {d:0.0} m from him and does not see him: {blockedBy} (clock {one.Clock.Face})"); } }
                switch (own[k])
                {
                    case Own.Job:
                        if (!sees && lookers && (squad == Squad.AtFire || squad == Squad.AtSpot)) LookTick(k, p, now);
                        if (squad >= Squad.ToFire && squad <= Squad.AtSpot && r.HullNightLaid) hullNearM = Mathf.Min(hullNearM, Flat(p - r.HullBodyAt).magnitude);
                        if (sees)
                        {
                            own[k] = Own.Notice; noticeT[k] = now; OwnSaw++; var to = Flat(me - p); to = to.sqrMagnitude > 0.01f ? to.normalized : Vector3.forward;
                            Swarm.Leaving[k] = true; Swarm.RunTo[k] = p + to * 0.5f; Swarm.HasRunTo[k] = 1; // it stops: half a step toward him, which turns it to him
                            GE.Survival.Core.Sfx.Play("core_whine_rise", p + Vector3.up * 0.5f, S.noticeVol, Random.Range(2.2f, 2.6f)); // the swarm's own call (a placeholder sound)
                            Debug.Log($"CW own job: machine {k} saw player at {d:0} m (it sees {sightM:0} m now: {(OwnDark ? "night or fog" : "day")}{(FireWithin(me, S.sightFireNearM, out _) ? ", he is by a fire" : "")}); it was on {JobNow}; it stops and turns to him for {S.noticeS:0.0} s (clock {one.Clock.Face})");
                        }
                        break;
                    case Own.Notice:
                        Swarm.Leaving[k] = true; Swarm.HasRunTo[k] = 1;
                        if (now - noticeT[k] >= S.noticeS) { own[k] = Own.Attack; Swarm.Leaving[k] = false; Swarm.HasRunTo[k] = 0; seenT[k] = Mathf.Max(seenT[k], now - 0.3f); Life.Call(p, 0.05f); Debug.Log($"CW own job: machine {k} attacks, {d:0} m from him (clock {one.Clock.Face})"); }
                        break;
                    case Own.Attack:
                        if (now - seenT[k] < Mathf.Max(0.5f, S.loseS - Life.settings.chaseS)) Life.Call(p, 0.05f); // the swarm's own chase, held on him for this one machine
                        if (now - seenT[k] >= S.loseS) { own[k] = Own.Job; OwnLost++; Debug.Log($"CW own job: machine {k} lost player, not seen for {S.loseS:0} s, {d:0} m from him; back to {JobNow} (clock {one.Clock.Face})"); }
                        break;
                }
            }
            if (alive == 0) { squadBegun = false; lookers = false; return; }
            mid /= alive; if (beat.Count == 0) MakeBeat();
            if (!squadBegun) { squadBegun = true; squad = Squad.Route; squadT = now; sinceWatch = 1; float bd = float.MaxValue; for (int i = 0; i < beat.Count; i++) { float d = Flat(beat[i] - mid).magnitude; if (d < bd) { bd = d; beatAt = i; } } }
            // a heard point is noticed at once, and wins over a search on a weaker thing; a seen point when a route point is reached (every second one, as the fire watch always was)
            if (Strongest(mid, false, squad == Squad.Route ? -1f : curN.strength - 0.001f /* as strong as the thing being searched wins too: a second shot moves the search to the new place */, out var hk, out var hat)) BeginSearch(hk, hat, mid, now);
            switch (squad)
            {
                case Squad.Route:
                    Swarm.Target = beat[beatAt];
                    if (NearestTo(beat[beatAt]) < 7f || now - squadT > 120f)
                    {
                        beatAt = (beatAt + 1) % beat.Count; squadT = now; sinceWatch++;
                        if (sinceWatch >= 2 && Strongest(mid, true, -1f, out var sk, out var sat)) BeginSearch(sk, sat, mid, now);
                        else SayAll($"job patrol: on to route point {beatAt + 1} of {beat.Count}");
                    }
                    break;
                case Squad.ToFire:
                    Swarm.Target = squadGoal;
                    if (NearestTo(squadGoal) < 2.5f || now - squadT > 60f) { squad = Squad.AtFire; squadT = now; LookRound(true); SayAll(cur == Fire ? $"is at the fire ({NearestTo(watchFire):0.0} m from it) and looks at it for {curN.lookS:0.0} s" : $"is at {cur.Place} ({NearestTo(watchFire):0.0} m from it) and looks round for {curN.lookS:0.0} s"); }
                    break;
                case Squad.AtFire:
                    Swarm.Target = squadGoal;
                    if (now - squadT >= curN.lookS) NextSpot(now);
                    break;
                case Squad.ToSpot:
                    Swarm.Target = squadGoal;
                    if (NearestTo(squadGoal) < 2.5f || now - squadT > 15f) { squad = Squad.AtSpot; squadT = now; LookRound(true); SayAll($"stops at {spots[spotAt].what} ({NearestTo(spots[spotAt].at):0.0} m from it) and looks round for {curN.spotLookS:0.0} s"); }
                    break;
                case Squad.AtSpot:
                    Swarm.Target = squadGoal;
                    if (now - squadT >= curN.spotLookS) { spotAt++; NextSpot(now); }
                    break;
            }
        }
    }
}
