# ART-MAST-4: the crossed cloths no longer look like a tent

**The second cloth is now short:** only the top third of its stay carries cloth, in long torn strips. The stay below it is bare. The big cloth and the mast are not changed. This is an answer to one con of ART-MAST-3, still waiting for the director's pick.

![before and after](before-after.jpg)

Blender, not the game. Clear air, so the shape can be judged.

## Cons first

1. **From 22 degrees both stays still run down on both sides.** The outline is still a triangle, but now an open and lopsided one.
2. **It is weaker from its end.** At 300 m in day fog its worst direction changes 328 pixels. The two big cloths change 429. One cloth alone changes 239.
3. **Swap to the far file at 260 m, not 240 m.** That holds for both crossed masts. See the table.
4. **The cloth does not move,** and none of this has been in Unity.

I also tried the second cloth as a torn flag flying from the mast. Its holes made it look like a chequered flag, so I dropped it.

## Measured from 16 directions, 22.5 degrees apart

| Pixels changed at 300 m, day fog | Weakest | Strongest |
|---|---|---|
| Two big cloths (ART-MAST-3) | 429 | 576 |
| **One big, one short** | **328** | **492** |

| Far file: worst patch, limit 3 | 210 m | 240 m | 260 m |
|---|---|---|---|
| Two big cloths | 4.2 | 3.4 | 2.0 |
| **One big, one short** | 4.3 | 3.8 | **2.4** |

- The Checker measured the 210 m and 260 m numbers for the two big cloths. I measured the rest.
- I had given 240 m from only eight directions. The Checker's finer steps showed that this was not enough.

## Files

`ArtSource/Props/CrashMast/v04/`: `fbx/Crash_Mast_B_TS.fbx` (1,346 triangles, plus 96 of snow), `fbx/Crash_Mast_B_TS_Far.fbx` (544). `mast4.py` builds, `render_mast4.py` draws and counts.
