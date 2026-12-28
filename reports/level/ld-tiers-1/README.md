**Counted on the round 8 km land (not in the game yet), seeds 1 to 5, and 1 to 20 in part 9. Part 7 is the land the game runs today, seed 1.**

# LD-TIERS-1: the land cut into 8 tiers

Level Designer, 25 Dec 2026. Numbers and maps from my tools. Nothing was run in Unity.

**Answer: cut into 8 equal heights, the first three tiers hold 81 % of the land and the last four hold 4 %.** The other 15 % is tier 4 (3 %) and the land below the start (12 %).

**Added the same day: items 8 and 9, height crossed with distance.** Short answer: biomes that need both come out steady on all 20 seeds I counted, if the steps are not too steep. See parts 8 and 9.

**Corrected on 25 Dec after the Checker's check.** The guardian table was too low, because my search left out places lower down. The table, the picture and the walking times are new. The answer for tiers 2 and 3 is the same.

**This land will change.** On 25 Dec the director chose a wide, high massif in place of the single peak. Every number here for tiers 4 to 8 is for the old peak. See LD-GIANT-2.

## Weak points first (items 1 to 7)

1. **A guardian "at the way up" cannot work for tiers 2 and 3 on this land.** They are open from all sides. The most any place 60 m across shuts off is 1.2 % of tier 3 (seed 4) and 0.1 % of tier 2 (seed 1).
2. **Tier 4 is nearly as open.** The best place on seed 1 shuts off 11 % of it on foot and 13 % with hands. On seeds 2 to 5 the best shuts 2 % on foot and 8 % with hands.
3. **Tiers 5 to 8 are one single mountain,** 1.9 square km in all on seed 1.
4. **Nobody walks into tier 5.** On foot he stops at 368 m on seed 1, and at 379 to 390 m on seeds 2 to 5.
5. **Bare hands do not reach the top on any of the five seeds.** They stop at 647 m on seed 1 and at 458 to 538 m on the others. LD-MAP8-1 said they reach the top on seeds 2 to 4. That was counted on coarse ground and is wrong.
6. **Stamina is not counted.** "Reached with hands" looks only at the slope. In the game climbing costs stamina, and an empty bar means a fall. So he may reach less than I say. The 60° is the decided limit for bare hands (22 Dec). Climbing gear is not counted.
7. **The game does not cool 0.25° per metre today. It cools 0.06°.** The 0.25 stands only in the old snow test scene. The game's scenes were changed to 0.06 on 16 Dec. The game's scene loads that number.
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
| Tier 3 | **from everywhere:** 76 % of its edge | one place, 0.7 % on foot, 1.0 % with hands |
| Tier 4, on foot | mostly open: 23 ways | (2779, -2399; 242 m) **11 %**. (2575, -2411; 268 m) 1 %. (2227, -2279; 312 m) 1 % |
| Tier 4, with hands | open: 116 ways | (2311, -479; 303 m) **13 %** |
| Tier 5, hands only | 78 ways, most short | (2347, -455; 352 m) **59 %**. No second place |
| Tier 6, hands only | 45 ways | the same place, 352 m: **70 %**. (2983, -1835; 515 m) 2 %. (2779, -1883; 505 m) 1 % |
| Tier 7, hands only | 16 ways | the same place, 352 m: **91 %**. (2299, -1763; 550 m) 36 %. (2695, -1835; 615 m) 10 % |
| Tier 8 | not reached without gear | none can be counted |

![Places that shut the way](gates_seed1.png)

- **There is one good place, at 352 m on the north-west side of the mountain.** It shuts 59 % of tier 5, 70 % of tier 6 and 91 % of tier 7.
- **Tier 7's number looks better than it is.** With hands he reaches only 8 % of tier 7, on a side peak to the south.
- **A bigger guardian hardly helps.** With 120 m across the best places shut 59 % of tier 5, 70 % of tier 6 and 14 % of tier 4. Tiers 2 and 3 stay under 1 %. (That run was my first search, without closing every place again. The run: `R=60 python tiers.py ...`)
- Climbing gear would open more ways, so these numbers would fall.

The best place on seeds 2 / 3 / 4 / 5:

| Way into | On foot, best place shuts | With hands, best place shuts |
|---|---|---|
| Tier 2 | 0 % / 0 % / 0 % / 0 % | 0 % / 0 % / 0 % / 0 % |
| Tier 3 | 0 % / 0 % / 0 % / 0 % | 0.3 % / 0.2 % / 1.2 % / 0.2 % |
| Tier 4 | 2 % / 1 % / 0 % / 0 % | 3 % / 2 % / 8 % / 1 % |
| Tier 5 | not reached on any | 35 % / 3 % / 19 % / 12 % |
| Tier 6 | not reached on any | 100 % / not reached / not reached / 42 % |
| Tiers 7 and 8 | not reached on any | not reached on any |

The two seed 4 numbers for tiers 3 and 4 come from a place the Checker found, at 117 m. My search is not a proof: a slightly better place may exist.

On seeds 3 and 4 hands reach no part of tier 6 worth counting. "Not reached" means under 1 hectare.

**What follows from it:** a guardian at a gate can only work for tiers 5 to 7, and not on every seed. Lower down he would have to stand at something the player wants. Changing the land to have fewer ways up would reopen the decision of 24 Dec (no closed cliff line, no gates, no planned hand ways).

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

## 8. Height and distance together, seed 1

Distance here is **walking distance on foot from the start, along the ground, not a straight line.** Where he cannot walk, the last part is counted with hands. That is 9 % of the land. Another 3 % he cannot reach at all, and it takes the distance of the ground beside it.

![Height and walking distance](height_and_distance_seed1.png)

The share of the land in each pair:

| Height | 0 to 1.5 km | 1.5 to 3 km | 3 to 4.5 km | Over 4.5 km |
|---|---|---|---|---|
| Over 286 m | 0.02 % | 0.8 % | 1.7 % | 4.2 % |
| 191 to 286 m | 0.5 % | 4.0 % | 3.4 % | 2.8 % |
| 95 to 191 m | 3.1 % | 9.4 % | 9.5 % | 7.8 % |
| Under 95 m | 9.2 % | 15.5 % | 12.5 % | 15.5 % |

- **Empty or nearly:** over 286 m within 1.5 km, one hectare.
- **Tiny:** 191 to 286 m within 1.5 km (0.5 %), and over 286 m at 1.5 to 3 km (0.8 %).
- **The far low ground is big:** 15.5 %. It is mostly the flat land along the storm in the north-east and east.
- **The Watcher's mountain falls in the last cell,** over 286 m and over 4.5 km. The top is only 3.0 km away in a straight line. The long walk is the way round and up.

**How the storm cuts the far rings.** The start is off the middle, so the storm is 2.2 km away in the west and 5.7 km away in the east.

| Straight-line ring from the start | Part of the ring inside the storm |
|---|---|
| 0 to 1 km | 100 % |
| 1 to 2 km | 100 % |
| 2 to 3 km | 76 % |
| 3 to 4 km | 50 % |
| 4 to 5 km | 34 % |
| 5 to 6 km | 14 % |

- The nearest ring by walking (0 to 1.5 km) is whole.
- **The farthest ring exists on one side only.** On seed 1, 98 % of the ground over 4.5 km lies between north-east and south-east.
- So "farther out" always means the same way: across the land, away from the near storm edge.

## 9. Does a biome that needs both distance and height come out the same every time?

**Yes. I counted 20 seeds. With gentle or middle steps every tier exists on every seed.** With steep steps it breaks: seed 3 has no tier 4.

Weak points first:

1. **On 6 of the 20 seeds the top itself is not tier 4** (rule AND, middle steps). The walk to it counts as under 4.5 km. The top is tier 3 on seeds 2, 3, 8, 10 and 11, and tier 2 on seed 6. The largest tier 4 patch is then lower on the same mountain. With the straight-line steps the top is tier 4 on all 20.
2. **Tier 4 is always one place: the Watcher's mountain.** On every seed the largest tier 4 patch lies within 5° of the way to the top, and holds 77 to 98 % of all tier 4 ground. It is steady, but it gives no surprise.
3. **Walking distance is a poor ruler on the mountain.** The top is 2.9 to 3.5 km from the start in a straight line on all 20 seeds. By walking it comes out between 2.9 and 10.3 km, because one cliff changes the way round. Hands do not reach the top on any seed, so there I used the distance of the nearest ground he can reach.
4. **The steps must fit the land.** Tier 4 at 4.5 km in a straight line gives almost nothing (0 to 1.6 %), and none on seed 19.
5. **The direction changes with the seed.** Tier 4 is south-east on seed 1 and north-west on seed 2, because the mountain is.
6. **Walking times are the best case:** 2.18 m a second, the game's walking speed, with no deep snow, rest or load. (First I used 2.6, an older setting.) The nearest patch mostly starts right where the distance step is, so its time is that step.
7. My steps are examples, not a proposal.

**One good thing comes free:** walking up from tier 1 he always passes through tier 2 before tier 3, and through tier 3 before tier 4, unless one cliff is higher than a whole step.

### a. Rule AND

The highest tier whose distance and height both hold wins. The rest is tier 1.

| Steps | Tier 2 | Tier 3 | Tier 4 | Every tier on all 20 seeds? |
|---|---|---|---|---|
| Gentle | 1 km, 60 m | 2 km, 120 m | 3 km, 180 m | yes |
| **Middle** | 1.5 km, 95 m | 3 km, 191 m | 4.5 km, 286 m | yes |
| Steep | 2 km, 120 m | 4 km, 240 m | 5.5 km, 360 m | **no, seed 3 has no tier 4** |
| Straight line | 1 km, 95 m | 1.8 km, 191 m | 2.5 km, 286 m | yes, and tier 4 is steadiest here |

![Rule AND](rule_and_seed1.png)

**Middle steps, 20 seeds**

| Tier | Land, lowest to highest seed | Patches of 1 ha or more | Largest patch | Seeds with none |
|---|---|---|---|---|
| 1 | 47 to 59.6 % (middle 51.2 %) | 1 | 23.4 to 29.7 km2 | none |
| 2 | 28.5 to 34.6 % (middle 32.1 %) | 5 to 17 | 5.72 to 10.9 km2 | none |
| 3 | 7.98 to 18.9 % (middle 12.2 %) | 7 to 17 | 2.08 to 4.87 km2 | none |
| 4 | 1.62 to 6.88 % (middle 4.34 %) | 2 to 7 | 0.78 to 3.11 km2 | none |

Tier 4 is smallest on seed 19 (1.6 %) and seed 3 (1.8 %). Tier 3 is smallest on seed 1 (8 %).

**Straight-line steps, 20 seeds**

| Tier | Land, lowest to highest seed | Patches of 1 ha or more | Largest patch | Seeds with none |
|---|---|---|---|---|
| 1 | 43.8 to 57.9 % (middle 48.5 %) | 1 | 21.9 to 28.9 km2 | none |
| 2 | 26.4 to 32.6 % (middle 30.7 %) | 5 to 16 | 5.45 to 9.93 km2 | none |
| 3 | 10 to 16.3 % (middle 13.5 %) | 8 to 18 | 2.33 to 4.53 km2 | none |
| 4 | 5.44 to 9.39 % (middle 6.94 %) | 3 to 10 | 2.37 to 4.16 km2 | none |

**Gentle steps, 20 seeds**

| Tier | Land, lowest to highest seed | Patches of 1 ha or more | Largest patch | Seeds with none |
|---|---|---|---|---|
| 1 | 31.2 to 46.3 % (middle 36.5 %) | 1 | 15.6 to 23.1 km2 | none |
| 2 | 23.6 to 27.6 % (middle 25.6 %) | 1 to 11 | 6.15 to 13.2 km2 | none |
| 3 | 17 to 20.8 % (middle 19.4 %) | 6 to 17 | 3.14 to 6.73 km2 | none |
| 4 | 13.1 to 25 % (middle 18.5 %) | 6 to 19 | 4.33 to 8.14 km2 | none |

**Steep steps, 20 seeds**

| Tier | Land, lowest to highest seed | Patches of 1 ha or more | Largest patch | Seeds with none |
|---|---|---|---|---|
| 1 | 56.7 to 69.9 % (middle 62.2 %) | 1 | 28.3 to 34.9 km2 | none |
| 2 | 25.9 to 34.1 % (middle 30.2 %) | 6 to 17 | 5.17 to 10.5 km2 | none |
| 3 | 2.92 to 8.82 % (middle 6.06 %) | 4 to 10 | 0.87 to 3.4 km2 | none |
| 4 | 0 to 4.28 % (middle 1.06 %) | 0 to 4 | 0 to 2.14 km2 | 3 |

**Middle steps, seeds 1 to 5**

| Seed | Tier | Land | km2 | Patches | Largest | Direction | Walk to the nearest patch |
|---|---|---|---|---|---|---|---|
| 1 | 2 | 31.53 % | 15.75 | 17 | 5.72 km2 | south-east | 12 min |
| 1 | 3 | 7.98 % | 3.99 | 11 | 2.47 km2 | south-east | 23 min |
| 1 | 4 | 4.25 % | 2.13 | 3 | 2.03 km2 | south-east | 34 min |
| 2 | 2 | 33.93 % | 16.9 | 9 | 9.58 km2 | north-west | 12 min |
| 2 | 3 | 12.35 % | 6.15 | 17 | 4.12 km2 | north-west | 23 min |
| 2 | 4 | 2.99 % | 1.49 | 5 | 1.33 km2 | north-west | 34 min |
| 3 | 2 | 31.92 % | 15.91 | 8 | 9.73 km2 | north | 12 min |
| 3 | 3 | 13.23 % | 6.59 | 10 | 3.29 km2 | north-east | 23 min |
| 3 | 4 | 1.78 % | 0.89 | 3 | 0.83 km2 | north | 36 min |
| 4 | 2 | 32.31 % | 16.25 | 8 | 6.94 km2 | south-west | 12 min |
| 4 | 3 | 9.68 % | 4.87 | 15 | 2.77 km2 | north-west | 23 min |
| 4 | 4 | 4.09 % | 2.06 | 2 | 1.92 km2 | north-west | 34 min |
| 5 | 2 | 31.47 % | 15.86 | 8 | 9.26 km2 | east | 12 min |
| 5 | 3 | 11.88 % | 5.99 | 15 | 2.67 km2 | east | 23 min |
| 5 | 4 | 4.95 % | 2.49 | 4 | 2.39 km2 | east | 34 min |

**Gentle steps, seeds 1 to 5**

| Seed | Tier | Land | km2 | Patches | Largest | Direction | Walk to the nearest patch |
|---|---|---|---|---|---|---|---|
| 1 | 2 | 27.12 % | 13.55 | 6 | 7.25 km2 | south-east | 8 min |
| 1 | 3 | 18.61 % | 9.3 | 16 | 3.16 km2 | south-east | 15 min |
| 1 | 4 | 13.57 % | 6.78 | 11 | 4.74 km2 | south-east | 23 min |
| 2 | 2 | 26.63 % | 13.27 | 2 | 13.22 km2 | north | 8 min |
| 2 | 3 | 20.6 % | 10.26 | 13 | 3.63 km2 | north-west | 15 min |
| 2 | 4 | 17.16 % | 8.55 | 19 | 5.94 km2 | north-west | 23 min |
| 3 | 2 | 24.29 % | 12.1 | 10 | 6.7 km2 | north | 8 min |
| 3 | 3 | 19.32 % | 9.63 | 13 | 4.12 km2 | north-east | 15 min |
| 3 | 4 | 16.63 % | 8.29 | 9 | 4.61 km2 | north-east | 23 min |
| 4 | 2 | 27.03 % | 13.6 | 4 | 6.64 km2 | north-west | 8 min |
| 4 | 3 | 19.11 % | 9.61 | 17 | 3.14 km2 | north-west | 15 min |
| 4 | 4 | 15.19 % | 7.64 | 12 | 4.93 km2 | north-west | 23 min |
| 5 | 2 | 25.9 % | 13.05 | 6 | 7.19 km2 | east | 8 min |
| 5 | 3 | 19.2 % | 9.68 | 9 | 5.88 km2 | east | 15 min |
| 5 | 4 | 18.6 % | 9.37 | 13 | 5.43 km2 | east | 23 min |

**Steep steps, seeds 1 to 5**

| Seed | Tier | Land | km2 | Patches | Largest | Direction | Walk to the nearest patch |
|---|---|---|---|---|---|---|---|
| 1 | 2 | 26.09 % | 13.04 | 16 | 5.17 km2 | south-east | 15 min |
| 1 | 3 | 2.92 % | 1.46 | 6 | 0.9 km2 | south-east | 31 min |
| 1 | 4 | 3.17 % | 1.59 | 1 | 1.59 km2 | south-east | 42 min, the last part by hand |
| 2 | 2 | 31.97 % | 15.92 | 13 | 7.24 km2 | north-west | 15 min |
| 2 | 3 | 5.6 % | 2.79 | 6 | 2.59 km2 | north-west | 31 min |
| 2 | 4 | 0.18 % | 0.09 | 1 | 0.09 km2 | north-west | 42 min, the last part by hand |
| 3 | 2 | 31.24 % | 15.56 | 13 | 7.76 km2 | north-east | 15 min |
| 3 | 3 | 4.72 % | 2.35 | 10 | 1.63 km2 | north-east | 31 min |
| 3 | 4 | 0.0 % | 0.0 | 0 | 0 km2 | - | - |
| 4 | 2 | 27.16 % | 13.66 | 17 | 5.39 km2 | north-west | 15 min |
| 4 | 3 | 6.06 % | 3.05 | 4 | 2.44 km2 | north-west | 31 min |
| 4 | 4 | 1.09 % | 0.55 | 1 | 0.54 km2 | north-west | 42 min, the last part by hand |
| 5 | 2 | 30.03 % | 15.14 | 9 | 9.36 km2 | east | 15 min |
| 5 | 3 | 6.27 % | 3.16 | 6 | 2.71 km2 | east | 31 min |
| 5 | 4 | 1.49 % | 0.75 | 3 | 0.69 km2 | east | 42 min, the last part by hand |

### b. Rule CELL

Each pair of height and distance is its own biome, so far and low differs from near and high. The steps are the middle ones.

![Rule CELL](rule_cell_seed1.png)

| Cell: height, distance | Land, lowest to highest seed | Patches | Largest patch | Seeds with none |
|---|---|---|---|---|
| Under 95 m, 0 to 1.5 km | 8.32 to 10.3 % | 1 to 2 | 4.13 to 5.13 km2 | none |
| Under 95 m, 1.5 to 3 km | 9.17 to 16.9 % | 3 to 11 | 2.26 to 7.82 km2 | none |
| Under 95 m, 3 to 4.5 km | 7.59 to 13.9 % | 4 to 9 | 2.04 to 5.48 km2 | none |
| Under 95 m, Over 4.5 km | 12.5 to 19.6 % | 1 to 5 | 6.1 to 9.77 km2 | none |
| 95 to 191 m, 0 to 1.5 km | 2.36 to 4.07 % | 3 to 9 | 0.38 to 1.2 km2 | none |
| 95 to 191 m, 1.5 to 3 km | 7.41 to 11.7 % | 5 to 15 | 1.12 to 2.74 km2 | none |
| 95 to 191 m, 3 to 4.5 km | 6.21 to 10.5 % | 4 to 13 | 0.97 to 2.22 km2 | none |
| 95 to 191 m, Over 4.5 km | 5.94 to 12.5 % | 3 to 12 | 0.95 to 4.05 km2 | none |
| 191 to 286 m, 0 to 1.5 km | 0.16 to 0.84 % | 1 to 7 | 0.06 to 0.28 km2 | none |
| 191 to 286 m, 1.5 to 3 km | 2.76 to 5.16 % | 7 to 13 | 0.49 to 1.13 km2 | none |
| 191 to 286 m, 3 to 4.5 km | 3.01 to 5.48 % | 7 to 15 | 0.43 to 1.13 km2 | none |
| 191 to 286 m, Over 4.5 km | 1.31 to 7.87 % | 3 to 12 | 0.47 to 2.5 km2 | none |
| Over 286 m, 0 to 1.5 km | 0 to 0.07 % | 0 to 1 | 0 to 0.04 km2 | 17 |
| Over 286 m, 1.5 to 3 km | 0.41 to 1.6 % | 2 to 7 | 0.05 to 0.69 km2 | none |
| Over 286 m, 3 to 4.5 km | 1.03 to 5.52 % | 3 to 9 | 0.17 to 1.67 km2 | none |
| Over 286 m, Over 4.5 km | 1.62 to 6.88 % | 2 to 7 | 0.78 to 3.11 km2 | none |

- **Steady too: 15 of the 16 cells exist on all 20 seeds.** The one that breaks is over 286 m within 1.5 km. It is missing on 17 seeds.
- **The mountain is cut into different cells from seed to seed.** The far cell holds 21 to 100 % of the ground around the top. Straight-line rings would fix that.
- 16 biomes is a lot to make. Rule AND gives 4.
- **Rule CELL uses the far low ground.** Under rule AND that ground, 12 to 20 % of the land, is tier 1 like the start. On its own, rule AND gives him nothing new for walking far on low ground.

| Cell, seed 1 | km2 | Patches | Largest | Direction | Walk to the nearest |
|---|---|---|---|---|---|
| Under 95 m, 0 to 1.5 km | 4.57 | 2 | 4.55 km2 | south-west | 0 min |
| Under 95 m, 1.5 to 3 km | 7.73 | 5 | 4.85 km2 | west | 12 min |
| Under 95 m, 3 to 4.5 km | 6.24 | 4 | 3.23 km2 | north-east | 23 min |
| Under 95 m, Over 4.5 km | 7.75 | 2 | 7.73 km2 | east | 34 min |
| 95 to 191 m, 0 to 1.5 km | 1.54 | 6 | 0.61 km2 | north | 4 min |
| 95 to 191 m, 1.5 to 3 km | 4.7 | 14 | 1.98 km2 | south-east | 12 min |
| 95 to 191 m, 3 to 4.5 km | 4.76 | 10 | 1.29 km2 | north-east | 23 min |
| 95 to 191 m, Over 4.5 km | 3.91 | 10 | 1.26 km2 | east | 34 min |
| 191 to 286 m, 0 to 1.5 km | 0.26 | 3 | 0.21 km2 | north | 6 min |
| 191 to 286 m, 1.5 to 3 km | 2.0 | 9 | 1.13 km2 | north | 12 min |
| 191 to 286 m, 3 to 4.5 km | 1.72 | 12 | 0.77 km2 | south-east | 23 min |
| 191 to 286 m, Over 4.5 km | 1.41 | 8 | 0.51 km2 | south-east | 34 min |
| Over 286 m, 0 to 1.5 km | 0.01 | 1 | 0.01 km2 | north | 10 min |
| Over 286 m, 1.5 to 3 km | 0.37 | 4 | 0.18 km2 | north | 12 min |
| Over 286 m, 3 to 4.5 km | 0.86 | 7 | 0.61 km2 | south-east | 24 min |
| Over 286 m, Over 4.5 km | 2.13 | 3 | 2.03 km2 | south-east | 34 min |

### c. If a biome takes only some of its patches

I gave every tier 3 patch a coin flip (middle steps). How often does a seed end with none?

| Patches that count | Tier 3: no patch at all | Tier 4: no patch at all |
|---|---|---|
| 1 hectare or more | 0.2 % of seeds | 12 % |
| 10 hectares or more | 2 %, 1 seed in 47 | **38 %** |

- If exactly half of the patches are taken, rounded up, a seed never ends with none. But the largest is lost about half the time.
- **The rule that fixes it: the largest patch always gets the biome, and chance decides only the others.** Then no seed ends without one, as long as one patch exists.
- Tier 4 should not use chance. Most seeds have only one big patch.

### d. Can he find it without a marker?

I put him on 1,500 places in the lower ground and looked for any part of the largest patch. **Fog, trees and falling snow are ignored, so this is the best clear day.** The count uses up to 60 points on each patch and checks the ground between about every 8 m. Seeing a part of it does not mean he knows it is another biome.

| Largest patch of | Seen from this share of the tier below | Seen from this share of all lower ground | Middle distance to the nearest part seen | One time in 20 he sees it from farther than |
|---|---|---|---|---|
| Tier 2 | 38 to 53 % (middle 44 %) | 35 to 56 % (middle 46 %) | 1.2 km | 3.1 km |
| Tier 3 | 36 to 47 % (middle 43 %) | 26 to 47 % (middle 41 %) | 2.0 km | 4.0 km |
| Tier 4 | 36 to 59 % (middle 51 %) | 13 to 46 % (middle 36.5 %) | 2.4 km | 4.3 km |

- **From about 2 places in 5 he can see some of it.** From the rest he cannot, so land shape alone does not lead him there.
- From lower ground he mostly sees tiers 3 and 4 from about 2 km or more. In heavy fog he would see none of that.

## How I counted

The heights come from the game's own terrain code, run outside Unity. The 8 km rule is my changed copy of it. "Land" is everything out to the storm, the sinking edge with it.

For the gates I took every place on the shortest ways that leads to 2 % or more of a tier. I closed each one, 60 m across, and counted what he can still reach. Then I closed every best place again and counted all eight tiers against it.

How the height files are made: `patch/raid.cs.txt` is compiled with the game's terrain files and my round-land copy of `ValleyNet.cs` (`make_round.py`). It writes height, water and ice every 4 m for one seed. `hands50.py` counts how high he gets when hands stop at 50°: 414, 383, 390, 429 and 394 m on seeds 1 to 5.

If the last 400 m before the storm are left out, split B moves up by 19 to 27 m, tier 1 then ends at 26 m and tier 8 starts at 241 m.

For items 8 and 9 he walks over ground up to 42° and climbs up to 60°, in steps of 4 m, and the length follows the slope. The 20 seeds are 1 to 20.

Scripts in `tools/level/ld_gen8`: `tiers.py`, `tiers_draw.py`, `cross.py`, `cross_count.py`, `cross_draw.py`, `gate_pool.py`, `hands50.py`. The ground files come from `patch/raid.cs.txt` with its step set to 4 m. All numbers: `numbers.json` and `numbers_8_9.json`.
