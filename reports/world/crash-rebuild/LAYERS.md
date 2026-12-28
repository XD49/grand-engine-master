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

White box = the site (all eight pieces plus 5 m). Dashed grey box = the old place, with an arrow to the new one.

Weak points first.
- Seed 2 moved the full 60 m, the search limit. The old place lay in the pond. A wider limit might find better land, or might not.
- Seed 1 stays where he played it, but only because "even enough" is set to 9 m and its place measures 8.6 m. At 8 m the search would move seed 1 off the played place. **"Even enough 9 m" is a stand-in of ours, the Lead's to put to the director.**
- All three sites sit within about 10 m of water. Seed 3's box corner touches the river; the pieces themselves are dry.
- The site never turns to fit the land. It only moves. The turn belongs to the wind (layer 3).

| Number | Value | What it does |
|---|---|---|
| his place from the start site | 18.3 m downwind, 35.0 m left | Where he wakes before any move (seed 1 as played). |
| even enough | 9 m (stand-in) | The unmoved place is kept if its unevenness is at or under this. |
| search limit | 60 m | How far the site may move to find dry, even land. |
| search step | 10 m | The grid the search tries. |
| cost of moving | 0.05 m of unevenness per metre moved | How much the search prefers staying near. |

Results: seed 1 unmoved, unevenness 8.6 m. Seed 2 moved 60 m upwind, 5.7 m. Seed 3 moved 10 m upwind and 20 m left, 3.6 m. Unevenness = height range under the three hulls plus the side lean across the slide.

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
- The crash makes a few faces over 45 degrees: seed 1 4 m2 (up to 47), seed 2 1 m2 (46), seed 3 13 m2 (up to 55). They sit at bed and bank edges. Not fixed, as told.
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

Results: 20 to 21 stamps per seed. Land raised by up to about 2 m, cut by up to about 1.5 m (seed 1). Beds lean 2.8 degrees or less.
