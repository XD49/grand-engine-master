# OFFICE-RETEST-5 on survival/sleeper-1 @ fbb1c412a

**Game build:** fbb1c412a, for every row on this page.
**Test builds** (office/retest-5; office test files only, no game code):
- 4358eae74: did not compile (GetInstanceID is obsolete in this Unity). Nothing was run on it.
- 51e899442: seeds 1–3 `full` and `wm`; hull seeds 1 and 3.
- ea969a49c: hull seed 2, second try. It hung; see weak point 1.
- dcab0f0d6: hull seeds 2, 7 and 13; cw30 ×3; cw39 ×3.

All runs are scripted input events in a windowed editor, never batch mode and not a hand play. Every Play goes through the director's menu `GE/CrashWatch/Play the Watcher walk (this Play only)`. The first Play of each run is in a fresh editor, without -cwNoBlackStart. Bugs only: nothing here is about cold, difficulty or what killed him.

## Weak points first

1. **My hull test hung the editor twice on seed 2 (a test fault, not the game).**
   - The grid search (Out60) from the leg to ring point 5 never finished:
     - Try 1 (51e899442): not responding for about 13 min, then `OutOfMemoryException` in `Heap60.Push`, via `Out60` and `Leg63` (CwProbeRetest63.cs:260).
     - Try 2 (ea969a49c): 7 min, editor at 6.6 GB. I stopped my own Unity.
   - On dcab0f0d6 the search stops at 12 M pushes and prints its counts.
     - Normal search: about 680 k pushes, 1.7 s.
     - Three start cells on seed 2 hit the limit at 17 s: (18.6, −182.6), (8.6, −179.3), (−6.1, −174.3). Each had about 6.1 M pops and a heap of 5.9 M.
     - That is more than a correct search can make: about 8 per cell, 5.1 M in all. A cell's distance keeps dropping, and I did not find why.
   - The ways it found anyway were walked, and he went THROUGH on all three legs.
   - So seed 2's ring legs 5, 6 and the one after 6 were walked on a way from a cut-off search. The legs themselves are not in doubt.
   - Runlines: `runlines/hull_s2_stopped.txt` and `runlines/hull_s2_try2_stopped.txt`.
2. **B after a death is not separated from the game's own movement.**
   - With W held and the mouse moving, he "walked" 3.28 / 3.34 / 3.71 m in the black after the death (seeds 1 / 2 / 3).
   - By the places in my own lines, at the lift he stood 2.8 / 2.8 / 3.2 m north of the first start's lift place (seeds 1 / 2 / 3). **So W walked him in the black after the death.**
   - There is no run with a death and no input on fbb1c412a; that run is on 3427b01ba.
   - At the first start, the same input gave 0.50 m, exactly the same as with no input. So at the first start the input did nothing.
3. **C: "is the F clear?" was not tested.**
   - The test did not press F at the rifle.
   - In the close stills (1.1–1.2 m, looking at the beam's foot) no F prompt is drawn on any seed. The game's line there reads 'nothing to strike in reach'.
   - Whether a prompt should show from that view, I can't say.
4. **On seed 1 the outside pictures stop at the death.** Only seed 1 `full` ran on the old watcher, which had gaps after the death, so Alt+R and the second Play have no outside pictures there. Seeds 2 and 3 have one picture every 0.31 s from the death to the end.
5. **D at night is seeds 2 and 3 only, as asked; seed 1 is also night.** All three seeds were already night at the wake spot (20:06–20:07), so no clock was forced.

## A: Play from the director's menu

| run | first Play: pictures with "No cameras rendering" | black, real s | window not responding | after Play stopped | second Play |
|---|---|---|---|---|---|
| s1 full | **1** (0.31 s), between the blue Play button and the black | 19.8 | 5.7 s in 1 stretch | the world's scene open again, THE SAME, not changed, 1 scene | works: black 19.2 s, he wakes at his place 1.3 m from the wake spot |
| s1 wm | 1 | 19.9 | 6.1 s | – | – |
| s2 full | 1 | 26.5 | 9.0 s (2 stretches, longest 8.6) | THE SAME, not changed, 1 scene | works: black 24.4 s; **0** no-camera pictures |
| s2 wm | **0** | 26.7 | 8.9 s | – | – |
| s3 full | 1 | 24.6 | 8.0 s | THE SAME, not changed, 1 scene | works: black 23.0 s; **1** no-camera picture just before the black |
| s3 wm | 1 | 24.9 | 8.4 s | – | – |

- **"No cameras rendering" is not gone, but it is now one picture, at most 0.31 s, in place of RETEST-4's 10–13 s.** It came on 5 of 6 first Plays and on 1 of the 2 watched second Plays. Example: `outside/s1_full_first_play_nocam.png`.
- From inside, the probe saw 1 camera from its first step on, and 0 frames with no camera, on every Play. The picture comes before the probe's first step.
- 3 black-start frames were drawn before the world's scene on every Play. Every lift had ready True and hands empty (has the rifle False, 0 gun renderers on him).
- The play-mode start scene is cleared after Stop ("none"), and the crash switch for Play is False.

## B: W held and the mouse moved in the black

| when | seed 1 | seed 2 | seed 3 |
|---|---|---|---|
| first start, **no input** (full) | 0.50 m; turned 126.3° (net −33.2) | 0.50 m; 209.5° | 0.50 m; 220.9° |
| first start, **W + mouse** (wm) | 0.50 m; turned 126.3° | 0.50 m; 209.5° | 0.50 m; 220.9° |
| after the death, W + mouse | 3.28 m; 127.3° | 3.34 m; 210.5° | 3.71 m; 221.9° |
| after Alt+R, W + mouse | 0.61 m; **0.0°** | 0.50 m; 0.0° | 0.62 m; 0.0° |

- Every first start: set down by the game once (1.3 m, from (8.00, −130.00) to the place he wakes). These are not counted as walked.
- At the first start, input and no input give the same numbers to the hundredth. So the 0.50 m and the turn are the game's own, not from W or the mouse: **0 m walked by W, 0° turned by the mouse.**
- After Alt+R the view did not turn at all. He began at the first start's lift place, was set down 0 times, and moved 0.61 / 0.50 / 0.62 m north (seeds 1 / 2 / 3). That points to W, not to settling. There is no Alt+R run without input on fbb1c412a.
- After the death, see weak point 2: by the places, W walked him 2.8 / 2.8 / 3.2 m north.
- After a death the view turned 1.0° more than at the first start, on all three seeds (127.3 / 126.3, 210.5 / 209.5, 221.9 / 220.9). This points to the mouse: on 3427b01ba it does not come back (126.3° with the mouse moving, 126.4° with no input; see `3427b01ba/`).
- The 1 s control after each lift (same input) shows input works again: 2.17 m after the death and 2.65 m after Alt+R on seed 1; 0 m after the first start, where there was no input.

## C: the beam and the word RIFLE (night on all seeds; the view 1101×506)

Beam brightness against the ground beside it:
- I took the most teal pixel within 4 px of the beam's screen line, row by row.
- I compared it with the mean of the rows 20–40 px each side.
- I measured stills at the pulse's weakest (0.44) and brightest (1.00).
- The script is `tools/beam63.py` on this branch (scrubbed), so the numbers can be redone.
- On seed 2 the beam measures weaker at its brightest (×3.7) than at its weakest (×4.2). So the fire's glow is in these numbers; they are not the beam alone.

| seed | from the wake spot (34.7 / 37.3 / 37.0 m) | on the way, weakest–brightest | the word RIFLE on screen |
|---|---|---|---|
| 1 | weakest ×4.4, brightest ×6.1 | ×2.8–×6.6 on the way, ×1.3 at 1.1 m; seen on every still | about 1×2 px to 14 m; 4×2 at 11 m; 6×3 at 8 m; 7×5 at 5.5 m; 17×12 at 2.6 m |
| 2 | weakest ×4.2, brightest ×3.7 | ×1.8–×4.2; at 37.0 m **script: not seen** (both stills); **eye: no beam seen** in either; in the brightest a teal point of a few px sits just over the fire (`09_C_37.0m_brightest`), which may be its top | 1×1 to 2×9 px out to 5.8 m; 63×72 px at 1.1 m |
| 3 | weakest ×2.4, brightest ×2.9 | ×2.0–×4.2; **script: not seen as teal** at 22.0, 18.9, 15.9, 12.9 and 10.0 m at the weakest, and at 15.9 m at both; **eye: seen in all ten** of those stills (`18`–`27_C_*`): a narrow teal cone over the hull, just above the fire. "Not seen" there is the script's limit, not the eye's | 1×2 to 4×6 px out to 4.0 m; 37×66 px at 1.2 m |

- **Readable by my eye** (stills `C_*`):
  - At 14, 11 and 8 m the word is a teal smear of 3–6 px and cannot be read.
  - At 5.5 m (seed 1) and 5.8 m (seed 2) "RIFLE" can be read, small.
  - At 1.1 m it is large and clear.
- The px sizes above come from the word's bounds. On seeds 2 and 3 the word is narrow on screen from his way in (2–4 px wide out to 4–6 m), as if seen from the side.
- **Seeds 2 and 3 draw the beam differently from seed 1.**
  - Seed 1: top alpha 0.73, width 1.28→0.90 m.
  - Seeds 2 and 3: top alpha 0.00, width 1.39→0.30 m on seed 2 and 1.36→0.29 m on seed 3 (it fades out to nothing at the top).
  - So on seeds 2 and 3 only the lower 28–30 px show from the wake spot, against 81 px on seed 1.
- Where the script says "not seen" on seed 3, the beam is seen by eye in every one of those stills, at 15.9 m too (`22_C_15.9m_weakest`, `23_C_15.9m_brightest`). The script misses it because only about 3 rows pass its teal test against the fire's glow beside it. That is the script's limit, not the eye's.
- On seed 2 at 37.0 m the script and the eye agree: no beam is seen.
- I looked at each still named "not seen" by eye (the Checker, main b4f769530).

## D: the beam from the wake spot at night (seeds 2, 3; seed 1 too)

- 5 stills over one pulse (phases 0, .2, .4, .6, .8), his normal camera, turned to the rifle: `0[1-5]_D_wake_phase*.png`.
- **On seeds 2 and 3 the hull fire stands 4.7–4.8 m from the rifle and 41–42 m from him.**
  - Within 60 px of the beam's foot the fire's glow is 238–243 (of 255).
  - The beam is 103–155, the ground beside it 35–51 (×2.0–×4.4).
  - So the glow beside the foot is brighter than the beam on every D still on seeds 2 and 3. The beam stays teal and above the ground.
  - In the seed 2 still at phase 0 the teal is a short mark at the fire's edge (`seed2/s2_full/01_D_wake_phase0.0.png`).
- Seed 1: the fire is 5.1 m from the rifle and 39.5 m from him. The glow near the foot is 161–170, the beam 106–149 (×4.4–×6.2).

## E: keys after he falls, before the restart (one death per seed)

- FORCED: warmth set to 0 and health to 3, so that he falls at a chosen place (the hold let go first).
- He fell at 1.0 / 2.4 / 1.7 real s; the world stood still (timeScale 0) about 1.9–2.1 s after the fall.

| key (s after the fall) | seed 1 | seed 2 | seed 3 |
|---|---|---|---|
| F at wood (0.0) | **works**: 'kindling into the inventory (1)' | **works**: took the burning kindling | **works**: took the burning stick |
| Q (0.4) | line 'nothing in the hands' | **works**: the kindling on the fire | **works**: the stick on the fire |
| 1 (0.7) | **works**: matches in the hand | **works** | **works** |
| 2 (1.1) | **works**: took the kindling into his hands | **works**: took the stick | **works**: took the kindling |
| 3 (1.4–1.5) | **works**: set the kindling down | **works**: set the stick down | **works**: set the kindling down |
| left mouse (1.7–1.9) | line 'nothing to strike in reach' (the world stopped in the same frame) | line 'nothing to strike in reach' | line 'nothing to strike in reach' |
| W 0.5 s (2.0–2.3) | nothing; the world stopped | nothing (he did not move); the world stopped during it | nothing; the world stopped during it |
| Space (2.7–3.0) | nothing | nothing | nothing |

- **Everything works while he is falling** (timeScale 1, about 2 s): taking wood, putting it on a fire, the number keys, setting things down.
- Once the world stands still, W and Space do nothing. The restart came by itself 3.0 real s after the line, every time.
- The game's log lines for each key are in `runlines/s*_full.txt`.

## F: cw30 ×3, seed 1, warmth and health held at 100 (FORCED), gate unchanged, a new Unity each

| run | checks 5–10 | result |
|---|---|---|
| 1 | 5 PASS, 6 PASS, 7 PASS, 8 PASS, 9 PASS, 10 PASS | HOME with the core; 0 FAILED; stuck 5 times; 1028 m |
| 2 | 5–10 PASS | HOME; 0 FAILED; stuck 2; 891 m |
| 3 | 5–10 PASS | HOME; 0 FAILED; stuck 2; 898 m |

- The gate's own FORCED lines are unchanged: the rifle in his hands at the start, and the clock set to 12:00.
- My hold is FORCED beside the gate (`CW63_HOLD=1`, every editor frame).
- Where he stopped (the Checker's reading of my lines). On the way home all three runs stop near (23, 37.6), on a rise, touching only the ground (Chunk 7,7) and the test's own body keep-out:
  - run 1 at (23.0, 37.3); run 1 also stopped at (24.6, 174.4) twice on the way out, and at (20.4, 43.3) and (18.8, 43.4) on the way home;
  - run 2 at (23.3, 37.9) and (22.7, 37.6);
  - run 3 at (23.3, 37.8) and (22.7, 37.6).
  - He went on from all of them and got home. When cw30 runs again its stops will be listed the same way.
- **No restart came during the walk, so the new check-6 FAIL line was never reached.** He did not die. The exception at CwProbeWalk.cs:353 did not come in any of the three.

## G: cw39 ×3, seed 1

- PASS, PASS, PASS (86 s each).
- My frame counter, lines of frames per real second:

| run | lines | median | under 30 | under 10 |
|---|---|---|---|---|
| cw39 1 | 36 | 79.2 | 10 | 9 |
| cw39 2 | 35 | 79.8 | 10 | 9 |
| cw39 3 | 36 | 78.5 | 10 | 9 |
| cw30 1 / 2 / 3 (for comparison) | 465 / 410 / 420 | 49.9 / 49.9 / 48.8 | 5 / 5 / 5 | 4 / 4 / 4 |

- What the fixed step does to my counter:
  - It counts real frames in real seconds, from outside the gate, so the method is not changed.
  - With `Time.captureFramerate = 30` each frame is 1/30 s of game time, however long it really takes. My lines are no longer the game's time rate: at 79 frames a real second the game's clock runs at about 2.6× real time.
  - The lines under 10 are the loading of the world. The counter cannot tell a load from a slow frame.

## H: changed hull cells, seeds 1, 2, 3, 7, 13

- FORCED in every row: machines removed, and warmth and health held.
- Each run is once round the hull (8 points 2.5 m outside its box), out and back in through the mouth.

| seed | his place: the game's hull part / what is under him | stops | came free | HELD | ends from his place |
|---|---|---|---|---|---|
| 1 | HULL_Nose / ground y 14.98, HULL_Nose 14.90 | 0 | – | – | 0.8 m |
| **2** | **HULL_Nose** / ground y −7.10, **HULL_Nose −7.21** (the nose floor is under him) | 0 | – | – | 0.8 m |
| 3 | HULL_Nose / HULL_Nose 11.05, ground 10.96 | 0 | – | – | 0.6 m |
| 7 | HULL_Nose / HULL_Nose −7.16, ground −7.17 | 0 (two STUCK lines, below) | – | – | 0.6 m |
| 13 | HULL_Nose / HULL_Nose −17.44 | 0 | – | – | 0.8 m |

- **Held or not held: both, at different times, the same in all five logs.** The start and the scan run without the hold. It goes on at "THE HOLD ON from here", before he is placed. Every walk is inside it. It goes off ("the hold OFF") after the last walk.
- Every leg went THROUGH: 12 legs per seed, 60 in all, plus the I walk on seed 7.
- **Seed 2: his place is in HULL_Nose, and the HULL_Nose floor is the first thing under him. It no longer falls back to HULL_Mid.**
- He is held on seed 7 (point I). The STUCK lines there name HULL_Nose as well as COL_BERM_Wedge_Nose_Open, and drawn pieces lie within 0.5 m (PLUG_snow fill, BERM_W_06), so I do not say he stops where the picture shows nothing.

## I: seed 7 at night, the way in from the pile near (43.4 to 46.1, −133.2)

- The clock was 20:32 (night, not forced). The game's way in has 62 points and comes within 0.2 m of (44.8, −133.2).
- Walking it with W, **he was held for 3 s at (45.8, −133.2)**, with W down and not 0.3 m moved.
  - He was touching `CrashDrifts_col/COL_BERM_Wedge_Nose_Open`: a MeshCollider, 9.5 × 3.4 × 9.3 m, with **no renderer**.
  - The ground ahead falls away (−0.10 / −0.17 / −0.49 m at 0.5 / 1 / 2 m).
- The walker then did what it always does after 3 s held: one Space tap and a turn of 60°. **He went through to his place** (still `hull/seed7/01_I_seed7_place.png`, at 21:08).
- **The same hold came again** at the same spot on the H run's way back in (STUCK 2, 0.8 m from the point), and was passed the same way.
- He did not back out by himself: the walker's turn came first, so this was not seen.

## Errors, exceptions and asserts per run (errs61.py)

| runs | game errors / exceptions / asserts | other lines |
|---|---|---|
| s1_full | 0 | the licensing line 1, LogAssemblyErrors 1, UAC0005 ×2 (my test file CwProbeFirst59.cs) |
| s1_wm, s2_full, s2_wm, s3_full, s3_wm | 0 | the licensing line 1 each |
| hull 1, 3, 7, 13 | 0 | the licensing line 1 each |
| hull 2 (dcab0f0d6) | 0 | the licensing line, LogAssemblyErrors, UAC0005 ×2, Curl 42 |
| cw30 ×3, cw39 ×3 | 0 | the licensing line |
| hull 2 tries 1 and 2 | 0 from the game | try 1: the OutOfMemoryException in my test (weak point 1) |

## What each gate forces

- **cw63 full**:
  - warmth and health held at 100 from the start to the death part;
  - then warmth 0 and health 3 to make him fall;
  - nothing else. The clock was not forced; all seeds were night already.
- **cw63 wm**: nothing.
- **hull (cw60home + CW63_HULL)**:
  - machines removed;
  - warmth and health held;
  - placed at his hull place (and on seed 7, 1.5 m beyond the pile, for I).
- **cw30**: the gate's own forcing (the rifle in his hands, the clock 12:00), plus my hold at 100 beside it.
- **cw39**: the gate's fixed step of 1/30 s.

## Not tested

- "F take kindling" while dragging (as asked).
- F at the rifle, and whether the F prompt shows there (weak point 3).
- A death with no input in the black, and Alt+R with no input (weak point 2; both on 3427b01ba).
- The outside pictures after the death on seed 1 (weak point 4).
- Whether he backs out of the seed 7 hold by himself (I).
- Why my grid search grows on seed 2 (weak point 1).
- The seed 3 nose spot (35.6, −105.1): three walks, on 3427b01ba.

## How often each was tried

| point | tries |
|---|---|
| A first Play by the menu, fresh editor | 6 (2 per seed) |
| A Play stopped, then second Play | 3 (1 per seed) |
| B first start | 6 (3 with input, 3 without); after a death 3; after Alt+R 3 |
| C | 3 seeds × (wake spot + every 3 m + close) = 81 stills |
| D | 3 seeds × 5 phases = 15 stills |
| E | 3 deaths × 8 keys |
| F cw30 | 3 |
| G cw39 | 3 |
| H | 5 seeds (seed 2 three times: 2 hung on my test, 1 done) |
| I | 1 run, 2 passes of the spot |

## Files

- `seed{1,2,3}/s*_full/`: the stills, with `stills.txt` (what each still shows, the pulse, the clock, the beam's numbers).
- `hull/seed*/`: the stills of stops and I.
- `outside/`: example outside pictures.
- `runlines/`: the probe's lines per run. User paths and names are scrubbed to `<user>`; there are no licence keys or tokens.
