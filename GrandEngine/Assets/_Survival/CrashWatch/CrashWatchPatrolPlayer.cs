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
            foreach (var x in points) Ask(x.kind, x.at);
            if (crash) Ask(Crash, Wreck());
            if (S.playerStrength > 0f) { var c = Crew(); for (int i = 0; i < c.Count; i++) { var p = c[i].position; float s = S.playerStrength; if (s > bs) { bk = Himself; ba = p; bs = s; bd = 0f; } } }
            kind = bk; at = ba; return bk != null;
        }
        // what draws a patrol now; it is kept until the patrol is made
        string RuleDraw(bool crash) { if (!Signal(crash, out var k, out var at)) return null; drawKind = k; drawAt = at; return $"{k.Name} at ({at.x:0}, {at.z:0})"; }

        int RuleSpawn(int n)
        {
            int alive = PatrolAlive, want = Mathf.Min(n, PatrolCap - alive);
            if (want <= 0) { Debug.Log($"CW patrol rule: a visit is due at {one.Clock.Face}, none made: {alive} patrol machines are alive, the most is {PatrolCap}"); ownPendN = 0; drawKind = null; return 0; }
            // on the way here a stronger thing may have come, or the players may have left the one that drew them. A player's own place is taken now, once
            if (Signal(partFirst, out var nk, out var na) && (drawKind == null || drawKind == Himself || nk.N(S).strength > drawKind.N(S).strength || !NearestOf(drawAt, out _, out float left) || left > S.drawReachM)) { drawKind = nk; drawAt = na; }
            if (drawKind == null || !NearestOf(drawAt, out var who, out _) || !RingPlace(who.position, out var at))
            {
                ownPendN = n; ownPendT = Time.time + 2f;
                if (!ownPendSaid) { ownPendSaid = true; OwnHeld++; Debug.Log($"CW patrol rule: a visit is due at {one.Clock.Face}, HELD: no place {S.routeFarM * 0.7f:0} to {S.routeFarM * 1.15f:0} m from the player that no player sees and that is on the fine ground; asked again every 2 s"); }
                return 0;
            }
            ownPendN = 0; ownPendSaid = false; LastSpawnAt = at; var toward = Flat(drawAt - at); toward = toward.sqrMagnitude > 0.01f ? toward.normalized : Vector3.forward;
            int made = Swarm.SpawnGroup(at, toward, want, SwarmRig.Shape.Line); Spawned += made; Left = false; Life.Lost = false; UnmarkWalkedOff(); cueDue = made > 0; hunt = Hunt.Out; DrawnBy = drawKind.Name; DrawnTo = drawAt;
            Debug.Log($"CW patrol rule: {made} of {n} appear at ({at.x:0}, {at.z:0}), {Flat(at - who.position).magnitude:0} m from the player nearest to {drawKind.Place} ({drawAt.x:0}, {drawAt.z:0}), {Flat(at - drawAt).magnitude:0} m to walk; drawn by {drawKind.Name}; {alive + made} patrol machines alive (clock {one.Clock.Face})");
            return made;
        }
        bool RingPlace(Vector3 him, out Vector3 at)
        {
            var g = r.T.Ground; float lo = S.routeFarM * 0.7f, hi = S.routeFarM * 1.15f, a0 = (r.T.Seed * 53 + Spawned * 97) % 360;
            for (int ring = 0; ring < 3; ring++) for (int a = 0; a < 16; a++)
            {
                var c = him + Quaternion.Euler(0f, a0 + a * 22.5f, 0f) * Vector3.forward * Mathf.Lerp(lo, hi, 0.25f + ring * 0.25f); if (!NearestOf(c, out _, out float d) || d < lo) continue;
                if (g != null && !(g.Contains(c.x - 6f, c.z - 6f) && g.Contains(c.x + 6f, c.z + 6f))) continue; c.y = G(c.x, c.z); if (SeenByAny(c) || UnderRock(c.x, c.z)) continue; at = c; return true;
            }
            at = him; return false;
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
            var want = near ? near.transform.position : outNow ? mapAt : r.SiteAt; if ((Swarm.Site - want).sqrMagnitude <= 1f) { Swarm.SiteStay(); return; }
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
