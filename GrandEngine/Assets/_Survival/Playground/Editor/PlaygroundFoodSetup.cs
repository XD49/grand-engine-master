using GE.Survival.FireScene;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Playground.EditorTools
{
    /// <summary>FOOD-1: writes the asset that hands the real fire's look to the food camp. -executeMethod ...PlaygroundFoodSetup.Make</summary>
    public static class PlaygroundFoodSetup
    {
        const string At = "Assets/_Survival/Playground/Resources/PlaygroundFoodRefs.asset";
        public static void Make()
        {
            var r = AssetDatabase.LoadAssetAtPath<PlaygroundFoodRefs>(At);
            if (!r)
            {
                r = ScriptableObject.CreateInstance<PlaygroundFoodRefs>();
                AssetDatabase.CreateAsset(r, At);
            }
            r.fire = AssetDatabase.LoadAssetAtPath<FireSceneSettings>("Assets/_Survival/FireScene/Settings/FireSceneSettings.asset");
            EditorUtility.SetDirty(r);
            AssetDatabase.SaveAssets();
            Debug.Log($"FOOD-1 refs: fire {(r.fire ? r.fire.name : "MISSING")}");
        }
    }
}
