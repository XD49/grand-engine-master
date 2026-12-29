# Crash generation, layers 1 to 7

**Read first: `layer23_seeds1to12.png`.** It shows layers 2 and 3 together on twelve seeds, with the three crash TYPES the director asked for. The border colour is the type: red = slide, green = broken in the air, violet = tumbled. That sheet is 1 px = 0.8 m; each panel is centred on the middle of its crash. The three-seed sheets are redrawn to match (1 px = 0.625 m).

Maps: `layer1_seeds123.png` to `layer4_seeds123.png`, same folder. Seeds 1, 2, 3 side by side. North is up. 1 px = 0.625 m, each panel is 320 m across, centred on the start site. Made by `CwLayerSheets.Run` with no Play.

How to read every sheet: blue arrow in the black disc = where the wind blows TO. White arrow = north. Thin dark lines = a height line every 2 m. Blue = water. Brighter grey = higher land.

Layers 5 to 9 are not built. Fires are off all four sheets.

## Layer 1: bare land + wind

Weak points first.
- Wind on seeds 1 to 12, blowing toward: 170, 180, 180, 90, 330, 130, 180, 80, 180, 0, 270, 180. Five of twelve are 180 and one more is 170; the other six spread all round. So the rule gives real variety, with a lean to south.
- Seed 1 has a lake with a dead straight west edge, 320 m long. That is the land's own shape, not the crash. A finding for the land's owner.
- Seed 2's panel holds a 156 m mountain side, so its height lines crowd into a white band. Nothing is wrong there; it is steep.

| Number | Value | What it does |
|---|---|---|
| wind bearings | 36 | The wind is one of 36 directions, 10 degrees apart. |
| wind look distance | 160 m | How far out from the start site the land is read to find the dry, walkable side. |
| wind steep limit | 25 degrees | A run out from the start stops at ground steeper than this. |
| wind = from the land side | rule | The wind blows FROM the longest dry walkable side, so home is downwind. |

The wind now reads the bare land in the game too (one line in `Camp/CampRig.cs`). A crash cut into the land can no longer turn its own wind. With no stamps in the game yet, today's wind is unchanged.

## Layers 2 and 3 together: where the site sits, the crash's type, and which piece lies where

Sheet: `layer23_seeds1to12.png`. Border = the type (red slide, green broken in the air, violet tumbled). Bold white line = the crash's true shape (pieces, shaped land to the end of its soft rim, the wake place's fires and pile). Dashed white = the 10 m water margin. Red dashed line with arrow = the line the wake hull slid along; a fallen hull has its own short red arrow. Yellow box with dot = the wake hull and his place. Orange boxes = the other two hulls. Thin blue = the five small pieces. Thin grey shape and orange line = the unmoved place and the move.

Weak points first.
- **Only one of the twelve seeds rolled a slide** (seed 2). The odds are equal; the twelve came out 1 slide, 6 broken, 5 tumbled. So the sheet shows the slide once. Every seed was also tried as each type (table below): all 36 place.
- **The tumbled ones look alike** (seeds 5, 6, 7, 8): one heap with pieces round it. Seed 1 differs a little (hulls in a row along its strip of land).
- **The broken ones on narrow land line up** (seeds 3, 4, 10, 11): three hulls in a rough row, because the dry ground between the rivers is a strip. Seeds 9 and 12 read as truly scattered.
- **New guard, not in the order:** a hull or small piece that fell free of the line must have a straight dry walk from the wake hull. Without it four seeds put a hull across a river from the wake place. It keeps everything on one bank, and it is part of why the broken ones line up.
- **Side-lying hulls (director 29 Dec, built): only two of the twelve seeds show one**, and both are the Tail (seeds 5 and 7). Five seeds are tumbled; each has two free hulls; two of those ten rolls came up, and both lie on their side. Over 2000 seeds the roll is 50% per hull, so a tumbled crash has at least one roll in three of four, and both in one of four. The twelve are a thin sample.
- **No side-lying Mid is shown.** No Mid rolled one on these twelve seeds. Checked in numbers only (`CwLayerSheets.SideCheck`): all twelve seeds forced to tumbled with both hulls rolled. 24 of 24 lie on their side inside Art's limits, Mid and Tail, and no site moves.
- **The fall back to upright has never fired.** It is built (a rolled hull that meets its limits nowhere at the site lies upright), but no seed tried so far needed it.
- A side-lying hull never moves the site. The place is found with every hull upright. Then the rolled hulls are laid on their sides there: both, else one alone, else upright.
- The Mid's length lies ACROSS its slide. On its side it takes 7 to 10 m along its slide and 20 m across it. The Tail takes 14 m along and 8 m across, with its open end at the back of its slide.
- Three stand-in numbers in the side-lying guards are mine, not Art's and not the director's: 4 m clear out from the open end, the bed may turn the land at most 6 degrees to meet Art's slope limits, the ground the wings go into is at most 15 degrees steep ("near flat" on Art's page).
- A side-lying hull gets no bank ahead at all. The order said no bank at the open end; a rolled hull pushed nothing ahead of it, and the Mid's front runs along its whole length, open end included. Its short gouge and burnt ground stay.
- "15 to 35 m apart" for tumbled is clear ground between two hulls' boxes. Their middles end 40 to 56 m apart.
- "Every hull door reachable on foot" is still only: 3 m clear round each walk-in hull, plus the dry walk above. Slope and step wait for layer 9.
- Not proven: that the start fire stays sheltered when the wake hull lies on the other side of the wind. That needs a Play run.
- The water test reads the land every 2 m. A stream under 2 m wide could slip through. The reading allows 1.5 m for that grid, so "water comes within" never reads under 11.5 m.
- A fourth type was not added. The obvious one is a split slide: two lines forking from one point. The broken fan inside the slide type is its small form.

The lean (all six seeds ended clockwise of the wind): it was a fault in the search, now fixed. His wake place sat 35 m left of the start site, and the line turned about that place. A clockwise line swung over the land round the start site; an anticlockwise line swung away from it. Mirroring the 35 m flipped the lean on seeds 2 and 5. Now the middle of the wake hull's line sits on the start site whichever way it turns. On seeds 1 to 12 the rolls are 5 clockwise and 7 anticlockwise; placed, 7 and 5. Seed 4 still only fits clockwise: that is its land.

Search limit: 200 m now (Lead's stand-in). No seed fails, on its own type or forced to any type. The longest move is seed 1 as a slide: 136 m.

Fixed on every seed and type (the wake kernel): he wakes at the same place in the Nose; its fire, the near fire (5 m), the second fire (14 m) and the wood pile keep the same offsets from the hull. These never move: banks, gouges and pieces keep clear of them instead.

The three types:
- SLIDE: one long line, straight, curved or broken fan. The curve now bends 40 to 80 degrees.
- BROKEN IN THE AIR: the Nose has its own short slide. Mid and Tail fell elsewhere, each with its own gouge, burnt ground and heading. Small pieces lie between the hulls. Each fallen hull is tested alone for water and evenness, and has its own small search (other bearings and distances in the same ranges) when the rolled spot fails.
- TUMBLED: the Nose has its own short slide. Mid and Tail lie close at odd angles with short deep gouges. Small pieces lie all round the heap.

Per seed (all IN RANGE):

| Seed | Type | Wind toward | Slide off the wind | Hulls (m up the wake hull's line, m to the side, turn) | Move | Turn off its roll | Unevenness | Shape to water | His place to water |
|---|---|---|---|---|---|---|---|---|---|
| 1 | tumbled | 170 | 23 clockwise | Mid 52 up, 3 left, -79; Tail 40 back, 17 left, +145 | 32 m | 0 | 5.1 m | 12.8 m | 36 m |
| 2 | slide, curved 61 left | 180 | 20 clockwise | Mid 32 up, +8; Tail 90 up, -13 | 102 m | +33 | 4.0 m | 12.5 m | 32 m |
| 3 | broken | 180 | 20 anticlockwise | Mid 82 back, 3 right, +68; Tail 157 back, 11 left, -47 | 51 m | +9 | 1.7 m | 13.1 m | 37 m |
| 4 | broken | 90 | 30 clockwise | Mid 68 back, -22; Tail 125 up, 12 right, +62 | 64 m | +70 | 1.5 m | 15.0 m | 28 m |
| 5 | tumbled | 330 | 20 clockwise | Tail 36 back, 44 right, -89; Mid 51 up, 7 left, -150 | 0 | 0 | 2.0 m | 15.8 m | 39 m |
| 6 | tumbled | 130 | 12 anticlockwise | Tail 4 back, 39 left, -89; Mid 37 up, 31 left, -147 | 36 m | 0 | 4.6 m | 13.2 m | 30 m |
| 7 | tumbled | 180 | 20 anticlockwise | Mid 52 up, 11 right, -63; Tail 11 up, 42 right, -125 | 32 m | -9 | 4.3 m | 19.7 m | 44 m |
| 8 | tumbled | 80 | 16 clockwise | Mid 32 up, 42 right, -123; Tail 27 back, 45 right, +121 | 81 m | 0 | 3.9 m | 18.2 m | 83 m |
| 9 | broken | 180 | 31 anticlockwise | Mid 101 up, -64; Tail 136 up, 77 right, +33 | 0 | 0 | 4.3 m | 43.4 m | 61 m |
| 10 | broken | 0 | 20 clockwise | Tail 67 up, 40 left, 0; Mid 118 up, 77 left, +5 | 45 m | -6 | 4.8 m | 18.2 m | 36 m |
| 11 | broken | 270 | 36 clockwise | Tail 83 up, 16 left, +4; Mid 157 up, 21 left, -36 | 0 | 0 | 5.7 m | 15.2 m | 27 m |
| 12 | broken | 180 | 30 anticlockwise | Tail 68 up, 21 right, -40; Mid 122 up, 130 right, +39 | 41 m | +7 | 1.4 m | 11.6 m | 26 m |

The wake hull's own slide on broken and tumbled is 30 to 40 m long. Own gouges: broken 14 to 29 m, tumbled 7 to 12 m. The small pieces' rolled places per seed are in the tool's log lines ("ROLLED seed n").

Every seed forced to each type (move, unevenness):

| Seed | As slide | As broken | As tumbled |
|---|---|---|---|
| 1 | 136 m, 8.5 | 30 m, 5.9 | 32 m, 5.1 |
| 2 | 102 m, 4.0 | 61 m, 4.8 | 72 m, 4.9 |
| 3 | 78 m, 2.7 | 51 m, 1.7 | 60 m, 0.9 |
| 4 | 76 m, 2.1 | 64 m, 1.5 | 64 m, 1.7 |
| 5 | 14 m, 1.8 | 0 m, 2.1 | 0 m, 2.0 |
| 6 | 64 m, 2.6 | 57 m, 5.4 | 36 m, 4.6 |
| 7 | 40 m, 4.0 | 40 m, 3.6 | 32 m, 4.3 |
| 8 | 92 m, 4.3 | 61 m, 5.7 | 81 m, 3.9 |
| 9 | 0 m, 7.2 | 0 m, 4.3 | 0 m, 4.2 |
| 10 | 63 m, 2.8 | 45 m, 4.8 | 22 m, 5.7 |
| 11 | 14 m, 2.5 | 0 m, 5.7 | 0 m, 4.9 |
| 12 | 51 m, 1.5 | 41 m, 1.4 | 50 m, 1.0 |

Numbers for where the site sits (layer 2):

| Number | Value | What it does |
|---|---|---|
| water margin | 10 m (stand-in) | No water within this of the crash's true shape. Lake, pond and river alike. |
| even enough | 9 m (stand-in) | A place rougher than this is never taken. **Ours; the Lead's to put to the director.** |
| even enough, a fallen hull | 3 m (stand-in) | The land under one hull that fell free of the line. |
| search limit | 200 m (Lead's stand-in) | How far the site may move. |
| search step | 10 m | The grid the search tries, nearest first. |
| search past the first find | 30 m | The search stops this far beyond the first good place. |
| turn step | 10 degrees | The slide angles the search may try, inside the range below. |
| cost of moving | 0.05 m of unevenness per metre | Among even places, how much nearer is preferred. |
| cost of turning | 0.05 m of unevenness per degree | How much the seed's own angle is preferred. |
| where the site sits unmoved | the middle of the wake hull's line on the start site | Replaces "18.3 m downwind, 35 m left", which caused the lean. |

Numbers the seed rolls from (layer 3), all stand-ins:

| Number | Value or range | What it does |
|---|---|---|
| odds: slide, broken, tumbled | 1, 1, 1 | Each type's share. 0 switches a type off. |
| slide off the wind | 10 to 40 degrees, either side | The wake hull's heading against the wind, on every type. |
| SLIDE: gap, wake hull to next hull | 28 to 46 m | Made longer when needed so the next hull's front bank clears the second fire. |
| SLIDE: gap, next hull to far hull | 36 to 58 m | |
| SLIDE: line shape | straight, curved or broken fan, one in three each | |
| SLIDE: bend of a curved line | 40 to 80 degrees over 100 m, either way | Was 18 to 40. It starts 10 m up from the wake hull. |
| SLIDE: fan, hulls off the line | 7 to 15 m, on opposite sides | |
| SLIDE: fan, hull turn | 15 to 40 degrees, either way | |
| SLIDE: hull turn on a straight or curved line | Mid up to 10, Tail up to 30 degrees | |
| SLIDE: small pieces | from 10 m up to 28 m past the far hull; 9 to 26 m off the line | Either side, any turn. |
| BROKEN and TUMBLED: the wake hull's own slide | 28 to 40 m | Long enough to hold its two fires. |
| BROKEN: nearer hull from the wake hull | 50 to 110 m, any bearing | Also at least 50 m from the other fallen hull. |
| BROKEN: farther hull from the wake hull | 120 to 200 m, any bearing | |
| BROKEN: a fallen hull's own gouge | 14 to 30 m | With burnt ground along it. |
| BROKEN: a fallen hull's heading | up to 70 degrees off the wake hull's slide | |
| BROKEN: small pieces | up to 30 m off the straight lines between the hulls | |
| TUMBLED: clear ground between two hulls | 15 to 35 m | No two hulls nearer than 15 m. |
| TUMBLED: turn, each hull off the one before | 40 to 140 degrees | And at least 40 off the wake hull where it can. |
| TUMBLED: own gouge | 6 to 12 m long, 0.8 m deep | Short and deep. |
| TUMBLED: small pieces | 8 to 40 m from the middle of the heap | Any bearing. |
| which hull lies far (or is laid second) | Mid or Tail, even chance | |
| TUMBLED: a free hull lies on a side | chance 0.5 each, rolled alone | Director 29 Dec. Never the wake Nose. Never on slide or broken. |
| side-lying: which side is down | even chance | Mid: hole side or closed side. Tail: doorway side or other side. |
| side-lying: roll | 80 to 110 degrees, by seed | Art's range. Turned about the piece's length. |
| side-lying: sink | 30 to 60 cm, by seed | Art's range. The wings go deeper, into the ground. |
| side-lying: slope along its length | Mid: open end 0 higher, 2 to 4 lower. Tail: 2 higher, 4 lower | Art's limits. The bed holds it there. |
| side-lying: the bed may turn the land | 6 degrees at most (STAND-IN) | More and it lies upright instead. |
| side-lying: ground the wings go into | at most 15 degrees, dry, 10 m from water (STAND-IN for "near flat") | |
| side-lying: clear out from the open end | 4 m (STAND-IN) | No piece, no bank, not the wake place. |
| side-lying: when no place meets its limits | it lies upright | Never dropped. The seed never fails. |
| room between small pieces | 2 m | Guard: no overlap. |
| clear ground round a walk-in hull | 3 m | Guard: its doors are not blocked by another piece. |
| room round the wake place's fires and pile | 3 m | Guard: the wake kernel is never crowded or moved. |
| wake hull | Nose | Which hull he wakes in. |

## Layer 4: land shaped

Layers 2, 3 and 4 are PASSED (director, 29 Dec: "yes pass layer 4", with the two mends below).

Director's ruling, 29 Dec: the crash may lie on steep land, and cuts a flat shelf for the pile and the near fire. The 12 degree site guard and its relaxing steps are gone.

The Lead's two mends, 29 Dec, built:
- **The fill cap.** The shelf stays at the level of the Nose's bed, but stands at most 0.6 m over the land. Where more would be needed its far end is lowered, so it slopes down from the bed's edge.
- **The last easing pass.** After all stamps, any crash-shaped ground steeper than 35 degrees is eased, where it is free to move. It never moves land the crash did not touch, the ground under a piece, a flat part of a bed or the shelf, or the bank ahead of the Nose (left as it is by order).
- A shelf is now cut from 10 degrees (was 8).

Pictures:
- `layer4_closeup_seeds1to12.png`: the wake hull and its surroundings, 60 m across, height lines every 0.5 m (every 2 m darker). Blue = cut. Yellow = raised. Dark = burnt. Pink = over 45 degrees. Black boxes = pieces. Yellow dot in black = his place. Red dots = fires. Brown square = the wood pile. White dashes = the shelf's flat part.
- `layer4_shelf_cut.png`: one cut ACROSS the shelf on seed 7, true scale. Grey dashes = the land before. White = after. Brown = the pile, red = the near fire, the blue figure is 1.8 m.
- `layer4_side_cuts.png`: one side-on cut per type along the wake hull's line, true scale. Top: slide (seed 2). Middle: broken (seed 3). Bottom: tumbled (seed 1).
- `layer4_seeds1to12.png`: the whole site.
- `layer4_sidelying_closeup.png`: the side-lying hulls of seeds 5 and 7, 60 m across, same colours. Thick box = what stands over the ground. Dashed box = the ground its wings go into. White line = 4 m out from its open end.

Weak points first.
- **No crash-made face over 45 degrees is left outside the Nose's front bank**, on any of the twelve seeds. But the pass does not reach 35 everywhere: seven seeds keep 5 to 18 m2 between 35 and 43 degrees (seeds 2, 3, 5, 6, 7, 8, 11; most on seed 11, 18 m2). Those faces lie against a piece or a flat part, which may not move.
- **A capped shelf is no longer flat.** Seed 10: it leans 9.2 degrees down from the bed's edge (the land there was 14.6). Seed 2: 6.3 degrees. The pile and the near fire lie at its two ends, on 2.6 to 4.6 degrees.
- Seed 1 has no shelf any more: its pile lies on 9.4 degrees, just under the 10. Five seeds have a shelf (2, 6, 7, 9, 10).
- Seed 7 keeps the tall bank: 2.1 m at the uphill end of the shelf. Its face is now 40 degrees at most (was 45).
- Seed 9: the shelf's bank is 37 degrees at most (was 49).
- The second fire has no guard, as ordered. It stands on 19.0 degrees on seed 2, 20.5 on seed 7, 10.6 on seed 4.
- The shelf is up to about 5 degrees where it meets the Nose's bed (accepted by the Lead).
- The steep face where the bank ahead meets the Nose's bed is left as it is (Lead, 29 Dec). It is all the pink left on the close-up: 5 to 19 m2 over 35 degrees per seed, up to 12 m2 over 45.
- The burnt ground shows on the maps only (waits for Art's skin).

All twelve seeds place, each as its own type. All twelve lie exactly where they lay on the passed 2+3 sheet (same move, same turn). Every seed also places when forced to each of the three types.

Per seed:

| Seed | Type | Move | Land under the wake place | Shelf | Cut bank | Fill | Steepest face on its rim | Now: pile | Near fire | Second fire | Deepest cut | Shaped land to water |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| 1 | tumbled | 32 m | 7.0 | no | | | | 9.4 | 3.2 | 7.0 | 1.7 m | 12.8 m |
| 2 | slide | 102 m | 19.0 | yes, leans 6.3 | 0.0 m | 0.7 m | 19 | 2.6 | 3.1 | 19.0 | 1.1 m | 12.5 m |
| 3 | broken | 51 m | 8.7 | no | | | | 0.7 | 1.0 | 8.7 | 0.7 m | 13.1 m |
| 4 | broken | 64 m | 10.6 | no | | | | 4.0 | 3.3 | 10.6 | 0.5 m | 15.0 m |
| 5 | tumbled | 0 | 6.3 | no | | | | 0.4 | 0.7 | 6.3 | 1.1 m | 15.8 m |
| 6 | tumbled | 36 m | 13.9 | yes | 0.6 m | 0.4 m | 29 | 0.2 | 0.3 | 6.7 | 1.2 m | 12.5 m |
| 7 | tumbled | 32 m | 19.8 | yes | 2.1 m | 0.0 m | 40 | 1.1 | 1.5 | 20.5 | 2.3 m | 19.7 m |
| 8 | tumbled | 81 m | 3.7 | no | | | | 5.9 | 2.9 | 3.1 | 0.9 m | 18.2 m |
| 9 | broken | 0 | 6.5 | yes | 0.8 m | 0.0 m | 37 | 1.0 | 1.4 | 2.9 | 1.0 m | 43.4 m |
| 10 | broken | 45 m | 8.5 | yes, leans 9.2 | 0.1 m | 0.6 m | 31 | 3.8 | 4.6 | 3.3 | 1.1 m | 18.2 m |
| 11 | broken | 0 | 7.0 | no | | | | 1.2 | 1.9 | 7.0 | 2.1 m | 15.2 m |
| 12 | broken | 41 m | 7.6 | no | | | | 3.8 | 1.6 | 7.6 | 0.6 m | 11.6 m |

Slopes in degrees. "Land under the wake place" = the steepest of his place, the three wake fires and the pile, before the shelf and the beds. The steepest any seed uses is 19.8; the limit is 25. His place and the hull fire lie on the Nose's bed (under 3 degrees on every seed). Every shelf is 9.5 m long and 5.1 m wide. The highest raise is the bank ahead of the Nose, 1.9 to 2.0 m on every seed.

Every seed forced to each type (move, unevenness):

| Seed | As slide | As broken | As tumbled |
|---|---|---|---|
| 1 | 136 m, 8.5 | 30 m, 5.9 | 32 m, 5.1 |
| 2 | 102 m, 4.0 | 61 m, 4.8 | 72 m, 4.9 |
| 3 | 78 m, 2.7 | 51 m, 1.7 | 60 m, 0.9 |
| 4 | 76 m, 2.1 | 64 m, 1.5 | 64 m, 1.7 |
| 5 | 14 m, 1.8 | 0 m, 2.1 | 0 m, 2.0 |
| 6 | 64 m, 2.6 | 57 m, 5.4 | 36 m, 4.6 |
| 7 | 40 m, 4.0 | 40 m, 3.6 | 32 m, 4.3 |
| 8 | 92 m, 4.3 | 71 m, 3.9 | 81 m, 3.9 |
| 9 | 0 m, 7.2 | 0 m, 4.3 | 0 m, 4.2 |
| 10 | 63 m, 2.8 | 45 m, 4.8 | 22 m, 5.7 |
| 11 | 14 m, 2.5 | 0 m, 5.7 | 0 m, 4.9 |
| 12 | 51 m, 1.5 | 41 m, 1.4 | 50 m, 1.0 |

When a log rolls (read from the wood code, not measured in Play): a log set down slowly on bare ground is frozen where it lies, on any slope. A log that is moving across the slope is braked by a quarter of its weight, so it rolls on above about 14 degrees and stops below. A log lying down the slope starts to slide at about 31 to 35 degrees.

The side cuts in numbers: the Nose's solid is 16.1 m long and 7.5 m high. Its pivot sits 0.25 m under its bed. The bank ahead stands 1.9 m over the old land.

What is shaped, per type:
- Every type, on steep land: a shelf beside the Nose's open end, at the level of the Nose's bed, with a soft rim like the beds.
- SLIDE: one gouge along the whole line (deepest at the Nose), side banks along it, a bank ahead of each hull, a level bed under each hull, burnt ground along the line.
- BROKEN IN THE AIR: the same along the Nose's own short slide. Each fallen hull has its own gouge (14 to 30 m, 0.45 m deep), its own burnt ground, a bank ahead and a bed. No side banks at fallen hulls.
- TUMBLED: as broken, with short deep gouges (6 to 12 m, 0.8 m deep).
- Small pieces: a 7 m gouge, 0.3 m deep, lightly burnt.

Hull tilt: each piece carries its own two numbers from Art (tilt along, tilt across). Lying on a side is approved for the tumbled type (director 29 Dec, chance 0.5) and is built (Art's page ART-HAULER-SIDE-2). A side-lying hull: its bed runs along its length and holds Art's slope limits there; it sinks 30 to 60 cm; no bank ahead; its gouge ends under what lies on the ground, not under its pivot. Seed 5's Tail: other side down, roll 83, sunk 55 cm, open end 1.7 degrees higher (limit 2). Seed 7's Tail: other side down, roll 108, sunk 59 cm, open end 0.6 higher.

| Number | Value | What it does |
|---|---|---|
| gouge depth | 0.05 m at the far end to 0.5 m at the Nose | How deep the slide cut is. |
| gouge rim | 2.5 m | How softly the gouge's edge blends out. |
| gouge width | Nose 7.3, Mid 22.0, Tail 8.1 m | From each piece's size (wider of its dug-in edge and its width). |
| side bank height | 1.0 m (row `side` of berms.csv) | The pushed-up banks beside the slide. |
| side bank rim | 3.0 m (the same row) | Their soft edge. |
| bank ahead of the Nose | 2.0 m high, 5.5 m rim (row `ahead_hauler_nose`) | The pile the Nose pushed up where it stopped. |
| bed rim | 3 m | Soft edge of the level bed under each hull. |
| hull sink | 0.25 m | How deep each hull sits (Art allows 10 to 40 cm; Mid 35). |
| bed lean share | 0.7 | A bed follows the land's lean up to this share of Art's tilt limit. |
| burnt ground | gouge width + 2.5 m each side, 4 m rim | The burnt band's size. |
| a fallen hull's own gouge depth | 0.45 m (tumbled 0.8 m) | Deepest at the hull, nothing at its far end. |
| a small piece's gouge | 7 m long, 0.3 m deep, 2 m rim | |
| steepest crash-made face | 35 degrees (Lead's stand-in) | A bank, bed or own gouge widens its soft rim until its own face is under this on the land it lies on. Land already steeper keeps the plain rim. Then the last pass eases what several stamps made together. |
| widest soft rim | 10 m (stand-in) | The most a rim may grow for that. |
| steepest land under the wake place | 25 degrees (stand-in) | His place, the three wake fires and the pile, before the shelf. A steeper place is never taken. No seed of the twelve comes near it (19.8). |
| shelf from | 10 degrees (Lead, 29 Dec) | A shelf is cut when the ground under the pile or the near fire is steeper, read with the Nose's bed on it. |
| shelf leans at most | 3 degrees | Along its length, with the land. Level across. |
| shelf spare room | 1.5 m | Round the pile and the near fire. |
| shelf fill cap | 0.6 m (Lead, 29 Dec) | The most the shelf stands over the land. Past it the shelf slopes down from the bed's edge. |

Results: 17 to 22 stamps on a straight, fan, broken or tumbled crash, 43 on a curved slide (the gouge and burnt ground follow the bend in 10 m pieces that act as one stamp). 

## Layer 5: the pieces settle

Art's eight pieces lie on the beds of layer 4, at the passed size (1.3), each one solid shape. No snow drift, no contents, no machines: those are layers 6 to 9. The fires in the stills are stand-ins at the layout's places.

### The one switch

The rebuild sits behind one switch: `crashRebuild` on the crash settings (CrashWatchSettings), default OFF. The command line flag `-crashRebuild` turns it on for one run.

- OFF: the crash site he has played. The land is not cut, no layout is made, the old model is laid by the old code. Nothing of the old code was deleted.
- ON: the land is cut (layers 1 to 4) and Art's pieces are laid on it.

Both start in batch on seed 1. OFF on seed 1 gives yaw 15, 9 fires, hull fire in the Nose and the same start line as a run logged on 28 Dec before the rebuild was in the branch.

### Pieces and skins

- The eight upright models are Art's v02 skinned ones. All eight fit the piece rule.
- Each hull wears its own skin (Nose, Mid, Tail, Small): colour, normal and mask maps, drawn by the steel shader through the model's own UV (the UV0 switch in WallPlate.shader; off for everything else, so walls and the old steel draw as before).
- A side-lying hull uses Art's side model (`*_Side`), rolled about its length by the layout's angle and sunk by the layout's depth.

### Side-lying hulls

Real ones: seed 5 and seed 7 each have a Tail on its side. A forced case (`-cwSideAll`: tumbled, both free hulls rolled) gives a side-lying Mid and Tail on seed 1.

Fall back to upright, proven with tightened limits over twelve seeds (24 forced rolls each):

| limit tightened | on a side | fell back upright | pieces lost | sites moved |
|---|---|---|---|---|
| none (the real limits) | 24 | 0 | 0 | 0 |
| wing ground within 1 degree of flat | 7 | 17 | 0 | 0 |
| 40 m clear out from the open end | 24 | 0 | 0 | 0 |
| both, and the bed may not turn | 6 | 18 | 0 | 0 |

The 40 m case never fell back: nothing stands within 40 m of an open end on these seeds, so that limit is not proven by a failure.

### Kept land and the stamps

The office warned that kept land (LAND-KEEP-1) might not know about the crash's cuts. Tested on seed 2 (a shelf seed), 2601 points under the pieces and the shelf, the land cut at 1208 of them by up to 1.97 m:

1. Restart, same world: the land was kept and is the same to 0.0 mm. Kept land does hold the cuts.
2. Switch OFF, restart: the land was made again, 0 stamps, equal to the bare land; the played site is laid.
3. Switch ON again, restart: the land was made again and equals the first start to 0.0 mm; same layout.

Checks 2 and 3 pass because of a mend: each stamp maker now gives a key (`LandStamps.Keys`), and the land's keep key includes it. Without it a kept, cut land would have come back under the played site after the switch was turned.

### Stills

`layer5/`: seeds 1 (tumbled), 2 (slide, shelf), 9 (broken, shelf), 5 and 7 (tumbled, a Tail on its side; 7 has a shelf), and seed 1 forced (`s1_forced_*`: Mid and Tail on a side). Each in white day (12:00) and night (20:10). `stills.txt` says where each camera stands. `s1_OFF_*` is the switch OFF.

- `1_wake_view`: the play camera as he wakes in the Nose.
- `2_site_35m_across`, `2_site_38m_along`: the site from 35 and 38 m at eye height.
- `3_shelf`, `3_shelf_from_hull`: the shelf (seeds with one).
- `4_nose_front_bank_a/b`: the bank ahead of the Nose.
- `5_side_<hull>_outside` (25 m), `_mouth` (3 m out from the open end), `_inside`, `_inside_out`.
- `6_upright_<hull>`: an upright free hull.

## Layer 5b: the cut reads as a cut (Lead 12-29)

Behind the same switch (crashRebuild). With the switch OFF no point in the world is torn earth (checked on seed 1: 0 of 1,048,576).

- A fifth ground kind, torn earth. Every other system treats it as frozen soil: no code that asks for a kind had to change, they all fall to frozen soil for a kind they do not name.
- Where: only inside a landmark's stamps, where the land moved by 25 cm or more (the number swings from 9 to 46 cm by a noise of 2 to 3 m lumps, so the rim is ragged), or any cut deeper than 60 cm. Ground under a piece is torn earth with no snow.
- Its snow: none on faces leaning 16 degrees or more. Flatter torn ground takes snow back in lumps and tongues, up to 0.45 of the even cover. A drift of 1.6 times the cover or more buries it. Snowfall covers it like any ground.
- Its colour: one number in the look settings (0.43 / 0.39 / 0.365). Three nearby tones by the place (clods of 1 to 2 m, a grain per ground point). It does not blend with its neighbours' colour, so the rim is hard.
- The ground shader's pressed film (the 17 Dec fix for black footprints) skips it: the film is multiplied by the ground colour's alpha, and only torn earth has alpha 0. Proof: a dug hole and footprints on seed 1 OFF drawn with and without the line differ only in the smoke.
- Rock on cut faces: not built. The cut faces are eased to 35 degrees, under the world's rock rule (42), so they are torn earth. A darker rock for cut faces only would need a sixth kind.
- Limit: the tones are per ground point (0.5 m), so the earth is soft at arm's length. Clods and small rubble on it are not built.

Stand-ins (CrashLayout.R): TornFromM 0.25, TornDeepM 0.6, TornBareDeg 16, TornDustShare 0.45, TornBuryShare 1.6.

### The fallen hulls' own cuts (mended 29 Dec)

- The fault: a fallen hull's own gouge was measured from the hull's middle. The hull hid the deepest half and the rest faded to about 15 cm, so little of it was torn earth (seed 9 Tail 15 %, seed 12 Mid 10 %).
- The mend: the gouge keeps its full depth over 70 % of its length and runs out over the rest (OwnGougeFullShare 0.7 in CrashLayout, a stand-in; 0 = as before). Seed 9 Tail is now 71 % torn, seed 12 Mid 69 %.
- No piece and no site moved on 12 seeds, on today's land or the 12 km land.
- How much of the gouge lies clear of snow (under 4 cm at the game's 35 cm cover) is less: 6 to 63 % on today's land, 8 to 96 % on the 12 km land.
- Least torn after the mend: seed 1 Mid (26 %; 32 % on the 12 km land). The Tails of seeds 1 and 6 have gouges wholly under the hull, so the mend gives them nothing.
- The numbers come from `CwLandCompare.Cuts` (add `-cw12k` for the 12 km land), lines `CWCUT`.
- The stills: torn earth is only drawn on the detailed ground, 128 m round him (dropped past 176 m). Farther off the ground is the far land's plain white. A hull more than 80 m from his wake place is therefore taken with him put 40 m from it; the log says so (FORCED).
- Not judged: how the cut comes in when he walks up to a far hull on a clear day.

## Layer 6: the snow drifts (Lead 12-29)

Behind the same switch. Built with 5b in one pass.

- The world's own born-drift rule (Core/BornDrift) runs once at world start on a patch round the pieces (their corners plus 40 m, at 0.5 m). Each piece stands in it as a block of its own height. The wind is the snow's wind.
- The result is kept as a share of the even cover per point (LandStamps.SnowShareAt). The land's fill multiplies its born snow by it. Outside the patch the share is 1, eased over 10 m at the edge.
- No snow under a piece, upright or on a side (the pick for snow inside a side-lying hull). Within 1.5 m of a wall the share is halved, so no snow wall stands on the plating.
- Kept clear (share 1 at most): 1.5 m each side of his way from the wake place to the wood pile, and 2.5 m round every fire.
- Drifts are capped at 3 times the cover (about 1 m). Scoured ground keeps at least 0.6 of the cover (bare pale soil read as a fault).
- Cost: 0.7 to 0.8 s at world start. The numbers are in the kept land's key, so kept land is remade when one changes.

Stand-ins (CrashLayout.R): DriftHours 3, DriftWindMs 12, DriftMaxShare 3, DriftMarginM 40, DriftEdgeM 10, DriftWallEaseM 1.5, DriftFireClearM 2.5, DriftWayHalfM 1.5, DriftFloorShare 0.6.

Not in layer 6: snow on top of the pieces (Art's skins carry it), drift against wood and small things, any change to the falling snow or the slow world drift.

## The crash on the 12 km land (29 Dec; the 12 km land is a switch that is OFF)

The new land has a flat calm circle, 60 m in radius, at the start. A search from its centre puts most wrecks on dead flat ground.

The rule on the 12 km land:
- The seed picks a first place 100 to 150 m from the start centre. The search runs from there.
- The wake place is at least 70 m from the centre and at most 200 m from it.
- No piece lies on bare land steeper than 25 degrees. This also holds when a hull is laid on its side.
- These numbers are stand-ins in `CrashLayout.R` (OffFlatM, OffFlatSpareM, FirstPlaceLoM, FirstPlaceHiM). 0 in OffFlatM gives the old search.
- Today's land uses none of this.

What follows the crash: where he spawns, the cold's zero height and floor, and the Watcher's home. The sleepers come from the rule on this land, not from the list, and wait until the Watcher stands.

Seeds 1 to 12, three ways (full lines in `land12k_numbers.txt`):

| | today's land | 12 km, from the centre | 12 km, off the circle |
|---|---|---|---|
| seeds refused | 0 | 0 | 0 |
| mean slope under the pieces, degrees | 1.3 to 8.8 | 0.0 to 11.1 | 1.7 to 14.5 |
| seeds with a mean slope under 1 degree | 0 | 4 | 0 |
| steepest bare land under a piece | 19.5 | 23.5 | 24.6 |
| he wakes, m from the start centre | 12 to 76 | 12 to 55 | 70 to 175 |
| the Watcher's line to his place is open | 8 of 12 | 12 of 12 | 12 of 12 |
| steepest step he cannot avoid on foot | 7.0, and seed 3's far fire has no dry way found | 10.0 | 12.5 |

The types per seed are the same in all three: slide 2; broken 3, 4, 9, 10, 11, 12; tumbled 1, 5, 6, 7, 8.

Hulls on a side, every seed forced tumbled with both rolled: 19 of 24 lie on a side (23 before the 25 degree limit also held there).

Weak points: seeds 4, 9 and 11 span 22 to 25 m of height between pieces; seed 8 is still nearly flat; seed 4 lies across a steep bank; the Watcher's eye is taken 600 m over the peak in the numbers (approximate).

Play, rebuild on: seeds 1, 5 and 7 lay 8 of 8 pieces, he wakes in the hull, 3 of 3 sleepers stand. Kept-land restart on seed 1 passes. The other nine seeds have numbers and maps, not play.

Tools: `CwLandCompare.RunAndQuit -cwEyeOver=600`; `CwLayerSheets.Run -cw12k [-cwCentre]`; `CwProbe.RunAndQuit -cwSeed N -cwL5 -cw12k`. Sheets stay on disk: `land12k/`, `land12k_centre/`, `layer5_12k/`.

## Layer 7: the fires, their wood, the lane through the dead forest (29 Dec, built behind the rebuild switch)

### The wood
- The crash code writes no wood any more. All 24 places ask one call, `Fire/WoodAsk.cs`. A gate counts the places that still write themselves: 0.
- Played site, rebuild OFF, old code beside new: 71 pieces when the crash is laid, 83 when the hull night is laid, the same places to the last bit (seeds 1, 2, 7).
- After that the loose pieces roll. Two runs of the OLD code part from each other too. On seed 2 one fire's wood sometimes rolls down a slope (about 5 m of height instead of 2): 1 run in 6 with the old code, 1 in 6 with the new.

### The fires
- No fire burns on water or ice, or within 2 m of it (stand-in). A ring fire or the far fire that would, moves to the nearest dry and clear ground, up to 60 m (stand-in). If there is none the layout is refused.
- The site search no longer refuses a place because a ring fire or the far fire is wet. Only the three fires at the wake hull still do that.
- The far fire keeps its 127 m. On a curved slide it now lies on the curve.
- Nothing was shortened, softened or taken away. The fires' hours are as they were.

### The lane (`CrashWatch/CrashLane.cs`)
- 18 m wide, along the hull's line, and along the own gouge of every hull that came down alone. All widths are stand-ins.
- It gives the forest its two answers inside the stamp maker: burnt (91 m round his wake place and every fire, and 5 m past the lane) and kept free (the lane, the pieces, the fires, the pile, his ways).
- The felled trees are the forest's own trees that stood there. They lie the way the hull slid, turned outward, with broken stumps. Charred, solid, no wood in them, no axe.
- Off the forest switch there is no lane.
- Felled trunks on the 12 km land, seeds 1 to 12: 22, 54, 39, 33, 46, 35, 23, 47, 43, 71, 60, 51. The limit to act on is under 10 (Lead 29 Dec).
- Agreed with Coder 4: the answers are read once (a kept land's old workers may still ask), and the forest's bald spot round the start goes when the crash gives its shape. In his branch at 6c208a16c.
- One Play gate and stills: `CwProbe.RunAndQuit -cwLane -cwSeed N [-cw12k] [-cwNoForest]`. The far cut: `-cwFarCut`.

### In the numbers sheet since 29 Dec (was owed); read early by CrashWatchSheet.Early, the land is cut before the sheet loads
- `crash.own_gouge_full_share,0.7,share,0,1`, home CrashLayout.R.OwnGougeFullShare.
- The land is cut BEFORE the rig loads the sheet, so this number must be read at the land's making too. Written after it, it changes nothing.
- A working version of both is in e53242ace (CrashWatchSheet.cs line 105 and `Early`, line 302).

### The far cut (seed 9, Tail, a clear day, 29 Dec)
- The torn earth does pop in. At 200 and 160 m from it none is drawn, at 130 and 120 m all of it is.
- From the low ground the haze hides the change: the eye cannot find the earth at 130 m either. It takes a long lens and stretched contrast.
- From a slope above the haze the air is clear and he sees it come: at 200 and 160 m the hull stands on plain snow, at 130 m its torn earth and its snow bank are there (`s9_far_*_slope`, made with `-cwFarHigh`). It is small in the picture, about 30 of 1280 pixels wide.
- In the same stills the far ground meets the near ground in a straight-edged step of tint.
- Proposed, not built, waits for the Lead: a dark patch on the far ground under each hull's cut.
- The stills: `s9_far_*`; the `_longlens` ones are a test view from 25 m over him, not his. The snowfall was held off for them.

### Weak points
- Far hulls stand on plain white ground until he is about 130 m from them (above).
- The burnt ground's edge is no longer a hard step: the forest's deeper snow and its shelter come in over 25 m (Coder 4's `BurntOffM`, filled by CrashLane).
- The snow in the lane is white, not sooted.
- The trunks and stumps are flat black tubes with no snow on them. Look pass.
- On broken and tumbled crashes the ring fires still burn on open ground along the wake hull's line, not by the other hulls.
- A ring fire or the far fire can lie across a river from him. No order speaks of it.

## The one berm, and the crash's numbers as rows (director 29 Dec)

- The rule: a berm is the ground's own height surface, never a mesh laid on it. It is solid, takes tracks and the snow's rules, and machines path over it.
- One function lays it for any wreck or crater: `CrashWatch/CrashBerm.cs`. Its height, width and falloff are a row of `Tables/berms.csv`.
- Three tables in `GrandEngine/Assets/StreamingAssets/Tables/`: `berms.csv` (side, ahead, ahead_<piece>), `crash_fires.csv` (one row a fire: where it stands, its name), `crash_lanes.csv` (the burnt lane and its felled trees; row `crash`).
- A new fire, berm or lane is a new row, no code. A file with one bad cell is refused whole and the Console names the line and the column. The last good copy on that PC is used instead.
- The rows hold the same numbers as the code did. Checked: the land and layout on 20 seeds for the berms, on 10 for the fires and lane.
- The files are read by the shared `Core/TableReader.cs`. `CrashWatch/CrashTables.cs` only names the columns and their limits.
- Not a row yet: how much wood a fire starts with. It stays in the settings and the numbers sheet, by the fire's name. A new fire gets the settings' plain size.
- With the rebuild on, the crash lays no loose snow heap in the narrow gaps beside the hull any more: it was drawn snow he walked through. A gap under a hull's steel is still closed, by debris that is drawn. A gap in the open stays open.
- That breaks the letter of the 25 Dec order (no gap of 0.5 to 1.0 m within 15 m of the hull). The walk test goes into each such gap and out again.
- With the rebuild off, today's crash keeps its heaps as played.
- Test: `CwProbe.RunAndQuit -cwBerm -cwRebuild [-cw12k] -cwSeed N`. He walks over every berm both ways each 3 m; the whole berm is asked on a 10 cm grid if it is solid.
- Result, seeds 1 and 5 on today's land and 1, 19, 40 on the 12 km land: 0 pass-throughs, held 0 times, 0 berm meshes on the hulls. Held in 0 open gaps.
- A changed row changes the crash, no code: side berm 1 to 1.6 m gives 1.71 m of rise (was 1.03); a new fire row burns as F9; a lane 28 m wide fells 102 trees (was 22).
- `crash.own_gouge_full_share` from the sheet, 0.7 to 0.2: seed 9 Tail 71 to 26 % torn, seed 12 Mid 69 to 22 %. The Nose stays.
- Those sheet numbers are from a rerun with the hull models loaded. The first report's run had no models, so its line "the land was cut with that value" was wrong.
- The drifts at the feet of the cover rocks stay their own solid meshes for now (Lead, 29 Dec).

## No drawn ground that is not solid, and machines that never stick (Lead 29 Dec)

- Gaps: every gap under 1.0 m within 15 m of his place is walked, the ones left open too. Seeds 1, 5, 9: held 0, slipped under a hull 0. No ground had to be raised.
- Solid check, part of `-cwBerm`: every mesh named or coloured as snow or ground is asked each 10 cm if it is solid. It is RED on all three seeds. What is left is not this folder's: the snow lumps on the frozen dead (`Camp/FrozenDead.cs`) and the dug patch at the buried box (`Camp/Expedition.cs`).
- The struts under the steel lean 4 degrees at most in the rebuild (was 16): one stood out past its solid box on seed 5.
- After that mend the strut is gone from the red list on seed 5: 7 meshes, 8.0 m2 left, none from this folder. The planted fault (`-cwPlantGhost`) is written, not run yet.
- Snow or ground meshes that share more than 2 m2: only cover rocks with their own drifts, 4 to 7 pairs a seed.
- Machines: `-cwRound -cwRebuild`. 12 machines are sent round each piece from four sides and 12 to him, 396 a seed. None may stay within 1 m of one spot for more than 10 s.
- Result, seeds 1, 2, 3, 5, 9: 1980 sent, 0 stuck, 12 of 12 reached him on each. With the old two height bands, seed 1: 24 stuck.
- What it took, all in `CrashWatchPatrol.cs` and only with the rebuild on: one height band (0.20 to 1.15 m) for the map and the body; a cell is open only if the body can stand at 25 places in it; a blocked step turns off the wall by 45 or 90 degrees; a shoulder may brush a steel tip by at most 18 cm, the middle never.
- Not explained: one machine on seed 9 and one on seed 2 stood at the hull slice before the last mend. The swarm's fan-out is suspected (it looks 1.5 and 3 m ahead, past a thin wall). Both seeds now pass with it on and off, so nothing is proven. The gate prints the fan-out's say if it comes back.
- Seen once, not the wreck's: seed 3 at (119.42, -303.02), a machine circled the corner of four map cells on open snow. The office has it.

## Layer 8: the contents (director approved the tier 1 list 29 Dec; not built, waits for layers 6 and 7 to pass)

- At the Nose (wake kernel, the same on every seed): the start fire, the coat, a few tin cans.
- Within sight of the wreck: sticks, logs, hand rocks, wreck metal, the cloth for the first warm clothes, the rifle.
- Mid and Tail pieces: more metal and scrap, powder, more cans.
- Not this layer (the forest pass, Coder 4): frozen soldiers with extra cloth, lone old hulls with powder and glass, big rocks in the river.
- Source: reports/shared-memory/biome-1-dead-forest-decisions.md on main.

## Planned biome feature: lone old hulls (noted, not built)

Director, 28 Dec: by a low chance, a hull can be found standing about the forest. It is not linked to the crash site; it is a characteristic of this biome.
- So a hull across water is never part of the crash. The dry-walk guard stays for every piece of the crash itself.
- One number when it is built: the chance (or count per area) of a lone hull in the start biome.

## Layer 8: rule noted, not built

Loot that lies outside the outline needs its own check in its own layer: never on water or ice; if the place is wet, move to the nearest dry ground.

## The 12 km land with the real models, 20 seeds (30 Dec)

Made on c32e9222d in the night of 30 Dec, with the one wind. It takes the place of the table of 29 Dec, which had other wind bearings and so other crash places.

| Seed | Crash | Dry walk to every piece | Spread in height | Steepest step on foot | Steepest land under a piece | Felled trunks | Sleepers |
|---|---|---|---|---|---|---|---|
| 1 | placed | yes | 5.8 m | 8.5° | 17.6° | 22 | 3 of 3 |
| 2 | placed | yes | 8.1 m | 7.0° | 15.4° | 59 | 3 of 3 |
| 3 | placed | yes | 5.1 m | 6.0° | 14.7° | 45 | 3 of 3 |
| 4 | placed | yes | 25.0 m | 10.5° | 20.7° | 14 | 3 of 3 |
| 5 | placed | yes | 11.2 m | 8.0° | 24.6° | 46 | 3 of 3 |
| 6 | placed | yes | 12.6 m | 7.0° | 19.0° | 50 | 3 of 3 |
| 7 | placed | yes | 14.6 m | 8.5° | 17.9° | 21 | 3 of 3 |
| 8 | placed | yes | 2.4 m | 6.0° | 5.4° | 29 | 3 of 3 |
| 9 | placed | yes | 22.9 m | 11.0° | 20.0° | 50 | 3 of 3 |
| 10 | placed | yes | 33.7 m | 11.0° | 24.3° | 33 | 3 of 3 |
| 11 | placed | yes | 11.6 m | 7.0° | 24.4° | 60 | 3 of 3 |
| 12 | placed | yes | 26.7 m | 9.5° | 18.5° | 48 | 3 of 3 |
| 19 | placed | yes | 2.4 m | 35.0° | 12.4° | 42 | 3 of 3 |
| 21 | placed | yes | 3.8 m | 3.5° | 12.7° | 56 | 3 of 3 |
| 24 | placed | yes | 2.9 m | 2.0° | 7.9° | 51 | 3 of 3 |
| 28 | placed | yes | 9.9 m | 5.0° | 14.8° | 52 | 3 of 3 |
| 31 | placed | yes | 3.7 m | 6.0° | 15.7° | 56 | 3 of 3 |
| 40 | placed | yes | 6.6 m | **no dry way to the far fire** | 19.5° | **0** | 3 of 3 |
| 85 | placed | yes | 1.4 m | 7.0° | 6.7° | 36 | 3 of 3 |
| 91 | **refused** | - | - | - | - | no lane | 3 of 3 |

- Seed 40: no tree stands along the lane, so no trunk lies felled. The limit is 10. It had 64 before the one wind. The check also finds no dry way to its far fire (127 m).
- Seed 4 is the next lowest: 14 felled, from 31 trees.
- Seed 19: the steepest step to the far fire is 35.0°, right at the limit of 35°.
- Land numbers from `CwLandCompare.RunAndQuit -cwSeeds=...`, trunks and sleepers from a play run of each seed (`-cwLane -cw12k -cwNoForce -cwNoStills`).
- Those play runs do not force the rebuild: `land12k` turns the crash rule on by itself, and no hand list is read there. `land12k` off: seed 8 is refused as before, and the land is the trunk's on seeds 1 to 8 (Land12kGate, trunk 7e582e781).
- Seed 91: 9248 places and turns tried. 4359 fail on water or a guard, 4889 are too uneven. The least uneven has 9.00 m against a limit of 9 m. Out to 300 m none is better. At 9.5 m, 175 would pass the evenness.
- A refused seed still plays: the crash is laid at its first place, the land is not cut, there is no lane, and the log has an error.
- Proposed, not built: only when nothing passes at 9 m, take the least uneven place up to 9.5 m. No placed seed would move.
