# ART-HAULER-PIECES-1: torn pieces of the approved hauler

28 Dec 2026. Eight pieces: three hulls to walk into, five to scatter. All at 1.3 times the first size, so nothing is scaled in the game.
All pictures are Blender (Eevee), not the game. The flame is a plain stand-in.

## Weak points first
1. **The solid is not "a few dozen faces".** A hull's solid has 804 to 860 triangles. A torn shape that must fit within 5 cm needs that many. It is still about half to three quarters of the drawn count.
2. **The steel shader needs one line.** WallPlate.shader does not read the colours painted on the model. It must multiply the steel picture by the vertex colour. Without it the glass, soot, rust and pale band do not show.
3. **The mid body stays draughty.** It has three openings: the torn front, the side bite and the back doorway. The lee is the rear third, and it only works if the wind comes from the front or the closed side.
4. **The tail's front half has no roof.** This is on purpose: its shelter is the closed rear cave. The empty point there marks a spot under steel.
5. **From far away in fog the hulls look plain.** Broad flat sides carry only the plate picture and a few patches.
6. **Not tested in the game.** The walking test is my own, with the game body's size.

## Where this differs from the approved card (art-plane-1)
- The card keeps the fin on the tail. The fin is now its own scatter piece, so the tail has a snapped stump.
- The nose's side door is gone, because that wall is torn away.
- There is no ramp piece, as agreed.

## The pieces
| Piece | Size, m (long x wide) | Drawn tris | Solid tris | Convex parts |
|---|---|---|---|---|
| Hauler_Nose | 16.0 x 6.1 | 1333 | 824 | 64 |
| Hauler_Mid | 20.3 x 15.0 (with wing) | 1800 | 860 | 67 |
| Hauler_Tail | 14.2 x 13.6 (with small wings) | 1039 | 804 | 63 |
| Hauler_Engine | 9.0 x 5.8 | 386 | 416 | 28 |
| Hauler_HullSlice | 5.4 x 6.0 | 378 | 244 | 19 |
| Hauler_Propeller | 2.1 x 5.1 | 160 | 212 | 15 |
| Hauler_Fin | 6.3 x 2.2, 8 m high | 138 | 120 | 9 |
| Hauler_WingEnd | 5.4 x 9.6 | 108 | 108 | 8 |

## Placing rules for the generator
- **Hauler_WingEnd lies near another piece.** It is never placed alone. The mid body, with the wing stump, suits it best.
- The other seven stand alone, at any turn around the upright axis.
- Each piece is used at scale 1.
- The nose has one seat, and the bare rails of a second one that was torn out.

## How each hull is torn, and where the lee is
- **Nose:** one side is ripped away and the roof reaches over it. Behind a doorway the flight deck is a closed room. The closed side and the wall with the doorway make the lee.
- **Mid:** open at the front, a bite out of one side under the wing stump, a wall with a doorway at the back. The deep rear end is the lee.
- **Tail:** the roof is peeled off the front half and the walls stand. A side doorway leads in. The rear cave has a roof and a closed end.

## Room inside, measured on the solid
| Hull | Roof over the floor | Width at the chest | Width of the floor | Floor the body can stand on |
|---|---|---|---|---|
| Nose, hold | 4.40 m | 5.40 m | 4.89 m | 33 m2 with the flight deck |
| Nose, flight deck | 3.60 to 4.20 m | 3.93 to 5.06 m | 1.90 to 4.26 m | |
| Mid | 4.40 m | 5.40 m | 4.89 m | 68 m2 |
| Tail, cave | 4.03 to 4.28 m | 4.43 to 5.40 m | 3.89 to 4.64 m | 31 m2 with the open half |

- This is larger than your 4 x 3 m. It follows from 1.3 on the whole aircraft.
- The two inner doorways are 1.72 m wide and 2.45 m high.
- The body is 1.8 m high and 39 cm from middle to skin. It reached all of the free floor from outside.
- With 10 cm spare on each side it also reached all of the floor open to that wider body: 31, 66 and 30 m2.

## The solid against the drawing
- Where he can touch it, drawn steel lies at most 5.4 cm outside the solid. That is the raised frames.
- The solid sticks out past the drawing by at most 8 cm, at two small places: low on the mid body's torn side (7 cm) and the hull slice's floor edge (8 cm).
- One larger gap (28 cm) is behind the tail's closed end wall, where nobody can get.
- One 10 cm gap is 3.8 m up in the nose tip.
- Full numbers: `test.txt`.

## For the import
- Files: `ArtSource/Vehicles/HaulerPieces/v01/fbx/`. Each has the model, its `COL_` mesh, and on the hulls two empty points, `PLACE_Fire` and `PLACE_Stand`.
- `COL_` is one mesh of closed convex parts. It works as one static, non-convex mesh collider.
- Every FBX has three more empty points: `PLACE_SlideTo`, `PLACE_DugA` and `PLACE_DugB`. See the next part.
- Materials by name: Hull_Plate and Hull_Trim take snow. Hull_Inside and Hull_TrimInside are the same steel with no snow. Hull_Cloth is the dark tarp.
- First UV set is the steel at 64 px/m (128 on small fittings). The second is for large stains.

## Sinking, tilt and the slide (changed 28 Dec: the crash shapes the real land)
The FBX files hold steel only. There were never snow banks in them; the banks in the day and night pictures belong to my picture scene.

**Sinking**
- The pivots of the three hulls and the hull slice have moved. **Sink every piece 10 to 40 cm from its pivot.**
- Sunk 10 cm, a hull's floor is 38 cm over the ground. Sunk 40 cm, it is 8 cm over it. The body can step up 40 cm.
- 25 cm is the best depth. At 10 cm he only just gets in.
- The ground inside a hull must be cut below its floor, or snow comes up through it.
- Do not let banks or drifts close the ways in: nose, the torn side and back; mid, the front, the side bite and the back doorway; tail, the front and the side doorway.

**Underside**
- All eight pieces are closed underneath. I shot 60 000 rays at each, half from below. At most 8 rays for one piece met the back of a face, and those were at tiny joints.
- `sheet_sunk_and_tilted.jpg` shows the hulls sunk 25 cm and tilted, with no banks.

**Slide and dug-in edge.** The slide runs from the pivot to `PLACE_SlideTo`. The dug-in edge runs from `PLACE_DugA` to `PLACE_DugB`. Use these points, not the axis names, because the import turns the axes.

| Piece | It slid | Edge to dig in | Tilt that edge down, at most |
|---|---|---|---|
| Nose | nose first | the chin | 2.5 degrees |
| Mid | sideways, closed side first | the long lower edge of the closed side, under the float | 3 degrees (1.4 lengthways) |
| Tail | tail first | the belly where it turns up at the rear | 3 degrees |
| Engine | propeller first | the hub and lower front | free |
| Hull slice | standing wall first | the lower edge under that wall | 3 degrees |
| Propeller | hub first | the two lower blade tips | free |
| Fin | front edge first | the whole root | free |
| Wing end | tip first | the tip | free |

- The slides are my choice. Each hull pushes its closed side into the bank, so the ways in stay clear. The mid body's sideways slide makes a gouge about 20 m wide.
- The tilts are worked out for 25 cm of sinking, so that the floor stays over the ground and the step in stays under 40 cm. They are not tried in the game.

## Black lanes
None are in the models. I would press them onto the ground like this:
- One long lane behind each hull, inside its gouge, against its slide direction. About 5 m wide behind the nose and tail, broader and more broken behind the mid body. 25 to 40 m long, fading out at the far end.
- Darkest at the hull, broken into streaks along the slide, with bare snow showing between.
- A round scorch, 4 to 6 m, under the engine and at each torn end that has soot.
- Dark grey-brown, never pure black. Fresh snow covers it over time.

## Pictures
- `sheet_day.jpg`, `sheet_night.jpg`: each hull, outside and inside, with the body.
- `sheet_sunk_and_tilted.jpg`: the hulls as the game will lay them, without banks.
- `sheet_small_and_solid.jpg`: the five scatter pieces, then the solids of the three hulls, one colour for each part.
- Single pictures lie beside them.
