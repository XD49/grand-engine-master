// Check "stress" (rebuild day 14 speed pass, pulled forward): a stress map of 1000 belts and 200 machines, built from code on a free
// patch in the south heat field. Measures (1) frame time in Play mode at time scale 1 and 8, with Unity's profiler recorders
// (PlayerLoop, script Update, script LateUpdate, rendering), and (2) the sim alone: steps run by hand with the live game frozen,
// in total and per building kind, plus GC allocation. Runs on both the rebuild branch and night (the step-0 game): lines that start
// with //R are the rebuild's, //N night's; run.sh uncomments the right set (stress = rebuild, stress-night = night).
// Nothing is saved: Play mode ends after the check and the scene is untouched.
const int ROWS = 25;        // per column; 2 columns: 25 ore chains + 25 belt lanes
const int LANE = 20;        // belts per row
const int FRAMES = 600, FRAMES8 = 300, WARM = 120;
const float SIM_SECONDS = 20f;
const string VARIANT = "?";
const float SIZE = -1f;     // M1 v2 C1-3: the stress map size (run.sh: stress rebuild <size>); -1 = the knob stress_size
await Wait.Until(() => GrandEngine.Engineer.I != null && GrandEngine.EngineCore.I != null, 20000); await System.Threading.Tasks.Task.Delay(1500);
GrandEngine.IsoCamera.Mode = GrandEngine.ViewMode.Build; // third person part 2: Third is the default; this check looks from the iso view, as before
// power everything we build: the square field (field_shape 1, lit by open face; the south face is open from the start) reaching
// 500 m. The radial heat (shape 2) only lights a face after the first ignite. The knobs are put back at the end.
GrandEngine.Knobs.Set("field_shape", 1f); GrandEngine.Knobs.Set("field_base_m", 500f);
await System.Threading.Tasks.Task.Delay(500);

//N // a free (2 x 31) x (ROWS*3+2) patch south of the engine
//N int W = 62, H = ROWS * 3 + 2;
//N UnityEngine.Vector2Int O = new UnityEngine.Vector2Int(int.MinValue, 0);
//N for (int z = 40; z < 400 && O.x == int.MinValue; z += 6)
//N     for (int x = -W / 2; x > -W / 2 - 60 && O.x == int.MinValue; x -= 10)
//N     {
//N         var c = new UnityEngine.Vector2Int(x + 30, -z - H);
//N         bool ok = true;
//N         for (int i = -1; i <= W && ok; i++) for (int j = -1; j <= H && ok; j++) if (!GrandEngine.Grid.Free(c + new UnityEngine.Vector2Int(i, j))) ok = false;
//N         if (ok) O = c;
//N     }
//N if (O.x == int.MinValue) return "STRESS FAIL: no free patch";
//N System.Func<int, int, UnityEngine.Vector2Int> T = (x, y) => O + new UnityEngine.Vector2Int(x, y);
//N var parent = new UnityEngine.GameObject("StressMap").transform;
//N var feeds = new System.Collections.Generic.List<GrandEngine.BeltTile>(); var drains = new System.Collections.Generic.List<GrandEngine.BeltTile>();
//N var allBelts = new System.Collections.Generic.List<GrandEngine.BeltTile>();
//N int machines = 0, chests = 0;
//N for (int col = 0; col < 2; col++)
//N for (int r = 0; r < ROWS; r++)
//N {
//N     int bx = col * 31, y = r * 3;
//N     if (col == 0)
//N     {
//N         // ore chain: 2x2 iron vein -> drill -> inserter -> 19 belts -> inserter -> smelter -> belt -> inserter -> chest
//N         var dep = GrandEngine.Deposit.Make(T(bx, y), 2, GrandEngine.OreType.Iron, 1f, parent);
//N         GrandEngine.Drill.Place(dep); machines++;
//N         GrandEngine.Inserter.Make(T(bx + 2, y), 1); machines++;
//N         for (int i = 0; i < LANE - 1; i++) allBelts.Add(GrandEngine.BeltTile.Make(T(bx + 3 + i, y), 1));
//N         GrandEngine.Inserter.Make(T(bx + 2 + LANE, y), 1); machines++;
//N         GrandEngine.Smelter.Make(T(bx + 3 + LANE, y), 1); machines++;
//N         allBelts.Add(GrandEngine.BeltTile.Make(T(bx + 4 + LANE, y), 1)); // the smelter pushes onto a belt only
//N         GrandEngine.Inserter.Make(T(bx + 5 + LANE, y), 1); machines++;
//N         GrandEngine.Chest.Make(T(bx + 6 + LANE, y)); chests++;
//N     }
//N     else
//N     {
//N         // belt lane: fed at the start of the lane every frame/step, emptied at the end (a drain belt), 3 inserters pull into chests
//N         var lane = new System.Collections.Generic.List<GrandEngine.BeltTile>();
//N         for (int i = 0; i < LANE - 1; i++) lane.Add(GrandEngine.BeltTile.Make(T(bx + 3 + i, y), 1));
//N         var dr = GrandEngine.BeltTile.Make(T(bx + 2 + LANE, y), 1);
//N         allBelts.AddRange(lane); allBelts.Add(dr); feeds.Add(lane[0]); drains.Add(dr);
//N         for (int k = 0; k < 3; k++) { int x = bx + 7 + k * 5; GrandEngine.Inserter.Make(T(x, y + 1), 0); machines++; GrandEngine.Chest.Make(T(x, y + 2)); chests++; }
//N     }
//N }
//N // fill every belt (the lanes and the ore chains' belts alike)
//N int filled = 0;
//N for (int pass = 0; pass < 8; pass++)
//N     foreach (var bt in allBelts) { var from = bt.origin - GrandEngine.Grid.Dirs[bt.dir]; while (bt.CanTake(GrandEngine.OreType.Iron, from)) { bt.Take(GrandEngine.OreType.Iron, from); filled++; } }
//N System.Action feedDrain = () =>
//N {
//N     foreach (var bt in feeds) { var from = bt.origin - GrandEngine.Grid.Dirs[bt.dir]; if (bt.CanTake(GrandEngine.OreType.Iron, from)) bt.Take(GrandEngine.OreType.Iron, from); }
//N foreach (var bt in drains) { foreach (var it in bt.items) if (it.vis) UnityEngine.Object.Destroy(it.vis); bt.items.Clear(); }
//N };
//N int powered = 0, needs = 0;
//N foreach (var b in GrandEngine.Grid.all) if (GrandEngine.Power.Needs(b)) { needs++; if (GrandEngine.Power.At(b) > 0.5f) powered++; }

//N // look at it: the engineer (and the camera) to the middle of the map
//N var mid = GrandEngine.Grid.ToWorld(T(W / 2, H / 2));
//N GrandEngine.Engineer.I.transform.position = new UnityEngine.Vector3(mid.x, GrandEngine.Engineer.I.transform.position.y, mid.z);
// M1 v2 C1-3: the rebuild's map is GrandEngine.StressMap (the same as the player run's), size SIZE (run.sh: stress rebuild <size>)
// or, at -1, the knob stress_size; it feeds iron and coal (the stone smelters and burner drills need coal)
//R var smap = GrandEngine.StressMap.Build(SIZE > 0f ? SIZE : GrandEngine.StressMap.Size());
//R if (smap.blocks.Count == 0) return "STRESS FAIL: no free patch";
//R var O = smap.blocks[0]; var allBelts = smap.belts; int machines = smap.machines, chests = smap.chests, filled = smap.filled;
//R System.Action feedDrain = smap.FeedDrain; string note = smap.Head;
//R int powered = 0, needs = 0;
//R foreach (var b in GrandEngine.Grid.all) if (GrandEngine.Power.Needs(b)) { needs++; if (GrandEngine.Power.At(b) > 0.5f) powered++; }
//R var mid = smap.Middle;
//R GrandEngine.Engineer.I.transform.position = new UnityEngine.Vector3(mid.x, GrandEngine.Engineer.I.transform.position.y, mid.z);
//N string note = $"25 drills, 25 smelters, {machines - 50} inserters";
await System.Threading.Tasks.Task.Delay(500);

// ---- 1. frames (Play mode as it runs) ----
string[] markers = { "PlayerLoop", "Update.ScriptRunBehaviourUpdate", "PreLateUpdate.ScriptRunBehaviourLateUpdate", "PostLateUpdate.UpdateAllRenderers", "PostLateUpdate.FinishFrameRendering", "Gfx.WaitForPresentOnGfxThread" };
// C1-3 part 3: each run in a view (third person or the build view), with the draw calls and the part 3 counters
System.Func<float, int, GrandEngine.ViewMode, System.Threading.Tasks.Task<string>> measure = async (scale, frames, mode) =>
{
    GrandEngine.IsoCamera.SetMode(mode);
    UnityEngine.Time.timeScale = scale;
    int f = 0; await Wait.Until(() => { feedDrain(); return ++f >= WARM; }, 120000);
    var recs = new Unity.Profiling.ProfilerRecorder[markers.Length];
    for (int i = 0; i < markers.Length; i++) recs[i] = Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Internal, markers[i], 1);
    var sums = new double[markers.Length]; var ok = new bool[markers.Length]; var dts = new System.Collections.Generic.List<float>();
    var dc = Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Render, "Draw Calls Count", 1);
    var bat = Unity.Profiling.ProfilerRecorder.StartNew(Unity.Profiling.ProfilerCategory.Render, "Batches Count", 1);
    double dcSum = 0, batSum = 0, vDrawn = 0, vCulled = 0, vIdle = 0, bdDraws = 0, idDraws = 0, iMid = 0, iAll = 0, bdSkip = 0;
    long gc0 = System.GC.GetTotalMemory(false); int gcs0 = System.GC.CollectionCount(0);
    f = 0;
    await Wait.Until(() =>
    {
        feedDrain();
        if (f > 0)
        {
            dts.Add(UnityEngine.Time.unscaledDeltaTime * 1000f); for (int i = 0; i < markers.Length; i++) { ok[i] |= recs[i].Valid && recs[i].LastValue > 0; sums[i] += recs[i].Valid ? recs[i].LastValue / 1e6 : 0; }
            dcSum += dc.Valid ? dc.LastValue : 0; batSum += bat.Valid ? bat.LastValue : 0;
            vDrawn += GrandEngine.Views.LastDrawn; vCulled += GrandEngine.Views.LastCulled; vIdle += GrandEngine.Views.LastIdle;
            bdDraws += GrandEngine.BeltDraw.LastDraws; bdSkip += GrandEngine.BeltDraw.LastSkipped; idDraws += GrandEngine.ItemDraw.LastDraws; iMid += GrandEngine.ItemDraw.LastMid; iAll += GrandEngine.ItemDraw.LastItems;
        }
        return ++f > frames;
    }, 300000);
    int gcs = System.GC.CollectionCount(0) - gcs0;
    foreach (var rr in recs) rr.Dispose();
    dc.Dispose(); bat.Dispose();
    dts.Sort(); int n = dts.Count; double mean = 0; foreach (var d in dts) mean += d; mean /= n;
    string s = $"  {mode}, time scale {scale}: {n} frames, frame ms mean {mean:0.00}, p50 {dts[n / 2]:0.00}, p95 {dts[(int)(n * 0.95f)]:0.00}, max {dts[n - 1]:0.00} ({1000.0 / mean:0} fps); gen0 GCs {gcs}\n    per frame ms:";
    for (int i = 0; i < markers.Length; i++) s += $" {markers[i].Replace("PostLateUpdate.", "").Replace("PreLateUpdate.", "").Replace("Update.", "")} {(ok[i] ? (sums[i] / n).ToString("0.00") : "n/a")};";
    s += $"\n    per frame: draw calls {dcSum / n:0} (batches {batSum / n:0}); views drawn {vDrawn / n:0}, culled {vCulled / n:0}, idle {vIdle / n:0}; belt chunk draws {bdDraws / n:0} ({bdSkip / n:0} chunks skipped); item draws {idDraws / n:0}, items drawn {iAll / n:0} ({iMid / n:0} mid)";
    return s + "\n";
};
string frames1 = await measure(1f, FRAMES, GrandEngine.ViewMode.Third) + await measure(1f, FRAMES, GrandEngine.ViewMode.Build);
string frames8 = await measure(8f, FRAMES8, GrandEngine.ViewMode.Third);

// ---- 2. the sim alone: the live game frozen (time scale 0), steps run here by hand ----
UnityEngine.Time.timeScale = 0f;
await System.Threading.Tasks.Task.Delay(200);
//R float DT = GrandEngine.Sim.Dt;
//N float DT = 1f / 60f; // night ticks once per frame; 60 fps is its design rate
int steps = UnityEngine.Mathf.RoundToInt(SIM_SECONDS / DT);
long a0 = System.GC.GetAllocatedBytesForCurrentThread();
var sw = System.Diagnostics.Stopwatch.StartNew();
var stepMs = new System.Collections.Generic.List<double>();
for (int k = 0; k < steps; k++)
{
    long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
    feedDrain();
//R GrandEngine.Power.Tick(DT); GrandEngine.Sim.Step();
//N GrandEngine.Power.Tick(DT); var L = GrandEngine.Grid.all; for (int i = 0; i < L.Count; i++) if (!L[i].wrecked) L[i].Tick(DT * GrandEngine.Power.At(L[i]));
    stepMs.Add((System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency);
}
sw.Stop();
long alloc = System.GC.GetAllocatedBytesForCurrentThread() - a0;
stepMs.Sort(); double stepMean = sw.Elapsed.TotalMilliseconds / steps;

// per kind: the same steps again, each building's Tick timed on its own (adds a little timer cost per call)
var kindMs = new System.Collections.Generic.Dictionary<string, double>(); var kindN = new System.Collections.Generic.Dictionary<string, int>();
var kindCalls = new System.Collections.Generic.Dictionary<string, long>();
foreach (var b in GrandEngine.Grid.all) { var nm = b.GetType().Name; kindN[nm] = kindN.TryGetValue(nm, out var c0) ? c0 + 1 : 1; }
double other = 0; long ran = 0, slept = 0;
double fq = 1000.0 / System.Diagnostics.Stopwatch.Frequency;
for (int k = 0; k < steps; k++)
{
    feedDrain();
    long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
//R GrandEngine.Power.Tick(DT); GrandEngine.Cmds.ApplyAll(); var eng = GrandEngine.EngineCore.I; if (eng != null) eng.SimTick(DT); GrandEngine.Deposit.TickAll(); GrandEngine.Belts.Ensure();
//N GrandEngine.Power.Tick(DT);
    other += (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * fq;
    var L = GrandEngine.Grid.all;
    for (int i = 0; i < L.Count; i++)
    {
        var b = L[i]; if (b.wrecked) continue;
//R     if (GrandEngine.Building.SleepOn && b.asleep) { slept++; continue; }
        long t1 = System.Diagnostics.Stopwatch.GetTimestamp();
//R     b.Tick(DT * b.PowerNow);
//N     b.Tick(DT * GrandEngine.Power.At(b));
        double ms = (System.Diagnostics.Stopwatch.GetTimestamp() - t1) * fq; ran++;
        var nm = b.GetType().Name; kindMs[nm] = kindMs.TryGetValue(nm, out var m0) ? m0 + ms : ms; kindCalls[nm] = kindCalls.TryGetValue(nm, out var q0) ? q0 + 1 : 1;
    }
}
var kinds = new System.Collections.Generic.List<string>(kindMs.Keys); kinds.Sort((p, q) => kindMs[q].CompareTo(kindMs[p]));
string perKind = "";
foreach (var k in kinds) perKind += $"    {k,-12} n {kindN[k],4}: {kindMs[k] / SIM_SECONDS:0.000} ms per game second ({kindMs[k] * 1000.0 / kindCalls[k]:0.00} us per tick, {kindCalls[k] / (double)steps:0} ticked per step)\n";

// scene weight
int gos = UnityEngine.Object.FindObjectsByType<UnityEngine.Transform>(UnityEngine.FindObjectsInactive.Exclude).Length;
int rends = UnityEngine.Object.FindObjectsByType<UnityEngine.Renderer>(UnityEngine.FindObjectsInactive.Exclude).Length;
int monos = UnityEngine.Object.FindObjectsByType<UnityEngine.MonoBehaviour>(UnityEngine.FindObjectsInactive.Exclude).Length;
int onBelts = 0; foreach (var bt in allBelts) onBelts += bt.items.Count;

UnityEngine.Time.timeScale = 1f;
GrandEngine.Knobs.Reload(); // back to knobs.csv
return $"STRESS {VARIANT}: patch at {O}, {allBelts.Count} belts, {machines} machines ({note}), {chests} chests; {GrandEngine.Grid.all.Count} buildings in the grid; "
 + $"{needs} need power, {powered} powered; {filled} items put on the belts at the start, {onBelts} on them at the end\n"
 + $"  scene: {gos} transforms, {rends} renderers, {monos} MonoBehaviours\n"
 + "FRAMES (Play mode, Game view on the map):\n" + frames1 + frames8
 + $"SIM ALONE ({steps} steps of {DT * 1000f:0.0} ms = {SIM_SECONDS} game s, live game frozen):\n"
 + $"  {stepMean:0.000} ms per step (p50 {stepMs[steps / 2]:0.000}, p95 {stepMs[(int)(steps * 0.95f)]:0.000}, max {stepMs[steps - 1]:0.000}) = {stepMean * steps / SIM_SECONDS:0.00} ms per game second; GC alloc {alloc / (double)steps / 1024.0:0.0} KB per step\n"
 + $"  per kind (timed one by one; engine/commands/deposits/belt lines/power outside the grid loop {other / SIM_SECONDS:0.000} ms per game s; {ran} ticks ran, {slept} slept):\n" + perKind;
