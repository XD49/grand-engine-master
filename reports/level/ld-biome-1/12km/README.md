**Counted on the new 12 km land with the open mountain (LD-GIANT-3, the same mountain as in its second version, not in the game), seeds 1 to 20.**

# LD-BIOME-1 at 12 km: four tiers with sub-biomes

Level Designer, 25 Dec 2026. A study in my tools. This is the third version at 12 km. It also replaces the [8 km page](../README.md).

**Answer: rules alone place all 14 biomes on all 20 seeds.** Borders inside a tier no longer run straight for more than 200 m. Each boss is at least 1.5 times as far to walk as the one before. Tier 4 now has two sub-biomes, like tier 3.

**Decided by the director:** he meets the bosses in order of distance, and the outer rim is its own sub-biome, Storm coast. Both are drawn here.

![Seed 1](map_seed1.png)

## Weak points first

1. **Patches are still larger than the 600 m target.** Half of the ground lies in patches of 0.7 to 0.93 km or more. Areas with the same rule touch and join.
2. **Seven of the 14 are not safe by rule.** Storm coast, Mountain foot, Broken foot, High basins, High walls, High shelves and Dark crown depend on fixed limits in metres. They are on all 20 seeds, but that is a count, not a promise. The other seven are shared out by rank, so none of those can be missing.
3. **Storm coast is one ring round the whole land,** 15 to 17 km². That is 26 to 33 % of tier 1. It has no parts yet.
4. **Tier 4 is small, and its two parts are smaller.** High shelves is only 1.0 km² on the worst seed. On seed 14 no patch of Dark crown is as large as a 600 m circle. 16 to 47 % of tier 4 lies on far hills, not on the giant.
5. **The boss places come from my walk limits.** I take the deepest spot of the biome inside the allowed walk. Boss 4 can be a long walk: 5.1 to 7.4 km.
6. **The rail can be steep.** On the worst seed, 20 % of the line to Valley floor is steeper than 6 %. See part 4.
7. **The start's own sub-biome is not fixed.** It is Open slopes on 10 seeds, Valley floor on 5 and Low ridges on 5.
8. **Borders between tiers can still be straight,** up to 540 m, and 760 m on seed 8. They follow the walk and the height. I did not bend them, because that would break the tier rule.
9. **Tier steps, names, distances and sizes are my choices.** None is decided. No resource or enemy is given to any sub-biome yet.

## 1. The tier base

A tier needs both the walk and the height. The steps are not decided. They are the same as at 8 km. The tiers have not changed since the last version.

| Tier | Rule | Seed 1 | 20 seeds |
|---|---|---|---|
| 1 | All the rest | 56.7 km² | 46.1 to 63.7 km² |
| 2 | 1.5 km on foot and 95 m up | 31.4 km² | 30.1 to 35.3 km² |
| 3 | 3 km and 191 m | 18.7 km² | 16.6 to 22.0 km² |
| 4 | 4.5 km and 286 m | 5.7 km² | 2.3 to 9.3 km² |

If the distance steps grow with the land, tier 4 gets much smaller.

## 2. The sub-biomes and their rules

The land is cut into areas about 480 m wide with bent borders. "Low" and "high" are against the mean of the land 1 km round it. The seed moves each share by up to 30 % before they are made to fit.

**Borders:** noise bends every border. Where one still runs straight for more than 190 m, its middle is pushed about 28 m aside. "Straight" means it stays within 10 m of a line between two points. The longest straight run on 20 seeds is now 189 m. On seed 1 it was 309 m in the last version.

| Sub-biome | Rule | Patches, seed 1 | Fewest | Middle | Most | Fewest of 28 ha or more | Land, middle seed | Common patch, across |
|---|---|---|---|---|---|---|---|---|
| Valley floor | Tier 1, near, low | 32 | **21** | 28 | 33 | 11 | 9.8 km² | 810 m |
| Open slopes | Tier 1, near, between | 27 | **18** | 25 | 30 | 8 | 8.6 km² | 790 m |
| Low ridges | Tier 1, near, high | 14 | **11** | 17 | 24 | 8 | 6.6 km² | 830 m |
| Far valleys | Tier 1, 4.5 km or more on foot, low | 21 | **13** | 18 | 26 | 5 | 8.1 km² | 890 m |
| Far hills | Tier 1, 4.5 km or more on foot, high | 21 | **13** | 20.5 | 33 | 6 | 7.8 km² | 850 m |
| Storm coast | Tier 1, areas within 450 m of the land's edge | 1 | **1** | 1 | 2 | 1 | 16.0 km² | the whole ring |
| Mountain foot | Tier 2, within 2.3 km of the top, gentler half | 7 | **4** | 6 | 8 | 1 | 2.4 km² | 930 m |
| Broken foot | Tier 2, within 2.3 km of the top, steeper half | 8 | **4** | 7 | 9 | 1 | 2.7 km² | 890 m |
| Upper valleys | Tier 2, elsewhere, low | 47 | **39** | 47 | 58 | 12 | 12.7 km² | 710 m |
| High ridges | Tier 2, elsewhere, high | 41 | **41** | 54.5 | 63 | 16 | 14.5 km² | 720 m |
| High basins | Tier 3, gentler half | 30 | **24** | 32 | 49 | 7 | 9.0 km² | 770 m |
| High walls | Tier 3, steeper half | 38 | **24** | 30 | 38 | 9 | 9.6 km² | 800 m |
| High shelves | Tier 4, gentler half | 9 | **2** | 6 | 12 | 1 | 2.1 km² | 820 m |
| Dark crown | Tier 4, steeper half | 10 | **6** | 11 | 18 | 0 | 2.3 km² | 700 m |

- **Against big patches:** an area that would make a patch larger than 64 ha takes its next best sub-biome, where one fits. It does not always fit. Over 20 seeds, 6 patches are wider than 1.5 km. The largest is 1.76 km. Storm coast is not in this count.
- "28 ha" is a round patch 600 m across. "Common patch" means half of that ground lies in patches this big or bigger.
- **Same difficulty, different resources:** the three near ones in tier 1, the four in tier 2, the two in tier 3, and the two in tier 4.
- **Harder part of tier 1:** Far valleys and Far hills. Storm coast is on its own.

![Six more seeds](six_seeds.png)

## 3. One boss patch in each tier

The heart is the deepest spot of the boss's own biome inside the allowed walk. Bosses 3 and 4 stand within 3 km of the top on all 20 seeds.

| Boss | Biome | Walk allowed | Walk, seed 1 | Height, seed 1 | Walk, 20 seeds | Border at least this far from the heart |
|---|---|---|---|---|---|---|
| 1 | Valley floor | 0.8 to 1.3 km | 1.0 km | 22 m | 0.8 to 1.3 km | 147 m |
| 2 | High ridges | 1.5 times boss 1, and 1.9 km or more | 1.9 km | 166 m | 1.9 to 2.4 km | 140 m |
| 3 | High basins | 1.5 times boss 2, and 3.2 km or more | 3.6 km | 317 m | 3.2 to 4.1 km | 149 m |
| 4 | High shelves | 1.5 times boss 3, and 5 km or more | 6.1 km | 350 m | 5.1 to 7.4 km | 132 m |

- **The 1.5 times holds for every step on all 20 seeds.** The smallest extra walk is 639 m from boss 1 to 2, 1.2 km from 2 to 3, and 1.8 km from 3 to 4.
- The numbers in km are my choice. The 1.5 is the Lead's rule.
- He can reach all four on foot, on all 20 seeds.

## 4. Tier 1 outposts and rail, a rough sketch

![Rail sketch](rail_seed1.png)

From the start to a near patch of each sub-biome that is 600 m across or more:

| Outpost in | Straight, seed 1 | Rail, seed 1 | Height against home | Climb on the way | Rail, 20 seeds | Steeper than 6 %, worst seed |
|---|---|---|---|---|---|---|
| Valley floor | 1.5 km | 3.2 km | +24 m | 71 m | 1.0 to 5.7 km | 20 % of the line |
| Open slopes | 0.8 km | 3.2 km | +81 m | 97 m | 1.1 to 7.8 km | 12 % |
| Low ridges | 1.0 km | 4.9 km | +163 m | 180 m | 0.9 to 5.9 km | 15 % |
| Far valleys | 4.1 km | 6.3 km | -7 m | 65 m | 5.0 to 8.7 km | 3 % |

- The line takes the cheapest way, where ground steeper than 6 % costs much more. The 6 % is my guess for a train.
- On seed 1 at most 3 % of a line is steeper than that.
- Rivers, bridges and snow are not counted.

No question for the director on this page.

Numbers: [numbers.json](numbers.json) (20 seeds), [seed1.json](seed1.json) (seed 1), [borders.json](borders.json) (straight runs). Tools: `tools/level/ld_gen8/biomes12.py`, `biomes12_draw.py`, `border_straight.py`.
