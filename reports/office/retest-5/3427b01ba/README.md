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
- **No F prompt is drawn there.** Still `08_c_rifle_F_try1.png` shows RIFLE and the beam but no prompt, while the HUD draws "F take stick, burning" in still `09`.
- No lit second figure from RETEST-4 was seen in these stills.

### f: the hull camera

- One still, `09_f_hull_camera_facing_fire.png`: 0.5 m from his hull place, facing the hull fire 1.0 m away. The camera is 1.30 m from his head, near clip 0.03 m.

### d: no "F take kindling" while dragging

- The whole seed 1 world has **one** loose tree he can only drag: 'thin tree' (18 kg) at (15.3, −126.3). No light pieces lie within 8 m of it; the nearest kindling is 25 m away.
- F at the tree's end took it ("took the thin tree by one end…"), and Q let it go ("let the thin tree go").
- The straight walk with the tree gave up after about 3 m. So he was never beside the light pieces while dragging: **d is NOT TESTED on seed 1**. The test now walks the game's way (aa2321ade), and seeds 2 and 3 use that.

### Errors

- Seed 1 run 3: 0 game errors, exceptions or asserts. Other lines: the licensing line once, and UAC0005 twice each for my test files CwProbeRetest64.cs and CwProbeFirst59.cs. The Unity UI drawing stack lines (`UIR.RenderChainCommand…System.Exception&`) are the editor's own frames, not the game's.

## Files

- `seed1/`: run 3's stills, `stills.txt` (what each still shows), and `frames_first_play.csv`.
- `runlines/s1_v2_run{1,2,3}.txt`: the probe's and the game's lines. User paths and names are scrubbed to `<user>`; there are no licence keys or tokens.
