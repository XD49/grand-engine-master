using System.Collections;
using System.Collections.Generic;
using GE.Survival.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.Snow.EditorTools
{
    // S0-SNOW tools. Batch (call Unity.exe directly, no -quit; the check exits by itself):
    //   -executeMethod GE.Survival.Snow.EditorTools.SnowSceneTools.MakeAssets   settings, materials, scene Survival_Snow
    //   -executeMethod GE.Survival.Snow.EditorTools.SnowSceneTools.Check        readings, tracks, shovel, fire, a blizzard drift, stills, Play twice
    // Every line logged starts SNOW.
    public static class SnowSceneTools
    {
        const string Root = "Assets/_Survival";
        public const string ScenePath = Root + "/Scenes/Survival_Snow.unity";
        const string Dir = Root + "/Snow/Settings";
        const string SettingsPath = Dir + "/SnowTestSettings.asset", ValleyPath = Dir + "/SnowValleySettings.asset";
        const string PropMat = Dir + "/SnowProp.mat", FlakeMat = Dir + "/SnowFlake.mat";
        const string CoreValley = Root + "/Settings/ValleySettings.asset";
        const string Stills = "../reports/playtest/2026-12-10_s0snow/";

        [MenuItem("Survival/Make S0-SNOW assets and scene")]
        public static void MakeAssets()
        {
            if (!AssetDatabase.IsValidFolder(Dir)) AssetDatabase.CreateFolder(Root + "/Snow", "Settings");
            var pm = AssetDatabase.LoadAssetAtPath<Material>(PropMat);
            if (!pm) { pm = new Material(Shader.Find("Universal Render Pipeline/Lit")); pm.SetColor("_BaseColor", new Color(0.45f, 0.45f, 0.46f)); pm.SetFloat("_Smoothness", 0.08f); AssetDatabase.CreateAsset(pm, PropMat); }
            var fm = AssetDatabase.LoadAssetAtPath<Material>(FlakeMat);
            if (!fm)
            {
                fm = new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
                fm.SetFloat("_Surface", 1f); fm.SetFloat("_Blend", 0f); fm.SetOverrideTag("RenderType", "Transparent"); fm.renderQueue = 3000;
                fm.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha); fm.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha); fm.SetInt("_ZWrite", 0);
                fm.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                AssetDatabase.CreateAsset(fm, FlakeMat);
            }
            var s = AssetDatabase.LoadAssetAtPath<SnowTestSettings>(SettingsPath);
            if (!s) { s = ScriptableObject.CreateInstance<SnowTestSettings>(); AssetDatabase.CreateAsset(s, SettingsPath); }
            s.propMaterial = pm; s.flakeMaterial = fm; EditorUtility.SetDirty(s);
            // our own copy of the core valley settings, so tuning this test never changes the others' scenes
            var vs = AssetDatabase.LoadAssetAtPath<ValleySettings>(ValleyPath);
            if (!vs) { vs = Object.Instantiate(AssetDatabase.LoadAssetAtPath<ValleySettings>(CoreValley)); AssetDatabase.CreateAsset(vs, ValleyPath); }
            AssetDatabase.SaveAssets();

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var valley = new GameObject("SurvivalValley").AddComponent<SurvivalValley>(); valley.EditorSetSettings(vs);
            var rig = new GameObject("SnowRig").AddComponent<SnowRig>(); rig.EditorSet(s, valley);
            EditorUtility.SetDirty(valley); EditorUtility.SetDirty(rig); EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log("SNOW assets and scene written: " + ScenePath);
        }

        // ---------------- the batch Play check ----------------
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running, replay; static int errors, play; static string firstError = "";
        static double t0; static readonly List<string> results = new List<string>(); static double firstTotal;

        // SNOW-UI-1: the HUD only (stills in the open, behind the wall, in calm; how often the shown number changes while walking)
        [MenuItem("GE/Snow/Check HUD (SNOW-UI-1)")]
        public static void CheckHud() { hudOnly = true; stills = HudStills; Check(); }
        static bool hudOnly; static string stills = Stills;
        const string HudStills = "../reports/playtest/2026-12-10_snowui/";

        public static void Check()
        {
            running = true; errors = 0; firstError = ""; replay = false; play = 0; results.Clear();
            System.IO.Directory.CreateDirectory(stills);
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
            foreach (var r in results) Debug.Log("SNOW result " + r);
            Debug.Log($"SNOW errors logged: {errors}" + (errors > 0 ? " (first: " + firstError + ")" : ""));
            Debug.Log(code == 0 && errors == 0 ? "SNOW CHECK PASSED" : "SNOW CHECK FAILED");
            if (hudOnly) System.IO.File.WriteAllLines(stills + "numbers.txt", results);
            hudOnly = false; stills = Stills;
            if (Application.isBatchMode) EditorApplication.Exit(code == 0 && errors == 0 ? 0 : 1); else EditorApplication.isPlaying = false; // from an open editor: stop Play, keep the editor
        }
        static void Fail(string why) { Debug.Log("SNOW FAILED: " + why); Done(1); }
        static void Log(string s) { results.Add(s); Debug.Log("SNOW " + s); }

        static void Step()
        {
            if (!running) return;
            if (EditorApplication.timeSinceStartup - t0 > 1500) { Fail("timeout"); return; }
            if (!EditorApplication.isPlaying) { if (replay) { replay = false; EditorApplication.isPlaying = true; } return; }
            if (jobs.Count == 0) return;
            try { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) jobs.Push(inner); } else jobs.Pop(); }
            catch (System.Exception e) { Fail("exception: " + e); }
        }

        static SurvivalValley V => Object.FindAnyObjectByType<SurvivalValley>();
        static SnowRig R => Object.FindAnyObjectByType<SnowRig>();
        static IEnumerator Frames(int n) { for (int k = 0; k < n; k++) yield return null; }
        static Vector3 W(GroundData g, Vector2 xz) => new Vector3(xz.x, g.SurfaceHeight(xz.x, xz.y), xz.y);
        static float YawTo(Vector3 a, Vector3 b) => Mathf.Atan2(b.x - a.x, b.z - a.z) * Mathf.Rad2Deg;

        static IEnumerator Stand(Vector3 at, float yaw, float pitch = 12f)
        {
            var v = V; v.Player.Place(at, yaw); v.Camera.ResetView(yaw); v.Camera.Pitch = pitch;
            yield return Frames(3);
        }

        static void Shot(string name, Vector3? at = null, Vector3? lookAt = null)
        {
            var v = V; var cam = v.Camera.Cam;
            if (at.HasValue) { v.Camera.enabled = false; cam.transform.position = at.Value; cam.transform.LookAt(lookAt.Value); }
            else v.Camera.SendMessage("LateUpdate");
            const int Wd = 1280, Ht = 720;
            var rt = RenderTexture.GetTemporary(Wd, Ht, 24); var old = cam.targetTexture; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt;
            var tex = new Texture2D(Wd, Ht, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, Wd, Ht), 0, 0); tex.Apply();
            RenderTexture.active = null; cam.targetTexture = old; RenderTexture.ReleaseTemporary(rt);
            System.IO.File.WriteAllBytes(stills + name + ".png", tex.EncodeToPNG()); Object.DestroyImmediate(tex);
            v.Camera.enabled = true;
            Debug.Log($"SNOW still {name}");
        }

        static string Read(SnowRig r, string where, Vector3 feet)
        {
            var x = r.ReadingAt(feet);
            return $"{where}: feels {x.FeltC:0.0} (air {x.AirC:0.0}, wind {x.WindMs:0.0} m/s, chill -{x.ChillC:0.0}, shelter {x.Shelter * 100f:0}%, fire +{x.HeatC:0.0}) at y {feet.y:0.0}";
        }

        // mean live depth in a box around a point
        static IEnumerator Settle(float seconds) { float until = Time.realtimeSinceStartup + seconds; while (Time.realtimeSinceStartup < until) yield return null; }
        static void HudLog(SnowRig r, string where) => Log($"{where} | HUD: '{r.HudBig}' | signs: '{r.HudSigns}' | info: '{r.HudInfo.Replace('\n', '/')}' | raw now {r.Now.FeltC:0.0}, open wind {r.Now.OpenWindMs:0.0}, wind here {r.Now.WindMs:0.0} m/s, shelter {r.Now.Shelter * 100f:0}%");
        static IEnumerator HudCheck(SnowRig r, SurvivalValley v, Vector3 floor, Vector3 lee, Vector3 down)
        {
            float across = Mathf.Atan2(down.x, down.z) * Mathf.Rad2Deg + 90f; float wait = r.Settings.hud.averageSeconds + 1f;
            r.SetWeatherNow(WeatherKind.Blizzard); yield return Stand(floor, across); yield return Settle(wait);
            HudLog(r, "blizzard, open floor"); Shot("1_blizzard_open");
            yield return Stand(lee, across + 180f); yield return Settle(wait);
            HudLog(r, "blizzard, behind the wall"); Shot("2_blizzard_behind_the_wall");
            // walk out of the lee across the wind: how often does the shown number change, against the raw one?
            int rawFlips = 0, shownFlips = 0, lastRaw = int.MinValue, lastShown = int.MinValue; float until = Time.realtimeSinceStartup + 8f;
            yield return Stand(lee, across); v.Player.Move = Vector2.up;
            while (Time.realtimeSinceStartup < until)
            {
                int raw = Mathf.RoundToInt(r.Now.FeltC); string big = r.HudBig; int i0 = big.IndexOf("like ") + 5, i1 = big.IndexOf('°');
                int shown = i1 > i0 ? int.Parse(big.Substring(i0, i1 - i0).Replace("−", "-")) : 0;
                if (lastRaw != int.MinValue && raw != lastRaw) rawFlips++; if (lastShown != int.MinValue && shown != lastShown) shownFlips++;
                lastRaw = raw; lastShown = shown; yield return null;
            }
            v.Player.Move = Vector2.zero;
            Log($"walking 8 s out of the lee across the blizzard: the raw whole degree changed {rawFlips} times, the shown one {shownFlips} times (average {r.Settings.hud.averageSeconds:0.#} s, hold {r.Settings.hud.holdBand:0.##})");
            yield return Settle(1f); HudLog(r, "blizzard, after the walk"); Shot("3_blizzard_after_walk");
            r.SetWeatherNow(WeatherKind.Calm); yield return Stand(lee, across + 180f); yield return Settle(wait);
            HudLog(r, "calm, behind the wall"); Shot("4_calm_behind_the_wall");
            r.SetWeatherNow(WeatherKind.Snowfall); yield return Stand(floor, across); yield return Settle(wait);
            HudLog(r, "snowfall, open floor"); Shot("5_snowfall_open");
        }

        static float Mean(SnowField f, Vector3 c, float half)
        {
            var g = f.Data; float s = 0f; int n = 0;
            for (float z = c.z - half; z <= c.z + half + 1e-3f; z += g.Cell) for (float x = c.x - half; x <= c.x + half + 1e-3f; x += g.Cell) { s += f.DepthAt(x, z); n++; }
            return s / Mathf.Max(1, n);
        }

        static IEnumerator Run()
        {
            float give = Time.realtimeSinceStartup + 60f;
            while ((V == null || !V.Ready || R == null || R.Field == null) && Time.realtimeSinceStartup < give) yield return null;
            var v = V; var r = R; if (v == null || r == null || r.Field == null) { Fail("scene never got ready"); yield break; }
            play++;
            if (play == 2) { Second(r); yield break; }
            yield return Frames(5);
            r.InputOn = false; v.Input.enabled = false;
            var g = v.Ground; var gen = v.Gen; var S = v.StartPoint; var f = r.Field; var st = r.Settings;
            firstTotal = f.Total();
            Log($"ready: {g.Nx}x{g.Nz} points, drift grid {f.Drift.Nx}x{f.Drift.Nz} at {f.Drift.Cell} m, snow total {firstTotal:0} m (sum of depths), wind toward {r.WindDeg:0} deg");

            // the places the number is read
            var wallC = new Vector3(S.x, 0f, S.z + st.wall.ahead);
            var down = new Vector3(r.WindToward.x, 0f, r.WindToward.y);
            Vector3 P(Vector3 xz) => W(g, new Vector2(xz.x, xz.z));
            var floor = P(new Vector3(gen.Centre(S.z + 60f), 0f, S.z + 60f));
            var lee = P(wallC + down * 1.6f);
            var windward = P(wallC - down * 1.6f);
            var rimXZ = gen.AtGentle(gen.GentleWidth(S.z + 60f) + 3f, S.z + 60f); var rim = P(new Vector3(rimXZ.x, 0f, rimXZ.y));
            var fire = r.FirePos; var byFire = P(fire + Vector3.right * 1.5f);
            Log($"places: floor {floor:0.0}, rim {rim:0.0}, wall {wallC:0.0} (lee {lee:0.0}, windward {windward:0.0}), fire {fire:0.0}");
            if (hudOnly) { yield return HudCheck(r, v, floor, lee, down); Done(0); yield break; }

            foreach (var k in new[] { WeatherKind.Calm, WeatherKind.Snowfall, WeatherKind.Blizzard })
            {
                r.SetWeatherNow(k); yield return Frames(2);
                Log($"[{k}] " + Read(r, "floor", floor)); Log($"[{k}] " + Read(r, "rim", rim)); Log($"[{k}] " + Read(r, "behind the wall", lee));
                Log($"[{k}] " + Read(r, "in front of the wall", windward)); Log($"[{k}] " + Read(r, "by the fire 1.5 m", byFire));
            }

            // ---- calm: stills of the start, the HUD by the fire ----
            r.SetWeatherNow(WeatherKind.Calm);
            yield return Stand(byFire, YawTo(byFire, fire) + 25f); yield return Frames(30);
            Shot("01_calm_by_the_fire_hud");

            // ---- tracks: walk 8 s on the floor ----
            r.SetWeatherNow(WeatherKind.Calm);
            var walkFrom = P(new Vector3(gen.Centre(S.z + 30f) - 6f, 0f, S.z + 30f));
            var before = (float[])f.Depth.Clone();
            yield return Stand(walkFrom, 0f);
            int fp0 = r.Footprints; v.Player.Move = new Vector2(0f, 1f); v.Player.Yaw = 0f;
            float until = Time.time + 8f; while (Time.time < until) yield return null;
            v.Player.Move = Vector2.zero; yield return Frames(10);
            float deepest = 0f, avgBefore = 0f; int cnt = 0;
            for (int n = 0; n < before.Length; n++) { float d = before[n] - f.Depth[n]; if (d > 0.005f) { deepest = Mathf.Max(deepest, d); avgBefore += before[n]; cnt++; } }
            var walkTo = v.Player.transform.position;
            Log($"tracks: walked {Vector3.Distance(walkFrom, walkTo):0.0} m, {r.Footprints - fp0} footprints, {cnt} points pressed, deepest {deepest * 100f:0} cm into snow {avgBefore / Mathf.Max(1, cnt) * 100f:0} cm deep");
            var mid = (walkFrom + walkTo) * 0.5f;
            Shot("02_tracks_calm", mid + new Vector3(3.5f, 2.6f, -4.5f), mid + Vector3.forward * 1.5f);
            var trackProbe = mid; float trackPress = Mean(f, trackProbe, 0.25f), trackSide = Mean(f, trackProbe + Vector3.right * 1.2f, 0.25f);

            // ---- the shovel: 4 scoops on the floor ----
            var dig = P(new Vector3(gen.Centre(S.z + 45f) + 4f, 0f, S.z + 45f));
            yield return Stand(dig, 0f); yield return Frames(3);
            float atFeet0 = f.DepthAt(dig.x, dig.z); var pileAt = dig + v.Player.transform.right * st.shovel.pileDistance; float pile0 = f.DepthAt(pileAt.x, pileAt.z);
            double tot0 = f.Total();
            for (int k = 0; k < 4; k++) { r.Scoop(); yield return Frames(2); }
            Log($"shovel: 4 scoops, snow at the feet {atFeet0 * 100f:0} -> {f.DepthAt(dig.x, dig.z) * 100f:0} cm, pile {pile0 * 100f:0} -> {f.DepthAt(pileAt.x, pileAt.z) * 100f:0} cm, total kept {f.Total() / tot0 * 100.0:0.00}%");
            yield return Stand(dig + Vector3.back * 2.5f + Vector3.left * 1.2f, 20f, 30f); yield return Frames(5);
            Shot("03_shovel_pit_and_pile");

            // ---- the fire: 30 game minutes of calm ----
            float r0 = Felt.MeltRadius(st.fire, r.BurnSeconds);
            for (int k = 0; k < 30; k++) r.StepSnow(60f);
            yield return Frames(3);
            float rr = Felt.MeltRadius(st.fire, r.BurnSeconds);
            Log($"fire: after {r.BurnSeconds / 60f:0} game min the melt ring is {r0:0.0} -> {rr:0.0} m; snow at the fire {f.DepthAt(fire.x, fire.z) * 100f:0} cm, at 1 m {f.DepthAt(fire.x + 1f, fire.z) * 100f:0}, 2 m {f.DepthAt(fire.x + 2f, fire.z) * 100f:0}, 3 m {f.DepthAt(fire.x + 3f, fire.z) * 100f:0}, 5 m {f.DepthAt(fire.x + 5f, fire.z) * 100f:0} cm");
            Shot("04_fire_melt_ring", fire + new Vector3(-3.2f, 3.4f, -4.2f), fire);

            // ---- the blizzard: one game hour of drift, stepped by hand ----
            float lee1 = Mean(f, P(wallC + down * 1.5f), 0.5f), lee4 = Mean(f, P(wallC + down * 4f), 0.5f), lee8 = Mean(f, P(wallC + down * 8f), 0.5f);
            float wind1 = Mean(f, P(wallC - down * 1.5f), 0.5f), open0 = Mean(f, floor, 2f);
            double total0 = f.Total();
            r.SetWeatherNow(WeatherKind.Blizzard);
            float worst = 0f, sum = 0f;
            for (int k = 0; k < 60; k++) { r.StepSnow(60f); worst = Mathf.Max(worst, r.LastStepMs); sum += r.LastStepMs; if (k % 6 == 5) yield return null; }
            f.WriteAll(0.002f); yield return Frames(3);
            Log($"blizzard drift, 1 game hour (60 steps of 60 s): one step {sum / 60f:0.0} ms mean, {worst:0.0} ms worst");
            Log($"  behind the wall: 1.5 m {lee1 * 100f:0} -> {Mean(f, P(wallC + down * 1.5f), 0.5f) * 100f:0} cm, 4 m {lee4 * 100f:0} -> {Mean(f, P(wallC + down * 4f), 0.5f) * 100f:0}, 8 m {lee8 * 100f:0} -> {Mean(f, P(wallC + down * 8f), 0.5f) * 100f:0}");
            Log($"  in front of the wall 1.5 m {wind1 * 100f:0} -> {Mean(f, P(wallC - down * 1.5f), 0.5f) * 100f:0} cm; open floor {open0 * 100f:0} -> {Mean(f, floor, 2f) * 100f:0} cm; total {total0:0} -> {f.Total():0} (fell {st.weather.blizzard.fallCmPerHour:0} cm/h), blown off the edge {f.Drift.LostOffEdge:0}");
            Log($"  the track: pressed {trackPress * 100f:0} cm vs beside {trackSide * 100f:0} -> pressed {Mean(f, trackProbe, 0.25f) * 100f:0} vs beside {Mean(f, trackProbe + Vector3.right * 1.2f, 0.25f) * 100f:0}");
            // the steep side: windward faces scoured?
            Scour(f, g, gen, r);
            Shot("05_drift_behind_the_wall", P(wallC + down * 9f) + new Vector3(0f, 3f, -7f), P(wallC + down * 1.5f));
            Shot("06_drift_wall_from_the_side", P(wallC) + new Vector3(0f, 2.5f, -9f) + down * 2f, P(wallC + down * 2f));

            // ---- blizzard, live (the real Update at x60 for 10 real s): the frame cost ----
            r.TimeScale = 60f; r.ResetWorst();
            yield return Stand(P(wallC + down * 1.2f + Vector3.forward * 1.5f), YawTo(lee, wallC) + 180f);
            var ft = new List<float>(); until = Time.realtimeSinceStartup + 10f;
            while (Time.realtimeSinceStartup < until) { ft.Add(Time.unscaledDeltaTime * 1000f); yield return null; }
            ft.Sort();
            Log($"blizzard live at x60, 10 s: {ft.Count} frames, frame p50 {ft[ft.Count / 2]:0.0} ms, p99 {ft[(int)(ft.Count * 0.99f)]:0.0} ms, max {ft[ft.Count - 1]:0.0} ms; worst drift step {r.WorstStepMs:0.0} ms; chunk rebuilds {v.Chunks.Rebuilds}");
            Log("[blizzard, player behind the wall] " + Read(r, "here", v.Player.transform.position));
            Shot("07_blizzard_behind_the_wall_hud");
            yield return Stand(floor, 90f); yield return Frames(20);
            Log("[blizzard, open floor] " + Read(r, "here", v.Player.transform.position));
            Shot("08_blizzard_open_floor_hud");
            yield return Stand(rim, YawTo(rim, floor)); yield return Frames(20);
            Shot("09_blizzard_rim_hud");
            r.SetWeatherNow(WeatherKind.Calm); yield return Frames(20);
            yield return Stand(byFire, YawTo(byFire, fire) + 25f); yield return Frames(20);
            Shot("10_after_the_blizzard_by_the_fire");

            // ---- Play twice: the same snow ----
            replay = true; EditorApplication.isPlaying = false;
            yield return Run();
        }

        static void Scour(SnowField f, GroundData g, ValleyGen gen, SnowRig r)
        {
            // along the valley at mid length, the snow on slopes facing the wind against slopes facing away (generated vs now)
            double faceWind = 0, faceWind0 = 0, faceLee = 0, faceLee0 = 0; int nw = 0, nl = 0; var dir = r.WindToward;
            for (int j = 0; j < g.Nz; j += 3) for (int i = 0; i < g.Nx; i += 3)
            {
                float x = g.Origin.x + i * g.Cell, z = g.Origin.y + j * g.Cell;
                var nrm = g.SurfaceNormal(x, z); float slope = Mathf.Acos(Mathf.Clamp01(nrm.y)) * Mathf.Rad2Deg;
                if (slope < 8f || slope > 40f) continue;
                float facing = -(nrm.x * dir.x + nrm.z * dir.y) / Mathf.Max(1e-4f, new Vector2(nrm.x, nrm.z).magnitude); // +1 = faces the wind
                int n = g.Index(i, j);
                if (facing > 0.5f) { faceWind += f.Depth[n]; faceWind0 += g.BaseSnowAt(i, j); nw++; }
                else if (facing < -0.5f) { faceLee += f.Depth[n]; faceLee0 += g.BaseSnowAt(i, j); nl++; }
            }
            Log($"  slopes 8..40 deg facing the wind ({nw} points): {faceWind0 / Mathf.Max(1, nw) * 100:0} -> {faceWind / Mathf.Max(1, nw) * 100:0} cm; facing away ({nl}): {faceLee0 / Mathf.Max(1, nl) * 100:0} -> {faceLee / Mathf.Max(1, nl) * 100:0} cm");
        }

        static void Second(SnowRig r)
        {
            double t = r.Field.Total();
            Log($"Play twice: snow total {firstTotal:0.000} then {t:0.000} " + (System.Math.Abs(t - firstTotal) < 1e-3 ? "(same)" : "(DIFFERENT)"));
            if (System.Math.Abs(t - firstTotal) >= 1e-3) { Fail("Play twice gave different snow"); return; }
            EditorApplication.isPlaying = false;
            EditorApplication.delayCall += () => Done(0);
        }
    }
}
