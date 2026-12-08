using System.Linq;
using UnityEditor;
using UnityEngine;

namespace GrandEngine.MasterBody
{
    // CHAR-1: import rules for Art/Master (the Tripo player model): Humanoid, an avatar from each file (Mixamo bone names map
    // by themselves), scaled so the figure stands 1.8 m, looping locomotion clips, the texture point-filtered at PS2 size.
    public class MasterImport : AssetPostprocessor
    {
        public const string Dir = "Assets/_Game/Art/Master/";
        public const float Scale = 1.748f; // the file stands 1.03 m (Inspect); 1.8 m wanted
        public static int TexSize = 512; // 512 or 256: the capture tries both

        void OnPreprocessModel()
        {
            if (!assetPath.StartsWith(Dir)) return;
            var mi = (ModelImporter)assetImporter;
            mi.animationType = ModelImporterAnimationType.Human; mi.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            mi.globalScale = Scale; mi.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
        }
        void OnPreprocessAnimation()
        {
            if (!assetPath.StartsWith(Dir)) return;
            var mi = (ModelImporter)assetImporter;
            mi.clipAnimations = mi.defaultClipAnimations.Select(c => { c.loopTime = c.name.Contains("idle") || c.name.Contains("walk") || c.name.Contains("run"); c.lockRootRotation = c.lockRootHeightY = c.lockRootPositionXZ = true; c.keepOriginalPositionY = true; return c; }).ToArray();
        }
        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith(Dir)) return;
            var ti = (TextureImporter)assetImporter; ti.filterMode = FilterMode.Point; ti.maxTextureSize = TexSize; ti.mipmapEnabled = false;
        }

        public static void Extract() // the texture is embedded in the FBX: take it out once so it gets the import rules above
        {
            Debug.Log("MASTER extract " + ((ModelImporter)AssetImporter.GetAtPath(Dir + "Master_body.fbx")).ExtractTextures(Dir.TrimEnd('/')));
            AssetDatabase.Refresh(); foreach (var f in new[] { "Master_body", "Master_clips_a", "Master_clips_b" }) AssetDatabase.ImportAsset(Dir + f + ".fbx", ImportAssetOptions.ForceUpdate);
            Inspect();
        }

        public static void Inspect()
        {
            foreach (var f in new[] { "Master_body", "Master_clips_a", "Master_clips_b" })
            {
                var all = AssetDatabase.LoadAllAssetsAtPath(Dir + f + ".fbx");
                var go = all.OfType<GameObject>().First(g => g.transform.parent == null);
                var av = all.OfType<Avatar>().FirstOrDefault();
                var smr = go.GetComponentsInChildren<SkinnedMeshRenderer>();
                var b = smr.Length > 0 ? smr[0].bounds : default;
                Debug.Log($"MASTER {f}: avatar {(av ? av.isValid + "/" + av.isHuman : "none")} bones {smr.Sum(s => s.bones.Length)} smr {smr.Length} bounds {b.size} min {b.min} rot {go.transform.GetChild(0).localEulerAngles} mats {string.Join(",", all.OfType<Material>().Select(m => m.name))} tex {string.Join(",", all.OfType<Texture>().Select(t => t.name + " " + t.width))}");
                foreach (var c in all.OfType<AnimationClip>().Where(c => !c.name.StartsWith("__"))) Debug.Log($"MASTER   clip {c.name} {c.length:0.00}s loop {c.isLooping} human {c.humanMotion}");
                if (av && av.isHuman)
                {
                    var mapped = av.humanDescription.human.Select(h => h.humanName).ToList();
                    Debug.Log("MASTER   unmapped: " + string.Join(", ", HumanTrait.BoneName.Where((n, i) => !mapped.Contains(n) && HumanTrait.RequiredBone(i) == false).Take(60)));
                    Debug.Log("MASTER   mapped " + mapped.Count + ": " + string.Join(", ", av.humanDescription.human.Select(h => h.humanName + "=" + h.boneName)));
                    var all2 = go.GetComponentsInChildren<Transform>().Select(t => t.name).Where(n => !av.humanDescription.human.Any(h => h.boneName == n));
                    Debug.Log("MASTER   skeleton bones not in the avatar: " + string.Join(", ", all2));
                }
            }
        }
    }
}
