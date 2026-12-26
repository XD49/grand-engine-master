# ART-KIT-2: the building kit as finished pieces (26 Dec)

The poured (machine) set and the bolted (rebel) set are built in Blender as pieces on the 1 m grid.
Nothing went into Unity.

## Weak points first

1. **There are many pieces: 223.** The reason is joining: a block needs one shape for each way its neighbours can stand. The test buildings use only 90 of them. 96 of the 223 are grates and moulds.
2. **A coder must build the rule that picks a piece.** It is written and working in Python (`place()` in `kit.py`), not in C#.
3. **Textures must run on by the place in the world, not by the piece.** A turned piece that keeps its own texture mapping will show a break at each block. This needs a shader or a mapping step in Unity.
4. **Faces between neighbours must be dropped, and small corner triangles added.** `build()` does both. Pieces placed without that step cost more triangles and can show tiny gaps at corners.
5. **A few stray sight lines still get through.** From places where he can stand, 14 to 30 rays in each daughter (45,000 to 76,000 rays) met the back of a face. The buildings drawn before the kit score the same, 18 to 28. Most are at the half blocks. I did not see one in a picture.
6. **Sandbags are the dearest piece: 108 to 324 triangles.** They need the far piece early.
7. **The far pieces look plain close up.** The far sandbags are a box. The distance for the change is not tested.
8. **The poured set has no far pieces.** Its blocks are light one by one, but a whole daughter still needs merging when far away.
9. **Cast steel is very dark on the white day.** Dark grates and cold moulds are hard to tell apart on the sheet.
10. **Snow is not in the pieces.** The snow in the pictures is added by the scene.
11. **Not tested:** Unity, colliders, breaking a block, a player walking through.

## The pieces

| Set | Type | Pieces | Triangles each |
|---|---|---|---|
| Poured | Block, concrete | 23 | 2 to 44 |
| Poured | Block, cast steel | 23 | 2 to 44 |
| Poured | Half | 12 | 2 to 44 |
| Poured | Slope, concrete | 5 | 6 to 8 |
| Poured | Slope, cast steel | 5 | 6 to 8 |
| Poured | Mouth (`Slot`) | 4 | 24 to 36 |
| Poured | Runner (`Channel`) | 6 | 92 to 124 |
| Poured | Grate, hot and dark | 48 | 66 to 98 |
| Poured | Mould (`Basin`), hot and cold | 48 | 76 to 92 |
| Poured | Pipe | 9 | 12 to 32 |
| Both | Stair | 1 | 34 |
| Both | Rubble | 7 | 12 |
| Bolted | Sheet wall | 4 | 50 to 60 |
| Bolted | Cloth wall | 6 | 66 |
| Bolted | Firing slot (`Slit`) | 2 | 44 |
| Bolted | Post, with cap, band and foot | 4 | 8 to 32 |
| Bolted | Sandbags | 6 | 108 to 324 |
| Bolted | Floor and roof panel | 3 | 68 |
| Far | Sheet, cloth, slot, post, bags, panel | 7 | 10 to 20 |

Each piece is its own named object. Its origin is the middle of the cell's floor, as in the built wall mechanic.
A piece is stored once and turned by quarter turns.

**The letters in a name** give the four sides in the order +x, +y, -x, -y.

- Blocks, halves, bags: `o` is an open side, `x` is a closed one. After the second line come top and bottom (for a half, the bottom only).
- Runners and grates: `m` is where metal goes on, `g` is another grate, `x` is closed.
- Moulds: `b` is the same mould going on, `r` is a runner or grate, `x` is closed.
- Rubble: `h` is a high corner, `l` is a low one.

## Textures, all at 64 px/m

| Texture | Size | Covers |
|---|---|---|
| Concrete | 128 x 256 | 2 x 4 m |
| Cast steel, salvage sheet, canvas, rubble | 128 x 128 | 2 x 2 m |
| Frame steel, tape, colour band | 64 x 64 | 1 x 1 m |

## Whole buildings from the pieces alone

| Building | Blocks | Different pieces used | Triangles from the kit | Drawn before |
|---|---|---|---|---|
| Daughter A, 33 x 34 m | 2,527 | 66 | 14,426 | 14,482 |
| Daughter B | 2,596 | 68 | 14,777 | 14,845 |
| Machine wall | 748 | 25 | 2,791 | 2,807 |
| Rebel post | 178 | 23 | 10,774 | 11,810 |
| Rebel post, far pieces | 178 | | 1,672 | |

The snow, rails, hook and loose blanks in the pictures are props, not kit pieces, and are not counted.

## Checked

- All 223 pieces are in the three Blender files, with the right triangle count, unturned, and every texture found.
- No two pieces are the same shape turned.
- I opened every picture on this page.

## Pictures

- `sheet_mass.jpg`, `sheet_metal.jpg`, `sheet_bolted.jpg`: every piece with its name and triangles, turned a little for the picture.
- `built_Aair_day.jpg`, `built_wall_night.jpg`, `built_post_day.jpg`: built from the pieces alone.
- `near_and_far.jpg`: the rebel post with near and with far pieces.

## Files

`ArtSource/Buildings/Blocks/kit_v01/`: `Kit_Poured_Mass_v01.blend`, `Kit_Poured_Metal_v01.blend`, `Kit_Bolted_v01.blend`, `kit.py` (pieces and rule), `kit_scene.py` (pictures and ray test), `sheet_card.py`.

## Proposal

Take only the 90 used pieces into Unity first. Add the others when a layout asks for them.
