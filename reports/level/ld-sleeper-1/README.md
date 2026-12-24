# LD-SLEEPER-1, version 3: where sleepers stand

Counted from the land's numbers. Nothing is built, and nothing is played in the game.

**The director's answers, 24 December:** the sleeper may stand in the open with machines from every side. The Watcher may see him in the first raid. The sleeper needs no marker. There must be many, and they come back, but not at the same place. So version 3 is one rule that gives **all** good places, and not a list.

## Version 3: faults first

1. **Small banks do not show.** My land points are 9.8 m apart. The game must check each place on its own ground when it uses it: 36 rays out to 25 m, nothing steeper than 20 degrees.
2. **Three directions cost quality.** On 19 of the 120 proof places his way has a stretch over 25 degrees. On 10 of them it crosses lake ice. On 18 the ground near the sleeper goes over 10 degrees.
3. **Seeds 24 and 37 have their three directions 75 degrees apart, not 90.** On seed 24 one way has a stretch of 41 degrees, just under what he can walk.
4. **Many places lie high and cold.** Of about 250 on a map, about 90 lie at most 20 m above the crash.
5. **A place without a marker can be missed.** Nobody has tested from how far he sees a sleeper in the snow.

## The rule

**A sleeper may stand on any flat, dry ground that he can walk to, at least 150 m from the next one.**

In numbers: at most 6 degrees; nothing over 20 degrees within 25 m; no lake within 60 m; 4 dead trees expected within 100 m; two open sides or more for the machines; at least 100 m from the crash and 400 m from the storm at the map's edge. The seed gives a random order. The rule takes each place in turn if it is far enough from the ones it has.

The 150 m is my pick. He has escaped at 150 m, so two sleepers never share one fight.

## How many

| | Fewest | Middle seed | Most |
|---|---|---|---|
| **Within 1 km of the crash** | 22 | 36 | 47 |
| Of these, 10 minutes' walk or less | 16 | 31 | 40 |
| **On the whole 8 km map** | 221 | 252 | 289 |

This is room, not a plan. How many stand at one time is not decided here.

![All places on three seeds](sleeper_3.png)

## A returned sleeper

**The rule needs one saved list: every place a sleeper has stood, and everything he has built. A new place must be 150 m from all of it.**

I ran it a second time with 20 used places on that list. The middle seed still gave 231 places. The game should also not set one down where he can see it happen.

## For the coder

[sleepers.json](sleepers.json), `proof_places`: three places for each seed, 300 to 600 m from the crash, with the way and the 36 rays. No marker. The older fields, with one place a seed, are still there and unchanged.

| Seed | Places within 1 km | On the whole map | Three for the proof: metres from the crash, minutes, steepest on the way |
|---|---|---|---|
| 1 | 34 | 277 | 387 m, 4.1 min, 5°; 316 m, 3.4 min, 10°; 422 m, 4.2 min, 9° |
| 2 | 38 | 248 | 412 m, 5.4 min, 30°; 312 m, 3.1 min, 4°; 421 m, 4.5 min, 10° |
| 3 | 38 | 289 | 324 m, 3.5 min, 17°; 419 m, 4.4 min, 5°; 444 m, 5.0 min, 25°, 49 m of ice |
| 4 | 38 | 243 | 427 m, 4.9 min, 24°; 414 m, 4.5 min, 14°; 423 m, 4.4 min, 11° |
| 5 | 28 | 252 | 510 m, 6.1 min, 24°; 529 m, 5.5 min, 15°; 403 m, 4.0 min, 4° |
| 6 | 39 | 249 | 430 m, 4.5 min, 26°; 416 m, 4.4 min, 10°; 422 m, 4.5 min, 11° |
| 7 | 37 | 272 | 421 m, 4.4 min, 2°; 419 m, 4.6 min, 14°; 425 m, 4.5 min, 11° |
| 8 | 39 | 264 | 412 m, 4.5 min, 14°; 426 m, 4.4 min, 4°; 426 m, 4.3 min, 2° |
| 9 | 38 | 264 | 445 m, 4.8 min, 27°; 487 m, 5.7 min, 27°; 359 m, 4.1 min, 27° |
| 10 | 33 | 237 | 426 m, 4.8 min, 20°; 322 m, 3.4 min, 5°; 424 m, 4.3 min, 2° |
| 11 | 31 | 249 | 417 m, 4.3 min, 1°; 419 m, 4.6 min, 19°; 483 m, 6.1 min, 32° |
| 12 | 39 | 256 | 367 m, 4.0 min, 16°; 423 m, 4.6 min, 13°; 403 m, 4.2 min, 8° |
| 13 | 34 | 252 | 427 m, 4.3 min, 4°; 423 m, 4.5 min, 8°; 422 m, 4.2 min, 12° |
| 14 | 34 | 233 | 409 m, 5.0 min, 23°; 423 m, 4.3 min, 4°; 423 m, 4.5 min, 23° |
| 15 | 32 | 221 | 412 m, 4.2 min, 8°; 479 m, 5.2 min, 13°; 316 m, 3.3 min, 6° |
| 16 | 36 | 248 | 419 m, 4.4 min, 5°; 564 m, 5.9 min, 17°; 414 m, 4.4 min, 13° |
| 17 | 38 | 254 | 412 m, 4.6 min, 18°; 412 m, 4.4 min, 6°; 417 m, 4.5 min, 12° |
| 18 | 36 | 239 | 487 m, 5.2 min, 15°; 303 m, 3.4 min, 18°; 416 m, 4.4 min, 5° |
| 19 | 30 | 251 | 314 m, 3.5 min, 16°; 520 m, 5.5 min, 20°, 167 m of ice; 304 m, 3.1 min, 16° |
| 20 | 41 | 258 | 469 m, 4.8 min, 2°; 423 m, 4.6 min, 16°; 423 m, 4.4 min, 2° |
| 21 | 31 | 231 | 381 m, 3.9 min, 3°; 424 m, 4.5 min, 19°, 88 m of ice; 402 m, 5.1 min, 31° |
| 22 | 38 | 252 | 378 m, 4.1 min, 14°; 528 m, 7.0 min, 26°; 423 m, 4.3 min, 9° |
| 23 | 35 | 259 | 412 m, 4.4 min, 5°; 410 m, 4.2 min, 11°; 488 m, 5.2 min, 11° |
| 24 | 31 | 245 | 302 m, 3.2 min, 4°; 424 m, 4.4 min, 3°; 478 m, 8.3 min, 41° |
| 25 | 47 | 246 | 426 m, 4.5 min, 14°; 419 m, 4.5 min, 3°; 409 m, 4.4 min, 11° |
| 26 | 37 | 255 | 414 m, 4.8 min, 24°; 422 m, 4.5 min, 1°; 404 m, 4.3 min, 5° |
| 27 | 38 | 254 | 410 m, 4.3 min, 3°; 419 m, 4.4 min, 7°; 506 m, 6.4 min, 26°, 98 m of ice |
| 28 | 41 | 260 | 412 m, 4.2 min, 10°; 421 m, 4.6 min, 8°; 417 m, 4.4 min, 10° |
| 29 | 33 | 256 | 463 m, 5.0 min, 24°, 265 m of ice; 590 m, 7.3 min, 35°; 398 m, 4.1 min, 10° |
| 30 | 35 | 262 | 437 m, 4.7 min, 13°; 422 m, 4.6 min, 20°; 406 m, 4.7 min, 26°, 108 m of ice |
| 31 | 32 | 246 | 366 m, 4.4 min, 27°; 543 m, 6.7 min, 34°; 397 m, 4.6 min, 25° |
| 32 | 35 | 263 | 510 m, 5.8 min, 24°; 305 m, 3.0 min, 2°; 426 m, 4.4 min, 7° |
| 33 | 45 | 242 | 419 m, 4.5 min, 7°; 426 m, 4.4 min, 6°; 422 m, 4.5 min, 5° |
| 34 | 35 | 235 | 422 m, 4.4 min, 1°; 421 m, 4.4 min, 1°; 422 m, 4.6 min, 14° |
| 35 | 38 | 235 | 417 m, 4.4 min, 5°; 435 m, 4.8 min, 26°; 417 m, 4.2 min, 2° |
| 36 | 39 | 261 | 365 m, 3.8 min, 2°; 388 m, 4.1 min, 5°; 422 m, 4.5 min, 8° |
| 37 | 22 | 222 | 399 m, 4.4 min, 24°, 137 m of ice; 540 m, 6.1 min, 18°; 316 m, 3.9 min, 30°, 157 m of ice |
| 38 | 43 | 254 | 417 m, 4.4 min, 9°; 424 m, 5.8 min, 28°; 429 m, 4.4 min, 1° |
| 39 | 36 | 253 | 301 m, 3.1 min, 5°; 416 m, 4.3 min, 5°; 304 m, 3.2 min, 6°, 157 m of ice |
| 40 | 28 | 270 | 465 m, 4.9 min, 16°, 98 m of ice; 304 m, 3.2 min, 2°; 530 m, 6.9 min, 34° |

`tools/level/ld_gen8/sleeper2.py` is the rule, `sleeper2_draw.py` the maps.

---

# Older: version 2, the single best place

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

## The two questions

The director said yes to both on 24 December.

## To repeat

`tools/level/ld_gen8/sleeper1.py` finds the places, about 20 seconds a world. `sleeper1_draw.py` draws the maps.
