using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Terrain;
using GE.Survival.Terrain.EditorTools;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // BIOME-1 stills for the Lead (shape and water): Survival_Terrain1bWood (the Night1 camp kit at the spawn), seed 1 by default.
    // Day views at the spawn (up the valley, toward the pond), the F2 high view, the F3 map on screen, and a wade: the walker put in
    // the pond, walking, its speed against the dry floor's. Checks: no water at the spawn, no born snow on a water point, the wade
    // slower than the floor, no errors.
    //   -executeMethod GE.Survival.FireScene.EditorTools.Biome1Stills.RunAndQuit   (windowed; about 2 min)
    public static class Biome1Stills
    {
        const double LimitS = 600;
        static IEnumerator run; static int errors, fails; static readonly List<string> lines = new List<string>(); static bool running; static double t0;
        public static int Seed = 1;
        static string Stills => Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/playtest/biome1"));
        static void Log(string s) { lines.Add(s); Debug.Log("BIOME1 " + s); }
        static void Check(string what, bool ok) { if (!ok) fails++; Log((ok ? "PASS " : "FAIL ") + what); }
        static void OnLog(string msg, string stack, LogType type) { if (type == LogType.Error || type == LogType.Exception) { errors++; if (errors < 8) lines.Add("error: " + msg + " | " + (stack ?? "").Split('\n')[0]); } }

        public static void RunAndQuit()
        {
            if (EditorApplication.isPlaying) { Debug.LogError("BIOME1: stop Play first"); return; }
            errors = 0; fails = 0; lines.Clear(); running = true;
            var args = System.Environment.GetCommandLineArgs(); for (int k = 0; k < args.Length - 1; k++) if (args[k] == "-biomeSeed") int.TryParse(args[k + 1], out Seed);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(Terrain1bWoodScene.ScenePath);
            var t = AssetDatabase.LoadAssetAtPath<TerrainSettings>(Terrain1Tools.SettingsPath); t.newSeedEachPlay = false; t.seed = Seed; // in memory only
            run = null; t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void Step()
        {
            if (!running) { if (!EditorApplication.isPlaying) { EditorApplication.update -= Step; EditorApplication.Exit(fails == 0 && errors == 0 ? 0 : 1); } return; }
            if (EditorApplication.timeSinceStartup - t0 > LimitS) { Done("timeout"); return; }
            if (!EditorApplication.isPlaying) return;
            run ??= Gate();
            try { if (!Next(run)) Done("done"); } catch (System.Exception e) { Log("exception: " + e); Done("exception"); }
        }
        static readonly Stack<IEnumerator> stack = new Stack<IEnumerator>();
        static bool Next(IEnumerator root)
        {
            if (stack.Count == 0) stack.Push(root);
            while (stack.Count > 0) { var top = stack.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) { stack.Push(inner); continue; } return true; } stack.Pop(); }
            return false;
        }
        static void Done(string why)
        {
            running = false; Application.logMessageReceived -= OnLog;
            if (why != "done") fails++;
            Log($"VERDICT {(fails == 0 && errors == 0 ? "PASS" : "FAIL")}: fails {fails}, errors {errors} ({why})");
            Directory.CreateDirectory(Stills); File.WriteAllText(Path.Combine(Stills, $"stills_seed{Seed}_log.txt"), string.Join("\n", lines));
            EditorApplication.isPlaying = false;
        }
        static IEnumerator Seconds(float s) { double until = EditorApplication.timeSinceStartup + s; while (EditorApplication.timeSinceStartup < until) yield return null; }
        static IEnumerator Shot(string name)
        {
            yield return Seconds(1.5f);
            Directory.CreateDirectory(Stills); var path = Path.Combine(Stills, $"s{Seed}_{name}.png");
            ScreenCapture.CaptureScreenshot(path); yield return Seconds(0.5f); Log($"still {path}");
        }

        static IEnumerator Gate()
        {
            TerrainOne T = null;
            while (T == null || !T.Ready) { T = Object.FindFirstObjectByType<TerrainOne>(); yield return null; }
            yield return Seconds(4f);
            var v = T.Gen.Valley; Check("the land is the valley", v != null); if (v == null) yield break;
            Log("valley " + v.Describe());
            var g = T.Ground; int wet = 0, snowy = 0;
            for (int j = 0; j < g.Nz; j++) for (int i = 0; i < g.Nx; i++) { if (!g.WaterPoint(g.Index(i, j))) continue; wet++; if (g.SnowAt(i, j) > 0.001f) snowy++; }
            Log($"open water points in the window: {wet} (stand-in sheets {T.WaterBodies}); with snow on them: {snowy}");
            Check("open water in the window", wet > 0); Check("no snow on open water", snowy == 0);
            Check("the spawn is dry", T.Gen.WaterLevel(0f, 0f) <= T.Gen.Height(0f, 0f));
            T.SetFog(0); T.SetFogStep(2); T.SetFlakeStep(2); // 250 m fog, no falling snow: the shape reads
            float upYaw = Mathf.Atan2(v.Up.x, v.Up.y) * Mathf.Rad2Deg, pondYaw = Mathf.Atan2(v.PondCentre.x, v.PondCentre.y) * Mathf.Rad2Deg;
            T.Camera.ResetView(upYaw); yield return Shot("1_spawn_up_valley");
            T.Camera.ResetView(pondYaw); yield return Shot("2_spawn_to_pond");
            T.SetFogStep(0); yield return Shot("3_spawn_to_pond_night1_fog"); T.SetFogStep(2);
            T.SetFogStep(4); T.SetFog(2); T.SetHighView(true); T.Camera.ResetView(upYaw); yield return Shot("4_high_view_up_valley");
            T.Camera.ResetView(upYaw + 180f); yield return Shot("5_high_view_down_valley");
            T.SetHighView(false); T.SetFog(0); T.SetFogStep(2);
            T.SetMapShown(true); yield return Shot("6_f3_map"); T.SetMapShown(false);
            // the wade: dry floor speed first (2 s walking away from the pond), then in the pond's middle
            var P = T.Player; var input = Object.FindFirstObjectByType<GE.Survival.Core.WalkerInput>(); if (input) input.enabled = false; // the keys would zero Move
            var away = -new Vector3(v.PondCentre.x, 0f, v.PondCentre.y).normalized;
            float awayYaw = Mathf.Atan2(away.x, away.z) * Mathf.Rad2Deg;
            P.Place(new Vector3(0f, T.Ground.SurfaceHeight(0f, 0f), 0f), awayYaw); P.Move = new Vector2(0f, 1f);
            yield return Seconds(2.5f); float dry = P.Speed; P.Move = Vector2.zero;
            var mid = new Vector3(v.PondCentre.x, 0f, v.PondCentre.y); mid.y = T.Ground.SurfaceHeight(mid.x, mid.z);
            P.Place(mid, awayYaw + 90f); yield return Seconds(1f);
            T.Camera.ResetView(awayYaw + 90f); P.Move = new Vector2(0f, 1f);
            yield return Seconds(2.5f); float wade = P.Speed, depth = P.WaterHere;
            yield return Shot("7_wading_in_the_pond"); P.Move = Vector2.zero;
            float walkS = P.Settings.walkSpeed;
            Log($"walk speed: floor with its born snow {dry:0.00} m/s, wading at {depth:0.00} m deep {wade:0.00} m/s (bare walk {walkS:0.00}; wade {wade / walkS:0.00} of it)");
            Check("wading is slowed by its depth", depth > 0.2f && wade < walkS * (P.Settings.wadeFactor + 0.1f));
            P.Place(new Vector3(0f, T.Ground.SurfaceHeight(0f, 0f), 0f), upYaw); if (input) input.enabled = true;
        }
    }
}
