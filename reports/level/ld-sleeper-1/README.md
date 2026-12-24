# LD-SLEEPER-1: where the first sleeper stands

All of this is counted from the land's numbers. Nothing is built and nothing is played in the game.

## Faults first

1. **I cannot see a small bank.** The land points I read are 9.8 m apart. A 1 to 2 m step between two points does not show. The place must be checked again on the game's own ground before the sleeper is set down.
2. **Today's game uses other crash places on seeds 2 and 3.** They are 62 m and 153 m from the ones in LD-ABOVE-2. So those two seeds have two answers. Seed 1 is the same in both.
3. **Two worlds are tight.** Seed 24 has one place only, 457 m out. Seed 32 has none at 340 to 460 m; I took 310 m there, and it is only 108 m from the mast's way up.
4. **The Watcher sees him all through the raid, on every world.** Its gaze falls on the place itself. The nearest ground out of its sight is 28 to 206 m away.
5. **No hill or rock protects his back.** Machines can walk in from all 12 sides on all 32 worlds. If the raid should come from two sides only, the land here does not do it; the wave rule must.
6. **The dead trees are an average, not counted trees.** The game's rule gives about 6 to 7 within 100 m. I did not place each tree, so one world can have fewer.
7. **The snow's depth is not in these numbers.** His walking times are for firm snow and a formula, not a played walk.

## The answer

**31 of the 32 good worlds have such a place at 340 to 460 m. Seed 32 has one at 310 m.** Most worlds have many: the middle world has 51 separate ones.

On the place I picked, on every world:

- He walks there in 3.2 to 4.8 minutes by day, with no climbing gear.
- His way is never steeper than 15 degrees, and never crosses lake ice.
- Nothing within 25 m is steeper than 4 degrees. The rule was 20 m and no steep bank.
- On his first 150 m towards home nothing is steeper than 11 degrees.
- Water and the closed cliff are at least 60 m away, so neither lies where the machines start.

![Three worlds](sleeper_1.png)

## For the coder

Use [sleepers.json](sleepers.json). It has the place in the world, the place from the crash, the way, and the slope along 36 rays round the place.

- `crash_places_in_todays_game`: seeds 1, 2 and 3 as the game makes them now. **Use this one today.**
- `crash_places_of_ld_above_2`: all 32 worlds, for the day the new crash places go in.

Check on the game's ground: walk every ray out to 25 m and refuse the place if a step is steeper than 20 degrees. If it fails, move the sleeper up to 20 m and try again.

![Seeds 2 and 3 today](sleeper_2.png)

## The rules, and what each one costs

| Rule | My number | Where it comes from | What it costs |
|---|---|---|---|
| About 400 m from the crash | 340 to 460 m | The Lead; the width is my guess | The most: five times as many places without it |
| On foot by day, no gear | At most 7 minutes, never over 42° | The slope he can walk today; 7 minutes is my guess | Nothing |
| Flat for walls and a fire | At most 6°, bumps under 0.6 m | My guess | About a tenth |
| No steep bank near | Nothing over 20° within 25 m | The Lead said about 20 m; 20° is my guess | Nothing more: flat ground is already far from banks |
| No water where machines start | 60 m to water | They start 40 to 55 m out | About a sixth |
| No closed cliff where machines start | 60 m to the cliff | The same | About a tenth |
| Raid from two sides or more | 2 of 12 sides open, never over 35° | The Lead | Nothing: all 12 are open |
| Wood near | 4 dead trees expected within 100 m | My guess; two big trees give the 90 sticks of a three-sided wall | Nothing |
| In the Watcher's sight | Yes | The older sleeper rule | Almost nothing |

The bank rule costs no world. The steep ground that killed the test player is easy to avoid, if the place is chosen for it.

**The gaze.** By day on low ground the gaze is a danger, not a wall. The place is seen, but on 28 of the 32 worlds his whole walk there is seen too, so the sleeper adds nothing new. On seeds 3, 7, 13 and 24 part of the walk is hidden.

## The two tight worlds

![Seeds 24 and 32](sleeper_3.png)

## All 32 worlds

| Seed | Walk | Steepest within 25 m | Steepest on the way | Dead trees within 100 m, expected | Nearest ground out of the Watcher's sight | Way up with the mast | Other such places |
|---|---|---|---|---|---|---|---|
| 1 | 406 m, 3.9 min | 1° | 9° | 6 | 77 m | 691 m | 27 |
| 2 | 418 m, 4.2 min | 4° | 15° | 6 | 195 m | 442 m | 38 |
| 3 | 421 m, 4.2 min | 1° | 4° | 7 | 49 m | 397 m | 45 |
| 4 | 402 m, 4.1 min | 1° | 11° | 7 | 75 m | 167 m | 60 |
| 5 | 428 m, 4.2 min | 1° | 7° | 7 | 79 m | 479 m | 51 |
| 6 | 428 m, 4.3 min | 1° | 11° | 6 | 55 m | 240 m | 22 |
| 7 | 432 m, 4.2 min | 1° | 11° | 7 | 79 m | 263 m | 66 |
| 9 | 414 m, 4.0 min | 2° | 2° | 7 | 120 m | 444 m | 70 |
| 10 | 433 m, 4.2 min | 1° | 1° | 7 | 106 m | 741 m | 48 |
| 11 | 441 m, 4.3 min | 1° | 13° | 7 | 55 m | 663 m | 77 |
| 12 | 431 m, 4.3 min | 1° | 8° | 7 | 132 m | 342 m | 65 |
| 13 | 406 m, 4.0 min | 2° | 10° | 7 | 57 m | 484 m | 45 |
| 17 | 431 m, 4.3 min | 1° | 12° | 7 | 206 m | 317 m | 57 |
| 18 | 425 m, 4.1 min | 2° | 3° | 7 | 162 m | 452 m | 48 |
| 19 | 421 m, 4.2 min | 1° | 15° | 7 | 69 m | 613 m | 50 |
| 20 | 421 m, 4.1 min | 1° | 3° | 7 | 98 m | 318 m | 70 |
| 21 | 421 m, 4.1 min | 1° | 4° | 7 | 137 m | 271 m | 48 |
| 22 | 421 m, 4.1 min | 1° | 3° | 7 | 98 m | 677 m | 51 |
| 24 | 490 m, 4.8 min | 1° | 13° | 6 | 28 m | 672 m | 0 |
| 25 | 431 m, 4.3 min | 1° | 6° | 7 | 71 m | 386 m | 91 |
| 26 | 425 m, 4.1 min | 1° | 1° | 7 | 163 m | 435 m | 54 |
| 28 | 465 m, 4.6 min | 1° | 12° | 7 | 55 m | 273 m | 5 |
| 29 | 421 m, 4.2 min | 1° | 10° | 7 | 88 m | 371 m | 8 |
| 30 | 421 m, 4.2 min | 1° | 9° | 7 | 60 m | 616 m | 67 |
| 31 | 428 m, 4.2 min | 1° | 2° | 7 | 133 m | 383 m | 46 |
| 32 | 328 m, 3.2 min | 2° | 3° | 7 | 35 m | 108 m | 3 |
| 33 | 431 m, 4.2 min | 1° | 5° | 7 | 53 m | 214 m | 97 |
| 34 | 433 m, 4.4 min | 1° | 15° | 6 | 79 m | 660 m | 67 |
| 36 | 428 m, 4.3 min | 1° | 8° | 7 | 49 m | 263 m | 32 |
| 37 | 406 m, 4.0 min | 2° | 3° | 7 | 102 m | 683 m | 35 |
| 38 | 433 m, 4.3 min | 2° | 5° | 7 | 42 m | 235 m | 75 |
| 40 | 406 m, 4.0 min | 1° | 3° | 7 | 44 m | 653 m | 24 |

## Questions for the director

1. **May the first sleeper stand in the open, with machines from every side?** My pick: yes. It is the simplest test of the fight, and it is what the land gives.
2. **May the Watcher see him during the first raid?** My pick: yes, but only by day. If it makes the first fight too hard, I can search for places out of its sight.

## To repeat

`tools/level/ld_gen8/sleeper1.py` finds the places, about half a minute a world. `sleeper1_draw.py` draws the maps. Seed 32 ran with `RULE={"near":300,"far":500}`, seeds 2 and 3 of today with `TODAY=1`.
