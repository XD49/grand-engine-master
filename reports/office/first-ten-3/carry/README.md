# cw58: the trunk carry, seed 1

The game is survival/sleeper-1 @ 498873ce1 in every run. Only the test code changes between runs. That code is on office/first-ten-3:

| run | test build | what it did |
|---|---|---|
| run 1 | 9da275574 | walk back by the game's way finder; went back and forth along x≈23; ended by hand |
| run 2 | 94293d6c0 | walk back by fixed points from the walk out; same back-and-forth at x≈23; ended by hand |
| run 3 | cca2fc286 | scan + carry round through row y -110. Q was not pressed, so the "without the trunk" walk still had the trunk |
| run 3b | f95ef863c | scan + walk without the trunk (Q let go) + carry round through row y -110 |

**FORCED in every row of every run:** his warmth and health were held at 100 and the machines were taken away. These runs test the tree and the way back, nothing else.

## What counts

1. **He took the trunk by its end, every run.**
   - He stood 0.69 m from the near end.
   - He aimed the crosshair 0.05 to 0.35 m in from the end and pressed F, which gave "took the thin tree by one end".
   - The tree: 'thin tree' 3.9 m, 14 kg.
   - Loose kindling or sticks under the crosshair went into the pack first.
   - Stills `stills/304_trunk_end_aimed.png`, `305_trunk_taken.png`. `306_felled_piece_after_F.png` shows the same moment as 305 (22:19, same place).
2. **He walked with it.** On the same ground in run 3b, between x 64 and 24: 2.7 m/s going out without the trunk (x 23.9 to 63.9 in 15 s), about 1.6 m/s coming back with it (each 15 s from x 90 to 42).
3. **S with the trunk (run 1).** At the end of the walk, S for 1.5 s moved him back 2.37 m, and the trunk stayed his. He was not stuck before it: in the 15 s before S he moved at 1.8 m/s. The log shows only that S moves him back with the trunk kept.
4. **He reached his place with the trunk (runs 3 and 3b).**
   - The route went through the open row y -110, then (-2.9, -148.8), (-20.7, -149.1), the nose pinch (-23.2, -151.6), and his place (-23.3, -157.8).
   - Run 3: there in 182 s, 0.7 m off, the trunk his.
   - Run 3b: there in 186 s, 0.7 m off, the trunk his.
   - Stills `308_carry_at_nose_gap.png` and `309_carry_end.png` (he stands in the hull). **Neither still shows the trunk.** That he arrived with it rests on the log line ("the wood still his True").

## The face at x≈21-22 (the step he could not get back up)

**Scan, no walking** (`scan_rows_run3b.txt`; identical in run 3).
- The ground was sampled every 0.25 m along x from 32 to 15, going west, in rows y -100 to -200 every 1 m.
- Each row lists the steepest slope met going west. The walk cap is 50° (read from the game's settings).
- **Open rows: 9 of 101: y -100 to -105 and -108 to -110** (37-49°). All other rows are closed (50-85°).
- The face runs straight along x 20.5-21.5 for the whole 100 m.
- East of it the ground is flat at 13.06 m in every row.
- At x 15 the ground stands 15.5 m (north) up to 25.1 m (south).
- Near the walk-out line: y -145 is 61°, y -148 is 66°, y -195 to -200 is about 85°.
- Row -103 has a charred trunk and row -110 a charred stump on the row (54° and 69° on "anything solid"). Neither is ground, so both rows count as open, and he walked row -110 without trouble.

**Without the trunk (run 3b).**
- From (24.8, -145.0), west for 20 s, with Q pressed first and "let the thin tree go" shown.
- **HELD below the face:** furthest west x 22.5, ended at (23.0, -153.7).
- MoveBody refused: False. The steepest slope under him was 7.1° (ice / frozen soil); he only touched 'Chunk 6,7 ground'.
- **It is the ground, not the drag.** He is held the same way with the trunk (run 3: x 22.5, refused False, 8.5°).
- Going down the face eastward works; on the walk out he crossed it at y≈-148 at 1.8 m/s.
- This fits office/first-ten-1 rise-stills (22.5, -154.8), ruled not a bug. The scan stops at y -200, where the face is still about 85°, and at y -100 in the north. Of the open rows, **only y -110 was walked**, at 49.3°.
- MoveBody reading "refused False" here, against "Refused" in first-ten-1, is as seen. Its slope reads the ground under his feet, not the face in front of him.

Still `stills/307_face_from_23_-145_west.png`: from (23.2, -145.0) looking west, his own camera, nothing dragged. It is dark: the face is the black rise, with the hull's top and the fire beyond.

## The nose pinch

- In runs 3 and 3b he was held once each, at (-21.1, -153.6), about 2 m from the pinch (-23.2, -151.6), between the pinch and his place.
- He was touching `CrashDrifts_col/COL_BERM_Wedge_Nose_Open` and `Hold (hosted)/body keep-out`. The ground ahead falls 1.1-1.25 m at 0.5-2 m.
- The trunk's line went through nothing at the hold.
- Over the whole carry, sampled each second, the trunk's line went through:
  - run 3b: only `COL_BERM_Wedge_Nose_Open`;
  - run 3: `COL_BERM_Wedge_Nose_Open` and `Hold (hosted)/body keep-out`.
- He went on and arrived.
- Stops on ground under the cap that were not the game's own HELD: 0.
- Count: **1 nose stop per carry, 1 of 1 holds within 3 m of the pinch**, in each of runs 3 and 3b.

## Bug

- **Words: "F let go" with the trunk in hand.** After F takes the trunk, the line says "took the thin tree by one end: drag it, walk into the fire to push it in, F let go". F did not let go in run 3. The director's rule is in `LoopInventory.cs:115` (TapF): "F never lets go of, sets down or throws what is held; Q alone does (a dragged tree: Q)", and a press of F with a dragged tree says "Q lets the tree go". The old words are in `WoodFireRig.cs:382`. Build: game 498873ce1. Coder 3 has it.

## Not tested

- A bare-hand climb of the face (seed 1, y -145 and -142, is on `office/way-home-1`, reports/office/way-home-1/README.md, point 3).
- The face north of y -100 (to come on `office/way-home-1`).
- Seeds 2 and 3.

## As seen, not bugs

- **The back-and-forth in runs 1 and 2 is the test's steering, not a game bug.** The walker aimed at a point straight through the face and slid along it.
- **"WayOnFoot gave no way from (113, -136)."**
  - In the code (CrashWatchRig WayOnFootR), the search box is capped at 320 cells × 0.25 m = 80 m a side, plus a 9 m pad. From (113, -136) his place is about 136 m away, outside the box, so it returns no way.
  - It is not built to reach that far.
  - From (22.4, -145.0) it was inside the box and also gave no way. That fits the face: the only open rows, y -110 and north, lie outside that box's rows.

## Files

- `stills/304-309_*.png`: run 3b.
- `scan_rows_run3b.txt`: the 101 rows.
- `runlog_run1_loop.txt`, `runlog_run2_fixed_points.txt`, `runlog_run3.txt`, `runlog_run3b.txt`: the probe lines of each run.
- The full Unity logs are kept off the branch.
