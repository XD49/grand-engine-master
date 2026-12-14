using System.Collections;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Snow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.One.EditorTools
{
    // BOOST STILLS (for the Lead and the director): the fine window's windward boost changes a look the director approved, so this
    // shows it before anyone decides. For each boost (1.6 = today, 0.8, 0): a fresh Survival_One, an hour of 15 m/s wind with no
    // snowfall (the blizzard's wind only, so only the wind's shaping shows), then the same spots, close and far, in calm light and
    // in CLEAR low sun. The ripples are measured too (rms of the change around the spot less its 4.5 m mean).
    // Run: BoostStillsTools.Run(). Out: ../reports/playtest/2026-12-11_boost/ (not committed). Settings are restored after.
    public static class BoostStillsTools
    {
        const string Out = "../reports/playtest/2026-12-11_boost/";
        static readonly float[] Boosts = { 1.6f, 0.8f, 0f, 1.6f, 0.8f, 0f }; // the first three: wind only; the last three: a real blizzard (8 cm/h falls too)
        static int run; static bool running, waitingStop; static readonly Stack<IEnumerator> job = new Stack<IEnumerator>(); static double t0;
        static readonly List<string> lines = new List<string>();
        static float keepBoost, keepFall, keepFlakes;

        public static void Run()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("BOOST: stop Play first"); return; }
            System.IO.Directory.CreateDirectory(Out); lines.Clear(); run = 0; running = true; t0 = EditorApplication.timeSinceStartup;
            EditorSceneManager.OpenScene(OneSceneTools.ScenePath);
            EditorApplication.update += Step;
            Begin();
        }
        static void Begin() { job.Clear(); job.Push(One(Boosts[run], run >= 3)); EditorApplication.delayCall += () => EditorApplication.isPlaying = true; }
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 2400) { Finish("timeout"); return; }
            if (waitingStop) { if (EditorApplication.isPlaying) return; waitingStop = false; if (++run < Boosts.Length) Begin(); else Finish("done"); return; }
            if (!EditorApplication.isPlaying || job.Count == 0) return;
            try
            {
                var top = job.Peek();
                if (top.MoveNext()) { if (top.Current is IEnumerator inner) job.Push(inner); }
                else { job.Pop(); if (job.Count == 0) { waitingStop = true; EditorApplication.isPlaying = false; } }
            }
            catch (System.Exception e) { Debug.LogError("BOOST exception: " + e); job.Clear(); Restore(); waitingStop = true; EditorApplication.isPlaying = false; }
        }
        static void Finish(string why)
        {
            running = false; EditorApplication.update -= Step; if (EditorApplication.isPlaying) EditorApplication.isPlaying = false;
            foreach (var l in lines) Debug.Log("BOOST result " + l);
            Debug.Log($"BOOST {why}: stills in {Out}");
        }

        static OneRig O => Object.FindAnyObjectByType<OneRig>();
        static Vector3 On(GroundData g, Vector2 p) => new Vector3(p.x, g.SurfaceHeight(p.x, p.y), p.y);
        static IEnumerator Frames(int n) { for (int k = 0; k < n; k++) yield return null; }
        static IEnumerator Settle(float s) { float until = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < until) yield return null; }

        static void Restore()
        {
            var o = O; if (o == null) return; var st = o.Snow.Settings;
            st.drift.windwardBoost = keepBoost; st.weather.blizzard.fallCmPerHour = keepFall; st.weather.blizzard.flakes = keepFlakes;
        }

        static IEnumerator One(float boost, bool falls)
        {
            float give = Time.realtimeSinceStartup + 90f;
            while ((O == null || !O.Ready) && Time.realtimeSinceStartup < give) yield return null;
            var o = O; if (o == null || !o.Ready) { lines.Add($"boost {boost}: the scene never got ready"); yield break; }
            yield return Frames(10);
            var v = o.FixedValley; var g = v.Ground; var snow = o.Snow; var st = snow.Settings; var clk = o.Clock; var ds = o.DaySettings.clock;
            o.InputOn = false; o.Dig.UseInput = false; v.Input.enabled = false;
            keepBoost = st.drift.windwardBoost; keepFall = st.weather.blizzard.fallCmPerHour; keepFlakes = st.weather.blizzard.flakes;

            // the spots: a flat snowy place near the start (close) and the highest ground looking over the valley (far)
            var S = new Vector2(v.StartPoint.x, v.StartPoint.z); Vector2 spot = S; float best = 1e9f;
            for (float z = -40f; z <= 40f; z += 2f) for (float x = -40f; x <= 40f; x += 2f)
            {
                var p = S + new Vector2(x, z); float sl = Slope(g, p);
                if (g.SnowDepth(p.x, p.y) < 0.3f) continue;
                float score = sl * 10f + p.magnitude * 0f + (p - S).magnitude * 0.01f; if (score < best) { best = score; spot = p; }
            }
            Vector2 high = S; float bh = -1e9f;
            for (float z = g.Origin.y + 20f; z < g.Origin.y + g.SizeZ - 20f; z += 3f)
                for (float x = g.Origin.x + 20f; x < g.Origin.x + g.SizeX - 20f; x += 3f) { float h = g.GroundHeight(x, z); if (h > bh) { bh = h; high = new Vector2(x, z); } }
            float toward = st.weather.windTowardDeg * Mathf.Deg2Rad; var wd = new Vector2(Mathf.Sin(toward), Mathf.Cos(toward));

            // an hour of wind at x60 with the player standing at the spot (the window sits on it)
            v.Player.Place(On(g, spot) + Vector3.up * 0.1f, st.weather.windTowardDeg); yield return Frames(10);
            var before = Loose(g, spot, 24f);
            st.drift.windwardBoost = boost; if (!falls) { st.weather.blizzard.fallCmPerHour = 0f; st.weather.blizzard.flakes = 0f; }
            snow.SetWeatherNow(WeatherKind.Blizzard); snow.TimeScale = 60f; clk.Paused = true;
            float game0 = Time.realtimeSinceStartup; yield return Settle(60f); // 60 s x60 = one game hour
            snow.TimeScale = 1f; snow.SetWeatherNow(WeatherKind.Calm); yield return Settle(2f);
            var after = Loose(g, spot, 24f);
            float rms = Ripples(before, after), mean = 0f; foreach (var k in after.Keys) mean += after[k] - before[k]; mean /= Mathf.Max(1, after.Count);
            lines.Add($"boost {boost:0.0}, {(falls ? "blizzard (wind + 8 cm/h)" : "wind only")}: an hour of 15 m/s at x60 ({Time.realtimeSinceStartup - game0:0} s real); ripples around the spot rms {rms * 100f:0.0} cm, mean change {mean * 100f:0.0} cm; spot ({spot.x:0}, {spot.y:0}), far from ({high.x:0}, {high.y:0})");
            Restore();

            // the stills: close (low, looking downwind across the spot) and far (from the highest ground to the spot), calm midday and CLEAR low sun
            float day = DayClock.DayS(ds), turn = DayClock.TurnS(ds);
            var lights = new[] { ("calm_midday", WeatherKind.Calm, day / 2f - turn / 2f), ("clear_low_sun", WeatherKind.Clear, day - turn / 2f - 45f) };
            var tag = (falls ? "blizzard_" : "wind_") + $"b{boost * 10f:00}";
            foreach (var (name, kind, t) in lights)
            {
                snow.SetWeatherNow(kind); clk.Set(t); clk.Paused = true; yield return Settle(1.5f);
                var c0 = On(g, spot - wd * 9f) + Vector3.up * 1.7f; Shot($"{tag}_close_{name}", c0, On(g, spot + wd * 10f));
                var side = new Vector2(-wd.y, wd.x); var c1 = On(g, spot + side * 7f) + Vector3.up * 1.2f; Shot($"{tag}_side_{name}", c1, On(g, spot - side * 6f + wd * 2f));
                var f0 = On(g, high) + Vector3.up * 3f; Shot($"{tag}_far_{name}", f0, On(g, spot));
                yield return Frames(2);
            }
        }

        static float Slope(GroundData g, Vector2 p)
        {
            float dx = g.GroundHeight(p.x + 2f, p.y) - g.GroundHeight(p.x - 2f, p.y), dz = g.GroundHeight(p.x, p.y + 2f) - g.GroundHeight(p.x, p.y - 2f);
            return Mathf.Sqrt(dx * dx + dz * dz) / 4f;
        }
        static Dictionary<Vector2Int, float> Loose(GroundData g, Vector2 c, float r)
        {
            var d = new Dictionary<Vector2Int, float>();
            for (float z = -r; z <= r; z += g.Cell) for (float x = -r; x <= r; x += g.Cell)
            { var p = c + new Vector2(x, z); d[new Vector2Int(Mathf.RoundToInt(x / g.Cell), Mathf.RoundToInt(z / g.Cell))] = g.LooseDepth(p.x, p.y); }
            return d;
        }
        // the change less its mean over 9 x 9 points (4.5 m): what a walker feels as ripples, not the slow trend
        static float Ripples(Dictionary<Vector2Int, float> a, Dictionary<Vector2Int, float> b)
        {
            double ss = 0; int m = 0;
            foreach (var k in b.Keys)
            {
                float mean = 0f; int c = 0;
                for (int y = -4; y <= 4; y++) for (int x = -4; x <= 4; x++) { var q = new Vector2Int(k.x + x, k.y + y); if (b.TryGetValue(q, out var bv) && a.TryGetValue(q, out var av)) { mean += bv - av; c++; } }
                if (c < 81) continue;
                float d = b[k] - a[k] - mean / c; ss += d * d; m++;
            }
            return m > 0 ? Mathf.Sqrt((float)(ss / m)) : 0f;
        }

        static void Shot(string name, Vector3 at, Vector3 lookAt)
        {
            var canvases = Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None); foreach (var c in canvases) c.enabled = false; // no HUD in the stills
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
