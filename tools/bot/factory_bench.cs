// Check "bench": the golden factory bench (rebuild step 0). Builds four fixed test chains on a free patch of the map and ticks
// ONLY them with a fixed dt, all inside one frame, with UnityEngine.Random seeded. Same build + same seed = the same numbers.
// The sim/view split (step 1) must give the same numbers (within the tolerances in reports/explore/Coder 1 - Golden numbers.md).
// Full power (dt x 1): this measures the machines, not the heat circle.
const int SEED = 1234;
const float MINUTES = 10f;
float DT = 1f / GrandEngine.Knobs.Get("sim_hz", 60f); // the sim's fixed step (sim_hz, 20 after the rebuild); 60 = the per-frame game at 60 fps
await Wait.Until(() => GrandEngine.Engineer.I != null && GrandEngine.EngineCore.I != null, 20000); await System.Threading.Tasks.Task.Delay(1500);
float oldScale = UnityEngine.Time.timeScale;
UnityEngine.Time.timeScale = 0f; // the live Factory ticks with dt 0 while the bench runs, so only our loop moves our chains

// a free 24 x 18 patch, nearest the engine first, away from buildings and veins
UnityEngine.Vector2Int O = new UnityEngine.Vector2Int(int.MinValue, 0);
for (int r = 30; r < 110 && O.x == int.MinValue; r += 4)
    for (int a = 0; a < 16 && O.x == int.MinValue; a++)
    {
        float ang = a * UnityEngine.Mathf.PI / 8f;
        var c = new UnityEngine.Vector2Int(UnityEngine.Mathf.RoundToInt(UnityEngine.Mathf.Cos(ang) * r), UnityEngine.Mathf.RoundToInt(UnityEngine.Mathf.Sin(ang) * r));
        bool ok = true;
        for (int x = -2; x < 26 && ok; x++) for (int y = -4; y < 18 && ok; y++) if (!GrandEngine.Grid.Free(c + new UnityEngine.Vector2Int(x, y))) ok = false;
        if (ok) O = c;
    }
if (O.x == int.MinValue) { UnityEngine.Time.timeScale = oldScale; return "BENCH FAIL: no free 24x18 patch"; }
System.Func<int, int, UnityEngine.Vector2Int> T = (x, y) => O + new UnityEngine.Vector2Int(x, y);
var mine = new System.Collections.Generic.List<GrandEngine.Building>();
var parent = new UnityEngine.GameObject("GoldenBench").transform;

// A: mining chain. 2x2 iron vein (rate 1) -> drill -> inserter -> 12 belts -> inserter -> smelter -> belt -> inserter -> chest
var dep = GrandEngine.Deposit.Make(T(0, 0), 2, GrandEngine.OreType.Iron, 1f, parent);
var drill = GrandEngine.Drill.Place(dep); mine.Add(drill);
mine.Add(GrandEngine.Inserter.Make(T(2, 0), 1));
for (int x = 3; x <= 14; x++) mine.Add(GrandEngine.BeltTile.Make(T(x, 0), 1));
mine.Add(GrandEngine.Inserter.Make(T(15, 0), 1));
mine.Add(GrandEngine.Smelter.Make(T(16, 0), 1));
mine.Add(GrandEngine.BeltTile.Make(T(17, 0), 1));
mine.Add(GrandEngine.Inserter.Make(T(18, 0), 1));
var chestA = GrandEngine.Chest.Make(T(19, 0)); mine.Add(chestA);

// B: belt line. Fed full at the start, 12 east, a corner, 4 north, emptied at the end
var beltB = new System.Collections.Generic.List<GrandEngine.BeltTile>();
for (int x = 0; x < 12; x++) beltB.Add(GrandEngine.BeltTile.Make(T(x, 4), 1));
for (int y = 4; y < 8; y++) beltB.Add(GrandEngine.BeltTile.Make(T(12, y), 0));
foreach (var b in beltB) mine.Add(b);
var drainB = GrandEngine.BeltTile.Make(T(12, 8), 0); mine.Add(drainB); // bench v2: a drain belt emptied after every tick, so the end never backs up

// C: inserter off a full belt. 6 belts -> inserter -> chest
var beltC = new System.Collections.Generic.List<GrandEngine.BeltTile>();
for (int x = 0; x < 6; x++) beltC.Add(GrandEngine.BeltTile.Make(T(x, 10), 1));
foreach (var b in beltC) mine.Add(b);
mine.Add(GrandEngine.Inserter.Make(T(6, 10), 1));
var chestC = GrandEngine.Chest.Make(T(7, 10)); mine.Add(chestC);

// D: splitter. 4 belts -> splitter (2 wide, at y 14 and 13) -> two 4-belt lines, each emptied at the end
var beltD = new System.Collections.Generic.List<GrandEngine.BeltTile>();
for (int x = 0; x < 4; x++) beltD.Add(GrandEngine.BeltTile.Make(T(x, 14), 1));
foreach (var b in beltD) mine.Add(b);
mine.Add(GrandEngine.Splitter.Make(T(4, 14), 1));
var outL = new System.Collections.Generic.List<GrandEngine.BeltTile>(); var outR = new System.Collections.Generic.List<GrandEngine.BeltTile>();
for (int x = 5; x < 9; x++) { outL.Add(GrandEngine.BeltTile.Make(T(x, 14), 1)); outR.Add(GrandEngine.BeltTile.Make(T(x, 13), 1)); }
foreach (var b in outL) mine.Add(b); foreach (var b in outR) mine.Add(b);
var drainL = GrandEngine.BeltTile.Make(T(9, 14), 1); var drainR = GrandEngine.BeltTile.Make(T(9, 13), 1); mine.Add(drainL); mine.Add(drainR);

// tick: feed the line starts, empty the line ends, then tick our buildings in Grid order (as the Factory does)
UnityEngine.Random.InitState(SEED);
int strikes0 = GrandEngine.Surges.Strikes, inB = 0, outB = 0, inC = 0, inD = 0, outDL = 0, outDR = 0;
int ticks = UnityEngine.Mathf.RoundToInt(MINUTES * 60f / DT);
var from0 = T(-1, 4); var fromC = T(-1, 10); var fromD = T(-1, 14);
var order = new System.Collections.Generic.List<GrandEngine.Building>();
foreach (var b in GrandEngine.Grid.all) if (mine.Contains(b)) order.Add(b);
int firstBarTick = -1, firstBTick = -1, firstDTick = -1; long ran = 0, slept = 0;
var sw = System.Diagnostics.Stopwatch.StartNew();
System.Func<GrandEngine.BeltTile, int> drain = (bt) => { int n = bt.items.Count; if (n > 0) bt.Drain(); return n; };
for (int k = 0; k < ticks; k++)
{
    if (beltB[0].CanTake(GrandEngine.OreType.Iron, from0)) { beltB[0].Take(GrandEngine.OreType.Iron, from0); inB++; }
    if (beltC[0].CanTake(GrandEngine.OreType.Iron, fromC)) { beltC[0].Take(GrandEngine.OreType.Iron, fromC); inC++; }
    if (beltD[0].CanTake(GrandEngine.OreType.Iron, fromD)) { beltD[0].Take(GrandEngine.OreType.Iron, fromD); inD++; }
    GrandEngine.Belts.Ensure(); // day 8: as Sim.TickBuildings does, sleepers skipped
    foreach (var b in order) { if (b.wrecked) continue; if (GrandEngine.Building.SleepOn && b.asleep) { slept++; continue; } b.Tick(DT); ran++; }
    int nb = drain(drainB); outB += nb; if (nb > 0 && firstBTick < 0) firstBTick = k;
    int dl = drain(drainL), dr = drain(drainR); outDL += dl; outDR += dr; if (dl + dr > 0 && firstDTick < 0) firstDTick = k;
    if (firstBarTick < 0 && chestA.items.Count > 0) firstBarTick = k;
}
sw.Stop();
int onBeltB = 0; foreach (var b in beltB) onBeltB += b.items.Count;
float mins = MINUTES;
string res = $"BENCH v2 seed {SEED}, {ticks} ticks of {DT:0.00000} s = {MINUTES} game min, patch at {O}, {order.Count} buildings, {sw.ElapsedMilliseconds} ms real\n"
 + $"  tune: belt_speed {GrandEngine.Tune.BeltSpeed} x{GrandEngine.Omens.BeltMult * GrandEngine.Tech.BeltMult}, smelt {GrandEngine.Tune.SmeltTime} s, inserter {GrandEngine.Tune.InserterTime} s /{GrandEngine.Tech.InserterMult}, drill interval {GrandEngine.Tune.DrillInterval} s, drill mult {drill.Mult}\n"
 + $"  A mining chain: strikes {GrandEngine.Surges.Strikes - strikes0}, bars in chest {chestA.items.Count} ({chestA.items.Count / mins:0.00}/min), first bar at {firstBarTick * DT:0.00} s, drill buffer left {drill.buffer.Count}\n"
 + $"  B belt line (16 tiles, 1 corner): fed {inB}, out {outB} ({outB / mins:0.0}/min = {outB / (mins * 60f):0.000}/s), first out at {firstBTick * DT:0.00} s, on the belt at the end {onBeltB}\n"
 + $"    B steady (after the first item is out): {outB / (mins * 60f - firstBTick * DT):0.000}/s, designed 3.24\n"
 + $"  C inserter off a full belt: fed {inC}, in chest {chestC.items.Count} ({chestC.items.Count / mins:0.0}/min)\n"
 + $"  D splitter: fed {inD}, left {outDL}, right {outDR} ({(outDL + outDR) / mins:0.0}/min), first out at {firstDTick * DT:0.00} s, steady {(outDL + outDR) / (mins * 60f - firstDTick * DT):0.000}/s\n"
 + $"  sleep (day 8, sim_sleep {(GrandEngine.Building.SleepOn ? 1 : 0)}): {ran} of {ran + slept} building ticks ran ({100f * ran / System.Math.Max(1, ran + slept):0}%)";

// clean up
foreach (var b in mine) { GrandEngine.Grid.Unregister(b); if (b) UnityEngine.Object.Destroy(b.gameObject); }
for (int x = 0; x < 2; x++) for (int y = 0; y < 2; y++) GrandEngine.Grid.deposits.Remove(T(x, y));
UnityEngine.Object.Destroy(parent.gameObject);
UnityEngine.Time.timeScale = oldScale;
return res;
