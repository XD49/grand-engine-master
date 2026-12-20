using System.IO;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.CrashWatch.EditorTools
{
    // WORLD-CW-1: the settings asset (the switch, OFF by default), the two grey-box models' import settings, the menu switch.
    public static class CwTools
    {
        public const string Dir = "Assets/_Survival/CrashWatch/Resources/CrashWatch/", AssetPath = Dir + "CrashWatchSettings.asset";
        static readonly string[] Models = { Dir + "CrashSite_v02.fbx", Dir + "Watcher_v04_greybox.fbx" };

        public static CrashWatchSettings Prepare()
        {
            foreach (var p in Models)
            {
                var imp = AssetImporter.GetAtPath(p) as ModelImporter; if (!imp) { Debug.LogError("CW: model not imported: " + p); continue; }
                if (imp.isReadable && imp.materialImportMode == ModelImporterMaterialImportMode.None && !imp.importCameras && !imp.importLights && !imp.importAnimation && !imp.bakeAxisConversion) continue;
                imp.isReadable = true; imp.materialImportMode = ModelImporterMaterialImportMode.None; imp.importCameras = false; imp.importLights = false; imp.importAnimation = false; imp.bakeAxisConversion = false; // baked, Unity lays the model's child parts on the wrong axis
                imp.SaveAndReimport(); Debug.Log("CW: import settings set on " + p);
            }
            var s = AssetDatabase.LoadAssetAtPath<CrashWatchSettings>(AssetPath);
            if (!s) { s = ScriptableObject.CreateInstance<CrashWatchSettings>(); AssetDatabase.CreateAsset(s, AssetPath); AssetDatabase.SaveAssets(); Debug.Log("CW: settings asset made (switch OFF)"); }
            return s;
        }
        public static void PrepareAndQuit() { Prepare(); AssetDatabase.SaveAssets(); EditorApplication.Exit(0); }

        // WORLD-CW-4: the director's way in. Opens the one world and plays it with the switch on for THIS Play only; the settings
        // asset stays off, so the scene is unchanged for everyone else and for any other Play.
        const string LoopScene = "Assets/_Survival/LoopScene/Scenes/Survival_Loop.unity", PlayKey = "GE.CrashWatch.PlayOn";
        [MenuItem("GE/CrashWatch/Play the Watcher walk (this Play only)", priority = -10)]
        static void PlayWalk()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) { Debug.LogWarning("CW: stop Play first, then pick the menu again"); return; }
            if (UnityEditor.SceneManagement.EditorSceneManager.GetActiveScene().path != LoopScene)
            {
                if (!UnityEditor.SceneManagement.EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
                UnityEditor.SceneManagement.EditorSceneManager.OpenScene(LoopScene);
            }
            SessionState.SetBool(PlayKey, true); CrashWatchRig.PlayOn = true; EditorApplication.EnterPlaymode();
        }
        [InitializeOnLoadMethod]
        static void HookPlay()
        {
            if (SessionState.GetBool(PlayKey, false) && EditorApplication.isPlayingOrWillChangePlaymode) CrashWatchRig.PlayOn = true; // a domain reload on Play
            EditorApplication.playModeStateChanged += st => { if (st == PlayModeStateChange.EnteredEditMode) { CrashWatchRig.PlayOn = false; SessionState.SetBool(PlayKey, false); } };
        }
        [MenuItem("GE/CrashWatch/Switch ON (crash site + Watcher)")] static void On() => Set(true);
        [MenuItem("GE/CrashWatch/Switch OFF (the world as before)")] static void Off() => Set(false);
        static void Set(bool on) { var s = Prepare(); s.on = on; EditorUtility.SetDirty(s); AssetDatabase.SaveAssets(); Debug.Log("CW: the switch is " + (on ? "ON" : "OFF")); }
    }
}
