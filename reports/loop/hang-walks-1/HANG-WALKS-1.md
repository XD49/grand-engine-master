# HANG-WALKS-1: check 7 on the climb mend, on the play commit

With the mend he sticks in **0 of 10** walks. Without it he sticks in **6 of 10**.

## Weak points first

1. Each walk was stopped once he was at his place in the hull. The rest of the night and the gate's closing "check 7" line did not run here. I read the same count that check 7 judges: how many times he stuck on the first walk in.
2. Seed 1 only, one route, a bot's walk. No sprinting or odd angles; Coder 6's own runs cover those.
3. The gate puts the rifle in his hands at the start. In the game it lies outside at the hull's mouth.

## The runs

cw34, seed 1, all `-batchmode`, no window. 0 exceptions in all twenty.

| | commit | walks that stuck | time to his place |
|---|---|---|---|
| with the mend | 108674581 (play branch) | 0 of 10 | 21 to 22 s |
| without the mend | 7651f2d35 | 6 of 10, once each | 22 s, or 25 s when he stuck |

- **The mend is the only difference.** The game code of the two commits differs in two files, `FreeClimber.cs` and `FreeClimberSlope.cs`.
- **Luck is unlikely.** If the mend did nothing, all six sticks would land in the same ten walks about 1 time in 90, whichever ten.
- **Where he stuck:** five times at (-21.2, -153.5), once at (-20.4, -153.1). Both are in the last 2 to 3 m, at the hull's mouth.
- **Batch shows the fault as windowed runs did.** The count before was 5 of 9, windowed.

## Files

`counts.txt` one line a walk. `walks/` the gate's own lines for each. `walk_script.sh.txt` how each walk was run.
