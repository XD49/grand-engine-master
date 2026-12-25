# WIND-RAYS-1: the wind rays spread over the steps, side by side with the game as it is

Branch `survival/wind-rays-1`. **Compare only, not for merging.** The switch (`GridWoodSnow.SpreadRays`) is 0 = off = the game as it is.
The heat step is not touched.

## The run that was missing: two ordinary saves with all their wood (Lead, 12-26)

**On the save with 30 places two a step does what it should: the worst step falls from about 9 ms to about 4. On the save with 64 places it halves
the worst step too, but it does not keep up: 24 to 26 places are asked in one step again, 149 times in the night.** The answer "does the fire last the
night" is the same at every count in both.

Weak points of this run:
1. **Two a step can serve 40 places in the 2 s an answer is good for (20 steps). Over that it gets behind**, waits until an answer is 4 s old, then asks
   all late ones at once. day_16 has 64 places.
2. The answer turned only once in each night, and asking in every step differs in 0 of 120 too. So "the same answer" is a weak test here as well.
   On day_16 the time left differed by up to 4 s with two a step (0 s when the game as it is is asked 1 s later).
3. The very first step after a load asks every place at once in each way: 30 places 3.5 to 6.3 ms, 65 places 9 to 22 ms. Two a step does not help it.
4. The mean does not fall on day_0 (0.12 ms a step), the work is only moved. On day_16 it falls by 17 to 18 %, because answers are used longer.
5. Copies of the wood in a tester build, not a play: they melt no snow and do not roll. The wood is stepped every 0.1 s.

How: all wood he does not hold (96 pieces on 30 places; 93 on 64), a log of 11 cm laid on every 45 s so that the fire burns all night (never out; lowest
3.62 and 0.46 kW), 600 s, the wind turned six times, a wall 5 m long built at 400 s, the answer asked every 5 s (120 counts). Three runs of each.
The wood and heat are the same in all three; only the times vary.

| three runs each | day_0, 30 places: as it is | two a step | day_16, 64 places: as it is | two a step |
|---|---|---|---|---|
| most places in one step | 30 | 2 | 65 | **26** |
| rays, worst step, ms | 8.8 / 9.2 / 8.7 | 3.7 / 4.4 / 3.8 | 25.9 / 23.4 / 18.9 | 9.1 / 9.8 / 10.8 |
| rays, mean of a step, ms | 0.120 / 0.118 / 0.119 | 0.122 / 0.125 / 0.119 | 0.615 / 0.611 / 0.598 | 0.507 / 0.505 / 0.492 |
| steps with rays over 4 ms, of 5999 | 38 / 32 / 33 | 0 / 1 / 0 | 299 / 299 / 299 | 100 / 92 / 104 |
| the whole step of the fire, worst, ms | 13.5 / 11.8 / 14.0 | 12.0 / 8.2 / 8.5 | 26.7 / 24.3 / 19.9 | 10.1 / 10.4 / 11.4 |
| oldest answer used, s | 1.9 | 3.3 | 2.0 | 4.0 |

| against the game as it is | day_0: two a step | day_0: as it is, 1 s later | day_16: two a step | day_16: as it is, 1 s later |
|---|---|---|---|---|
| the answer differs | 0 of 120 | 0 of 120 | 0 of 120 | 0 of 120 |
| time left, at most | 0 s | 0 s | 4 s | 0 s |
| wood, at most | 0.016 kg | 0.015 kg | 0.003 kg | 0.005 kg |
| wood at dawn | +0.007 kg | +0.009 kg | 0.000 kg | +0.003 kg |
| heat, at most for a moment | 3.5 kW | 11.3 kW | 2.1 kW | 3.6 kW |
| heat, mean | 0.043 kW | 0.093 kW | 0.027 kW | 0.015 kW |

So two a step changes the wood and the heat about as little as the same game with its clock 1 s off.

**What would mend the 64 places (not built, not run):** as many a step as the places need, places / 20 rounded up and never under 2: 2 a step for 30
places, 4 for 64. The Lead decides.

## Weak points of the older runs, on less wood

**The first version of this page was wrong on ordinary play (found by the Checker).** It said ordinary fires gain nothing. That was measured on
too little wood: the game asks the rays for every piece he does not hold, burning or cold, near or far (`WoodFire.cs:301`), and this test copied
only the wood round the biggest fire, 16 pieces and 3 or 4 places.

1. **The one case with a clear gain is a smothered pile, not a big blaze.** 74 logs up to 4 m from the middle asked for up to 41 places in
   one step, but the fire under them went out before 240 s of the 600. So the cost is that of a wide pile of wood; the "same answer" there
   says little (it said no the whole night).
2. **With 3 or 4 places there is no measured gain**; the worst step moves by a ms or more either way between runs of the same thing. One run
   of each. This is the copied wood alone, not an ordinary save.
3. The copies of the fire do not melt snow and their wood does not roll. The wind blows as a fixed gusty curve, not the game's weather.
4. The save night_16 says nothing: its fire was at 0.03 kW and out in the first minute.
5. One step a place (spread 1) gets behind on the wide pile: answers wait up to 4 s, then up to 22 are asked in one step. Two a step did not.
6. The numbers are from a tester build on this laptop, 1280x720, with the wood copies stepped by the test, not from a play.
7. **"Same answer" is a weak test.** The shelter changes at two moments only, 200 s and 400 s. Asking in every step also differs in 0 of 60, so
   there was almost nothing to get wrong. With 3 or 4 places two a step makes a place wait about one step.
8. None of these older runs has both many places and a fire that burns. The run above has.
9. The first 3 s of each run are not in the cost; there all places are asked at once, spread or not.

## How the older runs were made

One save, the same wood copied for each way, 600 s of night in 0.1 s steps, wind about 5 to 7 m/s; at 200 s the wind turns by 90 degrees,
at 400 s a wall 5 m long goes up 1.6 m upwind. Every 10 s the game's own "lasts the night" count is asked (60 counts). Fed as the table says.
"Asked 1 s later" is the game as it is with its clock 1 s off: the size of a difference nobody chose.

## Older runs, the answer: does the fire last the night?

| save, feeding | times the answer turned | spread 2 differs | spread 1 differs | as it is, asked 1 s later, differs |
|---|---|---|---|---|
| day_8, 13 logs of 11 cm | 1 | 0 of 60 | 0 of 60 | 0 of 60 |
| night_clean, 13 logs of 11 cm | 1 | 0 of 60 | 0 of 60 | 0 of 60 |
| night_clean, 4 logs of 7 cm | 1 | 0 of 60 | 0 of 60 | 0 of 60 |
| night_clean, 6 logs of 7 cm | 1 | 0 of 60 | 0 of 60 | 0 of 60 |
| night_clean, 9 logs of 5 cm (on the edge) | 3 | 0 of 60 | 0 of 60 | **1 of 60**, time left up to 116 s off |
| night_clean, 74 logs, up to 4 m wide | 0 | 0 of 60 | 0 of 60 | 0 of 60 |

The 1 of 60 is the count at 200 s, the very step in which the wind turns: one special moment, not how often it would differ in play.

## Older runs, the wood and the heat against the game as it is

- Spread 2 a step: wood 0.000 kg in every case; heat at most 0.04 kW for a moment.
- Spread 1 a step: wood 0.000 kg; heat at most 4.7 kW for a moment, 0.010 kW on the mean.
- For scale, asked 1 s later: wood up to 0.016 kg, heat up to 13.9 kW for a moment.

## Older runs, the cost of the rays

| case | as it is: most places in a step, worst ms | spread 2 | spread 1 |
|---|---|---|---|
| day_8 | 4, 3.6 ms | 2, 2.8 ms | 2, 5.5 ms |
| night_clean, 13 logs | 3, 3.4 ms | 2, 3.7 ms | 2, 3.6 ms |
| 4 logs of 7 cm | 3, 5.7 ms | 2, 3.7 ms | 2, 3.4 ms |
| 6 logs of 7 cm | 3, 2.9 ms | 2, 3.6 ms | 2, 3.7 ms |
| 9 logs of 5 cm | 3, 3.9 ms | 2, 2.5 ms | 2, 2.8 ms |
| **74 logs, wide** | **41, 11.7 ms** (11.1 ms asked 1 s later) | **3, 4.0 ms** | 22, 5.5 ms |

These are the rays alone. The whole step at its worst: wide pile 11.9 ms as it is, 5.3 with two a step; night_clean with 13 logs 3.9 ms as it
is, **7.9 with two a step** (one run each).

On the mean the cost is the same (0.02 to 0.03 ms a step; 0.23 on the wide pile): spreading moves the work, it does not save any.

## Ruling (Lead, 12-26)

"Not taken now" is withdrawn; it rested on this page's wrong line. The Lead asked for the run at the top and decides on its numbers. Until then the game
stays as it is; the switch is off and nothing is merged.

**A burning wall of the player's building, as the game is (worked out, not run):** the rays go by 1 m squares of ground under the
wood, not by pieces, so 40 to 80 pieces stacked in one 5 m wall ask 5 to 12 squares: about 1 to 2 ms in one step (0.17 ms a square on the
mean of the wide pile), about 3.5 ms at its worst rate (0.29 ms a square), once every 2 s. A whole 5 x 5 m building with its floor burning is
up to 36 squares: about 6 ms, 10 ms at the worst rate. This holds if all squares are first asked in the same step; a fire that creeps along the
wall splits them by itself. All other wood in the world comes on top (28 to 31 places in the
two saves), in the same step after a load. Rays only: the heat of 40 to 80 pieces comes on top and was not measured. Small fires had single steps far dearer a
square (5.7 ms for at most 3), so a lone worse step can come. 

Facts: `facts/*.txt`, one file a run; `r3_*` are the ordinary saves.
