using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using GE.Survival.Anim;
using GE.Survival.Core;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Move;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace GE.Survival.WalkPlay.EditorTools
{
    // WALK-PLAY: the scene maker (menu Survival/WALK-PLAY scene) and the day-1 gate (-executeMethod ...WalkPlayTools.Gate, WINDOWED:
    // the real cursor lock and the virtual keyboard through the Input System, as the loop gates).
    public static class WalkPlayTools
    {
        public const string ScenePath = "Assets/_Survival/Move/WalkPlay/Scenes/Survival_WalkPlay.unity";
        const string Out = "../reports/walkplay/";

        [MenuItem("Survival/WALK-PLAY scene (make and open)")]
        public static void MakeOpen() { Make(); EditorSceneManager.OpenScene(ScenePath); }
        public static void MakeAndQuit() { int code = 0; try { Make(); } catch (System.Exception e) { Debug.LogException(e); code = 1; } EditorApplication.Exit(code); }

        public static void Make()
        {
            var vs = AssetDatabase.LoadAssetAtPath<ValleySettings>("Assets/_Survival/Settings/ValleySettings.asset");
            var ms = AssetDatabase.LoadAssetAtPath<MoveSettings>("Assets/_Survival/Move/Settings/MoveSettings.asset");
            var an = AssetDatabase.LoadAssetAtPath<AnimSettings>("Assets/_Survival/Anim/Settings/AnimSettings.asset");
            if (!vs || !ms || !an) throw new System.Exception($"WALKPLAY: settings missing: valley {vs}, move {ms}, anim {an}");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var host = new GameObject("WalkPlay").AddComponent<WalkPlayHost>(); host.EditorSet(vs, ms, an);
            var rig = new GameObject("Move").AddComponent<MoveRig>(); rig.EditorSetHost(host, ms);
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(ScenePath)));
            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log("WALKPLAY scene made: " + ScenePath);
        }

        // ---------------- the day-1 gate ----------------
        static bool running; static int errors; static string firstError = ""; static readonly Stack<IEnumerator> jobs = new();
        static readonly StringBuilder log = new(); static readonly List<string> fails = new();
        static void Log(string s) { log.AppendLine(s); Debug.Log("WALKPLAY " + s); }
        static void OnLog(string m, string st, LogType t) { if ((t == LogType.Error || t == LogType.Exception) && !m.StartsWith("WALKPLAY")) { errors++; if (firstError == "") firstError = m; } }

        public static void Gate()
        {
            running = true; errors = 0; firstError = ""; fails.Clear(); log.Clear();
            Directory.CreateDirectory(Out);
            Application.logMessageReceived += OnLog;
            Make(); EditorSceneManager.OpenScene(ScenePath);
            jobs.Clear(); jobs.Push(Run());
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static double started;
        static void Step()
        {
            if (!running) return;
            if (started == 0) started = EditorApplication.timeSinceStartup;
            if (EditorApplication.timeSinceStartup - started > 600) { fails.Add("timeout"); Finish(); return; }
            if (!EditorApplication.isPlaying) return;
            GateInput.Tick();
            while (jobs.Count > 0)
            {
                var j = jobs.Peek();
                if (!j.MoveNext()) { jobs.Pop(); continue; }
                if (j.Current is IEnumerator inner) { jobs.Push(inner); continue; }
                break;
            }
            if (jobs.Count == 0) Finish();
        }
        static void Finish()
        {
            running = false; EditorApplication.update -= Step; GateInput.End(); Application.logMessageReceived -= OnLog;
            Log($"errors {errors}{(errors > 0 ? " first: " + firstError : "")}");
            Log(fails.Count == 0 ? "GATE PASSED" : "GATE FAILED: " + string.Join("; ", fails));
            File.WriteAllText(Out + "walkplay_day1.txt", log.ToString());
            Time.captureFramerate = 0;
            EditorApplication.isPlaying = false;
            EditorApplication.delayCall += () => EditorApplication.Exit(fails.Count == 0 && errors == 0 ? 0 : 1);
        }
        static IEnumerator Seconds(float s) { float t = Time.time + s; while (Time.time < t) yield return null; }
        static IEnumerator Frames(int n) { for (int i = 0; i < n; i++) yield return null; }

        static WalkPlayHost H;
        static IEnumerator Run()
        {
            float t = Time.realtimeSinceStartup;
            while ((H = Object.FindAnyObjectByType<WalkPlayHost>()) == null || H.Tune == null) { if (Time.realtimeSinceStartup - t > 90f) { fails.Add("host never hooked"); yield break; } yield return null; }
            yield return Seconds(1f);
            Time.captureFramerate = 60;
            GateInput.Begin(); yield return null; yield return GateInput.Click();
            Log($"bound: {H.Tune.All.Count} sliders ({H.Tune.Said}); body {(H.Anim && H.Anim.Body ? H.Anim.BodyName : "none")}; CAM-CLIP {(H.Camera.Clip != null ? "on" : "off")}; cursor {Cursor.lockState}; boulders {H.Boulders}");
            if (H.Tune.All.Count < 20) fails.Add("fewer than 20 sliders");
            if (!(H.Anim && H.Anim.Body)) fails.Add("no mannequin");
            yield return Overview();

            // walk each lane straight ahead, W for 7 s; the speed over the last 3 s, the snow under the feet, the steps heard
            var lanes = H.Course.Lanes;
            for (int k = 0; k < lanes.Count; k++)
            {
                yield return Walk(k, false, 7f, out var res); var r = (float[])res.Current;
                Log($"lane {k + 1} {lanes[k].Big} {lanes[k].Small}: walk {r[0]:0.00} m/s, walked {r[1]:0.0} m, loose {r[2] * 100f:0} cm, slope {r[3]:+0;-0;0} deg, stamina {r[4]:0}, steps {H.Sound.Steps - (int)r[5]} last '{H.Sound.LastStep}', state {H.State}");
                if (k == 4 || k == 2) yield return Shot($"walk_lane{k + 1}");
            }
            // the trail: the 70 cm lane again in the own track (the second pass), after the pass gap
            yield return Walk(2, false, 7f, out var r2a); var a = (float[])r2a.Current;
            yield return Seconds(H.MoveCopy.pack.passGap + 0.5f);
            yield return Walk(2, false, 7f, out var r2b); var b = (float[])r2b.Current;
            Log($"trail 70 cm: pass A {a[0]:0.00} m/s (loose {a[2] * 100f:0} cm), next pass in the own track {b[0]:0.00} m/s (loose {b[2] * 100f:0} cm, step '{H.Sound.LastStep}')");
            if (b[0] <= a[0] + 0.02f) fails.Add("the own track was not faster on the second pass");
            // run, stop
            yield return Walk(0, true, 5f, out var rr); var run = (float[])rr.Current;
            Log($"run on 10 cm: {run[0]:0.00} m/s, stamina {run[4]:0}, breath '{H.Sound.LastBreath}'");
            yield return StopTime("game");
            H.Feel.stopTimeS = 0.6f; yield return StopTime("stop time 0.6 s"); H.Feel.stopTimeS = -1f;
            // the ledge (no mantle in day 1): walk into the 0.6 m box
            yield return Walk(8, false, 8f, out var rl); var led = (float[])rl.Current;
            Log($"ledges lane: stopped at z {H.Player.transform.position.z:0.0} (first ledge face at z {WalkPlayCourse.LedgeZ[0]:0}), height {H.Player.transform.position.y:0.00} m: no mantle yet (day 2)");
            // loaded: 35 kg on the 35 cm lane: the effort breath
            yield return GateInput.Tap(Key.L); yield return GateInput.Tap(Key.L);
            yield return Walk(1, false, 7f, out var rb); var lo = (float[])rb.Current;
            Log($"35 cm with {H.Player.CarriedKg:0} kg: {lo[0]:0.00} m/s, breath '{H.Sound.LastBreath}'");
            yield return GateInput.Tap(Key.L);
            // the panel: open with the backquote, a still with it, one slider live (bob), closed again
            yield return GateInput.Tap(Key.Backquote);
            Log($"panel open {H.Tune.Open}, cursor {Cursor.lockState}, input {(H.Input.enabled ? "on" : "off")}");
            if (!H.Tune.Open) fails.Add("backquote did not open the panel");
            yield return Shot("panel");
            yield return GateInput.Tap(Key.Backquote); yield return GateInput.Click();
            Log($"panel closed {!H.Tune.Open}, cursor {Cursor.lockState}");
            Log("footstep clips: " + string.Join(", ", new[] { "crust", "deep", "ice", "packed", "snow" }.Select(s => $"{s} {(WalkPlaySound.Has("footstep_" + s) ? "real" : "pitched")}")) + $"; effort_breath {(WalkPlaySound.Has("effort_breath") ? "real" : "cold_breath stand-in")}");
        }

        // walk lane k from its start for s seconds; result: speed (last 3 s), walked m, loose, slope, stamina, steps before
        static IEnumerator Walk(int k, bool run, float s, out IEnumerator<object> result)
        {
            var box = new Box(); result = box; return WalkJob(k, run, s, box);
        }
        sealed class Box : IEnumerator<object> { public object Current { get; set; } public bool MoveNext() => false; public void Reset() { } public void Dispose() { } }
        static IEnumerator WalkJob(int k, bool run, float s, Box box)
        {
            yield return GateInput.Tap(k == 9 ? Key.Digit0 : Key.Digit1 + k); yield return Seconds(0.5f);
            int steps0 = H.Sound.Steps; var p0 = H.Player.transform.position;
            if (run) GateInput.Hold(Key.LeftShift, true);
            GateInput.Hold(Key.W, true);
            yield return Seconds(s - 3f); var pa = H.Player.transform.position; float ta = Time.time;
            yield return Seconds(3f);
            var pb = H.Player.transform.position; float v = Vector3.Distance(Flat(pa), Flat(pb)) / Mathf.Max(0.01f, Time.time - ta);
            var r = new float[] { v, Vector3.Distance(Flat(p0), Flat(pb)), H.Body.Loose, H.Body.SlopeDeg, H.Body.Stamina, steps0 };
            GateInput.Hold(Key.W, false); GateInput.Hold(Key.LeftShift, false);
            yield return Seconds(0.6f);
            box.Current = r;
        }
        static Vector3 Flat(Vector3 v) { v.y = 0f; return v; }

        static IEnumerator StopTime(string what)
        {
            yield return GateInput.Tap(Key.Digit1); yield return Seconds(0.4f);
            GateInput.Hold(Key.W, true); yield return Seconds(3f);
            float v0 = H.Player.FlatVelocity.magnitude; GateInput.Hold(Key.W, false); float t0 = Time.time;
            while (H.Player.FlatVelocity.magnitude > 0.05f && Time.time - t0 < 4f) yield return null;
            Log($"stop from {v0:0.00} m/s ({what}): {Time.time - t0:0.00} s");
        }

        static IEnumerator Shot(string name)
        {
            yield return Frames(2);
            var tex = ScreenCapture.CaptureScreenshotAsTexture(); if (!tex) { Log("no still " + name); yield break; }
            File.WriteAllBytes(Out + $"walkplay_{name}.png", tex.EncodeToPNG()); Object.DestroyImmediate(tex);
            Log($"still reports/walkplay/walkplay_{name}.png");
        }

        // the whole course from above the run-up
        static IEnumerator Overview()
        {
            yield return null;
            var lanes = H.Course.Lanes; float midX = lanes[lanes.Count - 1].X * 0.5f;
            var go = new GameObject("Overview cam"); var cam = go.AddComponent<Camera>(); cam.CopyFrom(H.Camera.Cam); cam.fieldOfView = 60f; cam.farClipPlane = 800f;
            // from beyond the far end, looking back at the starts (the downhill tops stand behind the lanes)
            go.transform.position = new Vector3(midX, 30f, WalkPlayCourse.Len + 34f); go.transform.LookAt(new Vector3(midX, 0f, 14f));
            const int W = 1600, Ht = 900;
            var rt = RenderTexture.GetTemporary(W, Ht, 24); cam.targetTexture = rt; cam.Render(); cam.targetTexture = null;
            var prev = RenderTexture.active; RenderTexture.active = rt;
            var tex = new Texture2D(W, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, W, Ht), 0, 0); tex.Apply();
            RenderTexture.active = prev; RenderTexture.ReleaseTemporary(rt); Object.Destroy(go);
            File.WriteAllBytes(Out + "walkplay_course.png", tex.EncodeToPNG()); Object.Destroy(tex);
            Log("still reports/walkplay/walkplay_course.png");
        }
    }
}
