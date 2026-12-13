using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace GE.Survival.Anim.EditorTools
{
    // COLD-1 (2): the game's run beside three Tripo runs, all on body A, played in place at the mover's run speed (3 m/s).
    //   -batchmode -executeMethod GE.Survival.Anim.EditorTools.RunCompare.Run   (env PROBE_OUT = output folder)
    // 1. imports Reference/TripoRun/Tripo{A,B,C}_stride.fbx (one stride each, cut and drift-free from Blender) as Humanoid, in place
    // 2. 'current' = the reference controller at the gait parameter and cadence BodyRig picks for 3 m/s (no stride-warp IK: that
    //    needs the valley); Tripo clips play at 3 m/s / their own forward speed
    // 3. renders each body from behind and from the side for 2 s, frames into PROBE_OUT/frames/, a 4 x 2 tile per frame
    public static class RunCompare
    {
        const string Dir = "Assets/_Survival/Anim/Reference/TripoRun/";
        const string SettingsPath = "Assets/_Survival/Anim/Settings/AnimSettings.asset";
        const float RunSpeed = 3f, Fps = 30f, Seconds = 2f; const int Tile = 400;
        // forward speed of each cut stride, m/s, measured in Blender (cut_stride.py) from the Hips' travel over the stride
        static readonly (string key, float native)[] Tripo = { ("A", 2.12f), ("B", 1.78f), ("C", 1.31f) };

        [MenuItem("GE/Anim/Run compare (COLD-1)")]
        public static void Run()
        {
            string outDir = System.Environment.GetEnvironmentVariable("PROBE_OUT"); if (string.IsNullOrEmpty(outDir)) outDir = "Temp/RunCompare/";
            Directory.CreateDirectory(outDir + "frames/"); var log = new StringBuilder(); var importMsgs = new List<string>();
            void Log(string s) { Debug.Log("RUNCMP " + s); log.AppendLine(s); }
            Application.LogCallback grab = (m, st, t) => { if (t != LogType.Log && m.Contains("TripoRun")) importMsgs.Add(m); };
            try
            {
                var clips = new List<(string label, AnimationClip clip, float rate, float param)>();
                var set = AssetDatabase.LoadAssetAtPath<AnimSettings>(SettingsPath);
                var st = set.stride; float param = LocoMath.ParamFor(RunSpeed, st); var g = LocoMath.Split(RunSpeed, param, st);
                Log($"current: gait {param:0.00}, cadence x{g.Rate:0.00}, stride warp x{g.Warp:0.00} (warp not shown here: it is the IK in the valley)");
                clips.Add(("current", null, g.Rate, param));
                Application.logMessageReceived += grab;
                foreach (var (key, native) in Tripo)
                {
                    string path = Dir + "Tripo" + key + "_stride.fbx"; var mi = (ModelImporter)AssetImporter.GetAtPath(path);
                    if (mi == null) { Log($"Tripo {key}: no file at {path}"); continue; }
                    mi.animationType = ModelImporterAnimationType.Human; mi.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel; mi.bakeAxisConversion = true;
                    mi.importAnimation = true; mi.SaveAndReimport(); mi = (ModelImporter)AssetImporter.GetAtPath(path);
                    var takes = mi.importedTakeInfos; var cas = mi.defaultClipAnimations;
                    foreach (var c in cas)
                    {
                        c.loopTime = true; c.loopPose = false; c.lockRootRotation = true; c.lockRootHeightY = true; c.lockRootPositionXZ = true;
                        c.keepOriginalOrientation = false; c.keepOriginalPositionXZ = false; c.heightFromFeet = true;
                    }
                    mi.clipAnimations = cas; mi.SaveAndReimport();
                    var avatar = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Avatar>().FirstOrDefault();
                    var clip = AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>().FirstOrDefault(c => !c.name.StartsWith("__preview"));
                    int mapped = mi.humanDescription.human?.Length ?? 0;
                    Log($"Tripo {key}: avatar {(avatar ? (avatar.isValid ? "valid" : "INVALID") : "NONE")}, human {(avatar && avatar.isHuman)}, {mapped} bones mapped, clip {(clip ? clip.name + $" {clip.length:0.00} s, humanMotion {clip.humanMotion}" : "NONE")}, takes {takes.Length}, rate x{RunSpeed / native:0.00} ({native:0.00} m/s native)");
                    if (clip && clip.humanMotion) clips.Add(("Tripo " + key, clip, RunSpeed / native, 0f));
                }
                Application.logMessageReceived -= grab;
                foreach (var m in importMsgs.Distinct().Take(12)) Log("import says: " + m.Split('\n')[0]);

                // the body
                var body = set.bodies.FirstOrDefault(b => b.name == "A");
                if (body == null || !body.prefab) { Log("NO BODY A"); return; }
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var sun = new GameObject("Sun").AddComponent<Light>(); sun.type = LightType.Directional; sun.intensity = 1.6f; sun.transform.rotation = Quaternion.Euler(40f, 150f, 0f);
                RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.55f, 0.57f, 0.6f);
                var ground = GameObject.CreatePrimitive(PrimitiveType.Plane); ground.transform.localScale = new Vector3(200f, 1f, 20f); ground.transform.position = new Vector3(300f, 0f, 0f);
                var gm = new Material(Shader.Find("Universal Render Pipeline/Lit")); gm.color = new Color(0.62f, 0.63f, 0.65f); ground.GetComponent<Renderer>().sharedMaterial = gm;
                var cam = new GameObject("Cam").AddComponent<Camera>(); cam.fieldOfView = 35f; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.78f, 0.8f, 0.83f);
                var rt = new RenderTexture(Tile, Tile, 24); cam.targetTexture = rt; var tex = new Texture2D(Tile, Tile, TextureFormat.RGB24, false);

                var graphs = new List<PlayableGraph>(); var roots = new List<Transform>();
                for (int i = 0; i < clips.Count; i++)
                {
                    var go = (GameObject)PrefabUtility.InstantiatePrefab(body.prefab); go.transform.position = new Vector3(i * 200f, 0f, 0f); go.transform.rotation = Quaternion.identity;
                    foreach (var mb in go.GetComponentsInChildren<MonoBehaviour>()) mb.enabled = false;
                    var an = go.GetComponentInChildren<Animator>(); an.applyRootMotion = false; an.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                    var gr = PlayableGraph.Create("run" + i); gr.SetTimeUpdateMode(DirectorUpdateMode.Manual); var o = AnimationPlayableOutput.Create(gr, "o", an);
                    if (clips[i].clip == null)
                    {
                        var cp = AnimatorControllerPlayable.Create(gr, set.controller); cp.SetFloat(BodyRig.GaitId, clips[i].param); cp.SetSpeed(clips[i].rate); o.SetSourcePlayable(cp);
                    }
                    else { var cp = AnimationClipPlayable.Create(gr, clips[i].clip); cp.SetApplyFootIK(true); cp.SetSpeed(clips[i].rate); o.SetSourcePlayable(cp); }
                    gr.Play(); graphs.Add(gr); roots.Add(go.transform);
                }
                // settle the controller's blend (gait damping) before filming
                for (int k = 0; k < 60; k++) foreach (var gr in graphs) gr.Evaluate(1f / Fps);
                int frames = Mathf.RoundToInt(Seconds * Fps); var sheet = new Texture2D(Tile * clips.Count, Tile * 2, TextureFormat.RGB24, false);
                var hipsLow = new float[clips.Count]; var hipsHigh = new float[clips.Count]; for (int i = 0; i < clips.Count; i++) { hipsLow[i] = 99f; hipsHigh[i] = -99f; }
                for (int f = 0; f < frames; f++)
                {
                    foreach (var gr in graphs) gr.Evaluate(1f / Fps);
                    for (int i = 0; i < clips.Count; i++)
                    {
                        var an = roots[i].GetComponentInChildren<Animator>(); var hips = an.GetBoneTransform(HumanBodyBones.Hips);
                        if (hips) { hipsLow[i] = Mathf.Min(hipsLow[i], hips.position.y); hipsHigh[i] = Mathf.Max(hipsHigh[i], hips.position.y); }
                        for (int v = 0; v < 2; v++)
                        {
                            Vector3 c = roots[i].position + Vector3.up * 1.0f;
                            cam.transform.position = v == 0 ? c + new Vector3(0f, 0.5f, -4.2f) : c + new Vector3(4.2f, 0.5f, 0f);
                            cam.transform.LookAt(c); cam.Render(); RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, Tile, Tile), 0, 0); tex.Apply();
                            sheet.SetPixels(i * Tile, (1 - v) * Tile, Tile, Tile, tex.GetPixels());
                        }
                    }
                    sheet.Apply(); File.WriteAllBytes($"{outDir}frames/f{f:00000}.jpg", sheet.EncodeToJPG(90));
                }
                RenderTexture.active = null;
                for (int i = 0; i < clips.Count; i++) Log($"{clips[i].label}: hips bob on body A {(hipsHigh[i] - hipsLow[i]) * 100f:0.0} cm at x{clips[i].rate:0.00}");
                Log($"order left to right: {string.Join(", ", clips.Select(c => c.label))}; top row from behind, bottom row from the right side");
                foreach (var gr in graphs) gr.Destroy();
            }
            catch (System.Exception e) { Log("ERROR " + e); }
            finally
            {
                File.WriteAllText(outDir + "runcompare.txt", log.ToString()); Debug.Log("RUNCMP end");
                if (Application.isBatchMode) EditorApplication.Exit(0);
            }
        }
    }
}
