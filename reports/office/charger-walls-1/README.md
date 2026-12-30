# The charger at a building wall: counted, mended, counted again (30 December 2026)

From trunk `db621ca97`. Count before: `d1f9fbe3a` (`count_before.txt`). Mend: `6c95e18b7`. Count after: `count_after.txt`, PASSED.

Charges that broke a piece, of 10, before -> after. Before, all the others stopped as at a rock and the wall stayed whole.

| | 30 frames a second | 60 | 120 |
|---|---|---|---|
| East-west, straight wall | 10 -> 10 | 10 -> 10 | 10 -> 10 |
| North-south, straight wall | 7 -> 10 | 2 -> 10 | 0 -> 10 |
| East-west, wall turned 30 degrees | 10 -> 10 | 10 -> 10 | 10 -> 10 |
| North-south, wall turned 30 degrees | 9 -> 10 | 9 -> 10 | 9 -> 10 |
| East-west, one post met by the shoulder | 0 -> 10 | 0 -> 10 | 0 -> 10 |
| North-south, one post met by the shoulder | 5 -> 10 | 3 -> 10 | 0 -> 10 |
| Stopped by a rock | 10 -> 10 | 10 -> 10 | 10 -> 10 |
| Stopped by a 15 cm tree | 10 -> 10 | 10 -> 10 | 10 -> 10 |

It stops the same distance from the rock and the tree as before.

## The cause
`CellAt` widened a piece by 1 m along world x and 0.1 m along world z, so a piece was found by direction of the map. A second test, 0.25 m further, did not know the grid's walls and called them rocks. Along z that second test won, more often the shorter the frame's step.

## The mend
- One question, `Swarm/SwarmRam.cs`: which standing wall piece (any `IBreakCell`) does the charger's own body meet, in its own direction, over its full width and the whole way it moves in this frame. It is asked before "is it a rock", and the rock test leaves all wall pieces out.
- One charge breaks one piece: the one its middle line meets among those it touches first. On a straight wall the broken piece was never more than 0.45 m off its line (pieces are 1 m wide).
- **No switch**: it mends a decided rule, a charge breaks one piece and stops.

## What else changes
- Walking asks the same question. A walk broke no piece in any count (both directions, 30 and 120 frames a second), before or after. East-west it now comes as near to the wall as north-south (its middle 1.8 m off it; before 2.7 m).
- Read in the code, not counted: walking east-west, a piece at its shoulder now holds it up, as north-south already did.
- Read in the code, not counted: only pieces at its own body height count. Before, height was not looked at.

## Not proven
- One level high walls, no wind-up and no hunt: forced in the check are free pieces, his health held, he stands 23 m away, 11 trees within 16 m taken away, each charge started by code, a new wall for each.
- A rock standing less than about 0.25 m plus one step in front of a wall can still lose to the wall, as before.
- The full gate has not run on this branch.

## To look at
A charge north-south at a built wall: one piece goes, the charger stops there.

To run: `-batchmode -nographics -executeMethod GE.Survival.Swarm.EditorTools.SwarmChargeGrid.Go -chargeOut <file>`; with `-chargeCount` it only counts.
