using System.Collections;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Move;
using GE.Survival.Snow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // MOVE-LOAD: the unedited video. In Survival_Fire: a steady 15 m/s wind at the body; walk 20 m into it, turn, walk back;
    // then fell the dead tree, pick up a log and three branches and walk the same line again. Frames at 10 a second of real time
    // (the video plays at real speed), the HUD's move line burnt in as the caption. Every line logged starts MOVELOAD.
    //   -executeMethod GE.Survival.FireScene.EditorTools.MoveLoadVideo.Make
    public static class MoveLoadVideo
    {
        const string Frames = "Logs/moveload_frames/";
        static IEnumerator job; static bool running; static double t0; static int errors; static string firstError = "";
        static float keepStart, keepRise; static FireSceneSettings keepSet;

        [MenuItem("Survival/MOVE-LOAD video (wind + load walk)")]
        public static void Make()
        {
            System.IO.Directory.CreateDirectory(Frames); foreach (var f in System.IO.Directory.GetFiles(Frames)) System.IO.File.Delete(f);
            n = 0; caps.Clear(); lastCap = ""; errors = 0; firstError = "";
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(FireSceneTools.ScenePath);
            job = Run(); running = true; t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void OnLog(string msg, string stack, LogType type)
        {
            if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert) return;
            errors++; if (firstError == "") firstError = msg;
        }
        static void Done(string how)
        {
            running = false; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog;
            if (keepSet != null) { keepSet.windStartMs = keepStart; keepSet.windRiseToMs = keepRise; keepSet = null; }
            var sb = new System.Text.StringBuilder(); foreach (var c in caps) sb.Append(c).Append('\n');
            System.IO.File.WriteAllText(Frames + "captions.txt", sb.ToString());
            Debug.Log($"MOVELOAD {how}: {n} frames, errors logged {errors}" + (errors > 0 ? " (first: " + firstError + ")" : ""));
            if (Application.isBatchMode) EditorApplication.Exit(how == "done" && errors == 0 ? 0 : 1); else EditorApplication.isPlaying = false;
        }
        static readonly Stack<IEnumerator> stack = new Stack<IEnumerator>();
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 900) { Done("timeout"); return; }
            if (!EditorApplication.isPlaying) return;
            if (stack.Count == 0) stack.Push(job);
            try { var top = stack.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) stack.Push(inner); } else { stack.Pop(); if (stack.Count == 0) Done("done"); } }
            catch (System.Exception e) { Debug.Log("MOVELOAD exception " + e); Done("failed"); }
        }

        static FireRig R => Object.FindAnyObjectByType<FireRig>();
        static int n; static readonly List<string> caps = new List<string>(); static string lastCap = ""; static float nextGrab;
        static void Grab(string cap)
        {
            var cam = R.One.Valley.Camera.Cam; const int Wd = 1280, Ht = 720;
            var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            System.IO.File.WriteAllBytes($"{Frames}f{n:00000}.jpg", tex.EncodeToJPG(85)); Object.DestroyImmediate(tex);
            if (cap != lastCap) { caps.Add(n + "\t" + cap); lastCap = cap; }
            n++;
        }
        static Vector3 On(FireRig r, Vector2 p) => new Vector3(p.x, r.One.Valley.Ground.SurfaceHeight(p.x, p.y), p.y);

        // drive the body along the points, a frame every 0.1 s of real time, the caption from the walker's own move line
        static IEnumerator Walk(FireRig r, string what, Vector3[] pts)
        {
            var one = r.One; var w = one.Valley.Player; var snow = one.Snow;
            var run = one.Move.Drive(what, pts, false, 120f); nextGrab = 0f; float sum = 0f; int k = 0; string cap = "";
            float give = Time.realtimeSinceStartup + 120f;
            while (one.Move.Driving && Time.realtimeSinceStartup < give)
            {
                float now = Time.realtimeSinceStartup;
                if (now >= nextGrab)
                {
                    var b = one.Move.PlayerBody; float sp = w.FlatVelocity.magnitude; sum += sp; k++;
                    if (k % 5 == 1) // the words change twice a second, so they can be read
                        cap = $"{what}: {(b.Headwind >= 0f ? "headwind" : "tailwind")} {Mathf.Abs(b.Headwind):0} m/s, {sp:0.00} m/s   {w.MoveNote}{(w.CarriedKg > 0f ? $"  ({w.CarriedKg:0.0} kg)" : "")}";
                    Grab(cap); nextGrab = (nextGrab == 0f ? now : nextGrab) + 0.1f;
                }
                yield return null;
            }
            one.Move.StopDriving(); one.FixedValley.Input.enabled = false;
            Debug.Log($"MOVELOAD {what}: {run.Dist:0.0} m in {run.Time:0.0} s = {run.Dist / Mathf.Max(0.01f, run.Time):0.00} m/s, carried {w.CarriedKg:0.0} kg, last line {w.MoveNote}");
        }
        static IEnumerator Hold(FireRig r, string cap, float s) { float until = Time.realtimeSinceStartup + s; nextGrab = 0f; while (Time.realtimeSinceStartup < until) { float now = Time.realtimeSinceStartup; if (now >= nextGrab) { Grab(cap); nextGrab = (nextGrab == 0f ? now : nextGrab) + 0.1f; } yield return null; } }

        static IEnumerator Run()
        {
            float give = Time.realtimeSinceStartup + 120f;
            while ((R == null || !R.Ready) && Time.realtimeSinceStartup < give) yield return null;
            var r = R; if (r == null || !r.Ready) { Debug.Log("MOVELOAD the scene never got ready"); yield break; }
            var one = r.One; var snow = one.Snow; var v = one.Valley; var set = r.Settings;
            r.InputOn = false; one.InputOn = false; one.FixedValley.Input.enabled = false; snow.TimeScale = 1f;
            snow.SetWeatherNow(WeatherKind.Calm); snow.WindDeg = 0f; // the wind blows toward +z
            keepSet = set; keepStart = set.windStartMs; keepRise = set.windRiseToMs;

            // the line: 20 m along z, 7 m beside the dead tree (open snow), the far end downwind
            // (15-45 cm loose all along, under 1.5 m of rise; the nearest such line to the dead tree)
            var tree = new Vector2(r.TreeAt.x, r.TreeAt.z); var g = v.Ground; Vector2 a = tree + new Vector2(7f, 10f); float lineBest = 1e9f;
            for (float ox = -60f; ox <= 60f; ox += 3f) for (float oz = -60f; oz <= 60f; oz += 3f)
            {
                var c = tree + new Vector2(ox, oz); if ((c - tree).sqrMagnitude < 36f) continue; bool ok = true; float lo = 1e9f, hi = -1e9f;
                for (float t = -11f; t <= 11f && ok; t += 1f) { float x = c.x, z = c.y + t, l = g.LooseDepth(x, z), h = g.SurfaceHeight(x, z); ok = l >= 0.15f && l <= 0.45f; lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h); }
                if (!ok || hi - lo > 1.5f) continue; float d = (c - tree).magnitude; if (d < lineBest) { lineBest = d; a = c + new Vector2(0f, 10f); }
            }
            var bEnd = a - new Vector2(0f, 20f);
            Debug.Log($"MOVELOAD line {(lineBest < 1e8f ? $"on snow {lineBest:0} m from the tree" : "NOT FOUND, beside the tree")}: loose {g.LooseDepth(a.x, a.y - 10f) * 100f:0} cm at the middle");
            void Place(Vector2 p, float yaw) => one.Move.Place(On(r, p), yaw);
            Place(a, 180f); for (int k = 0; k < 10; k++) yield return null;
            // set the added wind so the body feels 15 m/s here (the wind grows with height; shelter counts)
            float add = 15f;
            for (int it = 0; it < 6; it++)
            {
                set.windStartMs = set.windRiseToMs = add; for (int k = 0; k < 6; k++) yield return null;
                float here = snow.Now.WindMs; add += 15f - here;
            }
            Debug.Log($"MOVELOAD wind at the body {snow.Now.WindMs:0.0} m/s (open {snow.Now.OpenWindMs:0.0}, shelter {snow.Now.Shelter:0.00}), added {add:0.0}; snow here {v.Player.SnowHere * 100f:0} cm");
            var pts = new[] { On(r, a), On(r, bEnd), On(r, a) };
            yield return Hold(r, "15 m/s wind blowing toward the camera's far side; empty hands", 1.5f);
            yield return Walk(r, "empty hands", pts);

            // fell the dead tree, then a log and three branches in the hands
            one.Move.Place(On(r, tree + new Vector2(1.6f, 0f)), -90f); for (int k = 0; k < 3; k++) yield return null;
            for (int k = 0; k < set.chopsToFell; k++) r.Chop();
            int logs = 0, branches = 0;
            foreach (var want in new[] { "log", "branch", "branch", "branch" })
            {
                FireRig.Lying best = null; float bd = 1e9f;
                foreach (var l in r.Wood) { if (l.Kind != want) continue; float d = Vector3.Distance(l.T.position, r.TreeAt); if (d < bd) { bd = d; best = l; } }
                if (best == null) continue;
                one.Move.Place(On(r, new Vector2(best.T.position.x + 0.5f, best.T.position.z)), -90f); yield return null;
                if (r.PickUp()) { if (want == "log") logs++; else branches++; }
            }
            yield return null; yield return null;
            Debug.Log($"MOVELOAD picked up {logs} log, {branches} branches: {v.Player.CarriedKg:0.00} kg in the hands");
            var off = new Vector2(3f, 0f); // fresh snow beside the first track (its packed trench would make this take faster)
            Place(a + off, 180f); for (int k = 0; k < 10; k++) yield return null;
            yield return Hold(r, $"the same walk with a log and three branches ({v.Player.CarriedKg:0.0} kg)", 1.5f);
            yield return Walk(r, "log + 3 branches", new[] { On(r, a + off), On(r, bEnd + off), On(r, a + off) });
        }
    }
}
