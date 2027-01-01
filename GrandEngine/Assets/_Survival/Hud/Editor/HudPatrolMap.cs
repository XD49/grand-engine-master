using System.Collections;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.FireScene;
using GE.Survival.Loop.EditorTools;
using GE.Survival.One;
using GE.Survival.Snow;
using GE.Survival.Swarm;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Hud.EditorTools
{
    // PATROL-MAP-1 (enemy.patrol_map_stays): one play, any seed (-hoSeed n), the rows from -mySwitches with the switch on. He walks away from the wreck until its burnt trees are hidden, and home, twice: first with the switch off by
    // hand (today's game), then on. How many cells of the machines' map are closed though the ground is open, while he is away and after he is home? Is the map read whole in one frame? One machine stands at the wreck all the while and one
    // is sent to him at such a place. On: he turns round while the map is read anew; and he fells one of the burnt trees. The way out is taken from this world: the one that stays farthest from every sleeper.
    public static partial class HudGate
    {
        static bool awayProof;
        public static void PatrolMap()
        {
            var args = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(args, "-hoSeed"); int seed = i >= 0 && i + 1 < args.Length && int.TryParse(args[i + 1], out int n) ? n : 1;
            UnityEditor.AssetDatabase.LoadAssetAtPath<GE.Survival.Terrain.TerrainSettings>(LandAsset).seed = hullSeed = seed; awayProof = true;
            EditorSceneManager.OpenScene(SleeperStart.LoopScene); SleeperStart.Set(true);
            System.Environment.SetEnvironmentVariable("GE_PLAYLOG_TEST", "1"); GateRun.Begin(); mostS = 1500;
            Begin("patrol_map.txt", RunWindowBites());
        }

        static Vector3 awayFrom, awayDir; static float awayM, awayFrame, awaySwarm; static string awayParts = ""; static int guardK = -1, guardGen;
        static int SnagsHiddenNow() { int n = 0; foreach (var s in CrashWatchRig.I.LogsNow.Snags) if (s.S != null && s.S.Go && !s.S.Go.gameObject.activeInHierarchy) n++; return n; }
        static int SnagsThere() { int n = 0; foreach (var s in CrashWatchRig.I.LogsNow.Snags) if (!s.His && s.S != null && s.S.Go) n++; return n; }
        static void TimeIt(SwarmRig sw) { awayFrame = Mathf.Max(awayFrame, Time.unscaledDeltaTime * 1000f); string p = sw.PartsBefore(out double sum); if (sum > awaySwarm) { awaySwarm = (float)sum; awayParts = p; } }
        /// <summary>he goes along his line, out (+1) or home (-1), until stop</summary>
        static IEnumerator Goes(SwarmRig sw, int way, float ms, System.Func<bool> stop)
        {
            double to = NowS + 150; while (!stop() && NowS < to) { awayM = Mathf.Max(0f, awayM + way * ms * Mathf.Min(Time.deltaTime, 0.1f)); O.Move.Place(OnLand(awayFrom + awayDir * awayM) + Vector3.up * 0.2f, 0f); Keep(); yield return null; TimeIt(sw); }
        }
        static IEnumerator Waits(SwarmRig sw, double s, System.Func<bool> stop = null) { double to = NowS + s; while (NowS < to && (stop == null || !stop())) { Keep(); yield return null; TimeIt(sw); } }
        static void PutMap(SwarmRig sw, MapCopy m)
        {
            System.Array.Copy(m.Open, Map<byte[]>(sw, "open"), m.Open.Length); System.Array.Copy(m.High, Map<float[]>(sw, "hgt"), m.High.Length); if (m.Snow != null) System.Array.Copy(m.Snow, Map<byte[]>(sw, "snowC"), m.Snow.Length); typeof(SwarmRig).GetMethod("CellsRead", Hidden).Invoke(sw, null);
        }
        static MapCopy Whole(SwarmRig sw) { Physics.SyncTransforms(); sw.ReadGround(); typeof(SwarmRig).GetMethod("Walls", Hidden).Invoke(sw, null); return CopyMap(sw); }
        static (int shut, int open, int snow) Wrong(MapCopy got, MapCopy right) { int a = 0, b = 0, s = 0; for (int c = 0; c < right.Open.Length; c++) { if (got.Open[c] == 0 && right.Open[c] != 0) a++; else if (got.Open[c] != 0 && right.Open[c] == 0) b++; else if (got.Snow != null && got.Snow[c] != right.Snow[c]) s++; } return (a, b, s); }
        static Vector3 CellMid(SwarmRig sw, int c) { var o = Map<Vector2>(sw, "fo"); float fc = Map<float>(sw, "fc"); var p = new Vector3(o.x + (c % sw.Nx + 0.5f) * fc, 0f, o.y + (c / sw.Nx + 0.5f) * fc); p.y = FeetAt(p); return p; }

        static IEnumerator PatrolMapAsked(CrashWatchPatrol patrol)
        {
            var sw = patrol.Swarm; var r = CrashWatchRig.I; var life = patrol.Life; var logs = r.LogsNow; O.Clock.Set(DayClock.DayS(O.DaySettings.clock) * 0.5f); O.Snow.SetWeatherNow(WeatherKind.Clear); life.enabled = false; yield return Kept(8);
            Say(CrashWatchPatrol.MapStays && logs, $"seed {r.T.Seed}: enemy.patrol_map_stays {CrashWatchPatrol.MapStays}, the wreck's own trees and logs are there {(bool)logs}"); if (!CrashWatchPatrol.MapStays || !logs) yield break;
            int trees = SnagsThere(); Say(trees > 0, $"{trees} burnt trees of the wreck stand (none: this seed can show nothing)"); if (trees == 0) yield break;
            if (CrashWatchPatrol.ByPlayer) { yield return BothOn(patrol); yield break; }
            CrashWatchPatrol.MapStays = false; yield return Until(() => FlatM(sw.Site, r.SiteAt) < 1f && !sw.SiteReading && patrol.WreckOnMap > 0 && Map<byte[]>(sw, "open") != null, 60); Say(FlatM(sw.Site, r.SiteAt) < 1f && patrol.WreckOnMap > 0, $"the map is round the crash, {patrol.WreckOnMap} solids of the wreck are on it");

            // his way out: the one that stays farthest from every sleeper (near one the map would move there)
            awayFrom = r.SiteAt; float clear = -1f; for (int a = 0; a < 360; a += 15) { var d = Quaternion.Euler(0f, a, 0f) * Vector3.forward; float near = 9999f; foreach (var s in CrashWatchSleepers.Made) if (s) for (float m = 0f; m <= 450f; m += 15f) near = Mathf.Min(near, FlatM(awayFrom + d * m, s.transform.position)); if (near > clear) { clear = near; awayDir = d; } }
            Say(clear > 115f, $"his way out, toward {Mathf.Repeat(Mathf.Atan2(awayDir.x, awayDir.z) * Mathf.Rad2Deg, 360f):0} degrees, stays {clear:0} m or more from every sleeper"); if (clear <= 115f) yield break;
            SwarmRig.GateParts = true; var bad = new MapCopy[1]; int at = -1, from = -1;

            // ---- today's game ----
            yield return Trip("OFF", patrol, false, bad);
            var right = Whole(sw); var w = Wrong(bad[0], right); int openAll = 0; foreach (var o in right.Open) if (o != 0) openAll++;
            Log($"   --   OFF, TODAY'S GAME, he is home: {w.shut} of {openAll} open cells are WRONGLY CLOSED on the machines' map, {w.open} are wrongly open, {w.snow} have another price of snow than one whole reading gives now");
            Log("   --   OFF: where (each sign 4 x 4 cells; . all right, 1-9 and # wrongly closed cells in it):"); for (int z = sw.Nx / 4 - 1; z >= 0; z--) { string row = ""; for (int x = 0; x < sw.Nx / 4; x++) { int k = 0; for (int j = 0; j < 4; j++) for (int i = 0; i < 4; i++) { int c = (z * 4 + j) * sw.Nx + x * 4 + i; if (bad[0].Open[c] == 0 && right.Open[c] != 0) k++; } row += k == 0 ? "." : k < 10 ? k.ToString() : "#"; } Log("          " + row); }
            // a place where he can stand that is wrongly closed, and by a true way 10 to 18 cells from it one that is open on both
            int nx = sw.Nx; for (int c = 2 * nx + 2; c < right.Open.Length - 2 * nx - 2 && at < 0; c++)
            {
                if (c % nx < 2 || c % nx > nx - 3) continue; bool all = true; for (int j = -1; j <= 1 && all; j++) for (int i = -1; i <= 1; i++) if (bad[0].Open[c + j * nx + i] != 0 || right.Open[c + j * nx + i] == 0) { all = false; break; } if (!all || O.Valley.Ground.WaterDepth(CellMid(sw, c).x, CellMid(sw, c).z) > 0.05f) continue;
                var far = new Dictionary<int, int> { [c] = 0 }; var q = new Queue<int>(); q.Enqueue(c); while (q.Count > 0 && from < 0) { int p = q.Dequeue(), d = far[p]; if (d >= 10 && bad[0].Open[p] != 0) { from = p; break; } if (d >= 18) continue; foreach (int s in new[] { 1, -1, nx, -nx }) { int e = p + s; if (e < 0 || e >= right.Open.Length || Mathf.Abs(e % nx - p % nx) > 1 || far.ContainsKey(e) || right.Open[e] == 0 || Mathf.Abs(right.High[e] - right.High[p]) > 0.5f) continue; far[e] = d + 1; q.Enqueue(e); } }
                if (from >= 0) at = c;
            }
            if (at < 0) Log("   --   OFF: no wrongly closed place of 3 x 3 cells with a true way to it: no machine is sent");
            else { PutMap(sw, bad[0]); var got = new float[2]; yield return Sent("OFF", patrol, at, from, got); Log($"   --   OFF: does a machine come to him there? {(got[0] < 2f ? "YES" : "NO")}, nearest {got[0]:0.0} m; the one that stood at the wreck: nearest {got[1]:0.0} m"); }

            // ---- the switch on ----
            sw.ReadGround(); CrashWatchPatrol.MapStays = true; yield return Kept(8); yield return Until(() => !sw.SiteReading, 30); // the first count under the switch reads whole once, by hand here, at the start of a play behind the black
            var good = new MapCopy[1]; yield return Trip("ON", patrol, true, good);
            { MapsDiffer(good[0], Whole(sw), out string say); var w2 = Wrong(good[0], CopyMap(sw)); Say(w2.shut == 0 && w2.open == 0, $"ON, he is home: {w2.shut} cells wrongly closed, {w2.open} wrongly open. Beside a whole reading now, after his walk over the snow: {say}"); }
            if (at >= 0) { var got = new float[2]; yield return Sent("ON", patrol, at, from, got); Say(got[0] < 2f || (got[1] < 2f), $"ON: at the same place a machine comes to him: nearest {got[0]:0.0} m, the one that stood at the wreck {got[1]:0.0} m"); }
            yield return FellOne(patrol); yield return FromSleeper(patrol); yield return ToSleeper(patrol); SwarmRig.GateParts = false;
        }

        /// <summary>patrol.by_player on too: the map's place is then asked by the rule (RuleMap), not by PatrolTick. By hand a square of open ground is closed on the old map while he is away: only a map read anew opens it, so a machine that comes to him there walks on the new one. No machine lives on the way out and home: one would draw the map after its search</summary>
        static IEnumerator BothOn(CrashWatchPatrol patrol)
        {
            var sw = patrol.Swarm; var r = CrashWatchRig.I; yield return Until(() => FlatM(sw.Site, r.SiteAt) < 1f && !sw.SiteReading && patrol.WreckOnMap > 0 && Map<byte[]>(sw, "open") != null, 60); Say(CrashWatchPatrol.SearchOn && FlatM(sw.Site, r.SiteAt) < 1f && patrol.WreckOnMap > 0, $"BOTH: patrol.by_player and enemy.patrol_map_stays are on, patrol search {CrashWatchPatrol.SearchOn}, the map is round the crash");
            awayFrom = r.SiteAt; float clear = -1f; for (int a = 0; a < 360; a += 15) { var d = Quaternion.Euler(0f, a, 0f) * Vector3.forward; float near = 9999f; foreach (var s in CrashWatchSleepers.Made) if (s) for (float m = 0f; m <= 450f; m += 15f) near = Mathf.Min(near, FlatM(awayFrom + d * m, s.transform.position)); if (near > clear) { clear = near; awayDir = d; } }
            Say(clear > 115f, $"his way out, toward {Mathf.Repeat(Mathf.Atan2(awayDir.x, awayDir.z) * Mathf.Rad2Deg, 360f):0} degrees, stays {clear:0} m or more from every sleeper"); if (clear <= 115f) yield break;
            SwarmRig.GateParts = true; for (int k = 0; k < SwarmRig.Max; k++) if (sw.IsAlive(k)) sw.Remove(k);
            awayM = 12f; O.Move.Place(OnLand(awayFrom + awayDir * awayM) + Vector3.up * 0.2f, 0f); yield return Kept(7);
            // the night's first patrol was drawn at 20:00, before the clock was set to noon, and comes about a minute after waking: on his way it would draw the map to him and back (seen 1 Jan). It comes here and is taken away; by day no other is drawn
            yield return Waits(sw, 150, () => patrol.Spawned > 0); int first = patrol.Spawned; for (int k = 0; k < SwarmRig.Max; k++) if (sw.IsAlive(k)) sw.Remove(k); yield return Waits(sw, 3); yield return Waits(sw, 60, () => FlatM(sw.Site, r.SiteAt) < 1f && !sw.SiteReading); Say(first > 0 && patrol.PatrolAlive == 0 && FlatM(sw.Site, r.SiteAt) < 1f, $"BOTH: the night's first patrol ({first}) came and is taken away before he sets off, the map is round the crash");
            var start = CopyMap(sw); int nx = sw.Nx, trees = SnagsThere(), at = -1, from = -1;
            bool Flat9(int c) { for (int j = -4; j <= 4; j++) for (int i = -4; i <= 4; i++) { int e = c + j * nx + i; if (start.Open[e] == 0 || Mathf.Abs(start.High[e] - start.High[e + 1]) > 0.5f || Mathf.Abs(start.High[e] - start.High[e + nx]) > 0.5f) return false; } return true; }
            for (int c = 8 * nx + 8; c < start.Open.Length - 8 * nx - 8 && at < 0; c++)
            {
                if (c % nx < 8 || c % nx > nx - 9 || !Flat9(c)) continue; var m = CellMid(sw, c); if (FlatM(m, r.SiteAt) > 45f || FlatM(m, r.SiteAt) < 15f || !sw.Reachable(m) || O.Valley.Ground.WaterDepth(m.x, m.z) > 0.05f) continue;
                foreach (int s in new[] { 7, -7, 7 * nx, -7 * nx }) { bool ok = true; for (int k = 1; k <= 7 && ok; k++) { int e = c + s / 7 * k, b = c + s / 7 * (k - 1); ok = start.Open[e] != 0 && Mathf.Abs(start.High[e] - start.High[b]) <= 0.5f; } if (ok) { from = c + s; at = c; break; } }
            }
            Say(at >= 0, "BOTH: an open, even place of 9 x 9 cells near the wreck with a straight way to it"); if (at < 0) yield break;
            int made = patrol.MapAnews, reads = sw.WholeReads + sw.SoonRushes; yield return Goes(sw, 1, 8f, () => awayM > 320f && SnagsHiddenNow() == trees || awayM > 445f); yield return Waits(sw, 12);
            var old = CopyMap(sw); int shut = 0; for (int j = -4; j <= 4; j++) for (int i = -4; i <= 4; i++) { int e = at + j * nx + i; if (old.Open[e] != 0) shut++; old.Open[e] = 0; } PutMap(sw, old); Say(shut > 0 && patrol.MapAnews == made, $"BOTH: he is {awayM:0} m from the wreck, {SnagsHiddenNow()} of {trees} burnt trees hidden; {shut} open cells are closed by hand on the old map");
            yield return Goes(sw, -1, 4f, () => patrol.MapAnews > made || awayM <= 12f); yield return Waits(sw, 90, () => patrol.MapAnews > made && !sw.SiteReading); float wholeM = awayM; var got = CopyMap(sw); int still = 0; for (int j = -4; j <= 4; j++) for (int i = -4; i <= 4; i++) if (got.Open[at + j * nx + i] == 0) still++; if (patrol.MapAnews > made) SayEqual(sw, "BOTH, the frame it is whole");
            yield return Goes(sw, -1, 4f, () => awayM <= 12f); yield return Waits(sw, 15); int anew = patrol.MapAnews - made, whole = sw.WholeReads + sw.SoonRushes - reads;
            Say(anew == 1 && whole == 0 && still == 0, $"BOTH, he is home: the map was read anew {anew} time(s) (once is asked), whole with him {wholeM:0} m from the wreck; read whole in one frame {whole} time(s); {still} of the cells closed by hand are still closed");
            guardK = -1; var came = new float[2]; yield return Sent("BOTH", patrol, at, from, came); Say(came[0] < 2f, $"BOTH: a machine comes to him on that ground, so it walks on the new map: nearest {came[0]:0.0} m; the map is now {FlatM(sw.Site, r.SiteAt):0} m from the wreck"); SwarmRig.GateParts = false;
        }

        /// <summary>out until the burnt trees are hidden, and home. got: the map as it is then</summary>
        static IEnumerator Trip(string name, CrashWatchPatrol patrol, bool must, MapCopy[] got)
        {
            var sw = patrol.Swarm; var r = CrashWatchRig.I; for (int k = 0; k < SwarmRig.Max; k++) if (sw.IsAlive(k)) sw.Remove(k);
            awayM = 12f; O.Move.Place(OnLand(awayFrom + awayDir * awayM) + Vector3.up * 0.2f, 0f); yield return Kept(7); var start = CopyMap(sw); int trees = SnagsThere(), solids = patrol.WreckOnMap, reads = sw.WholeReads + sw.SoonRushes; double whole;
            { var g = r.SiteAt; for (int a = 0; a < 48; a++) { var p = r.SiteAt + Quaternion.Euler(0f, a * 45f, 0f) * Vector3.forward * (6f + a / 8 * 4f); int c = CellAt(sw, p); if (c >= 0 && c < start.Open.Length && start.Open[c] != 0) { g = p; break; } } g.y = FeetAt(g); guardK = sw.Spawn(g, 0f); guardGen = guardK >= 0 ? sw.Gen[guardK] : -1; } bool Guard() => guardK >= 0 && sw.IsAlive(guardK) && sw.Gen[guardK] == guardGen;
            awayFrame = awaySwarm = 0f; awayParts = ""; yield return Goes(sw, 1, 8f, () => awayM > 320f && SnagsHiddenNow() == trees || awayM > 445f); bool hid = SnagsHiddenNow() == trees; yield return Waits(sw, 12); var far = CopyMap(sw); var f = Wrong(far, start); int outReads = sw.WholeReads + sw.SoonRushes - reads;
            Say(hid, $"{name}: {awayM:0} m from the wreck all {trees} burnt trees are hidden ({hid})"); string s1 = $"{name}: away, the map was read whole in one frame {outReads} time(s); {f.shut} cells that were open when he left are closed now, {f.open} closed ones are open; solids counted {solids} before and {patrol.WreckOnMap} now; the longest frame {awayFrame:0} ms, the swarm's most {awaySwarm:0.0} ms ({awayParts})";
            if (must) Say(outReads == 0 && f.shut == 0 && f.open == 0 && patrol.WreckOnMap == solids, s1); else Log("   --   " + s1);
            if (must)
            {   // he turns round while the map is read anew: what was read is thrown away
                float ms0 = sw.settings.siteReadMs; sw.settings.siteReadMs = 0.02f; int dropped = patrol.MapAnewsDropped, anews = patrol.MapAnews; yield return Goes(sw, -1, 8f, () => sw.SiteReading || awayM < 20f); bool began = sw.SiteReading; float beganM = awayM; yield return Goes(sw, 1, 16f, () => !sw.SiteReading || awayM > 445f); yield return Waits(sw, 1); sw.settings.siteReadMs = ms0;
                var t = Wrong(CopyMap(sw), start); Say(began && patrol.MapAnewsDropped == dropped + 1 && patrol.MapAnews == anews && t.shut == 0 && t.open == 0, $"{name}: the map began to be read anew {beganM:0} m from the wreck ({began}), he turned round, the ground went again at {awayM:0} m: thrown away {patrol.MapAnewsDropped - dropped} time(s), and the old map stays ({t.shut} and {t.open} cells otherwise)");
                yield return Goes(sw, 1, 8f, () => awayM > 320f && SnagsHiddenNow() == trees || awayM > 445f); yield return Waits(sw, 6);
            }
            float wf = awayFrame, ws = awaySwarm; awayFrame = awaySwarm = 0f; awayParts = ""; int made = patrol.MapAnews; if (must) yield return Goes(sw, -1, 4f, () => patrol.MapAnews > made || awayM <= 12f); else yield return Goes(sw, -1, 4f, () => awayM <= 12f); /* as fast as he runs: how much ground is back at the 5 s count hangs on it */ if (must) yield return Waits(sw, 90, () => patrol.MapAnews > made && !sw.SiteReading); else yield return Waits(sw, 12);
            if (must && patrol.MapAnews > made) { float a0 = awayFrame, b0 = awaySwarm; string p0 = awayParts; Log($"   --   {name}: the map is whole with him {awayM:0} m from the wreck"); SayEqual(sw, name + ", the frame it is whole"); /* in that very frame: his trail home presses the snow after it */ yield return Frames(3); yield return Goes(sw, -1, 4f, () => awayM <= 12f); yield return Waits(sw, 2); awayFrame = Mathf.Max(a0, awayFrame); if (b0 >= awaySwarm) { awaySwarm = b0; awayParts = p0; } }
            got[0] = CopyMap(sw); int all = sw.WholeReads + sw.SoonRushes - reads; string s2 = $"{name}: home again, {SnagsHiddenNow()} burnt trees hidden, {patrol.WreckOnMap} solids counted; on the whole trip the map was read whole in one frame {all} time(s); coming home the longest frame was {awayFrame:0} ms, the swarm's most {awaySwarm:0.0} ms ({awayParts}); going out {wf:0} and {ws:0.0} ms";
            if (must) { Say(all == 0 && patrol.MapAnews > made && awaySwarm < 30f, s2 + $"; read anew a little each frame {patrol.MapAnews - made} time(s): {sw.SiteNote}"); } else { Log("   --   " + s2); var w = System.Diagnostics.Stopwatch.StartNew(); Whole(sw); whole = w.Elapsed.TotalMilliseconds; PutMap(sw, got[0]); Log($"   --   one whole reading takes {whole:0} ms here"); }
            Log($"   --   {name}: the machine that stood at the wreck all the while is there {Guard()} (the patrol's own job took {patrol.OwnRemoved} away in this play){(Guard() ? $", {FlatM(sw.Pos[guardK], r.SiteAt):0} m from the middle" : "")}");
        }

        /// <summary>the second way in: the map was round a sleeper and goes back to the wreck while the wreck's ground is not there. By hand only the map's place; the patrol moves it back itself. He then walks home</summary>
        static IEnumerator FromSleeper(CrashWatchPatrol patrol)
        {
            var sw = patrol.Swarm; var r = CrashWatchRig.I; SwarmSleeper sl = null; foreach (var s in CrashWatchSleepers.Made) if (s && !s.Taken) { sl = s; break; } if (!sl) { Log("   --   ON: no sleeper in this world: the second way is not shown"); yield break; }
            awayFrom = r.SiteAt; awayM = 12f; O.Move.Place(OnLand(awayFrom + awayDir * awayM) + Vector3.up * 0.2f, 0f); yield return Kept(7); var start = CopyMap(sw); yield return Goes(sw, 1, 8f, () => awayM > 330f); sw.SetSite(sl.transform.position); yield return Waits(sw, 2); yield return Waits(sw, 90, () => FlatM(sw.Site, r.SiteAt) < 1f && !sw.SiteReading);
            bool back = FlatM(sw.Site, r.SiteAt) < 1f && !sw.SiteReading; var f = Wrong(CopyMap(sw), start); Log($"   --   ON, from a sleeper: with him {awayM:0} m from the wreck the map is round the wreck again ({back}) and {f.shut} cells that were open before are closed on it (0: this way shows nothing)");
            int made = patrol.MapAnews; yield return Goes(sw, -1, 4f, () => patrol.MapAnews > made || awayM <= 12f); yield return Waits(sw, 90, () => patrol.MapAnews > made && !sw.SiteReading); var got = CopyMap(sw); var w = Wrong(got, Whole(sw));
            Say(back && patrol.MapAnews > made && w.shut == 0 && w.open == 0, $"ON, from a sleeper: read anew {patrol.MapAnews - made} time(s), whole with him {awayM:0} m from the wreck: {w.shut} cells wrongly closed, {w.open} wrongly open");
        }
        /// <summary>he comes to a sleeper at 8 m/s from 300 m: the map that moves there</summary>
        static IEnumerator ToSleeper(CrashWatchPatrol patrol)
        {
            var sw = patrol.Swarm; var r = CrashWatchRig.I; SwarmSleeper sl = null; foreach (var s in CrashWatchSleepers.Made) if (s && !s.Taken && (!sl || FlatM(s.transform.position, r.SiteAt) < FlatM(sl.transform.position, r.SiteAt))) sl = s; if (!sl) yield break;
            awayFrom = sl.transform.position; awayDir = r.SiteAt - awayFrom; awayDir.y = 0f; awayDir.Normalize(); awayM = 300f; O.Move.Place(OnLand(awayFrom + awayDir * awayM) + Vector3.up * 0.2f, 0f); yield return Kept(7); yield return Goes(sw, -1, 8f, () => awayM <= 75f); float t0 = Time.time; int made = patrol.MapAnews;
            yield return Waits(sw, 90, () => FlatM(sw.Site, awayFrom) < 1f && !sw.SiteReading); bool there = FlatM(sw.Site, awayFrom) < 1f; var w = Wrong(CopyMap(sw), Whole(sw)); Say(there && w.shut == 0 && w.open == 0, $"ON, to the nearest sleeper ({FlatM(awayFrom, r.SiteAt):0} m from the wreck) at 8 m/s: the map is round it ({there}) {Time.time - t0:0.0} s after he stood 75 m from it: {w.shut} cells wrongly closed, {w.open} wrongly open, read anew {patrol.MapAnews - made} time(s)");
        }

        /// <summary>he stands on one cell, a machine is set on another and called, with the one that stood at the wreck. got: how near each came in 45 s</summary>
        static IEnumerator Sent(string name, CrashWatchPatrol patrol, int at, int from, float[] got)
        {
            var sw = patrol.Swarm; var life = patrol.Life; var him = CellMid(sw, at); var it = CellMid(sw, from); O.Move.Place(him + Vector3.up * 0.1f, 0f); yield return Kept(0.5); int k = sw.Spawn(it, 0f), gen = k >= 0 ? sw.Gen[k] : -1; got[0] = got[1] = 999f; life.enabled = true; yield return Frames(2);
            foreach (var line in sw.MapRound(him, 8).Split('\n')) Log("          " + line); float t0 = Time.time, next = 0f; life.Call(O.Valley.Player.transform.position, 60f);
            while (Time.time - t0 < 45f)
            {
                Keep(); yield return null; var he = O.Valley.Player.transform.position; if (life.Hunters == 0) life.Call(he, 60f); bool a = k >= 0 && sw.IsAlive(k) && sw.Gen[k] == gen, b = guardK >= 0 && sw.IsAlive(guardK) && sw.Gen[guardK] == guardGen;
                if (a) got[0] = Mathf.Min(got[0], FlatM(sw.Pos[k], he)); if (b) got[1] = Mathf.Min(got[1], FlatM(sw.Pos[guardK], he)); if (Time.time - t0 >= next) { next += 9f; Log($"   --   {name} {Time.time - t0:0} s: {(a ? $"the one sent is {FlatM(sw.Pos[k], he):0.0} m from him" : "the one sent is gone")}, {(b ? $"the one of the wreck {FlatM(sw.Pos[guardK], he):0.0} m" : "the one of the wreck is gone")}"); }
            }
            life.enabled = false; if (k >= 0 && sw.IsAlive(k) && sw.Gen[k] == gen) sw.Remove(k); yield return Kept(1);
        }

        static IEnumerator FellOne(CrashWatchPatrol patrol)
        {
            var sw = patrol.Swarm; var r = CrashWatchRig.I; CrashLogs.Snag tree = null; var box = new Bounds(); float best = 1e9f; var open = Map<byte[]>(sw, "open"); Physics.SyncTransforms();
            foreach (var s in r.LogsNow.Snags) { if (s.His || s.S == null || !s.S.Go) continue; int c = CellAt(sw, s.At); if (!sw.InWindow(s.At) || open[c] != 0) continue; var col = s.S.Go.GetComponentInChildren<Collider>(); float d = FlatM(s.At, r.SiteAt); if (col && d < best) { best = d; tree = s; box = col.bounds; } }
            Say(tree != null, "a burnt tree stands on a closed cell of the map"); if (tree == null) yield break; var axe = Object.FindAnyObjectByType<WoodAxe>(); var side = Quaternion.Euler(0f, 90f, 0f) * awayDir * 1.3f;
            O.Move.Place(OnLand(tree.At + side) + Vector3.up * 0.1f, 0f); yield return Kept(7); var was = CopyMap(sw); int reads = sw.WholeReads + sw.SoonRushes, own = patrol.SolidsReread, anew = patrol.MapAnews, solids = patrol.WreckOnMap, hits = 0;
            axe.GateTree = tree.S; while (!tree.S.Falling && hits < 80) { axe.Hit(tree.At + Vector3.up * 0.6f); hits++; yield return Kept(0.2); } axe.GateTree = null; yield return Until(() => tree.His, 15); yield return Kept(7);
            var now = CopyMap(sw); int opened = 0, shut = 0, outside = 0, differ = 0; Physics.SyncTransforms(); for (int c = 0; c < now.Open.Length; c++) { var m = CellMid(sw, c); bool near = m.x > box.min.x - 1.4f && m.x < box.max.x + 1.4f && m.z > box.min.z - 1.4f && m.z < box.max.z + 1.4f; if (near && sw.GroundCall.Closed(m.x, m.z, sw.Feet, sw.Blocked) != (now.Open[c] == 0)) differ++; if (now.Open[c] == was.Open[c]) continue; if (now.Open[c] != 0) opened++; else shut++; if (!near) outside++; }
            Say(tree.His && opened > 0 && outside == 0 && differ == 0 && sw.WholeReads + sw.SoonRushes == reads && patrol.SolidsReread > own, $"ON: a burnt tree of {tree.S.ButtCm:0} cm felled after {hits} strikes ({tree.His}): {opened} cells opened and {shut} closed, {outside} of them not at the tree; the rule says otherwise in {differ} there; whole readings {sw.WholeReads + sw.SoonRushes - reads}, own boxes read {patrol.SolidsReread - own} in {patrol.SolidsReadMs:0.0} ms, read anew {patrol.MapAnews - anew}; solids {solids} before, {patrol.WreckOnMap} now");
        }
    }
}
