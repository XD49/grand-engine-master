using System.Collections;
using System.Collections.Generic;
using GE.Survival.Core;
using GE.Survival.Dig2;
using GE.Survival.Move;
using GE.Survival.Snow;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.One.EditorTools
{
    // S0-SNOW-MERGE step 1: the scene Survival_One (one fixed valley, one grid, Move + Dig + Snow at once).
    //   -executeMethod GE.Survival.One.EditorTools.OneSceneTools.MakeAssets   settings copies + scene Survival_One (add -quit)
    //   -executeMethod GE.Survival.One.EditorTools.OneSceneTools.Check        walk, pack, tracks, scoop, throw, level, snowfall,
    //                                                                         the three weather presets (ms), stills, Play twice
    // Every line logged starts ONE.
    public static class OneSceneTools
    {
        const string Root = "Assets/_Survival";
        public const string ScenePath = Root + "/Scenes/Survival_One.unity";
        const string Dir = Root + "/One/Settings";
        const string SnowPath = Dir + "/OneSnowSettings.asset", ValleyPath = Dir + "/OneValleySettings.asset", DayPath = Dir + "/OneDaySettings.asset", SkyPath = Dir + "/OneClearSky.mat";
        const string CoreValley = Root + "/Settings/ValleySettings.asset";
        const string SnowSource = Root + "/Snow/Settings/SnowTestSettings.asset";
        const string MovePath = Root + "/Move/Settings/MoveSettings.asset";
        const string DigPath = Root + "/Dig2/Settings/Dig3Settings.asset";
        const string Stills = "../reports/playtest/2026-12-11_s0one/";
        public const float WindowRadius = 60f, SliceBudgetMs = 1.5f;

        [MenuItem("Survival/Make S0-SNOW-MERGE scene Survival_One")]
        public static void MakeAssets()
        {
            if (!AssetDatabase.IsValidFolder(Dir)) AssetDatabase.CreateFolder(Root + "/One", "Settings");
            // our own copies of the snow and valley settings (the drift window is ours; the other scenes keep theirs);
            // Move's and Dig's settings are the tuned ones, shared
            var ss = AssetDatabase.LoadAssetAtPath<SnowTestSettings>(SnowPath);
            if (!ss) { ss = Object.Instantiate(AssetDatabase.LoadAssetAtPath<SnowTestSettings>(SnowSource)); AssetDatabase.CreateAsset(ss, SnowPath); }
            ss.drift.windowRadius = WindowRadius; ss.drift.sliceBudgetMs = SliceBudgetMs; EditorUtility.SetDirty(ss);
            var vs = AssetDatabase.LoadAssetAtPath<ValleySettings>(ValleyPath);
            if (!vs) { vs = Object.Instantiate(AssetDatabase.LoadAssetAtPath<ValleySettings>(CoreValley)); AssetDatabase.CreateAsset(vs, ValleyPath); }
            // Survival_One starts with born-drifted snow (Lead 2026-12-11), blown by the same wind the live drift starts with
            vs.snow.born = true; vs.snow.bornWindTowardDeg = ss.weather.windTowardDeg; EditorUtility.SetDirty(vs);
            var day = AssetDatabase.LoadAssetAtPath<OneDaySettings>(DayPath);
            if (!day) { day = ScriptableObject.CreateInstance<OneDaySettings>(); AssetDatabase.CreateAsset(day, DayPath); }
            if (!day.clear.sky)
            {   // CLEAR's sky material (the shader in One/Shaders)
                var sky = AssetDatabase.LoadAssetAtPath<Material>(SkyPath);
                if (!sky) { var sh = Shader.Find("GE/Survival/ClearSky"); if (!sh) { Debug.LogError("ONE: GE/Survival/ClearSky shader missing"); return; } sky = new Material(sh) { name = "OneClearSky" }; AssetDatabase.CreateAsset(sky, SkyPath); }
                day.clear.sky = sky; EditorUtility.SetDirty(day);
            }
            var ms = AssetDatabase.LoadAssetAtPath<MoveSettings>(MovePath);
            var ds = AssetDatabase.LoadAssetAtPath<Dig2Settings>(DigPath);
            if (!ms || !ds) { Debug.LogError("ONE: Move or Dig settings missing (make their scenes first)"); return; }
            AssetDatabase.SaveAssets();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var valley = new GameObject("SurvivalValley").AddComponent<SurvivalValley>(); valley.EditorSetSettings(vs);
            var move = new GameObject("MoveRig").AddComponent<MoveRig>(); move.EditorSet(ms, valley); move.OneScene = true;
            var dig = new GameObject("Dig2Rig").AddComponent<Dig2Rig>(); dig.EditorSet(ds, valley); dig.OneGrid = true; dig.ShowHelp = false;
            var snow = new GameObject("SnowRig").AddComponent<SnowRig>(); snow.EditorSet(ss, valley); snow.InputOn = false; snow.OwnTracks = false; snow.OwnWall = false;
            var one = new GameObject("OneRig").AddComponent<OneRig>(); one.EditorSet(valley, move, dig, snow, day);
            foreach (var o in new Object[] { valley, move, dig, snow, one }) EditorUtility.SetDirty(o);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log("ONE assets and scene written: " + ScenePath);
        }

        // ---------------- the batch Play check ----------------
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running, replay; static int errors, fails, play; static string firstError = "";
        static double t0; static readonly List<string> results = new List<string>();

        public static void Check()
        {
            running = true; errors = 0; fails = 0; firstError = ""; replay = false; play = 0; results.Clear(); DriftFrameMs.Clear();
            System.IO.Directory.CreateDirectory(Stills);
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(ScenePath);
            jobs.Clear(); jobs.Push(Run()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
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
            foreach (var r in results) Debug.Log("ONE result " + r);
            bool ok = code == 0 && errors == 0 && fails == 0;
            Debug.Log($"ONE errors logged: {errors}, rule fails: {fails}" + (errors > 0 ? " (first: " + firstError + ")" : ""));
            Debug.Log(ok ? "ONE CHECK PASSED" : "ONE CHECK FAILED");
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1); else EditorApplication.isPlaying = false;
        }
        static void Fail(string why) { Debug.Log("ONE FAILED: " + why); Done(1); }
        static void Log(string s) { results.Add(s); Debug.Log("ONE " + s); }
        static void Expect(bool ok, string what) { Log((ok ? "OK   " : "FAIL ") + what); if (!ok) fails++; }

        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 1500) { Fail("timeout"); return; }
            if (!EditorApplication.isPlaying) { if (replay) { replay = false; EditorApplication.isPlaying = true; } return; }
            if (jobs.Count == 0) return;
            try { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) jobs.Push(inner); } else jobs.Pop(); }
            catch (System.Exception e) { Fail("exception: " + e); }
        }

        static OneRig O => Object.FindAnyObjectByType<OneRig>();
        static IEnumerator Frames(int n) { for (int k = 0; k < n; k++) yield return null; }
        static IEnumerator Settle(float seconds) { float until = Time.realtimeSinceStartup + seconds; while (Time.realtimeSinceStartup < until) yield return null; }
        static Vector3 On(GroundData g, Vector2 p) => new Vector3(p.x, g.SurfaceHeight(p.x, p.y), p.y);

        static void Shot(string name, Vector3? at = null, Vector3? lookAt = null)
        {
            var v = O.FixedValley; var cam = v.Camera.Cam;
            if (at.HasValue) { v.Camera.enabled = false; cam.transform.position = at.Value; cam.transform.LookAt(lookAt.Value); }
            else v.Camera.SendMessage("LateUpdate");
            const int Wd = 1280, Ht = 720;
            var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            System.IO.File.WriteAllBytes(Stills + name + ".png", tex.EncodeToPNG()); Object.DestroyImmediate(tex);
            v.Camera.enabled = true;
            Debug.Log($"ONE still {name}");
        }

        // one video frame (JPG) into the frames folder
        const string VideoFrames = "Logs/one_video_frames/";
        static int videoN; static readonly List<string> captions = new List<string>(); static string lastCaption = "";
        static void Grab(string caption)
        {
            var cam = O.Valley.Camera.Cam; const int Wd = 1280, Ht = 720;
            var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            System.IO.File.WriteAllBytes($"{VideoFrames}f{videoN:00000}.jpg", tex.EncodeToJPG(88)); Object.DestroyImmediate(tex);
            if (caption != lastCaption) { captions.Add(videoN + "\t" + caption); lastCaption = caption; }
            videoN++;
        }

        // a flat, frozen-soil spot with at least minSnow of snow, r0..r1 m from `from`
        static Vector2? Near(GroundData g, Vector2 from, float r0, float r1, float minSnow, float maxSlope = 8f)
        {
            for (float r = r0; r <= r1; r += 1f) for (int k = 0; k < 72; k++)
            {
                float a = k * Mathf.PI * 2f / 72f; var c = from + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * r;
                if (c.x < g.Origin.x + 15f || c.y < g.Origin.y + 15f || c.x > g.Origin.x + g.SizeX - 15f || c.y > g.Origin.y + g.SizeZ - 15f) continue;
                bool ok = true;
                for (float dz = -12f; dz <= 12f && ok; dz += 2f) for (float dx = -3f; dx <= 3f && ok; dx += 1.5f)
                    if (g.Kind(c.x + dx, c.y + dz) != GroundKind.FrozenSoil || g.Slope(c.x + dx, c.y + dz) > maxSlope || g.SnowDepth(c.x + dx, c.y + dz) < minSnow) ok = false;
                if (ok) return c;
            }
            return null;
        }
        static float SumAlong(float[] layer, GroundData g, Vector2 a, Vector2 b, float half)
        {
            float s = 0f; int i0 = Mathf.FloorToInt((Mathf.Min(a.x, b.x) - half - g.Origin.x) / g.Cell), i1 = Mathf.CeilToInt((Mathf.Max(a.x, b.x) + half - g.Origin.x) / g.Cell);
            int j0 = Mathf.FloorToInt((Mathf.Min(a.y, b.y) - g.Origin.y) / g.Cell), j1 = Mathf.CeilToInt((Mathf.Max(a.y, b.y) - g.Origin.y) / g.Cell);
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++) if (g.InRange(i, j)) s += layer[g.Index(i, j)];
            return s;
        }

        static IEnumerator HoldFor(Dig2Rig rig, Dig2Tool t, GroundData g, Vector2 aim, int n, float maxSec = 15f)
        {
            if (rig.Tool != t) rig.SelectTool(t);
            int target = rig.Strikes + n; float s0 = Time.time; rig.Hold = true;
            while (rig.Strikes < target && Time.time - s0 < maxSec) { rig.AimOverride = On(g, aim); yield return null; }
            rig.Hold = false; yield return null;
        }

        // per GAME frame (the editor ticks more often than Play frames in batch): the drift's own ms in that frame (step slices +
        // the far catch-up), the frame time, drift steps finished, chunk rebuilds over `seconds`
        public static readonly List<float> DriftFrameMs = new List<float>();
        static IEnumerator Measure(OneRig o, string what, float seconds)
        {
            var fr = new List<float>(); var dr = new List<float>(); o.Snow.ResetWorst(); int rb0 = o.Valley.Chunks.Rebuilds, wm0 = o.Snow.Field.WindowMoves, st0 = o.Snow.StepsDone;
            float until = Time.realtimeSinceStartup + seconds; int seen = Time.frameCount; float gs0 = o.Snow.GameSeconds;
            while (Time.realtimeSinceStartup < until)
            {
                yield return null;
                if (Time.frameCount == seen) continue; seen = Time.frameCount;
                fr.Add(Time.unscaledDeltaTime * 1000f); dr.Add(o.Snow.FrameDriftMs);
            }
            DriftFrameMs.AddRange(dr);
            fr.Sort(); dr.Sort();
            float P(List<float> l, float q) => l.Count == 0 ? 0f : l[Mathf.Clamp(Mathf.RoundToInt(q * (l.Count - 1)), 0, l.Count - 1)];
            int steps = o.Snow.StepsDone - st0;
            Log($"{what}: {fr.Count} game frames, frame p50 {P(fr, 0.5f):0.0} ms p99 {P(fr, 0.99f):0.0} max {P(fr, 1f):0.0}; DRIFT per frame p50 {P(dr, 0.5f):0.00} ms p99 {P(dr, 0.99f):0.00} max {P(dr, 1f):0.00} ms; {steps} drift steps ({(o.Snow.GameSeconds - gs0) / Mathf.Max(1, steps):0.0} game s each), a whole step {o.Snow.WorstStepMs:0.0} ms of work at most; chunk rebuilds {o.Valley.Chunks.Rebuilds - rb0}, waiting {o.Valley.Chunks.Waiting}; window moves {o.Snow.Field.WindowMoves - wm0}");
        }

        static readonly object Walkers = new object(); // ENV-ALL: the check's own load key
        static IEnumerator Run()
        {
            float give = Time.realtimeSinceStartup + 90f;
            while ((O == null || !O.Ready) && Time.realtimeSinceStartup < give) yield return null;
            var o = O; if (o == null || !o.Ready) { Fail("scene never got ready"); yield break; }
            play++;
            if (play == 2) { yield return Second(o); yield break; }
            yield return Frames(10);
            var v = o.FixedValley; var g = v.Ground; var move = o.Move; var dig = o.Dig; var snow = o.Snow; var f = snow.Field;
            o.InputOn = false; dig.UseInput = false; dig.HasAimOverride = true; v.Input.enabled = false;
            snow.SetWeatherNow(WeatherKind.Calm); snow.TimeScale = 1f;

            // 0. ONE GRID: every rig reads and writes the same ground
            Expect(dig.Fine.OnGrid && dig.Fine.Data == g && move.Pack.Data == g && move.Prints.Data == g && !f.WholeGrid && g.Cell == 0.5f,
                $"one grid: Dig on the grid {dig.Fine.OnGrid}, Move's packing and prints on it, Snow's drift in a {snow.Settings.drift.windowRadius:0} m window, cell {g.Cell} m ({g.Nx}x{g.Nz})");
            var S = new Vector2(v.StartPoint.x, v.StartPoint.z);
            var A = Near(g, S, 6f, 80f, 0.25f);
            if (!A.HasValue) { Fail("no flat snowy spot found"); yield break; }
            var a = A.Value; Log($"spot {a} (snow {g.SnowDepth(a.x, a.y):0.00} m, {Vector2.Distance(a, S):0} m from the start)");

            // 1. WALK, PACK, TRACKS (Move's body on the one layer)
            var w0 = a + new Vector2(0f, -10f); var w1 = a + new Vector2(0f, 10f);
            v.Player.Place(On(g, w0) + Vector3.up * 0.1f, 0f); yield return Frames(10);
            float packed0 = SumAlong(g.PackedLayer, g, w0, w1, 0.6f); int prints0 = move.Prints.PressedPoints;
            var run = move.Drive("walk", new[] { On(g, w0), On(g, w1) }, false, 60f);
            give = Time.realtimeSinceStartup + 60f; while (move.Driving && Time.realtimeSinceStartup < give) yield return null;
            move.StopDriving(); v.Input.enabled = false; yield return Frames(5);
            float packed1 = SumAlong(g.PackedLayer, g, w0, w1, 0.6f);
            Expect(packed1 > packed0 + 0.05f && move.Prints.PressedPoints > prints0 + 20,
                $"walk 20 m in {run.Time:0.0} s ({run.Dist / Mathf.Max(0.01f, run.Time):0.00} m/s, loose read {run.MeanLoose:0.00} m): packed along the path {packed0:0.00} -> {packed1:0.00} m, footprint points {prints0} -> {move.Prints.PressedPoints}");
            var mid = a; float looseOff = g.LooseDepth(mid.x + 3f, mid.y);
            float looseTrack = 0f, packedTrack = 0f; Vector2 tp = mid;
            for (float dx = -0.75f; dx <= 0.75f; dx += 0.25f) { var c = mid + new Vector2(dx, 0f); float pk = g.PackedDepth(c.x, c.y); if (pk > packedTrack) { packedTrack = pk; tp = c; looseTrack = g.LooseDepth(c.x, c.y); } }
            Expect(packedTrack > 0.01f && looseTrack < looseOff, $"the track: {packedTrack * 100f:0.0} cm packed under {looseTrack * 100f:0.0} cm loose (beside it {looseOff * 100f:0.0} cm loose)");
            Shot("01_tracks", On(g, a + new Vector2(2.5f, -6f)) + Vector3.up * 2.2f, On(g, a + new Vector2(0f, 2f)));

            // 2. SHOVEL: scoop and throw on the one layer, the snow kept
            var Q = a + new Vector2(5f, 0f); var body = Q + new Vector2(0f, -1.6f);
            v.Player.Place(On(g, body), 0f); yield return Frames(5);
            dig.SelectTool(Dig2Tool.Shovel);
            double around0 = Dig2Rules.SnowVolume(dig.Fine.SnowField, Q, 6f);
            var land = Q + new Vector2(1.6f, 0.6f); float landBefore = g.SnowDepth(land.x, land.y);
            dig.AimOverride = On(g, Q); dig.Hold = true;
            give = Time.realtimeSinceStartup + 4f; while (dig.Load <= 0f && Time.realtimeSinceStartup < give) yield return null;
            float load = dig.Load; dig.AimOverride = On(g, land); dig.Hold = false;
            give = Time.realtimeSinceStartup + 4f; while ((dig.Load > 0f || dig.Throwing) && Time.realtimeSinceStartup < give) yield return null;
            yield return Frames(3);
            double around1 = Dig2Rules.SnowVolume(dig.Fine.SnowField, Q, 6f);
            Expect(load > 0.03f && g.SnowDepth(land.x, land.y) > landBefore + 0.03f, $"shovel: scooped {load:0.00} m3 at the crosshair, the throw landed (snow there {landBefore:0.00} -> {g.SnowDepth(land.x, land.y):0.00} m)");
            Expect(System.Math.Abs(around1 - around0) < 0.02 + around0 * 0.003, $"shovel: snow kept on the one layer ({around0:0.00} -> {around1:0.00} m3)");
            Shot("02_shovel_heap", On(g, body) + new Vector3(-2.5f, 2.2f, -1.5f), On(g, Q + new Vector2(0.5f, 0.5f)));

            // 3. PICK + LEVEL on the grid (level to the first hit)
            var L = a + new Vector2(-5f, 3f);
            v.Player.Place(On(g, L + new Vector2(0f, -2.2f)), 0f); yield return Frames(5);
            float ground0 = g.GroundHeight(L.x, L.y);
            yield return HoldFor(dig, Dig2Tool.Pick, g, L, 1);
            yield return Settle(0.4f);
            float dug = ground0 - g.GroundHeight(L.x, L.y);
            Expect(dug > 0.05f, $"pick: one swing dug {dug:0.00} m into the grid (soil carried {dig.Soil:0.00} m3)");
            dig.Mode = LevelMode.FirstHit; dig.LevelSet = false;
            var lv = L + new Vector2(1.5f, 0f);
            yield return HoldFor(dig, Dig2Tool.Level, g, lv, 6, 20f);
            yield return Settle(0.4f);
            float target = dig.LevelTarget, worst = 0f;
            for (float dz = -0.5f; dz <= 0.5f; dz += 0.5f) for (float dx = -0.5f; dx <= 0.5f; dx += 0.5f) worst = Mathf.Max(worst, Mathf.Abs(g.GroundHeight(lv.x + dx, lv.y + dz) - target));
            Expect(worst < 0.08f, $"level to the first hit ({target:0.00} m): 6 swings -> the ground within 0.5 m is at most {worst:0.000} m off");
            Shot("03_pick_and_level", On(g, L) + new Vector3(-3f, 2.5f, -3f), On(g, L + new Vector2(0.8f, 0f)));

            // 4. SNOWFALL: new snow is loose, in the window and (catching up) outside it; the track's packed floor stays
            var far = S + new Vector2(0f, 0f); bool farOk = false;
            for (float r = 120f; r < 400f && !farOk; r += 20f) foreach (var d in new[] { Vector2.up, Vector2.down, Vector2.left, Vector2.right })
                { var c = new Vector2(v.Player.transform.position.x, v.Player.transform.position.z) + d * r; if (g.Contains(c.x, c.y) && g.Slope(c.x, c.y) < 10f) { far = c; farOk = true; break; } }
            float fallen0 = (float)f.Fallen, packT0 = g.PackedDepth(tp.x, tp.y), looseT0 = g.LooseDepth(tp.x, tp.y), farLoose0 = farOk ? g.LooseDepth(far.x, far.y) : 0f;
            snow.SetWeatherNow(WeatherKind.Snowfall); snow.TimeScale = 60f;
            yield return Measure(o, "snowfall at x60, 8 s", 8f);
            snow.TimeScale = 1f; snow.SetWeatherNow(WeatherKind.Calm); yield return Settle(4f); // let the round robin pass
            float fell = (float)f.Fallen - fallen0;
            Expect(fell > 0f && g.LooseDepth(tp.x, tp.y) > looseT0 && Mathf.Abs(g.PackedDepth(tp.x, tp.y) - packT0) < 0.002f,
                $"snowfall: {fell * 100f:0.00} cm fell; on the track the loose went {looseT0 * 100f:0.00} -> {g.LooseDepth(tp.x, tp.y) * 100f:0.00} cm over a packed floor that stayed {packT0 * 100f:0.00} -> {g.PackedDepth(tp.x, tp.y) * 100f:0.00} cm");
            if (farOk)
            {
                // far away it lags by less than writeStep (the slow pass only writes a cell once it is that far behind), and is exact
                // once the pass (or the window) reaches it
                float lag = farLoose0 + fell - g.LooseDepth(far.x, far.y), dist = Vector2.Distance(far, new Vector2(v.Player.transform.position.x, v.Player.transform.position.z));
                f.CatchUpSome(f.LatticeX * f.LatticeZ, 0f);
                float exact = g.LooseDepth(far.x, far.y) - (farLoose0 + fell);
                Expect(!f.InWindow(far.x, far.y) && lag >= -0.0005f && lag < snow.Settings.drift.writeStep + 0.0005f && Mathf.Abs(exact) < 0.0005f,
                    $"snowfall outside the drift window ({dist:0} m away): lags {lag * 100f:0.00} cm (under the {snow.Settings.drift.writeStep * 100f:0.0} cm write step), caught up exactly when reached ({farLoose0 * 100f:0.00} -> {g.LooseDepth(far.x, far.y) * 100f:0.00} cm)");
            }
            Shot("04_tracks_after_snowfall", On(g, a + new Vector2(2.5f, -6f)) + Vector3.up * 2.2f, On(g, a + new Vector2(0f, 2f)));

            // 5. THE THREE WEATHER PRESETS at x60, with a walk so the window moves
            snow.SetWeatherNow(WeatherKind.Calm); snow.TimeScale = 60f;
            yield return Measure(o, "calm at x60, 6 s", 6f);
            double total0 = f.Total(); float lost0 = f.Drift.LostOffEdge, fallen0b = (float)f.Fallen;
            Shot("05_calm");
            var b0 = On(g, a + new Vector2(0f, 10f)); var b1 = On(g, a + new Vector2(0f, 10f + 45f));
            snow.SetWeatherNow(WeatherKind.Blizzard);
            int moves0 = f.WindowMoves; var from = v.Player.transform.position;
            move.Drive("blizzard walk", new[] { b0, b1 }, true, 60f);
            yield return Measure(o, "blizzard at x60 while walking, 20 s", 20f);
            move.StopDriving(); v.Input.enabled = false;
            float walkedB = Vector3.Distance(from, v.Player.transform.position);
            {
                // the window re-centres once the player leaves its middle half (and stays clamped at the grid's edge), so after the
                // walk it must still hold the player with a quarter of its width (30 m) to spare on every side that is not the grid edge
                var pp = v.Player.transform.position; float dc = g.Cell * f.K, x0 = g.Origin.x + f.WinX0 * dc, z0 = g.Origin.y + f.WinZ0 * dc, x1 = x0 + f.Drift.Nx * dc, z1 = z0 + f.Drift.Nz * dc;
                float margin = Mathf.Min(f.Drift.OpenXMin ? pp.x - x0 : 99f, f.Drift.OpenXMax ? x1 - pp.x : 99f, f.Drift.OpenZMin ? pp.z - z0 : 99f, f.Drift.OpenZMax ? z1 - pp.z : 99f);
                Expect(f.InWindow(pp.x, pp.z) && margin >= f.Drift.Nx * dc / 4f - 1.5f, $"the drift window follows the walk: {walkedB:0} m walked, window moves {f.WindowMoves - moves0}, the player {margin:0} m inside its open edges");
            }
            Shot("06_blizzard");
            yield return Measure(o, "blizzard at x60 standing, 6 s", 6f);
            snow.SetWeatherNow(WeatherKind.Snowfall);
            yield return Measure(o, "snowfall at x60 standing, 6 s", 6f);
            snow.SetWeatherNow(WeatherKind.Calm); snow.TimeScale = 1f; yield return Frames(30);
            while (f.Stepping) yield return null;
            f.CatchUpSome(f.LatticeX * f.LatticeZ, 0f);
            Log($"snow over the whole grid through the storm: {total0 * g.Cell * g.Cell:0} -> {f.Total() * g.Cell * g.Cell:0} m3 (fell {((float)f.Fallen - fallen0b) * 100f:0.00} cm; blown out over open window edges {f.Drift.WentOutOverEdge:0.0}, came in {f.Drift.CameInOverEdge:0.0}, off the grid's edge {f.Drift.LostOffEdge - lost0:0.0} drift-cell m; short {f.Shortfall:0.000})");
            Shot("07_after_the_blizzard_tracks", On(g, a + new Vector2(2.5f, -6f)) + Vector3.up * 2.2f, On(g, a + new Vector2(0f, 2f)));

            {
                var all = new List<float>(DriftFrameMs); all.Sort(); int n = all.Count;
                float p99 = n > 0 ? all[Mathf.Min(n - 1, Mathf.RoundToInt(0.99f * (n - 1)))] : 0f, mx = n > 0 ? all[n - 1] : 0f; int over = 0; foreach (var x in all) if (x >= 2f) over++;
                Expect(n > 0 && p99 < 2f, $"the 60 m drift window spread over frames (budget {snow.Settings.drift.sliceBudgetMs:0.0} ms): {n} game frames measured, drift p99 {p99:0.00} ms, max {mx:0.00} ms, {over} frames at 2 ms or more");
            }

            // 6. DAY AND NIGHT: a 30-minute clock (20 day + 10 night), white day -> dark night, the air cooling into the night
            {
                var clk = o.Clock; var ds = o.DaySettings.clock;
                Expect(clk != null && Mathf.Abs(DayClock.CycleS(ds) - 1800f) < 1f && ds.dayMin == 20f && ds.nightMin == 10f, $"the clock: {ds.dayMin:0} min day + {ds.nightMin:0} min night, starts {ds.startMin:0} min after dawn, {ds.dayC:0} C afternoon .. {ds.nightC:0} C before dawn");
                snow.SetWeatherNow(WeatherKind.Calm); snow.TimeScale = 1f;
                var spot = On(g, a + new Vector2(0f, -14f)); v.Player.Place(spot, 0f); yield return Frames(10);
                clk.Set(10f * 60f); yield return Settle(1.5f);
                float dayAir = snow.Now.AirC, dayFelt = snow.Now.FeltC; var dayFog = RenderSettings.fogColor; float daySun = o.HostObject.GetComponentInChildren<SurvivalLook>().Sun.intensity;
                Shot("08_day_noon"); string dayHud = snow.HudInfo;
                clk.Set(24f * 60f); yield return Settle(1.5f);
                float nightAir = snow.Now.AirC, nightFelt = snow.Now.FeltC; var nightFog = RenderSettings.fogColor;
                Shot("10_night"); string nightHud = snow.HudInfo;
                Expect(dayFog.grayscale > 0.6f && nightFog.grayscale < 0.3f && nightFog.grayscale < dayFog.grayscale - 0.3f,
                    $"light: white day (air colour {dayFog.r:0.00} {dayFog.g:0.00} {dayFog.b:0.00}, sun {daySun:0.00}) -> dark night ({nightFog.r:0.00} {nightFog.g:0.00} {nightFog.b:0.00})");
                Expect(nightAir < dayAir - 5f && nightFelt < dayFelt - 5f && dayHud.Contains("day") && nightHud.Contains("night"),
                    $"the air cools into the night and feeds feels-like: noon air {dayAir:0.0} C (feels {dayFelt:0.0}), 01:00 air {nightAir:0.0} C (feels {nightFelt:0.0}); HUD '{dayHud.Split('\n')[0]}' / '{nightHud.Split('\n')[0]}'");
                clk.Set(18.9f * 60f); yield return Settle(1f); Shot("09_dusk");
                clk.Paused = true; float tPause = clk.T; yield return Settle(1f);
                bool held = Mathf.Abs(clk.T - tPause) < 1e-3f; clk.Paused = false;
                clk.Jump(ds.jumpMin * 60f); bool jumped = Mathf.Abs(clk.T - Mathf.Repeat(tPause + ds.jumpMin * 60f, DayClock.CycleS(ds))) < 0.5f;
                Expect(held && jumped, $"pause holds the clock ({tPause:0} s -> {clk.T:0} s after a jump of {ds.jumpMin:0} min)");

                // the video: a walk from late afternoon through dusk, night and dawn at x60, then CLEAR first light from a ridge (part 6b).
                // A fixed game step per frame (1/30 s, so x60 = 2 game s a frame), however slow the batch render is: 30 fps of game time.
                System.IO.Directory.CreateDirectory(VideoFrames); foreach (var old0 in System.IO.Directory.GetFiles(VideoFrames)) System.IO.File.Delete(old0);
                videoN = 0; captions.Clear(); lastCaption = "";
                clk.Set(17.5f * 60f); snow.SetWeatherNow(WeatherKind.Snowfall);
                v.Player.Place(spot, 0f); yield return Frames(5);
                move.Drive("day and night walk", new[] { spot, On(g, a + new Vector2(0f, 30f)) }, false, 600f);
                float oldCap = Time.captureDeltaTime; Time.captureDeltaTime = 1f / 30f;
                snow.TimeScale = 60f; float give6 = Time.realtimeSinceStartup + 240f; float tEnd = 30.2f * 60f, t0c = clk.T; float gone = 0f, last = clk.T;
                while (gone < tEnd - t0c && Time.realtimeSinceStartup < give6)
                {
                    yield return null;
                    gone += Mathf.Repeat(clk.T - last, DayClock.CycleS(ds)); last = clk.T;
                    Grab($"{clk.Face}  {(clk.Night ? "night" : "day")}   {snow.Weather.Kind.ToString().ToLower()}   air {snow.Now.AirC:0} C   feels like {snow.ShownFeltC:0} C   (time x60)");
                }
                Time.captureDeltaTime = oldCap;
                move.StopDriving(); v.Input.enabled = false; snow.TimeScale = 1f; snow.SetWeatherNow(WeatherKind.Calm);
                Log($"video part 1: {videoN} frames ({gone / 60f:0.0} game min)");
                clk.Restart();
            }

            // 6b. CLEAR (key 8): the coldest weather, a deep blue sky, a low moving sun, orange first and last light with blue shadow,
            // a dark night with stars; the fog far back. Stills from the highest ground: first light, midday, last light, night.
            {
                var clk = o.Clock; var ds = o.DaySettings.clock; var cs = o.DaySettings.clear;
                float day = DayClock.DayS(ds), cyc = DayClock.CycleS(ds), turn = DayClock.TurnS(ds);
                Vector2 best = a; float bh = -1e9f;
                for (float z = g.Origin.y + 20f; z < g.Origin.y + g.SizeZ - 20f; z += 3f)
                    for (float x = g.Origin.x + 20f; x < g.Origin.x + g.SizeX - 20f; x += 3f) { float h = g.GroundHeight(x, z); if (h > bh) { bh = h; best = new Vector2(x, z); } }
                var centre = new Vector2(g.Origin.x + g.SizeX / 2f, g.Origin.y + g.SizeZ / 2f);
                float toCentre = Mathf.Atan2(centre.x - best.x, centre.y - best.y) * Mathf.Rad2Deg;
                var ridge = On(g, best); move.Place(ridge, toCentre); snow.TimeScale = 1f; yield return Settle(1f);
                Log($"the ridge: ({best.x:0}, {best.y:0}) at {bh:0.0} m, the valley {g.SizeX:0} x {g.SizeZ:0} m, looking {toCentre:0} deg to its middle");

                // the air: CLEAR colder than every other weather by day and before dawn; a clear night the coldest of all
                var kinds = new[] { WeatherKind.Calm, WeatherKind.Snowfall, WeatherKind.Blizzard, WeatherKind.Clear };
                var noonA = new float[4]; var dawnA = new float[4];
                foreach (var k in kinds)
                {
                    snow.SetWeatherNow(k);
                    clk.Set(day * ds.warmestAtDay); yield return Frames(3); noonA[(int)k] = snow.Now.AirC;
                    clk.Set(cyc - 1f); yield return Frames(3); dawnA[(int)k] = snow.Now.AirC;
                }
                float othersNoon = Mathf.Min(noonA[0], Mathf.Min(noonA[1], noonA[2])), othersDawn = Mathf.Min(dawnA[0], Mathf.Min(dawnA[1], dawnA[2]));
                Expect(noonA[3] < othersNoon && dawnA[3] < othersDawn - 3f,
                    $"CLEAR is the coldest: afternoon {noonA[3]:0} C (calm {noonA[0]:0}, snowfall {noonA[1]:0}, blizzard {noonA[2]:0}), before dawn {dawnA[3]:0} C (calm {dawnA[0]:0}, snowfall {dawnA[1]:0}, blizzard {dawnA[2]:0})");

                // the four stills, the clock held
                snow.SetWeatherNow(WeatherKind.Clear); clk.Paused = true;
                var cam = o.Valley.Camera.Cam;
                var moments = new[] { ("11_clear_first_light", cyc - turn / 2f + 45f, cs.riseYaw + 180f), ("12_clear_midday", day / 2f - turn / 2f, toCentre),
                                      ("13_clear_last_light", day - turn / 2f - 45f, cs.setYaw + 180f), ("14_clear_night", day + 5f * 60f, toCentre) };
                var got = new ClearLight[4]; var flags = new CameraClearFlags[4]; var fogs = new Color[4]; int mi = 0;
                foreach (var (name, t, yaw) in moments)
                {
                    clk.Set(t); move.Place(ridge, yaw); yield return Settle(2f);
                    got[mi] = o.LastClear; flags[mi] = cam.clearFlags; fogs[mi] = RenderSettings.fogColor;
                    Shot(name);
                    Log($"{name}: {clk.Face}, sun {got[mi].SunDeg:0.0} deg, sun colour {got[mi].SunColor.r:0.00} {got[mi].SunColor.g:0.00} {got[mi].SunColor.b:0.00} x {got[mi].SunIntensity:0.00}, zenith {got[mi].Zenith.r:0.00} {got[mi].Zenith.g:0.00} {got[mi].Zenith.b:0.00}, fog {fogs[mi].r:0.00} {fogs[mi].g:0.00} {fogs[mi].b:0.00} at {RenderSettings.fogStartDistance:0}-{RenderSettings.fogEndDistance:0} m, far clip {cam.farClipPlane:0} m, chunks waiting {o.Valley.Chunks.Waiting}");
                    mi++;
                }
                Expect(flags[1] == CameraClearFlags.Skybox && got[1].Zenith.b > got[1].Zenith.r * 3f && got[1].SunIntensity > 1f && RenderSettings.fogEndDistance > 300f,
                    "CLEAR midday: a deep blue sky, a strong sun, the fog far back");
                Expect(got[0].SunColor.r > got[0].SunColor.b * 1.8f && got[0].Ambient.b > got[0].Ambient.r * 1.15f && got[2].SunColor.r > got[2].SunColor.b * 1.8f,
                    "CLEAR first and last light: an orange sun, blue shadow");
                Expect(ClearLook.Saturation(got[0].Ambient) < 0.32f && ClearLook.Saturation(got[1].Ambient) < 0.32f,
                    $"CLEAR shadow fill a soft grey-blue: saturation first light {ClearLook.Saturation(got[0].Ambient):0.00}, midday {ClearLook.Saturation(got[1].Ambient):0.00} (11 Dec: 0.56, 0.47)");

                // what the longer CLEAR shadows cost: the same midday view rendered at the pipeline's own distance and at CLEAR's
                {
                    clk.Set(moments[1].Item2); move.Place(ridge, toCentre); yield return Settle(1f);
                    var urp = UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline as UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset;
                    float clearD = o.ShadowDistanceNow;
                    Expect(clearD > 100f, $"CLEAR shadow distance {clearD:0} m");
                    if (urp)
                    {
                        float keep = urp.shadowDistance; var keepSplit = urp.cascade4Split; var rt = RenderTexture.GetTemporary(1920, 1080, 24); var oldT = cam.targetTexture; cam.targetTexture = rt;
                        float[] ms = new float[2]; float[] dists = { 50f, clearD };
                        for (int pass = 0; pass < 2; pass++)
                            for (int d = 0; d < 2; d++)
                            {
                                urp.shadowDistance = dists[d]; urp.cascade4Split = ClearLook.Cascade4(new Vector3(0.123f, 0.2926f, 0.536f), 50f, dists[d]);
                                for (int w = 0; w < 5; w++) cam.Render();
                                var sw = System.Diagnostics.Stopwatch.StartNew(); for (int r = 0; r < 40; r++) { cam.Render(); GL.Flush(); } 
                                var tex = new Texture2D(1, 1); RenderTexture.active = rt; tex.ReadPixels(new Rect(0, 0, 1, 1), 0, 0); RenderTexture.active = null; Object.DestroyImmediate(tex); // wait for the GPU
                                sw.Stop(); if (pass == 1) ms[d] = (float)sw.Elapsed.TotalMilliseconds / 40f;
                            }
                        cam.targetTexture = oldT; RenderTexture.ReleaseTemporary(rt); urp.shadowDistance = keep; urp.cascade4Split = keepSplit;
                        Log($"CLEAR shadow cost (1920x1080 midday on the ridge, render + GPU wait): {ms[0]:0.00} ms a frame at 50 m, {ms[1]:0.00} ms at {clearD:0} m");
                    }
                }
                Expect(fogs[3].grayscale < 0.06f && got[3].Stars > 0.9f, $"CLEAR night: dark (air {fogs[3].grayscale:0.000}), stars {got[3].Stars:0.00}");
                clk.Paused = false;

                // the video's second part: CLEAR first light on the ridge at x60
                float oldCap = Time.captureDeltaTime; Time.captureDeltaTime = 1f / 30f; snow.TimeScale = 60f;
                clk.Set(cyc - turn - 20f); move.Place(ridge, cs.riseYaw + 180f); float give6b = Time.realtimeSinceStartup + 180f, t1 = clk.T, gone = 0f, last = t1;
                while (gone < 6f * 60f && Time.realtimeSinceStartup < give6b)
                {
                    yield return null;
                    gone += Mathf.Repeat(clk.T - last, cyc); last = clk.T;
                    Grab($"{clk.Face}  clear, first light   air {snow.Now.AirC:0} C   feels like {snow.ShownFeltC:0} C   (time x60)");
                }
                Time.captureDeltaTime = oldCap; snow.TimeScale = 1f;
                snow.SetWeatherNow(WeatherKind.Calm); yield return Frames(3);
                Expect(cam.clearFlags == CameraClearFlags.SolidColor, "back to calm: the washed-out air colour again, no sky");
                Expect(Mathf.Abs(o.ShadowDistanceNow - 50f) < 0.1f, $"back to calm: the pipeline's own shadow distance again ({o.ShadowDistanceNow:0} m)");
                System.IO.File.WriteAllLines(VideoFrames + "captions.txt", captions);
                Log($"video frames: {videoN} in {VideoFrames} (make the mp4 with tools/anim/make_video.py)");
                clk.Restart();
            }

            // 6b. ENV-ALL: the world reaches every walker. A plain capsule (not the player, its own MoveBody) walks beside the player into
            // a 15 m/s wind, both carrying 20 kg: the same wind, shelter, cold and the same snow/wind/load factors, by the same rule
            {
                var sp = v.StartPoint; float into = snow.WindDeg + 180f; var rot = Quaternion.Euler(0f, into, 0f);
                var spec = move.PlayerBody.Spec.Copy(); spec.name = "ENV-ALL walker";
                var other = move.MakeWalker(spec); var ob = other.GetComponent<MoveBody>();
                float keepAdd = snow.Weather.WindAdd; snow.Weather.WindAdd = 15f - snow.Weather.WindMs + keepAdd;
                move.Place(sp, into); other.Place(sp + rot * new Vector3(2.5f, 0f, 0f), into);
                v.Player.SetLoad(Walkers, 20f); other.SetLoad(Walkers, 20f);
                yield return Frames(5);
                v.Player.Yaw = other.Yaw = into; v.Player.Move = other.Move = new Vector2(0f, 1f);
                WalkerEnv.WorstFeedMs = 0f;
                int n = 0; float pw = 0f, ow = 0f, ps = 0f, os = 0f, pl = 0f, ol = 0f, pe = 0f, oe = 0f, pf = 0f, of = 0f, pv = 0f, ov = 0f; float until = Time.realtimeSinceStartup + 5f;
                while (Time.realtimeSinceStartup < until)
                {
                    yield return null; if (Time.realtimeSinceStartup < until - 4f) continue; // a second to get going
                    n++; pw += move.PlayerBody.WindShare; ow += ob.WindShare; ps += move.PlayerBody.SnowShare; os += ob.SnowShare; pl += move.PlayerBody.LoadShare; ol += ob.LoadShare;
                    pe += v.Player.Env.WindMs; oe += other.Env.WindMs; pf += v.Player.Env.FeltC; of += other.Env.FeltC; pv += v.Player.Speed; ov += other.Speed;
                }
                v.Player.Move = other.Move = Vector2.zero; float k = Mathf.Max(1, n);
                pw /= k; ow /= k; ps /= k; os /= k; pl /= k; ol /= k; pe /= k; oe /= k; pf /= k; of /= k; pv /= k; ov /= k;
                Log($"ENV-ALL over {n} frames, player | capsule: wind at the body {pe:0.0} | {oe:0.0} m/s, felt {pf:0.0} | {of:0.0} C, factors snow x{ps:0.00} | x{os:0.00}, wind x{pw:0.00} | x{ow:0.00}, load x{pl:0.00} | x{ol:0.00}, speed {pv:0.00} | {ov:0.00} m/s");
                Expect(other.Env.Fed && oe > 5f && Mathf.Abs(oe - pe) < 2f && Mathf.Abs(of - pf) < 2f, "ENV-ALL: the capsule is fed the same wind and cold as the player (no hand feeding)");
                Expect(Mathf.Abs(ow - pw) < 0.06f && ow < 0.95f && Mathf.Abs(ol - pl) < 0.01f && ol < 0.95f && Mathf.Abs(os - ps) < 0.15f, "ENV-ALL: the capsule is slowed by the same wind, load and snow factors");
                int bare = 0; foreach (var w in WalkerEnv.All) if (w && w.isActiveAndEnabled && w.Rules == null) bare++;
                Expect(bare == 0 && WalkerEnv.All.Count >= 2, $"ENV-ALL: every walker in the scene walks by the rules ({WalkerEnv.All.Count} walkers, {bare} without)");
                // the cost: feeding one walker, and 50 of them in one frame (what an enemy wave would ask)
                var sw = System.Diagnostics.Stopwatch.StartNew(); for (int r = 0; r < 50; r++) WalkerEnv.Feed(other); sw.Stop();
                float fifty = (float)sw.Elapsed.TotalMilliseconds;
                Log($"ENV-ALL cost: {fifty / 50f:0.000} ms a walker (worst single feed while walking {WalkerEnv.WorstFeedMs:0.000} ms), 50 walkers {fifty:0.00} ms a frame");
                v.Player.SetLoad(Walkers, 0f); snow.Weather.WindAdd = keepAdd; Object.Destroy(other.gameObject); yield return Frames(2);
            }

            // 7. THE DEBUG SAVE (F5 / F9): the grid's changes and the snow layer come back exactly
            {
                string path = System.IO.Path.Combine(Application.temporaryCachePath, "one_check.sav");
                var looseS = (float[])g.LooseLayer.Clone(); var packedS = (float[])g.PackedLayer.Clone(); float gr0 = g.GroundHeight(L.x, L.y); var pos0 = v.Player.transform.position;
                string said = o.SaveDebug(path);
                f.Scoop(a.x, a.y, 1.5f, 0.8f); g.ChangeGround(g.Nx / 2, g.Nz / 2, -0.4f); v.Player.Place(pos0 + new Vector3(5f, 0f, 5f), 0f);
                string back = o.LoadDebug(path); yield return Frames(3);
                int diff = 0; for (int n = 0; n < looseS.Length; n++) if (looseS[n] != g.LooseLayer[n] || packedS[n] != g.PackedLayer[n]) diff++;
                Expect(diff == 0 && Mathf.Abs(g.GroundHeight(L.x, L.y) - gr0) < 1e-5f && g.EditAt(g.Nx / 2, g.Nz / 2).Ground == 0f && Vector3.Distance(v.Player.transform.position, pos0) < 0.3f,
                    $"debug save: '{said}', changed the snow, the ground and the player, '{back}': {diff} snow points differ, the dug pit {gr0:0.00} m kept, the player back");
            }


            // 8. START OVER (R): a fresh valley, every rig rebinds
            float bound0 = move.BoundAt; o.StartOver();
            give = Time.realtimeSinceStartup + 60f; while ((move.BoundAt == bound0 || !o.Ready) && Time.realtimeSinceStartup < give) yield return null;
            yield return Frames(10);
            Expect(o.Ready && dig.Ops.Count == 0 && move.Prints.PressedPoints == 0 && v.Ground != g, $"start over: a fresh valley (swings {dig.Ops.Count}, footprint points {move.Prints.PressedPoints})");

            // ---- Play twice: a clean start ----
            replay = true; EditorApplication.isPlaying = false;
            yield return Run();
        }

        static IEnumerator Second(OneRig o)
        {
            yield return Frames(10);
            var g = o.Valley.Ground; double packed = 0; var gen = g.BasePackedLayer; for (int n = 0; n < gen.Length; n++) packed += System.Math.Abs(g.PackedLayer[n] - gen[n]); // pressed snow over the born crust
            Expect(o.Dig.Ops.Count == 0 && o.Move.Prints.PressedPoints == 0 && packed == 0 && o.Snow.Weather.Kind == o.Snow.Settings.weather.start,
                $"second Play starts clean (swings {o.Dig.Ops.Count}, footprint points {o.Move.Prints.PressedPoints}, packed {packed:0.000}, weather {o.Snow.Weather.Kind})");
            EditorApplication.isPlaying = false;
            EditorApplication.delayCall += () => Done(0);
        }
    }
}
