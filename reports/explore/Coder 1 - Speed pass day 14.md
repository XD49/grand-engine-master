# Coder 1: speed pass (rebuild day 14, pulled forward)
Coder 1, 2026-12-03. Measured only: no fixes made. The Lead picks the fixes from the hot spots at the end.

## In short
- **On the same map, the rebuild's sim is about 24× cheaper than night's**: 3.5 ms against 84 ms of CPU per game second.
- **Its frames are about twice as fast**: 3.4 ms against 7.0 ms at time scale 1, and 6.8 ms against 11.6 ms at ×8.
- **Night's cost is almost all belts.** Every belt ticks every frame, and every belt item is a GameObject: 60,091 renderers against 6,900.
- **In the rebuild the sim is no longer the bottleneck.** What's left per frame is the views and the item drawing in LateUpdate (0.65–0.91 ms), and then the drills.

## The map (tools/bot/stress.cs, new; one `stress` case in run.sh)
- Built from code on a free patch south of the engine at tile (-1,-177), about 62×77 tiles. No scene edits, nothing saved.
- **25 ore chains:** 2×2 iron vein → drill → inserter → 19 belts → inserter → smelter → belt → inserter → chest.
- **25 belt lanes:** 19 belts plus a drain belt. The script feeds ore in at the start every frame or step and empties the drain belt. Three inserters per lane pull into chests beside it.
- **Totals:** 1,000 belts, 200 machines (25 drills, 25 smelters, 150 inserters) and 100 chests. Every belt starts filled.
- **Power:** `field_shape 1` with `field_base_m 500`, so all 200 machines are powered (checked through `Power.At`). The radial heat only lights a face after the first ignite. The script calls `Knobs.Reload()` at the end, so the knobs go back to knobs.csv.
- **Runs:**
  - Rebuild: `bash tools/bot/run.sh stress` in GE-rebuild at 3cf8aba.
  - Night: `GE_ROOT=<GE-botrun> bash <GE-rebuild>/tools/bot/run.sh stress night` in GE-botrun, detached at night's tip e515be1.
  - The same script runs on both. Lines marked `//R` are rebuild-only and lines marked `//N` are night-only; run.sh keeps the right set.

## Method
1. **Frames:** Play mode in the editor, with the engineer and camera moved onto the map.
   - 120 warm-up frames, then 600 frames at time scale 1 and 300 at ×8.
   - Frame time is `unscaledDeltaTime`.
   - Unity `ProfilerRecorder`s read PlayerLoop, script Update, script LateUpdate and UpdateAllRenderers each frame.
   - Gen-0 GC counts come from `GC.CollectionCount(0)`.
2. **Sim alone:** the live game is frozen (time scale 0) and the script runs the steps by hand for 20 game seconds.
   - Rebuild: `Power.Tick` + `Sim.Step()`, 400 steps of 50 ms.
   - Night: `Power.Tick` + every building's `Tick(dt × Power.At)`, 1,200 steps of 16.7 ms, i.e. one frame at 60 fps (that is how night ticks).
   - Each step is timed with a Stopwatch.
3. **Per kind:** the same 20 game seconds again, with each building's Tick timed on its own.
   - The extra timer calls add about 1 µs per call on night, so read these numbers as shares, not totals.
   - The rebuild's sleepers are skipped, as `Sim.TickBuildings` skips them.

## Numbers
| | **rebuild 3cf8aba** | **night e515be1** |
|---|---|---|
| Frame, time scale 1 (mean / p50 / p95 / max ms) | **3.42** / 2.82 / 7.17 / 23.9 (292 fps) | **7.02** / 5.00 / 12.43 / 32.4 (142 fps) |
| Frame, ×8 | **6.75** / 4.17 / 12.92 / 26.9 (148 fps) | **11.59** / 11.63 / 16.89 / 26.3 (86 fps) |
| PlayerLoop per frame, ×1 / ×8 | 2.40 / 3.58 | 3.45 / 5.70 |
| Script Update, ×1 / ×8 (the sim runs here) | 0.36 / 0.54 | 1.64 / 2.96 |
| Script LateUpdate, ×1 / ×8 (views, ItemDraw) | **0.65 / 0.91** | 0.01 / 0.01 |
| UpdateAllRenderers | 0.04 | 0.10 |
| Gen-0 GCs (600 frames ×1 / 300 frames ×8) | 19 / 8 | 12 / 5 |
| **Sim CPU per game second** | **3.50 ms** (0.175 ms per 50 ms step) | **83.7 ms** (1.40 ms per 16.7 ms step) |
| Sim step p50 / p95 / max | 0.122 / 0.157 / 4.31 ms | 1.29 / 3.51 / 8.16 ms |
| Building ticks run / skipped asleep | 128,769 / 391,231 (75% asleep) | 1,560,000 / 0 |
| Scene: transforms / renderers / MonoBehaviours | 8,597 / 6,900 / 3,119 | 61,787 / 60,091 / 1,709 |
| Items on belts at the end | 1,110 | 1,137 |

**Per kind, ms per game second** (with each tick's cost in brackets):
| | rebuild | night |
|---|---|---|
| BeltTile (1,000) | 0.63 (0.42 µs, 75 ticked per step; one line ticks for its tiles) | **155.7** (2.59 µs, all 1,000 every step) |
| Inserter (150) | 0.61 (0.22 µs, 138 per step) | 21.0 (2.34 µs) |
| Drill (25) | **1.90 (3.79 µs, all 25 every step)** | 2.51 (1.67 µs) |
| Smelter (25) | 0.02 (12 per step) | 1.89 |
| Chest (100) | 0.05 | 0.31 |
| Engine, commands, deposits, belt lines, power (outside the grid loop) | 0.05 | 0.05 |

GC allocation per step reads 0 KB on both. Mono's `GC.GetAllocatedBytesForCurrentThread` doesn't track this, so allocation **wasn't measured**. The gen-0 GC counts above are the only allocation hint.

## Hot spots (rebuild), most important first; none fixed
1. **Views and ItemDraw in LateUpdate: 0.65 ms per frame at ×1 and 0.91 at ×8.** This is now the biggest script cost in a frame.
   - It covers 1,300 views running Pose + Draw every frame, plus the instanced belt items.
   - Views of buildings that are asleep or haven't changed could skip their Draw.
2. **Drill.Tick: 3.79 µs per tick.** That is about 9× a belt line's tick and 2× night's drill tick.
   - Drills never sleep while an inserter keeps pulling from them, so all 25 run every step. Over half of the sim's grid time goes to 25 drills.
   - Suspects, not yet profiled line by line:
     - `Interval` is worked out each tick (Tune/Tech/Omens lookups through `deposit`, a Unity object).
     - `Spinning` is set each tick.
     - `buffer.Count` goes through OreQueue.
3. **Rare step spikes: 4.3 ms max against a 0.12 ms p50.**
   - It's one step in 400. Likely candidates are the first-step `Belts.Ensure` rebuild of 50 lines or JIT; a GC is also possible.
   - Harmless at 20 Hz, but a client would feel the same spike.
4. **Frame time at ×8 has a long p95 (12.9 ms against p50 4.2).**
   - PlayerLoop only rises from 2.4 to 3.6 ms, so most of the gap is outside the measured script markers. It may be the editor, or several sim steps landing in one frame.
   - A player build would show whether it's real. All numbers here are from the editor, with its own overhead.
5. **Gen-0 GCs: 19 in 600 frames (night: 12).** Something allocates every frame. The eval script's own wait loop is one source.
   - A Profiler GC.Alloc capture would name the rest. Not done yet.

For night only, one thing is relevant: the rebuild has already removed its two big costs, per-belt ticks (86% of night's sim) and belt-item GameObjects. Nothing is left to fix there.

## Files
- **New:** `tools/bot/stress.cs`.
- **Changed:** `tools/bot/run.sh`, which gets the `stress [rebuild|night]` case and a `GE_ROOT` override so the check can run in another checkout. The other cases are unchanged.
- Both are in GE-rebuild, uncommitted.
