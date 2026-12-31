# Foundation, step one

Branch `office/foundation-1`, from `office/joint-16` at c849ae836. Switch `grid.foundation`, **OFF** by default; it needs `grid.frame,1`.

## What is in

- **The slab is a block.** With the switch on the hammer's STONE SLAB is a STONE BLOCK of one square. It fills its square from the ground up to a whole level of the build.
- **The first block** sets the grid's place, its turn and its level, and carries the mark (a dark plate with a notch that shows the grid's forward).
- **No range.** A build has squares two round every standing piece (the sheet's `grid.block_margin`), however far from the first block.
- **All squares are drawn**, on the ground or on a block's top.
- **Read only on change.** A build of blocks is read when a piece comes or goes, the square he aims at each frame, and every five seconds while he holds a piece near it (the snow moves). Not every half second.
- **Walls reach down.** A wall or stair on the ground no longer asks for flat ground or a column. It stands on the build's level and its body, with its collider, goes down to the ground under the snow. The limit is 2 m (`grid.reach_down_m`), measured to the snow top; deeper it is refused with words.
- **The big slab goes:** refused with "the big slab is gone: build with stone blocks". It is still listed in the hammer's menu (that file is the Office Coder's; one line after his merge).
- **Two builds never join:** a first block right beside another build is refused with words.
- **Old slabs load as first blocks** when the switch is on.
- **Two stones a block** (`grid.block_stones`), back when it is taken up with the right mouse. The first block goes last.
- **Co-op:** a block is set through one call that takes the player; builds and blocks are things of the world; paying is the builder's own pack.
- The save keeps blocks (ALT+F5, ALT+F9). A build keeps its rules if the switch is turned off later.

## The check: his faults

His world, seed 1, his 51 rows plus `grid.foundation,1`. Results are filled in below from the run.

**Green on 362bb942f** (1 January, 01:47): fresh checkout, the switch list, the sheets, compile, the play check. The 159 Loop tests (five new) and the build save check with the switch off were green on d745c374f; the two commits after it changed only the play check's own file.

At three places (he is set down beside each square; the press is the check's own):

| Place | First block | Second beside it | Wall on the block | Wall next to it on lower ground | Run of 10 blocks |
|---|---|---|---|---|---|
| Slope of 10.0 degrees, 35 cm of snow | set, 2 stones | set | set | set, ground 0.24 m lower, reaches down 0.69 m | 10 of 10, last one 10 m from the first, top 2 m over it |
| Slope of 19.7 degrees, 39 cm of snow | set, 2 stones | set | set | set, ground 0.53 m lower, reaches down 1.12 m | 10 of 10, 10 m, top 3 m over it |
| 30 cm of loose snow laid by the check (45 cm in all), 2 degrees | set, 2 stones | set | set | set, reaches down 0.49 m | 10 of 10, 10 m, top 1 m over it |

**Nothing was refused at the three places.** At each, the two walls stand on one level.

Then: right mouse on the last block takes it up, 2 stones back. A first block right beside another build is refused: "too near another build: set the block on one of its squares, or begin farther off (two builds never join)". The big slab is refused. ALT+F5 and ALT+F9: 3 builds, 32 blocks, 6 walls and 235 squares before and after, the walls reach down as before.

**200 spots within 150 m of him, the rules alone (no hand), by slope:**

| Asked | under 5 degrees | 5 to 15 | 15 to 25 | over 25 (up to 69) | Refused with |
|---|---|---|---|---|---|
| A first block | 59 of 59 | 69 of 69 | 46 of 46 | 11 of 26 | 15 x "too steep for a first block: its square falls # m, a block fills # m at most" |
| A block beside it (4 sides) | 236 of 236 | 276 of 276 | 184 of 184 | 36 of 44 | 8 x "the ground lies # m under the build's level here: a block reaches down # m at most" |
| A wall on the ground beside it (4 sides) | 236 of 236 | 276 of 276 | 184 of 184 | 36 of 44 | 8 x "the ground lies # m under the build's level here: a piece reaches down # m at most" |
| A wall on the first block | every spot | | | | none |

So up to 25 degrees nothing is refused; over 25 degrees it is refused only where a square falls more than 2 m.

## Weak points

- **The left and right mouse button in the check are the check's own press.** Without a window the mouse is not locked to the view and the hammer takes a button only then. The number key, the look, ALT+F5 and ALT+F9 are real.
- **Uphill, blocks step up a whole metre** as soon as the ground is more than 25 cm over the level. He cannot walk up a 1 m step; stairs do that. Whole-metre terraces by choice are step two.
- **Wood, a fire and machines do not stand on a block's top:** they still read the land under it (step four). Whether he walks on a block's top was not checked by a walk; the block has a collider like a floor.
- Squares of two builds can overlap when both grow towards each other; the nearer square wins. The rule only keeps a new first block away.
- The block is one stretched grey block; a long reaching wall has a stretched texture.
- Two earlier runs were red on the 10 degree slope only: the check pressed while the view still settled after he was set down, and the block went one square nearer. The check now presses when the ghost is on the square. The rules did not change between the runs.
- A stair that reaches down has a filled foot to look at, but no collider under its steps.
- The row `rock_block` of pieces.csv is not used by the block.

## Not tested

- Nothing was seen by a person: no still, no window.
- The switch off against the trunk "to the letter" (GridOffSameGate, two runs) was not run. Off, the build save check (GridSaveGate) and the 159 Loop tests are green.
- An old slab loading as a first block: written, not run.
- Columns and boxes in a build of blocks; a second player.

## Not yet seen by him

All of it. To turn it on: write `grid.foundation,1` in his switch file (with `grid.frame,1`). To try: hammer in the hand, set a block on a slope, a second beside it, a wall on the block and one on the lower ground next to it, then a row of blocks well past 4 m; ALT+F5 and ALT+F9. Only he can say whether the block, the mark and the reaching walls look right.
