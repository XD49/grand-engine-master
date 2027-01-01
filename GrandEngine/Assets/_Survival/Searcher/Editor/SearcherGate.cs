using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.FireScene;
using GE.Survival.Loop.EditorTools;
using GE.Survival.LoopScene.EditorTools;
using GE.Survival.Move;
using GE.Survival.One;
using GE.Survival.Snow;
using GE.Survival.Swarm;
using GE.Survival.Terrain;
using GE.Survival.WatchBeam;
using GE.Survival.WatchGaze;
using Unity.Collections;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Searcher.EditorTools
{
    // SEARCHER-1's check in the director's own world, batch:
    //   -executeMethod GE.Survival.Searcher.EditorTools.SearcherGate.RunAndQuit -seaOut <folder> [-seaClip | -seaOff | -seaHear] -mySwitches <csv with watch.searcher,1>
    // -seaOff: the switch stays off: nothing of it is made and the old eye is as it was. -seaClip: pictures and the engine's own sound of one pass.
    // What the check forces is said by the word FORCED.
    [InitializeOnLoad]
    public static partial class SearcherGate
    {
        static string Arg(string n) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        static bool Has(string n) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), n) >= 0;
        static readonly string dir = Arg("-seaOut"); static readonly bool clip = Has("-seaClip"), off = Has("-seaOff"), hear = Has("-seaHear"); static int fails, frame = -1, seedWas; static float black0;
        static readonly Stack<IEnumerator> stack = new Stack<IEnumerator>(); static readonly List<string> errors = new List<string>();
        static string Tag => off ? "off" : hear ? "hear" : clip ? "clip" : "play";
        static SearcherGate() { if (dir != null) EditorApplication.update += Step; }
        static void Say(string s) { Debug.Log("SEAGATE " + s); File.AppendAllText(Path.Combine(dir, $"searcher_{Tag}.txt"), s + "\n"); }
        static void Check(bool ok, string s) { if (!ok) fails++; Say((ok ? "PASS " : "FAIL ") + s); }
        public static void RunAndQuit() { Directory.CreateDirectory(dir); File.Delete(Path.Combine(dir, $"searcher_{Tag}.txt")); LoopSceneTools.Land().seed = int.TryParse(Arg("-seaSeed"), out int s) ? s : 1; EditorApplication.delayCall += () => SleeperStart.Play(); }
        static void Step()
        {
            if (!EditorApplication.isPlaying || Time.frameCount == frame) return; if (frame < 0) Application.logMessageReceived += (m, t, k) => { if (k == LogType.Exception || k == LogType.Error || k == LogType.Assert) errors.Add(m + " | " + (t ?? "").Split('\n')[0]); }; frame = Time.frameCount; if (GateInput.On) GateInput.Tick();
            try { if (stack.Count == 0) stack.Push(Run()); while (stack.Count > 0) { var top = stack.Peek(); if (!top.MoveNext()) { stack.Pop(); continue; } if (top.Current is IEnumerator inner) { stack.Push(inner); continue; } return; } End(); } catch (System.Exception e) { fails++; Say("EXCEPTION " + e); End(); }
        }
        static void End()
        {
            EditorApplication.update -= Step; ClipEnd(); var kinds = new Dictionary<string, int>(); foreach (var e in errors) { kinds.TryGetValue(e, out int n); kinds[e] = n + 1; } Say($"errors in the run: {errors.Count}"); foreach (var k in kinds) Say($"  {k.Value} x {k.Key}");
            Say($"RESULT SEARCHER {Tag}: {(fails == 0 ? "PASSED" : fails + " FAILED")}"); EditorApplication.Exit(fails == 0 ? 0 : 1);
        }

        static OneRig one; static CrashWatchRig cw; static GazeRig g; static SearcherRig sr; static ColdBody body; static TerrainOne T => cw.T; static Transform Him => one.Valley.Player.transform;
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        static void Keep() { if (body && !body.Dying) { body.Warmth = 100f; body.Health = 100f; } ClipFrame(); }
        static IEnumerator Wait(float s) { float u = Time.time + s; while (Time.time < u) { Keep(); yield return null; } }
        static IEnumerator Until(System.Func<bool> f, float s) { float u = Time.time + s; while (!f() && Time.time < u) { Keep(); yield return null; } }
        // the check moves him blind (no eyes, no feet): over a drop he would die of the bot, not of the game (j_play_set: 13 m, and the world began again)
        static void NoFalls() { foreach (var d in Object.FindObjectsByType<CrashWatchDeath>(FindObjectsSortMode.None)) d.enabled = false; int n = 0; foreach (var f in Object.FindObjectsByType<GE.Survival.Camp.FallHurt>(FindObjectsSortMode.None)) { Object.Destroy(f); n++; } Say($"  FORCED: falls do not hurt him ({n} part taken out); the check moves him blind"); }
        static int Lenses() { var b = Object.FindAnyObjectByType<GE.Survival.Loop.LoopInventory>(); return b ? b.Inv.CountOf(SearcherRig.DropItem) : 0; }
        static int lens0;
        static void Clock(bool night) { var c = one.Clock; float day = DayClock.DayS(c.S); c.Set(night ? day + 0.5f * DayClock.NightS(c.S) : 0.4f * day); Say($"  FORCED: the clock set to {c.Face}"); }
        static void Put(Vector3 p, float yaw) { p.y = T.Player.SupportHeight(p.x, p.z) + 0.1f; T.Player.Teleport(p, yaw); }
        static float YawTo(Vector3 from, Vector3 to) { var d = to - from; return Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; }

        static IEnumerator Run()
        {
            float up = Time.realtimeSinceStartup; while (!(g = GazeRig.I) || !g.Ready || !(one = Object.FindAnyObjectByType<OneRig>()) || !one.Ready || !(cw = CrashWatchRig.I) || !cw.Built || CrashWatchRestart.BlackUp) { if (Time.realtimeSinceStartup - up > 900f) { Check(false, "the world came up (900 s)"); yield break; } yield return null; }
            body = Object.FindAnyObjectByType<ColdBody>(); yield return Wait(4f); Say($"=== SEARCHER-1 {Tag}, seed {T.Seed}, batch {Application.isBatchMode} ===");
            if (off)
            {
                Check(!SearcherRig.On && !SearcherRig.I && GazeRig.MakeHost == null, "OFF: nothing is made, the gaze's opening is empty"); Check(g.Host is CrashGazeHost, $"the gaze's eye is the old one ({g.Host.GetType().Name})"); Check(!CrashWatchRig.HideBeam && !CrashWatchRig.HideGlow && !WatchBeamRig.Near, "its beam and glow are drawn");
                var d = Resources.Load<WatchGazeSettings>("WatchGaze/WatchGazeSettings"); Check(JsonUtility.ToJson(d) == JsonUtility.ToJson(g.S), "the gaze's numbers are the file's own"); var bs = Resources.Load<WatchBeamSettings>("WatchBeam/WatchBeamSettings"); Check(!bs || JsonUtility.ToJson(bs) == JsonUtility.ToJson(WatchBeamRig.I.S), "the light's numbers are the file's own");
                bool took = g.Call(Him.position); float t0 = Time.time; yield return Until(() => g.Found, 60f); Check(took && g.Found, $"the old eye still finds him when called, after {Time.time - t0:0.0} s"); yield break;
            }
            sr = SearcherRig.I; Check(sr && g.Host == (IGazeHost)sr, "ON: the searcher is the gaze's eye"); if (!sr) yield break; Check(CrashWatchRig.HideBeam && CrashWatchRig.HideGlow, "the summit's beam and glow are off"); yield return Until(() => sr.Up, 20f);
            Say($"  {sr.Id}: {Flat(sr.transform.position - Him.position).magnitude:0} m from him, {sr.HeightOverTops:0.0} m over the treetops, health {sr.Health:0}"); Speed(); Clock(false);
            if (clip) { yield return Clip(); yield break; }
            Check(SearcherEars.On == hear, $"watch.searcher_hears is {(SearcherEars.On ? "on" : "off")}"); if (hear) { yield return Hear(); yield break; }
            lens0 = Lenses(); NoFalls(); Check(sr.Ears == null, "with it off nothing listens");
            float gw = -1f, gr = 0f; var ga = Vector3.zero; SearcherRig.GroundWind = (gwId, gwAt, gwR, gwMs) => { gw = gwMs; gr = gwR; ga = gwAt; }; yield return Wait(1f); float gSearch = gw; Check(gw > 0f && Flat(ga - sr.transform.position).magnitude < 1f, $"FORCED (the check listens): searching it tells the snow {gw:0.0} m/s at {gr:0} m round it");
            // put into the live forest, where trees stand
            var spot = ForestSpot(sr.Pool, 50f); Put(spot, YawTo(spot, sr.transform.position)); Say($"  FORCED: he is put into the live forest, {Flat(spot - sr.Pool).magnitude:0} m from its light"); yield return Wait(6f);
            { var a = sr.GetComponentInChildren<SearcherBody>().GetComponentInChildren<AudioSource>(); string l = ""; foreach (float m in new[] { 20f, 50f, 100f, 150f, 200f, 250f, 300f }) l += $" {m:0} m {a.volume * a.GetCustomCurve(AudioSourceCurveType.CustomRolloff).Evaluate(m / a.maxDistance):0.00}"; Say("  its sound by distance (1 = the file as it is):" + l); }
            {
                float u = Time.time + 20f, lo = 1e9f, hi = -1e9f, sum = 0f, way = 1e9f; int n = 0; while (Time.time < u && !g.Found) { Keep(); float h = sr.HeightOverUnder; lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h); sum += h; way = Mathf.Min(way, sr.HeightOverTops); n++; yield return null; }
                Check(n > 0 && sum / n > SearcherRig.S.highM - 3f && sum / n < SearcherRig.S.highM + 6f && lo > SearcherRig.S.highM - 3f, $"searching for 20 s it is {sum / Mathf.Max(1, n):0.0} m over the treetops under it (lowest {lo:0.0}, highest {hi:0.0}); over the highest treetop in the next 24 m of its way at least {way:0.0}");
            }
            // he waits until it finds him by itself
            var p1 = Flat(sr.transform.position); float w = Time.time, far = 0f; var last = p1; Say($"he waits in the forest for it, {Flat(Him.position - sr.transform.position).magnitude:0} m away"); int shots = 0; float fast = 0f, heard = -1f;
            while (!g.Found && Time.time - w < 900f)
            {
                Keep(); yield return null; var q = Flat(sr.transform.position); far += (q - last).magnitude; last = q; fast = Mathf.Max(fast, Flat(sr.Velocity).magnitude); float d = Flat(sr.transform.position - Him.position).magnitude; if (heard < 0f && Ear() > 0.05f) heard = d;
                if (shots == 0 && d < 50f) { shots++; Stills("1_day_searching"); } if (shots == 1 && d < 38f) { shots++; Stills("1b_day_searching_near"); }
            }
            Check(g.Found, $"it found him by itself after {Time.time - w:0} s ({far:0} m flown, {fast:0.00} m/s at the most)"); Say($"  the sound stood over 0.05 from {heard:0} m on"); if (!g.Found) { Say($"  FORCED: called to him"); g.Calls.Beat(Him.position); yield return Until(() => g.Found, 120f); }
            Check(RaidClock.I && RaidClock.I.Running, "the raid began by the gaze's own path (RaidClock)"); yield return Until(() => g.State == GazeState.Locked, 10f); Check(g.State == GazeState.Locked, $"its light is on him ({g.State})"); float tl = Time.time; yield return Until(() => Mathf.Abs(sr.HeightOverTops - SearcherRig.S.lowM) < 1f, 30f); Check(Mathf.Abs(sr.HeightOverTops - SearcherRig.S.lowM) < 1.5f, $"lowered to {sr.HeightOverTops:0.0} m over the treetops in {Time.time - tl:0.0} s, {sr.transform.position.y - sr.Surface(sr.transform.position.x, sr.transform.position.z):0.0} m over the ground");
            Check(gw > gSearch, $"found and low it tells the snow more: {gw:0.0} m/s"); Stills("2_day_found"); float w0 = RaidClock.I ? RaidClock.I.Sent : 0; yield return Wait(25f); Say($"  25 s on: {g.State}, wanted {g.Wanted:0}, raid wave {(RaidClock.I ? RaidClock.I.Wave : -1)}, {(RaidClock.I ? RaidClock.I.Sent : 0)} machines sent, {(SwarmRig.I ? SwarmRig.I.Alive : 0)} alive");
            // he runs, at his fastest on packed ground, straight away: it must keep him
            yield return Until(() => g.State == GazeState.Locked, 60f); yield return Run(0f, 40f, "straight away from it"); if (!SearcherLost.On) Check(g.Found && g.State == GazeState.Locked, $"running straight away 40 s does not shake it ({g.State} {g.LostBy})"); else { Kept("running straight away"); yield return Until(() => g.State == GazeState.Locked, 60f); yield return Run(0f, 40f, "away from it, a sharp turn each time it loses him", true); Kept("turning while hidden"); float fogRow = cw.S.sightFogShare; foreach (var (h, clear) in new[] { (3f, false), (8f, false), (8f, true), (12f, true) }) { cw.S.sightFogShare = clear ? 2f : fogRow; if (clear) Say("  FORCED: the next one as on a clear day: fog does not count for its sight"); yield return Until(() => g.State == GazeState.Locked, 60f); Check(g.State == GazeState.Locked, "it has him before he is hidden"); yield return Hidden(h); if (h < 5f) Kept($"hidden {h:0} s and turned"); if (h < 5f || (clear && h < 10f)) Check(g.State == GazeState.Locked, $"hidden {h:0} s and turned: he does not get clear for good, it has him again after {lostMost:0.0} s"); else Say($"  hidden {h:0} s and turned, no rule for it (hiding may work): {(g.State == GazeState.Locked ? $"it has him again after {lostMost:0.0} s" : "HE GETS AWAY")}"); if (g.State != GazeState.Locked) { Put(Flat(g.LandAt), 0f); Say("  FORCED: put back into its light"); } } cw.S.sightFogShare = fogRow; }
            yield return Until(() => g.State == GazeState.Locked, 60f); yield return Run(180f, 20f, "back under it"); Check(g.State == GazeState.Locked || g.State == GazeState.Lost || g.State == GazeState.Searching, $"doubling back under it: {g.State} ({g.LostBy})"); yield return Until(() => g.State == GazeState.Locked, 40f); Check(g.State == GazeState.Locked, "it has him again or still");
            // hidden once found: a wall is put between, the raid must go on
            var wall = GameObject.CreatePrimitive(PrimitiveType.Sphere); Object.DestroyImmediate(wall.GetComponent<Collider>()); wall.AddComponent<MeshCollider>().convex = false; wall.transform.localScale = new Vector3(8f, 8f, 8f); wall.transform.position = Him.position + Vector3.up * 5.2f; Physics.SyncTransforms(); float th = Time.time; yield return Until(() => g.State != GazeState.Locked, 20f); yield return Wait(45f);
            Check(g.Found && RaidClock.I && RaidClock.I.Running, $"FORCED (a solid roof set over him): hidden {Time.time - th:0} s, still found ({g.State}, wanted {g.Wanted:0}), the raid runs"); Object.Destroy(wall); yield return Until(() => g.State == GazeState.Locked, 60f); Check(g.State == GazeState.Locked, "the roof gone, it has him again");
            // the flash by day, then he runs at the pace this snow gives him
            if (SwarmRig.I) SwarmRig.I.Clear(); yield return Flash(true); yield return Wait(14f); Check(sr.HeightOverTops > SearcherRig.S.highM - 4f, $"it has gone back up: {sr.HeightOverTops:0.0} m over the treetops"); if (SwarmRig.I) SwarmRig.I.Clear();
            // night
            Clock(true); yield return Wait(8f); yield return Near(45f); yield return Wait(3f); Stills("3_night_searching"); yield return Found(); yield return Until(() => Mathf.Abs(sr.HeightOverTops - SearcherRig.S.lowM) < 1f, 30f); yield return Until(() => g.State == GazeState.Locked, 20f); Stills("4_night_found");
            // the flash at night, and he stays where he is: how soon it has him again
            yield return Flash(false); Clock(false); yield return Until(() => g.State == GazeState.Locked, 60f); yield return Wait(4f);
            // the fire under it: the wind the live wood is given, and what it makes of it
            { var wf = Object.FindAnyObjectByType<WoodFireRig>(); var q = sr.transform.position; q.y = Him.position.y; for (int m = 0; m <= 40; m += 8) { var wd = sr.WindAt(q + Vector3.forward * m); Say($"  wind for a fire {m} m from under it, {sr.transform.position.y - q.y:0} m high: {wd.ms:0.0} m/s; wood burns away x{wf.W.WindEat(wd.ms):0.00} (the world's wind {wf.WindMs:0.0} m/s: x{wf.W.WindEat(wf.WindMs):0.00})"); } Check(wf.W.WindHook != null, "the live fire reads the downwash"); }
            // shot down by the gun's own way in: a line from his eye, what it meets is asked for IHit
            int hits = 0, misses = 0; while (sr.Up && hits < 400 && misses < 400) { Keep(); var eye = Him.position + Vector3.up * 1.6f; var to = (sr.transform.position - eye).normalized; RaycastHit best = default; float bd = 1e9f; foreach (var h in Physics.RaycastAll(eye, to, 90f, ~0, QueryTriggerInteraction.Ignore)) if (!h.collider.transform.IsChildOf(Him) && h.distance < bd) { bd = h.distance; best = h; } var t = best.collider ? best.collider.GetComponentInParent<IHit>() : null; if (t is SearcherRig) { t.Hit(10f, best.point, false, "bullet"); hits++; } else misses++; yield return null; }
            Check(!sr.Up && hits == 180, $"shot down by {hits} rounds of 10 (4 magazines = 180), {misses} met something else"); Stills("5_shot"); yield return Until(() => !sr.Falling, 15f); yield return Wait(0.5f); Check(!sr.Falling, "it lies on the ground"); Check(gw == 0f, $"and its wind has stopped ({gw:0.0})"); SearcherRig.GroundWind = null; int comp = 0, pack = Lenses() - lens0; if (GroundDrops.I) foreach (var d in GroundDrops.I.All) if (d.Item == SearcherRig.DropItem && Flat(d.Root.position - sr.DropAt).magnitude < 4f) comp += d.Count; Check(comp + pack == 1, $"one {SearcherRig.DropItem} came of it: {comp} lies by it, {pack} he took up (by itself, as every drop he stands near)"); Check(!(RaidClock.I && RaidClock.I.Running) && !g.Found, "no light, no raid"); Check(!g.Call(Him.position), "while it is down no call is taken"); yield return Wait(3f);
            Put(Flat(sr.transform.position) + Dir(40f) * 17f, YawTo(Dir(40f), Vector3.zero)); yield return Wait(2f); Stills("6_wreck"); Say($"  the next one in {sr.NextAtS - Time.time:0} s; he waits for it"); var id = sr.Id; yield return Until(() => sr.Up, 320f); Check(sr.Up && sr.Id != id && sr.Health == SearcherRig.S.health, $"a new one came: {sr.Id}, {Flat(sr.transform.position - Him.position).magnitude:0} m off"); yield return Wait(2f);
        }
        // FORCED: he is moved each frame at his fastest sprint on packed ground (the harness has no keys)
        static float gapMost, lostMost; // the last run: the farthest he was from the middle of its light, the longest it was without him
        static void Kept(string how) { float n = SearcherRig.S.lostM, t = SearcherRig.S.lostS; Check(g.Found && gapMost <= n && lostMost <= t, $"{how}: never more than {n:0} m from its search ({gapMost:0.0} m) and it has him again within {t:0} s (longest {lostMost:0.0} s)"); }
        // FORCED: a solid lid goes with him for hideS while he runs on with a turn of 90 degrees at the moment it loses him; then the lid is gone and it must find him by its own search
        static IEnumerator Hidden(float hideS)
        {
            var d = Flat(Him.position - sr.transform.position).normalized; if (d.sqrMagnitude < 0.5f) d = Vector3.forward; var at = Flat(Him.position); float t0 = Time.time, lostT = -1f, sawT = -1f; gapMost = lostMost = 0f; bool searched = false;
            var lid = GameObject.CreatePrimitive(PrimitiveType.Sphere); Object.DestroyImmediate(lid.GetComponent<Collider>()); lid.AddComponent<MeshCollider>().convex = false; lid.transform.localScale = new Vector3(8f, 8f, 8f);
            while (Time.time - t0 < 60f)
            {
                Keep(); if (Time.time - t0 > 4f) { at += d * sr.SprintMs * Time.deltaTime; } Put(at, YawTo(Vector3.zero, d)); if (lid) { lid.transform.position = Him.position + Vector3.up * (Time.time - t0 > 4f ? 5.2f : 200f); Physics.SyncTransforms(); } yield return null;
                if (lostT < 0f) { if (Time.time - t0 > 4f && g.State != GazeState.Locked) { lostT = Time.time; d = Quaternion.Euler(0f, 90f, 0f) * d; } continue; }
                gapMost = Mathf.Max(gapMost, Flat(Him.position - g.LandAt).magnitude); lostMost = Time.time - lostT; searched |= g.State == GazeState.Searching; if (lid && lostMost >= hideS) { Object.Destroy(lid); lid = null; }
                if (!lid && g.LineFree && sawT < 0f) sawT = lostMost; if (g.State == GazeState.Locked) break;
            }
            if (lid) Object.Destroy(lid); Check(lostT >= 0f && searched, $"FORCED (a lid goes with him): it really lost him and searched"); Say($"FORCED (a lid over him for {hideS:0} s, a turn of 90 degrees as it lost him, then on at {sr.SprintMs:0.00} m/s): at most {gapMost:0.0} m from its light, without him {lostMost:0.0} s, the line to him free again after {sawT:0.0} s, now {g.State}; noticed {(sr.Lost.NoticedT > t0 ? $"last {Time.time - sr.Lost.NoticedT:0.0} s ago" : "never")}; fog at {cw.S.sightDayM:0} m {cw.FogShare(cw.S.sightDayM):0.00}, so it notices him {sr.NoticeM:0} m from its light");
        }
        static IEnumerator Run(float turn, float secs, string what, bool turns = false)
        {
            var d = Flat(Him.position - sr.transform.position).normalized; if (d.sqrMagnitude < 0.5f) d = Vector3.forward; d = Quaternion.Euler(0f, turn, 0f) * d; float t0 = Time.time, lit = 0f; var at = Flat(Him.position); var from = at; float off = 0f, fast = 0f; int lost = 0; var was = g.State; gapMost = lostMost = 0f; float lostT = -1f; var hid = new Dictionary<string, int>();
            while (Time.time - t0 < secs || (SearcherLost.On && lostT >= 0f && Time.time - lostT < SearcherRig.S.lostS + 15f && turn == 0f)) { Keep(); at += d * sr.SprintMs * Time.deltaTime; Put(at, YawTo(Vector3.zero, d)); yield return null; if (g.InLight) lit += Time.deltaTime; off = Mathf.Max(off, Flat(Him.position - sr.transform.position).magnitude); fast = Mathf.Max(fast, Flat(sr.Velocity).magnitude); gapMost = Mathf.Max(gapMost, Flat(Him.position - g.LandAt).magnitude); if (was == GazeState.Locked && g.State != was) { lost++; lostT = Time.time; if (turns) d = Quaternion.Euler(0f, lost % 2 == 1 ? 90f : -90f, 0f) * d; } if (g.State == GazeState.Locked) lostT = -1f; else if (lostT >= 0f) lostMost = Mathf.Max(lostMost, Time.time - lostT); was = g.State; if (!g.LineFree && Physics.Linecast(sr.transform.position, Him.position + Vector3.up * 1.6f, out var hit, ~0, QueryTriggerInteraction.Ignore) && !hit.collider.transform.IsChildOf(Him)) { string by = hit.collider.name; hid.TryGetValue(by, out int k); hid[by] = k + 1; } }
            { string l = ""; foreach (var k in hid) l += $" {k.Key} {k.Value}"; Say($"  between its body and his head while it could not see him, in frames:{(l == "" ? " nothing met" : l)}"); }
            Say($"FORCED (moved at his fastest, {sr.SprintMs:0.00} m/s, no key) {what} for {secs:0} s, {Flat(Him.position - from).magnitude:0} m: in its light {lit:0.0} s, lost {lost} times, at most {off:0} m off (from its light {gapMost:0.0} m), longest without him {lostMost:0.0} s; it flew {fast:0.00} m/s at the most, its top is {sr.TopMs:0.00}");
        }
        // the flash's own call; runs: he goes straight away from the light at the pace of this snow
        static IEnumerator Flash(bool runs)
        {
            yield return Until(() => g.State == GazeState.Locked, 60f); yield return Until(() => g.Blind(), 40f); Check(g.State == GazeState.Blind, $"FORCED: the flash's own call: {g.State}"); float t0 = Time.time, search = -1f, free = -1f, again = -1f; var at = Him.position; var d = Flat(Him.position - sr.transform.position).normalized; if (d.sqrMagnitude < 0.5f) d = Vector3.forward;
            while (Time.time - t0 < 90f) { Keep(); if (runs) Put(Flat(Him.position) + d * runMs * Time.deltaTime, YawTo(Vector3.zero, d)); yield return null; float t = Time.time - t0; if (search < 0f && g.State == GazeState.Searching) search = t; if (!g.Found) { free = t; break; } if (g.State == GazeState.Locked) { again = t; break; } }
            Say($"  the flash, he {(runs ? $"runs at {runMs:0.00} m/s" : "stays")}: its light does not search for {search:0.0} s; free after {free:0.0} s, found again after {again:0.0} s, {Flat(Him.position - at).magnitude:0} m from where he was"); if (runs) { Check(free > 0f, "he gets away by the flash"); Check(!(RaidClock.I && RaidClock.I.Running), "the raid's clock has stopped"); } else Check(again > SearcherRig.S.flashS, "staying, he is found again");
        }
        static Vector3 Dir(float deg) => Quaternion.Euler(0f, deg, 0f) * Vector3.forward;
        static float Ear() { var b = sr.GetComponentInChildren<SearcherBody>(); if (!b) return 0f; float d = Vector3.Distance(Him.position, b.transform.position); foreach (var a in b.GetComponentsInChildren<AudioSource>()) return a.volume * a.GetCustomCurve(AudioSourceCurveType.CustomRolloff).Evaluate(Mathf.Clamp01(d / a.maxDistance)); return 0f; }
        // he is put this far before its light
        static IEnumerator Near(float m) { var p = ForestSpot(sr.Pool, m); Put(p, YawTo(p, sr.transform.position)); Say($"  FORCED: put {Flat(p - sr.Pool).magnitude:0} m from its light"); yield return Wait(4f); }
        static IEnumerator Found() { if (!g.Found) { bool c = g.Calls.Beat(Him.position); Say($"  FORCED: called to him by the gaze's own call: {c}"); yield return Until(() => g.Found, 90f); } Check(g.Found, "found"); }
        // a place in the live forest about this far from a point, with trees round it and none on him
        static Vector3 ForestSpot(Vector3 from, float m)
        {
            var f = T.Gen.Valley.Forest; var trees = new List<ForestTree>(); Vector3 best = from; float bs = -1e9f;
            for (int a = 0; a < 24; a++) for (int r = 0; r < 4; r++) { var q = from + Dir(a * 15f) * (Mathf.Max(20f, m) + r * 6f); if (T.Ground == null || !T.Ground.Contains(q.x, q.z)) { if (T.Gen.SlopeDeg(q.x, q.z) > 20f) continue; } if (f.Alive(q.x, q.z) < 0.5f || T.Gen.WaterLevel(q.x, q.z) > T.Gen.Height(q.x, q.z)) continue; trees.Clear(); f.Near(q.x, q.z, 12f, trees); float near = 9f; foreach (var t in trees) near = Mathf.Min(near, new Vector2(t.Pos.x - q.x, t.Pos.y - q.z).magnitude); float s = Mathf.Min(trees.Count, 14) + Mathf.Min(near, 1.5f) * 4f - T.Gen.SlopeDeg(q.x, q.z) * 0.4f - r; if (s > bs) { bs = s; best = q; } }
            return best;
        }
        // his run speed in the forest's snow: the game's own rule at many places that are loaded
        static float runMs = 3f;
        static void Speed()
        {
            var ms = one.Move.Settings; var gr = T.Ground; var f = T.Gen.Valley.Forest; var v = new List<float>(); var deep = new List<float>(); var c = Him.position;
            for (float z = -120f; z <= 120f; z += 6f) for (float x = -120f; x <= 120f; x += 6f) { float px = c.x + x, pz = c.z + z; if (!gr.Contains(px, pz) || f == null || f.Share(px, pz) < 0.5f) continue; float l = gr.LooseDepth(px, pz); deep.Add(l); var t = MoveRules.Ground(ms.ground, ms.player, l, GroundKind.FrozenSoil, ms.ground.snowLossShare); v.Add((t.CanRun ? ms.player.sprintSpeed : ms.player.walkSpeed) * t.Speed * ms.climb.walkSpeedMul); }
            if (v.Count == 0) { Say("  no forest loaded round him: no speed"); return; } v.Sort(); deep.Sort(); runMs = v[v.Count / 2]; Say($"his run in the forest's own snow on the flat, the game's rule at {v.Count} places: {v[v.Count / 10]:0.00} / {runMs:0.00} / {v[v.Count * 9 / 10]:0.00} m/s (slow tenth / middle / fast tenth); loose snow {deep[deep.Count / 10]:0.00} / {deep[deep.Count / 2]:0.00} / {deep[deep.Count * 9 / 10]:0.00} m; his fastest on packed ground {sr.SprintMs:0.00}; the searcher's top {sr.TopMs:0.00}");
        }

        // ---- stills: from behind him, and from his side ----
        static void Stills(string n)
        {
            var fc = T.Camera; var cam = fc ? fc.Cam : Camera.main; if (!cam) { Check(false, "a camera"); return; } bool was = fc && fc.enabled; if (fc) fc.enabled = false; var p0 = cam.transform.position; var r0 = cam.transform.rotation; var me = Him.position; var mid = Vector3.Lerp(sr.transform.position, sr.Pool, 0.35f); var d = Flat(mid - me).normalized; if (d.sqrMagnitude < 0.1f) d = Him.forward; var side = Vector3.Cross(Vector3.up, d);
            void Shot(string a, Vector3 at, Vector3 look) { at.y = Mathf.Max(at.y, cw.GroundY(at.x, at.z) + 0.8f); cam.transform.position = at; cam.transform.rotation = Quaternion.LookRotation(look - at); Still(cam, $"{n}_{a}"); }
            float fov = cam.fieldOfView; cam.fieldOfView = 78f; var bk = me - d * 6.5f + side * 1.2f + Vector3.up * 1.8f; float el = Mathf.Clamp(Mathf.Atan2(sr.transform.position.y - bk.y, Flat(sr.transform.position - bk).magnitude) * Mathf.Rad2Deg - 30f, 0f, 22f); Shot("behind_him", bk, bk + Quaternion.AngleAxis(-el, side) * d * 10f); cam.fieldOfView = fov; Shot("from_the_side", me + side * 24f - d * 6f + Vector3.up * 5f, Vector3.Lerp(me, sr.transform.position, 0.5f)); cam.transform.SetPositionAndRotation(p0, r0); if (fc) fc.enabled = was; var b = sr.GetComponentInChildren<SearcherBody>();
            Say($"still {n}: {one.Clock.Face}, weather {one.Snow.Weather.Kind}, {g.State}, it is {Flat(sr.transform.position - me).magnitude:0} m off and {sr.transform.position.y - me.y:0} m over him, its light {Flat(sr.Pool - me).magnitude:0} m off, strength {(WatchBeamRig.I ? WatchBeamRig.I.Strength : -1f):0.00}, {(b ? b.PuffsNow : 0)} puffs, blow {(b ? b.BlowNow : 0f):0.00}");
        }
        static void Still(Camera cam, string name)
        {
            var rt = RenderTexture.GetTemporary(1280, 720, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt; var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); tex.Apply(); RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt); File.WriteAllBytes(Path.Combine(dir, name + ".png"), tex.EncodeToPNG()); Object.DestroyImmediate(tex);
        }

        // ---- the clip: the engine's own mix and the picture over his shoulder, 30 a second ----
        static IEnumerator Clip()
        {
            var spot = ForestSpot(sr.Pool, 110f); Put(spot, YawTo(spot, sr.Pool)); yield return Wait(3f); Say($"  FORCED: he stands {Flat(Him.position - sr.transform.position).magnitude:0} m from it; the gaze's own call brings it"); ClipStart(); yield return Wait(2f); g.Calls.Beat(Him.position); yield return Until(() => g.State == GazeState.Locked, 45f); yield return Wait(9f);
            float next = 0f; while (sr.Up) { Keep(); if (Time.time >= next) { next = Time.time + 0.033f; sr.Hit(20f, sr.transform.position, false); } yield return null; } yield return Until(() => !sr.Falling, 15f); yield return Wait(5f); ClipEnd();
        }
        static FileStream wav; static int wavN, clipF; static RenderTexture crt; static Texture2D ctex; static string cdir; static Vector3 cpos, clook; static bool clipOn;
        static void ClipStart() { cdir = Path.Combine(dir, "frames"); Directory.CreateDirectory(cdir); Time.captureFramerate = 30; wav = new FileStream(Path.Combine(cdir, "sound.wav"), FileMode.Create); wav.Write(new byte[44], 0, 44); wavN = clipF = 0; clipOn = AudioRenderer.Start(); cpos = Vector3.zero; Say($"  the clip starts: the engine's own mix {(clipOn ? "is written" : "is NOT written")}"); }
        static void ClipFrame()
        {
            if (wav == null) return; int ch = AudioSettings.speakerMode == AudioSpeakerMode.Mono ? 1 : 2, n = AudioRenderer.GetSampleCountForCaptureFrame(); var buf = new NativeArray<float>(n * ch, Allocator.Temp); if (AudioRenderer.Render(buf)) { var b = new byte[buf.Length * 2]; for (int i = 0; i < buf.Length; i++) { short v = (short)Mathf.Clamp(buf[i] * 32767f, -32768f, 32767f); b[i * 2] = (byte)(v & 255); b[i * 2 + 1] = (byte)((v >> 8) & 255); } wav.Write(b, 0, b.Length); wavN += b.Length; } buf.Dispose();
            var fc = T.Camera; var cam = fc ? fc.Cam : Camera.main; if (!cam) return; if (!crt) { crt = new RenderTexture(960, 540, 24); ctex = new Texture2D(960, 540, TextureFormat.RGB24, false); } if (fc) fc.enabled = false; var me = Him.position; var d = Flat(sr.transform.position - me); d = d.sqrMagnitude > 4f ? d.normalized : Him.forward; var at = me - d * 7f + Vector3.Cross(Vector3.up, d) * 1.2f + Vector3.up * 1.8f; float el = Mathf.Clamp(Mathf.Atan2(sr.transform.position.y - at.y, Flat(sr.transform.position - at).magnitude) * Mathf.Rad2Deg - 28f, 0f, 20f); var look = at + Quaternion.AngleAxis(-el, Vector3.Cross(Vector3.up, d)) * d * 20f; float fov = cam.fieldOfView; cam.fieldOfView = 78f;
            if (cpos == Vector3.zero) { cpos = at; clook = look; } cpos = Vector3.Lerp(cpos, at, 0.06f); clook = Vector3.Lerp(clook, look, 0.08f); cpos.y = Mathf.Max(cpos.y, cw.GroundY(cpos.x, cpos.z) + 0.6f); cam.transform.SetPositionAndRotation(cpos, Quaternion.LookRotation(clook - cpos)); var was = cam.targetTexture; cam.targetTexture = crt; cam.Render(); cam.targetTexture = was; cam.fieldOfView = fov; RenderTexture.active = crt; ctex.ReadPixels(new Rect(0, 0, 960, 540), 0, 0); RenderTexture.active = null; File.WriteAllBytes(Path.Combine(cdir, $"f{clipF++:00000}.jpg"), ctex.EncodeToJPG(88));
        }
        static void ClipEnd()
        {
            if (wav == null) return; AudioRenderer.Stop(); Time.captureFramerate = 0; int ch = AudioSettings.speakerMode == AudioSpeakerMode.Mono ? 1 : 2, hz = AudioSettings.outputSampleRate; wav.Seek(0, SeekOrigin.Begin); var w = new BinaryWriter(wav); var A = System.Text.Encoding.ASCII; w.Write(A.GetBytes("RIFF")); w.Write(36 + wavN); w.Write(A.GetBytes("WAVEfmt ")); w.Write(16); w.Write((short)1); w.Write((short)ch); w.Write(hz); w.Write(hz * ch * 2); w.Write((short)(ch * 2)); w.Write((short)16); w.Write(A.GetBytes("data")); w.Write(wavN); w.Flush(); wav.Close(); wav = null; Say($"  the clip: {clipF} frames, {wavN / (float)(hz * ch * 2):0.0} s of sound");
        }
    }
}
