# LOG-SIDE-1: a log keeps the side it lies on (Coder 2, 27 December)

**Weak points:**
- **The 33.75 degree fire is green now, but only just** (9 and 9 cm, limit 10; before 10 and 10). It stays KNOWN RED. Two other fires of that test moved more than before, still under the limit: yaw 11.25 from 1 and 4 cm to 3 and 9, yaw 22.5 from 3 and 3 to 6 and 5. Why is not looked at.
- The save in the game held cold wood only: no fire was burning in it.
- The old save was made on the same day by the build just before the mend (ca7f01f54), with the game's own save. No older save file was tried.
- Wood in the camp structures, in the hands and carried was not part of it.
- The first run of the save gate was void: the Playground's ground is fixed and a save there holds no wood. The gate failed itself. It runs on the game's moving ground now (TERRAIN-1b's wood scene, seed 1), not in Survival_Loop.
- The branch stands on survival/fire-words-1 and cannot be merged without it.

**Runs of 27 December** (`facts/side1.txt`, `facts/side3.txt`)

| all wood and fire tests, batch | pass |
|---|---|
| before, ca7f01f54 (tests, no mend) | 238 of 256; red: 9 log on two logs, 8 slope, the 33.75 fire |
| after, 2b148e9f3 | 260 of 260 |

| how far the log went, 5 new bodies (test) | before | after |
|---|---|---|
| 10 degree slope | 8.5 to 9.4 cm | at most 0.1 cm |
| 5 degree slope | 4.2 to 4.3 cm | at most 0.1 cm |
| on two logs, the right one 20 / 14 / 10 cm | 0.3-0.5 / 1.1 / 0.1-0.2 cm | 0.0 |

**In the game, six piles of a log on two logs, saved and loaded five times, each log woken after each load.** The top logs, cm from where they lay:

| right log, cm | 20 | 14 | 10 | 20 | 14 | 10 |
|---|---|---|---|---|---|---|
| before, only woken 5 times | 0.3 | 0.1 | 0.2 | 1.1 | 0.4 | 0.2 |
| before, 5 loads | 1.5 | 0.6 | 3.9 | 1.7 | 0.4 | 1.5 |
| after, only woken 5 times | 0.3 | 0.1 | 0.2 | 1.1 | 0.4 | 0.2 |
| after, 5 loads | 0.3 | 0.1 | 0.2 | 0.6 | 0.3 | 0.1 |

So on real ground a log on logs did creep on with the loads (four of six), which the test on a flat plate does not show: there it moved once and lay still. With the mend a load moves it no more than a wake does.

**The old save in the new build:** 60 pieces read, all 18 logs there, wood the same to the gram, 0.0 cm off after the load; woken once 0.3 to 0.8 cm, as before the mend (their side is not in that save).

**The fault** (found by reading, FIRE-WORDS-1): a log's body made new, after a load or when land comes back into the window, began on a level side. On a slope or on other logs it had lain on another one, so it tipped at its next wake.

**The mend (c5e4a7123):** the piece keeps the side as one number (`Side`, degrees, -1 = not known). The body writes it as it moves and begins on it when made new. Wood with no side known begins as before.

**The save: the format number is NOT changed.** The reader leaves out all wood of another number. So the sides stand at the very end, behind everything the old reader reads:

| save | read by | pieces | old numbers the same | side |
|---|---|---|---|---|
| old | this build | 4 of 4 | yes | not known, begins as now |
| new | an older build | 4 of 4 | yes | not read |
| new | this build | 4 of 4 | yes | kept |

(`facts/trip.txt`. The middle row matters because older builds may be opened on the same saves.)

**The tests** (`LogSideTests.cs`): the three rows above; wood with no side begins on a level flat; a log in the groove between two logs, the right one 20, 14 or 10 cm thick, three directions, bodies made new five times. Beside it the same log only woken, so what it moves anyway is known.

**Still owed:** a save with a burning fire on it; the page of the pile fault (one in five wood piles) is another matter and not touched here.
