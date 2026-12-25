using System.Collections; using System.Collections.Generic; using System.IO; using System.Linq; using UnityEngine; using UnityEngine.Profiling;
using GE.Survival.One; using GE.Survival.Terrain; using GE.Survival.CrashWatch; using GE.Survival.FireScene;
namespace GE.Survival.WatchBeam
{
    // SNOW-EDGE-2: the frames after a load, measured in a BUILD. Compiled only when the build asks for GE_LOADPROBE (WatchBeam/Editor/ProbeBuild.cs),
    // so the game and the editor never hold it. Started with: -geprobe <folder of saves> <folder for the answers>
    public sealed class LoadProbe : MonoBehaviour
    {
        static string from, to; TerrainOne T; OneRig O;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Begin()
        {
            var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-geprobe"); if (i < 0 || i + 2 >= a.Length) return; from = a[i + 1]; to = a[i + 2];
            CrashWatchRig.ForceOn = WatchBeamRig.ForceOn = true; Application.runInBackground = true; var g = new GameObject("load probe"); DontDestroyOnLoad(g); g.AddComponent<LoadProbe>();
        }
        void Say(string s) { Debug.Log("BUILDPROBE " + s); File.AppendAllText(Path.Combine(to, "facts_build.txt"), s + "\n"); }
        void Start() { Application.logMessageReceived += (m, st, k) => { if (k == LogType.Exception && bad++ < 5) Say("EXCEPTION " + m + " " + st.Split('\n')[0]); }; StartCoroutine(Run()); }
        int bad; float hour = 13f; ColdBody cb;
        void Hold() { O.Clock.Set(CrashWatchRig.HourToT(O.DaySettings.clock, hour)); if (cb) { cb.Health = 100f; if (cb.Warmth < cb.Cold.shiverAt + 5f) cb.Warmth = 100f; } }
        IEnumerator Pass(float sec) { float u = Time.realtimeSinceStartup + sec; while (Time.realtimeSinceStartup < u) { Hold(); yield return null; } }
        Vector3 Ground(Vector3 p) { p.y = T.Gen.Height(p.x, p.z); return p; }
        // FIRE-LOAD-1: the same load with the fire's objects made the old way (the first frame after) and the new way (the loading frame), in turn
        IEnumerator FireLoads(Transform body)
        {
            var f = FindAnyObjectByType<WoodFireRig>(); var eof = new WaitForEndOfFrame(); using var upd = Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Scripts, "GE.Survival.FireScene.dll!GE.Survival.FireScene::WoodFireRig.Update()"); Say($"the fire's own clock: {upd.Valid}");
            foreach (string k in new[] { "day_0", "night_clean", "night_16" })
            {
                string file = Path.Combine(from, k + ".sav"); hour = k.StartsWith("night") ? 1f : 13f; Say($"{k}: {O.LoadDebug(file)}"); yield return Pass(4f); var home = body.position; var all = new[] { new List<float[]>(), new List<float[]>() };
                for (int n = 0; n < 12; n++)
                {
                    int way = n & 1; WoodFireRig.LoadOldWay = way == 0; O.Move.Place(Ground(home + Vector3.right * 600f), 0f); yield return Pass(6f); int had = f.FiresMade;
                    float t = Time.realtimeSinceStartup; O.LoadDebug(file); yield return eof; float e0 = Time.realtimeSinceStartup; int pieces = f.W.Pieces.Count, made = f.Bodies.List.Count(b => f.W.Pieces.Contains(b.P)), views = f.FiresMade;
                    yield return eof; float e1 = Time.realtimeSinceStartup; yield return null; float u = upd.Valid ? upd.LastValue * 1e-6f : -1f; yield return eof; float e2 = Time.realtimeSinceStartup;
                    float off = 0f; var at = f.W.Pieces.ToDictionary(p => p.Id, p => p.Mid); yield return Pass(3f); foreach (var p in f.W.Pieces) if (at.TryGetValue(p.Id, out var q)) off = Mathf.Max(off, (p.Mid - q).magnitude);
                    Say($"FIRELOAD {k} {n / 2 + 1} {(way == 0 ? "OLD" : "NEW")}: at the end of the loading frame {made} of {pieces} bodies, {views} flame sets ({had} before); made in {(way == 0 ? 0f : f.LoadObjectsMs):0.0} ms; the loading frame {(e0 - t) * 1000f:0} ms, the first after {(e1 - e0) * 1000f:0.0} (the fire's Update {u:0.0}), the second {(e2 - e1) * 1000f:0.0}; 3 s later {f.W.Pieces.Count} pieces, {f.W.Pieces.Sum(p => p.Kg):0.000} kg, {f.W.Groups.Count} fires, {f.W.Groups.Sum(g => g.Kw):0.00} kW, awake {f.Bodies.AwakeN}, moved at most {off:0.0000} m");
                    if (n >= 2) all[way].Add(new[] { (e0 - t) * 1000f, (e1 - e0) * 1000f, u, (e2 - e1) * 1000f, f.LoadObjectsMs });
                }
                float Mid(int w, int i) => all[w].Select(x => x[i]).OrderBy(x => x).ElementAt(all[w].Count / 2);
                Say($"FIRELOAD {k}, middle of 5 (the first pair left out): the first frame after {Mid(0, 1):0.0} -> {Mid(1, 1):0.0} ms; the fire's Update in it {Mid(0, 2):0.0} -> {Mid(1, 2):0.0}; the second {Mid(0, 3):0.0} -> {Mid(1, 3):0.0}; the loading frame {Mid(0, 0):0} -> {Mid(1, 0):0}, objects {Mid(1, 4):0.0}");
            }
            WoodFireRig.LoadOldWay = false;
        }
        IEnumerator Run()
        {
            float t0 = Time.realtimeSinceStartup;
            while (true)
            {
                T = FindAnyObjectByType<TerrainOne>(); O = FindAnyObjectByType<OneRig>(); var R = CrashWatchRig.I; if (T && T.Ready && O && O.Ready && R && R.Built && R.CrashLaid) break;
                if (Time.realtimeSinceStartup - t0 > 240f) { Say($"did not come up: land {(T ? T.Ready.ToString() : "none")}, one {(O ? O.Ready.ToString() : "none")}, crash {(R ? R.Built.ToString() : "none")}"); Application.Quit(2); yield break; }
                yield return null;
            }
            var log = FindAnyObjectByType<GE.Survival.Camp.PlayLog>(); if (log) log.enabled = false; cb = FindAnyObjectByType<ColdBody>(); QualitySettings.vSyncCount = 0; Application.targetFrameRate = -1;
            Say($"BUILD: development {Debug.isDebugBuild}, {Screen.width}x{Screen.height}, {SystemInfo.graphicsDeviceName}, seed {T.Seed}; up after {Time.realtimeSinceStartup - t0:0} s"); yield return Pass(8f); var body = T.Player.transform;
            if (System.Environment.GetCommandLineArgs().Contains("-gefire")) { yield return FireLoads(body); Say($"done, {bad} exceptions"); Application.Quit(0); yield break; }
            foreach (string k in new[] { "day_0", "day_16", "night_clean", "night_16" })
            {
                string file = Path.Combine(from, k + ".sav"); if (!File.Exists(file)) { Say("no save " + k); continue; } hour = k.StartsWith("night") ? 1f : 13f; Say($"{k}: {O.LoadDebug(file)}"); yield return Pass(3f); var home = body.position; var side = Vector3.right;
                foreach (string how in new[] { "standing", "standing", "walking", "walking", "NAMES standing", "NAMES walking" })
                {
                    bool names = how.StartsWith("NAMES"), walk = how.EndsWith("walking"); O.Move.Place(Ground(home + side * 600f), 0f); yield return Pass(6f);
                    if (names) { Profiler.logFile = Path.Combine(to, $"{k}_{(walk ? "walking" : "standing")}.raw"); Profiler.enableBinaryLog = true; Profiler.enabled = true; yield return null; yield return null; }
                    float w0 = Time.realtimeSinceStartup; O.LoadDebug(file); float load = (Time.realtimeSinceStartup - w0) * 1000f; yield return null; float ta = Time.realtimeSinceStartup, was = ta, whole = (ta - w0) * 1000f; var fr = new List<(float at, float ms)>(); float m = 0f;
                    while (was - ta < (names ? 10f : 25f)) { Hold(); if (walk) { m += 4.5f * Mathf.Min(Time.deltaTime, 0.05f); O.Move.Place(Ground(home + side * m), 0f); } yield return null; float n = Time.realtimeSinceStartup; fr.Add((was - ta, (n - was) * 1000f)); was = n; }
                    if (names) { Profiler.enabled = false; Profiler.enableBinaryLog = false; Profiler.logFile = ""; yield return null; }
                    var o = new List<string>(); foreach (var (a, b) in new[] { (0f, 1f), (1f, 3f), (3f, 6f), (6f, 10f), (10f, 15f), (15f, 25f) }) { var g = fr.Where(x => x.at >= a && x.at < b).ToList(); if (g.Count > 0) o.Add($"{a:0}-{b:0} s {g.Count(x => x.ms > 25f)}/{g.Count(x => x.ms > 16.7f)}/{g.Count} worst {g.Max(x => x.ms):0.0}"); }
                    Say($"BUILD {k}, {how}: {FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length} objects; the load {load:0} ms, its whole frame {whole:0}; middle frame {fr.Select(x => x.ms).OrderBy(x => x).ElementAt(fr.Count / 2):0.0} ms; frames over 25 ms / over 16.7 / all: {string.Join("; ", o)}; dearest in the first 2 s: {string.Join(", ", fr.Where(x => x.at < 2f).OrderByDescending(x => x.ms).Take(5).Select(x => $"{x.ms:0.0} at {x.at:0.00}"))}");
                    if (how == "standing") { ScreenCapture.CaptureScreenshot(Path.Combine(to, $"build_{k}.png")); yield return null; yield return null; }
                }
            }
            Say($"done, {bad} exceptions"); Application.Quit(0);
        }
    }
}
