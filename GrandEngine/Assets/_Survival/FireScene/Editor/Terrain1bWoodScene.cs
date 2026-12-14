using GE.Survival.Core;
using GE.Survival.Dig2;
using GE.Survival.Move;
using GE.Survival.One;
using GE.Survival.Snow;
using GE.Survival.Terrain;
using GE.Survival.Terrain.EditorTools;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // TERRAIN-1b step 3: the wood and the fire on the ground window. Terrain1b's land, walk, snow and dig (as the TERRAIN-1b hand
    // scene) + OneRig on the TerrainOne host (the day clock of Night1) + WoodFireRig (the wood store, the trunk, the hands, the axe,
    // the lean-to). No NightScene (its camp and deadfall are laid on the fixed valley) and no mannequin (AnimRig wants the valley).
    //   -batchmode -nographics -quit -executeMethod GE.Survival.FireScene.EditorTools.Terrain1bWoodScene.MakeSceneAndQuit
    public static class Terrain1bWoodScene
    {
        public const string ScenePath = "Assets/_Survival/Scenes/Survival_Terrain1bWood.unity";
        const string Root = "Assets/_Survival";

        [MenuItem("Survival/Make TERRAIN-1b wood scene")]
        public static void MakeScene()
        {
            var t = AssetDatabase.LoadAssetAtPath<TerrainSettings>(Terrain1Tools.SettingsPath);
            var v = AssetDatabase.LoadAssetAtPath<ValleySettings>(Root + "/Settings/ValleySettings.asset");
            var m = AssetDatabase.LoadAssetAtPath<MoveSettings>(Root + "/Move/Settings/MoveSettings.asset");
            var s = AssetDatabase.LoadAssetAtPath<SnowTestSettings>(Root + "/One/Settings/OneSnowSettings.asset");
            var d = AssetDatabase.LoadAssetAtPath<Dig2Settings>(Root + "/Dig2/Settings/Dig3Settings.asset");
            var fs = AssetDatabase.LoadAssetAtPath<FireSceneSettings>(Root + "/FireScene/Settings/FireSceneSettings.asset");
            var day = NightSceneTools.Day();
            if (!t || !v || !m || !s || !d || !fs || !day) { Debug.LogError($"T1BWOOD scene: missing settings (terrain {(bool)t}, valley {(bool)v}, move {(bool)m}, snow {(bool)s}, dig {(bool)d}, fire {(bool)fs}, day {(bool)day})"); return; }
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("Terrain1b").AddComponent<TerrainOne>(); root.EditorSet(t, v); root.EditorSet1b(true, Terrain1bScene.BornSnowM);
            var move = new GameObject("MoveRig").AddComponent<MoveRig>(); move.EditorSetHost(root, m);
            var snow = new GameObject("SnowRig").AddComponent<SnowRig>(); snow.EditorSetHost(root, s);
            snow.InputOn = false; snow.OwnTracks = false; snow.OwnWall = false; snow.OwnFire = false;
            var dig = new GameObject("Dig2Rig").AddComponent<Dig2Rig>(); dig.EditorSetHost(d, root); dig.ShowHelp = false;
            var one = new GameObject("OneRig").AddComponent<OneRig>(); one.EditorSetHost(root, move, dig, snow, day); one.OwnFireKey = false;
            var fire = new GameObject("WoodFireRig").AddComponent<WoodFireRig>(); fire.EditorSet(one, fs);
            foreach (var o in new Object[] { root, move, snow, dig, one, fire }) EditorUtility.SetDirty(o);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log("T1BWOOD scene written: " + ScenePath);
        }
        public static void MakeSceneAndQuit() { int code = 0; try { MakeScene(); } catch (System.Exception e) { Debug.LogException(e); code = 1; } EditorApplication.Exit(code); }
    }
}
