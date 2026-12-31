# DEADFALL-1: the dead trees no longer lay their wood twice

A mend of a fault, so it has no switch. Files: `FireScene/Night/Deadfall.cs` and two lines of `FireScene/Night/NightScene.cs`. The check: `CrashWatch/Editor/CwDeadfallCheck.cs`.

## The fault

A dead tree keeps 22 pieces of wood under it and lays a new one when some are gone. It lost count of the wood that already lay there in two cases, and then laid its whole 22 again:

1. **After a load.** All wood is made anew, and the tree did not know the new pieces. A load also counted as nearly a day gone by, which let up to 6 pieces a tree appear at once.
2. **When he went so far off that the ground was put away**, with no load at all.

There was no limit. Pieces under each of five trees by the wreck (seed 1, 12 days away after each step):

| | today | with the mend |
|---|---|---|
| at the start | 22 to 24 | 22 to 24 |
| 12 days 400 m off, then 12 days 60 m off, no load | 44 to 46 | 22 to 24 |
| after 1 load | 66 to 68 | 22 to 24 |
| after 2 loads | 88 to 90 | 22 to 24 |
| after 3 loads | 110 to 112 | 22 to 24 |

## The mend

- A tree knows its wood by the pieces' own numbers, which the save already kept.
- What a tree knows (its stock, the time it has waited, the numbers) is saved with the ground it stands on.
- While its ground is put away, the wait runs on, and what is owed is laid when the ground is back.
- After a load no time counts as gone by. Midnight and skipped hours count as before.

## A save made before the mend

Such a save has no notes from the trees. On its first load a tree takes the twigs and sticks that lie under it for its own, once. It lays none on top of them, and nothing that lies there is ever removed.

- A pile that already came twice (44) stays until he uses it; the tree lays new wood once it is below its 22.
- His own sticks under a tree count too: that tree lays none until they are gone.
- If nothing lies under a tree, it lays its first 22, as today: the save cannot tell a tree he cleared from one he never came near.

| the save with no notes, five trees by the wreck | the mend without this | with it |
|---|---|---|
| before the save | 22 to 24 | 22 to 24 |
| after the load, and 12 days later | 44 to 46 | 22 to 24 |
| two pieces taken, then such a save again | 64 | 20 |
| 12 days after that | 64 | 22 |
| a tree he never came near | 44 (laid twice in the loads before) | 22 |

## Proven (seed 1, on trunk 3fca8042c)

- The check fails on today's code (`today_check.txt`) and passes on the mend (`mend_check.txt`): the same count after save, load, save, load, after 60 m away and back, and after 400 m away and back.
- Wood he took comes back as today, one piece every 600 s of the game's clock. Two pieces taken, in waits of 600 s: no load 1.01 and 2.01; a save and load half way 1.01 and 2.01; 400 m off for more than half of the wait 1.02 and 2.00.
- Unit tests of FireScene, Core, Items and One: 471 passed, 0 failed, 8 skipped.
- The case of the save with no notes: red on the mend before it (`old_save_before.txt`), green now (`old_save_check.txt`).
- No error in the log and no refused sheet in any run.

## Not proven

- One seed, and the five trees nearest the wreck (46 trees in all).
- Pieces were taken out by the check, not burnt. A tree treats both alike: the piece is gone.
- The save was loaded in the same session, which is the only way the debug save works today.
- The save with no notes was made by the check: a new save with the trees' notes taken out. No real old save file was loaded.
- The whole gate has not run on this branch.

## Known

- In a save made before this mend the time a tree has waited for its next piece is not known: the wait starts anew.
- If he loads, never goes near a distant tree and saves again, the time that tree waited in between is lost: its next piece comes later.
- `today_check.txt` has two red lines about a spot 450 m off that he could not be carried to. That was the check's fault; the spot is 400 m off now.

## What the director may notice

Less wood under the dead trees in a long game: a tree stays at its 22 and no longer grows a pile. The number that sets how fast it comes back is `perDay` (3 a day), unchanged.
