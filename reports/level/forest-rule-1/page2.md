**Counted on the game's own 12 km land: the river net of `origin/survival/land-12k-1` (99abf32e8), run outside Unity. Nothing here is in the game.**

# FOREST-RULE-1, page 2: what stands in the start forest

Level Designer, 31 Dec 2026. Page 1 (the forest itself) is [README.md](README.md).

**Answer: 46 finds in the 198 ha forest he wakes in give him something new about every 3 minutes on seed 1.** Nine gaps in ten are under 7 minutes. The longest is 11 minutes.

The map is not in git: `D:/Game Dev/Dopamine Factory/reports/lead/forest-rule-1/H_start_forest_seed1.png`. It is drawn by my tool. It is not a picture from the game.

All numbers are stand-ins for the director to tune.

## Weak points first

1. **The minutes rest on two guesses.** I let him walk 1.5 m/s in deep snow; the game's walk is 2.18. At 2.18 every gap is a third shorter. I also guessed from how far he sees each thing between the trees (table below). Nobody has walked this.
2. **The four decided kinds alone were too few.** With hulls, soldiers, crates, machines and the ritual place only, long stretches stay empty. So I used two things already decided to fill them: loot boxes and frozen berries.
3. **The lane of broken trees is my idea and not decided.** An old hull came down through the trees, so it left a straight lane 300 m long. He crosses the lane and follows it to the hull. An earlier trial without lanes gave a gap of 4.1 minutes, and one with them 3.7. If it is refused, more finds are needed.
4. **2 of 52 ways out of the wreck on seed 1 show him nothing.** On all 50 seeds it is 30 of 5013 ways.
5. **11 of 50 seeds have longer waits.** There one gap in ten is over 10 minutes. The worst seed is 29, with 18.
6. **In small forests the limits must ease.** 17 of 50 seeds needed it. On seed 3 (53 ha) a dead machine then lies only 403 m from the wreck. That is near for a thing that can draw the patrol.
7. **The farthest finds are a long day.** The hull at 1694 m is 19 minutes one way.
8. **I did not check that the finds hold enough for every recipe.** Contents belong to the drop lists. The heater needs 6 moving parts and 1 chip, and seed 1 has 3 machines and 5 crates to give them.

## How many, and where

| Kind | One for | At least | Seed 1 | First one, walk from the wreck | From its own kind | Steepest ground | He sees it from |
|---|---|---|---|---|---|---|---|
| Old cold hull (powder, sometimes a lens) | 40 ha | 3 | 5 | 300–600 m | 450 m | 18° | 90 m, or in its lane |
| Ritual place, calm | the forest | 1, never more | 1 | 700–1200 m | – | 10° | 90 m |
| Small dead machine (thaw 3) | 65 ha | 2 | 3 | 900–1500 m | 500 m | 12° | 60 m |
| Frozen soldier (thaw 1) | 25 ha | 4 | 8 | 200–400 m | 250 m | 25° | 35 m |
| Frozen crate or small wreck (thaw 2) | 40 ha | 3 | 5 | 400–800 m | 350 m | 22° | 45 m |
| Loot box | 18 ha | 5 | 11 | no rule | 150 m | 28° | 30 m |
| Frozen berries | fills gaps | 0 | 13 | no rule | – | 30° | 25 m |

No foundry, no nest, no special place, no sleeper and no machine that walks by day.

## The cause of each place

- **Hull:** a slope of about 12° that caught it. Its lane runs through forest he can walk, as square to his way from the wreck as it can.
- **Ritual place:** the calmest flat ground, far from the hulls.
- **Small dead machine:** level ground with room for a big fire, since it costs a night.
- **Frozen soldier:** in the lee, 100 to 300 m from a hull.
- **Frozen crate:** 150 to 400 m from a hull, as if it fell from it.
- **Loot box:** the emptiest spot left.
- **Frozen berries:** the last gap filler. No ground may be farther than 160 m from a find within 600 m walk of the wreck, or 220 m beyond. This is the target, and a few steep spots miss it.

## The rule, in order

1. Take the forest patch the start lies in, and only ground he can reach on foot from the wreck.
2. Leave out: 150 m round the wreck, 30 m inside the forest's edge, 20 m from a river, and lake ice.
3. Place in this order: hulls, ritual place, machines, soldiers, crates, boxes, berries.
4. Count = the forest's hectares divided by "one for", but never under "at least".
5. Put the first of a kind in its walk band, and favour the near end.
6. Put each next one on the best score for its cause. The seed adds a small number per cell, so it only decides between spots that are about as good.
7. Keep clear of every other find: hull 120 m, ritual and machine 200 m, crate 100 m, box and berries 90 m, soldier 80 m.
8. **If a kind would be short of "at least", ease its limits in 7 steps until it fits.** Each step gives 11 % less spacing and 12 % more slope.

Step 8 matters. Without it, 8 of 50 seeds had no dead machine in the forest, and the thaw ladder would break there. It also answers one question of PLACE-1 for these kinds: a key item is forced, a filler is not.

The placer in the game has its own random numbers. So its places will differ a little from mine, and the counts and distances should hold.

## Checked on 50 seeds

| | Least | Middle | Most |
|---|---|---|---|
| Old hulls | 3 | 5 | 24 |
| Small dead machines | 2 | 3 | 15 |
| Frozen soldiers | 4 | 8 | 39 |
| Frozen crates | 3 | 5 | 24 |
| Loot boxes | 5 | 11.5 | 54 |
| Ritual places | 1 | 1 | 1 |
| Usual gap between two new finds, minutes | 1.1 | 3.6 | 5.1 |
| One gap in ten is longer than, minutes | 2.1 | 7.4 | 18.0 |

How I measured: he walks the shortest way from the wreck to the far parts of the forest, 52 ways on seed 1. I count the minutes between two things he has not seen before. The gap to the end of the way counts too.

## Two proposals

- **The box nearest the wreck (179 m) should always hold the first lens, the extra cloth and the power cell.** Then no seed leaves him without a lens near home. This would be a rule, not a hand-placed box.
- **BIOME-LAYERS-2 used a start 549 m from this one.** So its distances from the wreck shift by up to that much. The forest marks here replace the ones on map G.

## Every find on seed 1

Metres are from the wreck. Minutes are one way at 1.5 m/s. Game metres are x, z from today's start.

| What | Straight, m | Walk, m | Minutes | Game x, z | Higher than the wreck, m |
|---|---|---|---|---|---|
| Loot box | 174 | 179 | 2 | -461, -667 | +14 |
| Frozen berries | 199 | 206 | 2 | -598, -569 | +33 |
| Frozen soldier | 204 | 209 | 2 | -578, -382 | +16 |
| Loot box | 267 | 277 | 3 | -333, -755 | -19 |
| Frozen berries | 300 | 308 | 3 | -598, -735 | +2 |
| Old cold hull | 304 | 318 | 4 | -402, -196 | -7 |
| Loot box | 348 | 361 | 4 | -471, -843 | -20 |
| Frozen crate or small wreck | 386 | 401 | 4 | -765, -657 | +8 |
| Frozen soldier | 395 | 412 | 5 | -314, -118 | -9 |
| Frozen berries | 399 | 414 | 5 | -765, -314 | +63 |
| Frozen berries | 422 | 438 | 5 | -833, -490 | +46 |
| Frozen berries | 430 | 448 | 5 | -588, -108 | +27 |
| Frozen berries | 539 | 566 | 6 | -167, -20 | -4 |
| Frozen berries | 561 | 583 | 6 | -922, -735 | -12 |
| Frozen crate or small wreck | 576 | 601 | 7 | -804, -78 | +106 |
| Frozen crate or small wreck | 528 | 610 | 7 | -20, -147 | -9 |
| Frozen berries | 577 | 610 | 7 | -902, -196 | +2 |
| Frozen soldier | 593 | 617 | 7 | -490, 88 | +6 |
| Old cold hull | 573 | 621 | 7 | -971, -373 | -7 |
| Frozen soldier | 613 | 652 | 7 | -1020, -578 | -12 |
| Frozen crate or small wreck | 671 | 697 | 8 | -235, 147 | +16 |
| Ritual place | 716 | 748 | 8 | -1069, -784 | +2 |
| Frozen berries | 800 | 832 | 9 | -931, 108 | +110 |
| Loot box | 846 | 890 | 10 | -794, 255 | +54 |
| Frozen soldier | 851 | 919 | 10 | -1235, -284 | +67 |
| Small dead machine | 884 | 922 | 10 | -1147, -10 | +13 |
| Frozen berries | 883 | 928 | 10 | -392, 382 | +133 |
| Small dead machine | 908 | 935 | 10 | -1216, -922 | +1 |
| Loot box | 882 | 943 | 10 | -637, 353 | +138 |
| Small dead machine | 905 | 950 | 11 | 88, 255 | -5 |
| Frozen crate or small wreck | 966 | 1038 | 12 | -1373, -598 | +51 |
| Loot box | 1002 | 1047 | 12 | -804, 422 | +73 |
| Frozen soldier | 1001 | 1048 | 12 | -98, 451 | +24 |
| Frozen berries | 1075 | 1155 | 13 | -1471, -314 | +71 |
| Old cold hull | 1111 | 1157 | 13 | -1431, -941 | +9 |
| Frozen berries | 1173 | 1232 | 14 | -1559, -745 | +7 |
| Frozen berries | 1200 | 1256 | 14 | 0, 627 | +24 |
| Loot box | 1208 | 1301 | 14 | -1618, -431 | +39 |
| Old cold hull | 1141 | 1395 | 16 | -235, 627 | +0 |
| Loot box | 1294 | 1400 | 16 | -1686, -275 | +68 |
| Loot box | 1380 | 1445 | 16 | -1716, -951 | +13 |
| Frozen soldier | 1385 | 1478 | 16 | -1784, -686 | +28 |
| Loot box | 1396 | 1503 | 17 | -1804, -402 | +90 |
| Frozen soldier | 1088 | 1591 | 18 | -431, 588 | +19 |
| Old cold hull | 1612 | 1694 | 19 | -1971, -912 | -6 |
| Loot box | 1241 | 1892 | 21 | -706, 706 | +52 |

Files: `marks_seed1.json` here; `tools/level/ld_gen8/forest_marks.py` (rule and check) and `forest_draw.py` (map).
