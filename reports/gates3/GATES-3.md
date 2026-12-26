# GATES-3 (Coder 4, 12-26)

# Fourth pass: the tester takes the tree's end
Code 4ad6f1238. Test code only (`LoopScene/Editor/LoopGate.cs`). The game's 0.95 m reach is not touched. The older passes follow below.

## Weak points first
- **The Loop gate is still red in all four new runs.** The axe swing and the night frames are red every time.
- **The upwind side (-110) is not settled.** With Coder 2's mend (f779b292b) it lit in 2 of 3 runs. In the red one the hottest part stayed at 0.95 for 120 s, as before the mend. Without the mend: red, one run.
- The second mend (a short F press) has one run only, t4.
- 5 to 7 Unity processes were open, so the frame times say nothing about the game.

## What was wrong
- The tester stopped 0.93 to 0.94 m from the end, right at the game's limit of 0.95 m.
- It gave up after one refusal.
- It held F for three frames. On slow frames that is a long press, and the game then tries to lift the whole tree: "too long for one hand".

## What it does now
- It walks to 0.7 m from the end. If F is refused, it tries once more at 0.55 m.
- It presses F for one frame.

## Result
- Every end was taken in the end in all four runs, from 0.43 to 0.68 m. Sometimes it took a second side. None was refused as out of reach.
- F was refused 8 times. Four were the long press (runs t2 and t3). Four were a cobble picked up in place of the tree, once in every run.
- With the short press (t4) no long-press refusal came. The cobble still did, and there the second try took the tree.

## Which earlier reds this explains
- **Yes:** Coder 2's PIT-DROP-1 runs 4 and 6, "not taken" at 110 (0.93 and 0.94 m).
- **Partly:** my CATCH [0] red on 7abc8ed3c. Its seventh try aimed at a stick.
- **No:** the 3 m and 16 m reds. There the tester pressed F to let go; that was mended before (8f6e23c48).
- **No:** the -110 reds at "20.8 m, standing still". Still open.
- **No:** the -110 reds at heat 0.95. That is the fire, with Coder 2.

## A small fault in the game, not mended
When a cobble lies by the tree's end, the prompt on the screen can name the tree while F picks up the cobble. `WorldHud.cs` shows an item only when no wood is aimed at. `LoopInventory.TapF` takes whichever is nearer the aim. From reading the code and the four cobbles above; the prompt itself was not looked at.

Output: `tree_end_takes.txt`.

---

# Third pass: the drift window's burst, and day against night
Code 441c5a5d6. The timed runs are on 56161b61a and 7dced2dfa, before the dropped-step mend (section 5); they were not run again. For the Lead's four points. The older page follows below; where the two differ, this part is right.

## Weak points first
- **The Loop gate is still red** on the axe, the upwind catch and the night frames.
- The drift line by the clock, limit 2 ms: **two red, two green.** Red: 18.93 ms with 349 frames at 2 ms or more (b189004af, the first mend alone), and 2.61 ms. Green: 1.92 and 1.89 ms. The 18.93 run got 6,369 frames where the others got 11,000 to 24,000, and by the CPU's own time it read 1.98 ms, so a loaded PC is likely. That is not proved. 5 or more Unity processes were open in the later three. The code before the mend was green in its four runs too (1.87 to 1.99), because the gate did not count the window move.
- The worst drift frame is now 2.8 to 3.6 ms, not under 2. It is one piece of the drift step itself, with no marks in it. Not traced.
- **The world shift has no timed run.** The One gate never shifts the world. A test shows its marks go out at most 512 a call; the time in a game is not measured.
- The window moves the probe caught are the gate's own: he is put 53 to 65 m further on. No long walk was timed.
- No new stills. After a jump, snow more than 12 m from him is brought up to date with the next step, not at once. In normal play that snow is at most about 1 cm behind. Land just loaded can be further behind; I did not look at that.
- **The world shift is not tested together with GroundChunks' redraw.** The test only checks that the marks go out over the right land.
- Three timing tests come and go on this PC: red in two full runs, green in three, the last one included (626 tests, 617 passed, 9 skipped, 0 failed). They are `APassIsSpreadOverFramesInsideTheBudget`, `CostOfABurningStand` and `AFedFireLastsMinutesAndOneCampIsCheap`.
- A step dropped while it puts its snow back is still uneven in the wind's part: the rows done keep their change, the others do not get theirs. So up to one step's worth of drifting snow can go missing or appear. Older than this job, and from reading only: the new test has no wind. Its snowfall is right now: section 5.

## 1. The burst: proved, then spread
**Cause, from runs:** when the drift window moves, the frame brings the whole new window up to date and marks it. For all 14,400 cells that is 14 to 20 ms, about 70 % of it marks.

Worst drift frame in a run, the window move included (CPU time):

| Run | Before (580e4eb6b) | After (56161b61a) |
|---|---|---|
| 1 | 18.8 ms | 3.6 ms |
| 2 | 5.3 ms | 2.8 ms |
| 3 | 16.3 ms | 3.0 ms |
| Worst window move alone | 17.1, 3.6, 14.4 ms | 0.92 to 1.03 ms with 625 cells to catch up |

- The 0.92 to 1.03 ms is from the run on b189004af. In the three "after" runs above no cell needed catching up, so their moves (0.25 ms at most) were empty and prove little.
- **Mend 1:** only the snow within 12 m of him is brought up to date at once. The rest comes row by row with the next drift step, and its marks go out spread with that step's.
- **Mend 2, a fault I found on the way:** the snowfall clock is stored rounded. Cells that were up to date looked a hair behind, so the whole window was often marked for nothing. That is why "before" jumps between 5 and 19 ms.
- Marks left by a dropped step or a world shift now go out 512 a frame, not all at once.
- The snow is the same: 0.0000 mm difference at most in the new test, and no changed point is left unmarked.
- The drift's frame time in the gate now counts the window move.

## 2. Night frames: the night is not the slow part
Three more Loop runs. Each reads 45 s by day, then 45 s by night, at the same place by the fire.

| Run | Day: over 50 ms | Night: over 50 ms | Middle frame, day / night | Worst, day / night |
|---|---|---|---|---|
| 1 | 43 of 2033 | 22 of 2565 | 18.5 / 16.3 ms | 361 / 110 ms |
| 2 | 65 of 1797 | 50 of 2208 | 21.1 / 18.1 ms | 178 / 516 ms |
| 3 | 95 of 1548 | 25 of 1974 | 24.5 / 20.4 ms | 165 / 125 ms |

- Every run was slow by day too, so none of them shows a slow night. The night's middle frame was faster each time, and fewer of its frames were slow. Its worst frame was not always better: run 2 had 516 ms by night, 178 by day.
- The line stays red on this PC while others run Unity. It needs a quiet PC to say anything about the game.

## 3. Axe swing: Coder 5
The gate's fault, says Coder 5: he stopped outside the axe's reach. Mended on survival/axe-mix-1-r3 (0f1b95144). It joins this branch with no clash. Here the line stays red until then.

## 4. Upwind catch: Coder 2
Coder 2 has it. Their likely cause, from one measured run and reading, not proved: the tree's lowered end is put back level, 0.70 m above the nearest flame. That is in the game, not the gate. Red in all three new runs, the same way.

## 5. A dropped step snowed twice (the Checker's find, mended)
- A step dropped while it puts its snow back had its snowfall counted, and its time was given to the next step as well. So the same snow fell twice.
- A window move, a new wall, a wall taken away and a world shift all did it. The first mend above made it worse for the last three: the rows not yet put back got it twice too.
- Now its time is not given back. The rows left get their snowfall once, when they are caught up.
- The new test drops a step in each of the four ways. With the old line put back all four fail, on nearly every point. Mended, no point is off.
- One small difference is left: the 16 points a taken-away wall stood on get that one step's snow, which they would not have got had the step finished.

Output: `burst_runs.txt`, `loop_three_runs_and_tests.txt`, `dropped_step_tests.txt`.

---

# The first two passes
Branch `coder4/gates-3`, from `coder4/gates-2`. Off survival/sleeper-1, not merged anywhere.
**Second pass, after the Checker's notes on abaaae7d9** (`reports/qa/gates-3/CHECK.md` on main). Changed: the world shift, the stuck walk, the corrected lines below.

Game code: `Snow/SnowField.cs`, one line in `Snow/SnowRig.cs`. The rest is gate and test code.
"Today's main": origin/main holds no game code, so I merged survival/sleeper-1 (55bfdd8e6) in.

## Cons and gaps first
- **The One gate's drift line is still RED by the clock on this PC.** Limit 2 ms. New code: 2.04, 2.66, 3.97 and 2.05 ms in four runs, with 4 to 7 Unity processes running. Old code: 5.25 and 4.51 ms. It has not been run on a quiet PC.
- By the CPU's own time it is under the limit: 1.93, 1.95 and 1.93 ms, against 3.78 and 3.67. That is close to 2 ms, so there is little room.
- 48 to 52 frames at 2 ms or more are left. None is a step's end. In the last run 10 of the 48 sent marks, and 39 would be slow without them. What makes those 39 slow is not traced.
- One burst of marks in that run took 14.2 ms, outside the time the gate counts. The Checker's reading of the code: likely the drift window moving with him, which catches up the whole new window and sends its marks at once. Older than this job, not run.
- **The Loop gate still FAILS**, on three things I was not asked to change:
  - The upwind bearing (-110) does not light (heat 0.95), so the catch is 2 of 3.
  - The axe swing logs 0 contacts. GATES-2 had 1 of 3 good. No cause known.
  - Night frames over 50 ms: 32 of 1848 in the first run, **457 of 571 in the second** (worst 345 ms). Other Unity processes were running both times. The second run was about 3.3 times slower by day too (147 frames in the axe swing, against 513), so its 457 says little about the night.
- The repaired Loop gate had two full runs, both on seed 1. The rim read 76 % in both, which the old limit would also have passed.
- I did not feed the new stick check a sunk stick to see it go red. In the second run one end of the thrown stick lay 3.1 cm above the snow with the other on it, and it passed, as meant.
- One test of 620 fails (9 are skipped): `CostOfABurningStand` (fire, 0.232 ms in the first pass against a limit of 0.2). The Lead has already moved its limit to 0.45 ms; this branch still has the old 0.2.
- The step-end pictures are from the One scene, not from the crash world.
- The world shift is tested on a small land in a test, not in a played run. The test does not cover the redraw of the ground pieces after a real shift.
- The first Loop run hung on Unity's "Corrupted Library" box, before any of our code ran. I chose "Don't rebuild" and it ran clean.

## 1. The Loop gate
| Repair | Before (GATES-2) | Now |
|---|---|---|
| Q lets go | catch 0 of 3 | 2 of 3 |
| Walk round the bank | seven walks stuck, about 450 s | none stuck, 11 walks went round |
| Stick measured at its own ends | red: -4 cm (low end against the snow under the middle) | twig -0.3 / -0.3 cm, stick 0.2 / 0.2 cm |
| Rim limit 90 % | limit 80 %, read 74-87 % | 76 %, passes |
| Whole gate | 1710 s with the start-up, limit 1500 s | 790 and 846 s, counted from the scene to the end |

- The stick rule: neither end more than 3 cm under the snow below that end, and some point along it within 3 cm of the snow.
- A walk whose goal lies too close to the bank stops at the nearest free place, and the log says how far off (0.5 to 0.9 m here).

- A stuck walk now turns the gate red. It was only a log line. No walk was stuck in either run, so I have not seen it go red.

## 2. The drift marks, spread
- A step now has one more phase: its marks go out 32 at a time, inside the frame's 1.5 ms.
- Before, 2600 marks (7500 at most) went out in one frame: 2.6 ms in the middle, on top of the budget.
- They now take at most 3 more frames.
- Frames at 2 ms or more, by CPU time: 278 and 286 before, 52 and 50 now.
- The snow itself is the same to the last digit, and each box is marked once (new test).
- If the window moves while marks wait, they go out at once and no time is counted twice (new test).
- **The world shift was wrong, and is mended.** The land is renumbered first; the waiting marks were then sent by their old numbers, one shift away from the snow that changed. This page called that "as before". The fault was older, but the spreading let it hit a whole step's marks.
- Now the marks take their new numbers and go out right after the shift, all in one frame and not 32 at a time (about 2.6 ms for a full step). New test, three shifts: 0 changed points missed. With the old line put back: 592, 1904 and 2752 missed.

## 3. Seam or pop
**None seen in a real step.** `step_end_pairs.png`, top row: no marks sent, part sent, all sent.
- The late marks are only the band OUTSIDE the drift window, 30 m or more from the player. Snow nearer than that was always marked while it is written; that did not change.
- Blizzard at x60: 0.04 % of the pixels change by more than 3 of 255.
- Blizzard at x1: no pixel changes.
- **A seam can exist.** Bottom row, forced: ten minutes of blizzard in one step opens a dark crack at the window's border until the marks are out. The gap is 81 mm with none sent, 122 mm with part sent, 25 mm with all. A real step is 0.17 s of blizzard, or 10 s at x60.
- Forced in every picture: fog, flakes and text off, the clock stopped, the chunks' own slow re-look off, the camera 10 m from the spot. The spot is 72 to 113 m from the player. In play the blizzard's fog lies over it.

## 4. Does it meet the trail-packing work?
- Not in the file: `SnowField.cs` is the same on all the trail branches.
- They meet only through the marks, which tell the trail's drawing (`SnowPrints`, `GroundChunks`) to look again. A trail near the player gets its marks as before.

## 5. The CLEAR midday fog check
The fix (6547486e7) is on this branch, and the One gate's CLEAR midday line passes. It waits for Coder 3, after the combined world is playable.

## Files
`step_end_pairs.png` and the nine stills, `step_end_log.txt`, `one_timing.txt`, `loop_and_tests.txt`.
Stills again: `-batchmode -executeMethod GE.Survival.One.EditorTools.StepEndTools.Run`
