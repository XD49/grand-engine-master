using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GrandEngine
{
    // UI-TRIM-0 (Coder 4, 12-09): holds a batch editor in Play in Graybox so stills can be taken from outside with
    // `unity command capture game_view` and the state set with `unity command script eval`. Editor only, no game code.
    //   Unity -batchmode -projectPath ... -executeMethod GrandEngine.UiTrimHost.Run -logFile x.log
    // Exits when Logs/uitrim_done exists or after 50 real minutes. Save path moved to Logs/ on the first frame (real save untouched).
    [InitializeOnLoad]
    public static class UiTrimHost
    {
        const string Flag = "uitrim_run"; static double t0; static bool moved;
        static UiTrimHost() { if (!SessionState.GetBool(Flag, false)) return; EditorApplication.update += Step; t0 = EditorApplication.timeSinceStartup; }
        public static void Run()
        {
            if (File.Exists("Logs/uitrim_done")) File.Delete("Logs/uitrim_done");
            EditorSceneManager.OpenScene("Assets/_Game/Graybox.unity");
            SessionState.SetBool(Flag, true); EditorApplication.update += Step; t0 = EditorApplication.timeSinceStartup;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void Step()
        {
            if (EditorApplication.isPlaying && !moved) { Ring1Save.PathForTest = Path.GetFullPath("Logs/uitrim_save.json"); moved = true; Debug.Log("UITRIM playing"); }
            if (File.Exists("Logs/uitrim_done") || EditorApplication.timeSinceStartup - t0 > 3000) { Debug.Log("UITRIM exit"); EditorApplication.Exit(0); }
        }
    }
}
