using System.Collections;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Smooth.EditorTools
{
    // SMOOTH-1: the same spots on Survival_One before and after the drawing change, close and far, in calm and in CLEAR,
    // plus the cost of rebuilding every ground chunk (the mesh arrays alone, and the whole rebuild with its collider).
    // Batch: -executeMethod GE.Survival.Smooth.EditorTools.SmoothTools.Before (or .After). Every line logged starts SMOOTH.
    public static class SmoothTools
    {
        const string Stills = "../reports/playtest/2026-12-11_smooth/";
        static string tag = "after"; static bool running; static int errors; static double t0; static IEnumerator job;

        // Before = the pre-SMOOTH-1 drawing (and colours) on today's world; After = the new drawing; Both = one run, both sets
        public static void Before() { tag = "before"; Start(); }
        public static void After() { tag = "after"; Start(); }
        public static void Both() { tag = "both"; Start(); }
        // the cost of one shovel scoop (and its throw) in Survival_Fire, with the drift and the fire running as in play
        public static void Swing() { tag = "swing"; Start(); }
        static void Start()
        {
            running = true; errors = 0; System.IO.Directory.CreateDirectory(Stills);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(tag == "swing" ? "Assets/_Survival/Scenes/Survival_Fire.unity" : "Assets/_Survival/Scenes/Survival_One.unity");
            job = tag == "swing" ? SwingRun() : Run(); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void OnLog(string m, string s, LogType t) { if (t == LogType.Error || t == LogType.Exception || t == LogType.Assert) { errors++; Debug.Log("SMOOTH error seen: " + m); } }
        static void Done(bool ok)
        {
            running = false; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog;
            ok &= errors == 0; Debug.Log(ok ? "SMOOTH DONE OK" : $"SMOOTH DONE FAILED (errors {errors})");
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1); else EditorApplication.isPlaying = false;
        }
        static readonly Stack<IEnumerator> stack = new Stack<IEnumerator>();
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 600) { Debug.Log("SMOOTH timeout"); Done(false); return; }
            if (!EditorApplication.isPlaying) return;
            if (stack.Count == 0) stack.Push(job);
            try { var top = stack.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) stack.Push(inner); } else { stack.Pop(); if (stack.Count == 0) Done(true); } }
            catch (System.Exception e) { Debug.Log("SMOOTH exception: " + e); Done(false); }
        }
        static IEnumerator Settle(float s) { float u = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < u) yield return null; }
        static OneRig O => Object.FindAnyObjectByType<OneRig>();

        // a snow edge near the start: a point with thin snow that has bare ground and deep snow among its neighbours
        static Vector2Int FindEdge(GroundData g, Vector2 from)
        {
            g.Nearest(from.x, from.y, out int ci, out int cj); Vector2Int best = new Vector2Int(ci, cj); int bestScore = -1;
            for (int r = 8; r < 160; r++) for (int k = 0; k < 64; k++)
            {
                float a = k * Mathf.PI * 2f / 64f; int i = ci + Mathf.RoundToInt(Mathf.Cos(a) * r), j = cj + Mathf.RoundToInt(Mathf.Sin(a) * r);
                if (i < 20 || j < 20 || i > g.Nx - 21 || j > g.Nz - 21) continue;
                int bare = 0, deep = 0;
                for (int dj = -3; dj <= 3; dj++) for (int di = -3; di <= 3; di++) { float s = g.SnowAt(i + di, j + dj); if (s < 0.01f) bare++; else if (s > 0.15f) deep++; }
                int score = Mathf.Min(bare, deep);
                if (score > bestScore) { bestScore = score; best = new Vector2Int(i, j); }
                if (bestScore >= 15) return best;
            }
            return best;
        }

        static void Shot(OneRig o, string name, Vector3 at, Vector3 lookAt)
        {
            var v = o.FixedValley; var cam = v.Camera.Cam; v.Camera.enabled = false; cam.transform.position = at; cam.transform.LookAt(lookAt);
            var hide = v.Player.GetComponentsInChildren<Renderer>(); foreach (var h in hide) h.enabled = false;
            const int W = 1280, H = 720; var rt = RenderTexture.GetTemporary(W, H, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            foreach (var h in hide) h.enabled = true;
            var tex = new Texture2D(W, H, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, W, H), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            System.IO.File.WriteAllBytes(Stills + name + ".png", tex.EncodeToPNG()); Object.DestroyImmediate(tex);
            v.Camera.enabled = true; Debug.Log("SMOOTH still " + name);
        }

        static float Median(List<float> l) { l.Sort(); return l[l.Count / 2]; }

        static IEnumerator Run()
        {
            float give = Time.realtimeSinceStartup + 120f;
            while ((O == null || !O.Ready) && Time.realtimeSinceStartup < give) yield return null;
            var o = O; if (o == null || !o.Ready) { Debug.Log("SMOOTH scene never got ready"); Done(false); yield break; }
            yield return Settle(2f);
            var v = o.FixedValley; var g = v.Ground; var ch = v.Chunks; var snow = o.Snow; var clk = o.Clock; var ds = o.DaySettings.clock;
            o.InputOn = false; v.Input.enabled = false; snow.TimeScale = 1f; clk.Paused = true;

            var look = v.Chunks.Look; // the look the chunks are drawn in (Survival_One starts in the review light)
            var newCols = (look.frozenSoil, look.rubble, look.rock);
            foreach (var pass in tag == "both" ? new[] { "before", "after" } : new[] { tag })
            {
                bool old = pass == "before"; GroundChunks.OldDrawing = old;
                if (old) { look.frozenSoil = new Color(0.36f, 0.35f, 0.34f); look.rubble = new Color(0.45f, 0.45f, 0.46f); look.rock = new Color(0.32f, 0.32f, 0.34f); }
                else (look.frozenSoil, look.rubble, look.rock) = newCols;
                yield return Pass(o, pass);
            }
            (look.frozenSoil, look.rubble, look.rock) = newCols; GroundChunks.OldDrawing = false;
            snow.SetWeatherNow(WeatherKind.Calm); clk.Paused = false;
        }

        static IEnumerator Pass(OneRig o, string tag)
        {
            var v = o.FixedValley; var g = v.Ground; var ch = v.Chunks; var snow = o.Snow; var clk = o.Clock; var ds = o.DaySettings.clock;
            // ---- cost: every chunk, the mesh arrays alone and the whole rebuild (mesh + collider) ----
            int nch = ch.ChunksX * ch.ChunksZ, cpc = ch.CellsPerChunk; var look = ch.Look; var tmp = new Mesh();
            var arr = new List<float>(); var whole = new List<float>();
            for (int rep = 0; rep < 3; rep++)
            {
                var sw = System.Diagnostics.Stopwatch.StartNew();
                for (int cz = 0; cz < ch.ChunksZ; cz++) for (int cx = 0; cx < ch.ChunksX; cx++) GroundChunks.ChunkArrays(g, look, cx * cpc, cz * cpc, cpc);
                arr.Add((float)sw.Elapsed.TotalMilliseconds);
                sw.Restart();
                for (int cz = 0; cz < ch.ChunksZ; cz++) for (int cx = 0; cx < ch.ChunksX; cx++) GroundChunks.BuildChunkMesh(g, look, cx * cpc, cz * cpc, cpc, tmp);
                float apply = (float)sw.Elapsed.TotalMilliseconds;
                for (int cz = 0; cz < ch.ChunksZ; cz++) for (int cx = 0; cx < ch.ChunksX; cx++) ch.Touch(cx * cpc + cpc / 2, cz * cpc + cpc / 2);
                ch.Flush(); whole.Add(ch.LastRebuildMs);
                if (rep == 2) Debug.Log($"SMOOTH cost {tag}: arrays+apply to a mesh {apply:0.0} ms for {nch} chunks");
                yield return null;
            }
            Object.Destroy(tmp);
            float a = Median(arr), w = Median(whole);
            Debug.Log($"SMOOTH cost {tag}: {nch} chunks of {cpc}x{cpc} cells ({g.Nx}x{g.Nz} points); mesh arrays {a:0.0} ms ({a / nch:0.000} ms a chunk); whole rebuild with colliders {w:0.0} ms ({w / nch:0.000} ms a chunk); medians of 3");

            // ---- stills: one snow edge, close and far, calm and CLEAR, midday ----
            var S = new Vector2(v.StartPoint.x, v.StartPoint.z); var e = FindEdge(g, S); var E = g.PointAt(e.x, e.y);
            var toS = new Vector3(S.x - E.x, 0f, S.y - E.z); toS = toS.sqrMagnitude > 1f ? toS.normalized : Vector3.back;
            Debug.Log($"SMOOTH spot ({E.x:0.0}, {E.z:0.0}), snow {g.SnowAt(e.x, e.y):0.00} m, {Vector2.Distance(S, new Vector2(E.x, E.z)):0} m from the start");
            float day = DayClock.DayS(ds), turn = DayClock.TurnS(ds);
            foreach (var (wname, wk) in new[] { ("calm", WeatherKind.Calm), ("clear", WeatherKind.Clear) })
            {
                snow.SetWeatherNow(wk); clk.Set(day / 2f - turn / 2f); yield return Settle(2f);
                Shot(o, $"{tag}_{wname}_close", E + toS * 3.5f + Vector3.up * 1.8f, E);
                Shot(o, $"{tag}_{wname}_far", E + toS * 22f + Vector3.up * 7f, E);
            }
            // diagnostic: what the bare ground near the spot is made of, and what draws it
            var kinds = new Dictionary<GroundKind, int>(); int bare = 0; Vector2Int bp = e;
            for (int dj = -20; dj <= 20; dj++) for (int di = -20; di <= 20; di++)
            {
                int i = e.x + di, j = e.y + dj; if (!g.InRange(i, j) || g.SnowAt(i, j) > 0.01f || g.PackedAt(i, j) > 0f) continue;
                bare++; bp = new Vector2Int(i, j); var k = g.KindAt(i, j); kinds[k] = kinds.TryGetValue(k, out int c0) ? c0 + 1 : 1;
            }
            var mr = ch.GetComponentInChildren<MeshRenderer>();
            var kl = new List<string>(); foreach (var kv in kinds) kl.Add($"{kv.Key} {kv.Value}");
            Debug.Log($"SMOOTH {tag} bare points within 10 m: {bare} ({string.Join(", ", kl)}); one: ground colour {GroundChunks.GroundColourAt(g, look, bp.x, bp.y)}, cover {GroundChunks.CoverAt(g, look, bp.x, bp.y):0.00}, ice {g.IceAt(bp.x, bp.y):0.00}; chunk shader {(mr ? mr.sharedMaterial.shader.name : "none")}, Tint {(mr ? mr.sharedMaterial.GetColor("_Tint").ToString() : "")}");
        }

        static IEnumerator SwingRun()
        {
            float give = Time.realtimeSinceStartup + 120f;
            GE.Survival.Dig2.Dig2Rig rig = null;
            while ((O == null || !O.Ready || (rig = Object.FindAnyObjectByType<GE.Survival.Dig2.Dig2Rig>()) == null || !rig.Ready) && Time.realtimeSinceStartup < give) yield return null;
            if (rig == null || !rig.Ready) { Debug.Log("SMOOTH swing: no ready Dig2Rig in Survival_Fire"); Done(false); yield break; }
            var o = O; var v = o.FixedValley; var ch = v.Chunks; o.InputOn = false; v.Input.enabled = false;
            yield return Settle(10f); // the drift, snowfall and the fire run as in play
            var pl = v.Player.transform; var fwd = new Vector2(pl.forward.x, pl.forward.z).normalized; var at0 = new Vector2(pl.position.x, pl.position.z);
            var ms = new List<float>(); var chunks = new List<int>(); var tris = new List<int>(); var waiting = new List<int>(); int taken = 0;
            for (int k = 0; k < 6; k++)
            {
                var at = at0 + fwd * 2.5f + new Vector2(-fwd.y, fwd.x) * (k - 2.5f) * 0.8f;
                // scoops 3-5: queue 12 far chunks first, as the drift and snowfall do on the laptop; a scoop must not pay for them
                if (k >= 3) for (int q = 0; q < 12; q++) ch.Touch((q % ch.ChunksX) * ch.CellsPerChunk + 1, (ch.ChunksZ - 1 - q / ch.ChunksX) * ch.CellsPerChunk + 1);
                waiting.Add(ch.Waiting);
                var p = rig.StrikeOp(new GE.Survival.Dig2.DigOp { Tool = GE.Survival.Dig2.Dig2Tool.Shovel, At = at, Throw = Vector2.right, Radius = rig.ShovelRadius, Depth = rig.ShovelDepth, Target = rig.ScoopVolume }); // one press = one scoop (LEVEL-PACK)
                if (!p.Empty) taken++;
                ms.Add(rig.LastStrikeMs); chunks.Add(rig.LastChunksRebuilt); tris.Add(rig.LastTris);
                Debug.Log($"SMOOTH swing {k}: {rig.LastStrikeMs:0.0} ms (rules {rig.LastRulesMs:0.0}, land {rig.LastChunkMs:0.0}, fine {rig.LastFineMs:0.0}), {rig.LastChunksRebuilt} chunks / {rig.LastTris} tris rebuilt, {waiting[k]} chunks waiting before, took snow {!p.Empty}");
                yield return Settle(0.6f);
            }
            { int w0 = ch.Waiting, f0 = Time.frameCount; float r0 = Time.realtimeSinceStartup; yield return Settle(3f);
              Debug.Log($"SMOOTH swing queue: {w0} waiting, after {Time.frameCount - f0} frames / {Time.realtimeSinceStartup - r0:0.0} s: {ch.Waiting} waiting (budget {ch.MaxRebuildsPerFrame} a frame, timeScale {Time.timeScale})"); }
            Debug.Log($"SMOOTH swing summary: median {Median(new List<float>(ms)):0.0} ms, worst {Mathf.Max(ms.ToArray()):0.0} ms; chunks rebuilt per scoop {string.Join(",", chunks)}; {taken}/6 scoops took snow");
        }
    }
}
