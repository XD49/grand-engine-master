# SLEEPER-1 step 3: the walk gate, 10 runs

Branch `survival/sleeper-1`. Seed 1, sleeper 1 (361 m north of the crash). Windowed, real keys and mouse, from the start line's switches. Nothing keeps the bot alive.

## Cons first

1. **No run brought the core home. 10 of 10 died.**
2. **At 20:00, the hour he wakes, the walk kills him.** He froze 189 m out, about 80 s after leaving the fire. So the gate sets the clock to 12:00. That is FORCED and written in every facts file.
3. **By day he still arrives almost frozen.** With the dead man's coat on, warmth goes 97 to 11 on the 230 s walk. At 08:00 and at 12:00 alike. Without the coat he froze 97 m short.
4. **The straight line to the sleeper crosses open water.** 24 m of it, up to 1.9 m deep, 173 to 197 m from the crash. He came out fully wet and froze. The Level Designer's sheet says ice there, no open water. The bot now walks the bank and crosses on ice 15 m to the west.
5. **The raid as set is not won by this bot.** 128 rounds (the rifle, one spare, one more from the nearest case). It kills 12 to 21. At thaw's end 27 to 40 machines are alive. The blast killed 0 to 8 of them.
6. **The patrol kills him while he carries wood.** The rifle is on his back then. Two runs.
7. The bot is a bot. It fells the tree before it lights the fire, it does not build walls, it needs 6 to 10 rounds a kill. Balance is the director's; this only shows where the loop breaks.
8. Only seed 1, only sleeper 1. Sleepers 2 and 3 have never been raided.

## The 10 runs (12:00 start, coat, one extra magazine)

| Run | End | Where |
|---|---|---|
| 1 | torn down in the raid | thaw 0.92, wave 6, 27 alive, rifle empty |
| 2 | torn down in the raid | thaw 0.81, wave 5, 23 alive, rifle empty |
| 3 | torn down in the raid | thaw 0.99, wave 7, 36 alive, rifle empty |
| 4 | froze | at the fire spot, wood just set down, fire not yet lit |
| 5 | froze | on the walk, 31 m short; stuck 9 times on a bank at (28, 170) |
| 6 | torn down by the patrol | carrying wood, 3 m from the sleeper |
| 7 | torn down by the patrol | just after picking the wood up |
| 8 | torn down in the raid | thaw 0.93, wave 6, 28 alive, rifle empty |
| 9 | torn down on the run home | core taken; 61 m from the sleeper, 40 alive |
| 10 | torn down in the raid | thaw 0.89, wave 6, 29 alive, rifle empty |

One line each: `reports/sleeper1/walk_runs.txt`. Full facts: `reports/sleeper1/walk/facts30walk_seed1_run1.txt` to `run10.txt`.

## What worked, by real keys

- F takes the axe. Hold F gives the coat (+3 C). A tap of F at the case gives a magazine.
- He walks to the sleeper: 401 m in 230 s, dry, over the ice.
- The axe from the bar and the left mouse fell a tree 27 m from the sleeper: 14 strikes, 43 s. It leaves 39 pieces.
- F takes the thin tree (2.1 m, 12.9 kg). He carries it 38 m and sets it on the fire spot. It burns there.
- Hold F at the core with the ice on takes nothing.
- One match (C) on the laid twigs lights the fire.
- The Watcher finds him 20 to 22 s after the fire is lit. The raid clock starts. The thaw takes 120 s.
- The last pulse is the blast. It blinds the Watcher.
- With the ice off, hold F takes the core. One row in the pack, seen on his back. New in this push.
- He dies carrying it: the core lies on the snow, the pack row is gone, the raid clock ends.

## Red gate lines

- Run 6 and 7: "5: he carries it to the sleeper's fire" (the patrol killed him on the way).
- cw24 seed 1: "the second lock lands 1.93 m from his feet" (from the last push; not traced).
- No other red line. The deaths are results, not red lines.

## Earlier single runs (kept)

| File in `reports/sleeper1/walk/` | What |
|---|---|
| `..._night_start.txt` | 20:00, no coat: froze 189 m out |
| `..._day_no_coat.txt` | 08:00, no coat: froze 97 m short |
| `..._coat_off_the_line.txt` | coat; the bot wandered 44 m east up a hill: froze (bot fault, fixed) |
| `..._through_the_river.txt` | coat, straight line: 1.9 m of open water, wet, froze |
| `..._first_whole_loop.txt` | 08:00: core taken, torn down at the sleeper, 40 alive |
| `..._no_magazine.txt` | 08:00, 88 rounds: torn down at thaw 0.79 |
| `..._0800_run1.txt` | burned standing 1 m from the fire (bot fault, fixed) |
| `..._0800_run2.txt` | froze carrying wood |

## Small things seen

- He sticks about 3 s in the felled tree's sticks when he walks in to pick a piece up. A jump frees him.
- The start has 3 matches in the pack already; the crewman's matches were not needed.
- The gate's editor hung once at start-up between runs. A wait for the lock file fixed it.

## Not done

- Art's four-step ice model: not started. The order said "for when the loop works". It does not yet.
- Holes are not loaded by the one world's save. Still on the save list.
- The start line at night was run once only.

## How to run

`Unity.exe -projectPath GrandEngine -executeMethod GE.Survival.CrashWatch.EditorTools.CwProbe.RunAndQuit -cw30 -cwSeed 1 -cwSleeper 1 -cwRun N` (windowed, no -batchmode). Options: `-cwNight` keeps 20:00, `-cwHour 8` sets another hour.
