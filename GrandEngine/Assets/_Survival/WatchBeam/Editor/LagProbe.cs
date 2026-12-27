using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using GE.Survival.CrashWatch;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.LoopScene.EditorTools;
using GE.Survival.One;
using GE.Survival.Swarm;
using GE.Survival.Terrain;
using UnityEditor;
using UnityEditor.Profiling;
using UnityEditor.SceneManagement;
using UnityEditorInternal;
using UnityEngine;

namespace GE.Survival.WatchBeam.EditorTools
{
    // LAG-1 (the Lead 12-28, the director: "Please check the lag of the combine world"): a measure of the sleeper world as he plays it, seed 1, in the window.
    //   -executeMethod GE.Survival.WatchBeam.EditorTools.LagProbe.RunAndQuit -lagOut <folder> [-lagEnd 1000] [-lagNoFeed] [-lagTurnOff]
    // Rounds of five places x two ways of looking, over and over, from the 20:00 start through the night into the next day. At each: plain frames first (the profiler
    // off), then 40 frames with it on, summed by marker for the main and the render thread. Before each round: what the world holds.
    // FORCED: he is placed and slid between the places (6 m/s); health and warmth held; the probe feeds one stick every 20 s to F7, F6 and the hull fire in turn.
    public static class LagProbe
    {
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running; static double t0; static string dir; static float end = 1000f; static bool feed, turnOff, cut, rays, start; static int rounds, startF = -1; static int seedWas;
        static float Arg(string n, float d) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length && float.TryParse(a[i + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float v) ? v : d; }
        static bool Has(string n) => System.Array.IndexOf(System.Environment.GetCommandLineArgs(), n) >= 0;

        public static void RunAndQuit()
        {
            var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, "-lagOut"); dir = i >= 0 ? a[i + 1] : "lag"; Directory.CreateDirectory(dir);
            end = Arg("-lagEnd", 1000f); feed = !Has("-lagNoFeed"); turnOff = Has("-lagTurnOff"); rounds = (int)Arg("-lagRounds", 999f); cut = Has("-lagCut"); rays = Has("-lagRays"); start = Has("-lagStart"); if (start) { ProfilerDriver.profileEditor = false; UnityEngine.Profiling.Profiler.maxUsedMemory = 1024 * 1024 * 1024; }
            CrashWatchRig.DayStartHour = 0f; GE.Survival.Loop.EditorTools.SleeperStart.Set(true);
            typeof(GE.Survival.Loop.EditorTools.SleeperStart).GetMethod("View", System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic)?.Invoke(null, null);
            var land = LoopSceneTools.Land(); seedWas = land.seed; land.seed = 1; EditorSceneManager.OpenScene("Assets/_Survival/LoopScene/Scenes/Survival_Loop.unity");
            running = true; jobs.Clear(); jobs.Push(Run()); t0 = EditorApplication.timeSinceStartup; EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void Done(int code) { running = false; EditorApplication.update -= Step; ProfilerDriver.enabled = false; LoopSceneTools.Land().seed = seedWas; GE.Survival.Loop.EditorTools.SleeperStart.Set(false); Debug.Log("LAG done " + code); EditorApplication.Exit(code); }
        static void Say(string s) { Debug.Log("LAG " + s); File.AppendAllText(Path.Combine(dir, "facts.txt"), s + "\n"); }
        static GE.Survival.Camp.PlayLog hush; static int lastF = -1;
        static void Step()
        {
            if (!running) return; if (EditorApplication.timeSinceStartup - t0 > 3400) { Say("TIMEOUT"); Done(2); return; }
            if (!EditorApplication.isPlaying || jobs.Count == 0 || Time.frameCount == lastF) return; lastF = Time.frameCount;
            if (start && Time.frameCount >= 2 && startF < 0) { startF = Time.frameCount; ProfilerDriver.enabled = true; }
            if (startF > 0 && Time.frameCount == startF + 45) { ProfilerDriver.enabled = false; startF = 0; try { Longs(); } catch (System.Exception e) { Say("start not read: " + e.Message); } }
            if (!hush) { hush = Object.FindAnyObjectByType<GE.Survival.Camp.PlayLog>(); if (hush) { hush.enabled = false; if (Time.timeScale == 0f) { Time.timeScale = 1f; AudioListener.volume = 1f; } } }
            try { Tick(); var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) jobs.Push(inner); } else jobs.Pop(); }
            catch (System.Exception e) { Say("EXCEPTION " + e); Done(3); }
        }

        static TerrainOne T; static OneRig O; static WoodFireRig W; static ColdBody cb; static CrashWatchRig R;
        static float feedT; static int fed; static Vector3 hold; static float yaw; static bool held; static readonly List<string> longs = new List<string>(); static float lastReal;
        static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        static Vector3 On(float x, float z) => new Vector3(x, T.Gen.Height(x, z), z);
        static void Tick()
        {
            float now = Time.realtimeSinceStartup; if (lastReal > 0f && now - lastReal > 0.2f) Say($"  LONG {(now - lastReal) * 1000f:0} ms at clock {(O && O.Clock != null ? O.Clock.T : -1f):0}, frame {Time.frameCount}, profiler {ProfilerDriver.enabled}"); lastReal = now;
            if (!held || !T || !T.Player) return;
            if (cb) { cb.Health = 100f; cb.Warmth = 100f; }
            if (Flat(T.Player.transform.position - hold).magnitude > 0.3f) O.Move.Place(hold, yaw); if (T.Camera) T.Camera.Yaw = yaw;
            if (feed && Time.time > feedT && R) { feedT = Time.time + 20f; int k = fed++ % 3; var at = k == 2 ? R.HullFireAt : k == 0 ? new Vector3(-22.4f, 0f, -150.2f) : new Vector3(-13.3f, 0f, -145.3f); if (k != 2) at.y = T.Gen.Height(at.x, at.z); var p = W.W.Make("stick", 0.1f, at, at + Vector3.forward * 0.5f); W.W.Pieces.Add(p); W.PlaceAt(p, at + Vector3.up * 0.4f, Quaternion.Euler(0f, fed * 37f, 0f) * Vector3.forward); }
        }
        static IEnumerator Wait(float s) { float u = Time.realtimeSinceStartup + s; while (Time.realtimeSinceStartup < u) yield return null; }
        static IEnumerator Go(Vector3 to) { while (Flat(to - hold).magnitude > 0.2f) { var h = Vector3.MoveTowards(Flat(hold), Flat(to), 6f * Mathf.Min(Time.deltaTime, 0.1f)); hold = On(h.x, h.z); O.Move.Place(hold, yaw); yield return null; } }

        static readonly (string n, float x, float z)[] Spots = { ("hull", -22f, -152.5f), ("F6", -16f, -143.5f), ("north", -18.2f, -121.6f), ("F3", 1.3f, -100.2f), ("F5", 8.4f, -90f) };
        static IEnumerator Run()
        {
            double w0 = EditorApplication.timeSinceStartup;
            while (EditorApplication.timeSinceStartup - w0 < 400) { T = Object.FindAnyObjectByType<TerrainOne>(); O = Object.FindAnyObjectByType<OneRig>(); W = Object.FindAnyObjectByType<WoodFireRig>(); R = CrashWatchRig.I; if (T && T.Ready && T.Player && O && O.Ready && W && R && R.HullNightLaid) break; yield return null; }
            if (!R || !R.HullNightLaid) { Say("the world did not come up"); Done(2); yield break; }
            yield return Wait(12f); cb = Object.FindAnyObjectByType<ColdBody>(); hold = T.Player.transform.position; held = true; feedT = Time.time + 20f;
            ProfilerDriver.profileEditor = false; FrameTimingManager.CaptureFrameTimings();
            Say($"=== LAG-1, seed 1, screen {Screen.width}x{Screen.height}, {SystemInfo.graphicsDeviceName}, feeding {feed}, vSync {QualitySettings.vSyncCount}, target {Application.targetFrameRate} ===");
            int round = 0; bool wrapped = false; float c0 = O.Clock.T;
            while (true)
            {
                Count(round);
                foreach (var sp in Spots)
                {
                    yield return Go(On(sp.x, sp.z));
                    foreach (float y in new[] { 0f, 180f }) { yaw = y; O.Move.Place(hold, yaw); yield return Wait(1.5f); yield return Measure($"r{round} {sp.n} {y:0}", y == 0f || sp.n == "F3"); }
                }
                round++; if (O.Clock.T < c0) wrapped = true; if ((wrapped && O.Clock.T > end) || round >= rounds) break;
            }
            Count(round);
            if (turnOff) yield return TurnOff();
            if (cut) yield return Cut();
            if (rays) yield return Rays();
            Done(0);
        }

        static IEnumerator Measure(string name, bool deep)
        {
            var ms = new List<float>(); double cpu = 0, rt = 0, gpu = 0, wait = 0; int nt = 0; var ft = new FrameTiming[1]; float u = Time.realtimeSinceStartup + 4f, l = Time.realtimeSinceStartup; int gc = System.GC.CollectionCount(0);
            var alloc = Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Memory, "GC Allocated In Frame", 1); double al = 0;
            while (Time.realtimeSinceStartup < u)
            {
                FrameTimingManager.CaptureFrameTimings(); yield return null; float n = Time.realtimeSinceStartup; ms.Add((n - l) * 1000f); l = n; al += alloc.LastValue;
                if (FrameTimingManager.GetLatestTimings(1, ft) > 0) { cpu += ft[0].cpuMainThreadFrameTime; rt += ft[0].cpuRenderThreadFrameTime; gpu += ft[0].gpuFrameTime; wait += ft[0].cpuMainThreadPresentWaitTime; nt++; }
            }
            alloc.Dispose(); float sum = 0f, worst = 0f; foreach (var m in ms) { sum += m; worst = Mathf.Max(worst, m); } nt = Mathf.Max(1, nt);
            Say($"M|{name}|clock {O.Clock.T:0}|mean {sum / ms.Count:0.0}|worst {worst:0}|main {cpu / nt:0.0}|render {rt / nt:0.0}|gpu {gpu / nt:0.0}|wait {wait / nt:0.0}|alloc {al / ms.Count / 1024:0} KB|gc {System.GC.CollectionCount(0) - gc}|draws {UnityStats.drawCalls}|setpass {UnityStats.setPassCalls}|shadow {UnityStats.shadowCasters}|tris {UnityStats.triangles / 1000}k|{System.DateTime.Now:HH:mm:ss}");
            var pm = W.W.PartMs; Say($"  fire model step {W.W.StepMs:0.00} ms: give {pm[0]:0.00}, reach {pm[1]:0.00}, move {pm[2]:0.00}, fires {pm[3]:0.00}; {W.W.Pieces.Count} pieces");
            if (deep) yield return Deep(name);
        }
        // 40 frames with the profiler on, summed by marker: own time and whole time, a frame
        static IEnumerator Deep(string name)
        {
            ProfilerDriver.ClearAllFrames(); ProfilerDriver.enabled = true; for (int i = 0; i < 100; i++) yield return null; ProfilerDriver.enabled = false; yield return null; yield return null;
            int a = ProfilerDriver.firstFrameIndex, b = ProfilerDriver.lastFrameIndex; if (a < 0) { Say("  no profiler frames"); yield break; }
            a = Mathf.Max(a, b - 95); var sb = new StringBuilder();
            for (int th = 0; th < 2; th++)
            {
                var self = new Dictionary<string, double>(); var whole = new Dictionary<string, double>(); var calls = new Dictionary<string, int>(); int frames = 0; double all = 0; float longest = 0f; Dictionary<string, double> longSelf = null;
                for (int f = a; f <= b; f++)
                {
                    int ti = 0; if (th == 1) { ti = -1; for (int k = 1; k < 40; k++) using (var q = ProfilerDriver.GetRawFrameDataView(f, k)) { if (q == null || !q.valid) break; if (q.threadName == "Render Thread") { ti = k; break; } } if (ti < 0) continue; }
                    using (var v = ProfilerDriver.GetRawFrameDataView(f, ti))
                    {
                        if (v == null || !v.valid) continue; frames++; all += v.frameTimeMs; int n = v.sampleCount; Dictionary<string, double> mine = null; if (v.frameTimeMs > longest) { longest = v.frameTimeMs; mine = longSelf = new Dictionary<string, double>(); } var names = new Dictionary<int, string>();
                        for (int s = 1; s < n; s++)
                        {
                            float tm = v.GetSampleTimeMs(s); float kids = 0f; int kc = v.GetSampleChildrenCount(s), c = s + 1; for (int k = 0; k < kc; k++) { kids += v.GetSampleTimeMs(c); c += v.GetSampleChildrenCountRecursive(c) + 1; }
                            int id = v.GetSampleMarkerId(s); if (!names.TryGetValue(id, out var nm)) names[id] = nm = v.GetSampleName(s);
                            if (mine != null) { mine.TryGetValue(nm, out double y0); mine[nm] = y0 + tm - kids; } self.TryGetValue(nm, out double x); self[nm] = x + tm - kids; whole.TryGetValue(nm, out x); whole[nm] = x + tm; calls.TryGetValue(nm, out int cc); calls[nm] = cc + 1;
                        }
                    }
                }
                if (frames == 0) continue;
                if (longSelf != null) { var ll = new List<KeyValuePair<string, double>>(longSelf); ll.Sort((x, y) => y.Value.CompareTo(x.Value)); sb.Append($"L|{name}|{(th == 0 ? "main" : "render")}|longest {longest:0.0}"); for (int i = 0; i < Mathf.Min(14, ll.Count); i++) sb.Append($"|{ll[i].Key} {ll[i].Value:0.00}"); sb.Append('\n'); }
                foreach (var (kind, d) in new[] { ("self", self), ("whole", whole) })
                { var l = new List<KeyValuePair<string, double>>(d); l.Sort((x, y) => y.Value.CompareTo(x.Value)); sb.Append($"P|{name}|clock {O.Clock.T:0}|{(th == 0 ? "main" : "render")}|{kind}|frame {all / frames:0.0}"); for (int i = 0; i < Mathf.Min(l.Count, kind == "self" ? 28 : 45); i++) sb.Append($"|{l[i].Key} {l[i].Value / frames:0.00} x{(float)calls[l[i].Key] / frames:0}"); sb.Append('\n'); }
            }
            File.AppendAllText(Path.Combine(dir, "profile.txt"), sb.ToString()); ProfilerDriver.ClearAllFrames(); lastReal = 0f; yield return null; lastReal = 0f;
        }

        static readonly Dictionary<string, int> was = new Dictionary<string, int>();
        static void Count(int round)
        {
            int rb = 0, awake = 0; foreach (var r in Object.FindObjectsByType<Rigidbody>(FindObjectsSortMode.None)) { rb++; if (!r.isKinematic && !r.IsSleeping()) awake++; }
            int ps = 0, parts = 0; foreach (var p in Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None)) { ps++; parts += p.particleCount; }
            int lit = 0, sh = 0; foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.isActiveAndEnabled && l.intensity > 0.01f) { lit++; if (l.shadows != LightShadows.None) sh++; }
            int hot = 0, burning = 0; foreach (var g in W.W.Groups) { burning += g.Burning; } foreach (var p in W.W.Pieces) if (p.AnyHot) hot++;
            var now = new Dictionary<string, int>(); int gos = 0; foreach (var g in Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None)) { gos++; var n = System.Text.RegularExpressions.Regex.Replace(g.name, "[-0-9.]+", "#"); if (n.Length > 40) n = n.Substring(0, 40); now.TryGetValue(n, out int c); now[n] = c + 1; }
            int me = Resources.FindObjectsOfTypeAll<Mesh>().Length, tx = Resources.FindObjectsOfTypeAll<Texture>().Length, ma = Resources.FindObjectsOfTypeAll<Material>().Length; var sw = SwarmRig.I; const double MB = 1048576.0;
            Say($"C|r{round}|clock {O.Clock.T:0}|fed {fed}|objects {gos}|bodies {rb} awake {awake}|colliders {Object.FindObjectsByType<Collider>(FindObjectsSortMode.None).Length}|renderers {Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None).Length}|wood {W.W.Pieces.Count} hot {hot} fires {W.W.Groups.Count} burning parts {burning}|lights {lit} with shadows {sh}|particle systems {ps} particles {parts}|machines {(sw ? sw.Alive : 0)}|meshes {me} textures {tx} materials {ma}|Unity {UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong() / MB:0} MB script {UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong() / MB:0} MB graphics {UnityEngine.Profiling.Profiler.GetAllocatedMemoryForGraphicsDriver() / MB:0} MB");
            if (was.Count > 0) { var g = new List<(string, int, int)>(); foreach (var kv in now) { was.TryGetValue(kv.Key, out int b); if (kv.Value - b != 0) g.Add((kv.Key, b, kv.Value)); } g.Sort((x, y) => (y.Item3 - y.Item2).CompareTo(x.Item3 - x.Item2)); var s = "G|r" + round; for (int i = 0; i < Mathf.Min(10, g.Count); i++) s += $"|{g[i].Item1} {g[i].Item2}->{g[i].Item3}"; Say(s); }
            else foreach (var kv in now) was[kv.Key] = kv.Value;
        }

        // the start: the frames over 200 ms, by marker
        static void Longs()
        {
            var sb = new StringBuilder(); for (int f = ProfilerDriver.firstFrameIndex; f <= ProfilerDriver.lastFrameIndex; f++) using (var v = ProfilerDriver.GetRawFrameDataView(f, 0))
            {
                if (v == null || !v.valid || v.frameTimeMs < 200f) continue; var self = new Dictionary<string, double>(); var whole = new Dictionary<string, double>();
                for (int s = 1; s < v.sampleCount; s++) { float kids = 0f; int kc = v.GetSampleChildrenCount(s), c = s + 1; for (int k = 0; k < kc; k++) { kids += v.GetSampleTimeMs(c); c += v.GetSampleChildrenCountRecursive(c) + 1; } var nm = v.GetSampleName(s); self.TryGetValue(nm, out double x); self[nm] = x + v.GetSampleTimeMs(s) - kids; whole.TryGetValue(nm, out x); whole[nm] = x + v.GetSampleTimeMs(s); }
                foreach (var (kind, d) in new[] { ("self", self), ("whole", whole) }) { var l = new List<KeyValuePair<string, double>>(d); l.Sort((x, y) => y.Value.CompareTo(x.Value)); sb.Append($"S|frame {f}|{v.frameTimeMs:0} ms|{kind}"); for (int i = 0; i < Mathf.Min(kind == "self" ? 12 : 24, l.Count); i++) sb.Append($"|{l[i].Key} {l[i].Value:0}"); sb.Append('\n'); }
            }
            File.WriteAllText(Path.Combine(dir, "start.txt"), sb.ToString()); ProfilerDriver.ClearAllFrames();
        }
        // the hitches: the wood's shelter rays as they are, then with none asked (a reading only)
        static IEnumerator Rays()
        {
            yield return Go(On(Spots[0].x, Spots[0].z)); yaw = 180f; O.Move.Place(hold, yaw); yield return Wait(3f);
            var g = W.W.Snow as GridWoodSnow; var ws = GE.Survival.Camp.WindShelter.I; if (g == null || ws == null || g.RayShelter == null) { Say($"rays: no test (snow {g != null}, shelter {ws != null}, set {g != null && g.RayShelter != null})"); yield break; }
            // WindShelter sets the hook again every frame: it is held off while the readings run
            var was = g.RayShelter; int calls = 0; double ms = 0; ws.enabled = false;
            for (int k = 0; k < 2; k++)
            {
                calls = 0; ms = 0; g.RayShelter = v => { calls++; var sw = System.Diagnostics.Stopwatch.StartNew(); float a = was(v); ms += sw.Elapsed.TotalMilliseconds; return a; }; yield return Wait(3f); calls = 0; ms = 0; float t0 = Time.time;
                yield return Measure($"rays {k} on", true); Say($"  shelter rays: {calls} asked, {ms:0} ms in all, in {Time.time - t0:0.0} s"); g.RayShelter = null; yield return Wait(3f); yield return Measure($"rays {k} off", true); Say($"  still off {g.RayShelter == null}");
            }
            g.RayShelter = was; ws.enabled = true; yield return Wait(1f);
            var line = "LAGLOG " + new string('x', 400); var w = System.Diagnostics.Stopwatch.StartNew(); for (int i = 0; i < 100; i++) Debug.Log(line); Say($"  100 log lines of 400 letters: {w.Elapsed.TotalMilliseconds:0.0} ms");
        }

        // what the loose wood costs: the same place with all of it, then with the cold loose pieces over 40 m, then over 15 m from him taken out of the fire model (a reading only)
        static IEnumerator Cut()
        {
            foreach (var sp in new[] { Spots[0], Spots[3] })
            {
                yield return Go(On(sp.x, sp.z)); yaw = 180f; O.Move.Place(hold, yaw); yield return Wait(3f); var all = new List<WoodPiece>(W.W.Pieces);
                yield return Measure($"cut {sp.n} all {W.W.Pieces.Count}", true);
                foreach (float m in new[] { 40f, 15f })
                {
                    W.W.Pieces.RemoveAll(p => !p.Held && !p.Carried && !p.AnyHot && Flat(p.Mid - hold).magnitude > m); yield return Wait(4f);
                    yield return Measure($"cut {sp.n} within {m:0} m: {W.W.Pieces.Count}", true);
                }
                foreach (var p in all) if (!W.W.Pieces.Contains(p)) W.W.Pieces.Add(p); yield return Wait(6f); Count(90);
            }
        }

        // the late state: one thing off at a time at the slow places (a reading only)
        static IEnumerator TurnOff()
        {
            foreach (var sp in new[] { Spots[0], Spots[3] })
            {
                yield return Go(On(sp.x, sp.z)); yaw = 180f; O.Move.Place(hold, yaw); yield return Wait(3f);
                yield return Measure($"off {sp.n} nothing", false);
                var parts = new List<Renderer>(); foreach (var r in Object.FindObjectsByType<ParticleSystemRenderer>(FindObjectsSortMode.None)) if (r.enabled) parts.Add(r); yield return Pair(sp.n, "particle drawing", parts);
                var crash = new List<Renderer>(); if (R.CrashRoot) foreach (var r in R.CrashRoot.GetComponentsInChildren<Renderer>()) if (r.enabled) crash.Add(r); yield return Pair(sp.n, "crash model drawing", crash);
                var lights = new List<Light>(); foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)) if (l.enabled && l.type != LightType.Directional) lights.Add(l); foreach (var l in lights) l.enabled = false; yield return Wait(1f); yield return Measure($"off {sp.n} lamps", false); foreach (var l in lights) if (l) l.enabled = true;
                var can = new List<Canvas>(Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None)); can.RemoveAll(c => !c.enabled); foreach (var c in can) c.enabled = false; yield return Wait(1f); yield return Measure($"off {sp.n} HUD", false); foreach (var c in can) if (c) c.enabled = true;
                yield return Wait(1f); yield return Measure($"off {sp.n} nothing again", true);
            }
        }
        static IEnumerator Pair(string at, string what, List<Renderer> l) { foreach (var r in l) r.enabled = false; yield return Wait(1f); yield return Measure($"off {at} {what} ({l.Count})", false); foreach (var r in l) if (r) r.enabled = true; yield return Wait(0.5f); }
    }
}
