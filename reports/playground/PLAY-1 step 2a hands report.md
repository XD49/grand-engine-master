# PLAY-1 step 2a: hands, climb stamina, walk speed (Coder 2, 2026-12-16)

## Behaviour changes on real land (read first)
- **Forward probe**: refuse and hands now read the steeper of the centred and a forward probe, so 55 deg and up is refused at the foot by the rules rather than stopped by the controller. This also changes his normal walk on real land.
- **exhaustedUpShare 0.35**: when exhausted, his uphill speed on slopes over 10 deg is x0.35. This also changes the normal walk.
- **Walk x1.15**: the player's walk and run are 15% faster everywhere.
- **Height cost**: climbing now costs stamina by the height gained.
- **Coder 4's walk gate was NOT run**: Terrain1bWalkGate is windowed.

## Cons
- **Sprinting uphill is now slower than walking**: sprinting up 20-30 deg (30 m ramps) is slower than walking, because the run exhausts him and exhausted uphill is x0.35. For example, 30 packed sprint 0.45 m/s vs walk 0.78. Perhaps exhaustedUpShare should only apply once the sprint stops, or be milder.
- **Deep 80 cm at 50 deg** "stops" at 0.5 m. The snow sinks him, so the rules never see 50 under the feet.
- **Packed snow at 50 deg** is now "refused at 0 m" (before: slid back). Packed snow is not hands ground, so the walk refuse catches it first.
- **60 deep 45 and 55 packed** read "stopped at the foot", not "refused". The controller still blocks them before the refuse is recorded.
- **Three existing Move tests expected the old walk speed**: I updated them to x walkSpeedMul (MoveLoadTests x2, Stam1Tests x1).
- **Not checked**: it was not felt by a human, and real land was not walked.

## What it is (all live, MoveSettings > climb)
| Setting | Value |
|---|---|
| Walk multiplier | x1.15 |
| Free climbing | under 15 deg (refills as on the flat) |
| Height cost | fades in to the full 0.5 stamina per metre up at 25 deg |
| Hands | 42-50 deg on rock and deep snow (loose snow 10 cm and over) |
| Hands cost | x2 |
| Hands speed | 12 m/min of height at 42, falling toward 3 m/min at 60 |
| Hands top | 50, the bare-hands cap; climbing gear raises it to 60 in the gear part |
| Steeper than the hands top | refused |
| Controller limit | max(walk cap, hands top) + 5, which follows the setting live |

Packed snow, ice and scree get no hands; packed snow still slides from 39 deg.

## Numbers (table.csv has before/after columns and a "refills going up" column; table_before.* is the previous table)
| Slope | Before | After |
|---|---|---|
| Long 300 m at 10 deg | 0 spent | 0 spent, refills |
| Long 300 m at 20 deg | 0 spent | 25 spent per 100 m up |
| Long 300 m at 30 deg | 0 spent | 50 spent per 100 m up (as asked), 0.78 m/s, 23 m/min |
| 45 rock | scramble 0.46 m/s | hands 0.36 m/s, 15 m/min, 9.9 stamina per 10 m up |
| 45 deep 45 | scramble 0.22 m/s | hands 0.18 m/s |
| 50 deep 20 / 45 | scramble | hands 0.22 / 0.14 m/s |
| 50 rock | refused at 0.9 m | refused at the foot |
| 55-70 rock, deep 20/80 | stopped at the foot (controller) | refused at the foot |

Deep snow height cost is now charged: 30 deg deep 80 cm costs 4.0 per 10 m (before the fix 0.0).

## Gates
- **Suite (521 tests)**: the only failures were ForestStandTests.CostOfABurningStand (the known timing failure) and the three walk-speed tests above, now fixed. The Move tests then ran 48/48 green.
- **Table**: PASSED, 0 errors logged.
- **Clean-tree compile**: on the pushed sha.

## How he plays it
1. Open D:\Game Dev\GE-coder2-t2\GrandEngine in Unity 6000.6.10f1.
2. Use the menu **Survival > Playground**, then press Play.

| Key | Does |
|---|---|
| WASD + mouse | walk and look |
| Shift | run |
| ] / [ | next / previous lane |
| 1-9 | the packed lane of 0, 10, ..., 60 deg |
| 0 | the 300 m slopes (10 / 20 / 30) |
| Home | the first lane |
| Tab | hide the readout |
