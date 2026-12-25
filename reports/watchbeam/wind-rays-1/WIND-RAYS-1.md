# WIND-RAYS-1: the wind rays spread over the steps, side by side with the game as it is

Branch `survival/wind-rays-1`. **Compare only, not for merging.** The switch (`GridWoodSnow.SpreadRays`) is 0 = off = the game as it is.
The heat step is not touched.

## Weak points first

1. **The one case with a clear gain is a smothered pile, not a big blaze.** 74 logs up to 4 m from the middle asked for up to 41 places in
   one step, but the fire under them went out before 240 s of the 600. So the cost is that of a wide pile of wood; the "same answer" there
   says little (it said no the whole night).
2. **In ordinary fires there is no measured gain.** 3 or 4 places in one step at most; the worst step moves by a ms or more either way
   between runs of the same thing. One run of each.
3. The copies of the fire do not melt snow and their wood does not roll. The wind blows as a fixed gusty curve, not the game's weather.
4. The save night_16 says nothing: its fire was at 0.03 kW and out in the first minute.
5. One step a place (spread 1) gets behind on the wide pile: answers wait up to 4 s, then up to 22 are asked in one step. Two a step did not.
6. The numbers are from a tester build on this laptop, 1280x720, with the wood copies stepped by the test, not from a play.

## How it was run

One save, the same wood copied for each way, 600 s of night in 0.1 s steps, wind about 5 to 7 m/s; at 200 s the wind turns by 90 degrees,
at 400 s a wall 5 m long goes up 1.6 m upwind. Every 10 s the game's own "lasts the night" count is asked (60 counts). Fed as the table says.
"Asked 1 s later" is the game as it is with its clock 1 s off: the size of a difference nobody chose.

## The answer: does the fire last the night?

| save, feeding | times the answer turned | spread 2 differs | spread 1 differs | as it is, asked 1 s later, differs |
|---|---|---|---|---|
| day_8, 13 logs of 11 cm | 1 | 0 of 60 | 0 of 60 | 0 of 60 |
| night_clean, 13 logs of 11 cm | 1 | 0 of 60 | 0 of 60 | 0 of 60 |
| night_clean, 4 logs of 7 cm | 1 | 0 of 60 | 0 of 60 | 0 of 60 |
| night_clean, 6 logs of 7 cm | 1 | 0 of 60 | 0 of 60 | 0 of 60 |
| night_clean, 9 logs of 5 cm (on the edge) | 3 | 0 of 60 | 0 of 60 | **1 of 60**, time left up to 116 s off |
| night_clean, 74 logs, up to 4 m wide | 0 | 0 of 60 | 0 of 60 | 0 of 60 |

Where the answer is on the edge, spreading changed nothing, while asking the same rays 1 s later did change one count.

## The wood and the heat against the game as it is

- Spread 2 a step: wood 0.000 kg in every case; heat at most 0.04 kW for a moment.
- Spread 1 a step: wood 0.000 kg; heat at most 4.7 kW for a moment, 0.010 kW on the mean.
- For scale, asked 1 s later: wood up to 0.016 kg, heat up to 13.9 kW for a moment.

## The cost of the rays

| case | as it is: most places in a step, worst ms | spread 2 | spread 1 |
|---|---|---|---|
| day_8 | 4, 3.6 ms | 2, 2.8 ms | 2, 5.5 ms |
| night_clean, 13 logs | 3, 3.4 ms | 2, 3.7 ms | 2, 3.6 ms |
| 4 logs of 7 cm | 3, 5.7 ms | 2, 3.7 ms | 2, 3.4 ms |
| 6 logs of 7 cm | 3, 2.9 ms | 2, 3.6 ms | 2, 3.7 ms |
| 9 logs of 5 cm | 3, 3.9 ms | 2, 2.5 ms | 2, 2.8 ms |
| **74 logs, wide** | **41, 11.7 ms** (11.1 ms asked 1 s later) | **3, 4.0 ms** | 22, 5.5 ms |

On the mean the cost is the same (0.02 to 0.03 ms a step; 0.23 on the wide pile): spreading moves the work, it does not save any.

## What I would do

Two a step is safe for the answer in all I tried, and it cuts the one bad step, that of wood lying wide (11.7 to 4.0 ms). If piles that wide are
common in play it is worth taking; for a normal camp fire it is not needed. The Lead decides.

Facts: `facts/*.txt`, one file a run.
