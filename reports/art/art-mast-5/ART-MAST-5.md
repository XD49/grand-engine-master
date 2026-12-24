# ART-MAST-5: the mast stands on sloping ground

**It works on a hill that rises up to 6 m behind it.** The back stay ties 15 m behind the mast, up the slope. Two level steel skids carry the foot. The mast, the cloths and the lamp's height are not changed.

![sheet](sheet.jpg)

*Blender, not the game. The top four pictures are in clear air.*

## Cons first

1. **It needs one file for each kind of slope.** Use the table below. A file fits its own rise and more, never less: on a flatter hill the stay's end hangs in the air.
2. **The big second cloth has little room.** At its own rise it hangs 1.1 m over the snow. On a hill that rises 9 m it goes into the ground. The short second cloth always clears by 2 m, so I would keep the short one.
3. **From the hill behind, the two stays still draw a triangle.** From the front they do not.
4. **Keep it a few metres from the notch he climbs out of.** Beside the dip, the edge of the foot's snow stands in the air.
5. **My test hill is smooth and even.** It is flat for 4.5 m around the foot, climbs at 22 degrees, and flattens 17 m back. A real hill has bumps.
6. **Nothing has been in Unity.**

## Which file

| The ground 15 m behind the mast is higher by | Short second cloth | Big second cloth |
|---|---|---|
| 0 to 3 m | `Crash_Mast_B_TS` (v04) | `Crash_Mast_B_TX` (v03) |
| 3 to 6 m | `Crash_Mast_B_TS_R3` | `Crash_Mast_B_TX_R3` |
| 6 m and more | `Crash_Mast_B_TS_R6` | `Crash_Mast_B_TX_R6`, up to 7.5 m only |

## Does anything break?

| Asked | Answer |
|---|---|
| Cloth through the ground | Short cloth: no, 2.0 m or more on every rise from 3 to 9 m. Big cloth: 1.1 m at 6 m, 0.2 m at 7.5 m, 0.7 m under the snow at 9 m |
| Lamp height | The same: 15.84 m over the mast's foot |
| Far version | Yes, it needs its own, and each file has one. Swap at 260 m: worst patch 2.4 of 3, from 16 directions |
| Seen at 300 m in day fog | Yes, with the hill behind it. 493 pixels change, against 442 on level ground. In my test the hill also lifts the mast 1.8 m |

- **Keep the near file's foot snow (`_Snow`) when the far mast is shown.** Without it the swap shows: 4.0 from four directions.
- The 300 m numbers are from the front only.
- A hill that stands higher than the mast behind it was not tested.

## Files

`ArtSource/Props/CrashMast/v05/fbx/`: the four near files (1,414 triangles short cloth, 1,490 big cloth, plus 96 of snow), each with `_Far` (612 and 584). `mast5.py` builds, `render_mast5.py` draws and counts.

## Added after the Checker's read (24 December)

- **The big cloth in the 3 m file is tight too.** `TX_R3` clears 2.0 m on a rise of 3 m, 1.1 m at 4.5 m and only 0.2 m at 6 m. The 1.1 m in con 2 is for `TX_R6`.
- **The short cloth clears 1.9 m or more in every row.**
- **The far swap was counted on level ground,** not on the slope.
- **The sheet does not show** the big cloth on a slope, or the 3 m files.
