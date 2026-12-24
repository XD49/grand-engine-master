# LD-RAID-GROUND-1: the ground for the first fight

**The first table and the pick are counted on the land the game has today. The second table is on the 8 km land, which is not in the game yet.**

**My pick for the first play: seed 1, place 1, on the land the game has today.** It is 20 m east and 360 m north of the crash.
Reserve: seed 2, place 1, 290 m west and 220 m north.

Everything here is counted from numbers. Nobody has played it, and nothing is built.

**Correction, LD-PLAY-MAP-3:** "ice on the way" and "no open water" are counted on the easiest way round, not on the straight line. On seed 1, places 1 and 2, the straight line crosses open water. See [LD-PLAY-MAP-3](../ld-play-map-3/README.md).

## Faults first

1. **My sleeper list was for a land the game does not have.** LD-SLEEPER-1 used the new round 8 km land. The crash world still runs the old land. (An earlier version of this page said that the two crash places are 4,413 m apart. That number was wrong and means nothing: I compared positions from two different systems.) On the old land, 6 of the 9 listed places fail the game's own check even after its 20 m move.
2. **Five of the nine listed places are poor even on the 8 km land.** I had checked them on 9.8 m cells, which hide creeks and banks. On 1 m ground, seed 1 places 2 and 3 stand 1 m from water and cannot be moved clear within 20 m. Seed 2 place 1 and seed 3 place 3 have banks of about 30°. The listed way to seed 2 place 2 crosses 91 m of open water; the best way I find now still crosses 9 m. Seed 1 place 1, seed 2 place 3 and seed 3 place 2 fail only by a little: the check moves them 5 to 10 m. Only seed 2 place 2 and seed 3 place 1 pass as listed. If the 8 km land goes in, the sleeper list must be made again on 1 m ground.
3. **The ice numbers in LD-SLEEPER-1 were too low.** It counted lakes only, not creeks.
4. **The wood is not proved.** Coder 3's newest log (24 Dec, 14:17, not committed yet) says that he can fell 16 dead trees within 150 m of the pick, the nearest at 27 m. Felling one and carrying the wood is not tested.
5. **Rocks are not in my count.** Cover rocks can hide a machine, and can be cover from the Watcher. The game lays them after the sleepers.
6. **The walking minutes are a guess:** 1.7 m/s on the flat, slower uphill and downhill, no deep snow, no load.

## The land the game has today: use these

| Seed, place | From the crash | Trees: nearest, in 60 m, in 100 m | Directions over ice | Seen late (under 40 m) | Way home | Steepest | Ice, open water | Watcher sees place, way | Game's ground check |
|---|---|---|---|---|---|---|---|---|---|
| 1, 1: MY PICK | 361 m, bearing 3° | 27 m, 4, 10 | 0 of 36 | 0 of 36 | 408 m, 4.6 min | 18° | 19 m, 0 m | yes, 100% | Passes: 15° at most within 25 m |
| 1, 2: the long walk | 447 m, bearing 40° | 4 m, 4, 6 | 2 of 36 | 0 of 36 | 552 m, 5.6 min | 11° | 33 m, 0 m | yes, 100% | Passes: 14° at most within 25 m |
| 1, 3: hardest here | 379 m, bearing 252° | 52 m, 3, 4 | 6 of 36 | 0 of 36 | 423 m, 4.4 min | 12° | 19 m, 0 m | yes, 100% | Passes: 18° at most within 25 m |
| 2, 1: RESERVE PICK | 364 m, bearing 307° | 38 m, 5, 8 | 0 of 36 | 0 of 36 | 423 m, 4.4 min | 12° | 30 m, 0 m | yes, 100% | Passes: 10° at most within 25 m |
| 2, 2: by the ice | 364 m, bearing 16° | 7 m, 4, 8 | 9 of 36 | 0 of 36 | 391 m, 4.0 min | 11° | 14 m, 0 m | yes, 100% | Passes: 11° at most within 25 m |
| 2, 3: hardest here | 419 m, bearing 220° | 44 m, 2, 8 | 0 of 36 | 0 of 36 | 445 m, 4.7 min | 12° | 0 m, 0 m | yes, 100% | Passes: 15° at most within 25 m |
| 3, 1: near ice | 400 m, bearing 177° | 36 m, 3, 5 | 8 of 36 | 0 of 36 | 422 m, 4.4 min | 10° | 10 m, 0 m | yes, 100% | Passes: 18° at most within 25 m |
| 3, 2: kindest here | 434 m, bearing 29° | 31 m, 2, 5 | 0 of 36 | 0 of 36 | 483 m, 4.8 min | 7° | 7 m, 0 m | yes, 100% | Passes: 16° at most within 25 m |
| 3, 3: hardest here | 422 m, bearing 355° | 12 m, 3, 8 | 0 of 36 | 0 of 36 | 528 m, 6.4 min | 25° | 7 m, 0 m | yes, 91% | Passes: 18° at most within 25 m |

Sheets: [seed 1](game_today_seed1.png), [seed 2](game_today_seed2.png), [seed 3](game_today_seed3.png).

- Machines can reach him from all sides at all nine places. No lake and no steep ground closes a side.
- All nine pass the game's own check (nothing over 20° within 25 m, water more than 25 m away), and the Watcher sees all nine.

### Why seed 1, place 1

- It has the most wood of the nine within 100 m: 10 dead trees, the nearest at 27 m. Within 60 m it has 4, and the reserve has 5.
- On bare ground he sees every machine at 48 m or more. They start 40 to 55 m out. Coder 3's log has a cover rock 31 m from the pick. Whether it hides a machine is not tested.
- The way home goes down 32 m and up only 8 m.
- Its weak point: 9 m of the way home is steeper than 15°, 72 m from the sleeper. There are 19 m of ice.
- He comes from its right side. It faces down the slope (39°), and his way arrives from 135°. An earlier version said "from behind"; that holds only for the straight line from the crash.

### Why seed 2, place 1 is the reserve

- The ground is the flattest round the sleeper, and he sees every machine at 55 m.
- He comes from the front here, 44° off its face.
- The nearest tree is 38 m away. The land rises on 17 of 36 sides, so machines come down on him.

### Hardest

Seed 3, place 3. 86 m of the way home is steeper than 15°, and it takes 6.4 minutes.

## The new 8 km land: not in the game

| Seed, place | From the crash | Trees: nearest, in 60 m, in 100 m | Directions over ice | Seen late (under 40 m) | Way home | Steepest | Ice, open water | Watcher sees place, way | Game's ground check |
|---|---|---|---|---|---|---|---|---|---|
| 1, 1: kindest here | 387 m, bearing 60° | 36 m, 4, 9 | 11 of 36 | 3 of 36 | 411 m, 4.2 min | 9° | 33 m, 0 m | yes, 100% | Fails, moves 10 m: water at 16 m |
| 1, 2: shortest way | 316 m, bearing 150° | 30 m, 2, 7 | 19 of 36 | 0 of 36 | 342 m, 3.5 min | 11° | 0 m, 0 m | yes, 100% | Fails and stays: water at 1 m |
| 1, 3: hardest of all | 423 m, bearing 266° | 64 m, 0, 3 | 27 of 36 | 9 of 36 | 435 m, 4.3 min | 9° | 23 m, 0 m | yes, 100% | Fails and stays: water at 1 m |
| 2, 1: steep way home | 422 m, bearing 91° | 12 m, 3, 6 | 0 of 36 | 0 of 36 | 435 m, 5.9 min | 24° | 0 m, 0 m | yes, 98% | Fails, moves 20 m: 31° bank |
| 2, 2: water on the way | 312 m, bearing 224° | 12 m, 4, 8 | 0 of 36 | 0 of 36 | 345 m, 3.5 min | 11° | 21 m, 9 m | yes, 100% | Passes: 11° at most within 25 m |
| 2, 3: best on the new land | 417 m, bearing 330° | 21 m, 5, 10 | 14 of 36 | 0 of 36 | 446 m, 4.5 min | 17° | 0 m, 0 m | yes, 100% | Fails, moves 5 m: water at 22 m |
| 3, 1: kindest here | 324 m, bearing 2° | 35 m, 3, 6 | 9 of 36 | 0 of 36 | 335 m, 3.4 min | 13° | 0 m, 0 m | yes, 100% | Passes: 17° at most within 25 m |
| 3, 2: hardest here | 421 m, bearing 118° | 52 m, 1, 5 | 14 of 36 | 0 of 36 | 451 m, 4.5 min | 12° | 0 m, 0 m | yes, 100% | Fails, moves 10 m: 23° and water |
| 3, 3: bank beside it | 434 m, bearing 264° | 20 m, 2, 5 | 0 of 36 | 0 of 36 | 465 m, 5.0 min | 13° | 39 m, 0 m | yes, 100% | Fails, moves 20 m: 29° bank |

Sheets: [seed 1](new_8km_seed1.png), [seed 2](new_8km_seed2.png), [seed 3](new_8km_seed3.png).

- Kindest: seed 2, place 3. It has the most wood (5 and 10), and no ground round it is higher.
- Hardest: seed 1, place 3. No tree stands within 60 m, and he sees 9 of 36 directions late.
- One direction of 36 is closed, by open water, at seed 2 place 3. Steep ground closes none.

## For the coder

- [sleepers_game_land.json](sleepers_game_land.json) has the nine places with facing, way and scene position.
- [first_sleepers_game_today.txt](first_sleepers_game_today.txt) has the nine places in the same columns as `first_sleepers.txt`. The crash is the scene's (8, -130).
- **Why the coder's older rule found no place on seed 1** (his file of today only ranks places by the straight way, it no longer refuses them): it wanted a straight way from the crash with nothing over 25° and no water. On a 10 m grid that left 2 of 846 good spots on seed 1, 92 of 857 on seed 2 and 0 of 440 on seed 3. He does not walk straight, he goes round. My ways go round: on seed 1 place 1 the steepest is 18°, where the straight line has 50°.
- His rule also wanted 60° between sleepers as seen from the crash. Mine are 150 m apart, not 60°: seed 1 places 1 and 2 are 37° apart.

## What differs between the two lands

That list, and the job of putting the 8 km land into the game, are in [LD-LAND-GAP-1](../ld-land-gap-1/README.md).

## What the game must check

1. Does felling one of the 16 dead trees give wood he can carry to a fire?
2. Do machines cross the ice, and do they stop at open water?
3. Does a rock hide any side at the picked place?
4. Is the way home clear with the wreck and rocks laid?
5. How many minutes is the walk in real snow?

## How it was counted

- The game's own land code and settings from Coder 3's branch, run outside Unity on 1 m cells.
- It matches the game's logs: the three slopes at the old places (11.8, 49.7 and 68.1° against 11.7, 49.7 and 68.2°), the start heights, the Watcher's mountain and seat on all three seeds, and which of the three places the Watcher sees.
- Tree counts within 700 m are 192, 154 and 147 against the log's 196, 180 and 173. The log also counts the start's own trees, up to 28; I take that as the difference but have not proved it.
- Machines use the swarm's own step rule: 0.9 m up and 2.5 m down for each metre. Ice of 5 cm or more counts as ground.
- Sight is from 1.6 m to a machine 0.8 m high, over bare ground and with no fog.

Data: [places.json](places.json). Tools: `tools/level/ld_gen8/raid2.py`, `raid_straight.py`, `raid_draw.py`, `patch/raid.cs.txt` (8 km land) and `patch/raid_game.cs.txt` (the game's land).
