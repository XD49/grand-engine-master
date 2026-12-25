# WIND-RAYS-1: the wind rays spread over the steps, side by side with the game as it is

Branch `survival/wind-rays-1`. **Compare only, not for merging.** The switch (`GridWoodSnow.SpreadRays`) is 0 = off = the game as it is.
The heat step is not touched.

## Weak points first

**The first version of this page was wrong on ordinary play (found by the Checker).** It said ordinary fires gain nothing. That was measured on
too little wood: the game asks the rays for every piece he does not hold, burning or cold, near or far (`WoodFire.cs:301`), and this test copied
only the wood round the biggest fire, 16 pieces and 3 or 4 places. SNOW-EDGE-2 (`fire.txt`) had already measured the whole world in ordinary
saves after a load: **28 to 31 places in one frame, 3.8 to 7.8 ms, again every 2 s** (96 and 67 pieces). So the steps this job was ordered for do
come in ordinary play, and wood lying about the camp is enough. What two a step gains there was not run.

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
8. **No run has both many places and a fire that burns.** The wide pile was at 0.48 kW at 180 s, before the wind turned. So it is not proved
   that two a step keeps the answer with 28 to 31 places.
9. The first 3 s of each run are not in the cost; there all places are asked at once, spread or not.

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

The 1 of 60 is the count at 200 s, the very step in which the wind turns: one special moment, not how often it would differ in play.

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

These are the rays alone. The whole step at its worst: wide pile 11.9 ms as it is, 5.3 with two a step; night_clean with 13 logs 3.9 ms as it
is, **7.9 with two a step** (one run each).

On the mean the cost is the same (0.02 to 0.03 ms a step; 0.23 on the wide pile): spreading moves the work, it does not save any.

## Ruling (Lead, 12-26): not taken now

The ruling rested on this page's line that ordinary fires gain nothing, which was wrong (see the top). The Checker has asked the Lead whether it
stands. Until then the game stays as it is. Branch and switch (off) stay, for the day wide wood burns in real play.

**For that day, a burning wall of the player's building, as the game is (worked out, not run):** the rays go by 1 m squares of ground under the
wood, not by pieces, so 40 to 80 pieces stacked in one 5 m wall ask 5 to 12 squares: about 1 to 2 ms in one step (0.17 ms a square on the
mean of the wide pile), about 3.5 ms at its worst rate (0.29 ms a square), once every 2 s. A whole 5 x 5 m building with its floor burning is
up to 36 squares: about 6 ms, 10 ms at the worst rate. This holds if all squares are first asked in the same step; a fire that creeps along the
wall splits them by itself. All other wood in the world comes on top (28 to 31 places in the
two saves), in the same step after a load. Rays only: the heat of 40 to 80 pieces comes on top and was not measured. Small fires had single steps far dearer a
square (5.7 ms for at most 3), so a lone worse step can come. 

Facts: `facts/*.txt`, one file a run.
