# ART-CLIFF-2: steep cliff pieces

Page: `ART-CLIFF-2_sheet.png`. Models: `ArtSource/Props/CliffKit/v02/`.

**Change to a thing already taken:** the hand-way pieces of ART-CLIFF-1 do not fit these. The ends are new, and each row now goes 2 m back, not 4. ART-CLIFF-1b makes new hand-way pieces with these ends.

## Cons and gaps first

1. Nothing has run in Unity. All pictures are Blender. Nobody has tried to climb it in the game.
2. **The same saw-tooth top comes back every 8 m.** The ground on top must hide it.
3. The rows still show a little, as faint dark lines at 8 m and 16 m.
4. The same cracks stand at every join, each 8 m. There is no second join column.
5. Shelves straight above each other look like cut windows. Move the shelf piece one place to the side in the next row where you can.
6. Close up, a few thin pale scratches show, where a triangle is very narrow.
7. Snow is painted on, always on the front, whatever way the wall is turned.
8. The corners turn 45 degrees, not 90. Two of them make 90. A 90-degree corner in one piece is not made.
9. A corner has one version for each row, because each row stands further back. So one corner is three files.
10. There is no far version (LOD).

## My test for bare hands: no way found

`check2.py` reads the finished walls every 5 cm and looks for a hold. A hold is a place at least 0.5 m wide where the rock goes back 0.4 m or more within 0.69 m of height.

| Wall, three rows high | Holds outside the shelves |
|---|---|
| A, B and C, each alone, and mixed | 0 |
| A column of shelf pieces between walls | 0 |
| Outer and inner corner, from three sides | 0 |
| Left and right end, from four sides | 0 |

What the test leaves out:
- **Snow.** A drift at the foot lifts him. The first shelf is 5.6 m up, so he needs about 2.4 m of snow to reach it.
- **Cracks and edges narrower than 0.5 m.** There are some. The game asks for 0.24 m free on each side of the hand, so they should be too narrow.
- The last 1.2 m under the very top.
- His jump, and the game's own ledge finder.

## The pieces

All walls are 8 m wide and 8 m high, with 0.5 m or more of root under the ground. Together a row leans back 2 m in 8 m, about 76 degrees.

| Piece | Triangles | Use |
|---|---|---|
| Cliff_Steep_A, B, C | 804 | Walls |
| Cliff_Steep_Shelf_6 | 804 | Row 1: shelf at 5.6 m, 6.4 m wide, 3.3 m deep |
| Cliff_Steep_Shelf_4 | 804 | Row 2: shelf at 11.75 m, 6.5 m wide, 3.1 m deep |
| Cliff_Steep_Shelf_2 | 804 | **Row 3 only:** shelf at 17.9 m, 6.2 m wide, 3.6 m deep |
| Cliff_Steep_Out_Row1, 2, 3 | 878 | Outer corner, 45 degrees |
| Cliff_Steep_In_Row1, 2, 3 | 862 | Inner corner, 45 degrees |
| Cliff_Steep_End_L, End_R | 1098, 1084 | The line turns away into the hill |

**Never put Shelf_2 in the bottom row.** There its shelf is 2 m over the ground, and bare hands can take it.

Two pictures of 2048 for all fourteen files, at 64 px per metre.

## For the Level Designer and the coder

1. Copy the `.fbx` files and `CliffSteep_Walls_2048.png` and `CliffSteep_Shelves_2048.png`. Walls and corners use the first, shelves and ends the second. One dull material each (smoothness about 0.05), no metal.
2. The pivot is on the ground line, in the middle. The front looks to -Z. The next wall stands 8 m further along.
3. **Next row:** 8 m up and 2 m back. Put the pieces in another order.
4. **Outer corner:** facing the wall, the line after it bends away from you. **Inner corner:** it bends toward you. Use the file for the row you are in, always with the same turn as the wall to its left.
5. The next wall's middle is 8 m from the pivot of the row 1 corner, along the new direction. In higher rows, that wall goes 2 m back along its own back.
6. **Ends:** End_L is the left end of the line, End_R the right end, as you face it. The hill must cover their far side.
7. Do not scale and do not mirror. Only the pieces' order is free.
8. The hill must cover the back, and the ground on top must cover the saw-tooth.
9. Use a mesh collider that is not convex.

## Checked

- All 14 pieces are closed. All files were read back: right size, one material, scale 1.
- All 14 straight ends match to less than 0.1 mm. The corners and ends keep that same join.
- I opened every picture on the page.

## Not verified

The look, the collision and the climb in the game, with gear or without.

Rebuild: `face.py` (the shape of the rock face), `cliff2.py` (pieces, paint, export), `check2.py`, `render2.py`, `back.py` (reads the files back), `sheet2.py`. Stone and snow come from `CoverRocks/v02_snow/rocks.py`, which has the ambientCG Rock051 detail (CC0).
