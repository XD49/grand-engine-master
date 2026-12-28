using System.Collections;
using System.Collections.Generic;
using GE.Survival.One;
using GE.Survival.Snow;
using GE.Survival.Weather;
using GE.Survival.WeatherLook;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // WX-SIM 2 stills (Lead 12-13): Survival_Night1 (the floor snow falling in both looks) from the player's start, the sim's two start-zone looks (quiet white = cloud 0,
    // full cloud = cloud 1, both from Climate_Start.asset), day (noon) and night (mid-night), toward the forest (41-52 m) and the
    // lighthouse (70 m). The calm preset is swapped for the look while it runs and put back after. Logs how much the linear fog
    // lets through at 41, 52 and 70 m, and a 2x2 sheet per view (quiet white day | full cloud day / quiet white night | full cloud night).
    public static class Night1DayProof
    {
        static readonly string Dir = System.Environment.GetEnvironmentVariable("PROBE_OUT") ?? "../reports/playtest/2026-12-13_night1day/";
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static double t0; static int errors, fails; static string ended;
        static readonly List<string> results = new List<string>(); static string still; static Grabber grab;
        static OneRig O => Object.FindAnyObjectByType<OneRig>();

        [MenuItem("Survival/N1 day proof (WX-DAY)")]
        public static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("N1DAY: stop Play first"); return; }
            running = true; errors = 0; fails = 0; ended = null; results.Clear(); still = null;
            System.IO.Directory.CreateDirectory(Dir); foreach (var f in System.IO.Directory.GetFiles(Dir, "*.png")) System.IO.File.Delete(f);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(NightSceneTools.ScenePath);
            jobs.Clear(); jobs.Push(Gate()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; GateRun.Begin(); EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        public static void RunAndQuit() { Run(); EditorApplication.update += QuitWhenDone; }
        static bool Passed => errors == 0 && fails == 0 && ended == "done";
        static void QuitWhenDone() { if (running || EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode) return; EditorApplication.update -= QuitWhenDone; EditorApplication.Exit(Passed ? 0 : 1); }
        static void OnLog(string msg, string stack, LogType type) { if (type == LogType.Error || type == LogType.Exception) { errors++; if (errors < 4) results.Add("error: " + msg); } }
        static void Log(string s) { if (s.StartsWith("STUCK") || s.Contains("FAIL")) fails++; results.Add(s); Debug.Log("N1DAY " + s); }
        static void Done(string why)
        {
            running = false; ended = why; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog; Time.captureDeltaTime = 0f; GateRun.End();
            string verdict = $"N1DAY done ({why}), errors {errors}, fails {fails}: {(Passed ? "PASS" : "FAIL")}";
            results.Insert(0, verdict);
            try { System.IO.File.WriteAllText(Dir + "results.txt", string.Join("\n", results)); } catch { }
            Debug.Log(verdict + "\n" + string.Join("\n", results));
            EditorApplication.isPlaying = false;
        }
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 900) { Done("timeout"); return; }
            if (!EditorApplication.isPlaying) return;
            try { while (jobs.Count > 0) { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) { jobs.Push(inner); continue; } break; } jobs.Pop(); } if (jobs.Count == 0) Done("done"); }
            catch (System.Exception e) { Debug.LogException(e); Done("exception"); }
        }
        static IEnumerator Frames(int n) { int f = Time.frameCount + n; while (Time.frameCount < f) yield return null; }
        static IEnumerator Shot(string name) { yield return Frames(4); still = name; while (still != null) yield return null; Log($"still {name}"); }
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
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        static float Through(Vector2 fog, float d) => Mathf.Clamp01((fog.y - d) / Mathf.Max(0.01f, fog.y - fog.x)); // linear fog: 1 clear .. 0 gone

        static string Rgb(Color c) => $"({c.r:0.00}, {c.g:0.00}, {c.b:0.00})";
        static string Now(OneRig o, string tag)
        {
            var cam = o.Valley.Camera.Cam; var dl = o.GetComponent<DayLook>(); var wx = Shader.GetGlobalVector("_GE_Wx");
            return $"{tag}: fog {RenderSettings.fogStartDistance:0.0}-{RenderSettings.fogEndDistance:0} m, air {Rgb(RenderSettings.fogColor)}, ambient {Rgb(RenderSettings.ambientLight)}, ground-to-air {wx.w:0.00}, far clip {cam.farClipPlane:0} m, daylight {o.Clock.Light:0.00}, day look {(dl ? $"day {dl.Day:0.00} sight {dl.SightM:0} m blizzard {dl.Blizzard:0.00}" : "MISSING")}, weather {o.Snow.Weather.Kind} flakes {o.Snow.Weather.Flakes:0}/s, {Flake(o)}";
        }
        // the night flake system (size, speed, rate, colour) as it runs now: by day only the colour may differ
        static string Flake(OneRig o)
        {
            foreach (var ps in o.Snow.GetComponentsInChildren<ParticleSystem>(true)) if (ps.name == "Falling snow")
            { var m = ps.main; var e = ps.emission; return $"flake system: colour {m.startColor.color}, size {m.startSize.constantMin:0.000}-{m.startSize.constantMax:0.000}, speed {m.startSpeed.constantMin:0.00}-{m.startSpeed.constantMax:0.00}, rate {e.rateOverTime.constant:0}/s, alive {ps.particleCount}"; }
            return "flake system: none";
        }
        static IEnumerator Gate()
        {
            float give = Time.realtimeSinceStartup + 180f; NightScene ns = null;
            while (Time.realtimeSinceStartup < give && (!O || !O.Ready || (ns = Object.FindAnyObjectByType<NightScene>()) == null || ns.LighthouseAt == Vector3.zero)) yield return null;
            var o = O; if (ns == null || ns.LighthouseAt == Vector3.zero) { Log("STUCK Night1 not laid"); yield break; }
            if (!grab) grab = o.gameObject.AddComponent<Grabber>();
            var cb = Object.FindAnyObjectByType<ColdBody>(); if (cb) { cb.Hold = true; cb.Warmth = 100f; }
            Time.captureDeltaTime = 1f / 30f; yield return Frames(30);
            var dl = o.GetComponent<DayLook>(); if (!dl) { Log("FAIL no DayLook on the rig (Resources/DayLook.asset missing?)"); yield break; }
            var set = dl.Settings; float calm0 = set.calmSightM, ease0 = set.easeS; set.easeS = 0f;
            var ds = o.DaySettings.clock; var snow = o.Snow; var v = o.Valley; var at = v.Player.transform.position; float yaw0 = v.Camera.Yaw, pitch0 = v.Camera.Pitch;
            float Yaw(Vector3 from, Vector3 to) { var d = Flat(to - from); return Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; }
            IEnumerator View(string name, Vector3 from, float yaw, float pitch) { o.Move.Place(from, yaw); v.Camera.Yaw = yaw; v.Camera.Pitch = pitch; yield return Frames(45); yield return Shot(name); }
            float noon = DayClock.DayS(ds) * 0.5f, midnight = DayClock.DayS(ds) + DayClock.NightS(ds) * 0.5f;
            var views = new (string name, float yaw, float pitch)[] { ("1_start", yaw0, pitch0), ("2_toward_forest", Yaw(at, ns.Camp + ns.Upwind * 46f), 6f), ("3_toward_lighthouse", Yaw(at, ns.LighthouseAt), 6f) };
            var sets = new (string name, float t, WeatherKind k, float calmSight)[] { ("day_calm", noon, WeatherKind.Calm, calm0), ("day_far", noon, WeatherKind.Calm, 300f), ("day_snowfall", noon, WeatherKind.Snowfall, calm0), ("day_blizzard", noon, WeatherKind.Blizzard, calm0), ("night_calm", midnight, WeatherKind.Calm, calm0), ("night_snowfall", midnight, WeatherKind.Snowfall, calm0) };
            foreach (var st in sets)
            {
                set.calmSightM = st.calmSight; o.Clock.Set(st.t); o.Clock.Paused = true; snow.SetWeatherNow(st.k); yield return Frames(60);
                Log(Now(o, st.name));
                foreach (var vw in views) yield return View($"{vw.name}_{st.name}", at, vw.yaw, vw.pitch);
            }
            set.calmSightM = calm0;
            // the relief row (the Lead 12-13), white day calm: the player's own track from 3 m and 15 m, deadfall at a snag from 5 m, the fire pit
            o.Clock.Set(noon); snow.SetWeatherNow(WeatherKind.Calm); yield return Frames(30);
            var dir = Flat(at - ns.Camp).sqrMagnitude > 1f ? Flat(at - ns.Camp).normalized : Vector3.forward; float dyaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
            o.Move.Place(at, dyaw); yield return Frames(10);
            v.Input.enabled = false; var w = v.Player; float until = Time.time + 25f;
            while (Time.time < until && Vector3.Distance(Flat(w.transform.position), Flat(at)) < 14f) { w.Yaw = dyaw; w.Move = new Vector2(0f, 1f); yield return null; }
            w.Move = Vector2.zero; var end = w.transform.position; v.Input.enabled = true;
            Log($"relief: walked {Vector3.Distance(Flat(end), Flat(at)):0.0} m from {at} toward {dyaw:0} deg");
            float g0 = set.groundToAir;
            foreach (var gk in new[] { g0, 0f })
            {
            set.groundToAir = gk; string sfx = gk > 0f ? "" : "_ground_off"; yield return Frames(5);
            yield return View("4_track_from_3m" + sfx, end + dir * 3f, dyaw + 180f, 22f);
            yield return View("4_track_from_15m" + sfx, end + dir * 15f, dyaw + 180f, 10f);
            Vector3 snag = Vector3.zero; float sd = 1e9f;
            if (ns.Fall != null) foreach (var t in ns.Fall.Trees) if (t.Lying.Count > 0) { float d = Vector3.Distance(Flat(t.At), Flat(at)); if (d < sd) { sd = d; snag = t.At; } }
            if (sd > 1e8f) foreach (var t in ns.Snags) { float d = Vector3.Distance(Flat(t.At), Flat(at)); if (d < sd) { sd = d; snag = t.At; } }
            if (sd < 1e8f) { var from = snag + Flat(at - snag).normalized * 5f; yield return View("4_deadfall_snag_5m" + sfx, from, Yaw(from, snag), 12f); Log($"relief: snag at {snag} ({sd:0} m from the start)"); }
            else Log("FAIL relief: no snag or deadfall found");
            var pitFrom = ns.Camp + Flat(at - ns.Camp).normalized * 1.6f; yield return View("4_fire_pit" + sfx, pitFrom, Yaw(pitFrom, ns.Camp), 45f);
            }
            set.groundToAir = g0;
            Log(Now(o, "relief"));
            set.easeS = ease0;
        }
    }
}
