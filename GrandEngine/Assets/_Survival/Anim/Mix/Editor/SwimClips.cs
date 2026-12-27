using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.AnimMix.EditorTools
{
    // SWIM-CLIPS-1 (Coder 5): the swim clips from Mixamo, imported as Humanoid on the clip rig's avatar like every other clip, NOT wired
    // (Coder 4 wires them). Per clip: one sheet of five poses on the game's body, and its numbers (length, loop, where the head, hips,
    // hands and feet are), so the water line can be placed. -executeMethod GE.Survival.AnimMix.EditorTools.SwimClips.SheetsAndQuit
    public static class SwimClips
    {
        const string Out = "../reports/anim/swim-clips-1/";
        public static void SheetsAndQuit()
        {
            int code = 0;
            try
            {
                Directory.CreateDirectory(Out);
                var clips = MixImport.ImportClips(MixImport.ClipRig(), "swim*.fbx");
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var smp = new MixImport.Sampler(); var go = smp.Go; var an = smp.Anim; var grey = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Survival/Anim/Bodies/Mannequin/Mannequin_Grey_mat.mat");
                var smrs = go.GetComponentsInChildren<SkinnedMeshRenderer>(true); var baked = new System.Collections.Generic.List<(SkinnedMeshRenderer r, Mesh m, GameObject g)>();
                // the skinned meshes are not redrawn between two poses in a batch run (the first sheets showed one stiff pose five times): each pose is baked to a plain mesh and that is drawn
                foreach (var r in smrs) { var m = new Mesh(); var g = new GameObject("baked " + r.name); g.AddComponent<MeshFilter>().sharedMesh = m; g.AddComponent<MeshRenderer>().sharedMaterial = grey ? grey : r.sharedMaterial; baked.Add((r, m, g)); r.enabled = false; }
                void Bake() { foreach (var b in baked) { b.r.BakeMesh(b.m, true); b.m.RecalculateBounds(); b.g.transform.SetPositionAndRotation(b.r.transform.position, b.r.transform.rotation); } }
                var lightGo = new GameObject("sun"); var sun = lightGo.AddComponent<Light>(); sun.type = LightType.Directional; sun.intensity = 1.3f; lightGo.transform.rotation = Quaternion.Euler(40f, 150f, 0f);
                var floor = GameObject.CreatePrimitive(PrimitiveType.Plane); floor.transform.localScale = Vector3.one * 4f;
                var camGo = new GameObject("cam"); var cam = camGo.AddComponent<Camera>(); cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(0.62f, 0.66f, 0.70f); cam.fieldOfView = 32f; cam.nearClipPlane = 0.1f; cam.farClipPlane = 60f;
                RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.55f, 0.57f, 0.6f);
                const int W = 400, H = 440, N = 5;
                var sb = new StringBuilder(); var inv = System.Globalization.CultureInfo.InvariantCulture;
                sb.AppendLine("SWIM-CLIPS-1: the clips on the game's body (Mannequin_v03_zoned.fbx, the prefab's body), Humanoid on the clip rig's avatar. Metres from the body's own root (y up from its feet's ground, z forward).");
                sb.AppendLine($"{clips.Count} clips imported of {Directory.GetFiles(MixImport.ClipDir, "swim*.fbx").Length} files");
                Transform B(HumanBodyBones b) => an.GetBoneTransform(b);
                foreach (var kv in clips.OrderBy(k => k.Key))
                {
                    var c = kv.Value; var sheet = new Texture2D(W * N, H, TextureFormat.RGB24, false);
                    float hipLo = 9f, hipHi = -9f, headLo = 9f, headHi = -9f, footLo = 9f, handHi = -9f, zLo = 9f, zHi = -9f, xLo = 9f, xHi = -9f; Vector3 h0 = Vector3.zero, h1 = Vector3.zero;
                    int steps = Mathf.Max(2, Mathf.RoundToInt(c.length * 30f));
                    for (int i = 0; i <= steps; i++)
                    {
                        smp.Pose(c, c.length * i / steps);
                        Vector3 L(HumanBodyBones b) => an.transform.InverseTransformPoint(B(b).position);
                        var hips = L(HumanBodyBones.Hips); var head = L(HumanBodyBones.Head); if (i == 0) h0 = hips; h1 = hips;
                        hipLo = Mathf.Min(hipLo, hips.y); hipHi = Mathf.Max(hipHi, hips.y); headLo = Mathf.Min(headLo, head.y); headHi = Mathf.Max(headHi, head.y);
                        footLo = Mathf.Min(footLo, Mathf.Min(L(HumanBodyBones.LeftFoot).y, L(HumanBodyBones.RightFoot).y)); handHi = Mathf.Max(handHi, Mathf.Max(L(HumanBodyBones.LeftHand).y, L(HumanBodyBones.RightHand).y));
                        zLo = Mathf.Min(zLo, hips.z); zHi = Mathf.Max(zHi, hips.z); xLo = Mathf.Min(xLo, hips.x); xHi = Mathf.Max(xHi, hips.x);
                    }
                    for (int k = 0; k < N; k++)
                    {
                        float t = c.length * k / (N - 1) * (c.isLooping ? (N - 1f) / N : 1f); smp.Pose(c, t); Bake();
                        var at = B(HumanBodyBones.Hips).position; at = Vector3.Lerp(at, B(HumanBodyBones.Head).position, 0.3f);
                        camGo.transform.position = at + an.transform.right * 3.4f + an.transform.forward * 1.9f + Vector3.up * 0.7f; camGo.transform.LookAt(at);
                        var rt = RenderTexture.GetTemporary(W, H, 24); cam.targetTexture = rt; cam.Render(); cam.targetTexture = null;
                        var prev = RenderTexture.active; RenderTexture.active = rt; sheet.ReadPixels(new Rect(0, 0, W, H), k * W, 0); RenderTexture.active = prev; RenderTexture.ReleaseTemporary(rt);
                    }
                    sheet.Apply(); string file = kv.Key.Replace(' ', '_') + ".png"; File.WriteAllBytes(Out + file, sheet.EncodeToPNG()); Object.DestroyImmediate(sheet);
                    // the loop's seam: how far each of these bones is 1 ms before the clip's end from where it is at its start (at the end itself a looping clip is read as its start), beside the most any of them moves in one frame of 1/30 s inside the clip
                    string seam = "";
                    if (c.isLooping)
                    {
                        var bs = new[] { HumanBodyBones.Hips, HumanBodyBones.Head, HumanBodyBones.LeftHand, HumanBodyBones.RightHand, HumanBodyBones.LeftFoot, HumanBodyBones.RightFoot };
                        smp.Pose(c, 0f); var a0 = bs.Select(b => an.transform.InverseTransformPoint(B(b).position)).ToArray(); smp.Pose(c, c.length - 0.001f); float worst = 0f; string who = "";
                        for (int i = 0; i < bs.Length; i++) { float d = (an.transform.InverseTransformPoint(B(bs[i]).position) - a0[i]).magnitude; if (d > worst) { worst = d; who = bs[i].ToString(); } }
                        float step = 0f; int fr = Mathf.FloorToInt((c.length - 0.002f) * 30f); Vector3[] prevP = null;
                        for (int f = 0; f <= fr; f++) { smp.Pose(c, f / 30f); var q = bs.Select(b => an.transform.InverseTransformPoint(B(b).position)).ToArray(); if (prevP != null) for (int i = 0; i < q.Length; i++) step = Mathf.Max(step, (q[i] - prevP[i]).magnitude); prevP = q; }
                        seam = $"; loop seam (1 ms before the end to the start), worst of hips, head, hands, feet: {(worst * 100f).ToString("0.0", inv)} cm ({who}); the most any of them moves in one frame inside the clip: {(step * 100f).ToString("0.0", inv)} cm";
                    }
                    string F(float v) => v.ToString("0.00", inv);
                    sb.AppendLine($"{kv.Key}: {F(c.length)} s, loop {(c.isLooping ? "yes" : "no")}, Humanoid {(c.isHumanMotion ? "yes" : "NO")}; hips height {F(hipLo)} to {F(hipHi)}; head {F(headLo)} to {F(headHi)}; lowest foot {F(footLo)}; highest hand {F(handHi)}; hips forward {F(zLo)} to {F(zHi)} (start {F(h0.z)}, end {F(h1.z)}), sideways {F(xLo)} to {F(xHi)}; root travel dropped at import: {F((c.averageSpeed * an.humanScale).magnitude)} m/s{seam}; still {file}");
                }
                smp.Dispose(); File.WriteAllText(Out + "swim_clips_numbers.txt", sb.ToString()); Debug.Log("SWIM1 " + sb);
            }
            catch (System.Exception e) { Debug.LogException(e); code = 1; }
            EditorApplication.Exit(code);
        }
    }
}
