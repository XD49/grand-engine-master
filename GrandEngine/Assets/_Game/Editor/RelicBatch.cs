using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GrandEngine.EditorTools
{
    // Batch check for the relic: makes the RelicPreview scene, builds the bench in edit mode (the same
    // RelicBuild the game uses), logs where the parts landed and renders shots, including the director's
    // camera with and without the x-ray cut.
    // Run (Unity editor closed): Unity -batchmode -projectPath GrandEngine -executeMethod GrandEngine.EditorTools.RelicBatch.Run -quit
    public static class RelicBatch
    {
        const string ScenePath = "Assets/_Game/RelicPreview.unity";

        [MenuItem("Grand Engine/Relic preview scene")]
        public static void MakeScene()
        {
            var s = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            EditorSceneManager.SaveScene(s, ScenePath);
            AssetDatabase.Refresh();
        }

        public static void Run()
        {
            AssetDatabase.Refresh();
            AssetDatabase.ImportAsset("Assets/_Game/Resources/Relic/RelicArm_S.fbx", ImportAssetOptions.ForceUpdate);
            var sh = Resources.Load<Shader>("Relic/Section");
            Debug.Log("RELIC section shader " + (sh == null ? "MISSING" : $"{sh.name} supported {sh.isSupported}"));
            MakeScene();
            var bench = new GameObject("RelicPreview").AddComponent<RelicPreview>();
            var rig = bench.Build();
            if (rig == null) { EditorApplication.Exit(2); return; }
            var S = bench.Sides;
            for (int g = 0; g < 4; g++)
                Debug.Log($"RELIC side {RelicBuild.Names[g]}: mouths {S[g].mouths.Count} first {(S[g].mouths.Count > 0 ? S[g].mouths[0].position.ToString() : "-")} last {(S[g].mouths.Count > 0 ? S[g].mouths[S[g].mouths.Count - 1].position.ToString() : "-")} lever {S[g].lever.transform.position}");
            foreach (var n in new[] { "Crank", "Piston_1", "Block", "Pipes", "Deck", "Mouth_S_1", "Mouth_S_20" })
            {
                var t = rig.Part(n);
                var r = t != null ? t.GetComponent<Renderer>() : null;
                Debug.Log($"RELIC {n}: " + (t == null ? "MISSING" : $"pos {t.position} size {(r != null ? r.bounds.size.ToString() : "-")}"));
            }
            var cam = Camera.main;
            var rigs = Object.FindObjectsByType<RelicRig>(FindObjectsSortMode.None);
            const int W = 1280, H = 720;
            var rt = new RenderTexture(W, H, 24);
            cam.targetTexture = rt;
            string dir = Path.GetFullPath("../ArtSource/_RelicReference/unity_check");
            Directory.CreateDirectory(dir);
            foreach (var f in Directory.GetFiles(dir, "*.png")) File.Delete(f);
            string[] shots = { "overview", "director_plain", "director_xray", "director_xray_2", "east_xray", "lever_close", "top" };
            for (int f = 0; f < shots.Length; f++)
            {
                bench.Xray(-1);
                switch (shots[f])
                {
                    case "overview": bench.Place(35f, 40f, 30f); break;
                    case "director_plain": bench.Director(2); break;
                    case "director_xray": bench.Director(2); bench.Xray(2); break;
                    case "director_xray_2": bench.Director(2); bench.Xray(2); break;
                    case "east_xray": bench.Director(1); bench.Xray(1); break;
                    case "lever_close": bench.Place(200f, 4f, 20f); cam.transform.position = new Vector3(0.2f, 2.0f, -18.5f); cam.transform.LookAt(new Vector3(1.5f, 0.9f, -15f)); break;
                    case "top": bench.Place(0f, 58f, 89f); break;
                }
                for (int s = 0; s < 9; s++) foreach (var r in rigs) { r.Rev = 0.6f; r.Step(1f / 60f); }
                Debug.Log($"RELIC shot {shots[f]}: angle {rig.Angle:0} piston1 y {rig.Part("Piston_1").position.y:0.000} xray S {S[2].Xray}");
                cam.Render();
                RenderTexture.active = rt;
                var tex = new Texture2D(W, H, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, W, H), 0, 0); tex.Apply();
                File.WriteAllBytes(Path.Combine(dir, $"relic_{f}_{shots[f]}.png"), tex.EncodeToPNG());
            }
            RenderTexture.active = null;
            // leave the saved scene empty: the bench builds itself at Play
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Debug.Log("RELIC DONE");
        }
    }
}
