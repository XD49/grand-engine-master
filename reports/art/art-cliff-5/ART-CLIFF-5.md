# ART-CLIFF-5: the far version of the cliff kit

Art, 24 Dec 2026. For the Lead, the Level Designer and Coder 3. Nothing was seen in Unity.

**Answer, corrected on 24 Dec:** swap to the far pieces at **210 m, not 120 m**. The whole 19 km line then costs about **0.6 to 0.75 million triangles** instead of 6 million.

**What was wrong:** I tested with the cliff's foot at the crash's height. The real feet stand 14 to 41 m higher, where the game's fog is thinner. The Checker found it. At 120 m the swap can be seen there.

![Near and far](ART-CLIFF-5_sheet.png)

**Decided by the Lead, 24 Dec:** the far pieces are taken. The Lead took the swap at 120 m; 210 m has since replaced it: the Lead said yes to it as the working number, until Coder 6 has tested it in the game. **The 48 m block is dropped. Do not import it.** It now lies in `v10_far/not_used/`.

## Faults first

1. **My older cliff pictures had too little fog at 150 m.** Mine hid about 68% of the rock there. The game hides about 94% low down and less high up. I now use the numbers Coder 3 measured in the crash world. So the hand ways are harder to see from 150 m than my earlier pages say. ART-CLIFF-1e will show it with the right fog.
2. **With no fog, the swap may be seen** if you look for it: at 180 m the worst spot changes by about 8 grey steps. I did not test 210 m with no fog. The game has no such day now. Even the daily fog lift keeps 93%.
3. **A column is 192 to 222 triangles, about 280 for a hand way and up to 400 at an end,** a little over your 100 to 200. The snow cap takes 48 to 72 of them, because it must follow every corner of the top line or dark rock pokes through.
4. **The ledges go flat.** They are painted on the far pieces, up to about 2 m less deep. From 45 m it shows.
5. **The 48 m block is the weaker choice.** Its 250 m came from the same wrong height, so do not trust it. It was not tested again, because it is dropped. It fits only where six straight columns stand level, and about one column in five is a corner.
6. **Not made:** the two rubble cones and the two drifts at the ends. There are only 6 to 8 hand ways and 6 ends on a map, so they can stay near pieces.

## Where the swap cannot be seen

A 260 m wall, 1920 x 1080, a 70 degree view, the game's day fog. Every piece farther away than the swap is a far piece, the rest are near, as in the game. The number is the worst patch of 8 x 8 pixels against near pieces everywhere, out of 255 grey steps. I call 3 or less invisible. That limit is my judgement.

| Seen from | Foot over the crash | 120 m | 150 m | 180 m | **210 m** |
|---|---|---|---|---|---|
| Straight on | 20 m | 4.9 | 2.8 | 2.0 | **1.1** |
| | 30 m | 5.8 | 3.6 | 2.8 | **1.4** |
| | 40 m | 7.0 | 4.4 | 3.5 | **1.7** |
| The side, 45 degrees | 20 m | 5.1 | 2.8 | 1.8 | **1.2** |
| | 30 m | 6.5 | 3.8 | 2.5 | **1.6** |
| | 40 m | 7.8 | 4.7 | 3.1 | **2.1** |
| The side, 20 degrees | 20 m | 6.8 | 2.5 | 2.5 | **1.7** |
| | 30 m | 8.5 | 3.4 | 3.3 | **2.1** |
| | 40 m | 10.4 | 4.3 | 4.2 | **2.5** |

- **180 m is a little too near.** At a foot of 30 or 40 m it goes over 3. The saving would be small.
- **The far notch and the bent ends got more triangles,** 110 instead of about 48 to 60. From the side their outline moved too much.
- **A few feet are higher than 41 m:** about 1% of the cliff edge on seed 1 and 0.6% on seed 2, by the Checker's rough count. There the swap can just show from the side at 210 m: 3.2 with a 55 m foot, 3.7 with a 70 m foot (Checker's numbers).
- From on top, with the eye 40 m over the foot, the Checker got 2.8 at 210 m with a 40 m foot. It passes, just.
- **The step pieces of ART-CLIFF-6 and the 15 degree pieces of ART-CLIFF-7 are tested at 210 m too,** on their own pages: 2.5 and 2.0 at worst, with feet up to 40 m.
- **At night** the fog hides everything from 55 m, by Coder 3's numbers. The swap could be at 55 m then. I did not draw it.
- **A soft fade** between the two over a few metres should allow a nearer swap. Not tested.

## Numbers for the whole line

By the Level Designer's count of about 2,300 columns. The near share is my estimate, not laid out on a map.

| | Triangles |
|---|---|
| One near column | about 2,700 |
| One far column | about 205 |
| Everything near, as it was | about 6.2 million |
| Near within 210 m (52 columns of straight wall, 105 where it folds back), the rest far | about 0.6 to 0.75 million |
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

Files: `ArtSource/Props/CliffKit/v10_far/` (`fbx/` 40 files, one picture, `CliffFar_v10.blend`; scripts `far.py`, `render10.py`, `height10.py`, `check10.py`, `sheet10.py`).
