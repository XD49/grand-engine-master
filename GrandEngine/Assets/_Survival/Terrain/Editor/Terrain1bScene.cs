using GE.Survival.Core;
using GE.Survival.Dig2;
using GE.Survival.Move;
using GE.Survival.Snow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Terrain.EditorTools
{
    // TERRAIN-1b hand test: the TERRAIN-1 land (the shared shape asset) as a window that follows the walker, with the real walk
    // rules (MoveRig: sinking, packing, footprints, stamina), the snow (SnowRig: snowfall, drift; no test wall, fire or tracks of
    // its own), the dig tools (Dig2Rig on the one grid) and 0.3 m of loose snow made with the land, so footprints show from the
    // first step. F4 = fast walk x5.
    //   -batchmode -nographics -quit -executeMethod GE.Survival.Terrain.EditorTools.Terrain1bScene.MakeScene
    public static class Terrain1bScene
    {
        public const string ScenePath = "Assets/_Survival/Scenes/Survival_Terrain1b.unity";
        public const float BornSnowM = 0.2f; // START-1: Night1's loose snow (19.7 cm on a ring 100 m out, 20.2 cm under the feet walking)
        const string ValleyPath = "Assets/_Survival/Settings/ValleySettings.asset";
        const string MovePath = "Assets/_Survival/Move/Settings/MoveSettings.asset";
        const string SnowPath = "Assets/_Survival/One/Settings/OneSnowSettings.asset";
        const string DigPath = "Assets/_Survival/Dig2/Settings/Dig3Settings.asset"; // the shovel and pick of the One/Fire/Night scenes

        [MenuItem("Survival/Make TERRAIN-1b hand scene")]
        public static void MakeScene()
        {
            var t = AssetDatabase.LoadAssetAtPath<TerrainSettings>(Terrain1Tools.SettingsPath);
            var v = AssetDatabase.LoadAssetAtPath<ValleySettings>(ValleyPath);
            var m = AssetDatabase.LoadAssetAtPath<MoveSettings>(MovePath);
            var s = AssetDatabase.LoadAssetAtPath<SnowTestSettings>(SnowPath);
            var d = AssetDatabase.LoadAssetAtPath<Dig2Settings>(DigPath);
            if (!t || !v || !m || !s || !d) { Debug.LogError($"TERRAIN1B scene: missing settings (terrain {(bool)t}, valley {(bool)v}, move {(bool)m}, snow {(bool)s}, dig {(bool)d})"); return; }
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("Terrain1b").AddComponent<TerrainOne>(); root.EditorSet(t, v); root.EditorSet1b(true, BornSnowM);
            var move = new GameObject("MoveRig").AddComponent<MoveRig>(); move.EditorSetHost(root, m);
            var snow = new GameObject("SnowRig").AddComponent<SnowRig>(); snow.EditorSetHost(root, s);
            snow.InputOn = false; snow.OwnTracks = false; snow.OwnWall = false; snow.OwnFire = false;
            // the dig tools on the window's one grid: 1 shovel, 2 pick, 3 raise, 4 level; hold the left mouse to swing
            var dig = new GameObject("Dig2Rig").AddComponent<Dig2Rig>(); dig.EditorSetHost(d, root);
            foreach (var o in new Object[] { root, move, snow, dig }) EditorUtility.SetDirty(o);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log("TERRAIN1B scene written: " + ScenePath);
        }
        public static void MakeSceneAndQuit() { int code = 0; try { MakeScene(); } catch (System.Exception e) { Debug.LogException(e); code = 1; } EditorApplication.Exit(code); }
    }
}
