using System.Linq;
using GE.Survival.Core;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Anim.EditorTools
{
    // ANIM-1 tools. Batch:
    //   -executeMethod GE.Survival.Anim.EditorTools.AnimSceneTools.MakeAssets -quit   import the reference body, controller, settings, scene
    //   -executeMethod GE.Survival.Anim.EditorTools.AnimCheck.Check (no -quit)          the Play check, numbers, stills, video frames
    // Every line logged starts ANIM.
    public static class AnimSceneTools
    {
        const string Root = "Assets/_Survival";
        public const string ScenePath = Root + "/Scenes/Survival_Anim.unity";
        public const string Model = Root + "/Anim/Reference/UAL1_Standard_RM.fbx";
        const string Dir = Root + "/Anim/Settings";
        public const string SettingsPath = Dir + "/AnimSettings.asset";
        const string ValleyPath = Dir + "/AnimValleySettings.asset", ControllerPath = Dir + "/ReferenceBody.controller";
        const string CoreValley = Root + "/Settings/ValleySettings.asset";

        // the clips the blend tree uses (first name found wins)
        static readonly string[] IdleNames = { "Idle_Loop", "Idle" }, WalkNames = { "Walk_Loop", "Walk" }, RunNames = { "Jog_Fwd_Loop", "Jog_Loop", "Run_Loop" }, SprintNames = { "Sprint_Loop", "Sprint" };

        [MenuItem("Survival/Make ANIM-1 assets and scene")]
        public static void MakeAssets()
        {
            if (!AssetDatabase.IsValidFolder(Dir)) AssetDatabase.CreateFolder(Root + "/Anim", "Settings");

            // 1. the reference body: Humanoid, axis conversion baked, every *_Loop clip loops; root height and turn stay in the
            //    pose (root motion is off in the game, so they would be lost otherwise); forward travel is left out of the pose so
            //    each clip's own ground speed can be measured
            var mi = (ModelImporter)AssetImporter.GetAtPath(Model);
            if (mi == null) { Debug.LogError("ANIM no reference body at " + Model); return; }
            mi.bakeAxisConversion = true; mi.animationType = ModelImporterAnimationType.Human; mi.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            mi.importAnimation = true; mi.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
            mi.SaveAndReimport();
            mi = (ModelImporter)AssetImporter.GetAtPath(Model);
            var clips = mi.defaultClipAnimations;
            foreach (var c in clips)
            {
                bool loop = c.name.EndsWith("_Loop");
                c.loopTime = loop; c.loopPose = false;
                c.lockRootRotation = true; c.keepOriginalOrientation = true;
                c.lockRootHeightY = true; c.keepOriginalPositionY = true;
                c.lockRootPositionXZ = false;
            }
            mi.clipAnimations = clips; mi.SaveAndReimport();
            var all = AssetDatabase.LoadAllAssetsAtPath(Model).OfType<AnimationClip>().Where(c => !c.name.StartsWith("__preview__")).ToList();
            Debug.Log($"ANIM clips ({all.Count}): " + string.Join(", ", all.Select(c => $"{c.name} {Flat(c.averageSpeed):0.00}m/s {c.length:0.00}s")));
            AnimationClip Pick(string[] names) => names.Select(n => all.FirstOrDefault(c => Short(c.name) == n)).FirstOrDefault(c => c);
            var idle = Pick(IdleNames); var walk = Pick(WalkNames); var run = Pick(RunNames); var sprint = Pick(SprintNames);
            if (!idle || !walk || !run || !sprint) { Debug.LogError($"ANIM a clip is missing: idle {idle} walk {walk} run {run} sprint {sprint}"); return; }

            // 2. settings, with the clips' measured ground speeds
            var s = AssetDatabase.LoadAssetAtPath<AnimSettings>(SettingsPath);
            if (!s) { s = ScriptableObject.CreateInstance<AnimSettings>(); AssetDatabase.CreateAsset(s, SettingsPath); }
            s.stride.walkClipSpeed = Flat(walk.averageSpeed); s.stride.runClipSpeed = Flat(run.averageSpeed); s.stride.sprintClipSpeed = Flat(sprint.averageSpeed);
            Debug.Log($"ANIM clip speeds: walk {walk.name} {s.stride.walkClipSpeed:0.00}, run {run.name} {s.stride.runClipSpeed:0.00}, sprint {sprint.name} {s.stride.sprintClipSpeed:0.00} m/s");

            // 3. the controller: one layer, IK pass on, a 1D blend tree on Gait: idle 0, walk 1, run 2, sprint 3
            AssetDatabase.DeleteAsset(ControllerPath);
            var ac = AnimatorController.CreateAnimatorControllerAtPath(ControllerPath);
            ac.AddParameter("Gait", AnimatorControllerParameterType.Float);
            var layers = ac.layers; layers[0].iKPass = true; ac.layers = layers;
            var state = ac.CreateBlendTreeInController("Locomotion", out var tree, 0);
            tree.blendType = BlendTreeType.Simple1D; tree.blendParameter = "Gait"; tree.useAutomaticThresholds = false;
            tree.AddChild(idle, 0f); tree.AddChild(walk, 1f); tree.AddChild(run, 2f); tree.AddChild(sprint, 3f); // gait index; LocoMath maps speed to it
            ac.layers[0].stateMachine.defaultState = state;
            s.controller = ac; s.bodyPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Model);
            EditorUtility.SetDirty(s);

            // 4. our own copy of the core valley settings
            var vs = AssetDatabase.LoadAssetAtPath<ValleySettings>(ValleyPath);
            if (!vs) { vs = Object.Instantiate(AssetDatabase.LoadAssetAtPath<ValleySettings>(CoreValley)); AssetDatabase.CreateAsset(vs, ValleyPath); }
            // a real firm-ground walk (Core's 2.6 m/s is a slow-jog speed that no walk or run clip has); run stays Core's sprint
            vs.walker.walkSpeed = 1.5f; vs.walker.sprintSpeed = 4f; EditorUtility.SetDirty(vs); // the speeds passed to S0-MOVE
            AssetDatabase.SaveAssets();

            // the body's size against the walker
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(s.bodyPrefab);
            var bounds = new Bounds(inst.transform.position, Vector3.zero); foreach (var r in inst.GetComponentsInChildren<Renderer>()) bounds.Encapsulate(r.bounds);
            var an = inst.GetComponent<Animator>();
            Debug.Log($"ANIM body: renderers {inst.GetComponentsInChildren<Renderer>().Length}, height {bounds.size.y:0.00} m (walker {vs.walker.height}), human {(an && an.avatar ? an.avatar.isHuman : false)}, materials {string.Join(", ", inst.GetComponentsInChildren<Renderer>().SelectMany(r => r.sharedMaterials).Where(m => m).Select(m => m.name + ":" + m.shader.name).Distinct())}");
            Object.DestroyImmediate(inst);

            // 5. the scene
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var valley = new GameObject("SurvivalValley").AddComponent<SurvivalValley>(); valley.EditorSetSettings(vs);
            var rig = new GameObject("AnimRig").AddComponent<AnimRig>(); rig.EditorSet(s, valley);
            EditorUtility.SetDirty(valley); EditorUtility.SetDirty(rig); EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log("ANIM assets and scene written: " + ScenePath);
        }

        static string Short(string n) => n.Substring(n.LastIndexOf('|') + 1); // "Armature|Walk_Loop" -> "Walk_Loop"
        static float Flat(Vector3 v) => new Vector2(v.x, v.z).magnitude;
    }
}
