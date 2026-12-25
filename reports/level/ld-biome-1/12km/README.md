**Counted on the new 12 km land with the LD-GIANT-6 mountain (a changed copy in my tools, not the game's land), seeds 1 to 50.**

# LD-BIOME-1 at 12 km: four tiers, 15 sub-biomes, eight boss places and the summit

Level Designer, 26 Dec 2026. A study in my tools. This is the seventh version at 12 km. The summit, the boss places and the lower saddle are on [LD-GIANT-6](../../ld-giant-6/README.md).

**Answer: all 15 sub-biomes, all eight boss places and the summit are on 50 of 50 seeds.** Each sub-biome holds at least 1 km² and one patch as large as a circle 600 m across. Rail reaches all six sub-biomes of tier 1 at 6 % or less on all 50 seeds. With cuts and pylons of 8 m or less, it does so on 47 of 50.

![Seed 1](map_seed1.png)

**New in this version:** the tier borders were repaired. The Checker found that my test for curved borders fitted the wrong circle. It let curved runs of 493 to 767 m through. While I fixed it, I found that the quick first step of the test was wrong too. Both are mended, and all 50 seeds were built again.

**New in the sixth version:**

- Tier 4 has a third sub-biome, **Bare tops**. "Dark crown" is now **Black walls**.
- The summit is outside the tiers.
- The old boss patches are gone. The eight boss places took over.
- The rail may use cuts and pylons of 8 m.

## Weak points first

1. **Patches over my limit of 64 ha are still there:** 82 on 50 seeds, 1.6 a seed. It was 10 a seed. Most are in the far part of tier 1, 161 ha at worst. Tier 4 has three left on 50 seeds, 114 ha at worst.
2. **Three small sub-biomes near home repeat for kilometres** in tier 1. I did not touch that, because it waits for the director.
3. **On three seeds the rail needs more than 8 m:** 38, 46 and 50. The worst is 11.3 m.
4. **29 of the 300 rail lines turn back on themselves.** They turn by more than 135° within 400 m, 155° at worst. That is on 16 seeds.
5. **The guarantee needs enough ground in the tier.** If a tier were too small, the tool says so and that land must not be used. It did not happen on 50 seeds.
6. **Storm coast is one ring round the whole land,** about a quarter to a third of tier 1. It looks the same all the way round.
7. **The start's own sub-biome is not fixed.** It is Valley floor on 22 seeds, Open slopes on 16 and Low ridges on 12.
8. **Tier steps, names, distances and sizes are my choices.** No resource or enemy is given to any sub-biome yet.

## 1. The guarantee

- **The minimum for each sub-biome:** 1 km² of land, and one patch of 28 ha or more. 28 ha is a circle 600 m across. Both numbers are my choice.
- **The rule:** if a sub-biome is short, it takes whole areas from its own tier. It takes the areas that fit it best, next to its largest patch first. It never takes one that would leave the giver short.
- **On 50 seeds the rule had to step in three times:** for Mountain foot on seed 32, and for Broken foot on seeds 20 and 38.
- **So I tested the rule itself.** On seeds 1, 14, 20 and 35 I erased each sub-biome in turn, 60 tests. Every time the rule brought it back to the minimum, no other fell short, and no tier changed. This tests the rule alone. The finished maps of all 50 seeds were counted separately, and they hold the minimum too.
- **The boss places and the summit are cut out first.** Their ground does not count for any sub-biome.
- **No border between tiers is straight or evenly curved for 390 m or more,** on 50 of 50 seeds. The longest straight run is 353 m.
- **How it is measured:** a piece is "evenly curved" if all of it lies within 10 m of one circle. The circle may have any radius of 300 m or more. The test takes the circle that fits closest. A tighter bend is not counted.
- **No border between two sub-biomes is straight for more than 189 m.** The edge of the summit is longer, up to 338 m.

## 2. The tier base

A tier needs both the walk and the height. The steps are not decided, and they are the same as before. The summit is not in the table. The boss places are counted in their tiers.

| Tier | Rule | Seed 1 | 50 seeds |
|---|---|---|---|
| 1 | All the rest | 56.2 km² | 44.6 to 61.1 km² |
| 2 | 1.5 km on foot and 95 m up | 27.2 km² | 24.0 to 32.9 km² |
| 3 | 3 km and 191 m | 15.2 km² | 13.2 to 20.3 km² |
| 4 | 4.5 km and 286 m, and the ground round the summit | 13.9 km² | 10.6 to 16.3 km² |

## 3. The sub-biomes

The land is cut into areas about 480 m wide with bent borders. Areas are cut again along the land so that patches stay small. "Low" and "high" are against the mean of the land 1 km round it. The seed moves each share by up to 30 % before they are made to fit.

| Sub-biome | Rule | Patches, seed 1 | Patches, 50 seeds | Land, middle seed | Least land, 50 seeds | Smallest "largest patch" | Common patch, across |
|---|---|---|---|---|---|---|---|
| Valley floor | Tier 1, near, low | 37 | 23 to 38 | 9.3 km² | **7.4 km²** | **49 ha** | 730 m |
| Open slopes | Tier 1, near, between | 27 | 19 to 36 | 8.7 km² | **6.0 km²** | **55 ha** | 760 m |
| Low ridges | Tier 1, near, high | 20 | 14 to 27 | 6.6 km² | **4.9 km²** | **51 ha** | 780 m |
| Far valleys | Tier 1, 4.5 km or more on foot, low | 22 | 16 to 32 | 7.8 km² | **5.2 km²** | **54 ha** | 780 m |
| Far hills | Tier 1, 4.5 km or more on foot, high | 25 | 17 to 32 | 7.2 km² | **5.1 km²** | **53 ha** | 770 m |
| Storm coast | Tier 1, areas within 450 m of the land's edge | 1 | 1 to 2 | 16.0 km² | **14.6 km²** | **748 ha** | the whole ring |
| Mountain foot | Tier 2, within 2.3 km of the top, gentler half | 4 | 2 to 8 | 2.0 km² | **1.2 km²** | **49 ha** | 800 m |
| Upper valleys | Tier 2, elsewhere, low | 46 | 38 to 56 | 11.1 km² | **9.6 km²** | **53 ha** | 670 m |
| High ridges | Tier 2, elsewhere, high | 55 | 43 to 65 | 12.7 km² | **11.4 km²** | **53 ha** | 670 m |
| Broken foot | Tier 2, within 2.3 km of the top, steeper half | 6 | 3 to 9 | 1.8 km² | **1.2 km²** | **42 ha** | 800 m |
| High basins | Tier 3, gentler half | 27 | 23 to 44 | 7.4 km² | **5.6 km²** | **52 ha** | 680 m |
| High walls | Tier 3, steeper half | 30 | 22 to 36 | 8.4 km² | **6.3 km²** | **56 ha** | 730 m |
| High shelves | Tier 4, lower ground, gentler part | 10 | 6 to 14 | 2.9 km² | **2.0 km²** | **46 ha** | 760 m |
| Black walls | Tier 4, lower ground, steeper part | 14 | 9 to 20 | 3.6 km² | **2.7 km²** | **43 ha** | 710 m |
| Bare tops | Tier 4, the highest ground against the land round it | 18 | 13 to 26 | 6.1 km² | **4.4 km²** | **53 ha** | 770 m |

- "Common patch" means half of that ground lies in patches this big or bigger.
- **Same difficulty, different resources:** the three near ones in tier 1, the four in tier 2, the two in tier 3, and the three in tier 4.
- **Harder part of tier 1:** Far valleys and Far hills. Storm coast is on its own.

![Six more seeds](six_seeds.png)

## 4. The boss places

They are on [their own page](../../ld-giant-6/README.md), with the walk to each, the rules and the views.

## 5. Tier 1 outposts and rail, a rough sketch

![Rail sketch](rail_seed1.png)

**The director's rail is a monorail.** So where the line runs over the ground, it stands on a row of pylons up to 8 m high. Only a cut digs into the ground. 8 m is the study limit.

**Seed 1, cut against pylon:**

| Line | Outpost in | Rail | In a cut | On pylons | On the ground | Deepest cut | Highest pylon |
|---|---|---|---|---|---|---|---|
| A | Valley floor | 2.0 km | **0.6 km** (32 %) | **0.8 km** (38 %) | 0.6 km | 7.8 m | 7.8 m |
| B | Open slopes | 1.3 km | **0.2 km** (19 %) | **0.4 km** (30 %) | 0.7 km | 7.2 m | 7.2 m |
| C | Low ridges | 1.6 km | **0.6 km** (39 %) | **0.7 km** (45 %) | 0.3 km | 7.8 m | 7.8 m |
| D | Far valleys | 5.7 km | **0.7 km** (12 %) | **0.8 km** (14 %) | 4.2 km | 7.8 m | 7.8 m |
| E | Far hills | 6.7 km | **0.1 km** (2 %) | **0.2 km** (3 %) | 6.4 km | 6.7 m | 6.7 m |
| F | Storm coast | 6.6 km | **0.6 km** (9 %) | **0.7 km** (10 %) | 5.3 km | 7.8 m | 7.8 m |

"On the ground" means within half a metre of it. My tool puts the line midway, so the deepest cut and the highest pylon come out equal. A monorail could stand higher and dig less. That choice is open.

**50 seeds:**

| Outpost in | Rail | In a cut, middle seed | On pylons, middle seed | Deepest cut or highest pylon, middle seed | Worst seed | Seeds over 8 m |
|---|---|---|---|---|---|---|
| Valley floor | 0.8 to 4.3 km | 11 % | 25 % | 4.9 m | **10.9 m** | 2 |
| Open slopes | 1.0 to 4.1 km | 15 % | 30 % | 5.4 m | **11.3 m** | 3 |
| Low ridges | 0.8 to 4.0 km | 15 % | 30 % | 5.4 m | **11.3 m** | 3 |
| Far valleys | 4.5 to 7.4 km | 5 % | 9 % | 5.2 m | **11.3 m** | 3 |
| Far hills | 4.7 to 7.1 km | 6 % | 11 % | 6.2 m | **11.3 m** | 3 |
| Storm coast | 4.9 to 8.5 km | 4 % | 8 % | 4.4 m | **11.3 m** | 3 |

- **No part is steeper than 6 %** on all 300 lines, and no line comes back to itself.
- **283 of 300 lines stay within 8 m.** The other 17 are on seeds 38, 46 and 50.
- **29 of 300 lines turn back:** more than 135° within 400 m. A 4, B 2, C 6, D 4, E 8, F 5. A train can drive it, but it looks odd, and a longer cut would remove it.
- **The lines are shorter now but use more cuts and pylons.** The rule takes the shortest line within 8 m.
- A line can only turn by 27° at each step. A curve of 62 m or wider fits in every corner.

**What this does not count:** rivers, bridges, snow, and how wide a cut must be. The 6 % and the 62 m are my guesses for a train.

No question on this page.

Numbers: [numbers.json](numbers.json) (50 seeds), [seed1.json](seed1.json), [borders.json](borders.json) (straight runs), [erase_test.json](erase_test.json) (the 60 tests), [rail_turns.json](rail_turns.json) (lines that turn back). Tools in `tools/level/ld_gen8`: `biomes12.py`, `eight.py`, `landform.py`, `biomes12_draw.py`, `biomes12_erase.py`, `border_straight.py`, `rail_turns.py`.
