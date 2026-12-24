# ART-MAST-6: the mast's foot on 11, 17, 22 and 26 degrees

**Yes, the two skids bridge all four slopes. 26 degrees is the limit for the short cloth (S).** So the foot is no reason to throw a world away.

![sheet](sheet.jpg)

*Blender, not the game. The hill is an even slope right under the foot, with no flat place.*

## Cons first

1. **At 26 degrees the front of the skids stands 1.0 m over the snow,** on two short posts. It looks like a built platform on a hill. I still believe it, but that is my eye; the Lead and the director should look.
2. **I had to change the foot's snow.** Its edge stood in the air when the hill was not exactly the file's own slope. Now it runs 2 m further out and into the ground. The mast itself is the same.
3. **The table for choosing the file is new.** The old one let the level file stand on 11 degrees, and there its snow looked like a shelf.
4. **The back wire ends only 0.6 m under the snow** at 2 m rise with R3 and at 5 m rise with R6. A dip at that spot would show its end.
5. **My hill rises straight behind the mast.** The Checker also tried 5 degrees of side lean: it holds up to 17 degrees of slope. On 26 degrees with that lean, the snow's edge leaves the ground by 16 cm, about 7 m behind the mast. Real bumps were not tested.
6. **The big cloth (X) still touches the snow on the steepest hills,** from about 7.5 m rise. The short one (S) does not.
7. **Nothing was tried in Unity.**

## The foot in numbers

| Slope | Ground 15 m behind | Skids' front end over the snow | Skids' back end in the snow | File |
|---|---|---|---|---|
| 11 degrees | 2.9 m higher | 0.3 m | 0.4 m | R3 |
| 17 | 4.6 m | 0.6 m | 0.7 m | R3 |
| 22 | 6.0 m | 0.8 m | 0.8 m | R6 |
| 26 | 7.3 m | 1.0 m | 1.0 m | R6 |

The posts are long enough on all four.

## Which file: this replaces the table in ART-MAST-5

| The ground 15 m behind the mast is higher by | Short cloth (S) | Big cloth (X) |
|---|---|---|
| 0 to 2 m (up to about 7 degrees) | `Crash_Mast_B_TS_R0` | `Crash_Mast_B_TX_R0` |
| 2 to 5 m (8 to 18 degrees) | `Crash_Mast_B_TS_R3` | `Crash_Mast_B_TX_R3` |
| 5 m and more | `Crash_Mast_B_TS_R6` | `Crash_Mast_B_TX_R6`, up to 7.5 m |

## Files

`ArtSource/Props/CrashMast/v07/fbx/`: use these instead of v06.

- **The level file (R0) has the new torn cloth now.** I had forgotten it in ART-SIGN-3.
- **The foot's snow is solid** (`COL_..._Snow`). Its steepest part is 21 degrees on level ground.
- The foot's snow has 120 triangles, before 96. Nothing else costs more.
- Each file has its `_Far`. Swap at 260 m; the level one is counted now too: worst 2.6 of 3.
- `mast7.py` builds, `render_foot7.py` draws the slopes and prints the numbers.
