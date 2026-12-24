# ART-CLIFF-3: the cliff set into a snow hillside

Page: `ART-CLIFF-3_sheet.png`. For the board: `hill_day_line48_60deg.png` and `hill_night_line48_60deg.png`.
Models: `ArtSource/Props/CliffKit/v06_top/`.
**The game files are in ART-CLIFF-4 now.** Correction: the pictures here use a 60 degree view. The game's true view is 70 degrees.
**Ledge_4b replaces Ledge_6 of ART-CLIFF-2b as the lowest ledge.** The old file stays.

## Cons and gaps first

1. Nothing has run in Unity. All pictures are Blender.
2. **The snow hillside is my mock-up, not our ground.** It is not a delivered model.
3. The pictures work because the ground steps up behind the cliff and covers both ends. I have not checked that our ground can make so steep a step.
4. The snow on the top edge is a separate strip in my scene. In the game something must do the same, or the bare top shows.
5. Only one line of 48 m is shown, with way A. Curved lines and way B in a hillside are not shown.
6. Snow on the rock is painted on. There is no far version (LOD).

## What changed

- Walls A, B and C have their own top pieces for the uppermost row. So do both end pieces.
- The saw-tooth top is gone from the uppermost row, if these pieces and Top_D and Top_E are used there.
- The lowest ledge is open. Its floor is lower, and the rock above it leans out less.

| Piece | Row | Triangles |
|---|---|---|
| Cliff_Steep_Top_A, Top_B, Top_C | 3 | 828 each |
| Cliff_Steep_Top_End_L | 3 | 1068 |
| Cliff_Steep_Top_End_R | 3 | 1054 |
| Cliff_Steep_Ledge_4b | 1 | 804 |

Ledge_4b: the floor is about 4.2 m above its foot. The test measured it 5.9 m wide and 3.3 m deep at most.
All six share one picture of 2048, at 64 px per metre.

## My test: still no way up with bare hands

`check6.py` runs the test of ART-CLIFF-2 on these pieces.

| Wall, three rows | Holds off the ledges |
|---|---|
| 48 m line without its ends | 0 |
| Ledges straight above each other | 0 |
| New tops side by side | 0 |
| Each end piece, seen from four turns | 0 |

- All 34 joining sides meet. The worst gap is 0.0000 m.
- The test leaves out lying snow, his jump, and the game's own ledge finder.
- **I did not test the snow hillside.** He may be able to walk up the slope beside the cliff. In my mock-up nothing stops him.

## For the Level Designer and the coder

1. Copy the six `.fbx` files and `CliffTop_Tops_2048.png`. Same dull material as ART-CLIFF-2.
2. Nothing may stand on a Top piece.
3. Hide the ends: raise the ground against them, starting about 17 m from the middle of a 48 m line, and closed by about 23 m.
4. Hide the top: ground at 24 m, starting about 7 m behind the front of row 1, and about 9 m behind it at the hand way and at a ledge in row 3.
5. Dip that ground about 2 m behind the notch of the hand way.
   Keep two plain pieces on each side of a hand way in row 1. Ledge_4b can be reached from its cone, or from about 0.9 m of snow.
6. Do not scale and do not mirror. Use a mesh collider that is not convex.

## Checked

- All six are closed. The files were read back: right size, one material, scale 1.
- I opened every picture on the page.

Rebuild: `top.py`, `check6.py`, `render6.py`, `sheet6.py`.
