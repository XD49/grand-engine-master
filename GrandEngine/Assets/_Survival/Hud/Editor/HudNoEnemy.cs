using System.Collections;
using System.Collections.Generic;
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
            int visits0 = pat.Visits; noWayStood = 0; if (enemyPart == "starts") yield return Starts(pat); else if (enemyPart == "walk") yield return NightWalk(pat); else yield return Places(pat);
            if (enemyPart != "starts") { int vis = pat.Visits - visits0; string hs = $"{pat.StartsNoWay} of {vis} visits held because no place had a way; {pat.StartSpreads} spreads, the last {pat.StartSpreadMs:0.0} ms; {noWayStood} machine(s) stood over 20 s without a way"; Log($"   ==   enemy.start_has_way {CrashWatchPatrol.StartHasWay}: {hs}"); if (CrashWatchPatrol.StartHasWay) { Say(noWayStood == 0, "start_has_way on: no machine stood over 20 s without a way"); Say(pat.StartsNoWay * 3 <= vis, $"start_has_way on: not more than a third of the visits is held ({pat.StartsNoWay} of {vis})"); } }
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

        static float FireKw(Vector3 at) { float kw = 0f; foreach (var g in Wood.W.Groups) if (FlatM(g.At, at) < 2f) kw += g.Kw; return kw; }
        /// <summary>He is put down far away: held at the land's own height until the fine ground there stands still and is solid, as CrashWatchRig's own jump does it. Without this he fell 79 m</summary>
        static IEnumerator SetPieceDown(Vector3 at, string nm)
        {
            var w = O.Valley.Player; var r = CrashWatchRig.I; w.enabled = false; float t0 = Time.time, last = float.NaN; int steady = 0, n = 0;
            while (Time.time - t0 < 30f || n < 90)
            {
                w.Teleport(new Vector3(at.x, r.GroundY(at.x, at.z) + 0.3f, at.z), 0f); Keep(); yield return null; n++; float h = w.SupportHeight(at.x, at.z); steady = !float.IsNaN(last) && Mathf.Abs(h - last) < 0.005f ? steady + 1 : 0; last = h;
                if (n >= 30 && steady >= 30 && O.Valley.Ground.Contains(at.x, at.z) && Physics.Raycast(new Vector3(at.x, h + 6f, at.z), Vector3.down, 12f, ~0, QueryTriggerInteraction.Ignore)) break;
            }
            w.enabled = true; O.Move.Place(new Vector3(at.x, last, at.z), 0f); yield return Kept(2); var p = w.transform.position;
            Log($"   --   {nm}: the land lay there after {Time.time - t0:0} s; he stands {Mathf.Abs(p.y - r.GroundY(p.x, p.z)) * 100f:0} cm from the ground");
        }

        // ---- a machine that stands still on its way: its cell, whether a way reaches it, and how far the way reaches. Read only ----
        static readonly System.Collections.Generic.Dictionary<int, (Vector3 at, float t, bool said)> stood = new(); static bool stoodMap;
        static object Inside(object o, string name) => o?.GetType().GetField(name, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public)?.GetValue(o);
        static void Standing(CrashWatchPatrol pat, string nm)
        {
            var sw = pat.Swarm; RowWatch(sw); if (!sw || sw.SiteReading) return; WayLook(pat, sw, nm);
            for (int k = 0; k < sw.Count; k++)
            {
                if (!sw.IsAlive(k) || sw.FromRaid[k]) { stood.Remove(k); continue; }
                var p = sw.Pos[k]; if (!stood.TryGetValue(k, out var e) || FlatM(e.at, p) > 1f) { stood[k] = (p, Time.time, false); continue; }
                if (e.said || Time.time - e.t < 20f || FlatM(p, pat.RingAt) < 25f || FlatM(p, O.Valley.Player.transform.position) < 3f) continue; stood[k] = (e.at, e.t, true); if (sw.InWindowPub(p) && !sw.Reachable(p)) noWayStood++;
                var flow = sw.FlowAt(p); var g = pat.RingAt;
                Log($"   !!   {nm}: machine {k} STANDS STILL over 20 s at ({p.x:0.0}, {p.z:0.0}), {FlatM(p, g):0} m from its goal ({g.x:0.0}, {g.z:0.0}), {pat.HuntNow}; {sw.FlowNote(k)}; the way there points ({flow.x:0.00}, {flow.y:0.00}); own goal {sw.HasRunTo[k]} ({sw.RunTo[k].x:0.0}, {sw.RunTo[k].z:0.0}), turned away {sw.Leaving[k]}; the swarm's goal ({sw.Target.x:0.0}, {sw.Target.z:0.0}); cut off from the map's edge {sw.CutOff(p)}, without a way now {sw.StuckNow}");
                if (!stoodMap) MapTell(pat, nm);
            }
        }
        static int noWayStood;
        // ---- how often is a patrol made where it has no way: every place round the wreck he could be at, asked of the game's own choice, no patrol made ----
        static IEnumerator Starts(CrashWatchPatrol pat)
        {
            var r = CrashWatchRig.I; var S = r.S; var bf = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public; var T = typeof(CrashWatchPatrol); bool was = CrashWatchPatrol.StartHasWay;
            yield return SetPieceDown(r.SiteAt, "starts"); if (!pat.Swarm) T.GetMethod("MakeSwarm", bf).Invoke(pat, null); float t0 = Time.time; while (Time.time - t0 < 30f && !(pat.Swarm.FlowReady && FlatM(pat.Swarm.Site, r.SiteAt) < 1f)) { Keep(); yield return null; }
            var old = T.GetMethod("OwnSpawnPlace", bf); var ring = T.GetMethod("RingPlace", bf); var closed = T.GetMethod("Blocked", bf); var wreck = (Vector3)T.GetMethod("Wreck", bf).Invoke(pat, null); var sw = pat.Swarm; int routes = CrashWatchPatrol.Routes.Length;
            Say(old != null && ring != null && sw.FlowReady, "the game's two choices can be asked, and the real map round the wreck is whole"); if (old == null || ring == null) yield break;
            Log($"   --   he stands at the wreck; what his screen shows from there is left out as the game does; what draws a patrol today is the crash at ({wreck.x:0}, {wreck.z:0}), with patrol.by_player he himself");
            int mapOpen = 0, mapWay = 0, wrongYes = 0, wrongNo = 0; // the spread against the real map's own ways, a look every 2 m
            for (float z = -62f; z <= 62f; z += 2f) for (float x = -62f; x <= 62f; x += 2f) { var p = sw.Site + new Vector3(x, 0f, z); if ((bool)closed.Invoke(pat, new object[] { p })) continue; mapOpen++; bool real = sw.Reachable(p), mine = pat.HasWay(p, sw.Target, r.SiteAt); if (real) mapWay++; if (mine && !real) wrongYes++; if (!mine && real) wrongNo++; }
            Log($"   ==   the spread against the real map ({mapOpen} open places 2 m apart, {mapWay} with a way): says way where the map has none {wrongYes}, says none where the map has one {wrongNo}; the spread took {pat.StartSpreadMs:0.0} ms"); Say(wrongNo <= mapOpen / 100 && wrongYes <= mapOpen / 20, "the spread says what the real map says (1 % and 5 % allowed: walls and steel are not asked)"); yield return null;
            int allN = 0, allMid = 0, allCut = 0, allHeld = 0, allHn = 0, allHmid = 0, allHcut = 0, allHheld = 0;
            foreach (float m in new[] { 0f, 25f, 50f, 75f, 100f, 125f })
            {
                int n = 0, mid = 0, cut = 0, none = 0, held = 0, hn = 0, hmid = 0, hcut = 0, hnone = 0, hheld = 0;
                for (int a = 0; a < (m == 0f ? 1 : 16); a++)
                {
                    var me = r.SiteAt + Quaternion.Euler(0f, a * 22.5f, 0f) * Vector3.forward * m; me.y = r.GroundY(me.x, me.z); if (O.Valley.Ground.WaterDepth(me.x, me.z) > 0.3f) continue; Keep();
                    for (int q = 0; q < routes; q++)
                    {
                        object[] A() => new object[] { q, me, null, null }; var x = A(); CrashWatchPatrol.StartHasWay = false; bool ok = (bool)old.Invoke(pat, x); n++; if (!ok) { none++; continue; }
                        var at = (Vector3)x[2]; if (!pat.HasWay(at, pat.OldGoal(at), r.SiteAt)) mid++; if (pat.HasWays(at, pat.OldGoal(at), r.SiteAt)) continue; cut++; x = A(); CrashWatchPatrol.StartHasWay = true; if (!(bool)old.Invoke(pat, x)) held++;
                    }
                    { object[] x = { me, me, null }; CrashWatchPatrol.StartHasWay = false; bool ok = (bool)ring.Invoke(pat, x); hn++; if (!ok) hnone++; else if (!pat.HasWays((Vector3)x[2], me, me)) { if (!pat.HasWay((Vector3)x[2], me, me)) hmid++; hcut++; x = new object[] { me, me, null }; CrashWatchPatrol.StartHasWay = true; if (!(bool)ring.Invoke(pat, x)) hheld++; } }
                    yield return null;
                }
                allN += n - none; allMid += mid; allCut += cut; allHeld += held; allHn += hn - hnone; allHmid += hmid; allHcut += hcut; allHheld += hheld;
                Log($"   ==   he is {m:0} m from the wreck: TODAY, of {n - none} starts cut off from what draws them: the middle alone {mid}, with the sides {cut}; with start_has_way {held} of these visits are held. patrol.by_player, drawn by him, of {hn - hnone}: the middle alone {hmid}, with the sides {hcut}, held {hheld}. No start at all {none} and {hnone}");
            }
            CrashWatchPatrol.StartHasWay = was; float P(int a, int of) => 100f * a / Mathf.Max(1, of);
            Log($"   ==   ALL places within 125 m of the wreck, seed {r.T.Seed}, the fan-out at most {sw.FanMostDeg:0} degrees: TODAY {allN} starts, cut off the middle alone {allMid} ({P(allMid, allN):0} %), with the sides {allCut} ({P(allCut, allN):0} %), held {allHeld} ({P(allHeld, allN):0} %); patrol.by_player {allHn} starts, the middle alone {allHmid} ({P(allHmid, allHn):0} %), with the sides {allHcut} ({P(allHcut, allHn):0} %), held {allHheld} ({P(allHheld, allHn):0} %)");
            Say(allHeld * 3 <= allN, "not more than a third of today's visits are held by start_has_way"); Say(allHheld * 3 <= allHn, "not more than a third of the visits of patrol.by_player are held by it"); Say(allN > 0, "starts were counted"); yield return null; HisWays(r);
        }
        // ---- can he walk from the crash to a sleeper: the land alone (no wreck, no rocks, no snow), squares of 2 m, 8 ways on; no step up or down steeper than the limit. The gentlest way is the one
        // with the lowest limit that gets there; its length is the shortest under that limit. Without lake ice if there is one, else over it. His own top: walking, and on his hands (MoveSettings.climb)
        static void HisWays(CrashWatchRig r)
        {
            var c = O.Move.Settings.climb; float top = Mathf.Max(O.Move.Settings.slope.walkCapDeg, c.handsToDeg), hands = c.handsFromDeg; var spots = CrashWatchSleepers.Spots; const float M = 2f; var g = r.T.Gen; var clock = System.Diagnostics.Stopwatch.StartNew();
            float half = 150f; foreach (var s in spots) half = Mathf.Max(half, Mathf.Abs(s.At.x - r.SpawnAt.x) + 150f, Mathf.Abs(s.At.z - r.SpawnAt.z) + 150f); int n = Mathf.CeilToInt(half * 2f / M); float ox = r.SpawnAt.x - half, oz = r.SpawnAt.z - half;
            var h = new float[n * n]; var ice = new bool[n * n]; System.Threading.Tasks.Parallel.For(0, n, z => { for (int x = 0; x < n; x++) { float px = ox + (x + 0.5f) * M, pz = oz + (z + 0.5f) * M; h[z * n + x] = g.Height(px, pz); ice[z * n + x] = g.Info(px, pz, 8f).WaterDist < 1f; } });
            int Cell(Vector3 p) => Mathf.Clamp((int)((p.z - oz) / M), 0, n - 1) * n + Mathf.Clamp((int)((p.x - ox) / M), 0, n - 1); int from = Cell(r.SpawnAt), found = 0; var says = new string[spots.Count]; var limits = new List<float>(); for (float d = 10f; d < top; d += 5f) limits.Add(d); if (hands < top) limits.Add(hands); limits.Add(top); limits.Sort();
            foreach (bool overIce in new[] { false, true }) foreach (float deg in limits)
            {
                if (found == spots.Count) break; float tan = Mathf.Tan(deg * Mathf.Deg2Rad); var len = new int[n * n]; for (int i = 0; i < len.Length; i++) len[i] = int.MaxValue; var turn = new Queue<int>[16]; for (int i = 0; i < 16; i++) turn[i] = new Queue<int>(); len[from] = 0; turn[0].Enqueue(from); // lengths in tenths of a square: 10 on, 14 across
                for (int now = 0, empty = 0; empty < 16; now++)
                {
                    var q = turn[now & 15]; if (q.Count == 0) { empty++; continue; } empty = 0;
                    while (q.Count > 0) { int i = q.Dequeue(); if (len[i] != now) continue; int x = i % n, z = i / n; for (int dz = -1; dz <= 1; dz++) for (int dx = -1; dx <= 1; dx++) { int X = x + dx, Z = z + dz; if ((dx == 0 && dz == 0) || X < 0 || Z < 0 || X >= n || Z >= n) continue; int j = Z * n + X, w = dx != 0 && dz != 0 ? 14 : 10; if ((ice[j] && !overIce) || Mathf.Abs(h[j] - h[i]) > tan * M * w * 0.1f || now + w >= len[j]) continue; len[j] = now + w; turn[(now + w) & 15].Enqueue(j); } }
                }
                for (int k = 0; k < spots.Count; k++) if (says[k] == null && len[Cell(spots[k].At)] != int.MaxValue) { found++; says[k] = $"{len[Cell(spots[k].At)] * 0.1f * M:0} m long, nothing over {deg:0} degrees{(deg > hands ? " (on his hands in places)" : "")}{(overIce ? ", over lake ice" : ", no lake ice")}"; }
            }
            for (int k = 0; k < spots.Count; k++) Log($"   ==   HIS WAY to sleeper place {k + 1}, {FlatM(spots[k].At, r.SpawnAt):0} m off in a straight line: {says[k] ?? $"NONE up to {top:0} degrees"}"); Log($"   ==   his ways, seed {r.T.Seed}: {found} of {spots.Count} places have one; {n} x {n} squares, {clock.ElapsedMilliseconds} ms; the land alone, rocks, the wreck and deep snow are not asked");
            Say(found > 0, "a way he can walk leads from the crash to at least one sleeper");
        }
        static float placeT, wayT; static int wayN; static string wayLeast = ""; static float wayLeastPart = 2f;
        // once a second: does the finished way reach the open ground? The first time it leaves more than a sixth of it, the map is printed at once
        static void WayLook(CrashWatchPatrol pat, SwarmRig sw, string nm)
        {
            if (Time.time < wayT) return; wayT = Time.time + 1f; var main = Inside(sw, "main"); if (main == null || (int)Inside(main, "phase") != 0) return; var built = (Vector2Int)Inside(main, "Built"); if (built.x < 0) return;
            var cost = Inside(main, "Cost") as int[]; var open = Inside(sw, "open") as byte[]; if (cost == null || open == null || cost.Length != open.Length) return; int op = 0, re = 0; for (int i = 0; i < open.Length; i++) if (open[i] != 0) { op++; if (cost[i] != int.MaxValue) re++; }
            wayN++; float part = re / (float)Mathf.Max(1, op); if (part < wayLeastPart) { wayLeastPart = part; wayLeast = $"{re} of {op} open cells, {Time.time - placeT:0} s in, the map round ({sw.Site.x:0.0}, {sw.Site.z:0.0})"; }
            if (part > 0.83f || stoodMap) return; Log($"   !!   {nm}: {Time.time - placeT:0} s in THE WAY DOES NOT REACH {op - re} of {op} open cells; patrol.by_player {CrashWatchPatrol.ByPlayer}"); MapTell(pat, nm);
        }
        static void WayEnd(string nm) { Log($"   --   {nm}: the finished way was looked at {wayN} times; the least it reached: {(wayLeast == "" ? "no finished way" : wayLeast)}"); wayN = 0; wayLeast = ""; wayLeastPart = 2f; }
        static void MapTell(CrashWatchPatrol pat, string nm)
        {
            stoodMap = true; var sw = pat.Swarm; var g = pat.RingAt;
            {
                var main = Inside(sw, "main"); var cost = Inside(main, "Cost") as int[]; var open = Inside(sw, "open") as byte[]; var hgt = Inside(sw, "hgt") as float[]; if (cost == null || open == null || hgt == null) { Log("   !!   the map could not be read"); return; }
                int nx = (int)Inside(sw, "fnx"), nz = (int)Inside(sw, "fnz"); var o = (Vector2)Inside(sw, "fo"); float c = (float)Inside(sw, "fc"); var built = (Vector2Int)Inside(main, "Built");
                int Cell(Vector3 q) { int x = Mathf.FloorToInt((q.x - o.x) / c), z = Mathf.FloorToInt((q.z - o.y) / c); return x < 0 || z < 0 || x >= nx || z >= nz ? -1 : z * nx + x; }
                int opens = 0, reached = 0, edgeOpen = 0, edgeReached = 0; for (int i = 0; i < open.Length; i++) { bool op = open[i] != 0, re = cost[i] != int.MaxValue, ed = i % nx == 0 || i % nx == nx - 1 || i / nx == 0 || i / nx == nz - 1; if (op) opens++; if (re) reached++; if (ed && op) edgeOpen++; if (ed && re) edgeReached++; }
                int gc = Cell(g), bc = built.y * nx + built.x; bool bIn = built.x >= 0 && built.y >= 0 && built.x < nx && built.y < nz; var me = O.Valley.Player.transform.position;
                Log($"   !!   {nm}: THE MAP round ({sw.Site.x:0.0}, {sw.Site.z:0.0}), {nx} x {nz} cells: {opens} open; the way reaches {reached} of them, and {edgeReached} of {edgeOpen} open cells at the edge. The goal's own cell is {(gc < 0 ? "OFF THE MAP" : open[gc] != 0 ? "open" : "CLOSED")}; the way begins in cell {built}{(bIn ? $", {(open[bc] != 0 ? "open" : "CLOSED")}, {FlatM(new Vector3(o.x + (built.x + 0.5f) * c, 0f, o.y + (built.y + 0.5f) * c), g):0.0} m from the goal" : ", off the map")}. He stands at ({me.x:0.0}, {me.z:0.0})");
                Across(sw, nm, cost, open, hgt, nx, nz, o, c, gc); Rows(sw, nm, cost, open, hgt, nx, nz, o, c);
                Log("   !!   2 m a letter, north on top: . the way reaches it, o open but NO way, # closed, G goal, H he, M a machine");
                for (int z = nz - 2; z >= 0; z -= 2)
                {
                    var sb = new System.Text.StringBuilder("        ");
                    for (int x = 0; x < nx - 1; x += 2)
                    {
                        int re = 0, op = 0; char ch = ' '; for (int b = 0; b < 2; b++) for (int a = 0; a < 2; a++) { int i = (z + b) * nx + x + a; if (open[i] != 0) op++; if (cost[i] != int.MaxValue) re++; if (i == gc) ch = 'G'; else if (ch == ' ' && i == Cell(me)) ch = 'H'; for (int m = 0; m < sw.Count; m++) if (ch == ' ' && sw.IsAlive(m) && Cell(sw.Pos[m]) == i) ch = 'M'; }
                        sb.Append(ch != ' ' ? ch : re > 0 ? '.' : op > 0 ? 'o' : '#');
                    }
                    Log(sb.ToString());
                }
            }
        }

        // ---- when each row of the map was last read, and by what (watched from outside, a look a frame) ----
        static float[] rowT, newT, rowH; static string[] rowBy; static byte[] rowO; static int rowMoves = -1, rowWhole = -1, rowOvers, rowForced, rowRush, newAt; static Vector3 rowSite; static float[] rowArr;
        static void RowWatch(SwarmRig sw)
        {
            if (!sw) return; var hgt = Inside(sw, "hgt") as float[]; var open = Inside(sw, "open") as byte[]; if (hgt == null || open == null) return; int nx = (int)Inside(sw, "fnx"), nz = (int)Inside(sw, "fnz"); float now = Time.time;
            if (rowT == null || rowT.Length != nz || rowH.Length != hgt.Length) { rowT = new float[nz]; newT = new float[nz]; rowBy = new string[nz]; rowH = (float[])hgt.Clone(); rowO = (byte[])open.Clone(); for (int z = 0; z < nz; z++) { rowT[z] = now; rowBy[z] = "before the first look"; } rowMoves = sw.SiteMoves; rowWhole = sw.WholeReads; rowOvers = sw.SoonOvers; rowForced = sw.SoonForced; rowRush = sw.SoonRushes; newAt = 0; rowSite = sw.Site; }
            if (sw.SoonOvers != rowOvers) { rowOvers = sw.SoonOvers; Log($"   --   {now:0.0}: the reading of the new map was begun AGAIN after about {newAt} cells"); newAt = 0; }
            if (sw.SiteReading)
            {
                int next = (int)Inside(sw, "soonNext"); if (next < newAt) { Log($"   --   {now:0.0}: a reading begins at cell {next}; the one before had come to {newAt}"); newAt = 0; }
                if (newAt == 0) Log($"   --   {now:0.0}: a new map is being read, round ({sw.SiteWanted.x:0.0}, {sw.SiteWanted.z:0.0}); the land from ({O.Valley.Ground.Origin.x:0.0}, {O.Valley.Ground.Origin.y:0.0})"); for (int z = newAt / nx; z < nz && z * nx < next; z++) newT[z] = now; newAt = next;
            }
            bool moved = sw.SiteMoves != rowMoves, whole = sw.WholeReads != rowWhole, other = (sw.Site - rowSite).sqrMagnitude > 1e-4f;
            if (moved || whole || other)
            {
                string by = whole ? "whole, in one frame" : moved && newAt > 0 ? $"a little each frame{(sw.SoonForced != rowForced || sw.SoonRushes != rowRush ? ", the end in one frame" : "")}" : "the map was set up"; for (int z = 0; z < nz; z++) { rowBy[z] = by; rowT[z] = !whole && newAt > z * nx ? newT[z] : now; }
                Log($"   --   {now:0.0}: the map is round ({sw.Site.x:0.0}, {sw.Site.z:0.0}): {by}; {sw.SiteNote}"); rowMoves = sw.SiteMoves; rowWhole = sw.WholeReads; rowForced = sw.SoonForced; rowRush = sw.SoonRushes; rowSite = sw.Site; newAt = 0; System.Array.Copy(hgt, rowH, hgt.Length); System.Array.Copy(open, rowO, open.Length); return;
            }
            int rows = 0, cells = 0, z0 = -1, z1 = -1; float most = 0f;
            for (int z = 0; z < nz; z++) { int n = 0; for (int i = z * nx; i < (z + 1) * nx; i++) if (hgt[i] != rowH[i] || open[i] != rowO[i]) { n++; most = Mathf.Max(most, Mathf.Abs(hgt[i] - rowH[i])); rowH[i] = hgt[i]; rowO[i] = open[i]; } if (n == 0) continue; rows++; cells += n; if (z0 < 0) z0 = z; z1 = z; rowT[z] = now; rowBy[z] = $"{n} cells read again in place"; }
            if (rows > 3) Log($"   --   {now:0.0}: {cells} cells of the map changed in place, rows {z0} to {z1}, the most {most:0.00} m");
        }
        static void Rows(SwarmRig sw, string nm, int[] cost, byte[] open, float[] hgt, int nx, int nz, Vector2 o, float c)
        {
            var g = O.Valley.Ground; var say = new bool[nz]; var reach = new int[nz]; var line = new string[nz]; int bars = 0, landBars = 0; float up = sw.settings.maxStepM * c, down = sw.settings.dropM;
            for (int z = 0; z < nz; z++)
            {
                int shut = 0, n = 0, bar = 0, landBar = 0; float sum = 0f, lo = 9e9f, hi = -9e9f, mid = 0f, step = 0f, Z = o.y + (z + 0.5f) * c;
                for (int x = 0; x < nx; x++)
                {
                    int i = z * nx + x; if (cost[i] != int.MaxValue) reach[z]++; if (open[i] == 0) { shut++; continue; } float X = o.x + (x + 0.5f) * c, land = g.SurfaceHeight(X, Z), d = hgt[i] - land; n++; sum += d; mid += hgt[i]; lo = Mathf.Min(lo, d); hi = Mathf.Max(hi, d);
                    if (z + 1 < nz && open[i + nx] != 0) { float r = hgt[i + nx] - hgt[i], rl = g.SurfaceHeight(X, Z + c) - land; step += Mathf.Abs(r); if (r > up || r < -up) bar++; if (rl > up || rl < -up) landBar++; }
                }
                bars += bar; landBars += landBar; n = Mathf.Max(1, n);
                line[z] = $"row {z}, z {Z:0.0}: way {reach[z]}, closed {shut}; map less land now {sum / n * 100f:0} cm ({lo * 100f:0} to {hi * 100f:0}); height {mid / n:0.0} m, to the next row {step / n * 100f:0} cm, too steep up or down in {bar} cells (the land now {landBar}); last read {Time.time - rowT[z]:0.0} s ago, {rowBy[z]}";
            }
            for (int z = 1; z < nz; z++) if (Mathf.Abs(reach[z] - reach[z - 1]) > nx / 2) for (int q = z - 5; q <= z + 4; q++) if (q >= 0 && q < nz) say[q] = true;
            Log($"   !!   {nm}: steps between neighbouring rows too high for them: {bars} on the map, {landBars} on the land as it is now (over {up:0.0} m)"); for (int z = nz - 1; z >= 0; z--) if (say[z] || z % 16 == 0) Log($"   !!     {line[z]}");
        }

        // the line where the way ends: in the goal's column and three more, each cell there as the map has it and as the land is now, and who closes it
        static void Across(SwarmRig sw, string nm, int[] cost, byte[] open, float[] hgt, int nx, int nz, Vector2 o, float c, int goal)
        {
            var g = O.Valley.Ground; var wall = Inside(sw, "wall") as byte[]; var snow = Inside(sw, "snowC") as byte[];
            string Who(float x, float z) => $"{(g.Contains(x, z) ? "" : " off the land,")}{(sw.Blocked != null && sw.Blocked(x, z) ? " the wreck's rule," : "")}{(SwarmSolids.Count > 0 && SwarmSolids.At(x, z, g) ? " a solid," : "")}{(g.WaterDepth(x, z) > 0.01f ? $" water {g.WaterDepth(x, z):0.0} m," : "")}";
            int off = 0, offOpen = 0; float most = 0f; int mostAt = 0; for (int i = 0; i < open.Length; i++) { float x = o.x + (i % nx + 0.5f) * c, z = o.y + (i / nx + 0.5f) * c; bool shut = Who(x, z) != "" && !(g.Contains(x, z) && g.WaterDepth(x, z) > 0.01f && Who(x, z).StartsWith(" water")); if (shut == (open[i] != 0)) offOpen++; if (open[i] == 0) continue; float d = Mathf.Abs(hgt[i] - g.SurfaceHeight(x, z)); if (d > 0.25f) off++; if (d > most) { most = d; mostAt = i; } }
            Log($"   !!   {nm}: map against the land now: {off} open cells differ by over 25 cm in height, the most {most:0.00} m at ({o.x + (mostAt % nx + 0.5f) * c:0.0}, {o.y + (mostAt / nx + 0.5f) * c:0.0}); {offOpen} cells are open on one and closed on the other; {SwarmSolids.Count} solids; the land from ({g.Origin.x:0.0}, {g.Origin.y:0.0}), {g.SizeX:0.0} x {g.SizeZ:0.0} m");
            int whole = 0; for (int z = 0; z < nz; z++) { int shut = 0; for (int x = 0; x < nx; x++) if (open[z * nx + x] == 0) shut++; if (shut > nx / 2) { whole++; Log($"   !!   {nm}: in the row z {o.y + (z + 0.5f) * c:0.0} {shut} of {nx} cells are closed"); } } if (whole == 0) Log($"   !!   {nm}: no row is closed over half its width");
            int gx = Mathf.Max(0, goal) % nx, gz = Mathf.Max(0, goal) / nx;
            foreach (int x in new[] { gx, 8, nx / 4, nx - 8 }) foreach (int dir in new[] { 1, -1 })
            {
                int z = gz; while (z >= 0 && z < nz && !(cost[z * nx + x] == int.MaxValue && (z + dir * 3 < 0 || z + dir * 3 >= nz || cost[(z + dir * 3) * nx + x] == int.MaxValue))) z += dir; if (z < 0 || z >= nz) continue;
                float X = o.x + (x + 0.5f) * c; string s = ""; for (int q = z - dir * 3; q != z + dir * 5; q += dir) { if (q < 0 || q >= nz) continue; int i = q * nx + x; float Z = o.y + (q + 0.5f) * c; s += $"{System.Environment.NewLine}          z {Z:0.0}: {(open[i] != 0 ? "open" : "CLOSED")}, {(cost[i] == int.MaxValue ? "no way" : "cost " + cost[i])}, map {hgt[i]:0.00} m, land {g.SurfaceHeight(X, Z):0.00} m, wall {(wall != null ? wall[i] : 0)}, snow price {(snow != null && snow.Length > i ? snow[i] : 0)};{Who(X, Z)}"; }
                Log($"   !!   {nm}: column x {X:0.0}, the way ends going {(dir > 0 ? "north" : "south")}:{s}");
            }
        }

        // what one place asks: Him, Fire = they must come, drawn by that; Wreck, None = the old way (the switch off); Raid; Print = written down only
        enum Ask { Him, Fire, Wreck, None, Raid, Print }
        static IEnumerator Place(string name, Vector3 at, Vector3? fireAt, float seconds, Ask ask, SwarmSleeper sl, int part = -1)
        {
            var r = CrashWatchRig.I; var pat = CrashWatchPatrol.I; var S = r.S; at.y = r.GroundY(at.x, at.z); string nm = name.Split(',')[0];
            yield return SetPieceDown(at, nm); at = O.Valley.Player.transform.position; stood.Clear(); stoodMap = false; placeT = Time.time;
            WoodPiece[] logs = null; var fire = at; bool last = ask == Ask.Raid; if (last && part >= 0) yield return PartTo(part); // the sleeper's raid is asked as before: the night first, then the fire
            if (fireAt != null) { fire = fireAt.Value; fire.y = r.GroundY(fire.x, fire.z); logs = SootFire(fire); }
            // his fire burns BEFORE the part of the night begins: what draws a patrol is chosen in that moment, and of two equal fires the first choice stays
            if (!last && logs != null) { float fw = Time.time; while (Time.time - fw < 60f && FireKw(fire) <= 1f) { Keep(); Feed(logs); yield return null; } Log($"   --   {nm}: his fire burns with {FireKw(fire):0.0} kW after {Time.time - fw:0} s"); }
            if (!last && part >= 0) { yield return PartTo(part); if (logs != null) { Feed(logs); Log($"   --   {nm}: the part of the night begins, his fire {FireKw(fire):0.0} kW"); } }
            bool died = false;
            int cues0 = pat.Cues, made0 = pat.Spawned, saw0 = pat.OwnSaw, found0 = pat.SearchFound, gone0 = pat.OwnRemoved, moves0 = pat.Swarm.SiteMoves, most = 0, raid = 0;
            float nearHim = 999f, nearGoal = 999f, t0 = Time.time, next = 0f, madeT = -1f, ringT = -1f, doneT = -1f, startM = 0f, ringOffMapS = 0f; bool seenStart = false, mapThere = false; string by = ""; var to = Vector3.zero;
            Log($"   --   {name}: he stands {FlatM(at, r.SiteAt):0} m from the wreck{(sl ? $", {FlatM(at, sl.transform.position):0} m from the sleeper" : "")}, in the forest {pat.InWoods(at)}, clock {O.Clock.Face}");
            while (Time.time - t0 < seconds && !(doneT >= 0f && Time.time - doneT > 20f))
            {
                Keep(); if (logs != null) Feed(logs); yield return null; var me = O.Valley.Player.transform.position; died |= Cold && Cold.Dying; Standing(pat, nm); var sw = pat.Swarm; int alive = 0, ofRaid = 0; float him = 999f; string doing = "";
                if (madeT < 0f && pat.Spawned > made0) { madeT = Time.time; startM = FlatM(pat.LastSpawnAt, me); by = pat.DrawnBy; to = pat.DrawnTo; }
                for (int k = 0; k < sw.Count; k++) if (sw.IsAlive(k)) { alive++; if (sw.FromRaid[k]) ofRaid++; var p = sw.Pos[k]; float d = FlatM(p, me); if (d < him) { him = d; doing = $"{sw.Doing[k]}{(sw.InWindowPub(p) ? "" : ", off the map")}"; } if (madeT >= 0f && !sw.FromRaid[k]) nearGoal = Mathf.Min(nearGoal, FlatM(p, pat.RingAt)); }
                most = Mathf.Max(most, alive); raid = Mathf.Max(raid, ofRaid); nearHim = Mathf.Min(nearHim, him); bool ring = madeT >= 0f && alive > 0 && pat.HuntNow == "Ring"; if (ring && ringT < 0f) ringT = Time.time;
                bool on = sw.InWindowPub(pat.RingAt) && !sw.SiteReading; if (ring && on) mapThere = true; if (ring && !on) ringOffMapS += Time.deltaTime;
                if (doneT < 0f && (ask == Ask.Him || ask == Ask.Fire) && ringT >= 0f && pat.Cues > cues0 && mapThere) doneT = Time.time;
                if (Time.time - t0 < next) continue; next += 15f;
                Log($"          {nm} {Time.time - t0:0} s, {O.Clock.Face}: {alive} alive ({ofRaid} of a raid), {pat.HuntNow}, aside {pat.Aside}, the map {FlatM(sw.Site, r.SiteAt):0} m from the wreck{(sl ? $" and {FlatM(sw.Site, sl.transform.position):0} m from the sleeper" : "")}{(sw.SiteReading ? ", a new one is being read" : "")}{(alive > 0 ? $"; they search at a place {FlatM(pat.RingAt, me):0} m from him, {FlatM(pat.RingAt, r.SiteAt):0} m from the wreck; nearest {him:0} m from him, {doing}" : "")}");
            }
            WayEnd(nm); Log($"   ==   {name}: made {pat.Spawned - made0}{(madeT >= 0f ? $" after {madeT - t0:0} s, {startM:0} m from him, drawn by '{by}'" : "")}; they circle after {(ringT >= 0f ? $"{ringT - t0:0} s" : "-")}; most alive {most}, of a raid {raid}; nearest to him {nearHim:0} m; heard {pat.Cues - cues0} time(s){(CrashWatchPatrol.ByPlayer && pat.Cues > cues0 ? $", {pat.CueHisM:0} m from him, {pat.CueGapM:0} m from the machine" : "")}; began to notice him {pat.OwnSaw - saw0}, found him {pat.SearchFound - found0}, taken away unseen {pat.OwnRemoved - gone0}; the map moved {pat.Swarm.SiteMoves - moves0} time(s), {ringOffMapS:0.0} s of circling without it");
            if (ask != Ask.Raid) Say(!died, $"{nm}: he lived");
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
            IEnumerator Next() { int n = TakeOut(pat); if (n > 0) Log($"   --   the check takes {n} machine(s) away before the next place"); yield return null; }
            if (enemyPart == "edge") { foreach (float m in new[] { 100f, 25f }) { var p = PlaceOff(m); yield return Next(); yield return Place($"{(m == 100f ? "F" : "G")}, a fire {m:0} m from the wreck", p, p + Vector3.forward * 1.8f, Most, rule ? Ask.Fire : Ask.Wreck, null, m == 100f ? 2 : 0); } yield break; } // the two places where they stood still, alone
            yield return Next(); yield return Place("A1, 125 m from the sleeper, no fire", from, null, Most, rule ? Ask.Him : Ask.Wreck, sl, 1);
            yield return Place("A2, he goes to the sleeper while they are about, no fire", sp + f * 7f, null, 45f, Ask.Print, sl);
            yield return Next(); yield return Place("B1, at the sleeper as the part of the night begins, no fire", sp + f * 7f, null, Most, rule ? Ask.Him : Ask.None, sl, 2);
            yield return Place("B2, he goes 125 m from the sleeper", from, null, 45f, Ask.Print, sl); if (!rule && enemyPart != "line") yield break; var fireAsk = rule ? Ask.Fire : Ask.Print; // line: every place also with the switch off, to look at the machines' way
            yield return Next(); yield return Place("C, a fire 15 m from the sleeper", sp + f * 17f, sp + f * 15f, Most, fireAsk, sl, 0);
            int i = 1; foreach (float m in new[] { 200f, 100f, 25f }) { var p = PlaceOff(m); int part = i % 3; yield return Next(); yield return Place($"{"DEFG"[i++]}, a fire {m:0} m from the wreck", p, p + Vector3.forward * 1.8f, Most, fireAsk, null, part); } if (enemyPart == "line") yield break;
            yield return Next(); yield return Place("D, a fire on the sleeper's own fire place", sl.FireSpot + f * 2f, sl.FireSpot, 260f, Ask.Raid, sl, 1); // last: a raid runs on
        }

        // ---- he walks like a person, one whole night ----
        static string Before(Transform he)
        {
            var g = O.Valley.Ground; var p = he.position; var f = O.Valley.Camera.transform.forward; f.y = 0f; f.Normalize(); string s = $"the ground 1 m ahead {(g.SurfaceHeight(p.x + f.x, p.z + f.z) - g.SurfaceHeight(p.x, p.z)) * 100f:0} cm higher, 2 m ahead {(g.SurfaceHeight(p.x + 2f * f.x, p.z + 2f * f.z) - g.SurfaceHeight(p.x, p.z)) * 100f:0} cm";
            foreach (var c in Physics.OverlapCapsule(p + Vector3.up * 0.4f + f * 0.5f, p + Vector3.up * 1.6f + f * 0.5f, 0.45f, ~0, QueryTriggerInteraction.Ignore)) if (!c.transform.IsChildOf(he) && !(c is CharacterController)) s += $"; '{c.name}' of '{(c.transform.parent ? c.transform.parent.name : "-")}', its top {c.bounds.max.y - p.y:0.0} m over his feet";
            return s;
        }
        static IEnumerator NightWalk(CrashWatchPatrol pat)
        {
            var r = CrashWatchRig.I; var S = r.S; var sw = pat.Swarm; var g = O.Valley.Ground; var he = O.Valley.Player.transform; var rnd = new System.Random(r.T.Seed * 131 + 7);
            bool Good(Vector3 a, Vector3 p) { if (!g.Contains(p.x, p.z)) return false; for (int i = 1; i <= 6; i++) { var q = Vector3.Lerp(a, p, i / 6f); var b = Vector3.Lerp(a, p, (i - 1) / 6f); if (!g.Contains(q.x, q.z) || g.WaterDepth(q.x, q.z) > 0.05f || Mathf.Abs(r.GroundY(q.x, q.z) - r.GroundY(b.x, b.z)) > FlatM(q, b) * 0.5f) return false; } return true; }
            var s0 = PlaceOff(60f); yield return SetPieceDown(s0, "the walk"); stood.Clear(); stoodMap = false; TakeOut(pat); yield return PartTo(0); float head = Mathf.Atan2(s0.x - r.SiteAt.x, s0.z - r.SiteAt.z) * Mathf.Rad2Deg;
            int made = pat.Spawned, cues0 = pat.Cues, saw0 = pat.OwnSaw, found0 = pat.SearchFound, lost0 = pat.SearchLost, b0 = pat.BuildingSearches, moves0 = sw.SiteMoves, overs0 = sw.SoonOvers, forced0 = sw.SoonForced, rush0 = sw.SoonRushes, made0 = made, visits = 0, met = 0, legs = 0, moves = moves0, readFrames = 0; float near = 999f, nearAll = 999f, t0 = Time.time, walked = 0f, worstRead = 0f, worst = 0f, readMs = 0f; var last = he.position; bool open = false, moving = false; IEnumerator leg = null; float rest = 0f; var legAt = he.position; float legT = Time.time; int turned = 0; bool died = false;
            void Close() { if (!open) return; open = false; if (near <= S.cueAtM) met++; Log($"   ==   visit {visits}: the nearest any came to him {near:0} m"); }
            while (Time.time - t0 < 600f)
            {
                Keep(); died |= Cold && Cold.Dying; Standing(pat, "the walk");
                // he goes round things: 3 s at one spot with the key held, and no machine at him = something stands in his way. It is named, and he takes another direction
                if (leg == null || FlatM(he.position, legAt) > 0.6f) { legAt = he.position; legT = Time.time; }
                else if (Time.time - legT > 3f)
                {
                    float nearM = 999f; for (int k = 0; k < sw.Count; k++) if (sw.IsAlive(k)) nearM = Mathf.Min(nearM, FlatM(sw.Pos[k], he.position)); legT = Time.time;
                    if (nearM > 2.5f) { Log($"   --   {Time.time - t0:0} s: he stands before something at ({he.position.x:0.0}, {he.position.z:0.0}) and turns away: {Before(he)}"); turned++; GateInput.Hold(UnityEngine.InputSystem.Key.W, false); leg = null; head += turned % 2 == 0 ? 110f : -110f; }
                }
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
            WayEnd("the walk"); Log($"   ==   the walk: {walked:0} m in {legs} legs and 600 s, he ends {FlatM(he.position, r.SiteAt):0} m from the wreck; visits {visits}, machines {made - made0}; heard {pat.Cues - cues0} time(s); began to notice him {pat.OwnSaw - saw0}, found him {pat.SearchFound - found0}, lost him {pat.SearchLost - lost0}; buildings searched {pat.BuildingSearches - b0}");
            Log($"   ==   THE MAP in 600 s: moved {sw.SiteMoves - moves0} times, {readMs:0} ms of reading in {readFrames} frames; started over {sw.SoonOvers - overs0}, finished for a raid {sw.SoonRushes - rush0}, for too many changes {sw.SoonForced - forced0}; the longest frame while it read {worstRead:0} ms, otherwise {worst:0} ms");
            Log($"   --   he turned away from something {turned} time(s)"); Say(!died, "he lived");
            Say(walked > 400f, $"he walked ({walked:0} m)"); Say(visits >= 2, $"patrols came in this night ({visits} of {S.nightVisits})"); Say(met > 0, $"they met him: {met} of {visits} visits came within {S.cueAtM:0} m (nearest {nearAll:0} m)"); Say(pat.Cues > cues0, "he heard them"); Say(sw.SoonForced == forced0, "no reading was finished in one frame for too many changes");
        }
    }
}
