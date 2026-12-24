# LD-SLEEPER-1, version 2: where the first sleeper stands

Counted from the land's numbers. Nothing is built, and nothing is played in the game.

**This replaces version 1 (`c40934ec5`).** Version 1 used the closed cliff line and moved crash places. The director rejected those. This one uses plain seeds: the land and the crash place exactly as the game makes them today.

## Faults first

1. **I cannot see a small bank.** The land points I read are 9.8 m apart. A 1 to 2 m step between two points does not show. The place must be checked again on the game's own ground.
2. **Seed 37 is a poor place.** Its crash is among lakes and hills. His way there has a stretch of 29 degrees, and the ground near the sleeper goes up to 12 degrees.
3. **The Watcher sees the place on every world.** That was my rule, taken from the older sleeper page. The nearest ground out of its sight is 71 to 466 m away.
4. **Nothing protects his back.** Machines can walk in from all 12 sides on all 40 worlds. If they should come from two sides only, the wave rule must do it. The land does not.
5. **The dead trees are an average.** The game's rule gives about 6 to 7 within 100 m. I did not place each tree, so one world can have fewer.
6. **The snow's depth is not in these numbers.** The walking times come from a formula, not from a played walk.

## The answer

**All 40 plain seeds have such a place. 39 are good and one, seed 37, is poor.** The middle world has 65 separate places. No world has to be thrown away.

On the 39 good ones, at the place I picked:

- He walks there in 3.9 to 4.4 minutes, with no climbing gear.
- His way is never steeper than 15 degrees, and never crosses lake ice.
- Nothing within 25 m is steeper than 4 degrees. The Lead asked for no steep bank within about 20 m.
- On his first 150 m towards home nothing is steeper than 13 degrees.
- No lake lies where the machines start.

![Three worlds](sleeper_1.png)

## For the coder

[sleepers.json](sleepers.json) has all 40 worlds: the place in the world, the place from the crash, the way, and the slope along 36 rays round the place.

Check on the game's ground: walk every ray out to 25 m, and refuse the place if a step is steeper than 20 degrees. If it fails, move the sleeper up to 20 m and try again.

## The rule

| Rule | My number | Where it comes from | What it costs |
|---|---|---|---|
| About 400 m from the crash | 340 to 460 m | The Lead; the width is my guess | The most: five times as many places without it |
| On foot by day, no gear | At most 7 minutes, never over 42° | The slope he can walk today; 7 minutes is my guess | Nothing |
| Flat for walls and a fire | At most 6°, bumps under 0.6 m | My guess | About a quarter |
| No steep bank near | Nothing over 20° within 25 m | The Lead said about 20 m; 20° is my guess | Almost nothing |
| No lake where machines start | 60 m to water | They start 40 to 55 m out | About a sixth |
| Raid from two sides or more | 2 of 12 sides open, never over 35° | The Lead | Nothing: all 12 are open |
| Wood near | 4 dead trees expected within 100 m | My guess; two big trees give the 90 sticks of a three-sided wall | Nothing |
| In the Watcher's sight | Yes | The older sleeper page | Nothing |

**For the generator the first three lines and the lake are enough.** The other rules come true by themselves. That is a simple rule: flat, dry ground about 400 m from the crash.

## The gaze

The place is seen by the Watcher. On 38 of the 40 worlds his whole walk there is seen too. So by day the sleeper adds no new danger from the gaze.

## The poor world

![Seed 37](sleeper_2.png)

## All 40 worlds

| Seed | Walk | Steepest within 25 m | Steepest on the way | Nearest ground out of the Watcher's sight | Other such places |
|---|---|---|---|---|---|
| 1 | 406 m, 3.9 min | 1° | 9° | 153 m | 36 |
| 2 | 430 m, 4.2 min | 4° | 10° | 147 m | 65 |
| 3 | 428 m, 4.2 min | 1° | 5° | 278 m | 52 |
| 4 | 402 m, 4.1 min | 1° | 11° | 263 m | 74 |
| 5 | 433 m, 4.3 min | 1° | 6° | 206 m | 49 |
| 6 | 428 m, 4.3 min | 1° | 11° | 84 m | 42 |
| 7 | 431 m, 4.4 min | 1° | 15° | 110 m | 70 |
| 8 | 425 m, 4.2 min | 2° | 4° | 260 m | 79 |
| 9 | 428 m, 4.1 min | 1° | 1° | 314 m | 57 |
| 10 | 421 m, 4.1 min | 2° | 2° | 400 m | 53 |
| 11 | 421 m, 4.1 min | 0° | 1° | 292 m | 69 |
| 12 | 425 m, 4.3 min | 1° | 13° | 226 m | 77 |
| 13 | 431 m, 4.2 min | 1° | 4° | 307 m | 81 |
| 14 | 421 m, 4.2 min | 1° | 6° | 267 m | 76 |
| 15 | 421 m, 4.1 min | 1° | 3° | 441 m | 73 |
| 16 | 421 m, 4.1 min | 1° | 5° | 382 m | 65 |
| 17 | 431 m, 4.3 min | 1° | 6° | 215 m | 97 |
| 18 | 428 m, 4.3 min | 1° | 5° | 333 m | 74 |
| 19 | 428 m, 4.3 min | 1° | 14° | 114 m | 50 |
| 20 | 431 m, 4.2 min | 1° | 3° | 452 m | 51 |
| 21 | 408 m, 4.0 min | 2° | 5° | 255 m | 52 |
| 22 | 425 m, 4.1 min | 1° | 1° | 412 m | 63 |
| 23 | 432 m, 4.2 min | 1° | 5° | 217 m | 48 |
| 24 | 421 m, 4.2 min | 2° | 3° | 169 m | 22 |
| 25 | 430 m, 4.3 min | 1° | 14° | 77 m | 108 |
| 26 | 431 m, 4.2 min | 1° | 1° | 303 m | 71 |
| 27 | 435 m, 4.2 min | 1° | 6° | 390 m | 77 |
| 28 | 425 m, 4.3 min | 1° | 10° | 77 m | 69 |
| 29 | 421 m, 4.2 min | 1° | 10° | 259 m | 14 |
| 30 | 421 m, 4.2 min | 1° | 8° | 102 m | 81 |
| 31 | 428 m, 4.2 min | 1° | 2° | 447 m | 57 |
| 32 | 430 m, 4.4 min | 1° | 10° | 167 m | 45 |
| 33 | 431 m, 4.2 min | 1° | 5° | 118 m | 112 |
| 34 | 431 m, 4.2 min | 1° | 1° | 294 m | 66 |
| 35 | 421 m, 4.1 min | 1° | 2° | 466 m | 51 |
| 36 | 428 m, 4.3 min | 1° | 8° | 145 m | 41 |
| 37 | 422 m, 5.0 min | 12° | 29° | 395 m | 6 |
| 38 | 425 m, 4.1 min | 1° | 1° | 71 m | 76 |
| 39 | 421 m, 4.1 min | 2° | 5° | 147 m | 60 |
| 40 | 425 m, 4.2 min | 1° | 2° | 150 m | 35 |

## Questions for the director

1. **May the first sleeper stand in the open, with machines from every side?** My pick: yes. It is what the land gives, and it is the simplest test of the fight.
2. **May the Watcher see him during the first raid?** My pick: yes. If it makes the first fight too hard, there is ground out of its sight, but on most worlds it is more than 100 m away.

## To repeat

`tools/level/ld_gen8/sleeper1.py` finds the places, about 20 seconds a world. `sleeper1_draw.py` draws the maps.
