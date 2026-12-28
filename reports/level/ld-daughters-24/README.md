# LD-DAUGHTERS-24: three daughters of each type, 24 on one land

**Counted on the new 12 km land in the Level Designer's tools, seeds 1 to 50, after the mends of today (outlet, home, larger grid). It is not the game's land, and nothing here is in the game.**

The director decided on 26 December: three daughters of each of the eight types, six in each tier. This page says what that costs. **Later that day the director opened the split again: more daughters low, fewer high.** 24 daughters stays decided. Six in each tier does not. The new count is in [LD-TIER-SPLIT-1](../ld-tier-split-1/README.md).

**All 24 stand on all 50 seeds. But only because I made two rules easier and added one.** Under the rules as they were, 24 fit on no seed.

![Seed 1](map_seed1.png)

## Weak points first

1. **Under the old rules 24 do not fit on any seed.** The middle seed holds 19 at most, the worst 16. 18 fit on 45 of 50 seeds, at most.
2. **The land's own shapes run out first.** There are not enough good bowls and long spurs. Taking away the 900 m, the 600 m, the 300 m or the river rule helps on almost no seed.
3. **120 of the 800 new daughters stand on ground that shows its type weakly.** Under the old least, 51 of these are Closed Bowl, 38 Long Spur. The weakest shows 41 % of it.
4. **Patrols now cover 40 % of the land.** With eight it was 14 %. In tier 4 it is 70 %.
5. **42 of 1200 daughters get no rail,** only a mast line. They are on 20 seeds. Seed 45 has six of them.
6. **On 12 seeds the rail came nearer to home than 240 m,** on seed 33 right through home. That is mended: it now keeps 250 m, and the maps here are drawn again. The cost is in [FOUNDRY-RULES-1](../foundry-rules-1/README.md), under line 20.
7. **100 of the 600 new squares climb more than 8 m** (Lone Hill and Wind Gap not counted). 48 of them are Great Step. The worst climbs 33.6 m.
8. **Nobody has walked this.** Whether 24 feels full or feels crowded is not a thing I can count.

## 1. How many truly fit

I looked for spots on each land and worked out the largest set that keeps the rules. The first eight stay where the eight-place rules put them.

**These numbers are "at most".** The count leaves out two old rules: 1000 m off the way for four of the types, and the spread in six sectors round home. With them fewer fit. That no seed holds 24 still stands.

I took one spot in each 98 m block. Where a type has more than 400, I kept the best in each 157 m square (The Cut on all 50 seeds, Great Step on 18, Long Spur on 17). Then the best in each 80 m square.

| Rules | Seeds with all 24 | Fits on 45 of 50 seeds | Middle seed |
|---|---|---|---|
| **The old rules:** same tier 1500 m apart, others 900 m, full landform | **0** | **18** | 19 |
| Without the 900 m from home | 0 | 18 | 19 |
| Without the 600 m and 300 m from the gate | 0 | 18 | 19 |
| Without only the 300 m from the gate | 0 | 18 | 19 |
| Without the river rule | 0 | 18 | 19 |
| Without the walking order inside a tier | 0 | 19 | 21 |
| Only 600 m between places, no other spacing | 12 | 20 | 22 |
| Easier landform (40 %), 1200 m between any two | 33 | 23 | 24 |

**By tier, under the old rules:**

| Tier | Fits on 45 of 50 seeds, of 6 | Seeds that hold all 6 |
|---|---|---|
| 1 | **6** | 50 |
| 2 | **5** | 36 |
| 3 | **3** | 2 |
| 4 | **2** | 2 |

Each tier is counted for itself, so the four numbers do not add up to 18 on one seed.

**Which type is short,** seeds of 50 where the third one is missing: Long Spur 48, Closed Bowl 46, Wind Gap 25, White Table 22, Great Step 14. The Cut, Still Lake and Lone Hill always have three.

## 2. What I changed so that 24 fit (my picks, all can be undone)

The first eight keep every rule they had. These are only for the second and third of each type:

| Rule | First eight | Second and third |
|---|---|---|
| Shows its landform | 100 %, eased on 16 seeds | 100 % where there is such ground, down to 40 % where not |
| Seen from 500 m | 25 % of 24 sides | 25 % wished, 12 % at least |
| Ground of its own tier round it | 60 % | 40 % |
| Long Spur walkable | 80 % | 60 % |
| 1000 m off the way to other places | Four of them | **Not asked.** 25 of 800 stand within 200 m of such a walk |
| Spread round home in six sectors | Yes | Not asked. All six sectors are used on 47 seeds |
| Order | As before | Never a shorter walk than the first "on the way" place of its tier |

- **On 5 seeds I had to let the order go** (10, 11, 27, 34, 41). There a new daughter may be nearer than that place, but never nearer than the one of the tier before.
- 900 m from home, 600 m and 300 m from the gate, and the river rule hold for all 24 on every seed.

## 3. The least distance between daughters

**My pick: 1200 m between a new daughter and any other.** Where 24 do not fit with it, I try 1050 m, then 900 m.

| Asked | Seeds where all 24 fit, before I let the order go. By the way my tool places them; an exact count finds 12 for 1400 m and 2 for 1600 m |
|---|---|
| 900 m | 45 |
| **1200 m** | **33** |
| 1400 m | 9 |
| 1600 m, patrols never meet | 1 |

- 36 seeds keep 1200 m, 8 have 1050 m, 6 have 900 m.
- Two daughters whose patrol circles touch need 1600 m. That costs almost every seed, so **patrols of neighbours meet:** 12 pairs on the middle seed, 18 at most.
- The nearest two of all are 749 m apart (seed 29). Those are two of the first eight. Their places are 900 m apart, but the daughters may stand off the middle.

## 4. The patrols, 800 m

800 m is my own guess. Every number here hangs on it.

| Share inside a patrol circle | With eight | With 24, middle seed | With 24, least to most |
|---|---|---|---|
| All land | 14 % | **40 %** | 37 to 42 % |
| Tier 1 | 10 % | **28 %** | 24 to 32 % |
| Tier 2 | | 40 % | 32 to 49 % |
| Tier 3 | | 58 % | 48 to 70 % |
| Tier 4 | | **70 %** | 58 to 86 % |
| Within 1 km of home | 21 % | **23 %** | 11 to 58 % |
| Within 2 km of home | 23 % | **31 %** | 18 to 47 % |

- **Near home little changes.** The circle there is The Cut's, as before. On the middle seed the second nearest daughter is 2.0 km from home.
- Home itself lies in no circle, on any seed.
- 32 to 46 km² of tier 1 stay free of patrols, 42 on the middle seed.
- **High up it gets tight.** In tier 4 less than a third of the ground is free. If tier 4 must feel lonely, 800 m is too far there.
- The circles are flat circles on the map. Cliffs and walls would stop a real patrol sooner.

## 5. The rail

**On the middle seed all 24 have rail.** That is so on 30 seeds. The worst seed has 18.

| Tier | No rail, of 300 | Which |
|---|---|---|
| 1 | 0 | |
| 2 | 5 | Great Step 4, Lone Hill 1 |
| 3 | 18 | Closed Bowl 16, Wind Gap 2 |
| 4 | 19 | Long Spur 10, White Table 9 |

**The lines share track.** A line on a bed that is already there costs 0.4 of the price, so later lines join the older ones. Near the gate there are a few trunks, and branches go out from them.

| On the middle seed | |
|---|---|
| All lines added up, each from the gate | 168 km |
| **Track on the ground** | **109 km** (86 to 161) |
| Saved by sharing | 36 % (22 to 50 %) |

331 of the 1158 lines need 25 % somewhere, and all 50 seeds have such a line. **This is the seed with the most mast lines only:** 3a, 5a, 7b, 7c, 8a and 8c have no rail.

![Seed 45, the worst for rail](map_seed45.png)

## 6. The walking order

The three of one type, nearest first. **On foot from home, the middle of 50 seeds:**

| Type | Tier | First | Second | Third | First, least to most |
|---|---|---|---|---|---|
| The Cut | 1 | 1.2 km | 3.3 km | 5.8 km | 0.9 to 1.4 |
| Still Lake | 1 | 4.6 km | 5.5 km | 6.3 km | 2.8 to 5.8 |
| Great Step | 2 | 2.2 km | 2.8 km | 5.6 km | 1.8 to 2.7 |
| Lone Hill | 2 | 2.6 km | 4.0 km | 6.9 km | 1.4 to 4.8 |
| Closed Bowl | 3 | 3.5 km | 4.1 km | 4.6 km | 3.2 to 4.2 |
| Wind Gap | 3 | 4.0 km | 4.4 km | 5.2 km | 3.2 to 5.1 |
| White Table | 4 | 5.4 km | 6.2 km | 7.1 km | 4.7 to 6.7 |
| Long Spur | 4 | 5.8 km | 6.5 km | 7.3 km | 4.8 to 7.1 |

- **The first ones still come in the right order** on all 50 seeds for the four on the way: The Cut, Great Step, Closed Bowl, White Table.
- **24 does not mend Still Lake.** Even the nearest of the three is a longer walk than the nearest Closed Bowl on 44 seeds. So a tier 1 stage would unlock after a tier 3 stage, for most players.
- The second and third are often close behind the first. The second Great Step is 0.6 km farther on the middle seed. A raid can follow a raid quickly.

## 7. The six rules on the card `ld-foundry-1`

**The director said yes to all six on 26 December.** They are decided rules now, and this count already uses them:

| Line | Decided | What 24 makes of it |
|---|---|---|
| 4 | Still Lake may be a longer walk than Closed Bowl | True on 44 seeds, even for the nearest of the three |
| 8 | 900 m from home | Holds for all 24. Only The Cut comes near |
| 11 | 300 m from the mother's gate | Holds for all 24 |
| 15 | A flat step is cut on Lone Hill and Wind Gap | Six hills a land, not two |
| 20 | Rail up to 25 %, with a cable or a toothed track | 42 of 1200 still have no rail. A land needs about 109 km of track, not 38 |
| 24 | The stack and the masts mark her, as a study | 24 stacks on the skyline. Then a stack says less about which one it is |

## Not done

- Smaller machine works between the daughters. The order says later.
- What the player meets at a second or third daughter. Not mine to say.
- How long 24 raids take, and whether the game's length can hold them.

## How it was made

`AGAIN` in `eight.py` is how many more of each type (2 now, 0 = the old eight). The exact count is `spots24.py` and `fit24.py`, the patrols are `patrols24.py`, all in tools/level/ld_gen8. Every daughter of every seed is in [numbers.json](numbers.json).
