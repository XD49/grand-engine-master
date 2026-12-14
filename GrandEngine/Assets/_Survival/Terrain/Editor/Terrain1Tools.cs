using System.Linq;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using GE.Survival.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Terrain.EditorTools
{
    // TERRAIN-1 step 1 tools. Batch:
    //   -batchmode -nographics -quit -executeMethod GE.Survival.Terrain.EditorTools.Terrain1Tools.MakeScene   asset + scene
    //   (windowed, no -quit) -executeMethod GE.Survival.Terrain.EditorTools.Terrain1Tools.RunGateAndQuit
    //       seeds 1 and 2 (fixed): generation time, start = lowest point, shape census, map picture, stills, a fast walk out
    //       in four directions (frame time, never under the ground, the ring follows). Lines start TERRAIN1GATE.
    public static class Terrain1Tools
    {
        public const string ScenePath = "Assets/_Survival/Scenes/Survival_Terrain1.unity";
        public const string SettingsPath = "Assets/_Survival/Settings/TerrainSettings.asset";
        const string ValleyPath = "Assets/_Survival/Settings/ValleySettings.asset";
        static string Stills => Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/playtest/2026-12-14_terrain1"));

        [MenuItem("Survival/Make TERRAIN-1 scene")]
        public static void MakeScene()
        {
            var t = AssetDatabase.LoadAssetAtPath<TerrainSettings>(SettingsPath);
            if (!t) { t = ScriptableObject.CreateInstance<TerrainSettings>(); AssetDatabase.CreateAsset(t, SettingsPath); }
            var v = AssetDatabase.LoadAssetAtPath<ValleySettings>(ValleyPath);
            AssetDatabase.SaveAssets(); bool haveV = v;
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var root = new GameObject("Terrain1").AddComponent<TerrainOne>(); root.EditorSet(t, v);
            EditorUtility.SetDirty(root); EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log("TERRAIN1 scene written: " + ScenePath + (haveV ? "" : " (NO ValleySettings found!)"));
        }

        // the shape back to the code's defaults (the asset keeps its own numbers otherwise; he shapes them live)
        [MenuItem("Survival/TERRAIN-1: reset the shape to the defaults")]
        public static void ResetShape()
        {
            var t = AssetDatabase.LoadAssetAtPath<TerrainSettings>(SettingsPath);
            t.shape = new TerrainShape(); EditorUtility.SetDirty(t); AssetDatabase.SaveAssets();
            Debug.Log("TERRAIN1 shape reset to the defaults");
        }

        // map pictures only (batch, no Play): seeds 1-4 with the asset's shape
        public static void Maps()
        {
            var t = AssetDatabase.LoadAssetAtPath<TerrainSettings>(SettingsPath); Directory.CreateDirectory(Stills);
            foreach (int seed in new[] { 1, 2, 3, 4 }) TerrainMap.Save(new TerrainGen(seed, t.shape), t.patchSize * 2f, 1024, t.patchSize, Path.Combine(Stills, $"map_seed{seed}.png"));
        }

        // ---------------- the gate ----------------
        static IEnumerator run; static int errors, fails; static string firstError = ""; static double waitUntil;
        static readonly List<string> lines = new List<string>();
        static void Log(string s) { lines.Add(s); Debug.Log("TERRAIN1GATE " + s); }
        static void Check(string what, bool ok) { if (!ok) fails++; Log((ok ? "PASS " : "FAIL ") + what); }

        public static void RunGateAndQuit()
        {
            errors = 0; fails = 0; lines.Clear();
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(ScenePath);
            var t = AssetDatabase.LoadAssetAtPath<TerrainSettings>(SettingsPath); t.newSeedEachPlay = false; t.seed = 1; // in memory only
            run = Gate(); EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void OnLog(string msg, string stack, LogType type)
        {
            if (type != LogType.Error && type != LogType.Exception && type != LogType.Assert) return;
            errors++; if (firstError == "") firstError = msg + " | " + (stack ?? "").Split('\n')[0];
        }
        static void Step()
        {
            if (EditorApplication.timeSinceStartup < waitUntil) return;
            bool more;
            try { more = run.MoveNext(); } catch (System.Exception e) { Debug.LogException(e); more = false; fails++; }
            if (more) return;
            EditorApplication.update -= Step; Application.logMessageReceived -= OnLog;
            Log($"VERDICT {(fails == 0 && errors == 0 ? "PASS" : "FAIL")}: fails {fails}, errors {errors}" + (errors > 0 ? " (first: " + firstError + ")" : ""));
            EditorApplication.isPlaying = false;
            EditorApplication.delayCall += () => EditorApplication.Exit(fails == 0 && errors == 0 ? 0 : 1);
        }
        static object Wait(double s) { waitUntil = EditorApplication.timeSinceStartup + s; return null; }

        static IEnumerator Gate()
        {
            double t0 = EditorApplication.timeSinceStartup;
            while (Object.FindAnyObjectByType<TerrainOne>() is var one && (one == null || !one.Ready))
            {
                if (EditorApplication.timeSinceStartup - t0 > 120) { Check("the scene got ready", false); yield break; }
                yield return null;
            }
            var root = Object.FindAnyObjectByType<TerrainOne>();
            root.GetComponent<WalkerInput>().enabled = false;
            Directory.CreateDirectory(Stills);
            foreach (int seed in new[] { 1, 2, 3, 4 })
            {
                if (root.Seed != seed) root.NewSeed(seed);
                for (int f = 0; f < 10; f++) yield return null;
                var it = OneSeed(root); while (it.MoveNext()) yield return it.Current;
            }
        }

        static bool Diag => System.Environment.GetCommandLineArgs().Contains("-t1diag");
        static IEnumerator OneSeed(TerrainOne root)
        {
            var g = root.Ground; var gen = root.Gen; int seed = root.Seed; var sh = gen.Shape;
            Log($"seed {seed}: {g.Nx}x{g.Nz} points, generated in {root.GenerateMs:0} ms; ring {root.Chunks.Shown} chunks in {root.RingMs:0} ms; far {root.Far.Tiles} tiles in {root.Far.BuildMs:0} ms; hash {TerrainGen.HashOf(g):X16}");
            Check($"seed {seed}: generated in under 5 s ({root.GenerateMs:0} ms)", root.GenerateMs < 5000f);
            // the start is the lowest point of the patch
            float lo = float.MaxValue; int li = 0, lj = 0;
            for (int j = 0; j < g.Nz; j++) for (int i = 0; i < g.Nx; i++) { float h = g.GroundAt(i, j); if (h < lo) { lo = h; li = i; lj = j; } }
            var lp = new Vector2(g.Origin.x + li * g.Cell, g.Origin.y + lj * g.Cell);
            Check($"seed {seed}: the lowest point is the start ({lo:0.00} m at {lp.x:0.0}, {lp.y:0.0})", lp.magnitude <= 1f && Mathf.Abs(lo) < 0.01f);
            // census
            int n = 0, rock = 0, rubble = 0, floorN = 0; float floorSlope = 0f, floorMaxH = 0f, maxH = 0f; var edge = new List<float>();
            float half = root.Settings.patchSize * 0.5f;
            for (int j = 0; j < g.Nz; j += 4) for (int i = 0; i < g.Nx; i += 4)
            {
                n++; var k = g.KindAt(i, j); if (k == GroundKind.Rock) rock++; else if (k == GroundKind.Rubble) rubble++;
                float x = g.Origin.x + i * g.Cell, z = g.Origin.y + j * g.Cell, h = g.GroundAt(i, j); maxH = Mathf.Max(maxH, h);
                if (gen.BeyondRim(x, z) <= 0f) { floorN++; floorSlope += g.Slope(x, z); floorMaxH = Mathf.Max(floorMaxH, h); }
                if (Mathf.Max(Mathf.Abs(x), Mathf.Abs(z)) > half - 24f) edge.Add(h);
            }
            edge.Sort();
            float fs = floorSlope / Mathf.Max(1, floorN), med = edge.Count > 0 ? edge[edge.Count / 2] : 0f;
            Log($"seed {seed}: home basin {floorN * 4f * 4f * g.Cell * g.Cell / 1e4f:0.0} ha, mean slope {fs:0.0} deg, highest {floorMaxH:0.0} m; " +
                $"rock {100f * rock / n:0.0}%, rubble {100f * rubble / n:0.0}%; patch edge median height {med:0} m (lowest {edge[0]:0}, highest {edge[edge.Count - 1]:0}); highest {maxH:0} m");
            Check($"seed {seed}: the floor is walkable rolling ground (mean slope {fs:0.0} deg under 10)", fs < 10f);
            Check($"seed {seed}: the land climbs outward (edge median {med:0} m over 60)", med > 60f);
            Check($"seed {seed}: there is rock ({100f * rock / n:0.0}% over 0.3; one 30-60 m cliff face since 12-14)", rock * 1000 > n * 3);
            TerrainMap.Save(gen, root.Settings.patchSize * 2f, 1024, root.Settings.patchSize, Path.Combine(Stills, $"map_seed{seed}.png"));
            // the wedges round the start
            {
                var sb = new System.Text.StringBuilder(); float wlo = 999f, whi = 0f;
                for (int k = 0; k < gen.Wedges; k++)
                {
                    float wd = gen.WedgeWidthDeg(k); wlo = Mathf.Min(wlo, wd); whi = Mathf.Max(whi, wd);
                    sb.Append($" [{gen.WedgeForm(k)} at {Yaw(gen.WedgeDir(k)):0} deg, {wd:0} deg wide]");
                }
                Log($"seed {seed}: {gen.Wedges} wedges:{sb}");
                Check($"seed {seed}: the wedges are uneven (widest {whi:0} deg is at least 1.5 x the narrowest {wlo:0} deg)", whi >= 1.5f * wlo);
                // the rise 300 m out at 72 bearings: the steepest eighth climbs at least 3 x the gentlest eighth
                var rise = new List<float>();
                for (int k = 0; k < 72; k++) { float a = k * 5f * Mathf.Deg2Rad; rise.Add(gen.Height(Mathf.Sin(a) * 300f, Mathf.Cos(a) * 300f)); }
                rise.Sort(); float lo8 = 0f, hi8 = 0f; for (int k = 0; k < 9; k++) { lo8 += rise[k] / 9f; hi8 += rise[71 - k] / 9f; }
                Log($"seed {seed}: rise 300 m out: gentlest eighth {lo8:0} m, steepest eighth {hi8:0} m (lowest {rise[0]:0}, highest {rise[71]:0})");
                Check($"seed {seed}: not even all round (steepest eighth {hi8:0} m at least 3 x the gentlest {lo8:0} m)", hi8 >= 3f * Mathf.Max(1f, lo8));
            }
            // ways out on foot, one per wedge: a path search from the start over a 4 m grid, never a 4 m step steeper than 30 deg,
            // kept on the common floor or inside that wedge (its weight at least a half); the wedge is a way out if the search
            // reaches 420 m out. (Going round a cliff through a neighbour does not make the cliff a way out.)
            int st = 8, R0 = 130, M = 2 * R0 + 1; int ci = (g.Nx - 1) / 2, cj = (g.Nz - 1) / 2;
            var from = new int[M * M]; var bq = new Queue<int>();
            var ways = new List<(int wedge, Landform form, int cell)>(); int footCell = -1; int[] footFrom = null;
            for (int wk = 0; wk < gen.Wedges; wk++)
            {
                for (int q = 0; q < from.Length; q++) from[q] = -2;
                from[R0 * M + R0] = -1; bq.Clear(); bq.Enqueue(R0 * M + R0); int reached = -1; float bestW = -1f;
                while (bq.Count > 0)
                {
                    int c = bq.Dequeue(), x0 = c % M, z0 = c / M; float h0 = g.GroundAt(ci + (x0 - R0) * st, cj + (z0 - R0) * st);
                    for (int dd = 0; dd < 4; dd++)
                    {
                        int x1 = x0 + (dd == 0 ? 1 : dd == 1 ? -1 : 0), z1 = z0 + (dd == 2 ? 1 : dd == 3 ? -1 : 0);
                        if (x1 < 0 || z1 < 0 || x1 >= M || z1 >= M || from[z1 * M + x1] != -2) continue;
                        int gi = ci + (x1 - R0) * st, gj = cj + (z1 - R0) * st; if (!g.InRange(gi, gj)) continue;
                        float wx = (x1 - R0) * 4f, wz = (z1 - R0) * 4f;
                        if (gen.BeyondRim(wx, wz) > 0f && gen.WedgeWeight(wx, wz, wk) < 0.5f) continue;
                        if (Mathf.Abs(g.GroundAt(gi, gj) - h0) > 4f * Mathf.Tan(30f * Mathf.Deg2Rad)) continue;
                        from[z1 * M + x1] = c; bq.Enqueue(z1 * M + x1);
                        float rr = Mathf.Sqrt(wx * wx + wz * wz);
                        if (rr >= 420f) { float ww = gen.WedgeWeight(wx, wz, wk); if (ww > bestW) { bestW = ww; reached = z1 * M + x1; } }
                    }
                }
                Log($"seed {seed}: wedge {wk} {gen.WedgeForm(wk)} ({Yaw(gen.WedgeDir(wk)):0} deg): {(reached >= 0 ? "a way out on foot" : "no way out on foot")}");
                if (reached < 0) continue;
                ways.Add((wk, gen.WedgeForm(wk), reached));
                if (gen.WedgeForm(wk) == Landform.MountainFoot && footCell < 0) { footCell = reached; footFrom = (int[])from.Clone(); }
            }
            {
                float rmin = 1e9f, rmax = 0f;
                for (int k = 0; k < 72; k++)
                {
                    float a = k * 5f * Mathf.Deg2Rad, rr0 = 0f; var dv = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
                    while (rr0 < 1500f && gen.BeyondRim(dv.x * rr0, dv.y * rr0) <= 0f) rr0 += 2f;
                    rmin = Mathf.Min(rmin, rr0); rmax = Mathf.Max(rmax, rr0);
                }
                Log($"seed {seed}: home basin rim from the start {rmin:0}-{rmax:0} m (centre {gen.BasinCentre.x:0}, {gen.BasinCentre.y:0})");
            }
            float wallYaw = 0f, wallH = -1f;
            for (int k = 0; k < 180; k++)
            {
                float a = k * 2f * Mathf.Deg2Rad; var dv = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
                float rr0 = 0f; while (rr0 < 1500f && gen.BeyondRim(dv.x * rr0, dv.y * rr0) < 80f) rr0 += 8f;
                float hw = gen.Height(dv.x * rr0, dv.y * rr0);
                if (hw > wallH) { wallH = hw; wallYaw = k * 2f; }
            }
            Log($"seed {seed}: ways out on foot {ways.Count}:" + string.Join("", ways.Select(w => $" [{w.form} at {Yaw(gen.WedgeDir(w.wedge)):0} deg]")));
            Check($"seed {seed}: at least three ways out on foot ({ways.Count})", ways.Count >= 3);
            bool footWay = footCell >= 0;
            Check($"seed {seed}: one way out goes up an open mountain foot", footWay);
            if (footWay)
            {
                // the mountain-foot way: the found path at 1 m, and the straight fall line up the foot's wedge, each measured for
                // the longest unbroken stretch steeper than 30 deg
                var path = new List<Vector2>();
                for (int c = footCell; c >= 0; c = footFrom[c]) path.Add(new Vector2((c % M - R0) * 4f, (c / M - R0) * 4f));
                path.Reverse();
                float pathLong = Steepest(gen, path, out float pathLen, out float pathTop, out float pathMean, out string pathSteps);
                var fall = new List<Vector2>(); var fd = gen.Axis; for (float r = 0f; r <= 500f; r += 4f) fall.Add(fd * r);
                float fallLong = Steepest(gen, fall, out _, out float fallTop, out float fallMean, out string fallSteps);
                Log($"seed {seed}: mountain-foot way: path {pathLen:0} m, mean {pathMean:0.0} deg, steepest {pathTop:0} deg, longest stretch over 30 deg {pathLong:0.0} m, {pathSteps} (24 deg or more); " +
                    $"straight up its wedge 500 m: mean {fallMean:0.0} deg, steepest {fallTop:0} deg, longest over 30 deg {fallLong:0.0} m, {fallSteps}, height at 500 m {gen.Height(fd.x * 500f, fd.y * 500f):0} m");
                Check($"seed {seed}: the mountain-foot way has no stretch over 30 deg longer than {LongestSteep:0} m ({pathLong:0.0} m)", pathLong <= LongestSteep);
            }

            // stills: up the mountain foot, toward each wedge, and across from the start (haze), the game fog, and four high views
            float axisYaw = Mathf.Atan2(gen.Axis.x, gen.Axis.y) * Mathf.Rad2Deg;
            root.SetFog(0); root.SetHighView(false);
            root.Camera.Yaw = axisYaw; root.Camera.Pitch = 4f; for (int f = 0; f < 5; f++) yield return null; Still(root, $"s{seed}_01_start_up_mountain_foot");
            for (int k = 0; k < gen.Wedges; k++) { root.Camera.Yaw = Yaw(gen.WedgeDir(k)); for (int f = 0; f < 4; f++) yield return null; Still(root, $"s{seed}_0w{k}_{gen.WedgeForm(k)}"); }
            root.Camera.Yaw = axisYaw;
            if (Diag)
            {
                root.Far.gameObject.SetActive(false); for (int f = 0; f < 2; f++) yield return null; Still(root, $"s{seed}_01b_no_far"); root.Far.gameObject.SetActive(true);
                root.Chunks.gameObject.SetActive(false); for (int f = 0; f < 2; f++) yield return null; Still(root, $"s{seed}_01c_no_near"); root.Chunks.gameObject.SetActive(true);
                var sk = root.transform.GetComponentInChildren<Skirts>(); if (sk) { sk.gameObject.SetActive(false); for (int f = 0; f < 2; f++) yield return null; Still(root, $"s{seed}_01d_no_skirts"); sk.gameObject.SetActive(true); }
                var sun = Object.FindObjectsByType<Light>(FindObjectsSortMode.None).First(l => l.type == LightType.Directional);
                var was = sun.shadows; sun.shadows = LightShadows.None; for (int f = 0; f < 2; f++) yield return null; Still(root, $"s{seed}_01e_no_shadows"); sun.shadows = was;
                var rs = root.Chunks.GetComponentsInChildren<MeshRenderer>(); foreach (var r in rs) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                for (int f = 0; f < 2; f++) yield return null; Still(root, $"s{seed}_01f_near_casts_none");
                foreach (var r in rs) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
                foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None)) if (!(r.transform.IsChildOf(root.Chunks.transform) || r.transform.IsChildOf(root.Far.transform))) Log($"diag: renderer {r.name} under {(r.transform.parent ? r.transform.parent.name : "-")} bounds {r.bounds.size}");
                foreach (var c in Object.FindObjectsByType<Collider>(FindObjectsSortMode.None)) if (c.GetComponent<MeshRenderer>() && !(c is MeshCollider)) Log($"diag: renderer with collider {c.name} at {c.transform.position}");
            }
            root.Camera.Yaw = axisYaw + 90f; for (int f = 0; f < 5; f++) yield return null; Still(root, $"s{seed}_02_start_across");
            root.Camera.Yaw = wallYaw; root.Camera.Pitch = 10f; for (int f = 0; f < 5; f++) yield return null; Still(root, $"s{seed}_04_start_at_a_wall"); root.Camera.Pitch = 4f;
            {
                // out on the floor (60 m across the valley), looking along it: the swells and hollows
                float ar = (axisYaw + 90f) * Mathf.Deg2Rad; var fp = new Vector3(Mathf.Sin(ar) * 60f, 0f, Mathf.Cos(ar) * 60f); fp.y = g.SurfaceHeight(fp.x, fp.z);
                root.Chunks.Focus = fp; root.Chunks.UpdateRing(true); root.Player.Place(fp, axisYaw); root.Camera.Yaw = axisYaw; root.Camera.Pitch = 2f;
                for (int f = 0; f < 8; f++) yield return null; Still(root, $"s{seed}_05_floor_along_valley");
                var s0 = new Vector3(0f, g.SurfaceHeight(0f, 0f), 0f); root.Chunks.Focus = s0; root.Chunks.UpdateRing(true); root.Player.Place(s0, axisYaw); root.Camera.Pitch = 4f;
                for (int f = 0; f < 4; f++) yield return null;
            }
            root.SetFog(1); for (int f = 0; f < 5; f++) yield return null; Still(root, $"s{seed}_03_start_across_game_fog"); root.SetFog(0);
            root.SetHighView(true);
            for (int v = 0; v < 4; v++) { root.Camera.Yaw = axisYaw + 45f + 90f * v; for (int f = 0; f < 3; f++) yield return null; Still(root, $"s{seed}_1{v}_high_{v * 90 + 45}"); }
            if (Diag)
            {
                // the high view taken apart: which layer draws the saw-tooth edges
                root.Camera.Yaw = axisYaw + 225f; for (int f = 0; f < 3; f++) yield return null;
                root.Far.gameObject.SetActive(false); for (int f = 0; f < 2; f++) yield return null; Still(root, $"s{seed}_1h_no_far"); root.Far.gameObject.SetActive(true);
                root.Chunks.gameObject.SetActive(false); for (int f = 0; f < 2; f++) yield return null; Still(root, $"s{seed}_1h_no_near"); root.Chunks.gameObject.SetActive(true);
                var hsk = root.transform.GetComponentInChildren<Skirts>(true); if (hsk) { hsk.gameObject.SetActive(false); for (int f = 0; f < 2; f++) yield return null; Still(root, $"s{seed}_1h_no_skirts"); hsk.gameObject.SetActive(true); }
                var hsun = Object.FindObjectsByType<Light>(FindObjectsSortMode.None).First(l => l.type == LightType.Directional);
                var hwas = hsun.shadows; hsun.shadows = LightShadows.None; for (int f = 0; f < 2; f++) yield return null; Still(root, $"s{seed}_1h_no_shadows"); hsun.shadows = hwas;
                Log($"diag: high view shadow distance {QualitySettings.shadowDistance} / urp {((UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset)UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline).shadowDistance}, camera far {root.Camera.Cam.farClipPlane}");
            }
            root.SetHighView(false);
            {
                // F3: the map on screen (a real screen grab, so the on-screen picture and the walker mark show)
                var t0 = Time.realtimeSinceStartup; root.SetMapShown(true); float ms = (Time.realtimeSinceStartup - t0) * 1000f;
                string grab = Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/playtest/2026-12-14_terrain1", $"s{seed}_20_map_on_screen.png"));
                ScreenCapture.CaptureScreenshot(grab); for (int f = 0; f < 4; f++) yield return null;
                Check($"seed {seed}: F3 shows the map on screen (made in {ms:0} ms)", root.MapShown);
                root.SetMapShown(false); for (int f = 0; f < 2; f++) yield return null;
                if (Diag)
                {
                    string D(string n) => Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/playtest/2026-12-14_terrain1", $"s{seed}_2{n}.png"));
                    ScreenCapture.CaptureScreenshot(D("1_grab")); for (int f = 0; f < 3; f++) yield return null;
                    var sun = Object.FindObjectsByType<Light>(FindObjectsSortMode.None).First(l => l.type == LightType.Directional);
                    var was = sun.shadows; sun.shadows = LightShadows.None; yield return null; ScreenCapture.CaptureScreenshot(D("2_grab_no_shadows")); for (int f = 0; f < 3; f++) yield return null; sun.shadows = was;
                    var rs = root.Chunks.GetComponentsInChildren<MeshRenderer>(); foreach (var r in rs) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                    yield return null; ScreenCapture.CaptureScreenshot(D("3_grab_near_casts_none")); for (int f = 0; f < 3; f++) yield return null;
                    foreach (var r in rs) r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
                    root.Far.gameObject.SetActive(false); yield return null; ScreenCapture.CaptureScreenshot(D("4_grab_no_far")); for (int f = 0; f < 3; f++) yield return null; root.Far.gameObject.SetActive(true);
                    root.Chunks.gameObject.SetActive(false); yield return null; ScreenCapture.CaptureScreenshot(D("5_grab_no_near")); for (int f = 0; f < 3; f++) yield return null; root.Chunks.gameObject.SetActive(true);
                    var sk = root.transform.GetComponentInChildren<Skirts>(true);
                    if (sk) { sk.gameObject.SetActive(false); yield return null; ScreenCapture.CaptureScreenshot(D("6_grab_no_skirts")); for (int f = 0; f < 3; f++) yield return null; sk.gameObject.SetActive(true); }
                    {
                        var rdl = typeof(UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset).GetField("m_RendererDataList", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline) as UnityEngine.Rendering.Universal.ScriptableRendererData[];
                        var rd = rdl != null && rdl.Length > 0 ? rdl[0] : null;
                        if (rd != null) { foreach (var fe in rd.rendererFeatures) fe.SetActive(false); yield return null; ScreenCapture.CaptureScreenshot(D("7_grab_no_ssao")); for (int f = 0; f < 3; f++) yield return null; foreach (var fe in rd.rendererFeatures) fe.SetActive(true); }
                        var ua = (UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset)UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline; float sdw = ua.shadowDistance;
                        ua.shadowDistance = 1500f; yield return null; ScreenCapture.CaptureScreenshot(D("8_grab_shadow_far")); for (int f = 0; f < 3; f++) yield return null; ua.shadowDistance = sdw;
                        foreach (var t in root.Far.GetComponentsInChildren<MeshRenderer>()) t.enabled = false;
                        foreach (var t in root.Far.GetComponentsInChildren<MeshRenderer>()) if (t.bounds.min.z > -1f || t.bounds.max.z < 1f) t.enabled = true;
                        yield return null; ScreenCapture.CaptureScreenshot(D("9_grab_far_no_z0_tiles")); for (int f = 0; f < 3; f++) yield return null;
                        foreach (var t in root.Far.GetComponentsInChildren<MeshRenderer>()) t.enabled = true;
                    }
                    var cam = root.Camera.Cam;
                    for (int xs = 0; xs < 1280; xs += 8)
                    {
                        var ray = cam.ScreenPointToRay(new Vector3(xs * Screen.width / 1280f, Screen.height * (1f - 100f / 360f), 0f));
                        if (Physics.Raycast(ray, out var hit, 3000f)) Log($"diag ray x{xs}: {hit.collider.name} at {hit.distance:0.0} m, point {hit.point}");
                        else Log($"diag ray x{xs}: none");
                    }
                    Log($"diag: screen {Screen.width}x{Screen.height}, yaw {root.Camera.Yaw:0}, shadow distance {UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline}");
                }
            }

            // a fast walk out in four directions from the start: frames, under the ground, the ring
            root.SetFast(true); var p = root.Player; float worst = 0f, sum = 0f; int frames = 0, under = 0, maxShown = 0; float far = 0f;
            for (int dir = 0; dir < 4; dir++)
            {
                var s = new Vector3(0f, g.SurfaceHeight(0f, 0f), 0f); root.Chunks.Focus = s; root.Chunks.UpdateRing(true); p.Place(s, 0f);
                for (int f = 0; f < 6; f++) yield return null; // the teleport home redraws the whole ring at once: not a walking frame
                float yaw = axisYaw + 90f * dir; double end = EditorApplication.timeSinceStartup + 14.0;
                while (EditorApplication.timeSinceStartup < end)
                {
                    p.Yaw = yaw; p.Move = Vector2.up; p.Sprint = true;
                    float dt = Time.unscaledDeltaTime; if (true) { worst = Mathf.Max(worst, dt); sum += dt; } frames++;
                    var q = p.transform.position; if (q.y < g.SurfaceHeight(q.x, q.z) - 0.5f) under++;
                    maxShown = Mathf.Max(maxShown, root.Chunks.Shown); far = Mathf.Max(far, new Vector2(q.x, q.z).magnitude);
                    yield return null;
                }
                p.Move = Vector2.zero; var e = p.transform.position;
                Log($"seed {seed}: walk {dir} (yaw {yaw:0}): ended {new Vector2(e.x, e.z).magnitude:0} m out at height {e.y:0} m");
                if (dir == 0) Still(root, $"s{seed}_20_walked_up_valley");
            }
            root.SetFast(false);
            Log($"seed {seed}: fast walk {frames} frames, mean {1000f * sum / Mathf.Max(1, frames):0.0} ms, worst {1000f * worst:0} ms; under the ground {under} frames; ring up to {maxShown} chunks; reached {far:0} m out");
            Check($"seed {seed}: never under the ground ({under} frames)", under == 0);
            Check($"seed {seed}: the ring stays small ({maxShown} chunks under 120)", maxShown < 120);
        }

        const float LongestSteep = 15f;
        static float Yaw(Vector2 d) => (Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg + 360f) % 360f;
        // walks a polyline at 1 m: the longest unbroken stretch steeper than 30 deg (along the line), its length, its steepest, its mean
        static float Steepest(TerrainGen gen, List<Vector2> line, out float length, out float top, out float mean) => Steepest(gen, line, out length, out top, out mean, out _);
        // also: the steps, unbroken stretches of 24 deg or more at least 4 m long ("n of a to b m")
        static float Steepest(TerrainGen gen, List<Vector2> line, out float length, out float top, out float mean, out string steps)
        {
            float run = 0f, longest = 0f, sum = 0f, srun = 0f; length = 0f; top = 0f; int n = 0; var sl = new List<float>();
            for (int k = 1; k < line.Count; k++)
            {
                var a = line[k - 1]; var b = line[k]; float seg = Vector2.Distance(a, b); int nsteps = Mathf.Max(1, Mathf.CeilToInt(seg));
                for (int q = 0; q < nsteps; q++)
                {
                    var p0 = Vector2.Lerp(a, b, q / (float)nsteps); var p1 = Vector2.Lerp(a, b, (q + 1) / (float)nsteps); float dl = seg / nsteps;
                    float deg = Mathf.Atan2(Mathf.Abs(gen.Height(p1.x, p1.y) - gen.Height(p0.x, p0.y)), dl) * Mathf.Rad2Deg;
                    top = Mathf.Max(top, deg); sum += deg; n++; length += dl;
                    if (deg > 30f) { run += dl; longest = Mathf.Max(longest, run); } else run = 0f;
                    if (deg >= 24f) srun += dl; else { if (srun >= 4f) sl.Add(srun); srun = 0f; }
                }
            }
            if (srun >= 4f) sl.Add(srun);
            steps = sl.Count == 0 ? "no steps" : $"{sl.Count} steps of {sl.Min():0}-{sl.Max():0} m";
            mean = sum / Mathf.Max(1, n); return longest;
        }

        static void Still(TerrainOne root, string name)
        {
            var cam = root.Camera.Cam; var rt = new RenderTexture(1280, 720, 24); var was = cam.targetTexture;
            cam.targetTexture = rt; cam.Render(); cam.targetTexture = was;
            var prev = RenderTexture.active; RenderTexture.active = rt;
            var tex = new Texture2D(1280, 720, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, 1280, 720), 0, 0); tex.Apply();
            RenderTexture.active = prev;
            File.WriteAllBytes(Path.Combine(Stills, name + ".png"), tex.EncodeToPNG());
            Object.DestroyImmediate(tex); rt.Release(); Object.DestroyImmediate(rt);
        }
    }
}
