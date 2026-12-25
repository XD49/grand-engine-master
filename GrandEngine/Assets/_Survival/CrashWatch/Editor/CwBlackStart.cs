using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // The Lead + the office 12-26: after Play the window showed Unity's "Display 1 / No cameras rendering" for 10 to 13 s before the black came up.
    // The black camera was there from before the scene loaded, but the editor drew no frame while the world's scene built itself.
    // So a Play with the crash switch on starts in an empty scene: the black camera and its words are drawn for three frames,
    // then CrashWatchRestart loads the world's scene the way a restart does. Editor only; a build starts in its own first scene.
    [InitializeOnLoad]
    public static class CwBlackStart
    {
        public const string ScenePath = "Assets/_Survival/CrashWatch/CwBlackStart.unity";
        static CwBlackStart() { EditorApplication.playModeStateChanged += On; }
        static void On(PlayModeStateChange st)
        {
            if (st == PlayModeStateChange.ExitingEditMode)
            {
                if (!CrashWatchRig.PlayOn || System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "-cwNoBlackStart") >= 0) return;
                var sa = AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath); string real = EditorSceneManager.GetActiveScene().path;
                if (!sa || string.IsNullOrEmpty(real) || real == ScenePath) { Debug.LogWarning($"CW black start: not used (scene asset {(sa ? "there" : "MISSING")}, the open scene '{real}')"); return; }
                SessionState.SetString(CrashWatchRestart.BlackStartKey, real); EditorSceneManager.playModeStartScene = sa;
                Debug.Log($"CW black start: this Play starts in the empty black scene; the world's scene '{real}' is loaded after the black is drawn");
            }
            else if (st == PlayModeStateChange.EnteredEditMode)
            {
                if (EditorSceneManager.playModeStartScene && AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene) == ScenePath) EditorSceneManager.playModeStartScene = null;
                SessionState.EraseString(CrashWatchRestart.BlackStartKey);
            }
        }
        // run once to make the asset: -executeMethod GE.Survival.CrashWatch.EditorTools.CwBlackStart.Make
        public static void Make()
        {
            var sc = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            bool ok = EditorSceneManager.SaveScene(sc, ScenePath); AssetDatabase.Refresh(); Debug.Log($"CW black start: scene asset written to {ScenePath}: {ok}");
        }
    }
}
