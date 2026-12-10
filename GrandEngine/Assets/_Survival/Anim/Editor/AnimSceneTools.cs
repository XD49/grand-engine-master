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
            mi.isReadable = true; // the torso is measured from the mesh (arms clear the coat)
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
            if (!s.move) s.move = AssetDatabase.LoadAssetAtPath<GE.Survival.Move.MoveSettings>("Assets/_Survival/Move/Settings/MoveSettings.asset"); // the snow curve the drag stand-in reads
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

        // ---- ANIM-1 step 2: Art's three test bodies, Humanoid, the same controller ----
        //   -executeMethod GE.Survival.Anim.EditorTools.AnimSceneTools.ImportBodies -quit
        public static readonly string[] BodyNames = { "A", "A2", "A2b", "B", "C2" };
        public static string BodyPath(string n) => $"{Root}/Anim/Bodies/{n}/Body{n}.fbx";

        [MenuItem("Survival/Import ANIM-1 test bodies")]
        public static void ImportBodies()
        {
            var s = AssetDatabase.LoadAssetAtPath<AnimSettings>(SettingsPath);
            if (!s) { Debug.LogError("ANIM no settings: run MakeAssets first"); return; }
            var list = new System.Collections.Generic.List<BodyChoice>(); HumanBone[] bMap = null; Texture2D darkTex = null, lightTex = null;
            foreach (var n in new[] { "reference" }.Concat(BodyNames))
            {
                string path = n == "reference" ? Model : BodyPath(n);
                var mi = (ModelImporter)AssetImporter.GetAtPath(path);
                if (mi == null) { Debug.LogError("ANIM no body at " + path); continue; }
                var msgs = new System.Collections.Generic.List<string>();
                Application.LogCallback grab = (m, st, t) => { if (t != LogType.Log) msgs.Add($"{t}: {m.Split('\n')[0]}"); };
                Application.logMessageReceived += grab;
                if (n != "reference")
                {
                    // start from the file each time: the avatar's stored skeleton pose would carry over from the last import
                    var clean = new HumanDescription { upperArmTwist = 0.5f, lowerArmTwist = 0.5f, upperLegTwist = 0.5f, lowerLegTwist = 0.5f, armStretch = 0.05f, legStretch = 0.05f, feetSpacing = 0f, hasTranslationDoF = false };
                    mi.humanDescription = clean; mi.animationType = ModelImporterAnimationType.Generic; mi.SaveAndReimport(); mi = (ModelImporter)AssetImporter.GetAtPath(path);
                    // the same import as the reference body: Humanoid from this model, axis conversion baked, no clips of its own
                    mi.bakeAxisConversion = true; mi.animationType = ModelImporterAnimationType.Human; mi.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                    mi.importAnimation = false; mi.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
                    mi.SaveAndReimport(); mi = (ModelImporter)AssetImporter.GetAtPath(path);
                }
                // Art's exports carry the base colour only as a PNG beside the FBX (embedded textures come in grey): one URP Lit
                // material per body with that map, every material of the FBX remapped to it
                darkTex = lightTex = null;
                if (n != "reference")
                {
                    string png = path.Substring(0, path.Length - 4) + "_basecolor.png";
                    var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(png);
                    if (tex)
                    {
                        string matPath = path.Substring(0, path.Length - 4) + "_mat.mat";
                        var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
                        if (!mat) { mat = new Material(Shader.Find("Universal Render Pipeline/Lit")); AssetDatabase.CreateAsset(mat, matPath); }
                        mat.SetTexture("_BaseMap", tex); mat.SetColor("_BaseColor", Color.white); mat.SetFloat("_Smoothness", 0.15f); mat.SetFloat("_Metallic", 0f); EditorUtility.SetDirty(mat);
                        var names = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Material>().Select(m => m.name).Concat(mi.GetExternalObjectMap().Keys.Where(k => k.type == typeof(Material)).Select(k => k.name)).Distinct().ToList();
                        foreach (var mn in names) mi.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), mn), mat);
                        mi.SaveAndReimport(); mi = (ModelImporter)AssetImporter.GetAtPath(path);
                        darkTex = tex; lightTex = AssetDatabase.LoadAssetAtPath<Texture2D>(path.Substring(0, path.Length - 4) + "_basecolor_light.png");
                        Debug.Log($"ANIM body {n}: light map {(lightTex ? lightTex.name : "none")}");
                        Debug.Log($"ANIM body {n}: base colour {tex.name} ({tex.width}x{tex.height}) on {matPath}, remapped {names.Count} material(s): {string.Join(", ", names)}");
                    }
                }
                // the torso is measured from the mesh at run time (arms clear the coat): the mesh must stay readable
                if (!mi.isReadable) { mi.isReadable = true; mi.SaveAndReimport(); mi = (ModelImporter)AssetImporter.GetAtPath(path); }
                // C2's automatic map left out bones it has (its rigid parts weight no part to them, so Unity skips them): the
                // hand fix = B's map (the same skeleton and names), only bones C2 really has. Logged, it is a result.
                if (n == "C2" && bMap != null)
                {
                    var names = new System.Collections.Generic.HashSet<string>(AssetDatabase.LoadAssetAtPath<GameObject>(path).GetComponentsInChildren<Transform>(true).Select(t => t.name));
                    var auto = mi.humanDescription.human ?? new HumanBone[0];
                    var fix = bMap.Where(h => names.Contains(h.boneName)).ToArray();
                    Debug.Log($"ANIM body C2: automatic map {auto.Length} bones; hand fix: B's map, {fix.Length} bones C2 has (added {string.Join(" ", fix.Select(h => h.humanName).Except(auto.Select(h => h.humanName)))}); bones in the file: {string.Join(" ", names)}");
                    var hd = mi.humanDescription; hd.human = fix; mi.humanDescription = hd; mi.SaveAndReimport(); mi = (ModelImporter)AssetImporter.GetAtPath(path);
                }
                Application.logMessageReceived -= grab;
                if (n == "B") bMap = mi.humanDescription.human;
                var subs = AssetDatabase.LoadAllAssetsAtPath(path);
                var av = subs.OfType<Avatar>().FirstOrDefault();
                var map = mi.humanDescription.human ?? new HumanBone[0];
                var mapped = new System.Collections.Generic.HashSet<string>(map.Select(h => h.humanName));
                var missing = HumanTrait.BoneName.Where(b => !mapped.Contains(b)).ToList();
                var missingRequired = missing.Where(b => HumanTrait.RequiredBone(System.Array.IndexOf(HumanTrait.BoneName, b))).ToList();
                var go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                var inst = (GameObject)PrefabUtility.InstantiatePrefab(go);
                var rs = inst.GetComponentsInChildren<Renderer>(); var b0 = new Bounds(inst.transform.position, Vector3.zero); bool first = true;
                foreach (var r in rs)
                {
                    var mesh = new Mesh(); if (r is SkinnedMeshRenderer sk) sk.BakeMesh(mesh, true); else if (r.GetComponent<MeshFilter>()) mesh = r.GetComponent<MeshFilter>().sharedMesh; else continue;
                    foreach (var vtx in mesh.vertices) { var w = r.transform.TransformPoint(vtx); if (first) { b0 = new Bounds(w, Vector3.zero); first = false; } else b0.Encapsulate(w); }
                }
                var mats = rs.SelectMany(r => r.sharedMaterials).Where(m => m).Distinct().ToList();
                int textured = mats.Count(m => m.mainTexture);
                var an = inst.GetComponent<Animator>(); var hips = an && an.isHuman ? an.GetBoneTransform(HumanBodyBones.Hips) : null;
                var skinned = inst.GetComponentsInChildren<SkinnedMeshRenderer>(); int bones = inst.GetComponentsInChildren<Transform>().Length;
                Debug.Log($"ANIM body {n}: avatar {(av ? "made" : "NONE")}, valid {(av && av.isValid)}, human {(av && av.isHuman)}, bones mapped {map.Length}/{HumanTrait.BoneCount} " +
                          $"(required missing: {(missingRequired.Count == 0 ? "none" : string.Join(" ", missingRequired))}; optional not mapped: {string.Join(" ", missing.Except(missingRequired))}); " +
                          $"height {b0.size.y:0.00} m, hips at {(hips ? hips.position.y : 0f):0.00} m, forward {(hips ? hips.forward : Vector3.zero)}, renderers {rs.Length} ({skinned.Length} skinned), transforms {bones}, " +
                          $"materials {mats.Count} ({textured} textured: {string.Join(", ", mats.Select(m => m.name + (m.mainTexture ? "[" + m.mainTexture.name + "]" : "")))}), textures in the file {subs.OfType<Texture2D>().Count()}; " +
                          $"import messages {msgs.Count}" + (msgs.Count > 0 ? ": " + string.Join(" | ", msgs.Distinct().Take(12)) : ""));
                Debug.Log($"ANIM body {n} map: " + string.Join(", ", map.Select(h => h.humanName + "=" + h.boneName)));
                Object.DestroyImmediate(inst);
                if (n != "reference" && av && av.isValid && av.isHuman) list.Add(new BodyChoice { name = n, prefab = go, dark = darkTex, light = lightTex });
            }
            s.bodies = list.ToArray(); EditorUtility.SetDirty(s); AssetDatabase.SaveAssets();
            Debug.Log($"ANIM bodies on F7: reference, {string.Join(", ", list.Select(b => b.name))}");
        }

        // ---- UAL 2 (Quaternius, CC0): the zombie walk as the plough clip, blended into the walk by the Plough parameter ----
        //   -executeMethod GE.Survival.Anim.EditorTools.AnimSceneTools.AddUal2 -quit
        public const string Ual2 = Root + "/Anim/Reference/UAL2_Standard_RM.fbx";
        [MenuItem("Survival/Add UAL 2 plough clip")]
        public static void AddUal2()
        {
            var mi = (ModelImporter)AssetImporter.GetAtPath(Ual2); if (mi == null) { Debug.LogError("ANIM no UAL 2 at " + Ual2); return; }
            mi.bakeAxisConversion = true; mi.animationType = ModelImporterAnimationType.Human; mi.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            mi.importAnimation = true; mi.materialImportMode = ModelImporterMaterialImportMode.None; mi.SaveAndReimport(); mi = (ModelImporter)AssetImporter.GetAtPath(Ual2);
            var clips = mi.defaultClipAnimations;
            foreach (var c in clips) { c.loopTime = c.name.EndsWith("_Loop"); c.loopPose = false; c.lockRootRotation = true; c.keepOriginalOrientation = true; c.lockRootHeightY = true; c.keepOriginalPositionY = true; c.lockRootPositionXZ = false; }
            mi.clipAnimations = clips; mi.SaveAndReimport();
            var all = AssetDatabase.LoadAllAssetsAtPath(Ual2).OfType<AnimationClip>().Where(c => !c.name.StartsWith("__preview__")).ToList();
            Debug.Log($"ANIM UAL 2 clips ({all.Count}): " + string.Join(", ", all.Select(c => $"{Short(c.name)} {Flat(c.averageSpeed):0.00}m/s {c.length:0.00}s")));
            var plough = all.FirstOrDefault(c => Short(c.name) == "Zombie_Walk_Fwd_Loop"); if (!plough) { Debug.LogError("ANIM no Zombie_Walk_Fwd_Loop"); return; }
            var s = AssetDatabase.LoadAssetAtPath<AnimSettings>(SettingsPath); var ac = s.controller as AnimatorController;
            var tree = ac.layers[0].stateMachine.states.Select(st => st.state.motion).OfType<BlendTree>().First();
            if (!ac.parameters.Any(p => p.name == "Plough")) ac.AddParameter("Plough", AnimatorControllerParameterType.Float);
            var kids = tree.children; int wi = System.Array.FindIndex(kids, k => Mathf.Approximately(k.threshold, 1f));
            var walk = kids[wi].motion as AnimationClip ?? ((kids[wi].motion as BlendTree)?.children[0].motion as AnimationClip);
            var sub = new BlendTree { name = "Walk or plough", blendType = BlendTreeType.Simple1D, blendParameter = "Plough", useAutomaticThresholds = false, hideFlags = HideFlags.HideInHierarchy };
            AssetDatabase.AddObjectToAsset(sub, ac); sub.AddChild(walk, 0f); sub.AddChild(plough, 1f);
            kids[wi].motion = sub; tree.children = kids;
            s.stride.ploughClipSpeed = Flat(plough.averageSpeed); EditorUtility.SetDirty(tree); EditorUtility.SetDirty(ac); EditorUtility.SetDirty(s); AssetDatabase.SaveAssets();
            Debug.Log($"ANIM UAL 2: walk slot = {walk.name} (Plough 0) / {plough.name} (Plough 1), plough clip speed {s.stride.ploughClipSpeed:0.00} m/s vs walk {s.stride.walkClipSpeed:0.00}");
        }

        static string Short(string n) => n.Substring(n.LastIndexOf('|') + 1); // "Armature|Walk_Loop" -> "Walk_Loop"
        static float Flat(Vector3 v) => new Vector2(v.x, v.z).magnitude;
    }
}
