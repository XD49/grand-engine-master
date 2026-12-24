# RIFLE-1: why the swarm gate's rifle line flips

Coder 2, 25 Dec 2026. To the Checker and the Lead together. Code f76d6dfe0 (survival/watch-beam-1). No game code and no gate code was changed. Every hit of every run: `rifle_lines.txt`.

## Weak points first

1. **Six runs only:** 4 passed, 2 failed.
2. **The proposed fix is not tested.** The gate is Coder 4's file, so I changed nothing in it.
3. **Why another machine becomes the nearest is not traced.** The two groups stand a little differently in every run.
4. 1 to 4 of the 14 shots hit nothing. I did not look into why; the machines are moving.

## The cause: the test spreads too few shots

- The line asks for one kill in 14 shots.
- A machine has 40 health. With these four parts on the rifle a direct hit takes 8 (10 times the burst part's 0.8). So one machine needs 5 direct hits, or fewer with splash from the others.
- Before every shot the gate aims at whichever machine is nearest at that moment. That changed between 6 and 10 machines a run.
- So a kill comes only when the same machine happens to stay nearest for long enough, or the splash adds up.

The health was doubled from 20 to 40 on 19 Dec (2f5817e87, "fewer, bigger, harder swarm"). At 20 it took 3 direct hits. The gate's 14 shots stayed as they were.

| Run | Result | Machines aimed at | Most direct hits on one | Killed | Damage dealt in all |
|---|---|---|---|---|---|
| 1 | fail | 8 | 3 | 0 | 268 |
| 2 | fail | 10 | 2 | 0 | 224 |
| 3 | pass | 8 | 4 | 1, mostly by splash | 247 |
| 4 | pass | 6 | 5 | 2 | 248 |
| 5 | pass | 6 | 5 | 3 | 285 |
| 6 | pass | 7 | 5 | 1 | 249 |

Run 1 failed with more damage dealt than runs 3, 4 and 6: the gun works, the damage was spread. In run 3 one machine was left with 0.1 health.

**Ruled out:** slow frames (the middle frame was 10.6 and 10.7 ms in the failed runs, 10.6 to 12.2 in the passed ones; the slowest single frame, 88 ms, was in a passed run); the number of shots (14 in every run); bullets that do no damage (every logged hit took health).

## The fix I propose, in the gate only

In `Swarm/Editor/SwarmGate.cs`, check 2: aim at the nearest machine, then **stay on that one until it is dead**, then take the next nearest. The check itself stays as strict: at least one kill, 14 shots, 40 health. At most 4 shots of 14 hit nothing here, so 10 should land, and 5 are enough.

I would not lower the health, add shots or drop the check. After the change it should run ten times before anyone calls it steady.

## To repeat

`rifle_watch/` holds the logger as text. Copy the `.cs` and `.asmdef` to `Assets/_TmpC2/Editor/` without `.txt`, start the editor windowed with `-executeMethod RifleWatch.Run`. It runs the gate up to check 2 and quits. `rifle_sum.py` makes the last lines of `rifle_lines.txt`.
