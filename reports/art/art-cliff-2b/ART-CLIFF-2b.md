# ART-CLIFF-2b: broken ledges and new tops

Page: `ART-CLIFF-2b_sheet.png`. For the board: `far150_line48_60deg.png`, the 48 m line from 150 m in fog. Models: `ArtSource/Props/CliffKit/v04_ledge/`.
The three ledges take the place of Shelf_6, Shelf_4 and Shelf_2 from ART-CLIFF-2. The old files stay.

## Cons and gaps first

1. Nothing has run in Unity. All pictures are Blender.
2. **The lowest ledge still looks like a dark slot from below.** It has no lid of its own, but the row above leans out over it.
3. From 150 m in fog the hand way is weak. This line still has the hand way of ART-CLIFF-1b. ART-CLIFF-1c replaces it.
4. The two end pieces, and any A, B or C wall in the top row, still have the old saw-tooth top. The demo line has the new tops on two of its six pieces.
5. The 60 degree view is my guess for the player's camera.
6. Snow is painted on. There is no far version (LOD).

## What changed

- The ledges have no flat lid. The back is broken in steps and leans out again to the row above.
- The front edge is uneven, the floor slopes, and each ledge runs out thin to one side.
- In the demo line no ledge stands straight above another in the next row.
- Two new top pieces, Top_D and Top_E, for the uppermost row only.

| Piece | Row | Floor, m above its foot | Width | Depth | Triangles |
|---|---|---|---|---|---|
| Cliff_Steep_Ledge_6 | 1 | about 5.6 | 6.0 m | 3.4 m | 804 |
| Cliff_Steep_Ledge_4 | 2 | about 3.7 | 4.9 m | 3.5 m | 804 |
| Cliff_Steep_Ledge_2 | 3 | about 1.9 | 5.2 m | 3.3 m | 804 |
| Cliff_Steep_Top_D | 3 | none | | | 804 |
| Cliff_Steep_Top_E | 3 | none | | | 804 |

Width and depth are the most that the test measured. All five share one picture of 2048, at 64 px per metre.

## My test: still no way up with bare hands

`check4.py` runs the test of ART-CLIFF-2 on these pieces.

| Wall, three rows | Holds off the ledges |
|---|---|
| Demo line | 0 |
| Ledges straight above each other | 0 |
| New tops side by side | 0 |

- All 24 ends meet the shared edge. The worst gap is 0.0000 m.
- The test leaves out lying snow, his jump, and the game's own ledge finder.

## For the Level Designer and the coder

1. Copy the five `.fbx` files and `CliffLedge_Ledges_2048.png`. Same dull material as ART-CLIFF-2.
2. Place them the same way: 8 m along, then 8 m up and 2 m back for each row.
3. **Nothing may stand on Top_D or Top_E.** Their top line does not fit another row.
4. Keep each ledge in its own row. I did not test them in other rows.
5. Do not scale and do not mirror. Use a mesh collider that is not convex.

## Checked

- All five are closed. The files were read back: right size, one material, scale 1.
- I opened every picture on the page.

Rebuild: `ledge.py`, `check4.py`, `render4.py`, `sheet4.py`. It uses the rock face, paint and export of `v02/`.
