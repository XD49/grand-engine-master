using System;
using System.IO;
using System.Linq;
using GE.Survival.Loop.EditorTools;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace GE.Survival.Built.EditorTools
{
    // BUILD-READY-1: makes the folder that is handed over: the start files and the page outside, the game in "game".
    //   Unity.exe -batchmode -projectPath GrandEngine -executeMethod GE.Survival.Built.EditorTools.MakeGame.Run -out <folder> -switches <my-switches.csv>
    // -strict: for a check only: a shader set that the build lost is said in the game's log.
    // The office's guard (BuildKeep) refuses the build by itself when a shader would be lost.
    public static class MakeGame
    {
        const string Texts = "Assets/_Survival/Hud/Built/Editor/HandOver";

        static string Arg(string a)
        {
            var all = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(all, a);
            return i >= 0 && i + 1 < all.Length ? all[i + 1] : null;
        }

        public static void Run()
        {
            string to = Arg("-out");
            string rows = Arg("-switches");
            if (to == null || rows == null || !File.Exists(rows))
            {
                Debug.Log("MAKE GAME needs -out <folder> and -switches <a file that is there>");
                EditorApplication.Exit(3);
                return;
            }
            string game = Path.Combine(Path.GetFullPath(to), "game");
            Directory.CreateDirectory(game);
            var o = new BuildPlayerOptions
            {
                scenes = new[] { SleeperStart.LoopScene },
                locationPathName = Path.Combine(game, "GrandEngine.exe"),
                target = BuildTarget.StandaloneWindows64,
                targetGroup = BuildTargetGroup.Standalone,
                options = BuildOptions.None,
            };
            bool strict = PlayerSettings.strictShaderVariantMatching;
            BuildReport r;
            try
            {
                if (Environment.GetCommandLineArgs().Contains("-strict")) PlayerSettings.strictShaderVariantMatching = true;
                r = BuildPipeline.BuildPlayer(o);
            }
            finally
            {
                PlayerSettings.strictShaderVariantMatching = strict;
                AssetDatabase.SaveAssets();
            }
            bool ok = r.summary.result == BuildResult.Succeeded;
            if (ok)
            {
                // Unity's own leftovers, not for the player
                foreach (var d in Directory.GetDirectories(game, "*_BackUpThisFolder_*").Concat(Directory.GetDirectories(game, "*_BurstDebugInformation_*"))) Directory.Delete(d, true);
                File.Copy(rows, Path.Combine(game, "my-switches.csv"), true);
                foreach (var f in Directory.GetFiles(Texts).Where(x => !x.EndsWith(".meta"))) File.Copy(f, Path.Combine(to, Path.GetFileName(f)), true);
            }
            Debug.Log($"MAKE GAME {r.summary.result}, {r.summary.totalErrors} errors, {r.summary.totalSize / 1048576} MB, {r.summary.totalTime.TotalSeconds:0} s, in {to}");
            EditorApplication.Exit(ok ? 0 : 1);
        }
    }
}
