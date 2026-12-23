# ART-CLIFF-1: cliff kit

Page: `ART-CLIFF-1_sheet.png`. Models: `ArtSource/Props/CliffKit/v01/`.

## Cons and gaps first

1. **It does not fit the whole line of LD-CLIFF-1.** That page came out while I was building to the Lead's numbers. It wants bare hands to work only at chosen places. My pieces can be climbed by bare hands everywhere.
   - Good use: the hand ways, three rows high, and small cliffs of 8 m.
   - Wrong use: the rest of the line, and the second line. Those need smooth, steep pieces with one shelf each 6 m. They are not made.
2. Nothing has run in Unity, and nobody has climbed it in the game. All pictures are Blender.
   - **The shelves between my rows are too shallow for LD-CLIFF-1:** 1 to 1.7 m deep, where it asks for 3 m.
   - **LD-CLIFF-1 plans free climbing on faces of 57 degrees.** My kit is climbed from ledge to ledge. So its stamina and climbing time do not carry over to this kit.
3. **Stacked three high it looks built,** like laid blocks. One row of 8 m looks better.
4. The two free ends of a line are flat cuts with almost no picture. They must run into the hill. The kit has no end piece.
5. The same narrow column stands at every join, so it comes back each 8 m.
6. Each piece has its own 1024 picture, five in all. There is no far version (LOD).
7. Snow is painted on, and always on the front, whatever way the wall is turned.
8. The outer corner has the least room: about 4 m² on ledges, against 8 to 10 m² on a wall.
9. 11 to 22 m² of each piece lies between 40 and 75 degrees. There the bare-hand ledge climb is refused.
10. The ledges are deeper than ordered. You said 30 cm. The game's rule asks for 40 cm behind the edge, so I built for that.

## The pieces

| Piece | Wide x deep x high, m | Triangles | Ledge heights, m | Standing room on ledges |
|---|---|---|---|---|
| Cliff_Wall_A | 8 x 4.9 x 8.3 | 692 | 2.2 to 3.1, then 5.2 to 5.8 | 10.2 m² |
| Cliff_Wall_B | 8 x 5.3 x 8.4 | 940 | 1.9 to 2.5, then 4.0 to 4.7, then 6.2 to 6.5 | 8.0 m² |
| Cliff_Wall_C (a gully and a low boulder) | 8 x 5.3 x 8.4 | 1016 | 2.2 to 2.7, then 5.0 to 5.7 | 8.8 m² |
| Cliff_Corner_Out | arms of 4 | 702 | 2.5 to 3.0, then 5.0 to 5.7 | 4.1 m² |
| Cliff_Corner_In | arms of 4 | 834 | 2.5 to 3.0, then 5.7 | 4.1 m² |

Detail is 64 px per metre on all five.

## For the Level Designer and the coder

1. Copy the five `.fbx` files and the five pictures with the same names. One dull material each (smoothness about 0.05), no metal.
2. **Wall:** the pivot is on the ground in the middle. The front looks to -Z. The next wall stands 8 m further along X.
3. **Corner:** the pivot is on the ground where the two lines cross. Each arm is 4 m long, so the next wall's middle is 8 m from the corner's pivot.
4. Going along the line with the front on your right side, the outer corner turns left and the inner corner turns right, each by 90 degrees. There are no other angles.
5. Any end fits any other end. Do not scale and do not mirror the pieces.
6. 0.5 m of root goes under the ground. If the ground falls more than that along 8 m, sink the piece.
7. The hill must cover the back, from 2.6 m behind the pivot. The top is uneven, 7.6 to 8.4 m. Bring the ground up to about 7.5 m there.
8. **Three rows:** put each row 8 m higher and 4 m further back. The shelf between rows is then only about 1 to 1.7 m deep. LD-CLIFF-1 asks for 3 m, so the gap must be filled with ground. Going 4.5 m back instead of 4 adds only 0.5 m.
   - **Only one stack was tested:** C, A, B from the bottom, 4 m back. Any other order or distance needs a new run of `check.py`.
9. Use a mesh collider that is not convex.

## Checked

- Every piece is closed. All five files were read back: right size, one material, scale 1, faces outward.
- All ten ends have the same outline, to less than a millimetre.
- The paint runs on across the join. I looked at one join close up.
- A small test looked for ways up with the bare-hand numbers from `MixSettings.cs` on `survival/one-1`: edge at most 3.2 m over his feet, 0.4 m deep, a hand's room to each side. Every piece has a way to its top, and so has the one stack I tested (C, A, B from the bottom, 24 m, no single step over 3.1 m). In that stack 38.2 of the 42.6 m² of ledges can be reached.

## Not verified

The climb with the game's own ledge finder, the look and the collision in the game. My test does not check the 1.2 m of free room over a ledge, or the snow lying on it.

Rebuild: `cliff.py` (shapes, pictures, export), `check.py` (ends and ways up), `render_cliff.py`, `sheet.py`. The stone and snow come from `CoverRocks/v02_snow/rocks.py`, which has the ambientCG Rock051 detail (CC0).
