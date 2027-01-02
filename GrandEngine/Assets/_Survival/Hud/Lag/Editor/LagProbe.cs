using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using GE.Survival.Loop.EditorTools;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.Profiling;
using UnityEditor.SceneManagement;
using UnityEditorInternal;
using UnityEngine;

namespace GE.Survival.Lag.EditorTools
{
    // LAG-1: starts LagMeter in the editor as the director starts the game, and builds the player it is set beside.
    //   Unity.exe -projectPath GrandEngine -executeMethod GE.Survival.Lag.EditorTools.LagProbe.Run -lag -lagOut <folder> -mySwitches <file>
    //   Unity.exe -batchmode -projectPath GrandEngine -executeMethod GE.Survival.Lag.EditorTools.LagProbe.Build -lagOut <folder>
    public static class LagProbe
    {
        static double t0;
        static string dir;

        static string Arg(string a, string d)
        {
            var all = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(all, a);
            return i >= 0 && i + 1 < all.Length ? all[i + 1] : d;
        }

        public static void Run()
        {
            dir = Path.GetFullPath(Arg("-lagOut", "../lag"));
            Directory.CreateDirectory(dir);
            EditorSceneManager.OpenScene(SleeperStart.LoopScene);
            PlayModeWindow.SetViewType(PlayModeWindow.PlayModeViewTypes.GameView);
            PlayModeWindow.SetCustomRenderingResolution(1920, 888, "LAG 1920x888");
            SleeperStart.Set(true);
            // WALK-PROOF-1: -lagSeed n plays that world (the terrain settings' seed, as the office gates set it; the run's script puts the files back)
            if (int.TryParse(Arg("-lagSeed", ""), out int seed)) foreach (var id in AssetDatabase.FindAssets("t:TerrainSettings")) { var ts = AssetDatabase.LoadAssetAtPath<GE.Survival.Terrain.TerrainSettings>(AssetDatabase.GUIDToAssetPath(id)); ts.newSeedEachPlay = false; ts.seed = seed; EditorUtility.SetDirty(ts); }
            LagMeter.Stretch = Stretch;
            // the names in this class change between Unity versions: whatever counts it has are written down
            LagMeter.More = () => "the Game view's own count (one frame): " + string.Join(", ", typeof(UnityStats).GetProperties().Where(p => p.PropertyType == typeof(int) && (p.Name.ToLower().Contains("batch") || p.Name.ToLower().Contains("draw") || p.Name.ToLower().Contains("shadow") || p.Name.ToLower().Contains("setpass"))).Select(p => $"{p.Name} {p.GetValue(null)}"));
            t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Tick;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void Tick()
        {
            bool late = EditorApplication.timeSinceStartup - t0 > 2400;
            if (!LagMeter.Over && !late) return;
            EditorApplication.update -= Tick;
            Debug.Log(late ? "LAG TIMEOUT" : "LAG DONE");
            EditorApplication.Exit(late ? 2 : 0);
        }

        // the profiler's own table of a stretch: each frame is read as it is made, for the profiler keeps only the last few hundred
        static readonly Dictionary<string, (double self, double total, double kb, double calls)> sums = new Dictionary<string, (double, double, double, double)>();
        static int from, frames;
        static double slowMs;
        static string slow;
        static readonly List<string> slows = new List<string>();
        static void Stretch(string name, bool begin)
        {
            if (begin)
            {
                sums.Clear();
                frames = 0;
                slowMs = 0;
                slow = "";
                slows.Clear();
                ProfilerDriver.profileEditor = false;
                ProfilerDriver.ClearAllFrames();
                ProfilerDriver.enabled = true;
                UnityEngine.Profiling.Profiler.enabled = true;
                from = -1;
                EditorApplication.update += Read;
                return;
            }
            EditorApplication.update -= Read;
            ReadAll(true);
            ProfilerDriver.enabled = false;
            UnityEngine.Profiling.Profiler.enabled = false;
            var b = new StringBuilder();
            b.AppendLine($"=== {name}: {frames} frames of the main thread, ms a frame ===");
            void Table(string title, Func<(double self, double total, double kb, double calls), double> by, int n)
            {
                b.AppendLine(title + "      self   total   KB made   calls");
                foreach (var kv in sums.OrderByDescending(x => by(x.Value)).Take(n)) b.AppendLine($"   {kv.Value.self / frames,8:0.000} {kv.Value.total / frames,8:0.000} {kv.Value.kb / frames,8:0.0} {kv.Value.calls / frames,8:0.0}  {kv.Key}");
            }
            if (frames > 0)
            {
                Table("BY OWN TIME", v => v.self, 45);
                Table("THE GAME'S SCRIPTS (and what they call)", v => v.total, 90);
                Table("BY GARBAGE", v => v.kb, 25);
                b.AppendLine($"THE SLOWEST FRAME, {slowMs:0} ms:\n{slow}\nALL FRAMES OVER 60 ms ({slows.Count}, {(Environment.GetCommandLineArgs().Contains("-lagStops") ? "every frame is read" : "one frame in three is read")}):\n{string.Join("\n", slows.Take(Environment.GetCommandLineArgs().Contains("-lagStops") ? 400 : 40))}");
            }
            File.WriteAllText(Path.Combine(dir, $"profile_{name}.txt"), b.ToString());
        }
        static void Read() => ReadAll(false);
        static readonly List<int> kids = new List<int>();
        static void ReadAll(bool last)
        {
            int newest = ProfilerDriver.lastFrameIndex;
            if (newest < 0) return;
            if (from < 0) from = ProfilerDriver.firstFrameIndex;
            // one frame behind: the newest may still be open; every third is enough while he walks
            for (int f = Math.Max(from, ProfilerDriver.firstFrameIndex); f < newest; f += 1)
            {
                from = f + 1;
                if (f % 3 != 0 && !Environment.GetCommandLineArgs().Contains("-lagStops")) continue; // WALK-PROOF-1: -lagStops reads every frame
                using var v = ProfilerDriver.GetHierarchyFrameDataView(f, 0, HierarchyFrameDataView.ViewModes.MergeSamplesWithTheSameName, HierarchyFrameDataView.columnTotalTime, false);
                if (v == null || !v.valid) continue;
                frames++;
                var one = new List<(double, string)>();
                var seen = new HashSet<string>();
                var stack = new Stack<int>();
                stack.Push(v.GetRootItemID());
                while (stack.Count > 0)
                {
                    int id = stack.Pop();
                    var mine = new List<int>();
                    v.GetItemChildren(id, mine);
                    foreach (int c in mine)
                    {
                        string n = v.GetItemName(c);
                        double self = v.GetItemColumnDataAsDouble(c, HierarchyFrameDataView.columnSelfTime), total = v.GetItemColumnDataAsDouble(c, HierarchyFrameDataView.columnTotalTime);
                        double kb = v.GetItemColumnDataAsDouble(c, HierarchyFrameDataView.columnGcMemory) / 1024.0, calls = v.GetItemColumnDataAsDouble(c, HierarchyFrameDataView.columnCalls);
                        sums.TryGetValue(n, out var s);
                        sums[n] = (s.self + self, s.total + total, s.kb + kb, s.calls + calls);
                        if (total > 0.5) one.Add((self, n));
                        stack.Push(c);
                    }
                }
                double ms = v.frameTimeMs;
                if (ms > 60.0) slows.Add($"   {ms:0} ms (profiler frame {f}): " + string.Join("; ", one.OrderByDescending(x => x.Item1).Take(Environment.GetCommandLineArgs().Contains("-lagStops") ? 8 : 3).Select(x => $"{x.Item1:0} {x.Item2}")));
                if (ms <= slowMs) continue;
                slowMs = ms;
                slow = string.Join("\n", one.OrderByDescending(x => x.Item1).Take(18).Select(x => $"   {x.Item1,8:0.0}  {x.Item2}"));
            }
        }

        // the player: -lagDev a development build, -lagStrict a missing shader set is an error in its log.
        // The office's guard (BuildKeep) refuses the build by itself when a shader would be lost.
        public static void Build()
        {
            dir = Path.GetFullPath(Arg("-lagOut", "../lagplayer"));
            var args = Environment.GetCommandLineArgs();
            var o = new BuildPlayerOptions
            {
                scenes = new[] { SleeperStart.LoopScene },
                locationPathName = Path.Combine(dir, "GrandEngine.exe"),
                target = BuildTarget.StandaloneWindows64,
                targetGroup = BuildTargetGroup.Standalone,
                options = args.Contains("-lagDev") ? BuildOptions.Development : BuildOptions.None,
            };
            bool strict = PlayerSettings.strictShaderVariantMatching;
            BuildReport r;
            try
            {
                if (args.Contains("-lagStrict")) PlayerSettings.strictShaderVariantMatching = true;
                r = BuildPipeline.BuildPlayer(o);
            }
            finally
            {
                PlayerSettings.strictShaderVariantMatching = strict;
                AssetDatabase.SaveAssets();
            }
            Debug.Log($"LAG BUILD {r.summary.result}, {r.summary.totalErrors} errors, {r.summary.totalSize / 1048576} MB, {r.summary.totalTime.TotalSeconds:0} s");
            EditorApplication.Exit(r.summary.result == BuildResult.Succeeded ? 0 : 1);
        }
    }
}
