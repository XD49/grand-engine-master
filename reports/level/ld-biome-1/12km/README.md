**Counted on the new 12 km land with the LD-GIANT-4 mountain (a changed copy in my tools, not the game's land), seeds 1 to 50.**

# LD-BIOME-1 at 12 km: four tiers with sub-biomes

Level Designer, 25 Dec 2026. A study in my tools. This is the fourth version at 12 km. The mountain is the one from [LD-GIANT-4](../../ld-giant-4/README.md).

**Answer: a rule now secures all 14 sub-biomes, and 50 of 50 seeds have them.** Each one holds at least 1 km² and one patch as large as a circle 600 m across. No rail line to tier 1 is steeper than 6 % on any of the 50 seeds.

**Decided by the director:** he meets the bosses in order of distance, and the outer rim is its own sub-biome, Storm coast. Both are drawn here.

![Seed 1](map_seed1.png)

## Corrected: the borders

**My last version said no border inside a tier is straight for more than 200 m. That was wrong.** The Checker found it. My measure ended a run at the first small step in the border. With a correct measure, that version had straight runs of 277 to 402 m on its 20 seeds.

I repaired the measure and ran the bending again with it. **The longest straight run inside a tier is now 189 m on 50 seeds.** "Straight" means the border stays within 10 m of a line between two points.

## Weak points first

1. **The top of the mountain is in tier 3 on all 50 seeds.** It is under 4.5 km on foot. On 17 seeds it even lies in High basins, the gentler half. So the tower stands in a lower tier than boss 4. The Checker has asked the Lead if that is fine.
2. **Patches are still larger than the 600 m target.** I set a limit of 64 ha, a circle about 900 m across. It is passed about 36 times on each seed, without Storm coast. Areas with the same rule touch and join. The largest are in tier 4, up to 2.2 km across.
3. **Borders between tiers can still be straight,** for 572 m on the middle seed and 851 m on the worst (seed 8). I did not bend them, because that would break the tier rule.
4. **Some tier borders make a visible arc round home.** You can see it on seeds 3 and 5 below. It is the 1.5 km walk line of tier 2.
5. **The guarantee needs enough ground in the tier.** If a tier were too small for its sub-biomes, the rule could not help. The tool then says so, and that land must not be used. It did not happen on 50 seeds.
6. **Boss 2 and boss 3 often stand where their walk limit begins:** within 250 m of it on 22 and 24 of 50 seeds. So their order comes from my limits. Boss 4 can be a very long walk: 5.2 to 8.6 km.
7. **Storm coast is one ring round the whole land,** 25 to 34 % of tier 1. It has no parts yet.
8. **The start's own sub-biome is not fixed.** It is Open slopes on 19 seeds, Valley floor on 18 and Low ridges on 13.
9. **Tier steps, names, distances and sizes are my choices.** None is decided. No resource or enemy is given to any sub-biome yet.

## 1. The guarantee

- **The minimum for each sub-biome:** 1 km² of land, and one patch of 28 ha or more. 28 ha is a circle 600 m across. Both numbers are my choice.
- **The rule:** if a sub-biome is short, it takes whole areas from its own tier. It takes the areas that fit it best, next to its largest patch first. It never takes one that would leave the giver short.
- **On 50 seeds the rule had to step in once:** for Broken foot on seed 20. The wider mountain does most of the work.
- **So I tested the rule itself.** On seeds 1, 14, 20 and 35 I erased each sub-biome in turn, 56 tests. Every time the rule brought it back to the minimum, no other fell short, and no tier changed.

**Corrected:** the last version said that seven of the 14 "cannot be missing" because they are shared out by rank. That was not shown. Far valleys, Far hills, Upper valleys and High ridges also depend on limits in metres. Now the rule above covers all 14.

## 2. The tier base

A tier needs both the walk and the height. The steps are not decided, and they are the same as before. The mountain has changed, so the sizes have too.

| Tier | Rule | Seed 1 | 50 seeds |
|---|---|---|---|
| 1 | All the rest | 56.5 km² | 44.6 to 61.1 km² |
| 2 | 1.5 km on foot and 95 m up | 26.8 km² | 23.9 to 32.8 km² |
| 3 | 3 km and 191 m | 15.8 km² | 14.1 to 21.5 km² |
| 4 | 4.5 km and 286 m | 13.5 km² | 10.1 to 15.6 km² |

## 3. The sub-biomes

The land is cut into areas about 480 m wide with bent borders. "Low" and "high" are against the mean of the land 1 km round it. The seed moves each share by up to 30 % before they are made to fit.

| Sub-biome | Rule | Patches, seed 1 | Patches, 50 seeds | Land, middle seed | Least land, 50 seeds | Smallest "largest patch" | Common patch, across |
|---|---|---|---|---|---|---|---|
| Valley floor | Tier 1, near, low | 30 | 19 to 33 | 9.2 km² | **6.8 km²** | **65 ha** | 800 m |
| Open slopes | Tier 1, near, between | 27 | 17 to 38 | 8.3 km² | **5.9 km²** | **61 ha** | 800 m |
| Low ridges | Tier 1, near, high | 17 | 12 to 24 | 6.8 km² | **5.0 km²** | **55 ha** | 820 m |
| Far valleys | Tier 1, 4.5 km or more on foot, low | 17 | 11 to 25 | 7.9 km² | **5.7 km²** | **81 ha** | 870 m |
| Far hills | Tier 1, 4.5 km or more on foot, high | 21 | 12 to 27 | 6.7 km² | **4.9 km²** | **66 ha** | 850 m |
| Storm coast | Tier 1, areas within 450 m of the land's edge | 1 | 1 to 2 | 16.1 km² | **14.6 km²** | **824 ha** | the whole ring |
| Mountain foot | Tier 2, within 2.3 km of the top, gentler half | 5 | 2 to 7 | 2.0 km² | **1.2 km²** | **51 ha** | 1010 m |
| Broken foot | Tier 2, within 2.3 km of the top, steeper half | 4 | 2 to 8 | 2.0 km² | **1.2 km²** | **55 ha** | 940 m |
| Upper valleys | Tier 2, elsewhere, low | 36 | 28 to 53 | 11.5 km² | **9.4 km²** | **74 ha** | 750 m |
| High ridges | Tier 2, elsewhere, high | 45 | 39 to 60 | 12.8 km² | **11.3 km²** | **67 ha** | 700 m |
| High basins | Tier 3, gentler half | 27 | 18 to 38 | 7.9 km² | **6.1 km²** | **64 ha** | 760 m |
| High walls | Tier 3, steeper half | 30 | 17 to 34 | 8.8 km² | **6.9 km²** | **69 ha** | 850 m |
| High shelves | Tier 4, gentler half | 6 | 4 to 13 | 5.5 km² | **4.2 km²** | **137 ha** | 1370 m |
| Dark crown | Tier 4, steeper half | 12 | 7 to 16 | 7.0 km² | **5.6 km²** | **118 ha** | 1250 m |

- "Common patch" means half of that ground lies in patches this big or bigger.
- **Same difficulty, different resources:** the three near ones in tier 1, the four in tier 2, the two in tier 3, and the two in tier 4.
- **Harder part of tier 1:** Far valleys and Far hills. Storm coast is on its own.

![Six more seeds](six_seeds.png)

## 4. One boss patch in each tier

The heart is the deepest spot of the boss's own sub-biome inside the allowed walk.

| Boss | Sub-biome | Walk allowed | Walk, seed 1 | Height, seed 1 | Walk, 50 seeds | Border at least this far from the heart |
|---|---|---|---|---|---|---|
| 1 | Valley floor | 0.8 to 1.3 km | 1.1 km | 81 m | 0.8 to 1.3 km | 158 m |
| 2 | High ridges | 1.5 times boss 1, and 1.9 km or more | 1.9 km | 196 m | 1.9 to 2.4 km | 129 m |
| 3 | High basins | 1.5 times boss 2, and 3.2 km or more | 3.3 km | 320 m | 3.2 to 4.2 km | 140 m |
| 4 | High shelves | 1.5 times boss 3, and 5 km or more | 6.4 km | 393 m | 5.2 to 8.6 km | 208 m |

- Every boss is at least 1.5 times as far to walk as the one before, on all 50 seeds. The 1.5 is the Lead's rule. The numbers in km are my choice.
- The smallest extra walk is 652 m from boss 1 to 2, 1.1 km from 2 to 3, and 1.8 km from 3 to 4.
- He can reach all four on foot, on all 50 seeds.

## 5. Tier 1 outposts and rail, a rough sketch

![Rail sketch](rail_seed1.png)

From the start to a near patch of each sub-biome that is 600 m across or more:

| Outpost in | Straight, seed 1 | Rail, seed 1 | Height against home | Deepest cut or bank, seed 1 | Rail, 50 seeds | Steepest part, 50 seeds | Deepest cut or bank, 50 seeds |
|---|---|---|---|---|---|---|---|
| Valley floor | 1.1 km | 2.2 km | +6 m | 1.9 m | 0.9 to 3.1 km | **6 %** | 4.0 m |
| Open slopes | 1.0 km | 2.9 km | +15 m | 1.9 m | 1.1 to 3.7 km | **6 %** | 4.0 m |
| Low ridges | 0.7 km | 2.4 km | +26 m | 1.9 m | 1.3 to 3.7 km | **6 %** | 4.0 m |
| Far valleys | 4.8 km | 5.4 km | -84 m | 1.9 m | 4.8 to 7.1 km | **6 %** | 4.0 m |

**What the 6 % costs:**

- **The rail may leave the ground.** It needs a cut into the ground or a bank under it, 4 m at most. On 20 seeds the most is 3.4 m. On the worst line 12 % of the way is more than 2 m off the ground.
- **The outpost may not be in the nearest patch.** The rule looks at the eight nearest patches and takes the shortest line that needs no more than 4 m.
- If the player may not cut or fill ground, 6 % does not hold everywhere.
- The 6 % and the 4 m are my guesses for a train. Rivers, bridges, snow and tight curves are not counted.

No question for the director on this page.

Numbers: [numbers.json](numbers.json) (50 seeds), [seed1.json](seed1.json), [borders.json](borders.json) (straight runs), [erase_test.json](erase_test.json) (the 56 tests). Tools in `tools/level/ld_gen8`: `biomes12.py`, `biomes12_draw.py`, `biomes12_erase.py`, `border_straight.py`.
