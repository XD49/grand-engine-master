# OFFICE-COREHOME-1: bringing a core home

**These runs are bug checks. They say nothing about whether the cold is fair; the director judges that by playing.**

Base: survival/sleeper-1 @ 70c76666c050ea97abdff46acb9d6d44763a346a. This branch holds test code only (CwProbeWalk.cs, the `-cwHome` mode of the walk gate cw30). There is no game code and no game number changed.
Every run is windowed with graphics, real keys and mouse only, sleeper 1.
**These runs are on the build before the swarm can pile up and climb the sleeper** (that is being built by another coder). On this build the top of the block is safe.

## Result

**On the players-only code the core came home in 5 of 5 daytime runs: seed 1 three of three, seed 2 and seed 3 once each.** Before this job the count was 0 of 11.
The night run on seed 1 (outside the 3 of 3) froze on the walk out. **The night run that waits in the hull (Lead 12-25, run hullnight 9) got home with the core**: he kept the hull fire going from 22:15, saw first light at 06:41, left at warmth 100 and came home at warmth 0, health 99. See "The night in the hull".

The earlier wins (runs 9, 10, 11 and the first seed 2 and seed 3 runs, commit 2266063e8) count as **"home, with hidden knowledge of the count"**. That bot decided to leave the block on the alive count, the raid table and a breaker search that did not need sight. They are listed below but do not count.

## Up front

- **He gets home frozen on seed 1.** All three players-only wins arrived at **warmth 0**, with **health 29, 24 and 27**. Seed 3 arrived at warmth 0 and health 99, seed 2 at warmth 49 and health 100. Runs 7 and 8 (older code) froze 18 m and 7 m short of the crash. **These numbers are affected by a game fault:** the snow his feet read on the last stretch was wrong (0.58 m against 0.20 m; see "The 0.58 m snow" below, found and fixed in office/snow-reload-1).
- **0 bites on top of the block in every raid** (5 of 5 players-only runs, and every earlier run that reached the top). He spent 144 to 179 s up there each time and his health never dropped there. Run pk_r2 took 1 bite on the ground before he climbed. **Nothing could hurt him on top on this build, so a won raid says little about how hard the raid is.**
- **He kills every machine before he takes the core.** In all five runs he stays on the block 62 to 69 s after the ice is off, until 87 of 87 are dead, then walks home with 0 alive. The approved end, "take the core and run" with machines still about, **is not tested** here (Checker, 12-25). *Read: "cleared in 68/69/68/66/62 s ... killed 87".*
- **He wears only the wreck's coat (+3 warmer).** No made clothes. So these runs show the cold for a man in the coat alone; the game's made clothes are warmer (+6 by the Checker's reading, which I did not look up).
- **The ice melted with almost no feeding.** Logs fed from the pile: pk_r1 1, pk_r2 1, pk_r3 1, pk_s2 4, pk_s3 **0** (one try failed). On seed 3 the ice was off after 123 s on the block with no log fed by him, the game's own fire alone. *Read: "fed N logs from the pile".*
- **Rounds:** 223 to 265 fired in all per run, and he finished with 41+6 or 45+6. The sleeper's box was empty at the end in 4 of 5 runs (1 magazine left in pk_r3). Run 9 (hidden knowledge) ended 27+5 with the box empty.
- **The clock is forced to noon.** The gate's own line, "FORCED: the clock set from 20:00 to 12:00", is not a key press, so the first night is not tested by the 3 of 3. The one night run (seed 1, the game's real 20:04 start) froze 111 s into the walk out.
- **The gaze was Locked on the walk home, with short losses.** 35 of 36 of the 30 s lines read Locked. The exception is pk_s3 at 60 s, which reads Lost (corrected; my first text said every line).
  - The game's own WATCHGAZE lines show the losses on each walk home: pk_r1, pk_r2 and pk_r3 had 1 each; pk_s2 had 3; pk_s3 had 3, of which 2 relocked before he was home. The usual course was Lost, then Searching 5 s later, then Locked about 3 s after that; pk_s2's third loss relocked straight from Lost in 0.27 s. *Read from the full logs; the pushed pk traces did not hold these lines, so they are now added at the end of each `traces/pk_*.txt` (Checker, 12-25).*
  - Locked means the Watcher's light pool follows him (`GazeRig`, case Locked). With no machines alive it did nothing I could see: no bites, no fights, no new raid clock (`RAIDCLOCK ends` appears only at the end of the log). *Read from the logs; I did not test it with machines still alive.*

## Weak points

1. **The seed 1 walk home only just fits the warmth bar, because the last 90 m are deep loose snow** (warmth table and slow-walk trace below).
   - Warmth falls about **0.45 a second** for the first 300 m on seed 1 (99 to 26 in 164 s; seed 3 0.37, seed 2 0.29; corrected, my first text said 0.25). On the last stretch the loss is **faster still, about 0.67 a second** (trace_s1: warmth 25 at 170 s, 5 at 200 s), and he walks at 0.65–0.70 m/s. **So two things cost him on seed 1: the deep snow, and a faster warmth loss on that stretch** (corrected, my first text said "the same loss"). Why the loss is faster there I did not trace: it is 19:00–19:55 by then, late in the day.
   - **My first guess, "the cold slows him", was wrong.** With health on, the legs slow only by health under `stumbleHealth` (`FireScene/ColdBody.cs`, about line 138), not by warmth. The trace shows the cold/health share at 1.00 all through the slow stretch, until health falls under 60.
   - **The cause** comes from a trace of every share `Move/MoveBody.cs:112` multiplies, once a second (run trace_s1, seed 1):
     - From footstep 80 of 104 (168 s after the core), the loose snow under him is **0.58 m** (0.20 m on the rest of the way). The snow share falls from 0.75 to **0.33**, and his speed from 2.6 to **0.65–0.70 m/s**.
     - In that snow he cannot run: run is refused when the snow is deep for his legs (`MoveRules.Ground`, line 93, `CanRun = ratio < runMaxRatio`). Sprint stays off even with 61–67 stamina.
     - Clean all through that stretch: slope 0–3°; wind share 1.00 (a 0.3–0.5 m/s tailwind); load 1.00 (0 kg); steering 1° off his footstep line; the view along the walk.
     - *Read.*
   - **Where the snow comes from (traced 12-25, section "The 0.58 m snow" below): it is no snowfall.** The snow on the ground never changes there. What the feet read jumps from 0.20 to 0.58 m when that ground comes back into the ground window on the way home. *Corrected: my first guess, afternoon snowfall or drift, was wrong.*
   - **A player would meet the same.** It is the game's snow on the only path he knows, and the bot steers straight. Whether a way round the deep patch is shallower I did not test.
   - Seed 3: not traced. The Lead's note (0.6 m/s at warmth 45, then 3.0 at warmth 11) fits the same pattern of patches, but that is a guess.
2. **The night start kills on the walk out.** Warmth fell 100 → 47 in 30 s and was 0 by 74 s (corrected, my first text said 90 s), and he froze 142 m short of the sleeper. A player would die of the same, so per the brief I stopped there. Night sight was set to 30 m, a guess, since the game has no sight number. He met no machine on the way, so sight did not matter in this run.
3. **The pile logs that "would not come off" are a bot fault, not the game's** (trace below). The game never refused: in runs 5, 7 and pk_r1 the bot never pressed F.
   - It wants the nearest log by its middle and presses F only when the crosshair is on that log.
   - The game puts the crosshair on the log on top of the pile.
   - The two seed 3 runs ("set the split log down") are a different thing, also most likely the bot's aim.
4. **The breaker can only be killed while it is stunned or winding up** (the vent is open only then; the shell takes 8%). From the block it charges the sleeper, crashes, and stands stunned 2.5 s with the vent glowing; the bot shoots the vent then. The one death to a breaker came when the bot ignored it and stepped down (run 6).
5. **The wreck snags him on the way back in** (seat row and hull, 60 s lost in run 7). Retracing his stored way from the wake spot fixed it.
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
| The way home | **The way he came, from memory:** the bot follows the points it stored on the walk out, not prints it sees. A player could follow his own footprints (`Core/SnowPrints.cs` draws them, ANIM-1); **whether they still show under the 0.58 m of new loose snow on the last stretch was not looked at** (Checker, 12-25). The path is recorded every 4 m from the wake spot and walked in reverse, cutting to the furthest point ahead within 12 m. |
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

## The 0.58 m snow: a jump at a window move (Lead 12-25, `-cwSnowTrace`, print only)

Three runs on seed 1 at noon: `snowtrace` and `snowtrace2` on 70c76666c, and `snowtrace_eb6` on survival/sleeper-1 @ eb6c80a9f (Coder 3's newer build, with its SnowRig change). All three had the same test code. The results: HOME (363 m in 268 s, health 29); froze 29 m from the crash on the way home; HOME (363 m in 265 s, health 30).

**Verdict: a jump at a window move, most likely a game fault.** It was not a slow rise (weather), and the snow was not there from the start. **It still happens on eb6c80a9f.**

What was printed:
- loose, packed and total snow every 10 s at fixed points on his way out (crumbs 9, 15 and 21, which became footsteps 94, 88 and 82 of 104 on the way home; crumb 43, footstep 60, as the control), with what the feet read there (`MoveBody.LooseUnder`) and the ground grid point's loose snow and snow pressed by walking;
- a line at each ground window move (`GroundData.Shifted`);
- a 3 m map of loose snow and ground height within 250 m of the crash, compared with the start every 10 s;
- the rock colliders near the crash;
- the SLOW shares once a second on the walk out (SLOWOUT).

What it shows (snowtrace_eb6). All three runs are seed 1. "Pressed by walking" was printed in snowtrace_eb6 only; what the feet read at the points was printed in two of the three; the first run shows the jump only by its slow-walk lines:

| when | footstep 82 (crumb 21): grid loose / packed / total | grid point pressed by walking | the feet read | fine prints |
|---|---|---|---|---|
| laid on the walk out, 50 s | 0.09 / 0.19 / 0.28 | 0.044 | **0.20** | not trodden |
| 230 s, before the window took it out | 0.09 / 0.19 / 0.28 | 0.044 | 0.20 | not trodden |
| 240 to 540 s | outside the window | | | |
| 550 s, after window move 6 brought it back | 0.09 / 0.19 / 0.28 | **0.194** | **0.58** | not trodden |
| to home | the same | 0.194 | 0.58 | not trodden |

- **Control, footstep 60** (crumb 43, 144 m out; never outside the window): 0.044 pressed and 0.20 read, all trip.
- **The whole way out:** 0 crumbs read 0.45 m or more until window move 6 (on the way home, 258 m from the crash). 1 s after it, crumbs 3 to 23 (16 of them) read 0.58 m and stay so. They are the ground that window moves 4 and 5 had taken out.
- **Why 0.58:** where the fine prints say the ground is not trodden, `LooseUnder` (`Move/MoveBody.cs`, about line 221) reads the snow "as if no trail were there": loose + pressed by walking / density (0.4). Before: 0.09 + 0.044 / 0.4 = 0.20. After: 0.09 + 0.194 / 0.4 = 0.58.
- So the grid's snow does not change, but its "pressed by walking" share grows by 0.15 m when the page comes back. *Corrected: my guess here (the page store counts the crust as pressed snow) was wrong.* The page stores the packed snow and puts it back correctly. What is lost is the separate record of the born crust (`packedGen`, 0.150 m before, 0 after), so all the packed snow counts as his own pressing. Why it is lost was found later: the page refill gave dry points on a page with any water a snow share of 0 (office/snow-reload-1).
- **Second find:** the fine prints call none of his way out trodden, at any time, even seconds after he walked there (pressed 0.000 m at every crumb). *Not proved:* the trace asks the fine prints at the middle of his body, but in this world only the soles press (`FootPrintsOnly`, on a 0.1 m grid). So a point between two prints reads 0 even on a good trail. Whether his own trail counts as trail must be measured at the prints themselves.
- **The snow map:** no point within 250 m rose by more than 0.27 m all trip, and ground height moved at 0 points. The deep snow is only in what the feet read.
- **Rocks:** "start rock bank (WIND-1)" has 7 rock colliders at the start and 0 at +5 s, the group that vanishes. SLEEPER-FIX-1's note says "camp rock bank out", so this may be meant. The crash site's own 34 rock colliders stay all trip; the terrain's rocks come and go with the window.
- No game change. Traces: `traces/snowtrace_seed1.txt`, `traces/snowtrace2_seed1.txt`, `traces/snowtrace_eb6_seed1.txt`.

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

## The night in the hull (Lead 12-25: seed 1, the real 20:04 start, outside the 3 of 3)

**This run was on 70c76666c. Coder 3 has since changed the hull nights, so it does not speak for the newer build.** It was not rerun.

Switches: `-cw30 -cwHome -cwNight -cwHullNight`. The clock is never set and no time is skipped. The HUD shows no key to sleep or pass the night, so he waits it out in real play time (about 2 game minutes per real second).
He takes the axe, the coat, the matches and a magazine as in every run. Then he walks to his place by the hull fire the game lays (`HULL_Nose`, 1.3 m from the fire) and stays there.
Wood is only what he finds and carries himself, by F and Q with the crosshair on it: the game's pile of 8 pieces 5.9 m outside the nose, or wood he can see.
**First light is what he sees.** Every half hour he looks out of the hull along the line of sight that runs farthest (here: heading 0, 8 degrees up, open sky past 80 m). He reads the bright part of that view: the brightest 1% of the frame, the HUD's words left out.
He leaves when that is at least 0.5 and at least twice the night's darkest, two readings in a row, and he is warm (90).
On seed 1 the night's readings were 0.24 to 0.38. The first bright one was 0.641 at 06:14 (`views/hull_0614_first_bright.png`; night: `views/hull_0308_night.png`).

**Result (hullnight 9): HOME with the core.** Whole trip 1261 s of play; 0 bites all trip; 226 rounds; health never under 87.

| Clock | Warmth | Health | The fire's flame | What he did |
|---|---|---|---|---|
| 22:15 | 16 | 87 | 0.47 m | reaches his place (the wreck search and the walk in, in the dark, cost him 84 warmth) |
| 22:52 | 70 → 100 | 100 | 0.46 m | trip 1: a stick from the pile into his stock (30 s) |
| 23:31 | 100 → 94 | 100 | 0.44 m | trip 2: a stick straight onto the fire |
| 00:34 | 100 | 100 | 0 (glowing) | a stick in his stock his crosshair cannot find: he gives up on it |
| 00:37 | 100 → 77 | 100 | 0 → 0.42 m | trip 3 |
| 01:19 | 78 → 44 | 100 | 0.42 m | trip 4 |
| 02:25 | 47 → 4 | 98 | 0.35 m | fed a stick from his stock, then trip 5: **coldest of the night, 4 at 03:07** |
| 04:18 | 29 | 98 | 0.41 → 0.53 m | fed a stick from his stock |
| 05:33 | 70 → 58 | 100 | 0.48 m | trip 6 |
| 06:40 | 100 | 100 | 0.37 m | fed a stick from his stock |
| 06:41 | 100 | 100 | | **first light seen; he leaves** |

- **Wood burnt:** the game's 2 lit pieces (1.8 cm x 1.1 m) and 4 sticks he fed (2 cm, 0.6 kg in all). 6 trips out took 196 s of play and cost 118 warmth in all. The fire's flame never went out for long: 0 (glowing) for about 40 minutes around 00:30, otherwise 0.34 to 0.53 m, 3.7 to 8.3 kW.
- **What came to him: nothing.** 0 machines alive all night, the gaze Wandering, 0 bites, matches 5 to 5.
- **The walk out (06:41):** 436 m in 259 s, warmth 100 to 0 on arrival at 09:26, health 100, 0 fights, stuck once leaving the hull's nose. He was stuck 14 times in the whole run: 6 before the first trip (at the berm by `HULL_Mid` and a drum), once at the hull's nose on each of the 6 wood trips, once leaving, and once taking the core. Those snags made the trips cost more warmth.
- **The raid:** fire lit with 1 match, climbed on the first try, held 88 s on top, 84 killed, 0 bites, health and warmth 100 on top.
- **The walk home:** 362 m in 260 s by his stored way, warmth 100 to 0, health 100 to 99, 0 fights, 0 bites. It is 14:08. **The same snow fault met him here:** loose 0.58 m under his feet from about 172 s to home, speed about 0.7 m/s. So warmth 0 on arrival is affected too.

What the game showed (read from the logs, not changed):
- A trip out to the pile at night costs much more than a trip by day. Trip 5 took 34 s and cost 43 warmth (47 to 4). Inside by the fire he regains about 7 to 70 warmth per game hour (70 with the fire at 5 kW and the hull still warm at 22:30; only 44 to 47 from 02:01 to 02:26, about 7 an hour, with the fire at 3.7 kW).
- The pile's pieces go one at a time. The game marks them carried alone (`CostOf` = 0, WORLD-CW-11), so F with one in the hands answers "the hands hold the stick: Q sets it down".
- Twice a stick he had set down in his stock, 1 m from his place, lay 0.38 m up. From his place the crosshair found nothing on it. I did not look into why (it may rest on part of the hull). **Open question, not a proven fault.**
- The game's laid fire burns about 2 game hours on its own before the flame drops to a glow. One 2 cm stick brings the flame back to about 0.5 m.

**Bot faults on the way to this run.** Each was fixed in the bot only, and none of these runs count:
1. hullnight 1: he walked to his place without stopping for machines and was torn down there.
2. hullnight 2: a straight walk to the pile stuck him on the snow berm at the nose. He froze outside, 2.8 m from his place.
3. hullnight 3 to 5: the free-line check counted the ground as a wall, so every trip walked the whole 31 m trail in and out. He froze while out.
4. hullnight 4 and 5: the bot tried to gather an armful from the pile, which the game does not allow for these pieces.
5. hullnight 6: the bot missed a stick F took when it lay on the one he aimed at, and kept it in his hands.
6. hullnight 7 and 8: both **lived through the night** (warmth 100 at 08:00 in 7) but missed first light. The first "view out" was the hull's own wall, lit by the fire. Then the whole-frame average of his third-person view barely changed (0.05 to 0.10). He sat on into the day and froze when the wood ran out (16:49, 19:31).

Trace: `traces/hullnight_seed1.txt`.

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
| trace_s1 | 1 | players-only + trace read-outs (outside the 3 of 3) | HOME | 363 m in 272 s | warmth 0, health 15; the slow-walk and pile traces; **5 bites on the ground** before he climbed (lowest health then 46; 0 bites on top) |
| pk_night | 1 | players-only, **night start (outside the 3 of 3)** | dead | the walk out, 219 m from the crash, froze | warmth 100 → 0 by 74 s |
| hullnight 1–8 | 1 | night in the hull, bot faults (see that section) | dead | in or by the hull | 7 and 8 lived through the night, missed first light |
| **hullnight 9** | 1 | **night in the hull (outside the 3 of 3)** | **HOME** | 362 m in 260 s | left at first light 06:41 at warmth 100; home at warmth 0, health 99; 0 bites |

In every players-only run the look round found nothing after 26 s quiet. Each time the truth was 0 alive, the breaker dead and the raid table done.

## Traces

`traces/<run>.txt` holds the gate lines (CWPROBE) and the game's one-line events (BREAKER, RAIDCLOCK, SLEEPER, WOODFIRE). Stack traces, repeated prompts and file paths are removed, and the traces were scanned for personal details.

## How to run

```
Unity.exe -projectPath GrandEngine -executeMethod GE.Survival.CrashWatch.EditorTools.CwProbe.RunAndQuit -cw30 -cwHome -cwSeed 1 -cwRun 1
```
Run it **windowed** (no -batchmode). `-cwNight` keeps the game's own start hour. `-cwFellFirst` restores the old order, tree before fire.
