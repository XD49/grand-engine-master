using System.Collections;
using System.Collections.Generic;
using GE.Survival.Fire;
using GE.Survival.One;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // JOB 4: a state sheet of the flame look. Seven fire views in a row on the snow, away from the scene's own fire, each fed the
    // values one state has in the fire rules (catching, steady, wind-torn, dying embers, wet, drowned, oil), shot one by one at
    // noon and at midnight. This is the LOOK for each state's inputs; the real fire reaching the states is the play-through video.
    //   -executeMethod GE.Survival.FireScene.EditorTools.FlameStatesTool.Sheet
    public static class FlameStatesTool
    {
        const string Stills = "../reports/playtest/2026-12-11_flamelook/";
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static int errors; static string firstError = "";
        static double t0;

        public static void Sheet()
        {
            running = true; errors = 0; firstError = "";
            System.IO.Directory.CreateDirectory(Stills);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(FireSceneTools.ScenePath);
            jobs.Clear(); jobs.Push(Run()); t0 = EditorApplication.timeSinceStartup;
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
            running = false; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog;
            bool ok = code == 0 && errors == 0;
            Debug.Log($"FLAME errors logged: {errors}" + (errors > 0 ? " (first: " + firstError + ")" : ""));
            Debug.Log(ok ? "FLAME SHEET DONE" : "FLAME SHEET FAILED");
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1); else EditorApplication.isPlaying = false;
        }
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 900) { Debug.Log("FLAME timeout"); Done(1); return; }
            if (!EditorApplication.isPlaying || jobs.Count == 0) return;
            try { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) jobs.Push(inner); } else jobs.Pop(); }
            catch (System.Exception e) { Debug.Log("FLAME exception: " + e); Done(1); }
        }

        struct State { public string Name; public Burn.Look L; public float Kw, Wet, WoodKg, WindMs, WaterKg; public int Pieces, Lit; public Fading F; }
        static State[] States()
        {
            return new[]
            {
                new State { Name = "1_catching",  L = new Burn.Look { FlameM = 0.18f, Glow = 0.1f, Smoke = 0.85f, Steam = 0.15f, Size = FireSize.Small }, Kw = 1.5f, Pieces = 5, Lit = 1, Wet = 0.3f, WoodKg = 3f },
                new State { Name = "2_steady",    L = new Burn.Look { FlameM = 0.75f, Glow = 0.8f, Smoke = 0.2f, Size = FireSize.Steady }, Kw = 12f, Pieces = 6, Lit = 5, Wet = 0.02f, WoodKg = 4f },
                new State { Name = "3_wind_torn", L = new Burn.Look { FlameM = 0.7f, Glow = 0.9f, Smoke = 0.25f, Size = FireSize.Steady }, Kw = 11f, Pieces = 6, Lit = 5, Wet = 0.02f, WoodKg = 4f, WindMs = 7f },
                new State { Name = "4_dying",     L = new Burn.Look { FlameM = 0.08f, Glow = 0.55f, Smoke = 0.15f, Size = FireSize.Ember }, Kw = 0.6f, Pieces = 2, Lit = 1, Wet = 0f, WoodKg = 0.5f },
                new State { Name = "5_wet",       L = new Burn.Look { FlameM = 0.35f, Glow = 0.4f, Smoke = 0.6f, Steam = 0.7f, Size = FireSize.Small }, Kw = 4f, Pieces = 5, Lit = 3, Wet = 0.5f, WoodKg = 3.5f },
                new State { Name = "6_drowned",   L = new Burn.Look { FlameM = 0f, Glow = 0f, Smoke = 0f, Steam = 0.8f, Size = FireSize.Dead }, Kw = 0f, Pieces = 4, Lit = 0, Wet = 0.8f, WoodKg = 2.5f, WaterKg = 1.5f, F = Fading.Drowning },
                new State { Name = "7_oil",       L = new Burn.Look { FlameM = 1.4f, Glow = 0.6f, Smoke = 1f, Soot = 1f, Size = FireSize.Big }, Kw = 40f, Pieces = 0, Lit = 0, Wet = 0f, WoodKg = 0f },
            };
        }

        static IEnumerator Run()
        {
            float give = Time.realtimeSinceStartup + 120f;
            FireRig r = null;
            while ((r == null || !r.Ready) && Time.realtimeSinceStartup < give) { r = Object.FindAnyObjectByType<FireRig>(); yield return null; }
            if (r == null || !r.Ready) { Debug.Log("FLAME the scene never got ready"); Done(1); yield break; }
            var one = r.One; var g = one.Valley.Ground; var v = one.Valley; var cam = v.Camera.Cam;
            one.Snow.SetWeatherNow(GE.Survival.Snow.WeatherKind.Calm); one.Clock.Paused = true;
            r.InputOn = false;
            // the row: 25 m from the scene's fire, across the view
            // the flattest 20 m row within 15-45 m of it (a drift right behind a fire takes its light and hides the flame)
            var fire0 = r.FirePos(r.Fires[0]); var origin = fire0 + new Vector3(-12f, 0f, 22f); float bestBump = float.MaxValue;
            for (float rad = 15f; rad <= 45f; rad += 5f) for (float ang = 0f; ang < 360f; ang += 20f)
            {
                var o = fire0 + Quaternion.Euler(0f, ang, 0f) * Vector3.forward * rad; float lo = float.MaxValue, hi = float.MinValue;
                for (float x = -2f; x <= 22f; x += 1f) for (float z = -3f; z <= 3f; z += 1.5f) { float h = g.SurfaceHeight(o.x + x, o.z + z); lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h); }
                if (hi - lo < bestBump) { bestBump = hi - lo; origin = o; }
            }
            Debug.Log($"FLAME row at {origin}, bump {bestBump:0.00} m");
            var st = States(); var views = new FireView[st.Length]; var at = new Vector3[st.Length];
            var root = new GameObject("Flame sheet").transform;
            // the woodKg each view first sees is its full stack: show the full stack first, then the state (so 'left' = the state's share)
            for (int k = 0; k < st.Length; k++)
            {
                var p = origin + new Vector3(k * 3.2f, 0f, 0f); p.y = g.SurfaceHeight(p.x, p.z); at[k] = p;
                views[k] = FireView.Make(root, r.Settings, st[k].Name);
                views[k].Show(st[k].L, st[k].Kw, st[k].Pieces, st[k].Wet, st[k].Name == "4_dying" ? 4f : st[k].Name == "6_drowned" ? 4f : st[k].WoodKg, p, Vector2.right, 0f, 0.02f, st[k].Lit, Fading.None, 0f);
            }
            FireView.Eye = cam; v.Camera.enabled = false;
            foreach (var (when, T) in new[] { ("day", DayClock.DayS(one.DaySettings.clock) * 0.5f), ("night", DayClock.DayS(one.DaySettings.clock) + DayClock.NightS(one.DaySettings.clock) * 0.5f) })
            {
                one.Clock.Set(T);
                for (int f = 0; f < 90; f++)
                {
                    for (int k = 0; k < st.Length; k++) views[k].Show(st[k].L, st[k].Kw, st[k].Pieces, st[k].Wet, st[k].WoodKg, at[k], Vector2.right, st[k].WindMs, Time.deltaTime, st[k].Lit, st[k].F, st[k].WaterKg);
                    if (f == 0) { cam.transform.position = origin + new Vector3(st.Length * 1.6f - 1.6f, 3.2f, -9f); cam.transform.LookAt(origin + new Vector3(st.Length * 1.6f - 1.6f, 0.4f, 0f)); }
                    yield return null;
                }
                Shot($"00_row_{when}", origin + new Vector3(st.Length * 1.6f - 1.6f, 3.0f, -10.5f), origin + new Vector3(st.Length * 1.6f - 1.6f, 0.5f, 0f), cam);
                for (int k = 0; k < st.Length; k++)
                {
                    for (int f = 0; f < 4; f++) { for (int j = 0; j < st.Length; j++) views[j].Show(st[j].L, st[j].Kw, st[j].Pieces, st[j].Wet, st[j].WoodKg, at[j], Vector2.right, st[j].WindMs, Time.deltaTime, st[j].Lit, st[j].F, st[j].WaterKg); yield return null; }
                    Shot($"{st[k].Name}_{when}", at[k] + new Vector3(0f, 1.2f, -2.6f), at[k] + new Vector3(0f, 0.45f, 0f), cam);
                }
            }
            v.Camera.enabled = true;
            Done(0);
        }

        static void Shot(string name, Vector3 at, Vector3 lookAt, Camera cam)
        {
            cam.transform.position = at; cam.transform.LookAt(lookAt);
            const int Wd = 960, Ht = 720;
            var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            System.IO.File.WriteAllBytes(Stills + name + ".png", tex.EncodeToPNG()); Object.DestroyImmediate(tex);
            Debug.Log("FLAME still " + name);
        }
    }
}
