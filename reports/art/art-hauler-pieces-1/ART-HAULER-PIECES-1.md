# ART-HAULER-PIECES-1: torn pieces of the approved hauler

28 Dec 2026. Eight pieces: three hulls to walk into, five to scatter. All at 1.3 times the first size, so nothing is scaled in the game.
All pictures are Blender (Eevee), not the game. The flame is a plain stand-in.

## Weak points first
1. **The solid is not "a few dozen faces".** A hull's solid has 844 to 920 triangles. A torn shape that must fit within 5 cm needs that many. It is still about half to three quarters of the drawn count.
2. **The steel shader needs one line.** WallPlate.shader does not read the colours painted on the model. It must multiply the steel picture by the vertex colour. Without it the glass, soot, rust and pale band do not show.
3. **The mid body stays draughty.** It has three openings: the torn front, the side bite and the back doorway. The lee is the rear third, and it only works if the wind comes from the front or the closed side.
4. **The tail's front half has no roof.** This is on purpose: its shelter is the closed rear cave. The empty point there marks a spot under steel.
5. **From far away in fog the hulls look plain.** Broad flat sides carry only the plate picture and a few patches.
6. **The new plates are not tested in the game.** The walking test is my own, with the game body's size and a 25 cm step on a flat, tilted ground.
7. **The nose's and tail's plates can hang about 10 cm over the snow at the far end** at 10 cm of sinking and full tilt. He still steps on. It reads as a bent plate, not as a ramp set down.
8. **The day, night and solid pictures are older than the plates.** Only `sheet_sunk_and_tilted.jpg` shows them.

## Where this differs from the approved card (art-plane-1)
- The card keeps the fin on the tail. The fin is now its own scatter piece, so the tail has a snapped stump.
- The nose's side door is gone, because that wall is torn away.
- There is no ramp piece, as agreed.

## The pieces
| Piece | Size, m (long x wide) | Drawn tris | Solid tris | Convex parts |
|---|---|---|---|---|
| Hauler_Nose | 16.1 x 7.3 | 1369 | 864 | 66 |
| Hauler_Mid | 22.0 x 15.0 (with wing) | 1854 | 920 | 70 |
| Hauler_Tail | 15.6 x 13.6 (with small wings) | 1075 | 844 | 65 |
| Hauler_Engine | 9.0 x 5.8 | 386 | 416 | 28 |
| Hauler_HullSlice | 5.4 x 6.0 | 378 | 244 | 19 |
| Hauler_Propeller | 2.1 x 5.1 | 160 | 212 | 15 |
| Hauler_Fin | 6.3 x 2.2, 8 m high | 138 | 120 | 9 |
| Hauler_WingEnd | 5.4 x 9.6 | 108 | 108 | 8 |

Hull lengths at 1.3, in metres:

| Hull | Whole piece, with plates and torn strips | The hull itself, tear to tear | Floor to walk on |
|---|---|---|---|
| Nose | 16.1 | 13.8 | 11.3 |
| Mid | 22.0 | 19.4 | 18.2 |
| Tail | 15.6 | 14.2 | 9.7 |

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

## Sinking, tilt and the slide (corrected 28 Dec for a 30 cm step)
The FBX files hold steel only. There were never snow banks in them; the banks in the day and night pictures belong to my picture scene.

**A bent floor plate now lies at every way in.**
- There are seven: nose, the torn side and the back; mid, the front, the side bite and the back doorway; tail, the front and the side doorway.
- Each is floor plate torn loose and bent down into the ground, about 2 m long. He walks up it, so the depth of the sinking no longer decides the step.
- Its slope is 15 degrees, then 25. At full tilt that is at most 29. The game body's slope limit must be above that.
- I chose plates over a lower sill. A lower sill means a lower floor, which only trades the step for snow inside, and gives no more tilt.
- I chose plates over deeper sinking. That left about 1 degree of tilt for the mid body.

**Sinking and tilt.** All limits hold for a 25 cm step, which leaves 5 cm to spare at every way in.

| Hull | Sink | Tilt along the slide | Tilt across the slide |
|---|---|---|---|
| Nose | 10 to 40 cm | 4 degrees | 4 degrees |
| Mid | 10 to 35 cm | 4 degrees | 2 degrees (this is lengthways, its long side) |
| Tail | 10 to 40 cm | 4 degrees | 4 degrees |

- Tested at three depths, in eight directions, at the full limit and at half of it. Every way in worked, and the belly never left the ground.
- "4 along and 2 across" is one oval: a tilt in between gets a limit in between.
- The ground inside a hull must be cut below its floor, or snow comes up through it. Cut under the floor only, not under the plates.
- Do not let banks or drifts close the ways in listed above.

**The scatter pieces reach below their pivots on purpose.** They stand half buried, as if they had struck.

| Piece | Reaches below its pivot | What is down there | Sink |
|---|---|---|---|
| Engine | 2.24 m | one bent propeller blade; the body itself only about 0.1 m at the middle | 10 to 40 cm |
| Fin | 1.29 m | the root and its broken spars; the root is 0.6 to 1.1 m down | 10 to 40 cm |
| Propeller | 0.77 m | the two lower blade tips | 10 to 40 cm |
| Hull slice | 0.63 m | its lower edge and floor | 25 to 40 cm if he should step onto its floor, else 10 to 40 |
| Wing end | 0.03 m | the tip only, it lies on the ground | 10 to 40 cm |

- Nothing should be raised to bring those parts out. Frozen ground or rock there is fine, because it hides them.
- Tilt for these: up to 10 degrees any way. This is my judgement from the depths, not a test. The hull slice keeps 3.

**Underside**
- All eight pieces are closed underneath. I shot 60 000 rays at each, half from below. At most 14 rays for one piece met the back of a face, and those were at tiny joints.

**The tail's way in**
- The front of the tail is open over its whole floor, 4.9 m. Its new plate is 4.15 m wide at the floor and 3.5 m at the far end, so a machine that needs 3 m gets in there. The hull's shape did not need to change.
- The side doorway is about 2 m wide. That leaves the body's middle a lane of about 1.3 m, which is probably the 1 m you saw. It cannot reach 3 m without losing the wall that makes it a doorway.
- So the layout must keep the front clear and turn it to where machines come from. The side doorway is for him.

**Slide and dug-in edge.** The slide runs from the pivot to `PLACE_SlideTo`. The dug-in edge runs from `PLACE_DugA` to `PLACE_DugB`. Use these points, not the axis names, because the import turns the axes.

| Piece | It slid | Edge to dig in | Tilt that edge down, at most |
|---|---|---|---|
| Nose | nose first | the chin | 4 degrees |
| Mid | sideways, closed side first | the long lower edge of the closed side, under the float | 4 degrees (2 lengthways) |
| Tail | tail first | the belly where it turns up at the rear | 4 degrees |
| Engine | propeller first | the hub and lower front | 10 degrees |
| Hull slice | standing wall first | the lower edge under that wall | 3 degrees |
| Propeller | hub first | the two lower blade tips | 10 degrees |
| Fin | front edge first | the whole root (see below) | 10 degrees, front end down |
| Wing end | tip first | the tip | 10 degrees |

- The slides are my choice. Each hull pushes its closed side into the bank, so the ways in stay clear. The mid body's sideways slide makes a gouge about 20 m wide.
- **The fin is different.** Its dug-in edge is its root, and that lies along the slide, not across it. Do not turn it around that edge. "Edge down" means its front end down: `PLACE_DugA` goes deeper and `PLACE_DugB` comes up. It already leans to one side, so it needs no more.

## Black lanes
None are in the models. I would press them onto the ground like this:
- One long lane behind each hull, inside its gouge, against its slide direction. About 5 m wide behind the nose and tail, broader and more broken behind the mid body. 25 to 40 m long, fading out at the far end.
- Darkest at the hull, broken into streaks along the slide, with bare snow showing between.
- A round scorch, 4 to 6 m, under the engine and at each torn end that has soot.
- Dark grey-brown, never pure black. Fresh snow covers it over time.

## Pictures
- `sheet_day.jpg`, `sheet_night.jpg`: each hull, outside and inside, with the body.
- `sheet_sunk_and_tilted.jpg`: the hulls at 4 degrees with no banks; left sunk 10 cm, right sunk 40 (mid 35). This is the corrected sheet.
- `sheet_small_and_solid.jpg`: the five scatter pieces, then the solids of the three hulls, one colour for each part.
- Single pictures lie beside them.
