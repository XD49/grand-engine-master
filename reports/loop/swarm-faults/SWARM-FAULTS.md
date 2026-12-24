# Swarm faults from the real raid, the cleaned sounds, fair deaths

Coder (raider), 24 Dec 2026. Branch `survival/env-1`. All numbers are in `gates.txt`.

## Gaps first
- **The drawing fix gives no frame time I can measure here.** It draws less, but the frame stays the same within the noise.
- **The machines are not what makes the shadow picture expensive.** In Coder 2's own numbers it takes 29 draw calls before a raid and 233 with 80 machines far off. With the machines gone and only their tracks left it still takes 229. The tracks in the snow are the bigger cost. That is Snow code, so I did not touch it.
- **Not measured in Coder 2's scene.** I used the siege field and an ordinary spot light in place of the lock light. Coder 2's own picture must be measured again.
- **The new sounds were not listened to.** Only their lengths are checked.
- One red line in one life gate run (line 2) came from the test: on a slow frame the rifle fired once more at a dead target. The test no longer counts that shot.

## 1. The machines' bounds
Each group in a 32 m square now has its own bound. The size is a swarm setting; 0 is the old way.

| 80 alive | Draw calls, before | after | Shadow casters, before | after | Vertices, before | after | Frame ms, before | after |
|---|---|---|---|---|---|---|---|---|
| nobody there | 363 | 362 | 165 | 165 | 868,000 | 868,000 | 8.35 | 8.49 |
| round him, 2-20 m | 423 | **456** | 203 | 221 | 1,009,000 | 1,004,000 | 9.03 | 8.73 |
| 45 m off, behind the camera | 422 | **404** | 203 | 192 | 1,009,000 | 871,000 | 8.35 | 8.74 |
| 45 m off, in front | 456 | 459 | 219 | 217 | 1,012,000 | 978,000 | 7.95 | 8.19 |

- With them 45 m off, the spot light on him now draws none of them.
- When they stand all round him it costs 33 more draw calls. Smaller squares cost more: 8 m took 603.
- No part sticks out of its group's bound, standing or in 12 s of running and dying. The closest came to 2.6 m from the edge.

## 2. The sound exception
- **Cause:** the far loops are kept by name. A second swarm in the same scene gets the first one's loops, which already have a filter. Unity refuses a second filter, and the code used the missing one. That is one exception for each of the four quarters.
- **Shown:** a second swarm in one scene gave 4 exceptions before the fix, 0 after.
- **Found with it:** when a swarm was taken away, its two near loops kept sounding. They are quiet now.
- **The gate:** every swarm gate now fails on any exception while it plays, and says how many came from the swarm.

## 3. A shot through a far machine (life gate line 2c)
- **Cause:** there are 96 hit boxes. With more machines alive they move to the ones he aims at, but physics saw them only at its next step, up to 20 ms later.
- **Shown:** of 43 machines he turned to, 0 could be hit on the next frame before the fix, 43 after.
- It needs more than 96 alive. The raid's limit is 40, so he will not have met it there.

## 4. The cleaned sounds (SND-TAIL-1)
- **145 files copied** over the game's from `placeholder_12-18` at `f03fcd805`. No `.meta` and no code changed. In each, only the end differs from the old one.
- 140 have the same name there. 6 have another name in the game, not 1: `core_blast_boom`, `core_blast_boom_alt`, `axe_whoosh` and `bullet_hit_metal_01` to `_03`. I matched the last five by their sound.
- The other 3 of the 148 (`breaker_hit_01`, `breaker_step_01`, `_02`) have no source there and are as they were.
- **Lengths in Unity match the files: 148 of 148**, to the sample. The loops: `fire_big` 4.40 s, `fire_small` 3.14 s, `wind_light` 5.16 s, `wind_blizzard` 7.00 s.

## 5. Fair deaths in the bot siege (line 5)
- A death by a breaker or by the machines, while he was not stuck, has its own line: "DIED FAIRLY: cause, time". The run is then done once more from the core.
- Red is a fault only: stuck, out of time, or another cause of death.
- Two fair deaths in a row are not red. The gate then says "UNPROVEN": the escape was not seen.
- Every death is added to `reports/loop/siege_deaths.txt`.
- Five sieges: all passed. One fair death (the machines, 17.3 s into the run), and the second run escaped.

## 6. The raid clock, the Checker's notes
- `Hold` for a flash has a gate line: 5 s held, wave 2 came 27.0 s after wave 1 (22 + 5).
- Each sleeper now keeps its own place in the table, also when another one called in between.
