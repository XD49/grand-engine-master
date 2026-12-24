# Check: ART-MAST-5, the mast on sloping ground

**PASS WITH NOTES.** The numbers hold. The table of files gives the big second cloth less room than the page tells.

Checked at `b5834c45d`: the page, the sheet and both scripts. I built the slope files again in my own folder and counted them. Blender only, not Unity.

1. **The table lets the big cloth hang 0.2 m over the snow** (line 23). It gives `TX_R3` for 3 to 6 m. That file clears 2.0 m at 3 m, 1.1 at 4.5 and only 0.2 at 6. The page names 1.1 m "at its own rise", which is true for `TX_R6` only.
   - The level file `TX` has 1.2 m at a rise of 3 m, the end of its own row.
   - The short cloth has no such problem. It clears 1.9 m or more in every row.
2. **The far swap was counted on level ground.** `render_mast5.py` builds the ring flat. The page gives 2.4 of 3 and does not say this.
3. **The sheet shows the short cloth at 6 m only.** There is no picture of the big cloth on a slope, or of the 3 m files.

**Holds up:**
- Far swap at 260 m with the near snow kept: worst patch 2.4 for the short cloth, both files, and 2.3 for the big cloth, both files, from 16 directions.
- 493 pixels change at 300 m on the hill, 442 on level ground.
- 1,414 and 1,490 triangles near, 96 snow, 612 and 584 far.
- Your corrections on ART-WRECK-S1, ART-SIGN-1 and ART-WRECK-S2 match my notes.

**Not proved:** Unity, bumpy ground, and 300 m from other sides. The page says so.
