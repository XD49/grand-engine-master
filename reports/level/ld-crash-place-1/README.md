# LD-CRASH-PLACE-1: where the crash stands on seeds 1 to 40

**Counted on the land the game has today. Not the 8 km land.** Counted, not run in the game.

**The rule finds a dry, gentle crash place on all 40 seeds. Seed 1 does not move, and its three sleeper places stay the same.** Nine seeds stay (1, 5, 11, 13, 24, 27, 31, 34, 39). The other 31 move 5 to 67 m, most of them about 30 m.

## Weak points first

1. **Nobody has seen these places in the game.** I counted the bare ground on 1 m squares, with the crash model's own points. I guessed the middles of the three hull parts to about 2 m.
2. **The game turns the wreck by itself** to the turn with the least height between fires and hulls. I copied that rule. If fine snow changes the game's pick, the field lies differently than I counted. The turn I expect is in the list, so Coder 3 can compare it.
3. **Seeds 2 and 3 move, 49 and 40 m.** Their old crash points were bad: seed 2 on a slope, seed 3 on ice. The tests that ran there must run again.
4. **The reserve for the first play (seed 2, place 1) is gone.** Use seed 2, place 1 of the new list.
5. **Seed 6 has no easy sleeper place.** Every other seed has one or more.
6. **The Watcher's line to the wake place changes on five seeds.** Lost on 8 and 14, won on 7, 26 and 32. In all, 35 of 40 have a free line, and 34 had one before.
7. Rocks are not in the count.

![Eight seeds, before and after](crash_moves.png)

## The rule

1. Try the old point first (8 east, 130 south of the land's start). If it is good, it stays.
2. If not, try points on a 5 m grid, nearest first. Take the first good one.
3. Lay the crash field there and turn it as the game does. The point is good when all of this holds:

| What | Limit | Seed 1 has |
|---|---|---|
| Height between the fires and hull parts | at most 4 m | 3 m |
| Ground within 3 m of where he wakes | at most 12° | 8° |
| Ground under each hull part | at most 15° | 14° |
| Ground under any fire, log, find or crewman | at most 20° | 16° |
| Open water | 8 m or more from every part | 96 m |
| Ice | 7 m or more from the hull middles, 2 m from fires and from him; one small thing may lie on it | one |

- The limits are set round seed 1, because that is the place we know.
- The search looked up to 500 m out. It never needed more than 67 m.

## The sleeper places that change

I kept every old place in the world that is still good from the new crash. **19 of 120 change, on 17 seeds:**

- Place 1 on seeds 2, 3, 7, 8, 14, 18, 22, 26 and 38.
- Place 2 on seeds 8, 30 and 32.
- Place 3 on seeds 6, 7, 9, 17, 23, 25 and 40.

All 120 pass the copy of the game's own check as listed, and the Watcher sees all 120. In the new list the kept places come first, so a place can have a new number. The list says which number it had (`was_place`).

## For Coder 3

- [crash_places_game_40.json](crash_places_game_40.json): the crash point in the scene, the expected turn, and three sleeper places per seed. The same form as `sleepers_game_land_40.json`.
- [crash_and_sleepers_game_40.txt](crash_and_sleepers_game_40.txt): the same in the short form of `first_sleepers_game_40.txt`. The second and third numbers of a line are the crash point.
- **These two lists only work together.** The new sleeper places are counted from the new crash points. Do not mix them with the old crash point.
- `startSiteM` is one number for all seeds today. It has to be read per seed. Seed 1 keeps (8, -130).

## All seeds

"What was wrong" is about the old point. The crash point is in metres east and north in the scene.

| Seed | What was wrong | Crash point | Moved | Turn | Places that change | Easy places |
|---|---|---|---|---|---|---|
| 1 | good | 8, -130 | 0 m | 180° | none | 2 |
| 2 | uneven, steep | -12, -85 | 49 m | 195° | 1 | 1 |
| 3 | ice | -27, -150 | 40 m | 135° | 1 | 1 |
| 4 | water, ice | -22, -165 | 46 m | 120° | none | 3 |
| 5 | good | 8, -130 | 0 m | 150° | none | 3 |
| 6 | steep, water, ice | -22, -120 | 32 m | 120° | 3 | 0 |
| 7 | uneven, steep | 13, -100 | 30 m | 285° | 1, 3 | 3 |
| 8 | uneven, steep | 8, -65 | 65 m | 240° | 1, 2 | 1 |
| 9 | steep | 8, -135 | 5 m | 0° | 3 | 3 |
| 10 | water, ice | -12, -155 | 32 m | 105° | none | 1 |
| 11 | good | 8, -130 | 0 m | 105° | none | 3 |
| 12 | water, ice | -7, -100 | 34 m | 195° | none | 3 |
| 13 | good | 8, -130 | 0 m | 105° | none | 3 |
| 14 | ice | -7, -65 | 67 m | 270° | 1 | 2 |
| 15 | uneven | -17, -130 | 25 m | 45° | none | 2 |
| 16 | ice | 38, -165 | 46 m | 255° | none | 3 |
| 17 | ice | 18, -115 | 18 m | 240° | 3 | 3 |
| 18 | water, ice | -12, -120 | 22 m | 195° | 1 | 3 |
| 19 | water, ice | 18, -165 | 36 m | 15° | none | 1 |
| 20 | water, ice | 3, -160 | 30 m | 105° | none | 3 |
| 21 | uneven, steep | 13, -100 | 30 m | 270° | none | 3 |
| 22 | steep, water, ice | 3, -110 | 21 m | 240° | 1 | 2 |
| 23 | water | 8, -135 | 5 m | 60° | 3 | 3 |
| 24 | good | 8, -130 | 0 m | 330° | none | 3 |
| 25 | uneven, steep | 38, -95 | 46 m | 270° | 3 | 3 |
| 26 | uneven, steep | -2, -100 | 32 m | 225° | 1 | 2 |
| 27 | good | 8, -130 | 0 m | 210° | none | 3 |
| 28 | ice | 3, -135 | 7 m | 135° | none | 2 |
| 29 | water | 13, -135 | 7 m | 270° | none | 2 |
| 30 | uneven, steep | -12, -80 | 54 m | 255° | 2 | 3 |
| 31 | good | 8, -130 | 0 m | 30° | none | 3 |
| 32 | uneven, steep, water, ice | -52, -140 | 61 m | 15° | 2 | 3 |
| 33 | steep | 3, -140 | 11 m | 270° | none | 3 |
| 34 | good | 8, -130 | 0 m | 135° | none | 3 |
| 35 | uneven, steep | -12, -100 | 36 m | 210° | none | 1 |
| 36 | steep | 3, -140 | 11 m | 165° | none | 3 |
| 37 | uneven, steep | 8, -110 | 20 m | 285° | none | 3 |
| 38 | uneven, steep | 8, -100 | 30 m | 240° | 1 | 3 |
| 39 | good | 8, -130 | 0 m | 270° | none | 2 |
| 40 | uneven, steep | -7, -90 | 43 m | 225° | 3 | 2 |

## To repeat

`tools/level/ld_gen8/crash_place.py` (the rule, the lists, the picture) and `crash_sleepers.py` (the sleeper places from the new points). The land files are not in the repository.
