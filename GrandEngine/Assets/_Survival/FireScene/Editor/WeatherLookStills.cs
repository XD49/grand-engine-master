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
    public static class WeatherLookStills
    {
        static readonly string Dir = System.Environment.GetEnvironmentVariable("PROBE_OUT") ?? "../reports/playtest/2026-12-13_wxlook/";
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static double t0; static int errors, fails; static string ended;
        static readonly List<string> results = new List<string>(); static string still; static Grabber grab; static WeatherPreset keptCalm; static SnowRig keptOn;
        static OneRig O => Object.FindAnyObjectByType<OneRig>();

        [MenuItem("Survival/WX-SIM look stills (Night1)")]
        public static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("WXLOOK: stop Play first"); return; }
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
        static void Log(string s) { if (s.StartsWith("STUCK") || s.Contains("FAIL")) fails++; results.Add(s); Debug.Log("WXLOOK " + s); }
        static void Done(string why)
        {
            if (keptOn && keptCalm != null) keptOn.Settings.weather.calm = keptCalm; keptCalm = null;
            running = false; ended = why; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog; Time.captureDeltaTime = 0f; GateRun.End();
            string verdict = $"WXLOOK done ({why}), errors {errors}, fails {fails}: {(Passed ? "PASS" : "FAIL")}";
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

        // the sim's preset at a held cloud value (the same sums as WeatherSim.WriteTo, no front, no snow, no clear day)
        static WeatherPreset Look(ClimateProfile p, float cloud, DayClockSettings ds, float calmAirC)
        {
            float swing = WeatherSim.NightSwing(p, cloud, ds.dayC, ds.nightC);
            var fog = Vector2.Lerp(p.whiteQuiet ? p.fogQuiet : p.fogClear, p.fogOvercast, cloud); float fall = p.snowFloorCmH; // the floor snow: it never stops
            fog = Vector2.Lerp(fog, p.fogSnow, Mathf.Clamp01(fall / Mathf.Max(0.01f, p.snowMaxCmH)));
            return new WeatherPreset(cloud < 0.5f ? "quiet white" : "full cloud", WeatherSim.AirC(p, swing, ds.dayC, calmAirC), p.windMeanMs, fall, fog, fall * p.flakesPerCmH, swing, p.whiteQuiet ? 0f : 1f - cloud);
        }

        static IEnumerator Gate()
        {
            float give = Time.realtimeSinceStartup + 180f; NightScene ns = null;
            while (Time.realtimeSinceStartup < give && (!O || !O.Ready || (ns = Object.FindAnyObjectByType<NightScene>()) == null || ns.LighthouseAt == Vector3.zero)) yield return null;
            var o = O; if (ns == null || ns.LighthouseAt == Vector3.zero) { Log("STUCK Night1 not laid"); yield break; }
            var prof = AssetDatabase.LoadAssetAtPath<ClimateProfile>("Assets/_Survival/Weather/Climate_Start.asset"); if (!prof) { Log("FAIL no Climate_Start.asset"); yield break; }
            if (!grab) grab = o.gameObject.AddComponent<Grabber>();
            var cb = Object.FindAnyObjectByType<ColdBody>(); if (cb) { cb.Hold = true; cb.Warmth = 100f; } // no frost on the screen
            Time.captureDeltaTime = 1f / 30f; yield return Frames(30);
            var ds = o.DaySettings.clock; var snow = o.Snow; keptOn = snow; keptCalm = snow.Settings.weather.calm;
            var at = o.Valley.Player.transform.position; var camp = ns.Camp;
            float Yaw(Vector3 to) { var d = Flat(to - at); return Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; }
            var forest = camp + ns.Upwind * 46f;
            Log($"player at {at}, camp {camp}; forest middle {Vector3.Distance(Flat(at), Flat(forest)):0} m, lighthouse {Vector3.Distance(Flat(at), Flat(ns.LighthouseAt)):0} m from the player");
            var looks = new[] { Look(prof, 0f, ds, keptCalm.airC), Look(prof, 1f, ds, keptCalm.airC) };
            foreach (var w in looks)
                Log($"{w.name}: fog {w.fog.x:0}-{w.fog.y:0} m, snow {w.fallCmPerHour:0.00} cm/h ({w.flakes:0} flakes/s), clear sky {w.clearSky:0.00}, air {w.airC:0.0} C with swing {w.nightSwing:0.00}; the fog lets through {100f * Through(w.fog, 41f):0}% at 41 m, {100f * Through(w.fog, 52f):0}% at 52 m, {100f * Through(w.fog, 70f):0}% at 70 m");
            var times = new (string name, float t)[] { ("day", DayClock.DayS(ds) * 0.5f), ("night", DayClock.DayS(ds) + DayClock.NightS(ds) * 0.5f) };
            var views = new (string name, float yaw)[] { ("forest", Yaw(forest)), ("lighthouse", Yaw(ns.LighthouseAt)) };
            foreach (var tm in times)
                foreach (var w in looks)
                {
                    o.Clock.Set(tm.t); o.Clock.Paused = true; snow.Settings.weather.calm = w; snow.SetWeatherNow(WeatherKind.Calm); yield return Frames(60);
                    if (snow.Weather.Fog != w.fog || Mathf.Abs(snow.Weather.ClearSky - w.clearSky) > 1e-3f) Log($"FAIL {w.name} {tm.name}: the weather reads fog {snow.Weather.Fog}, clear {snow.Weather.ClearSky:0.00}");
                    foreach (var v in views)
                    {
                        o.Move.Place(at, v.yaw); var c = o.Valley.Camera; c.Yaw = v.yaw; c.Pitch = 6f; yield return Frames(45);
                        yield return Shot($"{v.name}_{(w.clearSky > 0f || w.fog.y > 100f ? "quietwhite" : "fullcloud")}_{tm.name}");
                    }
                }
            snow.Settings.weather.calm = keptCalm;
            foreach (var v in views) Sheet(v.name);
        }

        // 2x2: top quiet white | full cloud by day, bottom the same by night
        static void Sheet(string view)
        {
            string[] n = { $"{view}_quietwhite_day", $"{view}_fullcloud_day", $"{view}_quietwhite_night", $"{view}_fullcloud_night" };
            var t = new Texture2D[4];
            for (int i = 0; i < 4; i++) { var f = Dir + n[i] + ".png"; if (!System.IO.File.Exists(f)) { Log($"FAIL {n[i]} missing"); return; } t[i] = new Texture2D(2, 2); t[i].LoadImage(System.IO.File.ReadAllBytes(f)); }
            int w = t[0].width, h = t[0].height, g = 8; var o = new Texture2D(w * 2 + g, h * 2 + g, TextureFormat.RGB24, false);
            var black = new Color[o.width * o.height]; o.SetPixels(black);
            for (int i = 0; i < 4; i++) { int x = (i % 2) * (w + g), y = (i < 2 ? h + g : 0); o.SetPixels(x, y, Mathf.Min(w, t[i].width), Mathf.Min(h, t[i].height), t[i].GetPixels(0, 0, Mathf.Min(w, t[i].width), Mathf.Min(h, t[i].height))); Object.DestroyImmediate(t[i]); }
            o.Apply(); System.IO.File.WriteAllBytes(Dir + view + "_sheet.png", o.EncodeToPNG()); Object.DestroyImmediate(o);
            Log($"sheet {view}_sheet (top: quiet white day | full cloud day; bottom: the same at night)");
        }
    }
}
