# ART-CLIFF-1c: two hand ways he can see from far

Page: `ART-CLIFF-1c_sheet.png`. For the board: `far150_wayA_60deg.png` and `far150_wayB_60deg.png`, the whole view from 150 m, not zoomed.
**Replaced by ART-CLIFF-1d.** Correction: the pictures here use a 60 degree view. The game's true view is 70 degrees, so everything looks smaller there.
Models: `ArtSource/Props/CliffKit/v05_way/`.
**These replace Hand_1, Hand_2 and Hand_3 of ART-CLIFF-1b, which the Lead took.** The old files stay.

## Cons and gaps first

1. Nothing has run in Unity. All pictures are Blender, and my fog is a copy of the day fog.
2. At 150 m he sees a pale column and a notch. He cannot see single steps from there.
   **It is still faint:** the way is only about 4 grey steps of 255 paler than the wall, and the sky is about 23 paler than the wall.
3. How well it reads in the real fog and on a moving screen is not known.
4. **The notch needs the ground behind it to dip about 2 m.** If the ground stays level, it closes the notch.
5. The two cones are open underneath. They must sit on or slightly in the ground.
6. Each way has some steps of about 2.9 m, close to his full reach of 3.2 m.
7. **No place to rest is 3 m deep, as LD-CLIFF-1 asks. Way B is the weak one: 1.7 m at most, and its places slope.** See the table under my test.
8. Snow is painted on. There is no far version (LOD).

## What changed

- A cone of snow and rubble lies at the foot, so the way starts wide and pale.
- A wider strip of snow runs up between the walls. Bare dark rock under each step keeps the steps apart from close.
- The top line is cut by a notch above the way.
- **Way A** has broken blocks: uneven widths, some slanting, two missing.
- **Way B** has long slanting ramps that turn back and forth. It looks different from A from close. At 75 m and more the two look much alike.
- The view is 60 degrees, from `knobs.csv`, `fight_cam_fov`. That was the wrong number: the game's true view is 70 degrees.

| Piece | Row | Triangles |
|---|---|---|
| Cliff_Hand_A1, A2, A3 | 1, 2, 3 | 924, 924, 964 |
| Cliff_Hand_B1, B2, B3 | 1, 2, 3 | 924, 924, 948 |
| Cliff_Hand_Cone_A, Cone_B | ground | 650, 615 |

Cone_A is 14.6 m wide and 3.0 m high. Cone_B is 11.2 m wide and 2.7 m high.

A, B and the cones have one picture of 2048 each, at 64 px per metre.

## My test: he can climb both, and nothing beside them

`check5.py` puts each way between three different orders of steep walls.

| Case | Reach 3.2 m | Reach 2.9 m |
|---|---|---|
| Way A | reaches the top | reaches the top |
| Way B | reaches the top | reaches the top |
| Floors reached outside the way | 0 | 0 |
| Control: cone and steep walls only | stops, as it must | stops, as it must |
| Control: cone and the steep shelf pieces | stops, as it must | stops, as it must |

- The test leaves out lying snow, his jump, and the game's own ledge finder.
- After delivery I made the test stricter, so that it never counts space inside the rock. The results stayed the same.

Places to rest, counting only floor with 1.2 m of free room above it (`depth5.py`):

| Way | Height | Deepest | Width |
|---|---|---|---|
| A | about 5.8 m | 2.4 m | 5.3 m |
| A | about 11.9 m | 2.2 m | 5.0 m |
| A | about 17.7 m | 2.8 m | 4.9 m |
| B, sloping | 4.2 to 5.8 m | 1.7 m | 4.7 m |
| B, sloping | 8.1 to 9.2 m | 1.6 m | 3.6 m |
| B, sloping | 13.0 to 14.2 m | 1.7 m | 5.1 m |
| B, sloping | 16.3 to 17.2 m | 1.6 m | 3.2 m |

- Way B also has a place at about 19.3 m that this table left out: 2.8 m wide, 1.5 m deep at most.
- Those are the deepest spots. Typical depths of way A are 1.0, 1.5 and 1.9 m going up, so its first shelf is shallower than in ART-CLIFF-1b. Way B is shallower than those.
- Nobody has tested if a shelf stops a fall, at any depth.

## For the Level Designer and the coder

1. Copy the eight `.fbx` files and the three `CliffWay_*_2048.png` pictures. Same dull material as before.
2. Keep one letter together: A1, A2, A3 straight above each other, each 8 m up and 2 m back. I did not test A mixed with B.
3. Put Cone_A at the foot of A1 and Cone_B at the foot of B1, at the same place and height as the piece.
4. Nothing may stand on A3 or B3.
5. Let the ground behind the notch dip about 2 m. The width of 3.5 m given here before is only halfway up. A: 2.2 m at the bottom, 5 m at the top, its middle 0.5 m left of the piece's middle, seen from the front. B: 2.5 m and 4.5 m, its middle 0.8 m right.
6. Do not scale and do not mirror. Use a mesh collider that is not convex, on the cones too.

## Checked

- The six rock pieces are closed. All eight files were read back: right size, one material, scale 1.
- I opened every picture on the page.

Rebuild: `way.py`, `check5.py`, `depth5.py`, `render5.py`, `sheet5.py`. It uses the rock face, paint and export of `v02/cliff2.py`, which got new switches that are off for older pieces.
