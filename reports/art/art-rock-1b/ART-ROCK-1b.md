# ART-ROCK-1b: the snow line at the foot of the rocks

Page: `ART-ROCK-1b_sheet.png`, all seven rocks, old beside new, from the same cameras.

## Cons and gaps first

1. Nothing has run in Unity. All pictures are Blender.
2. Snow is still painted on. It does not follow the game's own snow depth.
3. In a few tight corners the caught snow is a thin straight strip, most of all on the back of A.
4. There is less snow at the foot now, so the rocks look a little less snowed in.
5. Snow on small ledges in the stone is faint. It shows close up, not from far away.
6. **Sinking hides the lowest part of the new snow.** It is painted from the ground line up. The last part of the page shows A to E sunk 0.4 m, the deepest case.

## What changed

Only the snow pictures. **The seven models, their sizes and their cover are the same as in ART-ROCK-1.**

- The foot snow now climbs from nothing to about 0.9 m, in uneven tongues.
- It is higher in corners and on the windward side, and thin and patchy on steep faces.
- Snow is caught in cracks and on small ledges in the stone.

## For the coder

1. Use the three pictures in `ArtSource/Props/CoverRocks/v02_snow/` in place of the v01 ones. The names and the layout are the same.
2. The models stay in `ArtSource/Props/CoverRocks/v01/`. Placing and sinking stay as in `ART-ROCK-1.md`.

Rebuild: `rocks.py` (paints the pictures), `render_rocks.py`, `render_sunk.py`, `sheet.py`.
