using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.InputSystem;
using UnityEngine.Playables;
using GE.Survival.Core;
using GE.Survival.Loop.EditorTools;
using GE.Survival.Move;

namespace GE.Survival.AnimMix.EditorTools
{
    // FINGERS65-1: the three-clip test of the 65-joint Mixamo skeleton, apart from the game: its own copies in Anim/Mix/_Fingers65 (never
    // committed: the body is made by tools/anim/fingers65/fit_fingers.py, the clips are Mixamo's), its own settings copy and its own scene.
    //   -executeMethod ...MixPlayTools.F65MakeAndQuit     copies the files in (F65_SRC), imports them, makes the test body, prints the clips side by side
    //   -executeMethod ...MixPlayTools.F65Gate            F65=old | grip | clip | hold: the same walk through the bench; numbers and stills go to F65_OUT
    public static partial class MixPlayTools
    {
        const string F65Dir = "Assets/_Survival/Anim/Mix/_Fingers65/", F65Scene = F65Dir + "Fingers65.unity";
        static readonly string[] F65Clips = { "idle aiming", "run forward", "climb wall up" };
        static string Env(string k) => System.Environment.GetEnvironmentVariable(k) ?? "";
        static readonly HumanBodyBones[][] F65Chain = { Ch("Thumb"), Ch("Index"), Ch("Middle"), Ch("Ring"), Ch("Little") };
        static HumanBodyBones[] Ch(string f) => new[] { "Left", "Right" }.SelectMany(s => new[] { "Proximal", "Intermediate", "Distal" }.Select(j => (HumanBodyBones)System.Enum.Parse(typeof(HumanBodyBones), s + f + j))).ToArray();

        // Humanoid plays a hand as a turn away from its skeleton's rest. The rest Mixamo wrote for this skeleton has the hands 14 degrees off
        // today's (the upload body held them straight), so the same motion came out turned. The clips' avatar gets today's rest, in the new bones' axes:
        // both skeletons are posed by the same clip, and what is between the two hands there is only the axes.
        static Dictionary<string, Quaternion> F65Locals(string file, string tmp)
        {
            File.Copy(file, tmp, true); AssetDatabase.ImportAsset(tmp); var mi = (ModelImporter)AssetImporter.GetAtPath(tmp); mi.animationType = ModelImporterAnimationType.Generic; mi.animationCompression = ModelImporterAnimationCompression.Off; mi.importAnimation = true; mi.SaveAndReimport();
            var go = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(tmp)); F65Sub<AnimationClip>(tmp).SampleAnimation(go, 0f); var r = go.GetComponentsInChildren<Transform>(true).GroupBy(t => t.name).ToDictionary(g => g.Key, g => g.First().localRotation); Object.DestroyImmediate(go); AssetDatabase.DeleteAsset(tmp); return r;
        }
        static void F65Rest()
        {
            var lo = F65Locals(MixImport.ClipDir + "idle aiming.fbx", F65Dir + "t_old.fbx"); var ln = F65Locals(F65Dir + "idle aiming.fbx", F65Dir + "t_new.fbx"); var was = AssetDatabase.LoadAssetAtPath<GameObject>(MixImport.ClipRigFbx).GetComponentsInChildren<Transform>(true).GroupBy(t => t.name).ToDictionary(g => g.Key, g => g.First());
            var mi = (ModelImporter)AssetImporter.GetAtPath(F65Dir + "rig65.fbx"); var hd = mi.humanDescription; var sk = hd.skeleton; var sb = new StringBuilder();
            for (int i = 0; i < sk.Length; i++)
            {
                var n = sk[i].name; if (n != "mixamorig:LeftHand" && n != "mixamorig:RightHand") continue;
                var r = was[n].localRotation * Quaternion.Inverse(lo[n]) * ln[n]; sb.Append($" {n.Replace("mixamorig:", "")} {Quaternion.Angle(r, sk[i].rotation):0.0} deg (axes {Quaternion.Angle(lo[n], ln[n]):0.0})"); sk[i].rotation = r;
            }
            hd.skeleton = sk; mi.humanDescription = hd; mi.SaveAndReimport(); F65Say("the clips' rest turned to today's:" + sb);
        }
        public static void F65MakeAndQuit() { int code = 0; try { F65Make(); } catch (System.Exception e) { Debug.LogException(e); code = 1; } EditorApplication.Exit(code); }
        static void F65Say(string s) => Debug.Log("F65 " + s);
        static ModelImporter F65Human(string path, Avatar from)
        {
            var mi = (ModelImporter)AssetImporter.GetAtPath(path); mi.animationType = ModelImporterAnimationType.Human; mi.materialImportMode = ModelImporterMaterialImportMode.None; mi.optimizeGameObjects = false; mi.importAnimation = from;
            mi.avatarSetup = from ? ModelImporterAvatarSetup.CopyFromOther : ModelImporterAvatarSetup.CreateFromThisModel; if (from) mi.sourceAvatar = from; mi.SaveAndReimport(); return (ModelImporter)AssetImporter.GetAtPath(path);
        }
        static T F65Sub<T>(string path) where T : Object => AssetDatabase.LoadAllAssetsAtPath(path).OfType<T>().FirstOrDefault(a => !a.name.StartsWith("__preview__"));
        static void F65Make()
        {
            string src = Env("F65_SRC"); Directory.CreateDirectory(F65Dir);
            foreach (var (a, b) in new[] { ("fit/Mannequin_v03_65.fbx", "body65.fbx"), ("mixamo65_r3/rigged_tpose.fbx", "rig65.fbx"), ("mixamo65_r3/idle aiming.fbx", "idle aiming.fbx"), ("mixamo65_r3/run forward.fbx", "run forward.fbx"), ("mixamo65_r3/Climbing Up Wall.fbx", "climb wall up.fbx") }) File.Copy(Path.Combine(src, a), F65Dir + b, true);
            AssetDatabase.Refresh();
            F65Human(F65Dir + "body65.fbx", null); F65Human(F65Dir + "rig65.fbx", null); if (Env("F65_PLAIN") != "1") F65Rest(); var body = F65Sub<Avatar>(F65Dir + "body65.fbx"); var rig = F65Sub<Avatar>(F65Dir + "rig65.fbx");
            if (!body || !body.isHuman || !rig || !rig.isHuman) throw new System.Exception("F65: no valid Humanoid avatar");
            foreach (var p in new[] { "body65.fbx", "rig65.fbx" }) F65Say($"{p}: {((ModelImporter)AssetImporter.GetAtPath(F65Dir + p)).humanDescription.human.Count(h => h.humanName.StartsWith("Left") && new[] { "Thumb", "Index", "Middle", "Ring", "Little" }.Any(f => h.humanName.Contains(f)))} left finger joints mapped (15 = all)");
            foreach (var n in F65Clips)
            {
                var mi = F65Human(F65Dir + n + ".fbx", rig); var old = ((ModelImporter)AssetImporter.GetAtPath(MixImport.ClipDir + n + ".fbx")).clipAnimations[0];
                var def = mi.defaultClipAnimations.OrderByDescending(d => d.lastFrame - d.firstFrame).First(); old.takeName = def.takeName; F65Say($"{n}: frames {old.firstFrame}..{old.lastFrame} today, {def.firstFrame}..{def.lastFrame} new"); old.firstFrame = def.firstFrame; old.lastFrame = def.lastFrame;
                mi.clipAnimations = new[] { old }; mi.SaveAndReimport(); var c = F65Sub<AnimationClip>(F65Dir + n + ".fbx"); if (!c || !c.isHumanMotion) throw new System.Exception("F65: not Humanoid: " + n);
            }
            var oldPre = AssetDatabase.LoadAssetAtPath<GameObject>(MixImport.Prefab); var newFbx = AssetDatabase.LoadAssetAtPath<GameObject>(F65Dir + "body65.fbx");
            // the body's own joints, side by side as they stand in the two files
            {
                var a = oldPre.GetComponentsInChildren<Transform>(true).Where(t => t.name.StartsWith("mixamorig:")).ToDictionary(t => t.name); float mp = 0f, mr = 0f, ms = 0f; string wp = "-", wr = "-";
                foreach (var t in newFbx.GetComponentsInChildren<Transform>(true)) { if (!a.TryGetValue(t.name, out var o) || t.name.Contains("Thumb") || t.name.Contains("Index")) continue; float d = Vector3.Distance(t.position, o.position) * 1000f, r = Quaternion.Angle(t.rotation, o.rotation); ms = Mathf.Max(ms, Mathf.Abs(t.lossyScale.x - o.lossyScale.x)); if (d > mp) { mp = d; wp = t.name; } if (r > mr) { mr = r; wr = t.name; } }
                F65Say($"body joints against today's in Unity: most moved {mp:0.00} mm ({wp}), most turned {mr:0.00} deg ({wr}), scale apart {ms:0.0000}");
            }
            // the controller as an override: three clips, and the tuned hand poses with middle, ring and little following the index
            var ctl = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(MixImport.Controller); var ov = new AnimatorOverrideController(ctl) { name = "Fingers65" };
            foreach (var n in F65Clips) { var o = ctl.animationClips.FirstOrDefault(c => c.name == n); if (!o) { F65Say("NOT in the controller: " + n); continue; } ov[o] = F65Sub<AnimationClip>(F65Dir + n + ".fbx"); }
            foreach (var n in new[] { "Hand_relaxed_L", "Grip_L_cup", "Hand_relaxed_R", "Grip_R_pistolgrip" })
            {
                var o = ctl.animationClips.First(c => c.name == n); var c2 = new AnimationClip { name = n + "_5" }; int added = 0;
                foreach (var b in AnimationUtility.GetCurveBindings(o)) { var cu = AnimationUtility.GetEditorCurve(o, b); AnimationUtility.SetEditorCurve(c2, b, cu); }
                foreach (var b in AnimationUtility.GetCurveBindings(o)) if (b.propertyName.Contains("Hand.Index.")) foreach (var f in new[] { "Middle", "Ring", "Little" }) { var b2 = b; b2.propertyName = b.propertyName.Replace("Index", f); AnimationUtility.SetEditorCurve(c2, b2, b.propertyName.EndsWith("Spread") ? AnimationCurve.Constant(0f, o.length, 0f) : AnimationUtility.GetEditorCurve(o, b)); added++; }
                var st = AnimationUtility.GetAnimationClipSettings(c2); st.loopTime = true; AnimationUtility.SetAnimationClipSettings(c2, st); AssetDatabase.CreateAsset(c2, F65Dir + c2.name + ".anim"); ov[o] = c2; F65Say($"{c2.name}: {added} finger curves taken from the index");
            }
            AssetDatabase.CreateAsset(ov, F65Dir + "Fingers65.overrideController");
            var skin = new Material(Shader.Find("Universal Render Pipeline/Lit")) { name = "F65 skin" }; skin.SetColor("_BaseColor", new Color(0.62f, 0.45f, 0.36f)); skin.SetFloat("_Smoothness", 0.25f); AssetDatabase.CreateAsset(skin, F65Dir + "skin.mat");
            var grey = oldPre.GetComponentInChildren<SkinnedMeshRenderer>(true).sharedMaterial;
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(newFbx); var an = inst.GetComponent<Animator>(); an.runtimeAnimatorController = ov; an.applyRootMotion = false; an.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            foreach (var r in inst.GetComponentsInChildren<SkinnedMeshRenderer>(true)) { r.sharedMaterials = Enumerable.Repeat(r.name.Contains("BareHands") ? skin : grey, r.sharedMaterials.Length).ToArray(); r.updateWhenOffscreen = true; }
            var pre = PrefabUtility.SaveAsPrefabAsset(inst, F65Dir + "body65.prefab"); Object.DestroyImmediate(inst);
            // the thumbs: Art's turns away from rest, carried over to the new thumb's own axes
            var set = Object.Instantiate(AssetDatabase.LoadAssetAtPath<MixSettings>(MixImport.SettingsPath)); set.name = "Fingers65Settings"; set.body = pre;
            Quaternion[] Carry(Quaternion[] q, bool left)
            {
                Transform F(GameObject g, int i) => g.GetComponentsInChildren<Transform>(true).First(t => t.name == $"mixamorig:{(left ? "Left" : "Right")}HandThumb{i + 1}"); if (q.Length < 3) return q; var res = new Quaternion[3]; Quaternion ow = Quaternion.identity, nw = Quaternion.identity, nr = Quaternion.identity, or = Quaternion.identity;
                for (int i = 0; i < 3; i++) { or *= F(oldPre, i).localRotation; nr *= F(newFbx, i).localRotation; ow *= q[i]; var want = ow * Quaternion.Inverse(or) * nr; res[i] = Quaternion.Inverse(nw) * want; nw = want; } return res;
            }
            set.thumbGripL = Carry(set.thumbGripL, true); set.thumbRelaxL = Carry(set.thumbRelaxL, true); set.thumbGripR = Carry(set.thumbGripR, false); set.thumbRelaxR = Carry(set.thumbRelaxR, false);
            AssetDatabase.CreateAsset(set, F65Dir + "Fingers65Settings.asset"); AssetDatabase.SaveAssets();
            F65Compare(oldPre, pre, F65Dir, "NEW clip on the new body"); F65Compare(oldPre, pre, MixImport.ClipDir, "TODAY'S clip on the new body");
        }
        static (Animator, System.Action<AnimationClip, float>, PlayableGraph) F65Player(GameObject pre)
        {
            var go = Object.Instantiate(pre); go.hideFlags = HideFlags.HideAndDontSave; go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity); var an = go.GetComponent<Animator>(); an.runtimeAnimatorController = null; an.applyRootMotion = false; an.cullingMode = AnimatorCullingMode.AlwaysAnimate;
            var g = PlayableGraph.Create("f65"); g.SetTimeUpdateMode(DirectorUpdateMode.Manual); var o = AnimationPlayableOutput.Create(g, "o", an);
            return (an, (c, t) => { var p = AnimationClipPlayable.Create(g, c); p.SetApplyFootIK(false); o.SetSourcePlayable(p); p.SetTime(t); p.SetTime(t); g.Evaluate(0f); p.Destroy(); }, g);
        }
        // the same clip, today's file on today's body against the new file on the new body, as Humanoid plays them
        static void F65Compare(GameObject a, GameObject b, string dir, string what)
        {
            F65Say("== " + what + ", against today's clip on today's body");
            var (A, pa, ga) = F65Player(a); var (B, pb, gb) = F65Player(b);
            var bones = new[] { HumanBodyBones.Hips, HumanBodyBones.Chest, HumanBodyBones.Head, HumanBodyBones.LeftUpperArm, HumanBodyBones.LeftLowerArm, HumanBodyBones.LeftHand, HumanBodyBones.RightUpperArm, HumanBodyBones.RightLowerArm, HumanBodyBones.RightHand, HumanBodyBones.LeftLowerLeg, HumanBodyBones.LeftFoot, HumanBodyBones.LeftToes, HumanBodyBones.RightLowerLeg, HumanBodyBones.RightFoot, HumanBodyBones.RightToes };
            foreach (var n in F65Clips)
            {
                var ca = F65Sub<AnimationClip>(MixImport.ClipDir + n + ".fbx"); var cb = F65Sub<AnimationClip>(dir + n + ".fbx"); var sb = new StringBuilder($"{n} ({ca.length:0.00} / {cb.length:0.00} s), mean/max mm, mean/max deg:"); const int N = 40; var d = new float[bones.Length, 4]; float pair = 0f, pairR = 0f;
                for (int i = 0; i <= N; i++)
                {
                    pa(ca, ca.length * i / N * 0.999f); pb(cb, cb.length * i / N * 0.999f);
                    for (int k = 0; k < bones.Length; k++) { var x = A.GetBoneTransform(bones[k]); var y = B.GetBoneTransform(bones[k]); float m = Vector3.Distance(x.position, y.position) * 1000f, r = Quaternion.Angle(x.rotation, y.rotation); d[k, 0] += m / (N + 1); d[k, 1] = Mathf.Max(d[k, 1], m); d[k, 2] += r / (N + 1); d[k, 3] = Mathf.Max(d[k, 3], r); }
                    Vector3 L(Animator q) { var r = q.GetBoneTransform(HumanBodyBones.RightHand); return Quaternion.Inverse(r.rotation) * (q.GetBoneTransform(HumanBodyBones.LeftHand).position - r.position); } Quaternion LR(Animator q) => Quaternion.Inverse(q.GetBoneTransform(HumanBodyBones.RightHand).rotation) * q.GetBoneTransform(HumanBodyBones.LeftHand).rotation;
                    pair = Mathf.Max(pair, Vector3.Distance(L(A), L(B)) * 1000f); pairR = Mathf.Max(pairR, Quaternion.Angle(LR(A), LR(B)));
                }
                for (int k = 0; k < bones.Length; k++) sb.Append($"\n   {bones[k],-16} {d[k, 0]:0.0}/{d[k, 1]:0.0} mm  {d[k, 2]:0.0}/{d[k, 3]:0.0} deg"); sb.Append($"\n   left hand seen from the right hand: at most {pair:0.0} mm, {pairR:0.0} deg"); F65Say(sb.ToString());
            }
            ga.Destroy(); gb.Destroy(); Object.DestroyImmediate(A.gameObject); Object.DestroyImmediate(B.gameObject);
        }

        static StringBuilder f65; static string F65Out => Env("F65_OUT") + "/";
        public static void F65Gate()
        {
            running = true; errors = 0; firstError = ""; fails.Clear(); over.Clear(); log.Clear(); started = 0; f65 = new StringBuilder(); Directory.CreateDirectory(F65Out); Directory.CreateDirectory(Out);
            Application.logMessageReceived += OnLog; bool old = Env("F65") == "old";
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); var host = new GameObject("AnimMix").AddComponent<MixPlayHost>();
            var ms = AssetDatabase.LoadAssetAtPath<MoveSettings>("Assets/_Survival/Move/Settings/MoveSettings.asset");
            host.EditorSet(AssetDatabase.LoadAssetAtPath<ValleySettings>("Assets/_Survival/Settings/ValleySettings.asset"), ms, AssetDatabase.LoadAssetAtPath<MixSettings>(old ? MixImport.SettingsPath : F65Dir + "Fingers65Settings.asset"));
            new GameObject("Move").AddComponent<MoveRig>().EditorSetHost(host, ms); EditorSceneManager.SaveScene(scene, F65Scene);
            jobs.Clear(); jobs.Push(F65Run()); EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        // any other gate with the test body: F65=old | grip, F65_TYPE (full class name) and F65_METHOD. The settings are changed in memory only.
        public static void F65Any()
        {
            var t = System.AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType(Env("F65_TYPE"))).First(x => x != null); var m = t.GetMethod(Env("F65_METHOD"), System.Type.EmptyTypes);
            if (Env("F65") != "old") { var a = AssetDatabase.LoadAssetAtPath<MixSettings>(MixImport.SettingsPath); var n = a.name; EditorUtility.CopySerialized(AssetDatabase.LoadAssetAtPath<MixSettings>(F65Dir + "Fingers65Settings.asset"), a); a.name = n; }
            F65Say($"gate {t.Name}.{m.Name} with body {AssetDatabase.GetAssetPath(AssetDatabase.LoadAssetAtPath<MixSettings>(MixImport.SettingsPath).body)}"); m.Invoke(null, null);
        }
        static Transform Bn(HumanBodyBones b) => M.Anim.GetBoneTransform(b);
        static string V(Vector3 v, float k = 100f) => $"{v.x * k:0.00},{v.y * k:0.00},{v.z * k:0.00}";
        // each finger's joints and tip, deepest inside a box of the rifle, mm (0 = none)
        static string F65InRifle(bool left)
        {
            var sb = new StringBuilder();
            foreach (var ch in F65Chain)
            {
                var b = ch.Skip(left ? 0 : 3).Take(3).Select(Bn).ToList(); if (!b[0]) { sb.Append(",-"); continue; } var pts = b.Select(t => t.position).ToList(); if (b[2].childCount > 0) pts.Add(b[2].GetChild(0).position); float w = 0f;
                for (int i = 0; i < pts.Count; i++) foreach (Transform box in M.Rifle) { var p = box.InverseTransformPoint(pts[i]); var s = box.lossyScale; w = Mathf.Max(w, Mathf.Min((0.5f - Mathf.Abs(p.x)) * s.x, Mathf.Min((0.5f - Mathf.Abs(p.y)) * s.y, (0.5f - Mathf.Abs(p.z)) * s.z))); }
                sb.Append($",{w * 1000f:0}");
            }
            return sb.ToString();
        }
        static IEnumerator F65Rows(string tag, int n)
        {
            for (int i = 0; i < n; i++)
            {
                yield return new WaitForEndOfFrameLess(); var r = M.Rifle; var hl = Bn(HumanBodyBones.LeftHand); var hr = Bn(HumanBodyBones.RightHand); var q = (Quaternion.Inverse(r.rotation) * hl.rotation); var cam = H.Camera.Cam.transform;
                f65.AppendLine($"{tag},{i},{M.State},{V(r.InverseTransformPoint(hl.position))},{q.x:0.0000},{q.y:0.0000},{q.z:0.0000},{q.w:0.0000},{Vector3.Angle(r.forward, cam.forward):0.000},{M.PalmUpDeg:0.0},{M.LeftHandError * 1000f:0.0},{V(M.transform.InverseTransformPoint(hr.position))}{F65InRifle(true)}{F65InRifle(false)}");
            }
        }
        sealed class WaitForEndOfFrameLess { } // one editor step, as 'yield return null' here
        static IEnumerator F65Pics(string tag)
        {
            var b = M.transform; bool up = M.Climbing;
            IEnumerator P(string n, System.Func<Vector3> at, Vector3 from, float d) { yield return null; spinAt = at(); spinCam = spinAt + from.normalized * d; yield return Shot("f65_" + tag + "_" + n, 6); }
            Vector3 Hand(bool l) => Vector3.Lerp(Bn(l ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand).position, Bn(l ? HumanBodyBones.LeftIndexProximal : HumanBodyBones.RightIndexProximal).position, 1f);
            if (up)
            {
                yield return P("L1", () => Hand(true), -b.forward - b.right * 0.7f + b.up * 0.5f, 0.6f); yield return P("L2", () => Hand(true), -b.forward * 0.35f - b.right + b.up * 0.1f, 0.6f); yield return P("R1", () => Hand(false), -b.forward + b.right * 0.7f + b.up * 0.5f, 0.6f); yield return P("R2", () => Hand(false), -b.forward * 0.35f + b.right + b.up * 0.1f, 0.6f);
                yield return P("body", () => b.position + Vector3.up * 1.2f, -b.forward - b.right * 0.9f + b.up * 0.3f, 3.4f); yield break;
            }
            var R = M.Rifle; Vector3 Fore() => R.TransformPoint(new Vector3(0f, 0.02f, 0.3f));
            yield return P("L1", Fore, -R.right + R.forward * 0.9f + R.up * 0.15f, 0.55f); yield return P("L2", Fore, R.right + R.up * 0.35f + R.forward * 0.5f, 0.55f); yield return P("L3", Fore, -R.up + R.forward * 0.6f - R.right * 0.2f, 0.55f); yield return P("R1", () => Hand(false), R.right + R.up * 0.1f + R.forward * 0.35f, 0.5f);
            yield return P("body", () => b.position + Vector3.up, b.forward * 0.9f - b.right * 0.5f, 3.4f);
        }
        static IEnumerator F65Run()
        {
            float tw = Time.realtimeSinceStartup; while ((H = Object.FindAnyObjectByType<MixPlayHost>()) == null || H.Tune == null) { if (Time.realtimeSinceStartup - tw > 120f) { fails.Add("host never hooked"); yield break; } yield return null; }
            M = H.Mix; yield return Seconds(1f); Time.captureFramerate = 60; GateInput.Begin(); CursorGate.Driven = true; yield return null; yield return GateInput.Click(); yield return Home(); yield return Seconds(0.8f);
            if (Env("F65") == "clip") { H.MixCopy.handPose = 0f; H.MixCopy.cupFingerUp = 0f; } // the fingers as the clip has them
            if (Env("F65") == "hold") // the hands' frames as today's two-finger hand gives them: the wrists stand where the tuned grips put them
            {
                var was = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(MixImport.Prefab)).GetComponent<Animator>(); var hl = was.GetBoneTransform(HumanBodyBones.LeftHand); var hr = was.GetBoneTransform(HumanBodyBones.RightHand);
                void Put(string n, Vector3 v) => typeof(MixBody).GetField(n, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).SetValue(M, v);
                var kl = hl.InverseTransformPoint(was.GetBoneTransform(HumanBodyBones.LeftIndexProximal).position); var kr = hr.InverseTransformPoint(was.GetBoneTransform(HumanBodyBones.RightIndexProximal).position);
                Put("knuckleL", kl); Put("fingerL", Vector3.up); Put("palmL", Vector3.forward); Put("foldL", hl.InverseTransformPoint(was.GetBoneTransform(HumanBodyBones.LeftIndexIntermediate).position)); Put("knuckleR", kr); Put("fingerR", Vector3.up); Put("palmR", Vector3.forward); Object.Destroy(was.gameObject);
            }
            f65.AppendLine($"#right hand frame: {M.RightHandNote}; scale {Bn(HumanBodyBones.RightHand).lossyScale.x:0.###}"); foreach (var nm in new[] { "knuckleR", "fingerR", "palmR", "knuckleL", "fingerL", "palmL", "foldL" }) { var fi = typeof(MixBody).GetField(nm, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance); f65.AppendLine($"#{nm},{V((Vector3)fi.GetValue(M), 1000f)}"); }
            yield return F65Rows("ready", 60); yield return F65Pics("ready");
            yield return GateInput.Tap(Key.V); yield return Seconds(1f); yield return F65Rows("aim", 60); yield return F65Pics("aim");
            GateInput.Hold(Key.W, true); yield return Seconds(1.6f); yield return F65Rows("walk_aim", 120); GateInput.Hold(Key.W, false); yield return GateInput.Tap(Key.V); yield return Seconds(0.6f);
            GateInput.Hold(Key.W, true); yield return Seconds(1.6f); f65.AppendLine("#W clips: " + string.Join(" ", M.Anim.GetCurrentAnimatorClipInfo(0).Select(c => $"{c.clip.name} {c.weight:0.0}"))); GateInput.Hold(Key.LeftShift, true); yield return Seconds(1.2f);
            f65.AppendLine("#W+shift clips: " + string.Join(" ", M.Anim.GetCurrentAnimatorClipInfo(0).Select(c => $"{c.clip.name} {c.weight:0.0}"))); yield return F65Rows("run", 120); yield return F65Pics("run"); GateInput.Hold(Key.W, false); GateInput.Hold(Key.LeftShift, false); yield return Seconds(0.8f);
            int ci = H.MixCopy.climbs.FindIndex(c => c.name == "climb wall up"); if (ci < 0) { fails.Add("no climb wall up"); yield break; } var cl = H.MixCopy.climbs[ci];
            H.ClimbStand(ci, 2); yield return null; int f = 0; float tEnd = cl.length * 1.9f; bool shot = false, shot2 = false; var at0 = H.Player.transform.position;
            while (M.Climbing && !M.ClimbDone && M.ClimbTime < tEnd && f < 2000)
            {
                f++; float Into(Vector3 p) => (Vector3.Dot(p - at0, cl.into) - cl.face) * 1000f; var sb = new StringBuilder($"climb,{f},{M.ClimbTime:0.000},{Into(Bn(HumanBodyBones.LeftHand).position):0.0},{Into(Bn(HumanBodyBones.RightHand).position):0.0}");
                foreach (var h in new[] { true, false }) { var hd = Bn(h ? HumanBodyBones.LeftHand : HumanBodyBones.RightHand); sb.Append($",{V(hd.position - at0)}"); foreach (var ch in F65Chain) { var d = Bn(ch[h ? 2 : 5]); sb.Append(d ? $",{Into(d.childCount > 0 ? d.GetChild(0).position : d.position):0.0}" : ",-"); } }
                sb.Append($",{M.ClimbInSurface * 1000f:0.0},{M.ClimbInBody * 1000f:0.0},{M.ClimbGap * 1000f:0.0},{M.ClimbHandLift * 1000f:0.0}"); f65.AppendLine(sb.ToString());
                if (!shot && M.ClimbTime > cl.length * 0.5f) { shot = true; yield return F65Pics("climb"); } if (!shot2 && M.ClimbTime > cl.length * 1.05f) { shot2 = true; yield return F65Pics("climb2"); }
                yield return null;
            }
            File.WriteAllText(F65Out + "rows.csv", f65.ToString()); foreach (var p in Directory.GetFiles(Out, "anim1_f65_*")) { File.Copy(p, F65Out + Path.GetFileName(p), true); }
        }
    }
}
