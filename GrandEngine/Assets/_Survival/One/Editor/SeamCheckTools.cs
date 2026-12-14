using System.Collections;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Snow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.One.EditorTools
{
    // WORLD-DRIFT SEAM check in the real Survival_One: the player stands at the start, walks away (placed 150 m off), an hour of
    // 15 m/s wind blows at x60 with no snowfall, the player comes back. What the coarse valley drift did while they were away is
    // what they find. Measures: the snow kept (whole layer), the change at the start spot (rms less its 4.5 m mean, and the mean),
    // the step at the window's edge when back, the frame cost. Out: a change map of the whole valley and stills at the spot.
    // Run: SeamCheckTools.Run(). Out: ../reports/playtest/2026-12-11_seam/ (not committed). Settings are restored after.
    public static class SeamCheckTools
    {
        const string Out = "../reports/playtest/2026-12-11_seam/";
        static bool running, waitingStop; static readonly Stack<IEnumerator> job = new Stack<IEnumerator>(); static double t0;
        static readonly List<string> lines = new List<string>();
        static float keepFall, keepFlakes; static bool keepOn; static int runIndex; static readonly bool[] Valley = { true, false };

        public static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("SEAM: stop Play first"); return; }
            System.IO.Directory.CreateDirectory(Out); lines.Clear(); running = true; runIndex = 0; t0 = EditorApplication.timeSinceStartup;
            EditorSceneManager.OpenScene(OneSceneTools.ScenePath);
            EditorApplication.update += Step; Begin();
        }
        static void Begin()
        {
            var st = AssetDatabase.LoadAssetAtPath<SnowTestSettings>("Assets/_Survival/One/Settings/OneSnowSettings.asset");
            keepOn = st.valley.on; st.valley.on = Valley[runIndex]; // in memory only: the asset is not saved
            job.Clear(); job.Push(One(Valley[runIndex])); EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 1200) { Finish("timeout"); return; }
            if (waitingStop) { if (EditorApplication.isPlaying) return; waitingStop = false; RestoreAsset(); if (++runIndex < Valley.Length) Begin(); else Finish("done"); return; }
            if (!EditorApplication.isPlaying || job.Count == 0) return;
            try
            {
                var top = job.Peek();
                if (top.MoveNext()) { if (top.Current is IEnumerator inner) job.Push(inner); }
                else { job.Pop(); if (job.Count == 0) { waitingStop = true; EditorApplication.isPlaying = false; } }
            }
            catch (System.Exception e) { Debug.LogError("SEAM exception: " + e); job.Clear(); Restore(); waitingStop = true; EditorApplication.isPlaying = false; }
        }
        static void RestoreAsset() { var st = AssetDatabase.LoadAssetAtPath<SnowTestSettings>("Assets/_Survival/One/Settings/OneSnowSettings.asset"); st.valley.on = keepOn; }
        static void Finish(string why)
        {
            running = false; EditorApplication.update -= Step; if (EditorApplication.isPlaying) EditorApplication.isPlaying = false; RestoreAsset();
            foreach (var l in lines) Debug.Log("SEAM result " + l);
            Debug.Log($"SEAM {why}: pictures in {Out}");
        }

        static OneRig O => Object.FindAnyObjectByType<OneRig>();
        static Vector3 On(GroundData g, Vector2 p) => new Vector3(p.x, g.SurfaceHeight(p.x, p.y), p.y);
        static IEnumerator Frames(int n) { for (int k = 0; k < n; k++) yield return null; }
        static IEnumerator Settle(float s) { float until = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < until) yield return null; }
        static void Restore() { var o = O; if (o == null) return; var st = o.Snow.Settings; st.weather.blizzard.fallCmPerHour = keepFall; st.weather.blizzard.flakes = keepFlakes; }

        static IEnumerator One(bool valleyOn)
        {
            float give = Time.realtimeSinceStartup + 90f;
            while ((O == null || !O.Ready) && Time.realtimeSinceStartup < give) yield return null;
            var o = O; if (o == null || !o.Ready) { lines.Add("the scene never got ready"); yield break; }
            yield return Frames(10);
            var v = o.FixedValley; var g = v.Ground; var snow = o.Snow; var st = snow.Settings; var clk = o.Clock; var ds = o.DaySettings.clock;
            o.InputOn = false; o.Dig.UseInput = false; v.Input.enabled = false;
            keepFall = st.weather.blizzard.fallCmPerHour; keepFlakes = st.weather.blizzard.flakes;
            var cv = snow.Coarse; string tag = valleyOn ? "on" : "off";
            if (valleyOn && cv == null) { lines.Add("valley drift is not on in the scene"); yield break; }
            if (cv != null) lines.Add($"[{tag}] valley {g.SizeX:0} x {g.SizeZ:0} m ({g.Nx} x {g.Nz} points); coarse {cv.Nx} x {cv.Nz} cells of {cv.Cell:0.#} m; window {snow.Field.Drift.Nx * snow.Field.Drift.Cell:0} m; band {snow.Field.BandM:0} m");

            var S = new Vector2(v.StartPoint.x, v.StartPoint.z);
            float toward = st.weather.windTowardDeg * Mathf.Deg2Rad; var wd = new Vector2(Mathf.Sin(toward), Mathf.Cos(toward));
            // away: 150 m across the wind (so the start is well outside the window and its band), kept inside the valley
            var side = new Vector2(-wd.y, wd.x); var away = S + side * 150f;
            if (away.x < g.Origin.x + 20f || away.x > g.Origin.x + g.SizeX - 20f || away.y < g.Origin.y + 20f || away.y > g.Origin.y + g.SizeZ - 20f) away = S - side * 150f;
            away.x = Mathf.Clamp(away.x, g.Origin.x + 20f, g.Origin.x + g.SizeX - 20f); away.y = Mathf.Clamp(away.y, g.Origin.y + 20f, g.Origin.y + g.SizeZ - 20f);

            v.Player.Place(On(g, S) + Vector3.up * 0.1f, st.weather.windTowardDeg); yield return Frames(10);
            var startWin = Win(snow.Field);
            var before = (float[])g.LooseLayer.Clone(); double total0 = Total(g);

            v.Player.Place(On(g, away) + Vector3.up * 0.1f, st.weather.windTowardDeg); yield return Frames(10);
            var awayWin = Win(snow.Field);
            st.weather.blizzard.fallCmPerHour = 0f; st.weather.blizzard.flakes = 0f;
            snow.SetWeatherNow(WeatherKind.Blizzard); snow.TimeScale = 60f; clk.Paused = true;
            if (cv != null) cv.ResetWorst(); snow.ResetWorst();
            float game0 = Time.realtimeSinceStartup; int frames = 0; float worstDt = 0f; var dts = new List<float>();
            while (Time.realtimeSinceStartup - game0 < 60f) { yield return null; frames++; dts.Add(Time.unscaledDeltaTime); worstDt = Mathf.Max(worstDt, Time.unscaledDeltaTime); }
            snow.TimeScale = 1f; snow.SetWeatherNow(WeatherKind.Calm); yield return Settle(2f);
            double total1 = Total(g);
            dts.Sort(); float p99 = dts[Mathf.Min(dts.Count - 1, (int)(dts.Count * 0.99f))] * 1000f;
            if (cv != null) lines.Add($"[{tag}] an hour of 15 m/s at x60: {frames} frames, p99 frame {p99:0.0} ms; coarse passes {cv.Passes} covering {cv.GameSeconds / 60.0:0} game min, last pass {cv.LastPassMs:0} ms of work, worst coarse slice {cv.WorstFrameMs:0.00} ms, dropped {cv.Dropped}, gains cut {cv.Shortfall:0.0} m-points");
            else lines.Add($"[{tag}] an hour of 15 m/s at x60: {frames} frames, p99 frame {p99:0.0} ms");
            lines.Add($"[{tag}] snow kept: whole layer {total0:0.0} -> {total1:0.0} m-points ({(total1 - total0) / total0 * 100.0:0.0000}%)");

            // the start spot while away (24 m around it): the change, its ripples
            float rms, mean; Change(g, before, S, 24f, out rms, out mean);
            lines.Add($"[{tag}] at the start while away: mean change {mean * 100f:0.0} cm, ripples rms {rms * 100f:0.0} cm");
            Map(g, before, $"{tag}_change_map", startWin, awayWin);

            // back: the window comes to the spot; a minute of light wind at x1, then the step at the window's edge
            v.Player.Place(On(g, S) + Vector3.up * 0.1f, st.weather.windTowardDeg); yield return Settle(3f);
            var f = snow.Field; float x0 = g.Origin.x + f.WinX0 * f.Drift.Cell, z0 = g.Origin.y + f.WinZ0 * f.Drift.Cell, x1 = x0 + f.Drift.Nx * f.Drift.Cell, z1 = z0 + f.Drift.Nz * f.Drift.Cell;
            float Step2(float ax, float az, float bx, float bz, bool alongX)
            {
                // mean |inside - outside| along the edge, 2 m strips, sampled each metre
                float s = 0f; int c = 0;
                for (float t = 4f; t < (alongX ? (bx - ax) : (bz - az)) - 4f; t += 1f)
                {
                    Vector2 p = alongX ? new Vector2(ax + t, az) : new Vector2(ax, az + t), n = alongX ? Vector2.up : Vector2.right;
                    float a = 0f, b = 0f; for (float d = 0.25f; d < 2f; d += 0.5f) { a += g.SnowDepth(p.x + n.x * d, p.y + n.y * d); b += g.SnowDepth(p.x - n.x * d, p.y - n.y * d); }
                    s += Mathf.Abs(a - b) / 4f; c++;
                }
                return c > 0 ? s / c : 0f;
            }
            lines.Add($"[{tag}] back at the start: step at the window's edge (mean |in-out|, 2 m strips): x-min {Step2(x0, z0, x0, z1, false) * 100f:0.0} cm, x-max {Step2(x1, z0, x1, z1, false) * 100f:0.0} cm, z-min {Step2(x0, z0, x1, z0, true) * 100f:0.0} cm, z-max {Step2(x0, z1, x1, z1, true) * 100f:0.0} cm");
            Restore();

            // stills: close across the spot, and from 25 m up looking over the window's edge
            float day = DayClock.DayS(ds), turn = DayClock.TurnS(ds);
            var lights = new[] { ("calm_midday", WeatherKind.Calm, day / 2f - turn / 2f), ("clear_low_sun", WeatherKind.Clear, day - turn / 2f - 45f) };
            foreach (var (name, kind, t) in lights)
            {
                snow.SetWeatherNow(kind); clk.Set(t); clk.Paused = true; yield return Settle(1.5f);
                Shot($"{tag}_close_{name}", On(g, S - wd * 9f) + Vector3.up * 1.7f, On(g, S + wd * 10f));
                var edge = new Vector2(x1, (z0 + z1) * 0.5f);
                Shot($"{tag}_edge_{name}", On(g, edge + new Vector2(-30f, -30f)) + Vector3.up * 25f, On(g, edge));
                yield return Frames(2);
            }
        }

        static RectInt Win(SnowField f) => new RectInt(f.WinX0 * f.K, f.WinZ0 * f.K, f.Drift.Nx * f.K, f.Drift.Nz * f.K);
        static double Total(GroundData g) { double t = 0; for (int n = 0; n < g.LooseLayer.Length; n++) t += g.LooseLayer[n] + g.PackedLayer[n]; return t; }
        static void Change(GroundData g, float[] before, Vector2 c, float r, out float rms, out float mean)
        {
            g.Nearest(c.x, c.y, out int ci, out int cj); int R = Mathf.RoundToInt(r / g.Cell);
            double ss = 0, sm = 0; int m = 0, mm = 0;
            for (int j = cj - R; j <= cj + R; j++) for (int i = ci - R; i <= ci + R; i++)
            {
                if (i < 4 || j < 4 || i >= g.Nx - 4 || j >= g.Nz - 4) continue;
                float d = g.LooseLayer[g.Index(i, j)] - before[g.Index(i, j)]; sm += d; mm++;
                float local = 0f; for (int b = -4; b <= 4; b++) for (int a = -4; a <= 4; a++) { int n = g.Index(i + a, j + b); local += g.LooseLayer[n] - before[n]; }
                float e = d - local / 81f; ss += e * e; m++;
            }
            rms = m > 0 ? Mathf.Sqrt((float)(ss / m)) : 0f; mean = mm > 0 ? (float)(sm / mm) : 0f;
        }
        // the change of the loose snow over the whole valley: red = lost, blue = gained, full colour at 20 cm; the windows outlined
        static void Map(GroundData g, float[] before, string name, RectInt w0, RectInt w1)
        {
            var tex = new Texture2D(g.Nx, g.Nz, TextureFormat.RGB24, false); var px = new Color32[g.Nx * g.Nz];
            for (int j = 0; j < g.Nz; j++) for (int i = 0; i < g.Nx; i++)
            {
                int n = g.Index(i, j); float d = Mathf.Clamp((g.LooseLayer[n] - before[n]) / 0.2f, -1f, 1f);
                float shade = 0.75f + 0.25f * Mathf.Clamp01(0.5f + g.GroundAt(i, j) * 0.01f);
                var c = d >= 0f ? Color.Lerp(new Color(shade, shade, shade), new Color(0.1f, 0.3f, 0.95f), d) : Color.Lerp(new Color(shade, shade, shade), new Color(0.9f, 0.15f, 0.1f), -d);
                bool edge = OnEdge(w0, i, j) || OnEdge(w1, i, j);
                px[n] = edge ? new Color32(0, 0, 0, 255) : (Color32)c;
            }
            tex.SetPixels32(px); tex.Apply(); System.IO.File.WriteAllBytes(Out + name + ".png", tex.EncodeToPNG()); Object.DestroyImmediate(tex);
        }
        static bool OnEdge(RectInt r, int i, int j) => (i == r.xMin || i == r.xMax - 1) && j >= r.yMin && j < r.yMax || (j == r.yMin || j == r.yMax - 1) && i >= r.xMin && i < r.xMax;

        static void Shot(string name, Vector3 at, Vector3 lookAt)
        {
            var canvases = Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None); foreach (var c in canvases) c.enabled = false;
            var v = O.FixedValley; var cam = v.Camera.Cam; v.Camera.enabled = false; cam.transform.position = at; cam.transform.LookAt(lookAt);
            const int Wd = 1600, Ht = 900;
            var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            System.IO.File.WriteAllBytes(Out + name + ".png", tex.EncodeToPNG()); Object.DestroyImmediate(tex);
            v.Camera.enabled = true; foreach (var c in canvases) c.enabled = true;
        }
    }
}
