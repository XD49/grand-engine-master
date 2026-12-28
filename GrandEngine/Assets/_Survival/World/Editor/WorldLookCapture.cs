using System.Collections;
using System.Collections.Generic;
using GE.Survival.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.World.EditorTools
{
    // LOOK-WORLD capture (Lead 12-13, scratch): Survival_World as it is: the start view, toward the mountain (the highest ground
    // within 900 m), toward the lake, in the trees. The scene has one look (no weather, no clock), so one set. Logs its look numbers.
    public static class WorldLookCapture
    {
        static readonly string Dir = System.Environment.GetEnvironmentVariable("PROBE_OUT") ?? "../reports/playtest/2026-12-13_worldlook/";
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static double t0; static int errors, fails; static string ended;
        static readonly List<string> results = new List<string>(); static string still; static Grabber grab;
        static SurvivalWorld W => Object.FindAnyObjectByType<SurvivalWorld>();

        public static void RunAndQuit()
        {
            running = true; System.IO.Directory.CreateDirectory(Dir);
            Application.logMessageReceived += (m, s, t) => { if (t == LogType.Error || t == LogType.Exception) { errors++; if (errors < 4) results.Add("error: " + m); } };
            EditorSceneManager.OpenScene(WorldSceneTools.ScenePath);
            jobs.Push(Gate()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
            EditorApplication.update += Quit;
        }
        static void Quit() { if (running || EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode) return; EditorApplication.update -= Quit; EditorApplication.Exit(errors == 0 && fails == 0 && ended == "done" ? 0 : 1); }
        static void Log(string s) { if (s.StartsWith("STUCK") || s.Contains("FAIL")) fails++; results.Add(s); Debug.Log("WORLDLOOK " + s); }
        static void Done(string why)
        {
            running = false; ended = why; EditorApplication.update -= Step; Time.captureDeltaTime = 0f;
            results.Insert(0, $"WORLDLOOK done ({why}), errors {errors}, fails {fails}");
            try { System.IO.File.WriteAllText(Dir + "results.txt", string.Join("\n", results)); } catch { }
            Debug.Log(string.Join("\n", results)); EditorApplication.isPlaying = false;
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
        public sealed class Grabber : MonoBehaviour
        {
            void OnEnable() => StartCoroutine(Loop());
            IEnumerator Loop()
            {
                var w = new WaitForEndOfFrame();
                while (true) { yield return w; if (running && still != null) { var t = ScreenCapture.CaptureScreenshotAsTexture(); if (t) { System.IO.File.WriteAllBytes(Dir + still + ".png", t.EncodeToPNG()); Object.DestroyImmediate(t); still = null; } } }
            }
        }
        static float Yaw(Vector3 from, Vector3 to) { var d = to - from; return Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; }

        static IEnumerator View(SurvivalWorld w, string name, Vector3 at, float yaw, float pitch)
        {
            w.Player.Place(at, yaw); w.Camera.Yaw = yaw; w.Camera.Pitch = pitch;
            if (w.Stream) w.Stream.LoadNow(w.Player.transform.position, 72f);
            yield return Frames(90); yield return Shot(name);
        }

        static IEnumerator Gate()
        {
            float give = Time.realtimeSinceStartup + 240f;
            while (Time.realtimeSinceStartup < give && (!W || !W.Ready)) yield return null;
            var w = W; if (!w || !w.Ready) { Log("STUCK Survival_World not ready"); yield break; }
            if (!grab) grab = w.gameObject.AddComponent<Grabber>();
            Time.captureDeltaTime = 1f / 30f; yield return Frames(120);
            var s = w.Settings.look; var cam = Camera.main;
            Log($"look: sky {s.sky}, fog {s.fogStart:0}-{s.fogEnd:0} m (linear), ambient flat = sky x {s.ambient}, sun {s.sunColor} x {s.sunIntensity} at {s.sunAngles}, bloom {s.bloom}, exposure {s.exposure}, ACES; far clip {(cam ? cam.farClipPlane : 0f):0} m; no snowfall, no flakes, no clock, no weather");
            var g = w.Gen; var start = w.Player.transform.position; float yaw0 = w.Camera.Yaw;
            // the mountain: the highest raw ground on a 20 m grid within 900 m
            Vector3 top = start; float best = float.MinValue;
            for (float x = -900f; x <= 900f; x += 20f) for (float z = -900f; z <= 900f; z += 20f)
            { if (x * x + z * z > 900f * 900f) continue; float px = start.x + x, pz = start.z + z, h = g.Raw(px, pz); if (h > best) { best = h; top = new Vector3(px, h, pz); } }
            var lake = new Vector3(g.Row(g.LakeZ).C[g.LakeValley], g.LakeLevel, g.LakeZ);
            Log($"start {start}; mountain top {top} ({Vector3.Distance(start, top):0} m, {best - start.y:0} m above the start); lake middle {lake} ({Vector3.Distance(start, lake):0} m)");
            // a tree near the start: from the generator's own piece data
            Vector3 tree = start; float td = 1e9f;
            int cpx = Mathf.FloorToInt((start.x - g.Min) / g.PieceSize), cpz = Mathf.FloorToInt((start.z - g.Min) / g.PieceSize);
            for (int px = cpx - 1; px <= cpx + 1; px++) for (int pz = cpz - 1; pz <= cpz + 1; pz++)
            {
                if (px < 0 || pz < 0 || px >= g.Pieces || pz >= g.Pieces) continue;
                foreach (var t in g.MakePiece(px, pz).Things) if (t.Type == ThingType.Tree) { float d = Vector3.Distance(t.Pos, start); if (d > 6f && d < td) { td = d; tree = t.Pos; } }
            }
            yield return View(w, "1_start", start, yaw0, w.Camera.Pitch);
            yield return View(w, "2_toward_mountain", start, Yaw(start, top), 8f);
            yield return View(w, "3_toward_lake", start, Yaw(start, lake), 8f);
            if (td < 1e8f) { var stand = tree + (start - tree).normalized * 3f; yield return View(w, "4_in_the_trees", stand, Yaw(stand, tree), 6f); Log($"trees: stood 3 m off the tree at {tree} ({td:0} m from the start)"); }
            else Log("FAIL no tree in the 9 pieces round the start");
        }
    }
}
