# ART-CLIFF-5: the far version of the cliff kit

Art, 24 Dec 2026. For the Lead, the Level Designer and Coder 3. Nothing was seen in Unity.

**Answer:** swap to the far pieces at **120 m**. In the game's day fog the swap cannot be seen there. The whole 19 km line then costs about **0.55 to 0.6 million triangles** instead of 6 million.

![Near and far](ART-CLIFF-5_sheet.png)

**Decided by the Lead, 24 Dec:** the far pieces are taken, swap at 120 m. **The 48 m block is dropped. Do not import it.** It now lies in `v10_far/not_used/`.

## Faults first

1. **My older cliff pictures had too little fog at 150 m.** Mine hid about 68% of the rock there. The game hides about 94% low down and less high up. I now use the numbers Coder 3 measured in the crash world. So the hand ways are harder to see from 150 m than my earlier pages say. ART-CLIFF-1e will show it with the right fog.
2. **With no fog, the swap at 120 m can be seen** if you look for it: the worst spot changes by about 15 grey steps. The game has no such day now. Even the daily fog lift keeps 93%.
3. **A column is 192 to 222 triangles,** a little over your 100 to 200. The snow cap takes 48 to 72 of them, because it must follow every corner of the top line or dark rock pokes through.
4. **The ledges go flat.** They are painted on the far pieces, up to about 2 m less deep. From 45 m it shows.
5. **The 48 m block is the weaker choice.** It can be used from about 250 m. It fits only where six straight columns stand level, and about one column in five is a corner.
6. **Not made:** the two rubble cones and the two drifts at the ends. There are only 6 to 8 hand ways and 6 ends on a map, so they can stay near pieces.

## Where the swap cannot be seen

Near and far were drawn from the same spot and compared, at 1920 x 1080 and a 70 degree view. The number is the change in the worst patch of 8 x 8 pixels, out of 255 grey steps. I call 3 or less invisible. That limit is my judgement.

| Distance | Far pieces, day fog | Far pieces, no fog |
|---|---|---|
| 60 m | 30 | 50 |
| 90 m | 10 | 24 |
| 105 m | 6 | 21 |
| **120 m** | **2.7** | 15 |
| 150 m | 1.1 | 14 |
| Seen from the side at 20 degrees, 110 to 170 m | 3.7 | 34 |

| Distance | 48 m block, day fog | 48 m block, no fog |
|---|---|---|
| 120 m | 6.4 | 23 |
| 180 m | 3.5 | 24 |
| 250 m | 2.3 | 18 |

- **At night** the fog hides everything from 55 m, by Coder 3's numbers. The swap could be at 55 m then. I did not draw it.
- **A soft fade** between the two over a few metres should allow about 90 m. Not tested.

## Numbers for the whole line

By the Level Designer's count of about 2,300 columns. The near share is my estimate, not laid out on a map.

| | Triangles |
|---|---|
| One near column | about 2,700 |
| One far column | about 205 |
| Everything near, as it was | about 6.2 million |
| Near within 120 m (30 columns of straight wall, 60 where it folds back), the rest far | about 0.55 to 0.6 million |
| The far pieces alone, all round the map | about 0.47 million |

- The game draws only what is in view, so the real cost is lower.
- **From about 820 m nothing needs to be drawn** in day fog. During the fog lift it is about 845 m.

## For whoever builds it

- **Every far piece swaps one for one.** Same name with `_Far`, same zero point, same turn. Any mix of near and far pieces meets at the sides.
- I made it per piece and not per column, because the Level Designer mixes the pieces freely. One far mesh per column would need a new mesh for each mix.
- **All far rock shares one picture,** `CliffFar_1024x512.png`. So it can be drawn as one batch.
- The far snow caps use the game's snow material, as the near ones do.
- Far pieces have no back and no solid shape. Keep the near solid shapes, or use none at that distance.
- The block has its own picture, `not_used/CliffFarBlock_1024x512.png`, with the snow painted in.

## Checked and not checked

- Checked on the FBX files, read back: names, triangle counts, sides that meet (36 of 36), outline within 0.2 m of the near piece above ground at the snow line.
- Not checked: Unity, the game's own light, a moving camera, blizzard, the piece joints on a real map.

Files: `ArtSource/Props/CliffKit/v10_far/` (`fbx/` 40 files, one picture, `CliffFar_v10.blend`; scripts `far.py`, `render10.py`, `check10.py`, `sheet10.py`).
