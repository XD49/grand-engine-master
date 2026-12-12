using System.Collections;
using System.Collections.Generic;
using System.Text;
using GE.Survival.Core;
using GE.Survival.One;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // SNOW-EDGE (batch, look only): four dug shapes in Survival_Fire2 (a straight edge, a diagonal edge, a round pit, a diagonal
    // trench), stills by day and by night with the flashlight, the old edge drawing and the new; plus the chunk build cost both ways.
    // The probe cuts the shapes into the snow itself (the test layout); the look change touches no height.
    public static class SnowEdgeProbe
    {
        static string Out => System.Environment.GetEnvironmentVariable("PROBE_OUT") ?? "../reports/playtest/2026-12-12_snow_edge/";
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static double t0; static readonly StringBuilder log = new StringBuilder();
        static OneRig O => Object.FindAnyObjectByType<OneRig>();
        static WoodFireRig R => Object.FindAnyObjectByType<WoodFireRig>();

        [MenuItem("Survival/SNOW-EDGE probe: dug shapes old vs new, day + night (batch)")]
        public static void Run()
        {
            System.IO.Directory.CreateDirectory(Out);
            EditorSceneManager.OpenScene(WoodFireSceneTools.ScenePath);
            jobs.Clear(); jobs.Push(Gate()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; EditorApplication.isPlaying = true;
        }
        static void L(string s) { log.AppendLine(s); Debug.Log("EDGE " + s); }
        static void End(string why)
        {
            EditorApplication.update -= Step; GroundChunks.OldEdge = false; L("end " + why);
            System.IO.File.WriteAllText(Out + "probe.txt", log.ToString());
            if (Application.isBatchMode) EditorApplication.Exit(0); else EditorApplication.isPlaying = false;
        }
        static void Step()
        {
            if (EditorApplication.timeSinceStartup - t0 > 600) { End("timeout"); return; }
            if (!EditorApplication.isPlaying) return;
            try { while (jobs.Count > 0) { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) { jobs.Push(inner); continue; } break; } jobs.Pop(); } if (jobs.Count == 0) End("done"); }
            catch (System.Exception e) { L("EXC " + e); End("exception"); }
        }
        static IEnumerator Frames(int n) { int f = Time.frameCount + n; while (Time.frameCount < f) yield return null; }
        static void Shot(Camera cam, string name)
        {
            var rt = RenderTexture.GetTemporary(960, 540, 24, RenderTextureFormat.ARGB32); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); cam.targetTexture = old;
            var prev = RenderTexture.active; RenderTexture.active = rt; var tex = new Texture2D(960, 540, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, 960, 540), 0, 0); tex.Apply(); RenderTexture.active = prev;
            System.IO.File.WriteAllBytes(Out + name + ".png", tex.EncodeToPNG()); Object.DestroyImmediate(tex); RenderTexture.ReleaseTemporary(rt);
        }
        // the shapes, in a local frame (x right, z ahead) at `c`: true = dug
        static bool Dug(Vector2 p)
        {
            if (p.x > -7f && p.x < -4f && p.y > 0f && p.y < 2f) return true;                                  // straight edges (a box on the grid)
            var q = new Vector2(p.x - 0f, p.y - 1f); var r = new Vector2(q.x + q.y, q.y - q.x) * 0.7071f;
            if (Mathf.Abs(r.x) < 1.2f && Mathf.Abs(r.y) < 1.2f) return true;                                  // a box turned 45 deg: diagonal edges
            if ((p - new Vector2(4.5f, 1f)).magnitude < 0.9f) return true;                                    // a round pit
            var a = new Vector2(7f, -0.5f); var dir = new Vector2(0.866f, 0.5f); float s = Vector2.Dot(p - a, dir); var off = (p - a) - dir * s;
            return s > 0f && s < 4f && off.magnitude < 0.5f;                                                 // a 1 m trench, 30 deg off the grid
        }
        static IEnumerator Gate()
        {
            float give = Time.realtimeSinceStartup + 120f;
            while (Time.realtimeSinceStartup < give && (!O || !O.Ready || !R || !R.Ready)) yield return null;
            if (!O || !O.Ready || !R || !R.Ready) { L("STUCK"); yield break; }
            var o = O; var v = o.Valley; var d = v.Ground; var ch = v.Chunks; var cam = v.Camera; var ds = o.DaySettings.clock;
            Time.captureDeltaTime = 1f / 30f; yield return Frames(30);
            o.Snow.SetWeatherNow(GE.Survival.Snow.WeatherKind.Calm);
            // a flat patch 14 m to the side of the camp, away from the fire; snow 0.6 m, dug cells down to 0.05 m
            var camp = R.CampAt; var c = camp + Vector3.right * 14f; L($"cell {d.Cell} m; shapes at {c}");
            int ci = Mathf.RoundToInt((c.x - d.Origin.x) / d.Cell), cj = Mathf.RoundToInt((c.z - d.Origin.y) / d.Cell), half = Mathf.CeilToInt(13f / d.Cell);
            float g0 = d.GroundAt(ci, cj); int dug = 0;
            for (int j = cj - half; j <= cj + half; j++) for (int i = ci - half; i <= ci + half; i++)
            {
                if (!d.InRange(i, j)) continue;
                var p = new Vector2(d.Origin.x + i * d.Cell - c.x, d.Origin.y + j * d.Cell - c.z); bool hole = Dug(p); if (hole) dug++;
                d.SetSnow(i, j, (hole ? 0.05f : 0.6f) + (g0 - d.GroundAt(i, j)), 0f);
            }
            L($"dug {dug} points");
            ch.Flush(); yield return Frames(10);
            var stand = c + new Vector3(0f, 0f, -6.5f); stand.y = d.SurfaceAt(Mathf.RoundToInt((stand.x - d.Origin.x) / d.Cell), Mathf.RoundToInt((stand.z - d.Origin.y) / d.Cell));
            var look = LookTest.I;
            foreach (bool night in new[] { false, true })
            {
                o.Clock.Set(night ? DayClock.DayS(ds) + ds.turnMin * 60f + 60f : DayClock.DayS(ds) * 0.5f); o.Clock.Paused = true; yield return Frames(30);
                if (night && look) { look.Set(true); look.Flashlight = true; }
                foreach (bool oldEdge in new[] { true, false })
                {
                    GroundChunks.OldEdge = oldEdge; MarkAll(d, ci, cj, half); ch.Flush(); yield return Frames(6);
                    foreach (var (tag, x, pitch) in new[] { ("straight", -5.5f, 38f), ("diagonal", 0f, 38f), ("pit", 4.5f, 40f), ("trench", 8.5f, 38f) })
                    {
                        // a still camera 3.2 m back and 2.6 m up from the shape, the body out of the way behind it; the follow camera parked
                        var at = stand + Vector3.right * x; o.Move.Place(at - Vector3.forward * 4f, 0f); cam.enabled = false;
                        var tgt = c + new Vector3(x, 0f, 1f); tgt.y = d.SurfaceAt(Mathf.RoundToInt((tgt.x - d.Origin.x) / d.Cell), Mathf.RoundToInt((tgt.z - d.Origin.y) / d.Cell));
                        var eye = tgt + new Vector3(0f, 2.6f, -3.2f); cam.transform.SetPositionAndRotation(eye, Quaternion.LookRotation(tgt - eye)); yield return Frames(12);
                        Shot(cam.Cam, $"{(night ? "night" : "day")}_{tag}_{(oldEdge ? "before" : "after")}");
                    }
                }
                if (night && look) { look.Flashlight = false; look.Set(false); }
                cam.enabled = true;
            }
            // the build cost of one chunk, both ways (the arrays only: the CPU part the redraw pays)
            foreach (bool oldEdge in new[] { true, false })
            {
                GroundChunks.OldEdge = oldEdge; var a = new GroundChunks.MeshArrays(); int n = ch.CellsPerChunk;
                GroundChunks.FillChunkArrays(d, null, ci - n / 2, cj - n / 2, n, a);
                var sw = System.Diagnostics.Stopwatch.StartNew(); for (int k = 0; k < 40; k++) GroundChunks.FillChunkArrays(d, null, ci - n / 2, cj - n / 2, n, a);
                L($"chunk arrays ({n}x{n} cells), {(oldEdge ? "old" : "new")} edge: {sw.Elapsed.TotalMilliseconds / 40:0.000} ms a chunk");
            }
            GroundChunks.OldEdge = false;
        }
        // rewrite the patch's points to themselves so every chunk over it (and its ring) is marked for a redraw
        static void MarkAll(GroundData d, int ci, int cj, int half)
        {
            for (int j = cj - half - 3; j <= cj + half + 3; j++) for (int i = ci - half - 3; i <= ci + half + 3; i++)
                if (d.InRange(i, j)) d.SetSnow(i, j, d.LooseAt(i, j), d.PackedAt(i, j));
        }
    }
}
