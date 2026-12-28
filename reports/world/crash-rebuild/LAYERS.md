# Crash generation, layers 1 to 4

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
- Tumbled hulls stay upright. Art's pieces allow 4 degrees of tilt at most (Mid 2 across), so none lies on its side.
- "15 to 35 m apart" for tumbled is clear ground between two hulls' boxes. Their middles end 40 to 56 m apart.
- The far fire and the middle ring still lie along the wake hull's line on every type. On broken and tumbled that is open ground, not by the other hulls. Their places are layer 7.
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
| room between small pieces | 2 m | Guard: no overlap. |
| clear ground round a walk-in hull | 3 m | Guard: its doors are not blocked by another piece. |
| room round the wake place's fires and pile | 3 m | Guard: the wake kernel is never crowded or moved. |
| wake hull | Nose | Which hull he wakes in. |

## Layer 4: land shaped

Dark band = burnt ground. Blue tint = cut (the gouge and beds). Pale yellow = raised (banks). Pink = any face over 45 degrees, which he cannot walk. Thin black boxes = the pieces, for place only.

Weak points first.
- At this scale the shaping is small. The gouge is 13 to 35 px wide. A close-up sheet is quick to add if he wants one.
- The crash makes a few faces over 45 degrees at the new places: seed 1 11 m2 (up to 50), seeds 2 and 3 none. They sit at bed and bank edges. Not fixed, as told.
- Almost all the pink is the land's own: seed 1 470 m2, seed 2 10,100 m2 of mountain side, seed 3 95 m2.
- Steep cut sides will turn to bare rock by the ground's slope rule (rock from 42 degrees). Soft rims or a "soil" mark would stop that. Not done.
- The burnt ground shows on the map only. The game's ground does not read the tint yet (waits for Art's skin).

| Number | Value | What it does |
|---|---|---|
| gouge depth | 0.05 m at the far end to 0.5 m at the Nose | How deep the slide cut is. |
| gouge rim | 2.5 m | How softly the gouge's edge blends out. |
| gouge width | Nose 7.3, Mid 22.0, Tail 8.1 m | From each piece's size (wider of its dug-in edge and its width). |
| side bank height | 1.0 m | The pushed-up banks beside the slide. |
| side bank rim | 3.0 m | Their soft edge. |
| bank ahead of the Nose | 2.0 m high, 5.5 m rim | The pile the Nose pushed up where it stopped. |
| bed rim | 3 m | Soft edge of the level bed under each hull. |
| hull sink | 0.25 m | How deep each hull sits (Art allows 10 to 40 cm; Mid 35). |
| bed lean share | 0.7 | A bed follows the land's lean up to this share of Art's tilt limit. |
| burnt ground | gouge width + 2.5 m each side, 4 m rim | The burnt band's size. |

Results: 17 to 22 stamps on a straight, fan, broken or tumbled crash, 43 on a curved slide (the gouge and burnt ground follow the bend in 10 m pieces that act as one stamp). The layer 4 map is redrawn at the new places. Not yet judged; it follows layer 3.

## Planned layer: the dead tree forest (noted, not built)

Director, 28 Dec: the first and easiest biome is the dead tree forest; the wreck crashes into it; wood is easy there; the forest is added in a later pass.
- The start land carries a dead tree forest before the crash.
- The crash cuts a swath through it: felled, snapped and burnt trees along each gouge.
- Plenty of wood within a short walk of the wake place.
- Nothing in the layout code blocks trees standing inside the site. It only places pieces, fires and land stamps. The forest pass can ask the layout how far any point is from the crash's true shape and from each gouge, to clear, fell or burn trees there.
- One thing to decide then: the evenness and room tests do not know trees, and should not need to.

## Layers 7 and 8: rule noted, not built

Fires, wood and loot that lie outside the outline (the middle ring, the far fire, any loot point beyond it) each need their own check in their own layer: never on water or ice; if the place is wet, move to the nearest dry ground. The outline's water margin does not cover them.

Today the site search still refuses a place when any fire's first place is wet. That is stricter than this rule and goes when layer 7 is built.

The middle ring now follows the bent line; the far fire still lies straight up from his place. Both are layer 7 and their places are not settled.
