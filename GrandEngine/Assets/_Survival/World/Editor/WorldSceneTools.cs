using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.World.EditorTools
{
    // S0-WORLD tools. Batch (call Unity.exe directly, no -quit; the check exits by itself):
    //   -executeMethod GE.Survival.World.EditorTools.WorldSceneTools.MakeAssets   settings, materials, scene
    //   -executeMethod GE.Survival.World.EditorTools.WorldSceneTools.Check        map, sprint (streaming cost), fell, ice, dig,
    //                                                                              walk away and back, save, quit, reload
    // The check plays on its own save slot ("check"), never the director's. Every line logged starts SURV.
    public static class WorldSceneTools
    {
        public const string Root = "Assets/_Survival";
        public const string ScenePath = Root + "/Scenes/Survival_World.unity";
        public const string SettingsPath = Root + "/Settings/WorldSettings.asset";
        const string Mat = Root + "/Settings/";
        const string Stills = "../reports/playtest/2026-12-10_s0world_";

        static Material MakeMat(string name, Shader sh, Color tint, bool instanced)
        {
            var path = Mat + name + ".mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!m) { m = new Material(sh); AssetDatabase.CreateAsset(m, path); }
            if (m.HasProperty("_Tint")) m.SetColor("_Tint", tint);
            m.enableInstancing = instanced; EditorUtility.SetDirty(m); return m;
        }

        [MenuItem("Survival/Make S0-WORLD assets and scene")]
        public static void MakeAssets()
        {
            var sh = Shader.Find("GE/Survival/GroundVertexLit");
            var ground = AssetDatabase.LoadAssetAtPath<Material>(Mat + "SurvivalGround.mat") ?? MakeMat("SurvivalGround", sh, Color.white, false);
            var body = AssetDatabase.LoadAssetAtPath<Material>(Mat + "SurvivalBody.mat");
            var things = MakeMat("WorldThings", sh, Color.white, true);
            var water = MakeMat("WorldWater", sh, new Color(0.17f, 0.21f, 0.25f), false);
            var farM = MakeMat("WorldFar", sh, new Color(0.92f, 0.93f, 0.95f), false);
            var s = AssetDatabase.LoadAssetAtPath<WorldSettings>(SettingsPath);
            if (!s) { s = ScriptableObject.CreateInstance<WorldSettings>(); AssetDatabase.CreateAsset(s, SettingsPath); }
            s.groundMaterial = ground; s.bodyMaterial = body; s.thingMaterial = things; s.waterMaterial = water; s.farMaterial = farM;
            EditorUtility.SetDirty(s); AssetDatabase.SaveAssets();
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("SurvivalWorld").AddComponent<SurvivalWorld>();
            root.EditorSetSettings(s); EditorUtility.SetDirty(root); EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);

            Debug.Log("SURV world assets and scene written: " + ScenePath);
        }

        // ---------------- the batch Play check ----------------
        static bool running; static int phase, frames, errors; static string firstError = "";
        static double t0; static float timer; static readonly List<string> results = new List<string>();
        static string slotBefore; static WorldSettings settingsAsset;

        public static void Check()
        {
            running = true; phase = 0; frames = 0; errors = 0; results.Clear();
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(ScenePath);
            settingsAsset = AssetDatabase.LoadAssetAtPath<WorldSettings>(SettingsPath);
            slotBefore = settingsAsset.save.slot; settingsAsset.save.slot = "check"; // in memory only: never the director's save
            var path = WorldSave.PathFor($"check_seed{settingsAsset.generation.seed}"); if (File.Exists(path)) File.Delete(path);
            MapImage(settingsAsset);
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
            // the slot stays "check" until the process ends: leaving Play saves on the way out
            foreach (var r in results) Debug.Log("SURV result " + r);
            Debug.Log($"SURV errors logged: {errors}" + (errors > 0 ? " (first: " + firstError + ")" : ""));
            Debug.Log(code == 0 ? "SURV CHECK PASSED" : "SURV CHECK FAILED");
            EditorApplication.Exit(code);
        }
        static void Fail(string why) { Debug.Log("SURV FAILED: " + why); if (EditorApplication.isPlaying) EditorApplication.isPlaying = false; Done(1); }
        static void Log(string s) { results.Add(s); Debug.Log("SURV " + s); }

        static SurvivalWorld W => Object.FindAnyObjectByType<SurvivalWorld>();
        static Vector3 P => W.Player.transform.position;

        static void Shot(string name, Vector3? at = null, Vector3? lookAt = null)
        {
            var w = W; var cam = w.Camera.Cam;
            if (at.HasValue) { w.Camera.enabled = false; cam.transform.position = at.Value; cam.transform.LookAt(lookAt.Value); }
            const int Wd = 1280, Ht = 720;
            var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            File.WriteAllBytes(Stills + name + ".png", tex.EncodeToPNG()); Object.DestroyImmediate(tex);
            w.Camera.enabled = true;
            Debug.Log($"SURV still {name}: player {P:0.0}, cam {cam.transform.position:0.0}");
        }

        // the whole map from above, from the generator alone (hill shade, lake, regions, start), 4 m a pixel
        static void MapImage(WorldSettings s)
        {
            var g = new WorldGen(s.generation.seed, s.generation, s.shape, s.snow, s.things, s.lake);
            int n = Mathf.RoundToInt(g.Size / 4f); var px = new Color[n * n]; var h = new float[n + 1, n + 1];
            System.Threading.Tasks.Parallel.For(0, n + 1, j => { for (int i = 0; i <= n; i++) h[i, j] = g.Raw(g.Min + i * 4f, g.Min + j * 4f); });
            int[] regions = new int[5]; float lo = float.MaxValue, hi = float.MinValue;
            for (int j = 0; j < n; j++) for (int i = 0; i < n; i++)
            {
                float x = g.Min + i * 4f, z = g.Min + j * 4f, y = h[i, j]; lo = Mathf.Min(lo, y); hi = Mathf.Max(hi, y);
                var r = g.RegionAt(x, z); regions[(int)r]++;
                var nn = new Vector3(h[i, j] - h[i + 1, j], 8f, h[i, j] - h[i, j + 1]).normalized;
                float shade = Mathf.Clamp01(Vector3.Dot(nn, new Vector3(-0.5f, 0.7f, 0.5f).normalized));
                Color c = r == Region.Lake && y < g.LakeLevel ? new Color(0.45f, 0.55f, 0.65f) : nn.y < 0.74f ? new Color(0.35f, 0.35f, 0.37f) : new Color(0.93f, 0.94f, 0.96f);
                px[j * n + i] = c * (0.45f + 0.55f * shade);
            }
            var st = g.Start; int si = Mathf.RoundToInt((st.x - g.Min) / 4f), sj = Mathf.RoundToInt((st.y - g.Min) / 4f);
            for (int dj = -4; dj <= 4; dj++) for (int di = -4; di <= 4; di++) { int a = si + di, b = sj + dj; if (a >= 0 && b >= 0 && a < n && b < n) px[b * n + a] = Color.red; }
            var tex = new Texture2D(n, n, TextureFormat.RGB24, false); tex.SetPixels(px); tex.Apply();
            File.WriteAllBytes(Stills + "00_map.png", tex.EncodeToPNG()); Object.DestroyImmediate(tex);
            int all = n * n;
            Log($"map seed {g.Seed}: {g.Size:0} m square, {g.Pieces}x{g.Pieces} pieces of {g.PieceSize:0} m; height {lo:0}..{hi:0} m; regions floor {100f * regions[0] / all:0}%, slope {100f * regions[1] / all:0}%, ridge {100f * regions[2] / all:0}%, mountains {100f * regions[3] / all:0}%, lake {100f * regions[4] / all:0.0}%; " +
                $"lake in valley {g.LakeValley} at z {g.LakeZ:0}, level {g.LakeLevel:0.0}; start {st}");
        }

        static float Percentile(List<float> v, float p) { if (v.Count == 0) return 0f; var s = v.OrderBy(x => x).ToList(); return s[Mathf.Clamp(Mathf.RoundToInt(p * (s.Count - 1)), 0, s.Count - 1)]; }

        static string PieceHash(WorldGen g, int px, int pz)
        {
            var d = g.MakePiece(px, pz); unchecked
            {
                int h = 17; var gd = d.Ground;
                for (int j = 0; j < gd.Nz; j += 3) for (int i = 0; i < gd.Nx; i += 3) h = h * 31 + Mathf.RoundToInt(gd.SurfaceAt(i, j) * 1000f) + (int)gd.KindAt(i, j);
                foreach (var t in d.Things) h = h * 31 + t.Id.GetHashCode();
                return $"{h:X8} ({d.Things.Count} things)";
            }
        }

        // state carried across the phases
        static float sprintT, dtMax, fallFrames; static Vector3 sprintFrom; static int sprintValley;
        static Vector3 holeA, holeB, digAt; static float digY0; static readonly List<long> felled = new List<long>(); static readonly List<Vector3> felledAt = new List<Vector3>();
        static float lastFrame; static readonly List<float> frameTimes = new List<float>(); static string hashFirst; static float refreezeT; static int savedBytes; static Vector3 treeSpot;

        static float SurfaceNow(Vector3 p) => W.Stream.SurfaceHeight(p.x, p.z);

        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 1200) { Fail("timeout in phase " + phase); return; }
            if (!EditorApplication.isPlaying)
            {
                if (phase == 99) { phase = 100; frames = 0; EditorApplication.isPlaying = true; } // the second Play loads the save
                return;
            }
            var w = W; if (!w || !w.Ready) return;
            frames++;
            var g = w.Gen; var st = w.Stream;
            switch (phase)
            {
                case 0:
                    if (frames < 20) return;
                    w.Input.enabled = false;
                    Log($"start: {st.LoadedCount} pieces loaded at once in {w.StartMs:0} ms, player {P:0.0}, save loaded {w.LoadedSave}");
                    hashFirst = PieceHash(g, g.Pieces / 2, g.Pieces / 2);
                    Shot("01_start");
                    // sprint north up the start valley, steering to its line
                    sprintValley = g.LakeValley; sprintFrom = P; sprintT = 0f; dtMax = 0f; fallFrames = 0;
                    st.Stat.Reset(); frameTimes.Clear(); lastFrame = Time.realtimeSinceStartup; w.Player.Sprint = true; w.Player.Move = Vector2.up;
                    phase = 1; frames = 0; return;
                case 1:
                {
                    sprintT += Time.deltaTime; float now = Time.realtimeSinceStartup; if (frames > 3) { dtMax = Mathf.Max(dtMax, now - lastFrame); frameTimes.Add((now - lastFrame) * 1000f); } lastFrame = now;
                    var ahead = g.Row(P.z + 25f).C[sprintValley];
                    float yaw = Mathf.Atan2(ahead - P.x, 25f) * Mathf.Rad2Deg; w.Player.Yaw = yaw; w.Camera.Yaw = yaw;
                    if (P.y < SurfaceNow(P) - 0.5f) fallFrames++;
                    if (sprintT < 60f) return;
                    w.Player.Move = Vector2.zero; w.Player.Sprint = false;
                    var d = P - sprintFrom; d.y = 0f; var s = st.Stat;
                    Log($"sprint 60 s: {d.magnitude:0} m ({d.magnitude / sprintT:0.00} m/s), pieces made {s.Made} (worker {s.MakeMsSum / Mathf.Max(1, s.Made):0} ms avg, {s.MakeMsMax:0} ms max), put in {s.Integrated}, dropped {s.Dropped}, loaded now {st.LoadedCount}; " +
                        $"streamer main-thread ms per frame: mean {s.FrameMsSum / Mathf.Max(1, s.Frames):0.00}, p99 {Percentile(s.FrameMs, 0.99f):0.00}, max {s.FrameMsMax:0.00} over {s.Frames} frames; whole frame (batch, no vsync) p99 {Percentile(frameTimes, 0.99f):0.0} ms, max {dtMax * 1000f:0.0} ms; frames under the ground {fallFrames}");
                    Shot("02_sprint_end");
                    // a harder run: 15 m/s for 20 s (a sled or vehicle later), placed along the valley
                    st.Stat.Reset(); sprintT = 0f; sprintFrom = P; fallFrames = 0;
                    phase = 2; frames = 0; return;
                }
                case 2:
                {
                    sprintT += Time.deltaTime;
                    // the body is carried (the walker off): this measures the streaming, not the walking
                    w.Player.enabled = false; w.Player.Controller.enabled = false;
                    float z = P.z + 15f * Time.deltaTime; float x = g.Row(z).C[sprintValley];
                    w.Player.transform.position = new Vector3(x, st.SurfaceHeight(x, z), z); st.Focus = P;
                    if (sprintT < 20f) return;
                    w.Player.Controller.enabled = true; w.Player.enabled = true;
                    var s = st.Stat; var d = P - sprintFrom;
                    Log($"fast run 15 m/s 20 s: {d.magnitude:0} m, pieces made {s.Made}, put in {s.Integrated}, dropped {s.Dropped}, waiting {st.PendingCount}; streamer main-thread ms per frame mean {s.FrameMsSum / Mathf.Max(1, s.Frames):0.00}, p99 {Percentile(s.FrameMs, 0.99f):0.00}, max {s.FrameMsMax:0.00}; under-the-player piece loaded {st.Contains(P.x, P.z)}");
                    // to the lake: stand on the ice south of its middle, facing north
                    var lake = new Vector3(g.Row(g.LakeZ - 40f).C[g.LakeValley], 0f, g.LakeZ - 40f);
                    st.LoadNow(lake, 72f); w.Player.Place(lake, 0f); w.Camera.ResetView(0f);
                    phase = 3; frames = 0; return;
                }
                case 3:
                {
                    if (frames < 30) return;
                    bool water = st.HasWater(P.x, P.z);
                    Log($"lake: standing at {P:0.0} on {(water ? "ice" : "land")}, ice {st.IceThickness(P.x, P.z):0.00} m, surface {SurfaceNow(P):0.00}, water level {g.LakeLevel:0.00}, grounded {w.Player.Grounded}");
                    if (!water) { Fail("the lake point is not on the lake"); return; }
                    Shot("03_lake");
                    holeA = P + Vector3.forward * 2f;
                    int n = w.BreakIce();
                    if (n == 0) { Fail("B broke no ice"); return; }
                    timer = 0f; phase = 4; frames = 0; return;
                }
                case 4:
                {
                    timer += Time.deltaTime; if (timer < 0.5f) return;
                    float s0 = SurfaceNow(holeA);
                    Log($"ice hole: surface at the hole {s0:0.00} (water {g.LakeLevel:0.00}, bed under it) - {(s0 < g.LakeLevel - 0.5f ? "OPEN" : "NOT OPEN")}");
                    if (s0 > g.LakeLevel - 0.5f) { Fail("the hole did not open"); return; }
                    Shot("04_ice_hole", P + new Vector3(2.5f, 2.2f, -1.5f), holeA);
                    // walk into it
                    w.Player.Move = Vector2.up; w.Player.Yaw = 0f; timer = 0f; fallFrames = P.y; phase = 5; frames = 0; return;
                }
                case 5:
                {
                    timer += Time.deltaTime; fallFrames = Mathf.Min(fallFrames, P.y);
                    if (timer < 2.5f) return;
                    w.Player.Move = Vector2.zero;
                    Log($"walked into the hole: lowest feet {fallFrames:0.00} (ice top {g.LakeLevel:0.00}) - {(fallFrames < g.LakeLevel - 0.5f ? "fell in" : "did not fall")}");
                    // refreeze it fast: the hole closes when the ice is 5 cm again
                    w.Player.Place(holeA + new Vector3(4f, 0f, -4f), 0f);
                    w.Settings.lake.refreezeSpeed = 60f; refreezeT = 0f; phase = 6; frames = 0; return;
                }
                case 6:
                {
                    refreezeT += Time.deltaTime;
                    if (SurfaceNow(holeA) < g.LakeLevel - 0.01f && refreezeT < 30f) return;
                    w.Settings.lake.refreezeSpeed = 1f;
                    Log($"refreeze at x60: the hole closed after {refreezeT:0.0} s (= {refreezeT * 60f / 60f:0.0} min at x1); surface {SurfaceNow(holeA):0.00}");
                    if (refreezeT >= 30f) { Fail("the hole never froze over"); return; }
                    // a second hole stays open over the save
                    w.Player.Place(holeA + new Vector3(8f, 0f, 0f), 0f); w.Camera.ResetView(0f); holeB = P + Vector3.forward * 2f;
                    w.BreakIce();
                    // trees: the nearest five to the start of the world
                    treeSpot = new Vector3(g.Start.x, 0f, g.Start.y + 30f);
                    st.LoadNow(treeSpot, 72f); w.Player.Place(treeSpot, 0f);
                    phase = 7; frames = 0; return;
                }
                case 7:
                {
                    if (frames < 5) return;
                    var trees = st.Loaded.SelectMany(v => v.Things).Where(kv => kv.Value && kv.Value.name == "Tree")
                        .OrderBy(kv => (kv.Value.transform.position - treeSpot).sqrMagnitude).Take(5).ToList();
                    if (trees.Count < 5) { Fail($"only {trees.Count} trees near the start"); return; }
                    var rock = st.Loaded.SelectMany(v => v.Things).Where(kv => kv.Value && kv.Value.name == "Rock")
                        .OrderBy(kv => (kv.Value.transform.position - treeSpot).sqrMagnitude).FirstOrDefault();
                    var first = trees[0].Value.transform.position;
                    Shot("05_trees_before", first + new Vector3(-6f, 3.5f, -9f), first + Vector3.up * 2f);
                    felled.Clear(); felledAt.Clear();
                    foreach (var kv in rock.Value ? trees.Concat(new[] { rock }) : trees)
                    {
                        var tp = kv.Value.transform.position; var from = tp + new Vector3(0f, 0f, -1.6f);
                        w.Player.Place(from, 0f); w.Camera.ResetView(0f);
                        if (!w.Fell(out long id, out var at)) { Fail("E felled nothing next to a tree"); return; }
                        felled.Add(id); felledAt.Add(at);
                    }
                    // dig beside the first tree
                    w.Player.Place(first + new Vector3(3f, 0f, -3f), 0f); w.Camera.ResetView(0f);
                    digAt = P + Vector3.forward * 1.5f; digY0 = SurfaceNow(digAt); w.Dig(); Log("dig at once: " + DigCell());
                    timer = 0f; phase = 8; frames = 0; return;
                }
                case 8:
                {
                    timer += Time.deltaTime; if (timer < 1.6f) return;
                    var first = felledAt[0];
                    Shot("06_trees_felled", first + new Vector3(-6f, 3.5f, -9f), first + Vector3.up * 2f);
                    Log("dig after 1.6 s: " + DigCell());
                    Log($"felled {felled.Count - 1} trees and broke 1 rock; dug: surface {digY0:0.00} -> {SurfaceNow(digAt):0.00}; changes held {st.EditCount} cells, {st.Removed.Count} things");
                    // walk away 700 m (the area unloads), then come back
                    var away = new Vector3(g.Row(treeSpot.z + 700f).C[g.LakeValley], 0f, treeSpot.z + 700f);
                    st.LoadNow(away, 72f); w.Player.Place(away, 0f); st.Focus = P;
                    timer = 0f; phase = 9; frames = 0; return;
                }
                case 9:
                {
                    timer += Time.deltaTime;
                    bool gone = !st.Contains(treeSpot.x, treeSpot.z);
                    if (!gone && timer < 10f) return;
                    Log($"walked 700 m away: the tree area {(gone ? "unloaded" : "STILL LOADED")}, loaded {st.LoadedCount}");
                    st.LoadNow(treeSpot, 72f); w.Player.Place(treeSpot + new Vector3(-8f, 0f, -8f), 45f);
                    phase = 10; frames = 0; return;
                }
                case 10:
                {
                    if (frames < 5) return;
                    int back = CountStanding(st); float dug = SurfaceNow(digAt);
                    Log("dig after unload: " + DigCell());
                    Log($"came back: felled things standing again {back} of {felled.Count}; dig surface {dug:0.00} (was {digY0:0.00})");
                    if (back > 0) { Fail("felled things came back after unloading"); return; }
                    if (dug > digY0 - 0.2f) { Fail("the dig was lost after unloading"); return; }
                    // leave Play: the save is written on the way out
                    phase = 99; EditorApplication.isPlaying = false; return;
                }
                case 100:
                {
                    if (frames < 20) return;
                    w.Input.enabled = false;
                    var path = w.SavePath; savedBytes = File.Exists(path) ? (int)new FileInfo(path).Length : -1;
                    Log($"second Play: save loaded {w.LoadedSave}, {savedBytes} bytes on disk ({st.EditCount} changed cells, {st.Removed.Count} removed things), player back at {P:0.0}, start {w.StartMs:0} ms");
                    if (!w.LoadedSave) { Fail("the save was not loaded"); return; }
                    var h2 = PieceHash(g, g.Pieces / 2, g.Pieces / 2);
                    Log($"same piece in both Plays: {(h2 == hashFirst ? "SAME" : "DIFFERENT")} ({hashFirst} / {h2})");
                    if (h2 != hashFirst) { Fail("a piece came out different in the second Play"); return; }
                    st.LoadNow(treeSpot, 72f); w.Player.Place(treeSpot + new Vector3(-8f, 0f, -8f), 45f);
                    phase = 101; frames = 0; return;
                }
                case 101:
                {
                    if (frames < 5) return;
                    int back = CountStanding(st); float dug = SurfaceNow(digAt);
                    Log($"after reload, at the trees: felled things standing {back} of {felled.Count}; dig surface {dug:0.00} (was {digY0:0.00})");
                    if (back > 0) { Fail("felled things came back after reload"); return; }
                    if (dug > digY0 - 0.2f) { Fail("the dig was lost after reload"); return; }
                    var first = felledAt[0];
                    Shot("07_after_reload", first + new Vector3(-6f, 3.5f, -9f), first + Vector3.up * 2f);
                    st.LoadNow(holeB, 72f); w.Player.Place(holeB + new Vector3(-3f, 0f, -3f), 45f);
                    phase = 102; frames = 0; return;
                }
                case 102:
                {
                    if (frames < 5) return;
                    float s0 = SurfaceNow(holeB);
                    Log($"after reload, the second ice hole: surface {s0:0.00} (water {g.LakeLevel:0.00}) - {(s0 < g.LakeLevel - 0.5f ? "STILL OPEN" : "frozen/closed")}");
                    if (s0 > g.LakeLevel - 0.5f) { Fail("the open hole was lost in the save"); return; }
                    Census(w);
                    Done(errors > 0 ? 1 : 0); return;
                }
            }
        }

        static string DigCell()
        {
            var st = W.Stream; st.GlobalPoint(digAt.x, digAt.z, out int gx, out int gz); var e = st.EditAt(gx, gz);
            string s = $"cell {gx},{gz} edit g {e.Ground:0.00} s {e.Snow:0.00}";
            if (st.TryPoint(gx, gz, out var d, out int i, out int j)) s += $"; base g {d.BaseGroundAt(i, j):0.00} s {d.BaseSnowAt(i, j):0.00}, now g {d.GroundAt(i, j):0.00} s {d.SnowAt(i, j):0.00}, surface {d.SurfaceAt(i, j):0.00}, bilinear {SurfaceNow(digAt):0.00}";
            return s;
        }

        static int CountStanding(WorldStreamer st)
        {
            int n = 0;
            foreach (var v in st.Loaded) foreach (var id in felled) if (v.Things.ContainsKey(id)) n++;
            return n;
        }

        static void Census(SurvivalWorld w)
        {
            var st = w.Stream; int trees = 0, rocks = 0, onBad = 0, pieces = 0; float snowSum = 0f; int pts = 0; int[] kinds = new int[5];
            foreach (var v in st.Loaded)
            {
                pieces++; var d = v.Ground;
                for (int j = 1; j < d.Nz - 1; j++) for (int i = 1; i < d.Nx - 1; i++) { kinds[(int)d.KindAt(i, j)]++; snowSum += d.SnowAt(i, j); pts++; }
                foreach (var t in v.Data.Things)
                {
                    if (t.Type == ThingType.Tree) trees++; else rocks++;
                    var k = d.Kind(t.Pos.x, t.Pos.z); if (k == GroundKind.Rock || k == GroundKind.Ice) onBad++;
                }
            }
            Log($"census of {pieces} loaded pieces: {trees} trees, {rocks} rocks ({trees / Mathf.Max(1, pieces)} trees a piece), on rock or ice {onBad}; ground {100f * kinds[0] / pts:0}% soil, {100f * kinds[2] / pts:0}% rubble, {100f * kinds[1] / pts:0}% rock, {100f * kinds[3] / pts:0}% ice; snow mean {snowSum / pts:0.00} m");
        }
    }
}
