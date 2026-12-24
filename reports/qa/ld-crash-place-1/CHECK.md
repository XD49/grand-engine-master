# Check: LD-CRASH-PLACE-1 version 2, where the crash stands on seeds 1 to 40

**PASS WITH NOTES.** The faults of version 1 are gone, and my own run gives the same answer on all 40 seeds. The list can go to Coder 3.

Checked at `a6ea7ddf0`: the page, both lists, the script and the picture. I ran the rule again on the Level Designer's land files, for the old and the new points. I did not run Unity.

1. **The list covers seeds 1 to 40 only.** The page does not say what the game does with any other seed. Without the rule in the game, such a world gets the old point, which was good on only 7 of these 40.
2. **The turn is still not compared with the game.** The page says that nobody has seen the places. One log line of the turn on seeds 2 and 3 would settle it.
3. **The place numbers have changed.** "Seed 2, place 1" is not the old one. Every older page or test that names a place by number needs `was_place`. The page says it, but old pages do not.

**Holds up:**
- The hull middles are those of the game's model.
- Points, turns and near ties: the same on all 40. Limits hold on 39, also for every near tie. Seed 1 breaks two, as the page says.
- 16 points differ from version 1. 8 stay, the furthest moves 84 m, the median is 31.
- 95 easy places, 49 with ice, at most 60 m. Only seed 6 has none. 20 places change, on 17 seeds.
- The Watcher sees all 120 sleeper places by the list. My run of its line to the wake place gives 34, and 35 before.
- The json and the text file agree.

**Not proved:** anything in the game, and walking on ice.

---

## Older check

### Check: LD-CRASH-PLACE-1, where the crash stands on seeds 1 to 40

**SEND BACK.** The middles of the hull parts were guessed. With the middles from the game's own model, six of the 40 places break the page's own limits, and seed 1 is one of them.

Checked at `56cef4b60`: the page, both lists, the scripts and the picture. I ran the rule again, read-only, on the Level Designer's own land files. I read the hull middles in Blender from `CrashSite_v02.fbx` on `survival/sleeper-1` (`b3becce2b`). I did not run Unity.

1. **The guess is up to 4 m off, not "about 2 m".** The game turns the wreck by these middles (`CrashWatchRig.cs`, `HULL_Mid`, `HULL_Nose`, `HULL_Tail`).

| Part | Guess (`crash_place.py:6`) | Model | Off by |
|---|---|---|---|
| Mid | 14, 2 | 14.8, 4.0 | 2.2 m |
| Nose | 23.5, 37 | 23.1, 35.1 | 1.9 m |
| Tail | 17, -42 | 15.8, -38.2 | 4.0 m |

2. **With the model's middles the wreck turns another way on six seeds:** 1, 10, 15, 32, 33 and 36. On 15 and 33 it is nearly the other way round.
3. **Six places then fail the page's own limits:**

| Seed | Turn on the page | Turn with the model | What breaks |
|---|---|---|---|
| 1 | 180° | 195° | 24° under a part (limit 20), two things on ice (limit one) |
| 10 | 105° | 90° | 34° under a part, water 4 m away (limit 8), ice 6.7 m from a hull middle (limit 7) |
| 16 | 255° | 255° | 17° under a hull part (limit 15) |
| 32 | 15° | 0° | 48° under a part, 15.3° under a hull part |
| 33 | 270° | 90° | 28° under a part |
| 36 | 165° | 195° | 27° under a part |

4. **So "seed 1 does not move" does not hold with the page's limits.** The limits were set round seed 1's numbers, and those numbers come from the guess. Run as written with the model's middles, the rule moves seed 1, and picks another point on 11 seeds in all: 1, 3, 7, 10, 16, 17, 23, 28, 32, 33 and 36.
5. **The turn is close to a tie on some seeds.** On 14, 27 and 31 it also changes when the height is read between the 1 m points instead of at the nearest one. I found no game log of the turn on today's land. The four on the branch are from 20 December.
6. **On four seeds the Watcher moves to another mountain, and the page does not say so.** The game looks for the highest ground within 4 km of the crash, so a small move of the crash can change the mountain.

| Seed | The Watcher's seat moves | Distance from the crash |
|---|---|---|
| 2 | 3.1 km | 2.2 to 3.1 km |
| 7 | 4.3 km | 2.8 to 3.2 km |
| 8 | 2.3 km | 2.0 to 3.2 km |
| 25 | 2.3 km | 2.4 to 3.1 km |

7. **The line from the Watcher to the wake place has no number in any file.** "35 of 40" and the five seeds that change can not be checked.
8. **On seeds 8 and 19 the first place in the list is not easy,** though a later one is. The page does not say so.
9. **The ice on the way is still not on the page.** 53 of the 96 easy places have ice on the way, up to 60 m.

**Holds up:**
- The first line says which land it is.
- With the guessed middles, my run of the rule gives the same 40 points and turns.
- The table, the json and the text file agree on all 40 seeds. 19 places change, on 17 seeds.
- Every place kept from the old list stands on the same spot in the world.
- Seed 6 is the only seed with no easy place. Before, there were five.
- The rule reads the land. It serves no hand-made plan.

**For the Lead:** please do not put this list into the game yet. The first play on seed 1 at (8, -130) is not changed by this page.

**Not proved:** any of these places in the game.
