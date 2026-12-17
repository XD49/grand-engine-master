using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using GE.Survival.Dig2;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.FireScene.EditorTools;
using GE.Survival.Items;
using GE.Survival.Loop;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Move;
using GE.Survival.One;
using GE.Survival.Snow;
using GE.Survival.Terrain;
using GE.Survival.Terrain.EditorTools;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.LoopScene.EditorTools
{
    // LOOP-A (first loop, step A, Lead 12-17): ONE scene on the river-net land (no giants) with everything of the first loop:
    // the land + born snow (Terrain1b), the Move walk rules (stamina, load, snow), dig, snow + weather + day clock (OneRig),
    // fire + cutting + hauling + lean-to (WoodFireRig, BuildRig attaches itself), the night and the cold (NightScene, ColdBody,
    // health + respawn), Coder 2's first-loop start (LoopRig: a dying fire, an empty kit, the burnt patch) and the placed
    // items (ItemsRig attaches itself to any TerrainOne). The scene is made only by this tool, never edited by hand.
    public static class LoopSceneTools
    {
        const string Root = "Assets/_Survival";
        public const string ScenePath = Root + "/LoopScene/Scenes/Survival_Loop.unity";
        public const string TerrainPath = Root + "/LoopScene/Settings/LoopTerrainSettings.asset";
        static string Out => Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/loopscene/"));

        // the land: a copy of the Terrain1b settings on the river net, seed 1, no giants
        public static TerrainSettings Land()
        {
            var t = AssetDatabase.LoadAssetAtPath<TerrainSettings>(TerrainPath);
            if (!t)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(TerrainPath)));
                AssetDatabase.CopyAsset(Terrain1Tools.SettingsPath, TerrainPath); t = AssetDatabase.LoadAssetAtPath<TerrainSettings>(TerrainPath);
                t.shape.valley.fromNet = true; t.seed = 1; t.newSeedEachPlay = false;
                EditorUtility.SetDirty(t); AssetDatabase.SaveAssets();
            }
            // HOME-A (Lead 12-17): the game home is the page dot
            if (!t.shape.valley.netHomeAtStart) { t.shape.valley.netHomeAtStart = true; EditorUtility.SetDirty(t); AssetDatabase.SaveAssets(); }
            return t;
        }

        public const string CampPath = Root + "/Camp/Settings/CampSettings.asset";
        public static GE.Survival.Camp.CampSettings Camp()
        {
            var c = AssetDatabase.LoadAssetAtPath<GE.Survival.Camp.CampSettings>(CampPath);
            if (!c) { Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(CampPath))); c = ScriptableObject.CreateInstance<GE.Survival.Camp.CampSettings>(); AssetDatabase.CreateAsset(c, CampPath); AssetDatabase.SaveAssets(); }
            return c;
        }

        [MenuItem("Survival/Loop/Make Survival_Loop (river land)")]
        public static void Make()
        {
            Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(ScenePath)));
            var t = Land();
            var v = AssetDatabase.LoadAssetAtPath<ValleySettings>(Root + "/Settings/ValleySettings.asset");
            var m = AssetDatabase.LoadAssetAtPath<MoveSettings>(Root + "/Move/Settings/MoveSettings.asset");
            var s = AssetDatabase.LoadAssetAtPath<SnowTestSettings>(Root + "/One/Settings/OneSnowSettings.asset");
            var d = AssetDatabase.LoadAssetAtPath<Dig2Settings>(Root + "/Dig2/Settings/Dig3Settings.asset");
            var fs = AssetDatabase.LoadAssetAtPath<FireSceneSettings>(Root + "/FireScene/Settings/FireSceneSettings.asset");
            var anim = AssetDatabase.LoadAssetAtPath<GE.Survival.Anim.AnimSettings>(Root + "/Anim/Settings/AnimSettings.asset");
            var day = NightSceneTools.Day(); var ns = LoopTools.Night(); var ls = LoopTools.Settings(); // Coder 2's first-loop start
            if (!t || !v || !m || !s || !d || !fs || !day || !ns || !ls || !anim) { Debug.LogError($"LOOPA scene: missing settings (terrain {(bool)t}, valley {(bool)v}, move {(bool)m}, snow {(bool)s}, dig {(bool)d}, fire {(bool)fs}, day {(bool)day}, night {(bool)ns}, loop {(bool)ls}, anim {(bool)anim})"); return; }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("Terrain1b").AddComponent<TerrainOne>(); root.EditorSet(t, v); root.EditorSet1b(true, Terrain1bScene.BornSnowM);
            var move = new GameObject("MoveRig").AddComponent<MoveRig>(); move.EditorSetHost(root, m);
            var snow = new GameObject("SnowRig").AddComponent<SnowRig>(); snow.EditorSetHost(root, s);
            snow.InputOn = false; snow.OwnTracks = false; snow.OwnWall = false; snow.OwnFire = false;
            var dig = new GameObject("Dig2Rig").AddComponent<Dig2Rig>(); dig.EditorSetHost(d, root); dig.ShowHelp = false;
            var one = new GameObject("OneRig").AddComponent<OneRig>(); one.EditorSetHost(root, move, dig, snow, day); one.OwnFireKey = false;
            var fire = new GameObject("WoodFireRig").AddComponent<WoodFireRig>(); fire.EditorSet(one, fs);
            var nsc = fire.gameObject.AddComponent<NightScene>(); nsc.settings = ns;
            var cb = fire.gameObject.AddComponent<ColdBody>(); cb.Cold = ns.cold;
            var loop = fire.gameObject.AddComponent<LoopRig>(); loop.settings = ls;
            var inv = fire.gameObject.AddComponent<LoopInventory>(); inv.settings = ls; // LOOP-D: the inventory + bar
            var craft = fire.gameObject.AddComponent<LoopCraft>(); craft.settings = ls; // LOOP-E: axe, bench (the camp turns its stream stand-in off and lays the stones on Replanted)
            var camp = fire.gameObject.AddComponent<GE.Survival.Camp.CampRig>(); camp.settings = Camp(); // CAMP-B: the camp round home (per-run copies of the night's and the loop's settings)
            var mq = new GameObject("Mannequin").AddComponent<ColdMannequin>(); mq.EditorSet(anim); // the body + its frost (AnimRig on the host, 12-17)
            foreach (var o in new Object[] { root, move, snow, dig, one, fire, nsc, cb, loop, inv, craft, camp, mq }) EditorUtility.SetDirty(o);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log("LOOPA scene written: " + ScenePath);
        }
        public static void MakeAndQuit() { int code = 0; try { Make(); } catch (System.Exception e) { Debug.LogException(e); code = 1; } EditorApplication.Exit(code); }

        // PULL-1 (Lead 12-17): the one switch between the old camp (the e12f993e game) and the new site (expedition test); no recompile
        [MenuItem("Survival/Loop/Start: new site (PULL-1) on-off")]
        public static void ToggleNewSite()
        {
            var land = Land(); land.startSiteOn = !land.startSiteOn; EditorUtility.SetDirty(land); AssetDatabase.SaveAssets();
            Debug.Log($"LOOP start: {(land.startSiteOn ? $"NEW SITE at ({land.startSiteM.x:0}, {land.startSiteM.y:0}) with rock, fog step, clear-day look, expedition" : "OLD CAMP (the e12f993e game)")}");
        }
        [MenuItem("Survival/Loop/Start: new site (PULL-1) on-off", true)]
        static bool ToggleNewSiteCheck() { Menu.SetChecked("Survival/Loop/Start: new site (PULL-1) on-off", Land() && Land().startSiteOn); return true; }

        [MenuItem("Survival/Loop/Open Survival_Loop")]
        public static void Open() { if (!File.Exists(Path.GetFullPath(ScenePath))) Make(); EditorSceneManager.OpenScene(ScenePath); }
    }
}
