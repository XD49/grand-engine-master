using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Core.EditorTools
{
    // S0-CORE tools. Batch (call Unity.exe directly, no -quit; the check exits by itself):
    //   -executeMethod GE.Survival.Core.EditorTools.ValleySceneTools.MakeAssets   settings, materials, scene
    //   -executeMethod GE.Survival.Core.EditorTools.ValleySceneTools.Check        walks, stills, a ground edit, Play twice
    // Every line logged starts SURV.
    public static class ValleySceneTools
    {
        public const string Root = "Assets/_Survival";
        public const string ScenePath = Root + "/Scenes/Survival_Valley.unity";
        public const string SettingsPath = Root + "/Settings/ValleySettings.asset";
        const string GroundMatPath = Root + "/Settings/SurvivalGround.mat", BodyMatPath = Root + "/Settings/SurvivalBody.mat";
        const string Stills = "../reports/playtest/2026-12-10_s0core_";

        [MenuItem("Survival/Make S0-CORE assets and scene")]
        public static void MakeAssets()
        {
            var gm = AssetDatabase.LoadAssetAtPath<Material>(GroundMatPath);
            if (!gm) { gm = new Material(Shader.Find("GE/Survival/GroundVertexLit")); AssetDatabase.CreateAsset(gm, GroundMatPath); }
            var bm = AssetDatabase.LoadAssetAtPath<Material>(BodyMatPath);
            if (!bm) { bm = new Material(Shader.Find("Universal Render Pipeline/Lit")); bm.SetColor("_BaseColor", new Color(0.55f, 0.55f, 0.56f)); bm.SetFloat("_Smoothness", 0.1f); AssetDatabase.CreateAsset(bm, BodyMatPath); }
            var s = AssetDatabase.LoadAssetAtPath<ValleySettings>(SettingsPath);
            if (!s) { s = ScriptableObject.CreateInstance<ValleySettings>(); AssetDatabase.CreateAsset(s, SettingsPath); }
            s.groundMaterial = gm; s.bodyMaterial = bm; EditorUtility.SetDirty(s);
            AssetDatabase.SaveAssets();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("SurvivalValley").AddComponent<SurvivalValley>();
            root.EditorSetSettings(s); EditorUtility.SetDirty(root); EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            if (!AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) || !root.Settings) Debug.LogError("SURV scene saved without its settings");
            Debug.Log("SURV assets and scene written: " + ScenePath);
        }

        // ---------------- the batch Play check ----------------
        static bool running; static int phase, frames, errors, plays; static string firstError = "";
        static double t0; static float walkT, walkS, gapMax, speedSum; static int air, lifted, speedN; static Vector3 w0; static System.Func<Vector3, float> steer;
        static string firstHash; static readonly List<string> results = new List<string>();

        public static void Check()
        {
            running = true; phase = 0; frames = 0; errors = 0; plays = 0; firstHash = null; results.Clear();
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(ScenePath);
            EditorApplication.update += Step; t0 = EditorApplication.timeSinceStartup;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void OnLog(string msg, string stack, LogType type)
        {
            if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert) return;
            errors++; if (firstError == "") firstError = msg + " | " + (stack ?? "").Split('\n')[0];
        }
        static void Done(int code)
        {
            running = false; EditorApplication.update -= Step; Application.logMessageReceived -= OnLog;
            foreach (var r in results) Debug.Log("SURV result " + r);
            Debug.Log($"SURV errors logged: {errors}" + (errors > 0 ? " (first: " + firstError + ")" : ""));
            Debug.Log(code == 0 ? "SURV CHECK PASSED" : "SURV CHECK FAILED");
            EditorApplication.Exit(code);
        }
        static void Fail(string why) { Debug.Log("SURV FAILED: " + why); Done(1); }

        static SurvivalValley V => Object.FindAnyObjectByType<SurvivalValley>();
        static Vector3 P => V.Player.transform.position;
        static float YawTo(Vector3 a, Vector3 b) => Mathf.Atan2(b.x - a.x, b.z - a.z) * Mathf.Rad2Deg;
        static Vector3 W(Vector2 xz) => new Vector3(xz.x, V.Ground.SurfaceHeight(xz.x, xz.y), xz.y);

        static void Walk(Vector3 from, float yaw, float secs, bool sprint, int next, System.Func<Vector3, float> steerBy = null)
        {
            var v = V; v.Input.enabled = false; v.Player.Place(from, yaw); v.Camera.ResetView(yaw);
            v.Player.Move = Vector2.up; v.Player.Sprint = sprint; v.Player.Yaw = yaw;
            w0 = P; walkT = 0f; walkS = secs; gapMax = 0f; air = 0; lifted = 0; speedSum = 0f; speedN = 0; steer = steerBy; phase = next; frames = 0;
        }
        static bool Walking(string what)
        {
            var v = V; walkT += Time.deltaTime;
            if (steer != null) { float y = steer(P); v.Player.Yaw = y; v.Camera.Yaw = y; }
            if (frames > 5)
            {
                gapMax = Mathf.Max(gapMax, Mathf.Abs(P.y - v.Ground.SurfaceHeight(P.x, P.z))); if (!v.Player.Grounded) air++; if (P.y - v.Ground.SurfaceHeight(P.x, P.z) > 0.15f) lifted++;
                speedSum += v.Player.Speed; speedN++;
            }
            if (walkT < walkS) return true;
            v.Player.Move = Vector2.zero; v.Player.Sprint = false;
            var d = P - w0; d.y = 0f;
            Log($"walk {what}: {d.magnitude:0.0} m flat in {walkT:0.0} s (mean {speedSum / Mathf.Max(1, speedN):0.00} m/s), rose {P.y - w0.y:0.00} m to {P.y:0.0}, feet gap max {gapMax:0.00} m, frames not isGrounded {air}, frames with the feet over 0.15 m up {lifted}, snow at end {v.Player.SnowHere:0.00} m");
            return false;
        }
        static void Log(string s) { results.Add(s); Debug.Log("SURV " + s); }

        static void Shot(string name, Vector3? at = null, Vector3? lookAt = null)
        {
            var v = V; var cam = v.Camera.Cam;
            if (at.HasValue) { v.Camera.enabled = false; cam.transform.position = at.Value; cam.transform.LookAt(lookAt.Value); }
            const int Wd = 1280, Ht = 720;
            var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            System.IO.File.WriteAllBytes(Stills + name + ".png", tex.EncodeToPNG()); Object.DestroyImmediate(tex);
            v.Camera.enabled = true;
            Debug.Log($"SURV still {name}: player {P:0.0}, cam {cam.transform.position:0.0}");
        }

        static string Hash(SurvivalValley v)
        {
            var g = v.Ground; unchecked
            {
                int h = 17; for (int j = 0; j < g.Nz; j += 7) for (int i = 0; i < g.Nx; i += 7) h = h * 31 + Mathf.RoundToInt(g.SurfaceAt(i, j) * 1000f) + (int)g.KindAt(i, j);
                return $"{h:X8} start {v.StartPoint:0.000}";
            }
        }

        static void Census(SurvivalValley v)
        {
            var g = v.Ground; var gen = v.Gen; int[] kinds = new int[5]; float snowSoil = 0f, snowRock = 0f, snowMax = 0f; int nSoil = 0, nRock = 0, deep = 0, n = g.Nx * g.Nz;
            for (int j = 0; j < g.Nz; j++) for (int i = 0; i < g.Nx; i++)
            {
                var k = g.KindAt(i, j); kinds[(int)k]++; float s = g.SnowAt(i, j); snowMax = Mathf.Max(snowMax, s); if (s > v.Settings.walker.kneeDepth) deep++;
                if (k == GroundKind.Rock) { snowRock += s; nRock++; } else if (k == GroundKind.FrozenSoil) { snowSoil += s; nSoil++; }
            }
            Log($"census seed {gen.Seed}: gentle side {(gen.GentleSide < 0 ? "west" : "east")}, steep levels [{string.Join(", ", gen.SteepLevels.Select(x => x.ToString("0.0")))}], gully z {gen.GullyZ:0}, outcrops {gen.Outcrops.Length}; " +
                $"ground {100f * kinds[0] / n:0}% frozen soil, {100f * kinds[2] / n:0}% rubble, {100f * kinds[1] / n:0}% rock; snow mean {snowSoil / Mathf.Max(1, nSoil):0.00} m on soil, {snowRock / Mathf.Max(1, nRock):0.00} m on rock, max {snowMax:0.00} m, deeper than the knee on {100f * deep / n:0.0}% of points; " +
                $"generate {v.GenerateMs:0} ms, mesh {v.MeshMs:0} ms ({v.Chunks.ChunksX}x{v.Chunks.ChunksZ} chunks)");
        }

        static Vector2 deepAt; static float editY0;
        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 900) { Fail("timeout in phase " + phase); return; }
            if (!EditorApplication.isPlaying)
            {
                if (phase == 99) { phase = 100; frames = 0; EditorApplication.isPlaying = true; } // the second Play
                return;
            }
            frames++;
            try
            {
                var v = V;
                if (phase == 0 && frames > 30)
                {
                    if (!v || !v.Ready) { Fail("valley not ready"); return; }
                    plays++; firstHash = Hash(v); Census(v);
                    var roots = UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects().Select(r => r.name).ToList();
                    var all = Object.FindObjectsByType<Transform>(FindObjectsSortMode.None).Where(t => t.parent == null).Select(t => t.name).Distinct().ToList();
                    Log($"scene roots: {string.Join(", ", roots)}; all roots incl. DontDestroyOnLoad: {string.Join(", ", all)}");
                    var gen = v.Gen;
                    Shot("01_start_third_person");
                    var a = W(new Vector2(gen.Centre(30f), 30f));
                    Walk(a, 0f, 8f, false, 1);
                }
                else if (phase == 1 && !Walking("along the floor"))
                {
                    var gen = v.Gen; float z = gen.GullyZ < 100f ? 150f : 50f;
                    var a = W(gen.AtGentle(-6f, z)); var top = W(gen.AtGentle(gen.GentleWidth(z) + 2f, z));
                    Walk(a, YawTo(a, top), 18f, false, 2);
                }
                else if (phase == 2 && !Walking("up the gentle side"))
                {
                    var gen = v.Gen; v.Camera.Yaw += 180f;
                    v.Camera.Pitch = 8f; for (int i = 0; i < 3; i++) v.Camera.SendMessage("LateUpdate");
                    Shot("02_gentle_rim_looking_back");
                    var foot = W(gen.AtSteep(-6f, gen.GullyZAt(-6f)));
                    Walk(foot, YawTo(foot, W(gen.AtSteep(4f, gen.GullyZAt(4f)))), 26f, false, 3, p => { gen.Sides(p.x, p.z, out _, out float ds); float a2 = ds + 4f; return YawTo(p, W(gen.AtSteep(a2, gen.GullyZAt(a2)))); });
                }
                else if (phase == 3 && !Walking("up the gully"))
                {
                    var gen = v.Gen; gen.Sides(P.x, P.z, out _, out float ds);
                    Log($"gully end: {ds:0.0} m into the steep side, top bench {gen.RimSteep:0.0} m, kind under the feet {v.Ground.Kind(P.x, P.z)}, slope {v.Ground.Slope(P.x, P.z):0} deg");
                    v.Camera.Yaw += 180f; v.Camera.Pitch = 15f; for (int i = 0; i < 3; i++) v.Camera.SendMessage("LateUpdate");
                    Shot("03_top_of_the_gully_looking_down");
                    float z = gen.GullyZ + (gen.GullyZ < 100f ? 40f : -40f); var a = W(gen.AtSteep(-4f, z));
                    Walk(a, YawTo(a, W(gen.AtSteep(20f, z))), 14f, false, 4);
                }
                else if (phase == 4 && !Walking("straight at the rock side, away from the gully"))
                {
                    var gen = v.Gen; float z = gen.GullyZ + (gen.GullyZ < 100f ? 40f : -40f);
                    var floorPt = W(gen.AtSteep(-14f, z)); var face = W(gen.AtSteep(10f, z));
                    Shot("04_floor_looking_at_the_rock_side", floorPt + Vector3.up * 1.7f, face + Vector3.up * 4f);
                    var close = W(gen.AtSteep(-2f, z + 6f));
                    Shot("05_rock_edge_close", close + Vector3.up * 2.5f + Vector3.left * 0f, W(gen.AtSteep(6f, z)) + Vector3.up * 1f);
                    // deep snow: the deepest point on the gentle side or floor within the middle of the valley
                    float best = 0f; var g = v.Ground;
                    for (int j = 0; j < g.Nz; j += 2) for (int i = 0; i < g.Nx; i += 2)
                    {
                        float x = g.Origin.x + i * g.Cell, zz = g.Origin.y + j * g.Cell; if (zz < 30f || zz > 170f) continue;
                        gen.Sides(x, zz, out float dg, out float ds); if (ds > -2f || dg > 30f) continue;
                        float s = g.SnowAt(i, j); if (s > best && g.Slope(x, zz) < 15f) { best = s; deepAt = new Vector2(x, zz); }
                    }
                    Log($"deepest snow on low ground: {best:0.00} m at {deepAt}");
                    var a = W(deepAt - new Vector2(0f, 2f));
                    Walk(a, 0f, 4f, false, 5);
                }
                else if (phase == 5 && !Walking("through the deepest snow"))
                {
                    Log($"speed factor at the deepest point now {v.Player.SpeedFactor:0.00} (snow {v.Player.SnowHere:0.00} m)");
                    var gen = v.Gen; var a = W(new Vector2(gen.Centre(60f), 60f));
                    Walk(a, 0f, 8f, true, 6);
                }
                else if (phase == 6 && !Walking("sprint along the floor"))
                {
                    // a ground edit: dig a 3 x 3 m pit 1 m deep ahead of the player, rebuild, stand in it
                    var g = v.Ground; var c = P + v.Player.transform.forward * 4f; editY0 = g.SurfaceHeight(c.x, c.z);
                    g.Nearest(c.x, c.z, out int ci, out int cj); int r = Mathf.RoundToInt(1.5f / g.Cell), cells = 0;
                    for (int j = cj - r; j <= cj + r; j++) for (int i = ci - r; i <= ci + r; i++) { g.ChangeGround(i, j, -1f); cells++; }
                    int before = v.Chunks.Rebuilds; v.Chunks.Flush();
                    Log($"edit: {cells} cells lowered 1 m, {v.Chunks.Rebuilds - before} chunk(s) rebuilt in {v.Chunks.LastRebuildMs:0.0} ms, edits stored {g.Edits.Count}, base ground unchanged {Mathf.Approximately(g.BaseGroundAt(ci, cj) - 1f, g.GroundAt(ci, cj))}");
                    v.Player.Teleport(new Vector3(c.x, editY0 + 1.5f, c.z), v.Player.transform.eulerAngles.y); phase = 7; frames = 0; walkT = 0f;
                }
                else if (phase == 7 && (walkT += Time.deltaTime) > 1.5f)
                {
                    var g = v.Ground; float now = g.SurfaceHeight(P.x, P.z);
                    Log($"standing in the pit: feet {P.y:0.00}, surface {now:0.00} (was {editY0:0.00}), grounded {v.Player.Grounded}");
                    v.Camera.Pitch = 25f; for (int i = 0; i < 3; i++) v.Camera.SendMessage("LateUpdate");
                    Shot("06_standing_in_a_dug_pit");
                    g.ClearEdits(); v.Chunks.Flush();
                    Log($"edits cleared: surface back to {g.SurfaceHeight(P.x, P.z):0.00}");
                    var gen = v.Gen; var hi = W(gen.AtGentle(gen.GentleWidth(100f) + 3f, 100f)) + Vector3.up * 14f;
                    Shot("07_high_over_the_valley", hi, W(new Vector2(gen.Centre(100f), 100f)));
                    phase = 99; EditorApplication.isPlaying = false; // leave Play, then enter it again (phase 100)
                }
                else if (phase == 100 && frames > 30)
                {
                    if (!v || !v.Ready) { Fail("valley not ready on the second Play"); return; }
                    var h2 = Hash(v); Log($"second Play: {(h2 == firstHash ? "SAME" : "DIFFERENT")} valley and start ({firstHash} / {h2})");
                    if (h2 != firstHash) { Fail("Play twice gave a different valley"); return; }
                    Done(errors > 0 ? 1 : 0);
                }
            }
            catch (System.Exception e) { Fail("exception in phase " + phase + ": " + e); }
        }
    }
}
