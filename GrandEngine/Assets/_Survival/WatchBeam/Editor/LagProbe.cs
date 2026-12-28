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
            if (Has("-lagStill")) { yield return Stills(); Done(0); yield break; }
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
            if (Has("-lagMend")) yield return Mend();
            if (Has("-lagPair")) yield return Pair();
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

        // LAG-1 C and B: the frame with the switches off, each on, both on; the order turned round the second time
        // two stills of a fire with sleeping wood near it: the game as it stands at the start of its night, nothing set but where he is and where he looks
        static IEnumerator Stills()
        {
            while (CrashWatchRestart.BlackUp) yield return null; yield return Wait(20f); W.W.Set.coldWoodSleeps = true; yield return Wait(4f);
            var best = new List<(float w, Vector3 fire, Vector3 wood, int n)>();
            foreach (var g in W.W.Groups)
            {
                if (g.Held || g.Kw < 4f) continue; int n = 0; float near = 1e9f; Vector3 at = default;
                foreach (var p in W.W.Pieces) if (p.Resting) { float d = Flat(p.Mid - g.At).magnitude; if (d < 9f) n++; if (d < near) { near = d; at = p.Mid; } }
                if (near < 9f) best.Add((n - near, g.At, at, n));
            }
            best.Sort((x, y) => y.w.CompareTo(x.w)); Say($"STILLS: {W.W.Sleepers} of {W.W.Pieces.Count} pieces asleep, {best.Count} fires with sleeping wood within 9 m");
            for (int i = 0; i < Mathf.Min(4, best.Count); i++)
            {
                var (_, fire, wood, n) = best[i]; var to = Flat(fire - wood).normalized; yaw = Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg; var s = wood - to * 2.2f; hold = On(s.x, s.z); O.Move.Place(hold, yaw); float u = Time.realtimeSinceStartup + 4f;
                while (Time.realtimeSinceStartup < u) { if (T.Camera) T.Camera.Yaw = yaw; yield return null; }
                var f = $"a_still{i + 1}.png"; ScreenCapture.CaptureScreenshot(Path.Combine(dir, f)); yield return Wait(1.5f); Say($"  {f}: fire at {fire:0.0}, nearest sleeping piece {Flat(fire - wood).magnitude:0.0} m from it, {n} asleep within 9 m, clock {O.Clock.T:0}");
            }
        }
        static IEnumerator Mend()
        {
            bool sleep = Has("-lagSleep"); // LAG-MEND-A: B and C stay on, sleeping cold wood off and on
            var set = W.W.Set; var ways = sleep ? new[] { ("A off", true, true), ("A on", true, true) } : new[] { ("off", false, false), ("C", true, false), ("B", false, true), ("C+B", true, true) };
            foreach (var sp in new[] { Spots[0], Spots[3] })
            {
                yield return Go(On(sp.x, sp.z)); yaw = 180f; O.Move.Place(hold, yaw); yield return Wait(3f);
                for (int k = 0; k < 4; k++) for (int j = 0; j < ways.Length; j++)
                {
                    var (n, c, b) = ways[k % 2 == 0 ? j : ways.Length - 1 - j]; set.quickLookup = c; set.windNearHeat = b; if (sleep) set.coldWoodSleeps = n == "A on"; yield return Wait(3f);
                    yield return Measure($"mend {sp.n} {n} {k}", true); Say($"  wind asked at {W.W.WindAsked} of {W.W.Pieces.Count} pieces in the last step, {W.W.Sleepers} asleep");
                }
            }
            if (sleep) set.coldWoodSleeps = true; else set.quickLookup = set.windNearHeat = false;
        }

        // the same night burnt on copies of all the wood, side by side. The copies: the switch off, on, and a control (off, but its answers 1 s later).
        // SET BY THE TEST: the wind and its turns, the wall, the feeding, the snowfall. The copies do not melt snow and do not roll. The wind answers
        // are kept 2 s for a square metre, as GridWoodSnow.RayCached does, on the night's own clock.
        sealed class Seen : IWoodSnow
        {
            public GridWoodSnow G; public System.Func<float> Now; public System.Func<Vector3, float> Ray; public int Asked; readonly Dictionary<long, (float t, float v)> kept = new Dictionary<long, (float, float)>(); public void Forget() => kept.Clear();
            public float SurfaceAt(Vector2 p) => G.SurfaceAt(p); public float Melt(Vector2 p, float r, float m) => 0f;
            public float ShelterAt(Vector2 p)
            {
                int cx = Mathf.FloorToInt(p.x), cz = Mathf.FloorToInt(p.y); long k = ((long)cx << 32) ^ (uint)cz; float now = Now(); if (kept.TryGetValue(k, out var e) && now - e.t < 2f) return e.v;
                Asked++; float v = Mathf.Clamp01(Ray(new Vector3(cx + 0.5f, G.SurfaceAt(new Vector2(cx + 0.5f, cz + 0.5f)), cz + 0.5f))); kept[k] = (now, v); return v;
            }
        }
        sealed class Copy { public string N; public WoodFire F; public Seen S; public double Ms, Worst, KJ, Asked; public readonly Dictionary<int, float> Lit = new Dictionary<int, float>(), Out = new Dictionary<int, float>(); public readonly List<float> Kw = new List<float>(), Kg = new List<float>(); }
        static IEnumerator Pair()
        {
            var rig = W.W; var snow = O.Snow; var gd = O.Valley.Ground; var f0 = snow.Settings.felt; var gs = rig.Snow as GridWoodSnow; if (gs == null) { Say("PAIR no snow"); yield break; }
            foreach (var (night, ms, turning) in new[] { ("calm: wind 2 m/s, never turning", 2f, false), ("wind 6 m/s with gusts, six turns, a wall", 6f, true), ("gale: wind 11 m/s with gusts, six turns, a wall", 11f, true) })
            {
                float now = 0f; var to = snow.WindToward; var walls = new List<Collider>(snow.ExtraWalls); var share = new Dictionary<Collider, float>(snow.ExtraShare); GameObject wall = null;
                float Ray(Vector3 p) => GE.Survival.Snow.SnowRig.Rays(f0, gd, p, to, f0.fireRayLowM, f0.fireRayHighM, snow.WallCollider, walls, share);
                Copy New(string n, bool near)
                {
                    var set = JsonUtility.FromJson<WoodFireSettings>(JsonUtility.ToJson(rig.Set)); if (Has("-lagSleep")) set.coldWoodSleeps = near; else set.windNearHeat = near; var c = new Copy { N = n, F = new WoodFire(set) { HeldNeverCatch = rig.HeldNeverCatch }, S = new Seen { G = gs, Now = () => now, Ray = Ray } }; c.F.Snow = c.S;
                    foreach (var p in rig.Pieces) if (!p.Held && !p.Carried) c.F.Pieces.Add(new WoodPiece { Kind = p.Kind, Cm = p.Cm, Len = p.Len, A = p.A, B = p.B, S = (WoodSeg[])p.S.Clone(), Id = p.Id, Fixed = p.Fixed, Alone = p.Alone }); return c;
                }
                var all = new[] { New("off", false), New("on", true), New("control", false) }; int hot0 = 0; foreach (var p in all[0].F.Pieces) if (p.AnyHot) hot0++;
                var fires = new List<Vector3>(); foreach (var g in rig.Groups) if (!g.Held) fires.Add(g.At); int fed = 0, turns = 0; var sw = new System.Diagnostics.Stopwatch(); float slice = Time.realtimeSinceStartup;
                Say($"PAIR {night}: {all[0].F.Pieces.Count} pieces copied, {hot0} hot, {fires.Count} fires; 600 s of night, 0.1 s a step, a log of 5 cm laid on one fire after another every 15 s, snow falling 1 cm/h in the first half");
                for (int i = 0; i < 6000; i++)
                {
                    now = i * 0.1f; float w = turning ? Mathf.Max(0f, ms + ms * 0.25f * Mathf.Sin(now * 0.21f) + ms * 0.17f * Mathf.Sin(now * 0.83f + 1f)) : ms;
                    if (turning && turns < 6 && now >= 60.3f + turns * 85.7f) { float by = new[] { 60f, -90f, 45f, 120f, -60f, 90f }[turns++] * Mathf.Deg2Rad; to = new Vector2(to.x * Mathf.Cos(by) - to.y * Mathf.Sin(by), to.x * Mathf.Sin(by) + to.y * Mathf.Cos(by)); }
                    if (turning && i == 4000 && fires.Count > 0) { wall = new GameObject("lag pair wall") { hideFlags = HideFlags.DontSave }; var bc = wall.AddComponent<BoxCollider>(); var up = new Vector3(-to.x, 0f, -to.y); var at = fires[0] + up * 2f; at.y = gd.SurfaceHeight(at.x, at.z) + 0.8f; wall.transform.SetPositionAndRotation(at, Quaternion.LookRotation(up)); bc.size = new Vector3(5f, 2.2f, 0.4f); Physics.SyncTransforms(); walls.Add(bc); share[bc] = 1f; }
                    if (i > 0 && i % 150 == 0 && fires.Count > 0)
                    {
                        var m = fires[fed % fires.Count]; var d = Quaternion.Euler(0f, fed * 53f, 0f) * Vector3.forward * 0.3f; m += Quaternion.Euler(0f, fed * 97f, 0f) * Vector3.forward * 0.2f; m.y = Mathf.Max(m.y, gd.SurfaceHeight(m.x, m.z) + 0.1f);
                        foreach (var c in all) { var p = c.F.MakeOf("log", 5f, 0.6f, 0.15f, m - d, m + d); p.Id = 1000000 + fed; c.F.Pieces.Add(p); } fed++;
                    }
                    if (i == 10) all[2].S.Forget(); // the control: its answers asked anew from here on, another phase
                    for (int q = 0; q < 3; q++)
                    {
                        var c = all[(q + i) % 3]; sw.Restart(); c.F.Step(0.1f, to, w, now < 300f ? 1f : 0f); double el = sw.Elapsed.TotalMilliseconds; c.Ms += el; c.Asked += c.F.WindAsked; if (i > 0) c.Worst = System.Math.Max(c.Worst, el); float kw = 0f; foreach (var g in c.F.Groups) kw += g.Kw; c.KJ += kw * 0.1;
                        foreach (var p in c.F.Pieces) { bool h = p.AnyHot; if (h) { if (!c.Lit.ContainsKey(p.Id)) c.Lit[p.Id] = now; c.Out.Remove(p.Id); } else if (c.Lit.ContainsKey(p.Id) && !c.Out.ContainsKey(p.Id)) c.Out[p.Id] = now; }
                        if (i % 10 == 0) { c.Kw.Add(kw); float kg = 0f; foreach (var p in c.F.Pieces) foreach (var s in p.S) kg += s.Kg; c.Kg.Add(kg); }
                    }
                    if (Time.realtimeSinceStartup - slice > 0.2f) { yield return null; slice = Time.realtimeSinceStartup; }
                }
                foreach (var c in all) Say($"PAIR   {c.N}: heat over the night {c.KJ / 1000.0:0.000} MJ, wood at the end {c.Kg[c.Kg.Count - 1]:0.0000} kg, pieces left {c.F.Pieces.Count}, ever hot {c.Lit.Count}, gone cold {c.Out.Count}; wind asked at {c.Asked / 6000.0:0} pieces a step, rays {c.S.Asked}; asleep at the end {c.F.Sleepers}; step mean {c.Ms / 6000.0:0.00} ms, worst {c.Worst:0.0}");
                foreach (var c in new[] { all[1], all[2] })
                {
                    var a = all[0]; int only = 0, cat = 0, outN = 0, gone = 0; float cm = 0f, om = 0f, dk = 0f, dg = 0f; foreach (var kv in a.Lit) { if (!c.Lit.TryGetValue(kv.Key, out float x)) only++; else if (x != kv.Value) { cat++; cm = Mathf.Max(cm, Mathf.Abs(x - kv.Value)); } } foreach (var kv in c.Lit) if (!a.Lit.ContainsKey(kv.Key)) only++;
                    foreach (var kv in a.Out) { if (!c.Out.TryGetValue(kv.Key, out float x)) outN++; else if (x != kv.Value) { outN++; om = Mathf.Max(om, Mathf.Abs(x - kv.Value)); } } foreach (var kv in c.Out) if (!a.Out.ContainsKey(kv.Key)) outN++;
                    var ia = new HashSet<int>(); foreach (var p in a.F.Pieces) ia.Add(p.Id); foreach (var p in c.F.Pieces) if (!ia.Remove(p.Id)) gone++; gone += ia.Count; for (int k = 0; k < a.Kw.Count; k++) { dk = Mathf.Max(dk, Mathf.Abs(a.Kw[k] - c.Kw[k])); dg = Mathf.Max(dg, Mathf.Abs(a.Kg[k] - c.Kg[k])); }
                    Say($"PAIR   DIFF {c.N} against off: caught in one only {only}; caught at another time {cat} (at most {cm:0.0} s); gone cold at another time or in one only {outN} (at most {om:0.0} s); burnt away in one only {gone}; heat at most {dk:0.0000} kW apart, over the night {(c.KJ - a.KJ) / a.KJ * 100.0:0.0000} %; wood at most {dg:0.00000} kg apart");
                }
                if (wall) Object.Destroy(wall); yield return Wait(1f);
            }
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
