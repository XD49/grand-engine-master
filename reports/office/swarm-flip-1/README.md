# SWARM-FLIP-1: machines that circle instead of walking on (30 December 2026)

**In short:** the cause is found and mostly mended, behind `enemy.steady_way`, OFF. At a forced copy of home's spot, rounds fall from 936 to 11 with the switch on, and no machine sticks. One of my own checks still fails: it asks that no machine circles, and 2 of 72 still count as circling, with 6 rounds at most. Home's real place is not tested.

## The cause

There is a ledge at the corner of the four cells in home's table. A machine may drop 2.5 m a step but climb only 0.9 m. While it walks past, something moves it sideways off the ledge. It cannot step back up, so it walks round and is moved off again.

Both the fan-out and the push from other machines do this. With either one taken away, they still circle.

## The mend

With the switch on, sideways drift may not carry a machine into a cell that its own map rates as dearer, if it could not step back or walk on from there. Its own way is never held back.

The switch also mends a second fault: when the snow on his trail changed while a map was being made, the finished map counted as current. It is now made again. This matters only with `enemy.trail_reread` on.

## Measured (seed 3's world, FORCED ledge, 72 machines in six groups, 25 s each)

| | Rounds | Machines that circle | Most by one | Stuck | Came past |
|---|---|---|---|---|---|
| Off, as today | 936 | 7 | 194 | 0 | 66 |
| Off, no fan-out | 176 | 8 | 41 | 0 | 72 |
| Off, no push | 701 | 15 | 220 | 3 | 60 |
| **On** | **11** | **2** | **6** | **0** | **71** |

- A round: a machine comes back to a cell it left at least 3 cell changes ago. Circling: 3 rounds or more.
- The numbers with the switch off change from run to run (783, 936 and 925 rounds), because the frames are not equally long.
- Red run (switch left off): 2 checks fail, as they should.

## Not clean, not proven

- **The failed check.** I followed one circling machine with the switch on. It stands exactly on the point where the four cells meet, moves about a millimetre a frame across the borders, and then walks on. I did not follow the other one. I left the check as strict as it was.
- **Home's real place.** The ledge is written into the map by the gate so that it gives home's table. 22 `Hauler_*` files of `survival/crash-rebuild-clean` (`ad1be5b8b`) are missing on the server, so I cannot build the wreck. Once they are uploaded, run home's `CwProbeRound` there with the switch off and on.
- **How the spreading looks.** Not judged by eye.

## For the director

With `enemy.steady_way,1`, watch a group come past the wreck: do they still spread out well, and does any one circle?

## Files

`Swarm/SwarmRig.cs` (`Drifts`, `Flow.Stale`), `Swarm/SwarmSheetRows.cs`, `Swarm/Editor/SwarmFlipGate.cs`. Results: `first_run.txt` (the place not made, so nothing shown), `second_run.txt`, `third_run.txt`, `third_run_red.txt`.
