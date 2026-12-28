using System.Collections;
using System.Collections.Generic;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // HEADLAMP stills (Lead 12-13): Survival_Cold1 at night, calm, the look test on, the body 25 m from the fire facing the dark.
    // Each view twice, same place, same camera: the hand torch (J: the mannequin's hand) and the head lamp (V); then one picture
    // per view with the two side by side (hand left, head right). Views: level ahead, looking down at the feet, turned 60 deg.
    //   Unity.exe -batchmode -projectPath . -executeMethod GE.Survival.FireScene.EditorTools.HeadLampStills.RunAndQuit -logFile hl.log
    public static class HeadLampStills
    {
        static readonly string Dir = System.Environment.GetEnvironmentVariable("PROBE_OUT") ?? "../reports/playtest/2026-12-13_headlamp/";
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static double t0; static int errors, fails; static string ended;
        static readonly List<string> results = new List<string>(); static string still; static Grabber grab;
        static OneRig O => Object.FindAnyObjectByType<OneRig>();
        static WoodFireRig R => Object.FindAnyObjectByType<WoodFireRig>();

        [MenuItem("Survival/HEADLAMP stills (hand vs head)")]
        public static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("HEADLAMP: stop Play first"); return; }
            running = true; errors = 0; fails = 0; ended = null; results.Clear(); still = null;
            System.IO.Directory.CreateDirectory(Dir); foreach (var f in System.IO.Directory.GetFiles(Dir, "*.png")) System.IO.File.Delete(f);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(ColdSceneTools.ScenePath);
            jobs.Clear(); jobs.Push(Gate()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; GateRun.Begin(); EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        public static void RunAndQuit() { Run(); EditorApplication.update += QuitWhenDone; }
        static bool Passed => errors == 0 && fails == 0 && ended == "done";
        static void QuitWhenDone() { if (running || EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode) return; EditorApplication.update -= QuitWhenDone; EditorApplication.Exit(Passed ? 0 : 1); }
        static void OnLog(string msg, string stack, LogType type) { if (type == LogType.Error || type == LogType.Exception) { errors++; if (errors < 4) results.Add("error: " + msg); } }
        static void Log(string s) { if (s.StartsWith("STUCK") || s.Contains("FAIL")) fails++; results.Add(s); Debug.Log("HEADLAMP " + s); }
        static void Done(string why)
        {
            running = false; ended = why; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog; Time.captureDeltaTime = 0f; GateRun.End();
            string verdict = $"HEADLAMP done ({why}), errors {errors}, fails {fails}: {(Passed ? "PASS" : "FAIL")}";
            results.Insert(0, verdict);
            try { System.IO.File.WriteAllText(Dir + "results.txt", string.Join("\n", results)); } catch { }
            Debug.Log(verdict + "\n" + string.Join("\n", results));
            EditorApplication.isPlaying = false;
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

        static IEnumerator Gate()
        {
            float give = Time.realtimeSinceStartup + 120f; ColdScene cs = null;
            while (Time.realtimeSinceStartup < give && (!O || !O.Ready || !R || !R.Ready || (cs = R.GetComponent<ColdScene>()) == null || !cs.Done)) yield return null;
            var o = O; var rig = R; if (cs == null || !cs.Done) { Log("STUCK scene not ready"); yield break; }
            if (!grab) grab = rig.gameObject.AddComponent<Grabber>();
            var cb = rig.GetComponent<ColdBody>(); if (cb) { cb.Hold = true; cb.Warmth = 100f; } // no frost on the screen: the light only
            var look = LookTest.I; var head = HeadLamp.I;
            if (!look) { Log("STUCK no LookTest in the scene"); yield break; }
            if (!head) { Log("FAIL no HeadLamp: it did not add itself to the scene"); yield break; }
            if (!ToolBar.I) Log("FAIL no ToolBar: it did not add itself to the scene");
            Time.captureDeltaTime = 1f / 30f; yield return Frames(30);
            var ds = o.DaySettings.clock; var snow = o.Snow;
            o.Clock.Set(DayClock.DayS(ds) + ds.turnMin * 60f + 60f); o.Clock.Paused = true; snow.SetWeatherNow(WeatherKind.Calm);
            look.Set(true); look.BounceOn = false; yield return Frames(120);
            // 25 m from the camp, facing away from it (into the dark)
            var camp = rig.CampAt; var away = Flat(camp - rig.StoreAt); away = away.sqrMagnitude > 1e-3f ? away.normalized : Vector3.forward;
            var at = camp + away * 25f; at.y = o.Valley.Ground.SurfaceHeight(at.x, at.z);
            float yaw0 = Mathf.Atan2(away.x, away.z) * Mathf.Rad2Deg;
            var views = new (string name, float yaw, float pitch)[] { ("1_level", 0f, 6f), ("2_down", 0f, 28f), ("3_turned", 60f, 8f) };
            foreach (var v in views)
            {
                float yaw = yaw0 + v.yaw; o.Move.Place(at, yaw); var c = o.Valley.Camera; c.Yaw = yaw; c.Pitch = v.pitch;
                head.Set(false); look.Flashlight = true; yield return Frames(45);
                yield return Shot(v.name + "_hand"); float handCap = look.CapNow;
                look.Flashlight = false; head.Set(true); yield return Frames(45);
                yield return Shot(v.name + "_head");
                Log($"{v.name}: hand cap {handCap:0.00}, head cap {head.CapNow:0.00}, head lamp at {(head.HeadBone ? "the head bone" : "a fixed height (no head bone)")}, {head.Lamp.transform.position.y - at.y:0.00} m over the feet");
                head.Set(false);
                Pair(v.name);
            }
        }

        // hand left, head right, one picture
        static void Pair(string name)
        {
            string a = Dir + name + "_hand.png", b = Dir + name + "_head.png"; if (!System.IO.File.Exists(a) || !System.IO.File.Exists(b)) { Log($"FAIL {name}: a still is missing"); return; }
            var ta = new Texture2D(2, 2); ta.LoadImage(System.IO.File.ReadAllBytes(a)); var tb = new Texture2D(2, 2); tb.LoadImage(System.IO.File.ReadAllBytes(b));
            int w = ta.width, h = ta.height, gap = 8; var o = new Texture2D(w * 2 + gap, h, TextureFormat.RGB24, false);
            var black = new Color[gap * h]; for (int i = 0; i < black.Length; i++) black[i] = Color.black;
            o.SetPixels(0, 0, w, h, ta.GetPixels()); o.SetPixels(w, 0, gap, h, black); o.SetPixels(w + gap, 0, Mathf.Min(w, tb.width), Mathf.Min(h, tb.height), tb.GetPixels(0, 0, Mathf.Min(w, tb.width), Mathf.Min(h, tb.height)));
            o.Apply(); System.IO.File.WriteAllBytes(Dir + name + "_hand_vs_head.png", o.EncodeToPNG());
            Object.DestroyImmediate(ta); Object.DestroyImmediate(tb); Object.DestroyImmediate(o);
            Log($"pair {name}_hand_vs_head");
        }
    }
}
