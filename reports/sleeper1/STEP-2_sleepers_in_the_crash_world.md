# survival/sleeper-1, step 2: three sleepers in the crash world, their fire, the raid on the game's ground

Coder 3, 24 Dec 2026. To the Checker and the Lead together. Facts: `reports/world/crash-watcher/facts29sleepers_seed1..3.txt`. Stills: `reports/world/crash-watcher/sleeper_seedN_sleeper1_*.png`. The run on the first (8 km) list is kept as `reports/sleeper1/facts29_seed1_on_the_list.txt`.

## Gaps and cons first

1. **No bot walked there.** The test puts him at the sleeper. The walk from the wake spot, felling a tree and carrying wood are not tested. That is the walk gate, next.
2. **He is kept alive and warm by the test.** Nobody shoots. So the 40-alive cap cut the late waves (51 to 55 of 84 machines made). The raid's difficulty is not measured.
3. **The thaw's warmth is forced in the raid part** (80 C at the face), written on those stills. The sleeper's own fire was measured before that, for 75 s, not for the whole thaw.
4. **Only sleeper 1 of each seed got the fire and the raid.** Places 2 and 3 were checked for ground, sight and rocks only.
5. **The patrol's three machines walk to the raid.** While the patrol steps aside it does not steer them, and the swarm has one goal. They were 362 to 400 m from the wake spot at the end. They carry the raid's numbers meanwhile (bite 14, not 8).
6. **The crash world's fire role comes on for the raid.** The patrol kept it off (dragsMax 0). The raid runs on the swarm's own numbers, so machines may drag wood off the sleeper's fire as in the siege scene. Not looked at.
7. **Hulls and drifts are not on a raid's ground.** The sleepers stand 360 to 450 m from the crash. Only slopes and 0.3 m snow were met.
8. **One gaze line red in the regression: "found 10.3 s after the beat"** (cw25 seed 1, limit 10.2). NOT TRACED. The same line passed on this code's parent and showed 10.5 s once before at a low frame rate. I take it for the frame step, not proven.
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
| Machines made of 84 | 55 | 54 | 51 |
| Reached the fire or him | 55 of 55 | 51 of 54 | 50 of 51 |
| Middle and slowest time from birth | 23.4 s, 35.1 s | 24.5 s, 38.3 s | 28.3 s, 38.4 s |
| Stood still 6 s, over 16 m out | 1 | 0 | 1 |
| Steepest birth place, most height | 23 deg, 10.2 m | 23 deg, 10.9 m | 22 deg, 12.9 m |
| Exceptions | 0 | 0 | 0 |

**Slopes: the machines cope.** In the first run (on the 8 km list's place) a birth place lay on 34 degrees with 12.8 m of height, and all came through.

**The sleeper's fire under the crash world's fire rules: nothing broke.** It caught from a flame, burned the whole 75 s and thawed at the full rate.

## Regression after the merge of env-1 b8d614c4f

| Check | Result |
|---|---|
| Compile | 0 errors |
| Crash probe seed 1 (cw22 with the patrol) | PASS |
| Gaze step 1, seed 1 (cw24) | PASS |
| Gaze step 2, seed 1 (cw25) | **1 red: found 10.3 s** (gap 8) |
| Siege field (cw26) | PASS |
| Rocks, seed 1 (cw28) | PASS |
| Sleepers, seed 1 (cw29) | PASS |

## A second gun in the crash world today

No. My patrol code sets the gun's rifle-only switch when it arms him, which turns every other gun back to the rifle. One flag in my file.
