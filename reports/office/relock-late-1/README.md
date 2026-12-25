# OFFICE-RELOCK-LATE-1: the late come-back case for cw24

Test code only: `CrashWatch/Editor/CwProbeGaze.cs`. No game code changed. Built on office/relock-1 @ 1ab6ccb21.

## What the case checks

After the early come-back case, he sprints out of the light again. He stands until 1.3 s before the wait on the lost spot runs out (`S.lostStayS`, read from the settings: 5.0 s, so he stands 3.7 s), then walks back. He must be locked again late in the wait (from `lostStayS - 1.5` s), with the same lock, no new count, and no +`lockAdds`.

## The follow-up (Checker, main 8db2c8d30)

1. **The +10 check is sharp now.** The wanted value after the relock must be the fallen value, not just "no higher than at the loss". Expected = wanted at the loss − `S.fallNot` × the seconds since the loss. `fallNot` is read from the settings: 2.0 a second (`WatchGazeSettings.cs:29`; no scene asset sets another value). The game applies it while he is not seen (`GazeRig.cs:173`). Margin: ±1.0 (`FellMargin`), so a new lock's +10 is far outside it. In the runs the reading was within 0.1 of the expected value. The same check is used for the early come-back, the late come-back and a relock by itself within the wait.
2. **A late return is not a failure.** If he is back after the wait (`qb > lostStayS`), the try is said as "TOO LATE", not counted, and he tries again. The three tries already allowed this. NOT TESTED comes only when every try fails. The same rule is used for the early come-back. No run so far needed it: every try came back in time, so this path is **not yet exercised**.

## Runs (seed 1 unless said; `-cw24`, graphics, noon start of this branch)

| log | build | result | early come-back | late come-back |
|---|---|---|---|---|
| `late_ok_seed1.txt` | first version | PASS | 1.54 s | 3.95 s |
| `late_bad3_seed1.txt` | first version, `-gfBad 3` | 2 FAILED | locks 3 → 4 | locks 3 → 4 |
| `late_bad4_seed1.txt` | first version, `-gfBad 4` | 2 FAILED | +10 | +10 |
| `sharp_ok_seed1.txt` | follow-up | PASS | 1.54 s, wanted 55.4 (expected 55.4) | 3.96 s, wanted 51.7 (expected 51.6) |
| `sharp_bad3_seed1.txt` | follow-up, `-gfBad 3` | 2 FAILED | locks 3 → 4 | locks 3 → 4 |
| `sharp_bad4_seed1.txt` | follow-up, `-gfBad 4` | 2 FAILED | wanted 65.4 (expected 55.4) | wanted 61.7 (expected 51.7) |
| `sharp_ok_seed2.txt` | follow-up, seed 2 | PASS | 1.53 s, 58.8 (expected 58.8) | 3.99 s, 57.5 (expected 57.5) |

The logs are the probe's own lines only, with user names and home paths removed.

The same case, cut from survival/sleeper-1, is on office/relock-late-2 (28ab0d672, first version). It passes there too, from the new 20:00 start, and fails with both bad cases.
