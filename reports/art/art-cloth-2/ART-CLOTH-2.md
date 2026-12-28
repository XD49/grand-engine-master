# ART-CLOTH-2: finer torn cloth on the mast, the camp and the chute

**This changes the cloth on the approved mast.** Its shape and its place on the wire stay. The tears moved a little and it carries some snow.

![before and after](sheet.jpg)

Pictures are from Blender, not the game.

**Changed again on 24 December, after the Checker's notes on ART-SIGN-3.** Take the camp and chute files again.

- The chute's snow now reaches as deep and as far out as the camp's. Its edge stays under the ground on 12 degrees, whichever way the hill falls. Before, it stood up to 0.66 m in the air.
- The camp's snow edge is deeper at the corners, for the same reason.
- The soldier sits 5 cm further from the camp's cloth. He is now 2 cm clear of it; before, he touched it.

## Gaps and cons first

1. **The gain is close up only.** At 15 m the camp and the chute look almost the same as before, and so does the mast.
2. **The coder must swap the models and the two pictures together.** The pictures keep their names (`Cloth_Torn_A`, `Cloth_Torn_B`), but the tears moved. A new picture on an old model tears in the wrong places.
3. **The chute's far model must now come in at 120 m, not 100 m.** At 100 m the swap showed from 1 of 16 sides.
4. **The camp's tear still has short threads sticking out sideways in rows.** Very close, they look a little like a comb.
5. **The snow on the camp's hem is a row of soft lumps.** It is painted on, so it has no thickness from the side.
6. **The pictures are still 128 pixels per metre.** From less than about a metre, single threads look like small steps.
7. **The chute's snow now needs more free ground,** about 8 x 8 m.
8. **The long mast cloth X needs a hill close to the file's.** On ground 1.5 m steeper than the file it comes down to 0.46 m over the snow, and on ground 3 m steeper it reaches into it (the Checker's measure, R6). The short cloth S keeps 1.46 m or more.
9. **Only the near cloth got lighter at the camp and the chute.** Their far cloth has as many triangles as before.
10. **Not tried in Unity.** Alpha clip at 0.5 and "preserve coverage" are needed, as before.

## What changed

- The frayed edge has finer threads, of uneven length.
- Small worn holes sit near the big tears.
- A little snow lies on the top hem and on the lower lip of the holes.
- The old square, stepped edges of the big holes are gone.
- Apart from the snow edges and the soldier above, nothing else on the models changed.

## Triangles, cloth only

| | Before | Now | Far, before | Far, now |
|---|---|---|---|---|
| Camp | 276 | 180 | 48 | 48 |
| Chute | 256 | 184 | 80 | 80 |
| Mast S | 544 | 396 | 300 | 268 |
| Mast X | 712 | 496 | 400 | 336 |

## Checked

- **Far swap, from 16 sides on level ground.** The limit is a change of 3.

| | Swap at | Worst there | Closer |
|---|---|---|---|
| Camp | 120 m | 2.4 | 3.4 at 100 m |
| Chute | 120 m | 1.6 | 3.3 at 100 m |
| Mast S, 3 m rise | 260 m | 2.5 | 4.5 at 210 m |

- **The mast's cloth over the snow:** the lowest point is 1.57 m on S and 1.36 m on X, with the ground beside it up to 2 m higher or lower.

- **The snow edge on a slope,** from 24 directions. Under the ground everywhere on 5 and 12 degrees. On 15 degrees it stands up to 0.47 m in the air at the camp and 0.16 m at the chute, so **12 degrees is the limit.**
- The far swaps of the camp and the chute were counted again after the snow changed. They are the same.

## Not checked

- The far swap of mast X, and of mast S at the 0 m and 6 m rises.
- The far swaps on a slope.
- The wing is unchanged: its limit is 12 degrees too.

## Files

- Cloth and pictures: `ArtSource/Props/TornCloth/v02/` (`tex/Cloth_Torn_A.png`, `tex/Cloth_Torn_B.png`)
- Camp and chute: `ArtSource/Props/SmallSigns/v04/fbx/`. The wing has no cloth, so keep `Sign_Wing3`.
- Mast S and X, three rises: `ArtSource/Props/CrashMast/v08/fbx/`. The file names are the same as in v07.
- The old versions stay in `TornCloth/v01`, `SmallSigns/v03` and `CrashMast/v07`.
