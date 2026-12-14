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
    // COLD-1 tube proofs (Lead 12-13), windowed at 1280x720, in Survival_Cold1:
    //   (1) the fill's second draw (after the post) hides behind what is in front of it: the test wall's edge across the back
    //       (the real camera: it pulls in when a collider covers the head), a collider-less trunk right on the camera-to-tube line
    //       (on, then off as a control), and the body turned to face the camera; day and night, warmth 60
    //   (2) readability at the default camera (start pitch, the usual boom): warmth 100 / 60 / 30 / 10 by day, night and blizzard
    // Each still logs the tube's place on screen (pixels from the top left), for the pixel counts afterwards.
    // Output: PROBE_OUT (default Temp/Cold1Tube/). Unity.exe -projectPath . -executeMethod GE.Survival.FireScene.EditorTools.Cold1TubeProbe.RunAndQuit
    public static class Cold1TubeProbe
    {
        static string Dir => System.Environment.GetEnvironmentVariable("PROBE_OUT") ?? "Temp/Cold1Tube/";
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running, quit; static double t0; static int errors;
        static readonly List<string> results = new List<string>(); static string still;
        static OneRig O => Object.FindAnyObjectByType<OneRig>();
        static WoodFireRig R => Object.FindAnyObjectByType<WoodFireRig>();
        static ColdBodyFrost bf;

        [MenuItem("Survival/COLD-1 tube proofs (hidden behind things, fill at play distance)")]
        public static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("COLDTUBE: stop Play first"); return; }
            running = true; errors = 0; results.Clear(); still = null;
            System.IO.Directory.CreateDirectory(Dir); foreach (var f in System.IO.Directory.GetFiles(Dir, "*.png")) System.IO.File.Delete(f);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(ColdSceneTools.ScenePath);
            PlayModeWindow.SetViewType(PlayModeWindow.PlayModeViewTypes.GameView);
            PlayModeWindow.SetCustomRenderingResolution(1280, 720, "Cold1Tube 1280x720");
            jobs.Clear(); jobs.Push(Gate()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        public static void RunAndQuit() { quit = true; Run(); }
        static void OnLog(string msg, string stack, LogType type) { if (type == LogType.Error || type == LogType.Exception) { errors++; if (errors < 6) results.Add("error: " + msg); } }
        static void Log(string s) { results.Add(s); Debug.Log("COLDTUBE " + s); }
        static void Done(string why)
        {
            running = false; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog; Time.captureDeltaTime = 0f;
            try { System.IO.File.WriteAllText(Dir + "results.txt", string.Join("\n", results) + $"\ndone ({why}), errors {errors}"); } catch { }
            Debug.Log($"COLDTUBE done ({why}), errors {errors}\n" + string.Join("\n", results));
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
        static IEnumerator Shot(string name)
        {
            yield return Frames(4);
            var cam = O.Valley.Camera.Cam; string at = "off";
            if (bf && bf.Tube && bf.Tube.gameObject.activeInHierarchy)
            {
                var a = cam.WorldToScreenPoint(bf.Tube.TransformPoint(Vector3.up)); var b = cam.WorldToScreenPoint(bf.Tube.TransformPoint(Vector3.down));
                at = $"{a.x / cam.pixelWidth:0.0000},{1f - a.y / cam.pixelHeight:0.0000},{b.x / cam.pixelWidth:0.0000},{1f - b.y / cam.pixelHeight:0.0000},{a.z:0.00}";
            }
            still = name; while (still != null) yield return null; Log($"still {name} tube {at} screen {Screen.width}x{Screen.height}");
        }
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
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        static float Yaw(Vector3 d) => Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
        // the player at `at` facing `face`; the camera's yaw `camYaw` at its start pitch (the default view)
        static IEnumerator Stand(Vector3 at, float face, float camYaw)
        {
            at.y = O.Valley.Ground.SurfaceHeight(at.x, at.z); O.Move.Place(at, face); var c = O.Valley.Camera; c.ResetView(camYaw); yield return Frames(10);
        }
        static bool Covered(Collider by)
        {
            var cam = O.Valley.Camera.Cam.transform.position; var tp = bf.Tube.position; var d = tp - cam;
            return by.Raycast(new Ray(cam, d.normalized), out _, d.magnitude);
        }

        static IEnumerator Gate()
        {
            float give = Time.realtimeSinceStartup + 120f; ColdScene cs = null;
            while (Time.realtimeSinceStartup < give && (!O || !O.Ready || !R || !R.Ready || (cs = R.GetComponent<ColdScene>()) == null || !cs.Done)) yield return null;
            var o = O; var rig = R; if (cs == null || !cs.Done) { Log("STUCK scene not ready"); yield break; }
            var cb = rig.GetComponent<ColdBody>(); if (!rig.GetComponent<Grabber>()) rig.gameObject.AddComponent<Grabber>();
            Time.captureDeltaTime = 1f / 30f; yield return Frames(30);
            var ds = o.DaySettings.clock; var snow = o.Snow; var look = LookTest.I;
            float night = DayClock.DayS(ds) + ds.turnMin * 60f + 60f, noon = DayClock.DayS(ds) * 0.5f;
            cb.Hold = true; cb.Warmth = 60f;
            float give2 = Time.realtimeSinceStartup + 20f; while (Time.realtimeSinceStartup < give2 && (!bf || bf.Log == "")) { yield return null; bf = Object.FindAnyObjectByType<ColdBodyFrost>(); }
            if (bf) bf.tubeOn = true; // the tube is off by default since NIGHT1-TOUCH; this probe measures it
            if (!bf || !bf.Tube) { Log("STUCK no ColdBodyFrost tube"); yield break; }
            var wall = snow.WallCollider; if (!wall) { Log("STUCK no test wall"); yield break; }
            var camp = rig.CampAt; var wc = Flat(wall.transform.position); var n = Flat(wall.transform.forward).normalized; var along = Flat(wall.transform.right).normalized;
            float halfL = wall.transform.lossyScale.x * 0.5f; if (Vector3.Dot(Flat(camp) - wc, n) > 0f) n = -n;
            var open = wc + n * 12f + along * (halfL + 8f);
            float ice = cb.iceAtFullCover; cb.iceAtFullCover = 0f;

            foreach (var (tag, clk, lookOn) in new[] { ("day", noon, false), ("night", night, true) })
            {
                o.Clock.Set(clk); o.Clock.Paused = true; snow.SetWeatherNow(WeatherKind.Calm); if (look) look.Set(lookOn); yield return Frames(90);
                cb.Warmth = 60f;

                // (1a) the wall's edge across the back: the player 1 m out from the wall, facing away; walk out along it until the tube is just covered
                float face = Yaw(n), best = -1f;
                for (float lat = 0f; lat <= halfL + 1.5f; lat += 0.1f)
                {
                    yield return Stand(wc + n * 1.0f + along * lat, face, face); yield return Frames(4);
                    if (Covered(wall)) best = lat;
                }
                if (best < 0f) Log($"(1a) {tag}: the camera never had the wall between it and the tube (it pulls in)");
                else
                {
                    yield return Stand(wc + n * 1.0f + along * best, face, face); yield return Frames(15);
                    Log($"(1a) {tag}: the wall covers the tube out to {best:0.0} m along (half length {halfL:0.0}); covered now {Covered(wall)}");
                    yield return Shot($"hide_{tag}_wall_edge");
                    yield return Stand(wc + n * 1.0f + along * (best + 0.5f), face, face); yield return Frames(15); yield return Shot($"hide_{tag}_wall_edge_past");
                }

                // (1b) a trunk (no collider, so the camera keeps its place) right on the camera-to-tube line, 1.2 m behind the body
                yield return Stand(open, 0f, 0f); yield return Frames(15);
                var camP = o.Valley.Camera.Cam.transform.position; var tp = bf.Tube.position; var onLine = Vector3.Lerp(tp, camP, Mathf.Min(1.2f, (camP - tp).magnitude * 0.5f) / (camP - tp).magnitude);
                var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder); trunk.name = "probe trunk (no collider)"; Object.Destroy(trunk.GetComponent<Collider>());
                trunk.transform.position = new Vector3(onLine.x, o.Valley.Ground.SurfaceHeight(onLine.x, onLine.z) + 2f, onLine.z); trunk.transform.localScale = new Vector3(0.3f, 2f, 0.3f);
                var wr = wall.GetComponent<Renderer>(); if (wr) trunk.GetComponent<Renderer>().sharedMaterial = wr.sharedMaterial;
                yield return Frames(6); yield return Shot($"hide_{tag}_trunk_on"); trunk.SetActive(false); yield return Frames(4); yield return Shot($"hide_{tag}_trunk_off"); Object.Destroy(trunk);

                // (1c) the body facing the camera
                // (WalkerInput turns the body to the camera's yaw every frame, so in play the camera never sees the front; off for this still)
                var wi = Object.FindAnyObjectByType<WalkerInput>(); if (wi) wi.enabled = false;
                yield return Stand(open, 0f, 0f); yield return Frames(15); for (int k = 0; k < 40; k++) { O.Valley.Camera.ResetView(O.Valley.Player.transform.eulerAngles.y + 180f); yield return null; }
                Log($"(1c) {tag}: body yaw {O.Valley.Player.transform.eulerAngles.y:0}, camera yaw {O.Valley.Camera.Yaw:0}");
                yield return Shot($"hide_{tag}_facing_camera"); if (wi) wi.enabled = true;
            }

            // (2) readability at the default camera, from behind, in the open
            foreach (var (tag, clk, wx, lookOn) in new[] { ("day", noon, WeatherKind.Calm, false), ("night", night, WeatherKind.Calm, true), ("blizzard", noon, WeatherKind.Blizzard, false) })
            {
                o.Clock.Set(clk); snow.SetWeatherNow(wx); if (look) look.Set(lookOn); yield return Frames(90);
                foreach (float wv in new[] { 100f, 60f, 30f, 10f })
                {
                    cb.Warmth = wv; yield return Stand(open, 0f, 0f); yield return Frames(25);
                    yield return Shot($"read_{tag}_{wv:000}");
                }
            }
            cb.iceAtFullCover = ice; if (look) look.Set(false); cb.Hold = false; o.Clock.Paused = false;
        }
    }
}
