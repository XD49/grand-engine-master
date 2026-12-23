# ART-ROCK-1: rocks to hide behind

Page: `ART-ROCK-1_sheet.png`. Models: `ArtSource/Props/CoverRocks/v01/`.

## Cons and gaps first

1. Nothing has run in Unity. All pictures are Blender.
2. **Rock E is weak cover for a standing man.** It is 3.0 m high. He is hidden only close behind its tall half.
3. **C, D and E are long and thin.** Seen from the narrow end they hide little or nothing. B is the only one that works from every side.
4. **The two low rocks hide him only if crouching counts.** Today the game's sight test does not lower him when he crouches, so they hide nobody. Whether it should is a question for the director.
   They are 1.9 m high, not waist high. At the Watcher's angle a 1.5 m rock hid almost no crouching man (0.1 m²), so I made them taller.
   Sunk 0.4 m into the snow they hide almost no crouching man either (0.4 m² at best). Do not sink these two.
5. I assumed a crouching man is 1.1 m high. I did not find the game's own number.
6. The snowy side and the hiding side can disagree. If the wind and the Watcher come from sides at right angles, turn the rock for hiding and accept snow on the wrong side.
7. Snow is painted on. It does not grow, melt or take footprints. A second picture without snow is included, in case the game's own snow should do it.
8. Detail is 64 px per metre on A and D, 62 on B, C and the low ones, 60 on E. Exact 64 did not fit the sheets.
9. No far version (LOD) was made.

## What existed

The Level Designer's three climbing rocks (`Levels/TraversePlayground/Rocks_v01`) are grey test shapes for climbing, without a picture. The tallest is 2.9 m and slopes down at the back. I kept them as they are and made new rocks. The game's own "boulder" is still a plain grey stand-in.

## The set

Hidden ground is what a man 1.8 m tall and 0.6 m wide can stand on without being seen. The eye looks down at 27 degrees, the Level Designer's hardest case. At 22 degrees there is more.

| Rock | High x wide x deep, m | Triangles | Hidden, windward side | Lee side | Two ends |
|---|---|---|---|---|---|
| CoverRock_A | 3.9 x 6.7 x 4.2 | 492 | 7.5 m² | 5.3 m² | 4.5 and 0.8 m² |
| CoverRock_B | 3.8 x 4.6 x 3.3 | 604 | 6.8 m² | 5.8 m² | 3.6 and 3.5 m² |
| CoverRock_C | 3.5 x 5.4 x 3.4 | 410 | 7.5 m² | 3.4 m² | 1.2 and 0.9 m² |
| CoverRock_D | 3.4 x 7.3 x 2.7 | 420 | 6.3 m² | 7.2 m² | 1.6 and 0 m² |
| CoverRock_E | 3.0 x 5.2 x 3.5 | 354 | 1.7 m² | 1.3 m² | 0.7 and 0 m² |
| CoverRock_Low_A, only if crouching counts | 1.9 x 3.8 x 1.6 | 196 | 1.8 m² | 2.1 m² | 0.2 and 0 m² |
| CoverRock_Low_B, only if crouching counts | 1.9 x 3.5 x 2.0 | 334 | 1.2 m² | 1.9 m² | 0.6 and 0.4 m² |

"Windward side" means the Watcher looks at the snowy side and the man is behind it. Nobody can stand hidden behind the low rocks.

## Sunk into the snow (rule LD-ROCK-1)

The rule asks for at least two big rocks that show 3 m or more after sinking 0.2 to 0.4 m. **A, B and C do, so no model was changed.** The table is for the deepest case, 0.4 m, with the eye at 27 degrees.

| Rock | Shows, sunk 0.2 m | Shows, sunk 0.4 m | 3 m or more | Hidden, whole man | Hidden, the game's two points |
|---|---|---|---|---|---|
| A | 3.7 m | 3.5 m | yes | 5.2 and 3.0 m² | 7.3 and 4.6 m² |
| B | 3.6 m | 3.4 m | yes | 4.9 and 3.8 m² | 7.1 and 6.2 m² |
| C | 3.3 m | 3.1 m | yes | 4.3 and 1.6 m² | 6.8 and 3.3 m² |
| D | 3.2 m | 2.97 m | only up to about 0.35 m | 3.0 and 4.4 m² | 5.3 and 6.8 m² |
| E | 2.8 m | 2.6 m | no | 0.3 and 0.2 m² | 1.2 and 1.0 m² |

- The two numbers are for the man behind the windward side and behind the lee side.
- "The game's two points" are 1.6 m and 0.9 m up, as LD-ROCK-1 describes them. I did not read that code myself.
- At 35 degrees, the steepest places, A, B and C still hide 4.4 to 4.6 m² by the game's test, on their better side.
- Each group needs one rock of 3 m or more, so use A, B or C for that. D and E can only be the second rock.

## For the coder

1. Copy the seven `.fbx` files and `CoverRocks_Big1_Snow_1024.png`, `CoverRocks_Big2_Snow_1024.png`, `CoverRocks_Small_Snow_512.png`.
2. Make three materials, dull (smoothness about 0.05), no metal. Big1 is A and D. Big2 is B, C and both low rocks. Small is E.
3. The pivot is on the ground in the middle. Each rock goes 0.5 m below it, so it can stand on a gentle slope without a gap. For the rule's sinking, move A to E down 0.2 to 0.4 m more. Leave the two low rocks at 0.
4. Use a mesh collider that is not convex. The rocks have overhangs, and a convex one would fill them.
5. The snowy side is -Z. For snow facing the wind, turn the rock so +Z points where the wind blows to.
6. For cover, put a long side towards the Watcher, and never an end. Turning by half a circle keeps the cover.
7. Do not scale below 1. The heights are what hides him.
8. Placing is the Level Designer's: on the Watcher's side of the player, and off the 8 m sled road.

## Checked

- Every mesh is closed. All seven files were read back after export: right size, one material, faces outward.
- Hidden ground was measured with sight lines from 12 directions (`cover.py`), and again sunk by 0.2 and 0.4 m (`cover_sunk.py`).
- On the page, five men stand behind the five big rocks. None can be seen from 24.5 degrees. From behind, the order runs the other way, E to A.

## Not verified

The look, the collision and the Watcher's real sight check in the game.

Rebuild: `rocks.py` (shapes, pictures, export), `cover.py`, `render_rocks.py`, `sheet.py`. Stone detail comes from ambientCG Rock051, CC0.
