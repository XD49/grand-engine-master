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
- **The gaze was Locked on the walk home, with short losses.** 35 of 36 of the 30 s lines read Locked. The exception is pk_s3 at 60 s, which reads Lost (corrected; my first text said every line).
  - The game's own WATCHGAZE lines show the losses on each walk home: pk_r1, pk_r2 and pk_r3 had 1 each; pk_s2 had 3; pk_s3 had 3, of which 2 relocked. Each time it went Lost, then Searching 5 s later, then Locked again about 3 s after that. *Read.*
  - Locked means the Watcher's light pool follows him (`GazeRig`, case Locked). With no machines alive it did nothing I could see: no bites, no fights, no new raid clock (`RAIDCLOCK ends` appears only at the end of the log). *Read from the logs; I did not test it with machines still alive.*

## Weak points

1. **The seed 1 walk home only just fits the warmth bar, because the last 90 m are deep loose snow** (warmth table and slow-walk trace below).
   - Warmth falls about 0.25 a second for the first 300 m. On the last stretch he walks at 0.65–0.70 m/s, so the same loss costs far more warmth per metre.
   - **My first guess, "the cold slows him", was wrong.** With health on, the legs slow only by health under `stumbleHealth` (`FireScene/ColdBody.cs`, about line 138), not by warmth. The trace shows the cold/health share at 1.00 all through the slow stretch, until health falls under 60.
   - **The cause** comes from a trace of every share `Move/MoveBody.cs:112` multiplies, once a second (run trace_s1, seed 1):
     - From footstep 80 of 104 (168 s after the core), the loose snow under him is **0.58 m** (0.20 m on the rest of the way). The snow share falls from 0.75 to **0.33**, and his speed from 2.6 to **0.65–0.70 m/s**.
     - In that snow he cannot run: run is refused when the snow is deep for his legs (`MoveRules.Ground`, line 93, `CanRun = ratio < runMaxRatio`). Sprint stays off even with 61–67 stamina.
     - Clean all through that stretch: slope 0–3°; wind share 1.00 (a 0.3–0.5 m/s tailwind); load 1.00 (0 kg); steering 1° off his footstep line; the view along the walk.
     - *Read.*
   - **When the snow came:** on the walk out he crossed the same ground (his footsteps are that path) at about 2.5 m/s. That is not possible at a 0.33 snow share, so the deep loose snow is newer than his walk out. Snowfall and drift both add loose snow (`Move/MovePack.cs`: "New snow falls as loose snow on top, so a path fades as it fills"). *Guessed: afternoon snowfall or drift by the wreck. I did not log the snow there on the walk out.*
   - **A player would meet the same.** It is the game's snow on the only path he knows, and the bot steers straight. Whether a way round the deep patch is shallower I did not test.
   - Seed 3: not traced. The Lead's note (0.6 m/s at warmth 45, then 3.0 at warmth 11) fits the same pattern of patches, but that is a guess.
2. **The night start kills on the walk out.** Warmth fell 100 → 47 in 30 s and 0 at 90 s, and he froze 142 m short of the sleeper. A player would die of the same, so per the brief I stopped there. Night sight was set to 30 m, a guess, since the game has no sight number. He met no machine on the way, so sight did not matter in this run.
3. **The pile logs that "would not come off" are a bot fault, not the game's** (trace below). The game never refused: in runs 5, 7 and pk_r1 the bot never pressed F.
   - It wants the nearest log by its middle and presses F only when the crosshair is on that log.
   - The game puts the crosshair on the log on top of the pile.
   - The two seed 3 runs ("set the split log down") are a different thing, also most likely the bot's aim.
4. **The breaker can only be killed while it is stunned or winding up** (the vent is open only then; the shell takes 8%). From the block it charges the sleeper, crashes, and stands stunned 2.5 s with the vent glowing; the bot shoots the vent then. The one death to a breaker came when the bot ignored it and stepped down (run 6).
5. **The wreck snags him on the way back in** (seat row and hull, 60 s lost in run 7). Retracing his own footprints from the wake spot fixed it.
6. **The game gives the player no raid-over sign.** `RaidClock.End()` (Swarm/RaidClock.cs:66) only writes the log, with no sound and nothing on screen. The bot leaves on quiet time and a look round. In all 5 runs it left when the truth was 0 alive, breaker dead and the table done, so it never left early.

7. **Two gaps in what the bot knows** (no rerun):
   - **`Sees30` has no facing check.** He "sees" all round, behind his back too. A clear line within 150 m counts in any direction. A player sees about the front half; he turns to sounds.
   - **`Pick30` steers round machines by their place, with no sight check** (the `shy` part, CwProbeWalk.cs about line 102). **In these runs it was not in use:** every `-cwHome` walk calls Go30 with `shy` off. That covers the walk out with the patrol of 3 alive, the climb, the core and the walk home. Only plain cw30's run home (line 708) has it on, and `-cwHome` never reaches that line. *Read.* Pick30's other costs (water, a bank, a rock or hull within 6 m) are things he sees in front of him.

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

## The slow last stretch (trace_s1, seed 1, run 21, the same run as pk_r1)

One windowed run with a once-a-second read-out of what `MoveBody.cs:112` multiplies; it also printed the pile trace below. Result: HOME, 363 m in 272 s, warmth 0, health 15. The warmth table matches pk_r1 within 1 point. A few lines:

| s after the core | footstep | speed m/s | snow share (loose m) | wind | load | slope | cold/health share | run | stamina / top | warmth | health |
|---|---|---|---|---|---|---|---|---|---|---|---|
| 150 | 72 of 104 | 1.65 | 0.75 (0.20) | 1.00 | 1.00 | 0° | 1.00 | no (stamina low) | 14/87 | 33 | 100 |
| 166 | 80 | 2.65 | 0.75 (0.20) | 1.00 | 1.00 | -1° | 1.00 | yes | 19/80 | 25 | 100 |
| 168 | 80 | 0.83 | **0.33 (0.58)** | 1.00 | 1.00 | -1° | 1.00 | no | 16/80 | 25 | 100 |
| 180 | 82 | 0.70 | 0.33 (0.58) | 1.00 | 1.00 | 0° | 1.00 | no | 37/75 | 19 | 100 |
| 195 | 86 | 0.68 | 0.33 (0.58) | 1.00 | 1.00 | 1° | 1.00 | **no, with 67 stamina** | 67/67 | 9 | 100 |
| 207 | 88 | 0.67 | 0.33 (0.58) | 1.00 | 1.00 | 2° | 1.00 | no | 60/60 | 0 | 100 |
| 230 | 92 | 0.65 | 0.33 (0.58) | 1.00 | 1.00 | 3° | 1.00 | no | 60/60 | 0 | 73 |
| 243 | 94 | 0.44 | 0.33 (0.58) | 1.00 | 1.00 | 3° | **0.68** (health under 60) | no | 60/60 | 0 | 56 |

The full read-out is the `SLOW` lines in `traces/trace_s1_seed1.txt`.

## The pile logs: what F met and what the game answered (trace_s1, `-cwPileTrace`, a test-only switch)

**Case 1: "could not take" (runs 5, 7 and pk_r1).** *Read from the trace and WoodFireRig.cs:*
- In trace_s1 the third log the bot wanted, #819, lay **under #823**: the same place on the map, 0.19 m lower.
  - From sides 0, 180 and 60 the crosshair was on #823 (a direct hit, 0.84–0.99 m from him). The bot does not press F unless the crosshair is on the log it chose, so it moved on.
  - From side -60 the crosshair reached #819; F took it, and it went on the fire.
- The game's pick (`WoodFireRig.cs`, about lines 300–318): of the pieces within reach, the crosshair goes to the one nearest the view line, and a piece the line meets before the ground wins outright. So on a pile it is the top log.
- In pk_r1, runs 5 and 7, the crosshair was on "split log 0.4 m" from all 6 sides: another 0.44 m split log, the same kind. *Guessed:* the same case, the wanted log under another one from every side the bot tried.
- **F was never pressed, so the game never refused.** A player takes the log the crosshair is on. This is a bot fault: it chooses a log by its middle's distance, not by what it can reach with the crosshair.
- A test press of F on the crosshair's piece was built for this case (side -120 only), but the case did not come up at side -120 in this run, so the game's answer to F there is not in the log.

**Case 2: "set the split log down" (both seed 3 runs).** *Read:*
- With a log in the arms, Q lays it on the fire only if the crosshair's point on the ground is within `feedReachM` 1.6 m of a burning fire (`FireScene/WoodFireHold.cs` lines 71–75 and 171). The crash scene's own rule must also agree: hot wood within `feedOnM` of the piece (`CrashWatchRig.cs:505`).
- In trace_s1 all three feeds worked. He stood 1.58–1.63 m from the fire's middle and looked 15 cm above it, so the crosshair met the ground 2.25–2.59 m from him, 0.63–1.03 m past the middle. The game said "the split log on the fire".
- *Guessed for seed 3:* the same look from the same distance carried the crosshair's point past the 1.6 m reach, for example where the ground falls away behind the fire. The log then lay 1.6–1.8 m from the fire. A bot fault (where it aims), not the game's.

**Coder 3's case, "F takes a piece of the felled tree"** (cw30base_w, plain cw30, read from that log):
- Side 0: the crosshair was on nothing.
- Side 180: the crosshair was on a 0.7 m stick.
- Side 60: F reached the "thin tree", and the game answered `'the thin tree is out of reach (2.6 m): step up to it'`.
- That answer is the game's rule for a heavy log taken in the arms: it is taken only where the crosshair meets it, within `logReachM` of the body (`WoodFireRig.Take`, FIX-PLAY 3).
- So there the game did answer F, unlike on the pile. *Guessed:* the bot stood 1 m from the piece's middle, but on a long trunk the crosshair met it 2.6 m away.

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
| trace_s1 | 1 | players-only + trace read-outs (outside the 3 of 3) | HOME | 363 m in 272 s | warmth 0, health 15; the slow-walk and pile traces |
| pk_night | 1 | players-only, **night start (outside the 3 of 3)** | dead | the walk out, 219 m from the crash, froze | warmth 100 → 0 in 90 s |

In every players-only run the look round found nothing after 26 s quiet. Each time the truth was 0 alive, the breaker dead and the raid table done.

## Traces

`traces/<run>.txt` holds the gate lines (CWPROBE) and the game's one-line events (BREAKER, RAIDCLOCK, SLEEPER, WOODFIRE). Stack traces, repeated prompts and file paths are removed, and the traces were scanned for personal details.

## How to run

```
Unity.exe -projectPath GrandEngine -executeMethod GE.Survival.CrashWatch.EditorTools.CwProbe.RunAndQuit -cw30 -cwHome -cwSeed 1 -cwRun 1
```
Run it **windowed** (no -batchmode). `-cwNight` keeps the game's own start hour. `-cwFellFirst` restores the old order, tree before fire.
