# Burn times on the LoopC fire (Lead 12-17)

The camp fire's own model (WoodFire, the scene's WoodFireSettings), run off the clock in 0.1 s steps beside the camp (its snow, its shelter). Each load is lit by the same starter (6 dry sticks 2 cm x 0.7 m, a flame at one end) with the load laid over it; times are from the flame.

- burnt piece = a shattered burnt-tree piece, 6.5 cm x 0.7 m, water 0.06 (as LoopRig makes them)
- thin dead piece = 8 cm x 1.0 m, water 0.12 (dead wood's start water)
- big-tree log = 35 cm x 1.0 m, water 0.12 (about 48 kg)
- day (clock 780 s): wind 2.0 m/s, snowfall 0.2 cm/h, air -4.7 C
- night (clock 1770 s): wind 2.0 m/s, snowfall 0.2 cm/h, air -6.7 C

The fire model has no air temperature in it (the air works on him, not on the wood); only wind and snowfall reach the burn. The start area's mild weather has the same wind and snowfall by day and by night, so the two columns are the same run.

Revives = one dry stick (2 cm x 0.7 m) laid on top of the pile at its hottest spot catches flame within 120 s: tested halfway through the embers, and 2 min before cold ash.

| load | when | peak kW (at min) | min until only embers | min until cold ash (run over) | stick revives, mid-embers | stick revives, 2 min before ash |
|---|---|---|---|---|---|---|
| 4 burnt pieces | day = night | 41.4 (0.2) | 7.5 | 14.4 | yes | yes |
| 8 burnt pieces | day = night | 63.2 (0.2) | 7.5 | 14.4 | yes | yes |
| 16 burnt pieces | day = night | 106.8 (0.2) | 7.5 | 14.4 | yes | yes |
| 32 burnt pieces | day = night | 193.9 (0.2) | 7.5 | 14.4 | yes | yes |
| 4 thin dead pieces | day = night | 52.8 (0.3) | 10.4 | 20.0 | yes | yes |
| 8 thin dead pieces | day = night | 86.7 (0.3) | 10.4 | 20.0 | yes | yes |
| 1 big-tree log | day = night | 30.9 (0.6) | 2.3 | 5.5 | yes | yes |
| 2 big-tree logs | day = night | 46.2 (0.6) | 108.1 | 209.9 | yes | yes |
| 4 big-tree logs | day = night | 76.8 (0.6) | 107.9 | 209.7 | yes | yes |
| the starter alone | day = night | 20.3 (0.2) | 1.3 | 2.3 | yes | yes |

Fed in turns (times from the first flame; the second load laid on top at the hottest spot):

| load | peak kW (at min) | min until only embers | min until cold ash | what caught |
|---|---|---|---|---|
| 8 burnt pieces: 4, then 4 more when only embers are left (7.5 min) | 41.4 (0.2) | 15.2 | 22.1 | the second 4 caught |
| 4 burnt pieces going; at 15.0 kW (3.9 min) 2 burnt pieces + 1 big-tree log on top | 41.4 (0.2) | 18.0 | 21.2 | the log caught: 15% of it burnt |

(the table took 153 s of real time to run)
