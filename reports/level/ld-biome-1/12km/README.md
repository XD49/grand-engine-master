**Counted on the new 12 km land with the LD-GIANT-5 mountain (a changed copy in my tools, not the game's land), seeds 1 to 50.**

# LD-BIOME-1 at 12 km: four tiers with sub-biomes

Level Designer, 25 Dec 2026. A study in my tools. This is the fifth version at 12 km. The mountain and the tier borders are from [LD-GIANT-5](../../ld-giant-5/README.md).

**Answer: all 14 sub-biomes are on 50 of 50 seeds.** Each one holds at least 1 km² and one patch as large as a circle 600 m across. Rail reaches all six sub-biomes of tier 1 at 6 % or less on all 50 seeds. **But it needs deeper cuts and banks than I said before: 8 m on most lines that need work, 12.6 m at worst.**

**Decided by the director:** he meets the bosses in order of distance, and the outer rim is its own sub-biome, Storm coast. Both are drawn here.

![Seed 1](map_seed1.png)

## Corrected: two claims from the last version

**Both were wrong, and the Checker found both.**

1. **"No border inside a tier is straight for more than 189 m."** My measure began a run only at every second point. The Checker counted 196 to 308 m on those lands. I repaired the measure and bent the borders again. **The longest is now 189 m, with every point as a start.** A second search, written apart from the first, gives 189 m too on the 18 seeds I ran it on.
2. **"No rail is steeper than 6 %, with cuts of 4 m at most."** My lines reached that by zigzags that no train can follow. My picture hid them. I built the rail again with real curves. See part 5.

## Weak points first

1. **Tier 4 still has patches far over my limit of 64 ha,** 518 ha at worst. In the other tiers 3.7 a seed are left, 161 ha at most. LD-GIANT-5 asks for a third sub-biome in tier 4.
2. **The rail needs deep cuts or banks on many seeds.** Only 19 of 50 seeds stay within 4 m on all six lines.
3. **The guarantee needs enough ground in the tier.** If a tier were too small for its sub-biomes, the rule could not help. The tool then says so, and that land must not be used. It did not happen on 50 seeds.
4. **Boss 2 and boss 3 often stand where their walk limit begins:** within 250 m of it on 17 and 8 of 50 seeds. So their order comes from my limits. Boss 4 can be a very long walk: 5.0 to 8.6 km.
5. **Storm coast is one ring round the whole land,** about a quarter to a third of tier 1. It is cut into numbered places, but they all look the same.
6. **The start's own sub-biome is not fixed.** It is Low ridges on 19 seeds, Valley floor on 17 and Open slopes on 14.
7. **Tier steps, names, distances and sizes are my choices.** None is decided. No resource or enemy is given to any sub-biome yet.

## 1. The guarantee

- **The minimum for each sub-biome:** 1 km² of land, and one patch of 28 ha or more. 28 ha is a circle 600 m across. Both numbers are my choice.
- **The rule:** if a sub-biome is short, it takes whole areas from its own tier. It takes the areas that fit it best, next to its largest patch first. It never takes one that would leave the giver short.
- **On 50 seeds the rule had to step in twice:** for Mountain foot on seed 32 and Broken foot on seed 38. The wider mountain does most of the work.
- **So I tested the rule itself.** On seeds 1, 14, 20 and 35 I erased each sub-biome in turn, 56 tests. Every time the rule brought it back to the minimum, no other fell short, and no tier changed. This tests the rule alone, before patches are split. The finished maps of all 50 seeds were counted separately and hold the minimum.

**Corrected:** the last version said that seven of the 14 "cannot be missing" because they are shared out by rank. That was not shown. Far valleys, Far hills, Upper valleys and High ridges also depend on limits in metres. Now the rule above covers all 14.

## 2. The tier base

A tier needs both the walk and the height. The steps are not decided, and they are the same as before. Two things are new: the crown is always tier 4, and the borders follow ridge and valley lines.

| Tier | Rule | Seed 1 | 50 seeds |
|---|---|---|---|
| 1 | All the rest | 56.2 km² | 45.0 to 61.0 km² |
| 2 | 1.5 km on foot and 95 m up | 27.2 km² | 24.0 to 33.0 km² |
| 3 | 3 km and 191 m | 15.3 km² | 13.4 to 20.3 km² |
| 4 | 4.5 km and 286 m, and the crown | 13.9 km² | 10.6 to 16.4 km² |

## 3. The sub-biomes

The land is cut into areas about 480 m wide with bent borders. Areas are cut again along the land so that patches stay small. "Low" and "high" are against the mean of the land 1 km round it. The seed moves each share by up to 30 % before they are made to fit.

| Sub-biome | Rule | Patches, seed 1 | Patches, 50 seeds | Land, middle seed | Least land, 50 seeds | Smallest "largest patch" | Common patch, across |
|---|---|---|---|---|---|---|---|
| Valley floor | Tier 1, near, low | 35 | 22 to 35 | 9.5 km² | **7.1 km²** | **55 ha** | 750 m |
| Open slopes | Tier 1, near, between | 29 | 19 to 35 | 8.6 km² | **5.7 km²** | **55 ha** | 780 m |
| Low ridges | Tier 1, near, high | 19 | 13 to 27 | 6.7 km² | **5.1 km²** | **54 ha** | 790 m |
| Far valleys | Tier 1, 4.5 km or more on foot, low | 22 | 14 to 30 | 8.1 km² | **5.6 km²** | **56 ha** | 800 m |
| Far hills | Tier 1, 4.5 km or more on foot, high | 23 | 15 to 31 | 6.8 km² | **4.9 km²** | **58 ha** | 790 m |
| Storm coast | Tier 1, areas within 450 m of the land's edge | 1 | 1 to 2 | 16.1 km² | **14.6 km²** | **824 ha** | the whole ring |
| Mountain foot | Tier 2, within 2.3 km of the top, gentler half | 4 | 1 to 8 | 2.0 km² | **1.1 km²** | **49 ha** | 840 m |
| Broken foot | Tier 2, within 2.3 km of the top, steeper half | 7 | 3 to 8 | 2.0 km² | **1.1 km²** | **46 ha** | 840 m |
| Upper valleys | Tier 2, elsewhere, low | 42 | 34 to 56 | 11.2 km² | **9.6 km²** | **54 ha** | 690 m |
| High ridges | Tier 2, elsewhere, high | 48 | 43 to 65 | 12.8 km² | **11.3 km²** | **54 ha** | 670 m |
| High basins | Tier 3, gentler half | 28 | 21 to 45 | 7.4 km² | **5.6 km²** | **57 ha** | 720 m |
| High walls | Tier 3, steeper half | 29 | 20 to 35 | 8.6 km² | **6.7 km²** | **56 ha** | 760 m |
| High shelves | Tier 4, gentler half | 13 | 8 to 17 | 5.8 km² | **4.5 km²** | **62 ha** | 900 m |
| Dark crown | Tier 4, steeper half | 16 | 10 to 21 | 7.0 km² | **5.5 km²** | **63 ha** | 890 m |

- "Common patch" means half of that ground lies in patches this big or bigger.
- **Same difficulty, different resources:** the three near ones in tier 1, the four in tier 2, the two in tier 3, and the two in tier 4.
- **Harder part of tier 1:** Far valleys and Far hills. Storm coast is on its own.

![Six more seeds](six_seeds.png)

## 4. One boss patch in each tier

The heart is the deepest spot of the boss's own sub-biome inside the allowed walk.

| Boss | Sub-biome | Walk allowed | Walk, seed 1 | Height, seed 1 | Walk, 50 seeds | Border at least this far from the heart |
|---|---|---|---|---|---|---|
| 1 | Valley floor | 0.8 to 1.3 km | 1.0 km | 19 m | 0.8 to 1.3 km | 118 m |
| 2 | High ridges | 1.5 times boss 1, and 1.9 km or more | 2.1 km | 280 m | 1.9 to 2.4 km | 150 m |
| 3 | High basins | 1.5 times boss 2, and 3.2 km or more | 3.8 km | 300 m | 3.2 to 4.2 km | 132 m |
| 4 | High shelves | 1.5 times boss 3, and 5 km or more | 7.2 km | 338 m | 5.0 to 8.6 km | 180 m |

- Every boss is at least 1.5 times as far to walk as the one before, on all 50 seeds. The 1.5 is the Lead's rule. The numbers in km are my choice.
- The smallest extra walk is 676 m from boss 1 to 2, 1.2 km from 2 to 3, and 1.8 km from 3 to 4.
- He can reach all four on foot, on all 50 seeds.

## 5. Tier 1 outposts and rail, a rough sketch

![Rail sketch](rail_seed1.png)

From the start to a near patch of each sub-biome. The steepest part is 6 % on all 300 lines.

| Outpost in | Straight, seed 1 | Rail, seed 1 | Height against home | Deepest cut or bank, seed 1 | Rail, 50 seeds | Deepest cut or bank, middle seed | Worst seed | Seeds over 4 m |
|---|---|---|---|---|---|---|---|---|
| Valley floor | 1.7 km | 2.0 km | -17 m | 7.8 m | 0.9 to 4.1 km | 3.2 m | **11.3 m** | 19 |
| Open slopes | 1.1 km | 1.3 km | -11 m | 7.2 m | 0.9 to 4.0 km | 3.3 m | **10.9 m** | 18 |
| Low ridges | 1.4 km | 1.6 km | -14 m | 7.8 m | 0.9 to 5.4 km | 4.3 m | **12.6 m** | 29 |
| Far valleys | 4.2 km | 5.7 km | level | 7.8 m | 4.8 to 8.1 km | 3.4 m | **11.3 m** | 20 |
| Far hills | 5.3 km | 5.9 km | -78 m | 7.8 m | 4.5 to 9.1 km | 3.6 m | **11.3 m** | 22 |
| Storm coast | 6.0 km | 6.6 km | -78 m | 7.8 m | 4.9 to 8.5 km | 3.5 m | **11.3 m** | 20 |

**How the lines are built now:**

- **They have real curves.** A line can only turn by 27° at each step, and a curve of 62 m or wider fits in every corner. No line comes back to itself.
- **The rail may leave the ground,** in a cut or on a bank. 172 of 300 lines need 4 m or less. 283 need 8 m or less. The worst is 12.6 m, on seed 46.
- **On many seeds one bad place near home sets the number.** That is why seed 1 shows 7.8 m on five of its six lines.
- **The outpost may not be in the nearest patch.** The rule tries the nearest ones and takes the shortest line that needs little work.

**What this does not count:** rivers, bridges, snow, and how wide a cut must be. The 6 % and the 62 m are my guesses for a train. A real railway needs much wider curves.

## Question for the Lead

**You accepted cuts and banks of 4 m. Are 8 m fine too?** Yes: 46 of 50 seeds then reach all six sub-biomes. No: only 19 of 50 do at 6 %, and I would look for longer lines or a steeper rail. I suggest yes.

No question for the director on this page.

Numbers: [numbers.json](numbers.json) (50 seeds), [seed1.json](seed1.json), [borders.json](borders.json) (straight runs), [erase_test.json](erase_test.json) (the 56 tests). The patch and rail numbers come from the finished maps. Tools in `tools/level/ld_gen8`: `biomes12.py`, `biomes12_draw.py`, `biomes12_erase.py`, `border_straight.py`.
