# OFFICE-COREHOME-1: bringing a core home

Base: survival/sleeper-1 @ 70c76666c050ea97abdff46acb9d6d44763a346a. This branch holds test code only (CwProbeWalk.cs, the `-cwHome` mode of the walk gate cw30). There is no game code and no game number changed.
Every run is windowed with graphics, real keys and mouse only, sleeper 1.
**These runs are on the build before the swarm can pile up and climb the sleeper** (that is being built by another coder). On this build the top of the block is safe.

## Result

**On the players-only code the core came home in 5 of 5 daytime runs: seed 1 three of three, seed 2 and seed 3 once each.** Before this job the count was 0 of 11.
The night run on seed 1 (outside the 3 of 3) froze on the walk out.

The earlier wins (runs 9, 10, 11 and the first seed 2 and seed 3 runs, commit 2266063e8) count as **"home, with hidden knowledge of the count"**. That bot decided to leave the block on the alive count, the raid table and a breaker search that did not need sight. They are listed below but do not count.

## Up front

- **He gets home frozen on seed 1.** All three players-only wins arrived at **warmth 0**, with **health 29, 24 and 27**. Seed 3 arrived at warmth 0 and health 99, seed 2 at warmth 49 and health 100. Runs 7 and 8 (older code) froze 18 m and 7 m short of the crash.
- **0 bites on top of the block in every raid** (5 of 5 players-only runs, and every earlier run that reached the top). He spent 144 to 179 s up there each time and his health never dropped there. Run pk_r2 took 1 bite on the ground before he climbed. **Nothing could hurt him on top on this build, so a won raid says little about how hard the raid is.**
- **Rounds:** 223 to 265 fired in all per run, and he finished with 41+6 or 45+6. The sleeper's box was empty at the end in 4 of 5 runs (1 magazine left in pk_r3). Run 9 (hidden knowledge) ended 27+5 with the box empty.
- **The clock is forced to noon.** The gate's own line, "FORCED: the clock set from 20:00 to 12:00", is not a key press, so the first night is not tested by the 3 of 3. The one night run (seed 1, the game's real 20:04 start) froze 111 s into the walk out.
- **The gaze read Locked on the whole walk home**, every 30 s line of every run. Locked means the Watcher's light pool follows him (`GazeRig`, case Locked). With no machines alive it did nothing I could see: no bites, no fights, no new raid clock (`RAIDCLOCK ends` appears only at the end of the log). *Read from the logs; I did not test it with machines still alive.*

## Weak points

1. **The seed 1 walk home only just fits the warmth bar** (table below). Warmth falls about 0.25 a second for the first 300 m. Then it falls 26 → 0 in about 65 s, and speed drops to 0.7 m/s with stamina stuck at 60. Seed 3 shows the same fall at 300 m, also after about 18:15 on the clock.
   - *Read:* warmth loss is `zeroK × the felt temperature` (`Fire/Cold.cs`). Low warmth lowers the top of the stamina bar to 60% (`MoveSettings.topByWarmth`).
   - *Guessed:* the evening air turns colder, and the cold slows him. I did not read the hourly temperature curve.
   - A player taking the same route will meet the same.
2. **The night start kills on the walk out.** Warmth fell 100 → 47 in 30 s and 0 at 90 s, and he froze 142 m short of the sleeper. A player would die of the same, so per the brief I stopped there. Night sight was set to 30 m, a guess, since the game has no sight number. He met no machine on the way, so sight did not matter in this run.
3. **The sleeper's pile logs are not reliable.** Sometimes F takes nothing although the crosshair is on a split log at 0.4 m (runs 5 and 7, the seed 3 runs, pk_r1). Other runs took 3 or 4 from the same pile. The bot gives up after one failed take. Not looked into: game code.
4. **The breaker can only be killed while it is stunned or winding up** (the vent is open only then; the shell takes 8%). From the block it charges the sleeper, crashes, and stands stunned 2.5 s with the vent glowing; the bot shoots the vent then. The one death to a breaker came when the bot ignored it and stepped down (run 6).
5. **The wreck snags him on the way back in** (seat row and hull, 60 s lost in run 7). Retracing his own footprints from the wake spot fixed it.
6. **The game gives the player no raid-over sign.** `RaidClock.End()` (Swarm/RaidClock.cs:66) only writes the log, with no sound and nothing on screen. The bot leaves on quiet time and a look round. In all 5 runs it left when the truth was 0 alive, breaker dead and the table done, so it never left early.

## What the bot knows, and why a player knows it

| Used | A player knows this because... |
|---|---|
| A machine to shoot or fight | **He sees it:** a clear line from his eye, nothing solid between (raycast; other machines' bodies and his own do not block), within 150 m by day (30 m at night, a guess). **Or he hears it:** within 8 m, its steps and bites. He never fires at a machine he cannot see. |
| The breaker and its open vent | It is a 3 m machine he can see (same sight rule). The vent glows and the wind-up whines (`Glow`, `Whine`: "seen", "heard" in SwarmBreaker.cs). |
| Leaving the block for the core | No machine or breaker seen or heard for 20 s, then a look round in 8 headings from the top that finds none. He does not use the alive count, the raid table or the clock, because the game shows none of these to the player. |
| The ice is off the core | He sees it melt; the blast and the core prompt follow. |
| The ammunition box | It stands 1 m from the block, in plain sight. He takes magazines by standing near it, as the game gives them. |
| The log pile | It lies beside the fire, in plain sight. |
| His warmth, health, ammunition and stamina | The HUD. |
| The way home | **His own footprints** (`Core/SnowPrints.cs` draws them in the snow, ANIM-1), and his memory of the way he came. The path is recorded every 4 m from the wake spot and walked in reverse, cutting to the furthest point ahead within 12 m. |
| Where the sleeper is | The same as cw30 (unchanged): the walk gate's route to sleeper 1. |

Still in the code (step 9): the clearing loop also stops if he has no rifle rounds and the box is empty (`box.Rifle`). A player sees the box, but not an exact count. It never fired in these runs.

## Warmth on the walk home (players-only runs)

Each cell: warmth / health / seconds since the core / speed m/s, at every 50 m walked.

| m walked | pk_r1 seed 1 | pk_r2 seed 1 | pk_r3 seed 1 | pk_s2 seed 2 | pk_s3 seed 3 |
|---|---|---|---|---|---|
| 0 | 99 / 100 / 0 / 1.0 | 99 / 100 / 0 / 1.0 | 99 / 100 / 0 / 1.0 | 100 / 100 / 0 / 1.0 | 99 / 100 / 0 / 1.0 |
| 50 | 84 / 100 / 33 / 2.1 | 84 / 100 / 33 / 2.1 | 84 / 100 / 33 / 2.0 | 96 / 100 / 24 / 2.8 | 91 / 100 / 25 / 2.6 |
| 100 | 66 / 100 / 72 / 3.0 | 65 / 100 / 72 / 3.0 | 66 / 100 / 71 / 3.0 | 90 / 100 / 42 / 2.9 | 82 / 100 / 48 / 1.5 |
| 150 | 59 / 100 / 90 / 1.9 | 59 / 100 / 91 / 1.9 | 59 / 100 / 90 / 1.9 | 84 / 100 / 60 / 2.9 | 74 / 100 / 67 / 4.0 |
| 200 | 52 / 100 / 112 / 2.4 | 51 / 100 / 112 / 1.7 | 51 / 100 / 112 / 2.0 | 77 / 100 / 82 / 2.9 | 67 / 100 / 87 / 1.8 |
| 250 | 39 / 100 / 139 / 1.6 | 39 / 100 / 139 / 1.6 | 38 / 100 / 139 / 2.6 | 70 / 100 / 105 / 2.9 | 59 / 100 / 110 / 1.9 |
| 300 | 26 / 100 / 164 / 1.7 | 26 / 100 / 164 / 1.7 | 26 / 100 / 164 / 1.7 | 62 / 100 / 130 / 1.4 | 40 / 100 / 161 / 0.7 |
| 350 | 0 / 79 / 229 / 0.7 | 0 / 76 / 230 / 0.7 | 0 / 75 / 230 / 0.7 | 52 / 100 / 163 / 1.1 | 11 / 100 / 219 / 3.0 |
| home | 0 / 29 / 266 s | 0 / 24 / 268 s | 0 / 27 / 266 s | 49 / 100 / 171 s | 0 / 99 / 235 s |

## Part 1: why no bot brought a core home (cw30, seed 1, windowed)

`traces/cw30base_w_seed1.txt`:
- At the crash: axe (first try, 1.1 m), coat, matches and the case magazine, all taken. *Read.*
- The walk: 401 m in 229 s, dry over the ice, warmth 96 to 11, no fights. *Read.*
- The tree: felled 27 m from the sleeper in 43 s. *Read.*
- **The death:** carrying wood, 32 m from the sleeper, about 5 minutes in. The cause was **machines: the 3-machine patrol** (nearest 3.0 m). *Read.*
  - The bot does not fight while carrying, and it was at warmth ~11 with no fire lit. *Read.*
  - *Guessed:* the same pattern as the earlier runs. Felling and carrying before the fire lets the patrol find him cold on the ground with his hands full.

The axe failing 3 times and the 16.8 m to the matches in my first note came from **batchmode runs (void)**. There the virtual mouse does not turn the camera, so the bot could not steer. Windowed, neither happens. Neither is a game fault.

## Every run

| Run | Seed | Code | Result | Where / of what | Notes |
|---|---|---|---|---|---|
| cw30base | 1 | plain cw30, **batchmode (void)** | dead | at the crash, patrol | the camera did not turn |
| home_r1 | 1 | -cwHome, **batchmode (void)** | dead | at the crash, patrol | same |
| home_r2 | 1 | tree first, rifle held down | dead | walk home, 4 m out, machines (20 alive) | 0 bites on top; ran out of rounds (395 for 27 kills) |
| home_r3 | 1 | + bursts | dead | lighting the fire, froze | felled and carried first at warmth ~10 |
| home_r4 | 1 | + fire first | dead | walk home, 190 m out, froze | 2 bites; walked into water |
| home_r5 | 1 | + footsteps home | dead | feeding the fire, machines | stuck pile log while the first wave came |
| home_r6 | 1 | + short pile feed | dead | walk home, 27 m out, breaker | ignored its open vent, stepped down with it alive |
| home_r7 | 1 | + breaker vent | dead | 18 m from the crash, froze | snagged on the wreck 60 s |
| home_r8 | 1 | + footsteps from the wake spot | dead | 7 m from the crash, froze | zig-zag through the search path |
| home_r9 | 1 | hidden knowledge | home, **with hidden knowledge of the count** | 363 m in 260 s | warmth 0, health 61; 0 bites on top |
| home_r10 | 1 | hidden knowledge | home, **with hidden knowledge of the count** | 362 m in 256 s | warmth 0, health 71 |
| home_r11 | 1 | hidden knowledge | home, **with hidden knowledge of the count** | 362 m in 258 s | warmth 0, health 51 |
| home_s2_r1 | 2 | hidden knowledge | home, **with hidden knowledge of the count** | 352 m in 172 s | warmth 49, health 100 |
| home_s3_r1 | 3 | hidden knowledge | home, **with hidden knowledge of the count** | 390 m in 237 s | warmth 8, health 100 |
| cw30base_w | 1 | plain cw30, windowed | dead | carrying wood, 32 m from the sleeper, patrol | Part 1 |
| **pk_r1** | 1 | **players-only** | **HOME** | 363 m in 266 s | warmth 0, health 29; 155 s on top, 0 bites; 262 rounds, 41+6 left |
| **pk_r2** | 1 | **players-only** | **HOME** | 363 m in 268 s | warmth 0, health 24; 163 s on top, 0 bites (1 on the ground before); 246 rounds, 45+6 left |
| **pk_r3** | 1 | **players-only** | **HOME** | 361 m in 266 s | warmth 0, health 27; 177 s on top, 0 bites; 223 rounds, 45+6 left |
| **pk_s2** | 2 | **players-only** | **HOME** | 352 m in 171 s | warmth 49, health 100; 144 s on top, 0 bites; 265 rounds, 41+6 left |
| **pk_s3** | 3 | **players-only** | **HOME** | 389 m in 235 s | warmth 0, health 99; 179 s on top, 0 bites; 265 rounds, 45+6 left |
| pk_night | 1 | players-only, **night start (outside the 3 of 3)** | dead | the walk out, 219 m from the crash, froze | warmth 100 → 0 in 90 s |

In every players-only run the look round found nothing after 26 s quiet. Each time the truth was 0 alive, the breaker dead and the raid table done.

## Traces

`traces/<run>.txt` holds the gate lines (CWPROBE) and the game's one-line events (BREAKER, RAIDCLOCK, SLEEPER, WOODFIRE). Stack traces, repeated prompts and file paths are removed, and the traces were scanned for personal details.

## How to run

```
Unity.exe -projectPath GrandEngine -executeMethod GE.Survival.CrashWatch.EditorTools.CwProbe.RunAndQuit -cw30 -cwHome -cwSeed 1 -cwRun 1
```
Run it **windowed** (no -batchmode). `-cwNight` keeps the game's own start hour. `-cwFellFirst` restores the old order, tree before fire.
