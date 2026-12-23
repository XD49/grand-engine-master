using GE.Survival.Loop;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Playground.EditorTools
{
    /// <summary>PLAY-INV-1: writes the asset that hands the game's inventory numbers to the pack. -executeMethod ...PlaygroundPackSetup.Make</summary>
    public static class PlaygroundPackSetup
    {
        const string At = "Assets/_Survival/Playground/Resources/PlaygroundPackRefs.asset";
        public static void Make()
        {
            var r = AssetDatabase.LoadAssetAtPath<PlaygroundPackRefs>(At);
            if (!r)
            {
                r = ScriptableObject.CreateInstance<PlaygroundPackRefs>();
                AssetDatabase.CreateAsset(r, At);
            }
            r.loop = AssetDatabase.LoadAssetAtPath<LoopSettings>("Assets/_Survival/Loop/Settings/LoopSettings.asset");
            EditorUtility.SetDirty(r);
            AssetDatabase.SaveAssets();
            Debug.Log($"PLAY-INV-1 refs: {(r.loop ? r.loop.name : "MISSING")}");
        }
    }
}
