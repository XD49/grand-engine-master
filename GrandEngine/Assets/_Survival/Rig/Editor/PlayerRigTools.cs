using GE.Survival.AnimMix;
using GE.Survival.Core;
using GE.Survival.Move;
using UnityEditor;
using UnityEngine;

namespace GE.Survival.Rig.EditorTools
{
    // ONE-1 sha 2: makes the player's one settings asset (once), and says how it differs from the numbers it was taken from.
    public static class PlayerRigTools
    {
        const string Root = "Assets/_Survival";
        public const string AssetPath = Root + "/Rig/Resources/" + PlayerRigSettings.ResourceName + ".asset";
        public const string ValleyPath = Root + "/Settings/ValleySettings.asset";
        public const string MovePath = Root + "/Move/Settings/MoveSettings.asset";
        public const string MixPath = Root + "/Anim/Mix/Settings/MixSettings.asset";
        public const string FreePath = Root + "/Anim/Mix/FreeClimb/Resources/FreeClimbSettings.asset";

        /// <summary>The asset; made from the numbers the Playground had if it does not exist. An asset that exists is never overwritten</summary>
        [MenuItem("Survival/Player Rig/Make the settings asset (only if missing)")]
        public static PlayerRigSettings Ensure()
        {
            var s = AssetDatabase.LoadAssetAtPath<PlayerRigSettings>(AssetPath);
            if (s) return s;
            var v = AssetDatabase.LoadAssetAtPath<ValleySettings>(ValleyPath);
            s = ScriptableObject.CreateInstance<PlayerRigSettings>();
            if (v)
            {
                s.walker = JsonUtility.FromJson<WalkerSettings>(JsonUtility.ToJson(v.walker));
                s.camera = JsonUtility.FromJson<CameraSettings>(JsonUtility.ToJson(v.camera));
                s.bodyMaterial = v.bodyMaterial;
            }
            s.move = AssetDatabase.LoadAssetAtPath<MoveSettings>(MovePath);
            s.mix = AssetDatabase.LoadAssetAtPath<MixSettings>(MixPath);
            s.freeClimb = AssetDatabase.LoadAssetAtPath<FreeClimbSettings>(FreePath);
            System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(AssetPath));
            AssetDatabase.CreateAsset(s, AssetPath); AssetDatabase.SaveAssets();
            Debug.Log($"PLAYERRIG settings made at {AssetPath}: walker and camera from {ValleyPath}; move {(s.move ? "ok" : "MISSING")}, body {(s.mix ? "ok" : "MISSING")}, free climb {(s.freeClimb ? "ok" : "MISSING")}");
            return s;
        }

        /// <summary>"" when the asset holds what the Playground had before the rig; else what differs, one item per line</summary>
        public static string AgainstTheOld()
        {
            var s = AssetDatabase.LoadAssetAtPath<PlayerRigSettings>(AssetPath); if (!s) return "no PlayerRigSettings asset";
            var v = AssetDatabase.LoadAssetAtPath<ValleySettings>(ValleyPath); if (!v) return "no ValleySettings asset";
            var d = new System.Collections.Generic.List<string>();
            if (JsonUtility.ToJson(s.walker) != JsonUtility.ToJson(v.walker)) d.Add("the walk numbers differ from ValleySettings.walker");
            if (JsonUtility.ToJson(s.camera) != JsonUtility.ToJson(v.camera)) d.Add("the camera numbers differ from ValleySettings.camera");
            if (JsonUtility.ToJson(s.camClip) != JsonUtility.ToJson(new CamClip())) d.Add("the camera-against-the-world numbers differ from the code's own");
            if (s.bodyMaterial != v.bodyMaterial) d.Add("the stand-in material differs");
            if (s.move != AssetDatabase.LoadAssetAtPath<MoveSettings>(MovePath)) d.Add("the move rules are another asset");
            if (s.mix != AssetDatabase.LoadAssetAtPath<MixSettings>(MixPath)) d.Add("the body is another asset");
            if (s.freeClimb != AssetDatabase.LoadAssetAtPath<FreeClimbSettings>(FreePath)) d.Add("the free climb is another asset");
            return string.Join("\n", d);
        }

        /// <summary>-executeMethod GE.Survival.Rig.EditorTools.PlayerRigTools.MakeAsset</summary>
        public static void MakeAsset()
        {
            Ensure(); string d = AgainstTheOld();
            Debug.Log(d == "" ? "PLAYERRIG settings hold the numbers the Playground had" : "PLAYERRIG settings DIFFER: " + d.Replace("\n", "; "));
        }
    }
}
