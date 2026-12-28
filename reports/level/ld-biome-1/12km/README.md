**Counted on the new 12 km land with the LD-GIANT-6 mountain, peak and dip (a changed copy in my tools, not the game's land), seeds 1 to 50.**

**Newer:** the boss places were built again on 26 Dec, see [LD-REBUILD-1](../../ld-rebuild-1/README.md). Places and rail below are the older ones.

# LD-BIOME-1 at 12 km: four tiers, 15 sub-biomes, eight boss places and the summit

Level Designer, 26 Dec 2026. A study in my tools. This is the eighth version at 12 km. The summit, the boss places and the crown are on [LD-GIANT-6](../../ld-giant-6/README.md).

**Answer: all 15 sub-biomes, all eight boss places and the summit are on 50 of 50 seeds.** Each sub-biome holds at least 1 km² and one patch as large as a circle 600 m across. Rail reaches all six sub-biomes of tier 1 at 6 % or less on all 50 seeds. With cuts and pylons of 8 m or less, it does so on 45 of 50.

![Seed 1](map_seed1.png)

**New in this version:** the last crown is back, with its peak and dip, because the director chose it. The boss places must now be walkable. All 50 seeds were built and counted again.

**New in the seventh version:** the tier borders were repaired. The Checker found that my test for curved borders fitted the wrong circle. It let curved runs of 493 to 767 m through. While I fixed it, I found that the quick first step of the test was wrong too. Both are mended, and all 50 seeds were built again.

**New in the sixth version:**

- Tier 4 has a third sub-biome, **Bare tops**. "Dark crown" is now **Black walls**.
- The summit is outside the tiers.
- The old boss patches are gone. The eight boss places took over.
- The rail may use cuts and pylons of 8 m.

## Weak points first

1. **Patches over my limit of 64 ha are still there:** 80 on 50 seeds, 1.6 a seed. Most are in the far part of tier 1, 173 ha at worst. Tier 4 has none. **This count leaves out Storm coast,** which has one patch of 747 ha or more on every seed.
2. **Three small sub-biomes near home repeat for kilometres** in tier 1. I did not touch that, because it waits for the director.
3. **On five seeds the rail needs more than 8 m:** 7, 38, 46, 47 and 50. The worst is 11.9 m.
4. **22 of the 300 rail lines turn back on themselves.** They turn by more than 135° within 400 m, 155° at worst. That is on 12 seeds.
5. **The guarantee needs enough ground in the tier.** If a tier were too small, the tool says so and that land must not be used. It did not happen on 50 seeds.
6. **Storm coast is one ring round the whole land,** about a quarter to a third of tier 1. It looks the same all the way round.
7. **The start's own sub-biome is not fixed.** It is Valley floor on 21 seeds, Open slopes on 17 and Low ridges on 12.
8. **Tier steps, names, distances and sizes are my choices.** No resource or enemy is given to any sub-biome yet.

## 1. The guarantee

- **The minimum for each sub-biome:** 1 km² of land, and one patch of 28 ha or more. 28 ha is a circle 600 m across. Both numbers are my choice.
- **The rule:** if a sub-biome is short, it takes whole areas from its own tier. It takes the areas that fit it best, next to its largest patch first. It never takes one that would leave the giver short.
- **On 50 seeds the rule had to step in twice:** for Mountain foot on seed 32, and for Broken foot on seed 38.
- **So I tested the rule itself.** On seeds 1, 14, 20 and 35 I erased each sub-biome in turn, 60 tests. Every time the rule brought it back to the minimum, no other fell short, and no tier changed. This tests the rule alone. The finished maps of all 50 seeds were counted separately, and they hold the minimum too.
- **The boss places and the summit are cut out first.** Their ground does not count for any sub-biome.
- **No border between tiers is straight or evenly curved for 390 m or more,** on 50 of 50 seeds. The longest straight run is 353 m.
- **How it is measured:** a piece is "evenly curved" if all of it lies within 10 m of one circle. The circle may have any radius of 300 m or more. The test takes the circle that fits closest. A tighter bend is not counted.
- **No border between two sub-biomes is straight for more than 189 m.** The edge of the summit is longer, up to 314 m. **Counted again on 26 Dec, on the newer maps of `ld-rebuild-2`:** on 41 of 50 seeds one run is over 190 m, the longest 285 m. On 9 of those seeds the count gives the run to the sub-biome beside the summit, so the first sentence is no longer true there.

## 2. The tier base

A tier needs both the walk and the height. The steps are not decided, and they are the same as before. The summit is not in the table. The boss places are counted in their tiers.

| Tier | Rule | Seed 1 | 50 seeds |
|---|---|---|---|
| 1 | All the rest | 56.2 km² | 44.6 to 61.0 km² |
| 2 | 1.5 km on foot and 95 m up | 27.1 km² | 24.0 to 32.9 km² |
| 3 | 3 km and 191 m | 15.3 km² | 13.4 to 20.0 km² |
| 4 | 4.5 km and 286 m, and the ground round the summit | 13.8 km² | 10.5 to 16.4 km² |

## 3. The sub-biomes

The land is cut into areas about 480 m wide with bent borders. Areas are cut again along the land so that patches stay small. "Low" and "high" are against the mean of the land 1 km round it. The seed moves each share by up to 30 % before they are made to fit.

| Sub-biome | Rule | Patches, seed 1 | Patches, 50 seeds | Land, middle seed | Least land, 50 seeds | Smallest "largest patch" | Common patch, across |
|---|---|---|---|---|---|---|---|
| Valley floor | Tier 1, near, low | 35 | 24 to 37 | 9.2 km² | **7.1 km²** | **50 ha** | 730 m |
| Open slopes | Tier 1, near, between | 28 | 20 to 37 | 8.4 km² | **6.0 km²** | **53 ha** | 760 m |
| Low ridges | Tier 1, near, high | 19 | 14 to 29 | 6.7 km² | **5.1 km²** | **52 ha** | 780 m |
| Far valleys | Tier 1, 4.5 km or more on foot, low | 21 | 14 to 32 | 7.6 km² | **5.3 km²** | **54 ha** | 780 m |
| Far hills | Tier 1, 4.5 km or more on foot, high | 25 | 16 to 34 | 6.9 km² | **4.8 km²** | **54 ha** | 770 m |
| Storm coast | Tier 1, areas within 450 m of the land's edge | 1 | 1 to 2 | 16.0 km² | **14.5 km²** | **747 ha** | the whole ring |
| Mountain foot | Tier 2, within 2.3 km of the top, gentler half | 6 | 2 to 8 | 2.0 km² | **1.1 km²** | **46 ha** | 800 m |
| Upper valleys | Tier 2, elsewhere, low | 45 | 37 to 57 | 11.3 km² | **9.5 km²** | **54 ha** | 670 m |
| High ridges | Tier 2, elsewhere, high | 54 | 42 to 64 | 12.9 km² | **11.2 km²** | **50 ha** | 670 m |
| Broken foot | Tier 2, within 2.3 km of the top, steeper half | 5 | 3 to 7 | 1.9 km² | **1.2 km²** | **38 ha** | 820 m |
| High basins | Tier 3, gentler half | 28 | 22 to 45 | 7.2 km² | **5.0 km²** | **53 ha** | 680 m |
| High walls | Tier 3, steeper half | 32 | 21 to 37 | 8.5 km² | **6.2 km²** | **52 ha** | 740 m |
| High shelves | Tier 4, lower ground, gentler part | 10 | 7 to 15 | 2.9 km² | **2.2 km²** | **43 ha** | 760 m |
| Black walls | Tier 4, lower ground, steeper part | 13 | 8 to 20 | 3.7 km² | **2.6 km²** | **42 ha** | 710 m |
| Bare tops | Tier 4, the highest ground against the land round it | 19 | 13 to 25 | 6.1 km² | **5.1 km²** | **49 ha** | 780 m |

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
| A | Valley floor | 2.0 km | **0.6 km** (31 %) | **0.7 km** (37 %) | 0.7 km | 7.9 m | 7.9 m |
| B | Open slopes | 1.2 km | **0.2 km** (18 %) | **0.3 km** (26 %) | 0.7 km | 7.2 m | 7.2 m |
| C | Low ridges | 1.5 km | **0.6 km** (39 %) | **0.7 km** (45 %) | 0.2 km | 7.9 m | 7.9 m |
| D | Far valleys | 5.7 km | **0.7 km** (12 %) | **0.8 km** (14 %) | 4.2 km | 7.9 m | 7.9 m |
| E | Far hills | 5.5 km | **0.8 km** (14 %) | **0.9 km** (17 %) | 3.8 km | 7.9 m | 7.9 m |
| F | Storm coast | 6.6 km | **0.6 km** (9 %) | **0.7 km** (10 %) | 5.3 km | 7.9 m | 7.9 m |

"On the ground" means within half a metre of it. My tool puts the line midway, so the deepest cut and the highest pylon come out equal. A monorail could stand higher and dig less. That choice is open.

**50 seeds:**

| Outpost in | Rail | In a cut, middle seed | On pylons, middle seed | Deepest cut or highest pylon, middle seed | Worst seed | Seeds over 8 m |
|---|---|---|---|---|---|---|
| Valley floor | 0.8 to 4.0 km | 10 % | 24 % | 3.7 m | **10.9 m** | 2 |
| Open slopes | 0.9 to 4.1 km | 13 % | 25 % | 4.9 m | **10.9 m** | 3 |
| Low ridges | 0.8 to 4.2 km | 16 % | 33 % | 5.5 m | **11.9 m** | 5 |
| Far valleys | 4.7 to 7.4 km | 5 % | 10 % | 5.4 m | **11.3 m** | 3 |
| Far hills | 4.8 to 8.4 km | 6 % | 13 % | 6.2 m | **11.3 m** | 3 |
| Storm coast | 4.9 to 8.5 km | 4 % | 7 % | 3.7 m | **11.3 m** | 3 |

- **No part is steeper than 6 %** on all 300 lines, and no line comes back to itself.
- **281 of 300 lines stay within 8 m.** The other 19 are on seeds 7, 38, 46, 47 and 50.
- **22 of 300 lines turn back:** more than 135° within 400 m. A 2, B 3, C 4, D 5, E 3, F 5. A train can drive it, but it looks odd, and a longer cut would remove it.
- **The lines are shorter now but use more cuts and pylons.** The rule takes the shortest line within 8 m.
- A line can only turn by 27° at each step. A curve of 62 m or wider fits in every corner.

**What this does not count:** rivers, bridges, snow, and how wide a cut must be. The 6 % and the 62 m are my guesses for a train.

No question on this page.

Numbers: [numbers.json](numbers.json) (50 seeds), [seed1.json](seed1.json), [borders.json](borders.json) (straight runs), [erase_test.json](erase_test.json) (the 60 tests), [rail_turns.json](rail_turns.json) (lines that turn back). Tools in `tools/level/ld_gen8`: `biomes12.py`, `eight.py`, `landform.py`, `biomes12_draw.py`, `biomes12_erase.py`, `border_straight.py`, `rail_turns.py`.
