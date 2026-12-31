# LAND-12K-1: the whole game on the 12 km land, the plan

Coder 4, 29 Dec 2026. Branch `survival/land-12k-1`, on `survival/crash-rebuild-trunk` 63a72de6e.
Numbers marked (study) are from `reports/world/land-12k-cost-1` and were measured outside Unity.

## Weak points first (29 Dec, after the forest and tier runs)
- **The first start of a seed is still long.** Home PC, editor batch, seed 1, no other Unity on: 12 km 44.5 s before the two cuts, 35.6 s now, 26.4 s from the second start of that seed on. Today's land: 21.4, 20.5, 19.4 s. About 13 s of each is after the land, most of it the crash wreck (not mine). The laptop is not measured. See `start/README.md`.
- **The long frames on the walk were other programs taking the processor.** With no other Unity on: 0 of 4322 frames over 100 ms, slowest 39 ms (`start/walk_12km_forest/`). With other Unity runs on: 2 to 26, slowest 345 ms or so; in each one looked at the game's thread ran less than half the time, with the PC 92 to 100 % busy. No code of ours was found behind them. Today's land was not walked again on a quiet PC.
- **Tier borders still have straight pieces** about 390 m long (seed 1: 367 of 33,208 border points; seed 4: 378; counted outside Unity on the net's land).
- **Nothing in the game reads the tiers yet.**
- **The first gate failed once.** Run 1 (289e4b677): with the switch off only 4 of 12 facts matched the trunk, caused by my own casts. Mended; runs 2 and 3 pass (`proof/`).
- **One sleeper is not placed.** 12 km seed 1: "no place found for sleeper 2". Coder 3 knows.
- **Two computers:** .NET and Mono give one river net on 8 seeds. The ground laid on top of the net is not compared bit by bit.
- **Water stops at the detailed map**, about 2.8 km from home (seed 1, study), until stage 7.
- **Hand rocks are not in the forest yet.** The item table lays them on river bars only, and it is Coder 6's file. Big rocks: the forest answers where one may lie (`DeadForest.BigRockMayLie`: in running water or within 6 m of it). The lone boulder does not ask it yet: one line owed by Coder 6. The crash's cover rocks stay as they are (Lead 29 Dec). The 6 m is my stand-in, `forest.big_rock_bank_m` in numbers.csv; the sheet's loader does not read that row yet, so changing it there changes nothing until Coder 3 adds a line.
- **The forest's shelter (1), the wind it lets through (0.15), snow (x1.4) and tree mix are first guesses.** No person has walked it.
- **A fire in the forest never feels the wind there.** I said the opposite before, from reading the code, and was wrong. Tested on level ground in a blizzard of 15 m/s: 0 % of the wind reaches the fire, 42 % with the forest's shelter taken away. It eats 0.46 kg a minute against 1.73 (`forest/start_12km_forest_seed1.txt`, one fire, seed 1). So a forest fire lasts almost four times as long in a storm. That is the forest's shelter at 1, a first guess.
- **The crash's lane of felled trees is not there.** Coder 3 fills it through `Forest.Burnt` and `Forest.KeepFree`.
- The day counts are estimates, in coder-session days. Coder 3's part of the crash move is not in them.

## Settled since the first plan
- The start circle: on 12 km seeds 1 to 8, in Unity, no water within 60 m, 5.6 m of height at most, 96 % or more under 10 degrees (`proof/gate_off_is_trunk.txt`). Outside Unity the same holds for water on seeds 1 to 24.
- The start place is world (0, 0) on every 12 km seed.
- The detailed map is 4 km on the 12 km land.
- 12 km is 12 km: the 0.75 scale of the old land does not apply to it.

## Early stop on hard seeds (30 Dec, `3bd57a433`)
- With the switch OFF the land is the trunk's, bit for bit (`proof/off_is_today_3bd57a433.txt`).
- Wake place, start place and sleeper places are the same before and after on seeds 1, 2, 3, 5, 21, 85 and 91 (`early_stop/sleepers.txt`). Seed 91 comes to rest 2 cm away.
- Seed 21 was run with the crash rebuild on: with it off the game refuses seed 21 and makes seed 1.
- Seed 21's black: 135 s before, 54 s now, 31 s when its net is on the disk. No other editor was open at the start of these runs.
- Seed 85 still has no place for its third sleeper, before and after. Cause not found yet.

## Bad seeds on the 12 km land (Lead's rulings, 30 Dec)
- **8**: stays on the list.
- **91**: on the list until A is in.
- **32**: on the list until A is in. The crash is refused there with the side rule ON and OFF (9.0 m against the 9 m limit).
- This is a written list only. No code reads it yet. `BadCrashSeeds` in `CrashWatchRig.cs` is another list, for the old fixed crash point.

## Known faults
- **Far camera:** a camera about 140 m from the player shows a pale, hard-edged slab of land near it. With the player standing there, and from his own camera, it is gone. Seen on seed 1 at one place; the mesh is not named. It does not matter in play; a film camera away from him would show it.

## Note for the office gate (for 1 Jan)
- With every switch OFF the snow's raw numbers differ slightly from the trunk's. The saved pictures (8 bits a colour) are identical, day and night, near and far.
- The difference is not the soot: the joined branch `0355791a9` gives the same raw numbers as this branch without soot (`99abf32e8`).
- The one other change in the snow's shader (GroundVertexLit) is the crash rebuild's torn earth line (`trod *= saturate(i.color.a)`), which has no switch. So that line is almost certainly the cause; it was not tested by taking it out.
- A byte for byte check of the snow's picture data against the trunk will therefore say DIFFERENT. Compare the pictures instead. The land's own OFF proof is byte for byte and passed at `0355791a9`.

## Stages
| # | Stage | Days | Its gate |
|---|---|---|---|
| 1 | Switch `land12k` (OFF), the land patches, the start place, the edge round the land's own middle | 0.5 | **First gate**, below |
| 2 | First start measured in Unity on the home PC, then cut; the .NET against Mono cause found and mended | 1.5 to 2 | seconds of black, before and after; one fingerprint from both on seeds 1 to 8 |
| 3 | Low land in detail: 4 km map, the crash at the new start (with Coder 3), sleepers, patrol and rocks on 8 seeds | 1.5 to 2 | a dry, level start on 8 of 8 seeds; all sites found; the first-night numbers against today's |
| | **First playable, the same as (b)** | **3.5 to 4.5** | stills day and night |
| 4 | Dead tree forest, own switch `deadForest` (OFF), on either land | 1.5 to 2 | about 600 m wide; poles 2 to 5 m apart; hand rocks in it, big rocks only in the river; no ore; steady feels-like; a cut tree gives the wood it gives today |
| 5 | Laptop measures and mends (through the Lead) | 1 to 2 | black time, frame time |
| 6 (begun: tiers and summit made, gate `tiers/tiers_gate.txt`) | Tiers 2 to 4 coarse, massif, map wall, places for bosses and rail | 5 to 7 | each tier found on 8 of 8 seeds; walk from home to every tier |
| 7 | Water everywhere (streamed) | 2 | water on every river line in the window |
| | **All of (a)** | **13 to 17.5** | |

## The first gate: OFF is today's land
In Unity, seeds 1 to 8, the trunk's code against this branch with `land12k` OFF:
1. The river net's fingerprint is the same.
2. Ground height, snow, crust, ice, water and ground kind are the same bit for bit, on points round the start and far out.
3. The start place is the same.

It can fail: with `land12k` ON the same check must report a difference on every seed.
Nothing else goes in before this passes.

## The contract with Coder 3
- I give the start place for this seed and its ground, the bare land before any stamp.
- Coder 3 places and stamps the crash there, through `LandStamps.Makers`. I do not edit `Loop/CrashWatch`.

## The forest rules I hold to (decided 29 Dec)
- One part of the low land about 600 m wide, with other parts beside it.
- Always sheltered from wind. Deeper snow and shorter sight.
- The crash cuts a lane of felled and burnt trees. The lane is made with Coder 3.
- Trees are real wood under today's rules. No loot is placed in the wrecks: their contents are not approved.
