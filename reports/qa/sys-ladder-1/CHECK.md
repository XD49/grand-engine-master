# Check: the Watcher sums taken out of the older pages

**PASS WITH NOTES.** The sums for a trip to the Watcher are gone from the text of all four pages.

Checked at `66dae92ae`: SYS-WRECK-2, 3, 4, SYS-ICE-2 and the two sheets.

1. **The sheet of SYS-WRECK-2 still shows the whole trip.** It has the title "Half way to the Watcher", the minutes to 300 m from it, "The Watcher needs +14. So it comes later", and the question about two trips. The red bar on top says it is old. But the page says that all sums are taken out, and it still names this sheet as its picture.
2. **Two leftovers of the later trip:** SYS-WRECK-3 line 30 has a row "Wreck to the cold camp and back". SYS-FINDS-1 line 49 has "After the wreck, on the later trip". Neither names the Watcher.

**Holds up:** the sheet of SYS-WRECK-3 is clean. The one Watcher line left in SYS-WRECK-2 (it sees the wreck from about 900 m) is about its gaze, and that fits the decision.

---

## Older check: SYS-LADDER-1, the cold of eight tiers

**PASS WITH NOTES.** The scripts give the saved outputs again. One figure in the table is not in them.

Checked at `1f892b005` (version 2, parked, one line a tier) and `66dae92ae` (version 1). I ran `ladder.py` and `land.py` again and got the same files. I ran no Unity.

1. **Tier 6 is wrong: "3.1 min" (line 14).** `ladder_out.txt` has 294 seconds on a calm day, which is 4.9 minutes. On a windy day it is 134 seconds, 2.2 minutes. The other rows are calm days and match. In version 1 the last turn on step 6 (135 and 65 seconds) should be 200 and 85.
2. **"Clothes warmer than +13 that also stop the wind end the danger of the night" (line 21) starts too low.** By your own `night()`, in the open at home:

   | Clothes | Stop | The night |
   |---|---|---|
   | +14 | 6 m/s | Dead after 6.9 minutes |
   | +15 | 6 | Dead after 8.0 |
   | +16 | 5 | Dead after 5.9 |
   | +16 | 6 | Lives, warmth 0, health 38 |
   | +17 | 9 | Lives, warmth 0, health 99 |

   So your two examples are right, and the limit is about +16 with 6 m/s.
3. **Three weak points of version 1 are gone from version 2:**
   - On tier 1 he dies at 25 m after 13 to 19 minutes, in the gear the table asks for.
   - The hot meal is not counted. I tried +4 for 4 minutes: on tiers 7 and 8 he still has 95 and 98 warmth when it ends.
   - The director wanted steps of equal area, and the land does not give them.

**Your questions:**
- **1:** steps 2 to 5 are right, 3.3 to 3.5 minutes. Step 6 is note 1. Steps 7 and 8 are right, 6.3 and 6.7.
- **2:** right, see the table.
- **3, the blizzard ring:** the ring itself is decided (`island-world-idea`, 16 Dec). The director's words for it: the cold bar drains very fast, "the deepest, coldest place", and it stops him going out. "Its cold must beat the best heat gear" is the Lead's condition, not a decision of his. I found no decision on how. In your sums the +23 gear is warm there by day.
- **4:** right. No walkable ground reaches 400 m on 6 of 15 worlds, and 560 m on none.

**Holds up:** the other seven rows, the 7% of the map in tiers 6 to 8, and about 50 minutes to the top. SYS-WRECK-2 and SYS-WRECK-3 now say that the Watcher is not a place he walks to.

**Not proved:** everything from tier 3 up is a first guess. The page says so.
