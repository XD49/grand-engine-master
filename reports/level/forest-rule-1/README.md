**Counted on the game's own 12 km land: the river net of `origin/survival/land-12k-1` (99abf32e8), run outside Unity. Seeds 1, 2 and 4 give the same fingerprints as that branch's gate. Nothing here is in the game.**

# FOREST-RULE-1, page 1: the rule for the dead tree forest

Level Designer, 31 Dec 2026. For Coder 4. Page 2 (what stands in the forest) follows in this folder.

**Answer: the forest can be made from the river net alone.** On seed 1 it is 14.1 km², 12.5 % of the land and 25 % of tier 1, in 26 patches. It covers 98.7 % the same ground as map B. All 50 seeds I tried get a forest and a start.

All limits are stand-ins for the director to tune.

## Weak points first

1. **I changed how the start is picked.** Map B took the deepest spot of the forest. On this land that spot has 47 m of height inside a 60 m circle, so a wreck cannot lie there. The rule now takes the flattest dry, sheltered spot. The start is still in the same patch.
2. **The start ground still needs levelling.** Seed 1 has 12.5 m of height inside 60 m. The net already levels up to 17 m for today's start. On 9 of 50 seeds the forest start has more than 17 m, up to 25 m.
3. **The start is only 81 m from the forest's edge.** The crash burns 95 m round it, so the burnt ground reaches open snow on one side. A limit of 100 m would move the start 2.5 km, into another patch.
4. **The wind here is not the game's wind.** See "The wind" below. It needs one setting.
5. **A third of the forest is steeper than 32°.** `DeadForest` plants no tree above 32°. With that limit a third of the forest on seed 1 stays bare. I suggest 42°, the walking limit.
6. **8 of 50 seeds start in a patch under 100 ha.** The smallest is 34 ha (seed 44). Seed 1 has 198 ha.
7. **I have not checked the start against the crash's own needs**, such as its lane and its view.

## The frame

- One cell is one cell of the river net: 9.804 m, 1308 x 1308 cells, border 42 cells.
- Game metres to a cell: `cell_x = floor((x + StartX) / Cell) + Pad`, and the same for z. This is `LandTiers.Cell`.
- Game metres here are counted from **today's** start, the net's level circle. If you move the world's zero to the new start, these numbers shift with it.
- `top` is the ground, or the lake's surface where there is a lake.
- **Trap:** `NetFillLakes` raises `net.H` to the lake's surface and leaves `net.Water` as it was. After it has run, `H + Water` counts a lake twice. Read `H + Water` before it, or `H` alone where `Water` is over 0.4 m. `LandTiers` adds the two as well. I read that in the code and did not test it.

## The six facts of a cell

"Mean over N m" is a square box round the cell. Its width in cells is N / 9.804, rounded, and made odd by adding 1 when it is even. That gives 5 cells for 50 m, 11 for 100 m, 21 for 200 m and 103 for 1000 m. Only land cells are counted, except where I say so. Land is `Inland8 > 0`.

| Fact | How | Unit |
|---|---|---|
| `up` | `top` minus the median `top` of the 7 x 7 cells round the net's start | m |
| `steep` | the slope of `top` across the two neighbour cells, then the mean over 100 m | degrees |
| `h` | mean of `up` over 200 m | m |
| `rel` | mean of `up` over 100 m, minus its mean over 1000 m. Is this spot a hollow or a ridge? | m |
| `shel` | see below. How high the land stands up towards the wind | degrees |
| `water` | distance to the nearest lake cell. A lake cell has `Water` over 0.05 m and lies in a joined lake of 0.5 ha or more | m |
| `edge` | distance to the nearest cell that is not land | m |

**`up` must stay measured from the net's level start circle, also after the wreck has moved.** Otherwise the forest depends on the start and the start depends on the forest.

**`shel`, step by step**

1. `s` = mean of `up` over 50 m, with everything that is not land set to -90 and counted.
2. Take three directions towards where the wind comes from: 15° left of it, straight, 15° right of it.
3. In each, look at the cells 4, 8, 12 ... 60 cells away (39 to 588 m). Take the largest angle `atan((s there - s here - 2) / distance)`.
4. Take the mean of the three angles.
5. Take the mean of that over 100 m. This is `shel`.

## The tests, in this order

The first test that says yes gives the cell its kind. A cell that passes all seven is forest.

| Order | Kind | Yes when | Share of the land, seed 1 |
|---|---|---|---|
| 1 | coast | `edge` ≤ 450 | 14.8 % |
| 2 | cliff | `steep` ≥ 36 | 16.1 % |
| 3 | river flats | `h` < 95 and `water` ≤ 260 and `steep` ≤ 17 | 5.5 % |
| 4 | drift hollow | `rel` ≤ -30 and `shel` ≥ 17 | 7.1 % |
| 5 | bare ridge | `rel` ≥ 22 and `shel` < 8 | 11.4 % |
| 6 | high land | `h` ≥ 95 | 25.4 % |
| 7 | open snowfield | `shel` < 8 | 7.5 % |
| | **forest** | none of these | **12.1 %** |

## Then tidy it

1. Blur each of the eight kinds as its own 0-or-1 map: a Gaussian, sigma 45 m (4.59 cells), cut at 4 sigma.
2. Each cell takes the kind with the largest value.
3. A joined piece of any kind under 5 ha is a crumb. Joined means side by side, not by corners. Every crumb cell takes the kind of the nearest cell that is not in a crumb.
4. Do step 3 once more.

**Do not blur forest against "not forest" only.** I tried it, and a quarter of the forest was lost.

## The least a seed must have

- At least 100 ha of forest in all, and one patch of at least 28 ha.
- If a seed has less, lower the 8 of test 7 by 1 and do all of it again.
- None of the 50 seeds needed it. The least was 8.4 % of the land.

## The start inside the forest

A cell can be the start when all of this is true:

- it is forest, and at least 80 m inside its patch
- he can walk to it from the net's start on ground of 42° or less
- `steep` ≤ 20 and `shel` ≥ 10
- no lake within 60 m
- at least 85 m from any cell with `net.Area` of 250,000 m² or more. That is the net's own river limit

`rough` is the highest `top` minus the lowest `top` in a circle of 60 m.

Try these passes in order. The first pass that has a cell wins. In it the largest patch wins. In that patch the cell with the least `rough` wins.

| Pass | `rough` at most | From the middle of the land at most | Patch at least | Seeds of 50 |
|---|---|---|---|---|
| 1 | 17 m | 2000 m | 100 ha | 38 |
| 2 | 17 m | 3000 m | 100 ha | 2 |
| 3 | 25 m | 3000 m | 28 ha | 10 |
| 4 | no limit | no limit | any | 0 |

The middle of the land is the mean place of all land cells.

| Seed | Forest | Share of the land | Start, game metres (x, z) | Cell (x, z) | `rough` | Its patch |
|---|---|---|---|---|---|---|
| 1 | 1412 ha | 12.5 % | -412, -500 | 586, 687 | 12.5 m | 198 ha |
| 2 | 1279 ha | 11.4 % | -1186, 1333 | 653, 702 | 0.3 m | 411 ha |
| 4 | 1402 ha | 12.4 % | -20, 1108 | 664, 663 | 0.6 m | 424 ha |
| 19 | 1228 ha | 10.9 % | 108, 1049 | 701, 663 | 0.3 m | 180 ha |

## The wind

- Map B uses a wind that comes **from 315°**, the same on every seed. 0° is +z and 90° is +x, as in `ValleyMap`.
- The game picks its own regional wind for each seed. On seed 1 it comes from 78°.
- With the game's wind only 38 % of seed 1's forest stays where it is, and the start moves to (49, -1108).
- **My proposal: set `regionalWindDeg` to 135 on the 12 km land.** The game's number says where the wind blows **to**, so 135 is the same wind as 315. Then map B holds and the forest is sheltered from the wind the player feels.
- The price: every seed has the same main wind.
- The camp's and the crash's wind is picked apart from it (`LandSide.Best`). On seed 1 it was 82° off the regional wind at today's start. Please read it again at the new start.
- The rule also works with each seed's own wind: all 40 seeds I tried get a forest and a start.

Build with 315 unless the Lead says otherwise. Keep it one setting.

## Check cells, seed 1, wind from 315

The start comes first. The others lie deep inside their kind, so a small difference in rounding cannot flip them. If an answer is wrong, compare the facts to find the step. A match within 0.5 is good.

| x | z | cell x | cell z | Forest? | `steep` | `h` | `rel` | `shel` | `water` | `edge` |
|---|---|---|---|---|---|---|---|---|---|---|
| -412 | -500 | 586 | 687 | yes | 10.5 | 10.2 | -6.8 | 11.0 | 596.1 | 5137.2 |
| -1529 | -618 | 472 | 675 | yes | 26.0 | 37.2 | -12.8 | 14.5 | 623.9 | 4141.7 |
| -3980 | -1775 | 222 | 557 | yes | 26.7 | 3.2 | -9.1 | 17.7 | 533.1 | 1628.3 |
| -2863 | -912 | 336 | 645 | yes | 20.5 | 3.3 | -14.4 | 18.6 | 441.3 | 2843.2 |
| 4363 | 2539 | 1073 | 997 | yes | 26.8 | -1.6 | 20.5 | 19.8 | 443.7 | 701.9 |
| 2824 | 1725 | 916 | 914 | yes | 27.5 | 26.5 | 27.5 | 20.1 | 315.7 | 2198.7 |
| 2559 | 4637 | 889 | 1211 | no: coast | 18.7 | -25.0 | -10.4 | -2.2 | 2218.4 | 235.7 |
| 804 | -2637 | 710 | 469 | no: cliff | 46.6 | 821.7 | 259.9 | -0.9 | 2239.2 | 4026.5 |
| 1559 | -2363 | 787 | 497 | no: cliff | 50.9 | 774.5 | 159.6 | 34.5 | 2609.0 | 3798.9 |
| 4716 | 1990 | 1109 | 941 | no: flats | 0.0 | -80.4 | -14.7 | 8.6 | 0.0 | 767.8 |
| -4608 | -2735 | 158 | 459 | no: flats | 0.1 | -79.7 | -21.5 | 6.3 | 0.0 | 725.6 |
| 539 | -3186 | 683 | 413 | no: hollow | 14.1 | 422.0 | -59.7 | 34.1 | 2419.4 | 3549.7 |
| 4863 | -1922 | 1124 | 542 | no: hollow | 19.9 | 2.8 | -83.5 | 27.4 | 646.3 | 1181.2 |
| -1069 | -3461 | 519 | 385 | no: ridge | 18.3 | 402.0 | 51.2 | -14.8 | 1477.6 | 3020.9 |
| -176 | -3824 | 610 | 348 | no: high | 8.3 | 431.4 | 11.0 | 5.2 | 1637.5 | 2939.3 |
| 265 | -490 | 655 | 688 | no: open | 18.2 | 14.7 | -25.2 | 2.5 | 541.4 | 5531.7 |
| -3333 | -2304 | 288 | 503 | no: open | 19.4 | -31.9 | -10.4 | -2.2 | 562.6 | 2035.5 |
| -167 | -1059 | 611 | 630 | no: open | 26.1 | 40.7 | 3.4 | -2.9 | 589.5 | 5322.2 |

- [check_cells_seed1.json](check_cells_seed1.json) has the same cells as data.
- [forest_seed1_rows.csv](forest_seed1_rows.csv) has the **whole forest of seed 1**: for each row of cells, the first and last forest column. It is 146,922 cells. Compare your map with it. I would call 98 % the same good enough.

## What the game's 12 km land has today

| Needed | Has it? |
|---|---|
| Ground, lakes, drained area, land edge | Yes: `net.H`, `net.Water`, `net.Area`, `net.Inland8` |
| Height over the start, walk on foot | Yes: `LandTiers` has both |
| Slope of a net cell | Only inside `LandTiers`, not kept |
| Regional wind | Yes, but per seed (see above) |
| `shel`, `rel`, distance to a lake of 0.5 ha | No |
| A map of ground kinds, and patches with their size | No |
| Levelling the start circle | Yes, for the net's own start only, before the forest is known |
| A forest of this shape | No. `DeadForest` is one round patch about 600 m across, beside the start |

- `DeadForest.Share` must read this map instead of its circle. Its soft edge of 45 m can come from the distance to the patch's edge.
- Today's start lies on the river flats by this rule, not in the forest.
- I read the branch named at the top. I have not seen your newer forest branch.

## Tools

In `tools/level/ld_gen8/`: `forest_net.sh` makes the land, `forest_rule.py` is the whole rule in about 60 lines, `forest_check.py` makes the check data.
