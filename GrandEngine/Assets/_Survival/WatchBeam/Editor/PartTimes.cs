using System.Collections; using System.Collections.Generic; using System.Linq; using GE.Survival.FireScene; using GE.Survival.Terrain; using UnityEngine;
namespace GE.Survival.WatchBeam.EditorTools
{
    // SNOW-EDGE-2: what is inside two slow parts, read from outside (nothing in the fire or the trees is changed by it).
    public static class PartTimes
    {
        // every cell the trees lay round a place, one by one: which of them takes the time, first and second time asked
        public static void Trees(TerrainOne T, Vector3 at, System.Action<string> say)
        {
            var r = TerrainTrees.TreeRule.Default; var w = T.WorldPos(at); var c0 = TerrainTrees.CellOf(w.x, w.z, r.CellM); int n = Mathf.CeilToInt(T.Trees.radiusM / r.CellM); var sw = new System.Diagnostics.Stopwatch();
            for (int pass = 0; pass < 2; pass++)
            {
                var ms = new List<(double ms, Vector2Int c, bool tree, Vector2 pos)>();
                for (int z = -n; z <= n; z++) for (int x = -n; x <= n; x++) { var c = c0 + new Vector2Int(x, z); sw.Restart(); bool has = TerrainTrees.TreeInCell(T.Gen, c, out var t, r); ms.Add((sw.Elapsed.TotalMilliseconds, c, has, t.Pos)); }
                var by = ms.OrderByDescending(x => x.ms).ToList();
                say($"PARTS trees, pass {pass + 1}: {ms.Count} cells, {ms.Count(x => x.tree)} trees, {ms.Sum(x => x.ms):0.0} ms together; without the six dearest {by.Skip(6).Sum(x => x.ms):0.0}; dearest: " + string.Join("; ", by.Take(6).Select(x => $"cell {x.c.x},{x.c.y} ({(x.c - c0).x:+0;-0;0},{(x.c - c0).y:+0;-0;0} from him) {x.ms:0.0} ms{(x.tree ? " tree" : "")}")));
            }
        }
        static Dictionary<string, Vector3> Now(TerrainOne T) { var d = new Dictionary<string, Vector3>(); foreach (Transform h in T.Trees.transform) if (h.name.StartsWith("trees ") && h.childCount > 0) d[h.name] = h.GetChild(0).position; return d; }
        static int InView(TerrainOne T, Camera c) { int n = 0; foreach (var p in Now(T).Values) { var v = c.WorldToViewportPoint(p + Vector3.up * 3f); if (v.z > 0f && v.x > 0f && v.x < 1f && v.y > 0f && v.y < 1f) n++; } return n; }
        // the same load with the trees laid the old way and the new way, in turn; then he goes a long way over new land at a run
        public static IEnumerator TreeLoads(TerrainOne T, System.Func<Camera> cam, System.Func<IEnumerator> away, System.Action load, System.Action<float> go, System.Action<string> shot, System.Action<string> say)
        {
            Dictionary<string, Vector3> oldSet = null;
            for (int pass = 0; pass < 8; pass++)
            {
                bool old = pass % 2 == 0, pic = pass >= 6; T.Trees.OldWay = old; yield return away(); float w0 = Time.realtimeSinceStartup; load(); float ms0 = T.Trees.LoadLayMs; yield return new WaitForEndOfFrame(); int first = InView(T, cam()); float lay = T.Trees.LoadLayMs;
                if (pic) { shot(old ? "old" : "new"); T.Trees.OldWay = false; continue; }
                yield return null; float t0 = Time.realtimeSinceStartup; var fr = new List<(float at, float ms)>(); int full = -1, n = 0; int last = -1;
                while (Time.realtimeSinceStartup - t0 < 4f) { yield return null; n++; fr.Add((Time.realtimeSinceStartup - t0, Time.unscaledDeltaTime * 1000f)); if (T.Trees.Count != last) { last = T.Trees.Count; full = n; } }
                var set = Now(T); int then = InView(T, cam()); float off = set.Count == 0 ? 0f : set.Values.Max(p => T.Ground.Contains(p.x, p.z) ? Mathf.Abs(p.y - T.Ground.SurfaceHeight(p.x, p.z)) : 0f);
                say($"TREES load {pass / 2 + 1}, {(old ? "OLD way" : "NEW way")}: in his view in the loading frame's own picture {first} trees, 4 s later {then}; {set.Count} trees in all, the last laid {full} frames after the load; {(old ? "" : $"laid within the loading frame in {lay:0.0} ms; ")}a tree stands at most {off:0.00} m off the ground under it; frames after the load: {fr.Count(x => x.at < 1f && x.ms > 25f)} of {fr.Count(x => x.at < 1f)} over 25 ms in the first second, dearest " + string.Join(", ", fr.Where(x => x.at < 2f).OrderByDescending(x => x.ms).Take(4).Select(x => $"{x.ms:0.0} at {x.at:0.00} s")));
                if (old) oldSet = set; else { int miss = oldSet.Count(k => !set.ContainsKey(k.Key)), more = set.Count(k => !oldSet.ContainsKey(k.Key)); float moved = set.Where(k => oldSet.ContainsKey(k.Key)).Select(k => (k.Value - oldSet[k.Key]).magnitude).DefaultIfEmpty(0f).Max(); say($"TREES {(miss == 0 && more == 0 && moved < 0.05f ? "ok" : "FAIL")}: the same trees both ways: {miss} missing, {more} more, moved at most {moved:0.000} m"); }
            }
            foreach (bool old in new[] { true, false, true, false })
            {
                T.Trees.OldWay = old; yield return away(); load(); for (float s = 0f; s < 3f; s += Time.unscaledDeltaTime) yield return null; float m = 0f, most = 0f; int over = 0, n = 0, wait = 0; float t0 = Time.realtimeSinceStartup;
                while (Time.realtimeSinceStartup - t0 < 30f) { m += 7f * Mathf.Min(Time.deltaTime, 0.05f); go(m); yield return null; float ms = Time.unscaledDeltaTime * 1000f; n++; if (ms > 25f) over++; most = Mathf.Max(most, ms); wait = Mathf.Max(wait, T.Trees.Waiting); }
                for (int k = 0; k < 60; k++) yield return null; say($"TREES at a run {m:0} m, {(old ? "OLD way" : "NEW way")}: {over} of {n} frames over 25 ms ({100f * over / n:0.0} %), worst {most:0.0}; most cells waiting {wait}, at the end {T.Trees.Waiting}; {Now(T).Count} trees");
            }
            T.Trees.OldWay = false;
        }
        // the fire for some seconds. Its component is switched off and its own Update called from here in the same frame, so a clock can stand on both
        // sides of it; the wood model's step tells its own times (WoodFire.StepMs, PartMs). Then its pieces that only look or draw, once more by themselves
        public static IEnumerator Fire(WoodFireRig f, float seconds, string who, System.Action<string> say)
        {
            const System.Reflection.BindingFlags F = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public;
            System.Action Call(object o, string n) => (System.Action)System.Delegate.CreateDelegate(typeof(System.Action), o, o.GetType().GetMethod(n, F, null, System.Type.EmptyTypes, null));
            System.Action<float> CallF(object o, string n) => (System.Action<float>)System.Delegate.CreateDelegate(typeof(System.Action<float>), o, o.GetType().GetMethod(n, F, null, new[] { typeof(float) }, null));
            var upd = Call(f, "Update"); var solo = new (string n, System.Action a)[] { ("Aim", Call(f, "Aim")), ("ShowWood", Call(f, "ShowWood")), ("ShowFires", () => { }), ("Hud", Call(f, "Hud")), ("the snow over the wood, read only", () => { }) }; var fires = CallF(f, "ShowFires"); var cover = CallF(f.W, "SnowCover"); solo[2].a = () => fires(0f); solo[4].a = () => cover(0f);
            var rows = new List<(double all, double step, double[] p, int n, int gc)>(); var sum = new double[solo.Length]; int g = 0; var sw = new System.Diagnostics.Stopwatch(); f.enabled = false; float t0 = Time.realtimeSinceStartup;
            // the wind rays at the wood (GridWoodSnow keeps one answer a square metre for 2 s): how many are asked in each Update, and what they cost. The same rays, counted
            var gs = f.W.Snow as GridWoodSnow; var ask = gs?.RayShelter; int rn = 0; double rms = 0; var rsw = new System.Diagnostics.Stopwatch(); var rays = new List<(float at, int n, double ms, double all)>();
            System.Func<Vector3, float> count = v => { rsw.Restart(); float o = ask(v); rms += rsw.Elapsed.TotalMilliseconds; rn++; return o; }; // WindShelter sets the hook anew every frame, so the counter goes in before each Update
            while (Time.realtimeSinceStartup - t0 < seconds)
            {
                rn = 0; rms = 0; if (ask != null) gs.RayShelter = count; int s0 = f.CostSteps; sw.Restart(); upd(); double all = sw.Elapsed.TotalMilliseconds; if (rn > 0) rays.Add((Time.realtimeSinceStartup - t0, rn, rms, all)); int cnt = f.CostSteps - s0; rows.Add((all, cnt > 0 ? f.W.StepMs : 0, cnt > 0 ? (double[])f.W.PartMs.Clone() : new double[4], cnt, cnt > 0 ? f.W.StepGcs : 0));
                if (g++ % 5 == 4) for (int i = 0; i < solo.Length; i++) { sw.Restart(); solo[i].a(); sum[i] += sw.Elapsed.TotalMilliseconds; } yield return null;
            }
            if (ask != null) gs.RayShelter = ask;
            say($"PARTS fire, {who}, wind rays: {(ask == null ? "none set" : $"{rays.Count} of {rows.Count} Updates asked any")}; " + string.Join("; ", rays.OrderByDescending(x => x.n).Take(12).OrderBy(x => x.at).Select(x => $"at {x.at:0.00} s {x.n} places {x.ms:0.0} ms of {x.all:0.0}")));
            f.enabled = true; rows.RemoveRange(0, Mathf.Min(3, rows.Count)); var no = rows.Where(x => x.n == 0).ToList(); var on = rows.Where(x => x.n == 1).ToList(); if (no.Count == 0 || on.Count == 0) { say($"PARTS fire: {no.Count} frames without and {on.Count} with a step"); yield break; }
            string Of(List<(double all, double step, double[] p, int n, int gc)> q) => $"whole Update {q.Average(x => x.all):0.00} ms (most {q.Max(x => x.all):0.0}), the step in it {q.Average(x => x.step):0.00} (give {q.Average(x => x.p[0]):0.00} / reach {q.Average(x => x.p[1]):0.00} / snow and move {q.Average(x => x.p[2]):0.00} / fires {q.Average(x => x.p[3]):0.00})";
            say($"PARTS fire, {who}: {f.W.Pieces.Count} pieces, {f.W.LiveSegs} giving heat, {f.W.Groups.Count} fires; {no.Count} frames with no step: {Of(no)}"); say($"PARTS fire, {who}: {on.Count} frames with one step: {Of(on)}; frames with more than one step {rows.Count(x => x.n > 1)}; steps with a garbage collection {on.Count(x => x.gc > 0)}");
            say($"PARTS fire, {who}, by themselves, average ms: " + string.Join("; ", solo.Select((x, i) => $"{x.n} {sum[i] / Mathf.Max(1, g / 5):0.00}")));
            foreach (var x in on.OrderByDescending(x => x.all).Take(5)) say($"PARTS fire, {who}, a dear one: Update {x.all:0.0} ms, step {x.step:0.0} (give {x.p[0]:0.0} / reach {x.p[1]:0.0} / snow and move {x.p[2]:0.0} / fires {x.p[3]:0.0}), collections in it {x.gc}");
        }
    }
}
