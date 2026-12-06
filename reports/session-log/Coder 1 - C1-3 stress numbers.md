# Coder 1 - C1-3 stress numbers (Mon 7 Dec, home PC)

Branch coder1/m1v2-belts at 3f9cab13 plus the stress check changes below. Route: **editor Play mode**, using `tools/bot/run.sh stress rebuild <size>`. The Game view is on the map and sound is muted. Frame times include the editor's own cost (EditorLoop is about 3 ms a frame), so a player build would be faster.
- "Step" = the rules step run alone with the game frozen: 400 steps of 50 ms (20 game s), feeding included.
- Frames are 600 frames at time scale 1.
- The draw-call counter is from the editor; the batches counter reads 0 in the editor.

| Size | Belts | Machines | Chests | Items on belts (end) | Step ms mean / p95 / worst | GC per step |
|---|---|---|---|---|---|---|
| 1 | 1,000 | 200 | 100 | 1,625 | 0.113 / 0.145 / 0.194 | 0 KB |
| 5 | 5,000 | 1,000 | 500 | 7,877 | 0.644 / 0.923 / 1.317 | 0 KB |
| 20 | 20,000 | 4,000 | 2,000 | 32,500 | **1.914 / 2.376 / 3.895** | 0 KB |

Machines = burner drills + stone smelters + inserters (size 20: 500 + 500 + 3,000).

| Size | View | Frame ms mean | p95 | fps | gen0 GCs / 600 frames | Draw calls | Views drawn / culled / idle | Items drawn (mid) |
|---|---|---|---|---|---|---|---|---|
| 1 | third | 3.49 | 5.40 | 287 | 10 | 1,817 | 109 / 167 / 25 | 832 (445) |
| 1 | build | 3.23 | 4.25 | 310 | 11 | 1,450 | 82 / 203 / 16 | 584 (70) |
| 5 | third | 6.47 | 10.36 | 154 | 5 | 2,881 | 172 / 1,292 / 37 | 1,231 (843) |
| 5 | build | 5.47 | 9.60 | 183 | 7 | 1,451 | 82 / 1,403 / 16 | 582 (70) |
| 20 | third | **19.78** | 32.96 | **51** | 2 | 3,668 | 188 / 5,776 / 37 | 1,261 (869) |
| 20 | build | **17.93** | 30.84 | **56** | 2 | 1,454 | 82 / 5,903 / 16 | 578 (70) |

Time scale 8, third person:
- size 1: 3.91 ms (255 fps)
- size 5: 11.08 ms (90 fps)
- size 20: 48.56 ms (21 fps), because 8 sim steps run each frame.

The gen0 collections happen in the editor. The sim itself allocates 0 KB a step at every size (checked by the GC byte count).

## Target on the 20x map
- Rules step under 4 ms: **met**. Mean 1.9 ms, worst 3.9 ms.
- 60 fps: **missed in editor Play mode**: 51 fps in third person, 56 in the build view. Take away the EditorLoop (about 3 ms) and third person is about 16.7 ms, right at the line. A player build is needed to settle it.

## Top three costs at 20x
From the profiler: 101 frames in third person, main thread, self time. Run with `GrandEngine/AgentScripts/StressProfile.cs`.
1. **Engineer.Update, 4.7 ms a frame.** `Engineer.Act` scans all 26,000 buildings several times every frame: `NearestWreck` twice, the scratch-repair loop, and `NearestOf<T>`. This needs a nearby-tile lookup instead of a whole-grid scan.
2. **Factory.LateUpdate, 4.2 ms a frame.** This is the view pass, the belt chunks and the items. `Views.DrawAll` reads `transform.position` and runs a cull test on all of about 6,000 views every frame, and `ItemDraw.Collect` box-tests every belt line. These need a coarse grid of chunks (skip whole chunks) and cached view positions.
3. **Hud.OnGUI, 2.8 ms a frame.** IMGUI runs several passes a frame, and `HudAlt` loops `Grid.all`.

After those: Factory.Update (the sim) 1.2 ms, rendering about 4.5 ms in total, EditorLoop 3.1 ms. Nothing is fixed yet, as asked.

## Check changes (committed with this note)
- `tools/bot/stress.cs` now measures at time scale 1 in third person and again in the build view. It also reads draw calls and batches, plus the part 3 counters: views drawn, culled and idle; belt chunk draws; items drawn and how many are mid.
- `GrandEngine/AgentScripts/StressProfile.cs` is an eval script: it builds the 20x map, records 120 frames in the profiler, and lists the top samples by self and total time.
