# ART-KINDLING-2: burning stages for the kindling heap

Page: `ART-KINDLING-2_sheet.png`. Models: `ArtSource/Props/Kindling/v02_burn/KindlingBurn_v02.fbx`.

## Cons and gaps first

1. Nothing has run in Unity. All pictures are Blender.
2. **The stages switch in steps.** The heap drops from 20 cm to 12 cm high, then to 7 cm. Flames and smoke should hide the switch, but I have not seen that.
3. No flames are drawn on the page. The game's own flames go on top.
4. **Cold ash needs new code.** The game removes a piece as soon as it is all ash, so today nothing stays on the ground.
5. The half-burnt heap has more triangles than the fresh one: 327 against 266. Embers and ash have 151.
6. There is no burning version of the piece in the hand.
7. The "today" rod on the page is redrawn by me at about 2 cm thick. It is not a game picture.
8. When many heaps burn on one spot, their ash beds will lie through each other. I did not test a pile.
9. **The fresh heap (ART-KINDLING-1) must go into the game first.** The Checker found no kindling model on any pushed branch. Today `Bundles()` still draws a bundle made in code.
10. Detail is not even. The rule for small things is 128 px per metre. The ash bed has 128. The twigs of the lit heaps have about 150 to 160 (middle value), like the fresh heap. The short stubs of the later stages have more, up to about 1000.

## The stages

Each stage is made from the same twigs in the same places as the accepted heap. Heap A turns into A, and B into B.

| Stage | Look | Size of A, m | Size of B, m |
|---|---|---|---|
| Fresh (accepted before, unchanged) | brown twigs, pale shavings | 0.52 x 0.49 x 0.20 | 0.55 x 0.53 x 0.21 |
| Lit | same shape, the middle black with glowing spots, twig ends still brown | 0.52 x 0.49 x 0.20 | 0.55 x 0.53 x 0.21 |
| Half burnt | middle burnt through, black stubs round a glowing bed | 0.52 x 0.49 x 0.12 | 0.55 x 0.50 x 0.11 |
| Embers | grey ash with glowing patches, a few stubs | 0.52 x 0.48 x 0.07 | 0.50 x 0.48 x 0.07 |
| Cold ash | the same shape, no glow, grey | 0.52 x 0.48 x 0.07 | 0.50 x 0.48 x 0.07 |

The footprint stays within 5 cm of the fresh heap.

## For the coder

Read in `survival/env-1`: `Loop/LoopWood.cs` and `Fire/WoodFire.cs`.

0. Put in the fresh heap of ART-KINDLING-1 first, with its A or B choice for each piece. The steps below need it.
1. Copy `KindlingBurn_v02.fbx`, `KindlingBurn_256.png` (colour) and `KindlingBurn_glow_256.png` (glow). The FBX holds eight meshes, named `KindlingBurn_A_Lit` and so on.
2. Make one material for all eight: dull, no metal, the glow picture as emission, strength about 2.
3. Use the same position, turn and A or B choice as the fresh heap. The pivot is the same. Do not scale.
4. `Bundles()` skips a piece when `AnyHot` is true. For kindling, show a stage there instead, and hide the straight charred rod.
5. Pick the stage from the wood left, which is the sum of `Kg` over the sum of `Kg0`. The 60% is my guess, please tune:
   - some part burning and more than 60% left: Lit
   - some part burning and 60% or less left: Half
   - no part burning, and 15% or less left: Embers. Use the game's own `emberShare` for the 15%.
   - **no part burning, but more than that left: keep the stage it has.** Wind, wet snow or too little heat can put the flame out with most of the wood left, and it can flame again (`WoodFire.cs`, the Burning and Ember cases).
6. Never step back to an earlier stage. Remember the last one for each piece.
7. **If the fire is put out,** the piece is no longer hot, and `Bundles()` would show the fresh brown heap again. Keep the last stage and set its glow to 0.
8. Cold ash: when the piece is removed, leave a `Cold` mesh in its place. It should fade or be snowed over after a while.
9. Optional: let the glow strength flicker a little, and grow with the wind.
10. Bundles of sticks use the same code (`BundleN`). Leave those as they are.

## Checked

- The file was read back after export: eight meshes, right triangles and sizes, one material, one UV layer.
- Both heaps were looked at in every stage, by day and by firelight.

## Not verified

How the switches look with the game's flames, and the glow with the game's own bloom and fog.

Rebuild: `make_tex.py`, `kindling_burn.py` (exports), `render.py`, `sheet.py`.
