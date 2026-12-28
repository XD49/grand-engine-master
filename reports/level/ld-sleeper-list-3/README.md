# LD-SLEEPER-LIST-3: the near sleeper list, and nobody's first walk ends in open water

**Replaced by [LD-SLEEPER-LIST-4](../ld-sleeper-list-4/README.md): 15 seeds change. Two things here are corrected there: the ice on the right-hand way of seed 1 is thin only at the shore, and the direction and distance between places.**

**Land: the one the game's crash world runs on 24 December 2026 (5 km), with the new crash places of LD-CRASH-PLACE-1. Not the 8 km land.** Except on seed 1, these crash places are not in the game yet. The list must go in together with them.

**The list for the game:** [crash_and_sleepers_game_40_v3.txt](crash_and_sleepers_game_40_v3.txt). It replaces `ld-crash-place-1/crash_and_sleepers_game_40.txt`. The columns are the same. Heights and open water stand in lines that begin with `#`, and the game skips those.

## Weak points first

1. **Seed 1, the director's first play, is still the one seed where the straight line to place 1 has open water: 19 m.** That place does not move, as ordered. See "Seed 1" below.
2. **On six seeds the straight line to place 1 goes over ground steeper than 35°:** seed 1 (50°), 8 (37°), 17 (36°), 26 (39°), 37 (42°) and 40 (44°). He must walk round a steep piece there. The order was about water only, so I left them.
3. **On seeds 14 and 21 the line to place 1 passes 5 m from open water.** My edges can be 5 m off the game's, so there it can touch. On all other seeds but 1 it stays more than 8 m away.
4. **41 of the 120 places still have open water on the straight line.** All are place 2 or 3, except seed 1. The list marks each one.
5. **Ten of the twelve new places are within 150 m of a place on my far list.** That list must leave out the 12 far places at the end of this page.
6. **On seed 9 all three places are new, and none of them is easy.** The game takes easy places first, so an easy place 2 there would have become the first one.
7. **Nobody has walked these ways in the game.** I ran a copy of the game's own place check, not the game. Rocks and trees are not counted. The minutes are an estimate.

## What was asked

| Question | Answer |
|---|---|
| Places that fail the 50 m rule | 0 of 120. The longest dry way is 47 m longer than the straight line |
| Place 1 with open water on the straight line | 1 of 40 (seed 1). It was 11 |
| Place 1 higher than 20 m above the crash | **4 of 40:** seed 1 (24 m), 8 (49 m), 16 (22 m), 25 (27 m) |
| All places higher than 20 m | 19 of 120 |
| Seeds with any change | 17 of 40 |
| The game's own check (a copy) | All 120 pass where they stand |

Height is counted from the crash. By the approved curve the wind on seed 1's place 1 is 0.2 m/s stronger than at the crash (4 m at 0.05), and on seed 8 1.5 m/s stronger.

**"Dry" is stricter than in LD-PLAY-MAP-3**, after the Checker's notes: 8 m from open water instead of 3, and ice of 7.2 cm or more instead of 5. He needs 7.2 cm with a full pack. With that, 8 places failed, not 5.

**Changed seeds:**

| What | Seeds |
|---|---|
| Place 1 is now an old place 2 or 3 | 5, 7, 11, 15, 25, 27, 38 |
| Place 1 is a new place | 9, 19, 31 |
| Place 2 or 3 is a new place | 2, 9, 10, 12, 23, 26, 29, 33 |

All 120 places are in [table.md](table.md).

## Seed 1: the ice crossing

![Play map, seed 1](play_map_seed1.png)

**How would a person without the map know?** He sees the water in time. He is not told where to cross.

- **He sees the open water early.** From 100 m along the straight line he sees about two thirds of it, dead ahead. From 150 m he sees all of it, about 24 m before its edge.
- **He sees the white lake on his right all the way.** All of the lake ice beside the crossing is in view from 60 m on.
- **He does not see the creek ice on his left until late.** At 100 m none of it is in view from eye height, and at 150 m about half. The bank hides it. The game's camera sits higher and sees a third of it at 100 m.
- **So he will probably go right, not left as on my map.** That is dry too:

| Way round the open water | Length | On ice | Thinnest ice |
|---|---|---|---|
| Left, over the creek (the map) | 400 m | 20 m | 15 cm |
| Right, over the lake | about 366 m | 67 to 80 m | 8 to 9 cm |

- **The right side has little to spare.** With a full pack he needs 7.2 cm. If the pond edge becomes 6 cm, as SYS-ENV-1 plans, the right side may no longer carry him. I did not count that.
- **What I do not know:** if ice and open water look different enough. In the game the water is a flat blue-grey stand-in, and the ice is drawn as ground with snow. Fog, dusk and falling snow are not in my count. I found no picture from the game taken at this bank.

**My proposal, for the Lead to decide:** ask QA for one picture from the game at scene (16, 20), looking north. That is 150 m along the straight line. If the water does not stand out there, he needs a sign on the bank.

## Maps

[Seed 2](dry_ways_seed2.png) (new place 3) and [seed 7](dry_ways_seed7.png) (another place 1). They replace seed 2 of LD-PLAY-MAP-3 and seed 7 of LD-PLAY-MAP-2.

## Far places that must be left out

From `ld-sleeper-far-1/far_places_game_40.json`, because a new near place is less than 150 m away:

| Seed | Far place, from the crash (east, north) |
|---|---|
| 2 | (-60, 520) and (-200, 610) |
| 9 | (320, -500) |
| 10 | (30, -300) |
| 12 | (-190, -350) and (-270, -480) |
| 19 | (430, 280) |
| 23 | (-120, -290) |
| 26 | (290, 210) |
| 29 | (340, -350) |
| 31 | (350, 90) |
| 33 | (110, 440) |

**Files:** `places.json` has every number. Scripts: `tools/level/ld_gen8/sleeper_list3.py` (chooses), `dry1.py` (ways) and `dry_draw.py` (maps; `PLAY=1` for the play map). The chooser needs the land files and the copy of the game's check, which are not in the repo.
