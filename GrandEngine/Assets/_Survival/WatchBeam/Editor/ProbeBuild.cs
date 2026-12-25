using System.IO; using UnityEditor; using UnityEditorInternal; using UnityEngine;
namespace GE.Survival.WatchBeam.EditorTools
{
    // SNOW-EDGE-2: a development build of the survival scene with LoadProbe in it (env GE_PROBE_OUT = the exe), and the reading of its recordings
    // (env GE_PROBE_RAW = their folder). The project's own build list is not touched: the scene goes with the call.
    public static class ProbeBuild
    {
        const string Tmp = "Assets/_Survival/WatchBeam/BuildProbe/Resources";
        // the game asks for many shaders by name only (Shader.Find); a build leaves such a shader out and the parts then fail every frame. For this build
        // each of them gets materials in a folder of its own, taken away again after it. The game itself is not mended by this
        static int Shaders()
        {
            var names = new System.Collections.Generic.HashSet<string>(); foreach (var f in Directory.GetFiles("Assets/_Survival", "*.cs", SearchOption.AllDirectories)) { if (f.Replace('\\', '/').Contains("/Editor/")) continue; foreach (System.Text.RegularExpressions.Match x in System.Text.RegularExpressions.Regex.Matches(File.ReadAllText(f), "Shader\\.Find\\(\"([^\"]+)\"\\)")) names.Add(x.Groups[1].Value); }
            Directory.CreateDirectory(Tmp); AssetDatabase.Refresh(); int n = 0;
            foreach (var s in names) { var sh = Shader.Find(s); if (!sh) { Debug.Log("PROBEBUILD no shader " + s); continue; } foreach (var kw in new[] { "", "_SURFACE_TYPE_TRANSPARENT", "_EMISSION" }) { var mat = new Material(sh); if (kw != "") mat.EnableKeyword(kw); AssetDatabase.CreateAsset(mat, $"{Tmp}/probe_{n++}.mat"); } }
            AssetDatabase.SaveAssets(); return names.Count;
        }
        public static void Build()
        {
            Debug.Log($"PROBEBUILD {Shaders()} shaders asked for by name");
            var o = new BuildPlayerOptions { scenes = new[] { "Assets/_Survival/LoopScene/Scenes/Survival_Loop.unity" }, locationPathName = System.Environment.GetEnvironmentVariable("GE_PROBE_OUT"), target = BuildTarget.StandaloneWindows64, targetGroup = BuildTargetGroup.Standalone, options = BuildOptions.Development, extraScriptingDefines = new[] { "GE_LOADPROBE" } };
            UnityEditor.Build.Reporting.BuildReport r; try { r = BuildPipeline.BuildPlayer(o); } finally { AssetDatabase.DeleteAsset(Tmp); } Debug.Log($"PROBEBUILD {r.summary.result}, {r.summary.totalErrors} errors, {r.summary.totalSize / 1048576} MB, {r.summary.totalTime.TotalMinutes:0.0} min"); EditorApplication.Exit(r.summary.result == UnityEditor.Build.Reporting.BuildResult.Succeeded ? 0 : 1);
        }
        public static void Read()
        {
            string dir = System.Environment.GetEnvironmentVariable("GE_PROBE_RAW"), to = Path.Combine(dir, "facts_names.txt"); File.WriteAllText(to, "");
            foreach (var f in Directory.GetFiles(dir, "*.raw")) { FrameNames.Room(); bool ok = ProfilerDriver.LoadProfile(f, false); FrameNames.Tell("BUILD " + Path.GetFileNameWithoutExtension(f) + (ok ? "" : " (not read)"), FrameNames.Read(true), s => { Debug.Log(s); File.AppendAllText(to, s + "\n"); }); }
            FrameNames.End(); EditorApplication.Exit(0);
        }
    }
}
