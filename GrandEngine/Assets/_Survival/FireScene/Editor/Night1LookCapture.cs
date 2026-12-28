using System.Collections;
using System.Collections.Generic;
using GE.Survival.One;
using GE.Survival.Snow;
using GE.Survival.Weather;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // WX-SIM 2 stills (Lead 12-13): Survival_Night1 (the floor snow falling in both looks) from the player's start, the sim's two start-zone looks (quiet white = cloud 0,
    // full cloud = cloud 1, both from Climate_Start.asset), day (noon) and night (mid-night), toward the forest (41-52 m) and the
    // lighthouse (70 m). The calm preset is swapped for the look while it runs and put back after. Logs how much the linear fog
    // lets through at 41, 52 and 70 m, and a 2x2 sheet per view (quiet white day | full cloud day / quiet white night | full cloud night).
    public static class Night1LookCapture
    {
        static readonly string Dir = System.Environment.GetEnvironmentVariable("PROBE_OUT") ?? "../reports/playtest/2026-12-13_night1look/";
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static double t0; static int errors, fails; static string ended;
        static readonly List<string> results = new List<string>(); static string still; static Grabber grab;
        static OneRig O => Object.FindAnyObjectByType<OneRig>();

        [MenuItem("Survival/N1 look capture (as it is)")]
        public static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("N1LOOK: stop Play first"); return; }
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
        static void Log(string s) { if (s.StartsWith("STUCK") || s.Contains("FAIL")) fails++; results.Add(s); Debug.Log("N1LOOK " + s); }
        static void Done(string why)
        {
            running = false; ended = why; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog; Time.captureDeltaTime = 0f; GateRun.End();
            string verdict = $"N1LOOK done ({why}), errors {errors}, fails {fails}: {(Passed ? "PASS" : "FAIL")}";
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
        static IEnumerator Gate()
        {
            float give = Time.realtimeSinceStartup + 180f; NightScene ns = null;
            while (Time.realtimeSinceStartup < give && (!O || !O.Ready || (ns = Object.FindAnyObjectByType<NightScene>()) == null || ns.LighthouseAt == Vector3.zero)) yield return null;
            var o = O; if (ns == null || ns.LighthouseAt == Vector3.zero) { Log("STUCK Night1 not laid"); yield break; }
            if (!grab) grab = o.gameObject.AddComponent<Grabber>();
            var cb = Object.FindAnyObjectByType<ColdBody>(); if (cb) { cb.Hold = true; cb.Warmth = 100f; }
            Time.captureDeltaTime = 1f / 30f; yield return Frames(30);
            var ds = o.DaySettings.clock; var snow = o.Snow; var at = o.Valley.Player.transform.position; float yaw0 = o.Valley.Camera.Yaw, pitch0 = o.Valley.Camera.Pitch;
            float Yaw(Vector3 to) { var d = Flat(to - at); return Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; }
            var views = new (string name, float yaw, float pitch)[] { ("1_start", yaw0, pitch0), ("2_toward_forest", Yaw(ns.Camp + ns.Upwind * 46f), 6f), ("3_toward_lighthouse", Yaw(ns.LighthouseAt), 6f) };
            var sets = new (string name, float t, WeatherKind k)[] { ("day_calm", DayClock.DayS(ds) * 0.5f, WeatherKind.Calm), ("day_snowfall", DayClock.DayS(ds) * 0.5f, WeatherKind.Snowfall), ("day_blizzard", DayClock.DayS(ds) * 0.5f, WeatherKind.Blizzard), ("night_calm", DayClock.DayS(ds) + DayClock.NightS(ds) * 0.5f, WeatherKind.Calm) };
            foreach (var st in sets)
            {
                o.Clock.Set(st.t); o.Clock.Paused = true; snow.SetWeatherNow(st.k); yield return Frames(60);
                var cam = o.Valley.Camera.Cam; var sun = Object.FindAnyObjectByType<Light>();
                Log($"{st.name}: fog {RenderSettings.fogStartDistance:0}-{RenderSettings.fogEndDistance:0} m, fog colour {Rgb(RenderSettings.fogColor)}, ambient {Rgb(RenderSettings.ambientLight)}, background {(cam ? Rgb(cam.backgroundColor) : "-")}, clear flags {(cam ? cam.clearFlags.ToString() : "-")}, far clip {(cam ? cam.farClipPlane : 0f):0} m, snowfall {snow.Weather.FallCmPerHour:0.0} cm/h, flakes {snow.Weather.Flakes:0}/s, clear sky {snow.Weather.ClearSky:0.00}, daylight {o.Clock.Light:0.00}");
                foreach (var v in views) { o.Move.Place(at, v.yaw); var c = o.Valley.Camera; c.Yaw = v.yaw; c.Pitch = v.pitch; yield return Frames(45); yield return Shot($"{v.name}_{st.name}"); }
            }
            Log($"player at {at}; forest middle {Vector3.Distance(Flat(at), Flat(ns.Camp + ns.Upwind * 46f)):0} m; lighthouse {Vector3.Distance(Flat(at), Flat(ns.LighthouseAt)):0} m");
        }
    }
}
