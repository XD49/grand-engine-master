# ART-CLIFF-1d: hand ways that read from farther, and two flat rests in way B

Page: `ART-CLIFF-1d_sheet.png`. For the board: `far150_wayA_before_now.png` and `far150_wayB_before_now.png`, before and now, whole view, not zoomed.
Models: `ArtSource/Props/CliffKit/v07_read/`.
**These replace way A, way B and the cones of ART-CLIFF-1c.** The old files stay. **Way A's rock and both cones have exactly the same shape as before.** Their paint files are new. Way B's rock is new.

## Cons and gaps first

1. Nothing has run in Unity. All pictures are Blender, and my fog is a copy of the day fog.
2. **At 150 m it is still faint.** It is a pale strip with a notch, and he cannot see single steps.
3. **The first stretch of way B has no flat rest.** From the top of the cone (about 2.6 m) to the first rest is about 8.3 m. He passes three sloping ramps on it.
4. **The lower rest is about 3 m deep only on its right side.** The left side lies under the ramp above, so its typical depth is 1.9 m.
5. From 75 m, B's strip swings from side to side and A's runs straight. It is a small difference. From 150 m they still look alike.
6. Nobody has tested if a rest stops a fall.
7. Snow on the rock is painted on. There is no far version (LOD).

## What changed

- The strip of snow is wider and paler on both ways. Dark rock still breaks it up.
- Two ramps of way B are now flat rests, at 10.9 m and 16.8 m.
- The view is now the game's 70 degrees. ART-CLIFF-1c said 60, and that was wrong.

How much paler the way is than the wall, in grey steps of 255:

| | Before | Now | Sky against the wall |
|---|---|---|---|
| Way A, 150 m | 3.8 | 6.0 | 22.7 |
| Way B, 150 m | 4.4 | 5.9 | 22.7 |
| Way A, 75 m | 8.8 | 14.1 | 42.1 |
| Way B, 75 m | 10.8 | 13.7 | 42.1 |

I could make it paler still. My first try gave about 7 at 150 m, but from close it looked like clean white plaster.

## Places to rest

Only floor with 1.2 m of free room above it counts (`depth5.py`). All sizes in metres. Small steps are left out.

| Way | Height | Width | Deepest | Typical depth |
|---|---|---|---|---|
| A | 5.8 | 5.3 | 2.4 | 1.0 |
| A | 11.9 | 5.0 | 2.2 | 1.5 |
| A | 17.7 | 4.9 | 2.8 | 1.9 |
| B, ramp | 2.2 | 4.9 | 1.7 | 1.7 |
| B, ramp | 5.5 | 5.1 | 1.7 | 1.6 |
| B, ramp | 8.6 | 3.6 | 1.6 | 1.5 |
| **B, flat rest** | **10.9** | **6.2** | **3.1** | **1.9** |
| B, ramp | 13.8 | 4.0 | 1.8 | 1.3 |
| **B, flat rest** | **16.8** | **5.0** | **3.2** | **2.7** |
| B, ramp | 19.5 | 3.6 | 1.5 | 1.5 |

- **Between rests:** B has 5.9 m. A has 6.1 m and 5.8 m. So B's is not longer than A's longest.
- To make the first stretch as short too, B needs a third rest at about 5 m. I did not add it, because the ruling said two.

## My test: he can climb both, and nothing beside them

`check5.py`, at 3.2 m and at 2.9 m of reach, between three different orders of steep walls.

- Way A and way B reach the top in every case. Floors reached outside the way: 0.
- Both controls, without a hand way, stop as they must.
- The test leaves out lying snow, his jump, and the game's own ledge finder.

| Piece | Triangles |
|---|---|
| Cliff_Hand_A1, A2, A3 | 924, 924, 964 |
| Cliff_Hand_B1, B2, B3 | 924, 924, 944 |
| Cone_A: 14.6 m wide, 3.0 m high | 650 |
| Cone_B: 11.2 m wide, 2.7 m high | 615 |

How to place them is on the ART-CLIFF-4 page. Use the game files from there, not these.

Rebuild: `way7.py -- all`, `render7.py`, `sheet7.py`.
