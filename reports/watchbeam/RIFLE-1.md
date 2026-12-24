# RIFLE-1: why the swarm gate's rifle line flips, and its line F

**Closed. Both are already mended on `survival/sleeper-1` by `37a1c3e91` (23 Dec). This branch does not have that commit, so both lines can still go red here now and then.** I compared with sleeper-1 only after the Checker pointed to it.

Coder 2, 25 Dec 2026. To the Checker and the Lead together. Code f76d6dfe0 (survival/watch-beam-1). No game code and no gate code was changed. Every hit of every run: `rifle_lines.txt`.

## Weak points first

1. **Six runs only:** 4 passed, 2 failed.
2. **My own fix is dropped.** sleeper-1 already judges the rifle on two machines standing in line, twice. I tried mine three times (3 of 3 passed, a kill each time) and stopped there; it was never pushed.
3. **Why another machine becomes the nearest is not traced.** The two groups stand a little differently in every run.
4. 1 to 4 of the 14 shots hit nothing. I did not look into why; the machines are moving.

## The cause: the test spreads too few shots

- The line asks for one kill in 14 shots.
- A machine has 40 health. With these four parts on the rifle a direct hit takes 8 (10 times the burst part's 0.8). So one machine needs 5 direct hits, or fewer with splash from the others.
- Before every shot the gate aims at whichever machine is nearest at that moment. Over a run, 6 to 10 different machines were the nearest when a shot left.
- So a kill comes only when the same machine happens to stay nearest for long enough, or the splash adds up.

The health was doubled from 20 to 40 on 19 Dec (2f5817e87, "fewer, bigger, harder swarm"). At 20 it took 3 direct hits. The gate's 14 shots stayed as they were.

| Run | Result | Different machines nearest as a shot left (the gate picks up to 40 frames earlier) | Most direct hits on one | Killed | Damage dealt in all |
|---|---|---|---|---|---|
| 1 | fail | 8 | 3 | 0 | 268 |
| 2 | fail | 10 | 2 | 0 | 224 |
| 3 | pass | 8 | 4 | 1, mostly by splash | 247 |
| 4 | pass | 6 | 5 | 2 | 248 |
| 5 | pass | 6 | 5 | 3 | 285 |
| 6 | pass | 7 | 5 | 1 | 249 |

Run 1 failed with more damage dealt than runs 3, 4 and 6: the gun works, the damage was spread. In run 3 one machine was left with 0.1 health.

**Ruled out:** slow frames (the middle frame was 10.6 and 10.7 ms in the failed runs, 10.6 to 12.2 in the passed ones; the slowest single frame, 88 ms, was in a passed run); the number of shots (14 in every run); bullets that do no damage (every logged hit took health).

## The fix I proposed, not needed

Stay on one machine until it is dead. I wrote that 10 of 14 shots should land on it. That was too high: a direct hit on the logged machine came 10, 13, 10, 9, 9 and 6 times of 14. The other shots hit a different machine or nothing.

## Line F: three breaker deaths in a row

**A real game fault, not a loose check.** The breaker takes sloping snow ground for a rock. It crashes after 0 m, stands up and crashes again, so it does not reach him in round 3. In some runs the small machines kill him first.

- 18 old logs with the round lines: 14 passed, 4 failed. Counts per log: `f_lines.txt`.
- All 4 failed ones have these crashes (6, 1, 8 and 5), all in round 3 and all after less than 1 m. None of the 14 passes has one.
- The cause was found before me, on 24 Dec: `reports/loop/raid-faults-1224/RAID-FAULTS.md` on sleeper-1. My logs only confirm it.
- sleeper-1 also turns the small machines' bites off in this line.
- **Not done:** no new F run, and I did not test the mended breaker.

## To repeat

`rifle_watch/` holds the logger as text. Copy the `.cs` and `.asmdef` to `Assets/_TmpC2/Editor/` without `.txt`, start the editor windowed with `-executeMethod RifleWatch.Run`. It runs the gate up to check 2 and quits. `rifle_sum.py` makes the last lines of `rifle_lines.txt`.
