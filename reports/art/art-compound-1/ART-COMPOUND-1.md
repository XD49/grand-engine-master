# ART-COMPOUND-1, seventh version: three variants of every station

A Blender study. Nothing is in Unity and nothing has been played.

**Stopped here, 27 December:** Art is paused. The fortress and the station variants are both finished, nothing is half done, and the Checker has not checked either yet.

New since the sixth version:
- Each of the other eight stations has two more hand-made variants. Now all eleven stations have three.
- 24 whole layouts were tested with them. All 24 end with no fault.
- The connection rule and the fortress are unchanged.

The sixth version is kept in `v06/`, with its pictures.

## Decided since (27 December)

- **The machines build with a foundation block.** The swarm cannot break it, and the player makes it later. The fortress here is now built with it.
- **The one shared rail lies on the ground,** with a toothed track where it is steep. It does not hang. No picture here shows a toothed track: this rail comes in level along the hill.

## Weak points first

**The variants**

1. **From the ground the variants look more alike than from above.** They share the same kind of wall, and most of the difference stands on the roof. It is weakest at the power house, casting hall and parts store.
2. **Several are very dark inside:** power house B, product hall B and C, watch house B and C, and the joining halls. In the power house and the product hall the fire hardly shows from where he comes in.
3. **The watch house has no way up.** None of the three has a stair or a ladder. A has four posts round a pipe in an empty room, B and C one thick post. The difference is nearly all outside.
4. **The ladle in casting hall B is hard to see.** No picture here shows it clearly.
5. **The three melt houses share one heart.** Furnace, stack, boss room and stair are the same blocks in all.
6. **Nothing moves.** Press, hammer, ladle and cranes are blocks that stand still. What stands on racks and benches are plain stand-ins.
7. **There is no rule against meeting the same variant twice in a row.** The seed picks freely. Over the 24 seeds watch house B came 14 times and parts store C only once.
8. **The orange slots are still the strongest thing on many walls.** They may make different houses look more alike than they are.
9. **The masts of the cable have a bar near the top.** From far off that could read as a cross. I have not changed them. The mast in breaking yard C did read as a cross, and I changed that one.

**The layouts**

10. **Finding a layout is too slow for the game.** Of the 24 seeds, half took more than 27 seconds here, with eight running at once. The slowest took 6 minutes. Nearly always a pipe found no way, and 1,194 finished layouts were thrown away for it. After 120 of them the seed picks its order again. The game needs a quicker way to lay the pipes, or seeds that are built beforehand.
11. **The pictures of the three states are old.** They are from the fourth version, before any variants.
12. **At most 21 % of the next station can be seen from a door,** over the 24 seeds.
13. **Some things still never change:** the rail comes in at the loading yard, the main gate is at the waking house, and product hall, casting hall and melt house follow each other. The work needs that.
14. **The connection rule holds for the compound only.** The fortress stacks its stations and has its own joints.

**Still true from before**

15. **Some of a left-out station's work is drawn in its neighbour:** scrap bins on the loading platform, a rack at the joining bench, two cooling fins in the waking house. It is only a little.

**Still open from the fourth version**

16. Crippled looks too much like running from above. The burnt melt house shows no scorch. Only the kind struck by the rebels is drawn, not the starved one. Of the dead, only the beaten kind is drawn, not Systems' tidy one that was shut down with its gates closed. Systems also says half of a crippled one's lamps are dark. On seed 1 of the fourth version 28 of 41 lamps, eyes and ears are out, which is more.
17. **The fortress on foundation block has these weak points:**
    - **A pile of machines 5 m high still bites pieces off.** The worst place drops 72 blocks. The worst places are at the outer wall and towers.
    - **The player cannot bring it down from below either.** The way in is through the gates, or over the wall.
    - **It is dark and heavy.** From the front the walls and the foundation run together into one dark mass, and the stones show only close by.
    - **It uses very many foundation blocks:** 37,000 to 43,000. With Systems' stand-in price of 8 stones each, a player could never build like this.
    - **278 to 338 extra piers** stand under floors that would else fall. They were placed by the rule, not by hand, and they crowd some of the ways under the floors.
    - **The look of the block is my proposal:** big field stones in dark poured concrete. Nobody has approved it.
    - **Where the rail comes from is not drawn.** It simply ends in the picture. The bank is solid block, about 16 m high at its highest.
    - Only seed 1 was rendered. The other seeds were only tested.
18. In the fortress the melt house is the deepest place on only 6 of 12 seeds. On seeds 2, 5, 8 and 11 it is the watch house, on 4 and 9 the power house. My test accepts that, and I called it milder than it is on the last page.
19. All fortresses share one shape. Lift and drain are not solved. Only an even slope of 35 degrees was tried.
20. The machine beam is a stand-in rule. Systems has not taken it in. It also allows two things I had not said: a beam may rest on a wall that another beam carries, and a beam with one end on nothing passes as a plain overhang. I counted both on the old fortress and not again on this one.
21. The low flap and the drain are 1.5 m high, under the 2.4 m rule. Nobody has allowed it.
22. Lamps, eyes, ears, wagons, gate leaves and frozen machines are stand-ins. Large walls are plain up close.
23. Coal, crates and her finished part have no route of their own.
24. **"Nothing hangs in the air" is true only after a clean-up.** The build first takes away what hangs out too far: 52, 76 and 42 blocks on compound seeds 2, 12 and 22, and 60 to 68 on the fortresses. Melt house A alone has 26 such blocks as I drew it. The other 32 variants have none.

## Fog in the pictures

- Eye views of the compound and the inside views: the usual fog of the white day.
- Every fortress view at eye height, from the front and from below: **half the usual fog.** In the usual fog her top does not show. So her depth is not shown for a normal white day.
- The fortress from the side, and everything from above: almost no fog.
- The rows of three variants from outside: about a seventh of the usual fog.

## The connection rule

**In one sentence:** every module has the same kind of door at the same height, so the door of any module fits the door of any other.

**What that does not mean**
- Not every order is allowed. Product hall, casting hall and melt house must follow each other, and `order.py` holds the other limits.
- The loading yard has doors at its back only.
- Only four stations have pipe ends: loading yard, breaking yard, power house and melt house.
- Only the loading yard has a rail end.

A module is a station with its variant. Its floor is level, at height 0. The grid is 1 m. A module may be turned by quarter turns.

| Joint | Size | Height | Where on a module |
|---|---|---|---|
| **Door** | 3 m wide, 3 m high, in a wall 1 m thick | sill at the floor, 0 m | on any allowed side, 5 m or more from a corner. At the melt house 13 m, because its corners are cut |
| **Room behind a door** | 3 m deep, 3 m high, kept free | floor under all of it | behind every place where a door may come |
| **Covered way** | 3 m wide, 3 m high inside | its floor lies one block under the door's sill | touches the door, turns twice before the next door |
| **Yard** | open, with a hood 5 m wide and 4 m deep over the door | 3 m clear under the hood | same door as a covered way |
| **Hot end** | bars over the runner in the floor | in the floor, on the door's middle line | only product hall to casting hall, and casting hall to melt house |
| **Pipe end** | one block | comes in 14 m up, then straight down | on the station's middle, or up to 6 m beside it, on something solid 3 to 14 m high with nothing over it |
| **Rail end** | a strip 5 m wide along the front | 5 m clear over it | loading yard only. So its doors are only at its back |

**What follows from it**
- The rule cuts the door where the layout needs it. The hand-made module only keeps those places free.
- A new variant fits everywhere when it passes the test. Nothing else has to change.
- A variant may have another footprint. The double joining hall is 35 x 21 m instead of 45 x 15 m.

**The test (`joints.py`):** every station, every variant, in all four turns. 1,543 door places, no fault. 457 of them were tried a second time with a neighbour's work inside, which makes 2,000. What falls when a door is cut was tried at three places on each side. The worst is 12 roof blocks, at loading yard A. That is exactly the limit I set, so there is no room left there. Among the 16 new variants the worst is 4.

**What the test does not cover:** the hot end, the covered way and the yard's hood. They are only tried as part of whole layouts.

## Eleven stations, three variants each

**How to read the pictures**
- Top: A, B and C from outside, left to right, with a man for scale.
- Below, for the eight new ones: B and C at eye height inside.
- Inside A is not shown for these eight. It is unchanged.

**Breaking yard.** The same in all: low wall, open top, scrap under something that lifts.
![breaking yard](variants_break.jpg)

**Power house.** The same in all: small and closed, hot bodies through the roof.
![power house](variants_power.jpg)

**Casting hall.** The same in all: low, with the pit 3 m deep and two stairs into it.
![casting hall](variants_cast.jpg)

**Product hall.** The same in all: square and tall, a great frame through the roof.
![product hall](variants_make.jpg)

**Parts store.** The same in all: blind walls, no fire slot.
![parts store](variants_store.jpg)

**Waking house.** The same in all: warm fire he can walk round, by the main gate.
![waking house](variants_wake.jpg)

**Cold yard.** The same in all: open, grey, no fire.
![cold yard](variants_cold.jpg)

**Watch house.** The same in all: the thin tall one, slots up high on all sides.
![watch house](variants_watch.jpg)

| | What is different | Footprint | Top | Blocks | Triangles as drawn |
|---|---|---|---|---|---|
| Breaking yard A | three forked cranes over bins | 31 x 17 m | 11 m | 1,374 | 5,850 |
| Breaking yard B, new | one great press across the yard, scrap waiting beside it | 31 x 17 m | 15 m | 1,746 | 5,780 |
| Breaking yard C, new | a scrap heap and one mast with a counterweight | 31 x 17 m | 15 m | 1,374 | 5,658 |
| Power house A | three upright boilers | 25 x 13 m | 12 m | 1,507 | 4,554 |
| Power house B, new | one long boiler lying on saddles, a chimney at its end | 25 x 13 m | 14 m | 1,444 | 4,746 |
| Power house C, new | an oven that climbs in three steps | 25 x 13 m | 14 m | 1,613 | 4,582 |
| Casting hall A | a long slit in the roof | 33 x 18 m | 5 m | 1,674 | 10,564 |
| Casting hall B, new | three frames stand in the pit and out of the roof, a ladle hangs in the middle | 33 x 18 m | 10 m | 1,872 | 11,868 |
| Casting hall C, new | a walk crosses the pit, a raised roof with fire slots over it | 33 x 18 m | 9 m | 2,072 | 12,108 |
| Product hall A | two frames | 19 x 17 m | 18 m | 1,671 | 7,018 |
| Product hall B, new | four columns carry a heavy crown, the ram hangs from it | 19 x 17 m | 19 m | 1,815 | 8,146 |
| Product hall C, new | one tower off the middle, its hammer reaches over the anvil | 19 x 17 m | 18 m | 1,707 | 7,278 |
| Parts store A | stepped bunker | 21 x 27 m | 8 m | 2,279 | 6,762 |
| Parts store B, new | four square silos through a low roof, a cross of passages between them | 21 x 27 m | 12 m | 2,625 | 7,062 |
| Parts store C, new | five high ribs over the roof, racks between them | 21 x 27 m | 10 m | 1,945 | 10,038 |
| Waking house A | one stepped block | 23 x 21 m | 15 m | 2,448 | 7,566 |
| Waking house B, new | two ovens over a hot aisle, joined high up | 23 x 21 m | 16 m | 2,513 | 8,110 |
| Waking house C, new | a broad hearth with a stack on each corner | 23 x 21 m | 15 m | 2,307 | 7,786 |
| Cold yard A | rows of tall fins | 31 x 25 m | 11 m | 2,019 | 17,618 |
| Cold yard B, new | six upright drums, pipes from one to the next | 31 x 25 m | 12 m | 2,566 | 8,470 |
| Cold yard C, new | rows of frames carry a bed of cold pipe overhead | 31 x 25 m | 11 m | 1,598 | 19,086 |
| Watch house A | wide head on a thick shaft | 13 x 13 m | 24 m | 2,276 | 10,506 |
| Watch house B, new | three stages, each thinner than the one under it | 13 x 13 m | 24 m | 1,463 | 4,930 |
| Watch house C, new | a head on four legs over a low house, sky between them | 13 x 13 m | 24 m | 2,149 | 7,274 |

### The three from the fifth version

Top: from outside, all three in one picture. Below: at eye height inside.

**Loading yard.** The same in all: rail, three wagons, long platform with steps, wall at the back.
![loading yard](variants_load.jpg)

**Melt house.** The same in all: cut corners, one stack, the furnace, the boss room under it.
![melt house](variants_melt.jpg)

**Joining hall.** The same in all: long, a roof in teeth, benches down its length.
![joining hall](variants_join.jpg)

| | What is different | Footprint | Top | Blocks | Triangles as drawn |
|---|---|---|---|---|---|
| Loading A, canopy | toothed roof on forked posts, two crane arms | 37 x 17 m | 13 m | 1,365 | 8,380 |
| Loading B, bridge crane | three frames over rail and platform, a crane that runs on two beams | 37 x 17 m | 13 m | 1,339 | 6,898 |
| Loading C, hoppers | two fat bins with chutes over the wagons, low roof | 37 x 17 m | 14 m | 1,838 | 7,652 |
| Melt A, round | one wall 11 m high, open top | 35 x 35 m | 41 m | 7,015 | 23,672 |
| Melt B, stepped | low skirt, then a drum to 17 m | 35 x 35 m | 41 m | 7,673 | 28,266 |
| Melt C, finned | low wall, four great fins that lean on the stack | 35 x 35 m | 41 m | 7,785 | 24,990 |
| Joining A, one long bench | one bench, the way beside it | 45 x 15 m | 8 m | 2,680 | 10,610 |
| Joining B, double | shorter and wider, two benches, the way between | 35 x 21 m | 8 m | 2,918 | 11,282 |
| Joining C, spine | three bench islands, a hoist line that breaks through the roof | 45 x 15 m | 12 m | 2,495 | 12,998 |

## Three layouts from three seeds

Same flat ground, same scale. A man is circled in red. The bar is 100 m.

![seed 2](layout_seed2.jpg)
![seed 12](layout_seed12.jpg)
![seed 22](layout_seed22.jpg)

| | seed 2 | seed 12 | seed 22 |
|---|---|---|---|
| Loading yard | B, bridge crane | C, hoppers | A, canopy |
| Melt house | C, finned | A, round | B, stepped |
| Joining hall | A, one long bench | B, double | C, spine |
| Breaking yard | none | A, forked cranes | none |
| Power house | A, three boilers | A, three boilers | C, stepped oven |
| Casting hall | A, long slit | A, long slit | C, raised roof |
| Product hall | A, two frames | B, four columns | C, hammer |
| Parts store | none | B, silos | none |
| Waking house | B, two ovens | C, four stacks | B, two ovens |
| Cold yard | A, tall fins | A, tall fins | none |
| Watch house | C, four legs | A, wide head | C, four legs |
| Left out | breaking yard, parts store | nothing | breaking yard, parts store, cold yard |
| Box round the wall | 225 x 249 m | 249 x 194 m | 243 x 156 m |
| Walk from a gate to the melt house | 259 m | 255 m | 202 m |
| Blocks | 41,047 | 46,776 | 36,747 |
| Triangles, cubes merged | 109,778 | 119,420 | 92,476 |

**Test on seeds 1 to 24:** all 24 end in a layout with no fault. The box round the wall is 241 to 256 m on the long side and 156 to 232 m on the short side. All 24 have a different mix of variants, and every variant was used at least once. The fifth version was tested on 40 seeds. I ran fewer this time.

**In the yards, at eye height**

Seed 2: watch house C on its four legs, joining hall A on the right.
![yard, seed 2](eye_yard_seed2.jpg)
Seed 12: casting hall A on the right, product hall B far off on the left.
![yard, seed 12](eye_yard_seed12.jpg)
Seed 22: joining hall C with its hoist line, power house C on the right.
![yard, seed 22](eye_yard_seed22.jpg)

**The boss room** under the melt house on seed 12, with its ceiling on machine beams.
![boss room](eye_boss_room_seed12.jpg)

## The same station, three daughters

**The loading yard, from the same spot by the rail.** Seed 2, seed 12, seed 22.
![loading, seed 2](eye_loading_seed2.jpg)
![loading, seed 12](eye_loading_seed12.jpg)
![loading, seed 22](eye_loading_seed22.jpg)

**The melt house, from a good view of it inside the wall.** Seed 2, seed 12, seed 22.
![melt, seed 2](eye_melt_seed2.jpg)
![melt, seed 12](eye_melt_seed12.jpg)
![melt, seed 22](eye_melt_seed22.jpg)

**How the order is picked** has not changed. The rules allow 816 orders, not counting which links are yards. Seeds 1 to 40 give 33 different ones as first picked, or 39 when the yards are counted too. That was counted for the fifth version. The variants come on top: three choices for each station that is there.

## One daughter, three states

These pictures and numbers are from the fourth version. The seeds give other layouts now. The states were run again on seeds 2, 12 and 22 with the new variants, crippled and dead: no fault.

All three are seed 1. The pictures at eye height are from nearly the same place.

**Running**
![running, eye](eye_running.jpg)

**Crippled, struck by the rebels**
![crippled, above](state_crippled.jpg)
![crippled, eye](eye_crippled.jpg)

**Dead**
![dead, above](state_dead.jpg)
![dead, eye](eye_dead.jpg)

| | Running | Crippled | Dead |
|---|---|---|---|
| Cold stations | none | melt house, casting hall, loading yard, product hall | all |
| Still at work | all | power, watch, waking, joining, cold yard | none |
| Breaches in the wall | 0 | 1 | 3 |
| Holes in roofs and walls | 0 | 11 | 27 |
| Lamps, eyes and ears that are out | 0 | 28 of 41 | all |
| Snow in the yards | no | no | yes |
| Rail | whole | whole | mostly under snow |
| Blocks | 40,039 | 39,966 | 39,306 |

- A state is a last step on a finished layout. The same seed gives the same daughter in all three.
- The way to the boss room was tested again in all three, and nothing hangs in the air.
- This follows the states of SYS-LANDMARKS-1, version 4.

## The fortress, from a seed

It stands on an even slope of 35 degrees. All pictures show seed 1. It does not use the new variants yet.

From below, with a man at the foot of the front.
![from below, close](fortress_low.jpg)

Straight up the hill, from 60 m.
![from below](fortress_from_below.jpg)

At the front, in half the usual fog.
![front](fortress_front.jpg)

Under the floors, between the foundation walls. The man stands in the middle, in the shade. The gate steps are behind him.
![under the floors](fortress_under_floors.jpg)

The rail on its bank of foundation block, coming off the hill to the rail gate.
![the rail](fortress_rail_bank.jpg)

From the side, and from above with uphill up.
![side](fortress_side.jpg)
![from above](fortress_seed1.jpg)

**Is the biting-through fault gone?** Yes for single machines, and nearly for a pile of them.

The test goes to each 3 x 3 m square of ground and bites away everything breakable within reach. Then it counts what falls. It tries one square at a time, not several attacks at once.

| | Squares with something to bite | Nothing falls | Worst place |
|---|---|---|---|
| Before, seed 1, reach 2 m | 612 | 283 | 380 blocks |
| Now, seed 1, reach 2 m | 55 | 46 | 24 blocks |
| Now, seed 2, reach 2 m | 57 | 49 | 24 blocks |
| Now, seed 3, reach 2 m | 59 | 50 | 24 blocks |
| Now, seed 1, a pile 5 m high | 251 | 162 | 61 blocks |
| Now, seed 2, a pile 5 m high | 285 | 182 | 72 blocks |
| Now, seed 3, a pile 5 m high | 276 | 175 | 72 blocks |

- At reach 2 m the 24 blocks are outside the fortress. Under the floors at most 4 fall, and from the outer wall and the towers none.
- The last page said 1,088 blocks. That was an older test that took a whole pier away. This table uses one test for both.

**Triangles, cubes merged**

| | seed 1 | seed 2 | seed 3 |
|---|---|---|---|
| Before | 304,844 | 391,096 | 432,437 |
| Now | 81,802 | 84,959 | 92,350 |
| Blocks before | 66,267 | 71,888 | 77,942 |
| Blocks now | 74,618 | 79,184 | 85,136 |
| Of these foundation blocks | 37,434 | 39,855 | 42,577 |

The saving comes from the machine beams. Plain walls merge into large faces, and beams do not. The counts leave out the ground, snow, rail and wagons.

**What carries it now**
- Walls of foundation block run up the hill, 2 m thick with 6 m between them. They reach from one block deep in the rock up to the floor.
- Openings are left only where the beam over them hangs 7 m or more above the ground, out of reach of a 5 m pile. There are 35 on seed 1.
- Towers, gate piers and the front steps are foundation block up to floor height. Above the floors everything is ordinary block and can be broken.

**Test on seeds 1 to 12:** all 12 end with no fault.
- Every door and the boss room are reached on foot.
- Nothing hangs in the air after a clean-up of 60 to 68 blocks. Nothing is cut into the hill, except that the foundation is set one block into the rock.
- No foundation block stands over a gap.

| | seed 1 | seed 2 | seed 3 |
|---|---|---|---|
| On the map | 70 x 109 m | 81 x 109 m | 82 x 115 m |
| Stations | 8 | 8 | 9, with the parts store |
| Floor heights | 0, 13, 30, 59 m | 0, 13, 30, 59 m | 0, 18, 34, 63 m |

## How the ground picks the form

Nothing is cut into the hill. The two ways and "posts stand in the ground" are the director's word. So is the limit of 35 degrees. The other degrees are proposals.

| Ground | Rise under a 20 m station | What the rule does |
|---|---|---|
| 0 to 10 degrees | up to 3.5 m | Compound. Each station keeps one level floor on short posts. Links get a few steps |
| 10 to 25 degrees | 3.5 to 9 m | Compound. Each station stands level on posts, or splits into two or more levels where posts get long. Yards that cross the slope become steps |
| 25 to 35 degrees | 9 to 14 m | Fortress. The yards go. Stations stand side by side on terraces, on walls of foundation block, with one covered stair between terraces |
| over about 35 degrees | over 14 m | Nothing stands without a cut into the rock. The director has decided this limit |

Only the 35 degree case is built as a whole plant.

Three things change on the way to the fortress:
- The rail stays at the bottom on a bank of foundation block, so a lift replaces the pipe from the breaking yard.
- The melt house goes to the top, because the metal can then run down.
- The 11 stations shrink to 8 or 9, because flat floor costs the most.

## The stations

The number is the order the metal moves.

| | Station | Shape that tells it apart | Footprint | Height |
|---|---|---|---|---|
| 1 | Loading yard | open, rail with wagons, long platform | 37 x 17 m | 13 to 14 m |
| 2 | Breaking yard | open, scrap under a crane or press | 31 x 17 m | 11 to 15 m |
| 3 | Power house | hot bodies through a low roof | 25 x 13 m | 12 to 14 m |
| 4 | Melt house | cut corners, the one stack, the boss room under it with its own stair and door | 35 x 35 m | 41 m |
| 5 | Casting hall | roof open over a pit 3 m deep | 33 x 18 m | 5 to 10 m |
| 6 | Product hall | a tall frame through the roof | 19 x 17 m | 18 to 19 m |
| 7 | Parts store | closed, blind walls | 27 x 21 m | 8 to 12 m |
| 8 | Joining hall | long, saw-toothed roof | 45 x 15 m, the double one 35 x 21 m | 8 m, the spine 12 m |
| 9 | Waking house | warm, by the main gate | 23 x 21 m | 15 to 16 m |
| 10 | Cold yard | open, grey, frozen machines | 31 x 25 m | 11 to 12 m |
| 11 | Watch house | the thin tall tower | 13 x 13 m | 24 m |

## The compound's wall and ways in

The wall is 7 m high, about four men, and 1 m thick. It follows the stations 7 m off. It is made from the same blocks.

| Way in | What it is |
|---|---|
| Rail gate | 5 m wide, at the loading yard, always beside the rail |
| Main gate | 7 m wide between two 12 m towers, with sliding leaves, at the waking house |
| Low flap | 2 m wide and 1.5 m high, crouch only, at a back station the seed picks: most often the breaking yard, else the power house, watch house, joining hall or parts store. In the third version it was the short way to the heart. I did not count that again. It is the one opening under the 2.4 m rule, and nobody has allowed that yet |
| Slag climb | a slag heap on both sides of the wall behind the melt house. It is not a short way to the heart: no door opens there, so he walks about as far as from a gate. This counts walking only, not climbing the melt house's own 11 m wall |
| Over the wall | the boss feels a step on any block of the wall, and that calls the raid (Systems). This includes the slag climb |
| Breach | only in a crippled (one) or dead (three) daughter |

A post stands about every 26 m along the wall. The posts carry lamp, eye, lamp, ear in turn. The lamps are warm orange, because white belongs to the Watcher. A cable runs round the outside under the top. There are no guns.

## The rules, for a coder

**Compound**
1. Pick the order first (`order.py`): what is left out, what hangs on what, yard or covered way. Then pick one of three variants for each station (`variants.py`).
2. Place the loading yard. The rail always comes in from the same side.
3. Add the next station of the order, with at least one bend between, so that no door looks at the next.
4. A yard has a mass standing in the middle: a wall, a duct or a raised walk he can climb. At least one raised walk per daughter.
5. If a station does not fit, throw it again.
6. Lay the pipes to the melt house, 14 m up, inside the wall only.
7. Draw the outer wall 7 m off everything. Fill narrow notches. Cut the gates where the wall runs straight.
8. Set a mast every 40 m from the watch house toward the mother. Put slag heaps in the empty back lots.
9. Remove any block that hangs out more than 3 m from its support.
10. Run the tests. If one fails, throw the layout away and start again from the same seed. After 120 thrown away, the seed picks its order again.
11. Last, put the state on it: running, crippled or dead.

**Fortress**
1. The seed picks left or right for the rail, which station stands on which terrace, their places, doors and stairs.
2. Floors are set level. Walls of foundation block carry them. Openings get beams, only out of reach. Where a floor would fall, a 2 x 2 foundation pier goes under it.
3. The front wall steps at three heights, with towers of different heights.
4. Run the same tests. If one fails, throw the doors and stairs again, after 12 throws the houses too.

**Machine beam:** it stands when both ends rest on something and it is at most 16 m long. A floor reaches 3 m from it.

**The tests:** every door reached on foot, the next door not seen from a door, the boss room reached with a whole ceiling, the wall whole except at the gates, pipes and masts there, nothing hanging in the air.

## Counts, for the coder

| | seed 2 | seed 12 | seed 22 | seed 2 crippled | seed 2 dead |
|---|---|---|---|---|---|
| Blocks | 41,047 | 46,776 | 36,747 | 40,936 | 40,054 |
| Plain cubes, can merge | 33,064 (81 %) | 37,601 (80 %) | 29,419 (80 %) | not counted | not counted |
| Triangles as drawn here | 221,150 | 250,432 | 193,272 | not counted | not counted |
| Triangles, cubes flat and merged | 109,778 | 119,420 | 92,476 | not counted | not counted |
| 16 m chunks | 215 | 223 | 180 | not counted | not counted |

- Half blocks and grates still cost the most after merging.
- Merged cubes lose their cut edges. I have not rendered that look.
- The counts leave out the ground, roof snow, rail, wagons, sensors, mast cable and frozen machines.
- One new texture, for the foundation block, in `fortress_v04/tex`. The others are the block kit's own at 64 px/m, listed with sizes in ART-KIT-2.
- The fortress counts are in its own section.

## Files

`ArtSource/Buildings/Blocks/compound_v05/`
- `joints.py`: the connection rule and its test. `stations.py`: variant A of every station, boss room and beam. `variants.py`: the variants of loading yard, melt house and joining hall, and the picking. `variants2.py`: the 16 new ones.
- `order.py`: the orders. `compound.py`: rules and tests. `states.py`: crippled and dead.
- `variant_scene.py`: one station alone, or its three variants in a row. `run_variants.sh` starts it, `sheets.py` puts the pictures together.
- `count.py`, `map.py`, `find_view.py`: counts, a quick map, viewpoints. `count.py` needs `../fortress_v03` on Python's path.
- `compound_scene.py`, `eyes.py`, `sheet.py`, `run.sh`: the pictures.
- `Compound_seed2_v05.blend`.
- `CACHE=<folder>` keeps finished layouts. Empty that folder after any change to the rules.

`ArtSource/Buildings/Blocks/fortress_v04/`: the fortress on foundation block.
- `fortress.py`: rules and tests. `bite.py`: the bite test, also for the old one. `count.py`: triangles.
- `make_tex.py`, `tex/`: the look of the foundation block, 64 px/m.
- `fortress_scene.py`, `eyes.py`, `run.sh`: the pictures. `Fortress_seed1_v04.blend`.

`fortress_v03/`: the fortress before. `compound_v04/`: the compound with variants of three stations.
