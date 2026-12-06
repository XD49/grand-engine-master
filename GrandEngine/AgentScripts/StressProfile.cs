// C1-3 stress: the 20x map in Play mode, the profiler on for 120 frames, the top samples by self time (merged by name).
using UnityEditor.Profiling;
using UnityEditorInternal;

await Wait.Until(() => GrandEngine.Engineer.I != null && GrandEngine.EngineCore.I != null, 20000); await System.Threading.Tasks.Task.Delay(1500);
GrandEngine.Knobs.Set("field_shape", 1f); GrandEngine.Knobs.Set("field_base_m", 500f);
await System.Threading.Tasks.Task.Delay(500);
var smap = GrandEngine.StressMap.Build(20f);
var mid = smap.Middle;
GrandEngine.Engineer.I.transform.position = new UnityEngine.Vector3(mid.x, GrandEngine.Engineer.I.transform.position.y, mid.z);
GrandEngine.IsoCamera.SetMode(GrandEngine.ViewMode.Third);
int f = 0; await Wait.Until(() => { smap.FeedDrain(); return ++f >= 200; }, 120000);
ProfilerDriver.ClearAllFrames();
ProfilerDriver.enabled = true; UnityEngine.Profiling.Profiler.enabled = true;
f = 0; await Wait.Until(() => { smap.FeedDrain(); return ++f >= 120; }, 120000);
ProfilerDriver.enabled = false;
int last = ProfilerDriver.lastFrameIndex, first = System.Math.Max(ProfilerDriver.firstFrameIndex, last - 100);
var self = new System.Collections.Generic.Dictionary<string, double>(); var tot = new System.Collections.Generic.Dictionary<string, double>();
int frames = 0;
var kids = new System.Collections.Generic.List<int>();
for (int fr = first; fr <= last; fr++)
{
    using (var v = ProfilerDriver.GetHierarchyFrameDataView(fr, 0, HierarchyFrameDataView.ViewModes.MergeSamplesWithTheSameName, HierarchyFrameDataView.columnSelfTime, false))
    {
        if (v == null || !v.valid) continue;
        frames++;
        var stack = new System.Collections.Generic.Stack<(int id, string path, int depth)>();
        stack.Push((v.GetRootItemID(), "", 0));
        while (stack.Count > 0)
        {
            var (id, path, depth) = stack.Pop();
            kids.Clear(); v.GetItemChildren(id, kids);
            foreach (var c in kids)
            {
                string nm = v.GetItemName(c);
                string p = depth < 3 ? (path == "" ? nm : path + " > " + nm) : path;
                double s = v.GetItemColumnDataAsDouble(c, HierarchyFrameDataView.columnSelfTime);
                double t = v.GetItemColumnDataAsDouble(c, HierarchyFrameDataView.columnTotalTime);
                self[nm] = (self.TryGetValue(nm, out var a) ? a : 0) + s;
                if (depth < 4) { string key = (path == "" ? "" : path + " > ") + nm; tot[key] = (tot.TryGetValue(key, out var b) ? b : 0) + t; }
                stack.Push((c, depth < 4 ? (path == "" ? nm : path + " > " + nm) : path, depth + 1));
            }
        }
    }
}
var ks = new System.Collections.Generic.List<string>(self.Keys); ks.Sort((p, q) => self[q].CompareTo(self[p]));
var sb = new System.Text.StringBuilder($"PROFILE 20x third person, {frames} frames (main thread, ms per frame)\nSELF:\n");
for (int i = 0; i < System.Math.Min(25, ks.Count); i++) sb.Append($"  {self[ks[i]] / frames,7:0.000}  {ks[i]}\n");
var kt = new System.Collections.Generic.List<string>(tot.Keys); kt.Sort((p, q) => tot[q].CompareTo(tot[p]));
sb.Append("TOTAL (to depth 4):\n");
for (int i = 0; i < System.Math.Min(40, kt.Count); i++) sb.Append($"  {tot[kt[i]] / frames,7:0.000}  {kt[i]}\n");
GrandEngine.Knobs.Reload();
return sb.ToString();
