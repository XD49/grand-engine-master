# LAG-MEND-A: cold wood sleeps (trial, for his verdict)

Branch `survival/lag-mend-a`. Switch: `WoodFireSettings.coldWoodSleeps`, next to `quickLookup` and `windNearHeat` (ON; off = every piece worked out every step, as before).

## Weak points
1. **The gain on the longest frames is not settled.** First round: 72 ms at the hull and 77 at F3 with it on, 71 and 80 off. Second round, on today's build: 69 and 57 on, 98 and 93 off. The mean drops in both rounds.
2. **Snow comes onto sleeping wood in shares**, one about every 1.6 s, not every 0.1 s; the pieces take turns, at most 3 of 40 in one step. A share is under 1 gram at 4 cm/h. After 300 s the snow on the wood is the same to within 0.0006 kg.
3. **A fault found and mended today:** a sleeping log that something outside the fire turned to ash did not wake, and the stick on it hung in the air. Now it wakes, goes, and the stick falls. In play this needs wood burnt away while he is far off; it has not been seen in play.
4. **Two older tests now run with the switch off** (`FastPathSameAsFull`, and `WindNearHeatSameAsEverywhere`). They compare every number of every step exactly, and the snow shares break that. Sleeping wood has its own tests.
5. **The burnt nights in the game were run before the ash mend and before b69caeab6 came in.** The frames and all the tests were run again after both.
6. Not seen by a person in play.

## He will also see this, and it is not the sleeping
Wood drops when the snow under it is dug away or melts. That comes from sleeper-1 (the ground wakes the wood), with the switch on or off.
A stick at the rim of a wreck floor that hung when its snow was dug is mended by Coder 3 in b69caeab6, which is in this branch. Left there: two twigs that do not fall when dug, and rim sticks that rest on the floor's rim.

## Proof
**The same night burnt twice from the same wood** (about 1,185 pieces, 600 s of night, a log fed every 15 s, wind turning six times):

| wind | caught, gone cold or burnt away at another time | heat, off / on | wood left, off / on | fire step, off / on |
|---|---|---|---|---|
| 2 m/s | 0 | 53.123 / 53.123 MJ | 122.1935 / 122.1935 kg | 11.0 / 4.2 ms |
| 6 m/s | 0 | 29.271 / 29.271 MJ | 123.5801 / 123.5801 kg | 7.0 / 2.3 ms |
| 11 m/s | 0 | 16.120 / 16.120 MJ | 127.1847 / 127.1847 kg | 6.6 / 1.5 ms |

**The three worst cases**
- A cold stick laid on a burning fire catches after 1.4 s, awake or asleep; a fire lit beside it: 1.6 s both ways.
- Wood in falling snow: weak point 2.
- Support dug away: drops 28.7 cm with the switch off and on, moving after 0.1 s off, 0.2 s on. Support burnt away: falls in both, after the mend in weak point 3.

**Frames after the walk north** (about 1,185 pieces, about 1,030 to 1,040 asleep; four readings each, off and on in turn; on b69caeab6 merged, `facts/frames_merged.txt`)

| place | mean off | mean on | rounds off | rounds on |
|---|---|---|---|---|
| hull | 39.5 ms | 29.2 ms | 34.4 40.0 38.1 45.6 | 28.8 30.4 29.7 28.0 |
| F3 | 46.8 ms | 32.6 ms | 43.1 50.2 48.4 45.3 | 31.1 34.1 33.1 31.9 |

The round before the merge: hull 40.6 to 31.1, F3 43.9 to 33.7 ms (`facts/frames_and_nights.txt`).

**Fire tests:** 197 of 199 on the merged build. The two that fail are the old ones, `ACribBurnsDownWithoutPopping(0,1)` and `CostOfABurningStand`.

## Stills
Switch on, the game's own night, nothing forced but where he stands (clock about 1290). They show the pieces lie there as before; sleeping has no look of its own.
- `fire_sleeping_wood_1.png`, `fire_sleeping_wood_2.png`

## Touched
`Fire/WoodFire.cs`; `FireScene/WoodBodies.cs, WoodDraw.cs, WoodDryView.cs, WoodFireHold.cs, WoodFireRig.cs`; tests in `Fire/Tests/WoodFireGridTests.cs`, `FireScene/Tests/WoodBodiesTests.cs`; probe `WatchBeam/Editor/LagProbe.cs`. No numbers.csv change.
