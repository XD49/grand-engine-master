using System.Collections;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Snow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.One.EditorTools
{
    // PERF-1 check in the real Survival_One: the chunk collider is baked only near a body or after a short wait, so a body put on
    // a chunk whose collider is still waiting must neither fall through nor float. Four cases, the waiting time held forever so the
    // collider is surely stale when the body arrives (a teleport, the worst case: walking in, the 6 m reach bakes it first):
    //   1. firm collider, a freshly dug pit far away (the ground 0.6 m lower)     2. firm collider, a fresh 0.6 m loose drift far away
    //   3. drawn collider (no sinking), a freshly dug pit                          4. drawn collider, a fresh 0.6 m loose drift
    // Then the blizzard stills pair: the drawing as the 3 mm redraw rule left it, and the same moment fully redrawn (rule off).
    //   -executeMethod GE.Survival.One.EditorTools.PerfCheckTools.Check      lines start PERFCHECK; stills in Stills
    public static class PerfCheckTools
    {
        const string Stills = "../reports/playtest/2026-12-11_perf1/";
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static int errors, fails; static string firstError = "";
        static double t0; static readonly List<string> results = new List<string>();

        public static void Check()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("PERFCHECK: stop Play first"); return; }
            running = true; errors = 0; fails = 0; firstError = ""; results.Clear();
            System.IO.Directory.CreateDirectory(Stills);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(OneSceneTools.ScenePath);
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
            foreach (var r in results) Debug.Log("PERFCHECK result " + r);
            bool ok = code == 0 && errors == 0 && fails == 0;
            Debug.Log($"PERFCHECK errors logged: {errors}, rule fails: {fails}" + (errors > 0 ? " (first: " + firstError + ")" : ""));
            Debug.Log(ok ? "PERFCHECK PASSED" : "PERFCHECK FAILED");
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1); else EditorApplication.isPlaying = false;
        }
        static void Fail(string why) { Debug.Log("PERFCHECK FAILED: " + why); Done(1); }
        static void Log(string s) { results.Add(s); Debug.Log("PERFCHECK " + s); }
        static void Expect(bool ok, string what) { Log((ok ? "OK   " : "FAIL ") + what); if (!ok) fails++; }
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 600) { Fail("timeout"); return; }
            if (!EditorApplication.isPlaying || jobs.Count == 0) return;
            try { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) jobs.Push(inner); } else { jobs.Pop(); if (jobs.Count == 0) Done(0); } }
            catch (System.Exception e) { Fail("exception: " + e); }
        }

        static OneRig O => Object.FindAnyObjectByType<OneRig>();
        static IEnumerator Frames(int n) { for (int k = 0; k < n; k++) yield return null; }

        // a 3 x 3 m patch, `r` m from `from` toward `deg`, on the grid and away from its edge
        static Vector2 Spot(GroundData g, Vector2 from, float r, float deg)
        {
            var p = from + new Vector2(Mathf.Cos(deg * Mathf.Deg2Rad), Mathf.Sin(deg * Mathf.Deg2Rad)) * r;
            p.x = Mathf.Clamp(p.x, g.Origin.x + 20f, g.Origin.x + g.SizeX - 20f); p.y = Mathf.Clamp(p.y, g.Origin.y + 20f, g.Origin.y + g.SizeZ - 20f);
            return p;
        }
        static void Patch(GroundData g, Vector2 c, System.Action<int, int> edit)
        {
            g.Nearest(c.x, c.y, out int ci, out int cj);
            for (int j = cj - 3; j <= cj + 3; j++) for (int i = ci - 3; i <= ci + 3; i++) if (g.InRange(i, j)) edit(i, j);
        }
        // the collider's height straight down at (x, z) (NaN = nothing hit)
        static float ColliderY(GroundChunks ch, float x, float z)
        {
            var ray = new Ray(new Vector3(x, 500f, z), Vector3.down);
            foreach (var h in Physics.RaycastAll(ray, 1000f, ~0, QueryTriggerInteraction.Ignore))
                if (h.collider is MeshCollider mc && mc.transform.IsChildOf(ch.transform)) return h.point.y;
            return float.NaN;
        }

        static IEnumerator Case(OneRig o, string name, bool firm, bool dig)
        {
            var v = o.FixedValley; var g = v.Ground; var ch = v.Chunks; var p = v.Player; var move = o.Move;
            if (move.Sink != firm) { move.SetSink(firm); yield return Frames(3); }
            var start = new Vector2(v.StartPoint.x, v.StartPoint.z);
            var c = Spot(g, start, 45f, (firm ? 0f : 180f) + (dig ? 0f : 90f));
            // the body away from the spot (60 m), the collider's wait held forever
            p.Place(new Vector3(start.x, 0f, start.y), 0f); yield return Frames(5);
            float keepDelay = ch.ColliderDelayS; ch.ColliderDelayS = 1e6f;
            float before = ColliderY(ch, c.x, c.y), firm0 = g.FirmHeight(c.x, c.y);
            int bakes0 = ch.Bakes, skipped0 = ch.BakesSkipped;
            if (dig) Patch(g, c, (i, j) => { g.SetSnow(i, j, 0f, 0f); g.ChangeGround(i, j, -0.6f); });
            else Patch(g, c, (i, j) => g.AddSnow(i, j, 0.6f));
            int wait = 0; while (ch.Waiting > 0 && wait++ < 600) yield return null;   // the budget redraws it
            yield return Frames(2);
            float target = firm ? g.FirmHeight(c.x, c.y) : g.SurfaceHeight(c.x, c.y);
            float stale = ColliderY(ch, c.x, c.y);
            bool staleNow = ch.StaleColliders > 0 && Mathf.Abs(stale - target) > 0.3f;
            bool firmLooseOnly = firm && !dig;   // a loose drift does not move the firm collider: nothing to bake, nothing stale
            if (firmLooseOnly) Expect(Mathf.Abs(stale - before) < 0.01f,
                $"{name}: the loose drift redrew the chunk but left its firm collider alone (collider {before:0.00} -> {stale:0.00} m, rebuilds with no bake +{ch.BakesSkipped - skipped0})");
            else Expect(staleNow, $"{name}: far away the collider waits (collider {stale:0.00} m, the shape now {target:0.00} m, {ch.StaleColliders} chunk(s) waiting)");

            // the body arrives by teleport: by its first move the collider under it is baked
            p.Place(new Vector3(c.x, 0f, c.y), 0f);
            float lo = float.MaxValue, hi = float.MinValue, hiLate = float.MinValue;
            float first = float.NaN;
            for (int f = 0; f < 90; f++)
            {
                yield return null; if (f == 0) first = ColliderY(ch, c.x, c.y);
                var q = p.transform.position; float d = q.y - p.SupportHeight(q.x, q.z);
                lo = Mathf.Min(lo, d); hi = Mathf.Max(hi, d); if (f >= 30) hiLate = Mathf.Max(hiLate, d);
            }
            float after = ColliderY(ch, c.x, c.y);
            // a capsule on a slope rests above the point under its middle: r (1 / cos slope - 1), plus the skin
            float slope = g.Slope(c.x, c.y), allow = 0.08f + p.Controller.radius * (1f / Mathf.Cos(Mathf.Min(60f, slope) * Mathf.Deg2Rad) - 1f);
            Expect(Mathf.Abs(first - target) < 0.06f && lo > -0.2f && hiLate < allow && Mathf.Abs(after - target) < 0.06f,
                $"{name}: the collider is right on the body's first frame there ({first:0.00} m on a {target:0.00} m shape, was {stale:0.00}); the body never sinks through or floats (feet less support: lowest {lo:0.00} m, highest {hi:0.00} m, after 0.5 s {hiLate:0.00} m, allowed {allow:0.00} on a {slope:0}° slope), bakes +{ch.Bakes - bakes0}");
            ch.ColliderDelayS = keepDelay;
            p.Place(new Vector3(start.x, 0f, start.y), 0f); yield return Frames(5);
        }

        // the ONE check's walk (its spot, 20 m north): every frame's step and height, the jumps logged
        static Vector2? Near(GroundData g, Vector2 from, float r0, float r1, float minSnow, float maxSlope = 8f)
        {
            for (float r = r0; r <= r1; r += 1f) for (int k = 0; k < 72; k++)
            {
                float a = k * Mathf.PI * 2f / 72f; var c = from + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
                if (c.x < g.Origin.x + 15f || c.y < g.Origin.y + 15f || c.x > g.Origin.x + g.SizeX - 15f || c.y > g.Origin.y + g.SizeZ - 15f) continue;
                bool ok = true;
                for (float dz = -12f; dz <= 12f && ok; dz += 2f) for (float dx = -3f; dx <= 3f && ok; dx += 1.5f)
                    if (g.Kind(c.x + dx, c.y + dz) != GroundKind.FrozenSoil || g.Slope(c.x + dx, c.y + dz) > maxSlope || g.SnowDepth(c.x + dx, c.y + dz) < minSnow) ok = false;
                if (ok) return c;
            }
            return null;
        }
        static IEnumerator Walk(OneRig o, string name)
        {
            var v = o.FixedValley; var g = v.Ground; var ch = v.Chunks; var p = v.Player; var move = o.Move;
            var S = new Vector2(v.StartPoint.x, v.StartPoint.z); var A = Near(g, S, 6f, 80f, 0.25f);
            if (!A.HasValue) { Expect(false, name + ": no spot"); yield break; }
            var a = A.Value; var w0 = a + new Vector2(0f, -10f); var w1 = a + new Vector2(0f, 10f);
            System.Func<Vector2, Vector3> on = q => new Vector3(q.x, g.SurfaceHeight(q.x, q.y), q.y);
            p.Place(on(w0) + Vector3.up * 0.1f, 0f); yield return Frames(10);
            int bakes0 = ch.Bakes, frames = 0, jumps = 0; float worstStep = 0f, lo = float.MaxValue, hi = float.MinValue; var last = p.transform.position;
            var run = move.Drive("perf walk", new[] { on(w0), on(w1) }, false, 60f);
            float give = Time.realtimeSinceStartup + 60f;
            float gap = 0f, gapAt = 0f, lastReal = Time.realtimeSinceStartup; give += 120f; // a whole-editor stall of ~60 s happens now and then in batch on this PC (not the chunks: timed)
            while (move.Driving && Time.realtimeSinceStartup < give)
            {
                yield return null; frames++;
                float nowR = Time.realtimeSinceStartup; if (nowR - lastReal > gap) { gap = nowR - lastReal; gapAt = run.Time; } lastReal = nowR;
                var q = p.transform.position; var d = q - last; d.y = 0f; float st = d.magnitude; worstStep = Mathf.Max(worstStep, st);
                if (!(q.x == q.x && q.y == q.y && q.z == q.z) && jumps++ < 5) Log($"{name}: NOT FINITE position at frame {frames}");
                float off = q.y - p.SupportHeight(q.x, q.z); lo = Mathf.Min(lo, off); hi = Mathf.Max(hi, off);
                if (st > 1f && jumps++ < 5) Log($"{name}: JUMP frame {frames} dt {Time.deltaTime:0.000} from {last} to {q}, stale {ch.StaleColliders}, bakes +{ch.Bakes - bakes0}");
                last = q;
            }
            move.StopDriving(); v.Input.enabled = false;
            var end = p.transform.position; float left = Vector2.Distance(new Vector2(end.x, end.z), w1);
            Expect(jumps == 0 && left < 1.5f && run.Dist > 18f && lo > -0.2f && hi < 0.25f,
                $"{name}: walked {run.Dist:0.0} m in {run.Time:0.0} s, {frames} frames, ends {left:0.0} m from the goal, longest step {worstStep:0.00} m, jumps {jumps}, feet less support {lo:0.00}..{hi:0.00} m, bakes +{ch.Bakes - bakes0}, longest real-time stall {gap:0.00} s at game {gapAt:0.0} s; the run says done {run.Done}, timed out {run.TimedOut}, ended at {run.EndAt}, goal {w1}");
        }

        static void Shot(OneRig o, string name, Vector3 at, Vector3 look, out Color32[] px)
        {
            var v = o.FixedValley; var cam = v.Camera.Cam; v.Camera.enabled = false;
            cam.transform.position = at; cam.transform.LookAt(look);
            const int Wd = 1280, Ht = 720;
            var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            px = tex.GetPixels32();
            System.IO.File.WriteAllBytes(Stills + name + ".png", tex.EncodeToPNG()); Object.DestroyImmediate(tex);
            Debug.Log($"PERFCHECK still {name}");
        }

        static void Compare(string what, Color32[] a, Color32[] b)
        {
            long sum = 0; int worst = 0, over8 = 0;
            for (int k = 0; k < a.Length; k++)
            {
                int d = Mathf.Max(Mathf.Abs(a[k].r - b[k].r), Mathf.Abs(a[k].g - b[k].g), Mathf.Abs(a[k].b - b[k].b));
                sum += d; worst = Mathf.Max(worst, d); if (d > 8) over8++;
            }
            float mean = sum / (float)a.Length, share = over8 / (float)a.Length;
            Expect(mean < 1f && share < 0.005f, $"{what}: the PERF-1 drawing vs a full redraw differ by {mean:0.00} levels on average (of 255), the most {worst}, {share * 100f:0.000}% of pixels by more than 8");
        }

        static IEnumerator Run()
        {
            float give = Time.realtimeSinceStartup + 90f;
            while ((O == null || !O.Ready) && Time.realtimeSinceStartup < give) yield return null;
            var o = O; if (o == null || !o.Ready) { Fail("scene never got ready"); yield break; }
            yield return Frames(10);
            var v = o.FixedValley; var snow = o.Snow; var ch = v.Chunks;
            o.InputOn = false; o.Dig.UseInput = false; o.Dig.HasAimOverride = true; v.Input.enabled = false;
            snow.SetWeatherNow(WeatherKind.Calm); snow.TimeScale = 1f;
            bool sink0 = o.Move.Sink;
            Log($"collider rule: bake within {ch.ColliderNearM:0} m of a body, else after {ch.ColliderDelayS:0.0} s, {ch.BakesPerFrame} a frame by the timer; firm collider {ch.CollideOnFirm}");

            float keepNear = ch.ColliderNearM; ch.ColliderNearM = 1e6f;
            yield return Walk(o, "0a the walk, every collider baked at once (as before)");
            ch.ColliderNearM = keepNear;
            yield return Walk(o, "0b the walk, the near-or-later bake");
            yield return Case(o, "1 firm collider, fresh pit", true, true);
            yield return Case(o, "2 firm collider, fresh drift", true, false);
            yield return Case(o, "3 drawn collider, fresh pit", false, true);
            yield return Case(o, "4 drawn collider, fresh drift", false, false);
            if (o.Move.Sink != sink0) o.Move.SetSink(sink0);

            // the blizzard pairs: 20 s of blizzard at x60 drawn by the PERF-1 rules (3 mm near, coarser out in the fog), then the same
            // moment redrawn in full; at midday, one view at the feet and one out to the fog
            var g = v.Ground; var s = new Vector2(v.StartPoint.x, v.StartPoint.z);
            v.Player.Place(new Vector3(s.x, 0f, s.y), 0f);
            snow.SetWeatherNow(WeatherKind.Blizzard); snow.TimeScale = 60f;
            float until = Time.realtimeSinceStartup + 20f; while (Time.realtimeSinceStartup < until) yield return null;
            snow.TimeScale = 0f; if (o.Clock != null) o.Clock.Set(10f * 60f);
            int wait = 0; while ((ch.Waiting > 0 || wait < 10) && wait++ < 600) yield return null;
            float fogA = RenderSettings.fogStartDistance, fogB = RenderSettings.fogEndDistance;
            int cpc = ch.CellsPerChunk, coarse = 0;
            for (int cz = 0; cz < ch.ChunksZ; cz++) for (int cx = 0; cx < ch.ChunksX; cx++) if (ch.RedrawEpsAt(cx, cz) > ch.RedrawEps * 1.5f) coarse++;
            // both sets of pictures are taken in this one editor step: no frame (no drift, no flakes) passes between them
            var feetAt = new Vector3(s.x + 6f, g.SurfaceHeight(s.x + 6f, s.y - 8f) + 2.4f, s.y - 8f); var feetLook = new Vector3(s.x, g.SurfaceHeight(s.x, s.y + 6f), s.y + 6f);
            var farAt = new Vector3(s.x, g.SurfaceHeight(s.x, s.y) + 2.0f, s.y); var farLook = new Vector3(s.x, g.SurfaceHeight(s.x, s.y + 40f) + 0.5f, s.y + 40f);
            Shot(o, "perf1_blizzard_a_filtered", feetAt, feetLook, out var a1);
            Shot(o, "perf1_blizzard_far_a_filtered", farAt, farLook, out var a2);
            float keepEps = ch.RedrawEps; ch.RedrawEps = 0f;
            for (int cz = 0; cz < ch.ChunksZ; cz++) for (int cx = 0; cx < ch.ChunksX; cx++) ch.Touch(cx * cpc, cz * cpc);
            ch.Flush(); ch.RedrawEps = keepEps;
            Shot(o, "perf1_blizzard_b_full_redraw", feetAt, feetLook, out var b1);
            Shot(o, "perf1_blizzard_far_b_full_redraw", farAt, farLook, out var b2);
            Log($"blizzard at midday: fog {fogA:0}-{fogB:0} m, {coarse} of {ch.ChunksX * ch.ChunksZ} chunks on a coarser threshold than {ch.RedrawEps * 1000f:0} mm (up to {ch.RedrawFarEps * 100f:0} cm)");
            Compare("blizzard stills at the feet", a1, b1); Compare("blizzard stills out to the fog", a2, b2);
            v.Camera.enabled = true; snow.SetWeatherNow(WeatherKind.Calm); snow.TimeScale = 1f;
        }
    }
}
