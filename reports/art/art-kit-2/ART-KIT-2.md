# ART-KIT-2: the building kit as finished pieces (26 Dec)

The poured (machine) set and the bolted (rebel) set are built in Blender as pieces on the 1 m grid.
Nothing went into Unity.
Corrected the same day after the Checker's notes: the import list, the letters, the rebel post's ray test, and a fault in the cloth.

## Added later: posts and steps for slopes

A building on a slope uses two things: posts under a level floor, and steps of one block.

![posts and steps](slope_posts_and_steps.jpg)

**Weak points of this part**
1. **The new pieces are not in the three kit files, not in the import list and not in `place()`.** They are built by `kit_v02/posts.py` and stand in the two slope scenes only.
2. **The rebels have no stair of their own.** Their steps use the poured stair.
3. **The picture shows one building size,** 11 x 7 m and 4 m high, at 15 and 30 degrees only.
4. **Stepping makes a small building all stairs inside.** At 30 degrees most of its floor is steps, so few machines or benches fit.
5. **How long a post may be, how weak it gets and what it costs are open.** Systems has a proposal in SYS-POSTS-1.
6. **A long post is many pieces, one a metre.** One tall piece would be cheaper.
7. **Not tested:** Unity, breaking a post, bare rock.

| New type | Pieces | Triangles each |
|---|---|---|
| Post, poured | 20 | 2 to 44 |
| Post, bolted, with head and foot plate | 4 | 30 to 64 |
| Roof panel with a one-block step, bolted | 1 | 88 |

That makes 248 pieces in all. No new textures.

| Small building | Blocks | Triangles | Posts |
|---|---|---|---|
| Poured, flat | 273 | 1,492 | 0 |
| Poured, 15 degrees on posts | 324 | 2,308 | 39 |
| Poured, 30 degrees in steps | 440 | 2,976 | 0, it stands on its own blocks |
| Bolted, flat | 244 | 22,024 | 0 |
| Bolted, 15 degrees on posts | 296 | 24,102 | 40 |
| Bolted, 30 degrees in steps | 322 | 25,254 | 56 |

- Posts are counted in blocks of 1 m.
- Every post foot is placed to stand at least 0.5 m in the ground, Systems' proposed least depth.
- In all six a man can walk from the snow to the far end with 3 m of clear height.
- Files: `ArtSource/Buildings/Blocks/kit_v02/`.

## Added after that: the machine beam

A cast steel beam for the poured set. It carries wide floors, such as the boss room's ceiling and the fortress floors.

**Weak points of this part**
1. **It is dear.** About 24 triangles a metre. In a whole fortress the beams are the largest cost. It needs a plain far piece.
2. **It is not in the kit files, the import list or `place()`.** It is built by `compound_v03/stations.py`.
3. **Its rule is Art's stand-in.** Systems has not taken it in.

- Shape: a wide top, a web, a narrower foot, and a rib every second metre.
- Rule: it stands when both ends rest on something and it is at most 16 m long. A floor reaches 3 m from it.
- No new textures.

Everything below is the kit as it was before, 223 pieces.

## Weak points first

1. **There are many pieces: 223.** The reason is joining: a block needs one shape for each way its neighbours can stand. Whole test buildings use 90 near pieces and 6 far ones. With any one block taken out they need 130 in all. 96 of the 223 are grates and moulds.
2. **A coder must build the rule that picks a piece.** It is written and working in Python (`place()` in `kit.py`), not in C#.
3. **Textures must run on by the place in the world, not by the piece.** A turned piece that keeps its own texture mapping will show a break at each block. This needs a shader or a mapping step in Unity.
4. **Faces between neighbours must be dropped, and small corner triangles added.** `build()` does both. Pieces placed without that step cost more triangles and can show tiny gaps at corners.
5. **A few stray sight lines still get through.** From places where he can stand, 14 to 30 rays in each daughter (45,000 to 76,000 rays) met the back of a face. The buildings drawn before the kit score the same, 18 to 28. Most are at the half blocks. I did not see one in a picture.
   In the rebel post it is 29 of 12,327 rays. Most of those are in the middle of a cell, on the line where two half walls meet.
6. **Sandbags are the dearest piece: 108 to 324 triangles.** They need the far piece early.
7. **The far pieces look plain close up.** The far sandbags are a box. The distance for the change is not tested.
8. **The poured set has no far pieces.** Its blocks are light one by one, but a whole daughter still needs merging when far away.
9. **Cast steel is very dark on the white day.** Dark grates and cold moulds are hard to tell apart on the sheet.
10. **Snow is not in the pieces.** The snow in the pictures is added by the scene.
11. **The rubble is not quite the shape drawn before.** Its corners now have two fixed heights, high or low, so that 7 pieces are enough. Before, each corner had its own height.
12. **Not tested:** Unity, colliders, breaking a block, a player walking through.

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

**The letters in a name** give the four sides in the order +x, +y, -x, -y. Rubble is the exception.

**Careful: `x` means two opposite things.** On blocks, halves and bags, `x` means a neighbour stands there. On runners, grates and moulds, `x` means nothing goes on there.

- Blocks, halves, bags: `o` is an open side, `x` is a side with a neighbour. After the second line come top and bottom (for a half, the bottom only).
- Runners and grates: `m` is where metal goes on, `g` is another grate, `x` is where nothing goes on.
- Moulds: `b` is the same mould going on, `r` is a runner or grate, `x` is where nothing goes on.
- Rubble: `h` is a high corner, `l` is a low one. These four letters are corners, not sides, in the order (0,0), (1,0), (1,1), (0,1) of the cell in x and y.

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
- The Checker's notes led to a real fault: the front and back of the cloth crossed each other by a few millimetres. It is mended with no more triangles. Stray rays in the rebel post fell from 109 to 29 of 12,327. `post_rays.py` prints this number.

## Pictures

- `sheet_mass.jpg`, `sheet_metal.jpg`, `sheet_bolted.jpg`: every piece with its name and triangles, turned a little for the picture.
- `built_Aair_day.jpg`, `built_wall_night.jpg`, `built_post_day.jpg`: built from the pieces alone.
- `near_and_far.jpg`: the rebel post with near and with far pieces.

## Files

`ArtSource/Buildings/Blocks/kit_v01/`: `Kit_Poured_Mass_v01.blend`, `Kit_Poured_Metal_v01.blend`, `Kit_Bolted_v01.blend`, `kit.py` (pieces and rule), `kit_scene.py` (pictures and ray test), `post_rays.py` (the wider ray test of the rebel post), `sheet_card.py`, `import_list.py` (counts what is needed), `import_first.txt` (the 130 names).

## Proposal

My first proposal, only the 90 used pieces, was wrong: he can take blocks out, and the shapes round the hole are then missing.

- **All 223 into Unity.** This is my pick. He builds with the same kit, so any join can come up, and the pieces are small.
- **At the least, the 130 in `import_first.txt`** (123 near, 7 far). They cover the test buildings whole and with any one block out. Two or more blocks out, or his own building, can still need others.
