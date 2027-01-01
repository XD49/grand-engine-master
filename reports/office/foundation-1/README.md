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

## The lift and the column (1 January)

All behind `grid.foundation` (with `grid.frame`). Off, nothing changes.

What is in:

- A column stands on a block: the 1 m and the 2 m column, on a block level with the ground and on a raised block; a wall piece and a floor go on its top.
- Wood rests on floors and on blocks. Every stone block and every standing floor is a fixed box in the wood's own physics world (`FireScene/WoodBodies.SetSolids`, told by `Loop/Grid/GridWoodRest.cs`). The fire's own code is untouched but for that one call.
- What a block fills goes to its top, once (`Loop/Grid/GridFoundLift.cs`): wood whose middle is over the square and which lies more than 10 cm under the top, and lying stones, each with its underside on the top.
- What lies under a raised floor stays under it. What is dropped on it stays on it.
- Three refusals with words: the wreck's own fire; a standing tree ("a tree stands here: cut the tree first, and its stump"); a block where a piece stands ("a piece stands there: take it down first"). A charred stump does not refuse.
- The right mouse on a block that carries a column: the block stays, the column stands; he reads "a piece stands on the block: take it down first".

Last run: `HudGate.FoundationLift` on 53df368cf, the 57 rows he plays: 52 green, 0 red. Pictures (not in git): `office-stills/foundation-lift/run14`.

### Claims that changed, and why

- OLD: after a block is set under a pile, every piece lies on the top. NEW: every piece is on the top or in the open beside the block, none inside or under it, none missing, none lifted twice, at least half on the top. WHY: a loose round stick that settles anew can roll off the edge. It lies in sight and still burns. The Lead's call: good enough, the wood is not held still.
- OLD: a fire keeps its number of pieces. NEW: each piece by its id: burnt up is fine, a middle that crossed the square's line is fine and named, vanished or new from nothing is a fault, and no weight comes from nothing. WHY: the count was of middles over one square; a stick that shifts 5 cm changed it.
- OLD: a lifted stone is "not under the top". NEW: its underside within 3 cm of the top, both ways. WHY: the old claim passed stones hanging 30 cm in the air, a fault the check's own log showed. The lesson for the next checks: ask both sides, not too low AND not too high.
- OLD: "inside a block" read at a piece's lowest end, in the check and in the lift. NEW: its lowest point over the square. WHY: a stick tipped over the edge hangs its low end outside, in the open; by that end the lift pushed it up 2 to 3 times.

### For the closed list

- A stick may roll off the block's edge.
- A stick let go with Q from a narrow raised floor mostly lands on the land: Q throws it 1.5 to 3 m. Of 20 throws on a floor 4 m by 1 m, 2 stayed, 18 flew over the edge, 0 went through. Wood dropped out of the window stays on the floor.
- A ring stone can stand inside a log that lies on the top (9 cm, the whole stone; on the land before the lift it was 5.8 cm, 65 %). After 2 January: a stone in wood is moved out to the wood's edge.
- The game has no stacking: a second block on a square is refused ("a stone block is there").
- The game has no beam: a floor between two columns is refused.

### Weak points

- The stand-in stones of a hearth ring on a raised floor or block are not felt by the wood.
- A stick dropped on a block is proven only on a block level with the snow.
- The warm stone came off the lifted ring with the second press of F (the first took a ring cobble before it); proven by the game's count of warm stones taken, not by a reading of its heat in his hands.
- Blocks in the check are FORCED onto fires; the hammer's own way onto a burning fire was not walked.

### Not tested

- On 53df368cf only the lift check ran. Walk, foundation, the box check, switch-off against the trunk and the Loop tests last ran on 6c8aa0dc1 (green but the box check, which needs the full rows and is the Office Coder's).
- A boulder under a block: no rule.
- A fire in a pit of blocks: whether he can feed it from the blocks.
- A second player.

### Not yet seen by him

All of it. Turn on: `grid.foundation,1` and `grid.frame,1` in his switch file. To try:

- Build a fire with a ring of stones, let it burn, set a raised block on it: does the pile look right on the top, do the stones sit, does a stick that rolls off look natural or broken?
- Lay a floor on wall pieces over a burning fire: does the fire look right under it, is the warmth there?
- Drop wood on a floor and on a block, from the window and with Q.
- A column on a block, a wall piece and a floor on the column.
- ALT+F5, ALT+F9, and look again.

Only he can say whether a burning pile 1 m up on a stone block looks like his fire.
