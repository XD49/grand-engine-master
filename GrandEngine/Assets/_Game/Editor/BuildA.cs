using System;
using System.Diagnostics;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace GrandEngine.EditorTools
{
    // Build A (roadmap M1-12): a Windows player of the M1 scene (Graybox.unity, the game), development build off, into
    // <repo>/Builds/BuildA_<date>_<short sha>/GrandEngine.exe (Builds/ is git-ignored). Writes Resources/build_stamp.txt for
    // the build only (BuildStamp: the pause screen corner, session_start, the first-run fresh save) and removes it after.
    // Menu: Grand Engine/Build A.  Batch (editor closed):
    //   Unity.exe -batchmode -quit -projectPath GrandEngine -executeMethod GrandEngine.EditorTools.BuildA.Batch -logFile build_a.log
    public static class BuildA
    {
        const string Scene = "Assets/_Game/Graybox.unity", Stamp = "Assets/_Game/Resources/build_stamp.txt";

        [MenuItem("Grand Engine/Build A")]
        public static void Menu()
        {
            var r = Build(out string dir);
            if (r == BuildResult.Succeeded) EditorUtility.RevealInFinder(Path.Combine(dir, "GrandEngine.exe"));
        }

        public static void Batch() { var r = Build(out _); EditorApplication.Exit(r == BuildResult.Succeeded ? 0 : 1); }

        public static BuildResult Build(out string dir)
        {
            string repo = Path.GetFullPath(Path.Combine(Application.dataPath, "../.."));
            string sha = Git(repo, "rev-parse --short HEAD"), date = DateTime.Now.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture); // PC1 runs a Thai calendar: 2569 without this
            string edits = Git(repo, "status --porcelain --untracked-files=no -- GrandEngine/Assets GrandEngine/ProjectSettings GrandEngine/Packages");
            bool dirty = edits != "" && edits != "nogit"; // local edits: the sha alone is not the whole build, the stamp says "+"
            string stamp = $"A {sha}{(dirty ? "+" : "")} {date}";
            dir = Path.Combine(repo, "Builds", $"BuildA_{date}_{sha}");
            Directory.CreateDirectory(dir);
            File.WriteAllText(Stamp, stamp);
            AssetDatabase.ImportAsset(Stamp, ImportAssetOptions.ForceSynchronousImport);
            BuildReport rep;
            try
            {
                var o = new BuildPlayerOptions
                {
                    scenes = new[] { Scene },
                    target = BuildTarget.StandaloneWindows64,
                    targetGroup = BuildTargetGroup.Standalone,
                    locationPathName = Path.Combine(dir, "GrandEngine.exe"),
                    options = BuildOptions.None, // development build off
                };
                rep = BuildPipeline.BuildPlayer(o);
            }
            finally { AssetDatabase.DeleteAsset(Stamp); }
            var sum = rep.summary;
            string line = $"BUILD A {sum.result}: {stamp} -> {dir}  {sum.totalSize / (1024f * 1024f):0} MB, {sum.totalTime.TotalSeconds:0} s, {sum.totalErrors} errors, {sum.totalWarnings} warnings";
            Debug.Log(line);
            try { File.WriteAllText(Path.Combine(dir, "build_info.txt"), line + "\nscene " + Scene + "\nlogs: PlaytestLogs/session_<date>_<time>.jsonl next to the exe\n"); } catch { }
            return sum.result;
        }

        static string Git(string repo, string args)
        {
            try
            {
                var p = Process.Start(new ProcessStartInfo("git", args) { WorkingDirectory = repo, RedirectStandardOutput = true, UseShellExecute = false, CreateNoWindow = true });
                string o = p.StandardOutput.ReadToEnd().Trim(); p.WaitForExit(); return p.ExitCode == 0 ? o : "nogit";
            }
            catch { return "nogit"; }
        }
    }
}
