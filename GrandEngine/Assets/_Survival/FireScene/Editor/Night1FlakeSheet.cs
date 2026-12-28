using System.Collections;
using System.Collections.Generic;
using GE.Survival.One;
using GE.Survival.Snow;
using GE.Survival.Weather;
using GE.Survival.WeatherLook;
using System.Reflection;
using UnityEditor;
using UnityEditor.Media;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // The "before" flake sheet (the Lead 12-13, the director: "a sheet on the snow flakes and wind streaks"): Survival_Night1, view 1
    // (the player's start, toward the trees), night | day, as the code is today (no tuning): (1) the falling flakes (SnowRig) at the
    // floor amount (the snowfall preset), (2) at the preset maximum (the blizzard preset), (3) the wind streaks alone (LookTest, L),
    // (4) both together. A still (one frame at 30 fps, no motion blur) and a 5 s clip per cell. Scratch tool.
    public static class Night1FlakeSheet
    {
        static readonly string Dir = System.Environment.GetEnvironmentVariable("PROBE_OUT") ?? "../reports/playtest/2026-12-13_flakesheet/";
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static double t0; static int errors, fails; static string ended;
        static readonly List<string> results = new List<string>(); static string still; static MediaEncoder enc; static Texture2D rgba; static int clipFrames; static Grabber grab;
        static OneRig O => Object.FindAnyObjectByType<OneRig>();

        [MenuItem("Survival/N1 flake sheet (before)")]
        public static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("FLAKES: stop Play first"); return; }
            running = true; errors = 0; fails = 0; ended = null; results.Clear(); still = null;
            System.IO.Directory.CreateDirectory(Dir); foreach (var f in System.IO.Directory.GetFiles(Dir)) if (f.EndsWith(".png") || f.EndsWith(".mp4")) System.IO.File.Delete(f);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(NightSceneTools.ScenePath);
            jobs.Clear(); jobs.Push(Gate()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; GateRun.Begin(); EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        public static void RunAndQuit() { Run(); EditorApplication.update += QuitWhenDone; }
        static bool Passed => errors == 0 && fails == 0 && ended == "done";
        static void QuitWhenDone() { if (running || EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode) return; EditorApplication.update -= QuitWhenDone; EditorApplication.Exit(Passed ? 0 : 1); }
        static void OnLog(string msg, string stack, LogType type) { if (type == LogType.Error || type == LogType.Exception) { errors++; if (errors < 4) results.Add("error: " + msg); } }
        static void Log(string s) { if (s.StartsWith("STUCK") || s.Contains("FAIL")) fails++; results.Add(s); Debug.Log("FLAKES " + s); }
        static void Done(string why)
        {
            running = false; ended = why; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog; Time.captureDeltaTime = 0f; GateRun.End();
            if (enc != null) { enc.Dispose(); enc = null; }
            string verdict = $"FLAKES done ({why}), errors {errors}, fails {fails}: {(Passed ? "PASS" : "FAIL")}";
            results.Insert(0, verdict);
            try { System.IO.File.WriteAllText(Dir + "results.txt", string.Join("\n", results)); } catch { }
            Debug.Log(verdict + "\n" + string.Join("\n", results));
            EditorApplication.isPlaying = false;
        }
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 2400) { Done("timeout"); return; }
            if (!EditorApplication.isPlaying) return;
            try { while (jobs.Count > 0) { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) { jobs.Push(inner); continue; } break; } jobs.Pop(); } if (jobs.Count == 0) Done("done"); }
            catch (System.Exception e) { Debug.LogException(e); Done("exception"); }
        }
        static IEnumerator Frames(int n) { int f = Time.frameCount + n; while (Time.frameCount < f) yield return null; }
        static IEnumerator Shot(string name) { yield return Frames(4); still = name; while (still != null) yield return null; }
        static IEnumerator Clip(string name, int frames)
        {
            clipFrames = frames; still = "clip:" + name; while (still != null) yield return null;
            Log($"clip {name}.mp4 ({frames} frames, 30 fps)");
        }
        static void EndOfFrame()
        {
            if (!running || still == null || !Application.isPlaying) return;
            var shot = ScreenCapture.CaptureScreenshotAsTexture(); if (!shot) return;
            if (!still.StartsWith("clip:")) { System.IO.File.WriteAllBytes(Dir + still + ".png", shot.EncodeToPNG()); Object.DestroyImmediate(shot); still = null; return; }
            int w = shot.width & ~1, h = shot.height & ~1;
            if (enc == null)
            {
                var a = new VideoTrackAttributes { frameRate = new MediaRational(30), width = (uint)w, height = (uint)h, includeAlpha = false, bitRateMode = VideoBitrateMode.High };
                enc = new MediaEncoder(Dir + still.Substring(5) + ".mp4", a);
                if (rgba) Object.DestroyImmediate(rgba); rgba = new Texture2D(w, h, TextureFormat.RGBA32, false);
            }
            if (rgba.width != w || rgba.height != h) rgba.Reinitialize(w, h);
            rgba.SetPixels(shot.GetPixels(0, 0, w, h)); rgba.Apply(false); enc.AddFrame(rgba); Object.DestroyImmediate(shot);
            if (--clipFrames <= 0) { enc.Dispose(); enc = null; still = null; }
        }
        public sealed class Grabber : MonoBehaviour
        {
            void OnEnable() => StartCoroutine(Loop());
            IEnumerator Loop() { var w = new WaitForEndOfFrame(); while (true) { yield return w; EndOfFrame(); } }
        }
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        static float Median(List<float> a) { a.Sort(); return a.Count == 0 ? 0f : a[a.Count / 2]; }
        static IEnumerator Ms(List<float> into, int n) { into.Clear(); yield return Frames(20); for (int i = 0; i < n; i++) { into.Add(Time.unscaledDeltaTime * 1000f); yield return null; } }

        static string Sys(ParticleSystem ps, string tag)
        {
            if (!ps) return tag + ": none";
            var m = ps.main; var e = ps.emission; var v = ps.velocityOverLifetime; var r = ps.GetComponent<ParticleSystemRenderer>();
            float vx = (v.x.constantMin + v.x.constantMax) * 0.5f, vz = (v.z.constantMin + v.z.constantMax) * 0.5f, vy = (v.y.constantMin + v.y.constantMax) * 0.5f;
            return $"{tag}: {(r && r.enabled ? e.rateOverTime.constant : 0f):0}/s, size {m.startSize.constantMin:0.000}-{m.startSize.constantMax:0.000} m, speed {new Vector3(vx, vy, vz).magnitude:0.0} m/s (sideways {new Vector2(vx, vz).magnitude:0.0}, down {-vy:0.0}), alive {ps.particleCount}, shown {(r && r.enabled ? "yes" : "no")}";
        }
        static IEnumerator Gate()
        {
            float give = Time.realtimeSinceStartup + 180f; NightScene ns = null;
            while (Time.realtimeSinceStartup < give && (!O || !O.Ready || (ns = Object.FindAnyObjectByType<NightScene>()) == null || ns.LighthouseAt == Vector3.zero)) yield return null;
            var o = O; if (ns == null || ns.LighthouseAt == Vector3.zero) { Log("STUCK Night1 not laid"); yield break; }
            if (!grab) grab = o.gameObject.AddComponent<Grabber>();
            var cb = Object.FindAnyObjectByType<ColdBody>(); if (cb) { cb.Hold = true; cb.Warmth = 100f; }
            Time.captureDeltaTime = 1f / 30f; yield return Frames(30);
            var lt = Object.FindAnyObjectByType<LookTest>(); if (!lt) { Log("FAIL no LookTest in Night1"); yield break; }
            var volF = typeof(LookTest).GetField("volume", BindingFlags.NonPublic | BindingFlags.Instance);
            var ds = o.DaySettings.clock; var snow = o.Snow; var v = o.Valley; var at = v.Player.transform.position; float yaw = v.Camera.Yaw, pitch = v.Camera.Pitch;
            float noon = DayClock.DayS(ds) * 0.5f, midnight = DayClock.DayS(ds) + DayClock.NightS(ds) * 0.5f;
            ParticleSystem B = null; foreach (var ps in snow.GetComponentsInChildren<ParticleSystem>(true)) if (ps.name == "Falling snow") B = ps;
            var rows = new (string name, WeatherKind k, bool flakes, bool streaks)[] {
                ("1_flakes_floor", WeatherKind.Snowfall, true, false), ("2_flakes_max", WeatherKind.Blizzard, true, false),
                ("3_streaks_only", WeatherKind.Snowfall, false, true), ("4_both_today", WeatherKind.Snowfall, true, true) };
            foreach (var row in rows)
                foreach (var tm in new[] { ("night", midnight), ("day", noon) })
                {
                    lt.enabled = true; lt.Set(false); yield return Frames(2);
                    o.Clock.Set(tm.Item2); o.Clock.Paused = true; snow.SetWeatherNow(row.k); snow.Weather.WindAdd = 0f;
                    o.Move.Place(at, yaw); v.Camera.Yaw = yaw; v.Camera.Pitch = pitch;
                    lt.settings.hideFlakes = !(row.flakes && row.streaks); // today L hides the flakes; row 4 shows both (the mix)
                    if (row.streaks)
                    {
                        lt.Set(true); yield return Frames(3);
                        // by day: keep LookTest's streaks but not its night grade (it would turn the day into its night)
                        if (tm.Item1 == "day") { lt.enabled = false; var vol = volF?.GetValue(lt) as Behaviour; if (vol) vol.enabled = false; }
                    }
                    var br = B ? B.GetComponent<ParticleSystemRenderer>() : null; if (br) br.enabled = row.flakes;
                    yield return Frames(180);
                    ParticleSystem A = null; foreach (var ps in lt.GetComponentsInChildren<ParticleSystem>(true)) if (ps.name.StartsWith("Wind streaks")) A = ps;
                    string n = $"{row.name}_{tm.Item1}"; yield return Shot(n);
                    Log($"{n}: weather {snow.Weather.Kind}, wind {snow.Weather.WindMs:0.0} m/s, fog {RenderSettings.fogStartDistance:0.0}-{RenderSettings.fogEndDistance:0} m | {Sys(B, "flakes (SnowRig)")} | {(row.streaks ? Sys(A, "streaks (LookTest)") : "streaks: off")}");
                    yield return Clip(n, 150);
                }
            lt.enabled = true; lt.Set(false); lt.settings.hideFlakes = true;
        }
    }
}
