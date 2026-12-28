# ART-HAULER-SIDE-2: Nose, Mid and Tail for lying on a side

29 Dec. Way B of ART-HAULER-SIDE-1, approved by the director. Blender pictures and a walking test on the new solids, not the game.

**Three new files. Each is the upright piece without its loose crates and bent step plates.** Same skin, same places in the picture, no new textures. The upright files are untouched.

![Mid](side_mid.jpg)
![Nose](side_nose.jpg)
![Tail](side_tail.jpg)
![Hull slice](side_slice.jpg)

## Weak points
- Few yellow marks show from the open end, mostly on the Tail. The bands and arrows lie on the sides, and one side is now in the snow.
- The painted snow of the old floor sits on a wall. Scrapes and rust run the wrong way.
- The room is about 5 m high and about 3 m wide. It feels like a tall hall.
- The Nose's flight deck is out of the walking test's reach.
- The old bench hangs on a wall, or stands by the snow. It is bolted on, so it stays.
- The buried wings need flat, dry ground. Beside a drop or a pond they would show.
- The test used flat snow. Real ground is rougher. Nothing was tested in the game.

## Files
All in `ArtSource/Vehicles/HaulerPieces/v02_skin/fbx/`.

| Piece | File | Triangles (upright) | Solids (upright) | Material |
|---|---|---|---|---|
| Nose | `Hauler_Nose_Side.fbx` | 1273 (1369) | 62 (66) | Hull_Skin_Nose |
| Mid | `Hauler_Mid_Side.fbx` | 1720 (1854) | 63 (70) | Hull_Skin_Mid |
| Tail | `Hauler_Tail_Side.fbx` | 979 (1075) | 61 (65) | Hull_Skin_Tail |
| Hull slice | `Hauler_HullSlice.fbx`, today's file | 378 | same | Hull_Skin_Small |

- Each new file was read back. Every face and every solid is also in the upright file, at the same place, with the same place in the picture.
- The hull slice already works turned. Nothing was added.
- The files are saved upright, with the same pivot. The game turns them.
- The wake Nose is always the upright `Hauler_Nose.fbx`.

## Which way to turn: use the points
The new files have three points each. `PLACE_Fire`, `PLACE_Stand`, `PLACE_SlideTo` and the dug points are gone, because they are wrong on a side.

| Piece | Side down | Turn until this point is lowest | Way in |
|---|---|---|---|
| Mid | hole side | `PLACE_DownHole` | `PLACE_OpenEnd` |
| Mid | closed side | `PLACE_DownClosed` | `PLACE_OpenEnd` |
| Nose | torn side | `PLACE_DownTorn` | `PLACE_OpenEnd` |
| Nose | closed side | `PLACE_DownClosed` | `PLACE_OpenEnd` |
| Tail | doorway side | `PLACE_DownDoorway` | `PLACE_OpenEnd`, also the peeled roof |
| Tail | other side | `PLACE_DownOther` | `PLACE_OpenEnd`, also the peeled roof |
| Hull slice | the side `PLACE_SlideTo` points to, or the other | no new point | both ends |

- Turn about the piece's length. 0 is upright, 90 is flat on the side, more than 90 brings the roof nearer to the snow.
- `PLACE_OpenEnd` is the middle of the open end. It must not face into a bank.

## Limits
| Piece and side down | Roll | Sink | Open end higher, at most | Open end lower, at most | Least floor he reached |
|---|---|---|---|---|---|
| Mid, hole side | 80 to 110 | 30 to 60 cm | **0: never higher** | 2 | 37 m2 |
| Mid, closed side | 80 to 110 | 30 to 60 cm | **0: never higher** | 4 | 52 m2 |
| Nose, torn side | 80 to 110 | 30 to 60 cm | 4 | 4 | 16 m2 |
| Nose, closed side | 80 to 110 | 30 to 60 cm | 2 | 4 | 15 m2 |
| Tail, doorway side | 80 to 110 | 30 to 60 cm | 2 | 4 | 29 m2 |
| Tail, other side | 80 to 110 | 30 to 60 cm | 2 | 4 | 29 m2 |
| Hull slice, both | 80 to 110 | 30 to 60 cm | 6 | 6 | from the study, not run again |

- Angles are in degrees, against the ground under the piece, along its length.
- The new files were tested in 312 combinations inside these limits, 36 or 60 a row. He could walk in every time. Headroom was at least 5 m.
- Sink = how deep the lowest part of the hull lies. Wings, fin and beams do not count.
- Pivot height over the snow = this number minus the sink:

| Roll | 80 | 90 | 100 | 110 |
|---|---|---|---|---|
| Nose, Mid, Tail (within 8 cm) | 2.74 | 2.91 | 3.53 | 4.06 |
| Hull slice (within 16 cm) | 2.62 | 3.00 | 3.55 | 4.06 |

## Where wings go into the ground
Keep this ground near flat, and clear of water and drops. One box per row covers the whole range of roll, sink and slope. Metres on the ground, from the pivot.

- Along: plus = towards `PLACE_OpenEnd`, minus = away from it.
- Side: plus = the way the roof points after the turn, minus = the other way.

| Piece and side down | Along | Side | Deepest point |
|---|---|---|---|
| Mid, hole side | -1.3 to 4.3 | 3.0 to 7.2 | 4.5 m |
| Mid, closed side | -3.4 to 5.7 | -0.4 to 7.6 | 6.5 m |
| Tail, doorway side | -8.3 to -4.3 | -1.3 to 3.4 | 3.3 m |
| Tail, other side | -8.3 to -4.3 | 0.3 to 5.0 | 6.3 m |
| Nose, both; hull slice, both | no wing | | under 1 m |

- The same boxes are in `ArtSource/Vehicles/HaulerPieces/v02_skin/side_ground.json`.
- Parts that go less than 1.5 m down are left out, such as bent strips.

## What he walks on
- He walks on the ground's own snow, which lies over the wall that is now underneath. Do not cut the snow out of the hull.
- The room's middle is about 2.3 m from the pivot, on the side the roof points to.
- A fire goes on that snow. In the pictures it stands 1.5 m from the pivot.

## The inside doorways: my proposal
**Leave them open as windows. Do not count them as ways in. Build nothing.**

| Doorway | Sill over the snow | What is behind |
|---|---|---|
| Mid, hole side down | 1.1 m | outside |
| Mid, closed side down | 2.1 m | outside |
| Nose, torn side down | 1.8 m | the flight deck |
| Nose, closed side down | 1.4 m | the flight deck |

- Sills are at roll 90, sunk 40 cm.
- On its side the opening is 1.72 m high and 2.45 m wide. He is 1.79 m tall, so he does not fit through standing.
- Closing them would need a new plate in the Nose and the Mid. Leaving them costs nothing and looks true to a wreck.
- Put no loot and no goal in the flight deck of a Nose on its side.
- One check for the coder: today's ledge climb may still pull him up there. In the Mid that only leads outside. In the Nose, check that he can get back out.

Scripts: `v02_skin/side.py` (export, test, ground boxes), `side_render.py` (pictures).
