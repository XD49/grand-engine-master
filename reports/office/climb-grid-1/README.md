# SWARM-CLIMB-1 on his grid buildings (30 December 2026)

**In short:** about half of the machines also climb walls made of the grid's own pieces, go over and come down inside. Nobody fell from a whole wall in the last run. The check ends with **1 FAILED**: a test of how fast a waiting climber gets a place (see "Failed"). The switch `enemy.climb_high` stays OFF and the overhang row stays at 0.5 m.

Same ways of measuring as in the test yard: 12 machines sent, he stands inside, 35 to 60 s. The buildings are placed with the grid's own calls, once square to the swarm's map and once turned 30 degrees. In every row but "pieces break" the gnawing does no damage.

## Failed

**A waiting climber should be on the wall within 6 s once the gnawer beside it is taken away: 4 of 5 were, one took 7.1 s.** 16 machines at a 3 m wall, six sendings, each done twice:

| | On the wall after |
|---|---|
| Gnawer beside it taken away (nobody waited in one sending) | 0.2, 0.6, 0.8, 3.8, 7.1 s |
| Nothing done | 2.0, 2.0, 3.2, 3.8, 5.3 s, and one not within 15 s |

This is too few to say how much taking the gnawer away helps. Three were up in under a second, which never happened with nothing done; the other two were no faster. Only 2 of the 5 went up at that gnawer's own place.

## Known small fault

One climber, on the turned wall with a stair outside: it stood 1.4 m out from the wall, 2.3 m to one side of its middle, and did not get up, though it was not simply waiting. The places it did not take were 4 held by others and 3 that it judged it could not walk to. That is 1 of the 5 climbers there, and 1 machine in all the rows where climbing is possible in the last run.

## Test yard beside grid walls (overhang row 0.5 m, last run)

| Building | Test yard: climbers in | Grid: climbers in | Fell (grid) |
|---|---|---|---|
| 3 m wall | 5 of 5 | square 5 of 5, turned 6 of 6 | 0 |
| 6 m wall | 4 of 4 | square 6 of 6, turned 7 of 7 | 0 |
| Overhang that stops them | lip of 1 m: none climbs | floor two pieces out: none climbs | 0 |
| Overhang below the row | lip of 1 m with the row at 1.2 m: 5 of 5 | floor one piece out: 7 of 7 and 8 of 8 | 0 |
| Hut with a roof, he is inside | none climbs, they gnaw | the same | 0 |
| Hut with a roof, he stands on it | not tried | square 5 of 6 up, 1 waits; turned 4 of 4 up | 0 |
| Wall that breaks | 2 of 3 over, 4 pieces broken | 5 over, 7 through, 9 pieces broken | 1 |

Only on the grid:

| Building | What happened |
|---|---|
| Doorway 1 wide, 2 high | square: 8 over the wall, 4 through the door. Turned: 6 over, 3 through the door |
| Window (a middle piece out) | 4 of 4 climbers over |
| Stair against the outside | 4 of 5 climbers over; nobody walked in by the stair |
| 1.5 m of snow against the wall | 6 of 6 over |
| The pieces under two climbers broken | nothing hangs in the air 3 s later |

- **Feet:** in every measured moment on a wall or roof at least two feet touch it. While a machine bites him it rears up, as on the ground, so only its feet are counted then.
- **The one fall** is at the breaking wall: a climber let go over a small drop. In the case after it, where I break the pieces under two climbers on purpose, one drops because its wall is gone, as it should.
- **Red run** (switch left off): 27 checks fail, as they should. The yard's own check still passes with these changes.

## Waiting

The Office Lead's rule: a climber may wait at the foot while others hold every place in its reach, at most 1 in 5 on a wall. The small hut has no such limit: its sides are short, so there are few places. In the last run nobody waited on the four plain walls. The run before it had 1 of 5 and 1 of 6 waiting on the two square walls and 2 of 6 at the small hut; the count changes from run to run.

## For the director: how far must a floor stick out to stop them?

How far the floor's edge really stands out from the wall face they hang on:

| | From a panel | From a post |
|---|---|---|
| Floor on the wall tops (one piece out) | 0.25 to 0.31 m | 0.25 m |
| One floor piece further (two pieces out) | 1.25 to 1.31 m | 1.25 m |

What that means at each value of the row (0.2 m gave the same as 0.25 m):

| Building | Row 0.5 m (now) | Row 0.25 m |
|---|---|---|
| Floor one piece out | they get over it | none climbs |
| Floor two pieces out | none climbs | none climbs |
| Roofed hut, he is inside | none climbs, they gnaw | none climbs, they gnaw |
| Roofed hut, he stands on the roof | **they come up to him** | **none climbs** |

**The question:** should one floor piece sticking out be enough to stop them? At 0.25 m every hut with such a roof edge all round can no longer be climbed at all.

## What the grid showed that the yard did not

All mended in the swarm's own files; nothing in the grid's folder is changed.

- **Turned walls:** a turned wall fills only part of a map square. A climber at its corner lost its climbing map and stood there. It now uses the ground square beside it.
- **Corners and thin tops:** climbers slipped at corners of the wall's top, and beside a window. They now keep to the middle of their side and do not go up where another wall runs in right behind the top.
- **Narrow floor edge:** feet now look further in for something to stand on.

## Not proven, not clean

- Frame cost: 84 machines at the yard's 6 m wall took 0.79 ms a frame with the switch off and 1.01 ms with it on, worst single frame 14 ms. Before these changes it was 0.75 ms on. Other programs ran, so I cannot say whether the climbing got dearer. It needs a run with nothing else on the PC.
- "OFF equals today" was not measured again for these changes. By reading: with the switch off, `SwarmRig.cs` only resets two counters more.
- Results differ a little from run to run, even with the same sending.
- Tried in the siege scene with free pieces, his health held and him moved by code. Not tried with doors that open, nor with other piece kinds than walls, floors and a stair.

## See it

Pictures on the office PC, not in git: `office-stills/climb-grid-1`. `SIDE_BY_SIDE_overhang_rules.jpg` shows both rows; `3m_3_from_where_he_stands.png` and `6m_3_from_where_he_stands.png` are from inside. They were taken before the last two mends (corners of turned walls).

## Files

`Swarm/SwarmClimb.cs`, `SwarmFace.cs`, `SwarmRig.cs`, `Swarm/Editor/SwarmClimbGrid.cs` (new; `SwarmClimbGrid.Go`, `-climbRed`, `-climbOut <folder>` for pictures). Results: `gate.txt`, `gate_red.txt`. Same switch and number rows as before.
