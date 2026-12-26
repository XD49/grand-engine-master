# Check: LD-REBUILD-3, 300 m from the mother's gate, stack heights and markers

**PASS WITH NOTES.** The 300 m rule holds on all 50 seeds by my own count. The notes are about what the page leaves out in parts 2 and 4.

Checked at `63436ce64`, `reports/level/ld-rebuild-3/README.md`. I used my own count on the delivered maps: 50 seeds for the rule, and seeds 1, 5, 6, 8, 12, 19, 28 and 40 for stacks and markers. Park read to add 336.

1. **A third place fails the marker rule, and the page does not name it.** White Table on seed 28 shows from 10 of 24 sides with stack, mast line and top mast together. It is in `numbers.json` (`stack_three_more_seeds`), and my count also gives 10. Part 4 names only two failures, because it counts only the five seeds. Over all eight seeds that were run it is 61 of 64 places. By my count Wind Gap on seed 28 also falls just short, 11 against the page's 12.
2. **The top mast often stands far from the daughter, and the page does not give the distance.** On the 40 places it is about 210 m away in the middle case. It is over 200 m away on 22 of 40. It is over 400 m away on at least four: White Table on seed 5, Still Lake on seed 8, The Cut on seed 12, Wind Gap on seed 6. So the 38 of 40 counts that a mast of the place shows, not that the daughter is marked. Only the picture gives distances, 263 m and 217 m, and only for two places.
3. **Seed 26 breaks the page's own line for "worse".** The line is "climbs over 8 m, and more than before". Great Step on seed 26 goes from 9.0 to 9.6 m. The page lists it as no worse. By that line it is 12 of the 15 seeds, not 11. The total of 14 seeds stays, because seed 26 is already in it.
4. **"The rail helps least" is not true for Closed Bowl on seed 28.** The page's own table gives the rail 9 sides there and the 30 m stack 3. Over the 40 places the rail shows from more sides than the 30 m stack on 16.
5. **The sight limit is still broken on five places by my count, not two.** Great Step and Wind Gap on seed 20 are 5 in both counts. My count adds The Cut on seed 1 (4), The Cut on seed 33 (5) and Great Step on seed 43 (5). The page gives my number for the old maps only.

**Holds up, 300 m rule (my own count):**
- No edge under 300 m on 400 places, nearest 303 m. Before it was 15 places on 15 seeds, Great Step on 14 and The Cut on seed 19.
- The code asks it of every place, The Cut too: `fit` in `eight.py` drops any place with an edge under 300 m.
- All 400 edge distances, gate distances and ground climbs agree with `numbers.json`.
- 39 places moved on 15 seeds. 11 daughters on ground over 8 m, before 8. 12 eased seeds, and seed 20 at step 4.
- Great Step's daughter is within 800 m of the gate on 16 seeds, The Cut's on 8. Home is inside The Cut's ring on seeds 12, 15, 19, 20, 27 and 40.

**Holds up, stack heights (my own finer lines of sight):**

| Stack | Page | My count |
|---|---|---|
| 12 m | 3 of 40 | 3 |
| 30 m | 12 | 11 |
| 45 m | 14 | 13 |
| 60 m | 21 | 19 |
| 80 m | 26 | 23 |
| 100 m | 29 | 27 |

- Most single heights agree within a few metres. Three do not: Closed Bowl on seed 5 (page 106 m, mine 151 m), White Table on seed 8 (75 and 95 m), The Cut on seed 8 (27 and 44 m). So one place's height is a rough figure. The conclusion does not change.

**Holds up, markers:** stack 18, stack and mast line 26, all three 38 of 40, the same in my count. Stack and top mast is 34 on the page and 33 in mine. The two hidden places give 15 and 18 sides in both.

**LD-REBUILD-2 mends (`af89b1425`):** all five notes are mended.

**Pictures:** all six opened. They agree with the page, and each says it is not from the game.

**Not checked:** the rail table and the stations, the straight border numbers, and the "landform smaller by over 15 %" line for seeds 1 and 44. Fog and trees are in nobody's count, and the page says so.

**For the Lead:** the marker rule is on your card with 38 of 40. Notes 1 and 2 belong beside that number.
