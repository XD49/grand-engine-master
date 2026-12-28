# ART-HAULER-SIDE-1: hulls lying on their side

Study only, 29 Dec. No new mesh was built. Blender pictures and a walking test on today's solids, not the game.

**Answer: yes, Nose, Mid, Tail and the hull slice can all lie on either side, and he can walk into all of them.** Sunk 30 to 60 cm, the snow inside becomes his floor. The open end is the way in.

![Mid](side_mid.jpg)
![Nose](side_nose.jpg)
![Tail](side_tail.jpg)
![Hull slice](side_slice.jpg)

## Weak points
- With today's meshes the crates hang on a wall, and the step plates stand up as bare slabs. They are orange in the pictures. This is the one thing that looks wrong.
- Doorways inside become high openings. The Nose's flight deck cannot be walked into. Its sill is 1.4 m up (torn side up) or 1.8 m up (torn side down).
- The Mid's back doorway becomes a hatch 1.1 m up (hole side down) or 2.1 m up (hole side up). So the walking test finds only one way in. Whether his climb reaches the hatches was not tested.
- There is less floor than upright. The clear floor is about 3 m wide; upright it is 4.9 m. The room is about 5 m high, so it feels like a tall hall.
- Wings go deep into the ground, up to 6.5 m. It only works where the ground under the whole piece is close to flat. Beside a drop the buried wing would show.
- A roll of about 40 to 60 degrees does not work. The room becomes a narrow ditch between two steep walls.
- The walking test used flat snow and a floor steepness of 40 degrees at most. Real ground is rougher.

## What he gets, sunk 40 cm, at 90 degrees
Floor = what he can reach on foot inside. Upright, the same test gives about 35 (Nose), 70 (Mid) and 33 (Tail) square metres.

| Piece | Side that lies down | Floor | Of that, roofed | Way in | Other openings |
|---|---|---|---|---|---|
| Mid | hole side | 53 m2 | all | open front | back hatch 1.1 m up; the hole is under the snow |
| Mid | closed side | 49 m2 | 35 m2 | open front | the hole is a skylight; back hatch 2.1 m up |
| Tail | doorway side | 32 m2 | 29 m2 | open front and the peeled roof | the doorway is under the snow |
| Tail | the other side | 31 m2 | 24 m2 | open front and the peeled roof | the doorway is a skylight |
| Nose | torn side | 15 m2 | all | open back | flight deck 1.8 m up |
| Nose | closed side | 16 m2 | 8 m2 | open back | the tear is open sky; flight deck 1.4 m up |
| Hull slice | either | about 20 m2 | 5 to 14 m2 | open at both ends | it is an arch, not a room |

Best looking: the Mid on its hole side and the Tail on its doorway side. In both, a wing stands 11 m up as a landmark.

## Limits for the coder
| Piece and side down | Roll | Sink | Open end higher than the other end | Open end lower | Deepest part under the snow |
|---|---|---|---|---|---|
| Mid, hole side | 80 to 110 | 30 to 60 cm | 0 | up to 2 | 4.5 m |
| Mid, closed side | 80 to 110 | 30 to 60 cm | 0 | up to 4 | 6.5 m |
| Tail, doorway side | 80 to 110 | 30 to 60 cm | up to 2 | up to 4 | 3.3 m |
| Tail, other side | 80 to 110 | 30 to 60 cm | up to 2 | up to 4 | 6.3 m |
| Nose, torn side | 80 to 110 | 30 to 60 cm | up to 4 | up to 4 | 2.4 m |
| Nose, closed side | 80 to 110 | 30 to 60 cm | up to 2 | up to 4 | 0.7 m |
| Hull slice, both | 80 to 110 | 30 to 60 cm | up to 6 | up to 6 | 0.6 m |

Angles are in degrees, against the ground under the piece. In every combination tried inside these limits he could walk in: 84 to 140 per row. The headroom was at least 4.7 m.

- Sink = how deep the lowest part of the hull lies. Wings, fin and beams do not count.
- Pivot height over the snow = the number below minus the sink.

| Roll | 80 | 90 | 100 | 110 |
|---|---|---|---|---|
| Nose, Mid, Tail (within 8 cm) | 2.74 | 2.91 | 3.53 | 4.06 |
| Hull slice (within 16 cm) | 2.62 | 3.00 | 3.55 | 4.06 |

- The room then lies about 2.3 m to the side of the pivot.
- Which side is which, from the points in the FBX: the Mid's closed side is where `PLACE_DugA` and `PLACE_DugB` lie. The Nose's closed side is where `PLACE_Fire` lies. The Tail's doorway side is where `PLACE_Fire` lies. The slice's slide side is where `PLACE_SlideTo` points.
- `PLACE_Fire`, `PLACE_Stand`, `PLACE_SlideTo` and the dug points are wrong for a piece on its side. Do not use them there.
- Do not cut the snow out of the hull. It is his floor.
- Other tilts: keep today's limits for upright pieces. Do not use rolls between those and 80.

## What must not happen
- The Nose he wakes in stays upright. His place, the fire and the pile are fixed. Only a Nose at another crash may lie on its side.
- No piece on its side over a drop, a pond or a steep slope, because of the buried wing.
- The open end must not face into a bank. It is the only sure way in.

## Cost
| Way | Mesh work | Skin work | What still looks wrong |
|---|---|---|---|
| A. Turn today's pieces | none | none | crates on the wall, bare step plates |
| **B. Take the loose things off (my proposal)** | one more FBX each for Nose, Mid and Tail: today's mesh without crates and step plates (about 100 to 130 triangles and 4 to 7 solids fewer). Hull slice: none | none, same skins, no more texture memory | benches and floor rails stay on the wall, which is right: they are bolted on |
| C. Real side versions | as B, plus fallen crates on the new floor, a bent wing at the snow, lower hatches | repaint of frost, dirt and scrapes: a second 2048 set each, about 16 MB per hull by the current sizes | nothing known |

**I propose B.** It removes the one real fault and adds no texture. The coder can lay loose crates on the snow as separate props.

The Mid and the Tail with today's skin (way A) are below. The skin holds up. The painted snow on the old floor now sits on a wall, near the way in. Scrapes and rust run the wrong way, but it does not catch the eye.

![With skin](side_with_skin.jpg)

Files: `ArtSource/Vehicles/HaulerPieces/v01/side.py` (test), `side_limits.py` (limits), `side_render.py` (pictures).
