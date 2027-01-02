using System.Collections.Generic;
using GE.Survival.Swarm;
using UnityEngine;

namespace GE.Survival.CrashWatch
{
    // PATROL-PLAYER-1 (the director 1 Jan): behind patrol.by_player, and only together with crash.patrol_search. Off: nothing here is asked.
    //   the signal   everything that gives off heat, light or noise, wherever it is, and a player himself as the weakest. It draws only with a player within drawReachM of it. The strongest one draws the patrol.
    //                The crash is a signal too, once, on the first night
    //   the start    out of every player's sight, on a ring round the player nearest to the signal. They walk to the signal; the way-finding map lies round it
    //   the sound    once, from the nearest machine, when it first comes within cueAtM of a player
    //   after        a search with nothing found: the building nearest to a player is searched, once; then they walk off outward
    //   a sleeper    does not hold them. A raid does, as before (PatrolTick's first line)
    public sealed partial class CrashWatchPatrol
    {
        public static bool ByPlayer; bool Rule => ByPlayer && SearchOn && S.ownJobOn;
        public static readonly Interest Himself = new Interest("he himself", "where he was", "searcher", true, s => new InterestN { strength = s.playerStrength, carryM = s.drawReachM, validS = 0f });
        public static readonly Interest Building = new Interest("a building", "the nearest building", "searcher", true, s => new InterestN { strength = s.playerStrength, carryM = s.buildingReachM, validS = 0f });
        Interest drawKind; Vector3 drawAt, mapAt; bool mapOut, cueDue; string siteWhere; // siteWhere: what they search there, when the map goes to neither a sleeper nor the crash
        // read-outs (gates)
        public string DrawnBy { get; private set; } = ""; public Vector3 DrawnTo { get; private set; } public float CueGapM { get; private set; } = -1f; public float CueHisM { get; private set; } = -1f; public int BuildingSearches { get; private set; }
        void RuleBegin() { drawKind = null; mapOut = cueDue = false; siteWhere = null; DrawnBy = ""; DrawnTo = Vector3.zero; CueGapM = CueHisM = -1f; BuildingSearches = 0; }

        // every player's place (one today). The one list the swarm keeps for co-op; empty = the scene's own player
        readonly List<Transform> crew = new List<Transform>();
        List<Transform> Crew() { crew.Clear(); foreach (var t in SwarmLife.Players) if (t) crew.Add(t); if (crew.Count == 0 && one != null && one.Valley != null && one.Valley.Player) crew.Add(one.Valley.Player.transform); return crew; }
        bool NearestOf(Vector3 at, out Transform who, out float m) { who = null; m = float.MaxValue; foreach (var t in Crew()) { float d = Flat(t.position - at).magnitude; if (d < m) { m = d; who = t; } } return who; }
        // seen by any player: the one with this screen by his picture, another by where he looks and the fog between
        bool SeenByAny(Vector3 p)
        {
            if (SeesAt(p)) return true; var mine = one != null && one.Valley != null && one.Valley.Player ? one.Valley.Player.transform : null;
            foreach (var t in Crew()) { if (t == mine) continue; var to = Flat(p - t.position); if (r.FogShare(to.magnitude) < WalkedFogGone && Vector3.Angle(Flat(t.forward), to) < 60f) return true; }
            return false;
        }

        // the strongest signal with a player within reach; of equals the one nearest to a player
        bool Signal(bool crash, out Interest kind, out Vector3 at)
        {
            Interest bk = null; Vector3 ba = Vector3.zero; float bs = -1f, bd = float.MaxValue; float now = Time.time; points.RemoveAll(x => now > x.until);
            void Ask(Interest k, Vector3 p) { if (!NearestOf(p, out _, out float d) || d > S.drawReachM) return; float s = k.N(S).strength; if (s > bs || (s == bs && d < bd)) { bk = k; ba = p; bs = s; bd = d; } }
            if (FirePull && BestFire(out var fa)) Ask(Fire, fa); // FIRE-PULL-1: of the fires only the one that is felt most at a player stands for its kind
            foreach (var x in points) if (!FirePull || x.kind != Fire) Ask(x.kind, x.at);
            if (crash) Ask(Crash, Wreck());
            if (S.playerStrength > 0f) { var c = Crew(); for (int i = 0; i < c.Count; i++) { var p = c[i].position; float s = S.playerStrength; if (s > bs) { bk = Himself; ba = p; bs = s; bd = 0f; } } }
            kind = bk; at = ba; return bk != null;
        }
        // FIRE-PULL-1 (patrol.fire_pull; the Lead 3 Jan: a patrol walked past the fire he sat at to a dying one 74 m off). Of the fires within reach of a player the one felt most at the player nearest to it:
        // kW over the distance squared, no distance under firePullNearM. Whose fire it is, is not asked. Off, fires are equal and the nearest wins. It decides WHICH fire a due visit goes to, never when one comes or how many
        public static bool FirePull; const float BurnsKw = 0.5f;
        // the ONE answer to how much the fire there draws, asked when a visit falls due and again when the patrol is made; 0 = not at all (out, or no player in reach). A rule that lets a fire draw nobody belongs here
        float Pull(Vector3 at, out float m)
        {
            if (!NearestOf(at, out _, out m) || m > S.drawReachM) return 0f; float kw = 0f; if (fire && fire.W != null) foreach (var g in fire.W.Groups) if (!g.Held && Flat(g.At - at).magnitude < 2f) kw += g.Kw;
            float d = Mathf.Max(Mathf.Max(0.1f, S.firePullNearM), m); return kw > BurnsKw ? kw / (d * d) : 0f;
        }
        bool BestFire(out Vector3 at)
        {
            at = Vector3.zero; float best = 0f, bm = float.MaxValue;
            foreach (var x in points) { if (x.kind != Fire) continue; float p = Pull(x.at, out float m); if (p > best || (p > 0f && p == best && m < bm)) { best = p; bm = m; at = x.at; } }
            return best > 0f;
        }
        // what draws a patrol now; it is kept until the patrol is made
        string RuleDraw(bool crash) { if (!Signal(crash, out var k, out var at)) return null; if (FirePull) { Burning(true); if (!Signal(crash, out k, out at)) return null; } drawKind = k; drawAt = at; return $"{k.Name} at ({at.x:0}, {at.z:0})"; }

        int RuleSpawn(int n)
        {
            int alive = PatrolAlive, want = Mathf.Min(n, PatrolCap - alive);
            if (want <= 0) { Debug.Log($"CW patrol rule: a visit is due at {one.Clock.Face}, none made: {alive} patrol machines are alive, the most is {PatrolCap}"); ownPendN = 0; drawKind = null; return 0; }
            // on the way here a stronger thing may have come, or the players may have left the one that drew them. A player's own place is taken now, once
            if (FirePull) { Burning(true); if (drawKind == Fire && Pull(drawAt, out _) <= 0f) drawKind = null; } // FIRE-PULL-1: the fires of this moment; one that went out draws nobody
            if (Signal(partFirst, out var nk, out var na) && (drawKind == null || (FirePull && drawKind == Fire && nk == Fire) || drawKind == Himself || nk.N(S).strength > drawKind.N(S).strength || !NearestOf(drawAt, out _, out float left) || left > S.drawReachM)) { drawKind = nk; drawAt = na; }
            if (drawKind == null || !NearestOf(drawAt, out var who, out _) || !RingPlace(who.position, drawAt, out var at))
            {
                ownPendN = n; ownPendT = Time.time + 2f;
                if (!ownPendSaid) { ownPendSaid = true; OwnHeld++; Debug.Log($"CW patrol rule: a visit is due at {one.Clock.Face}, HELD: no place {S.routeFarM * 0.7f:0} to {S.routeFarM * 1.15f:0} m from the player that no player sees and that is on the fine ground{NoWaySay()}; asked again every 2 s"); }
                return 0;
            }
            ownPendN = 0; ownPendSaid = false; LastSpawnAt = at; var toward = Flat(drawAt - at); toward = toward.sqrMagnitude > 0.01f ? toward.normalized : Vector3.forward;
            int made = Swarm.SpawnGroup(at, toward, want, SwarmRig.Shape.Line); Spawned += made; Left = false; Life.Lost = false; UnmarkWalkedOff(); cueDue = made > 0; hunt = Hunt.Out; DrawnBy = drawKind.Name; DrawnTo = drawAt;
            Debug.Log($"CW patrol rule: {made} of {n} appear at ({at.x:0}, {at.z:0}), {Flat(at - who.position).magnitude:0} m from the player nearest to {drawKind.Place} ({drawAt.x:0}, {drawAt.z:0}), {Flat(at - drawAt).magnitude:0} m to walk; drawn by {drawKind.Name}; {alive + made} patrol machines alive (clock {one.Clock.Face})");
            return made;
        }
        bool RingPlace(Vector3 him, Vector3 goal, out Vector3 at)
        {
            waysAsked = 0; var g = r.T.Ground; float lo = S.routeFarM * 0.7f, hi = S.routeFarM * 1.15f, a0 = (r.T.Seed * 53 + Spawned * 97) % 360;
            for (int ring = 0; ring < 3; ring++) for (int a = 0; a < 16; a++)
            {
                var c = him + Quaternion.Euler(0f, a0 + a * 22.5f, 0f) * Vector3.forward * Mathf.Lerp(lo, hi, 0.25f + ring * 0.25f); if (!NearestOf(c, out _, out float d) || d < lo) continue;
                if (g != null && !(g.Contains(c.x - 6f, c.z - 6f) && g.Contains(c.x + 6f, c.z + 6f))) continue; c.y = G(c.x, c.z); if (SeenByAny(c) || UnderRock(c.x, c.z) || (StartHasWay && !HasWays(c, goal, goal))) continue; at = c; return true;
            }
            at = him; return false;
        }

        // START-HAS-WAY (enemy.start_has_way; the Office Lead 1 Jan), off: a start is not asked. On: a patrol is made only where a way leads from to what draws it: not under a cliff it
        // cannot climb. One spread over the land from the goal answers every place: backwards, by the machines' own step (up maxStepM, down dropM) and their deep water. Walls and wreck steel are not asked: the map does that.
        // It is as large as their map and lies where that will lie. Outside it they walk straight at the goal, so the spot where that line comes onto it is what counts.
        public static bool StartHasWay; public int StartsNoWay { get; private set; } public double StartSpreadMs { get; private set; } public int StartSpreads { get; private set; } int waysAsked;
        float[] wayH; int[] wayQ; readonly List<(Vector3 goal, Vector3 mid, float t, bool[] on)> ways = new List<(Vector3, Vector3, float, bool[])>(); // one spread a goal, kept 30 s (a held visit asks every 2 s)
        string NoWaySay() { if (waysAsked == 0) return ""; StartsNoWay++; return $"; {waysAsked} places were asked for a way and none has one (the spread from the goal {StartSpreadMs:0.0} ms)"; }
        /// <summary>does a way lead from here to the goal, on a map round mid? Also for the checks</summary>
        public bool HasWay(Vector3 from, Vector3 goal, Vector3 mid) => HasWay(from, goal, mid, 0f);
        /// <summary>the same for a whole group: its middle, and its two end machines, each turned to its side as far as the swarm's fan-out turns one at the most</summary>
        public bool HasWays(Vector3 from, Vector3 goal, Vector3 mid)
        {
            if (!HasWay(from, goal, mid, 0f)) return false;
            var d = Flat(goal - from).normalized; var end = new Vector3(d.z, 0f, -d.x) * ((S.patrolN - 1) * 0.5f * Swarm.ApartM * 1.15f); float fan = Swarm.FanMostDeg; // the line as SpawnGroup stands it
            return HasWay(from + end, goal, mid, fan) && HasWay(from - end, goal, mid, -fan);
        }
        bool HasWay(Vector3 from, Vector3 goal, Vector3 mid, float turnDeg)
        {
            if (turnDeg == 0f) waysAsked++; float fc = Swarm.settings.flowCellM; int n = Mathf.Max(8, Mathf.RoundToInt(Swarm.settings.windowM / fc)); var o = new Vector2(mid.x - n * fc * 0.5f, mid.z - n * fc * 0.5f);
            ways.RemoveAll(w => Time.time - w.t > 30f || w.on.Length != n * n); int had = ways.FindIndex(w => Flat(goal - w.goal).sqrMagnitude <= 1f && Flat(mid - w.mid).sqrMagnitude <= 1f); if (had < 0) { had = ways.Count; ways.Add((goal, mid, Time.time, WaySpread(goal, o, n, fc))); } var wayOn = ways[had].on;
            var d = Flat(goal - from); int steps = Mathf.CeilToInt(d.magnitude / (fc * 0.5f) / Mathf.Cos(turnDeg * Mathf.Deg2Rad)); var bow = from; var turn = Quaternion.Euler(0f, turnDeg, 0f);
            for (int i = 0; i <= steps; i++) { var p = turnDeg == 0f ? from + d * (i / (float)Mathf.Max(1, steps)) : bow; bow += turn * Flat(goal - bow).normalized * (fc * 0.5f); /* a fanned one runs turned off the line to the goal: a bow */ int x = Mathf.FloorToInt((p.x - o.x) / fc), z = Mathf.FloorToInt((p.z - o.y) / fc); if (x >= 0 && z >= 0 && x < n && z < n) return wayOn[z * n + x]; }
            return true; // it never comes onto the map: nothing there stops it
        }
        bool[] WaySpread(Vector3 goal, Vector2 o, int n, float fc)
        {
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp(); int all = n * n; var wayOn = new bool[all]; if (wayH == null || wayH.Length != all) { wayH = new float[all]; wayQ = new int[all]; } for (int i = 0; i < all; i++) wayH[i] = float.NaN;
            var g = r.T.Ground; var gc = Swarm.GroundCall; var feet = Swarm.Feet; float up = Swarm.settings.maxStepM * fc, down = Swarm.settings.dropM; if (g == null) { for (int i = 0; i < all; i++) wayOn[i] = true; return wayOn; }
            float H(int c) { if (!float.IsNaN(wayH[c])) return wayH[c]; float x = o.x + (c % n + 0.5f) * fc, z = o.y + (c / n + 0.5f) * fc; return wayH[c] = g.Contains(x, z) && !gc.WaterCloses(x, z, feet) ? g.SurfaceHeight(x, z) : float.NegativeInfinity; }
            int first = Mathf.Clamp(Mathf.FloorToInt((goal.z - o.y) / fc), 0, n - 1) * n + Mathf.Clamp(Mathf.FloorToInt((goal.x - o.x) / fc), 0, n - 1), head = 0, tail = 0; wayOn[first] = true; wayQ[tail++] = first;
            while (head < tail)
            {
                int c = wayQ[head++], cx = c % n, cz = c / n; float h = H(c); // from its neighbour INTO this cell, as the map's own ways ask
                for (int k = 0; k < 4; k++) { int x = cx + (k == 0 ? 1 : k == 1 ? -1 : 0), z = cz + (k == 2 ? 1 : k == 3 ? -1 : 0); if (x < 0 || z < 0 || x >= n || z >= n) continue; int b = z * n + x; if (wayOn[b]) continue; float q = H(b); if (float.IsNegativeInfinity(q) || h - q > up || q - h > down) continue; wayOn[b] = true; wayQ[tail++] = b; }
            }
            StartSpreads++; StartSpreadMs = (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency; return wayOn;
        }

        // the swarm's one way-finding map: round what they search. Near a sleeper round the sleeper, as without the rule, unless the search would fall off that map
        void RuleMap()
        {
            bool outNow = hunt != Hunt.Out && PatrolAlive > 0; SwarmSleeper near = null; float room = Swarm.settings.windowM * 0.5f - 4f - S.searchCircleM * 1.31f;
            foreach (var sl in CrashWatchSleepers.Made)
            {
                if (!sl || sl.Taken) continue; var sp = sl.transform.position; bool mine = (Swarm.SiteWanted - sp).sqrMagnitude < 1f; if (!NearestOf(sp, out _, out float d) || d >= (mine ? 110f : 90f)) continue;
                if (outNow && (Mathf.Abs(ringAt.x - sp.x) > room || Mathf.Abs(ringAt.z - sp.z) > room)) continue; near = sl; break;
            }
            if (outNow && (!mapOut || Flat(ringAt - mapAt).magnitude > 20f)) mapAt = ringAt; mapOut = outNow;
            var want = near ? near.transform.position : outNow ? mapAt : r.SiteAt; if ((Swarm.Site - want).sqrMagnitude <= 1f) { if (!MapAnew()) Swarm.SiteStay(); return; } // PATROL-MAP-1, as PatrolTick does without the rule
            // MAP-READ-1: read beside the old one, a little each frame; they walk on the old one until it is whole. Said and counted when it has moved (SiteSaid)
            Swarm.FollowPlayer = false; siteNear = near; siteWhere = !near && outNow ? ringKind.Place : null; quiet = true; Swarm.SiteSoon(want, near ? near.FireSpot : outNow ? ringAt : r.SiteAt); quiet = false; SiteSaid();
        }

        // a new patrol goes to what drew it; one that was stopped by a raid asks again
        void RuleOut(Vector3 mid)
        {
            Interest k = drawKind; var at = drawAt; drawKind = null; if (k != null || Signal(false, out k, out at)) { RingRound(k, at, "it draws them"); return; }
            ringKind = Himself; ringAt = mid; hunt = Hunt.Home; // no player in the world
        }
        // nothing found: the building nearest to a player, if they have not just been there; else they are on their way out already
        void RuleEmpty(Vector3 mid)
        {
            if (ringKind == Building || !NearestOf(mid, out var who, out _) || !NearestBuilding(who.position, S.buildingReachM, out var at) || Flat(at - ringAt).magnitude < S.searchCircleM) return;
            BuildingSearches++; RingRound(Building, at, "nothing found, it is the building nearest to a player");
        }
        GE.Survival.Loop.Grid.GridBuild grid; float gridT = -1f;
        bool NearestBuilding(Vector3 p, float reach, out Vector3 at)
        {
            var b = p; float bd = reach; bool any = false; void Ask(Vector3 q) { float d = Flat(q - p).magnitude; if (d <= bd) { bd = d; b = q; any = true; } }
            foreach (var x in GE.Survival.FireScene.Build.BuildRig.All) foreach (var t in x.Built) Ask(t.Origin);
            if (!grid && Time.time > gridT) { gridT = Time.time + 5f; grid = FindAnyObjectByType<GE.Survival.Loop.Grid.GridBuild>(); }
            if (grid) foreach (var s in grid.Slabs) Ask(s.At);
            at = b; if (any) at.y = G(b.x, b.z); return any;
        }
        // one that searches a thing at the end of the reach stays in the world while it is there
        bool AtSearch(Vector3 p, float hisM) => (hunt == Hunt.Walk || hunt == Hunt.Ring) && Flat(p - ringAt).magnitude <= S.searchCircleM * 1.5f && hisM <= S.removeFarM + S.searchCircleM * 2f;
        void RuleTick(bool fighting, float now)
        {
            // they cannot get there: given up after twice a search's time
            if (hunt == Hunt.Walk && !fighting && now - ringT > S.searchForS * 2f) { hunt = Hunt.Home; Debug.Log($"CW patrol rule: they did not get to {ringKind.Place} in {S.searchForS * 2f:0} s and walk off (clock {one.Clock.Face})"); }
            if (!cueDue) return; int near = -1; float nd = S.cueAtM; for (int k = 0; k < Swarm.Count; k++) if (Mine(k) && NearestOf(Swarm.Pos[k], out _, out float d) && d <= nd) { nd = d; near = k; }
            if (near < 0) return; cueDue = false; CueHisM = nd; CueGapM = 0f; if (S.patrolCueVol <= 0f) return;
            GE.Survival.Core.Sfx.Play("wave_cue_legs", Swarm.Pos[near] + Vector3.up, S.patrolCueVol); Cues++; Debug.Log($"CW patrol rule: the patrol is heard from machine {near}, {nd:0} m from a player (clock {one.Clock.Face})");
        }
    }
}
