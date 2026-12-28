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
    // The day band probe (the Lead 12-13): view 2 (toward the forest), noon, calm. Finds the band's screen row from the still,
    // casts a ray through that row to say what lies each side (distance, renderer, material, shader), and re-shoots with the
    // sun's shadows off and with the packed-snow tint off, so the cause shows in numbers. Scratch tool.
    public static class Night1BandProbe
    {
        static readonly string Dir = System.Environment.GetEnvironmentVariable("PROBE_OUT") ?? "../reports/playtest/2026-12-13_band/";
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static double t0; static int errors, fails; static string ended;
        static readonly List<string> results = new List<string>(); static string still; static MediaEncoder enc; static Texture2D rgba; static int clipFrames; static Grabber grab;
        static OneRig O => Object.FindAnyObjectByType<OneRig>();

        [MenuItem("Survival/N1 band probe")]
        public static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("BAND: stop Play first"); return; }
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
        static void Log(string s) { if (s.StartsWith("STUCK") || s.Contains("FAIL")) fails++; results.Add(s); Debug.Log("BAND " + s); }
        static void Done(string why)
        {
            running = false; ended = why; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog; Time.captureDeltaTime = 0f; GateRun.End();
            if (enc != null) { enc.Dispose(); enc = null; }
            string verdict = $"BAND done ({why}), errors {errors}, fails {fails}: {(Passed ? "PASS" : "FAIL")}";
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

        static float Lum(Texture2D t, int x, int y) { var c = t.GetPixel(x, y); return (c.r + c.g + c.b) / 3f * 255f; }
        static IEnumerator Gate()
        {
            float give = Time.realtimeSinceStartup + 180f; NightScene ns = null;
            while (Time.realtimeSinceStartup < give && (!O || !O.Ready || (ns = Object.FindAnyObjectByType<NightScene>()) == null || ns.LighthouseAt == Vector3.zero)) yield return null;
            var o = O; if (ns == null || ns.LighthouseAt == Vector3.zero) { Log("STUCK Night1 not laid"); yield break; }
            if (!grab) grab = o.gameObject.AddComponent<Grabber>();
            var cb = Object.FindAnyObjectByType<ColdBody>(); if (cb) { cb.Hold = true; cb.Warmth = 100f; }
            Time.captureDeltaTime = 1f / 30f; yield return Frames(30);
            var ds = o.DaySettings.clock; var snow = o.Snow; var v = o.Valley; var at = v.Player.transform.position; var cam = v.Camera.Cam;
            float noon = DayClock.DayS(ds) * 0.5f;
            var d0 = Flat(ns.Camp + ns.Upwind * 46f - at); float yaw = Mathf.Atan2(d0.x, d0.z) * Mathf.Rad2Deg;
            o.Clock.Set(noon); o.Clock.Paused = true; snow.SetWeatherNow(WeatherKind.Calm); snow.Weather.WindAdd = 0f;
            o.Move.Place(at, yaw); v.Camera.Yaw = yaw; v.Camera.Pitch = 6f; yield return Frames(60);
            Log($"camera {cam.transform.position} pitch {cam.transform.eulerAngles.x:0.0}, fov {cam.fieldOfView:0}, screen {Screen.width}x{Screen.height}, shadow distance {o.ShadowDistanceNow:0} m, sun shadows {(RenderSettings.sun ? RenderSettings.sun.shadows.ToString() : "none")} strength {(RenderSettings.sun ? RenderSettings.sun.shadowStrength : -1f):0.00}, sun dir {(RenderSettings.sun ? RenderSettings.sun.transform.forward : Vector3.zero)}");
            // ground distance at each screen row (x = 12% and 88%)
            for (float fy = 0.30f; fy <= 0.96f; fy += 0.04f)
                foreach (float fx in new[] { 0.12f, 0.88f })
                {
                    var ray = cam.ViewportPointToRay(new Vector3(fx, 1f - fy, 0f));
                    if (Physics.Raycast(ray, out var hit, 400f, ~0, QueryTriggerInteraction.Ignore))
                    { var r = hit.collider.GetComponent<Renderer>(); Log($"row {fy * 100f:0}% x {fx * 100f:0}%: {hit.distance:0.0} m (flat {Vector3.Distance(Flat(hit.point), Flat(cam.transform.position)):0.0}), {hit.collider.name}, material {(r && r.sharedMaterial ? r.sharedMaterial.name : "-")}, shader {(r && r.sharedMaterial ? r.sharedMaterial.shader.name : "-")}"); }
                    else Log($"row {fy * 100f:0}% x {fx * 100f:0}%: no hit");
                }
            yield return Shot("a_as_is");
            var sun = RenderSettings.sun;
            if (sun) { var k = sun.shadows; sun.shadows = LightShadows.None; yield return Frames(10); Log($"b: sun shadows {sun.shadows}"); yield return Shot("b_no_sun_shadows"); sun.shadows = k; }
            if (sun) { var k = sun.shadowStrength; sun.shadowStrength = 0f; yield return Frames(10); Log($"c: sun shadow strength {sun.shadowStrength:0.00}"); yield return Shot("c_shadow_strength_0"); sun.shadowStrength = k; }
            var mats = new List<Material>(); foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None)) if (r.sharedMaterial && r.sharedMaterial.HasProperty("_PackedTint") && !mats.Contains(r.sharedMaterial)) mats.Add(r.sharedMaterial);
            var keepT = new List<Color>(); foreach (var m in mats) { keepT.Add(m.GetColor("_PackedTint")); m.SetColor("_PackedTint", Color.white); }
            yield return Frames(10); yield return Shot("d_no_packed_tint");
            for (int i = 0; i < mats.Count; i++) mats[i].SetColor("_PackedTint", keepT[i]);
            var wx = Shader.GetGlobalVector("_GE_Wx"); Log($"ground step {wx.w:0.00}, materials with _PackedTint: {mats.Count}");
            // the track probe: walk 14 m (input off), count the pressed points under the path, then look down the track
            {
                var g = snow.Field.Data; var dir = Flat(at - ns.Camp).sqrMagnitude > 1f ? Flat(at - ns.Camp).normalized : Vector3.forward; float dyaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
                o.Move.Place(at, dyaw); yield return Frames(10); int fp0 = snow.Footprints;
                v.Input.enabled = false; var w = v.Player; float until = Time.time + 25f;
                while (Time.time < until && Vector3.Distance(Flat(w.transform.position), Flat(at)) < 14f) { w.Yaw = dyaw; w.Move = new Vector2(0f, 1f); yield return null; }
                w.Move = Vector2.zero; var end = w.transform.position; v.Input.enabled = true; yield return Frames(20);
                int pts = 0, pressed = 0; float maxP = 0f, sumP = 0f, loose = 0f, firm = 0f;
                for (float s = 0f; s <= 14f; s += 0.1f)
                {
                    var p = at + dir * s; g.Nearest(p.x, p.z, out int i, out int j); if (!g.InRange(i, j)) continue; pts++;
                    float pr = g.PressedAt(i, j); if (pr > 0.002f) { pressed++; sumP += pr; } maxP = Mathf.Max(maxP, pr); loose += g.LooseAt(i, j); firm += g.PackedAt(i, j);
                }
                Log($"track: walked {Vector3.Distance(Flat(end), Flat(at)):0.0} m, footprints counted by SnowRig {snow.Footprints - fp0} (own tracks {snow.OwnTracks}), ground cell {g.Cell:0.00} m; samples on the path {pts}, pressed {pressed} (mean {(pressed > 0 ? sumP / pressed * 100f : 0f):0.0} cm, max {maxP * 100f:0.0} cm), loose snow on the path mean {loose / Mathf.Max(1, pts) * 100f:0.0} cm, packed {firm / Mathf.Max(1, pts) * 100f:0.0} cm");
                var from = end + dir * 3f + Vector3.up * 0f; o.Move.Place(from, dyaw + 180f); v.Camera.Yaw = dyaw + 180f; v.Camera.Pitch = 35f; yield return Frames(45); yield return Shot("t_track_down_35deg");
                if (sun) { var k = sun.shadows; sun.shadows = LightShadows.None; yield return Frames(10); yield return Shot("t_track_down_no_sun_shadows"); sun.shadows = k; }
                var dlk = o.GetComponent<DayLook>(); if (dlk) { float g0 = dlk.Settings.groundToAir; dlk.Settings.groundToAir = 0f; yield return Frames(10); yield return Shot("t_track_down_ground_off"); dlk.Settings.groundToAir = g0; }
            }
            yield return Frames(4);
            // the band in numbers per shot: luminance down two columns (written by the sheet script from the pngs)
        }
    }
}
