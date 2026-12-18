using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GE.Survival.Fire;
using GE.Survival.FireScene;
using GE.Survival.Loop.BuildPlay;
using Unity.Profiling;
using UnityEditor;
using UnityEditor.Profiling;
using UnityEditor.SceneManagement;
using UnityEditorInternal;
using UnityEngine;

namespace GE.Survival.Loop.EditorTools
{
    // BUILD-PLAY-1 note 4 (the director 12-18: 50 sticks in the fire, the frame rate fell): MEASURE ONLY. In Survival_BuildPlay,
    // loose sticks are thrown into the camp fire, 0 -> 10 -> 25 -> 50, each count left to catch, then timed in real time (no capture
    // frame rate): the frame time (mean, p95), the main and render thread, draw calls, the fire model's own step time (WoodFire.StepMs),
    // the lights on, and the profiler's hierarchy on the main thread (the costliest markers by self time; the wood, fire, physics,
    // shadow and render markers by total). WINDOWED:
    //   Unity -projectPath . -executeMethod GE.Survival.Loop.EditorTools.LoopTools.BurnBench -logFile <log>
    public static partial class LoopTools
    {
        static bool benchBundles;
        public static void BurnBench() { benchBundles = false; BurnBenchStart(); }
        public static void BurnBenchBundles() { benchBundles = true; BurnBenchStart(); }
        static void BurnBenchStart()
        {
            running = true; errors = 0; firstError = ""; fails.Clear();
            Application.logMessageReceived += OnLog;
            EditorSceneManager.OpenScene(BuildPlayScenePath);
            jobs.Clear(); jobs.Push(BurnBenchRun()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step;
            EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }

        static IEnumerator BurnBenchRun()
        {
            float t = Time.time; BuildPlayRules bp = null;
            while ((W == null || !W.Ready || L == null || (bp = Object.FindAnyObjectByType<BuildPlayRules>()) == null || bp.Relaid < 3) && Time.time - t < 120f) yield return null;
            var rig = W; var ls = L.settings; var o = O; var cam = o.Valley.Camera.transform;
            Time.captureFramerate = 0; ls.stickBundles = benchBundles; Debug.Log($"LOOPC BURN stick bundles {(benchBundles ? "ON" : "OFF")}");
            yield return Seconds(3f);
            var fire = rig.CampAt; var rnd = new System.Random(18);
            // the view: the player's own, 2.5 m from the fire, looking at it (the flames in the frame, as he had them)
            var pl = o.Valley.Player.transform; var off = Flat(pl.position - fire).normalized; if (off.sqrMagnitude < 0.1f) off = Vector3.back;
            var stand = fire + off * 2.5f; stand.y = o.Valley.Ground.SurfaceHeight(stand.x, stand.z); yield return Walk(stand, 0.3f, 30f); yield return Aim(fire, 0.5f);
            measured.Clear(); int thrown = 0; var rows = new List<string>();
            foreach (int want in new[] { 0, 10, 25, 50 })
            {
                for (; thrown < want; thrown++)
                {
                    float a = (float)rnd.NextDouble() * Mathf.PI * 2f, r = 0.45f * Mathf.Sqrt((float)rnd.NextDouble()), yaw = (float)rnd.NextDouble() * 360f;
                    var at = fire + new Vector3(Mathf.Cos(a) * r, 0.25f, Mathf.Sin(a) * r); var dir = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
                    var s = rig.W.MakeOf("stick", ls.stickCm, ls.stickLenM, 0.12f, at - dir * (ls.stickLenM * 0.5f), at + dir * (ls.stickLenM * 0.5f));
                    rig.W.Pieces.Add(s); rig.PlaceAt(s, at, dir);
                    if (thrown % 5 == 4) yield return null;
                }
                // let them catch (the director put them in and watched)
                yield return Seconds(want == 0 ? 2f : 25f);
                yield return Aim(fire, 0.5f);
                rows.Add($"{want} sticks"); yield return Measure(want);
                if (want == 50) Shot(benchBundles ? "bp_7_fire_50_sticks_bundled" : "bp_7_fire_50_sticks_loose", fire + Vector3.Cross(Vector3.up, off) * 3.2f + Vector3.up * 1.4f, fire + Vector3.up * 0.5f, $"BUILD-PLAY-1 note 4: 50 sticks thrown into the camp fire, {(benchBundles ? "joined into one bundle piece" : "loose (as before)")}");
            }
            Debug.Log("LOOPC BURN TABLE\n" + string.Join("\n", rows.Select((r, i) => r + " | " + measured[i])));
            Done();
        }

        // ---- one timing window: 150 real frames ----
        static readonly List<string> measured = new List<string>();
        static IEnumerator Measure(int sticks)
        {
            var rig = W;
            using var mainT = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "CPU Main Thread Frame Time", 200);
            using var rendT = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "CPU Render Thread Frame Time", 200);
            using var draws = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count", 200);
            using var shadowCasters = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Shadow Casters Count", 200);
            ProfilerDriver.ClearAllFrames(); ProfilerDriver.profileEditor = false; ProfilerDriver.enabled = true; UnityEngine.Profiling.Profiler.enabled = true;
            yield return null; yield return null;
            int f0 = ProfilerDriver.lastFrameIndex;
            var bodies = rig.Bodies; double b0 = bodies != null ? bodies.MsSum : 0; int bn0 = bodies != null ? bodies.MsN : 0;
            double cost0 = rig.CostMs; int steps0 = rig.CostSteps; var dts = new List<float>(); int frames = 150;
            for (int i = 0; i < frames; i++) { yield return null; dts.Add(Time.unscaledDeltaTime * 1000f); }
            int f1 = ProfilerDriver.lastFrameIndex; double cost = rig.CostMs - cost0; int steps = rig.CostSteps - steps0;
            ProfilerDriver.enabled = false; double bodyMs = bodies != null ? (bodies.MsSum - b0) / frames : 0; var lw = rig.GetComponent<LoopWood>(); string bun = lw ? $"bundles: {lw.BundleN.Count} holding {lw.BundleN.Values.Sum()} sticks" : "";
            dts.Sort(); float mean = dts.Average(), p95 = dts[(int)(dts.Count * 0.95f)];
            double Avg(ProfilerRecorder p) { int c = Mathf.Min(p.Capacity, p.Count); if (c == 0) return -1; double s = 0; for (int i = 0; i < c; i++) s += p.GetSample(i).Value; return s / c; }
            int burning = 0, hot = 0, lights = 0, pieces = 0; foreach (var p in rig.W.Pieces) { pieces++; bool h = false; foreach (var sg in p.S) { if (sg.S == SegState.Burning) burning++; if (sg.S == SegState.Burning || sg.S == SegState.Ember) h = true; } if (h) hot++; }
            float fireKw = 0f, flameM = 0f; foreach (var gr in rig.W.Groups) if (!gr.Held && gr.Kw > fireKw) { fireKw = gr.Kw; flameM = gr.FlameM; }
            foreach (var lt in Object.FindObjectsByType<Light>(FindObjectsSortMode.None)) if (lt.enabled && lt.gameObject.activeInHierarchy) lights++;
            // the profiler's main thread over the window: self and total ms per frame by marker
            var self = new Dictionary<string, double>(); var total = new Dictionary<string, double>(); int nf = 0;
            var kids = new List<int>();
            for (int f = Mathf.Max(f0 + 1, ProfilerDriver.firstFrameIndex); f <= f1; f++)
            {
                using var v = ProfilerDriver.GetHierarchyFrameDataView(f, 0, HierarchyFrameDataView.ViewModes.MergeSamplesWithTheSameName, HierarchyFrameDataView.columnSelfTime, false);
                if (v == null || !v.valid) continue; nf++;
                var stack = new Stack<int>(); stack.Push(v.GetRootItemID());
                while (stack.Count > 0)
                {
                    int id = stack.Pop(); kids.Clear(); v.GetItemChildren(id, kids); foreach (var c in kids) stack.Push(c);
                    if (id == v.GetRootItemID()) continue;
                    string n = v.GetItemName(id); double sm = v.GetItemColumnDataAsFloat(id, HierarchyFrameDataView.columnSelfTime), tm = v.GetItemColumnDataAsFloat(id, HierarchyFrameDataView.columnTotalTime);
                    self[n] = (self.TryGetValue(n, out var a) ? a : 0) + sm; total[n] = (total.TryGetValue(n, out var b) ? b : 0) + tm;
                }
            }
            string Top(Dictionary<string, double> d, System.Func<string, bool> keep, int n) => string.Join("; ", d.Where(kv => keep(kv.Key)).OrderByDescending(kv => kv.Value).Take(n).Select(kv => $"{kv.Key} {kv.Value / Mathf.Max(1, nf):0.00}"));
            string[] skip = { "EditorLoop", "PlayerLoop", "WaitForTargetFPS", "Idle", "Semaphore.WaitForSignal", "Gfx.WaitForPresentOnGfxThread", "Gfx.WaitForGfxCommandsFromMainThread", "Gfx.PresentFrame" };
            string topSelf = Top(self, k => !skip.Contains(k), 10);
            string ours = Top(total, k => k.Contains("Wood") || k.Contains("Fire") || k.Contains("Flame") || k.Contains("Hold") || k.Contains("Loop") || k.StartsWith("Physics") || k.Contains("Shadow") || k.Contains("RenderCamera") || k.Contains("Inl_") || k.Contains("UniversalRenderPipeline.Render") || k.Contains("FixedUpdate.Physics") || k.Contains("BehaviourUpdate"), 16);
            Debug.Log($"LOOPC BURN {sticks} sticks: frame {mean:0.0} ms mean, {p95:0.0} ms p95 ({1000f / mean:0} fps); main thread {Avg(mainT) * 1e-6:0.0} ms, render thread {Avg(rendT) * 1e-6:0.0} ms; draw calls {Avg(draws):0}, shadow casters {Avg(shadowCasters):0}; " +
                $"the fire model {cost / Mathf.Max(1, frames):0.00} ms a frame ({steps} steps, {cost / Mathf.Max(1, steps):0.00} ms a step); pieces {pieces}, hot {hot}, burning segments {burning}, lights on {lights}; the fire {fireKw:0.0} kW, flames {flameM:0.00} m; the wood bodies {bodyMs:0.00} ms a frame; {bun}; profiler frames {nf}");
            Debug.Log($"LOOPC BURN {sticks} sticks: the costliest by self time (ms a frame): {topSelf}");
            Debug.Log($"LOOPC BURN {sticks} sticks: totals (ms a frame): {ours}");
            measured.Add($"{mean:0.0} ms ({1000f / mean:0} fps), p95 {p95:0.0}, main {Avg(mainT) * 1e-6:0.0}, render {Avg(rendT) * 1e-6:0.0}, draws {Avg(draws):0}, fire model {cost / Mathf.Max(1, frames):0.00} ms/frame ({cost / Mathf.Max(1, steps):0.00} a step), bodies {bodyMs:0.00} ms/frame, burning segs {burning}, fire {fireKw:0} kW, flames {flameM:0.00} m");
        }
    }
}
