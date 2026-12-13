using System.Collections;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Fire;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // COLD-1 body frost v05 stills, windowed, from the play camera behind the body: the game number 10 / 30 / 60 / 100 % (Art's sheet
    // columns) by day, and at night with the look test and the flashlight on; the screen's ice overlay off (the body is the subject).
    // Output: PROBE_OUT (default Temp/Cold1Frost/). about 2 min.
    //   Unity.exe -projectPath . -executeMethod GE.Survival.FireScene.EditorTools.Cold1FrostProbe.RunAndQuit -logFile frost.log
    public static class Cold1FrostProbe
    {
        static string Dir => System.Environment.GetEnvironmentVariable("PROBE_OUT") ?? "Temp/Cold1Frost/";
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running, quit; static double t0; static int errors;
        static readonly List<string> results = new List<string>(); static string still; static Grabber grab;
        static OneRig O => Object.FindAnyObjectByType<OneRig>();
        static WoodFireRig R => Object.FindAnyObjectByType<WoodFireRig>();

        [MenuItem("Survival/COLD-1 body frost stills (v05)")]
        public static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("COLDFROST: stop Play first"); return; }
            running = true; errors = 0; fails = 0; results.Clear(); still = null;
            System.IO.Directory.CreateDirectory(Dir); foreach (var f in System.IO.Directory.GetFiles(Dir, "*.png")) System.IO.File.Delete(f);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(ColdSceneTools.ScenePath);
            jobs.Clear(); jobs.Push(Gate()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        public static void RunAndQuit() { quit = true; Run(); }
        static void OnLog(string msg, string stack, LogType type) { if (type == LogType.Error || type == LogType.Exception) { errors++; if (errors < 6) results.Add("error: " + msg); } }
        static void Log(string s) { results.Add(s); Debug.Log("COLDFROST " + s); }
        static void Done(string why)
        {
            running = false; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog; Time.captureDeltaTime = 0f;
            try { System.IO.File.WriteAllText(Dir + "results.txt", string.Join("\n", results) + $"\ndone ({why}), errors {errors}"); } catch { }
            Debug.Log($"COLDFROST done ({why}), errors {errors}, fails {fails}: {(errors == 0 && fails == 0 && why == "done" ? "PASS" : "FAIL")}\n" + string.Join("\n", results));
            EditorApplication.isPlaying = false;
            if (quit) EditorApplication.delayCall += () => EditorApplication.Exit(errors == 0 && fails == 0 && why == "done" ? 0 : 1);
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
            System.IO.File.WriteAllBytes(Dir + still + ".png", shot.EncodeToPNG()); BodyColour(shot, still); Object.DestroyImmediate(shot); still = null;
        }
        // the body's mean colour (the middle of the frame, where the body stands seen from behind); with no frost on (_000, settle)
        // a cyan-ish mean is the one-off flat cyan body seen on 13 Dec: a FAIL
        static int fails;
        static void BodyColour(Texture2D t, string name)
        {
            int x0 = (int)(t.width * 0.30f), x1 = (int)(t.width * 0.64f), y0 = (int)(t.height * 0.06f), y1 = (int)(t.height * 0.64f);
            var px = t.GetPixels(x0, y0, x1 - x0, y1 - y0); double r = 0, g = 0, b = 0; foreach (var c in px) { r += c.r; g += c.g; b += c.b; }
            r /= px.Length; g /= px.Length; b /= px.Length;
            bool cyan = g > r * 1.3 && b > r * 1.3 && (g + b) * 0.5 > 0.25;
            bool check = name.Contains("_000") || name.Contains("settle");
            Log($"{name}: body mean colour {r:0.000} {g:0.000} {b:0.000}{(check ? (cyan ? " FAIL cyan body" : " ok (not cyan)") : "")}");
            if (check && cyan) fails++;
        }
        public sealed class Grabber : MonoBehaviour
        {
            void OnEnable() => StartCoroutine(Loop());
            IEnumerator Loop() { var w = new WaitForEndOfFrame(); while (true) { yield return w; EndOfFrame(); } }
        }
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        static IEnumerator Stand(Vector3 at, Vector3 look, float pitch)
        {
            at.y = O.Valley.Ground.SurfaceHeight(at.x, at.z); var d = Flat(look - at); float yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            O.Move.Place(at, yaw); var c = O.Valley.Camera; c.Yaw = yaw; c.Pitch = pitch; yield return Frames(8);
        }

        static IEnumerator Gate()
        {
            float give = Time.realtimeSinceStartup + 120f; ColdScene cs = null;
            while (Time.realtimeSinceStartup < give && (!O || !O.Ready || !R || !R.Ready || (cs = R.GetComponent<ColdScene>()) == null || !cs.Done)) yield return null;
            var o = O; var rig = R; if (cs == null || !cs.Done) { Log("STUCK scene not ready"); yield break; }
            var cb = rig.GetComponent<ColdBody>(); if (!grab) grab = rig.gameObject.AddComponent<Grabber>();
            Time.captureDeltaTime = 1f / 30f; yield return Frames(30);
            var ds = o.DaySettings.clock; var snow = o.Snow; var look = LookTest.I;
            var t = cs.WindToward3; var camp = rig.CampAt; var side = Vector3.Cross(Vector3.up, t);
            float night = DayClock.DayS(ds) + ds.turnMin * 60f + 60f, noon = DayClock.DayS(ds) * 0.5f;
            o.Clock.Paused = true; snow.SetWeatherNow(WeatherKind.Calm); cb.Hold = true; cb.Warmth = 100f;
            var bf = Object.FindAnyObjectByType<ColdBodyFrost>();
            float give2 = Time.realtimeSinceStartup + 20f; while (Time.realtimeSinceStartup < give2 && (!bf || bf.Log == "")) { yield return null; bf = Object.FindAnyObjectByType<ColdBodyFrost>(); }
            if (!bf) { Log("STUCK no ColdBodyFrost (mannequin off?)"); yield break; }
            Log("body: " + bf.Log);
            float iceS = cb.iceAtFullCover; cb.iceAtFullCover = 0f;
            var spot = camp - side * 6f; var ahead = spot - side * 10f;
            int shots = 0;
            foreach (var (tag, clk, lookOn) in new[] { ("day", noon, false), ("night", night, true) })
            {
                o.Clock.Set(clk); if (look) { look.Flashlight = lookOn; look.Set(lookOn); } yield return Frames(90);
                if (lookOn)
                {
                    // the body's look right after the look test turns on, and once its lights have settled (frost off)
                    bf.GameFOverride = 0f; cb.Warmth = 100f; yield return Stand(spot, ahead, 10f); yield return Frames(25);
                    Log($"{tag} settle 0: {(look ? look.Report(o.Valley.Camera.Cam) : "")}"); yield return Shot($"frost_{tag}_settle0");
                    yield return Frames(400); Log($"{tag} settle 400: {(look ? look.Report(o.Valley.Camera.Cam) : "")}"); yield return Shot($"frost_{tag}_settle400");
                }
                foreach (float f in new[] { 0f, 0.1f, 0.3f, 0.6f, 1f, 0f })
                {
                    bf.GameFOverride = f; cb.Warmth = Mathf.Max(1f, 100f * (1f - f));
                    yield return Stand(spot, ahead, 10f); yield return Frames(25);
                    Log($"{tag} {f * 100f:0}%: game {bf.GameF:0.00} -> shader {bf.S:0.000}");
                    yield return Shot($"frost_{tag}_{f * 100f:000}" + (shots++ == 5 ? "_again" : "")); if (shots == 6) shots = 0;
                }
            }
            bf.GameFOverride = null; cb.iceAtFullCover = iceS;
            if (look) { look.Flashlight = false; look.Set(false); } cb.Hold = false; o.Clock.Paused = false;
        }
    }
}
