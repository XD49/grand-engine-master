# LD-PLAY-MAP-3: the dry way to each sleeper

**Counted on the land the game has today. Not the 8 km land.** Counted, not played. The crash places are the new ones of LD-CRASH-PLACE-1. Seed 1 is the same in both lists. **On seeds 2 and 3 this crash place is not in the game yet:** there the maps do not fit a play today.

**The land files agree with the game: there is open water on the straight line on seed 1.** I find 19 m of it, 174 to 192 m from the crash. The bot found 24 m, 173 to 197 m. The fault is in how my list was worded, and in what it left out.

## Weak points first

1. **46 of the 120 near places have open water on the straight line from the crash.** On 11 seeds this is place 1. No list of mine said so.
2. **A detour rule of 50 m does not catch this.** Only 5 of the 120 fail it. Seed 1, place 1 passes easily: the shortest dry way is only 4 m longer.
3. **Seed 2, place 3 fails, and not because of water.** A steep bank stands across the way. A person must walk about 617 m, not 410.
4. **The list in the game today is worse.** 10 of its 120 fail: 4 are too long, and on seeds 12 and 20 all six fail because the crash itself stands in water. The new crash list cures seeds 12 and 20.
5. **My edges are up to 5 m off the game's.** My ground has one point per metre. The way on the map stays 15 m clear of open water for that reason.
6. **The bot crossed on ice that is too thin to trust.** It is 3 to 5 cm there, with small open patches, and he got a little wet. The game needs 5 cm to carry him. My crossing is 15 m farther west, on 15 cm.
7. **The minutes are a guess,** 1.7 m/s and slower uphill. The bot walked 401 m in 230 s, where I would say 4.5 minutes. So a runner may be faster than my number.
8. **Rocks are not in the count,** and nobody has walked these ways in the game.

9. **"ok" in the lists does not prove a dry way in the game.** I kept 3 m from open water, and my edges can be 5 m off. With 8 m the Checker counts 8 failures on the new list, not 5: also seed 10 place 3, seed 12 place 2 and seed 19 place 1.
10. **5 cm of ice carries him only with an empty pack.** With a full pack he needs 7.2 cm (SYS-ENV-1). The thinnest on any of these ways is 7.0 cm, on seed 31 place 3.

## 1. Why my sheet and the game disagree

- My list has a column "ice on the way". It is counted on **the easiest way round**, not on the straight line. The list never said that, and it gives no points to walk by.
- So "19 m of ice, no open water" was true for a way that nobody could see from the list. On its first run the bot walked straight. After that it crossed on the ice, 15 m west of the straight line.
- That way also passed 1 m beside open water. That is too close to be a safe answer.
- The map of LD-PLAY-MAP-1 does show the open water, and its text says to cross left of it. The map is right. The list is what misled.
- The rule for ice is the same in both: under 5 cm is open water.

**The bank at (28, 170):** my land has it too. It is the end of a wall of 45 to 55 degrees that runs west from there. LD-PLAY-MAP-1 did not warn of it. The way goes round its right-hand end, near (59, 167), where the ground is about 26 degrees and he crosses it slantwise.

**Do my other pages share the fault?**

| Page | Share it? |
|---|---|
| Near sleeper places (LD-RAID-GROUND-1, LD-SLEEPER-GAME-2, LD-CRASH-PLACE-1) | Yes. "Ice on the way" is for the easiest way. 46 of 120 have open water on the straight line, in the new list and in the old one. |
| Far sleeper places (LD-SLEEPER-FAR-1) | Yes, the same column. On seeds 1 to 3 I could check 91 of 130: 13 have open water on the straight line. The rest, and seeds 4 to 40, are not checked. |
| Crash places | No. Each stands on land. The nearest open water is 10 m from the crash (seed 12) and 12 m (seed 20). |
| Things for the beat (LD-BEAT-PLACE-2) | No. None of the 413 stands in water or on ice. But the walks used to count them are not checked for water here. |

## 2. The dry ways

| Seed, place | Straight | Dry way | Minutes (guess) | Height above the crash | On ice | Open water on the straight line |
|---|---|---|---|---|---|---|
| **1, place 1** | 361 m | **400 m** | 4.5 | **24 m up** | 20 m | 19 m |
| 1, place 2 | 447 m | 464 m | 4.9 | 14 m up | 215 m | 46 m |
| 1, place 3 | 379 m | 382 m | 4.5 | 14 m down | 20 m | none |
| 2, place 1 | 328 m | 328 m | 3.3 | 4 m up | 16 m | none |
| 2, place 2 | 442 m | 447 m | 4.7 | 8 m down | 223 m | none |
| 2, place 3 | 410 m | 617 m | 7.3 | 62 m up | none | none |
| 3, place 1 | 419 m | 421 m | 4.5 | 14 m up | none | none |
| 3, place 2 | 440 m | 445 m | 4.5 | 12 m down | none | 85 m |
| 3, place 3 | 405 m | 492 m | 6.1 | 31 m up | none | none |

These are the ways a person would take: gentle, and 15 m clear of open water. The rule in part 3 uses the shortest dry way, which may be steeper.

**Seed 1, place 1, in the game's own numbers (x, z):** (8, -130), (-14, 43), (-14, 61), (2, 98), (17, 124), (59, 167), (64, 189), (28, 230). He is on ice between the second point and the third.

![Seed 1](dry_ways_seed1.png)

![Seed 2](dry_ways_seed2.png)

![Seed 3](dry_ways_seed3.png)

## 3. The rule for the sleeper check

I propose two parts, because the first alone misses seed 1:

1. **The shortest dry way is at most 50 m longer than the straight line.** If not, choose another place. Dry means 3 m or more from open water; ice of 5 cm or more counts as dry. Ground over 40 degrees is not walked.
2. **If the straight line crosses open water, the list says so,** with the metres from and to. Then a bot, a map and a tester know that they need a way round.

| | New list | List in the game today |
|---|---|---|
| No dry way at all | 0 | 6 (seeds 12 and 20) |
| More than 50 m longer | 5 | 4 |
| **Fail part 1** | **5 of 120** | **10 of 120** |
| Marked by part 2 | 46 of 120 | 46 of 120 |

- The five in the new list: seed 2 place 3 (166 m longer), seed 23 place 3 (57), seed 26 place 2 (56), seed 29 place 3 (200), seed 33 place 2 (84).
- A person who also avoids steep ground walks more than 50 m extra on 11 of the 120.
- I have not chosen new places for the five. That changes the list Coder 3 is given, so the Lead decides.
- 75 of the 120 shortest dry ways use ice somewhere.

**Taken further in [LD-SLEEPER-LIST-3](../ld-sleeper-list-3/README.md):** the Lead said yes to the rule, and that list uses 8 m and 7.2 cm.

**Files:** `far_places_line_water.txt` and `beat_things_ground.txt` are the checks of the far places and the beat things (`tools/level/ld_gen8/dry_far.py`). `near_places_new_list.txt` and `near_places_list_in_game.txt` have all 120 lines each. `dry_ways_seeds1-3.json` has the points of the nine ways, in metres from the crash.

To repeat: `tools/level/ld_gen8/dry1.py` (the count) and `dry_draw.py` (the maps). The land files are not in the repository.
