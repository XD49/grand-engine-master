# OFFICE-RETEST-5 part 2 on survival/sleeper-1 @ 3427b01ba

- Game: **3427b01ba** (named by Dopamine Factory). Part 1 (fbb1c412a) is `../README.md` and stays as it is.
- Test: office/retest-5, `CwProbeRetest64.cs`. Seed 1's results are from test **9b523ccdb** (run 3). Runs 1 and 2 were on bb163f92a and 23509228b; they are kept in `runlines/`.
- Unity 6000.6.10f1, a window (never batch mode), one Unity at a time. Every Play comes from the director's menu. The input is scripted events, **not a hand play**.
- Bugs only.

## How the test sends keys and the mouse

- The test adds its own keyboard and mouse to the Input System (`Office64Keyboard`, `Office64Mouse`). Every editor frame it queues a whole `KeyboardState` and `MouseState` on them: keys down, buttons, the mouse's move, the wheel.
- These events go through the game's own switch (`CrashWatchRestart.KeysFilter` on `InputSystem.onEvent`), the same as a real keyboard's. The test does not touch the game's flags or its input code.
- Proof that the input gets through comes from **what changes in the game**, not from reading the devices back. The read-back in the lines ("READ DOWN 0") shows 0 even when the keys act. It reads the editor's own state, not the game's, so it is no proof either way.
  - **Before the fall** (alive), every run: key 2 changes the selected slot (−1 → 1), and W with the mouse moves him 0.94–1.25 m and turns the view 27.7–30.6°.
  - **After he wakes**, the same storm as in the fall, for 1 s, less P and Escape: he moved 2.09 m, the view turned 64.2°, and the digit keys changed the selected slot (to 9).

## Seed 1 (game 3427b01ba, test 9b523ccdb)

### e: the first start

- The black lasted 19.6 real s and lifted **ready True**.
- With no input he was set down once by the game (1.3 m), walked 0.50 m, and the view turned 126.3°.
- At the lift he stood at (6.97, −130.06). Every later lift below is measured from this place.

### a: all input dead from the fall's first frame until he wakes

FORCED in every death: the hold let go, his warmth set to 0 and his health to 3. His warmth was then kept at 0 every frame until the fall began, so that he falls there. What kills him is not a finding.

| death | input from the fall's first frame to the wake | first frame → last frame before the black | live key |
|---|---|---|---|
| 1 | every key but Alt, R, F5, F9; mouse buttons 1–3; the wheel; the mouse moved; W/A/S/D one at a time | pack, selected, hands, place the same; the view within 0.1° (run 2: 0.3°) | – |
| 2 | **nothing** | the same | – |
| 3 | Alt+F5, 0.5 s in | the same (the view 0.2°) | **"ONE saved (debug, world): 644 KB, 13 pages"** |
| 4 | Alt+F9, 0.5 s in | he moved to the place saved in death 3, (6.78, −129.01), and the pitch went 22.0 → 12.0 | **"ONE loaded (debug save)"** |
| 5 | Alt+R, 0.5 s in | the same | **the black at 0.57 s, why 'Alt+R'** |

- KeysDead was True on the first Dying frame. The death line came 0.01–0.02 s after the fall began.
- In P and Escape the storm hit the game's own test pause (PlayLog, "P to go on") only after he woke. It never did while he fell. Run 1 stalled there; that was my test's fault.

### b: the black, with and without input

| when | input | walked / set down | the view turned | at the lift, from the first start's lift place |
|---|---|---|---|---|
| first start | none | 0.50 m / once, 1.3 m | 126.3° | – (this is the place) |
| death 1 | the storm (W/A/S/D one at a time, mouse moved) | 0.50 m / once, 1.3 m | 126.3° | **0.00 m** |
| death 2 | **none** | 0.50 m / once, 1.3 m | 126.4° | **0.00 m** |
| deaths 3, 4, 5 | the Alt key only | 0.50 m / once, 1.3 m | 126.3–126.4° | 0.00 m |
| Alt+R alive | W/A/S/D one at a time + mouse | 0.00 m / 0 | 0.0° | **0.00 m** |
| Alt+R alive | **none** | 0.00 m / 0 | 0.0° | **0.00 m** |

- With input and without, the numbers are the same, and every lift puts him on the first start's place to the hundredth. **W and the mouse did nothing in any black.**
- Part 1's extra 1.0° after a death (fbb1c412a) does not come back: 126.3° with the mouse moving, 126.4° without. So on fbb1c412a it was the mouse.
- After each restart, the proof's mouse turned the view 0.0° (W still walked him 1.0–1.2 m). The storm had opened the game's test panel ("the Watcher", a tests-only panel), which keeps the cursor free. That is not the player's game, and those turns are not counted.

### c: the beam and RIFLE (night, 20:06–20:42, nothing forced)

- As he wakes (not turned): **0 % of the beam is in the frame**. Turned to the rifle: 100 % of its 13.9 m, from 49 % to 77 % of the frame's height.
- The beam's alpha is 0.40 at its weakest and 0.90 at its brightest (width 1.28 → 0.90 m).
- RIFLE on screen: 6×3 px at 8.4 m, 7×5 at 5.5 m, 17×12 at 2.5 m, and 8×38 at 1.1 m (seen from the side). Stills `04`–`07`.
- The rifle's hull fire stands 5.1 m from the rifle.
- **F at the rifle (1.1 m): he took it.** The game said "took the rifle: 45 rounds in it, 1 magazine", and the pack gained a magazine.
- **No F prompt is drawn there** (judged by eye; my prompt reader is broken, see seed 2). Still `08_c_rifle_F_try1.png` shows RIFLE and the beam but no prompt, while the HUD draws "F take stick, burning" in still `09`.
- No lit second figure from RETEST-4 was seen in these stills.

### f: the hull camera

- One still, `09_f_hull_camera_facing_fire.png`: 0.5 m from his hull place, facing the hull fire 1.0 m away. The camera is 1.30 m from his head, near clip 0.03 m.

### d: no "F take kindling" while dragging

- The whole seed 1 world has **one** loose tree he can only drag: 'thin tree' (18 kg) at (15.3, −126.3). No light pieces lie within 8 m of it; the nearest kindling is 25 m away.
- F at the tree's end took it ("took the thin tree by one end…"), and Q let it go ("let the thin tree go").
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

## Files

- `seed2/`, `seed3/`: the same for seeds 2 and 3.
- `seed1/`: run 3's stills, `stills.txt` (what each still shows), and `frames_first_play.csv`.
- `runlines/s1_v2_run{1,2,3}.txt`: the probe's and the game's lines. User paths and names are scrubbed to `<user>`; there are no licence keys or tokens.
