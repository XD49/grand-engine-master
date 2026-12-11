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
    // FLAME LOOK sheet (Coder 4): each fire size (Ember, Small, Steady, Big) x day / night / blizzard, from 3 m and from 10 m, in the
    // real Survival_Fire scene. Each fire is a real Burn (its pieces, coals and kW set, then one tiny rules step so its size class,
    // smoke and steam are the rules' own), shown through FireView exactly as FireRig shows it. One fire on at a time, far from the
    // scene's own fire. Also logs the view's cost: ms per Show and bytes allocated per Show.
    //   -executeMethod GE.Survival.FireScene.EditorTools.FlameSheet.Run   [-flameTag name]   stills in reports/playtest/2026-12-11_flame/<tag>/
    public static class FlameSheet
    {
        static string stills;
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static int errors; static string firstError = "";
        static double t0;

        public static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("FLAMESHEET: stop Play first"); return; }
            var args = System.Environment.GetCommandLineArgs(); int k = System.Array.IndexOf(args, "-flameTag");
            stills = "../reports/playtest/2026-12-11_flame/" + (k >= 0 && k + 1 < args.Length ? args[k + 1] : "sheet") + "/";
            running = true; errors = 0; firstError = "";
            System.IO.Directory.CreateDirectory(stills);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(FireSceneTools.ScenePath);
            jobs.Clear(); jobs.Push(Sheet()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void OnLog(string msg, string stack, LogType type)
        {
            if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert) return;
            errors++; if (firstError == "") firstError = msg + " | " + (stack ?? "").Split('\n')[0];
        }
        static void Done(int code)
        {
            running = false; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog; Time.captureDeltaTime = 0f;
            bool ok = code == 0 && errors == 0;
            Debug.Log($"FLAMESHEET errors logged: {errors}" + (errors > 0 ? " (first: " + firstError + ")" : ""));
            Debug.Log(ok ? "FLAMESHEET DONE" : "FLAMESHEET FAILED");
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1); else EditorApplication.isPlaying = false;
        }
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 900) { Debug.Log("FLAMESHEET timeout"); Done(1); return; }
            if (!EditorApplication.isPlaying || jobs.Count == 0) return;
            try { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) jobs.Push(inner); } else { jobs.Pop(); if (jobs.Count == 0) Done(0); } }
            catch (System.Exception e) { Debug.Log("FLAMESHEET exception: " + e); Done(1); }
        }

        // a fire of each size, as the rules hold it: pieces (kg, cm, wet, lit), coals, output
        static Burn Fire(string size, Vector2 xz)
        {
            var b = new Burn(xz);
            void Put(int n, float kg, float cm) { for (int i = 0; i < n; i++) b.Pieces.Add(new FuelPiece { Kg = kg, Cm = cm, Water = kg * 0.05f, Lit = true }); }
            switch (size)
            {
                case "1_ember": b.Kw = 1.2f; b.CoalsKg = 0.45f; break;                          // a bed of coals, no wood
                case "2_small": b.Kw = 5f; b.CoalsKg = 0.25f; Put(3, 0.5f, 4f); break;          // three sticks
                case "3_steady": b.Kw = 14f; b.CoalsKg = 0.6f; Put(5, 1.2f, 7f); break;         // five split logs
                default: b.Kw = 30f; b.CoalsKg = 1.0f; Put(7, 2f, 9f); break;                  // seven logs
            }
            return b;
        }
        static readonly string[] Sizes = { "1_ember", "2_small", "3_steady", "4_big" };

        static IEnumerator Sheet()
        {
            float give = Time.realtimeSinceStartup + 120f;
            FireRig r = null;
            while ((r == null || !r.Ready) && Time.realtimeSinceStartup < give) { r = Object.FindAnyObjectByType<FireRig>(); yield return null; }
            if (r == null || !r.Ready) { Debug.Log("FLAMESHEET the scene never got ready"); Done(1); yield break; }
            Time.captureDeltaTime = 1f / 60f;
            var one = r.One; var g = one.Valley.Ground; var v = one.Valley; var cam = v.Camera.Cam; var B = r.B;
            one.Clock.Paused = true; r.InputOn = false; r.SceneS = 0f;
            foreach (var f in r.Fires) f.V.gameObject.SetActive(false);
            // the flattest spot 25-45 m from the scene's fire (its light must not reach it; a drift behind hides the flame)
            var fire0 = r.FirePos(r.Fires[0]); var at = fire0 + new Vector3(0f, 0f, 30f); float best = float.MaxValue;
            for (float rad = 25f; rad <= 45f; rad += 5f) for (float ang = 0f; ang < 360f; ang += 20f)
            {
                var o = fire0 + Quaternion.Euler(0f, ang, 0f) * Vector3.forward * rad; float lo = float.MaxValue, hi = float.MinValue;
                if (o.x < g.Origin.x + 15f || o.x > g.Origin.x + g.SizeX - 15f || o.z < g.Origin.y + 20f || o.z > g.Origin.y + g.SizeZ - 15f) continue; // on the drawn ground, with room for the 10 m view
                for (float x = -3f; x <= 3f; x += 1f) for (float z = -11f; z <= 3f; z += 1f) { float h = g.SurfaceHeight(o.x + x, o.z + z); lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h); }
                if (hi - lo < best) { best = hi - lo; at = o; }
            }
            at.y = g.SurfaceHeight(at.x, at.z); var xz = new Vector2(at.x, at.z);
            v.Player.Place(at + new Vector3(0f, 0f, -40f), 0f);
            Debug.Log($"FLAMESHEET spot {at}, bump {best:0.00} m; the grid {g.Origin} + {g.SizeX:0} x {g.SizeZ:0} m, the scene fire {fire0}");
            // a view with nothing (a post, the tree) between the 10 m camera and the fire
            var yaw = Quaternion.identity;
            for (int a = 0; a < 12; a++) { var q = Quaternion.Euler(0f, a * 30f, 0f); if (!Physics.Linecast(at + q * new Vector3(0f, 1.7f, -10f), at + Vector3.up * 0.5f)) { yaw = q; break; } }
            var root = new GameObject("Flame sheet").transform;
            var views = new FireView[Sizes.Length]; var fires = new Burn[Sizes.Length];
            for (int k = 0; k < Sizes.Length; k++) { views[k] = FireView.Make(root, r.Settings, Sizes[k]); fires[k] = Fire(Sizes[k], xz); views[k].gameObject.SetActive(false); }
            FireView.Eye = cam; v.Camera.enabled = false;
            float day = DayClock.DayS(one.DaySettings.clock), night = DayClock.NightS(one.DaySettings.clock);
            var sw = new System.Diagnostics.Stopwatch(); long bytes = 0; int calls = 0, timed = 0;
            foreach (var (when, T, kind) in new[] { ("day", day * 0.5f, WeatherKind.Calm), ("night", day + night * 0.5f, WeatherKind.Calm), ("blizzard", day * 0.5f, WeatherKind.Blizzard) })
            {
                one.Snow.SetWeatherNow(kind); one.Clock.Set(T);
                for (int k = 0; k < Sizes.Length; k++)
                {
                    views[k].gameObject.SetActive(true);
                    var fw = new FireWeather(one.Snow.Weather.WindMs, 0.3f);
                    for (int f = 0; f < 150; f++)   // 2.5 s: the smoke and sparks fill in
                    {
                        var b = fires[k]; float kw = b.Kw, coals = b.CoalsKg; b.Step(B, 1e-4f, fw); b.Kw = kw; b.CoalsKg = coals; // the rules' size, smoke and steam; held still
                        float wet = 0f, kg = b.WoodKg; foreach (var p in b.Pieces) wet += p.Wet * p.Kg; wet = kg > 0f ? wet / kg : 0f;
                        var look = b.Looks(B);
                        long a0 = System.GC.GetAllocatedBytesForCurrentThread(); sw.Start();
                        views[k].Show(look, b.Kw, b.Pieces.Count, wet, kg, at, one.Snow.WindToward, b.WindAtFire, Time.deltaTime, b.LitCount, b.Fading, b.WaterKg);
                        sw.Stop(); timed++; if (f > 10) { bytes += System.GC.GetAllocatedBytesForCurrentThread() - a0; calls++; }
                        yield return null;
                    }
                    Shot($"{Sizes[k]}_{when}_03m", at + yaw * new Vector3(0f, 1.6f, -3f), at + new Vector3(0f, 0.55f, 0f), cam);
                    Shot($"{Sizes[k]}_{when}_10m", at + yaw * new Vector3(0f, 1.7f, -10f), at + new Vector3(0f, 0.7f, 0f), cam);
                    Debug.Log($"FLAMESHEET {Sizes[k]} {when}: {fires[k].Size}, {fires[k].Kw:0.0} kW, flame {fires[k].Looks(B).FlameM:0.00} m, wind at the fire {fires[k].WindAtFire:0.0} m/s");
                    views[k].gameObject.SetActive(false);
                }
            }
            Debug.Log($"FLAMESHEET cost: FireView.Show {sw.Elapsed.TotalMilliseconds / Mathf.Max(1, timed):0.000} ms a call, {bytes / (float)Mathf.Max(1, calls):0} bytes allocated a call after the first 10 frames of each fire ({timed} calls)");
            v.Camera.enabled = true;
        }

        static void Shot(string name, Vector3 at, Vector3 lookAt, Camera cam)
        {
            cam.transform.position = at; cam.transform.LookAt(lookAt);
            const int Wd = 960, Ht = 540;
            var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            System.IO.File.WriteAllBytes(stills + name + ".png", tex.EncodeToPNG()); Object.DestroyImmediate(tex);
        }
    }
}
