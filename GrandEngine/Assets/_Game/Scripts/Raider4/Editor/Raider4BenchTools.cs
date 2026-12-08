using System.Text;
using UnityEditor;
using UnityEngine;

namespace GrandEngine.Raider4Bench
{
    // RAID-1 editor tools (batch mode friendly): print what the FBX import made of the model.
    public static class Raider4BenchTools
    {
        public const string ModelPath = "Assets/_Game/Art/Raider4/Raider4_s0_v04_spike.fbx";

        [MenuItem("Grand Engine/Raider4/Inspect import")]
        public static void Inspect()
        {
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
            var sb = new StringBuilder("RAIDER4 INSPECT\n");
            if (!go) { Debug.Log(sb.Append("model not found")); return; }
            Walk(go.transform, 0, sb);
            var tips = go.GetComponentsInChildren<Raider4Tip>(true);
            sb.Append("tips found: ").Append(tips.Length).Append('\n');
            foreach (var t in tips) sb.Append("  ").Append(t.name).Append(" tip ").Append(t.tip.ToString("F3")).Append('\n');
            Debug.Log(sb.ToString());
        }

        public const string ScenePath = "Assets/_Game/Scenes/Bench_Raider4.unity";

        [MenuItem("Grand Engine/Raider4/Build bench scene")]
        public static void BuildScene()
        {
            System.IO.Directory.CreateDirectory("Assets/_Game/Scenes");
            var sc = UnityEditor.SceneManagement.EditorSceneManager.NewScene(UnityEditor.SceneManagement.NewSceneSetup.DefaultGameObjects);
            var b = new GameObject("Raider4 Bench").AddComponent<Raider4Bench>();
            b.model = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath); b.cam = Camera.main;
            UnityEditor.SceneManagement.EditorSceneManager.SaveScene(sc, ScenePath);
            Debug.Log("RAIDER4 scene saved " + ScenePath);
        }

        // batch mode: open the bench, drive the raider by script, and save the walk / gallop / pieces stills (and frames for a clip)
        public static void Capture()
        {
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene(ScenePath);
            var b = Object.FindAnyObjectByType<Raider4Bench>(); b.Build();
            var prev = Physics.simulationMode; Physics.simulationMode = SimulationMode.Script;
            string dir = "../reports/playtest/", stem = dir + "2026-12-09_raid1_";
            var rt = new RenderTexture(1280, 720, 24); var tex = new Texture2D(1280, 720, TextureFormat.RGBA32, false);
            var va = new UnityEditor.Media.VideoTrackAttributes { frameRate = new UnityEditor.Media.MediaRational(30), width = 1280, height = 720, includeAlpha = false };
            var enc = new UnityEditor.Media.MediaEncoder(stem + "clip.mp4", va);
            void Shot(string path)
            {
                b.cam.targetTexture = rt; b.cam.Render(); RenderTexture.active = rt;
                tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); tex.Apply(); if (path != null) System.IO.File.WriteAllBytes(path, tex.EncodeToPNG());
                RenderTexture.active = null; b.cam.targetTexture = null;
            }
            const float dt = 1f / 30f; int f = 0; float t = 0f;
            b.target.gameObject.SetActive(true); b.Rig.Target = b.target;
            float maxWalk = 0f; Vector3 deathAt = default;
            for (; t < 12f; t += dt, f++)
            {
                var r = b.Rig;
                r.Speed = t < 3.5f ? 1.5f * Mathf.Min(1f, t / 0.6f) : t < 9f ? Mathf.Min(5f, 1.5f + (t - 3.5f) * 4f) : 0f;
                r.Turn = t >= 1.5f && t < 3f ? -40f : t >= 6f && t < 7.5f ? 30f : 0f;
                if (t >= 9f && t - dt < 9f) { r.Speed = 4f; deathAt = r.body.position; r.Die(); }
                if (!r.Dead) r.Step(dt);
                if (t < 3.5f) maxWalk = Mathf.Max(maxWalk, r.MaxStretch);
                Physics.Simulate(dt); Raider4Pieces.Tick(dt); b.Follow(dt);
                Shot(null); enc.AddFrame(tex);
                if (Mathf.Abs(t - 2.5f) < dt * 0.5f) Shot(stem + "walk.png");
                if (Mathf.Abs(t - 7f) < dt * 0.5f) Shot(stem + "gallop.png");
                if (Mathf.Abs(t - 11.5f) < dt * 0.5f) Shot(stem + "pieces.png");
            }
            float far = 0f, sum = 0f; int np = 0;
            foreach (var rb in Object.FindObjectsByType<Rigidbody>()) { var d = rb.worldCenterOfMass - deathAt; d.y = 0f; far = Mathf.Max(far, d.magnitude); sum += d.magnitude; np++; }
            Debug.Log($"RAIDER4 PIECES from the death point: mean {sum / Mathf.Max(1, np):0.00} m, farthest {far:0.00} m ({np} pieces); walk stretch {maxWalk:0.000}");
            Debug.Log($"RAIDER4 CAPTURE frames {f} steps {b.Rig.Steps} maxstretch {b.Rig.MaxStretch:0.000} pieces {Raider4Pieces.Count} pos {b.Rig.Pos}");
            enc.Dispose(); Physics.simulationMode = prev;
        }

        // RAID-5: set the four 128 px textures to point filter and make the three skin materials in Resources/Raider4
        [MenuItem("Grand Engine/Raider4/Build skin")]
        public static void BuildSkin()
        {
            const string tx = "Assets/_Game/Art/Raider4/tex/";
            Texture2D Tex(string n)
            {
                var ti = (TextureImporter)AssetImporter.GetAtPath(tx + n + ".png");
                ti.filterMode = FilterMode.Point; ti.wrapMode = TextureWrapMode.Repeat; ti.maxTextureSize = 128; ti.textureCompression = TextureImporterCompression.Uncompressed; ti.mipmapEnabled = true; ti.SaveAndReimport();
                return AssetDatabase.LoadAssetAtPath<Texture2D>(tx + n + ".png");
            }
            var frost = Tex("P_frost_albedo"); var sh = Shader.Find("GrandEngine/Raider4Skin");
            foreach (var (name, tex) in new[] { ("armour", "P_try_PH_blued_albedo"), ("body", "P_steel_lo_albedo"), ("joint", "P_scrap_albedo") })
            {
                string path = "Assets/_Game/Resources/Raider4/Skin_" + name + ".mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(path);
                if (!m) { m = new Material(sh); AssetDatabase.CreateAsset(m, path); }
                m.shader = sh; m.SetTexture("_MainTex", Tex(tex)); m.SetTexture("_Frost", frost); m.SetFloat("_Joint", name == "joint" ? 1f : 0f); EditorUtility.SetDirty(m);
            }
            AssetDatabase.SaveAssets(); Debug.Log("RAID5 skin built");
        }

        // RAID-5 stills: front, side, stab, death pieces; each the red model (left) beside the steel skin (right)
        public static void SkinStills()
        {
            BuildSkin(); UnityEditor.SceneManagement.EditorSceneManager.OpenScene(ScenePath);
            var b = Object.FindAnyObjectByType<Raider4Bench>(); var prev = Physics.simulationMode; Physics.simulationMode = SimulationMode.Script;
            var rt = new RenderTexture(1280, 720, 24); var tex = new Texture2D(1280, 720, TextureFormat.RGBA32, false); var both = new Texture2D(2560, 720, TextureFormat.RGBA32, false);
            foreach (var (name, at, look) in new[] { ("front", new Vector3(1.6f, 1.5f, 4.2f), 0.9f), /* twice: the first render warms the shaders up */ ("front", new Vector3(1.6f, 1.5f, 4.2f), 0.9f), ("side", new Vector3(4.6f, 1.4f, 0.3f), 0.8f), ("stab", new Vector3(3.6f, 1.6f, 3.2f), 0.9f), ("pieces", new Vector3(4f, 3.2f, -4.5f), 0.2f) })
            {
                for (int k = 0; k < 2; k++)
                {
                    Knobs.Set("raider4_skin", k); Random.InitState(7); b.Build(); var r = b.Rig; const float dt = 1f / 30f;
                    for (float t = 0f; t < 1f; t += dt) r.Step(dt);
                    if (name == "stab") { b.target.gameObject.SetActive(true); b.target.position = new Vector3(0.3f, 0.9f, 2.4f); r.Target = b.target; r.Stab(); for (float t = 0f; t < Knobs.Get("raider4_stab_windup_s", 0.3f) + Knobs.Get("raider4_stab_strike_s", 0.12f); t += dt) r.Step(dt); }
                    else b.target.gameObject.SetActive(false);
                    if (name == "pieces") { r.Die(); for (float t = 0f; t < 2.5f; t += dt) { Physics.Simulate(dt); Raider4Pieces.Tick(dt); } }
                    b.cam.transform.position = at; b.cam.transform.LookAt(Vector3.up * look); b.cam.fieldOfView = 50f;
                    b.cam.targetTexture = rt; b.cam.Render(); RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); tex.Apply(); RenderTexture.active = null; b.cam.targetTexture = null;
                    both.SetPixels(k * 1280, 0, 1280, 720, tex.GetPixels());
                }
                both.Apply(); System.IO.File.WriteAllBytes("../reports/playtest/2026-12-09_raid5_" + name + ".png", both.EncodeToPNG());
            }
            Knobs.Reload(); Raider4Pieces.Clear(); Physics.simulationMode = prev; Debug.Log("RAID5 stills done");
        }

        // RAID-4 stills: the armour on, half off (two of four plates: one full pistol hit), all off; the fallen plates lie where they dropped
        public static void PlateStills()
        {
            UnityEditor.SceneManagement.EditorSceneManager.OpenScene(ScenePath);
            var b = Object.FindAnyObjectByType<Raider4Bench>(); var prev = Physics.simulationMode; Physics.simulationMode = SimulationMode.Script;
            var rt = new RenderTexture(1280, 720, 24); var tex = new Texture2D(1280, 720, TextureFormat.RGBA32, false); const float dt = 1f / 30f;
            foreach (var (name, keep) in new[] { ("warm", 1f), ("full", 1f), ("two_off", 0.5f), ("all_off", 0f) })
            {
                Random.InitState(7); Raider4Pieces.Clear(); b.Build(); var r = b.Rig; b.target.gameObject.SetActive(false);
                for (float t = 0f; t < 1f; t += dt) r.Step(dt);
                int all = r.ArmourOn, fell = r.Shed(keep); for (float t = 0f; t < 2f; t += dt) { Physics.Simulate(dt); r.Step(dt); }
                b.cam.transform.position = new Vector3(3.4f, 1.9f, 3.6f); b.cam.transform.LookAt(Vector3.up * 0.8f); b.cam.fieldOfView = 50f;
                b.cam.targetTexture = rt; b.cam.Render(); RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); tex.Apply(); RenderTexture.active = null; b.cam.targetTexture = null;
                if (name != "warm") System.IO.File.WriteAllBytes("../reports/playtest/2026-12-09_raid4_plates_" + name + ".png", tex.EncodeToPNG());
                Debug.Log($"RAID4 {name}: armour parts {all}, fell {fell}, on now {r.ArmourOn}, loose pieces {Raider4Pieces.Count}");
            }
            Raider4Pieces.Clear(); Physics.simulationMode = prev; Debug.Log("RAID4 stills done");
        }

        static void Walk(Transform t, int d, StringBuilder sb)
        {
            sb.Append(new string(' ', d * 2)).Append(t.name)
              .Append(" lp ").Append(t.localPosition.ToString("F3"))
              .Append(" le ").Append(t.localEulerAngles.ToString("F1"))
              .Append(" ls ").Append(t.localScale.ToString("F3"))
              .Append(" wp ").Append(t.position.ToString("F3"))
              .Append(" right ").Append(t.right.ToString("F2")).Append(" up ").Append(t.up.ToString("F2")).Append(" fwd ").Append(t.forward.ToString("F2"));
            var mf = t.GetComponent<MeshFilter>();
            if (mf && mf.sharedMesh) sb.Append(" bounds ").Append(mf.sharedMesh.bounds.center.ToString("F3")).Append(" ext ").Append(mf.sharedMesh.bounds.extents.ToString("F3"));
            sb.Append('\n');
            foreach (Transform c in t) Walk(c, d + 1, sb);
        }
    }

    // Keeps the Blender custom property "tip" (the lower leg's ground point, in its local space) on the imported part.
    public class Raider4TipImport : AssetPostprocessor
    {
        void OnPostprocessGameObjectWithUserProperties(GameObject go, string[] names, object[] values)
        {
            var ap = assetPath.Replace('\\', '/'); if (!ap.Contains("/Art/Raider4/") && !ap.Contains("/Resources/Raider4/")) return;
            for (int i = 0; i < names.Length; i++)
            {
                if (names[i] != "tip") continue;
                Debug.Log($"RAIDER4 tip prop on {go.name}: {values[i]} ({values[i]?.GetType().Name})");
                var tip = go.AddComponent<Raider4Tip>();
                if (values[i] is Vector4 v4) tip.raw = new Vector3(v4.x, v4.y, v4.z);
                else if (values[i] is Vector3 v3) tip.raw = v3;
                else if (values[i] is string s) { var p = s.Trim('(', ')', '[', ']').Split(','); if (p.Length >= 3) tip.raw = new Vector3(float.Parse(p[0]), float.Parse(p[1]), float.Parse(p[2])); }
                tip.found = true;
            }
        }
    }
}
