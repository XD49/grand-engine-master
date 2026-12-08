using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GrandEngine.MasterBody
{
    // CHAR-1 tools, batch-mode friendly: the kit asset + bench scene, the foot slide measure, the stills and the clip.
    public static class MasterBenchTools
    {
        public const string KitPath = MasterImport.Dir + "MasterKit.asset", ScenePath = "Assets/_Game/Scenes/Bench_Master.unity";
        const string Stem = "../reports/playtest/2026-12-09_char1_";

        public static void BuildAll()
        {
            var kit = AssetDatabase.LoadAssetAtPath<MasterKit>(KitPath);
            if (!kit) { kit = ScriptableObject.CreateInstance<MasterKit>(); AssetDatabase.CreateAsset(kit, KitPath); }
            AnimationClip C(string f, string n) => AssetDatabase.LoadAllAssetsAtPath(MasterImport.Dir + f + ".fbx").OfType<AnimationClip>().First(c => c.name == "Armature|" + n);
            kit.model = AssetDatabase.LoadAssetAtPath<GameObject>(MasterImport.Dir + "Master_body.fbx");
            kit.idle = C("Master_clips_a", "idle"); kit.walk = C("Master_clips_a", "walk"); kit.run = C("Master_clips_a", "run");
            kit.dig = C("Master_clips_a", "dig"); kit.lift = C("Master_clips_a", "lift_heavy");
            kit.fire = C("Master_clips_b", "fire"); kit.hit = C("Master_clips_b", "hit_to_body_01"); kit.fall = C("Master_clips_b", "fall"); kit.chop = C("Master_clips_b", "chop");
            EditorUtility.SetDirty(kit); AssetDatabase.SaveAssets();
            var sc = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects);
            var b = new GameObject("Master Bench").AddComponent<MasterBench>(); b.kit = kit; b.cam = Camera.main;
            EditorSceneManager.SaveScene(sc, ScenePath); Debug.Log("MASTER kit + scene saved");
        }

        // the planted foot's speed along the walk (m/s; + = it slides forward with the body, the clip plays too slow)
        public static float Slide(MasterBody body, Transform host, float v, float secs)
        {
            const float dt = 1f / 60f; body.SetMove(0f, 0f, false); body.Tick(0f);
            float gy = Mathf.Min(body.Foot(true).y, body.Foot(false).y), acc = 0f, t = 0f; int last = -1; Vector3 lp = default;
            for (float s = 0f; s < secs; s += dt)
            {
                host.position += host.forward * v * dt; body.SetMove(v, 0f, false); body.Tick(dt);
                Vector3 l = body.Foot(true), r = body.Foot(false); int low = l.y < r.y ? 0 : 1; var p = low == 0 ? l : r;
                if (s > 1f && low == last && p.y < gy + 0.05f) { acc += Vector3.Dot(p - lp, host.forward); t += dt; }
                last = p.y < gy + 0.05f ? low : -1; lp = p;
            }
            return acc / Mathf.Max(t, 1e-3f);
        }

        public static void Diag()
        {
            EditorSceneManager.OpenScene(ScenePath);
            var b = Object.FindAnyObjectByType<MasterBench>();
            var bind = AnimationUtility.GetCurveBindings(b.kit.walk);
            Debug.Log($"MASTER diag walk curves {bind.Length}: " + string.Join(", ", bind.Take(6).Select(x => x.propertyName)));
            foreach (var x in bind.Where(x => x.propertyName.Contains("Upper Leg Front-Back") || x.propertyName == "RootT.y"))
            { var c = AnimationUtility.GetEditorCurve(b.kit.walk, x); Debug.Log($"MASTER diag {x.propertyName}: {c.Evaluate(0f):0.00} {c.Evaluate(0.6f):0.00} {c.Evaluate(1.2f):0.00} keys {c.length}"); }
            b.Build(); var m = b.Body.Model.gameObject;
            for (float t = 0f; t < 1.5f; t += 0.5f) { b.kit.walk.SampleAnimation(m, t); Debug.Log($"MASTER diag sample {t}: toeL {b.Body.Foot(true)} toeR {b.Body.Foot(false)}"); }
            for (int n = 0; n < 2; n++)
            {
                b.Build(); var a = b.Body.Anim; var r = b.Host.GetComponentInChildren<SkinnedMeshRenderer>();
                Debug.Log($"MASTER diag {n}: human {a.isHuman} avatar {a.avatar && a.avatar.isValid} walkHuman {b.kit.walk.isHumanMotion} active {b.Host.gameObject.activeInHierarchy} rend {(r ? r.enabled + " " + r.bounds : "none")} hosts {Object.FindObjectsByType<MasterBody>(FindObjectsSortMode.None).Length}");
                b.Body.SetMove(1.6f, 0f, false);
                for (int i = 0; i < 4; i++) { b.Body.Tick(0.3f); Debug.Log($"MASTER diag phase {b.Body.Phase:0.00} toeL {b.Body.Foot(true)} toeR {b.Body.Foot(false)} lleg {a.GetBoneTransform(HumanBodyBones.LeftUpperLeg).localEulerAngles}"); }
            }
        }

        // CAM-1 measure, 16:9: x = the character's height as a share of the screen (what is on screen), y = his centre x,
        // z = the top of his head from the top of the screen, w = the horizon from the top. clear = how far (share of the screen
        // height) his nearest point is from the crosshair at the screen centre.
        public static Vector4 Measure(MasterBench b, out float clear)
        {
            var cam = b.cam; cam.aspect = 16f / 9f; var r = b.Host.GetComponentInChildren<SkinnedMeshRenderer>(); var m = new Mesh(); r.BakeMesh(m, true);
            float top = 1f, bot = 0f, sx = 0f; clear = 9f; var vs = m.vertices;
            foreach (var v in vs)
            {
                var p = cam.WorldToViewportPoint(r.transform.position + r.transform.rotation * v); if (p.z <= 0f) continue;
                top = Mathf.Min(top, 1f - p.y); bot = Mathf.Max(bot, 1f - p.y); sx += p.x;
                clear = Mathf.Min(clear, new Vector2((p.x - 0.5f) * 16f / 9f, p.y - 0.5f).magnitude);
            }
            var fwd = cam.transform.forward; fwd.y = 0f; float hor = 1f - cam.WorldToViewportPoint(cam.transform.position + fwd.normalized * 1e4f).y;
            Object.DestroyImmediate(m); cam.ResetAspect();
            return new Vector4(Mathf.Clamp01(bot) - Mathf.Clamp01(top), sx / vs.Length, top, hor);
        }

        // CAM-2: three aim variants (camera right, back, up, pitch down). Panels go to Logs/cam2_*.png, the numbers to the log;
        // gun seen = the share of the gun's pixels that the body does not hide.
        public static readonly (string name, float right, float back, float up, float pitch)[] AimVariants = { ("A", 0.24f, 1.25f, 1.69f, -3f), ("B", 0.43f, 1.5f, 1.69f, -3f), ("C", 0.5f, 1.7f, 1.84f, 4f) };
        public static void Cam2()
        {
            EditorSceneManager.OpenScene(ScenePath);
            var b = Object.FindAnyObjectByType<MasterBench>(); var cam = b.cam; cam.nearClipPlane = 0.05f;
            var rt = new RenderTexture(1280, 720, 24); var tex = new Texture2D(1280, 720, TextureFormat.RGBA32, false);
            Color32[] Shot() { cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); tex.Apply(); RenderTexture.active = null; cam.targetTexture = null; return tex.GetPixels32(); }
            foreach (var v in AimVariants)
            {
                Knobs.Set("master_cam_aim_right_m", v.right); Knobs.Set("master_cam_aim_back_m", v.back); Knobs.Set("master_cam_aim_up_m", v.up); Knobs.Set("master_cam_aim_pitch_deg", v.pitch);
                b.OldCam = false; b.Build(); for (float t = 0f; t < 2.5f; t += 1f / 30f) b.Step(1f / 30f, Vector2.zero, false, true, 0f);
                var body = b.Host.GetComponentInChildren<SkinnedMeshRenderer>(); var gun = b.Body.Gun.GetComponentsInChildren<Renderer>();
                int Gun(bool withBody)
                {
                    body.enabled = withBody; foreach (var r in gun) r.enabled = false; var a = Shot(); foreach (var r in gun) r.enabled = true; var c = Shot(); body.enabled = true;
                    int n = 0; for (int i = 0; i < a.Length; i++) if (Mathf.Abs(a[i].r - c[i].r) + Mathf.Abs(a[i].g - c[i].g) + Mathf.Abs(a[i].b - c[i].b) > 12) n++; return n;
                }
                float all = Gun(false), seen = Gun(true); Shot(); System.IO.File.WriteAllBytes("Logs/cam2_" + v.name + ".png", tex.EncodeToPNG());
                var m = Measure(b, out float clear);
                Debug.Log($"CAM2 {v.name}: right {v.right} back {v.back} up {v.up} pitch {v.pitch} | centre x {m.y:0.000}, head top y {m.z:0.000}, horizon y {m.w:0.00}, gun seen {seen / Mathf.Max(1f, all) * 100f:0}%, nearest to the crosshair {clear:0.00}, left hand off its hold {(b.Body.Hand(true) - (b.Body.Gun.position + b.Body.GunDir * b.Body.Fore)).magnitude * 100f:0.0} cm, hold {b.Body.Fore:0.00} m ahead of the grip");
            }
            Knobs.Reload(); Debug.Log("CAM2 done");
        }

        // CAM-1 stills: each framing old (left, fight_cam_*) beside new (right, master_cam_*), the numbers in the log, and a 10 s clip
        public static void Cam1()
        {
            const string stem = "../reports/playtest/2026-12-09_cam1_";
            EditorSceneManager.OpenScene(ScenePath);
            var b = Object.FindAnyObjectByType<MasterBench>(); var cam = b.cam; cam.nearClipPlane = 0.05f;
            var rt = new RenderTexture(1280, 720, 24); var tex = new Texture2D(1280, 720, TextureFormat.RGBA32, false); var both = new Texture2D(2560, 720, TextureFormat.RGBA32, false);
            void Shot() { cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); tex.Apply(); RenderTexture.active = null; cam.targetTexture = null; }
            void Run(float s, Vector2 mv, bool run, bool aim) { for (float t = 0f; t < s; t += 1f / 30f) b.Step(1f / 30f, mv, run, aim, 0f); }
            foreach (var (name, mv, run, aim, fire) in new[] { ("move", Vector2.up, false, false, false), ("run", Vector2.up, true, false, false), ("aim", Vector2.zero, false, true, false), ("aim_fire", Vector2.zero, false, true, true) })
            {
                for (int k = 0; k < 2; k++)
                {
                    b.OldCam = k == 0; b.Build(); Run(2.6f, mv, run, aim); if (fire) { b.Body.Fire(); Run(0.2f, mv, run, aim); }
                    Shot(); both.SetPixels(k * 1280, 0, 1280, 720, tex.GetPixels());
                    var m = Measure(b, out float clear); var to = b.Body.AimPoint - b.Host.position; to.y = 0f;
                    Debug.Log($"CAM1 {name} {(k == 0 ? "old" : "new")}: height {m.x * 100f:0}% of the screen, centre x {m.y:0.00}, head top y {m.z:0.00}, horizon y {m.w:0.00}, nearest to the crosshair {clear:0.00}, fov {cam.fieldOfView:0}, shoulders off the aim line {(aim ? Vector3.Angle(b.Body.ChestFacing, to) : 0f):0} deg, hands off their hold: right {(b.Body.Hand(false) - b.Body.Gun.position).magnitude * 100f:0} cm, left {(b.Body.Hand(true) - (b.Body.Gun.position + b.Body.GunDir * b.Body.Fore)).magnitude * 100f:0} cm");
                }
                both.Apply(); System.IO.File.WriteAllBytes(stem + name + ".png", both.EncodeToPNG());
            }
            for (int k = 0; k < 2; k++) // the stance from the front: gun down (left), gun up (right)
            {
                b.OldCam = false; b.Build(); Run(2f, Vector2.zero, false, k == 1);
                cam.transform.position = b.Host.position + new Vector3(1.2f, 1.4f, 2.2f); cam.transform.LookAt(b.Host.position + Vector3.up * 1.1f); cam.fieldOfView = 50f;
                Shot(); both.SetPixels(k * 1280, 0, 1280, 720, tex.GetPixels());
            }
            both.Apply(); System.IO.File.WriteAllBytes(stem + "stance_front.png", both.EncodeToPNG());
            var enc = new UnityEditor.Media.MediaEncoder(stem + "clip.mp4", new UnityEditor.Media.VideoTrackAttributes { frameRate = new UnityEditor.Media.MediaRational(30), width = 1280, height = 720 });
            b.OldCam = false; b.Build();
            for (float t = 0f; t < 10f; t += 1f / 30f) // stand, walk, run, walk, aim and fire twice, lower the gun
            {
                if (Mathf.Abs(t - 7.5f) < 0.017f || Mathf.Abs(t - 8.3f) < 0.017f) b.Body.Fire();
                b.Step(1f / 30f, t > 1f && t < 6.5f ? Vector2.up : Vector2.zero, t > 2.5f && t < 5f, t > 6.5f && t < 9f, t > 5f && t < 6f ? 1f : 0f);
                Shot(); enc.AddFrame(tex);
            }
            enc.Dispose(); Debug.Log("CAM1 capture done");
        }

        public static void Capture()
        {
            EditorSceneManager.OpenScene(ScenePath);
            var b = Object.FindAnyObjectByType<MasterBench>(); var cam = b.cam; cam.nearClipPlane = 0.05f;
            float wv = Knobs.Get("master_walk_v", 1.6f), rv = Knobs.Get("master_run_v", 6f);
            string SlideLine() { b.Build(); float w = Slide(b.Body, b.Host, wv, 6f); b.Build(); float r = Slide(b.Body, b.Host, rv, 4f); return $"walk {w:+0.00;-0.00} m/s, run {r:+0.00;-0.00} m/s"; }
            string after = SlideLine();
            Knobs.Set("master_walk_stride", 1f); Knobs.Set("master_walk_lean_deg", 0f); Knobs.Set("master_walk_hip_drop_m", 0f);
            string before = SlideLine(); Knobs.Reload();
            Debug.Log($"MASTER foot slide (planted foot speed): fix on {after}; fix off {before}");
            var rt = new RenderTexture(1280, 720, 24); var tex = new Texture2D(1280, 720, TextureFormat.RGBA32, false);
            void Shot(string name) { cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); tex.Apply(); RenderTexture.active = null; cam.targetTexture = null; if (name != null) System.IO.File.WriteAllBytes(Stem + name + ".png", tex.EncodeToPNG()); }
            void Run(float s, Vector2 mv, bool run, bool aim, float look = 0f) { for (float t = 0f; t < s; t += 1f / 30f) b.Step(1f / 30f, mv, run, aim, t == 0f ? look : 0f); }
            void Side(float d) { var h = b.Host; cam.transform.position = h.position + h.right * d + Vector3.up * 1.0f; cam.transform.LookAt(h.position + Vector3.up * 0.9f); cam.fieldOfView = 40f; }
            b.Build(); Run(1f, Vector2.zero, false, false); Shot("stand");
            b.Build(); Run(2.6f, Vector2.up, false, false); Shot("walk");
            b.Build(); Run(2.6f, Vector2.up, true, false); Shot("run");
            b.Build(); Run(1.5f, Vector2.up, false, true, 25f); Shot("aim_walk");
            // the walk before and after the fix, from the side, at the same moment of the step
            var both = new Texture2D(2560, 720, TextureFormat.RGBA32, false);
            for (int k = 0; k < 2; k++)
            {
                if (k == 0) { Knobs.Set("master_walk_stride", 1f); Knobs.Set("master_walk_lean_deg", 0f); Knobs.Set("master_walk_hip_drop_m", 0f); } else Knobs.Reload();
                b.Build(); Run(2f, Vector2.up, false, false); b.Body.Phase = 0.25f; b.Body.Tick(0f); Side(3.2f); Shot(null);
                both.SetPixels(k * 1280, 0, 1280, 720, tex.GetPixels());
            }
            both.Apply(); System.IO.File.WriteAllBytes(Stem + "walk_before_after.png", both.EncodeToPNG());
            // the worst skinning: the shoulders with the arms up in the fire pose, close
            b.Build(); Run(1f, Vector2.zero, false, true); b.Body.Fire(); Run(0.25f, Vector2.zero, false, true);
            var sh = b.Body.Anim.GetBoneTransform(HumanBodyBones.RightShoulder).position;
            cam.transform.position = sh + b.Host.forward * 0.9f + b.Host.right * 0.5f + Vector3.up * 0.15f; cam.transform.LookAt(sh); cam.fieldOfView = 45f; Shot("skin_shoulders");
            // the texture at 256 against 512, at the game camera
            MasterImport.TexSize = 256; AssetDatabase.ImportAsset(MasterImport.Dir + "Color.jpg", ImportAssetOptions.ForceUpdate);
            b.Build(); Run(1f, Vector2.zero, false, false); Shot("tex256");
            MasterImport.TexSize = 512; AssetDatabase.ImportAsset(MasterImport.Dir + "Color.jpg", ImportAssetOptions.ForceUpdate);
            // the clip: idle, walk, run, aim walking and fire, dig, hit, fall
            var enc = new UnityEditor.Media.MediaEncoder(Stem + "clip.mp4", new UnityEditor.Media.VideoTrackAttributes { frameRate = new UnityEditor.Media.MediaRational(30), width = 1280, height = 720 });
            b.Build();
            for (float t = 0f; t < 15f; t += 1f / 30f)
            {
                bool aim = t > 7f && t < 10f;
                if (Mathf.Abs(t - 8f) < 0.017f || Mathf.Abs(t - 9f) < 0.017f) b.Body.Fire();
                b.Body.Dig(t > 10.5f && t < 12.5f);
                if (Mathf.Abs(t - 13f) < 0.017f) b.Body.Hit();
                if (Mathf.Abs(t - 14f) < 0.017f) b.Body.Fall();
                b.Step(1f / 30f, t > 1f && t < 10f ? Vector2.up : Vector2.zero, t > 4f && t < 7f, aim, t > 2f && t < 3f ? 1.5f : 0f);
                Shot(null); enc.AddFrame(tex);
            }
            enc.Dispose(); Debug.Log("MASTER capture done");
        }
    }
}
