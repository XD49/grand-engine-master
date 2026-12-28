# LD-SLEEPER-LIST-4: the first walk has no open water and no ground too steep to walk

**The list here is replaced by [LD-SLEEPER-LIST-5](../ld-sleeper-list-5/README.md): 6 seeds change, for the direction. The walk limit, the ice and the play map of seed 1 stay right.**

**Land: the one the game's crash world runs on 24 December 2026 (5 km), with the new crash places of LD-CRASH-PLACE-1. Not the 8 km land.** The list is not in the game, and goes in only on the Lead's word, together with the crash places.

**The list:** [crash_and_sleepers_game_40_v4.txt](crash_and_sleepers_game_40_v4.txt). It replaces the one of LD-SLEEPER-LIST-3. The columns are the same.

## Weak points first

1. **Seed 1 still breaks both rules on the straight line to place 1:** 19 m of open water and a steep bank. It does not move until the Lead has seen WATER-LOOK-1.
2. **Two sleepers lie almost in the same direction on seed 35 (3°) and seed 15 (9°).** On four more seeds it is 19° to 26° (6, 8, 9, 39). On 28 of 40 seeds it is under 60°. See "Direction".
3. **15 far places must now be left out of the far list.** They are at the end of this page.
4. **The rule holds on the exact straight line.** If he drifts to the side, he can still meet water or a bank.
5. **Nobody has walked these ways in the game.** I ran a copy of the game's place check, not the game. Rocks and trees are not counted.

## The walk limit I used

The game's numbers, from `MoveSettings.asset`:

| Slope | What he does, with no gear |
|---|---|
| Up to 42° | Walks, in loose snow |
| 39° and over | Slides on packed snow |
| 42° to 50° | Goes on his hands, slowly |
| Over 50° | Cannot go up |

**My limit is lower than the game's: 35° along the line, and 39° for the ground under it.** So he neither goes on his hands nor slides sideways off a slope. The reason for the gap: my ground is 1 m coarse, and a test bot once got stuck on 35° to 50°.

## Result

| | Seeds |
|---|---|
| Place 1 breaks a rule | Only 1 |
| Place 1 moved, as you ordered | 8, 17, 26, 37, 40 |
| Place 1 moved for 20 m to open water | 14 (now 28 m clear), 21 (now 98 m clear) |
| **Place 1 moved, not ordered:** the ground slopes sideways over 39° | 19, 25, 28, 30, 35 |
| Only place 3 changed, for a better direction | 10, 29, 33 |

- **On every seed but 1, the line to place 1 stays at least 10 m from open water.** My edges can be 5 m wrong.
- **Place 1 higher than 20 m above the crash:** 3 of 40: seed 1 (24 m), 16 (22 m) and 25 (21 m). Seed 8 went from 49 m to 9 m.
- **No dry way is more than 48 m longer than the straight line.** The limit is 50.
- **43 of 120 places have open water on the straight line.** All are place 2 or 3, except seed 1. The list marks each one.
- **All 120 places pass the copy of the game's check where they stand.**

On seed 14 the new place 1 is about 100 m closer to the crash than the old one. All 120 places are in [table.md](table.md).

## Direction (the Checker's note)

The chooser now looks for a new place 60° away from the others, then 30°, then any. This is a wish, not a rule. It helped seed 33 (4° before), 10 (6°) and 29 (20°).

**The smallest distance between two places:** 160 m on seed 15, 164 on 9, 177 on 35, 180 on 6, 192 on 8 and 212 on 39. All others are 250 m or more. The game allows 150.

**For the Lead to decide:** is there a least angle between the three sleepers? If yes, how many degrees? Seeds 15 and 35 would change first.

## Seed 1

![Play map, seed 1](play_map_seed1.png)

**The steep part** is the bank north of the flat ground, 292 to 305 m from the crash on the straight line. It is 14 m long and about 13 m high, and 50° at its steepest. On 11 m of it he would go on his hands, right at the limit of what he can climb without gear. He can walk round its right-hand end.

**The ice on the right-hand way was described too darkly in list 3.** I wrote "8 to 9 cm". That is only the first metre at the shore, over 30 cm of water. From the third metre on it is about 15 cm or more, up to the last metre at the far shore (10 cm).

**Does the game break ice by thickness today? No, not in the crash world.** There, ice of 5 cm or more carries him, whatever he weighs. Thinner ice counts as open water. A rule with weight and cracks exists in the code (`IceField.cs`), but only the ice test scene uses it. I read the version of the sleeper work (8ca10b18a).

**If my thickness is 2 cm wrong on that first metre (6.4 cm instead of 8.4):**

| | What happens |
|---|---|
| In the game today | Nothing. It is still over 5 cm |
| With the ice rule, pack up to about 315 of 500 | It holds |
| With the ice rule, a fuller pack | It cracks and breaks after 1.2 seconds. He stands in 30 cm of water and gets wet |
| With the ice rule, if he jumps onto it | It breaks, even with an empty pack |

The rest of the right-hand way still holds him with a full pack, 2 cm thinner. So does the creek ice on the left (15 cm).

## Far places that must be left out

From `ld-sleeper-far-1/far_places_game_40.json`. This list replaces the one in LD-SLEEPER-LIST-3.

| Seed | Far place, from the crash (east, north) |
|---|---|
| 2 | (-60, 520) and (-200, 610) |
| 8 | (-300, 0) |
| 9 | (320, -500) |
| 10 | (-520, 130) |
| 12 | (-190, -350) and (-270, -480) |
| 19 | (430, 280) |
| 23 | (-120, -290) |
| 26 | (290, 210) and (-120, 290) |
| 29 | (220, 210) |
| 31 | (350, 90) |
| 33 | (-60, 500) and (-210, 450) |

The maps of [seed 2](../ld-sleeper-list-3/dry_ways_seed2.png) and [seed 7](../ld-sleeper-list-3/dry_ways_seed7.png) in list 3 are still right.

**Files:** `places.json` has every number. Script: `tools/level/ld_gen8/sleeper_list4.py`. It needs the land files and the copy of the game's check, which are not in the repo.
