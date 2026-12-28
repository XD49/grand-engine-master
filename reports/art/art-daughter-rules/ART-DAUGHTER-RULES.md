# ART-DAUGHTER-RULES: how a daughter foundry is laid out

These are the rules I followed by hand in both daughters, written so a generator could follow them. There is no code here.

## Weak points first

1. The rules come from two layouts by one hand. A third could break some of them.
2. "First / second" gives the two values I used. The room between them is a guess, not a tested range.
3. The rules make a daughter that works. They do not make one that looks good; that was judged by eye.
4. No rule covers enemies, loot or our dead.
5. Nobody has walked either daughter.
6. A script tested part of the checks in section 9. It found faults in both daughters that I had missed by eye, so the checks matter more than the rules.

## 1. The grid

1. A cell is 1 m and a level is 1 m.
2. A piece 1 cell long stands on a whole number. A piece 2 or 4 cells long stands on a half.
3. The two corners of one side of a hall are an odd number of cells apart, centre to centre (7, 9 or 11 so far). Then walls 2 long and floors 2 x 2 fill it with no gap.
4. Floors start half a cell inside the corner's centre and run on under the walls.

## 2. The order

In, melt, cast, join, out. Every daughter has all five, once each, in this order. Each step touches the next one, or is one door and one ramp away.

## 3. What joins what

| Piece | Must join | How |
|---|---|---|
| Intake, 2 x 4 | The heart's feeding mouth | End to end. Its high end is at level 4 |
| Way up to the intake | Level 4 | Four ramps in a row, or a hillside 4 m high |
| Heart, 6 x 6 | Intake, lid channel, flue | On three of its sides: mouth and flue opposite each other, tap between them |
| Flue, 2 x 3 | Heart and stack | Straight, in the air. Heart's centre to stack's centre: 5.5 m along, 0.5 m aside |
| Channel under a lid | The heart's tap | At once, then on through the hall door |
| Channel | Channel, turn, split, mould | Edge to edge, all on one level. Every branch ends in a mould or outside the walls. In the first daughter the pots have no supply, which is a fault and not a rule |
| Melt pot | Mould | On the square next to it, tipping toward it |
| Hall wall | Corner, T, doorway or wall | Never an open end. A solid block may close it |
| Roof square | Every floor square of a hall | But not over the press |
| Roof edge | The outside of every hall wall | But not over a doorway |
| Ramp | Solid block or ground under it | One ramp for each level |

## 4. What must be near what

| | First | Second |
|---|---|---|
| Heart to the hall door | 2 m | 2 m |
| Tap to the first turn of the channel | 9 m | 7 m |
| Tap to the farthest mould, along the channel | not joined | 13 m |
| Mould to press | 5 m, same hall | next hall, 2 m lower |
| Press to the nearest way out | in the same hall | in the same hall |
| Stacks of blanks | near the press and outside the gate | the same, and in both halls |
| Slag | in the yard, 7 to 8 m from the heart | beside the heart, and at the top of the hill |

## 5. Sizes

| | First | Second |
|---|---|---|
| Whole ground, cells, without ramps outside | 23 x 19, and the stack behind | 22 x 24 |
| Halls, outside | 12 x 12 | 10 x 10 and 10 x 8 |
| Free ground beside the heart, but for its flue side | 2 m at the least | 2 m at the least |
| Floor squares (2 x 2) to one pier | 9 | 12.5 and 20 |
| Doors to a hall | 2 | 2 |

A pier never stands on a square with a channel or a mould, and never in the only free cell beside one.

## 6. On a slope

1. The metal goes downhill, never up.
2. The ground is cut in flat terraces. A hall never stands on two levels.
3. The edge of a terrace lies under a wall or under solid blocks, never in the open.
4. Under each edge there are as many blocks as there are levels of drop.
5. A drop of n levels takes n ramps, so 2n metres in a straight line from the door.
6. A hall wall has a slot, so the light shows from outside. It is plain where earth stands behind it. Yard and court walls are always plain.
7. The lowest piece on the downhill side goes down into the ground, or a block goes under it.

## 7. The player

1. Nothing he walks through is under 2.4 m clear.
2. Hot metal is built as if it burns. Every room has a way from door to door that crosses no open channel.
3. A channel that runs through a doorway is under a lid there, over the whole width.
4. No way is narrower than 1 m. His body is 0.7 m.
5. He can reach every yard, court and hall without jumping.
6. There are at least two ways in.

## 8. What should differ from one daughter to the next

These gave the two their different feel, strongest first:

1. The ground: flat, or falling, and by how many levels.
2. The number of halls, and whether joining has its own.
3. The side of the heart where the hall stands, and which way the channel turns.
4. Open yard at the start, or court at the end.
5. Pots into a double mould, or a split channel into two moulds.
6. One gate or two.

The heart and the stack were the same in both, and that is the weakest part. They need a second outline.

## 9. Checks to run on every result

1. No two pieces share a cell, but for floors under walls, a ramp in a doorway and the flue in the air.
2. Following the metal from the tap reaches every mould, with no gap.
3. Following the player's cells reaches every room from outside, with no open channel crossed and 2.4 m clear.
4. Every hall is closed: walls, corners and doors make a full ring, with a roof over it.
5. No block, wall or floor hangs in the air on the downhill side.

6. Slag and stacks of blanks count as walls in check 3, and the way must be 1 m wide. No blank stands inside another piece.

`ArtSource/Buildings/TwoSides/v03/check_routes.py` runs checks 1, 3, 5 and 6 on both layouts. It does not test the free heights. Checks 2 and 4 were done by eye.

Both daughters pass the script now. The first one's pots have no supply, so check 2 would refuse it.

A generator that fails a check should throw the layout away and make another, and not patch it. That is for a generator only. By hand I patched both daughters.
