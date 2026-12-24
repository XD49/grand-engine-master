# Check: LD-MARK-4, the mast on the slope, counted again

**PASS WITH NOTES.** "8 of 40 thrown away" repeats exactly. But the snow drift that saves six more worlds is much longer than the page says, and that is the question for the director.

Checked at `fb0e7a222`: the page, `counts.txt`, `good_seeds.json` and all four scripts. I ran the count again on the saved spot results. I measured the ground at the mast and in front of the climb again on the land of the listed worlds. I did not test the 636 spots again, and I ran no Unity.

1. **The drift does not end after 14 m.** The page says "at most about 2.6 m of snow, on 14 m in front of the wall". That is the depth at 14 m out. The land keeps falling there, so the snow would end in a step of up to 2.7 m, across the way he climbs. I took the shortest drift among all passing spots of each world:

   | Seed | Drift at 20 degrees ends after | Deepest | With a 35 degree face after 14 m it ends after |
   |---|---|---|---|
   | 14 | 43 m | 3.0 m | 23 m |
   | 16 | 44 m | 2.9 m | 23 m |
   | 23 | 23 m | 0.7 m | 16 m |
   | 27 | 46 m | 3.4 m | 24 m |
   | 35 | 33 m | 2.0 m | 20 m |
   | 39 | 53 m | 3.6 m | 25 m |

   - At the spots that `good_seeds.json` lists for these worlds it is worse: 23 to 83 m long, up to 6.8 m deep on seed 35.
   - The page says it did not check the land after filling. It does not say that 14 m is too short.
   - So "2 of 40" holds only if a drift of this size, or a steep face, is allowed.
2. **The slope in front of the mast's foot is not tested.** `mark4b.py` looks 5 m to both sides and 5 m back, not forward. Forward, four listed worlds are steeper than the 22 degrees of rule 5: seeds 7 (24.5), 21 (23.0), 32 (26.3) and 40 (23.5). Art's question about the skids should have these numbers.
3. **`foot_slope_deg` in `good_seeds.json` is the foot of the climb, not of the mast.** Seed 3 says 19.3, and the ground at its mast is about 5. The mast's slope is in `counts.txt` only. A coder would take the wrong one.
4. **One limit is missing from "The rule now".** The script also wants the marked way at least 250 m from every other way up. It costs no world.
5. **The numbers for 3.5 minutes, 3 minutes and 300 m are not in `counts.txt`.** I counted them: 14, 23 and 12 lost, as the page says.

**Holds up:**
- All 130 lines of the count, and the table of 32 worlds against it.
- The corrected side stay (`ground()` in `mark4b.py`): it ends 15 m beside the mast. The rise behind the mast agrees with my own measure within 0.1 m on all 32.
- 12 worlds use the level mast file and 20 the one for 3 to 6 m. No world needs the third.
- The limit to the Watcher threw away 9 of the 14.
- 9% to 36% for 8 of 40, and about 500 seeds a night from the page's own 55 seconds.
- My notes on LD-MARK-2 and LD-MARK-3 are on their pages.

**For the Lead:** the question on card ld-far-1 about the snow drift should have the real size, not 2.6 m on 14 m.

**Not proved:** walking times are a formula, and nobody has seen these places. The page says both.
