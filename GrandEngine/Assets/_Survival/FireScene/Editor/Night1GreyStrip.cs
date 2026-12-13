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
    // The day grey strip (the Lead 12-13, the director: "a bit greyer so we can see the depth and silhouette"): DayLook's one
    // knob dayGrey at 0, 1/4, 1/2, 3/4, noon, calm, view 1 (the start, toward the trees) and view 3 (the shelter and the ridge).
    // Logs the air and the ground step per step. Night untouched (the knob is day only). Scratch tool.
    public static class Night1GreyStrip
    {
        static readonly string Dir = System.Environment.GetEnvironmentVariable("PROBE_OUT") ?? "../reports/playtest/2026-12-13_grey/";
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static double t0; static int errors, fails; static string ended;
        static readonly List<string> results = new List<string>(); static string still; static MediaEncoder enc; static Texture2D rgba; static int clipFrames; static Grabber grab;
        static OneRig O => Object.FindAnyObjectByType<OneRig>();

        [MenuItem("Survival/N1 day grey strip")]
        public static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("GREY: stop Play first"); return; }
            running = true; errors = 0; fails = 0; ended = null; results.Clear(); still = null;
            System.IO.Directory.CreateDirectory(Dir); foreach (var f in System.IO.Directory.GetFiles(Dir)) if (f.EndsWith(".png") || f.EndsWith(".mp4")) System.IO.File.Delete(f);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(NightSceneTools.ScenePath);
            jobs.Clear(); jobs.Push(Gate()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; GateRun.Begin(); EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        public static void RunAndQuit() { Run(); EditorApplication.update += QuitWhenDone; }
        static bool Passed => errors == 0 && fails == 0 && ended == "done";
        public static bool Busy => running; public static bool Ok => Passed; // Night1LookAll chains the look tools in one Unity start
        static void QuitWhenDone() { if (running || EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode) return; EditorApplication.update -= QuitWhenDone; EditorApplication.Exit(Passed ? 0 : 1); }
        static void OnLog(string msg, string stack, LogType type) { if (type == LogType.Error || type == LogType.Exception) { errors++; if (errors < 4) results.Add("error: " + msg); } }
        static void Log(string s) { if (s.StartsWith("STUCK") || s.Contains("FAIL")) fails++; results.Add(s); Debug.Log("GREY " + s); }
        static void Done(string why)
        {
            running = false; ended = why; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog; Time.captureDeltaTime = 0f; GateRun.End();
            if (enc != null) { enc.Dispose(); enc = null; }
            string verdict = $"GREY done ({why}), errors {errors}, fails {fails}: {(Passed ? "PASS" : "FAIL")}";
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

        static IEnumerator Gate()
        {
            float give = Time.realtimeSinceStartup + 180f; NightScene ns = null;
            while (Time.realtimeSinceStartup < give && (!O || !O.Ready || (ns = Object.FindAnyObjectByType<NightScene>()) == null || ns.LighthouseAt == Vector3.zero)) yield return null;
            var o = O; if (ns == null || ns.LighthouseAt == Vector3.zero) { Log("STUCK Night1 not laid"); yield break; }
            if (!grab) grab = o.gameObject.AddComponent<Grabber>();
            var cb = Object.FindAnyObjectByType<ColdBody>(); if (cb) { cb.Hold = true; cb.Warmth = 100f; }
            Time.captureDeltaTime = 1f / 30f; yield return Frames(30);
            var dl = o.GetComponent<DayLook>(); if (!dl) { Log("FAIL no DayLook"); yield break; }
            var set = dl.Settings; float g0 = set.dayGrey, e0 = set.easeS; set.easeS = 0f;
            var ds = o.DaySettings.clock; var snow = o.Snow; var v = o.Valley; var at = v.Player.transform.position; float yaw0 = v.Camera.Yaw, pitch0 = v.Camera.Pitch;
            float noon = DayClock.DayS(ds) * 0.5f, midnight = DayClock.DayS(ds) + DayClock.NightS(ds) * 0.5f;
            var dl3 = Flat(ns.LighthouseAt - at); float yaw3 = Mathf.Atan2(dl3.x, dl3.z) * Mathf.Rad2Deg;
            o.Clock.Set(noon); o.Clock.Paused = true; snow.SetWeatherNow(WeatherKind.Calm); snow.Weather.WindAdd = 0f; yield return Frames(30);
            foreach (var g in new[] { 0f, 0.25f, 0.5f, 0.75f })
            {
                set.dayGrey = g; yield return Frames(10);
                var wx = Shader.GetGlobalVector("_GE_Wx");
                Log($"grey {g:0.00}: air ({RenderSettings.fogColor.r:0.00}, {RenderSettings.fogColor.g:0.00}, {RenderSettings.fogColor.b:0.00}), ground target ({wx.x:0.00}, {wx.y:0.00}, {wx.z:0.00}) step {wx.w:0.00}, fog {RenderSettings.fogStartDistance:0}-{RenderSettings.fogEndDistance:0} m");
                foreach (var vw in new[] { ("1_start", yaw0, pitch0), ("3_toward_lighthouse", yaw3, 6f) })
                { o.Move.Place(at, vw.Item2); v.Camera.Yaw = vw.Item2; v.Camera.Pitch = vw.Item3; yield return Frames(30); yield return Shot($"{vw.Item1}_grey_{g * 100f:00}"); }
            }
            // the packed tint by day (the Lead: keep it slight and feathered so a trodden path reads): three values at grey 0.5, view 1
            float pk0 = set.packedKeepDay; set.dayGrey = 0.5f;
            foreach (var pk in new[] { 0f, 0.3f, 0.6f })
            { set.packedKeepDay = pk; o.Move.Place(at, yaw0); v.Camera.Yaw = yaw0; v.Camera.Pitch = pitch0; yield return Frames(30); yield return Shot($"packed_keep_{pk * 100f:00}_grey_50"); }
            set.packedKeepDay = pk0;
            // night untouched: the knob at 0.75 at mid-night against 0
            foreach (var g in new[] { 0f, 0.75f })
            { set.dayGrey = g; o.Clock.Set(midnight); yield return Frames(30); o.Move.Place(at, yaw0); v.Camera.Yaw = yaw0; v.Camera.Pitch = pitch0; yield return Frames(30); yield return Shot($"night_check_grey_{g * 100f:00}"); }
            // TOOL-1: the head light (V) and the tool bar: off / on at mid-night in calm and in a blizzard, on by day; the bar shows on a pick and fades
            set.dayGrey = g0;
            var tb = ToolBar.I; if (!tb) { Log("FAIL no tool bar in Night1"); yield break; }
            Log($"tool bar: {tb.Shown} slots shown at the start (the kit), selected {tb.Selected}");
            foreach (var wk in new[] { WeatherKind.Calm, WeatherKind.Blizzard })
            {
                o.Clock.Set(midnight); snow.SetWeatherNow(wk); snow.Weather.WindAdd = 0f; yield return Frames(60);
                foreach (var on in new[] { false, true })
                {
                    tb.SetLamp(on); o.Move.Place(at, yaw0); v.Camera.Yaw = yaw0; v.Camera.Pitch = pitch0 + 6f; tb.Select("axe"); yield return Frames(20);
                    Log($"lamp {(on ? "on" : "off")} night {wk}: lamp {tb.LampIntensityNow:0} (of {ToolBarSettings.Live.lampIntensity:0}), bar alpha {tb.Alpha:0.00}");
                    yield return Shot($"lamp_{(on ? "on" : "off")}_night_{wk.ToString().ToLower()}");
                }
                // looking down at the feet: the near cap keeps the pool from burning white
                v.Camera.Pitch = 45f; yield return Frames(20); Log($"lamp night {wk} looking down: lamp {tb.LampIntensityNow:0}"); yield return Shot($"lamp_on_night_{wk.ToString().ToLower()}_down");
            }
            o.Clock.Set(noon); snow.SetWeatherNow(WeatherKind.Calm); yield return Frames(30); o.Move.Place(at, yaw0); v.Camera.Yaw = yaw0; v.Camera.Pitch = pitch0; tb.Select("axe"); yield return Frames(20); yield return Shot("lamp_on_day");
            yield return Frames(30 * 4); bool faded = tb.Alpha < 0.05f; Log($"tool bar after 4 s: alpha {tb.Alpha:0.00}" + (faded ? "" : " FAIL: the bar did not fade"));
            bool noShovel = !tb.Select("shovel"); Log($"tool bar: the shovel (not in the kit) refused: {noShovel}" + (noShovel ? "" : " FAIL"));
            tb.SetLamp(false);
            set.dayGrey = g0; set.easeS = e0;
        }
    }
}
