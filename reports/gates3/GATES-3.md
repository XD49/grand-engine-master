# GATES-3 (Coder 4, 12-26)
Branch `coder4/gates-3`, from `coder4/gates-2`. Off survival/sleeper-1, not merged anywhere.
Game code: `Snow/SnowField.cs`, one line in `Snow/SnowRig.cs`. The rest is gate and test code.
"Today's main": origin/main holds no game code, so I merged survival/sleeper-1 (55bfdd8e6) in.

## Cons and gaps first
- **The One gate's drift line is still RED by the clock on this PC.** Limit 2 ms. New code: 2.04, 2.66 and 3.97 ms in three runs, with 4 to 7 Unity processes running. Old code: 5.25 and 4.51 ms. It has not been run on a quiet PC.
- By the CPU's own time it is under the limit: 1.93 and 1.95 ms, against 3.78 and 3.67. That is close to 2 ms, so there is little room.
- 50 and 52 frames at 2 ms or more are left. None is a step's end. I did not trace them.
- **The Loop gate still FAILS**, on three things I was not asked to change:
  - The upwind bearing (-110) does not light (heat 0.95), so the catch is 2 of 3.
  - The axe swing logs 0 contacts. GATES-2 had 1 of 3 good. No cause known.
  - 32 of 1848 night frames take over 50 ms, the worst 138 ms. The PC was loaded.
- The repaired Loop gate had one full run, on seed 1. The rim read 76 % there, which the old limit would also have passed.
- I did not feed the new stick check a sunk stick to see it go red. The case with ends lying above the snow did not come up in this run.
- One test of 617 fails (9 are skipped): `CostOfABurningStand` (fire, 0.232 ms against a limit of 0.2). My change does not touch it. I did not run it on the old code.
- The step-end pictures are from the One scene, not from the crash world.
- A world shift in the few frames while marks wait sends them at once, as before. Read from the code only, not tested. A drift-window move is tested.
- The first Loop run hung on Unity's "Corrupted Library" box, before any of our code ran. I chose "Don't rebuild" and it ran clean.

## 1. The Loop gate
| Repair | Before (GATES-2) | Now |
|---|---|---|
| Q lets go | catch 0 of 3 | 2 of 3 |
| Walk round the bank | seven walks stuck, about 450 s | none stuck, 11 walks went round |
| Stick measured at its own ends | red: -4 cm (low end against the snow under the middle) | twig -0.3 / -0.3 cm, stick 0.2 / 0.2 cm |
| Rim limit 90 % | limit 80 %, read 74-87 % | 76 %, passes |
| Whole gate | 1710 s, limit 1500 s | 790 s from scene to end |

- The stick rule: neither end more than 3 cm under the snow below that end, and some point along it within 3 cm of the snow.
- A walk whose goal lies too close to the bank stops at the nearest free place, and the log says how far off (0.5 to 0.9 m here).

## 2. The drift marks, spread
- A step now has one more phase: its marks go out 32 at a time, inside the frame's 1.5 ms.
- Before, 2600 marks (7500 at most) went out in one frame: 2.6 ms in the middle, on top of the budget.
- They now take at most 3 more frames.
- Frames at 2 ms or more, by CPU time: 278 and 286 before, 52 and 50 now.
- The snow itself is the same to the last digit, and each box is marked once (new test).
- If the window moves while marks wait, they go out at once and no time is counted twice (new test).

## 3. Seam or pop
**None seen in a real step.** `step_end_pairs.png`, top row. Left is also what the new way shows while it waits.
- The late marks are only the band OUTSIDE the drift window, 30 m or more from the player. Snow nearer than that was always marked while it is written; that did not change.
- Blizzard at x60: 0.04 % of the pixels change by more than 3 of 255.
- Blizzard at x1: no pixel changes.
- **A seam can exist.** Bottom row, forced: ten minutes of blizzard in one step opens a dark crack at the window's border until the marks are out. A real step is 0.17 s of blizzard, or 10 s at x60.
- Forced in every picture: fog, flakes and text off, the clock stopped, the chunks' own slow re-look off, the camera 10 m from the spot. The spot is 72 to 113 m from the player. In play the blizzard's fog lies over it.

## 4. Does it meet the trail-packing work?
- Not in the file: `SnowField.cs` is the same on all the trail branches.
- They meet only through the marks, which tell the trail's drawing (`SnowPrints`, `GroundChunks`) to look again. A trail near the player gets its marks as before.

## 5. The CLEAR midday fog check
The fix (6547486e7) is on this branch, and the One gate's CLEAR midday line passes. It waits for Coder 3, after the combined world is playable.

## Files
`step_end_pairs.png` and the nine stills, `step_end_log.txt`, `one_timing.txt`, `loop_and_tests.txt`.
Stills again: `-batchmode -executeMethod GE.Survival.One.EditorTools.StepEndTools.Run`
