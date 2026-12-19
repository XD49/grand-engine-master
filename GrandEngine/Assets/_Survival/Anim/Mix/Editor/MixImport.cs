using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace GE.Survival.AnimMix.EditorTools
{
    // ANIM-1: everything made from the FBX files, in one pass (menu Survival/ANIM-1 build, or -executeMethod ...MixImport.BuildAndQuit):
    //   1 the body as Humanoid (its own avatar), the 49 clips as Humanoid on that avatar, loop flags and root settings per clip
    //   2 each clip's ground speed, measured from its own stance foot (the clips play in place; the walker moves the body)
    //   3 the Animator controller (states and blend trees; MixBody cross-fades between them), the upper-body mask
    //   4 the prefab (grey), the rifle's place in the hands from the aiming pose, MixSettings.asset
    public static class MixImport
    {
        public const string Root = "Assets/_Survival/Art/Characters/Mannequin_v03/";
        public const string BodyFbx = Root + "Mannequin_v03.fbx", ClipDir = Root + "Clips/";
        public const string Out = "Assets/_Survival/Anim/Mix/";
        public const string Controller = Out + "Mannequin_v03.controller", Mask = Out + "Mannequin_v03_UpperBody.mask", Prefab = Out + "Mannequin_v03.prefab", SettingsPath = Out + "Settings/MixSettings.asset";
        const string Grey = "Assets/_Survival/Anim/Bodies/Mannequin/Mannequin_Grey_mat.mat";
        const string Report = "../reports/anim/anim1/";
        static readonly StringBuilder log = new StringBuilder();
        static void Log(string s) { log.AppendLine(s); Debug.Log("ANIM1 " + s); }

        [MenuItem("Survival/ANIM-1 build (import, controller, prefab)")]
        public static void Build()
        {
            log.Clear(); Directory.CreateDirectory(Report);
            var avatar = ImportBody();
            var clips = ImportClips(avatar);
            var table = Measure(clips);
            var mask = MakeMask();
            var ctl = MakeController(clips, mask);
            var prefab = MakePrefab(ctl);
            var set = AssetDatabase.LoadAssetAtPath<MixSettings>(SettingsPath);
            if (!set) { Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(SettingsPath))); set = ScriptableObject.CreateInstance<MixSettings>(); AssetDatabase.CreateAsset(set, SettingsPath); }
            set.body = prefab; set.clips = table;
            Calibrate(set, clips);
            EditorUtility.SetDirty(set); AssetDatabase.SaveAssets();
            Gaits(set);
            File.WriteAllText(Report + "anim1_import.txt", log.ToString());
        }
        public static void BuildAndQuit() { int code = 0; try { Build(); } catch (System.Exception e) { Debug.LogException(e); code = 1; } EditorApplication.Exit(code); }

        // ---------------- 1 import ----------------
        static Avatar ImportBody()
        {
            var mi = (ModelImporter)AssetImporter.GetAtPath(BodyFbx); if (!mi) throw new System.Exception("no body fbx at " + BodyFbx);
            mi.animationType = ModelImporterAnimationType.Human; mi.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            mi.importAnimation = false; mi.materialImportMode = ModelImporterMaterialImportMode.None; mi.optimizeGameObjects = false;
            mi.SaveAndReimport();
            var avatar = AssetDatabase.LoadAllAssetsAtPath(BodyFbx).OfType<Avatar>().FirstOrDefault();
            if (!avatar || !avatar.isValid || !avatar.isHuman) throw new System.Exception("the body did not make a valid Humanoid avatar");
            mi = (ModelImporter)AssetImporter.GetAtPath(BodyFbx);
            var human = mi.humanDescription.human; var model = AssetDatabase.LoadAssetAtPath<GameObject>(BodyFbx);
            var smr = model.GetComponentInChildren<SkinnedMeshRenderer>();
            Log($"body: Humanoid avatar valid, {human.Length} bones mapped of {(smr ? smr.bones.Length : 0)} skin bones; mesh {(smr ? smr.sharedMesh.triangles.Length / 3 : 0)} tris, {(smr ? smr.sharedMesh.subMeshCount : 0)} material slots");
            Log("  why Humanoid: the clips and the body are the same Mixamo skeleton either way, but Humanoid gives in-place playback from the clip's own root (no hip drift), named bones for the IK and the aim (HumanBodyBones), a body-part mask for the upper-body aim layer, and the zone mesh or a later body with other proportions can take the same clips.");
            Log("  bone map: " + string.Join(", ", human.Select(h => h.humanName + "=" + h.boneName.Replace("mixamorig:", ""))));
            var fingers = human.Where(h => h.humanName.Contains("Thumb") || h.humanName.Contains("Index") || h.humanName.Contains("Middle") || h.humanName.Contains("Ring") || h.humanName.Contains("Little")).ToList();
            Log($"  fingers: {fingers.Count} mapped: " + string.Join(", ", fingers.Select(h => h.humanName + "=" + h.boneName.Replace("mixamorig:", ""))));
            var mapped = new HashSet<string>(human.Select(h => h.boneName));
            if (smr) Log("  skin bones not in the Humanoid map (still animated only if a clip is Generic; here they hold their bind pose): " + string.Join(", ", smr.bones.Where(b => b && !mapped.Contains(b.name)).Select(b => b.name.Replace("mixamorig:", ""))));
            return avatar;
        }

        static bool Loops(string n) => n.StartsWith("idle") || n.StartsWith("walk") || n.StartsWith("run") || n.StartsWith("sprint") || n == "jump loop";
        static bool Turn(string n) => n.Contains("turn");
        static bool Jump(string n) => n.StartsWith("jump");

        static Dictionary<string, AnimationClip> ImportClips(Avatar avatar)
        {
            var res = new Dictionary<string, AnimationClip>(); int copied = 0, own = 0;
            foreach (var path in Directory.GetFiles(ClipDir, "*.fbx").Select(p => p.Replace('\\', '/')).OrderBy(p => p))
            {
                string name = Path.GetFileNameWithoutExtension(path);
                for (int pass = 0; pass < 2; pass++)
                {
                    var mi = (ModelImporter)AssetImporter.GetAtPath(path);
                    mi.animationType = ModelImporterAnimationType.Human; mi.importAnimation = true; mi.materialImportMode = ModelImporterMaterialImportMode.None;
                    if (pass == 0) { mi.avatarSetup = ModelImporterAvatarSetup.CopyFromOther; mi.sourceAvatar = avatar; }
                    else mi.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                    var def = mi.defaultClipAnimations; if (def.Length == 0) { Log($"  {name}: NO animation take in the file"); break; }
                    var c = def.OrderByDescending(d => d.lastFrame - d.firstFrame).First();
                    c.name = name; c.loopTime = Loops(name); c.loopPose = false;
                    // root: the facing stays in the pose except in the turns (their turn is dropped: the code turns the body); the
                    // height stays in the pose (the jumps: from the feet, the code lifts the body); the travel is never in the pose,
                    // and with Apply Root Motion off it is dropped: every clip plays in place.
                    c.lockRootRotation = !Turn(name); c.keepOriginalOrientation = true;
                    c.lockRootHeightY = true; c.keepOriginalPositionY = !Jump(name); c.heightFromFeet = Jump(name);
                    c.lockRootPositionXZ = false; c.keepOriginalPositionXZ = true;
                    mi.clipAnimations = new[] { c };
                    mi.SaveAndReimport();
                    var clip = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().FirstOrDefault(a => !a.name.StartsWith("__preview__"));
                    if (clip && clip.isHumanMotion) { res[name] = clip; if (pass == 0) copied++; else own++; break; }
                    if (pass == 1) Log($"  {name}: NOT a Humanoid clip after import");
                }
            }
            Log($"clips: {res.Count} of 49 imported as Humanoid ({copied} on the body's avatar, {own} on their own avatar); looping: {res.Keys.Count(Loops)}; in place (root travel dropped), turns: rotation dropped (code turns), jumps: height from the feet (code lifts)");
            return res;
        }

        // ---------------- 2 measure ----------------
        sealed class Sampler : System.IDisposable
        {
            public GameObject Go; public Animator Anim; PlayableGraph graph; AnimationPlayableOutput output;
            public Sampler()
            {
                Go = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(BodyFbx)); Go.hideFlags = HideFlags.HideAndDontSave;
                Go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                Anim = Go.GetComponent<Animator>(); Anim.applyRootMotion = false; Anim.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                graph = PlayableGraph.Create("ANIM1 sample"); graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
                output = AnimationPlayableOutput.Create(graph, "out", Anim);
            }
            public void Pose(AnimationClip clip, float t)
            {
                var p = AnimationClipPlayable.Create(graph, clip); p.SetApplyFootIK(false); output.SetSourcePlayable(p);
                p.SetTime(t); p.SetTime(t); graph.Evaluate(0f); p.Destroy();
            }
            public void Dispose() { if (graph.IsValid()) graph.Destroy(); Object.DestroyImmediate(Go); }
        }

        static List<MixSettings.Clip> Measure(Dictionary<string, AnimationClip> clips)
        {
            var table = new List<MixSettings.Clip>();
            using (var s = new Sampler())
            {
                var toeL = s.Anim.GetBoneTransform(HumanBodyBones.LeftToes) ?? s.Anim.GetBoneTransform(HumanBodyBones.LeftFoot);
                var toeR = s.Anim.GetBoneTransform(HumanBodyBones.RightToes) ?? s.Anim.GetBoneTransform(HumanBodyBones.RightFoot);
                Log($"measure: humanScale {s.Anim.humanScale:0.000}; speed = how fast the stance foot goes back under the body, in place");
                foreach (var kv in clips.OrderBy(k => k.Key))
                {
                    var clip = kv.Value; const int N = 96; var L = new Vector3[N + 1]; var R = new Vector3[N + 1];
                    for (int i = 0; i <= N; i++) { s.Pose(clip, clip.length * i / N); L[i] = toeL.position; R[i] = toeR.position; }
                    float min = float.MaxValue; for (int i = 0; i <= N; i++) min = Mathf.Min(min, Mathf.Min(L[i].y, R[i].y));
                    Vector3 sum = Vector3.zero; int n = 0; float dt = clip.length / N;
                    for (int i = 0; i < N; i++)
                    {
                        bool left = L[i].y < R[i].y, left2 = L[i + 1].y < R[i + 1].y; if (left != left2) continue;
                        var a = left ? L[i] : R[i]; var b = left ? L[i + 1] : R[i + 1];
                        if (a.y > min + 0.05f || b.y > min + 0.05f) continue;
                        sum += (b - a) / dt; n++;
                    }
                    var v = n > 0 ? -sum / n : Vector3.zero;
                    // two readings: the stance foot (what the eye sees slide; the bench's signed slide agrees with it at a walk) and the
                    // clip's own root travel. The stance foot is taken where the two agree within 12%; where they do not (some runs:
                    // the flight phase leaves too few planted frames) the root's number is.
                    var rm = clip.averageSpeed * s.Anim.humanScale; rm.y = 0f;
                    var use = rm.magnitude < 0.3f ? v : Mathf.Abs(v.magnitude / rm.magnitude - 1f) <= 0.12f ? v : rm;
                    var row = new MixSettings.Clip { name = kv.Key, vx = use.x, vz = use.z, length = clip.length };
                    table.Add(row);
                    bool loco = kv.Key.StartsWith("walk") || kv.Key.StartsWith("run") || kv.Key.StartsWith("sprint");
                    if (loco) Log($"  {kv.Key,-32} {clip.length:0.00} s  speed {row.Speed:0.00} m/s  going {Mathf.Atan2(use.x, use.z) * Mathf.Rad2Deg:+0;-0;0} deg  (stance foot {v.magnitude:0.00}, root travel {rm.magnitude:0.00} m/s)");
                    else Log($"  {kv.Key,-32} {clip.length:0.00} s  {(clip.isLooping ? "loop" : "once")}");
                }
            }
            return table;
        }

        static void Gaits(MixSettings set)
        {
            Log("natural speed (playback 1) by gait and direction, m/s:");
            for (int g = 0; g < 4; g++) Log($"  {MixSettings.Gaits[g],-15} " + string.Join("  ", Enumerable.Range(0, 8).Select(d => $"{MixSettings.Dirs[d]} {set.Natural(g, d * 45f):0.00}")));
        }

        // ---------------- 3 controller ----------------
        static AvatarMask MakeMask()
        {
            var mask = new AvatarMask();
            for (int i = 0; i < (int)AvatarMaskBodyPart.LastBodyPart; i++)
            {
                var p = (AvatarMaskBodyPart)i;
                mask.SetHumanoidBodyPartActive(p, p == AvatarMaskBodyPart.Body || p == AvatarMaskBodyPart.Head || p == AvatarMaskBodyPart.LeftArm || p == AvatarMaskBodyPart.RightArm || p == AvatarMaskBodyPart.LeftFingers || p == AvatarMaskBodyPart.RightFingers);
            }
            AssetDatabase.DeleteAsset(Mask); AssetDatabase.CreateAsset(mask, Mask); return mask;
        }

        static AnimatorController MakeController(Dictionary<string, AnimationClip> clips, AvatarMask mask)
        {
            AssetDatabase.DeleteAsset(Controller);
            var ctl = AnimatorController.CreateAnimatorControllerAtPath(Controller);
            foreach (var p in new[] { "DirX", "DirY", "Gait", "Rate", "Aim" }) ctl.AddParameter(p, AnimatorControllerParameterType.Float);
            var ps = ctl.parameters; foreach (var p in ps) if (p.name == "Rate" || p.name == "DirY") p.defaultFloat = 1f; ctl.parameters = ps;
            int missing = 0;
            AnimationClip C(string n) { if (clips.TryGetValue(n, out var c)) return c; missing++; Log("  controller: clip missing: " + n); return null; }

            AnimatorState Pair(string state, string a, string b)
            {
                var st = ctl.CreateBlendTreeInController(state, out var t, 0); t.blendType = BlendTreeType.Simple1D; t.blendParameter = "Aim"; t.useAutomaticThresholds = false;
                t.AddChild(C(a), 0f); t.AddChild(C(b), 1f); return st;
            }
            void Eight(BlendTree t, string gait)
            {
                t.blendType = BlendTreeType.SimpleDirectional2D; t.blendParameter = "DirX"; t.blendParameterY = "DirY";
                for (int d = 0; d < 8; d++) t.AddChild(C(gait + " " + MixSettings.Dirs[d]), MixSettings.DirPos(d));
            }
            Pair("Idle", "idle", "idle aiming"); // the first state is the default
            var move = ctl.CreateBlendTreeInController("Move", out var gaits, 0); gaits.blendType = BlendTreeType.Simple1D; gaits.blendParameter = "Gait"; gaits.useAutomaticThresholds = false;
            for (int g = 0; g < 3; g++) { var t = gaits.CreateBlendTreeChild(g); t.name = MixSettings.Gaits[g] + " 8-way"; Eight(t, MixSettings.Gaits[g]); }
            move.speedParameter = "Rate"; move.speedParameterActive = true;
            Pair("CrouchIdle", "idle crouching", "idle crouching aiming");
            var cmove = ctl.CreateBlendTreeInController("CrouchMove", out var ct, 0); Eight(ct, "walk crouching"); cmove.speedParameter = "Rate"; cmove.speedParameterActive = true;
            var sm = ctl.layers[0].stateMachine;
            void One(string state, string clip) { var st = sm.AddState(state); st.motion = C(clip); }
            One("Turn L", "turn 90 left"); One("Turn R", "turn 90 right"); One("CrouchTurn L", "crouching turn 90 left"); One("CrouchTurn R", "crouching turn 90 right");
            One("JumpUp", "jump up"); One("Fall", "jump loop"); One("Land", "jump down");
            string[] deaths = { "death from the front", "death from the back", "death from right", "death from front headshot", "death from back headshot", "death crouching headshot front" };
            for (int i = 0; i < deaths.Length; i++) One("Death " + i, deaths[i]);

            foreach (var cs in ctl.layers[0].stateMachine.states) cs.state.iKOnFeet = true; // Humanoid Foot IK: the feet go where the clip's own feet went (takes out the retarget's drift)
            ctl.AddLayer("Aim (upper body)");
            var layers = ctl.layers; layers[1].avatarMask = mask; layers[1].defaultWeight = 0f; layers[1].blendingMode = AnimatorLayerBlendingMode.Override; ctl.layers = layers;
            var sm1 = ctl.layers[1].stateMachine;
            sm1.AddState("Aim").motion = C("idle aiming"); sm1.AddState("CrouchAim").motion = C("idle crouching aiming");
            EditorUtility.SetDirty(ctl); AssetDatabase.SaveAssets();
            Log($"controller: {Controller}: base layer {ctl.layers[0].stateMachine.states.Length} states (Idle, Move = walk/run/sprint 8-way by Gait, CrouchIdle, CrouchMove 8-way, 4 turns, JumpUp/Fall/Land, 6 deaths), layer 2 upper-body aim; {missing} clips missing; used {clips.Count - 0} clips");
            return ctl;
        }

        // ---------------- 4 prefab, rifle fit ----------------
        static GameObject MakePrefab(AnimatorController ctl)
        {
            var model = AssetDatabase.LoadAssetAtPath<GameObject>(BodyFbx); var grey = AssetDatabase.LoadAssetAtPath<Material>(Grey);
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(model); inst.name = "Mannequin_v03";
            var an = inst.GetComponent<Animator>(); an.runtimeAnimatorController = ctl; an.applyRootMotion = false; an.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            foreach (var r in inst.GetComponentsInChildren<Renderer>(true))
            {
                if (grey) r.sharedMaterials = Enumerable.Repeat(grey, r.sharedMaterials.Length).ToArray();
                if (r is SkinnedMeshRenderer sk) sk.updateWhenOffscreen = true;
            }
            var prefab = PrefabUtility.SaveAsPrefabAsset(inst, Prefab); Object.DestroyImmediate(inst);
            Log($"prefab: {Prefab} (a variant of the FBX: a new mesh on the same 41 bones drops in), grey material {(grey ? "on" : "MISSING")}");
            return prefab;
        }

        static Vector3 Palm(Animator a, bool left)
        {
            var hand = a.GetBoneTransform(left ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand);
            Transform f = null;
            foreach (var b in left ? new[] { HumanBodyBones.LeftMiddleProximal, HumanBodyBones.LeftIndexProximal, HumanBodyBones.LeftRingProximal } : new[] { HumanBodyBones.RightMiddleProximal, HumanBodyBones.RightIndexProximal, HumanBodyBones.RightRingProximal })
                if ((f = a.GetBoneTransform(b)) != null) break;
            if (!f) foreach (Transform ch in hand) if (!ch.name.ToLower().Contains("thumb")) { f = ch; break; }
            return f ? Vector3.Lerp(hand.position, f.position, 0.75f) : hand.position;
        }

        // the rifle's place, from the aiming pose: its line runs from the right palm to the left palm; up is the body's up
        static void Calibrate(MixSettings set, Dictionary<string, AnimationClip> clips)
        {
            if (!clips.TryGetValue("idle aiming", out var aim)) { Log("rifle: no 'idle aiming' clip to measure from"); return; }
            using (var s = new Sampler())
            {
                s.Pose(aim, 0f);
                var hr = s.Anim.GetBoneTransform(HumanBodyBones.RightHand); var hl = s.Anim.GetBoneTransform(HumanBodyBones.LeftHand);
                Vector3 pr = Palm(s.Anim, false), pl = Palm(s.Anim, true); var axis = (pl - pr).normalized;
                var rot = Quaternion.LookRotation(axis, Vector3.up);
                set.gripPos = hr.InverseTransformPoint(pr); set.gripRot = Quaternion.Inverse(hr.rotation) * rot;
                set.leftPos = Quaternion.Inverse(rot) * (hl.position - pr); set.leftRot = Quaternion.Inverse(rot) * hl.rotation;
                set.aimYawFix = -Mathf.Atan2(axis.x, axis.z) * Mathf.Rad2Deg; // the aiming pose stands bladed: the spine turns the rifle's line onto the aim
                var head = s.Anim.GetBoneTransform(HumanBodyBones.Head);
                Log($"rifle: from 'idle aiming': palms {Vector3.Distance(pr, pl):0.00} m apart; the line points {Mathf.Atan2(axis.x, axis.z) * Mathf.Rad2Deg:+0;-0;0} deg from the body's front, {Mathf.Asin(axis.y) * Mathf.Rad2Deg:+0;-0;0} deg up; right palm {pr.y:0.00} m high, head {head.position.y:0.00} m; right-hand bone scale {hr.lossyScale.x:0.###}");
            }
        }
    }
}
