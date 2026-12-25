using System.Collections.Generic; using System.Linq; using UnityEditorInternal; using UnityEditor.Profiling; using UnityEngine;
namespace GE.Survival.WatchBeam.EditorTools
{
    // SNOW-EDGE-2: which scripts and engine parts fill the slow frames. Whole frames from Unity's profiler, read after the time is over, so the
    // reading costs the frames nothing. A part's time is its own, without what it calls. Works the same on a recording of a build.
    public static class FrameNames
    {
        static int keep = -1; static System.Reflection.PropertyInfo len; static int Long { get { len ??= typeof(ProfilerDriver).Assembly.GetTypes().First(x => x.Name == "ProfilerUserSettings").GetProperty("frameCount", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic); return (int)len.GetValue(null); } set { _ = Long; len.SetValue(null, value); } } // the profiler window's own setting, put back in End
        public static float LoadAt; // the load happened at this profiler frame
        public static int First;
        public static void Room() { if (keep < 0) keep = Long; Long = 2000; ProfilerDriver.ClearAllFrames(); }
        public static void Begin() { if (keep < 0) keep = Long; Long = 2000; ProfilerDriver.ClearAllFrames(); ProfilerDriver.profileEditor = false; UnityEngine.Profiling.Profiler.enabled = true; ProfilerDriver.enabled = true; }
        public static void Stop() { ProfilerDriver.enabled = false; UnityEngine.Profiling.Profiler.enabled = false; }
        public static void End() { ProfilerDriver.ClearAllFrames(); if (keep >= 0) Long = keep; keep = -1; }
        public class Fr { public int f; public float at, ms; public long gc; public Dictionary<string, float> self = new Dictionary<string, float>(); }
        // from the first frame AFTER the longest one (the loading frame itself)
        public static List<Fr> Read(bool afterLongest)
        {
            var o = new List<Fr>(); int a = ProfilerDriver.firstFrameIndex, b = ProfilerDriver.lastFrameIndex; if (a < 0) return o; var kids = new List<int>(); int s = a; float best = 0f;
            if (afterLongest) for (int f = a; f <= b; f++) { using var r = ProfilerDriver.GetRawFrameDataView(f, 0); if (r != null && r.valid && r.frameTimeMs > best) { best = r.frameTimeMs; s = f + 1; } }
            float t = 0f; LoadAt = best;
            for (int f = s; f <= b; f++)
            {
                using var v = ProfilerDriver.GetHierarchyFrameDataView(f, 0, HierarchyFrameDataView.ViewModes.MergeSamplesWithTheSameName, HierarchyFrameDataView.columnDontSort, false); if (v == null || !v.valid) continue;
                var fr = new Fr { f = f, ms = v.frameTimeMs, at = t }; t += v.frameTimeMs * 0.001f; var st = new Stack<(int id, string by)>(); st.Push((v.GetRootItemID(), ""));
                while (st.Count > 0)
                {
                    var (id, by) = st.Pop(); string n = v.GetItemName(id); if (n.EndsWith("[Invoke]") || n.Contains("[Coroutine")) by = n.Replace(" [Invoke]", ""); else if (n.StartsWith("GE.")) by = n;
                    float sm = v.GetItemColumnDataAsFloat(id, HierarchyFrameDataView.columnSelfTime); string key = by == "" || by == n || n.StartsWith(by) ? n.Replace(" [Invoke]", "") : by + " > " + n; if (id != v.GetRootItemID()) { fr.self[key] = (fr.self.TryGetValue(key, out var q) ? q : 0f) + sm; if (n == "GC.Alloc") fr.gc += (long)v.GetItemColumnDataAsFloat(id, HierarchyFrameDataView.columnGcMemory); }
                    kids.Clear(); v.GetItemChildren(id, kids); foreach (var c in kids) st.Push((c, by));
                }
                o.Add(fr);
            }
            return o;
        }
        static string L(IEnumerable<KeyValuePair<string, float>> d, int n, float least) => string.Join("; ", d.Where(x => x.Value >= least).OrderByDescending(x => x.Value).Take(n).Select(x => $"{x.Key} {x.Value:0.0}"));
        public static void Tell(string who, List<Fr> fr, System.Action<string> say)
        {
            if (fr.Count < 10) { say($"NAMES {who}: only {fr.Count} frames"); return; }
            var mid = fr.Select(x => x.ms).OrderBy(x => x).ToList()[fr.Count / 2]; var calm = fr.Where(x => x.ms <= mid).ToList(); Dictionary<string, float> Mean(List<Fr> g) { var d = new Dictionary<string, float>(); foreach (var x in g) foreach (var kv in x.self) d[kv.Key] = (d.TryGetValue(kv.Key, out var q) ? q : 0f) + kv.Value / g.Count; return d; }
            var c0 = Mean(calm); say($"NAMES {who}: the loading frame {LoadAt:0} ms; {fr.Count} frames after it, middle {mid:0.0} ms; GC allocations a frame {fr.Average(x => x.gc) / 1024f:0} KB; an ordinary frame ({calm.Average(x => x.ms):0.0} ms): {L(c0, 12, 0.15f)}");
            foreach (var (a, b) in new[] { (0f, 1f), (1f, 10f) })
            {
                var g = fr.Where(x => x.at >= a && x.at < b).ToList(); var slow = g.Where(x => x.ms > 25f).ToList(); if (slow.Count == 0) { say($"NAMES {who}, {a:0}-{b:0} s: none of {g.Count} frames over 25 ms"); continue; }
                var s0 = Mean(slow); say($"NAMES {who}, {a:0}-{b:0} s: {slow.Count} of {g.Count} frames over 25 ms, {slow.Average(x => x.ms):0.0} ms on average; MORE than in an ordinary frame: {L(s0.Select(x => new KeyValuePair<string, float>(x.Key, x.Value - (c0.TryGetValue(x.Key, out var q) ? q : 0f))), 14, 0.15f)}");
                var by = new Dictionary<string, int>(); foreach (var x in slow) { var top = x.self.OrderByDescending(kv => kv.Value - (c0.TryGetValue(kv.Key, out var q) ? q : 0f)).First().Key; by[top] = (by.TryGetValue(top, out var n) ? n : 0) + 1; } say($"NAMES {who}, {a:0}-{b:0} s, the biggest extra part of each slow frame: {string.Join("; ", by.OrderByDescending(x => x.Value).Select(x => $"{x.Key} x{x.Value}"))}");
            }
            foreach (var x in fr.Where(x => x.at < 10f).OrderByDescending(x => x.ms).Take(6)) say($"NAMES {who}, a worst one: {x.ms:0.0} ms at {x.at:0.00} s, {x.gc / 1024} KB: {L(x.self, 9, 0.3f)}");
        }
    }
}
