using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.FireScene;
using GE.Survival.One;
using GE.Survival.Terrain;
using Unity.Profiling;
using Unity.Profiling.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.Profiling;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace GE.Survival.Lag
{
    // LAG-1 (Lead 1 Jan): why his game never runs smoothly, measured. Does nothing unless the command line has -lag.
    // The same code runs in the editor's Play and in a built player, so the two can be set beside each other.
    //   -lagOut <folder>   where the page goes (default: beside Assets)
    //   -lagM 500          metres of forest
    //   -lagNoOff          leaves the suspects out
    //   -lagWalk           walks with W and Shift held in place of the slide
    [DefaultExecutionOrder(-30000)]
    public sealed class LagMeter : MonoBehaviour
    {
        static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        public static bool Asked => Has("-lag");
        /// <summary>The editor's own table of a stretch (script time and garbage by name): the editor sets it, a player has none</summary>
        public static Action<string, bool> Stretch;
        public static bool Over { get; private set; }
        static bool Has(string a) => Array.IndexOf(Environment.GetCommandLineArgs(), a) >= 0;
        static string Arg(string a, string d)
        {
            var all = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(all, a);
            return i >= 0 && i + 1 < all.Length ? all[i + 1] : d;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Hook()
        {
            Over = false;
            if (!Asked) return;
            // the game runs its start-up methods a second time (CrashWatchRestart): one meter only
            if (GameObject.Find("LAG meter")) return;
            if (!Application.isEditor)
            {
                // the director's start line (GE > Play the sleeper world) throws these; a player has no such menu
                Throw("GE.Survival.Loop.WorldPlayer", "PlayOn");
                Throw("GE.Survival.CrashWatch.CrashWatchRig", "PlayOn");
                Throw("GE.Survival.WatchBeam.WatchBeamRig", "ForceOn");
                Throw("GE.Survival.WatchGaze.GazeRig", "ForceOn");
                QualitySettings.vSyncCount = 0;
                Screen.SetResolution(1920, 888, FullScreenMode.Windowed);
            }
            Application.runInBackground = true;
            var g = new GameObject("LAG meter");
            DontDestroyOnLoad(g);
            g.AddComponent<LagMeter>();
        }
        static void Throw(string type, string field)
        {
            Type t = null;
            foreach (var a in AppDomain.CurrentDomain.GetAssemblies()) t ??= a.GetType(type, false);
            var f = t?.GetField(field, BindingFlags.Public | BindingFlags.Static);
            f?.SetValue(null, true);
            Debug.Log($"LAG switch {type}.{field}: {(f != null ? "on" : "NOT FOUND")}");
        }

        string dir;
        readonly StringBuilder page = new StringBuilder();
        void Say(string s)
        {
            page.AppendLine(s);
            Debug.Log("LAG " + s);
            File.WriteAllText(Path.Combine(dir, "lag.txt"), page.ToString());
        }

        TerrainOne T;
        OneRig O;
        CrashWatchRig R;
        WoodFireRig W;

        // ---- counters ----
        sealed class Count
        {
            public string Name;
            public ProfilerRecorder Rec;
            public double Sum, Top;
            public int N;
        }
        readonly List<Count> counts = new List<Count>();
        static readonly (ProfilerCategory cat, string name)[] Wanted =
        {
            (ProfilerCategory.Render, "Draw Calls Count"), (ProfilerCategory.Render, "Batches Count"), (ProfilerCategory.Render, "SetPass Calls Count"),
            (ProfilerCategory.Render, "Triangles Count"), (ProfilerCategory.Render, "Vertices Count"), (ProfilerCategory.Render, "Shadow Casters Count"),
            (ProfilerCategory.Render, "Visible Skinned Meshes Count"), (ProfilerCategory.Render, "Render Textures Bytes"), (ProfilerCategory.Render, "Used Buffers Bytes"),
            (ProfilerCategory.Render, "Vertex Buffer Upload In Frame Bytes"), (ProfilerCategory.Memory, "GC Allocated In Frame"),
        };
        void OpenCounts()
        {
            foreach (var (cat, name) in Wanted) counts.Add(new Count { Name = name, Rec = ProfilerRecorder.StartNew(cat, name, 1) });
        }

        // ---- frames of one stretch ----
        sealed class Frames
        {
            public readonly List<double> Ms = new List<double>(), Cpu = new List<double>(), Render = new List<double>(), Gpu = new List<double>();
            public static double At(List<double> l, double q)
            {
                if (l.Count == 0) return -1;
                var s = new List<double>(l);
                s.Sort();
                return s[Math.Min(s.Count - 1, (int)(s.Count * q))];
            }
            public static double Mean(List<double> l) => l.Count == 0 ? -1 : l.Average();
        }
        Frames on;
        readonly FrameTiming[] timing = new FrameTiming[1];
        int gcRuns0;
        void Update()
        {
            if (camTimed) CamBack();
            KeepAlive();
            Keys();
            FrameTimingManager.CaptureFrameTimings();
            if (on == null) return;
            on.Ms.Add(Time.unscaledDeltaTime * 1000.0);
            if (FrameTimingManager.GetLatestTimings(1, timing) > 0)
            {
                on.Cpu.Add(timing[0].cpuMainThreadFrameTime);
                on.Render.Add(timing[0].cpuRenderThreadFrameTime);
                if (timing[0].gpuFrameTime > 0) on.Gpu.Add(timing[0].gpuFrameTime);
            }
            foreach (var c in counts)
            {
                if (!c.Rec.Valid) continue;
                double v = c.Rec.LastValue;
                c.Sum += v;
                c.N++;
                if (v > c.Top) c.Top = v;
            }
        }
        void Open()
        {
            on = new Frames();
            gcRuns0 = GC.CollectionCount(0);
            foreach (var c in counts)
            {
                c.Sum = c.Top = 0;
                c.N = 0;
            }
        }
        Frames Shut()
        {
            var f = on;
            on = null;
            return f;
        }
        static string N1(double v) => v < 0 ? "-" : v.ToString("0.0", Inv);
        string Line(Frames f) =>
            $"mean {N1(Frames.Mean(f.Ms))} ms, middle {N1(Frames.At(f.Ms, 0.5))}, 95 % {N1(Frames.At(f.Ms, 0.95))}, worst {N1(Frames.At(f.Ms, 1))}, {f.Ms.Count} frames, over 33 ms {f.Ms.Count(x => x > 33.3)}, over 100 ms {f.Ms.Count(x => x > 100)}; main thread {N1(Frames.At(f.Cpu, 0.5))}, render thread {N1(Frames.At(f.Render, 0.5))}, graphics card {N1(Frames.At(f.Gpu, 0.5))}; GC runs {GC.CollectionCount(0) - gcRuns0}";
        public static Func<string> More;
        string Counters() => (More != null ? More() + "; " : "") + string.Join("; ", counts.Where(c => c.N > 0).Select(c => c.Name.Contains("Bytes") || c.Name.StartsWith("GC") ? $"{c.Name} {c.Sum / c.N / 1024:0} KB (top {c.Top / 1024:0})" : $"{c.Name} {c.Sum / c.N:0} (top {c.Top:0})"));

        // ---- he stays alive and well: the cold and the enemies are not what is measured ----
        ColdBody body;
        void KeepAlive()
        {
            if (!body) return;
            body.Warmth = Mathf.Max(body.Warmth, 80f);
            body.Health = Mathf.Max(body.Health, 80f);
        }
        Keyboard kb;
        bool run;
        void Keys()
        {
            if (kb == null) return;
            kb.MakeCurrent();
            InputSystem.QueueStateEvent(kb, run ? (Has("-lagNoShift") ? new KeyboardState(Key.W) : new KeyboardState(Key.W, Key.LeftShift)) : new KeyboardState()); // WALK-PROOF-1: -lagNoShift walks, a second speed
        }

        IEnumerator Real(float s)
        {
            float to = Time.realtimeSinceStartup + s;
            while (Time.realtimeSinceStartup < to) yield return null;
        }

        IEnumerator Start()
        {
            dir = Path.GetFullPath(Arg("-lagOut", Path.Combine(Application.dataPath, "../lag")));
            Directory.CreateDirectory(dir);
            float t0 = Time.realtimeSinceStartup;
            while (Time.realtimeSinceStartup - t0 < 400f)
            {
                yield return null;
                if (!T) T = FindAnyObjectByType<TerrainOne>();
                if (!O) O = FindAnyObjectByType<OneRig>();
                if (!W) W = FindAnyObjectByType<WoodFireRig>();
                R = CrashWatchRig.I;
                if (T && T.Ready && O && O.Ready && W && W.Ready && R && R.Built && R.CrashLaid) break;
            }
            Say($"=== LAG, {(Application.isEditor ? "in the editor" : Debug.isDebugBuild ? "a built player, development" : "a built player, release")} ===  {SystemInfo.processorType}; {SystemInfo.graphicsDeviceName} ({SystemInfo.graphicsDeviceType}, {SystemInfo.renderingThreadingMode}); {SystemInfo.systemMemorySize} MB; quality {QualitySettings.names[QualitySettings.GetQualityLevel()]}");
            Say($"up after {Time.realtimeSinceStartup - t0:0} s; ready {T && T.Ready && R && R.Built && R.CrashLaid}; seed {(T ? T.Seed : -1)}");
            if (!T || !T.Ready || !R || !R.CrashLaid)
            {
                End(2);
                yield break;
            }
            body = FindAnyObjectByType<ColdBody>();
            OpenCounts();
            yield return Real(20f);
            Say($"picture {Screen.width} x {Screen.height}, vSync {QualitySettings.vSyncCount}, his place {T.Player.transform.position}, camera draws {(Camera.main ? Camera.main.pixelWidth : 0)} px wide");

            // 1: as he wakes at the hull, then turned right round
            var hull = T.Player.transform.position;
            float yaw0 = T.Camera ? T.Camera.Yaw : 0f;
            yield return Stretched("1 STANDING AT THE HULL, as he wakes", 12f);
            yield return Still("1_hull");
            Standing("at the hull");
            Memory("at the hull");
            for (int i = 1; i < 4; i++)
            {
                if (T.Camera) T.Camera.Yaw = yaw0 + 90f * i;
                yield return Real(1.5f);
                Open();
                yield return Real(4f);
                Say($"   turned {90 * i}: {Line(Shut())}");
            }
            if (T.Camera) T.Camera.Yaw = yaw0;

            // 2: the forest
            float m = float.Parse(Arg("-lagM", "500"), Inv);
            float way = BestWay(hull, m, out int trees);
            Say($"2 {m:0} M OF FOREST: straight out at {way:0} degrees, the way with the most trees ({trees} counted along it)");
            yield return Has("-lagWalk") ? Walk(hull, way, m) : Slide(hull, way, m);
            Standing("at the far end");
            Memory("at the far end");
            var far = T.Player.transform.position;

            // 3: what is given back when he goes home again
            var mid = Vector3.Lerp(hull, far, 0.5f);
            O.Move.Place(hull, yaw0);
            yield return Real(25f);
            Memory("back at the hull, 25 s later");

            // 4: each suspect off in turn, in the middle of the forest and at the hull
            if (!Has("-lagNoOff"))
            {
                yield return Suspects("at the hull");
                // the worst place on the director's laptop: 60 m off the hull (its direction is not known, so both ways are looked at)
                float off = float.Parse(Arg("-lagAt", "60"), Inv);
                var there = hull + Quaternion.Euler(0f, way, 0f) * Vector3.forward * off;
                foreach (var (look, turn) in new[] { ("looking on into the forest", way), ("looking back at the wreck", way + 180f) })
                {
                    O.Move.Place(there, turn);
                    yield return Real(20f);
                    yield return Stretched($"{off:0} M OFF THE HULL, {look}", 8f);
                    stills = true;
                    yield return Still($"3_{off:0}m_{(turn == way ? "on" : "back")}");
                    stills = false;
                    Standing($"{off:0} m off, {look}");
                }
                yield return Suspects($"{off:0} m off the hull, looking back at the wreck");
                O.Move.Place(mid, way);
                yield return Real(20f);
                Standing("in the middle of the forest");
                yield return Suspects("in the middle of the forest");
            }

            // 5: the scripts by name, last of all: the profiler's own store fills the memory
            O.Move.Place(hull, yaw0);
            yield return Real(20f);
            yield return Marks("hull", true);
            yield return Real(6f);
            yield return Marks("hull", false);
            Say("5 THE SAME 500 M AGAIN, with the profiler on (its times are too high: only the shares count)");
            yield return Marks("walk", true);
            yield return Slide(hull, way, m);
            yield return Marks("walk", false);
            End(0);
        }
        void End(int code)
        {
            Say($"=== the end, {code} ===");
            Over = true;
            if (!Application.isEditor) Application.Quit(code);
        }

        // ---- standing ----
        IEnumerator Stretched(string name, float s)
        {
            Open();
            yield return Real(s);
            Say($"{name}: {Line(Shut())}");
            Say("   " + Counters());
        }

        // ---- every time marker of the main thread, summed over a stretch: it costs time itself, so it never runs while the frames are timed ----
        readonly List<(string name, ProfilerRecorder rec)> marks = new List<(string, ProfilerRecorder)>();
        double[] markSum, markTop;
        int markN;
        bool marking;
        IEnumerator Marks(string name, bool begin)
        {
            if (Stretch != null)
            {
                // the editor's profiler gives more: self time and garbage by name
                Stretch(name, begin);
                yield return null;
                yield break;
            }
            if (begin)
            {
                var hs = new List<ProfilerRecorderHandle>();
                ProfilerRecorderHandle.GetAvailable(hs);
                foreach (var h in hs)
                {
                    var d = ProfilerRecorderHandle.GetDescription(h);
                    if (d.UnitType != ProfilerMarkerDataUnit.TimeNanoseconds) continue;
                    var r = new ProfilerRecorder(h, 1, ProfilerRecorderOptions.Default | ProfilerRecorderOptions.CollectOnlyOnCurrentThread);
                    r.Start();
                    marks.Add((d.Name, r));
                }
                markSum = new double[marks.Count];
                markTop = new double[marks.Count];
                markN = 0;
                marking = true;
                yield break;
            }
            marking = false;
            var order = Enumerable.Range(0, marks.Count).OrderByDescending(i => markSum[i]).Take(60).ToList();
            Say($"   markers of the main thread, ms a frame (a marker holds what runs inside it), {marks.Count} watched, {markN} frames:");
            foreach (int i in order)
            {
                double v = markSum[i] / Math.Max(1, markN) * 1e-6;
                if (v < 0.05) break;
                Say($"      {v,7:0.00}  top {markTop[i] * 1e-6,7:0.0}  {marks[i].name}");
            }
            foreach (var x in marks) x.rec.Dispose();
            marks.Clear();
        }
        void LateUpdate()
        {
            if (!marking) return;
            markN++;
            for (int i = 0; i < marks.Count; i++)
            {
                double v = marks[i].rec.LastValue;
                markSum[i] += v;
                if (v > markTop[i]) markTop[i] = v;
            }
        }

        // ---- the way ----
        float BestWay(Vector3 from, float m, out int most)
        {
            most = -1;
            float best = 0f;
            var view = DeadForestView.I;
            string given = Arg("-lagYaw", "");
            if (given != "") return float.Parse(given, Inv);
            for (int a = 0; a < 360; a += 15)
            {
                var d = Quaternion.Euler(0f, a, 0f) * Vector3.forward;
                int n = 0;
                bool wet = false;
                for (float s = 0f; s <= m; s += 10f)
                {
                    var p = from + d * s;
                    if (T.Gen.Valley.WaterWithin(p.x, p.z, 1f)) wet = true;
                    if (view && view.Forest != null) n += TreesAt(view, p);
                }
                if (wet) n /= 4;
                if (n <= most) continue;
                most = n;
                best = a;
            }
            return best;
        }
        static int TreesAt(DeadForestView view, Vector3 p)
        {
            // the seed's own answer, whether or not the tile is up
            int n = 0;
            int i0 = Mathf.FloorToInt(p.x / DeadForest.CellM), j0 = Mathf.FloorToInt(p.z / DeadForest.CellM);
            for (int i = -2; i <= 2; i++)
                for (int j = -2; j <= 2; j++)
                    if (view.Forest.TreeInCell(new Vector2Int(i0 + i, j0 + j), out _)) n++;
            return n;
        }
        IEnumerator Slide(Vector3 from, float yaw, float m)
        {
            var d = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            float done = 0f;
            O.Move.Place(from, yaw);
            yield return Real(1f);
            for (int part = 1; done < m; part++)
            {
                float to = Mathf.Min(m, part * 100f);
                Open();
                while (done < to)
                {
                    done += 4f * Mathf.Min(Time.unscaledDeltaTime, 0.25f);
                    T.Player.Place(from + d * done, yaw);
                    yield return null;
                }
                Part(part, Shut());
                if (stills) yield return Still($"2_{part * 100}m");
            }
            stills = false;
        }
        // the same places in the editor and in a build, to be set side by side
        bool stills = true;
        IEnumerator Still(string name)
        {
            ScreenCapture.CaptureScreenshot(Path.Combine(dir, name + ".png"));
            yield return Real(0.7f);
        }
        IEnumerator Walk(Vector3 from, float yaw, float m)
        {
            kb = InputSystem.AddDevice<Keyboard>("LagKeyboard");
            O.Move.Place(from, yaw);
            yield return Real(1f);
            run = true;
            var last = T.Player.transform.position;
            var stuckAt = last;
            float stuckT = Time.realtimeSinceStartup, walked = 0f, end = stuckT + 400f;
            for (int part = 1; walked < m && Time.realtimeSinceStartup < end; part++)
            {
                Open();
                while (walked < Mathf.Min(m, part * 100f) && Time.realtimeSinceStartup < end)
                {
                    var p = T.Player.transform.position;
                    walked += new Vector2(p.x - last.x, p.z - last.z).magnitude;
                    last = p;
                    if (Has("-lagStops")) StopSeen(p, walked);
                    if (Time.realtimeSinceStartup - stuckT > 2f)
                    {
                        T.Camera.Yaw = (p - stuckAt).magnitude < 1.5f ? T.Camera.Yaw + 55f : Mathf.MoveTowardsAngle(T.Camera.Yaw, yaw, 30f);
                        stuckT = Time.realtimeSinceStartup;
                        stuckAt = p;
                    }
                    yield return null;
                }
                Part(part, Shut());
            }
            run = false;
            if (Has("-lagStops")) StopsOut();
            yield return Real(1f);
            InputSystem.RemoveDevice(kb);
            kb = null;
        }
        // WALK-PROOF-1 (measuring only, with -lagStops): each frame over 100 ms while he walks: the time, where he stands, how far walked, and
        // which lines he crossed in it or the three frames before (a frame's own time shows in the NEXT frame's delta): the forest tile
        // (DeadForestView, 27.2 m), squares of 10, 16, 32 and 64 m (WoodScatter, CraftSlice, SwarmRig/LandFacts/ground chunks, ItemsRig) and the ground window's shift
        static readonly float[] StopGrids = { DeadForestView.TileCells * 3.4f, 10f, 16f, 32f, 64f };
        static readonly string[] StopNames = { "forest tile 27.2", "10 m", "16 m", "32 m", "64 m" };
        readonly List<string> stopLines = new List<string>(); readonly string[] crossed = new string[4]; Vector2Int[] stopKeys; int stopShifts = -1, stopN; float stopT0 = -1f, lastStopWalked = -1f;
        // WALK-PROOF-1 (-lagStops): each script hooked to the camera's start of drawing (RenderPipelineManager.beginCameraRendering) is timed by name:
        // just before the picture its list is swapped for one timed caller, and put back at the next Update (the profiler shows only the hook's total)
        static FieldInfo camField; Delegate camReal; bool camTimed; Action<ScriptableRenderContext, Camera> camCaller;
        readonly Dictionary<string, double> camNow = new Dictionary<string, double>(); readonly Queue<Dictionary<string, double>> camLast = new Queue<Dictionary<string, double>>();
        void CamIn()
        {
            if (camTimed || !Has("-lagStops")) return;
            if (camField == null) camField = typeof(RenderPipelineManager).GetFields(BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public).FirstOrDefault(f => f.Name.Contains("beginCameraRendering") && typeof(Delegate).IsAssignableFrom(f.FieldType));
            if (camField == null) return;
            camReal = camField.GetValue(null) as Delegate; if (camReal == null) return;
            var list = camReal.GetInvocationList();
            if (camCaller == null) camCaller = (ctx, cam) =>
            {
                foreach (var d in camList)
                {
                    long t = System.Diagnostics.Stopwatch.GetTimestamp();
                    try { ((Action<ScriptableRenderContext, Camera>)d)(ctx, cam); } catch (Exception e) { Debug.LogException(e); }
                    string k = (d.Target != null ? d.Target.GetType().Name : d.Method.DeclaringType?.Name) + "." + d.Method.Name;
                    camNow.TryGetValue(k, out double was); camNow[k] = was + (System.Diagnostics.Stopwatch.GetTimestamp() - t) * 1000.0 / System.Diagnostics.Stopwatch.Frequency;
                }
            };
            camList = list; camField.SetValue(null, camCaller); camTimed = true;
        }
        Delegate[] camList = new Delegate[0];
        void CamBack()
        {
            var now = camField.GetValue(null) as Delegate; // anything hooked while the timed caller stood is kept
            var added = now == null ? new Delegate[0] : now.GetInvocationList().Where(d => !Equals(d, camCaller)).ToArray();
            camField.SetValue(null, Delegate.Combine(new[] { camReal }.Concat(added).ToArray())); camTimed = false;
            camLast.Enqueue(new Dictionary<string, double>(camNow)); camNow.Clear(); while (camLast.Count > 3) camLast.Dequeue();
        }
        string CamTop()
        {
            var sum = new Dictionary<string, double>(); foreach (var f in camLast) foreach (var kv in f) { sum.TryGetValue(kv.Key, out double w); sum[kv.Key] = Math.Max(w, kv.Value); }
            var top = sum.Where(kv => kv.Value >= 2.0).OrderByDescending(kv => kv.Value).Take(4).Select(kv => $"{kv.Key} {kv.Value:0} ms");
            return top.Any() ? string.Join(", ", top) : "no camera hook over 2 ms";
        }
        void StopSeen(Vector3 p, float walked)
        {
            if (stopT0 < 0f) { stopT0 = Time.realtimeSinceStartup; Application.onBeforeRender += CamIn; }
            var now = new string[StopGrids.Length]; var keys = new Vector2Int[StopGrids.Length]; var c = new List<string>();
            for (int i = 0; i < StopGrids.Length; i++) { keys[i] = new Vector2Int(Mathf.FloorToInt(p.x / StopGrids[i]), Mathf.FloorToInt(p.z / StopGrids[i])); if (stopKeys != null && keys[i] != stopKeys[i]) c.Add(StopNames[i]); }
            int sh = T.Window != null ? T.Window.Shifts : -1; if (stopShifts >= 0 && sh != stopShifts) c.Add("ground window shift"); stopShifts = sh; stopKeys = keys;
            for (int i = crossed.Length - 1; i > 0; i--) crossed[i] = crossed[i - 1]; crossed[0] = string.Join("+", c);
            float ms = Time.unscaledDeltaTime * 1000f; if (ms <= 100f) return; stopN++;
            var all = crossed.Where(x => !string.IsNullOrEmpty(x)).Distinct().ToList();
            stopLines.Add($"   stop {stopN}: {ms:0} ms at {Time.realtimeSinceStartup - stopT0:0.0} s, walked {walked:0.0} m{(lastStopWalked >= 0f ? $" ({walked - lastStopWalked:0.0} m after the last)" : "")}, at {p.x:0.0}, {p.z:0.0}; frame {Time.frameCount}; crossed {(all.Count > 0 ? string.Join(", ", all) : "nothing")}; camera hooks (slowest of the last 3 frames): {CamTop()}");
            lastStopWalked = walked;
        }
        void StopsOut()
        {
            Application.onBeforeRender -= CamIn; if (camTimed) CamBack();
            Say($"camera hooks timed: {(camField != null ? camField.Name + ", " + camList.Length + " hooks: " + string.Join(", ", camList.Select(d => (d.Target != null ? d.Target.GetType().Name : "?") + "." + d.Method.Name)) : "NOT FOUND, no hook times")}"); Say($"STOPS OVER 100 MS while he walked ({(Has("-lagNoShift") ? "walking" : "running, W + Shift")}): {stopN}");
            foreach (var l in stopLines) Say(l);
            File.WriteAllLines(Path.Combine(dir, "stops.txt"), stopLines);
        }
        void Part(int part, Frames f)
        {
            Say($"   {part * 100 - 100}-{part * 100} m: {Line(f)}");
            Say("      " + Counters());
            Say($"      {Mem()}; trees up {(DeadForestView.I ? DeadForestView.I.TreesUp : 0)}, wood pieces {W.W.Pieces.Count}, wood drawn {(W.Draw != null ? W.Draw.Instances : 0)}, renderers {FindObjectsByType<Renderer>(FindObjectsSortMode.None).Length}, colliders {FindObjectsByType<Collider>(FindObjectsSortMode.None).Length}");
        }

        // ---- what stands in the picture ----
        static string Short(string n)
        {
            var b = new StringBuilder();
            foreach (char c in n)
            {
                if (char.IsDigit(c) || c == '(') break;
                b.Append(c);
            }
            string s = b.ToString().Trim();
            return s == "" ? "#" : s;
        }
        static string Family(Component r)
        {
            string s = Short(r.name);
            var root = r.transform.root;
            var up = r.transform.parent;
            string mid = up && up != root ? Short(up.name) + " / " : "";
            return (root == r.transform ? "" : Short(root.name) + " / ") + mid + s;
        }
        void Standing(string where)
        {
            var rs = FindObjectsByType<Renderer>(FindObjectsSortMode.None);
            int inView = rs.Count(r => r.isVisible), cast = rs.Count(r => r.enabled && r.shadowCastingMode != ShadowCastingMode.Off);
            Say($"   WHAT IS UP {where}: {rs.Length} renderers, {inView} in some view, {cast} cast shadows; {FindObjectsByType<Collider>(FindObjectsSortMode.None).Length} colliders; {FindObjectsByType<Rigidbody>(FindObjectsSortMode.None).Length} rigid bodies; {FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None).Length} scripts; {FindObjectsByType<Transform>(FindObjectsSortMode.None).Length} transforms; {FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None).Length} particle systems; cameras {string.Join(", ", Camera.allCameras.Select(c => c.name))}");
            foreach (var g in rs.GroupBy(Family).OrderByDescending(g => g.Count(r => r.isVisible)).Take(25))
                Say($"      {g.Count(),5} ({g.Count(r => r.isVisible),4} in view, {g.Count(r => r.enabled && r.shadowCastingMode != ShadowCastingMode.Off),4} cast)  {g.Key}  [{g.First().GetType().Name}, {g.SelectMany(r => r.sharedMaterials).Where(x => x).Distinct().Count()} materials, {g.SelectMany(r => r.sharedMaterials).Where(x => x).Select(x => x.shader.name).FirstOrDefault()}]");
            var ls = FindObjectsByType<Light>(FindObjectsSortMode.None).Where(l => l.enabled && l.intensity > 0f).ToList();
            Say($"   LIGHTS {where}: {ls.Count} on, {ls.Count(l => l.shadows != LightShadows.None)} with shadows (a point light draws its casters 6 times)");
            foreach (var l in ls.OrderByDescending(l => l.shadows != LightShadows.None).Take(24)) Say($"      {l.type}, range {l.range:0.0}, strength {l.intensity:0.0}, shadows {l.shadows}, {Vector3.Distance(l.transform.position, T.Player.transform.position):0} m off  {Family(l)}");
        }

        // ---- memory ----
        static string MB(long b) => (b / 1048576.0).ToString("0", Inv);
        static string Mem()
        {
            long mono = Profiler.GetMonoUsedSizeLong(), monoH = Profiler.GetMonoHeapSizeLong(), used = Profiler.GetTotalAllocatedMemoryLong(), res = Profiler.GetTotalReservedMemoryLong(), gfx = Profiler.GetAllocatedMemoryForGraphicsDriver();
            long proc = 0;
            try
            {
                var p = System.Diagnostics.Process.GetCurrentProcess();
                proc = p.PrivateMemorySize64;
            }
            catch (Exception)
            {
                // not in this kind of player
            }
            using var sys = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "System Used Memory", 1);
            return $"memory: Unity {MB(used)} MB used of {MB(res)} held, scripts {MB(mono)} of {MB(monoH)}, graphics {MB(gfx)}, the whole process {MB(proc)}";
        }
        readonly Dictionary<string, long> before = new Dictionary<string, long>();
        void Memory(string where)
        {
            Say($"   MEMORY {where}: {Mem()}");
            var all = Resources.FindObjectsOfTypeAll<UnityEngine.Object>();
            var kinds = new Dictionary<string, (int n, long b)>();
            foreach (var o in all)
            {
                string k = o.GetType().Name;
                kinds.TryGetValue(k, out var v);
                kinds[k] = (v.n + 1, v.b + Profiler.GetRuntimeMemorySizeLong(o));
            }
            foreach (var kv in kinds.OrderByDescending(x => x.Value.b).Take(12))
            {
                before.TryGetValue(kv.Key, out long was);
                Say($"      {MB(kv.Value.b),6} MB  {kv.Value.n,6}  {kv.Key}{(was > 0 ? $"  ({(kv.Value.b - was) / 1048576.0:+0;-0;0} MB since last)" : "")}");
                before[kv.Key] = kv.Value.b;
            }
            foreach (var (title, set) in new (string, IEnumerable<UnityEngine.Object>)[] { ("TEXTURES", all.OfType<Texture>()), ("MESHES", all.OfType<Mesh>()) })
            {
                Say($"      {title} by name:");
                foreach (var g in set.GroupBy(o => Short(o.name)).Select(g => (g.Key, n: g.Count(), b: g.Sum(o => Profiler.GetRuntimeMemorySizeLong(o)))).OrderByDescending(g => g.b).Take(14)) Say($"         {MB(g.b),6} MB  {g.n,5}  {g.Key}");
            }
            all = null;
        }

        // ---- the suspects ----
        // off and on in turn, five times: each off is set against the on before and after it, so neither a drift of the machine nor
        // one busy moment counts as a gain. The middle of the five is the answer, the least and the most show how sure it is
        const int Rounds = 5;
        IEnumerator Off(string name, Action off, Action back)
        {
            var onF = new List<Frames>();
            var offF = new List<Frames>();
            string err = null, batches = "", full = "";
            string Draws() => string.Join(", ", counts.Where(c => c.N > 0 && (c.Name.StartsWith("Draw") || c.Name.StartsWith("SetPass") || c.Name.StartsWith("Tri") || c.Name.StartsWith("Shadow"))).Select(c => $"{c.Name.Replace(" Count", "").ToLowerInvariant()} {c.Sum / c.N:0}"));
            void Do(Action a)
            {
                try
                {
                    a();
                }
                catch (Exception e)
                {
                    err = e.GetType().Name + " " + e.Message;
                }
            }
            for (int i = 0; i <= Rounds; i++)
            {
                yield return Real(0.35f);
                Open();
                yield return Real(0.8f);
                onF.Add(Shut());
                if (i == 0) full = Draws();
                if (i == Rounds) break;
                Do(off);
                yield return Real(0.35f);
                Open();
                yield return Real(0.8f);
                offF.Add(Shut());
                if (i == 0) batches = Draws();
                Do(back);
            }
            List<double> Gain(Func<Frames, List<double>> of) => Enumerable.Range(0, Rounds).Select(i => (Frames.At(of(onF[i]), 0.5) + Frames.At(of(onF[i + 1]), 0.5)) / 2 - Frames.At(of(offF[i]), 0.5)).ToList();
            var g = Gain(f => f.Ms);
            double was = Frames.At(onF.SelectMany(f => f.Ms).ToList(), 0.5);
            Say($"      {Frames.At(g, 0.5),6:0.00} ms saved of {was:0.0} (least {g.Min():0.0}, most {g.Max():0.0}; main {Frames.At(Gain(f => f.Cpu), 0.5):0.0}, render thread {Frames.At(Gain(f => f.Render), 0.5):0.0}, card {Frames.At(Gain(f => f.Gpu), 0.5):0.0})  {name}; with it: {full}; without: {batches}{(err != null ? "  !! " + err : "")}");
        }
        IEnumerator Suspects(string where)
        {
            Say($"3 EACH SUSPECT OFF IN TURN, {where} (frame time, off and on five times each)");
            yield return Off("nothing (how much the reading itself moves)", () => { }, () => { });
            var cam = Camera.main;
            var data = cam ? cam.GetUniversalAdditionalCameraData() : null;
            if (cam)
            {
                int mask = cam.cullingMask;
                yield return Off("ALL drawing of the world (what is left is scripts, HUD and the editor)", () => cam.cullingMask = 0, () => cam.cullingMask = mask);
                if (data)
                {
                    bool post = data.renderPostProcessing;
                    yield return Off("the effects after the picture (bloom, colours, ...)", () => data.renderPostProcessing = false, () => data.renderPostProcessing = post);
                }
            }
            var urp = GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
            if (urp)
            {
                float scale = urp.renderScale;
                yield return Off("a picture of half the width and height (is the card the limit?)", () => urp.renderScale = 0.5f, () => urp.renderScale = scale);
                float sd = urp.shadowDistance;
                bool opaque = urp.supportsCameraOpaqueTexture;
                yield return Off("the copy of the picture for clear things (opaque texture)", () => urp.supportsCameraOpaqueTexture = false, () => urp.supportsCameraOpaqueTexture = opaque);
            }
            foreach (var f in Resources.FindObjectsOfTypeAll<ScriptableRendererFeature>().Where(f => f.isActive).ToList())
                yield return Off($"the drawing step {f.name}", () => f.SetActive(false), () => f.SetActive(true));
            var ls = FindObjectsByType<Light>(FindObjectsSortMode.None).Where(l => l.enabled).ToList();
            foreach (var (what, set) in new[] { ("the sun's shadows", ls.Where(l => l.type == LightType.Directional && l.shadows != LightShadows.None).ToList()), ("the shadows of all other lights", ls.Where(l => l.type != LightType.Directional && l.shadows != LightShadows.None).ToList()) })
            {
                var had = set.Select(l => l.shadows).ToList();
                yield return OffHeld($"{what} ({set.Count})", () => { foreach (var l in set) if (l) l.shadows = LightShadows.None; }, () => { for (int i = 0; i < set.Count; i++) if (set[i]) set[i].shadows = had[i]; });
            }
            var others = ls.Where(l => l.type != LightType.Directional).ToList();
            yield return OffHeld($"all lights but the sun ({others.Count})", () => { foreach (var l in others) if (l) l.enabled = false; }, () => { foreach (var l in others) if (l) l.enabled = true; });
            // the wood's one batch: nothing to draw while its count is nought
            var wood = W.Draw;
            var tot = typeof(WoodDraw).GetField("total", BindingFlags.Instance | BindingFlags.NonPublic);
            if (wood != null && tot != null)
            {
                int n = (int)tot.GetValue(wood);
                yield return OffHeld($"the drawing of all wood in its one batch ({n} parts)", () => tot.SetValue(wood, 0), () => tot.SetValue(wood, n));
            }
            // the biggest families of things drawn one by one
            var rs = FindObjectsByType<Renderer>(FindObjectsSortMode.None).Where(r => r.enabled).ToList();
            foreach (var g in rs.GroupBy(r => r.transform.root.name.StartsWith("Crash site") ? "Crash site / all" : Family(r)).OrderByDescending(g => g.Count(r => r.isVisible)).Take(9).ToList())
            {
                var list = g.ToList();
                yield return Off($"drawing: {list.Count} x {g.Key}", () => { foreach (var r in list) if (r) r.forceRenderingOff = true; }, () => { foreach (var r in list) if (r) r.forceRenderingOff = false; });
            }
            // the sums the ranked list needs: every small thing on the ground, their shadows alone, and the standing forest
            var things = rs.Where(r => r.transform.root.name == "Terrain" && Short(r.name) == "shape").ToList();
            yield return Off($"drawing: ALL {things.Count} parts of things on the ground (stones, reeds, ...)", () => { foreach (var r in things) if (r) r.forceRenderingOff = true; }, () => { foreach (var r in things) if (r) r.forceRenderingOff = false; });
            var casts = things.Where(r => r.shadowCastingMode == ShadowCastingMode.On).ToList();
            yield return Off($"only the SHADOWS of {casts.Count} of those parts", () => { foreach (var r in casts) if (r) r.shadowCastingMode = ShadowCastingMode.Off; }, () => { foreach (var r in casts) if (r) r.shadowCastingMode = ShadowCastingMode.On; });
            var trees = rs.OfType<MeshRenderer>().Where(r => r.TryGetComponent<MeshFilter>(out var mf) && mf.sharedMesh && mf.sharedMesh.name.StartsWith("forest ")).Cast<Renderer>().ToList();
            yield return Off($"drawing: ALL {trees.Count} pieces of the standing forest", () => { foreach (var r in trees) if (r) r.forceRenderingOff = true; }, () => { foreach (var r in trees) if (r) r.forceRenderingOff = false; });
            // the HUD
            var cs = FindObjectsByType<Canvas>(FindObjectsSortMode.None).Where(c => c.enabled && c.isRootCanvas).ToList();
            yield return Off($"the HUD's canvases ({cs.Count})", () => { foreach (var c in cs) if (c) c.enabled = false; }, () => { foreach (var c in cs) if (c) c.enabled = true; });
            var sim = Physics.simulationMode;
            yield return Off("the physics step", () => Physics.simulationMode = SimulationMode.Script, () => Physics.simulationMode = sim);
        }
        // the same, for what the game itself sets again each frame
        Action held;
        IEnumerator OffHeld(string name, Action off, Action back) => Off(name, () => { held = off; Application.onBeforeRender += Hold; off(); }, () => { Application.onBeforeRender -= Hold; back(); });
        void Hold() => held?.Invoke();
        void OnDestroy()
        {
            Application.onBeforeRender -= Hold;
            foreach (var c in counts) c.Rec.Dispose();
        }
    }
}
