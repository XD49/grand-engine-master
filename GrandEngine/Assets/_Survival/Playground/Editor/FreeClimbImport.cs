using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using GE.Survival.AnimMix;
using UnityEditor;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace GE.Survival.Playground.EditorTools
{
    // CLIMB-1: brings the braced-hang clips in as Humanoid on the clip rig's avatar (the same way MixImport does the other
    // Mixamo sets; that file is not touched and its avatar is only read) and measures each clip the free climb uses: where the
    // hips, hands and toes are at every 1/30 s in the clip's own frame.
    // -batchmode -executeMethod GE.Survival.Playground.EditorTools.FreeClimbImport.Run -quit
    public static class FreeClimbImport
    {
        const string Root = "Assets/_Survival/Anim/Mix/FreeClimb/";
        const string RigFbx = "Assets/_Survival/Art/Characters/Mannequin_v03/Mannequin_v03.fbx", BodyFbx = "Assets/_Survival/Art/Characters/Mannequin_v03/Mannequin_v03_zoned.fbx";
        const string OldClips = "Assets/_Survival/Art/Characters/Mannequin_v03/Clips/";

        [MenuItem("Survival/CLIMB-1 import free climb clips")]
        public static void Run()
        {
            var rig = AssetDatabase.LoadAllAssetsAtPath(RigFbx).OfType<Avatar>().FirstOrDefault();
            if (!rig || !rig.isHuman) { Debug.LogError("CLIMB1 import: no clip rig avatar"); return; }
            var sb = new StringBuilder(); var clips = new Dictionary<string, AnimationClip>();
            foreach (var f in Directory.GetFiles(Root + "Clips", "*.fbx").OrderBy(x => x))
            {
                var path = f.Replace('\\', '/'); var n = Path.GetFileNameWithoutExtension(path);
                var mi = (ModelImporter)AssetImporter.GetAtPath(path);
                mi.animationType = ModelImporterAnimationType.Human; mi.importAnimation = true; mi.materialImportMode = ModelImporterMaterialImportMode.None;
                mi.avatarSetup = ModelImporterAvatarSetup.CopyFromOther; mi.sourceAvatar = rig;
                var c = mi.defaultClipAnimations.OrderByDescending(a => a.lastFrame - a.firstFrame).First();
                c.name = n; c.loopTime = !n.Contains("hop"); c.loopPose = false;
                c.lockRootRotation = c.keepOriginalOrientation = c.lockRootHeightY = c.keepOriginalPositionY = c.lockRootPositionXZ = c.keepOriginalPositionXZ = true;
                mi.clipAnimations = new[] { c }; mi.SaveAndReimport();
                var clip = Load(path);
                if (!clip || !clip.isHumanMotion) { Debug.LogError($"CLIMB1 import: {n} is not a Humanoid clip"); continue; }
                clips[n] = clip;
            }
            foreach (var n in new[] { "climb wall up", "climb wall down" }) { var c = Load(OldClips + n + ".fbx"); if (c) clips[n] = c; else Debug.LogError("CLIMB1 import: no clip " + n); }
            var set = AssetDatabase.LoadAssetAtPath<FreeClimbSettings>(Root + "Resources/FreeClimbSettings.asset");
            if (!set) { Directory.CreateDirectory(Root + "Resources"); set = ScriptableObject.CreateInstance<FreeClimbSettings>(); AssetDatabase.CreateAsset(set, Root + "Resources/FreeClimbSettings.asset"); }
            set.clips.Clear();
            var go = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(BodyFbx)); go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            var an = go.GetComponent<Animator>(); an.applyRootMotion = false; an.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            var g = PlayableGraph.Create("CLIMB1 measure"); g.SetTimeUpdateMode(DirectorUpdateMode.Manual); var o = AnimationPlayableOutput.Create(g, "out", an);
            var bones = new[] { HumanBodyBones.Hips, HumanBodyBones.LeftHand, HumanBodyBones.RightHand, HumanBodyBones.LeftToes, HumanBodyBones.RightToes }.Select(an.GetBoneTransform).ToArray();
            foreach (var kv in clips)
            {
                var fc = new FreeClimbSettings.Clip { name = kv.Key, clip = kv.Value, length = kv.Value.length };
                int k = Mathf.Max(2, Mathf.RoundToInt(kv.Value.length * 30f)); fc.track = new Vector3[(k + 1) * 5];
                sb.AppendLine($"## {kv.Key} length {kv.Value.length:0.000}");
                var p = AnimationClipPlayable.Create(g, kv.Value); p.SetApplyFootIK(false); o.SetSourcePlayable(p);
                for (int i = 0; i <= k; i++)
                {
                    float t = kv.Value.length * Mathf.Min(i / (float)k, 0.9999f); p.SetTime(t); p.SetTime(t); g.Evaluate(0f);
                    for (int b = 0; b < 5; b++) fc.track[i * 5 + b] = bones[b].position;
                    if (i % Mathf.Max(1, k / 12) == 0) sb.AppendLine($"{t:0.00} " + string.Join(" | ", bones.Select(x => $"{x.position.x:0.00} {x.position.y:0.00} {x.position.z:0.00}")) + $" | hipyaw {bones[0].eulerAngles.y:0}");
                }
                p.Destroy(); set.clips.Add(fc);
            }
            g.Destroy(); Object.DestroyImmediate(go);
            EditorUtility.SetDirty(set); AssetDatabase.SaveAssets();
            var outDir = Path.GetFullPath(Application.dataPath + "/../../reports/climb/climb1"); Directory.CreateDirectory(outDir); File.WriteAllText(outDir + "/clip_tracks.txt", "hips | L wrist | R wrist | L toes | R toes (clip frame, m)\n" + sb);
            Debug.Log($"CLIMB1 import done: {clips.Count} clips");
        }

        static AnimationClip Load(string path) => AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().FirstOrDefault(c => !c.name.StartsWith("__preview__"));
    }
}
