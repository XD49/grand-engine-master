# TURN-AIM-1: the rifle stays on the view through a turn step

Coder 5, 25 December. Branch `survival/turn-aim-1`, on `survival/sleeper-1` at `5db476ec6` (merged in). One line of the body changed (`Anim/Mix/MixBody.cs`), one check added to `Loop/Editor/SleeperWorldGate.cs`.

## Weak points first

1. **It was a real fault in the turn, not a limit that held by luck.** The old test passed only because, with the rock bank in his way, he found no open way and never turned before the walk.
2. **Only a 35 degree jump of the view is tested, left and right, standing.** Not tested: other angles, a slow sweep of the mouse, crouched, a turn step on a slope.
3. **The rifle still goes 8 to 10 degrees off in the step** (limit 12), against 5 standing still. Before: 18 to 19.
4. **The bench gate has the same 21 red lines with and without the change** (all older climb lines); one differs by 0.01 s. Both lists are in `bench_gate_red_lines_with_fix.txt` and `bench_gate_red_lines_without_fix.txt`. That pair of runs ended in the hours the PC's disk was full and the PC slept; the lists are complete, but I closed the second run's editor by hand because it did not quit.
5. **The first passing crash-world run ended at 22:16, in the disk-full window.** It was re-run today on the newest `survival/sleeper-1` and passes with the same numbers. That run is the proof here.
6. **No other gate was re-run.**
7. **"Before" and "now" are not the same build.** "Before" ran on `survival/sleeper-1` at `70c76666c` with only the new check added (the old test text was still on screen there). "Now" ran on `5db476ec6` with the fix.
8. **The same line also changes the crouched turn step.** That was never run.
9. **The gate runs at a forced 30 frames a second.** Slow or uneven frames are not tested.
10. **The new check alone was green if he took no turn step, or if the rifle was missing.** The Checker found it. A second check now goes red in both cases.

## What a player saw, and sees now

The director has said nothing about this. It comes from the red gate line.

Aiming and standing, he turns the view about a third of a quarter turn. After 0.7 s the body takes a turn step to face it. In that step the rifle used to swing 18 to 19 degrees off the crosshair and come back. If he pressed W at that moment, he started to walk with the rifle pointing off. Now it stays within 8 to 10 degrees.

## The cause

The turn step plays a turn clip, and the clip swings his chest. While he walks, the body turns the chest back so the rifle keeps its line (ONE-1). In a turn step that hold was off, because it only worked in the walk states.

## The fix

The same hold now also works through a turn step. No number changed.

## The gate (`sleeper_world_gate_lines.txt`, passes, 0 errors)

| | before | now |
|---|---|---|
| view jumps -35 deg, rifle off the view in the turn step, at most | 18 deg | 8 deg |
| view jumps +35 deg | 19 deg | 10 deg |
| walking and aiming, at most (the Lead's red line) | 16 to 18 deg | 6 deg |

New check: standing and aiming, the view jumps 35 degrees each way; red if the rifle is 12 degrees or more off the view at any moment of the turn step. The old limit of 12 for walking is unchanged.
