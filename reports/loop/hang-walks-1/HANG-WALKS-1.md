# HANG-WALKS-1: check 7 on the climb mend, on the play commit

With the mend he sticks in **0 of 10** walks. Without it he sticks in **6 of 10**.

## Weak points first

1. Each walk was stopped once he was at his place in the hull. The rest of the night and the gate's closing "check 7" line did not run here. I read the same count that check 7 judges: how many times he stuck on the first walk in.
2. Seed 1 only, one route, a bot's walk. He sprints: the gate holds Shift until he is 1.5 m from his place. A plain walk was not run, nor other angles.
3. The gate puts the rifle in his hands at the start. In the game it lies outside at the hull's mouth.
4. The runs were not taken in turns: all ten with the mend first, then all ten without.
5. "Stuck" means he moved less than 0.3 m in 2.5 s. A shorter stop is not counted.

## The runs

cw34, seed 1, all `-batchmode`, no window. 0 exceptions in all twenty.

| | commit | walks that stuck | time to his place |
|---|---|---|---|
| with the mend | 108674581 (play branch) | 0 of 10 | 21 to 22 s |
| without the mend | 7651f2d35 | 6 of 10, once each | 22 s, or 25 s when he stuck |

- **The mend is the only difference.** The game code of the two commits differs in two files, `FreeClimber.cs` and `FreeClimberSlope.cs`.
- **Luck is unlikely.** If the mend did nothing, all six sticks would land in the same ten walks about 1 time in 90, whichever ten.
- **Where he stuck:** five times at (-21.2, -153.5), once at (-20.4, -153.1). Both are in the last 2 to 3 m, at the hull's mouth.
- **Batch shows the fault as windowed runs did.** The count before was 5 of 9, windowed. Those nine walks (27 Dec, memory note "park add 486"; page SHEET-LOAD-1) came from three builds, three walks each: with the sheet loader 2 stuck, the same with the loader switched off 2, the play branch without it (395e1f927) 1.

## Files

`counts.txt` one line a walk, with its commit: `mend_*` ran on 108674581, `before_*` on 7651f2d35. The logs do not say it. `walks/` the gate's own lines for each. `walk_script.sh.txt` how each walk was run.
