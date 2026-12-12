using System.Collections;
using System.Collections.Generic;
using GE.Survival.Fire;
using GE.Survival.One;
using GE.Survival.Snow;
using Unity.Profiling;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // STRESS-1 (measure only, no rule changes): is a burning forest or a big bonfire cheap in Survival_Fire2?
    // Fire2 has no standing trees and no tree view (the forest is the ForestStand model alone), so the drawing stand-in is the wood the
    // game does draw: each tree a 40 cm x 7 m trunk of real WoodFire wood lying on a 4 m grid, all set burning at once (every segment
    // burning, as a burning crown's dropped branch is), each its own fire with the game's own flames, smoke, sparks and lamp.
    // Alongside it the ForestStand model with the same trees all lit, stepped every frame (its own cost).
    //   forest 100 (10 x 10) and 500 (25 x 20): the camera inside the stand and 8 m outside its edge; before = the same trunks cold
    //   bonfire: 50 pieces in one pile, the camera 3 m away looking down into it; before = the same pile cold
    //   each at night, calm and then a blizzard. 120 real frames each: frame, main thread, render thread, draw calls, the wood step,
    //   the stand's tick, lights on, particles alive.
    //   unity command --project-path . script eval "GE.Survival.FireScene.EditorTools.StressGate.Run(); 1"
    public static class StressGate
    {
        static string Dir = "../reports/playtest/2026-12-12_stress/";
        const string FullDir = "../reports/playtest/2026-12-12_stress/", ShortDir = "../reports/playtest/2026-12-12_stress_short/";
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static double t0; static int errors;
        static readonly List<string> results = new List<string>(); static string still; static Grabber grab;
        static OneRig O => Object.FindAnyObjectByType<OneRig>();
        static WoodFireRig R => Object.FindAnyObjectByType<WoodFireRig>();

        [MenuItem("Survival/STRESS gate (forest + bonfire frame time)")]
        public static void Run() => Start(false);

        // PERF S1 A/B, SHORT (about 6-10 min): forest 100 and 500, calm, inside the stand, cold then burning, a fixed number of
        // frames per leg (60 cold, 30 burning, each leg capped at 2 min of wall time), run once with the old all-pairs pass and once
        // with the grid. Scene time is held at 1/30 s a frame in every leg (one wood step each 3 frames), so the old pass cannot run
        // into the catch-up spiral and both are timed on the same steps. Lines go to reports/playtest/2026-12-12_stress_short/.
        //   unity command --project-path . script eval "GE.Survival.FireScene.EditorTools.StressGate.RunShort(); 1"
        [MenuItem("Survival/STRESS gate SHORT (forest, old pass vs grid, + parallel trunks, ~13 min)")]
        public static void RunShort() => Start(true);
        // never-sleeps step 0: the crossed grid legs only (100 and 500), with the wake lines
        [MenuItem("Survival/STRESS gate WAKE (crossed forest 100 + 500, grid, wake lines)")]
        public static void RunWake() { wakeOnly = true; Start(true); }
        static bool wakeOnly, wakeLegs;

        static bool shortRun;
        public static bool Busy => running;
        static void Start(bool shortMode)
        {
            if (EditorApplication.isPlaying) { Debug.LogError("STRESSGATE: stop Play first"); return; }
            shortRun = shortMode; Dir = shortMode ? ShortDir : FullDir;
            running = true; errors = 0; results.Clear(); still = null;
            System.IO.Directory.CreateDirectory(Dir); foreach (var f in System.IO.Directory.GetFiles(Dir, "*.png")) System.IO.File.Delete(f);
            System.IO.File.WriteAllText(Dir + "results.txt", $"STRESS gate{(shortMode ? " SHORT" : "")} {System.DateTime.Now.ToString("yyyy-MM-dd HH:mm", System.Globalization.CultureInfo.InvariantCulture)}, {SystemInfo.processorType}, {SystemInfo.graphicsDeviceName}, {Screen.width}x{Screen.height} game view, Unity {Application.unityVersion}\n");
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene("Assets/_Survival/Scenes/Survival_Fire2.unity");
            jobs.Clear(); jobs.Push(shortMode ? ShortGate() : Gate()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void OnLog(string msg, string stack, LogType type) { if (type == LogType.Error || type == LogType.Exception) { errors++; if (errors < 4) results.Add("error: " + msg); } }
        // every line also goes to results.txt as it comes (a run cut short still leaves its numbers)
        static void Log(string s) { results.Add(s); Debug.Log("STRESSGATE " + s); try { System.IO.File.AppendAllText(Dir + "results.txt", s + "\n"); } catch (System.Exception) { } }
        static void Done(string why)
        {
            running = false; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog; Time.captureDeltaTime = 0f;
            foreach (var r in recs) r.Dispose(); recs.Clear();
            Debug.Log($"STRESSGATE done ({why}), errors {errors}\n" + string.Join("\n", results));
            EditorApplication.isPlaying = false;
        }
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > (shortRun ? 1500 : 7200)) { Done("timeout"); return; }
            if (!EditorApplication.isPlaying) return;
            try { while (jobs.Count > 0) { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) { jobs.Push(inner); continue; } break; } jobs.Pop(); } if (jobs.Count == 0) Done("done"); }
            catch (System.Exception e) { Log("exception: " + e); Done("exception"); }
        }

        static float night; static WoodFireRig rig; static ForestStand stand;
        // every frame: the night held, and the stand model stepped beside the real wood (its cost is read off its own clock)
        static void Keep()
        {
            var o = O; if (o && o.Clock != null) o.Clock.Set(night);
            if (stand != null && rig) { standFrames++; stand.Step(Time.deltaTime, o.Snow.WindToward, rig.WindMs, rig.FallCmH); if (stand.TickMs > 0) { standMsSum += stand.TickMs; standTicks++; stand.TickMs = 0; } }
        }
        static double standMsSum; static int standTicks, standFrames;
        static IEnumerator Frames(int n) { int f = Time.frameCount + n; while (Time.frameCount < f) { Keep(); yield return null; } }
        static IEnumerator SceneSeconds(float s) { float till = rig.SceneS + s; Time.captureDeltaTime = 1f; while (rig.SceneS < till) { Keep(); yield return null; } Time.captureDeltaTime = 1f / 30f; }

        static IEnumerator Gate()
        {
            float give = Time.realtimeSinceStartup + 120f; while ((!O || !O.Ready || !R || !R.Ready) && Time.realtimeSinceStartup < give) yield return null;
            var o = O; rig = R; if (!o || !o.Ready || !rig || !rig.Ready) { Log("scene not ready"); yield break; }
            if (!grab) grab = rig.gameObject.AddComponent<Grabber>();
            var ds = o.DaySettings.clock; night = DayClock.DayS(ds) + DayClock.NightS(ds) * 0.5f;
            var gd = o.Valley.Ground; Log($"ground {gd.SizeX:0} x {gd.SizeZ:0} m; this PC, the editor, a 1280 x 720 game view");
            foreach (var w in new[] { WeatherKind.Calm, WeatherKind.Blizzard })
            {
                yield return Forest(w, 10, 10);
                yield return Forest(w, 25, 20);
                yield return Bonfire(w);
            }
            rig.Setup(); stand = null;
        }

        static IEnumerator ShortGate()
        {
            float give = Time.realtimeSinceStartup + 120f; while ((!O || !O.Ready || !R || !R.Ready) && Time.realtimeSinceStartup < give) yield return null;
            var o = O; rig = R; if (!o || !o.Ready || !rig || !rig.Ready) { Log("scene not ready"); yield break; }
            var ds = o.DaySettings.clock; night = DayClock.DayS(ds) + DayClock.NightS(ds) * 0.5f;
            Log("short A/B: calm, inside the stand; scene time 1/30 s a frame (a wood step each 3 frames); 60 frames cold, 30 burning, 2 min cap a leg");
            if (wakeOnly) { wakeOnly = false; wakeLegs = true; passOld = false; yield return ShortForest(10, 10); yield return ShortForest(25, 20); yield return ShortForest(10, 50, true); yield return MassDrop(25, 20); wakeLegs = false; rig.Setup(); rig.W.OldPass = false; yield break; }
            foreach (bool old in new[] { true, false })
            {
                passOld = old;
                yield return ShortForest(10, 10);
                yield return ShortForest(25, 20);
            }
            // PERF S2 (Lead 12-12): the same counts laid parallel with gaps (no trunk touches another), grid pass only: the forest's own
            // cost without the crossed piles that never go to sleep (the crossed legs above keep showing that fault)
            passOld = false;
            yield return ShortForest(5, 20, true);
            yield return ShortForest(10, 50, true);
            // the Lead 12-12: the forest legs above lay their trunks frozen at rest (world-gen's way); this one drops 500 at once
            yield return MassDrop(25, 20);
            passOld = false; rig.Setup(); rig.W.OldPass = false;
        }
        static bool passOld;

        // rows: trunks all along x, 8 m apart end to end (1 m gap) and 2 m apart side by side (1.6 m gap): none crosses or touches
        static IEnumerator ShortForest(int nx, int nz, bool rows = false) => Lay(nx, nz, rows, false, null);
        // the trunks laid: frozen where they rest (RestY stacks a crossed one on those laid before it), or dropped awake (drop)
        static IEnumerator Lay(int nx, int nz, bool rows, bool drop, List<WoodPiece> laid)
        {
            rig.Setup(); rig.W.OldPass = passOld; Weather(WeatherKind.Calm); stand = null; yield return Frames(5);
            var o = O; var gd = o.Valley.Ground; var mid = new Vector3(gd.Origin.x + gd.SizeX * 0.5f, 0f, gd.Origin.y + gd.SizeZ * 0.5f);
            float sx = rows ? 8f : 4f, sz = rows ? 2f : 4f;
            var x0 = mid - new Vector3((nx - 1) * sx * 0.5f, 0f, (nz - 1) * sz * 0.5f); var trunks = new List<WoodPiece>();
            for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++)
            {
                var at = x0 + new Vector3(i * sx, 0f, j * sz); if (!gd.Contains(at.x, at.z)) continue; at = Ground(at);
                var dir = rows ? Vector3.right : Quaternion.Euler(0f, 30f + 47f * (i + j * nx), 0f) * Vector3.forward;
                var p = rig.W.MakeOf("trunk", 40f, 7f, 0.1f, at - dir * 3.5f, at + dir * 3.5f); rig.W.Pieces.Add(p); rig.PlaceAt(p, at, dir, drop); trunks.Add(p);
            }
            var inside = Ground(mid + new Vector3(2f, 0f, 2f)); o.Move.Place(inside, 90f); o.Valley.Camera.Yaw = 90f; o.Valley.Camera.Pitch = 6f;
            if (laid != null) { laid.AddRange(trunks); yield break; }
            string tag = $"forest{nx * nz}{(rows ? "_rows" : "")}_{(passOld ? "old" : "grid")}";
            Log($"{tag}: {trunks.Count} trunks {(rows ? "parallel, none touching" : "crossing")}, laid frozen at rest, wood pass {(passOld ? "OLD (all pairs)" : "GRID")}");
            Time.captureDeltaTime = 1f / 30f; yield return Frames(8);
            yield return ShortMeasure(tag + "_inside_cold", 60);
            // never-sleeps step 0 (Coder 4, the Lead 12-12): 30 scene-s more, a line every 5 s: bodies awake, wakes by reason, the
            // ground cells written; then the cold reading again (grid pass only: the old pass legs keep their time)
            var ww = new WakeWatch(); ww.Attach(rig.Bodies, O.Valley.Ground);
            if (!passOld && rig.Bodies != null && (wakeLegs || !rows))
            {
                float t0 = rig.SceneS;
                for (int w5 = 1; w5 <= 6; w5++)
                {
                    float till = t0 + w5 * 5f; while (rig.SceneS < till) { Keep(); ww.NowMin = (rig.SceneS - t0) / 60f; yield return null; }
                    Log($"{tag} wake {w5 * 5,2} s: awake {ww.AwakeN()}/{rig.Bodies.List.Count}, physics step {rig.Bodies.Ms:0.0} ms | {ww.Window()} | last wake: {rig.Bodies.Rest.LastWakeWhy}");
                }
                yield return ShortMeasure(tag + "_inside_cold_after30s", 30);
            }
            foreach (var p in trunks) SetBurning(p);
            yield return Frames(6);
            yield return ShortMeasure(tag + "_inside_burning", 30);
            Log($"{tag} wake while burning: awake {ww.AwakeN()}/{(rig.Bodies != null ? rig.Bodies.List.Count : 0)} | {ww.Window()}"); ww.Detach();
            Time.captureDeltaTime = 0f;
        }

        // the same line as Measure, plus the wood step split: prep / heat / burn / groups (WoodFire.PartMs), and the rest of the scripts'
        // Update (the rig's Settle, ShowWood, ShowFires and the views; those live in WoodFireRig, not timed one by one here)
        static IEnumerator ShortMeasure(string name, int n)
        {
            if (recs.Count == 0)
            {
                recs.Add(ProfilerRecorder.StartNew(ProfilerCategory.Internal, recNames[0], 8));
                recs.Add(ProfilerRecorder.StartNew(ProfilerCategory.Internal, recNames[1], 8));
                recs.Add(ProfilerRecorder.StartNew(ProfilerCategory.Render, recNames[2], 8));
                recs.Add(ProfilerRecorder.StartNew(ProfilerCategory.Render, recNames[3], 8));
                for (int i = 4; i < recNames.Length; i++) recs.Add(ProfilerRecorder.StartNew(ProfilerCategory.Internal, recNames[i], 8));
            }
            var sums = new double[recs.Count]; var got = new int[recs.Count]; var dts = new List<double>(); var parts = new double[4];
            double last = Time.realtimeSinceStartupAsDouble, stopAt = last + 120.0, cost0 = rig.CostMs; int steps0 = rig.CostSteps, partN = 0;
            for (int k = 0; k < n && (k < 4 || Time.realtimeSinceStartupAsDouble < stopAt); k++)
            {
                int before = rig.CostSteps; Keep(); yield return null; double now = Time.realtimeSinceStartupAsDouble; dts.Add((now - last) * 1000.0); last = now;
                if (rig.CostSteps > before) { for (int i = 0; i < 4; i++) parts[i] += rig.W.PartMs[i]; partN++; }
                for (int i = 0; i < recs.Count; i++) if (recs[i].Valid && recs[i].Count > 0) { sums[i] += recs[i].LastValue; got[i]++; }
            }
            dts.Sort(); double avg = 0; foreach (var dd in dts) avg += dd; avg /= dts.Count;
            int steps = rig.CostSteps - steps0; double stepAvg = steps > 0 ? (rig.CostMs - cost0) / steps : 0;
            string R(int i, double scale, string fmt) => got[i] > 0 ? (sums[i] / got[i] * scale).ToString(fmt) : "n/a";
            double upd = got[6] > 0 ? sums[6] / got[6] * 1e-6 : 0, woodPerFrame = (rig.CostMs - cost0) / Mathf.Max(1, dts.Count);
            string P(int i) => partN > 0 ? (parts[i] / partN).ToString("0.00") : "n/a";
            int fires = 0; float kw = 0f; foreach (var g in rig.W.Groups) if (!g.Held && g.Kw > 0f) { fires++; kw += g.Kw; }
            Log($"time {name} ({dts.Count} frames, {steps} wood steps): frame {avg:0.00} ms (p50 {dts[dts.Count / 2]:0.00}, p95 {dts[(int)(dts.Count * 0.95)]:0.00}) | main {R(0, 1e-6, "0.00")} render thread {R(1, 1e-6, "0.00")} ms | draw calls {R(2, 1, "0")}" +
                $" | wood step {stepAvg:0.00} ms a step = prep {P(0)} + heat {P(1)} + burn {P(2)} + groups {P(3)} | scripts Update {upd:0.00} ms a frame, of it the wood {woodPerFrame:0.00}, the rest (Settle, ShowWood, views) {Mathf.Max(0f, (float)(upd - woodPerFrame)):0.00}" +
                $" | fires {fires} ({kw:0} kW), pieces {rig.W.Pieces.Count}, awake {(rig.Bodies != null ? rig.Bodies.AwakeN : 0)}");
        }

        // MASS DROP (the Lead 12-12): nx*nz crossed trunks dropped awake at once: the settle spike (frame ms p50/p95 until none is
        // awake, the seconds of scene time that took, awake every second); capped at 30 scene-s
        static IEnumerator MassDrop(int nx, int nz)
        {
            passOld = false; var trunks = new List<WoodPiece>(); yield return Lay(nx, nz, false, true, trunks);
            string tag = $"massdrop{nx * nz}"; Log($"{tag}: {trunks.Count} trunks crossing, dropped awake at once (PlaceAt settle), grid pass");
            Time.captureDeltaTime = 1f / 30f; yield return null;
            var dts = new List<double>(); double last = Time.realtimeSinceStartupAsDouble; float t0 = rig.SceneS, nextSec = 1f; string perSec = "";
            while (rig.SceneS - t0 < 30f)
            {
                Keep(); yield return null; double now = Time.realtimeSinceStartupAsDouble; dts.Add((now - last) * 1000.0); last = now;
                int aw = rig.Bodies != null ? rig.Bodies.AwakeN : 0;
                if (rig.SceneS - t0 >= nextSec) { perSec += $" {nextSec:0}s:{aw}"; nextSec += 1f; }
                if (aw == 0 && rig.SceneS - t0 > 0.5f) break;
            }
            float took = rig.SceneS - t0; int left = rig.Bodies != null ? rig.Bodies.AwakeN : 0;
            var sorted = new List<double>(dts); sorted.Sort(); double avg = 0; foreach (var d in dts) avg += d; avg /= Mathf.Max(1, dts.Count);
            Log($"time {tag}_settle ({dts.Count} frames): frame {avg:0.00} ms (p50 {sorted[sorted.Count / 2]:0.00}, p95 {sorted[(int)(sorted.Count * 0.95)]:0.00}, worst {sorted[sorted.Count - 1]:0.00})" +
                $" | {(left == 0 ? $"0 awake after {took:0.0} scene-s" : $"still {left} awake after {took:0.0} scene-s (cap)")} | awake each second:{perSec}");
            yield return ShortMeasure(tag + "_after_settle", 30);
        }

        static void Weather(WeatherKind w) { var o = O; o.Snow.SetWeatherNow(w); o.Snow.Weather.WindAdd = 0f; }
        static Vector3 Ground(Vector3 at) { at.y = O.Valley.Ground.SurfaceHeight(at.x, at.z); return at; }
        static void SetBurning(WoodPiece p) { for (int k = 0; k < p.S.Length; k++) { var s = p.S[k]; s.S = SegState.Burning; s.Heat = 1f; s.Charred = true; p.S[k] = s; } }

        static IEnumerator Forest(WeatherKind w, int nx, int nz)
        {
            rig.Setup(); Weather(w); stand = null; yield return Frames(5);
            var o = O; var gd = o.Valley.Ground; var mid = new Vector3(gd.Origin.x + gd.SizeX * 0.5f, 0f, gd.Origin.y + gd.SizeZ * 0.5f);
            var x0 = mid - new Vector3((nx - 1) * 2f, 0f, (nz - 1) * 2f); var trunks = new List<WoodPiece>(); var f = new ForestStand(rig.W.Set, null, 5);
            for (int j = 0; j < nz; j++) for (int i = 0; i < nx; i++)
            {
                var at = x0 + new Vector3(i * 4f, 0f, j * 4f); if (!gd.Contains(at.x, at.z)) continue; at = Ground(at);
                var dir = Quaternion.Euler(0f, 30f + 47f * (i + j * nx), 0f) * Vector3.forward;
                var p = rig.W.MakeOf("trunk", 40f, 7f, 0.1f, at - dir * 3.5f, at + dir * 3.5f); rig.W.Pieces.Add(p); rig.PlaceAt(p, at, dir); trunks.Add(p);
                f.Add(at, 0.4f, 7f);
            }
            string tag = $"forest{nx * nz}_{w.ToString().ToLower()}";
            Log($"{tag}: {trunks.Count} trunks of 40 cm x 7 m ({trunks[0].S.Length} segments each) on a 4 m grid, {o.Snow.Weather.WindMs:0} m/s");
            // the views: inside (between rows, looking along +x), and 8 m outside the -x edge looking in
            var inside = Ground(mid + new Vector3(2f, 0f, 2f)); var edge = Ground(new Vector3(x0.x - 8f, 0f, mid.z + 2f));
            yield return View(tag + "_inside_cold", inside, 90f, 6f);
            yield return View(tag + "_edge_cold", edge, 90f, 4f);
            foreach (var p in trunks) SetBurning(p);
            stand = f; for (int i = 0; i < f.Trees.Count; i++) f.Light(i);
            yield return SceneSeconds(20f);
            yield return View(tag + "_inside_burning", inside, 90f, 6f);
            yield return View(tag + "_edge_burning", edge, 90f, 4f);
            stand = null;
        }

        static IEnumerator Bonfire(WeatherKind w)
        {
            rig.Setup(); Weather(w); stand = null; yield return Frames(5);
            var at = Ground(rig.CampAt + (rig.CampAt - rig.StoreAt).normalized * 4f); var pile = new List<WoodPiece>(); var rng = new System.Random(7);
            var mix = new[] { ("log", 20), ("branch", 15), ("stick", 10), ("round", 5) };
            foreach (var (kind, n) in mix) for (int k = 0; k < n; k++)
            {
                float len = 0.5f; foreach (var x in WoodFire.Kinds) if (x.kind == kind) len = x.len;
                var off = new Vector3((float)rng.NextDouble() - 0.5f, 0f, (float)rng.NextDouble() - 0.5f) * 0.9f; var dir = Quaternion.Euler(0f, (float)rng.NextDouble() * 360f, 0f) * Vector3.forward;
                var p = rig.W.Make(kind, 0.1f, at - dir * len * 0.5f, at + dir * len * 0.5f); rig.W.Pieces.Add(p); rig.PlaceAt(p, at + off, dir); pile.Add(p);
            }
            string tag = $"bonfire50_{w.ToString().ToLower()}";
            Log($"{tag}: {pile.Count} pieces (20 logs, 15 branches, 10 sticks, 5 rounds) in one pile, {O.Snow.Weather.WindMs:0} m/s");
            var from = Ground(at - (rig.CampAt - rig.StoreAt).normalized * 3f); var d = at - from; float yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            yield return View(tag + "_cold", from, yaw, 30f);
            foreach (var p in pile) SetBurning(p);
            yield return SceneSeconds(20f);
            yield return View(tag + "_burning", from, yaw, 30f);
        }

        static IEnumerator View(string name, Vector3 from, float yaw, float pitch)
        {
            var o = O; var v = o.Valley; o.Move.Place(from, yaw); v.Camera.Yaw = yaw; v.Camera.Pitch = pitch;
            yield return Frames(8); yield return Measure(name); yield return Shot(name);
        }

        static readonly List<ProfilerRecorder> recs = new List<ProfilerRecorder>();
        static readonly string[] recNames = { "CPU Main Thread Frame Time", "CPU Render Thread Frame Time", "Draw Calls Count", "SetPass Calls Count", "PreLateUpdate.ParticleSystemBeginUpdateAll", "PostLateUpdate.ParticleSystemEndUpdateAll", "Update.ScriptRunBehaviourUpdate", "PostLateUpdate.FinishFrameRendering" };
        static IEnumerator Measure(string name)
        {
            if (recs.Count == 0)
            {
                recs.Add(ProfilerRecorder.StartNew(ProfilerCategory.Internal, recNames[0], 8));
                recs.Add(ProfilerRecorder.StartNew(ProfilerCategory.Internal, recNames[1], 8));
                recs.Add(ProfilerRecorder.StartNew(ProfilerCategory.Render, recNames[2], 8));
                recs.Add(ProfilerRecorder.StartNew(ProfilerCategory.Render, recNames[3], 8));
                for (int i = 4; i < recNames.Length; i++) recs.Add(ProfilerRecorder.StartNew(ProfilerCategory.Internal, recNames[i], 8));
            }
            Time.captureDeltaTime = 0f; yield return Frames(10);
            standMsSum = 0; standTicks = standFrames = 0; double wood = 0; int woodN = 0;
            const int N = 120; var sums = new double[recs.Count]; var got = new int[recs.Count]; var dts = new List<double>(); double last = Time.realtimeSinceStartupAsDouble;
            // up to 120 frames, but no more than 30 s of wall time once 8 frames are in (100 burning trunks run ~1.4 s a frame)
            double stopAt = last + 30.0;
            for (int k = 0; k < N && (k < 8 || Time.realtimeSinceStartupAsDouble < stopAt); k++)
            {
                Keep(); yield return null; double now = Time.realtimeSinceStartupAsDouble; dts.Add((now - last) * 1000.0); last = now;
                wood += rig.StepMs; woodN++;
                for (int i = 0; i < recs.Count; i++) if (recs[i].Valid && recs[i].Count > 0) { sums[i] += recs[i].LastValue; got[i]++; }
            }
            dts.Sort(); double avg = 0; foreach (var dd in dts) avg += dd; avg /= dts.Count;
            string R(int i, double scale, string fmt) => got[i] > 0 ? (sums[i] / got[i] * scale).ToString(fmt) : "n/a";
            int lights = 0; foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.isActiveAndEnabled && l.enabled && l.type != LightType.Directional) lights++;
            int systems = 0, particles = 0; foreach (var ps in Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None)) if (ps.isPlaying || ps.particleCount > 0) { systems++; particles += ps.particleCount; }
            int fires = 0; float kw = 0f; foreach (var g in rig.W.Groups) if (!g.Held && g.Kw > 0f) { fires++; kw += g.Kw; }
            Log($"time {name} ({dts.Count} frames): frame {avg:0.00} ms (p50 {dts[dts.Count / 2]:0.00}, p95 {dts[(int)(dts.Count * 0.95)]:0.00}) | main {R(0, 1e-6, "0.00")} render thread {R(1, 1e-6, "0.00")} ms | draw calls {R(2, 1, "0")} setpass {R(3, 1, "0")}" +
                $" | particles begin+end {R(4, 1e-6, "0.00")}+{R(5, 1e-6, "0.00")} ms, scripts Update {R(6, 1e-6, "0.00")} ms, finish rendering {R(7, 1e-6, "0.00")} ms" +
                $" | wood step {wood / Mathf.Max(1, woodN):0.000} ms a frame (step worst {rig.CostWorstMs:0.00}), stand tick {(standTicks > 0 ? standMsSum / standTicks : 0):0.000} ms x {standTicks} ticks in {standFrames} frames" +
                $" | fires {fires} ({kw:0} kW), lights {lights}, particle systems {systems} ({particles} particles), pieces {rig.W.Pieces.Count}");
            Time.captureDeltaTime = 1f / 30f;
        }

        static IEnumerator Shot(string name) { still = name; while (still != null) { Keep(); yield return null; } }
        static void EndOfFrame()
        {
            if (!running || still == null || !Application.isPlaying) return;
            var shot = ScreenCapture.CaptureScreenshotAsTexture(); if (!shot) return;
            System.IO.File.WriteAllBytes(Dir + still + ".png", shot.EncodeToPNG()); Object.DestroyImmediate(shot); still = null;
        }
        public sealed class Grabber : MonoBehaviour
        {
            void OnEnable() => StartCoroutine(Loop());
            IEnumerator Loop() { var w = new WaitForEndOfFrame(); while (true) { yield return w; EndOfFrame(); } }
        }
    }
}
