# GATES-3 (Coder 4, 12-26)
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
  - Night frames over 50 ms: 32 of 1848 in the first run, **457 of 571 in the second** (worst 345 ms). Other Unity processes were running both times. The second run was about 3.3 times slower by day too (147 frames in the axe swing's 5 s, against 513), so its 457 says little about the night.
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
