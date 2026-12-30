using System.Collections.Generic;
using System.Linq;
using GE.Survival.Terrain;
using Unity.Profiling;
using Unity.Profiling.LowLevel.Unsafe;
using UnityEditor.Profiling;
using UnityEditorInternal;
using UnityEngine;

namespace GE.Survival.LoopScene.EditorTools
{
    // FOREST-GEO-1: what a frame costs, and where it goes. -l12kFrames with -l12kForest: he stands 6 s and is moved 200 m at 5 m/s along two fixed routes, the same in every run, three rounds:
    // the game as it is; the drawn trees hidden; as it is again (the PC's own drift shows in the difference of the two). Beside the ms: what is drawn and the code that takes the time.
    // A batch run draws nothing by itself, so its own ms a frame is the code alone. The picture is drawn by hand once a frame, 1920x1080: "draw, code" is the drawing's work on the processor,
    // "draw, with the card" the time until the card has it done. He is kept warm (FORCED). A fourth walk has the editor's profiler on: which script takes how much
    // Only this run's view is changed (renderers off), nothing is saved. -l12kRoutes "name,x,z,x to,z to;..." gives other routes
    public static partial class Land12kStart
    {
        static readonly bool framesOnly = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-l12kFrames") >= 0;
        sealed class Route { public string Name; public Vector2 A, B; }
        static List<Route> routes; static int frRoute, frRound; static bool frWalk; static readonly List<float> frMs = new List<float>(); static float frAt = -1f, frWork, frTrees, frReal;
        static readonly string[] rounds = { "as it is", "drawn trees hidden", "as it is again", "as it is, profiler on" };
        static readonly (string stat, float scale, string unit)[] counts = { ("Batches Count", 1f, "batches"), ("Draw Calls Count", 1f, "draw calls"), ("SetPass Calls Count", 1f, "set-passes"), ("Triangles Count", 0.001f, "thousand triangles"), ("Shadow Casters Count", 1f, "shadow casters") };
        static readonly List<(string name, ProfilerRecorder r)> marks = new List<(string, ProfilerRecorder)>(); static readonly List<ProfilerRecorder> drawn = new List<ProfilerRecorder>(); static double[] markSum, drawnSum;
        static void RecordersOn()
        {
            RecordersOff(); foreach (var c in counts) drawn.Add(ProfilerRecorder.StartNew(ProfilerCategory.Render, c.stat));
            var all = new List<ProfilerRecorderHandle>(); ProfilerRecorderHandle.GetAvailable(all); var had = new HashSet<string>();
            foreach (var h in all)
            {
                var d = ProfilerRecorderHandle.GetDescription(h); if (d.UnitType != ProfilerMarkerDataUnit.TimeNanoseconds) continue; string n = d.Name;
                bool ours = n.Contains("Update()"), big = n == "Main Thread" || n == "Render Thread" || n == "CPU Main Thread Frame Time" || n == "CPU Render Thread Frame Time" || n == "GPU Frame Time" || n == "PlayerLoop" || n == "BehaviourUpdate" || n == "LateBehaviourUpdate" || n == "FixedBehaviourUpdate" || n == "Physics.Simulate" || n == "Physics.Processing" || n == "Gfx.WaitForPresentOnGfxThread" || n == "GC.Collect" || n.StartsWith("UniversalRenderPipeline.RenderSingleCamera") || n == "Render Camera" || n == "Shadows.Draw" || n == "RenderLoop.Draw" || n == "MainLightShadow" || n == "ParticleSystem.Update";
                if (!ours && !big || !had.Add(n)) continue; var r = new ProfilerRecorder(h, 1, ProfilerRecorderOptions.Default | ProfilerRecorderOptions.SumAllSamplesInFrame); r.Start(); marks.Add((n, r));
            }
            markSum = new double[marks.Count]; drawnSum = new double[drawn.Count];
        }
        static void RecordersOff() { foreach (var m in marks) m.r.Dispose(); foreach (var d in drawn) d.Dispose(); marks.Clear(); drawn.Clear(); }
        static RenderTexture frRt; static Texture2D frPix; static double frDraw, frCard; static readonly Dictionary<string, double> byName = new Dictionary<string, double>(); static int byFrames, bySeen;
        static double Ms(long a) => (System.Diagnostics.Stopwatch.GetTimestamp() - a) * 1000.0 / System.Diagnostics.Stopwatch.Frequency;
        // the picture by hand, and one pixel read back: that waits until the card has drawn it
        static void DrawOne(TerrainOne t)
        {
            var cam = t.Camera ? t.Camera.Cam : Camera.main; if (!cam) return; if (!frRt) { frRt = new RenderTexture(1920, 1080, 24); frRt.Create(); frPix = new Texture2D(1, 1, TextureFormat.RGB24, false); } var old = cam.targetTexture; cam.targetTexture = frRt;
            long a = System.Diagnostics.Stopwatch.GetTimestamp(); cam.Render(); frDraw += Ms(a); var was = RenderTexture.active; RenderTexture.active = frRt; frPix.ReadPixels(new Rect(0, 0, 1, 1), 0, 0); RenderTexture.active = was; frCard += Ms(a); cam.targetTexture = old;
        }
        static void ProfSum()
        {
            int i = ProfilerDriver.lastFrameIndex; if (i < 0 || i - bySeen < 10) return; bySeen = i; using (var v = ProfilerDriver.GetHierarchyFrameDataView(i, 0, HierarchyFrameDataView.ViewModes.MergeSamplesWithTheSameName, HierarchyFrameDataView.columnTotalTime, false)) { if (v == null || !v.valid) return; byFrames++; Down(v, v.GetRootItemID(), 0); }
        }
        // the scripts' own updates and the engine's big parts, each by its whole time; under a script's update nothing more is asked
        static void Down(HierarchyFrameDataView v, int id, int depth)
        {
            if (depth > 9) return; var kids = new List<int>(); v.GetItemChildren(id, kids); foreach (int k in kids) { float ms = v.GetItemColumnDataAsFloat(k, HierarchyFrameDataView.columnTotalTime); if (ms < 0.005f) continue; string n = v.GetItemName(k); bool leaf = n.Contains("Update()") || n.Contains("[Invoke]") || n.Contains("[Coroutine"); byName.TryGetValue(n, out double was); byName[n] = was + ms; if (!leaf) Down(v, k, depth + 1); }
        }
        static void TreesDrawn(TerrainOne t, bool show) { foreach (var r in t.ForestView.GetComponentsInChildren<Renderer>(true)) r.enabled = show; }
        static Route RouteOf(string s) { var c = s.Split(','); float N(int i) => float.Parse(c[i], System.Globalization.CultureInfo.InvariantCulture); return new Route { Name = c[0], A = new Vector2(N(1), N(2)), B = new Vector2(N(3), N(4)) }; }
        static void FramesStep(TerrainOne t, float now)
        {
            if (routes == null)
            {
                routes = (Arg("-l12kRoutes") ?? "today's,-178,-65,-52,-125;own wind's,-151,-887,-98,-931").Split(';').Select(RouteOf).ToList(); ClockTo(false); Say($"  FRAMES: picture {Screen.width}x{Screen.height}, vsync {QualitySettings.vSyncCount}, asked rate {Application.targetFrameRate}; {routes.Count} routes, {rounds.Length} rounds; batch, home PC"); frRoute = 0; frRound = 0; frAt = -1f;
            }
            if (!cold) cold = Object.FindAnyObjectByType<GE.Survival.FireScene.ColdBody>(); if (cold) cold.Warmth = cold.Health = 100f;
            if (frRoute >= routes.Count) { TreesDrawn(t, true); RecordersOff(); step = 5; liftAt -= 100f; return; }
            var q = routes[frRoute]; var f = t.Gen.Valley.Forest; fw = GE.Survival.Camp.ForestWood.I;
            if (frAt < 0f)
            {
                if (frRound == 0 && !frWalk) { LayWay(t, q.A, q.B, 200); int n = 0; foreach (var w in way) if (f.Alive(w.x, w.y) > 0.5f) n++; Say($"  ROUTE {q.Name}: from {q.A.x:0}, {q.A.y:0} towards {q.B.x:0}, {q.B.y:0}; {n} of its {way.Count} metres lie in the live forest; trees within 140 m of its start {f.Near(q.A.x, q.A.y, 140f).Count}, of its end {f.Near(way[way.Count - 1].x, way[way.Count - 1].y, 140f).Count}; {(way[0] - Wake(t)).magnitude:0} m from where he wakes"); }
                var a = way[0]; ClockTo(false); if (!frWalk) t.Player.Teleport(new Vector3(a.x, t.Gen.Height(a.x, a.y) + 1.2f, a.y), Mathf.Atan2(q.B.x - q.A.x, q.B.y - q.A.y) * Mathf.Rad2Deg); frAt = now; frMs.Clear(); frWork = frTrees = frReal = 0f; frDraw = frCard = 0; RecordersOff(); return;
            }
            // the land's window, its trees and the ground round him settle first
            float s = now - frAt, settle = frWalk ? 1f : 10f, last = settle + (frWalk ? 40f : 6f); bool hide = frRound == 1, asks = frRound == 3; if (hide) TreesDrawn(t, false);
            if (frWalk) { float go = Mathf.Min(way.Count - 1.01f, Mathf.Max(0f, s - settle) * 5f); var at = WayAt(go); var d = (WayAt(Mathf.Min(go + 1f, way.Count - 1.01f)) - WayAt(Mathf.Max(0f, go - 1f))).normalized; t.Player.Teleport(new Vector3(at.x, t.Player.SupportHeight(at.x, at.y) + 0.1f, at.y), Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg); t.Player.Controller.Move(Vector3.down * 0.3f); }
            if (s < settle) return; if (marks.Count == 0) { RecordersOn(); frDraw = frCard = 0; if (asks) { byName.Clear(); byFrames = 0; bySeen = 0; ProfilerDriver.ClearAllFrames(); ProfilerDriver.profileEditor = false; ProfilerDriver.enabled = true; UnityEngine.Profiling.Profiler.enabled = true; } return; }
            if (asks) ProfSum(); else DrawOne(t);
            frMs.Add(1000f * Time.unscaledDeltaTime); frWork += (fw ? fw.WorkMs : 0f) + t.ForestView.WorkMs; frTrees += t.ForestView.TreesUp; frReal += fw ? fw.Real : 0; for (int k = 0; k < marks.Count; k++) markSum[k] += marks[k].r.LastValue; for (int k = 0; k < drawn.Count; k++) drawnSum[k] += drawn[k].LastValue;
            if (s < last) return;
            if (asks) { ProfilerDriver.enabled = false; UnityEngine.Profiling.Profiler.enabled = false; Say($"  PROFILER {(frWalk ? "WALK " : "STAND")} {q.Name}, {byFrames} frames read, ms a frame: " + string.Join("; ", byName.OrderByDescending(x => x.Value).Where(x => x.Value / Mathf.Max(1, byFrames) > 0.02).Take(45).Select(x => $"{x.Key.Replace(" [Invoke]", "")} {x.Value / Mathf.Max(1, byFrames):0.00}"))); }
            int c = frMs.Count; var o = frMs.OrderBy(x => x).ToList(); Say($"  {(frWalk ? "WALK " : "STAND")} {q.Name}, {rounds[frRound]}: {frMs.Average():0.0} ms a frame, middle {o[c / 2]:0.0}, 95 in 100 under {o[c * 95 / 100]:0.0}, slowest {o[c - 1]:0}; {c} frames; the forest's own work {frWork / c:0.00} ms; trees drawn or held {frTrees / c:0}, real {frReal / c:0}");
            if (!asks) Say($"      the picture by hand (inside the ms a frame): draw, code {frDraw / c:0.00} ms; draw, with the card {frCard / c:0.00} ms; so all else {frMs.Average() - frCard / c:0.0} ms");
            Say("      drawn: " + string.Join(", ", counts.Select((x, k) => $"{drawnSum[k] / c * x.scale:0} {x.unit}"))); var top = Enumerable.Range(0, marks.Count).OrderByDescending(k => markSum[k]).Where(k => markSum[k] / c > 20000.0).Take(22); Say("      ms: " + string.Join("; ", top.Select(k => $"{marks[k].name.Replace(" [Invoke]", "")} {markSum[k] / c / 1e6:0.00}")));
            RecordersOff(); frAt = -1f; if (!frWalk) { frWalk = true; return; } frWalk = false; if (hide) TreesDrawn(t, true); if (++frRound >= rounds.Length) { frRound = 0; frRoute++; }
        }
    }
}
