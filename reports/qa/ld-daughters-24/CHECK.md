# Check: LD-DAUGHTERS-24, three daughters of each type (Level Designer)

**PASS WITH NOTES.** The counts hold on my own recount, and the three land faults are gone. Two rows of the fit table say more than was counted, and the mended land differs from the old one far more than "a little".

Checked at `2ef30f6c1`, 26 Dec, park read to add 397. I read the page, the rules page, the land page and the changed parts of the build spec. I recounted from `numbers.json` and from the 50 stored lands, tested the fit with my own solver run, and opened both new maps and the five land pictures.

1. **The "old rules" row leaves out two old rules.** Section 1 says it counts "the largest set that keeps all rules". `fit24.py` never asks for the 1000 m off the way or the six sectors round home. Section 2 lists both as old rules. So "middle 19, worst 16, 18 on 45 of 50 seeds" is a best case, and the true number under all old rules can be lower. "No seed holds 24" still stands.
2. **"Without any spacing" still keeps 600 m between places.** `fit24.py`, function `bad`, mode `no`. The row (12 seeds, 20, 22) should say 600 m.
3. **The mended land is not "a little different".** `ld-sound-land-1/README.md` gives that as the reason home moved on 8 seeds. I compared the old and new lands cell by cell. On the middle seed about 14 % of the land moved by more than 1 m, on seed 9 it is 31 %. The largest change is 299 m, on seed 9. The 26 seeds that had no plug changed just as much, so the outlet alone does not explain it.
4. **So the larger grid is not shown to leave the land unchanged.** `ld-handover-1/README.md` line 69 tells the coder to count from the middle "so that a larger grid does not change the land". The tool does count from the middle, and the lands still changed. I did not find which of the mends does it.
5. **The candidates are thinned more than the page says.** The page says "every spot". The tool takes one spot in each 98 m block. Where a type has more than 400, it keeps the best in each 157 m square. That touches The Cut on all 50 seeds, Great Step on 18 and Long Spur on 17, and Long Spur is the shortest type. The message to me names only the 80 m step.

**Holds up:**
- 1200 daughters, three of each type on every seed.
- No seed holds 24 under the counted old rules. By each type alone, only seed 24 could. My run without the 80 m step gives 23 there, proved best. Six more seeds (10, 13, 18, 36, 39, 42) also give the page's number.
- 120 weak spots (51 Closed Bowl, 38 Long Spur), least 41 %.
- 42 without rail, on 20 seeds, split by tier as written. Seed 45 has six. 330 lines need 25 %.
- 100 of 600 new squares and 117 of 900 in all climb over 8 m, worst 33.6 m.
- Spacing 1200, 1050 and 900 m on 36, 8 and 6 seeds. Nearest pair 749 m, seed 29. Patrol circles meet 12 times on the middle seed, 18 at most.
- 900 m from home, 657 m and 306 m from the gate. The order is let go on seeds 10, 11, 27, 34 and 41, and never past the tier before.
- The patrol shares, the walking table and Still Lake after Closed Bowl on 44 seeds.
- The river rule moves 277, the most 629 m. No levelled 40 m has a river in it. 309 squares touch one.
- **The land, by my own water count:** no dry hollow on any of 50 seeds, no outlet on the land, and 196 m or more to the grid's end (seed 41). Home moved on the eight seeds named, the peak on none.
- My five notes on LD-SOUND-LAND-1 are worked in.
- All pages say on their first lines that this is not the game's land.

**Not checked:** the rail lengths and the nearest rail to home on the maps themselves, the 25 of 800 beside a walk, the spacing table for 900 to 1600 m by the placing tool, the easier-rules row (33 seeds) with my own solver, and the build spec from end to end.

**Not tested by anyone, and the pages say so:** the casts, two PCs, a built game, the mended land on Mono, and walking it.

**For the Lead:** the card for the director should not call 19 and 18 exact. "At most" is true.
