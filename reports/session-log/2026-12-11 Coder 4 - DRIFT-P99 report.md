# DRIFT-P99: why the ONE check's drift p99 sits at about 1.9 ms (Coder 4, 2026-12-11)

Verdict: **not a regression.** The pass line was set just above what the drift has always measured. No commit since 8448382e moved the p99.
The frames above it now have a cause I can name and slice away: SendMarks at the end of each drift step. It came in with my PERF-1 (a).

## 1. The numbers (the ONE check, unchanged across all five commits; 3 runs each, this PC)
The check tests the p99 over every game frame of its five x60 measures. It passes under 2.0 ms; 1.5 ms is the slice budget, not the pass line.

| commit | p99 run 1 / 2 / 3 (ms) | other editors' CPU during each run (s, about 2 min a run) |
|---|---|---|
| 8448382e (before trunk4) | 1.94 / 1.93 / 1.89 | 286 / 2.4 / 25 |
| b4e9a503 (trunk4) | 1.96 / 1.93 / 1.92 | 204 / 43 / 54 |
| 0d196f59 (PERF-1) | 1.88 / 1.86 / 1.85 | 122 / 65 / 5.7 |
| ee277c3a (flame) | 1.87 / 1.86 / **2.74 FAIL** | 145 / 25 / 98 |
| 8425a1a5 (trunk6, now) | 1.88 / 1.93 / 1.86 | 148 / 221 / 79 |

- The spread inside a commit (up to 0.9 ms) is bigger than any change between commits (under 0.1 ms).
- The one FAIL ran while the whole PC was slow: a full drift step took 20-22 ms of work, against 13-16 ms in the other runs.
- The quiet gap did not hold. The GE-raider editor (PID 125556) went busy again during most runs. The two near-quiet runs (2.4 s and 5.7 s of other CPU) read the same as the busy ones.
- Per weather (the check's own lines, ee277c3a runs 1-2):
  - snowfall x60 8 s: 1.58 ms
  - calm: 1.54-1.58 ms
  - blizzard walking: 1.92-2.07 ms
  - blizzard standing: 1.88-2.05 ms
  - snowfall standing: 1.74-1.84 ms
- No limit applies per weather; only the combined p99 is tested.

## 2. What the p99 frames are made of (measure-only instrumentation, not committed)
- The drift runs in only about 4% of the batch editor's frames: p50 is 0.00 ms and the editor ticks at up to 1,500 fps.
- So the p99 lands inside the slice frames. Each of those is the 1.5 ms slice, plus whatever ran past it, plus catch-up and the coarse tick added on top.
- **ee277c3a / now:** the frames of 1.9 ms and more (35-45 per measure) are almost all the frame that finishes a step.
  - In snowfall x60, 37 of 37 such frames finished a step.
  - In those frames the last unit is a single **0.8-2.3 ms** lump, mostly in the Write stage. That is `SnowField.SendMarks()`, which sends the whole step's change marks at once (PERF-1 (a), "band marks sent once per step").
  - A normal unit is 0.08-0.17 ms. The coarse tick adds 0.03-0.24 ms; the catch-up adds about 0.01 ms.
- **8448382e (before):** there was no step-end lump; the step-end frames finished under 1.9 ms.
  - The frames of 1.9 ms and more were a full slice (1.56-1.64 ms) plus the coarse tick (0.27-0.41 ms) plus catch-up (up to 0.08 ms).
  - PERF-1's coarse redraw in the fog cut the coarse part. The SendMarks lump took its place at about the same p99.
- A frame's drift time is therefore 1.5 ms of slice + up to one unit + the coarse tick (budget 0.3 ms) + the step-end lump. The 2.0 ms pass line leaves about 0.3 ms for everything past the slice.

## 3. Proposal (needs a yes)
- **A. Slice SendMarks.** Recommended; SnowField only, my PERF-1 code.
  - Make the marks their own stage, a few hundred marks per unit, so a step's end is no longer one lump.
  - Expected: the step-end frames drop to slice + one unit + coarse, about 1.7-1.8 ms, and the p99 to about 1.75 ms. That leaves about 0.25 ms of headroom under 2.0 for a busy PC.
  - Con: a step's snow changes reach the chunk redraw over a few more frames, about 10-30 ms later at x60. Invisible, but one more stage to test (the suite has the RedrawTests).
- **B. Count the coarse tick and catch-up inside the slice budget.** Optional; SnowRig.
  - The slicer stops at 1.5 ms minus what those took, so a frame's drift stays at 1.5 ms plus one unit.
  - Con: the drift gets a little less time per frame, so a step takes about 5% longer at x60.
- **C. The honest pass line**, if neither A nor B is wanted.
  - As built, the drift's design ceiling is 1.5 + ~0.2 + 0.3 = ~2.0 ms, plus the step-end lump. The p99 measured on this PC has been 1.85-1.96 ms all day.
  - Keeping 2.0 means some busy-PC fails like today's. 2.5 ms would honestly describe the current code.
  - Con: a looser line hides a real slowdown sooner.
- Recommended: A (plus B if you want the 1.5 ms to mean the whole frame's drift), and keep the 2.0 line.
- The game is not affected: at 100-140 fps the step-end lump is 2 ms inside a 7-10 ms frame. PC1's frame rates agree.

## 4. A built (survival/drift-a, on trunk 444bc517): SendMarks sliced
- SnowField only. After Write, a new Stage.Marks sends the queued marks 96 a unit (`MarksPerUnit`). Before, it sent them all at once.
- A cell touched again while it waits is not queued twice; one touched after it was sent is queued again.
- An abort during Marks (the window moved) sends the rest at once and does not count as an aborted step, since its snow is all written.
- Tests (RedrawTests):
  - `SlicedStepSendsAllMarksInOrderOnce`: the same marks in the same order as the whole step, none twice, at most 96 per unit, the snow itself identical.
  - `AbortDuringMarksSendsTheRestAndKeepsTheStep`.
- The ONE check, 3 runs (other editors' CPU during each run: 270 / 140 / 79 s; not quiet). All PASSED.

| run | drift p99 | max | frames at 2 ms or more |
|---|---|---|---|
| 1 | 1.85 ms | 3.15 ms | 16 |
| 2 | 1.85 ms | 2.76 ms | 24 |
| 3 | 1.96 ms | 11.09 ms | 123 (the PC was slow: whole steps 18-26 ms) |

- Before A (ee277c3a / 8425a1a5): p99 1.86-1.93, max 4-6 ms, 190-240 frames at 2 ms or more.
- **Con: the lump is gone, but the p99 did not drop to the 1.75 ms I predicted.**
  - Frames at 2 ms or more fell about 10x and the max fell, but the p99 stayed at 1.85.
  - With the lump gone, the p99 now sits in ordinary slice frames: 1.5 ms of slice + up to one unit (0.1-0.17) + the coarse tick (0.1-0.24 in a blizzard).
  - The headroom under 2.0 is still about 0.1 ms on a busy PC.
  - Only B (count the coarse tick and catch-up inside the slice budget) would move the p99 itself.
- PerfCheck passed. Suite 895 of 896 passed (0 failed, 1 skipped), on 444bc517 + A.
