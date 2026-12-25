**Counted on the new 12 km land with the open mountain (LD-GIANT-3, not in the game), seeds 1 to 20.**

# LD-BIOME-1 at 12 km: four tiers, with sub-biomes inside tiers 1 and 2

Level Designer, 25 Dec 2026. A study in my tools. This page replaces the [8 km page](../README.md).

**Answer: rules alone place every biome on all 20 seeds.** None is ever missing. The seed only moves the places and the borders. The common patch is now 0.9 to 1.4 km across, except Storm coast and Mountain foot.

![Seed 1](map_seed1.png)

## Weak points first

1. **Patches are at the large end of the target.** The target was 600 m common and up to 1.5 km. Half of the ground lies in patches of 0.9 to 1.4 km or more.
2. **Storm coast is one ring round the whole land,** 15 to 18 km². It is about a quarter to a third of tier 1. It has no parts yet.
3. **Tier 4 is small and uneven:** 2.0 to 7.9 km². Some of it lies on far hills, not on the giant. On the giant it is 49 to 86 %.
4. **Boss 1 and boss 2 can be equally far.** The bosses come in order of the walk on every seed, but on one seed only 35 m separate the first two.
5. **The borders are straight lines in places.** They need a natural edge.
6. **The start's own sub-biome is not fixed.** It is Low ridges on 10 seeds, Open slopes on 8 and Valley floor on 2.
7. **Tiers 3 and 4 are not split.** No resource or enemy is given to any sub-biome yet.
8. **The distances and sizes in the rules are my choices.** So are the names.

## 1. The tier base

A tier needs both the walk and the height.

| Tier | Rule | Seed 1 | 20 seeds |
|---|---|---|---|
| 1 | All the rest | 52.0 km² | 46.4 to 64.5 km² |
| 2 | 1.5 km on foot and 95 m up | 31.7 km² | 30.0 to 37.2 km² |
| 3 | 3 km and 191 m | 20.9 km² | 16.1 to 24.5 km² |
| 4 | 4.5 km and 286 m | 7.9 km² | 2.0 to 7.9 km² |

These steps are the same as at 8 km. I did not stretch them.

## 2. The sub-biomes and their rules

The land is cut into areas about 650 m wide. Each area gets its sub-biome from where it lies. "Low" and "high" are against the mean of the land 1 km round it. The areas are put in order from low to high and shared out equally. That is why none can be missing.

| Sub-biome | Rule | Patches, seed 1 | Fewest | Middle | Most | Fewest of 28 ha or more | Land, middle seed | Common patch, across |
|---|---|---|---|---|---|---|---|---|
| Valley floor | Tier 1, near, low | 14 | **11** | 15.5 | 24 | 7 | 9.4 km² | 1.1 km |
| Open slopes | Tier 1, near, between | 10 | **7** | 10 | 16 | 6 | 8.1 km² | 1.4 km |
| Low ridges | Tier 1, near, high | 6 | **5** | 9 | 12 | 5 | 7.1 km² | 1.3 km |
| Far valleys | Tier 1, 4.5 km or more on foot, low | 11 | **6** | 12 | 17 | 4 | 8.3 km² | 1.4 km |
| Far hills | Tier 1, 4.5 km or more on foot, high | 7 | **7** | 12 | 20 | 3 | 7.5 km² | 1.3 km |
| Storm coast | Tier 1, areas within 450 m of the land's edge | 1 | **1** | 1 | 2 | 1 | 16.0 km² | the whole ring |
| Mountain foot | Tier 2, within 2.3 km of the top | 4 | **3** | 4 | 6 | 2 | 5.8 km² | 2.4 km |
| Upper valleys | Tier 2, elsewhere, low | 29 | **23** | 29 | 43 | 11 | 12.4 km² | 0.9 km |
| High ridges | Tier 2, elsewhere, high | 34 | **34** | 41 | 45 | 13 | 14.6 km² | 0.9 km |
| Tier 3 | Not split | 14 | **10** | 15 | 22 | 5 | 18.8 km² | 3.8 km |
| Tier 4 | Not split | 7 | **5** | 9 | 14 | 1 | 3.7 km² | 1.2 km |

- **New rule against big patches:** an area that would make a patch wider than 1.5 km takes its next best sub-biome, where one fits.
- "28 ha" is a round patch 600 m across. "Common patch" means half of that ground lies in patches this big or bigger.
- **Same difficulty, different resources:** the three near ones in tier 1, and the three in tier 2.
- **Harder part of tier 1:** Far valleys and Far hills.

![Six more seeds](six_seeds.png)

## 3. One boss patch in each tier

The heart is the point deepest inside the boss's own biome. I drew them in order of distance, which is my pick for question 1.

| Tier | Biome of the boss | Walk allowed | Walk, seed 1 | Height, seed 1 | Walk, 20 seeds | Border at least this far from the heart |
|---|---|---|---|---|---|---|
| 1 | Valley floor | 1 to 2.5 km | 2.5 km | 7 m | 1.0 to 2.5 km | 263 m |
| 2 | High ridges | 2.5 to 4 km | 2.5 km | 221 m | 2.5 to 3.1 km | 190 m |
| 3 | Tier 3 | 4 to 5.5 km | 4.0 km | 309 m | 4.0 to 4.2 km | 443 m |
| 4 | Tier 4 | 5.5 km or more | 6.3 km | 379 m | 5.5 to 7.0 km | 158 m |

He can reach all four on foot, on all 20 seeds.

## 4. Tier 1 outposts and rail, a rough sketch

![Rail sketch](rail_seed1.png)

From the start to the nearest patch of each sub-biome that is 600 m across or more and at least 800 m away on foot:

| Outpost in | Straight, seed 1 | Rail, seed 1 | Height against home | Climb on the way | Rail, 20 seeds |
|---|---|---|---|---|---|
| Valley floor | 1.8 km | 2.5 km | -1 m | 21 m | 1.3 to 4.8 km |
| Open slopes | 1.1 km | 1.4 km | +14 m | 19 m | 0.9 to 7.9 km |
| Low ridges | 0.8 km | 2.1 km | +91 m | 92 m | 1.7 to 6.3 km |
| Far valleys | 4.4 km | 7.3 km | +22 m | 107 m | 5.2 to 8.9 km |

- The line takes the cheapest way, where ground steeper than 6 % costs much more. The 6 % is my guess for a train.
- On seed 1 no line is steeper than that. On the worst seed, a fifth of a line is.
- Rivers, bridges and snow are not counted.

## Questions for the director

1. **Should he meet the bosses in order of distance?** A: yes, as drawn here. B: no, the tier 1 boss sits in the far part of tier 1. I pick A.
2. **Should the outer rim be its own sub-biome, Storm coast?** A: yes, as drawn here. B: no, it goes back into the valleys and slopes. I pick A.

Numbers: [numbers.json](numbers.json) (20 seeds), [seed1.json](seed1.json) (seed 1). Tools: `tools/level/ld_gen8/biomes12.py`, `biomes12_draw.py`.
