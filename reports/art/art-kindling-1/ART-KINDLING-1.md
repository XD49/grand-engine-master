# ART-KINDLING-1: a crumpled kindling heap

Sheet: `ART-KINDLING-1_sheet.png`. Models: `ArtSource/Props/Kindling/v01/Kindling_v01.fbx` + `Kindling_64.png`.

## Cons and gaps first

1. Nothing has run in Unity. All pictures are Blender. The old kindling, stick and log are rebuilt from the game's code and sizes, not screenshots.
2. In the game's own day picture (`reports/loop/bp_6_kindling_handfuls.png`) the old bundle is darker brown than on my sheet, so it looks even more like a stick there.
3. **When it catches fire the heap will jump.** The game hides the bundle as soon as a piece is hot and draws one straight charred rod. That happens today too, but it will show more with a heap. There is no burning heap yet.
4. The heap is about 0.5 m wide, the bundle is 0.5 m long but only 8 cm wide. Its weight and burn time do not change, so it looks like more fuel than it is.
5. The game's collision for one kindling item is still a thin capsule. Heaps will overlap each other and can sink into a wall or a log a little.
6. 266 triangles against 216 today. It also has more vertices, about 600 against 126, because every face is flat and separate. A pile of 12 is about 3,200 triangles.
7. It uses one small 64 px picture, not a flat colour. Pale shavings and dark twigs in one mesh need it. Everything else at this stage is flat colour.
8. No far version (LOD) was made.
9. No snow lies on the heap.

## What the game has now

Kindling is not a model file. Code draws it, in two places (read in the newest game branch I found, `survival/env-1`, `4d1ce334b`):

- **Shaved, dropped or carried kindling:** `Loop/LoopWood.cs`, `BundleMesh()`. Nine straight rods packed into one neat round bundle, flat tan. 0.5 m long and 4 cm thick, drawn 8 cm thick in the game world because all wood is drawn at double thickness. The same bundle is used in the hand. It is a short stick in shape and colour.
- **Dead twigs under trees:** `Items/ItemShapes.cs`, `TwigBundle`. Four straight grey rods, 0.5 m long, side by side. These become kindling when picked up.

Reeds, grass tufts and charred bark also give kindling. They look like what they are in nature, as agreed on 12-16, so I left them alone.

## The new pieces

| Piece | Triangles | Size, m | Use |
|---|---|---|---|
| Kindling_HeapA | 266 | 0.52 x 0.49 x 0.20 high | one item on the ground |
| Kindling_HeapB | 266 | 0.55 x 0.53 x 0.21 high | the same, second shape, so piles do not repeat |
| Kindling_Hand | 180 | 0.36 x 0.19 x 0.17 | one item in the hand |

- Each is one mesh with one shared material.
- A heap is 14 thin bent twigs, 3 torn bark curls and 3 pale shavings over a small dark middle. The middle gives it weight at 10 m.
- At 3 m and 10 m, by day and by firelight, it reads as a ragged heap. The stick and log stay straight bars.
- **Several together:** the game does not stack kindling on the ground. Each item is drawn alone, so eight heaps dropped together already make one big messy pile (on the sheet). I made no separate pile model.

## For the coder

- Heaps: pivot is on the ground, in the middle. Place without scaling, so do not use the bundle's thickness and length scale. Turn each by its piece id, and use A or B by odd or even id.
- The piece's middle is one thickness above the ground. Drop the heap by that much, and about 1 cm more so it sits in the snow.
- Hand piece: pivot is in the fist, long way along X.
- Use HeapA or HeapB for `TwigBundle` as well.
- I read the FBX back after export: names, sizes, triangles, one UV layer and one material are right.

Rebuild: `make_tex.py`, `kindling.py` (exports), `render.py`, `sheet.py`.
