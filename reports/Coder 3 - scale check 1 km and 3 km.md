# Scale check: 1 km and 3 km (EXP-8 part A)

Coder 3, Wed 9 Dec. Tools only, no game code changed: `ExploreScaleTool.Sim` and `ExploreScaleTool.Terrain` (bench Editor folder). All runs in batch mode on the home PC (RTX 5060 Ti), 4 worker threads, an otherwise empty world.

## Numbers

| What | 1 km | 3 km | Note |
|---|---|---|---|
| Heat: cost per sim step, no buildings near | 0.0001 ms | 0.0001 ms | There is no heat grid. Heat is a list of heat points plus the buildings' heat networks, so an empty world costs nothing. |
| Heat: one "is it warm here" ask | 0.3 µs (6 points) | 2.3 µs (46 points) | Each ask walks the whole list of heat points. 5 lights per km² assumed. |
| Heat: memory | none worth counting | none worth counting | Warmth cells (16 m) are made only where something is alive; 0 live in the empty world. |
| Sim step, 0 raiders | 0.001 ms | 0.001 ms | 12 chests, 1 player. |
| Sim step, 50 raiders spread out | 0.47 ms | 0.50 ms | Nearly all of it is the raiders. |
| Sim step, 200 raiders spread out | 5.0 ms | 5.4 ms | 4× the raiders cost 10× the time. |
| Garbage per sim step | 0 to 0.1 KB | 0 to 0.1 KB | Fine. |
| Bench terrain, 1025 heightmap: build | 1.7 s (1 m a cell) | 1.5 s (2.9 m a cell) | Same grid stretched; the ground gets coarser, not dearer. |
| Same: memory | +20 MB native, +8 MB managed | +22 MB, +9 MB | |
| Same: draw, 1920×1080 | 4.0 ms (about 250 fps) | 3.8 ms (about 260 fps) | Tick + camera render + read-back. Fog end is 80 m, so little is drawn. |
| 3 km, 2049 heightmap (1.5 m a cell), 9× trees and rocks | - | build 4.1 s, +59 MB native, +34 MB managed, 4.5 ms a frame (about 220 fps) | 360 trees, 3,613 renderers. |
| 3 km, 4097 heightmap (0.73 m a cell), 9× trees and rocks | - | build 12.8 s, +143 MB native, +129 MB managed, 4.5 ms a frame (about 220 fps) | Fine ground costs build time and memory, not frame time. |

Sim runs at 20 steps a second, so 5 ms a step is 10% of one core.

Nothing refused to run at 3 km. The world size is not baked into the grid, the heat or the raiders anywhere I looked.

## Three lines

- **What scales:** heat (it follows sources, not area), the sim with no enemies, the building grid, the bench ground at 3 km on the same heightmap, draw time in fog.
- **What does not:** raiders. Cost grows much faster than their number (50 → 0.5 ms, 200 → 5 ms); it looks like each raider checks every other one, I did not open the code to prove it. The "is it warm here" ask also walks every heat point, so thousands of lights would make it slow.
- **What I would change first:** put raiders in a coarse grid of cells so each one only looks at its neighbours, and let far-away raiders step less often. Second, the same cell grid for heat points. The ground can wait.

## What this did not measure

- **No real frame rate.** Batch draw time is one camera render into a texture with a tiny read-back. No vsync, no player build, no HUD, no post effects check. Treat 220-260 fps as "the ground is not the problem", not as the game's fps.
- **Raiders had no base to attack and no player near them.** Spread over an empty map they mostly walk. A real raid (targets, hits, death pieces) will cost more per raider.
- **No factory.** Belts, machines and heat networks at 3 km were not built; the 20k belts / 5k machines target is a separate test.
- **Trees and rocks ×9** keeps the 1 km density over 3 km. They are simple bench shapes, not art.
- **The bench ground is one Unity Terrain.** At 3 km with the 1025 map a cell is 2.9 m, which looks soft up close. 2049 is the realistic pick for 3 km.
- Memory numbers are the growth during the build as Unity reports it, in the editor, not a player build.
