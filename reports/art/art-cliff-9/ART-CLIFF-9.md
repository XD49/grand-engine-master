# ART-CLIFF-9: the solid shapes of the 45 degree corners, fixed

**Changed on approved pieces: six files. Coder 6, please import these again**, from `ArtSource/Props/CliffKit/v08_game/fbx/`:

- `Cliff_Steep_In_Row1`, `Cliff_Steep_In_Row2`, `Cliff_Steep_In_Row3`
- `Cliff_Steep_Out_Row1`, `Cliff_Steep_Out_Row2`, `Cliff_Steep_Out_Row3`

Only the `COL_` shape inside each file changed. The drawn rock, its picture and its triangles are the same as before. The file names are the same.

## Cons first

1. Not tried in Unity.
2. Inside the piece the solid shape is still a thinned copy of the rock. On In_Row1 one point of the drawn rock is 0.14 m away from it, as before. On the other five it is 0.07 m at most.
3. `game.py` builds the snow pieces' solid shapes slightly differently each time it runs. I did not look into why. So I replaced only the six corner files and left the snow files alone.

## What was wrong

The solid shape is thinned to save triangles, but its two sides must keep every point. The script looked for the sides at 4 m left and 4 m right. On a corner the right side is turned, so it was not found, and it was thinned too. The Out corner had the same fault, only smaller.

## Checked, on the files read back

| Solid shape, turned side against the straight wall | Before | Now |
|---|---|---|
| In corner, all rows | up to 0.19 m off | 0.000 m |
| Out corner, all rows | up to 0.015 m off | 0.000 m |

- All six are closed. The triangle counts are the same: In 646, Out 658.
- Every other piece in the folder is untouched.
- Bare hands on the solid shapes: no way up, no hold off the shelves.
- The 15 degree pieces of ART-CLIFF-7 still pass their test.

Rebuild: `game.py`. Check: `corner9.py` compares two builds, `check8.py` reads the files back.
