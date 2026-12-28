# LAG-MEND-A: cold wood sleeps (trial, for his verdict)

Branch `survival/lag-mend-a`. Switch: `WoodFireSettings.coldWoodSleeps`, next to `quickLookup` and `windNearHeat` (ON; off = every piece worked out every step, as before).

## Weak points
1. **The worst frame is hardly better.** The longest frame of all the "on" readings is 72 ms at the hull and 77 ms at F3, against 71 and 80 ms off. The mean is what drops.
2. **Snow comes onto sleeping wood in shares**, one about every 1.6 s, not every 0.1 s; the pieces take turns, at most 3 of 40 in one step. A share is under 1 gram at 4 cm/h. After 300 s the snow on the wood is the same to within 0.0006 kg.
3. **A fault found and mended today:** a sleeping log that something outside the fire turned to ash did not wake, and the stick on it hung in the air. Now it wakes, goes, and the stick falls. In play this needs wood burnt away while he is far off; it has not been seen in play.
4. **Two older tests now run with the switch off** (`FastPathSameAsFull`, and `WindNearHeatSameAsEverywhere`). They compare every number of every step exactly, and the snow shares break that. Sleeping wood has its own tests.
5. **The frames and the burnt nights were measured one mend earlier** (e54ca0bbe: before the ash mend and before 1769cdf27 came in). Not measured again.
6. Not seen by a person in play.

## He will also see this, and it is not the sleeping
Wood drops when the snow under it is dug away or melts. That comes from sleeper-1 (the ground wakes the wood), with the switch on or off.
Known there, not mine and not mended here: a stick at the rim of a wreck floor can count as buried and hang when its snow is dug (Coder 3 has it).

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

**Frames after the walk north** (about 1,185 pieces, about 1,040 asleep; four rounds each, off and on in turn; `facts/frames_and_nights.txt`)

| place | mean off | mean on | rounds off | rounds on |
|---|---|---|---|---|
| hull | 40.6 ms | 31.1 ms | 38.3 40.4 41.3 42.5 | 26.6 30.3 35.1 32.4 |
| F3 | 43.9 ms | 33.7 ms | 43.6 44.5 45.8 41.8 | 31.4 36.4 34.6 32.3 |

**Fire tests:** TESTS_LINE

## Stills
Switch on, the game's own night, nothing forced but where he stands (clock about 1290). They show the pieces lie there as before; sleeping has no look of its own.
- `fire_sleeping_wood_1.png`, `fire_sleeping_wood_2.png`

## Touched
`Fire/WoodFire.cs`; `FireScene/WoodBodies.cs, WoodDraw.cs, WoodDryView.cs, WoodFireHold.cs, WoodFireRig.cs`; tests in `Fire/Tests/WoodFireGridTests.cs`, `FireScene/Tests/WoodBodiesTests.cs`; probe `WatchBeam/Editor/LagProbe.cs`. No numbers.csv change.
