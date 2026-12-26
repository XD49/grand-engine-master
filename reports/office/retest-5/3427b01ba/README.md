# OFFICE-RETEST-5 part 2 on survival/sleeper-1 @ 3427b01ba

- Game: **3427b01ba** (named by Dopamine Factory). Part 1 (fbb1c412a) is `../README.md` and stays as it is.
- Test: office/retest-5, `CwProbeRetest64.cs`. Seed 1's results are from test **9b523ccdb** (run 3). Runs 1 and 2 were on bb163f92a and 23509228b; they are kept in `runlines/`.
- Unity 6000.6.10f1, a window (never batch mode), one Unity at a time. Every Play comes from the director's menu. The input is scripted events, **not a hand play**.
- Bugs only.
- **3427b01ba against 3c907c0f7, the next build tested:**
  - No hull, bank, walking or leg code differs (MoveBody, WalkerInput and the hull files are the same).
  - The game code that differs: the camera (`FollowCameraClip.cs`); the axe and its hit on machines (`WoodAxe.cs`, `LoopSwing.cs`, `Dig2Rig.cs`, `CrashWatchPatrol.cs`); the gun (`LoopGun.cs`); and the restart (`CrashWatchRestart.cs`). The rest are test files.
  - Because the camera differs, **no picture findings from 3427b01ba count**: the hull camera and the beam's place in the frame.

## How the test sends keys and the mouse

- The test adds its own keyboard and mouse to the Input System (`Office64Keyboard`, `Office64Mouse`). Every editor frame it queues a whole `KeyboardState` and `MouseState` on them: keys down, buttons, the mouse's move, the wheel.
- These events go through the game's own switch (`CrashWatchRestart.KeysFilter` on `InputSystem.onEvent`), the same as a real keyboard's. The test does not touch the game's flags or its input code.
- Proof that the input gets through comes from **what changes in the game**, not from reading the devices back. The read-back in the lines ("READ DOWN 0") shows 0 even when the keys act. It reads the editor's own state, not the game's, so it is no proof either way.
  - **Before the fall** (alive), in every run, key 2 changes the selected slot (−1 → 1), and W with the mouse moves him and turns the view. Each run's own figures:
    - seed 1 run 1 (bb163f92a): 0.75 m and 33.6°
    - seed 1 run 2 (23509228b): 1.25 m and 30.6°
    - seed 1 run 3 (9b523ccdb): 0.94 m and 27.7°
    - seed 2 (aa2321ade): 1.11 m and 21.7°
    - seed 3 (aa2321ade): 1.07 m and 27.6°
  - **After he wakes** from death 1, the same storm as in the fall runs for 1 s, less P and Escape. He moved and the view turned:
    - seed 1 run 3: 2.34 m and 64.2° (run 2: 2.09 m and 64.2°)
    - seed 2: 1.68 m and 53.4°
    - seed 3: 1.53 m and 73.4°
    - The digit keys changed the selected slot (to 9).
    - The storm's clicks lock the cursor, which is why the mouse turns him here (see "the mouse after a death" below).
  - **The full storm ran in one death only** (death 1 on each seed). Deaths 2–5 had no input, or the Alt key only.

## Seed 1 (game 3427b01ba, test 9b523ccdb)

### e: the first start

- The black lasted 19.80 s by the game's own count (20.13 real s from the test's first step), run 3, and lifted **ready True**. Runs 1 and 2: 19.69 s and 19.24 s.
- With no input he was set down once by the game (1.3 m), walked 0.50 m, and the view turned 126.3°.
- At the lift he stood at (6.97, −130.06). Every later lift below is measured from this place.

### a: all input dead from the fall's first frame until he wakes

FORCED in every death: the hold let go, his warmth set to 0 and his health to 3. His warmth was then kept at 0 every frame **until the fall began**, so that he falls there. What kills him is not a finding. Every row on seed 1 is test 9b523ccdb (run 3); seeds 2 and 3 are test aa2321ade.

| death | input from the fall's first frame to the wake | first frame → last frame before the black | live key |
|---|---|---|---|
| 1 | every key but Alt, R, F5, F9; mouse buttons 1–3; the wheel; the mouse moved; W/A/S/D one at a time | pack, selected, hands, place the same; the view within 0.1° (run 2: 0.3°) | – |
| 2 | **nothing** | the same | – |
| 3 | Alt+F5, 0.5 s in | the same (the view 0.2°) | **"ONE saved (debug, world): 643 KB, 13 pages"** (run 3; run 2: 644 KB) |
| 4 | Alt+F9, 0.5 s in | he moved to the place saved in death 3, (6.78, −129.01), and the pitch went 22.0 → 12.0 | **"ONE loaded (debug save)"** |
| 5 | Alt+R, 0.5 s in | the same | **the black at 0.57 s, why 'Alt+R'** |

- KeysDead was True on the first Dying frame. The death line came 0.01–0.02 s after the fall began.
- P and Escape: while he fell, these keys did nothing, like every other key. After he woke, P (in run 1's storm) opened the game's own test pause (PlayLog, "P to go on"), and run 1 stood still there. That was my test's fault: from run 2 on, the storm after he wakes leaves P and Escape out.
- **Loading the fall save while he lives was not tested on 3427b01ba.** It is tested on 3c907c0f7: see `../3c907c0f7/short/` (he stays alive, and the keys work).

### b: the black, with and without input

| when | input | walked / set down | the view turned | at the lift, from the first start's lift place |
|---|---|---|---|---|
| first start | none | 0.50 m / once, 1.3 m | 126.3° | – (this is the place) |
| death 1 | the storm (W/A/S/D one at a time, mouse moved) | 0.50 m / once, 1.3 m | 126.3° | **0.00 m** |
| death 2 | **none** | 0.50 m / once, 1.3 m | 126.4° | **0.00 m** |
| deaths 3, 4, 5 | the Alt key only: **no W, no mouse** | 0.50 m / once, 1.3 m | 126.3–126.4° | 0.00 m, at (6.97, −130.06) |
| Alt+R alive | W/A/S/D one at a time + mouse | 0.00 m / 0 | 0.0° | **0.00 m** |
| Alt+R alive | **none** | 0.00 m / 0 | 0.0° | **0.00 m** |

- With input and without, the numbers are the same, and every lift puts him on the first start's place to the hundredth.
- **In the deaths' black, W and the mouse did nothing.**
- **In Alt+R's black, W did nothing.** The mouse there proves nothing: Alt+R's black frees the cursor in its first frames, and a free cursor stops the mouse anyway (shown on 3c907c0f7, `../3c907c0f7/mouse/`).
- Deaths 3 and 5 (no W, no mouse) give the same distance in the black (0.50 m, set down once 1.3 m) and the same place at the lift (0.00 m) as death 2, which had no input at all.
- Part 1's extra 1.0° after a death (fbb1c412a) does not come back: 126.3° with the mouse moving, 126.4° without. So on fbb1c412a it was the mouse.
- **The mouse after a death (a bug).** Before death 1 the proof's mouse turned the view 27.7° / 21.7° / 27.6° (seeds 1 / 2 / 3). After deaths 1 and 2 it turned it **0.0°, 6 of 6**, while W still walked him 1.0–1.2 m.
  - The cause, from the code: the cursor is free after every black until a left click. `WalkerInput.cs:26-27` locks it only on a click and turns the view only while it is locked. The walker input is switched off in the black (`CrashWatchRestart.cs:145, 149` on 3427b01ba; 149, 153 on 3c907c0f7), and switching it off frees the cursor (`WalkerInput.cs:36`).
  - I first put the 0.0° down to the game's test panel, which the storm had opened. That may add to it, but the free cursor alone gives 0.0°.
  - On 3c907c0f7, with no panel and no storm, it is 9 of 9 on seeds 1–3: `../3c907c0f7/mouse/`.

### c: the beam and RIFLE (night, 20:06–20:42)

FORCED: his warmth and health were held at 100 from before c (from the start, after the first lift). Nothing else was forced in c.


- As he wakes (not turned): **0 % of the beam is in the frame**. Turned to the rifle: 100 % of its 13.9 m, from 49 % to 77 % of the frame's height.
- The beam's alpha is 0.40 at its weakest and 0.90 at its brightest (width 1.28 → 0.90 m).
- RIFLE on screen (run 3): 6×3 px at 8.4 m, 7×5 at 5.5 m, 17×12 at 2.5 m, and 8×36 at 1.1 m (seen from the side; run 2: 8×38). Stills `04`–`07`.
- The rifle's hull fire stands 5.1 m from the rifle.
- **F at the rifle (1.1 m): he took it.** The game said "took the rifle: 45 rounds in it, 1 magazine", and the pack gained a magazine.
- **No F prompt is drawn there** (judged by eye; my prompt reader is broken, see seed 2). Still `08_c_rifle_F_try1.png` shows RIFLE and the beam but no prompt, while the HUD draws "F take stick, burning" in still `09`.
- No lit second figure from RETEST-4 was seen in these stills.

### f: the hull camera

- One still, `09_f_hull_camera_facing_fire.png`: 0.5 m from his hull place, facing the hull fire 1.0 m away. The camera is 1.30 m from his head, near clip 0.03 m.

### d: no "F take kindling" while dragging

- The whole seed 1 world has **one** loose tree he can only drag: 'thin tree' (18 kg) at (15.3, −126.3). No light pieces lie within 8 m of it; the nearest kindling is 25 m away.
- At the tree's end, 0.7 m from it: aimed 'thin tree'; the prompt reader said "(no prompt)". Then F took it ("took the thin tree by one end…"), and Q let it go ("let the thin tree go").
  - The reader is broken (see seed 2), so "no prompt" here proves nothing.
  - On 3c907c0f7 the still settles it: at 0.69 m the prompt "[F] take thin tree, dry" is drawn and F takes it. At 1.09 m the prompt is drawn and **F refuses** ("out of reach (1.1 m)"). See `../3c907c0f7/short/`.
- The straight walk with the tree gave up after about 3 m. So he was never beside the light pieces while dragging: **d is NOT TESTED on seed 1**. The test now walks the game's way (aa2321ade), and seeds 2 and 3 use that.

### Errors

- Seed 1 run 3: 0 game errors, exceptions or asserts. Other lines: the licensing line once, and UAC0005 twice each for my test files CwProbeRetest64.cs and CwProbeFirst59.cs. The Unity UI drawing stack lines (`UIR.RenderChainCommand…System.Exception&`) are the editor's own frames, not the game's.

## Seed 2 (game 3427b01ba, test aa2321ade)

- **e**: the black lasted 26.7 real s and lifted **ready True**. He was set down once (1.3 m), walked 0.50 m, and the view turned 209.5°. The first start's lift place is (7.00, −129.90).
- **a**: the same table as seed 1, all five deaths. From the fall's first frame to the last frame before the black: pack, selected, hands and place the same, the view within 0.1°.
  - Alt+F9 moved him to the death 3 save place, and the pitch went 21.9 → 12.0, as the load does.
  - Alt+F5 saved. Alt+R gave the black at 0.58 s.
- **b**: every lift (deaths 1–5; Alt+R with W+mouse and with none) was **0.00 m** from the first start's lift place.
  - In a death's black: 0.50 m and 209.5° with the storm, and the same with no input (209.5–209.6°).
  - In Alt+R's black: 0.00 m and 0.0° both ways.
- **c**: as he wakes, 0 % of the beam is in the frame. Turned to the rifle: **100 % of it, from 50 % to 73 % of the frame's height** (still `03`).
  - It is the whole beam, not a stub at the top edge. Top alpha 0.85, width 1.39 → 0.97 m; on fbb1c412a it was top alpha 0.00, width 1.39 → 0.30.
  - The alpha is 0.40 at the weakest and 0.90 at the brightest.
  - RIFLE: 2×5 px at 8.8 m, 2×9 at 5.8 m, 3×23 at 2.8 m (narrow: seen from the side), 61×73 at 1.1 m.
  - **F at the rifle took it** (try 1, 1.1 m). **No F prompt is drawn** (still `08`).
- **f**: still `09`, 0.6 m from his hull place, facing the fire 1.5 m away. The camera is 0.85 m from his head.
- **d: PASS by the stills.**
  - He took the only loose tree, 'thin tree' (18 kg) at (15.8, −127.6), and walked it 24.6 m on the game's way, in 135 s, to beside two sticks (1.4 m and 1.7 m).
  - Dragging, aimed at 'stick': the label reads **"stick, dry" with no F** (still `10`; `11` and `12` the same).
  - After Q ("let the thin tree go"), aimed at the same stick: **"F take stick, dry"** (still `13`).
  - My prompt reader (by reflection) gave "(no prompt)" every time, even where the still shows "F take stick, dry". So it is broken, and **every prompt finding on this page is from the stills, by eye.**
- Errors: 0 game errors, exceptions or asserts. Other lines: the licensing line once, and UAC0005 ×2 for each of my test files.

## Seed 3 (game 3427b01ba, test aa2321ade)

- **e**: the black lasted 24.5 real s and lifted **ready True**. He was set down once (1.3 m), walked 0.50 m, and the view turned 220.9°. The first start's lift place is (6.37, −130.68).
- **a**: the same as seeds 1 and 2, all five deaths. From the fall's first frame to the last frame before the black: pack, selected, hands and place the same, the view within 0.3°.
  - Alt+F9 moved him to the death 3 save place, and the pitch went 22.0 → 12.0.
  - Alt+F5 saved. Alt+R gave the black at 0.56 s.
- **b**: every lift (deaths 1–5; Alt+R with W+mouse and with none) was **0.00 m** from the first start's lift place.
  - In a death's black: 0.50 m and 221.0° with the storm, and 220.9–221.1° without.
  - In Alt+R's black: 0.00 m and 0.0° both ways.
- **c** (20:07, night): as he wakes, not turned, **47 % of the beam is in the frame, from 76 % to 99 % of its height**, at the top right edge (still `01`). Turned to the rifle: 100 %, from 50 % to 75 % (still `03`).
  - Top alpha 0.85, width 1.36 → 0.95 m.
  - RIFLE: 2×5 px at 7.0 m, 4×6 at 4.0 m, 36×62 at 1.2 m. At 1.2 m the word stands against the hull fire's glow, 4.8 m from the rifle (still `07`).
  - **F at the rifle took it** (1.2 m). **No F prompt is drawn** (still `07`).
- **f**: still `08`, 0.5 m from his hull place, facing the fire 1.5 m away. The camera is 1.36 m from his head.
- **d: NOT TESTED on seed 3.** The seed 3 world has no loose tree he can only drag.
- Errors: 0 game errors, exceptions or asserts. Other lines: the licensing line once.

## The beam as he wakes: by eye and by script, seeds 1–3 (still `01_c_wake_as_he_wakes.png` of each seed)

The camera changed after this build (see the top), so this is a record only, not a finding.

| seed | the script: share of the beam in the frame | by eye in the still | agree? |
|---|---|---|---|
| 1 | 0 % | no beam seen: the fire, his back and the hull's slope | yes |
| 2 | 0 % | no beam seen: the fire and his back, with a burning wreck at the top right | yes |
| 3 | 47 %, from 76 % to 99 % of the frame's height | a teal beam at the top right edge, rising out of the frame | yes |

## The hull runs: seeds 1, 2, 3, 7, 13 (game 3427b01ba, test aa2321ade)

FORCED in every hull run: the machines are removed, and warmth and health are held at 100 every frame. The logs show where the hold is on and off: "THE HOLD ON from here" comes before the first "placed at", and "the hold OFF" comes after the last walk. That holds for all five logs (`runlines/hull_s*.txt`). He walks the game's own way with W and the mouse only, and is never moved during a walk.

| seed | his hull place is in | legs | THROUGH | stops | came free | HELD | ends from his place |
|---|---|---|---|---|---|---|---|
| 1 | HULL_Nose | 12 | 12 | 0 | 0 | 0 | 0.8 m |
| 2 | HULL_Nose | 12 | 12 | 0 | 0 | 0 | 0.9 m |
| 3 | HULL_Nose | 12 (+3 g homes) | 15 | 0 | 0 | 0 | 0.6 m |
| 7 | HULL_Nose | 13 | 13 | 0 (the walker's own STUCK lines: 2, see below) | 0 | 0 | 0.8 m |
| 13 | HULL_Nose | 12 | 12 | 0 | 0 | 0 | 0.8 m |

- Seed 7: the walker's own STUCK line (W held, under 0.3 m in 3 s) came twice at (45.8, −133.2). Both times he was touching HULL_Nose, COL_BERM_Wedge_Nose_Open (no renderer), the ground and the hold's body keep-out. The keep-out follows him and is in every touch list, so it is not a cause.
  - Line 50 of `runlines/hull_s7.txt` is on the **first walk in** (I, from the wood pile, before the straight tries). It went THROUGH to his place.
  - Line 114 is on the **last leg**, in through the mouth. It went THROUGH, 21.0 m in 25 s.
  - **He got in both times.** The test's own stop count (0) does not count these short holds; the log does not say how he got past.
  - **By Dopamine Factory's ruling this spot is not a bug: he stops at things that are drawn.**
- Seed 2: on ring points 4–6 the test's grid search ran over the test's own limit 3 times (12 M pushes, about 17 s each). The legs still went THROUGH. That is the test's search, not the game.
- Errors: 0 game errors, exceptions or asserts on any seed. The licensing line appears once per run.

### g: the seed 3 NE nose at (35.6, −105.1), the Lead's 4 steps, 3 tries

He is placed (FORCED) at (35.9, −105.1) before each try. Then:

| step | try 1 | try 2 | try 3 |
|---|---|---|---|
| 1. W toward (40.8, −108.0) | stopped at (38.7, −106.4), touching HULL_Nose (drawn) | the same | the same |
| 2. S 2 s | 3.32 m, to (35.7, −105.0) | the same | the same |
| 3. W toward (31.5, −102.7), up to 10 s | 0.08 m, at (35.6, −105.1) | the same | the same |
| 4. W toward his hull place, 5 s | 3.87 m, to (38.6, −102.5) | the same | the same |
| came free (3 m or more) | **yes** | **yes** | **yes** |
| got home | **yes**, 0.5 m from his place | **yes** | **yes** |

- In step 3 he touches HULL_Nose and COL_BERM_Wedge_Nose_Open (no renderer). The slope is −12.3°, the ground is FrozenSoil, and the game does not refuse the step (refused False).
- Still `hull/seed3/02_g1_3_held.png` shows him facing the hull's drawn inner wall, with RIFLE and the beam at the left.
- The three end stills (`03`, `06`, `09`) show no man in the picture. So "came free" and "got home" rest on the logged places, not on the stills.
- **Not HELD**: came free 3 of 3, got home 3 of 3. Step 4 freed him each time, so the other ways out were not needed.

### Seed 7 at night: W held straight through (45.7, −133.0), 3 tries

Each try starts (FORCED place) 4 m before the spot, on the line from the pile to his place. W is held for up to 12.3 s.

| | try 1 | try 2 | try 3 |
|---|---|---|---|
| passes | **no** | **no** | **no** |
| stops (still 0.25 s or more) | 1 | 1 | 1 |
| where he stops | (44.0, −134.5), touching PLUG_snow (no renderer); BERM_Wedge_Nose_Open drawn within 0.5 m | (45.2, −135.7), touching HULL_Nose (drawn) | (46.8, −136.1), touching HULL_Nose (drawn) |
| S held 2 s at the stop, before any Space or turn | 4.21 m, to (46.0, −138.2) | 3.89 m, to (47.3, −138.9) | 3.84 m, to (49.4, −138.9) |
| the test's back-out after that (S 2 s, then W 8 m back the way he came, no jump) | 6.86 m | 5.72 m | 3.70 m |
| came free | **yes** | **yes** | **yes** |

- Stills `hull/seed7/02–04`: in try 2 he stands against a drawn snow mound at the hull nose, with RIFLE and the beam in view.
- Not HELD: S frees him at once each time.

## f: the axe gate (LoopTools.AxeWorldGate, game 3427b01ba, play copy at aa2321ade, windowed)

**LOOPC GATE PASSED**, with 0 errors logged (74 s, exit 0). Lines: `runlines/axe_s1.txt`.

- **In reach, he swings and the wood takes the hit:**
  - Sideways into a standing tree (20 cm at the butt): 6 blows, and the tree fell at its own count, 6 of 6. At every hit the axe's head was on the aimed wood (0 cm off), both hands were on the handle, and every blow used the sideways clip.
  - Overhead into lying wood: 4 cutting blows counted and 1 round cut off, with the axe head 0 cm from the wood at every hit.
- **Out of reach, no swing, no words, no sound:**
  - 1.58 m from the tree's middle (reach 1.50), the cut held for 3 s: no prompt, 0 swings started, nothing on the screen, 0 refusal sounds, 0 blows on the tree.
  - 1.53 m from the log's bark (reach 1.30): the same, 0 cutting.
- **Too near, his feet slide back:**
  - He stood 0.96 m from the drawn bark; the clip's stand is 1.00 m.
  - After the cut he stood 1.00 m from it: **he went back 0.04 m** (the limit is 0.70 m).
  - The gate only had him 4 cm too near, so this shows a small slide, not a large one.
  - His body's place moved in a 3 × 1 cm box during the cut.

## Files

- `seed2/`, `seed3/`: the same for seeds 2 and 3.
- `hull/seed3/`, `hull/seed7/`: the stills for g and for the seed 7 straight walk. `hull/seed1`, `seed2` and `seed13` have only `stills.txt`, because those runs took no stills. `runlines/hull_s{1,2,3,7,13}.txt`: the hull runs' lines, scrubbed.
- `seed1/`: run 3's stills, `stills.txt` (what each still shows), and `frames_first_play.csv`.
- `runlines/s1_v2_run{1,2,3}.txt`: the probe's and the game's lines. User paths and names are scrubbed to `<user>`; there are no licence keys or tokens.
