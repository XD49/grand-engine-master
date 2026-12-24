# LD-SLEEPER-FAR-1: sleeper places farther out than 540 m

**12 of these far places must be left out, because new near places stand close to them: see the end of [LD-SLEEPER-LIST-3](../ld-sleeper-list-3/README.md).**

**Counted on the land the game has today, seeds 1 to 40. Not the 8 km land.** Counted, not played.

**Every seed has 20 to 63 more places within 1,400 m of the crash, after its first three.** The usual seed has about 41. All 1,685 pass a copy of the game's own check, and the Watcher sees them all.

This is what the land can hold. It says nothing about how many sleepers a world should have or when they return.

**Correction, LD-PLAY-MAP-3:** "ice on the way" and "no open water" are counted on the easiest way round, not on the straight line. On seeds 1 to 3, 13 of the 91 places I could check have open water on the straight line. See [LD-PLAY-MAP-3](../ld-play-map-3/README.md).

## Weak points first

1. **They do run out in the end if a used place is never used again.** Seed 8 holds 20 more, seed 5 holds 25 and seed 26 holds 27. I did not count beyond 1,400 m. The land goes on there on every seed.
2. **Only 682 of the 1,685 fit in one day,** there and back, before any time for the raid. That is 8 to 28 per seed, 17 in the middle. A day has 20 minutes. Already at 750 to 1,000 m two thirds take longer, and beyond 1,000 m all of them do.
3. **Hardly any is easy: 65 of 1,685,** all within 540 m. Seeds 3, 8, 9, 14, 28, 35 and 36 have no easy one left after the first three. On 12 to 19 % of them the way home has a stretch steeper than 25°. About two thirds have ice on the way. No ice crossing has been tried in the game.
4. **About 1 in 9 has fewer than two dead trees within 60 m,** so little cover.
5. **The machines were not tried out there.** I checked the place itself, the way home and the Watcher's sight. I did not check that machines find their way over 1 km.
6. **The game does not use this list or its crash places yet.** The crash moves on 32 seeds. There this list only fits together with LD-CRASH-PLACE-1.
7. **Rocks and my beat things are not in the count.** The minutes are my guess: 1.7 m/s, slower on slopes, no deep snow.

## The numbers

| Straight distance from the crash | Places per seed: fewest / middle / most | Walk home, middle (longest) | Climb on the way home, middle |
|---|---|---|---|
| 300 to 540 m | 1 / 7 / 12 | 5.4 min (11.6) | 9 m |
| 540 to 750 m | 3 / 7 / 14 | 7.8 min (15.8) | 20 m |
| 750 to 1,000 m | 4 / 11 / 21 | 10.8 min (22.0) | 29 m |
| 1,000 to 1,400 m | 4 / 15 / 28 | 14.9 min (30.5) | 33 m |

![Places per seed](places_per_seed.png)

## The rule

The same as in LD-SLEEPER-GAME-2, only farther out:

1. 150 m or more from every other place, the first three too.
2. Ground up to 19°, 29 m or more from water, a way home without open water, and free sight to the Watcher.
3. The nearest ring first. In a ring, trees and a short walk decide.
4. 60 m inside the edge of the land. The land is 5 km across, and on 28 seeds it ends less than 1,400 m from the crash on one side.

It takes the best spot first and then fills up, so a cleverer packing could find a few more.

**The game's check:** I found 1,696 places. 11 failed and are left out: 5 on the ground, 4 too near another place, and 2 that the Watcher does not see. Another 24 are good, but the game moves them by up to 20 m.

## Files

- [far_places_game_40.txt](far_places_game_40.txt): the extra places, the same columns as `crash_and_sleepers_game_40.txt`, nearest ring first. It uses the new crash places of LD-CRASH-PLACE-1. Seed 1 is the same in both.
- [far_places_game_40.json](far_places_game_40.json): each place with its walk, slope, ice, water and trees.
- Script: `tools/level/ld_gen8/sleeper_far1.py`.

This replaces `more_places.json` of LD-SLEEPER-GAME-2, which was for the old crash point and never went through the check.
