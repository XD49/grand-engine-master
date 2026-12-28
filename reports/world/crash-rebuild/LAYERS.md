# Crash generation, layers 1 to 4

**Read first: `layer23_seeds1to6.png`.** It shows layers 2 and 3 together on six seeds, after the director's ruling that every seed gives a different wreck. The three-seed sheets are redrawn to match. A panel is centred off the start site when the site moved far (seed 1: 97 m).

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

## Layers 2 and 3 together: where the site sits, and which piece lies where

Sheet: `layer23_seeds1to6.png`. Bold white line = the crash's true shape (pieces, shaped land to the end of its soft rim, the wake place's fires and pile). Dashed white = the 10 m water margin. Red dashed line with arrow = the line it slid along. Yellow box with dot = the wake hull and his place. Orange boxes = the other two hulls. Thin blue = the five small pieces. Thin grey shape and orange line = the unmoved place and the move.

Weak points first.
- **Seed 1 is not placed at the 60 m search limit. It needs 170 m.** Within 60 m no place is clear of water at all: the start is a strip between a river and a lake. The map shows the 170 m place (moved 161 m). The limit in the code is still 60.
- **At a glance the six still look like one kind of wreck:** a line of three hulls with small pieces either side. Seeds 1 and 6 look alike (straight line, small turns). The two curved lines (seeds 2 and 4, 30 and 18 degrees) read as nearly straight. Only seed 3, the broken fan, and seed 5, with the Tail near and the Mid far, stand out. Wider bend and fan ranges would show more; they are stand-ins.
- **The land picks the slide's angle more than the seed does.** Five of six seeds were turned off their own rolled angle to find dry, even ground (by 17 to 70 degrees). Seed 4 flipped from 40 anticlockwise to 30 clockwise.
- Turning and the wind: the slide always stays 10 to 40 degrees off the wind, either side, so the walk out is still into the wind and home is with it. Turning does not break that. Not proven: that the start fire is still sheltered when the hull lies on the other side of the wind. That needs a Play run (layer 6 or 7).
- "Every hull door reachable on foot" is only guarded by clear ground: 3 m all round each walk-in hull. Slope and step at the doors are not tested until layer 9.
- Evenness is read under the three hulls and across the line, not under every small piece. Seed 4's hull slice lies on a slope over 12 degrees and gets a deep bed.
- The water test reads the land every 2 m. A stream under 2 m wide could slip through.

Fixed on every seed (the wake kernel): he wakes at the same place in the Nose; its fire, the near fire (5 m), the second fire (14 m) and the wood pile keep the same offsets from the hull. These never move: banks and pieces keep clear of them instead.

What each seed rolled, and where it landed:

| Seed | Wind toward | Slide off the wind | Line | Near hull | Far hull | Move | Turn off its roll | Unevenness | Shape to water | His place to water |
|---|---|---|---|---|---|---|---|---|---|---|
| 1 | 170 | 40 clockwise | straight | Mid 33 m, turned -2 | Tail 70 m, turned -10 | 161 m (needs the 170 m limit) | +17 | 8.3 m | 13.2 m | 61 m |
| 2 | 180 | 10 clockwise | curved 30 left | Mid 32 m, turned +8 | Tail 90 m, turned -13 | 60 m | +23 | 4.6 m | 12.0 m | 31 m |
| 3 | 180 | 10 clockwise | broken fan | Mid 44 m, 12 m left, turned -16 | Tail 91 m, 13 m right, turned +31 | 32 m | +39 | 4.6 m | 12.3 m | 58 m |
| 4 | 90 | 30 clockwise | curved 18 right | Mid 43 m, turned +5 | Tail 92 m, turned +11 | 41 m | +70 | 3.1 m | 12.1 m | 40 m |
| 5 | 330 | 20 clockwise | straight | Tail 36 m, turned -25 | Mid 90 m, turned -2 | 22 m | 0 | 3.4 m | 13.6 m | 28 m |
| 6 | 130 | 10 clockwise | straight | Tail 42 m, turned -21 | Mid 83 m, turned -6 | 32 m | +22 | 2.4 m | 16.7 m | 33 m |

All six ended clockwise of the wind after turning, though the seeds rolled two clockwise and four anticlockwise (+23, -13, -29, -40, +20, -12). That one-sidedness is not explained yet; it may be chance on six seeds or a lean in the search. Small pieces (m up the line, m to the side):
- Seed 1: Engine 10 up 18 left; Wing end 62 up 25 right; Hull slice 15 up 12 right; Fin 80 up 21 left; Propeller 86 up 19 right.
- Seed 2: Engine 14 up 20 right; Wing end 114 up 9 right; Hull slice 32 up 24 left; Fin 86 up 24 left; Propeller 48 up 16 right.
- Seed 3: Engine 40 up 24 right; Wing end 24 up 25 left; Hull slice 109 up 11 right; Fin 12 up 24 right; Propeller 95 up 20 left.
- Seed 4: Engine 99 up 18 left; Wing end 80 up 23 right; Hull slice 59 up 22 right; Fin 19 up 20 right; Propeller 46 up 26 left.
- Seed 5: Engine 52 up 22 left; Wing end 33 up 22 right; Hull slice 108 up 14 left; Fin 17 up 15 right; Propeller 54 up 24 right.
- Seed 6: Engine 80 up 26 left; Wing end 24 up 22 right; Hull slice 20 up 22 left; Fin 21 up 12 right; Propeller 99 up 22 left.

Numbers for where the site sits (layer 2):

| Number | Value | What it does |
|---|---|---|
| water margin | 10 m (stand-in) | No water within this of the crash's true shape. Lake, pond and river alike. |
| even enough | 9 m (stand-in) | A place rougher than this is never taken. **Ours; the Lead's to put to the director.** |
| search limit | 60 m | How far the site may move. Seed 1 needs 170 m. |
| search step | 10 m | The grid the search tries. |
| turn step | 10 degrees | The slide angles the search may try, inside the range below. |
| cost of moving | 0.05 m of unevenness per metre | Among even places, how much nearer is preferred. |
| cost of turning | 0.05 m of unevenness per degree | How much the seed's own angle is preferred. |
| his place from the start site | 18.3 m downwind, 35.0 m left | Where he wakes before any move. |

Ranges the seed rolls from (layer 3), all stand-ins:

| Number | Range | What it does |
|---|---|---|
| slide off the wind | 10 to 40 degrees, either side | The slide's heading against the wind. Was fixed at 25 clockwise. |
| gap, wake hull to next hull | 28 to 46 m | Was 36 m. Made longer when needed so the next hull's front bank clears the second fire. |
| gap, next hull to far hull | 36 to 58 m | Was 48 m. |
| line shape | straight, curved or broken fan, one in three each | The shape of the slide line. |
| bend of a curved line | 18 to 40 degrees over 100 m, either way | It starts 10 m up from the wake hull. |
| fan: hulls off the line | 7 to 15 m, on opposite sides | Only on a broken fan. |
| fan: hull turn | 15 to 40 degrees, either way | Only on a broken fan. |
| hull turn on a straight or curved line | Mid up to 10, Tail up to 30 degrees | Either way. |
| which hull lies far | Mid or Tail, even chance | The other lies near. |
| small pieces along the line | from 10 m up to 28 m past the far hull | Each of the five on its own. |
| small pieces off the line | 9 to 26 m, either side | Any turn. |
| room between small pieces | 2 m | Guard: no overlap. |
| clear ground round a walk-in hull | 3 m | Guard: its doors are not blocked by another piece. |
| room round the wake place's fires and pile | 3 m | Guard: the wake kernel is never crowded or moved. |
| wake hull | Nose | Which hull he wakes in. |

## Layer 4: land shaped

Dark band = burnt ground. Blue tint = cut (the gouge and beds). Pale yellow = raised (banks). Pink = any face over 45 degrees, which he cannot walk. Thin black boxes = the pieces, for place only.

Weak points first.
- At this scale the shaping is small. The gouge is 13 to 35 px wide. A close-up sheet is quick to add if he wants one.
- The crash makes a few faces over 45 degrees at the new places: seed 1 16 m2 (up to 53), seed 2 1 m2 (46), seed 3 14 m2 (up to 54). They sit at bed and bank edges. Not fixed, as told.
- Almost all the pink is the land's own: seed 1 3,600 m2, seed 2 10,800 m2 of mountain side, seed 3 113 m2.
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

Results: 20 to 22 stamps on a straight or fan line, 43 to 44 on a curved one (the gouge and burnt ground follow the bend in 10 m pieces that act as one stamp). The layer 4 map is redrawn at the new places. Not yet judged; it follows layer 3.

## Layers 7 and 8: rule noted, not built

Fires, wood and loot that lie outside the outline (the middle ring, the far fire, any loot point beyond it) each need their own check in their own layer: never on water or ice; if the place is wet, move to the nearest dry ground. The outline's water margin does not cover them.

Today the site search still refuses a place when any fire's first place is wet. That is stricter than this rule and goes when layer 7 is built.

The middle ring now follows the bent line; the far fire still lies straight up from his place. Both are layer 7 and their places are not settled.
