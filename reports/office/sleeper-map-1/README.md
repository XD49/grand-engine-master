# The machines' map stays at the sleeper he is at (SLEEPER-MAP-1)

**State, 1 January: GREEN on seeds 1 and 7 (f0cbf28f1).** Branch `office/sleeper-map-1`, on top of `office/map-read-1`. Switch `enemy.sleeper_map_stays`, OFF.

## What was wrong (found by reading; the old way in the check shows it)
- A sleeper whose core he has taken keeps its full thaw, and the most thawed one leads whenever no raid clock runs. So at his second or third sleeper, each time the Watcher loses him, the machines' map jumps back to the first. The machines at the second are then off their map and go straight at their goal, not round things.
- Each time a sleeper claims the map, it is thrown away and read whole in one frame (about 340 ms here), also when it is round that sleeper already.

## What the switch does
1. **Who leads.** A sleeper whose core is out, or whose fire is out, gives way to the most thawed one that burns; if none burns, the one that leads already keeps the lead. A raid that runs at a sleeper still holds the lead there.
2. **The map stays** when it is round that place already. It is still read again when the land was loaded anew, when the land's window slid off it, or when a ground rule changed. The log line then says why (`SWARM map: it is round that place already but is read again`).

Off: who leads, when the map is read and what is on it are as before.

## The check (`HudGate.TwoSleepersRun`, any seed)
The same evening twice in one play, the old way and the new: the first sleeper's fire, a raid, its core taken; the second one's fire, found and lost three times; the second core taken. It counts the whole readings of both.
- **Must hold:** in every frame after each loss the map, the way and the lead are the second one's; no whole reading in the new evening.
- **Must not break:** a raid runs at the first while the second burns too (the map stays at the first); a save made between the two, loaded, then a raid (the map is read once from the loaded land).
- The map that stayed is compared with one read at that moment. Up to 3 cells may be otherwise, because the ground sinks by itself; they are named.

The fire, the thaw and the Watcher's find and loss are given by hand, by the same calls the game makes. No waves are sent, so it does not show the machines walking.

## Results, seeds 1 and 7 (1 January, f0cbf28f1)
32 claims each, all held. No exceptions, 59 switches taken, 0 refused, no refused sheet.

| one evening with two sleepers, seed 1 and seed 7 | switch off | switch on |
|---|---|---|
| whole readings in one frame (two kinds not counted, see below) | 12, 12 | 0, 0 |
| frames after a loss in which map, way or lead was not the second one's | 90 of 90, each of 3 times | 0 of 90, each of 3 times |
| longest frame of a find and loss | 406, 349 ms | 47, 31 ms |
| the first half thawed and out, the second burns: frames with the wrong lead or map | 150 of 180 | 0 of 180 |

- **Not counted, off or on:** the reading after a load, and the one when the check sets him down at the second sleeper (one on seed 1, none on seed 7). He does not walk there in this check.
- **With `crash.trunks_block` on too (72018febe, seed 1): GREEN,** the same 32 claims; 12 whole readings off, 0 on; longest frame of a find and loss 35 ms.
- The raid at the first kept the map and the lead there. The save from between the two, loaded, then a raid: the map was read once and stayed at the second.
- The map that stayed beside one read at that moment: 0 of 16384 cells otherwise.
- **Not shown:** that the game with the switch off is the same as the version before this branch (by reading it is; the old way in this check is this code with the switch off). Machines walking, the home laptop, a storm.

- **Seen in this check:** single frames of 1.2 to 7.4 s, next to nothing of it the machines'. Those looked at come as the check puts him down hundreds of metres away: likely the land loading at once, not looked into.

## What to know
- The save does not hold the sleepers (found by reading: they are not in it). Loaded in the same play they stay as they are; this branch does not change that.
- A half thawed sleeper whose fire is out (core still in) led before one that burned with less thaw: the same jump. In the same switch (Lead, 1 January), with its own case in the check.

## For him to look at
Nothing yet.
