# FOREST-SIGHT-1: in the forest a patrol machine sees less far

Switch `patrol.forest_sight`, OFF. Rows `patrol.sight_forest_day_m` 20 and `patrol.sight_forest_night_m` 10 in `numbers.csv` (the director's numbers, 31 Dec).

With the switch on, a patrol machine sees him from 20 m by day and 10 m at night or in fog **while he stands in the forest**. Outside it stays 35 m and 18 m. The machine's lamp (light and ray) reaches 10 m in place of 18 m then. Both sight rules follow it: today's, and the one behind `crash.patrol_search`. What the forest is comes from the one call `TerrainGen.InForest`.

## How far it sees him (m), measured in the forest, switch off -> on

| | today's rule | the rule behind `crash.patrol_search` |
|---|---|---|
| day | 35 -> 20 | 35 -> 20 |
| night or fog | 18 -> 10 | 18 -> 10 |
| night, while it attacks | 18 -> 10 | 27 -> 15 |
| night, he is lit by a fire or his own light | (by a fire: 28 -> 20) | 30 -> 30 |
| day, he is lit by a fire or his own light | (by a fire: 45 -> 30) | 35 -> 20 |
| lit, and it attacks | (as above) | 35 -> 30 |

Outside the forest every number is the same with the switch off and on.

## Proven (seed 1, on trunk 3fca8042c)

- **Unit tests:** 105 of 105.
- **The rules** (`check_rules.txt`): in the forest and outside, by day, at night and in fog, switch off and on: 12 cases, 27,072 questions each, to both rules. None differs from the rule written out by hand. Off is the rule as it stood before.
- **A run** (`check_run.txt`), at night, no fire, today's rule. A machine attacks him 4 m outside the forest and he runs straight in at 3.48 m/s.

| | switch off | switch on |
|---|---|---|
| last saw him | 17.6 m off, in the forest | 14.1 m off, still outside |
| lost him, after it last saw him | 10.0 s | 10.0 s |
| lost him, after he started to run | 13.8 s | 11.1 s |

- **The same run with the second rule** (`crash.patrol_search` on), switch off -> on:

| | night, seed 1 | day, seed 1 | night, seed 4 |
|---|---|---|---|
| farthest it saw him in the forest | 26.8 -> 14.8 m | 25.7 -> 14.8 m | 26.4 -> 14.9 m |
| last saw him, after he started to run | 11.3 -> 4.1 s | 11.6 -> 3.9 s | 9.0 -> 2.4 s |
| lost him, after he started to run | 21.3 -> 14.1 s | 21.6 -> 13.9 s | 19.0 -> 12.4 s |

  It always lost him 10.0 s after it last saw him. By day the trees hid him at 15 to 26 m, before the 20 m or 35 m limit was reached. Files: `check_run_second_night.txt`, `check_run_second_day.txt`, `check_run_second_night_seed4.txt`.
- No error in the log and no refused sheet in any run.

## Not proven

- Today's rule was run at night on seed 1 only. The second rule was not run by day on another seed, nor in fog.
- By day the trees decided in the run, so the 20 m itself was only met in the rules check.
- In the run he is carried in a straight line, so no tree slows him.
- The whole gate has not run on this branch.

## Known and left

- The lane of felled trees at the wreck counts as forest.
- By a fire in daylight the two rules differ, as they did before.
- With the second rule, a lit man under attack in the forest is seen from 30 m in place of 35 m (Coder 3 was told).

## What the director should look at

Switch on, be found by a patrol by day at the forest edge, run in: does he lose them as early as he wants? The two rows above are the numbers to turn.

## For the review

The game's part is `CrashWatchOwnJob.cs`, `CrashWatchPatrolSearch.cs`, `CrashWatchSettings.cs`, `CrashWatchSheet.cs`, the two rows and the entry in `SWITCHES.md` (commit `acc1bbbb4`). The check is `Place/Editor/PatrolSightCheck.cs`. The branch carries `office/place-2-forest`, because the check lives in its folder.
