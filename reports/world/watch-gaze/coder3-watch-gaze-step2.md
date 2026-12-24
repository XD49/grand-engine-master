# WATCH-GAZE step 2: a core's beat calls the gaze (Coder 3, 24 Dec)

## Gaps first
- **There is no core at the crash site.** No sleeper exists in the crash world. There the beat is the Insert test key: "a core beat where he stands". Someone must decide what gives the beat there.
- **There is no rock near the crash.** Seed 1: he lost it behind a dead tree. Seed 2: behind a rise in the ground. Seed 3: no hiding place outside the wreck within 110 m, so that line says "not checked on this seed". Art's cover rocks are the next job but one.
- **A tree trunk hides him fully today.** Systems wants trees to count as "seen poorly". That is step 3.
- **The raid clock is not joined yet.** On the siege field today's waves still come with each beat. The raider coder's clock (`aafd97543`, `survival/env-1`) is my next piece.
- **The world still stays dimmed during the 5 s on the lost spot** (Checker's point 3). The pool and the dimming are one switch in Coder 2's `Set(..., found)`. I need a separate one from Coder 2, for example a seventh argument `bool dim`.
- **All stills and checks are at night** (the crash world wakes at 20:00). The dimming by day is not seen by me.
- On the siege field the wide search light is still not drawn. Only the pool is.
- The sliders are still not on a test panel.

## What is built
- `WatchGaze/GazeCalls.cs`. It reads every sleeper's beat counter each frame. No edit in `Swarm/`.
- A beat calls the gaze only while he is free. A beat while it is coming, or while he is found, does nothing.
- The fire out before the gaze has settled: the call is taken back. After "found" the fire does not matter.
- A carried or dropped core is silent.
- Coder 2's approved light `d1a873370` (one-sided, shadows) is merged.

## The Checker's points on step 1
1. **Fixed.** A flash while it turns or holds stops the call. He is not found. A new beat must call it again.
2. **Fixed.** After the blind time it waits the 5 s on the lost spot, then searches. Measured: locked again 18.0 to 18.1 s after the flash on all three seeds.
3. **Open.** It needs the separate dimming switch from Coder 2 (above).
4. **Done.** `d1a873370` holds `63fb1f1ad`.
5. **Fixed in the crash world.** While blind the wide light keeps 0.35 of its strength and comes back after.

## Measured by the bot (0 exceptions in every run)
| | Seed 1 | Seed 2 | Seed 3 | Siege field |
|---|---|---|---|---|
| Found after the beat | 6.3 s | 6.2 s | 6.3 s | 5.0 s (1 degree to turn) |
| Locked on him in the open | yes | yes | yes | yes, 0.00 m from his feet |
| Beats while found | nothing | nothing | nothing | nothing |
| Fire out after found | still found | still found | still found | still found |
| Fire out during the hold | taken back | taken back | taken back | taken back |
| Walked behind cover: lost after | 0.5 s (dead tree) | 0.7 s (a rise) | not checked | no cover there |
| Stayed hidden: free after | 29 s | 29 s | not checked | |
| Flash during the hold | not found | not found | not found | |

- Systems expected "about 10 s after the first beat". That is 5 s of hold plus the turn. The turn here was 1 to 19 degrees, so 5.0 to 6.3 s.
- Step 1's check (cw24) passes again on seeds 1 to 3 with the fixes.
- The soldier check passes on seeds 1 to 3 in both worlds, after the merge.

## The seed 2 first-run failure
- It came back once, on seed 1 this time: one body "gave way early" to the bot's 1 s hold of F.
- Cause, as far as I can show it: the bot lets the key go a frame or two late. On slow frames its "1 s" hold runs past the game's 1.5 s. It moved between seeds and places, and came only on a busy PC.
- The bot now reads the hold time the game itself counted. A search before the game's full hold time still fails the line.

## Stills (night, the game's own weather)
`reports/world/crash-watcher/gaze_seed1_*.png`: 1 searching, 2 the wide light on him, 3 locked from behind him, 4 locked from the side, 5 lost behind cover, 6 searching wide.

Facts: `facts25_seed*.txt`, `facts26field_seed0.txt`, `facts24_seed*.txt`.

## One line not explained
- Seed 3's line "the fire out during the hold" failed twice and passed the third time, with no change to the game code between the second and third run. The log of the failed run shows the call was taken back. The line now prints its values, so the next failure will say which part was wrong.
