using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GrandEngine.EditorTools
{
    // Batch check for the relic import: makes the RelicPreview scene, builds the bench in edit mode,
    // logs where the parts landed and renders a few frames of the rig moving.
    // Run: Unity -batchmode -projectPath GrandEngine -executeMethod GrandEngine.EditorTools.RelicBatch.Run -quit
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
            var imp = AssetImporter.GetAtPath("Assets/_Game/Resources/Relic/RelicArm_S.fbx") as ModelImporter;
            Debug.Log("RELIC importer " + (imp != null ? $"scale {imp.globalScale} units {imp.useFileUnits} convertUnits {imp.useFileScale}" : "MISSING"));
            MakeScene();
            var bench = new GameObject("RelicPreview").AddComponent<RelicPreview>();
            var rig = bench.Build();
            if (rig == null) { EditorApplication.Exit(2); return; }
            foreach (var n in new[] { "Crank", "Pin_1", "Piston_1", "Piston_2", "Rod_1", "Flame_1", "Flywheel", "Block", "Pipes", "Deck" })
            {
                Transform t = null;
                foreach (var c in rig.GetComponentsInChildren<Transform>(true)) if (c.name == n) t = c;
                var r = t != null ? t.GetComponent<Renderer>() : null;
                Debug.Log($"RELIC {n}: " + (t == null ? "MISSING" : $"pos {t.position} size {(r != null ? r.bounds.size.ToString() : "-")}"));
            }
            var cam = Camera.main;
            var rigs = Object.FindObjectsByType<RelicRig>(FindObjectsSortMode.None);
            var rt = new RenderTexture(960, 600, 24);
            cam.targetTexture = rt;
            string dir = Path.GetFullPath("../ArtSource/_RelicReference/unity_check");
            Directory.CreateDirectory(dir);
            rig.Rev = 0.6f;
            for (int f = 0; f < 4; f++)
            {
                if (f == 0) bench.Place(35f, 40f, 30f);
                if (f == 1) bench.Place(160f, 34f, 24f);
                if (f == 2) bench.Place(0f, 58f, 89f);
                if (f == 3) bench.Place(-20f, 20f, 12f);
                for (int s = 0; s < 9; s++) foreach (var r in rigs) { r.Rev = 0.6f; r.Step(1f / 60f); }
                var p1 = Find(rig, "Piston_1").position.y; var p2 = Find(rig, "Piston_2").position.y;
                Debug.Log($"RELIC frame {f}: angle {rig.Angle:0} piston1 y {p1:0.000} piston2 y {p2:0.000} flame1 {Find(rig, "Flame_1").localScale.y:0.00}");
                cam.Render();
                RenderTexture.active = rt;
                var tex = new Texture2D(960, 600, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, 960, 600), 0, 0); tex.Apply();
                File.WriteAllBytes(Path.Combine(dir, $"relic_unity_{f}.png"), tex.EncodeToPNG());
            }
            RenderTexture.active = null;
            // leave the saved scene empty: the bench builds itself at Play
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Debug.Log("RELIC DONE");
        }

        static Transform Find(RelicRig rig, string n)
        {
            foreach (var c in rig.GetComponentsInChildren<Transform>(true)) if (c.name == n) return c;
            return null;
        }
    }
}
