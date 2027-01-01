using System.Collections;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.Fire;
using GE.Survival.Loop.EditorTools;
using GE.Survival.One;
using GE.Survival.Snow;
using GE.Survival.Swarm;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Hud.EditorTools
{
    // NO-ENEMY-1, now the check of PATROL-PLAYER-1 (patrol.by_player; the director 1 Jan: "it didnt seem to come to my fire at all"). -hoSeed n, -hoPart places|walk, the rows from -mySwitches.
    //   places   he is put at places near and far from the wreck and at a sleeper, with and without a fire of his, one part of the night each. A patrol must be made out of his sight round him,
    //            go to what drew it, be heard from a machine, with the machines' map round what they search. Last, a fire on the sleeper's own fire place: the raid must come as before
    //   walk     one whole night (10 minutes) he walks like a person: legs of about 60 m in a wandering line, a rest now and then, no fire, no light, no shot. They must meet him. The moves of the map are counted
    //   With patrol.by_player OFF, places asks the first two only, and for the old way: they go to the wreck, and none is made while he is at a sleeper.
    // Nothing of the patrol is touched and no machine is made here. Between two places the machines alive are taken away; his health is kept; he never fights.
    public static partial class HudGate
    {
        static string enemyPart;
        public static void NoEnemy()
        {
            string Arg(string n) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
            enemyPart = Arg("-hoPart") ?? "places"; int seed = int.TryParse(Arg("-hoSeed"), out int s) ? s : 1;
            UnityEditor.AssetDatabase.LoadAssetAtPath<GE.Survival.Terrain.TerrainSettings>(LandAsset).seed = hullSeed = seed;
            EditorSceneManager.OpenScene(SleeperStart.LoopScene); SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1"); GateRun.Begin(); mostS = 2700;
            Begin("no_enemy.txt", RunWindowBites());
        }

        static IEnumerator EnemyAsked(CrashWatchPatrol pat)
        {
            var r = CrashWatchRig.I; var S = r.S; bool rule = CrashWatchPatrol.ByPlayer; O.Snow.SetWeatherNow(WeatherKind.Clear);
            Log($"   --   seed {r.T.Seed}, {enemyPart}; patrol.by_player {rule}, patrol search {CrashWatchPatrol.SearchOn}, forest sight {CrashWatchPatrol.ForestSight}: sight {S.sightDayM:0} m by day and {S.sightNightM:0} at night, in the forest {S.sightForestDayM:0} and {S.sightForestNightM:0}; visits a night {S.nightVisits}; enemy.map_read_ms {pat.Swarm.settings.siteReadMs}");
            Say(S.sightDayM == 35f && S.sightNightM == 18f && S.sightForestDayM == 20f && S.sightForestNightM == 10f && CrashWatchPatrol.ForestSight, "the sight numbers are his: 35 and 18 m outside, 20 and 10 m in the forest");
            Say(CrashWatchPatrol.SearchOn && S.ownJobOn, "crash.patrol_search is on (the rule works only with it)");
            if (enemyPart == "walk") yield return NightWalk(pat); else yield return Places(pat);
            keepWell = false; CursorGate.Driven = false; GateInput.End(); Say(errors.Count == 0, $"errors logged: {errors.Count} {(errors.Count > 0 ? errors[0] : "")}");
        }

        /// <summary>The start of this part of the night, always a new one: midday comes first</summary>
        static IEnumerator PartTo(int part)
        {
            var c = O.DaySettings.clock; var S = CrashWatchRig.I.S; O.Clock.Set(DayClock.DayS(c) * 0.5f); yield return Kept(0.5);
            float h = S.startHour + part * 12f / Mathf.Max(1, S.nightVisits) + 0.05f; O.Clock.Set(DayClock.DayS(c) + Mathf.Repeat(h - 19f, 24f) / 12f * DayClock.NightS(c));
        }
        /// <summary>The lowest even place this far from the wreck, dry, read from this world</summary>
        static Vector3 PlaceOff(float m)
        {
            var r = CrashWatchRig.I; var g = O.Valley.Ground; var best = r.SiteAt; float low = float.MaxValue;
            for (int a = 0; a < 360; a += 10)
            {
                var p = r.SiteAt + Quaternion.Euler(0f, a, 0f) * Vector3.forward * m; float y = r.GroundY(p.x, p.z), rise = 0f; if (g.Contains(p.x, p.z) && g.WaterDepth(p.x, p.z) > 0.05f) continue;
                for (int b = 0; b < 360; b += 90) { var q = p + Quaternion.Euler(0f, b, 0f) * Vector3.forward * 3f; rise = Mathf.Max(rise, Mathf.Abs(r.GroundY(q.x, q.z) - y)); }
                if (rise > 1f || y >= low) continue; low = y; best = new Vector3(p.x, y, p.z);
            }
            return best;
        }
        static int TakeOut(CrashWatchPatrol pat) { var sw = pat.Swarm; int n = 0; if (sw) for (int k = 0; k < sw.Count; k++) if (sw.IsAlive(k)) { sw.Remove(k); n++; } return n; }

        // what one place asks: Him, Fire = they must come, drawn by that; Wreck, None = the old way (the switch off); Raid; Print = written down only
        enum Ask { Him, Fire, Wreck, None, Raid, Print }
        static IEnumerator Place(string name, Vector3 at, Vector3? fireAt, float seconds, Ask ask, SwarmSleeper sl)
        {
            var r = CrashWatchRig.I; var pat = CrashWatchPatrol.I; var S = r.S; at.y = r.GroundY(at.x, at.z); string nm = name.Split(',')[0];
            O.Move.Place(at + Vector3.up * 0.3f, 0f); yield return Kept(3); at = O.Valley.Player.transform.position; at.y = r.GroundY(at.x, at.z); O.Move.Place(at + Vector3.up * 0.2f, 0f);
            WoodPiece[] logs = null; var fire = at; if (fireAt != null) { fire = fireAt.Value; fire.y = r.GroundY(fire.x, fire.z); logs = SootFire(fire); }
            int cues0 = pat.Cues, made0 = pat.Spawned, saw0 = pat.OwnSaw, found0 = pat.SearchFound, gone0 = pat.OwnRemoved, moves0 = pat.Swarm.SiteMoves, most = 0, raid = 0;
            float nearHim = 999f, nearGoal = 999f, t0 = Time.time, next = 0f, madeT = -1f, ringT = -1f, doneT = -1f, startM = 0f, ringOffMapS = 0f; bool seenStart = false, mapThere = false; string by = ""; var to = Vector3.zero;
            Log($"   --   {name}: he stands {FlatM(at, r.SiteAt):0} m from the wreck{(sl ? $", {FlatM(at, sl.transform.position):0} m from the sleeper" : "")}, in the forest {pat.InWoods(at)}, clock {O.Clock.Face}");
            while (Time.time - t0 < seconds && !(doneT >= 0f && Time.time - doneT > 20f))
            {
                Keep(); if (logs != null) Feed(logs); yield return null; var me = O.Valley.Player.transform.position; var sw = pat.Swarm; int alive = 0, ofRaid = 0; float him = 999f; string doing = "";
                if (madeT < 0f && pat.Spawned > made0) { madeT = Time.time; startM = FlatM(pat.LastSpawnAt, me); by = pat.DrawnBy; to = pat.DrawnTo; }
                for (int k = 0; k < sw.Count; k++) if (sw.IsAlive(k)) { alive++; if (sw.FromRaid[k]) ofRaid++; var p = sw.Pos[k]; float d = FlatM(p, me); if (d < him) { him = d; doing = $"{sw.Doing[k]}{(sw.InWindowPub(p) ? "" : ", off the map")}"; } if (madeT >= 0f && !sw.FromRaid[k]) nearGoal = Mathf.Min(nearGoal, FlatM(p, pat.RingAt)); }
                most = Mathf.Max(most, alive); raid = Mathf.Max(raid, ofRaid); nearHim = Mathf.Min(nearHim, him); bool ring = madeT >= 0f && alive > 0 && pat.HuntNow == "Ring"; if (ring && ringT < 0f) ringT = Time.time;
                bool on = sw.InWindowPub(pat.RingAt) && !sw.SiteReading; if (ring && on) mapThere = true; if (ring && !on) ringOffMapS += Time.deltaTime;
                if (doneT < 0f && (ask == Ask.Him || ask == Ask.Fire) && ringT >= 0f && pat.Cues > cues0 && mapThere) doneT = Time.time;
                if (Time.time - t0 < next) continue; next += 15f;
                Log($"          {nm} {Time.time - t0:0} s, {O.Clock.Face}: {alive} alive ({ofRaid} of a raid), {pat.HuntNow}, aside {pat.Aside}, the map {FlatM(sw.Site, r.SiteAt):0} m from the wreck{(sl ? $" and {FlatM(sw.Site, sl.transform.position):0} m from the sleeper" : "")}{(sw.SiteReading ? ", a new one is being read" : "")}{(alive > 0 ? $"; they search at a place {FlatM(pat.RingAt, me):0} m from him, {FlatM(pat.RingAt, r.SiteAt):0} m from the wreck; nearest {him:0} m from him, {doing}" : "")}");
            }
            Log($"   ==   {name}: made {pat.Spawned - made0}{(madeT >= 0f ? $" after {madeT - t0:0} s, {startM:0} m from him, drawn by '{by}'" : "")}; they circle after {(ringT >= 0f ? $"{ringT - t0:0} s" : "-")}; most alive {most}, of a raid {raid}; nearest to him {nearHim:0} m; heard {pat.Cues - cues0} time(s){(CrashWatchPatrol.ByPlayer && pat.Cues > cues0 ? $", {pat.CueHisM:0} m from him, {pat.CueGapM:0} m from the machine" : "")}; began to notice him {pat.OwnSaw - saw0}, found him {pat.SearchFound - found0}, taken away unseen {pat.OwnRemoved - gone0}; the map moved {pat.Swarm.SiteMoves - moves0} time(s), {ringOffMapS:0.0} s of circling without it");
            if (ask == Ask.Him || ask == Ask.Fire)
            {
                var goal = ask == Ask.Him ? at : fire; Say(madeT >= 0f, $"{nm}: a patrol is made"); Say(madeT >= 0f && startM >= S.routeFarM * 0.7f - 3f && startM <= S.routeFarM * 1.15f + 3f, $"{nm}: it starts {S.routeFarM * 0.7f:0} to {S.routeFarM * 1.15f:0} m from him ({startM:0} m)");
                Say(madeT >= 0f && by == (ask == Ask.Him ? CrashWatchPatrol.Himself.Name : CrashWatchPatrol.Fire.Name) && FlatM(to, goal) < 4f, $"{nm}: it is drawn by {(ask == Ask.Him ? "himself" : "his fire")} ('{by}', {FlatM(to, goal):0} m from there)");
                Say(ringT >= 0f && nearGoal < S.searchCircleM * 1.5f, $"{nm}: they come and search there (nearest {nearGoal:0} m)"); Say(pat.Cues == cues0 + 1 && pat.CueGapM == 0f && pat.CueHisM <= S.cueAtM, $"{nm}: it is heard once, from a machine, within {S.cueAtM:0} m of him"); Say(mapThere, $"{nm}: what they search lies on the machines' map");
            }
            else if (ask == Ask.Wreck) Say(madeT >= 0f && FlatM(pat.RingAt, r.SiteAt) < 60f && by == "", $"{nm}, the switch off: they are sent to the wreck, as today");
            else if (ask == Ask.None) Say(madeT < 0f, $"{nm}, the switch off: none is made while he is at the sleeper, as today");
            else if (ask == Ask.Raid) Say(raid > 5 && sl && FlatM(pat.Swarm.Site, sl.transform.position) < 1f, $"{nm}: the raid comes ({raid} alive at most) and the map is the sleeper's");
            if (logs != null) foreach (var l in logs) Wood.W.Pieces.Remove(l);
        }

        static IEnumerator Places(CrashWatchPatrol pat)
        {
            var r = CrashWatchRig.I; yield return Until(() => CrashWatchSleepers.Made.Count > 0, 60);
            SwarmSleeper sl = null; foreach (var s in CrashWatchSleepers.Made) if (s && !s.Taken && (!sl || FlatM(s.transform.position, r.SiteAt) < FlatM(sl.transform.position, r.SiteAt))) sl = s;
            Say(sl, "a sleeper stands in this world"); if (!sl) yield break; var sp = sl.transform.position; var f = sl.transform.forward; var off = sp - r.SiteAt; off.y = 0f; var from = sp + off.normalized * 125f; bool rule = CrashWatchPatrol.ByPlayer; const float Most = 185f; // a part of the night is 200 s
            IEnumerator Next(int part) { int n = TakeOut(pat); if (n > 0) Log($"   --   the check takes {n} machine(s) away before the next place"); yield return PartTo(part); }
            yield return Next(1); yield return Place("A1, 125 m from the sleeper, no fire", from, null, Most, rule ? Ask.Him : Ask.Wreck, sl);
            yield return Place("A2, he goes to the sleeper while they are about, no fire", sp + f * 7f, null, 45f, Ask.Print, sl);
            yield return Next(2); yield return Place("B1, at the sleeper as the part of the night begins, no fire", sp + f * 7f, null, Most, rule ? Ask.Him : Ask.None, sl);
            yield return Place("B2, he goes 125 m from the sleeper", from, null, 45f, Ask.Print, sl); if (!rule) yield break;
            yield return Next(0); yield return Place("C, a fire 15 m from the sleeper", sp + f * 17f, sp + f * 15f, Most, Ask.Fire, sl);
            int i = 1; foreach (float m in new[] { 200f, 100f, 25f }) { var p = PlaceOff(m); yield return Next(i % 3); yield return Place($"{"DEFG"[i++]}, a fire {m:0} m from the wreck", p, p + Vector3.forward * 1.8f, Most, Ask.Fire, null); }
            yield return Next(1); yield return Place("D, a fire on the sleeper's own fire place", sl.FireSpot + f * 2f, sl.FireSpot, 260f, Ask.Raid, sl); // last: a raid runs on
        }

        // ---- he walks like a person, one whole night ----
        static IEnumerator NightWalk(CrashWatchPatrol pat)
        {
            var r = CrashWatchRig.I; var S = r.S; var sw = pat.Swarm; var g = O.Valley.Ground; var he = O.Valley.Player.transform; var rnd = new System.Random(r.T.Seed * 131 + 7);
            bool Good(Vector3 a, Vector3 p) { if (!g.Contains(p.x, p.z)) return false; for (int i = 1; i <= 6; i++) { var q = Vector3.Lerp(a, p, i / 6f); var b = Vector3.Lerp(a, p, (i - 1) / 6f); if (!g.Contains(q.x, q.z) || g.WaterDepth(q.x, q.z) > 0.05f || Mathf.Abs(r.GroundY(q.x, q.z) - r.GroundY(b.x, b.z)) > FlatM(q, b) * 0.5f) return false; } return true; }
            var s0 = PlaceOff(60f); O.Move.Place(s0 + Vector3.up * 0.3f, 0f); yield return Kept(4); TakeOut(pat); yield return PartTo(0); float head = Mathf.Atan2(s0.x - r.SiteAt.x, s0.z - r.SiteAt.z) * Mathf.Rad2Deg;
            int made = pat.Spawned, cues0 = pat.Cues, saw0 = pat.OwnSaw, found0 = pat.SearchFound, lost0 = pat.SearchLost, b0 = pat.BuildingSearches, moves0 = sw.SiteMoves, overs0 = sw.SoonOvers, forced0 = sw.SoonForced, rush0 = sw.SoonRushes, made0 = made, visits = 0, met = 0, legs = 0, moves = moves0, readFrames = 0; float near = 999f, nearAll = 999f, t0 = Time.time, walked = 0f, worstRead = 0f, worst = 0f, readMs = 0f; var last = he.position; bool open = false, moving = false; IEnumerator leg = null; float rest = 0f;
            void Close() { if (!open) return; open = false; if (near <= S.cueAtM) met++; Log($"   ==   visit {visits}: the nearest any came to him {near:0} m"); }
            while (Time.time - t0 < 600f)
            {
                Keep();
                if (leg == null && Time.time >= rest)
                {
                    var me = he.position; Vector3 to = me; for (int i = 0; i < 24 && to == me; i++) { float a = head + ((float)rnd.NextDouble() - 0.5f) * (70f + i * 12f); var p = me + Quaternion.Euler(0f, a, 0f) * Vector3.forward * (45f + (float)rnd.NextDouble() * 30f); if (Good(me, p)) { to = p; head = a; } }
                    if (to == me) { head += 90f; rest = Time.time + 0.5f; } else { leg = GateInput.WalkTo(O.Valley.Camera, he, to, 2f, 45f, 12f); legs++; }
                }
                moving = leg != null; if (moving && !leg.MoveNext()) { leg = null; if (legs % 3 == 0) rest = Time.time + 12f; }
                if (leg != null) yield return leg.Current; else yield return null;
                float d = FlatM(he.position, last); if (d < 3f) walked += d; last = he.position; float ms = Time.unscaledDeltaTime * 1000f; if (sw.SiteReading) { readFrames++; worstRead = Mathf.Max(worstRead, ms); } else worst = Mathf.Max(worst, ms);
                if (pat.Spawned > made) { Close(); open = true; visits++; near = 999f; Log($"   --   visit {visits}, {Time.time - t0:0} s, {O.Clock.Face}: {pat.Spawned - made} made {FlatM(pat.LastSpawnAt, he.position):0} m from him, drawn by '{pat.DrawnBy}' {FlatM(pat.DrawnTo, he.position):0} m from him"); made = pat.Spawned; }
                for (int k = 0; k < sw.Count; k++) if (sw.IsAlive(k)) near = Mathf.Min(near, FlatM(sw.Pos[k], he.position)); nearAll = Mathf.Min(nearAll, near);
                if (sw.SiteMoves != moves) { moves = sw.SiteMoves; readMs += (float)sw.SoonMs; Log($"   --   {Time.time - t0:0} s: the map moved, now {FlatM(sw.Site, he.position):0} m from him and {FlatM(sw.Site, r.SiteAt):0} m from the wreck ({pat.HuntNow}); {sw.SiteNote}"); }
            }
            GateInput.Hold(UnityEngine.InputSystem.Key.W, false); Close();
            Log($"   ==   the walk: {walked:0} m in {legs} legs and 600 s, he ends {FlatM(he.position, r.SiteAt):0} m from the wreck; visits {visits}, machines {made - made0}; heard {pat.Cues - cues0} time(s); began to notice him {pat.OwnSaw - saw0}, found him {pat.SearchFound - found0}, lost him {pat.SearchLost - lost0}; buildings searched {pat.BuildingSearches - b0}");
            Log($"   ==   THE MAP in 600 s: moved {sw.SiteMoves - moves0} times, {readMs:0} ms of reading in {readFrames} frames; started over {sw.SoonOvers - overs0}, finished for a raid {sw.SoonRushes - rush0}, for too many changes {sw.SoonForced - forced0}; the longest frame while it read {worstRead:0} ms, otherwise {worst:0} ms");
            Say(walked > 400f, $"he walked ({walked:0} m)"); Say(visits >= 2, $"patrols came in this night ({visits} of {S.nightVisits})"); Say(met > 0, $"they met him: {met} of {visits} visits came within {S.cueAtM:0} m (nearest {nearAll:0} m)"); Say(pat.Cues > cues0, "he heard them"); Say(sw.SoonForced == forced0, "no reading was finished in one frame for too many changes");
        }
    }
}
