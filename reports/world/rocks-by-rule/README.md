# Rocks by the Level Designer's rule, and "found" after 10 s (Coder 3, 24 Dec 2026)

Pieces 9 and 10 of SLEEPER-STATE-1. Code: `CrashWatch/CrashWatchRocks.cs`, `CrashWatchSettings.cs`, `WatchGaze/GazeRig.cs`, `WatchGazeSettings.cs`, three probes. Facts: `reports/world/crash-watcher/facts22/24/25/26/28*`. Rock stills: `reports/world/crash-watcher/rock_seedN_*.png` (now the new groups' rocks).

## Gaps first

1. **One red line, real, not traced.** Seed 3, CoverRock_Low_B of the gate's Lone rock group, on a slope near 25 degrees. The map of hidden ground says a standing man is hidden on 8.3 m2 behind it. The real gaze locked him at the best of those places. He did not slide (0.0 m). The other 20 rock runs pass.
2. **The rocks look stacked on steep ground.** They lean with the ground, so on 20 to 25 degrees a group reads as a pile, not as cover (still `rock_seed3_CoverRock_Low_B_noon_behind.png`). Art or the Level Designer should say whether the limit must be lower than 25 degrees.
3. **The rule runs once at the start and takes 2.7 to 6.6 s.** A hitch while the world is made. Not streamed by cell.
4. **What the rule does not cover in the crash world:**
   - No sled road exists, so the 12 m limit is not applied and not checked.
   - No first sleeper exists yet, so the 28 m limit and step 7 (mend the way home) are not built. They come with the sleeper.
   - Rocks are laid only within 500 m of the start (`coverRockRuleM`).
   - My world's coordinates start at the wake spot, so the places differ from the Level Designer's maps. Same rule, other numbers.
   - Trees and finds are known to the rule only as colliders that stand there when it runs.
   - The Watcher's place is the crash world's own for seeds 1 to 3.
5. **No rock stands near the wake spot any more.** The rule keeps 100 m free. Nearest group: 174 / 116 / 101 m (seeds 1 / 2 / 3).
6. **Low rocks are sunk 10 cm,** by the Lead's ruling, against the Level Designer's "do not sink".
7. **The first gate batch had four red timing lines.** One was a real fault (below). Three were 0.2 to 0.5 s off at 8 to 13 frames a second and passed on the second run. I did not prove they were frame steps.
8. **I edited two code files while the last run of the first batch (cw22 seed 3) was still going.** It had loaded its code already. Its result is of the code before the turn fix.
9. **The old rock captions** in `stills_gaze_hull.txt` name the same files. The pictures now show the new groups.
10. **The Checker's notes on f183e8990 are not all closed here.** Closed: the lock-time table (note 2), on the rocks page. **Open: the hull night not rerun (1), the inside stills taken with his body on the bank (3), and the page's missing lines (4 to 8).** They wait behind the sleeper road unless the Lead says otherwise.

## The rule in the game

| | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| Spots tried / allowed | 1600 / 275 | 1600 / 243 | 1600 / 194 |
| Groups laid (rocks) | 31 (73) | 33 (78) | 36 (86) |
| Lone rock / Two stones / Long wall | 13 / 11 / 7 | 15 / 12 / 6 | 10 / 14 / 12 |
| Nearest to the start | 174 m | 116 m | 101 m |
| Nearest two groups | 65 m | 63 m | 62 m |
| Steepest spot | 24 | 24 | 25 |
| Refused: over 25 degrees | 501 | 515 | 629 |
| Refused: near water | 68 | 165 | 34 |
| Time | 3.3 s | 6.6 s | 2.7 s |
| Gate (nearest group of each kind, 7 rocks) | PASS | PASS | **1 FAILED** |

## "Found" after about 10 s

- New setting `foundAfterS = 10`. The hold on the called place is stretched so that "found" comes 10 s after the call. A long turn can still make it later.
- Measured: 10.0 to 10.1 s after the call or the beat, on three seeds and on the siege field.
- **What it changes:** the time to put the fire out before it settles grows from about 5 to 7 s to 10 s. The raid's first wave comes 10 s after the first beat, not 5.
- **A real old fault found by it, fixed.** On the siege field at about 250 frames a second a turn of 1 degree took 9.6 s, so "found" came 14.6 s after the beat. The turn measured the angle left each frame, and a very small angle is below what that measure can tell. It now counts the degrees turned. It would have shown on a fast PC.

## Checks, final code

| Gate | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| cw28 rocks | PASS | PASS | 1 FAILED (gap 1) |
| cw24 gaze step 1 | PASS | PASS | PASS |
| cw25 gaze step 2 | PASS | PASS | PASS |
| cw26 siege field | PASS | | |
| cw22 crash regression (before the turn fix) | PASS | PASS | PASS |

Not run: cw27 hulls, cw6 shelter, the fire tests, anything by keys.
