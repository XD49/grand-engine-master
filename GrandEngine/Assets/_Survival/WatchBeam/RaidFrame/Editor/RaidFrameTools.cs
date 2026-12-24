using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using GE.Survival.Core;
using GE.Survival.CrashWatch;
using GE.Survival.CrashWatch.EditorTools;
using GE.Survival.FireScene;
using GE.Survival.LoopScene.EditorTools;
using GE.Survival.One;
using GE.Survival.Swarm;
using GE.Survival.Terrain;
using GE.Survival.WatchBeam;
using GE.Survival.WatchGaze;
using Unity.Profiling;
using UnityEditor;
using UnityEditor.Profiling;
using UnityEditor.SceneManagement;
using UnityEditorInternal;
using UnityEngine;

namespace GE.Survival.WatchBeam.RaidFrame
{
    // RAID-FRAME-1 (Lead 12-24): where a raid frame goes, on the sleeper play's own raid (seed 1, sleeper 1, nine waves, 40 alive at most).
    // Editor only, no game code changed, switches forced in memory. WINDOWED: -executeMethod GE.Survival.WatchBeam.RaidFrame.RaidFrameTools.RunAndQuit
    // -rfOut <file> [-rfProfile]. Without -rfProfile: the frames alone, then turns with one thing left out. With it: Unity's own profiler,
    // recorded in pieces while the raid runs, read with the game's clock stopped. FORCED: warmth and health, the sleeper's face at 80 C, its
    // thaw held at 0.3 to 0.5 (or the raid ends itself). Its laid fire is lit for real, so the fire's own cost is in the frames.
    public static class RaidFrameTools
    {
        static readonly Stack<IEnumerator> jobs = new Stack<IEnumerator>(); static bool running, prof; static double t0; static string file; static int seedWas;
        static double beatAt, movedAt; static float beatT = -1f; static GE.Survival.Camp.PlayLog hush;
        static string Arg(string n) { var a = System.Environment.GetCommandLineArgs(); int i = System.Array.IndexOf(a, n); return i >= 0 && i + 1 < a.Length ? a[i + 1] : null; }
        public static void RunAndQuit()
        {
            prof = System.Environment.GetCommandLineArgs().Contains("-rfProfile"); file = Arg("-rfOut") ?? Path.Combine(Path.GetTempPath(), "raidframe.txt"); File.WriteAllText(file, "");
            CwTools.Prepare(); GE.Survival.Loop.EditorTools.SleeperStart.Set(true); /* the director's own start: new body, crash world, the Watcher's light, gaze, 12:00 */ var land = LoopSceneTools.Land(); seedWas = land.seed; land.seed = 1; // in memory only
            EditorSceneManager.OpenScene("Assets/_Survival/LoopScene/Scenes/Survival_Loop.unity"); running = true; jobs.Clear(); jobs.Push(Run()); t0 = EditorApplication.timeSinceStartup;
            EditorApplication.update += Step; EditorApplication.delayCall += () => EditorApplication.isPlaying = true;
        }
        static void Done(int code)
        {
            running = false; ProfilerDriver.enabled = false; EditorApplication.update -= Step; LoopSceneTools.Land().seed = seedWas; GE.Survival.Loop.EditorTools.SleeperStart.Set(false, false); WatchBeamRig.Hide = false;
            Say("exit " + code); EditorApplication.Exit(code);
        }
        static void Say(string s) { Debug.Log("RAIDFRAME " + s); File.AppendAllText(file, s + "\n"); }
        static void Step()
        {
            if (!running) return; double rt = EditorApplication.timeSinceStartup;
            if (EditorApplication.isPlaying && !hush) { hush = Object.FindAnyObjectByType<GE.Survival.Camp.PlayLog>(); if (hush) hush.enabled = false; } // else the game pauses itself when another window is in front
            if (EditorApplication.isPlaying && rt - beatAt > 20) { beatAt = rt; if (Time.time != beatT || movedAt < t0) movedAt = rt; beatT = Time.time; if (rt - movedAt > 150) { Say("FROZEN"); Done(4); return; } }
            if (rt - t0 > 1500) { Say("TIMEOUT"); Done(2); return; }
            if (!EditorApplication.isPlaying || jobs.Count == 0) return;
            try { var top = jobs.Peek(); if (top.MoveNext()) { if (top.Current is IEnumerator inner) jobs.Push(inner); } else jobs.Pop(); }
            catch (System.Exception e) { Say("EXCEPTION " + e); Done(3); }
        }
        static TerrainOne T; static OneRig O; static CrashWatchRig R; static SwarmRig rig; static SwarmSleeper sl; static ColdBody cb; static bool hold; static Vector3 Flat(Vector3 v) => new Vector3(v.x, 0f, v.z);
        static void Keep() { if (cb) { cb.Warmth = 100f; cb.Health = 100f; } if (hold && sl) { sl.GateFaceC = 80f; sl.GateLit = 1; if (sl.Thaw > 0.5f) sl.GateSetThaw(0.3f); } }
        static IEnumerator Wait(float s) { float u = Time.time + s; while (Time.time < u) { Keep(); yield return null; } }
        static IEnumerator Until(System.Func<bool> ok, float max) { float u = Time.time + max; while (Time.time < u && !ok()) { Keep(); yield return null; } }

        static IEnumerator Run()
        {
            float t = Time.time; while (Time.time - t < 240f) { T = Object.FindAnyObjectByType<TerrainOne>(); O = Object.FindAnyObjectByType<OneRig>(); R = CrashWatchRig.I; if (T && T.Ready && O && O.Ready && R && R.Built && R.CrashLaid && GazeRig.I && GazeRig.I.Ready && CrashWatchSleepers.Made.Count > 0) break; yield return null; }
            if (CrashWatchSleepers.Made.Count == 0) { Say("the crash world, the gaze or the sleepers did not come up"); Done(2); yield break; }
            cb = Object.FindAnyObjectByType<ColdBody>(); sl = CrashWatchSleepers.Made[0];
            var stand = sl.transform.position + sl.transform.forward * (sl.settings.blockM.z * 0.5f + sl.settings.fireSpotM + 3.5f); stand.y = R.GroundY(stand.x, stand.z); T.Player.Teleport(stand + Vector3.up * 0.5f, T.Player.Yaw);
            yield return Until(() => sl.layFire && sl.LaidPieces > 0, 30f); yield return Wait(2f);
            stand = sl.FireSpot + sl.transform.forward * 3.5f; stand.y = R.GroundY(stand.x, stand.z); T.Player.Teleport(stand + Vector3.up * 0.3f, Quaternion.LookRotation(sl.transform.forward).eulerAngles.y); yield return Wait(3f);
            var wf = Object.FindAnyObjectByType<WoodFireRig>().W; int tw = 0; foreach (var q in wf.Pieces) if (q.Kind == "twig" && Flat(q.Mid - sl.FireSpot).magnitude < 1.2f) { wf.Light(q, q.A, false); tw++; } yield return Wait(5f);
            var cam = T.Camera ? T.Camera.Cam : Camera.main; var rt = new RenderTexture(2560, 1440, 24, RenderTextureFormat.DefaultHDR); var old = cam.targetTexture; cam.targetTexture = rt;
            rig = SwarmRig.I; var life = rig.GetComponent<SwarmLife>(); Say($"seed {T.Seed}, sleeper 1, {(prof ? "PROFILER ON" : "no profiler")}, picture 2560x1440, {O.Clock.Face}; vsync {QualitySettings.vSyncCount}, physics step {Time.fixedDeltaTime * 1000f:0.0} ms; machines alive {rig.Alive}; {tw} twigs of the sleeper's fire lit; the one player {(GE.Survival.Loop.WorldPlayer.PlayOn ? "on" : "off")}");
            yield return Wait(3f);
            if (prof) yield return Record("before the raid", 250); else yield return Frames("before the raid", 10f);
            var snowRig = Object.FindAnyObjectByType<GE.Survival.Snow.SnowRig>(); var snow = (GE.Survival.Snow.SnowTestSettings)typeof(GE.Survival.Snow.SnowRig).GetField("settings", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public).GetValue(snowRig); if (float.TryParse(Arg("-rfEvery"), out float ex)) life.settings.stampEveryM *= ex; if (int.TryParse(Arg("-rfChunks"), out int cx)) snow.drift.chunksPerFrame = cx; if (float.TryParse(Arg("-rfDrift"), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float dx)) snow.drift.sliceBudgetMs = dx;
            Say($"a footprint every {life.settings.stampEveryM:0.00} m walked, at most {snow.drift.chunksPerFrame} ground pieces redrawn a frame, at most {snow.drift.sliceBudgetMs:0.00} ms of snow drift a frame (in memory only)");
            hold = true; yield return Until(() => RaidClock.I && RaidClock.I.Running, 180f); var rc = RaidClock.I; if (!rc || !rc.Running) { Say("the raid did not start"); Done(1); yield break; }
            float tr = Time.time; Say($"the raid starts, {O.Clock.Face}");
            if (!prof)
            {   // the whole raid, wave by wave
                for (int w = 1; w <= 9; w++) { yield return Until(() => rc.Wave >= w, 60f); yield return Frames($"wave {rc.Wave}, {Time.time - tr:0} s in", 0f, () => rc.Wave > w || (w == 9 && Time.time - rc.WaveTimes[8] > 15f)); }
            }
            else { yield return Until(() => rc.Wave >= 5 && rig.Alive >= 20, 150f); yield return Record($"wave {rc.Wave}", 250); yield return Until(() => rig.Alive >= 36, 90f); yield return Record($"wave {rc.Wave}, near the limit", 250); yield return Until(() => rc.Wave >= 9, 90f); yield return Wait(4f); yield return Record("after wave 9", 250); }
            Say($"waves made {string.Join(" ", rc.WaveSizes)}; alive {rig.Alive}; {O.Clock.Face}; breakers {SwarmBreaker.All.Count}");
            if (!prof && !System.Environment.GetCommandLineArgs().Contains("-rfShort"))
            {   // one thing left out at a time, in turn
                int st = life.settings.stampsPerFrame; float ev = life.settings.stampEveryM; int L = cam.cullingMask;
                for (int turn = 1; turn <= 3; turn++) for (int m = 0; m < 6; m++)
                {
                    life.settings.stampsPerFrame = m == 1 ? 0 : st; life.settings.stampEveryM = m == 2 ? ev * 2f : ev; rig.enabled = m != 3; life.enabled = m != 3; cam.cullingMask = m == 4 ? 0 : L; WatchBeamRig.Hide = m == 5; yield return Wait(2f);
                    yield return Frames($"turn {turn}, " + new[] { "as it is", "no footprints", "a footprint every second step", "machines off (not moved, not drawn)", "camera draws nothing", "the Watcher's light not drawn" }[m], 6f);
                }
                life.settings.stampsPerFrame = st; life.settings.stampEveryM = ev; rig.enabled = life.enabled = true; cam.cullingMask = L; WatchBeamRig.Hide = false;
            }
            Say($"at the end: alive {rig.Alive}, he took {(cb ? cb.Deaths : -1)} deaths"); cam.targetTexture = old; rt.Release(); Done(0);
        }

        static readonly string[] marks = { "GE.Chunks.Ring", "GE.Chunks.Recheck", "GE.Chunks.Flush", "GE.Chunks.Bake", "GE.Prints.Late", "GE.Prints.Join", "GE.SnowRig.Late", "GE.FarLand.Late", "GE.Skirts.Late", "GE.MoveRig.Late" };
        static IEnumerator Frames(string name, float secs, System.Func<bool> stop = null)
        {
            var rs = marks.Select(q => ProfilerRecorder.StartNew(ProfilerCategory.Scripts, q)).ToArray(); var mt = ProfilerRecorder.StartNew(ProfilerCategory.Internal, "Main Thread"); var gp = ProfilerRecorder.StartNew(ProfilerCategory.Render, "GPU Frame Time"); var dc = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count"); var ga = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame");
            var v = new double[marks.Length]; double M = 0, G = 0, D = 0, A = 0, sw = 0, lf = 0, alive = 0, wait = 0, waitMax = 0; var fs = new List<float>(); int f0 = Time.frameCount, col = System.GC.CollectionCount(0); var sr = Object.FindAnyObjectByType<GE.Survival.Snow.SnowRig>(); double d0 = sr.StepsDone; float g0 = Time.time, u = Time.time + secs, ft = Time.fixedTime; var life = rig.GetComponent<SwarmLife>();
            while (stop != null ? !stop() : Time.time < u)
            {
                Keep(); if (Time.frameCount != f0) { f0 = Time.frameCount; fs.Add(Time.unscaledDeltaTime * 1000f); for (int i = 0; i < v.Length; i++) v[i] += rs[i].LastValue * 1e-6; M += mt.LastValue * 1e-6; G += gp.LastValue * 1e-6; D += dc.LastValue; A += ga.LastValue / 1024.0; sw += rig.UpdateMs; lf += life.LifeMs; alive += rig.Alive; int wt = T.Chunks.Waiting; wait += wt; waitMax = System.Math.Max(waitMax, wt); }
                yield return null;
            }
            double N = System.Math.Max(1, fs.Count); if (fs.Count > 0)
            {
                float avg = fs.Average(); int over50 = fs.Count(x => x > 50f), over33 = fs.Count(x => x > 33.4f); fs.Sort();
                Say($"FRAMES {name}: alive {alive / N:0}; average {avg:0.0} ms, middle {fs[fs.Count / 2]:0.0}, 95 of 100 under {fs[(int)(fs.Count * 0.95f)]:0.0}, worst {fs[fs.Count - 1]:0.0}; over 33 ms {over33}, over 50 ms {over50} of {fs.Count}; main thread {M / N:0.0}, graphics card {G / N:0.0}; draw calls {D / N:0}; swarm walk and draw lists {sw / N:0.00}, swarm life {lf / N:0.00}; {string.Join(", ", marks.Select((q, i) => $"{q.Substring(3)} {v[i] / N:0.00}"))}; {(Time.fixedTime - ft) / Time.fixedDeltaTime / N:0.0} physics steps a frame; drift steps a second {(sr.StepsDone - d0) / System.Math.Max(0.1f, Time.time - g0):0.0}; ground pieces waiting {wait / N:0.0}, most {waitMax:0}; garbage {A / N:0} KB a frame, {System.GC.CollectionCount(0) - col} collections");
            }
            foreach (var q in rs) q.Dispose(); mt.Dispose(); gp.Dispose(); dc.Dispose(); ga.Dispose();
        }

        // Unity's profiler for n frames of the running raid, then the clock stops and the frames are read
        static IEnumerator Record(string name, int n)
        {
            ProfilerDriver.ClearAllFrames(); ProfilerDriver.profileEditor = false; ProfilerDriver.enabled = true; UnityEngine.Profiling.Profiler.enabled = true; int f0 = Time.frameCount; double al = 0; int an = 0; while (Time.frameCount - f0 < n) { Keep(); al += rig.Alive; an++; yield return null; }
            ProfilerDriver.enabled = false; float ts = Time.timeScale; Time.timeScale = 0f; yield return null; yield return null;
            int a = ProfilerDriver.firstFrameIndex + 3, b = ProfilerDriver.lastFrameIndex - 1; var tree = new Dictionary<string, (double ms, double calls)>(); var self = new Dictionary<string, (double ms, double calls, double kb)>(); var frames = new List<(int f, float ms)>(); var other = new Dictionary<string, (double busy, double wait)>(); int got = 0;
            for (int f = a; f <= b; f++)
            {
                using (var h = ProfilerDriver.GetHierarchyFrameDataView(f, 0, HierarchyFrameDataView.ViewModes.MergeSamplesWithTheSameName, HierarchyFrameDataView.columnTotalTime, false))
                {
                    if (h == null || !h.valid) continue; got++; frames.Add((f, h.frameTimeMs)); Walk(h, h.GetRootItemID(), "", 0, tree, self);
                }
                for (int th = 1; th < 60; th++) using (var h = ProfilerDriver.GetHierarchyFrameDataView(f, th, HierarchyFrameDataView.ViewModes.MergeSamplesWithTheSameName, HierarchyFrameDataView.columnTotalTime, false))
                {
                    if (h == null || !h.valid) break; string tn = h.threadName; if (tn != "Render Thread" && !tn.StartsWith("Job.Worker") && !tn.StartsWith("Worker")) continue; if (tn != "Render Thread") tn = "job workers, all together";
                    var s2 = new Dictionary<string, (double ms, double calls, double kb)>(); Walk(h, h.GetRootItemID(), "", 0, null, s2); double w = s2.Where(x => x.Key.Contains("Wait") || x.Key == "Idle" || x.Key.Contains("Semaphore")).Sum(x => x.Value.ms), all = s2.Sum(x => x.Value.ms); other.TryGetValue(tn, out var q); other[tn] = (q.busy + all - w, q.wait + w);
                }
                if (f % 10 == 0) yield return null;
            }
            if (got == 0) { Say($"PROFILE {name}: NO FRAMES READ ({a}..{b})"); Time.timeScale = ts; yield break; }
            Say($"PROFILE {name}: {got} frames, alive {al / Mathf.Max(1, an):0}, average {frames.Average(x => x.ms):0.0} ms, worst {frames.Max(x => x.ms):0.0} (the profiler's own cost is in these)");
            Say("  other threads, ms a frame: " + string.Join("; ", other.Select(x => $"{x.Key} busy {x.Value.busy / got:0.0}, waiting {x.Value.wait / got:0.0}")));
            Say("  TREE (whole time under each, ms a frame; calls a frame), 0.10 ms and more:"); foreach (var e in tree.Where(x => x.Value.ms / got >= 0.10).OrderBy(x => x.Key, System.StringComparer.Ordinal)) { int d = e.Key.Count(ch => ch == '\u0001'); Say($"    {new string(' ', d * 2)}{e.Key.Substring(e.Key.LastIndexOf('\u0001') + 1)}  {e.Value.ms / got:0.00}  x{e.Value.calls / got:0.#}"); }
            Say("  OWN TIME by name, the 45 most:"); foreach (var e in self.OrderByDescending(x => x.Value.ms).Take(45)) Say($"    {e.Value.ms / got:0.00} ms  x{e.Value.calls / got:0.#}  {e.Value.kb / got:0.0} KB  {e.Key}");
            foreach (var (f, ms) in frames.OrderByDescending(x => x.ms).Take(4))
            {
                using var h = ProfilerDriver.GetHierarchyFrameDataView(f, 0, HierarchyFrameDataView.ViewModes.MergeSamplesWithTheSameName, HierarchyFrameDataView.columnTotalTime, false); var s1 = new Dictionary<string, (double ms, double calls, double kb)>(); Walk(h, h.GetRootItemID(), "", 0, null, s1);
                Say($"  LONG FRAME {ms:0.0} ms: " + string.Join("; ", s1.OrderByDescending(x => x.Value.ms).Take(10).Select(x => $"{x.Key} {x.Value.ms:0.0} (x{x.Value.calls:0})")));
            }
            ProfilerDriver.ClearAllFrames(); Time.timeScale = ts; yield return Wait(0.5f);
        }
        static void Walk(HierarchyFrameDataView h, int id, string path, int depth, Dictionary<string, (double ms, double calls)> tree, Dictionary<string, (double ms, double calls, double kb)> self)
        {
            var kids = new List<int>(); h.GetItemChildren(id, kids);
            foreach (int k in kids)
            {
                string n = h.GetItemName(k); double tot = h.GetItemColumnDataAsFloat(k, HierarchyFrameDataView.columnTotalTime), own = h.GetItemColumnDataAsFloat(k, HierarchyFrameDataView.columnSelfTime), calls = h.GetItemColumnDataAsFloat(k, HierarchyFrameDataView.columnCalls), kb = h.GetItemColumnDataAsFloat(k, HierarchyFrameDataView.columnGcMemory) / 1024.0;
                self.TryGetValue(n, out var s); self[n] = (s.ms + own, s.calls + calls, s.kb + kb); string p = path + "\u0001" + n;
                if (tree != null && depth < 7) { tree.TryGetValue(p, out var q); tree[p] = (q.ms + tot, q.calls + calls); }
                if (h.HasItemChildren(k)) Walk(h, k, p, depth + 1, tree, self);
            }
        }
    }
}
