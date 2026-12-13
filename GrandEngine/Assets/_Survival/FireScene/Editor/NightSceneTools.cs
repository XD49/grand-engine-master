using GE.Survival.Core;
using GE.Survival.Dig2;
using GE.Survival.Move;
using GE.Survival.One;
using GE.Survival.Snow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.FireScene.EditorTools
{
    // NIGHT-1: writes Survival_Night1: Cold1's rigs (the same valley, move, dig, snow and fire settings) with the night's own day clock
    // (NightDaySettings: day high -10, night low -26) + NightScene (NightSettings) + ColdBody + the mannequin. The two settings assets
    // are made once (copies), then kept: the director tunes them.
    public static class NightSceneTools
    {
        const string Root = "Assets/_Survival";
        public const string ScenePath = Root + "/Scenes/Survival_Night1.unity";
        public const string NightPath = Root + "/FireScene/Settings/NightSettings.asset";
        public const string DayPath = Root + "/FireScene/Settings/NightDaySettings.asset";
        const string OneDir = Root + "/One/Settings";

        public static NightSettings Settings()
        {
            var ns = AssetDatabase.LoadAssetAtPath<NightSettings>(NightPath);
            if (!ns) { ns = ScriptableObject.CreateInstance<NightSettings>(); AssetDatabase.CreateAsset(ns, NightPath); AssetDatabase.SaveAssets(); }
            return ns;
        }
        public static OneDaySettings Day()
        {
            var d = AssetDatabase.LoadAssetAtPath<OneDaySettings>(DayPath);
            if (!d)
            {
                AssetDatabase.CopyAsset(OneDir + "/OneDaySettings.asset", DayPath); d = AssetDatabase.LoadAssetAtPath<OneDaySettings>(DayPath);
                d.clock.dayC = -10f; d.clock.nightC = -26f; d.clock.dayMin = 20f; d.clock.nightMin = 10f; d.clock.startMin = 3f;
                EditorUtility.SetDirty(d); AssetDatabase.SaveAssets();
            }
            return d;
        }

        [MenuItem("Survival/Make NIGHT-1 scene Survival_Night1")]
        public static void Make()
        {
            var fs = AssetDatabase.LoadAssetAtPath<FireSceneSettings>(Root + "/FireScene/Settings/FireSceneSettings.asset");
            var ss = AssetDatabase.LoadAssetAtPath<SnowTestSettings>(OneDir + "/OneSnowSettings.asset");
            var vs = AssetDatabase.LoadAssetAtPath<ValleySettings>(OneDir + "/OneValleySettings.asset");
            var ms = AssetDatabase.LoadAssetAtPath<MoveSettings>(Root + "/Move/Settings/MoveSettings.asset");
            var ds = AssetDatabase.LoadAssetAtPath<Dig2Settings>(Root + "/Dig2/Settings/Dig3Settings.asset");
            var day = Day(); var ns = Settings();
            var anim = AssetDatabase.LoadAssetAtPath<GE.Survival.Anim.AnimSettings>(Root + "/Anim/Settings/AnimSettings.asset");
            if (!fs || !ss || !vs || !day || !ms || !ds || !ns) { Debug.LogError("NIGHT-1: settings missing"); return; }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var valley = new GameObject("SurvivalValley").AddComponent<SurvivalValley>(); valley.EditorSetSettings(vs);
            var move = new GameObject("MoveRig").AddComponent<MoveRig>(); move.EditorSet(ms, valley); move.OneScene = true;
            var dig = new GameObject("Dig2Rig").AddComponent<Dig2Rig>(); dig.EditorSet(ds, valley); dig.OneGrid = true; dig.ShowHelp = false;
            var snow = new GameObject("SnowRig").AddComponent<SnowRig>(); snow.EditorSet(ss, valley); snow.InputOn = false; snow.OwnTracks = false; snow.OwnWall = false; snow.OwnFire = false;
            var one = new GameObject("OneRig").AddComponent<OneRig>(); one.EditorSet(valley, move, dig, snow, day); one.OwnFireKey = false;
            var fire = new GameObject("WoodFireRig").AddComponent<WoodFireRig>(); fire.EditorSet(one, fs);
            var nsc = fire.gameObject.AddComponent<NightScene>(); nsc.settings = ns;
            var cb = fire.gameObject.AddComponent<ColdBody>(); cb.Cold = ns.cold;
            var mq = new GameObject("Mannequin").AddComponent<ColdMannequin>(); mq.EditorSet(anim); if (!anim) Debug.LogError("NIGHT-1: AnimSettings missing");
            foreach (var o in new Object[] { valley, move, dig, snow, one, fire, nsc, cb, mq }) EditorUtility.SetDirty(o);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log("NIGHT-1 scene written: " + ScenePath);
        }
        public static void MakeAndQuit() { int code = 0; try { Make(); } catch (System.Exception e) { Debug.LogException(e); code = 1; } EditorApplication.Exit(code); }
    }
}
