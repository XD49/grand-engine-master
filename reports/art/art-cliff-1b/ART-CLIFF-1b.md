# ART-CLIFF-1b: the way up with bare hands

Page: `ART-CLIFF-1b_sheet.png`. Models: `ArtSource/Props/CliffKit/v03_hand/`. They stand between the steep pieces of ART-CLIFF-2 and take the place of the ART-CLIFF-1 walls.

## Cons and gaps first

1. Nothing has run in Unity, and nobody has climbed it in the game. All pictures are Blender.
2. **From 150 m in day fog, at the player's own view angle, the way is small and weak.** You can find it if you look. I used 60 degrees for his view, which is my guess, and the sheet cuts off the empty edges. The zoomed picture makes it look easier than it is.
3. The white steps still look a bit even, like a ladder.
4. **No second join column is made.** The joins no longer show as a column, but the same cracks stand at each of them, every 8 m. A second one would mean making every piece again with other ends.
5. The saw-tooth top still repeats every 8 m here. New tops come in ART-CLIFF-2b.
6. The three shelves keep the lid of the ART-CLIFF-2 shelves. The steps break them up, but the dark holes are still there.
7. LD-CLIFF-1 plans free climbing on faces of 57 degrees. This is climbed from ledge to ledge, so its stamina and time do not carry over.
8. There is one hand way only. Every hand way on the map would look the same.
9. A few thin pale scratches show close up. Snow is painted on. There is no far version (LOD).

## My test: a way exists, and only there

`check3.py` stands a man on every floor it finds and lets him climb by the game's numbers: up to 3.2 m, 0.4 m deep, 0.25 m to each side, 1.2 m of free room.

| Wall, three rows, 24 m wide | Result |
|---|---|
| Hand way between steep walls, three different orders | The top is reached. No floor outside the hand way is reached |
| The same, if he reaches only 2.9 m | The top is still reached |
| Steep walls only (must fail) | Not reached. He never leaves the ground |
| Steep shelf pieces only (must fail) | Not reached |

One way up with a 2.9 m reach, in steps: 2.4, 0.9, 2.6, 2.7, 1.7, 1.8, 2.8, 2.9, 2.7, 0.8, 2.9 m. Shelves to rest on lie at about 5.9, 12.1 and 17.7 m.

**The rest shelves are not 3 m deep, as LD-CLIFF-1 asks.** I left this out at first. The Checker measured it, counting only floor with 1.2 m of free room above it. LD-CLIFF-2 takes these depths for now, until the game shows if a shelf stops a fall.

| Shelf | Deepest | Typical |
|---|---|---|
| about 5.9 m up | 2.1 m | 1.8 m |
| about 12.1 m up | 2.2 m | 1.6 m |
| about 17.7 m up | 2.8 m | 2.3 m |

The test leaves out lying snow, his jump, and the game's own ledge finder.

## The pieces

| Piece | Triangles | Use |
|---|---|---|
| Cliff_Hand_1 | 1064 | Row 1 only |
| Cliff_Hand_2 | 1064 | Row 2 only |
| Cliff_Hand_3 | 1064 | Row 3 only |

All are 8 m wide and 8 m high. One picture of 2048 for the three, at 64 px per metre.

## For the Level Designer and the coder

1. Copy the three `.fbx` files and `CliffHand_Hand_2048.png`. One dull material (smoothness about 0.05), no metal.
2. Place them like the walls of ART-CLIFF-2: 8 m along, then 8 m up and 2 m back for each row.
3. Stack 1, 2, 3 in one column. Any steep wall fits on both sides.
4. **Never use one of them alone** in a steep line. The test covers only the full stack.
5. Do not scale and do not mirror. Use a mesh collider that is not convex.

## Checked

- All three are closed. The files were read back: right size, one material, scale 1.
- I opened every picture on the page.

Rebuild: `hand.py`, `check3.py`, `render3.py`, `sheet3.py`. It uses the rock face, paint and export of `v02/`.
