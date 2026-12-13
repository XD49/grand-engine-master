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
    // The streak pair (the Lead 12-13, the director: "develop from the wind streak"): the Cold1 streaks he likes (Survival_Cold1, L on)
    // beside Night1's: (a) L's streaks in Night1 (the flake sheet's row 3 night, captured properly), (b) the snow ladder's streaks
    // (SnowStreaks, L off) at the floor weather. Night, snowfall preset, wind 5 m/s; the start view and a view toward the nearest
    // lamp. Still + 5 s clip each. PAIR_SCENE = cold1 | night1 (one scene per run). Scratch tool.
    public static class Night1StreakPair
    {
        static string Dir => (System.Environment.GetEnvironmentVariable("PROBE_OUT") ?? "../reports/playtest/2026-12-13_pair/") + (Cold ? "cold1/" : "night1/");
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static double t0; static int errors, fails; static string ended;
        static readonly List<string> results = new List<string>(); static string still; static MediaEncoder enc; static Texture2D rgba; static int clipFrames; static Grabber grab;
        public static bool? ColdOverride; static bool Cold => ColdOverride ?? (System.Environment.GetEnvironmentVariable("PAIR_SCENE") ?? "night1") == "cold1";
        static OneRig O => Object.FindAnyObjectByType<OneRig>();

        [MenuItem("Survival/N1 streak pair (Cold1 reference)")]
        public static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("PAIR: stop Play first"); return; }
            running = true; errors = 0; fails = 0; ended = null; results.Clear(); still = null;
            System.IO.Directory.CreateDirectory(Dir); foreach (var f in System.IO.Directory.GetFiles(Dir)) if (f.EndsWith(".png") || f.EndsWith(".mp4")) System.IO.File.Delete(f);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(Cold ? "Assets/_Survival/Scenes/Survival_Cold1.unity" : NightSceneTools.ScenePath);
            jobs.Clear(); jobs.Push(Gate()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; GateRun.Begin(); EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        public static void RunAndQuit() { Run(); EditorApplication.update += QuitWhenDone; }
        static bool Passed => errors == 0 && fails == 0 && ended == "done";
        public static bool Busy => running; public static bool Ok => Passed; // Night1LookAll chains the look tools in one Unity start
        static void QuitWhenDone() { if (running || EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode) return; EditorApplication.update -= QuitWhenDone; EditorApplication.Exit(Passed ? 0 : 1); }
        static void OnLog(string msg, string stack, LogType type) { if (type == LogType.Error || type == LogType.Exception) { errors++; if (errors < 4) results.Add("error: " + msg); } }
        static void Log(string s) { if (s.StartsWith("STUCK") || s.Contains("FAIL")) fails++; results.Add(s); Debug.Log("PAIR " + s); }
        static void Done(string why)
        {
            running = false; ended = why; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog; Time.captureDeltaTime = 0f; GateRun.End();
            if (enc != null) { enc.Dispose(); enc = null; }
            string verdict = $"PAIR done ({why}), errors {errors}, fails {fails}: {(Passed ? "PASS" : "FAIL")}";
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
            float give = Time.realtimeSinceStartup + 180f;
            while (Time.realtimeSinceStartup < give && (!O || !O.Ready || Object.FindAnyObjectByType<LookTest>() == null)) yield return null;
            var o = O; var lt = Object.FindAnyObjectByType<LookTest>(); if (!o || !o.Ready || !lt) { Log("STUCK scene not ready"); yield break; }
            if (Cold) yield return Frames(120); else { float g2 = Time.realtimeSinceStartup + 120f; NightScene ns = null; while (Time.realtimeSinceStartup < g2 && ((ns = Object.FindAnyObjectByType<NightScene>()) == null || ns.LighthouseAt == Vector3.zero)) yield return null; }
            if (!grab) grab = o.gameObject.AddComponent<Grabber>();
            var cb = Object.FindAnyObjectByType<ColdBody>(); if (cb) { cb.Hold = true; cb.Warmth = 100f; }
            Time.captureDeltaTime = 1f / 30f; yield return Frames(30);
            var ds = o.DaySettings.clock; var snow = o.Snow; var v = o.Valley; var at = v.Player.transform.position; float yaw0 = v.Camera.Yaw, pitch0 = v.Camera.Pitch;
            float midnight = DayClock.DayS(ds) + DayClock.NightS(ds) * 0.5f, noon = DayClock.DayS(ds) * 0.5f;
            o.Clock.Set(midnight); o.Clock.Paused = true;
            snow.SetWeatherNow(WeatherKind.Snowfall); snow.Weather.WindAdd = 0f; snow.Weather.WindAdd = 5f - (snow.Weather.WindMs - snow.Weather.WindAdd);
            // the nearest lamp (fire, torch, lighthouse): the view toward it
            Light lamp = null; float best = 1e9f;
            foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.type != LightType.Directional && l.isActiveAndEnabled) { float d = Vector3.Distance(l.transform.position, at); if (d < best) { best = d; lamp = l; } }
            float yawL = yaw0; if (lamp) { var dl = Flat(lamp.transform.position - at); yawL = Mathf.Atan2(dl.x, dl.z) * Mathf.Rad2Deg; }
            Log($"scene {(Cold ? "Survival_Cold1" : "Survival_Night1")}, wind {snow.Weather.WindMs:0.0} m/s, fog {RenderSettings.fogMode} {RenderSettings.fogStartDistance:0.0}-{RenderSettings.fogEndDistance:0} m density {RenderSettings.fogDensity:0.000}, nearest lamp {(lamp ? lamp.name : "none")} at {best:0.0} m");
            // L warm-up (its first build left the flake sheet's row 3 night cyan)
            lt.enabled = true; lt.Set(true); yield return Frames(30); lt.Set(false); yield return Frames(5);
            var shots = Cold ? new[] { "cold1_L" } : new[] { "night1_L", "night1_ladder" };
            foreach (var tag in shots)
            {
                bool L = tag.EndsWith("_L"); lt.settings.hideFlakes = true; lt.Set(L);
                var si = o.GetComponent<SnowIntensity>(); if (si) si.Snap();
                foreach (var vw in new[] { ("start", yaw0), ("toward_lamp", yawL) })
                {
                    o.Move.Place(at, vw.Item2); v.Camera.Yaw = vw.Item2; v.Camera.Pitch = pitch0; yield return Frames(150);
                    ParticleSystem A = null; foreach (var ps in lt.GetComponentsInChildren<ParticleSystem>(true)) if (ps.name.StartsWith("Wind streaks")) A = ps;
                    var S = si && si.Streaks ? si.Streaks.Ps : null;
                    var R = (L ? A : S) ? (L ? A : S).GetComponent<ParticleSystemRenderer>() : null;
                    Log($"{tag}_{vw.Item1}: {Sys(L ? A : S, L ? "streaks (LookTest)" : "streaks (SnowStreaks)")}, material {(R && R.sharedMaterial ? R.sharedMaterial.name + " / " + R.sharedMaterial.shader.name : "none")}, stretch {(R ? R.velocityScale : 0f):0.000}, max screen {(R ? R.maxParticleSize : 0f):0.000}");
                    yield return Shot($"{tag}_{vw.Item1}"); yield return Clip($"{tag}_{vw.Item1}", 150);
                }
                if (!L)
                {
                    o.Clock.Set(noon); o.Move.Place(at, yaw0); v.Camera.Yaw = yaw0; v.Camera.Pitch = pitch0; yield return Frames(150);
                    yield return Shot($"{tag}_day_start"); yield return Clip($"{tag}_day_start", 150); o.Clock.Set(midnight);
                }
            }
            lt.Set(false);
        }
    }
}
