# SLEEPER-1 step 3: the walk gate, 10 runs

Branch `survival/sleeper-1`. Seed 1, sleeper 1 (361 m north of the crash). Windowed, real keys and mouse, from the start line's switches. Nothing keeps the bot alive.

## Cons first

1. **No run brought the core home. 10 of 10 died.**
2. **At 20:00, the hour he wakes, the walk kills him.** He froze 189 m out, about 80 s after leaving the fire. That run had no coat; the night walk with the coat was not run. So the gate sets the clock to 12:00. That is FORCED and written in every facts file.
3. **By day he still arrives almost frozen.** With the dead man's coat on, warmth goes 97 to about 11 on the 230 s walk at 12:00 (10 to 12 over the runs). At 08:00 it was worse: 2, 5, 12 and 13. Without the coat he froze 97 m short. When the fire was lit his health was 23 to 37 and his warmth 0 to 6, in all six raids. So he enters every raid at about a third of his health.
4. **The straight line to the sleeper crosses open water.** 24 m of it, up to 1.9 m deep, 173 to 197 m from the crash. He came out fully wet and froze. The Level Designer's sheet is right: its way (field "way") bends west at the river, 19 m of ice and no open water. The water is on the straight line, 16 m off that way. My first wording blamed the sheet wrongly. The bot now crosses dry, 1 to 3 m from the sheet's way. The comment in Go30 that says the straight line was checked is wrong; it was not.
5. **The raid as set is not won by this bot.** 128 rounds at most (the rifle, one spare, one more from the nearest case). It kills 5 to 21 (run 2: 5 kills with 71 rounds). Only run 9 of the ten reached the thaw's end: 33 alive after the blast. The others died earlier with 23 to 36 alive. "27 to 40 alive at thaw's end" in my first wording was not measured. He fed the fire 0 times in every raid.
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
- In the ten runs, no other red line. The deaths are results, not red lines. The earlier single runs have red lines too: `first_whole_loop` has three and `0800_run2` has one. Two of those checks were reworded afterwards (wood "fed" became wood "burns where set down"; "the blast ends the clock" became "the blast blinds the Watcher, the clock is held").

## Earlier single runs (kept)

| File in `reports/sleeper1/walk/` | What |
|---|---|
| `..._night_start.txt` | 20:00, no coat: froze 189 m out |
| `..._day_no_coat.txt` | 08:00, no coat: froze 97 m short |
| `..._coat_off_the_line.txt` | coat; the bot wandered 44 m east up a hill: froze (bot fault, fixed) |
| `..._coat_on_the_line.txt` | coat, kept to the line, before the water rule: froze 106 m short of the sleeper (255 m from the crash) |
| `..._through_the_river.txt` | coat, straight line: 1.9 m of open water, wet, froze |
| `..._first_whole_loop.txt` | 08:00: core taken, torn down at the sleeper, 40 alive |
| `..._no_magazine.txt` | 08:00, 88 rounds: torn down at thaw 0.79 |
| `..._0800_run1.txt` | burned standing 1 m from the fire (bot fault, fixed) |
| `..._0800_run2.txt` | froze carrying wood |

## Small things seen

- Run 5 stuck on a bank about 26 m west of the sheet's way. It does not show that the sheet's way is blocked.
- The gate runs at a fixed 30 pictures a second (Time.captureFramerate).
- Stills 1 and 2 do not say that the clock was forced. On stills 3 and 4 the HUD text covers the words. Not fixed yet.

- He sticks about 3 s in the felled tree's sticks when he walks in to pick a piece up. A jump frees him.
- The start has 3 matches in the pack already; the crewman's matches were not needed.
- The gate's editor hung once at start-up between runs. A wait for the lock file fixed it.

## Not done

- Art's four-step ice model: not started. The order said "for when the loop works". It does not yet.
- Holes are not loaded by the one world's save. Still on the save list.
- The start line at night was run once only.

## How to run

`Unity.exe -projectPath GrandEngine -executeMethod GE.Survival.CrashWatch.EditorTools.CwProbe.RunAndQuit -cw30 -cwSeed 1 -cwSleeper 1 -cwRun N` (windowed, no -batchmode). Options: `-cwNight` keeps 20:00, `-cwHour 8` sets another hour.

---

# Step 3b: the Lead's and the Checker's points after the 10 runs (24 Dec, late)

## Cons first

1. **The bot did not live through the nine waves by shooting, and no core came home.** Unchanged. Run 11 (after the changes below) died to the patrol while carrying wood, the third such death in 11 runs.
2. **The second-lock fault was real, small, and in the game.** It is fixed in the gaze code, see below. Shown on 2 runs after the fix, not more.
3. **The 10.3 s line is a reading of the code.** The red run's log was overwritten.
4. **The start line has the Watcher's light ON.** The Lead had said off. The switch is in Coder 5's start file, not mine. I left it. See below.
5. Sleepers 2 and 3, other seeds, night: still not walked.
6. The EditMode tests were not run.
7. **The world after a refused seed is not proven whole.** On seed 12 the log shows the refusal and the Watcher built for seed 1. But the search probe that ran next stopped with an error: one find had no row. Not traced. The start line plays seed 1, so the first play never takes this path.

## What was forced, and what the bot could not do

| Part | Bot | Forced |
|---|---|---|
| Wake at the start line's switches | yes | the clock: 20:00 to 12:00 |
| Axe, coat, magazine, the wreck's matches | yes | nothing |
| Walk 400 m to the sleeper | 10 of 11 (1 froze, stuck on a bank) | nothing |
| Cut a tree near the sleeper | yes, every time he got there | nothing |
| Carry wood to the fire | 6 of 10 (3 killed by the patrol, 1 froze at the fire spot) | nothing |
| Light the fire with a match | yes, every time, 1 match | nothing |
| Live through the nine waves by shooting | **1 of 6**, and that one with 0 bites and the rifle empty | nothing |
| Take the core with the ice off | 1 of 6 (plus once at 08:00) | nothing |
| Walk it home | **0** | nothing |

Nothing keeps him alive, warm or armed. The only forced thing is the hour.

## The Lead's points

- **The start line turns the gaze on by itself.** Yes. `SleeperStart` throws four switches in memory: the one player, the crash world, the Watcher's light, the gaze. The walk gate uses the same call. Its line 8 is the gate: "the lit sleeper's beat brings the Watcher's raid (the raid clock ran)". Green in every run that lit the fire. Nothing on disk is set.
- **What the director sees at the start line:** gaze ON, light ON. Why: the start file has the light's switch in its list since Coder 5 wrote it. The light's code is watch-beam-1 at a189cec89. I cannot tell from here whether that is the light of the card 'watch-beam-light'. To have it off, one row leaves the list in `Loop/Editor/SleeperStart.cs` (Coder 5's file). Not done.
- **The wreck's two matches:** yes. The crewman in the hold gives 2 matches (hold F, 12 s). But he wakes with 3 in the pack already, so he has 5. The fire took 1 match every time, 7 s.
- **The red gaze line, 10.3 s:** the game counted 10.0 s. The probe read the clock in its own step, one frame after the game, and that frame was long. The limit is not widened. The probe now takes the time in the game's frame and prints both. 4 runs since: 10.0, 10.1, 10.0, 10.0.
- **The second lock, 1.93 m:** traced. On a long frame the light's narrowing onto him stopped one step short. The rest was then closed at the slow follow speed, 2.3 m/s. Run 2 of 5 showed it again (0.69 m off, frames of 234 ms). Fix in `WatchGaze/GazeRig.cs`: the narrowing ends on his feet. 5 runs before the fix: 5 green, one with the 0.69 m. 2 runs after: 0.00 m. The Checker's reading (a long frame) was right.
- **The ten bad seeds:** refused. Seeds 8, 12, 20, 21, 25, 26, 30, 35, 38, 40 make the world on seed 1 and say so in the log. Shown on seed 12 (`rerun/cw22_seed12_refused.txt`). In `CrashWatch/CrashWatchRig.cs`, so it holds for the start line and every other way in.
- **The Level Designer's way:** the bot crosses the creek on the ice at x 1 to 3, west of the open water, as the map says. The map's picture did not open here (a file pointer), so I went by its page.
- **The second gun:** off. The flag is `LoopGun.RifleOnly = true` in `CrashWatch/CrashWatchPatrol.cs`.

## Coder 4's fault: the patrol took the swarm's map

True, and fixed. With no raid on, my patrol put the swarm's map back round the crash. So a box built at the sleeper before the fire was lit was off the map. Now the map follows him: within 90 m of a sleeper it is round that sleeper, past 110 m it is the crash's again. Seen in the walk run's log ("he is at a sleeper, the swarm's map is round it").

Did it touch my cw29 result? No. In cw29 the fire is lit first, the patrol steps aside, and the map is the sleeper's (the line "the map is round the sleeper (0 m off)"). cw29 seed 1 is green before and after.

Side effect to watch: the patrol's machines now have a map at the sleeper before the raid. The patrol killed him there in runs 6, 7 and 11.

## Gates after these changes, seed 1

| Gate | Result |
|---|---|
| Compile | 0 errors |
| cw24 (gaze 1), 5 runs before the light fix | 5 PASS |
| cw24, 2 runs after | 2 PASS |
| cw24 with the new body (-onePlayer) | PASS |
| cw25 (gaze 2) | PASS twice |
| cw26 (field) | PASS |
| cw28 (rocks) | PASS |
| cw29 (sleepers), old body | PASS |
| cw29 with the new body | PASS |
| SleeperWorldGate (Coder 5's, windowed) | LOOPC GATE PASSED, 4 of 4 switches (`sleeper_world_gate_after_fixes.txt`) |
| cw22, cw29 after the light fix | not re-run |

Files: `reports/sleeper1/rerun/`.

## Notes from the Checker on step 3b (448dfdd73), said here, not yet changed in code

- The two runs after the gaze fix had no long frame (22 and 48 ms). So they do not show the fix. It is right by reading only.
- The fix has a side effect. When he steps back into the light after it lost him, the light now jumps onto him, up to 6 m in one frame. Before, it followed at 2.3 m/s. To be limited to a real narrowing.
- After midnight the patrol's walk-off goal is set once. A map change after that sets the goal to a fire again and nothing sends them off. A fault of my map change.
- `cw24_one.txt` and `cw29_one.txt` do not say which body was used. The logs do (the one player on).
- A refused seed is told only in the log, not on the screen.
- No code was changed for these: the director plays tonight and the editor is open.

## For the director's play (6c02b4dd0)

The start line begins at 12:00 (live switch `CrashWatchRig.DayStartHour`, 0 = the 20:00 wake). Seen once on the start line's gate. The ammo box at the sleeper is not in.

Limits of the noon start, read in the code by the Checker, not tried:

- Alt+R (a new start) brings back 20:00. The noon is set once per Play. It comes back only if he stops Play and uses the menu again.
- From noon to 19:00 is about 12 minutes of play. The light starts to fall about 10 minutes in. After a death the clock goes on.

Also from the Checker: the fire heals him in the raid. His health was 72 to 84 after 90 s in all six raids.
