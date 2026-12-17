# Burn times on the LoopC fire, the four pieces (Lead 12-17, WOOD-4)

The camp fire's own model (WoodFire, the scene's WoodFireSettings), run off the clock in 0.1 s steps beside the camp (its snow, its shelter). Each load is lit by the same starter (6 dry sticks 2 cm x 0.7 m, a flame at one end) with the load laid over it; times are from the flame.

- kindling = the starter: 6 dry sticks 2 cm x 0.7 m crossed (the scene lights its kindling the same way)
- stick = 2 cm x 0.7 m, water 0.06 (0.11 kg; ground scatter, a burnt tree's break)
- split log = a sixth of a round, 10.2 cm x 1.0 m, water 0.12 (4.1 kg)
- round = a 1.0 m cut off the big tree's stem, 25 cm, water 0.12 (25 kg)
- whole thin tree (TIER-0) = the fallen thin dead tree as the axe's fall leaves it, 15 -> 6 cm x 4.0 m: one piece 10.8 cm eq (18.4 kg), water 0.12, lying across the starter, its middle on the flame
- day (clock 780 s): wind 2.0 m/s, snowfall 0.2 cm/h, air -4.7 C
- night (clock 1770 s): wind 2.0 m/s, snowfall 0.2 cm/h, air -6.7 C

The fire model has no air temperature in it (the air works on him, not on the wood); only wind and snowfall reach the burn. The start area's mild weather has the same wind and snowfall by day and by night, so the two columns are the same run.

Revives = one dry stick (2 cm x 0.7 m) laid on top of the pile at its hottest spot catches flame within 120 s: tested halfway through the embers, and 2 min before cold ash.

| load | when | peak kW (at min) | min until only embers | min until cold ash (run over) | stick revives, mid-embers | stick revives, 2 min before ash |
|---|---|---|---|---|---|---|
| 4 sticks | day = night | 33.8 (0.2) | 1.3 | 2.3 | yes | yes |
| 8 sticks | day = night | 47.4 (0.2) | 1.3 | 2.3 | yes | yes |
| 16 sticks | day = night | 74.6 (0.2) | 1.3 | 2.3 | yes | yes |
| 4 split logs | day = night | 55.8 (0.3) | 15.3 | 29.5 | yes | yes |
| 8 split logs | day = night | 93.1 (0.3) | 15.3 | 29.5 | yes | yes |
| 1 round | day = night | 29.0 (0.6) | 2.3 | 5.2 | yes | yes |
| 2 rounds | day = night | 42.4 (0.6) | 63.7 | 123.3 | yes | yes |
| 4 rounds | day = night | 69.2 (0.6) | 63.2 | 122.8 | yes | yes |
| 1 whole thin tree (TIER-0) | day = night | 31.5 (0.6) | 2.3 | 48.1 | yes | yes |
| the kindling starter alone | day = night | 20.3 (0.2) | 1.3 | 2.3 | yes | yes |

Fed in turns (times from the first flame; the second load laid on top at the hottest spot):

| load | peak kW (at min) | min until only embers | min until cold ash | what caught |
|---|---|---|---|---|
| 8 split logs: 4, then 4 more when only embers are left (15.3 min) | 55.8 (0.3) | 30.6 | 45.0 | the second 4 caught |
| 8 sticks going; at 13.1 kW (1.3 min) 2 split logs + 1 round on top | 47.4 (0.2) | 30.1 | 34.4 | the round caught: 46% of it burnt |

(the table took 74 s of real time to run)
