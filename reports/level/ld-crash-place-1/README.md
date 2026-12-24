# LD-CRASH-PLACE-1: where the crash stands on seeds 1 to 40

**The sleeper places here are replaced by [LD-SLEEPER-LIST-3](../ld-sleeper-list-3/README.md) (17 seeds change). The crash places stay.**

**Counted on the land the game has today. Not the 8 km land.** Counted, not run in the game.

**Version 2. Throw version 1 away, and both its lists.** In version 1 I had guessed the middles of the hull parts, up to 4 m wrong. The Checker found it. Now they come from the game's own model, and 16 seeds got another crash point.

**The rule finds a dry, gentle crash place on 39 seeds. Seed 1 stays by order, though it breaks two limits.** Its three sleeper places are the same. Eight seeds stay (1, 5, 11, 13, 24, 27, 34, 39). The other 32 move 5 to 84 m, most of them about 31 m.

**Correction, LD-PLAY-MAP-3:** "ice on the way" and "no open water" are counted on the easiest way round, not on the straight line. On 46 of the 120 places the straight line crosses open water. See [LD-PLAY-MAP-3](../ld-play-map-3/README.md).

## Weak points first

1. **Seed 1 is not a good place by my own limits.** One small part stands on 24° (limit 20), and two things lie on ice (limit one). The hull parts and the place where he wakes are fine. It stays because the first play is set there.
2. **Nobody has seen these places in the game.** I counted the bare ground on 1 m squares.
3. **The turn of the wreck can be a tie.** The game picks the turn with the least height between fires and hulls. On 14 seeds another turn is within 0.3 m of the best, and fine snow could make it win. So the limits hold for every such turn, except on seed 1. The list names the other turns.
4. **Seeds 2 and 3 move, 49 and 38 m.** Their old points were bad: seed 2 on a slope, seed 3 on ice. The tests that ran there must run again.
5. **The reserve for the first play (seed 2, place 1) is gone.** Use seed 2, place 1 of the new list.
6. **Seed 6 has no easy sleeper place.** On every other seed place 1 is easy.
7. **On three seeds the Watcher takes another mountain.** The game looks for the highest ground round the crash. The Watcher goes from 2.2 to 3.1 km away on seed 2, from 2.0 to 3.2 km on seed 8, and from 2.4 to 3.1 km on seed 25.
8. **The Watcher's line to the wake place** is lost on seeds 8 and 14 and won on 26. In all, 34 of 40 have it. Before it was 35.
9. **There is ice on the way to 49 of the 95 easy places,** up to 60 m. No ice crossing has been tried in the game.
10. Rocks are not in the count.
11. **The list covers seeds 1 to 40 only.** Any other seed gets the old point unless the game runs the rule itself. The old point was good on only 7 of these 40.
12. **The turn of the wreck is not compared with the game yet.** One line of the game's log on seeds 2 and 3 would settle it.
13. **Place numbers have changed.** Older pages and tests that say "seed 2, place 1" mean another place. `was_place` in the json gives the old number.

![Eight seeds, before and after](crash_moves.png)

## The rule

1. Try the old point first (8 east, 130 south of the land's start). If it is good, it stays.
2. If not, try points on a 5 m grid, nearest first. Take the first good one.
3. Lay the crash field there and turn it as the game does. The point is good when all of this holds:

| What | Limit | Seed 1 has |
|---|---|---|
| Height between the fires and hull parts | at most 4 m | 3.3 m |
| Ground within 3 m of where he wakes | at most 12° | 8° |
| Ground under each hull part | at most 15° | 14° |
| Ground under any fire, log, find or crewman | at most 20° | **24°** |
| Open water | 8 m or more from every part | 92 m |
| Ice | 7 m or more from the hull middles, 2 m from fires and from him; one small thing may lie on it | **two things** |

- The limits are my own choice.
- The search looked up to 500 m out. It never needed more than 84 m.

## The sleeper places that change

I kept every old place in the world that is still good from the new crash. **20 of 120 change, on 17 seeds:**

- Place 1 on seeds 2, 7, 8, 14, 16, 18, 22, 26 and 38.
- Place 2 on seeds 8, 30, 31, 32 and 40.
- Place 3 on seeds 6, 7, 9, 23, 25 and 40.

These are the old numbers. In the new list the easy places come first, so a place can have a new number. The list says which number it had (`was_place`). All 120 pass the copy of the game's own check as listed, and the Watcher sees all 120.

## For Coder 3

- [crash_places_game_40.json](crash_places_game_40.json): the crash point in the scene, the expected turn, the Watcher's seat, and three sleeper places per seed.
- [crash_and_sleepers_game_40.txt](crash_and_sleepers_game_40.txt): the same in the short form of `first_sleepers_game_40.txt`. The second and third numbers of a line are the crash point.
- **These two lists only work together.** Do not mix them with the old crash point.
- `startSiteM` is one number for all seeds today. It has to be read per seed. Seed 1 keeps (8, -130).

## All seeds

"What was wrong" is about the old point. The crash point is in metres east and north in the scene.

| Seed | What was wrong | Crash point | Moved | Turn | Places that change | Easy places |
|---|---|---|---|---|---|---|
| 1 | steep, ice | 8, -130 | 0 m | 195° | none | 2 |
| 2 | uneven, steep | -12, -85 | 49 m | 195° | 1 | 1 |
| 3 | ice | -27, -115 | 38 m | 120° | none | 2 |
| 4 | water, ice | -22, -165 | 46 m | 120° | none | 3 |
| 5 | good | 8, -130 | 0 m | 150° | none | 3 |
| 6 | steep, water, ice | -22, -120 | 32 m | 120° | 3 | 0 |
| 7 | uneven, steep | 18, -105 | 27 m | 285° | 1, 3 | 2 |
| 8 | uneven, steep | 8, -65 | 65 m | 240° | 1, 2 | 1 |
| 9 | steep | 18, -130 | 10 m | 150° | 3 | 3 |
| 10 | water, ice | -22, -150 | 36 m | 90° | none | 1 |
| 11 | good | 8, -130 | 0 m | 105° | none | 3 |
| 12 | water, ice | -7, -90 | 43 m | 195° | none | 3 |
| 13 | good | 8, -130 | 0 m | 105° | none | 3 |
| 14 | water, ice | -17, -50 | 84 m | 315° | 1 | 2 |
| 15 | uneven, steep | -17, -130 | 25 m | 255° | none | 2 |
| 16 | ice | -7, -175 | 47 m | 60° | 1 | 2 |
| 17 | ice | 13, -115 | 16 m | 240° | none | 3 |
| 18 | water, ice | -12, -120 | 22 m | 195° | 1 | 3 |
| 19 | water, ice | 18, -165 | 36 m | 15° | none | 1 |
| 20 | water, ice | 3, -160 | 30 m | 105° | none | 3 |
| 21 | uneven, steep | 13, -100 | 30 m | 270° | none | 3 |
| 22 | steep, water, ice | 3, -110 | 21 m | 240° | 1 | 2 |
| 23 | water | 3, -130 | 5 m | 165° | 3 | 3 |
| 24 | good | 8, -130 | 0 m | 330° | none | 3 |
| 25 | uneven, steep | 38, -95 | 46 m | 270° | 3 | 3 |
| 26 | uneven, steep | -12, -105 | 32 m | 240° | 1 | 2 |
| 27 | good | 8, -130 | 0 m | 210° | none | 3 |
| 28 | ice | 8, -135 | 5 m | 135° | none | 2 |
| 29 | water | 13, -135 | 7 m | 270° | none | 2 |
| 30 | uneven, steep | -12, -80 | 54 m | 255° | 2 | 3 |
| 31 | steep | 3, -130 | 5 m | 30° | 2 | 2 |
| 32 | uneven, steep, water, ice | -37, -175 | 64 m | 210° | 2 | 3 |
| 33 | steep | 8, -140 | 10 m | 270° | none | 3 |
| 34 | good | 8, -130 | 0 m | 135° | none | 3 |
| 35 | uneven, steep | -12, -100 | 36 m | 210° | none | 1 |
| 36 | steep | -7, -135 | 16 m | 150° | none | 3 |
| 37 | uneven, steep | 8, -110 | 20 m | 285° | none | 3 |
| 38 | uneven, steep | 8, -100 | 30 m | 240° | 1 | 3 |
| 39 | good | 8, -130 | 0 m | 270° | none | 2 |
| 40 | uneven, steep | -17, -85 | 51 m | 225° | 2, 3 | 3 |

## To repeat

`tools/level/ld_gen8/crash_place.py` (the rule, the lists, the picture) and `crash_sleepers.py` (the sleeper places from the new points). The land files are not in the repository.
