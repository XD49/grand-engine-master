**Counted on the round 8 km land (not in the game yet), seeds 1 to 5. The last part is the land the game runs today, seed 1.**

# LD-TIERS-1: the land cut into 8 tiers

Level Designer, 25 Dec 2026. Numbers and maps from my tools. Nothing was run in Unity.

**Answer: cut into 8 equal heights, the first three tiers hold 81 % of the land and the last four hold 4 %.** The other 15 % is tier 4 (3 %) and the land below the start (12 %).

## Weak points first

1. **A guardian "at the way up" cannot work for tiers 2 and 3 on this land.** They are open from all sides. No place 60 m across shuts off even 1 % of them. That holds on all five seeds.
2. **Tier 4 is nearly as open.** The best place on seed 1 shuts off 11 % of it on foot. On seeds 2 to 5 the best shuts off 2 % or less.
3. **Tiers 5 to 8 are one single mountain,** 1.9 square km in all on seed 1.
4. **Nobody walks into tier 5.** On foot he stops at 368 m on seed 1, and at 379 to 390 m on seeds 2 to 5.
5. **Bare hands do not reach the top on any of the five seeds.** They stop at 647 m on seed 1 and at 458 to 538 m on the others. LD-MAP8-1 said they reach the top on seeds 2 to 4. That was counted on coarse ground and is wrong.
6. **The hands number is kind.** I used 60°, as asked. Walking uphill the game refuses over 50° today. With 50° he stops at 383 to 429 m, so tiers 6 to 8 are shut on every seed. Climbing gear is not counted.
7. **The game does not cool 0.25° per metre today. It cools 0.06°.** The 0.25 stands only in the old snow test scene. The game's scenes were changed to 0.06 on 16 Dec. I read this in Coder 3's branch.
8. **The land is counted every 4 m.** Smaller steps, rocks and snow are not in it. Rivers and lakes count as ground he can cross.
9. **The guardian's size is my guess:** he holds a round place 60 m across.

## 1. How high the land is, seed 1

Lowest -22 m, start 0 m, top 763 m. Half of the land lies under 88 m. The land is 50.0 square km, out to the storm.

![Land at each height](heights_seed1.png)

## 2. Split A: 8 tiers of equal height, seed 1

Each tier is 95 m high.

![Split A](split_a_seed1.png)

| Tier | Height | Land | km2 | Slope he can walk (42°) | Slope for hands (60°) | Reached on foot | Reached with hands | Pieces | Way up from the tier below |
|---|---|---|---|---|---|---|---|---|---|
| 1 | 0 to 95 m | 41.0 % | 20.47 | 96 % | 100 % | 96 % | 100 % | 1 | the start is here |
| 2 | 95 to 191 m | 29.6 % | 14.81 | 91 % | 99 % | 91 % | 99 % | 16 | yes, 157 ways on foot |
| 3 | 191 to 286 m | 10.8 % | 5.42 | 83 % | 96 % | 77 % | 96 % | 13 | yes, 83 ways on foot |
| 4 | 286 to 381 m | 2.9 % | 1.43 | 58 % | 86 % | 35 % | 86 % | 4 | yes, 23 ways on foot |
| 5 | 381 to 477 m | 1.6 % | 0.78 | 53 % | 79 % | 0 % | 74 % | 1 | no way on foot, 78 by hand |
| 6 | 477 to 572 m | 1.3 % | 0.64 | 55 % | 72 % | 0 % | 30 % | 3 | no way on foot, 45 by hand |
| 7 | 572 to 667 m | 0.6 % | 0.32 | 70 % | 79 % | 0 % | 8 % | 2 | no way on foot, 16 by hand |
| 8 | 667 to 763 m | 0.4 % | 0.20 | 79 % | 89 % | 0 % | 0 % | 1 | no way on foot, no way even by hand |

- The land below the start is 11.8 %. It is in no tier.
- "Slope" is ground gentle enough. "Reached" is ground he can really get to from the start.
- Every tier touches the next one. From tier 5 up it takes hands, and into tier 8 it takes gear.
- "Pieces" counts pieces of 1 hectare or more.

## 3. Split B: 8 tiers with the same land each, seed 1

![Split B](split_b_seed1.png)

| Tier | Height |
|---|---|
| 1 | -22 to 2 m |
| 2 | 2 to 30 m |
| 3 | 30 to 57 m |
| 4 | 57 to 88 m |
| 5 | 88 to 122 m |
| 6 | 122 to 160 m |
| 7 | 160 to 220 m |
| 8 | 220 to 763 m |

- Each tier holds 6.25 square km. The land below the start is counted in.
- **Tiers 2 to 6 are only 27 to 38 m high.** He walks through one in a few minutes.
- **Tier 8 goes from 220 m to the top.** It takes in the whole mountain and the tops of the other hills.

## 4. Can a guardian stand at the way up? Split A, seed 1

I looked for places that he must pass. The number is the share of the next tier that is shut off if that place is closed. It counts only the part of the tier he can reach that way.

| Way into | Ways in | Best three places (metres east, north of the crash; height) |
|---|---|---|
| Tier 2 | **from everywhere:** 79 % of its edge can be walked | none |
| Tier 3 | **from everywhere:** 76 % of its edge | one place, 0.7 % |
| Tier 4, on foot | mostly open: 23 ways | (2779, -2399; 242 m) **11 %**. (2575, -2411; 268 m) 1 %. (2227, -2279; 312 m) 1 % |
| Tier 4, with hands | open: 116 ways | (2311, -479; 303 m) **13 %** |
| Tier 5, hands only | 78 ways, most short | (2359, -455; 356 m) **59 %**. No second place |
| Tier 6, hands only | 45 ways | (2299, -1763; 550 m) 5 %. (1987, -959; 518 m) 2 %. (2983, -1835; 515 m) 2 % |
| Tier 7, hands only | 16 ways | (2299, -1763; 550 m) **36 %**. (2719, -1835; 603 m) 10 %. (2683, -1835; 621 m) 10 % |
| Tier 8 | not reached without gear | none can be counted |

![Places that shut the way](gates_seed1.png)

- **The one good place is at 356 m, on the north-west side of the mountain.** It shuts 59 % of tier 5. The other 41 % is reached by other ways.
- **Tier 7's numbers look better than they are.** With hands he reaches only 8 % of tier 7, on a side peak to the south.
- **A bigger guardian helps only high up.** With 120 m across, one place shuts 70 % of tier 6. Tiers 2 and 3 stay open, and tier 4 stays at 11 to 14 %.
- Climbing gear would open more ways, so these numbers would fall.

The best place on seeds 2 / 3 / 4 / 5:

| Way into | On foot, best place shuts | With hands, best place shuts |
|---|---|---|
| Tier 2 | 0 % / 0 % / 0 % / 0 % | 0 % / 0 % / 0 % / 0 % |
| Tier 3 | 0 % / 0 % / 0 % / 0 % | 0 % / 0 % / 0 % / 0 % |
| Tier 4 | 2 % / 1 % / 0 % / 0 % | 3 % / 2 % / 0 % / 1 % |
| Tier 5 | not reached / not reached / not reached / not reached | 28 % / 3 % / 19 % / 12 % |
| Tier 6 | not reached / not reached / not reached / not reached | 90 % / not reached / not reached / 42 % |
| Tier 7 | not reached / not reached / not reached / not reached | not reached / not reached / not reached / not reached |
| Tier 8 | not reached / not reached / not reached / not reached | not reached / not reached / not reached / not reached |

On seeds 3 and 4 hands reach no part of tier 6 worth counting. "Not reached" means under 1 hectare.

**What follows from it:** a guardian at a gate can only work from about 350 m up, and not on every seed. Lower down there are two ways: the guardian stands at something the player wants, or the land is changed to have fewer ways up. That is not my decision.

## 5. The cold

| Cooling per metre | One tier (95 m) | From the start to the top |
|---|---|---|
| 0.06° (the game today) | 5.7° | 46° |
| **0.084°, for 8° per tier** | 8° | 64° |
| 0.25° (as asked) | 24° | 191° |

- On seeds 2 to 5 the rate for 8° is 0.083 to 0.085°.
- Wind is not counted. It grows with height in the game, so it will feel colder than this.

## 6. Seeds 1 to 5

| | Seed 1 | Seed 2 | Seed 3 | Seed 4 | Seed 5 |
|---|---|---|---|---|---|
| Lowest, against the start | -22 m | -14 m | -25 m | -20 m | -13 m |
| Top | 763 m | 771 m | 756 m | 764 m | 774 m |
| Land | 50.0 km2 | 49.8 km2 | 49.8 km2 | 50.3 km2 | 50.4 km2 |
| Below the start | 11.8 % | 8.7 % | 12.1 % | 10.2 % | 8.4 % |
| Split A, tier 1 | 41.0 % | 38.7 % | 38.0 % | 39.7 % | 39.8 % |
| Split A, tier 2 | 29.6 % | 31.9 % | 30.2 % | 30.9 % | 29.9 % |
| Split A, tier 3 | 10.8 % | 13.4 % | 13.1 % | 12.1 % | 14.0 % |
| Split A, tier 4 | 2.9 % | 3.1 % | 3.0 % | 3.1 % | 3.8 % |
| Split A, tier 5 | 1.6 % | 1.6 % | 1.4 % | 1.5 % | 1.4 % |
| Split A, tier 6 | 1.3 % | 1.6 % | 1.1 % | 1.4 % | 1.6 % |
| Split A, tier 7 | 0.6 % | 0.6 % | 0.6 % | 0.7 % | 0.7 % |
| Split A, tier 8 | 0.4 % | 0.4 % | 0.5 % | 0.4 % | 0.3 % |
| Highest on foot | 368 m | 383 m | 382 m | 379 m | 390 m |
| Highest with bare hands (60°) | 647 m | 531 m | 458 m | 500 m | 538 m |
| Watcher stands at | 388 m | 388 m | 220 m | 345 m | 270 m |
| Split B, tier 1 | -22 to 2 m | -14 to 10 m | -25 to 1 m | -20 to 6 m | -13 to 10 m |
| Split B, tier 2 | 2 to 30 m | 10 to 41 m | 1 to 30 m | 6 to 34 m | 10 to 39 m |
| Split B, tier 3 | 30 to 57 m | 41 to 69 m | 30 to 58 m | 34 to 62 m | 39 to 67 m |
| Split B, tier 4 | 57 to 88 m | 69 to 104 m | 58 to 94 m | 62 to 96 m | 67 to 102 m |
| Split B, tier 5 | 88 to 122 m | 104 to 139 m | 94 to 130 m | 96 to 129 m | 102 to 140 m |
| Split B, tier 6 | 122 to 160 m | 139 to 177 m | 130 to 168 m | 129 to 167 m | 140 to 181 m |
| Split B, tier 7 | 160 to 220 m | 177 to 235 m | 168 to 227 m | 167 to 229 m | 181 to 245 m |
| Split B, tier 8 | 220 to 763 m | 235 to 771 m | 227 to 756 m | 229 to 764 m | 245 to 774 m |

The five seeds agree within a few percent, because they all have one 750 m mountain by the same rule.

## 7. The land the game runs today, seed 1

This is a different land: a 5 km square with no single big mountain and no storm edge.

- Lowest -76 m, start 0 m, top 593 m. Half of the land lies under 179 m. The land is 25 square km.
- **He can walk to the top.** Every tier can be entered from everywhere. The best place shuts off 4 % of tier 8 and under 1 % of tiers 2 to 7.
- One tier is 74 m. That is 4.4° at 0.06, and 0.108° per metre would give 8°.
- 6.5 % lies below the start.

| Tier | Height | Land | km2 | Slope he can walk (42°) | Slope for hands (60°) | Reached on foot | Reached with hands | Pieces | Way up from the tier below |
|---|---|---|---|---|---|---|---|---|---|
| 1 | 0 to 74 m | 12.4 % | 3.10 | 83 % | 99 % | 83 % | 99 % | 1 | the start is here |
| 2 | 74 to 148 m | 19.7 % | 4.93 | 77 % | 99 % | 77 % | 99 % | 1 | yes, 57 ways on foot |
| 3 | 148 to 222 m | 26.9 % | 6.72 | 94 % | 100 % | 94 % | 100 % | 1 | yes, 100 ways on foot |
| 4 | 222 to 297 m | 18.1 % | 4.52 | 99 % | 100 % | 99 % | 100 % | 4 | yes, 16 ways on foot |
| 5 | 297 to 371 m | 9.9 % | 2.48 | 100 % | 100 % | 100 % | 100 % | 4 | yes, 14 ways on foot |
| 6 | 371 to 445 m | 4.7 % | 1.17 | 100 % | 100 % | 100 % | 100 % | 7 | yes, 15 ways on foot |
| 7 | 445 to 519 m | 1.5 % | 0.37 | 100 % | 100 % | 100 % | 100 % | 5 | yes, 12 ways on foot |
| 8 | 519 to 593 m | 0.3 % | 0.07 | 100 % | 100 % | 100 % | 100 % | 2 | yes, 5 ways on foot |

| Height | Land |
|---|---|
| -100 to -50 m | 1.22 % |
| -50 to 0 m | 5.32 % |
| 0 to 50 m | 8.18 % |
| 50 to 100 m | 9.66 % |
| 100 to 150 m | 14.88 % |
| 150 to 200 m | 18.65 % |
| 200 to 250 m | 15.59 % |
| 250 to 300 m | 10.72 % |
| 300 to 350 m | 7.15 % |
| 350 to 400 m | 4.52 % |
| 400 to 450 m | 2.53 % |
| 450 to 500 m | 1.1 % |
| 500 to 550 m | 0.41 % |
| 550 to 600 m | 0.09 % |

## How I counted

The heights come from the game's own terrain code, run outside Unity. The 8 km rule is my changed copy of it. "Land" is everything out to the storm, the sinking edge with it.

For the gates I took every place on the shortest ways that leads to 2 % or more of a tier. I closed each one, 60 m across, and counted what he can still reach. Three places on one line must shut off different ground.

If the last 400 m before the storm are left out, split B moves up by 19 to 27 m, tier 1 then ends at 26 m and tier 8 starts at 241 m.

Scripts: `tools/level/ld_gen8/tiers.py` and `tiers_draw.py`. All numbers: `numbers.json`.
