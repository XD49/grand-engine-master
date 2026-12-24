# Check: ART-MAST-3, the crossed cloth on the 16 m mast

**PASS WITH NOTES.** The crossed cloths do what the page says, from every side. The new far file does not: it is over the limit from 3 of 16 directions.

Checked at `36f54fad9`: the page, all four pictures and the three FBX files. I drew both cloths again with Art's scripts, all the way round in steps of 22.5 degrees. I ran no Unity.

1. **The new far file shows at 210 m from three directions.** Art's own four numbers repeat (2.2, 2.7, 2.8, 2.9). The misses lie in between. The limit is 3 grey steps:

| Turned | 22.5 | 112.5 | 247.5 | the other 13 |
|---|---|---|---|---|
| Two crossed, new far file, 210 m | **3.5** | **4.2** | **3.7** | 1.2 to 2.9 |
| The same at 260 m | 1.7 | 1.8 | 2.0 | not drawn |

   - So the commit text "a far twin that holds from every side" is wrong at 210 m.
   - It holds from these three at 260, 320 and 400 m.
2. **The single cloth's far file is over the limit from 10 of 16 directions,** not from one side. Four of those are only just over (3.0 to 3.1). The worst is 4.7. The four that Art drew are right.
3. **The wound sheet is 15% stronger than the single cloth from its end, not "a third".** The page's own table gives 276 against 239 at 300 m, and 150 against 131 at 400 m.
4. **The tent look is not only at 45 degrees.** At 22.5 and 247.5 the outline also has a wing on both sides.

Holds up:
- The two crossed cloths change 429 to 576 pixels at 300 m from all 16 directions. The single cloth falls to 223 from its ends. This is stronger proof than the page gives.
- The pixel numbers at 300 m for both cloths repeat exactly.
- The triangles are 1,422 near and 516 far. The snow foot is 96 more, as in ART-MAST-2.
- The cloth's lowest corner is 2.85 m up. The stays end 14 and 16 m out, on two sides.
- The solid shape and the light point are in both near files.

For the Lead:
- One cloth or two is the director's choice, and notes 1 and 2 do not touch it.
- Whichever he picks, its far file needs a repair, or a swap at 260 m instead of 210. I tested 260 m for the crossed cloths only, in the three bad directions.

Not proved: nothing was seen in the game. I did not draw the wound sheet or the 400 m pixel table again.
