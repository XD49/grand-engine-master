# LAND-12K-1: the whole game on the 12 km land, the plan

Coder 4, 29 Dec 2026. Branch `survival/land-12k-1`, on `survival/crash-rebuild-trunk` 63a72de6e.
Numbers marked (study) are from `reports/world/land-12k-cost-1` and were measured outside Unity.

## Weak points first
- **The first start.** Today's land takes 3.2 to 3.8 s to make, the 12 km land 17.7 to 25.8 s (study, .NET). The forecast is about 95 s of black on the laptop. No Unity number exists yet.
- **Two computers may not make the same land.** .NET and Mono give different 12 km land on seed 1 (study). The cause is not found. Co-op cannot work until it is.
- **Today's crash point is wrong on the new land.** (8, -130) is 89 % water on 12 km seed 2 (study). The crash must move before anything can be played.
- **The start circle is not dry on every seed.** Seeds 2, 4 and 5 have up to 18 % water within 60 m of home (study). Valid means "a start was found", not "the crash fits".
- **Water stops at the detailed map.** A 4 km map gives water to about 2.8 km from home (seed 1, study). Past that there is none until it is streamed.
- **The forest changes how much wood and shelter there is.** I do not touch the wood, fire or cold rules, but the first night must be measured again in it.
- The day counts are estimates, in coder-session days. Coder 3's part of the crash move is not in them.

## Stages
| # | Stage | Days | Its gate |
|---|---|---|---|
| 1 | Switch `land12k` (OFF), the land patches, the start place, the edge round the land's own middle | 0.5 | **First gate**, below |
| 2 | First start measured in Unity on the home PC, then cut; the .NET against Mono cause found and mended | 1.5 to 2 | seconds of black, before and after; one fingerprint from both on seeds 1 to 8 |
| 3 | Low land in detail: 4 km map, the crash at the new start (with Coder 3), sleepers, patrol and rocks on 8 seeds | 1.5 to 2 | a dry, level start on 8 of 8 seeds; all sites found; the first-night numbers against today's |
| | **First playable, the same as (b)** | **3.5 to 4.5** | stills day and night |
| 4 | Dead tree forest, own switch `deadForest` (OFF), on either land | 1.5 to 2 | about 600 m wide; poles 2 to 5 m apart; hand rocks in it, big rocks only in the river; no ore; steady feels-like; a cut tree gives the wood it gives today |
| 5 | Laptop measures and mends (through the Lead) | 1 to 2 | black time, frame time |
| 6 | Tiers 2 to 4 coarse, massif, map wall, places for bosses and rail | 5 to 7 | each tier found on 8 of 8 seeds; walk from home to every tier |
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
