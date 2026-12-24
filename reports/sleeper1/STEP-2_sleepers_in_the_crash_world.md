# survival/sleeper-1, step 2: three sleepers in the crash world, their fire, the raid on the game's ground

Coder 3, 24 Dec 2026. To the Checker and the Lead together. Facts: `reports/world/crash-watcher/facts29sleepers_seed1..3.txt`. Stills: `reports/world/crash-watcher/sleeper_seedN_sleeper1_*.png`. The run on the first (8 km) list is kept as `reports/sleeper1/facts29_seed1_on_the_list.txt`.

## Gaps and cons first

1. **No bot walked there.** The test puts him at the sleeper. The walk from the wake spot, felling a tree and carrying wood are not tested. That is the walk gate, next.
2. **He is kept alive and warm by the test.** Nobody shoots. So the 40-alive cap cut the late waves (56 to 58 of 84 machines made). The raid's difficulty is not measured.
3. **The thaw's warmth is forced in the raid part** (80 C at the face), written on those stills. The sleeper's own fire was measured before that, for 75 s, not for the whole thaw.
4. **Only sleeper 1 of each seed got the fire and the raid.** Places 2 and 3 were checked for ground, sight and rocks only.
5. **The patrol's three machines walk to the raid.** While the patrol steps aside it does not steer them, and the swarm has one goal. They were 362 to 400 m from the wake spot at the end. They carry the raid's numbers meanwhile (bite 14, not 8).
6. **The crash world's fire role comes on for the raid.** The patrol kept it off (dragsMax 0). The raid runs on the swarm's own numbers, so machines may drag wood off the sleeper's fire as in the siege scene. Not looked at.
7. **Hulls and drifts are not on a raid's ground.** The sleepers stand 360 to 450 m from the crash. Only slopes and 0.3 m snow were met.
8. **One gaze line was red once: "found 10.3 s after the beat"** (cw25 seed 1). Green in the 4 runs since. What the 0.3 s was: the game counted 10.0 s itself; the probe read the clock in its own step, one frame later, and that frame was long. The limit is unchanged. The probe now reads the time in the game's own frame and prints both ("the game's own count 10.00 s, the probe saw it at 10.02 s"). The red run's log is overwritten, so this is a reading of the code, not shown on that run.
9. **The stills are at night** (he wakes at 20:00 and the test runs at once). The first one is nearly black.
10. **The straight way crosses lake ice on 8 of 9 places** by my rough count (7 to 33 m of it). He can walk round. Walking on the ice is not tested.
11. **Sleepers stand only where the patrol's code runs.** A test that switches the patrol off has no sleepers (so the older measured nights are unchanged).
12. **A drawn tree is swapped for a real one when he is near.** Same place and size, so nothing should be seen. Not looked at by eye.
13. **Not run:** the siege scene's windowed gates after this step, seeds 2 and 3 of the older gates, the EditMode tests.

## What is in

- **Three sleepers per world** from the Level Designer's list for the game's own land (main f5351c4f8). Seed 1, place 1 is 20 m east and 360 m north of the crash. No marker, no lamp.
- **One placing call:** `CrashWatchSleepers.Place(rig, seed, placesToAvoid)` returns one place. It takes the list first; with the list off or used up it finds flat dry ground 300 to 600 m out, 150 m from the others, 60 degrees apart, seen by the Watcher. Coming back is not built.
- **The check on the game's ground:** 36 rays to 25 m, nothing over 20 degrees, no water within 25 m, moved up to 20 m if it fails. All nine places passed as listed; none was moved.
- **Each sleeper is the raider coder's `SwarmSleeper`, untouched,** with its own thaw, core and fire. The 20 Dec numbers are set on it: thaw 120 s, at most 40 alive, 1 breaker from 0.75.
- **Wood:** the land's dead trees within 150 m of a sleeper become trees he can fell.
- **No cover rock within 28 m of a sleeper** (the rocks' rule refused 7 to 11 spots per seed).
- **The raid in the crash world:** a new switch `raidAtSleepers` (on). A sleeper's beat calls the gaze, "found" starts the raid clock at that sleeper. `raidInCrash` stays off: a call with no sleeper starts no raid.
- **The raid's other ends** (env-1 b8d614c4f): the core's blast blinds the eye free, his death ends the clock and the gaze lets him go, a beat does not call the eye while he lies dead.

## How the patrol steps aside (Lead's ruling)

One swarm rig, the patrol's, made before any sleeper is made. "A raid is on" means: a sleeper's fire is lit, or the raid clock runs, or a machine the clock sent still lives, or a core lies on the snow.

- While a raid is on the patrol does nothing: no steering, no patrol numbers written, no new patrol.
- At the start of a raid it puts the swarm's own numbers back (bite 14, reach, fire role, sound) and sets the 20 Dec ones (body health 20, hunt tickets 12, bite tickets 3). The lit sleeper takes the swarm's map.
- When the raid is over the patrol's numbers and the map round the crash come back.

Two things worked round, with no change in `Swarm/`:
- A sleeper takes the swarm's map to itself when it is set up. The patrol takes it back until a raid is on (seen once per run in the log).
- A sleeper's fire is laid on the fine ground, which exists only round him. Each sleeper is set on the snow and its fire laid when he is within reach (seen: at 7 m in the test, because the test puts him there).

## The numbers

| | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| Sleeper 1 from the crash | 361 m, +24 m | 364 m, -10 m | 400 m, +16 m |
| Steepest within 25 m, all three places | 18.7 deg | 15.0 deg | 18.5 deg |
| Nearest two sleepers | over 150 m | over 150 m | over 150 m |
| Watcher sees every place | yes | yes | yes |
| Trees he can fell within 150 m (nearest) | 16 (27 m) | 12 (38 m) | 11 (35 m) |
| Its own fire, 75 s | 69 C at the face, thaw 0.62 | the same | the same |
| Waves sent | 9 of 9 | 9 of 9 | 9 of 9 |
| Machines made of 84 | 58 | 56 | 56 |
| Reached the fire or him | 54 of 58 | 54 of 56 | 56 of 56 |
| Middle and slowest time from birth | 26.2 s, 35.8 s | 25.6 s, 35.9 s | 24.1 s, 37.5 s |
| Stood still 6 s, over 16 m out | 0 | 1 | 1 |
| Steepest birth place, most height | 26 deg, 12.3 m | 22 deg, 9.3 m | 26 deg, 14.9 m |
| Exceptions | 0 | 0 | 0 |

**Corrected for the Checker (24 Dec, late).** This table is now copied from the files as they stand: seed 1 from the run after the patrol's map change, seeds 2 and 3 from the runs after the merge at b3becce2b. Over the three seeds 164 of 170 machines reached the fire or him. The numbers move from run to run (51 to 60 made on seed 1 over four runs); the first table mixed runs.

- **The standing-still check was changed after a red.** At first it counted every machine that stood 6 s. That was red, because machines within 16 m of the fire wait their turn in the ring (hunt and bite tickets). The check now counts only those more than 16 m out. That is a change of the check, not of the game.
- **"Found starts the raid clock" does not measure the start.** The line shows "0.0 s, found 0". The clock was already running from the 75 s before. The line only proves the clock runs at this sleeper. The walk gate measures it: the Watcher finds him 20 to 22 s after the match, and the clock starts then.
- **"Quickest 0.0 s" is wrong.** Machines already alive when the part begins are counted as born then. So the quickest time, and some others, are too short. The middle and slowest times are little touched. Not fixed in the probe.
- **The gates ran with the old body** until now. With the new body (-onePlayer): cw24 and cw29 on seed 1 pass, one run each (`reports/sleeper1/rerun/cw24_one.txt`, `cw29_one.txt`).

**Slopes: the machines cope.** In the first run (on the 8 km list's place) a birth place lay on 34 degrees with 12.8 m of height, and all came through.

**The sleeper's fire under the crash world's fire rules: nothing broke.** It caught from a flame, burned the whole 75 s and thawed at the full rate.

## Regression after the merge of env-1 b8d614c4f

| Check | Result |
|---|---|
| Compile | 0 errors |
| Crash probe seed 1 (cw22 with the patrol) | PASS |
| Gaze step 1, seed 1 (cw24) | PASS |
| Gaze step 2, seed 1 (cw25) | 1 red once: found 10.3 s (gap 8); green since |
| Siege field (cw26) | PASS |
| Rocks, seed 1 (cw28) | PASS |
| Sleepers, seed 1 (cw29) | PASS |

## A second gun in the crash world today

No. My patrol code sets the gun's rifle-only switch when it arms him, which turns every other gun back to the rifle. The one flag: `LoopGun.RifleOnly = true` in `CrashWatch/CrashWatchPatrol.cs` (two lines, where the gun is made and where he is armed). It stays ON for the sleeper play (Lead, 24 Dec); the pistol goes in only when the small wreck is in the world.
