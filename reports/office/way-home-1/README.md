# OFFICE-WAY-HOME-1: the way home from 60 m, seeds 1, 2, 3

**Game: 498873ce1 in every run.** Only the office test files change. They are on `office/way-home-1` (498873ce1 + `CrashWatch/Editor/CwProbe*.cs` only). The gate is `-cw60home`, code `CwProbeWayHome60.cs` and `CwProbeWayHome60b.cs`.

| what | test build | log |
|---|---|---|
| seed 1: scan, still, 8 lines, bare-hand climbs | a23649e99 | `runlog_seed1.txt` |
| seed 2: scan, still, 8 lines | d0e15e35c | `runlog_seed2.txt` |
| seed 3: scan, still, 8 lines | d0e15e35c | `runlog_seed3.txt` |
| seed 1: point 3 alone (climbs + the tree) | 7e988bc4d | `runlog_seed1_point3.txt` |

The changes from a23649e99 to d0e15e35c, 371c0e5cf and 7e988bc4d touch only point 3 (its own fresh start, the pack read again after it, one more log line for where his walk ends) and a switch to run point 3 alone. The scan, the lines and the still are the same code.

**FORCED in every row of every run: the machines are removed, and nothing else.** Warmth and health are **not** held. Every log row starts with `[FORCED: machines removed; warmth and health NOT held]`. No rifle is put in his hands (in the game it lies at the hull's mouth). Nothing is placed: no tree, no player, no teleport.

**The start.** It is the director's start line: SleeperStart's switches as the menu throws them, 20:00, at the wake spot. **Every try of every line begins with the game's own restart** (`CrashWatchRestart.Go`, what Alt+R calls). So every try starts at warmth 100 with the hull fire as the game lays it. He walks from the wake spot to his hull place by the grid's way (seed 1: 42 m in 27 s). He stands by the hull fire up to 30 s or to warmth 95, then walks out. A try that ends in his death is marked `DIED ... a test limit, not a finding` and is run once more from a fresh start. Both tries are in the tables.

## How it was measured (where it differs from the brief, said here)

1. **The grid (scan first).**
   - The grid is 800 x 800 cells of 0.25 m (200 x 200 m) centred on his hull place. It is not WayOnFoot's 80 m box.
   - Per cell: the ground under his body (`r.StandY`); whether his body fits (`r.BodyFree`, radius 0.39 m = CrashWatchRig.BodyR, against the wreck's and banks' colliders); and the world's fixed things (`r.WorldThingAt`).
   - Steps are **one-way**. Going down is always allowed. Going up is refused when the rise in one cell is more than 0.30 m (his stepOffset) at 50° or more, or when the slope ahead (0.75 m) is 50° or more (the walk cap).
   - "Back the same way" is the way out walked in reverse, checked step by step with those rules. "The shortest way home" is a search backwards from home with the same rules.
   - **Metres marked [grid] come from the grid.** Seconds marked [grid] are the grid metres divided by his own walked speed going out on that line. They are not walked.
2. **The 60 m point.** It is the cell 60 m from his hull place in the compass direction. **He walks the grid's shortest way to it, not a straight line** (waypoints every 2 m). So the way out is 59-77 m long.
3. **The walk (walk second).** He walks with real keys only: W held, the mouse turned toward the next waypoint. Back: first the way out reversed. If he is held, he walks the grid's shortest way home from where he stands.
   - "Held" means stuck 9 times, or not at the next waypoint in time.
   - **Metres and seconds marked [walked] are what he walked.**
   - "Got X m from home" is the straight distance from his hull place at the end of the way out.
4. **The still (point 4).**
   - The rule: take the straight line from the nearest live tree (one in an axe list, so it can be felled) to his hull place. The still place is where that line first meets a face of 50° or more, going home. It is taken 2 m short of the face, on the far side from home, looking home.
   - If no face is on the line, the still is at the steepest face within 60 m of home that he can walk to.
   - The still comes after a fresh start (20:00). **The game's clock reads 21:04 / 21:46 / 21:05 at the still.** The restart, the settle and the walk there (24-60 s; the clock runs about 1.2 game minutes per second) come first.
5. **The nose pinch** near (-23.2, -151.6) on seed 1 is counted (held within 3 m of it), not chased. Seeds 2 and 3 count at the game's own nose gap (`NoseGap55`).

## Seed 1 (build a23649e99): the hull place (-23.3, -157.8), he wakes at (7.0, -130.1)

Grid: 4998 cells where his body does not fit (wreck, banks), 1887 cells of fixed things, 5388 open cells with a face of 50° or more.

| line | way out [grid] | back the same way [grid] | shortest home [grid] | out [walked] | back [walked] |
|---|---|---|---|---|---|
| E | 65.1 m | **NO**: at (24.4, -157.6) a step up of 0.30 m in one 0.25 m cell (51°) | 72.8 m, 65 s | try 1: 65.7 m in 59 s, warmth 13 at the end. try 2: 65.6 m in 57 s | **held at the face's foot (22.4, -157.8)** going up the step, both tries. He died there (16.2 m in 42 s; 15.6 m in 33 s). He did not reach the grid's detour. |
| NE | 61.3 m | YES | 61.3 m, 42 s | 59.1 m in 40 s, warmth 82 | **HOME** the same way, 59.1 m in 42 s, warmth 54 |
| N | 61.4 m | YES | 61.4 m, 39 s | 59.2 m in 38 s, warmth 51 | **HOME** the same way, 59.7 m in 40 s, warmth 9 |
| NW | 65.0 m | YES | 65.0 m, 43 s | 63.0 m in 41 s, warmth 52 | **held at the nose pinch** (-23.3, -151.7), 6.1 m from his hull place, touching `COL_BERM_Wedge_Nose_Open` and `HULL_Nose`. The grid's detour was 7.5 m [grid]; he walked 17.5 m in 52 s and was held at the pinch again. Alive, warmth 64 (by the fire). |
| W | 70.0 m | **NO**: at (-34.3, -155.8) a step up of 0.35 m (55°) | 70.0 m, 43 s | 67.6 m in 42 s, warmth 46 | He walked back the same way **past (-34.3, -155.8)**, where the grid refuses. Then he was **held at the nose pinch** (-24.2, -152.8), same colliders. The grid's detour was 9.4 m; he walked 14.6 m in 54 s and was held at the pinch again. Alive, warmth 80. |
| SW | 74.1 m | YES | 74.1 m, 45 s | 71.8 m in 43 s, warmth 44 | **HOME** the same way, 71.5 m in 71 s, warmth 27, health 29 |
| S | 74.2 m | YES | 74.2 m, 50-56 s | 71.6 m in 48 s; 72.3 m in 55 s | died at (-19.4, -154.3) touching `HULL_Nose`, 4.4 m from his hull place, both tries (66.5 m in 53 s; 65.7 m in 51 s) |
| SE | 70.3 m | YES | 70.3 m, 65-67 s | 69.2 m in 64 s (1.08 m/s); 70.7 m in 67 s | died at (-18.6, -158.8) after 55.9 m in 40 s; at (-16.4, -162.8) after 51.2 m in 38 s |

- **Nose pinch stops: 31** (held within 3 m of (-23.2, -151.6)); the lines held there are NW and W.
- **Other things that stopped him:** the step at the face's foot on E (ground, `Chunk 8,7`, rubble). `HULL_Nose` at (-19.4, -154.3) on S.

## Seed 2 (build d0e15e35c): the hull place (25.1, -127.7), he wakes at (7.0, -129.9)

Grid: 5297 cells where his body does not fit, 343 fixed, **55879 open cells with a face of 50° or more** (two long faces: west and south-east of the hull; see the map).

| line | way out [grid] | back the same way [grid] | shortest home [grid] | out [walked] | back [walked] |
|---|---|---|---|---|---|
| E | 61.9 m | YES | 61.0 m | **not out**: held at (66.4, -127.6) on rubble at 34° (`Chunk 8,8` / `Chunk 8,7` ground), **41.2 m from home**. He died there, both tries (52.4 m walked in 87 s). | - |
| NE | 62.2 m | **NO**: at (50.1, -102.4) a step up of 0.34 m (54°) | 62.0 m, 52 s | 61.9 m in 52 s, warmth 22 | died at (33.7, -118.4) after 50.3 m in 54 s; at (31.3, -122.5) after 54.1 m in 52 s |
| N | 65.4 m | **NO**: at (29.1, -104.7) a step up of 0.45 m (52°) | 65.4 m, 46 s | 63.1 m in 44 s, warmth 43 | **held at the hull's middle** (29.6, -124.9), 5.0 m from his hull place, touching `COL_BERM_Wedge_Mid_Front` and `HULL_Mid`. The grid's detour was 6.4 m; he walked 0.3 m and died there. Same in both tries. |
| NW | 70.0 m | YES | 70.0 m, 48 s | 67.1 m in 46 s, warmth 21 | died at (12.3, -110.3) after 38.8 m in 46 s, both tries |
| W | 72.6 m | YES | 72.6 m, 57 s | 72.9 m in 57 s, warmth 14 | died at (-4.7, -127.5) on a 24-30° slope after 34.3 m in 42 s, both tries |
| SW | 74.5 m | **NO**: at (13.1, -145.2) a step up of 0.33 m (53°) | 74.5 m, 60 s | 76.7 m in 62 s, warmth 0 at the end | died at (-9.8, -161.9) on rock at 44° after 16.5 m, both tries |
| S | 70.0 m | **NO**: at (31.4, -131.9) a step up of 0.36 m (55°) | 70.0 m, 82-86 s | 77.0 m in 94 s (0.82 m/s), warmth 0 | died at (24.9, -183 to -185) on rock at 21° after 2.5-6.0 m, both tries |
| SE | 74.4 m | YES | 64.9 m | **not out**: held at (50.0, -132.3) on rubble at 34° (`Chunk 9,7` ground), **25.3 m from home**. He died there, both tries (38 m walked in 87 s). | - |

- **Nose pinch stops: 0** (at the game's nose gap (39.2, -101.0); no line passes it).
- **Other things that stopped him:**
  - Rubble at 34° at (66.4, -127.6) on E and at (50.0, -132.3) on SE. Both are under the 50° cap; he was held there on the way out.
  - The hull's middle (29.6, -124.9) on N.

## Seed 3 (build d0e15e35c): the hull place (39.3, -102.2), he wakes at (6.4, -130.7)

Grid: 6366 cells where his body does not fit, 2289 fixed, **146 open cells with a face of 50° or more** (small, near the hull and the wreck).

| line | way out [grid] | back the same way [grid] | shortest home [grid] | out [walked] | back [walked] |
|---|---|---|---|---|---|
| E | 70.4 m | **NO**: at (49.3, -104.7) a step up of 0.31 m (51°) | 70.4 m, 51 s | 67.6 m in 49 s, warmth 41 | **HOME the same way**, 70.0 m in 50 s, past (49.3, -104.7), where the grid refuses. Warmth 26. |
| NE | 73.8 m | YES | 73.8 m | **not out**: held at the hull's nose (38.5, -106.6), touching `HULL_Nose` and `COL_BERM_Wedge_Nose_Open`, 4.4 m from home, after 22.7 m in 71 s | back to the hull place, 3.6 m |
| N | 74.0 m | **NO**: at (33.8, -96.2) a step up of 0.31 m (51°) | 74.0 m, 44 s | 71.5 m in 43 s, warmth 37 | **held at the hull's nose** (34.6, -104.9), same colliders, 5.3 m from home. The grid's detour was 9.5 m; he walked 0.0-1.4 m and died there. Same in both tries. |
| NW | 69.6 m | YES | 69.6 m, 43 s | 67.4 m in 42 s, warmth 38 | **HOME** the same way, 68.3 m in 54 s, warmth 9 |
| W | 63.8 m | YES | 63.8 m, 42 s | 61.7 m in 41 s, warmth 39 | **HOME** the same way, 61.9 m in 40 s, warmth 4 |
| SW | 60.9 m | YES | 60.9 m, 39 s | 59.0 m in 37 s, warmth 78 | **HOME** the same way, 58.7 m in 33 s, warmth 69 |
| S | 61.1 m | YES | 61.1 m, 45 s | 59.1 m in 43 s, warmth 41 | **HOME** the same way, 59.0 m in 33 s, warmth 10 |
| SE | 65.3 m | YES | 65.3 m, 48 s | 62.6 m in 46 s, warmth 36 | **HOME** the same way, 62.7 m in 36 s, warmth 10 |

- **Nose pinch stops: 0** within 3 m of the game's nose gap (38.7, -102.3). The holds on NE and N were 4.3 m and 4.8 m from it, at `HULL_Nose`.

## Where the grid and the walk disagree

- Seed 1 W and seed 3 E: the grid refuses a step of 0.35 m / 0.31 m on the way back. He walked past both.
- Seed 1 NW, W; seed 2 N; seed 3 NE, N: the grid has open cells past the hull's nose or middle. He was held there (the colliders are named in the rows).
- Seed 2 E, SE: the grid has no face at (66.4, -127.6) or (50.0, -132.3) (34°). He was held there on rubble.

## 2. The maps

`map_seed1.png`, `map_seed2.png`, `map_seed3.png`. Each has north up, a 20 m scale, x/z coordinates every 20 m, and a legend.
- Drawn: his hull place, where he wakes, the faces of 50° or more (red), the wreck and banks (dark grey), the fixed things (brown) and the dead trees.
- Also drawn: the 8 ways out (solid), and the grid's way home (dashed) where the grid refuses the way out reversed.
- Also marked: the still place and the nose pinch.
- **The camp trees (live, can be felled) are off the 200 m square on seeds 1 and 2**, so the map gives an arrow and their place:
  - seed 1: 6 trees at x 112-137, 139-164 m from the hull place;
  - seed 2: 6 trees at x -106 to -92, 121-143 m from it.
  - On seed 3 they are on the map, to the north-west.
- The map files from the probe are next to them (`map_seedN.txt`, 0.5 m cells, and `map_seedN_heights.txt`, 1 m). The drawing script is `wh60_map.py`.

## 3. Seed 1: bare hands on the face, with and without the tree

**The climb rule, read first** (`FreeClimber`, namespace GE.Survival.AnimMix; settings `FreeClimbSettings`):
- The move key held into a face too steep for his feet takes hold, after about 0.35 s.
- Space lunges up. Left Ctrl lets go.
- Bare hands hold to `bareTo` 60°. Climbing slopes is on without gear (`slope` 1, `slopeNeedsGear` false).
- What the game says when it refuses: `too steep for bare hands (N deg)`, `overhang`, `no hold: ...`, `cannot get up here: ...`.

**Without the tree** (5 runs: builds 6dcd15be7, a23649e99, d0e15e35c, 371c0e5cf, 7e988bc4d; the same each time). He went from the low side (east, x 23.5) facing west, W held 2.5 s, then 4 Space.

| row | the face [scan] | what the game says | result |
|---|---|---|---|
| y -145 | 61° [scan], the game shows **59°** | `on the wall: 59 deg`, then `over the laid-back crest` | **took hold and went over the top**, 1 hold, 0-1 lunges. 4.79-5.06 m up; the top of the face is 3.32 m above his start |
| y -142 | 57° [scan], the game shows 54° | `on the wall: 54 deg`, then `over the laid-back crest` | **took hold and went over the top**, 1 hold, 0 lunges. 4.41-4.53 m up; the top is 2.77 m above his start |

No refusal was printed at either row. Stills (run of a23649e99): `stills/seed1_climb_bare_hands_no_tree_y145_W.png`, `..._y145_space.png`, `..._y142_W.png`, `..._y142_space.png`. In the 7e988bc4d run the game's note after the Space at y -145 reads `no hold below: too low` while the result line says `over the laid-back crest`; both are in `runlog_seed1_point3.txt`.

**With the tree: not measured. The test did not get the tree to the face.** Nothing was placed (the only FORCED thing stays: machines removed).
- The tree used: the nearest live tree, a 13 cm tree at (113.9, -135.9), 92 m from the face's foot at y -145. It is one of the 6 at x 112-137.
- Each try starts fresh (warmth 97). He walks to the axe (44 m in 32 s, warmth 88), takes it (`the axe taken True`), then walks to the tree.
- The grid has no way from the axe's place (10.0, -127.9) to the tree (the tree is outside the 200 m square), so he takes the game's own way (`Way55`, the one the carry page used).
- **Run 371c0e5cf: he froze on the way to the tree** (`you froze`). Its log has no place for it.
- **Run 7e988bc4d: he froze at (92.3, -137.4), 20 m short of the tree, after 83 m in 114 s.** The clock read 00:03, warmth 0, health 0, `you froze`.
- Runs 7 and 8 did not reach the tree part (it began at warmth 0 after the climbs; fixed by its own fresh start in d0e15e35c, and the axe read in 371c0e5cf).
- For comparison only, from the carry page (warmth held there): the trunk carry from (113, -136) to his place took about 182 s.

## 4. The stills

- `stills/seed1_still_below_face.png` (the game's own lines for each still: `stills/seedN_stills.txt`)
  - Rule: the line from the nearest live tree (113.9, -135.9) meets the face at (22.4, -150.6), 55°.
  - Taken at (24.1, -149.9), 21:04, looking home (west).
  - He walked there 30 m in 24 s from the fresh start.
- `stills/seed2_still_below_face.png`
  - Rule: the line from the nearest live tree (-92.5, -156.3) meets the face at (-51.6, -146.4), 55°.
  - Taken at (-53.0, -146.6), 21:46, looking home (east). Warmth 3 when taken.
  - He walked 69 m in 60 s.
- `stills/seed3_still_below_face.png`
  - **No face on the line** from the nearest live tree (-42.1, -42.2) to his hull place. So the worst place: the steepest face within 60 m of home he can walk to, 59° at (43.3, -111.0).
  - Taken at (41.1, -110.0), 21:05, looking home.
  - An orange figure stands in front of the camera in this still.

## The runs before these (kept, not used)

| run | test build | what went wrong in the test |
|---|---|---|
| 1 | 9924a0330 | trees filtered by a live-object check: none found, the "nearest tree" was the hull |
| 2 | a5e0aee20 | the world as first loaded is 09:20, not the player's start |
| 3 | 97be7f321 | the restart refused (`CrashWatchRestart.Go` needs the Play switches); the rifle was put in his hands by the shared probe start |
| 4 | cb5545eea | the still rule took a dead tree with no object |
| 5, 6 | 13d1f4852, 670eed771 | he did not move: the gate did not feed the scripted keys each frame (`GateInput.Tick`). Run 5's one still was deleted by mistake when the output folder was cleared; its log is kept. |
| 7 | 6dcd15be7 | complete, but each try after the first began where the last one ended (the hull fire burnt down to 0 for later lines). Its numbers match run 8 where both started fresh. |

All logs are kept on the office machine.
