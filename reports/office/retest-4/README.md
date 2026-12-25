# OFFICE-RETEST-4: the first start, death and Alt+R, the rifle's beam, the "Q let go" words, cw30, cw39, and the three held places (point 7)

- **Game:** `survival/sleeper-1` @ **55bfdd8e6**, unchanged.
- **Test files:** branch `office/retest-4`. Its game files are those of 55bfdd8e6; only office test files are added.
  - Test build **ed783a1a2** for all runs except `s1_trunk`.
  - Test build **6deb7f8f4** for `s1_trunk`. It only differs in the trunk part: he stands within the axe's reach.
- **How it ran:** the editor in a window (never batch), on the office PC, on 2026-12-26 from 01:13. Bugs only.
- **The gates:** cw30 and cw39 ran as they are in 55bfdd8e6. My CwProbe.cs change only adds `cw61` to its lists.

## Weak points of this test (read these first)

1. **The first Play of each run is started by a script, not by a hand.** `-executeMethod CwProbe.RunAndQuit` opens Survival_Loop in a freshly started editor and turns Play on from code, with the director's start switches (SleeperStart).
   - The director starts from an editor already open, using the menu.
   - The **second Play** in each full run uses the director's own menu item, `GE/CrashWatch/Play the Watcher walk (this Play only)`, called with `ExecuteMenuItem`. That is the closest to his path. It was done 4 times (seeds 1, 1, 2, 3).
2. **The input is input-system events from the test (GateInput), not a hand.** "W held and the mouse moved from frame one" begins at the first frame the editor ran the test's update. That is **10–13 s after the game's own first frame** (see point 1).
   - No test input could reach the game before that.
   - The mouse turned 3 px a frame. I did not measure whether the view turned in the black, only where he walked.
3. **The pictures of the window come from outside Unity.** Windows' screen copy (`CopyFromScreen`) of the editor window, about every 0.31 s (`tools/grab61.ps1`). Nothing is sent to the window.
   - A picture's time is the grabber's clock, not the game's.
   - The Game view is found by its fixed place in this layout: a 1936×1048 window, with the Game view 1101×506 at x 372–1472, y 132–638.
   - The classes are thresholds (`tools/pics61.py`):
     - "black": over 97 % of the Game view under 12/255;
     - "No cameras rendering": the editor's two grey lines in the middle;
     - "Play lit": the Play button blue.
   - Words are measured as their lit pixels (over 40/255): the brightest one and the 95th percentile.
4. **"RIFLE can be read" is my own eye** on the stills at 1:1 size, 1101×506. No text reader was used. The game stills are the game camera's picture, not the window's.
5. **Warmth and health were HELD at 100 every frame (FORCED)** during the rifle walk and the trunk. Nothing else was held. The hold was let go before the death part.
6. **The deaths are not the same on each seed.** Seed 1: he froze (2 runs). Seeds 2 and 3: the machines tore him down. He stood still 40 m from the wake spot, away from the fires, until he died.
7. **Point 5 (the trunk) is seed 1 only, from a separate run (`s1_trunk`).**
   - In the first seed 1 run my test stopped him 1.7 m from the tree. The axe reaches 1.5 m (`WoodAxe.treeReach`), so 0 swings counted. That was my test's mistake, not the game's.
   - The trees by the wake spot are all "dead tree" (13–14 cm).
8. **Frame rate (point 6)** is my own passive counter (`Fps61` in `CwProbeRetest61.cs`): frames per real second from `Application.onBeforeRender`, one line a second, in the editor's Play.
   - It includes the editor's own cost, and it does not touch the gate.
   - The gates print no frame rate.
9. **A first try of seed 1 was thrown away.**
   - Its second Play turned Play on directly. In this game that leaves the watcher off by design: `CwTools.cs:46` turns `PlayOn` off when Play stops, and only the menu turns it on.
   - My test was mended to use the menu, and that try's pictures were deleted.
   - While moving the play copy between test builds I also reverted the gate's own output files in `reports/world/crash-watcher/`. The probe lines in `runlines/` are not affected.
10. **The rifle stills were taken after the start part settled, not at the lift.** The first still (turned to the rifle from the wake spot) is the clock's 20:07. The black lifted at 20:00–20:01.

## What I found (bugs and questions)

- **A. After Play begins, the window shows Unity's "Display 1 / No cameras rendering" for 9.8–13.2 s before the black.**
  - The game counts its black from its first frame, but the window shows no black for that long. Windows marks the editor "not responding" in about two thirds of those pictures.
  - On the director's menu path (the second Play), the Play button is lit all through it: 31–38 pictures, 9.8–12.3 s.
  - Then comes the black with "Starting ..." (6.2–10.6 s), then the world.
  - Before the first Play, the Game view also shows "No cameras rendering": 346 of 347 pictures taken before Play was lit.
  - The old picture (grey field, a figure with a rifle) is **not seen in any of the 14 starts**.
- **C. The rifle's beam is drawn through the middle of the word RIFLE.** It hides the F on all three seeds, from about 10 m in.
  - See `rifle_seed1_closeups.png`, `rifle_seed2_closeups.png` and `rifle_seed3_closeups.png`.
- **D. (taken off the bug list.)** F at a piece the test aimed at ('kindling', kind twig) gave "stick into the inventory (6)".
  - `LoopInventory.cs:86` files a twig as "kindling" under the wood rules. So F most likely took a stick lying beside it.
  - Why F took a different piece from the one aimed at is **not explained**. I did not print which piece was really gone after F.
- **E. The gate's exception.** In cw30 run 3, after the game's own restart, the gate's code read a destroyed sleeper: `MissingReferenceException` at `CwProbeWalk.cs:353` (`SwarmSleeper.Front`). The run ended with exit 3 and no RESULT line. This is a bug in the gate's code, not the game.
  - **cw30 itself is an open test, not a bug: check 5 never had a fair try** (see section 3).
- **H. After "the machines tore you down", F still takes wood. Seen once** (cw30 run 3, `runlines/cw30_r3.txt` lines 163–164).
  - In the code he falls first, and the world stops only 2.2 s later (`CrashWatchDeath.StopAfterS`). F is not switched off in that time.
- **I. He walks during the black at the first start.** With W held he moved 2.8–3.6 m after the game set him down, in all six W runs (section 1). The keys should be dead there.
- **J. "F take kindling, dry" shows while he drags a felled tree** (point 5). F refuses it with "Q lets the tree go", so the prompt is false.
  - Cause: `WorldHud.cs:317` does not ask whether he is dragging a tree.

- **F. Point 7, not bugs:**
  - The dark figure in front of his camera beside the hull's wall is **his own body**: the game's camera stands behind him.
  - The second, lit figure further off to the left in `03_pt7_3_B_held.png` is **not known**. See section 7.
- **G. Point 7:** on all three first-pass ways he now passes. Each way was walked once.
  - Next to them he stopped in two places: seed 2 at (28.2, -124.9), and seed 3 at (34.9, -104.4).
  - In both he is **wedged between the bank and the steel**: a snow bank's collider (COL_BERM_Wedge_Mid_Front, COL_BERM_Wedge_Nose_Open) against the hull. He touches the hull itself in both.
  - **He came free by himself after every hold.** He walked to the next try's start with keys alone (`pt7_s2.txt` line 53; `pt7_s3.txt` lines 56 and 79).
  - By the Lead's rule (`CwProbeGaps.cs:43`: "a dead end he backs out of is no bug; HELD is"), these are **dead ends, not bugs**.
  - Seed 3 nose A is **gone**.

**Seen, accepted:**
- **B. The "Starting ..." and "Starting again ..." words are grey, not full white.** No pixel is above 230/255, and the 95th percentile is 216–221 (first start, death restart and Alt+R, all seeds). The death line is full white (255). Dopamine Factory accepts this as it is.

## 1. The first start: seeds 1–3, three starts each, plus one second Play in the same editor

- **Builds:** game 55bfdd8e6, test ed783a1a2 (`s1_trunk`: 6deb7f8f4).
- **A new Unity start for each run:** 10 starts, of which 9 are the asked ones and `s1_trunk` is an extra. There are 4 more starts by the menu in the same editor (the "2nd Play" rows).
- **What the window showed, in order, every time:** Unity's opening window → the editor with "No cameras rendering" → black with "Starting ..." → the world.
  - There was **no daylight flash** and **no picture of the world before the black**.
  - There was **no frozen picture after the lift**: the change from the first picture after the lift to the next is 2.6–18.6, where 0 would be a frozen picture.
- **Nothing on his body:** the game's own line at every lift says "his hands empty (has the rifle False, 0 gun renderers drawn on him, the gun script off True)".
- **"In time":** every start lifted with **ready True**. The game held the black 16.3–23.6 s, under the 90 s limit.
- **Does he move during the black?**
  - With no input, he jumps 1.33 m once, at the game's frame 4. That is the game setting him at the wake spot: (6.97, -130.06) on seed 1, the same place every time.
  - With W held, **he walks during the black**: 2.8–3.6 m after that jump, then 2.1–2.7 m in the first second after the lift. This is bug I.

| run | seed | input | the game: black held (s), ready | window: 'No cameras rendering' from the game's first frame to the black (s) | window: black (s) | change from the first picture after the lift to the next (0 = frozen) | his place at the test's first step / the lift / 1 s after | moved in the black |
|---|---|---|---|---|---|---|---|---|
| s1_full | 1 | none | 17.72, True | 10.6 (33 pictures) | 7.2 | 13.4 | (8.20, -129.54) / (6.97, -130.06) / (6.97, -130.06) | 1.33 m |
| s1_full (2nd Play, menu) | 1 | none | 16.27, True | 10.2 (31 pictures) | 6.2 | 7.9 | (8.20, -129.54) / (6.97, -130.06) / (6.97, -130.06) | 1.33 m |
| s1_trunk | 1 | none | 18.13, True | 10.9 (34 pictures) | 7.5 | 4.6 | (8.20, -129.54) / (6.97, -130.06) / (6.97, -130.06) | 1.33 m |
| s1_trunk (2nd Play, menu) | 1 | none | 16.61, True | 10.3 (32 pictures) | 6.6 | 4.3 | (8.20, -129.54) / (6.97, -130.06) / (6.97, -130.06) | 1.33 m |
| s1_wm1 | 1 | W + mouse | 18.46, True | 11.6 (36 pictures) | 7.2 | 9.5 | (8.20, -129.54) / (6.39, -126.80) / (6.02, -124.69) | 4.65 m |
| s1_wm2 | 1 | W + mouse | 18.03, True | 11.1 (34 pictures) | 7.2 | 18.6 | (8.20, -129.54) / (6.48, -127.27) / (6.10, -125.14) | 4.17 m |
| s2_full | 2 | none | 23.53, True | 13.1 (41 pictures) | 10.6 | 3.1 | (8.30, -129.60) / (7.00, -129.90) / (7.00, -129.90) | 1.33 m |
| s2_full (2nd Play, menu) | 2 | none | 21.76, True | 12.3 (38 pictures) | 9.6 | 2.6 | (8.30, -129.60) / (7.00, -129.90) / (7.00, -129.90) | 1.33 m |
| s2_wm1 | 2 | W + mouse | 23.56, True | 13.2 (41 pictures) | 10.6 | 7.4 | (8.30, -129.60) / (7.00, -126.70) / (7.00, -124.38) | 4.53 m |
| s2_wm2 | 2 | W + mouse | 23.16, True | 13.1 (41 pictures) | 10.3 | 13.5 | (8.30, -129.60) / (7.00, -126.80) / (7.00, -124.47) | 4.43 m |
| s3_full | 3 | none | 20.73, True | 11.7 (36 pictures) | 9.1 | 3.1 | (7.67, -130.38) / (6.37, -130.68) / (6.37, -130.68) | 1.33 m |
| s3_full (2nd Play, menu) | 3 | none | 18.71, True | 9.8 (31 pictures) | 9.0 | 5.4 | (7.67, -130.38) / (6.37, -130.68) / (6.37, -130.68) | 1.33 m |
| s3_wm1 | 3 | W + mouse | 20.64, True | 11.5 (36 pictures) | 9.3 | 3.7 | (7.67, -130.38) / (6.37, -127.04) / (6.37, -124.39) | 4.97 m |
| s3_wm2 | 3 | W + mouse | 20.56, True | 11.7 (37 pictures) | 9.0 | 6.0 | (7.67, -130.38) / (6.37, -127.32) / (6.37, -124.65) | 4.69 m |

**How to read the table:**
- **The game's first frame** = the lift minus the game's own "held" seconds. The game's line is "CW first start: the black screen stayed X real s from the rig's first frame".
- **"Moved in the black"** includes the 1.33 m jump.
- **The test's first step** is where the test first saw him. The game had already set him down by then.
- **"Play lit":** in the first starts of the W + mouse runs, the Play button was not yet lit in those pictures. In the 2nd Play rows it was lit in all of them.

**The game's own lines, for every start, are in `runlines/<run>.txt`:**
- `CW first start: the black screen stayed ... (ready for 20 frames: ...)`
- `CW first picture: the first start: ready True; his hands empty ...`

**Pictures:**
- `window/<run>/`, cut to the Game view and the Play button row:
  - the picture before the black;
  - the first, middle and last pictures of the black;
  - the first picture after it, and about 1 s after;
  - every class of every picture, in `<phase>_classes.csv`.
- `seed<N>/<run>/frames_first_start.csv` and `frames_second_play.csv`: every game frame of the first start, with real time, wall time, the black's state, his place and W.

## 2. Death and Alt+R: the words over the black

- **The death line ("You died (you froze)." / "You died (the machines tore you down).") is full white:** 255/255 in every picture, for 2.8–3.1 s.
  - Behind it the world is still faintly there (at most 10/255, the frost edge).
- **"Starting again ..." is grey:** brightest 230, 95th percentile 216. See B (seen, accepted).
- **"No cameras rendering" was not seen** at any moment between a death and the end of the Alt+R black, on any seed. It was seen only at the start of a Play (bug A).
- **The first picture after each restart** is not frozen (change 2.3–7.7).

| run | the death line on black: shown (s), brightest / 95th pct of its lit pixels | 'Starting again ...': shown (s), brightest / 95th pct | the black after the death in all (s) | Alt+R: black (s), its words brightest / 95th pct | 'No cameras rendering' between the death and the end of the Alt+R black |
|---|---|---|---|---|---|
| s1_full | 3.1, 255 / 255-255 | 16.6, 230 / 216-216 | 19.7 | 17.0, 230 / 216-216 | 0 |
| s1_trunk | 2.8, 255 / 255-255 | 16.8, 230 / 216-216 | 19.6 | 16.8, 230 / 216-216 | 0 |
| s2_full | 3.1, 255 / 255-255 | 22.4, 230 / 216-216 | 25.5 | 21.8, 230 / 216-216 | 0 |
| s3_full | 3.1, 255 / 255-255 | 19.8, 230 / 216-216 | 22.9 | 19.2, 230 / 216-216 | 0 |

**The game's lines:**

| run | death restart: load (s) / the black held after it (s) / ready | Alt+R: load (s) / held (s) / ready |
|---|---|---|
| s1_full | 10.5 / 5.6 / True | 10.6 / 5.8 / True |
| s2_full | 13.1 / 8.8 / True | 12.7 / 8.8 / True |
| s3_full | 11.2 / 7.4 / True | 11.0 / 7.3 / True |

## 3. cw30, windowed, seed 1, three runs

- **Builds:** game 55bfdd8e6, gate unchanged.
- **Command:** `-cw30 -cwSleeper 1 -cwRun N`, with a new Unity start each time.
- **What the gate forces (its own lines):**
  - the rifle is in his hands at the start;
  - the clock is set from 20:00 to 12:00.

| run | result | the failing line |
|---|---|---|
| 1 | **FAILED** | `FAIL 5: he carries it 38 m to the sleeper's fire in 25 s and sets it down there (still his at the fire True; it lies 17.6 m from the fire spot; ...)`; `DIED in 'carrying wood to the fire': cause 'you froze'; where: (19, 217) ... the nearest machine was 3.0 m` |
| 2 | **FAILED** | `FAIL 5: ... in 2 s ... it lies 36.3 m from the fire spot`; `DIED ...: cause 'the machines tore you down'; where: (9, 202) ... the nearest machine was 3.0 m` |
| 3 | **FAILED, no RESULT line, exit 3** | `FAIL 5: ... in 2 s ... it lies 37.5 m from the fire spot; ... 'nothing in the hands'`. He died ("the machines tore you down"), the game restarted, then `CWPROBE EXCEPTION MissingReferenceException: ... 'GE.Survival.Swarm.SwarmSleeper' has been destroyed` at `CwProbeWalk.cs:353` |

- Checks 1–4 passed in all three runs, and the gate's own lines are in `runlines/cw30_r<N>.txt`.
- **Check 5 never had a fair try, so cw30 is an open test, not a bug.** He died in every run, and the carry is not called broken:
  - Run 1: he died while carrying, 25 s in.
  - Run 2: the machines killed him as he took the wood (`cw30_r2.txt` lines 160–161: "took the thin tree", then "the machines tore you down").
  - Run 3: he was dead before he took it (`cw30_r3.txt` lines 163–164: "the machines tore you down", then "took the thin tree"). So its "ok 5: F takes a piece" was done by a dead man (bug H).
- The cw30 rerun with warmth and health held was replaced by Dopamine Factory with cw30 on the next build (OFFICE-RETEST-5); it was not run here.
- `runlines/cw30_walk_runs_lines.txt` has the two lines the gate added to `reports/sleeper1/walk_runs.txt`. Run 3 added none.

## 4. The rifle from the wake spot (the clock about 20:07)

- **Builds:** game 55bfdd8e6, test ed783a1a2 / 6deb7f8f4. Warmth and health HELD (FORCED).
- The test turned his view to the rifle and logged how far the view was off it. The stills prove it.
- He then walked the game's own way to the rifle, with a still about every 3 m.
- The window and the Game view are 1101×506 (printed in every still's line in `seed<N>/<run>/stills.txt`).

| seed | from the wake spot to the rifle | view off the rifle | the beam in the first still | RIFLE first readable (my eye, 1:1) | stills |
|---|---|---|---|---|---|
| 1 | 34.7 m, rifle at (-18.6, -153.6) | 1.4° | seen: a thin white line above the hull, about 1 px wide | 5.5 m (at 8.3 m and 11.3 m the word is a few pixels, with the F hidden by the beam) | `seed1/s1_full/01..12`, `seed1/s1_trunk/01..12` |
| 2 | 37.3 m, rifle at (36.3, -106.9) | 0.7° | seen, short and low, near a fire's glow | 5.8 m (clear at 2.8 m) | `seed2/s2_full/01..14` |
| 3 | 37.0 m, rifle at (34.9, -107.1) | 0.7° | seen, short and low | 7.0 m (clear at 4.0 m) | `seed3/s3_full/01..13` |

- The close-ups are side by side in `rifle_seed1_closeups.png` (14.3, 11.3, 8.3, 5.5 and 2.5 m) and in `rifle_seed2_closeups.png` and `rifle_seed3_closeups.png` (the wake spot, then the last five stills).
- On every seed the beam runs through the middle of the word (bug C).
- The old "beam in his view" line was not used.

## 5. The words while holding wood (seed 1, `s1_trunk`, test 6deb7f8f4, warmth and health HELD)

**The Checker's still:** `seed1/s1_trunk/13_trunk_taken.png` is the full Game view (1101×506, his own camera with the HUD, at the window's size). It was taken right after F took the trunk. The line `took the thin tree by one end: drag it, walk into the fire to push it in, Q let go` is readable in it, above the bar.

The same still also shows an **F prompt while he drags the trunk:** `F take kindling, dry` (the light piece next to him). F refuses it with "Q lets the tree go", so the prompt is false: bug J.

The axe was taken from the bar. A "dead tree" 14 cm × 3.6 m was felled in 4 swings at 1.01 m. The pictures are in `point5_lines_seed1.png` (the bottom of each still) and `seed1/s1_trunk/13..18`.

| step | what happened | the line on screen |
|---|---|---|
| F at the trunk's end | took it by the end, dragging | `took the thin tree by one end: drag it, walk into the fire to push it in, Q let go` |
| F again, while dragging | nothing changed: still dragging | `Q lets the tree go` |
| Q, while dragging | let go | `let the thin tree go` |
| F at a light piece (the one the test aimed at: 'kindling', kind twig, 0.4 m) | into the inventory, not into his hands | `stick into the inventory (6)`. Bar place 4 'stick' went 5 → 6. Most likely a stick beside it was taken (D, taken off the bug list) |
| Q after that | nothing in his hands | `nothing in the hands` |
| bar place 4 'stick' pressed | a stick in his hands | `took the stick`. **No old "F" words.** |

On seeds 2 and 3 no stick, log or kindling was on his bar (only matches and the axe), so the stick part was not done there.

## 6. cw39, seed 1, three runs, with the frame rate

- **Builds:** game 55bfdd8e6, gate unchanged.
- **Command:** `-cw31 -cw39` (cw39 runs inside Run31; `CwProbeFix1.cs:23`).
- **What the gate forces (its own header):**
  - the warmth at the sleeper's face is held at 80 C;
  - the thaw is set to 0.80 and 0.975;
  - the fire is put out and lit by its gate switch;
  - the take is the gate's switch (F held).
- **How the frame rate was taken:** frames per real second, counted by `Fps61` (weak point 8), one line a second.
  - It leaves out the first 10 **lines** and the last 3 **lines** of the counter, not seconds. The first 10 lines are the scene loading. The last 3 lines cover about 15 s: the gate's end and the quit. The numbers stay as they are.

| run | result | frame rate, the whole Play: mean / worst second | leaving out the first 10 lines and the last 3 lines: mean / worst second / median |
|---|---|---|---|
| 1 | **PASS** | 92.2 / 0.1 (the end) | 103.9 / 81.8 / 103.8 |
| 2 | **PASS** | 91.2 / 0.1 (the end) | 102.7 / 77.6 / 102.4 |
| 3 | **PASS** | 92.1 / 0.1 (the end) | 104.8 / 82.8 / 104.7 |

The cw30 runs were counted the same way. Leaving out the first 10 lines and the last 3 lines, the means were 55.4, 55.2 and 55.3. Their few seconds under 30 are the game's restarts after the deaths. The files are in `fps/`.

## 7. The three places by the wreck where he was held in the first way-home pass (game 55bfdd8e6)

**Builds and how it ran:**
- Game 55bfdd8e6; test `CwProbePoint7.cs` (way-home test with `CW60_PT7=1`), added in the commit after 4f2daedef.
- One new Unity start per seed (seeds 2 and 3), the editor in a window, real key and mouse events (GateInput).
- **FORCED:** the machines removed, and his warmth and health held at 100 every frame. Nothing else.
- For each place, he walked:
  1. the first pass's own way, point for point, read from its map file in 55b30b516;
  2. the same way 0.75 m to the right;
  3. the same way 0.75 m to the left;
  4. the grid's way through the place on this build's scan, where the grid has one.
- Every STUCK within 3 m of the place is kept, with each collider he touches and whether a renderer is on that collider.

**This build moved the hull places:**
- Seed 2: (25.1, -127.7) in the first pass, (39.4, -104.3) now.
- Seed 3: (39.3, -102.2) then, (37.0, -103.2) now.
- So these ways are no longer the ways a line from his hull place would take. They were walked as they were.

**Weak points:**
- On seed 3, the side tries begin at the old hull place, which is now inside the nose's parts. So part of their stucks are at the start of the way, not at the place.
- Each way was walked **once**.
- The ways moved 0.75 m to the side were **not checked to be clear of the hull**. In both holds he touches the hull itself.
- `COL_` shapes have no renderer **by design**: `CrashWatchRig.cs:371` switches off the picture of every COL_ shape, and each stands for a drawn `BERM_` bank (`CrashWatchRig.cs:316`). Whether the collider and the drawn bank agree at these spots was **not measured**.
- The "light raised" stills (FORCED: the ambient light flat and bright) are almost the same as the plain ones, because that light does not reach these shadows. So I also added a **brightened copy of the picture itself** (image only, gamma 0.4, nothing changed in the game), marked `_BRIGHTENED_copy`.
- My "drawn within 0.5 m" list is not useful: big things such as the ground chunk, "Far in" and "Ring skirts" have boxes that cover every place. Only "drawn on it" (a renderer on the collider itself, its children or its parent) is a reading.
- The first line of each run log still prints the old way-home header ("warmth and health are NOT held"). The line before it, and every line's prefix, say what was really done: held at 100, FORCED.

| place | the first pass's way | 0.75 m right | 0.75 m left | the grid's way | what I say |
|---|---|---|---|---|---|
| seed 2 hull middle (29.6, -124.9), N coming back | **went through**, 0 stucks, 0.2 m from the place | **held** at (28.2, -124.9), 1.4 m from the place, 8 stucks, touching `CrashDrifts_col/COL_BERM_Wedge_Mid_Front` (MeshCollider, **NO renderer**) and `CrashSite_v02/HULL_Mid` (drawn) | went through, 0 stucks | went through, 1 stuck 0.5 m from the place (touching HULL_Mid only), then on | **dead end at (28.2, -124.9): wedged between the bank (COL_BERM_Wedge_Mid_Front) and the steel (HULL_Mid); he came free by himself** (`pt7_s2.txt` line 53). On the old line itself he now passes. |
| seed 3 nose A (38.5, -106.6), NE going out | **went through**, 0 stucks, 0.3 m from the place | **held** at (39.6, -102.4), 4.4 m from the place, touching `HULL_Nose_Rack` and `HULL_Nose` (both drawn); on the way one stuck 2.6 m from the place, touching `HULL_Nose_BulkR` and `HULL_Nose` (both drawn) | went through; 1 stuck at (39.6, -102.4), the same spot as the right try | no grid way through the place on this build | **gone.** The stops at (39.6, -102.4) are at the test's own start (the old hull place, inside the nose's parts; weak point above), not at the place. He came free by himself (`pt7_s3.txt` line 56). |
| seed 3 nose B (34.6, -104.9), N coming back | **went through**, 0 stucks, 0.8 m from the place | **held** at (34.9, -104.4), 0.6 m from the place, 8 stucks, touching `HULL_Nose` (drawn) and `CrashDrifts_col/COL_BERM_Wedge_Nose_Open` (MeshCollider, **NO renderer**) | went through after a stuck 1.2 m from the place, touching the same two | no grid way through the place on this build | **dead end at (34.9, -104.4): wedged between the bank (COL_BERM_Wedge_Nose_Open) and the steel (HULL_Nose); he came free by himself** (`pt7_s3.txt` line 79). On the old line itself he now passes. |

**Stills** (his own camera, in `point7/seed<N>/`):
- `01_pt7_2_middle_held.png`, `01_pt7_3_A_held.png` and `03_pt7_3_B_held.png`, each with a `_lit_FORCED` still and a `_BRIGHTENED_copy`.
- In the brightened copies of seed 2 and seed 3 B, the hull's wall fills the right of the view beside him.
- The dark figure in front of his camera, leaning on the hull's wall, is **his own body**. The game's camera stands behind him.
- **The second, lit figure in `03_pt7_3_B_held.png`, left and further off: not known.**
  - The camera stands at (34.9, -104.4) and looks east along the way to (36.8, -104.2), so the figure is to the north-east.
  - The run logged no objects along that line of sight, and there was no new run for this page.
  - The game code has two things that look like this:
    - the dead crew placed at the wreck (`CrashWatchSearch.cs`, WORLD-CW-18: "dead crew, lockers and kit bags at the Level Designer's places");
    - the frozen dead soldiers (`FrozenDead.cs`, the mannequin "baked lying or sitting").
  - The machines were removed in this run (FORCED).
  - Which of these it is, or whether it is something else, was not measured.

The lines are in `runlines/pt7_s2.txt` and `runlines/pt7_s3.txt`. The errors are in `errors/pt7_s2.txt` and `errors/pt7_s3.txt`: only the licensing line, the test's compile warning, and Unity's `LogAssemblyErrors` timing line. No game error.

## Error, exception and assert lines, per run

Counted by `tools/errs61.py` in each full Unity log. It includes lines the game logs as errors (LogError, LogException, LogAssertion), each different line once, with its count. Private details are scrubbed. The lists are in `errors/<run>.txt`.

| run | lines | different | which |
|---|---|---|---|
| s1_full, s1_trunk | 28 each | 3 | 25 × Unity's own `[CoreBusinessMetrics] ... "database is locked"`; 2 × a compile warning in my test file `CwProbeFirst59.cs` (counted because the line holds the word "Errors"); 1 × `[Licensing::Module] Error: Access token is unavailable` |
| s1_wm1, s1_wm2, s2_full, s2_wm1, s2_wm2, s3_full, s3_wm1, s3_wm2 | 1 each | 1 | the licensing line only |
| cw39_r1, r2, r3 | 1 each | 1 | the licensing line only |
| cw30_r1 | 1 | 1 | the licensing line only |
| cw30_r2 | 2 | 2 | the licensing line; Unity's timing line `LogAssemblyErrors (3ms)` (not an error, counted by its name) |
| cw30_r3 | 2 | 2 | the licensing line; the gate's `CWPROBE EXCEPTION MissingReferenceException ... SwarmSleeper` (bug E) |
| pt7_s2 | 4 | 3 | 2 × the test's compile warning; the licensing line; `LogAssemblyErrors (3ms)` |
| pt7_s3 | 1 | 1 | the licensing line only |

**No game error, exception or assert line in any run.**

The full Unity logs are not on the branch: 0.4–3 MB each, with machine paths. The probe, CW, SLEEPER and WOODFIRE lines are in `runlines/`, scrubbed.

## Not tested

- The mouse's effect on the view during the black. Only his place was measured.
- A first start from an editor that already had the scene open before the very first Play. My first Plays all come right after the editor opens (weak point 1).
- The stick in his hands on seeds 2 and 3, and the trunk on seeds 2 and 3.
- cw30 and cw39 on seeds 2 and 3.
- W held during the black **after a death** and **after Alt+R**. Only the first start was tried with W held.
- Which piece was really gone after F in D.
- What the second figure in `03_pt7_3_B_held.png` is.

## Files

- `runlines/`: the probe and game lines per run.
- `errors/`: the error counts per run.
- `fps/`: the frame-rate counts.
- `window/<run>/`: the outside pictures kept and the classes of all of them.
- `seed<N>/<run>/`: the game stills, `stills.txt`, and the frame tables of the first start.
- `tools/`: the grabber, the picture reader, the frozen-picture check, the error counter, the picture picker and the batch.
- The test itself: `GrandEngine/Assets/_Survival/CrashWatch/Editor/CwProbeRetest61.cs` (`-cw61`).

## The beam line, mended (test build e66ac616f, game 55bfdd8e6, seed 1, run `s1_beam`)

The old line said "in his view" from the object's pivot only, and "drawn by a camera" counted any camera (the editor's Scene view too). The mended line (`Beam59` in `CwProbeFirst59.cs`) takes 21 points along the drawn object's longest side (its renderer's box). For each point it checks: in front of his camera, inside his view, and not hidden (a ray from his eye meets nothing first). **SEEN = at least one such point.** It also gives the length on his screen. Lines: `runlines/s1_beam_lines.txt`.

| from the rifle | the beam: points in view / not hidden, SEEN, length on screen | the name 'RIFLE': points not hidden, SEEN |
|---|---|---|
| 34.7 m (the wake spot) | 21 / 11, **SEEN**, 40 px | 0, not seen (hidden) |
| 32.2 m | 21 / 11, SEEN, 43 px | 0, not seen |
| 29.2 m | 21 / 12, SEEN, 52 px | 0, not seen |
| 26.3 m | 21 / 15, SEEN, 75 px | 0, not seen |
| 23.3 m | 21 / 21, SEEN, 120 px | 21, SEEN |
| 17.3 m | 21 / 21, SEEN, 163 px | 21, SEEN |
| 11.3 m | 20 / 20, SEEN, 234 px | 21, SEEN |
| 5.5 m | 13 / 13, SEEN, 264 px | 21, SEEN |
| 2.6 m | 9 / 9, SEEN, 286 px | 21, SEEN |

- The beam is SEEN from the wake spot, which agrees with the stills (point 4).
- Up to 26 m, a part of the beam is hidden, and all of the name is hidden. The test does not say what hides them; the ray only reports that something is in the way.
- The length for the name is the width of its box seen from the front (4-21 px), not how readable the word is. For readability, the stills stand: RIFLE is first readable at 5.5 m.
- The window was 1101x506, as in the other runs.
- No game error, exception or assert line is in the full log of this run.
