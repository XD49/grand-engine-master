# Crash generation, layers 1 to 4

Maps: `layer1_seeds123.png` to `layer4_seeds123.png`, same folder. Seeds 1, 2, 3 side by side. North is up. 1 px = 0.625 m, each panel is 320 m across, centred on the start site. Made by `CwLayerSheets.Run` with no Play.

How to read every sheet: blue arrow in the black disc = where the wind blows TO. White arrow = north. Thin dark lines = a height line every 2 m. Blue = water. Brighter grey = higher land.

Layers 5 to 9 are not built. Fires are off all four sheets.

## Layer 1: bare land + wind

Weak points first.
- Only two different winds in three seeds: 170, 180, 180. The wind is read in 10 degree steps and all three starts have their dry land to the north.
- Seed 1 has a lake with a dead straight west edge, 320 m long. That is the land's own shape, not the crash. A finding for the land's owner.
- Seed 2's panel holds a 156 m mountain side, so its height lines crowd into a white band. Nothing is wrong there; it is steep.

| Number | Value | What it does |
|---|---|---|
| wind bearings | 36 | The wind is one of 36 directions, 10 degrees apart. |
| wind look distance | 160 m | How far out from the start site the land is read to find the dry, walkable side. |
| wind steep limit | 25 degrees | A run out from the start stops at ground steeper than this. |
| wind = from the land side | rule | The wind blows FROM the longest dry walkable side, so home is downwind. |

The wind now reads the bare land in the game too (one line in `Camp/CampRig.cs`). A crash cut into the land can no longer turn its own wind. With no stamps in the game yet, today's wind is unchanged.

## Layer 2: where the site sits

Changed after the director's word: the site now keeps away from water by what the crash really takes up.

Thin white box = the first box (pieces + 5 m). Bold white box = the outline: pieces, all shaped land to the end of its soft rim, the hull fire, the two near fires and the wood pile. Dashed white = the outline plus the 10 m water margin; all of it must be dry (lake, pond, river alike). Thin grey box + orange arrow = the unmoved place and the move.

Weak points first.
- **Seed 1 fails at the 60 m search limit.** No place within 60 m holds the outline plus 10 m clear of water. A limit of 70 m is needed. The map shows seed 1 at 70 m; the code still says 60.
- **Seed 1 leaves his played place, 67 m away** (60 m downwind, 30 m left). The land there is NOT even enough: 15.8 m against the 9 m stand-in (his played place: 8.6 m). His place is 33 m from water there (played place: 39 m).
- The played place cannot be kept by any margin with this test. The outline is a box, and its corner reaches the lake. The crash's true shape there is 7.8 m from water, so only a test on the true shape with a margin of 7 m or less would keep it.
- Seed 1 at a margin of 8 m: the 60 m limit works, but the place is still off the played one (50 m downwind, 30 m left) and rough (14.0 m).
- Seed 2 is a little over the stand-in too: 10.1 m against 9 m.
- The site never turns to fit the land. It only moves.

Measured reach past the first box, m (plus = goes past it, minus = stays inside):

| | Seed | Left | Right | Nose end | Tail end |
|---|---|---|---|---|---|
| (a) shaped land, with rims | 1 | -2.5 | -4.8 | +3.0 | +4.9 |
| | 2 | -2.5 | -1.3 | +3.0 | +5.5 |
| | 3 | -2.7 | -2.0 | +3.0 | +7.9 |
| (b) hull fire, near fires, pile | 1 | -15.9 | -22.9 | -15.9 | -93.9 |
| | 2 | -15.4 | -21.0 | -15.9 | -92.5 |
| | 3 | -17.6 | -20.3 | -15.9 | -90.2 |
| (c) middle ring of fires | 1 | -2.5 | -12.9 | -42.6 | -43.2 |
| | 2 | -3.4 | -7.6 | -40.4 | -44.7 |
| | 3 | -4.7 | -9.5 | -40.6 | -41.1 |

What it says: the crash is longer than the first box (3 m at the nose, 5 to 8 m at the tail) and narrower (1 to 5 m inside it at the sides). The fires at the hull and the pile are well inside. The middle ring also fits inside the new outline on all three seeds, but only just on the left (0 m to spare on seed 1, 0.9 m on seed 2, 2.0 m on seed 3) and by luck of where the banks push the fires, not by rule. It is better handled per fire (layer 7). The far fire lies 15 to 18 m past the tail end and is left out.

Sizes: first box about 127 x 47 m. Outline about 137 x 42 m. With the margin about 157 x 62 m.

| Number | Value | What it does |
|---|---|---|
| water margin | 10 m (stand-in) | The outline keeps this far from any water. |
| outline | measured, not a number | Pieces + shaped land to the rim's end + hull fire, near fires, pile. Worked out per place before anything is cut. |
| his place from the start site | 18.3 m downwind, 35.0 m left | Where he wakes before any move (seed 1 as played). |
| even enough | 9 m (stand-in) | The unmoved place is kept if its unevenness is at or under this. **Ours; the Lead's to put to the director.** |
| search limit | 60 m | How far the site may move. Seed 1 needs 70 m. |
| search step | 10 m | The grid the search tries. |
| cost of moving | 0.05 m of unevenness per metre moved | How much the search prefers staying near. |

Where each seed lands now:

| Seed | Move from the start | Before this change | Unevenness | His place to water | Outline edge to water |
|---|---|---|---|---|---|
| 1 | 60 m downwind, 30 m left (needs the 70 m limit) | unmoved | 15.8 m | 33 m | 13 m |
| 2 | 50 m upwind, 20 m right | 60 m upwind | 10.1 m | 31 m | 11 m |
| 3 | 50 m upwind, 20 m left | 10 m upwind, 20 m left | 2.7 m | 43 m | 12 m |

Unevenness = height range under the three hulls plus the side lean across the slide.

## Layer 3: slide line + which piece lies where

Red dashed arrow = the slide, pointing the way the aircraft slid. Yellow box with the dot = the wake hull and his place. Orange boxes = the other two hulls. Thin blue boxes = the five scatter pieces.

Weak points first.
- The order along the slide is fixed: Nose, Mid, Tail, every seed. Only the scatter and small turns change with the seed. Three seeds look alike.
- The wake hull is always the Nose (the director's open answer 2). It is one name; another hull can be set.
- The Tail's front is not yet turned to the machines' side. That is layer 9's check.
- Boxes are each piece's full size, not its outline.

| Number | Value | What it does |
|---|---|---|
| slide off the wind | 25 degrees clockwise | The slide's heading against the wind. Gives seed 1's walk: out into the wind, home with it behind. |
| wake hull | Nose | Which hull he wakes in. |
| Mid up the slide | 36 m | Distance from the Nose to the Mid body. |
| Tail up the slide | 84 m | Distance from the Nose to the Tail. |
| hull side jitter | 1.5 m | How far Mid and Tail sit off the slide line, by seed. |
| hull turn | Mid 8 +/- 5, Tail -10 +/- 6 degrees | Each hull's turn off the slide. |
| Engine | 20 m up, 15 m right (+/- 3) | Scatter piece place; any turn up to 40 degrees. |
| Wing end | 50 m up, 18 m right (+/- 4, 3) | Same. |
| Hull slice | 60 m up, 13 m left (+/- 4, 2) | Same; turn up to 25 degrees. |
| Fin | 98 m up, 11 m right (+/- 4, 3) | Same. |
| Propeller | 106 m up, 8 m left (+/- 4, 3) | Same. |

## Layer 4: land shaped

Dark band = burnt ground. Blue tint = cut (the gouge and beds). Pale yellow = raised (banks). Pink = any face over 45 degrees, which he cannot walk. Thin black boxes = the pieces, for place only.

Weak points first.
- At this scale the shaping is small. The gouge is 13 to 35 px wide. A close-up sheet is quick to add if he wants one.
- The crash makes a few faces over 45 degrees at the new places: seed 1 none, seed 2 25 m2 (up to 58), seed 3 11 m2 (up to 55). They sit at bed and bank edges. Not fixed, as told.
- Almost all the pink is the land's own: seed 1 466 m2 by the lake edge, seed 2 19,500 m2 of mountain side south-east of the site. Seed 3 none.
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

Results: 20 to 21 stamps per seed. All three sites moved with the layer 2 change, so the layer 3 and 4 maps are redrawn at the new places.

## Layers 7 and 8: rule noted, not built

Fires, wood and loot that lie outside the outline (the middle ring, the far fire, any loot point beyond it) each need their own check in their own layer: never on water or ice; if the place is wet, move to the nearest dry ground. The outline's water margin does not cover them.

Today the site search still refuses a place when any fire's first place is wet. That is stricter than this rule and goes when layer 7 is built.

At the new places the fires outside the outline stand this far from water: seed 1 ring 14, 27, 37, 41, 42 m and far fire 35 m; seed 2 all 55 m or more; seed 3 ring 25, 26, 36, 50, 56 m and far fire 39 m.
