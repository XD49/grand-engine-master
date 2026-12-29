using System.IO;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.LoopScene.EditorTools
{
    // SOOT-1's OFF proof for the snow's shader. This file knows nothing of soot, so the very same file runs on the commit before it and on the one with it: the same made-up
    // ground (every cover, packed share, bend and slope) under the same lights, by day and by night, near and far; one fingerprint a picture. The two lists must be the same.
    //   -executeMethod GE.Survival.LoopScene.EditorTools.SootOffProof.RunAndQuit -soOut <file>
    public static class SootOffProof
    {
        public static void RunAndQuit()
        {
            var a = System.Environment.GetCommandLineArgs(); string file = Path.GetFullPath(a[System.Array.IndexOf(a, "-soOut") + 1]); Directory.CreateDirectory(Path.GetDirectoryName(file)); int code = 1;
            try { File.WriteAllText(file, Run(Path.ChangeExtension(file, null))); code = 0; } catch (System.Exception e) { File.WriteAllText(file, "FAIL " + e); }
            EditorApplication.Exit(code);
        }
        static string Run(string stem)
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.fog = true; RenderSettings.fogMode = FogMode.ExponentialSquared;
            const int N = 200; var v = new Vector3[N * N]; var n = new Vector3[N * N]; var c = new Color[N * N]; var u0 = new Vector2[N * N]; var u1 = new Vector2[N * N]; var t = new int[(N - 1) * (N - 1) * 6];
            float H(float x, float z) => Mathf.Sin(x * 0.35f) * Mathf.Cos(z * 0.27f) * 1.6f + (x > 25f ? (x - 25f) * 1.4f : 0f);
            for (int j = 0; j < N; j++) for (int i = 0; i < N; i++)
            {
                int k = j * N + i; float x = (i - N / 2) * 0.5f, z = j * 0.5f; v[k] = new Vector3(x, H(x, z), z); n[k] = new Vector3(H(x - 0.1f, z) - H(x + 0.1f, z), 0.2f, H(x, z - 0.1f) - H(x, z + 0.1f)).normalized;
                c[k] = new Color(0.1f + 0.05f * Mathf.Sin(i), 0.09f, 0.08f, 1f); u0[k] = new Vector2(Mathf.PingPong(i * 0.04f, 1.3f), j % 40 == 0 ? 0f : 1f + Mathf.PingPong(j * 0.03f, 1f)); u1[k] = new Vector2(Mathf.Sin(i * 0.3f + j * 0.2f), 0f);
            }
            for (int j = 0, q = 0; j < N - 1; j++) for (int i = 0; i < N - 1; i++) { int k = j * N + i; t[q++] = k; t[q++] = k + N; t[q++] = k + 1; t[q++] = k + 1; t[q++] = k + N; t[q++] = k + N + 1; }
            var m = new Mesh { indexFormat = UnityEngine.Rendering.IndexFormat.UInt32, vertices = v, normals = n, colors = c, uv = u0, uv2 = u1, triangles = t }; m.RecalculateBounds();
            var sh = Shader.Find("GE/Survival/GroundVertexLit"); if (!sh) return "FAIL no shader"; var mat = new Material(sh); var go = new GameObject("ground", typeof(MeshFilter), typeof(MeshRenderer)); go.GetComponent<MeshFilter>().sharedMesh = m; go.GetComponent<MeshRenderer>().sharedMaterial = mat;
            var sun = new GameObject("sun").AddComponent<Light>(); sun.type = LightType.Directional; sun.shadows = LightShadows.Soft; sun.transform.rotation = Quaternion.Euler(38f, 30f, 0f); RenderSettings.sun = sun; var fire = new GameObject("fire").AddComponent<Light>(); fire.type = LightType.Point; fire.range = 14f; fire.color = new Color(1f, 0.6f, 0.3f); fire.intensity = 6f; fire.transform.position = new Vector3(2f, 2.5f, 12f);
            var post = GameObject.CreatePrimitive(PrimitiveType.Cube); post.transform.position = new Vector3(-3f, 2f, 10f); post.transform.localScale = new Vector3(0.6f, 5f, 0.6f);
            var cam = new GameObject("eye").AddComponent<Camera>(); cam.clearFlags = CameraClearFlags.SolidColor; cam.farClipPlane = 400f; var log = new System.Text.StringBuilder(); var warm = new RenderTexture(64, 64, 24); cam.targetTexture = warm; cam.Render(); cam.targetTexture = null; Object.DestroyImmediate(warm);
            foreach (bool day in new[] { true, false }) foreach (bool near in new[] { true, false })
            {
                sun.intensity = day ? 1.3f : 0.12f; RenderSettings.ambientLight = day ? new Color(0.5f, 0.55f, 0.62f) : new Color(0.03f, 0.04f, 0.06f); RenderSettings.fogDensity = day ? 0.008f : 0.02f; RenderSettings.fogColor = cam.backgroundColor = day ? new Color(0.75f, 0.78f, 0.82f) : new Color(0.01f, 0.012f, 0.02f);
                Shader.SetGlobalVector("_GE_Wx", day ? new Vector4(0.75f, 0.78f, 0.82f, 0.8f) : Vector4.zero); Shader.SetGlobalVector("_GE_WxPk", day ? new Vector4(0.3f, 0.7f, 0f, 0f) : Vector4.zero); Shader.SetGlobalFloat("_GE_BareDay", day ? 0.6f : 0f); Shader.SetGlobalVector("_GE_Rock", new Vector4(0.8f, 0.6f, 1f, 0.5f)); Shader.SetGlobalVector("_GE_RockCol", new Vector4(0.09f, 0.09f, 0.1f, 1f));
                cam.transform.position = near ? new Vector3(0f, 3.5f, 2f) : new Vector3(0f, 22f, -40f); cam.transform.LookAt(near ? new Vector3(1f, 0f, 14f) : new Vector3(6f, 0f, 45f)); string tag = (day ? "day" : "night") + (near ? "_near" : "_far");
                var rt = new RenderTexture(1280, 720, 24, RenderTextureFormat.ARGBHalf); cam.targetTexture = rt; cam.Render(); cam.targetTexture = null; RenderTexture.active = rt; var tx = new Texture2D(1280, 720, TextureFormat.RGBAHalf, false, true); tx.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); tx.Apply(); RenderTexture.active = null;
                var raw = tx.GetRawTextureData(); using var sha = SHA256.Create(); var px = tx.GetPixels(); var see = new Texture2D(1280, 720, TextureFormat.RGB24, false); for (int i = 0; i < px.Length; i++) px[i] = px[i].gamma; see.SetPixels(px); File.WriteAllBytes(stem + "_" + tag + ".png", see.EncodeToPNG());
                float lo = 9f, hi = 0f; foreach (var p in px) { lo = Mathf.Min(lo, p.g); hi = Mathf.Max(hi, p.g); } log.AppendLine($"{tag} {System.BitConverter.ToString(sha.ComputeHash(raw)).Replace("-", "").Substring(0, 32)} green {lo:0.000} to {hi:0.000}"); rt.Release();
            }
            return log.ToString();
        }
    }
}
