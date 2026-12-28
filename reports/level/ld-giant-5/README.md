**Counted on the new 12 km land (a changed copy in my tools, not the game's land), seeds 1 to 50 unless a line says otherwise.**

**Older version, kept as it was.** **The filled saddle on this page is withdrawn,** A and B both. The director chose the crown of LD-GIANT-4, with its peak and dip. Since 26 Dec tier 4 has a third sub-biome, and the summit is its own biome: see [LD-GIANT-6](../ld-giant-6/README.md). The numbers below are for saddle A.

# LD-GIANT-5: the saddle, the start, and tier borders that follow the land

Level Designer, 25 Dec 2026. A study in my tools. Nothing was run in Unity and no game code was touched. It builds on [LD-GIANT-4](../ld-giant-4/README.md).

**Answer: four of the five orders hold on all 50 seeds. The 64 ha limit does not hold in tier 4.**

| Order | Result on 50 seeds |
|---|---|
| 1. The crown is always tier 4 | **Yes, 50 of 50.** Boss 4 is 5.0 to 8.6 km on foot, 6.5 km on the middle seed |
| 2. No deep gap beside the crown | **Yes, both sides, 50 of 50** |
| 3. The start sees 15 % of the pocket floor | **Yes, 50 of 50** |
| 4. No tier border straight or evenly curved for 400 m | **Straight: yes, 390 m at most. Evenly curved: no,** 493 to 767 m. Corrected 26 Dec |
| 5. No patch over 64 ha | **No.** 10 a seed are left, and 6 of them are in tier 4. It was 36 a seed |

## Weak points first

1. **The saddle rule makes the crown flatter.** With the gap filled, the crown is a small tip on a broad block. The older crown stood out more. See the choice below.
2. **Tier 4 still has patches far over 64 ha,** 518 ha at worst. It is one compact highland with only two sub-biomes, so patches of the same kind must touch.
3. **Some ground is now harder than its walk says.** On the middle seed the worst such spot is 0.9 km short of its tier's walk. On the worst seed it is 2.1 km short.
4. **A few new border pieces look square.** You can see two on seed 5 below. The border snaps to a coarse land shape there.
5. **Seed 34 needed a rougher start.** The ground in its 60 m start circle varies by 25 m before I level it. On the other seeds it is 17 m at most.
6. **The rock is still smooth up close.** That is Art's, later.
7. **The mountain is still drawn by hand,** and the seed turns and wears it.

## 1. The crown is tier 4

- **The rule:** the highest 50 ha in one piece round the top are always tier 4, and always the sub-biome Dark crown. The 50 ha is my choice.
- That ground starts 691 to 754 m over the start.
- **Tier 4 is now 10.6 to 16.4 km²,** 12.9 km² on the middle seed. It was 10.1 to 15.6 km².
- **Boss 4 does not move to the crown.** Its patch is still in High shelves, behind the ridge.

| Boss 4, on foot | Shortest | Middle seed | Longest | Seed 1 |
|---|---|---|---|---|
| Last version | 5.2 km | 6.3 km | 8.6 km | 6.4 km |
| **Now** | **5.0 km** | **6.5 km** | **8.6 km** | **7.2 km** |

So boss 4 is still a longer walk than the tower. The tower is under 4.5 km.

## 2. The saddle beside the crown

![Last version and now](skyline_pairs.png)

- **The rule, as I measure it:** I look at the crest from 100 to 500 m to each side of the top. Nowhere may it lie under half way from the wall line to the top. The wall line is the middle crest height from 700 to 1300 m out.
- **The lowest saddle on 50 seeds is at 55 %** (seed 48, right side). The middle is 61 %.
- **The last version failed this rule** on 50 of 50 seeds.
- The high ground hardly changed: 17.1 % of the land on the middle of 20 seeds. It was 17.2 %.

### A choice for you

![How deep may the saddle be](saddle_choice.png)

The number is how high the lowest saddle lies, from the wall line (0 %) to the top (100 %). A is what you ordered, and A is built.

I think B has the better mountain. The crown stands out again, and there is no deep gap. But B breaks the rule of one half. It would be one number to change, and I would count the 50 seeds again.

## 3. The start

- **The search now refuses a start that sees under 15 % of the pocket floor.** If no spot passes, it allows ground up to 25 m uneven. If that fails too, it takes the next land.
- No seed needed another land.
- **Four starts moved against the last version:** seed 5 by 409 m, seed 34 by 211 m, seed 11 by 126 m, seed 49 by 39 m.
- He now sees 15 to 36 % of the pocket floor. The share for every seed is in [starts.json](starts.json).

## 4. Tier borders follow the land

![Before and now](tierline.png)

- **The rule:** the walk part of a tier border may move up to 300 m to the nearest strong ridge or valley line. The height part did not change.
- After that, any piece still straight or evenly curved for over 390 m is pushed about 30 m aside.
- **The longest straight run is 390 m** (seed 45).
- **Corrected 26 Dec:** I wrote that the longest evenly curved run was 390 m. That was wrong. My test did not take the closest circle. The Checker measured 493 to 767 m, 602 m on the middle seed. It is repaired in the [newer maps](../ld-biome-1/12km/README.md).
- "Straight" means within 10 m of a line. "Evenly curved" means within 10 m of a circle's arc, with a radius of 300 m or more.
- The walk border now lies on strong ridge or valley ground for 74 % of its length on the middle seed. It was 45 %. A quarter of all land counts as strong.
- **I repaired the measure first.** The Checker found that it began a run only at every second point. Now it begins at every point.

**What it costs "far AND high":**

| | Best seed | Middle seed | Worst seed |
|---|---|---|---|
| Land that changed tier, crown included | 1.9 % | 2.3 % | 3.0 % |
| Of that: made harder | 0.4 % | 0.9 % | 1.5 % |
| Of that: made easier | 0.5 % | 1.0 % | 1.5 % |
| Walk missing on the harder ground, 95 of 100 spots are under | 0.2 km | 0.4 km | 1.5 km |
| Walk missing, worst spot | 0.4 km | 0.9 km | 2.1 km |
| Harder ground that is too low for its tier | 2 ha | 4 ha | 9 ha |

A spot can be 300 m from the border and still miss more walk than that, because the way on foot goes round walls.

## 5. Patches over 64 ha

| Where | Patches over 64 ha, a seed | Largest |
|---|---|---|
| Tier 1, near home | 0.3 | 70 ha |
| Tier 1, far | 1.5 | 161 ha |
| Tier 2 | 1.0 | 115 ha |
| Tier 3 | 0.9 | 91 ha |
| **Tier 4** | **6.4** | **518 ha** |
| Storm coast, not counted | one ring | 1717 ha |

- **How:** areas are cut along the land into pieces of 18 ha or less. Then pieces trade their kind with others in the same tier until patches fit. 8 to 14 % of the land traded its kind.
- **The cuts are not clearly on ridges.** About half of their length lies on real crest or valley lines. That is no better than chance.
- **Tier 4 needs a third sub-biome.** I tested one on seeds 1 to 12. Then only one patch was over 64 ha in all 12 seeds, at 66 ha. I kept no file of that test. The third sub-biome is now built on 50 seeds, with three patches over 64 ha.
- **The limit is wrong for Storm coast.** It is one ring by design. I cut it into numbered places of 64 ha or less, but he sees one biome.

## Questions for the Lead

1. **How deep may the saddle be?** A: half, as built. B: lower, about 35 to 49 %. I suggest B.
2. **May tier 4 get a third sub-biome?** Yes: I add it, and the 64 ha limit nearly holds. No: tier 4 keeps its large patches. I suggest yes. Its name and look would be for you or the director.

Numbers: [numbers.json](numbers.json), [saddle.json](saddle.json), [starts.json](starts.json). The sub-biomes, bosses and rail are on [the biome page](../ld-biome-1/12km/README.md). Tools in `tools/level/ld_gen8`: `make_massif.py`, `crown_gap.py`, `saddle_draw.py`, `biomes12.py`, `border_straight.py`, `tierline_draw.py`.
