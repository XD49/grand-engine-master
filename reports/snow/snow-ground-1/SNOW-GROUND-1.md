# SNOW-GROUND-1: why a track redraws a whole piece of ground, and how to cut it

Coder (raider), 24 Dec 2026. Diagnosis and proposal first; **way A is now built** (0b4eb5815, section 5). Way B is not.
Code read: `Core/GroundChunks.cs`, `Core/SnowPrints.cs`, `Swarm/SwarmLife.cs`, at ec9ca0f22. Frame numbers: Coder 2's LOAD-1.

## Cons first

- **Way A is built but not measured in the game.** 8 ms is close, not safe: with the batch numbers, 13.7 ms becomes about 7.8 to 8.5. Way B ran only in a test program outside Unity, on the home PC.
- **I could not measure two parts of the 8 ms:** sending the mesh to the engine, and making the collider.
- **Every saving in game milliseconds below is an estimate.** Only the test-program numbers are measured.
- **None of this touches the fine footprints** (3.5 to 4 ms a frame) or the machines.

## 1. Why one track point redraws a whole chunk

- A chunk is 32 x 32 m: 65 x 65 = 4,225 points and 8,192 triangles.
- A machine's print packs the snow (`SnowRig.Footprint`, `PackSnow`). That reports one changed point.
- `GroundChunks.OnCellChanged` turns the point into a chunk number, and keeps only the number. **Where in the chunk it was is lost.** So `Rebuild` must do all 4,225 points.
- `SnowPrints.OnCellChanged` hides the same point under the fine print and calls `Touch`. That marks the same chunk again, at no extra redraw.
- A point within 2 points of an edge marks the next chunk too, at a corner up to four.
- The "moved less than 3 mm" test that spares redraws for wind and snowfall does not apply to single points.
- **With 1 or 2 chunks waiting there is no time limit at all.** All of them are drawn. The raid draws 1.5 to 1.7 a frame, so many of its frames may go this way. Nobody has counted them yet; the proving run will. (Corrected after the Checker's note 1.)
- With more than 2 waiting, the 3 ms budget is checked only from the second far chunk on. So one far chunk is always drawn whole. Chunks within 12 m share 10 ms.

## Where the 8 ms goes

Measured in the test program: the real code of the two files, run by Unity's own Mono, 12 runs. Two calls were replaced (the engine's Slerp, Array.Fill).

| Part of one chunk redraw | ms, home PC |
|---|---|
| Filling the points and triangles | 4.6 to 8.4 |
| - of it: heights, slopes, bend, triangles | 3.1 to 4.8 |
| - of it: ground colour and its conversion, which **a track never changes** | 1.3 to 1.5 |
| Hiding points, remembering, checking the collider | 0.3 to 0.7 |
| Sending the mesh to the engine | not measured |
| Making the collider, about one every second redraw | not measured; the code's own note says 4 to 5 ms on the laptop |

- **Most of it is plain arithmetic, not the graphics card.** For each point the code asks for the height 14 times, and every ask looks in the list of dug points.
- Most of the colliders are probably made inside the same 13.7 ms, because the separate collider marker shows only 0.6 to 0.8 ms. Estimate: about 2 ms a frame of the 13.7.

## 2. Ways to cut it

Now: 13.7 ms a frame by day for the ground redraw, 1.7 chunks at about 8 ms.

| Way | Ground redraw after (estimate) | Risk | Files |
|---|---|---|---|
| **A. Same redraw, cheaper sums.** Read each height once, keep the ground colour | 6 to 8 ms | Low. Same mesh, no seams, nothing late. The kept colour must be made again when the kind of ground changes or the land shifts. When more than 2 chunks wait, the budget may use part of the gain to draw more chunks | 1 + tests |
| **B. Redraw only the touched points** | 2 to 4 ms, mostly colliders | Medium. Holes or seams if a neighbour is missed. After the land shifts, a chunk needs one whole redraw first. The mesh must be sent in parts, which this code does not do yet | 1 + tests |
| **C. Gather: a far chunk at most 4 times a second** | 4 to 6 ms on average | The 8 ms frames stay, only fewer. Far prints show up to 0.25 s late. No slabs: a late ground covers the print, it does not open a hole | 1 |
| **D. Do the sums on another thread** | 3 to 5 ms | High. The ground changes while the thread reads it, so it needs a copy. Every redraw is a frame late, and near him that can show slabs | 1 or 2 |
| **E. Smaller chunks, 16 m** | 5 to 8 ms | High. Up to 4 times the ground draw calls. The land is loaded in pages of the chunk's size, so old saves may be at risk (not checked) | settings, terrain, save |

- A coarser far chunk I would not do. Two sizes side by side leave cracks, and the fine prints need the 0.5 m points.
- Only E can touch the save. A to D change drawing only.

**Measured for A and B in the test program:**
- A: the whole chunk's points and triangles in **1.7 to 2.4 ms** instead of 4.6 to 8.4.
- B: **0.013 ms** for one track point (5 x 5 points), without sending it to the engine. **It also leaves out hiding, remembering and the collider check.** Today these go over the whole chunk, 0.3 to 0.7 ms a redraw. B keeps that cost unless they too are cut down to the changed points. That is not designed or tested.
- Both give the same mesh as today: triangles identical, slopes within 0.000003. For B that was after 200 track points, against a whole redraw. Hidden points and chunk edges were not in this test.

## 3. My pick

**A first, then B if the raid is still too slow.**
- A makes every ground redraw cheaper: tracks, wind, snowfall, digging and new land. It cannot leave a hole.
- B gains more for a raid, but it is the one that can go wrong.
- With A, I expect the 37.1 ms day frame to come to about 30 ms. With A and B, about 26 ms. Both are estimates.

**The runs that would prove it. I need your yes for the code change and for both runs:**
1. In batch, no window: a test that builds chunks the old way and the new way and compares every point. With tracks, dug points, water, hidden points, chunk edges and a land shift. Plus the existing chunk tests.
2. On the laptop: Coder 2's raid split (80 machines, day and night, three turns) before and after, on the same commit. With four new timers inside the redraw: sums, sending, hiding, collider. They fill the two "not measured" rows.

**It passes if** the mesh is the same, and the ground redraw is 8 ms or less by day with A.

## 4. Measured or estimated

- **Measured by Coder 2, laptop:** 37.1 ms a frame, the ground redraw 13.4 to 14.1 ms by day and 12.4 to 12.6 by night, 1.5 to 1.7 chunks.
- **Measured by me, test program, home PC with other Unity runs open:** all numbers in `bench_out.txt`. The program is `bench.cs.txt`.
- **Read in the code:** section 1, and the risks.
- **Estimated:** every "after" number, the 2 ms for colliders, and the 30 and 26 ms frames. The laptop may not have the same shares as this PC.

## 5. Way A, built (0b4eb5815 on survival/env-1)

Gaps first:
- **It costs memory.** The kept colour is about 72 KB for each drawn chunk, 5 to 8.5 MB in all.
- **The timers exist only in the new code.** So the run before has the whole redraw's time, but not its four parts.
- **The four parts do not add up to the whole redraw.** The small steps between sending and the collider have no timer. The rest = whole redraw minus the four.
- **The home PC's numbers are not the laptop's.**

Run 1, batch: 80 of 80 tests pass. Same mesh at every point checked: tracks, dug points, water, hidden points, chunk edges, a land shift. One chunk's sums: 4.51 ms before, 1.05 ms now. With the kept-colour check broken on purpose, 4 tests go red.

Run 2, laptop, Coder 2:
- **Both halves on survival/watch-beam-1,** where the raid probe is. Before = the branch as it is. After = the same with only 0b4eb5815 on top. `GroundChunks.cs` was the same file on both branches.
- **Print `MaxRebuildsPerFrame` beside `LastWaiting`.** From the code it should be 2: TerrainOne sets 4 once when the ground is made, then SnowRig sets its own setting, 2, every frame.
