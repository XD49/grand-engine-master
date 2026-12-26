# WIND-RAYS-1: the wind rays spread over the steps, side by side with the game as it is

Branch `survival/wind-rays-1`. **Not merged.** The switch (`GridWoodSnow.SpreadRays`) is 0 = off = the game as it is. The heat step is not touched.

## The version to judge: places / 18 a step, oldest first (Lead, 12-26)

**No answer was older than 1.9 s in any of 13 runs of six different nights (day_0, day_16, the made-up 120 places, three edge nights; the limit is 2 s), and the worst step of the rays falls to a fifth to a half of what it was. But one
condition of the first wording is NOT met: on one night made to be on the edge, "does the fire last the night" came out different at 1 of 120 counts.**

Weak points first:
1. **The answer differed once: edge night 4, at 125 s, and the time left with it by 484 s.** Asking in every step gives the same answer as the spread rays
   there (0 of 120 differ), so it is the game as it is that stands alone, not the spread rays. But that is one count on one night. On edge nights 1
   to 3 it is the other way round: spread and game agree, and asking in every step differs from both at 145 s. On all four the game asked 1 s later
   differs from itself at 1 of 120. So near the edge the answer hangs on which second is asked; neither way is more right.
2. **The time left was up to 360 s off on edge nights 1 and 2, with the same answer.** The limit was one step of the count, 4 s. The game asked 1 s later is
   off by the same 360 s. On edge night 3 and the nine ordinary runs it was 0 s.
3. Edge nights 1 and 2 are the same night: the tenth log was never laid on (`r5_edge2.txt`: 9 logs), every reading is equal. So there are three edge nights.
4. In the nine ordinary runs (three nights, three times each) the answer turned once in each, though the wind turned six times. "The same at every count" is a weak test there.
5. The first step after a load still asks all places at once: 30 places 3.9 to 6.8 ms, 65 places 9 to 12, 102 places 16 to 20. Chosen so: a fire that does
   not know its wind for a second would burn wrong behind a wall.
6. The mean does not fall (day_16: 0.60 as it is, 0.61 spread). The work is moved, not saved.
7. The whole step of the fire has other work in it. On edge night 3 one whole step took 20.8 ms with the spread rays (12.7 as it is); the rays were at most 3.5
   of it. **Not seen only once (Checker):** 20.6 and 20.2 ms with the spread rays in `r4_turn6` and `7`, and 20.9, 21.3 and 26.5 ms in the game as it is in
   `r4_turn1`, `3` and `7`. So it comes both ways and is not made by the spreading. The cause is not known.
8. The 120 places are made up: 72 cold branches laid round the fire of day_0. No save has that many.

Three runs of each; 600 s; a log of 11 cm every 45 s; six wind turns; a wall at 400 s; 120 counts.

| rays, worst step after the first, ms | as it is | spread | most places in one step | steps over 4 ms, of 5999 |
|---|---|---|---|---|
| day_0, 30 places | 8.1 / 8.7 / 11.0 | 3.7 / 3.6 / 3.7 | 30 -> 3 | 25 to 34 -> 0 |
| day_16, 64 places | 17.8 / 19.5 / 18.0 | 4.3 / 4.6 / 4.8 | 65 -> 5 | 299 -> 9 to 14 |
| made up, 120 places | 20.7 / 21.8 / 24.9 | 5.3 / 4.5 / 6.7 | 102 -> 6 | 299 -> 9 to 13 |

| the whole step of the fire, worst, ms | as it is | spread |
|---|---|---|
| day_0 | 12.0 / 13.2 / 16.1 | 9.5 / 6.9 / 8.4 |
| day_16 | 18.6 / 19.9 / 18.4 | 6.6 / 7.0 / 5.3 |
| 120 places | 25.4 / 24.8 / 27.6 | 10.6 / 10.4 / 12.6 |

The edge nights are the save night_clean (30 places at the start), one run each.

| night | the answer differs, spread, of 120 | the same game asked 1 s later | time left, spread | 1 s later |
|---|---|---|---|---|
| nine ordinary runs | 0 | 0 | 0 s | 0 s |
| edge 1: 9 logs of 5 cm, one a minute | 0 | 1 (at 145 s) | 360 s | 360 s |
| edge 2: the same night again (9 logs) | 0 | 1 (at 145 s) | 360 s | 360 s |
| edge 3: 8 logs of 5 cm, one in 45 s | 0 | 1 (at 145 s) | 0 s | 148 s |
| edge 4: 8 logs of 6 cm, one a minute | **1 (at 125 s)** | 1 (at 125 s) | 484 s | 484 s |

**Why / 18 and not / 20.** An earlier version of this page said that with / 20 four tests went over 2 s. **That was wrong.** The oldest answer was 1.90 s with both. The four
(40, 41, 120 and 300 places, uneven frames; `facts/rayplan_tests.txt`) failed on the other limit, too many places in one step: the plan got behind and had to
catch up. Uneven frames, most places in one step, / 20 -> / 18: 40 places 10 -> 6; 41 places 9 -> 6; 120 places 19 -> 14; **300 places 33 -> 34, no better.** The
limit in the test is twice the share and 2 more, so it grew with the share: at 300 places the test is green because its limit went from 32 to 36.
The nights in the tables have even steps of 0.1 s. In a play with uneven frames the most in one step can be about twice what they show.
The seven nights `r4_turn*` (day_0,
other feedings) were still run with / 20: the answer never differed there, the time left by one step of the count (4 s)
in turn 2, 3, 4 and 6. The game asked 1 s later was up to 36 s off in turn 1, 2, 5 and 7, but 0 s in 3, 4 and 6: there the spread rays were 4 s worse than the
1 s shift. That is with / 20; with / 18 it was not worse on any night.

**"30 places" is only the start (Checker).** On day_0 the wood burns down to 13 to 15 places for most of the night: the game as it is asks 30 at once 19 times
and 13 to 15 in 235 of its 299 rounds.

## Older: two a step, on the same two saves (why it was not enough)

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
The wood and heat are the same in all three, but for a hair in run 3 of day_0 (4830 places asked against 4829, heat 0.137 against 0.138 kW, in the copy asked 1 s later); only the times vary.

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

Why 3.3 s old on day_0 with only 30 places: that version asked a place again only when its answer was already 2 s old, and then it had to queue. The version at the
top asks before that.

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

First wording: no answer older than 2 s; never a different "lasts the night"; the time left within one step of the count (4 s). The last two were not met on
the edge nights. **Read again by the Lead: no more different than the game itself asked 1 s later. By that it is met, if the Checker agrees with the counts.**
The switch stays OFF until the Checker's pass and until after the director's first play; then `survival/build-1` only.

**Still RED, both open:** the first step after a load asks all places at once (up to 20 ms at 102 places); whole fire steps of 20 to 26 ms, spread or not, that nobody has
explained.

**Asked, not measured yet:** on an edge night, how often do the words he SEES turn back and forth while he looks at the fire for five minutes?

**A burning wall of the player's building, as the game is (worked out, not run):** the rays go by 1 m squares of ground under the
wood, not by pieces, so 40 to 80 pieces stacked in one 5 m wall ask 5 to 12 squares: about 1 to 2 ms in one step (0.17 ms a square on the
mean of the wide pile), about 3.5 ms at its worst rate (0.29 ms a square), once every 2 s. A whole 5 x 5 m building with its floor burning is
up to 36 squares: about 6 ms, 10 ms at the worst rate. This holds if all squares are first asked in the same step; a fire that creeps along the
wall splits them by itself. All other wood in the world comes on top (28 to 31 places in the
two saves), in the same step after a load. Rays only: the heat of 40 to 80 pieces comes on top and was not measured. Small fires had single steps far dearer a
square (5.7 ms for at most 3), so a lone worse step can come. 

Facts: `facts/*.txt`, one file a run; `r5_*` is the version to judge, `r4_turn*` the same with places / 20, `r3_*` two a step.
