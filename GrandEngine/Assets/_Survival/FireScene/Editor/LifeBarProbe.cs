using System.Collections;
using System.Collections.Generic;
using GE.Survival.Fire;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // LIFE-BAR-1 stills (Lead 12-14), windowed at 1280x720 in Survival_Night1: the ice life bar at warmth 100 / 60 / 0 with full
    // health and warmth 0 with health 40, by day and at night; one at scale 1.27 (418 x 28) to compare; one with the old bars on.
    // Output: PROBE_OUT (default reports/playtest/2026-12-14_lifebar/).
    // Unity.exe -projectPath . -executeMethod GE.Survival.FireScene.EditorTools.LifeBarProbe.RunAndQuit
    public static class LifeBarProbe
    {
        static string Dir => System.Environment.GetEnvironmentVariable("PROBE_OUT") ?? "../reports/playtest/2026-12-14_lifebar/";
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running, quit; static double t0; static int errors;
        static readonly List<string> results = new List<string>(); static string still;
        static OneRig O => Object.FindAnyObjectByType<OneRig>();
        static WoodFireRig R => Object.FindAnyObjectByType<WoodFireRig>();

        [MenuItem("Survival/LIFE-BAR-1 stills")]
        public static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("LIFEBAR: stop Play first"); return; }
            running = true; errors = 0; results.Clear(); still = null;
            System.IO.Directory.CreateDirectory(Dir); foreach (var f in System.IO.Directory.GetFiles(Dir, "*.png")) System.IO.File.Delete(f);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(NightSceneTools.ScenePath);
            PlayModeWindow.SetViewType(PlayModeWindow.PlayModeViewTypes.GameView);
            PlayModeWindow.SetCustomRenderingResolution(1280, 720, "LifeBar 1280x720");
            jobs.Clear(); jobs.Push(Gate()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        public static void RunAndQuit() { quit = true; Run(); }
        static void OnLog(string msg, string stack, LogType type) { if (type == LogType.Error || type == LogType.Exception) { errors++; if (errors < 6) results.Add("error: " + msg); } }
        static void Log(string s) { results.Add(s); Debug.Log("LIFEBAR " + s); }
        static void Done(string why)
        {
            running = false; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog; Time.captureDeltaTime = 0f;
            try { System.IO.File.WriteAllText(Dir + "results.txt", string.Join("\n", results) + $"\ndone ({why}), errors {errors}"); } catch { }
            Debug.Log($"LIFEBAR done ({why}), errors {errors}\n" + string.Join("\n", results));
            EditorApplication.isPlaying = false;
            if (quit) EditorApplication.delayCall += () => EditorApplication.Exit(errors == 0 && why == "done" ? 0 : 1);
        }
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 600) { Done("timeout"); return; }
            if (!EditorApplication.isPlaying) return;
            try { while (jobs.Count > 0) { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) { jobs.Push(inner); continue; } break; } jobs.Pop(); } if (jobs.Count == 0) Done("done"); }
            catch (System.Exception e) { Debug.LogException(e); Done("exception"); }
        }
        static IEnumerator Frames(int n) { int f = Time.frameCount + n; while (Time.frameCount < f) yield return null; }
        static IEnumerator Shot(string name) { yield return Frames(4); still = name; while (still != null) yield return null; Log($"still {name} ({Screen.width}x{Screen.height})"); }
        public static void EndOfFrame()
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

        static IEnumerator Gate()
        {
            float give = Time.realtimeSinceStartup + 120f;
            while (Time.realtimeSinceStartup < give && (!O || !O.Ready || !R || !R.Ready)) yield return null;
            var o = O; var rig = R; if (!o || !o.Ready || !rig) { Log("STUCK scene not ready"); yield break; }
            var cb = rig.GetComponent<ColdBody>(); var ns = rig.GetComponent<NightScene>(); var nh = rig.GetComponent<NightHealth>();
            if (!cb || !ns || !nh) { Log($"STUCK body {cb != null}, night {ns != null}, health {nh != null}"); yield break; }
            if (!rig.GetComponent<Grabber>()) rig.gameObject.AddComponent<Grabber>();
            Time.captureDeltaTime = 1f / 30f; yield return Frames(60);
            var ds = o.DaySettings.clock; float night = DayClock.DayS(ds) + ds.turnMin * 60f + 60f, noon = DayClock.DayS(ds) * 0.5f;
            var st = ns.settings; bool oldBars = st.oldBars; float scale = st.lifeBarScale; cb.Hold = true;
            IEnumerator At(float warmth, float health, int frames) { for (int k = 0; k < frames; k++) { cb.Warmth = warmth; cb.Health = health; yield return null; } }
            foreach (var (tag, clk) in new[] { ("day", noon), ("night", night) })
            {
                o.Clock.Set(clk); o.Clock.Paused = true; o.Snow.SetWeatherNow(WeatherKind.Calm); yield return At(100f, 100f, 90);
                foreach (var (w, hp) in new[] { (100f, 100f), (60f, 100f), (0f, 100f), (0f, 40f) })
                {
                    yield return At(w, hp, 45);
                    var lb = nh.LifeBarNow; if (lb != null) Log($"{tag} warmth {w:0} health {hp:0}: housing {lb.Housing.x:0},{lb.Housing.y:0} {lb.Housing.width:0}x{lb.Housing.height:0} px");
                    yield return Shot($"{tag}_w{w:000}_h{hp:000}");
                }
            }
            o.Clock.Set(noon); yield return At(60f, 100f, 30);
            st.lifeBarScale = 1.27f; yield return At(60f, 100f, 30); yield return Shot("day_w060_h100_scale127"); st.lifeBarScale = scale;
            st.oldBars = true; yield return At(60f, 70f, 45); yield return Shot("day_w060_h070_oldbars"); st.oldBars = oldBars;
            // warming: the front slides back with drips
            yield return At(80f, 70f, 6); yield return Shot("day_warming_w080_h070");
            cb.Hold = false; o.Clock.Paused = false;
        }
    }
}
