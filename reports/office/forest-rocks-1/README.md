# FOREST-ROCKS-1: rocks on the 12 km land, sticks at 0.7 (office Coder, 30 Dec)

Director, playing survival/play-forest-1 835e42435 (12 km land and dead forest on): "i cant find any rocks. So i cant make axe yet". Then: "rocks should be around and find easy as stick" and "reduce the number of stick laying around abit. Around 0.7 of the current rate."
Branch office/forest-rocks-1 from 835e42435. Tool: `LoopScene/Editor/Land12kRocks.cs`, the start with `-l12kRocks` (lines "L12S ROCKS"). Seeds 1, 2, 4 and 19, both lands.

## Cause (proven by the counts, before the mend)
Hand rocks (cobbles) lie only on gravel bars: the inside of a bend of running water, 0-3 m from its edge. The open-ground value has been 0 since WOOD-PLENTY-1 (17 Dec). On the 12 km land no running water comes within 120 m of where he wakes on any of the four seeds, so the rule gave **0 rocks within 120 m**. It was the placing, not the seeing or the taking: on today's land every placed rock was made, lay on the ground, was active and went into his bag.

## Mend (12 km land only; today's land reads none of it)
Rocks by cause, in small groups, kept out of trunks and water, 3 m apart (the open rule's spacing). Rows in the item table, cobble row (`Items/Resources/ItemTable.asset`, `ItemTable.Default()`, fields `Items/ItemRules.cs:42-46`):
- `footShare12k` 0.25: the chance a dead tree has a group at its foot (a fallen one: at its roots).
- `breakPerHa12k` 40 and `break12kDeg` 28: tries per hectare kept only at the foot of ground steeper than 28 deg within 3 m.
- `group12k` 1-2: stones in one group.
- the gravel bars as before. `openPerHa12k` stays 0 (no even scatter).
Code: `Items/ItemPlacer.cs` `Causes` (line 203), `FitsCause`, `InTrunk`; `OpenPerHa` (line 36) reads the 12 km value only on the 12 km land.
Tried and dropped: foot 0.12 with groups of 1-2 left forest spots farther from a rock (median nearest rock seed 19 3.5 to 7.7 m, seed 2 5.9 to 8.4 m).

Sticks: Coder 4's forest table, home allowed this one thing:
- `StreamingAssets/Tables/forests.csv`: new column `litter_stick_rate` (column 63) = 0.7 on the dead_tree row.
- `Terrain/ForestRow.cs`: the field (line 19), its read (line 39), its sheet check 0-1 (line 68).
- `Camp/ForestLitter.cs:34`: a stick bit lies only when its own draw is under the rate. The rest of the litter, places and sizes unchanged.

## Today's land: the same to the last item
Every placed thing within 125 m of the wake, their ids, keys and places hashed: seed 1 f0f05c9e, seed 2 6faf6c87, seed 4 40203535, seed 19 23a3dfe2, the same before and after.

## Counts, 12 km land (rule rocks, not the hand-laid ones)
| seed | rocks within 30 / 60 / 120 m, before | after | after by cause: tree foot / steep break / bars (120 m) | sticks by the forest's rule within 120 m, without the cut / with 0.7 |
|---|---|---|---|---|
| 1 | 0 / 0 / 0 | 28 / 100 / 494 | 490 / 4 / 0 | 2787 / 1975 (0.71) |
| 2 | 0 / 0 / 0 | 37 / 122 / 526 | 526 / 0 / 0 | 2853 / 2037 (0.71) |
| 4 | 0 / 0 / 0 | 44 / 192 / 799 | 797 / 2 / 0 | 2984 / 2125 (0.71) |
| 19 | 0 / 0 / 0 | 17 / 85 / 559 | 555 / 4 / 0 | 2750 / 1951 (0.71) |

Today's land, unchanged: seed 1 0 / 15 / 39, seed 2 0 / 0 / 0, seed 4 10 / 26 / 39, seed 19 4 / 13 / 40 (all bars).
Loose stick pieces near him (laid a few a tick, so they count time, not the rule): 12 km seed 1 155 to 138 within 30 m, seed 2 373 to 359, seed 4 146 to 132, seed 19 138 to 130.

## How easy, in metres (12 km land, after)
"Find easy as stick": at the wake the nearest rock no farther than the nearest stick; at a forest spot a rock within about twice a stick's way (at least 4 m). 20 random forest spots within 90 m of the wake, each within 4 m of a dead tree.
| seed | wake: nearest rock / nearest stick | spots: nearest rock median / worst | nearest stick median / worst | spots with a rock within twice a stick's way | spots with no rock within 25 m |
|---|---|---|---|---|---|
| 1 | 11.2 / 14.9 m | 10.4 / 26.5 m | 3.5 / 5.8 m | 8 of 20 | 1 |
| 2 | 13.4 / 15.2 m | 5.9 / >35 m | 2.2 / 7.4 m | 9 of 20 | 2 |
| 4 | 4.1 / 15.6 m | 3.4 / 6.7 m | 2.7 / 6.0 m | 16 of 20 | 0 |
| 19 | 4.2 / 17.6 m | 3.5 / 12.2 m | 3.5 / 15.4 m | 18 of 20 | 0 |
- At the wake the test holds on all four seeds. He wakes in a small clearing (the nearest stick is 15-18 m off), so no rock was pushed into it.
- The far spots are not empty kinds of ground: all are thick dead forest (6 to 23 dead trees within 10 m), slopes 0-34 deg, no water. They are far because a stone lies at only a quarter of the trees, and on seeds 1 and 2 those come in clumps. `footShare12k` is the row to raise if he wants rocks nearer there. Steep breaks give few rocks (0-4 a seed within 120 m): little 12 km ground near the wake is steeper than 28 deg.
- Start values are our guess; both are rows he tunes.

## Proof (the bot, each start, both lands, all four seeds)
- The nearest rule rock goes into his bag the hand's way (12 km: 4 to 13 m from the wake).
- A ring rock laid by hand goes into his bag the hand's way and counts for the axe (no second fault; on the 12 km land the nearest is 65 to 98 m from the wake).
- A loose stick 3-10 m away goes into his bag, the axe can be made, and it is made: axes 1, on every start.
- His bag at the start: matches. A fire needs kindling and sticks (both lie near him) and a match.

Gate (Items and Terrain tests): 69 run, 69 passed. The one red step is the start tool's own "he is not in water" check on today's seed 19, red before the mend too.

## Close the gaps (Lead 12-30, on top of f35ea613a)
At 0.25 per tree the far spots were thick forest: the trees that hold rocks came in clumps, and on slopes over 15 deg a tree's foot was refused. Changes (12 km land only):
- `gap12kM` 8: the land in 8 m squares; a square whose dead trees hold no group by their own draw gives one to its tree with the lowest second draw. Each tree's draws are its own (seed, forest cell); a square is worked out once and kept, so any page gives the same land.
- `footSlope12kDeg` 30: a stone at a tree's foot may lie on ground up to 30 deg (the roots hold it); four sides of the tree are tried, the drawn side first.
- `footShare12k` 0.10 (was 0.25). `group12k` 1-2, breaks and bars as before.
- Code: `Items/ItemPlacer.cs` `FootHolds`, `TreeDraw`, `Causes`; fields `Items/ItemRules.cs`.
- Tried and dropped: an 8 m search round each tree (4 to 15 s per 250 m square in the tool).

Chosen from a sweep of nine pairs on each seed's own trees in one run (acc030fd0, the `-l12kSweep` lines; the pair 0.10 / 8 m is one of them):
| seed | rocks within 30 / 60 / 120 m | wake: rock / stick | spots with a rock within twice a stick's way | past 25 m | worst spot |
|---|---|---|---|---|---|
| 1 | 42 / 181 / 817 | 13.0 / 14.9 m | 18 of 20 | 0 | 5.5 m |
| 2 | 46 / 214 / 868 | 10.7 / 15.2 m | 17 of 20 | 0 | 7.5 m |
| 4 | 51 / 224 / 945 | 4.1 / 15.6 m | 16 of 20 | 0 | 5.6 m |
| 19 | 37 / 166 / 867 | 4.2 / 17.6 m | 17 of 20 | 0 | 5.7 m |
- Rocks within 120 m: 817 to 945, a little above the asked ~800. Every pair with 16 of 20 or more on all four seeds lies there or higher; 0.25 with no squares (673 to 778) reaches only 9 to 16 of 20. `footShare12k` lower or `gap12kM` higher thins them; both are rows he tunes.
- Same run: today's land's four fingerprints the same (f0f05c9e, 6faf6c87, 40203535, 23a3dfe2); the bot takes a rock and a stick and makes the axe on all eight starts; Items and Terrain tests 69 of 69.

Time: the game places items on its own background thread, one 64 m cell at a time (`Items/ItemsRig.cs:125-150`); the main thread only makes shapes, 2 ms a frame. The tool's times are the same placer over a whole 250 m square in one go, one pair after another on one thread in the editor: 0.7 to 3.3 s at 0.10 / 8 m, against 0.4 to 1.9 s at 0.25 without squares and 0.36 to 0.65 s on today's land. What grows in the game is the number of shapes (about 1,000 to 2,000 placed things within 125 m of the wake on the 12 km land), made at 2 ms a frame.

## No heaps and no rock in a trunk (Lead 12-30, on top of afc983793; one run on 15731eb84)
Within 120 m of where he wakes, seeds 1 / 2 / 4 / 19, the game's own rows.

Trunk mend: no rock of a cause (tree foot, square, break, the first of a group or the rest) lies within a dead tree as drawn (the foot's root flare, a fallen pole all along, plus the stone's half size). Rocks inside a dead tree: **0 / 0 / 0 / 0**. The first mend (015d62c45) lost about 220 rocks a seed (599-727 within 120 m), because a foot stone tried at one distance was refused on every side of a thick tree; 15731eb84 starts it past the flared foot and gets them back.

Sticks: capped 3 in any 1.5 m circle and 3 under one trunk (`litter_cap_area`, `litter_cap_tree` in forests.csv); what is over moves 2.5-7 m out onto free forest ground, so the total stays.
| seed | most in a 1.5 m circle | most under one tree | places with more than 3 / 5 / 10 | sticks within 120 m |
|---|---|---|---|---|
| 1 | 8 -> 4 | 8 -> 5 | 154 / 17 / 0 -> 2 / 0 / 0 | 1975 -> 1975 |
| 2 | 9 -> 4 | 9 -> 4 | 149 / 22 / 0 -> 5 / 0 / 0 | 2037 -> 2047 |
| 4 | 10 -> 4 | 9 -> 5 | 151 / 27 / 0 -> 2 / 0 / 0 | 2125 -> 2130 |
| 19 | 9 -> 5 | 7 -> 4 | 145 / 23 / 0 -> 4 / 0 / 0 | 1951 -> 1939 |
- Where the biggest heaps came from: 2 or 3 trees' litter lying over each other (at most 4-6 from one tree), sometimes with a fallen tree's. No place of 20 was found on these seeds; the biggest was 10.
- "Most under one tree" after counts the neighbours' sticks that lie there too; a tree's own litter is at most 3.
- The way to a stick: the nearest from the wake place is the same (14.9 / 15.2 / 15.6 / 17.6 m).
- Cost: laying the trees 2.4-5.9 ms a tree (before 2.5-7.2 ms), on the placer's own thread as before.

Twigs: **no cap** (`litter_twig_cap` stays 0; the decision was about sticks). Tried in the same run as something that could be switched on: with a cap of 3, the most twigs in a 1.5 m circle go from 11-12 to 5-6 and places with more than 10 from 3 to 0 a seed.

Rocks: never heaped, before or after (most in a 1.5 m circle 2-3, no place with more than 3). Wider groups on the 12 km land: members 1.2 m apart, banks 3.5 m; a member that misses draws again.
| seed | rocks within 120 m (afc983793 -> now) | worst spot's nearest rock (afc983793 -> now) |
|---|---|---|
| 1 | 817 -> 828 | 5.5 -> 5.8 m |
| 2 | 868 -> 888 | 7.5 -> 7.3 m |
| 4 | 945 -> 946 | 5.6 -> 5.8 m |
| 19 | 867 -> 878 | 5.7 -> 5.8 m |
- **The bar "no spot worse than afc983793" is missed by 0.3 / 0.2 / 0.1 m on seeds 1, 4 and 19** (seed 2 is better). Cause: stones that sat inside a trunk now lie just outside the flared foot, a little farther from some spots. The Lead accepted this on 30 Dec.
- "Hidden in rock" (a stone inside a big rock): 0 / 0 / 6 / 2.

Same run: today's land's four fingerprints the same (f0f05c9e, 6faf6c87, 40203535, 23a3dfe2); the axe made from a stick and a cobble he took on all eight starts; Items and Terrain tests 70 of 70.

**Gate RED: today-19 "FAIL he is not in water".** This is not from this work: the same line is in every run of this branch, the earliest on 84719838e (the count tool and a 12 km-only rule, before any change to how things are placed; today's land's fingerprints are the same there). It is still red.
