# WORLD-CW-16: facts for the field (Coder 3, 12-22)

Facts only. No rule changed. The CrashWatch switch is still OFF.
Raw numbers: `reports/world/crash-watcher/facts16_seed1..3.txt` (trees, axe, wind) and `facts17_seed1.txt` (collecting costs).
Items 2 (slower clock) and 3 (wind field) were dropped by the director's decision. The wind numbers measured before the drop stay in facts16 for the record.

## Gaps first

- CORRECTED 12-23 (CW-17): the 20:00 row was computed and it was wrong. The air is -2 only for the first seconds after waking. It is -13.4 five seconds later. The row below is now measured (`facts19cold_seed1.txt`). The evening is not nearly free at the start.
- Collecting costs were measured on seed 1 only. They are key timings and speeds, so the seed should not matter.
- The speed test ran on a gentle downhill (3.5 m down over about 13 m). Flat ground may be a little slower.
- A pick-up takes 0.03 s in the game. A person needs time to aim. I counted 1 s per pick-up in item 6. That 1 s is my guess.
- Nothing can be searched at the crash today. So "search" costs come from other parts of the game (frozen soldier, box), not from a wreck.
- The cut sticks caught fire on all three seeds, but the 0.33 m stick lay 0.78 m from the hot wood on seed 1 and still burned. I did not look into why.

## 1. Day-two trees

- Every tree he can fell is planted once, at the start, around the camp point. The camp point is 2 m from the wake spot.
- Who plants them: `Camp/CampRig.cs` (Coder 4: burnt trees 6-15 m, big trees at 20 and 35 m), `FireScene/Night/NightScene.cs` `PlantForest()` (snags 31-60 m, a stand of 22 at 40-52 m; values in `Loop/Settings/LoopNight.asset`), `Loop/LoopHaul.cs` and `Loop/LoopRig.cs` (Coder 2: big trees, 7 burnt trees 7-26 m).
- All of them stand within about 60 m. The 90 m zone takes all of them (48 / 48 / 40 on seeds 1 / 2 / 3). The axe's list is then empty.
- Beyond that there are only the land's scatter trees (`Terrain/TerrainTrees.cs`). They are drawn only. He cannot fell them.
- Scatter trees outside the zone, nearest first: 97 m / 99 m / 90 m on seeds 1 / 2 / 3. In the 90-110 m ring: 5 / 5 / 11. They are lone trees (13 to 51 m apart), not a stand.
- So today there is no real stand anywhere. The nearest possible one is wherever we plant it.

Smallest change, three ways:

| Way | What | Folders | Grant needed |
|---|---|---|---|
| A (my pick) | My rig plants one dead stand at a seed-chosen spot 100-130 m out, with the night scene's own tree sizes and the axe's own plant call. | `CrashWatch/` only | Your yes only. No other folder is edited. |
| B | Scatter trees become real when he comes near. | `Terrain/TerrainTrees.cs` (to hide the drawn copy) | Terrain grant. Gives lone trees, not a stand. |
| C | The night scene's stand is planted farther out when the crash start is on. | `FireScene/Night/NightScene.cs`, `Loop/Settings/LoopNight.asset` | FireScene/Night grant and the shared asset. Changes the Loop too unless guarded. |

## The axe-cut wreck piece, run for real (seeds 1, 2, 3: the same result)

- A wreck piece (1.8 cm x 1.10 m, one-at-a-time flag on) was cut by 2 axe strikes into two sticks, 0.77 m and 0.33 m.
- Both sticks are normal sticks: flag off, armful cost 3 of 30.
- He took both into his arms at once. He set both down at the hull fire by the game's own set-down. Both counted as fed.
- 45 s later all their segments were burning, on all three seeds. No errors.
- Consequence: cutting removes the one-at-a-time rule. Ten cut sticks fit in one armful (measured: 10 of 10 carried).

## 4. Exposure budget in seconds

Away from any fire, in the open, calm evening (wind 0.5 m/s). Shivering is warmth 45, freezing 25, empty 0.

| Hour | Air | Loss per s | From full: shivering / freezing / empty | From 70: shivering / freezing / empty | Refill 45 to 100 at a crash fire |
|---|---|---|---|---|---|
| 20:00 to 20:30 (measured 12-23) | -13.4 to -14.5 | 1.40 to 1.51 | 39 / 52 / about 68 s | 17 / 30 / about 46 s | 19 s |
| 20:45 | -15.0 | 1.56 | 35 / 48 / 64 s | 16 / 29 / 45 s | 31 s |
| 21:30 | -16.5 | 1.71 | 32 / 44 / 58 s | 15 / 26 / 41 s | 34 s |
| 22:30 | -17.9 | 1.87 | 29 / 40 / 53 s | 13 / 24 / 37 s | 37 s |
| 23:30 | -19.0 | 1.98 | 28 / 38 / 51 s | 13 / 23 / 35 s | 41 s |

- After about 23:36 the blizzard starts. In it the loss is 2.9 to 3.2 per s: shivering after 17-19 s from full.
- A crash fire gives about +32 of heat at 1.3 m whatever its size. So the refill slows only because the air gets colder.
- Refill from 70 to 100 is about 17 s at 20:45 and 22 s at 23:30.
- The refill needs a fire that still burns. The far fires burn down through the evening (see the CW-14 numbers).

## 5. What collecting costs today (measured, seed 1)

| Action | Cost |
|---|---|
| Walk | 1.8 to 2.0 m/s. No stamina. |
| Run | 3.0 to 3.2 m/s. 2 stamina per s (100 lasts about 50 s). |
| Carrying one wreck piece, or a full armful of 10 cut sticks | No slower. Same speeds. |
| Pick up a wreck piece (tap F, within 2 m, aimed at it) | 0.03 s |
| Set it down (tap Q) | 0.4 to 0.5 s |
| Cut a wreck piece with the axe | 2 swings x 1.5 s = 3.0 s. 2 stamina per swing. |
| Pick up a small item into the pack (tap F) | at once. Hold F 0.35 s takes every one of that kind in reach. |
| Search a frozen soldier (hold F) | 1.5 s. There are 0 soldiers in the crash world today. |
| Open the dug-out box (hold F) | 0.8 s. It belongs to the camp, not the crash. |

What a search-the-wreck action would need and does not exist yet:

- A thing to search. The crash model has 3 loot points and 1 bench point. They are markers only. Nothing can be taken or opened there.
- Loot to give. No ammo item lies in the one world today.
- A hold-to-search on a wreck part. The frozen soldier's hold-F search is the nearest thing and could be copied.
- A pry action. None exists.
- A container that opens and shows what is inside. The dug-out box is the only one, and it gives one fixed thing.
- Small items near him today are the items rig's ground things (150 made near him). They are the land's, not the wreck's.

## 6. How many pick-ups or cuts fit in one outing before he shivers

From a full bar. Out and back, then the time left at the spot. One pick-up counted as 1 s (my guess). One cut counted as 5 s (3 s cutting, two pick-ups, aiming).

| Distance | 21:00 walking | 21:00 running | 23:00 walking | 23:00 running |
|---|---|---|---|---|
| Budget before shivering | 34 s | 34 s | 28 s | 28 s |
| 10 m: time left | 23 s = 22 pick-ups or 4 cuts | 27 s = 27 or 5 | 17 s = 17 or 3 | 22 s = 21 or 4 |
| 20 m: time left | 12 s = 11 pick-ups or 2 cuts | 21 s = 20 or 4 | 6 s = 6 or 1 | 15 s = 15 or 3 |
| 30 m: time left | 1 s = 0 | 14 s = 14 or 2 | none: he shivers 5 s before he is back | 8 s = 8 or 1 |

- Time is not the limit at 10 m. The carry rule is: a wreck piece goes one at a time, so one piece per outing unless he cuts it.
- Small items go into the pack, so many fit in one outing.
- From a bar at 70 the budget is 15 s at 21:00 and 13 s at 23:00. Walking, only the 10 m outing fits (4 s left at 21:00, 2 s at 23:00).
- Shivering is not death. Freezing comes about 12 s later and the empty bar about 28 s after shivering.
- For the layout: things worth a trip at 10-20 m keep him choosing. At 30 m he must run, and that spends stamina.
