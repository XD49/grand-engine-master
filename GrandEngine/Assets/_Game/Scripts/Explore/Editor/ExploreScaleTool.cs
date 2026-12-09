using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using UnityEditor.SceneManagement;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace GrandEngine.Explore
{
    // EXP-8 part A: what a 1 km and a 3 km world cost. It measures, it changes no game code. Batch:
    //   -executeMethod GrandEngine.Explore.ExploreScaleTool.Sim     the real game's heat and sim step, raiders spread over the square
    //   -executeMethod GrandEngine.Explore.ExploreScaleTool.Terrain the explore bench's ground, made and drawn (EXP_SCALE = "size,res,density")
    // Every line it logs starts with SCALE.
    public static class ExploreScaleTool
    {
        static double Ms(Stopwatch sw) => sw.Elapsed.TotalMilliseconds;

        public static void Sim()
        {
            Knobs.Reload(); var rnd = new System.Random(8);
            var centre = new Vector2Int(0, 0);
            foreach (int size in new[] { 1000, 3000 })
                foreach (int raiders in new[] { 0, 50, 200 })
                {
                    GrandEngine.Tests.FreshStatics.Begin(); Grid.Clear(); Raider.All.Clear(); Gleaner.All.Clear(); Raider.PackReset(); Ring1.OnForTest = 1;
                    Cmds.Reset(); Players.Reset(); Heat.Points.Clear(); Ruin.ClearAll();
                    
                    Engineer en = null; string err = "";
                    try
                    {
                        // a small base in the middle: the home heat point, 12 chests round it, the player; and far heat points at the
                        // bench's density (5 lights per square km)
                        Heat.Points.Add(new Heat.Point { pos = Grid.ToWorld(centre), r = 12f, heat = 30f, name = "home" });
                        for (int i = 0; i < 12; i++) Chest.Make(centre + new Vector2Int(Mathf.RoundToInt(Mathf.Cos(i * 0.5236f) * 8f), Mathf.RoundToInt(Mathf.Sin(i * 0.5236f) * 8f)));
                        int lights = 5 * size / 1000 * size / 1000;
                        for (int i = 0; i < lights; i++) Heat.Points.Add(new Heat.Point { pos = new Vector3(((float)rnd.NextDouble() - 0.5f) * size, 0f, ((float)rnd.NextDouble() - 0.5f) * size), r = 20f, heat = 15f, name = "light" });
                        en = Engineer.Make(Grid.ToWorld(centre) + Vector3.forward * 3f); Engineer.I = en;
                        for (int i = 0; i < raiders; i++) Ring1Enemy.Spawn(1, new Vector3(((float)rnd.NextDouble() - 0.5f) * size, 0f, ((float)rnd.NextDouble() - 0.5f) * size));
                        const float dt = 0.05f; const int steps = 200;
                        for (int i = 0; i < 20; i++) { Raider.StepAll(dt); Cmds.ApplyAll(); Players.Tick(dt); GrandEngine.Sim.TickBuildings(dt, true); } // warm up
                        long g0 = System.GC.GetTotalMemory(false); var sw = Stopwatch.StartNew(); double tr = 0, tb = 0, th = 0; var s2 = new Stopwatch();
                        for (int i = 0; i < steps; i++)
                        {
                            s2.Restart(); Raider.StepAll(dt); tr += Ms(s2);
                            Cmds.ApplyAll(); Players.Tick(dt);
                            s2.Restart(); GrandEngine.Sim.TickBuildings(dt, true); tb += Ms(s2);
                            s2.Restart(); Heat.Step(dt); th += Ms(s2);
                        }
                        double all = Ms(sw); long g1 = System.GC.GetTotalMemory(false);
                        int alive = 0; foreach (var r in Raider.All) if (!r.dead) alive++;
                        // the one question the player's warmth asks of the field, at random places over the square
                        var q = Stopwatch.StartNew(); int warm = 0; const int asks = 200000;
                        for (int i = 0; i < asks; i++) if (Heat.WarmAt(new Vector3(((i * 7919) % size) - size * 0.5f, 0f, ((i * 104729) % size) - size * 0.5f))) warm++;
                        double ask = Ms(q) / asks * 1e6;
                        Debug.Log($"SCALE sim {size} m, {raiders} raiders ({alive} alive at the end), {Heat.Points.Count} heat points, {Grid.all.Count} buildings: step {all / steps:0.000} ms (raiders {tr / steps:0.000}, buildings+heat {tb / steps:0.000}, heat networks alone {th / steps:0.0000}); garbage {(g1 - g0) / (double)steps / 1024.0:0.0} KB a step; WarmAt {ask:0} ns an ask ({warm * 100.0 / asks:0.00}% warm); warmth cells live {Warmth.LiveCells}");
                    }
                    catch (System.Exception e) { err = e.GetType().Name + ": " + e.Message; Debug.Log($"SCALE sim {size} m, {raiders} raiders: STOPPED by {err}"); }
                    foreach (var g in Gleaner.All.ToArray()) if (g) Object.DestroyImmediate(g.gameObject);
                    if (en) Object.DestroyImmediate(en.gameObject);
                    Engineer.I = null; Ruin.ClearAll(); Raider.All.Clear(); Gleaner.All.Clear(); Raider.PackReset(); Grid.Clear(); Cmds.Reset(); Players.Reset(); Heat.Points.Clear(); Knobs.Reload();
                    GrandEngine.Tests.FreshStatics.End();
                }
            Debug.Log("SCALE sim done");
        }

        // EXP_SCALE = "size_m,res,density" (density: trees and rocks are multiplied by it); one world a run, so memory is read clean
        public static void Terrain()
        {
            Knobs.Reload(); var env = (System.Environment.GetEnvironmentVariable("EXP_SCALE") ?? "1000,1025,1").Split(',');
            float size = float.Parse(env[0]); int res = int.Parse(env[1]); float dens = float.Parse(env[2]); string tag = $"SCALE terrain {size:0} m, heightmap {res} ({size / (res - 1):0.00} m a cell), trees and rocks x{dens:0}";
            EditorSceneManager.OpenScene("Assets/_Game/Scenes/Bench_Explore.unity");
            var b = Object.FindAnyObjectByType<ExploreBench>();
            float trees = Knobs.Get("explore_tree_count", 40f), rocks = Knobs.Get("explore_rock_count", 300f), groves = Knobs.Get("explore_grove_count", 4f);
            Knobs.Set("explore_size_m", size); Knobs.Set("explore_res", res); Knobs.Set("explore_tree_count", trees * dens); Knobs.Set("explore_rock_count", rocks * dens); Knobs.Set("explore_grove_count", groves * dens);
            System.GC.Collect(); long m0 = UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong(), g0 = System.GC.GetTotalMemory(true);
            var sw = Stopwatch.StartNew();
            try { b.Build(1); }
            catch (System.Exception e) { Debug.Log($"{tag}: BUILD STOPPED after {sw.Elapsed.TotalSeconds:0.0} s by {e.GetType().Name}: {e.Message}"); Debug.Log("SCALE terrain done"); return; }
            double build = sw.Elapsed.TotalSeconds; System.GC.Collect();
            long m1 = UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong(), g1 = System.GC.GetTotalMemory(true);
            var W = b.W; int rend = b.GetComponentsInChildren<Renderer>().Length;
            Debug.Log($"{tag}: world dice {b.GenMs / 1000f:0.0} s, whole build {build:0.0} s; memory +{(m1 - m0) / 1048576.0:0} MB native, +{(g1 - g0) / 1048576.0:0} MB managed; {W.Trees.Count} trees, {W.Lands.Count} far things, route tier {W.RouteTier} go {W.RouteGo}, ice crossing {(W.IceA >= 0 ? "yes" : "NO")}, {rend} renderers");
            // drawing: the walker's camera at the fire, 1920 x 1080, each frame read back so the GPU has finished it
            int Wd = 1920, Ht = 1080; var rt = new RenderTexture(Wd, Ht, 24); var tex = new Texture2D(8, 8, TextureFormat.RGBA32, false);
            double Draw(int n)
            {
                var d = Stopwatch.StartNew();
                for (int i = 0; i < n; i++) { b.Tick(1f / 30f, Vector2.zero, new Vector2(3f, 0f), false, false, false); b.Follow(); b.cam.targetTexture = rt; b.cam.Render(); RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, 8, 8), 0, 0); RenderTexture.active = null; }
                b.cam.targetTexture = null; return Ms(d) / n;
            }
            try
            {
                Draw(5); double ms = Draw(40);
                Debug.Log($"{tag}: draw {ms:0.0} ms a frame in batch (about {1000.0 / ms:0} fps; bench tick + camera render + read-back, graphics device: {SystemInfo.graphicsDeviceName})");
            }
            catch (System.Exception e) { Debug.Log($"{tag}: DRAW STOPPED by {e.GetType().Name}: {e.Message}"); }
            Debug.Log("SCALE terrain done");
        }
    }
}
