using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.One;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace GE.Survival.ClothBlow.EditorTools
{
    // CLOTH-WIND-1. Setup (batch, -quit): -executeMethod GE.Survival.ClothBlow.EditorTools.ClothWindTools.Setup
    // The gate, in a window: ...ClothWindTools.Gate: three winds, stills from his eyes at 10 and 60 m, frames for a clip, the cost.
    public static class ClothWindTools
    {
        const string Root = "Assets/_Survival/ClothWind", Res = Root + "/Resources/ClothWind", Scene = "Assets/_Survival/LoopScene/Scenes/Survival_Loop.unity", PlayKey = "GE.ClothBench.PlayOn";
        static string Out => Path.GetFullPath(Path.Combine(Application.dataPath, "../../reports/loop/cloth_wind/"));
        static string Clip => Path.GetFullPath(Path.Combine(Application.dataPath, "../Logs/cloth_clip/"));

        public static void Setup()
        {
            var ti = (TextureImporter)AssetImporter.GetAtPath(Res + "/Cloth_Torn_B.png"); ti.sRGBTexture = true; ti.alphaIsTransparency = true; ti.mipmapEnabled = true; ti.mipMapsPreserveCoverage = true; ti.alphaTestReferenceValue = 0.5f; ti.wrapMode = TextureWrapMode.Clamp; ti.anisoLevel = 4; ti.SaveAndReimport();
            var mi = (ModelImporter)AssetImporter.GetAtPath(Res + "/Cloth_Wind_S.fbx"); mi.materialImportMode = ModelImporterMaterialImportMode.None; mi.importAnimation = false; mi.importCameras = mi.importLights = false; mi.isReadable = false; mi.meshCompression = ModelImporterMeshCompression.Off; mi.SaveAndReimport();
            var m = AssetDatabase.LoadAssetAtPath<Material>(Res + "/ClothWind.mat"); var sh = AssetDatabase.LoadAssetAtPath<Shader>(Root + "/ClothWind.shader"); if (!m) { m = new Material(sh); AssetDatabase.CreateAsset(m, Res + "/ClothWind.mat"); }
            m.shader = sh; m.SetTexture("_Colour", AssetDatabase.LoadAssetAtPath<Texture2D>(Res + "/Cloth_Torn_B.png")); m.SetFloat("_Cut", 0.5f); m.SetFloat("_DropM", 6.394f); EditorUtility.SetDirty(m); AssetDatabase.SaveAssets();
            var me = AssetDatabase.LoadAllAssetsAtPath(Res + "/Cloth_Wind_S.fbx").OfType<Mesh>().First(); Debug.Log($"CLOTH setup: {me.name}, {me.triangles.Length / 3} triangles, {me.vertexCount} points, box {me.bounds.min} to {me.bounds.max}, colours {me.colors.Length}, red {me.colors.Min(c => c.r):0.00} to {me.colors.Max(c => c.r):0.00}; shader errors {ShaderUtil.ShaderHasError(sh)}");
        }

        [MenuItem("GE/Play the cloth bench", priority = -60)]
        public static void Play()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (EditorSceneManager.GetActiveScene().path != Scene) { if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return; EditorSceneManager.OpenScene(Scene); }
            SessionState.SetBool(PlayKey, true); ClothWindBench.PlayOn = true; EditorApplication.EnterPlaymode();
        }
        [InitializeOnLoadMethod]
        static void HookPlay()
        {
            if (SessionState.GetBool(PlayKey, false) && EditorApplication.isPlayingOrWillChangePlaymode) ClothWindBench.PlayOn = true;
            EditorApplication.playModeStateChanged += st => { if (st == PlayModeStateChange.EnteredEditMode && SessionState.GetBool(PlayKey, false)) { ClothWindBench.PlayOn = false; SessionState.SetBool(PlayKey, false); } };
        }

        // ---- the gate
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static readonly List<string> fails = new List<string>(); static double t0; static int errors; static string first = "";
        static void Log(string s) => Debug.Log("CLOTH " + s);
        static void Check(bool ok, string s) { Log((ok ? "ok: " : "NOT: ") + s); if (!ok) fails.Add(s); }
        static void OnLog(string c, string st, LogType t) { if (t == LogType.Error || t == LogType.Exception || t == LogType.Assert) { errors++; if (first == "") first = c; } }
        public static void Gate()
        {
            fails.Clear(); errors = 0; first = ""; play = 1; between = false; File.Delete(ClothWindBench.GateTune); Application.logMessageReceived += OnLog; ClothWindBench.ForceOn = true; Directory.CreateDirectory(Out); if (Directory.Exists(Clip)) Directory.Delete(Clip, true); Directory.CreateDirectory(Clip);
            EditorSceneManager.OpenScene(Scene); jobs.Clear(); jobs.Push(Run()); t0 = EditorApplication.timeSinceStartup; EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void Step()
        {
            if (EditorApplication.timeSinceStartup - t0 > 1500) { fails.Add("timeout"); End(); return; }
            if (between) { if (!EditorApplication.isPlayingOrWillChangePlaymode) { between = false; jobs.Push(Again()); EditorApplication.isPlaying = true; } return; }
            if (!EditorApplication.isPlaying) return; if (jobs.Count == 0) { if (play == 1 && fails.Count == 0) { play = 2; between = true; EditorApplication.isPlaying = false; } else End(); return; }
            try { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator i) jobs.Push(i); } else jobs.Pop(); } catch (System.Exception e) { Debug.LogException(e); fails.Add("exception"); End(); }
        }
        static void End()
        {
            EditorApplication.update -= Step; Application.logMessageReceived -= OnLog; ClothWindBench.ForceOn = false; Log($"errors logged: {errors} {first}"); foreach (var f in fails) Log("FAIL " + f);
            Log(fails.Count == 0 && errors == 0 ? "GATE PASSED" : "GATE FAILED"); EditorApplication.Exit(fails.Count == 0 && errors == 0 ? 0 : 1);
        }
        static int play; static bool between;
        // the second Play in the same Unity: the bench comes up again, and a number moved on the panel in Play 1 is still there
        static IEnumerator Again()
        {
            float t = Time.realtimeSinceStartup; ClothWindBench b = null; while (((b = ClothWindBench.I) == null || !b.Cloth) && Time.realtimeSinceStartup - t < 240f) yield return null;
            Check(b && b.Cloth, "Play 2 in the same Unity: the cloth stands again"); if (!b || !b.Cloth) yield break; Time.captureFramerate = 30; yield return Seconds(3f);
            Check(Object.FindObjectsByType<ClothWindBench>(FindObjectsSortMode.None).Length == 1 && b.WindSet < 0f && b.Cloth.WindMs > 0.1f, $"Play 2: one bench, the game's own wind again ({b.Cloth.WindMs:0.00} m/s)");
            Check(Mathf.Abs(ClothWind.S.leanK - 0.4f) < 1e-3f && Mathf.Abs(ClothWind.S.swayRad - new ClothWindSettings().swayRad) < 1e-4f, $"Play 2: the moved number is kept (lean {ClothWind.S.leanK:0.00}), the others are the built-in ones"); File.Delete(ClothWindBench.GateTune); Time.captureFramerate = 0;
        }
        static IEnumerator Frames(int n) { for (int i = 0; i < n; i++) yield return null; }
        static IEnumerator Seconds(float s) { float t = Time.time + s; while (Time.time < t) yield return null; }
        static Camera cam;
        static Texture2D Pic(Vector3 at, Vector3 look, int w = 1280, int h = 720)
        {
            cam.transform.position = at; cam.transform.LookAt(look); var rt = RenderTexture.GetTemporary(w, h, 24); var old = cam.targetTexture; int mask = cam.cullingMask; cam.targetTexture = rt; cam.cullingMask &= ~(1 << 5); cam.Render(); cam.cullingMask = mask; cam.targetTexture = old;
            RenderTexture.active = rt; var t = new Texture2D(w, h, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, w, h), 0, 0); t.Apply(); RenderTexture.active = null; RenderTexture.ReleaseTemporary(rt); return t;
        }
        static void Save(string name, Vector3 at, Vector3 look) { var t = Pic(at, look); File.WriteAllBytes(Out + name + ".png", t.EncodeToPNG()); Object.DestroyImmediate(t); Log($"still cloth_wind/{name}"); }
        // where the cloth is in a picture from the side: the pixels that change when it is hidden; x and y of their middle, 0..1
        static Vector2 Middle(Vector3 at, Vector3 look, Renderer r, out float share, out float farX)
        {
            var a = Pic(at, look, 640, 360); r.enabled = false; var b = Pic(at, look, 640, 360); r.enabled = true; var pa = a.GetPixels32(); var pb = b.GetPixels32(); double x = 0, y = 0; int n = 0; var xs = new List<int>();
            for (int i = 0; i < pa.Length; i++) if (Mathf.Abs(pa[i].r - pb[i].r) + Mathf.Abs(pa[i].g - pb[i].g) + Mathf.Abs(pa[i].b - pb[i].b) > 24) { x += i % 640; y += i / 640; n++; xs.Add(i % 640); }
            Object.DestroyImmediate(a); Object.DestroyImmediate(b); share = n / (640f * 360f); xs.Sort(); farX = n == 0 ? 0f : xs[(int)(n * 0.98f)] / 640f; return n == 0 ? Vector2.zero : new Vector2((float)(x / n) / 640f, (float)(y / n) / 360f);
        }
        static IEnumerator Run()
        {
            float t = Time.realtimeSinceStartup; ClothWindBench b = null; while (((b = ClothWindBench.I) == null || !b.Cloth) && Time.realtimeSinceStartup - t < 240f) yield return null;
            Check(b && b.Cloth, "the bench's cloth stands in the one world"); if (!b || !b.Cloth) yield break;
            Time.captureFramerate = 30; yield return Seconds(4f); var one = b.One; var cb = Object.FindAnyObjectByType<ColdBody>(); if (cb) { cb.Hold = true; cb.Warmth = 100f; }
            if (one.Clock != null) { one.Clock.Set(DayClock.DayS(one.DaySettings.clock) * 0.5f); one.Clock.Paused = true; } yield return Seconds(4f);
            var cl = b.Cloth; var r = cl.GetComponent<Renderer>(); var mid = cl.transform.position + Vector3.down * 3.2f;
            float own = one.Snow.ReadingAt(mid).WindMs; Log($"the game's own wind now: weather {one.Snow.Weather.WindMs:0.00} m/s, at the cloth {own:0.00} (the cloth uses {cl.WindMs:0.00}), at his feet {one.Snow.ReadingAt(one.Valley.Player.transform.position).WindMs:0.00}; it blows toward {one.Snow.WindDeg:0} degrees; fog {RenderSettings.fogStartDistance:0} to {RenderSettings.fogEndDistance:0} m, mode {RenderSettings.fogMode}, density {RenderSettings.fogDensity:0.0000}");
            Check(Mathf.Abs(own - cl.WindMs) < 0.1f, "the cloth reads the cold rules' wind at its own place");
            one.Valley.Camera.enabled = false; cam = one.Valley.Camera.GetComponent<Camera>(); foreach (var cv in Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None)) cv.enabled = false; // the pictures show the world only
            Vector3 dw = new Vector3(one.Snow.WindToward.x, 0f, one.Snow.WindToward.y), side = Vector3.Cross(Vector3.up, dw); // seen from -side... downwind is to the right
            Vector3 Eye(Vector3 dir, float d) { var p = b.Foot + dir * d; p.y = one.Valley.Ground.SurfaceHeight(p.x, p.z) + 1.65f; return p; }
            var from = Vector3.Cross(dw, Vector3.up); // stands so that downwind is on his right
            if (Vector3.Dot(Vector3.Cross(Vector3.up, -from), dw) < 0f) from = -from;
            // a spot some 45 degrees off the cloth's face from which the land, the rocks and the trees leave the whole cloth in sight
            Vector3 Spot(float d)
            {
                float best = float.MinValue; Vector3 at = Eye(from, d);
                for (int i = -30; i <= 30; i += 5) foreach (int s in new[] { 1, -1 }) foreach (int f in new[] { 1, -1 })
                {
                    var dir = Quaternion.AngleAxis(45f + i, Vector3.up) * dw; dir = (dw * Vector3.Dot(dir, dw) * f + from * Vector3.Dot(dir, from) * s).normalized; var e = Eye(dir, d); float clear = 0f;
                    for (int c = 0; c < 9; c++)
                    {
                        var to = mid + from * ((c % 3 - 1) * 3f) + Vector3.up * ((c / 3 - 1) * 3f); bool hid = Physics.Linecast(e, Vector3.Lerp(e, to, 0.96f));
                        for (float q = 0.05f; q < 0.95f && !hid; q += 0.05f) { var p = Vector3.Lerp(e, to, q); hid = one.Valley.Ground.SurfaceHeight(p.x, p.z) > p.y - 0.15f; }
                        if (!hid) clear += 1f;
                    }
                    clear -= Mathf.Abs(i) * 0.01f + (f > 0 ? 0.2f : 0f); if (clear > best) { best = clear; at = e; }
                }
                Log($"the spot at {d:0} m: {Mathf.CeilToInt(best)} of 9 points of the cloth in sight"); return at;
            }
            Vector3 near = Spot(10f), farOff = Spot(60f), clipAt = Spot(13f);
            var lens = new Dictionary<float, Vector2>(); var tips = new Dictionary<float, float>();
            foreach (float w in new[] { 0.3f, 1.2f, 2f, 4f })
            {
                b.WindSet = w; yield return Seconds(9f); Check(Mathf.Abs(cl.WindMs - w) < 0.1f, $"wind {w}: the cloth reads {cl.WindMs:0.00} m/s through the game's rule (1 m/s of weather is {b.Gain:0.00} here), with the gust {cl.NowMs:0.00}, lean {cl.LeanDeg:0} degrees");
                Vector2 m = Vector2.zero; float sh = 0f, far = 0f; for (int q = 0; q < 12; q++) { m += Middle(Eye(from, 14f), mid, r, out float sh1, out float far1) / 12f; sh += sh1 / 12f; far += far1 / 12f; yield return Seconds(0.33f); } lens[w] = m; float tieY = cam.WorldToViewportPoint(cl.transform.position).y, seen = Mathf.Atan2((m.x - 0.5f) * 16f / 9f, tieY - m.y) * Mathf.Rad2Deg; tips[w] = seen; // it flaps: the mean of 12 pictures over 4 s Log($"wind {w}: from the side, the mean of 4 s, its middle is at x {m.x:0.000}, y {m.y:0.00} (the mast's middle is x 0.50), its far edge x {far:0.00}, seen hanging {seen:0} degrees off straight down, {sh * 100f:0.0} % of the picture");
                string n = w.ToString("0.0").Replace('.', '_'); 
                Save($"wind_{n}_10m", near, mid + dw * 1.2f); Save($"wind_{n}_60m", farOff, mid + Vector3.down * 1.5f);
                if (w < 1f) continue; for (int i = 0; i < 180; i++) { yield return null; var p = Pic(clipAt, mid + dw * 1.5f + Vector3.down * 0.6f); File.WriteAllBytes($"{Clip}w{n}_{i:000}.jpg", p.EncodeToJPG(92)); Object.DestroyImmediate(p); }
            }
            Check(lens[1.2f].x > 0.51f && tips[1.2f] > 8f && tips[2f] > tips[1.2f] + 8f && tips[4f] > tips[2f] + 8f, $"it streams downwind, more in more wind: seen from the side it hangs {tips[1.2f]:0}, {tips[2f]:0} and {tips[4f]:0} degrees off straight down at 1.2, 2 and 4 m/s");
            Check(lens[4f].y > lens[2f].y + 0.02f, $"it lifts toward level at 4 ({lens[2f].y:0.00} to {lens[4f].y:0.00})");
            // the direction follows the wind: a turn of 180 degrees
            float deg = one.Snow.WindDeg; one.Snow.WindDeg = deg + 180f; yield return Seconds(9f); var back = Middle(Eye(from, 14f), mid, r, out _, out _); Check(back.x < 0.5f, $"the wind turned round: it streams the other way (its middle x {back.x:0.00})"); one.Snow.WindDeg = deg + 90f; b.WindSet = 2f; yield return Seconds(9f); Save("along_the_bar_2_0", near, mid); Log($"along the bar: the cloth reads {cl.WindMs:0.00} m/s, lean {cl.LeanDeg:0} degrees"); one.Snow.WindDeg = deg; yield return Seconds(9f);

            // night: a still at 2
            b.WindSet = 2f; one.Clock.Set(DayClock.DayS(one.DaySettings.clock) + DayClock.NightS(one.DaySettings.clock) * 0.5f); yield return Seconds(9f); Save("night_2_0_10m", near, mid + dw * 1.2f); one.Clock.Set(DayClock.DayS(one.DaySettings.clock) * 0.5f); yield return Seconds(4f);

            // the cost: 0, 1 and 200 cloths in sight, by turns, so the PC's other work falls on all three
            Time.captureFramerate = 0; QualitySettings.vSyncCount = 0; Application.targetFrameRate = -1; var more = new List<ClothWind>();
            cam.transform.position = Eye(from, 40f); cam.transform.LookAt(mid); for (int i = 0; i < 199; i++) { var at = b.Foot + dw * ((i % 20) * 3f - 30f) - from * ((i / 20) * 5f); at.y = one.Valley.Ground.GroundHeight(at.x, at.z); more.Add(b.Make(at, false)); }
            var gpu = new Dictionary<int, List<double>> { [0] = new List<double>(), [1] = new List<double>(), [200] = new List<double>() }; var cpu = gpu.ToDictionary(k => k.Key, k => new List<double>()); var ft = new FrameTiming[1];
            for (int round = 0; round < 8; round++) foreach (int n in new[] { 0, 1, 200 })
            {
                cl.gameObject.SetActive(n > 0); foreach (var c in more) c.gameObject.SetActive(n == 200); yield return Frames(12);
                for (int i = 0; i < 40; i++) { FrameTimingManager.CaptureFrameTimings(); yield return null; if (FrameTimingManager.GetLatestTimings(1, ft) == 1) { if (ft[0].gpuFrameTime > 0) gpu[n].Add(ft[0].gpuFrameTime); cpu[n].Add(ft[0].cpuMainThreadFrameTime + 0.0); } }
            }
            double Md(List<double> l) { if (l.Count == 0) return double.NaN; l.Sort(); return l[l.Count / 2]; }
            Log($"cost, middle of {cpu[0].Count} frames each, by turns: GPU ms 0 cloths {Md(gpu[0]):0.00}, 1 {Md(gpu[1]):0.00}, 200 {Md(gpu[200]):0.00}; main thread ms 0 {Md(cpu[0]):0.00}, 1 {Md(cpu[1]):0.00}, 200 {Md(cpu[200]):0.00}");
            Save("two_hundred", cam.transform.position, mid); ClothWind.S.leanK = 0.4f; float end = Time.realtimeSinceStartup + 2f; while (Time.realtimeSinceStartup < end) yield return null;
        }
    }
}
