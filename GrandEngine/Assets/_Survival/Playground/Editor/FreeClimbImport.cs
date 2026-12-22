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
            Falls(clips);
            foreach (var n in new[] { "climb wall up", "climb wall down" }) { var c = Load(OldClips + n + ".fbx"); if (c) clips[n] = c; else Debug.LogError("CLIMB1 import: no clip " + n); }
            var set = AssetDatabase.LoadAssetAtPath<FreeClimbSettings>(Root + "Resources/FreeClimbSettings.asset");
            if (!set) { Directory.CreateDirectory(Root + "Resources"); set = ScriptableObject.CreateInstance<FreeClimbSettings>(); AssetDatabase.CreateAsset(set, Root + "Resources/FreeClimbSettings.asset"); }
            set.clips.Clear();
            var go = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(BodyFbx)); go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            var an = go.GetComponent<Animator>(); an.applyRootMotion = false; an.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            var g = PlayableGraph.Create("CLIMB1 measure"); g.SetTimeUpdateMode(DirectorUpdateMode.Manual); var o = AnimationPlayableOutput.Create(g, "out", an);
            var bones = new[] { HumanBodyBones.Hips, HumanBodyBones.LeftHand, HumanBodyBones.RightHand, HumanBodyBones.LeftToes, HumanBodyBones.RightToes }.Select(an.GetBoneTransform).ToArray();
            var lies = new StringBuilder("s | hips x y z | head from the hips: yaw deg, height m | belly up 1 .. down -1 | hips yaw | lowest of the feet m\n");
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
                if (kv.Key.StartsWith("fc ")) Lies(kv.Key, kv.Value, g, o, p, an, lies);
                p.Destroy(); set.clips.Add(fc);
            }
            g.Destroy(); Object.DestroyImmediate(go);
            EditorUtility.SetDirty(set); AssetDatabase.SaveAssets();
            var outDir = Path.GetFullPath(Application.dataPath + "/../../reports/climb/climb1"); Directory.CreateDirectory(outDir); File.WriteAllText(outDir + "/clip_tracks.txt", "hips | L wrist | R wrist | L toes | R toes (clip frame, m)\n" + sb);
            File.WriteAllText(Path.GetFullPath(Application.dataPath + "/../../reports/climb/climb2c/fall_clips.txt"), lies.ToString());
            Debug.Log($"CLIMB1 import done: {clips.Count} clips");
        }

        // B26: how he lies in each of the fall's clips on his own body, every 0.1 s
        static void Lies(string n, AnimationClip clip, PlayableGraph g, AnimationPlayableOutput o, AnimationClipPlayable p, Animator an, StringBuilder sb)
        {
            sb.AppendLine($"## {n} length {clip.length:0.00}");
            Transform B(HumanBodyBones b) => an.GetBoneTransform(b);
            var h = B(HumanBodyBones.Hips);
            for (float t = 0f; t < clip.length; t += 0.1f)
            {
                p.SetTime(t);
                p.SetTime(t);
                g.Evaluate(0f);
                var up = B(HumanBodyBones.Head).position - h.position;
                var across = B(HumanBodyBones.RightUpperLeg).position - B(HumanBodyBones.LeftUpperLeg).position;
                var belly = Vector3.Cross(across, B(HumanBodyBones.Spine).position - h.position).normalized;
                float low = Mathf.Min(Mathf.Min(B(HumanBodyBones.LeftToes).position.y, B(HumanBodyBones.RightToes).position.y), Mathf.Min(B(HumanBodyBones.LeftFoot).position.y, B(HumanBodyBones.RightFoot).position.y));
                sb.AppendLine($"{t:0.0} | {h.position.x:0.00} {h.position.y:0.00} {h.position.z:0.00} | {Mathf.Atan2(up.x, up.z) * Mathf.Rad2Deg:0} {up.y:0.00} | {belly.y:0.00} | {Mathf.Atan2(belly.x, belly.z) * Mathf.Rad2Deg:0} | {low:0.00}");
            }
        }

        // The fall set (12-23, Clips/FallSrc): these files are recorded onto the clip rig, so they need no Humanoid import of their own.
        // Each is played raw on its own file; every 1/30 s each bone's turn away from its own rest pose (the skin's bind pose) is put
        // on the clip rig's bone of the same name, on top of that bone's rest pose, and the rig's human pose is written down as a
        // Humanoid clip (Clips/<name>.anim). Checked: the recorded clip on the game body is within 0.9 cm of the file at hips, head, hands, feet.
        static Dictionary<string, Quaternion> Rest(GameObject go)
        {
            var d = new Dictionary<string, Quaternion>();
            foreach (var smr in go.GetComponentsInChildren<SkinnedMeshRenderer>())
            {
                var bind = smr.sharedMesh.bindposes;
                for (int i = 0; i < smr.bones.Length && i < bind.Length; i++)
                    if (smr.bones[i] && !d.ContainsKey(smr.bones[i].name)) d[smr.bones[i].name] = smr.transform.rotation * bind[i].inverse.rotation;
            }
            return d;
        }
        static void Falls(Dictionary<string, AnimationClip> clips)
        {
            string src = Root + "Clips/FallSrc";
            if (!Directory.Exists(src)) return;
            var rigGo = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(RigFbx));
            rigGo.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
            var rigAn = rigGo.GetComponent<Animator>();
            var pose = new HumanPoseHandler(rigAn.avatar, rigGo.transform);
            var hp = new HumanPose();
            var to = rigGo.GetComponentsInChildren<Transform>().Where(x => x != rigGo.transform).GroupBy(x => x.name).ToDictionary(x => x.Key, x => x.First());
            var restTo = Rest(rigGo);
            foreach (var f in Directory.GetFiles(src, "*.fbx").OrderBy(x => x))
            {
                var path = f.Replace('\\', '/');
                var n = Path.GetFileNameWithoutExtension(path);
                var mi = (ModelImporter)AssetImporter.GetAtPath(path);
                mi.animationType = ModelImporterAnimationType.Generic;
                mi.avatarSetup = ModelImporterAvatarSetup.NoAvatar;
                mi.sourceAvatar = null;
                mi.importAnimation = true;
                mi.materialImportMode = ModelImporterMaterialImportMode.None;
                mi.animationCompression = ModelImporterAnimationCompression.Off;
                mi.SaveAndReimport();
                var raw = Load(path);
                if (!raw)
                {
                    Debug.LogError("CLIMB1 import: no clip in " + path);
                    continue;
                }
                var go = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(path));
                go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                var restFrom = Rest(go);
                // parents before children
                var from = go.GetComponentsInChildren<Transform>().Where(x => restFrom.ContainsKey(x.name) && restTo.ContainsKey(x.name)).ToArray();
                var hipsFrom = from.First(x => x.name.EndsWith("Hips"));
                float off = from.Max(x => Quaternion.Angle(restFrom[x.name], restTo[x.name]));
                Debug.Log($"CLIMB1 import: {n}: {from.Length} bones; at rest its bones are turned up to {off:0} deg from the rig's");
                int k = Mathf.Max(2, Mathf.RoundToInt(raw.length * 30f));
                var curves = new AnimationCurve[7 + HumanTrait.MuscleCount];
                for (int i = 0; i < curves.Length; i++) curves[i] = new AnimationCurve();
                Quaternion was = Quaternion.identity;
                for (int i = 0; i <= k; i++)
                {
                    float t = raw.length * i / k;
                    raw.SampleAnimation(go, t);
                    to[hipsFrom.name].position = hipsFrom.position;
                    foreach (var b in from) to[b.name].rotation = b.rotation * Quaternion.Inverse(restFrom[b.name]) * restTo[b.name];
                    pose.GetHumanPose(ref hp);
                    var q = hp.bodyRotation;
                    // the same turn can be written two ways: keep to the one next to the last
                    if (i > 0 && Quaternion.Dot(was, q) < 0f) q = new Quaternion(-q.x, -q.y, -q.z, -q.w);
                    was = q;
                    float[] root = { hp.bodyPosition.x, hp.bodyPosition.y, hp.bodyPosition.z, q.x, q.y, q.z, q.w };
                    for (int r = 0; r < 7; r++) curves[r].AddKey(t, root[r]);
                    for (int m = 0; m < HumanTrait.MuscleCount; m++) curves[7 + m].AddKey(t, hp.muscles[m]);
                }
                Object.DestroyImmediate(go);
                var clip = new AnimationClip { name = n, frameRate = 30f };
                string[] rootName = { "RootT.x", "RootT.y", "RootT.z", "RootQ.x", "RootQ.y", "RootQ.z", "RootQ.w" };
                for (int r = 0; r < 7; r++) clip.SetCurve("", typeof(Animator), rootName[r], curves[r]);
                for (int m = 0; m < HumanTrait.MuscleCount; m++) clip.SetCurve("", typeof(Animator), Muscle(HumanTrait.MuscleName[m]), curves[7 + m]);
                var cs = AnimationUtility.GetAnimationClipSettings(clip);
                cs.loopTime = n == "fc tumble roll";
                cs.loopBlend = false;
                cs.loopBlendOrientation = cs.keepOriginalOrientation = cs.loopBlendPositionY = cs.keepOriginalPositionY = cs.loopBlendPositionXZ = cs.keepOriginalPositionXZ = true;
                AnimationUtility.SetAnimationClipSettings(clip, cs);
                string outPath = Root + "Clips/" + n + ".anim";
                var old = AssetDatabase.LoadAssetAtPath<AnimationClip>(outPath);
                if (old)
                {
                    // the settings asset keeps pointing at the same clip
                    EditorUtility.CopySerialized(clip, old);
                    clip = old;
                }
                else AssetDatabase.CreateAsset(clip, outPath);
                clips[n] = clip;
            }
            pose.Dispose();
            Object.DestroyImmediate(rigGo);
            AssetDatabase.SaveAssets();
        }
        // a finger's muscle is "Left Index 1 Stretched" in HumanTrait and "LeftHand.Index.1 Stretched" in a clip
        static string Muscle(string n)
        {
            foreach (var side in new[] { "Left", "Right" })
                foreach (var finger in new[] { "Thumb", "Index", "Middle", "Ring", "Little" })
                    if (n.StartsWith(side + " " + finger + " ")) return side + "Hand." + finger + "." + n.Substring(side.Length + finger.Length + 2);
            return n;
        }
        static AnimationClip Load(string path) => AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().FirstOrDefault(c => !c.name.StartsWith("__preview__"));
    }
}
