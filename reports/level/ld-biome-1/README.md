**Counted on a changed copy of the round 8 km land with the massif (not in the game), seeds 1 to 20.**

# LD-BIOME-1: four tiers, with sub-biomes inside tiers 1 and 2

**Out of date:** the world is 12 km now. See [the 12 km page](12km/README.md). This page stays as the record of the 8 km count.

Level Designer, 25 Dec 2026. A study in my tools. Nothing was run in Unity and no game code was touched.

**Answer: yes, rules alone can place every biome on every seed.** On 20 seeds no biome is ever missing. The smallest count is one patch. Chance decides no biome. The seed only moves the places and the borders.

![Seed 1](map_seed1.png)

## Weak points first

1. **"Valley floor" is often the outer rim, not a valley.** The middle seed has 56 % of it within 600 m of the storm. The rule asks "lower than the land round it", and the rim is low. **Far low land is even more so:** 69 % on the middle seed, and more than half on all 20. The rim may deserve a sub-biome of its own.
2. **The patches are bigger than my target.** I aimed for 600 m to 1.5 km across. The common patch is 0.9 to 2.3 km across, and Far low land is 3.3 km. Areas with the same rule lie side by side and join.
3. **The tier 2 boss is nearer to home than the tier 1 boss, on all 20 seeds.** It is about 2.1 km away on foot, against 5.5 km. The tier 1 boss sits in the far part of tier 1. **The tier 3 boss is nearer than the tier 1 boss too, on all 20 seeds.** So is the tier 4 boss on 9 of 20 (seeds 5, 8, 9, 10, 14, 15, 17, 19, 20). If he should meet them in order, the tier 1 boss must move.
4. **Every seed has the same shares.** Valley floor, Open slopes and Low ridges each get a third of near tier 1. *Corrected:* I wrote here that those three, Upper valleys and High ridges can never be missing. That was not shown. Upper valleys and High ridges depend on a limit in metres too. On this land it is only a count on 20 seeds. The 12 km page has a rule that secures all of them. Worlds will feel alike in amount.
5. **The borders are straight lines in places.** They need a natural edge before anyone sees them in the game.
6. **The start's own sub-biome is not fixed.** It is Open slopes on 15 seeds and Low ridges on 5. If the first resources must be the same, the start needs its own rule.
7. **Seed 19 has no start that passes the rules.** The generator then took another land for it, as it does today. I counted that land.
8. **The names, the 700 m area, the 4.5 km and the 2.3 km are my choices.** No resource or enemy is given to any sub-biome yet.

## 1. The tier base

The steps below are not decided.

This is the "rule AND" map he liked. A tier needs both the walk and the height.

- **Tier 2:** 1.5 km on foot and 95 m up.
- **Tier 3:** 3 km and 191 m.
- **Tier 4:** 4.5 km and 286 m.
- **Tier 1:** all the rest.

| Tier | Seed 1 | 20 seeds |
|---|---|---|
| 1 | 25.7 km² | 22.2 to 29.0 km² |
| 2 | 12.8 km² | 11.0 to 15.1 km² |
| 3 | 7.8 km² | 6.1 to 7.8 km² |
| 4 | 3.9 km² | 3.1 to 6.6 km² |

## 2. The sub-biomes and their rules

The land is cut into areas about 700 m wide. The seed moves their borders. Each area then gets its sub-biome from where it lies:

- **Distance:** how far it is on foot from the start.
- **Valley or ridge:** its height against the mean of the land 1 km round it.
- **The giant:** how far it is from the top.

| Sub-biome | Rule | Patches, seed 1 | Fewest on 20 seeds | Middle seed | Most | Fewest of 30 ha or more | Land, middle seed | Common patch, across |
|---|---|---|---|---|---|---|---|---|
| Valley floor | Tier 1, near. The lowest third against the land round it | 10 | **5** | 8 | 13 | 2 | 5.5 km² | 1.3 km |
| Open slopes | Tier 1, near. The middle third | 6 | **2** | 5 | 7 | 1 | 5.8 km² | 1.7 km |
| Low ridges | Tier 1, near. The highest third | 2 | **1** | 3 | 5 | 1 | 5.4 km² | 2.3 km |
| Far low land | Tier 1, 4.5 km or more on foot from the start | 1 | **1** | 1 | 3 | 1 | 8.7 km² | 3.3 km |
| Mountain foot | Tier 2, within 2.3 km of the top of the giant | 2 | **2** | 2 | 3 | 1 | 4.3 km² | 2.3 km |
| Upper valleys | Tier 2, elsewhere. The lower half | 10 | **4** | 6.5 | 10 | 2 | 4.7 km² | 1.4 km |
| High ridges | Tier 2, elsewhere. The upper half | 10 | **8** | 10.5 | 14 | 4 | 4.7 km² | 0.9 km |
| Tier 3 | Not split yet | 4 | **2** | 4 | 7 | 1 | 7.0 km² | 2.6 km |
| Tier 4 | Not split yet | 2 | **1** | 2 | 4 | 1 | 4.5 km² | 2.4 km |

- Pieces under 5 ha join their neighbour in tiers 1 and 2. In tiers 3 and 4 they are not counted.
- "Common patch" means half of that ground lies in patches this big or bigger.
- **Same difficulty, different resources:** the three near ones in tier 1, and the three in tier 2.
- **Harder:** Far low land, which is a third of tier 1 on seed 1.

![Six more seeds](six_seeds.png)

## 3. One boss patch in each tier

The heart is the point deepest inside the boss's own biome, farthest from its border.

| Tier | Biome of the boss | Walk, seed 1 | Height, seed 1 | Walk, 20 seeds | Height, 20 seeds | Border at least this far from the heart | Reached only by hand climbing |
|---|---|---|---|---|---|---|---|
| 1 | Far low land | 5.2 km | -15 m | 4.8 to 6.3 km | -35 to 10 m | 439 m | 0 of 20 |
| 2 | High ridges | 2.6 km | 195 m | 1.9 to 2.6 km | 124 to 367 m | 250 m | 0 of 20 |
| 3 | Tier 3 | 3.6 km | 386 m | 3.5 to 3.8 km | 316 to 480 m | 443 m | 4 of 20 |
| 4 | Tier 4 | 5.2 km | 471 m | 5.0 to 6.2 km | 347 to 540 m | 445 m | 6 of 20 |

## 4. Tier 1 outposts and rail, a rough sketch

![Rail sketch](rail_seed1.png)

From the heart of the largest patch of each sub-biome to the start:

| Sub-biome | Straight, seed 1 | Rail, seed 1 | Height against home | Climb on the way | Rail, 20 seeds | Height, 20 seeds |
|---|---|---|---|---|---|---|
| Valley floor | 2.5 km | 3.8 km | +34 m | 63 m | 2.8 to 8.3 km | -6 to +45 m |
| Open slopes | 2.7 km | 3.6 km | +39 m | 65 m | 0.2 to 5.5 km | +0 to +59 m |
| Low ridges | 0.2 km | 0.2 km | -1 m | 0 m | 0.2 to 4.7 km | -19 to +165 m |
| Far low land | 5.1 km | 6.2 km | -15 m | 65 m | 5.2 to 7.3 km | -34 to +9 m |

- **How I drew the lines:** the cheapest way, where ground steeper than 6 % costs much more. The 6 % is my guess for a train.
- **At seed 1 the lines are gentle.** At most 3 % of a line is steeper than that. **Other seeds are worse.** The line to Low ridges is steeper on up to 16 % of its length (seed 17), and on more than 3 % on 9 of 20 seeds. Open slopes reaches 9 % (seed 18).
- **On seed 1 home lies inside Low ridges,** so that outpost is on its doorstep.
- **B and D share one line on seed 1.** The rail to Far low land passes through Open slopes.
- Rivers, bridges and snow are not counted.

## Questions for the director (both answered on 25 Dec: A and A)

1. **Should he meet the bosses in order of distance?** A: yes, so the tier 1 boss moves into near tier 1. B: no, the tier 1 boss stays far out, as harder ground. I would pick A.
2. **Should the outer rim be its own sub-biome?** A: yes, a storm coast. B: no, it stays as valley floor. I would pick A, because it already looks different on the map.

Numbers: [numbers.json](numbers.json), [rim.json](rim.json) (the rim shares and seed 19). Tools: `tools/level/ld_gen8/biomes.py`, `biomes_draw.py`.
