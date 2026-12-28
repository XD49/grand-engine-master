# ART-COMPOUND-1, second version: the low daughter as a compound, the high daughter as a fortress

A Blender study. Nothing is in Unity and nothing has been played.

New since the first version:
- The compounds are about 250 m across.
- One fortress stands on a 35 degree slope.
- A closed boss room lies under the melt house.
- A line of masts runs toward the mother.

The first version is kept in `v01/`.

## Weak points first

**The fortress**

1. **There is one fortress, and I placed its stations by hand.** The compounds come from a seed. The fortress does not yet. A second one would look the same.
2. **Nothing is built between flat ground and 35 degrees.** The rule for the ground in between is written below, not tested.
3. **It has 8 buildings, not 11.** This is Systems' smallest plant. Breaking belongs in the loading yard, the parts store in the joining hall and the cold yard in the waking house. Their machines are not drawn inside those three yet.
4. **From straight below, the front wall hides most of it.** Only the watch house, the stack and some roofs show. The picture below is taken from the rail bench at the corner, where the steps do show. It uses half the usual fog.
5. **From above it is one plain rectangle.** The steps give it its shape from the side, not from above.
6. **The slag tip lies against the right wall and makes that wall lower to climb.** My wall test does not count the slag. I guess about 3 m of wall is left there.
7. **It climbs 63 m from the lowest floor to the highest.** The Level Designer's worst site is 145 m. That needs more terraces, and I have not tried it.
8. **The lift that takes the charge up is only a closed shaft.** Nothing moves in it.

**The compound**

9. **The order of the stations never changes.** The seed changes turns, distances, yards, gates and wall. A player will learn the order after a few daughters. My proposal is to let the seed leave out up to three stations and swap some side branches. This is not built and waits for an answer.
10. **250 m is the long side only.** The short side is 154 to 240 m over 40 seeds. A flat circle of 250 m is too small for every one of the 40. They need 251 to 320 m, with 288 m in the middle. The Level Designer must count with that. The larger size adds yard and wall, not stations.
11. **The metal and the man do not take the same way.** Scrap and power go to the melt house by an overhead pipe. The man walks round through the product and casting halls, so the melt house stays deep. The power house therefore joins the melt house by pipe, not by a covered way as Systems asked.
12. **The product hall, casting hall and melt house make one long dark run.** No yard breaks it.
13. **From the back lots he can see two stations at once.** The rule "he does not see what comes next" is tested at the doors only.
14. **Three goods have no route of their own.** They are the crates from the loading yard to the parts store, the coal to the power house and the melt house, and her finished part back to the loading yard. The fortress lacks them too.

**Both**

15. **The boss room is a guess in size.** It is 25 x 20 m inside at most, and 7 m high. The furnace foot stands in the middle and takes 7 x 7 m of it. Nobody has given me the boss's size.
16. **Smoke from the stack and the power cable to every station are not drawn.** Systems wants both to be seen.
17. **The lamps, eyes, ears, wagons, gate leaves and frozen machines are stand-ins.** The frozen machines are not an enemy design. Nothing turns, sees or hears yet.
18. **Large walls are plain up close.** They need smaller pieces, dirt and damage.
19. **The melt house has cut corners, not rings, but from above it reads as a ring.** The director should say if that is too close.
20. **No dead daughter is drawn.**
21. **The director has not seen Systems' station list, nor the boss room and masts.** If they change, this changes.

## Three layouts

Same flat ground, same scale. A man is circled in red. The bar is 100 m. The masts leave from the watch house.

![seed 1](../layout_seed1.jpg)
![seed 2](../layout_seed2.jpg)
![seed 3](../layout_seed3.jpg)

| | seed 1 | seed 2 | seed 3 |
|---|---|---|---|
| Box round the wall | 227 x 255 m | 154 x 256 m | 255 x 205 m |
| Length of the outer wall | 1,162 m | 994 m | 1,064 m |
| Walk from a gate to the melt house | 220 m | 230 m | 242 m |
| The same from the low flap, counted from its inner side | 165 m | 182 m | 170 m |
| The same from the slag climb, counted from its inner side | 230 m | 252 m | 255 m |
| Smallest circle that holds it with its wall | 310 m | 277 m | 289 m |
| Blocks | 44,648 | 43,290 | 43,018 |
| Sensors on the wall | 48 | 43 | 44 |

## The compound at eye height, all on seed 2

The yard between the breaking yard and the product hall. The raised walk hides the way on.
![yard](../eye_yard_day.jpg)

The covered way from the product hall to the casting hall. The runner glows under the grate.
![covered way](../eye_covered_way_day.jpg)

The main gate from outside, with the masts and their cable overhead.
![wall and gate](../eye_wall_and_gate_day.jpg)

The closed room under the melt hall. The furnace foot stands in it. The hall above stays walkable.
![boss room](../eye_boss_room.jpg)

## The fortress

The same blocks and the same station buildings, on a 35 degree slope. Uphill is up in this picture.
![fortress from above](fortress_above.jpg)

From the rail bench at eye height. The rail enters low, through the gate on the left.
![fortress from below](fortress_from_below.jpg)

| Terrace | Floor | Stations |
|---|---|---|
| 1, lowest | 0 m | loading yard, waking house |
| 2 | 26 m | joining hall, watch house |
| 3 | 41 m | casting hall, product hall |
| 4, highest | 63 m | melt house with the boss room under it, power house |

- **Size:** 70 x 109 m on the map. The outer wall is 354 m long.
- **It works as a foundry.** The charge goes up once, by the lift, to the furnace. The hot metal then falls a terrace at a time: down a throat in the tall wall to the casting hall, and on.
- **He goes up against the metal.** One covered stair inside the rock leads to each terrace. The melt house is 269 m of walking from outside.
- **Few ways in:** the main gate, the rail gate, and one low drain he must crouch through. The drain is the short way: 210 m to the melt house instead of 269 m.
- **Its own security:** 11 lamps, 5 eyes and 4 ears.
- **The walls:** the front is 14 m high. The sides are 7 m over the floor inside or 6 m over the hill outside, whichever is higher.

## How a compound becomes a fortress

Look at how much the ground rises under one station, which is about 20 m deep. The degrees are my proposal.

| Ground | Rise under a station | What the rule does |
|---|---|---|
| 0 to 10 degrees | up to 3.5 m | Compound. Each station is levelled. Links get a few steps |
| 10 to 25 degrees | 3.5 to 9 m | Compound on terraces. Stations stay apart but line up along the slope. Yards that cross the slope become stairs |
| over 25 degrees | over 9 m | Fortress. The yards go. Stations stand side by side on terraces. The gap between two terraces shrinks to one 5 m band: tall wall, stair, wall. The outer wall becomes the retaining wall |

Three things change on the way to the fortress:
- The rail stays at the bottom, so a lift replaces the pipe from the breaking yard.
- The melt house goes to the top, because the metal can then run down.
- The 11 stations shrink to 8, because flat floor costs the most.

## The stations

The number is the order the metal moves.

| | Station | Shape that tells it apart | Footprint | Height |
|---|---|---|---|---|
| 1 | Loading yard | open, rail, platform, crane arms, toothed canopy | 37 x 17 m | 13 m to the crane |
| 2 | Breaking yard | open bins under forked cranes | 31 x 17 m | 14 m to the crane |
| 3 | Power house | three boilers in a row | 23 x 13 m | 12 m |
| 4 | Melt house | cut corners, the one stack, the boss room under it with its own stair and door | 35 x 35 m | 41 m |
| 5 | Casting hall | roof open over a pit 3 m deep | 33 x 18 m | 5 m |
| 6 | Product hall | tall frames through the roof | 19 x 17 m | 18 m |
| 7 | Parts store | closed, stepped bunker | 27 x 21 m | 8 m |
| 8 | Joining hall | long, saw-toothed roof | 45 x 15 m | 8 m |
| 9 | Waking house | stepped warm block by the main gate | 23 x 21 m | 15 m |
| 10 | Cold yard | open rows of fins with frozen machines | 31 x 25 m | 11 m |
| 11 | Watch house | tower with a wide head | 13 x 13 m | 24 m |

## The compound's wall and ways in

The wall is 7 m high, about four men, and 1 m thick. It follows the stations 7 m off. It is made from the same blocks.

| Way in | What it is |
|---|---|
| Rail gate | 5 m wide, at the loading yard, always beside the rail |
| Main gate | 7 m wide between two 12 m towers, with sliding leaves, at the waking house |
| Low flap | 2 m wide and 1.5 m high, crouch only, at the breaking yard. It is the short way to the heart, 152 to 263 m over 40 seeds. It is the one opening under the 2.4 m rule, and nobody has allowed that yet |
| Slag climb | a slag heap on both sides of the wall behind the melt house. It is not a short way to the heart: no door opens there, so he walks about as far as from a gate. This counts walking only, not climbing the melt house's own 11 m wall |
| Over the wall | the boss feels a step on any block of the wall, and that calls the raid (Systems). This includes the slag climb |
| Breach | proposal for a dead daughter only, not drawn |

A post stands about every 26 m along the wall. The posts carry lamp, eye, lamp, ear in turn. The lamps are warm orange, because white belongs to the Watcher. A cable runs round the outside under the top. There are no guns.

## The compound's rules, for a coder

1. Place the loading yard first. The rail always comes in from the same side.
2. Add the next station on the walking order: loading, breaking, product, parts store, joining, waking, cold.
3. Hang the side stations on: casting from product, melt from casting, power from product, watch from joining.
4. Join two stations with a covered way or with a yard. Both have at least one bend, so no door looks at the next.
5. A yard has a mass standing in the middle: a wall, a duct or a raised walk he can climb. At least one raised walk per daughter.
6. If a station does not fit, throw it again.
7. Lay the pipes from the breaking yard and the power house to the melt house, 14 m up, inside the wall only.
8. Draw the outer wall 7 m off everything. Fill narrow notches. Cut the gates where the wall runs straight.
9. Set a mast every 40 m from the watch house toward the mother.
10. Put slag heaps in the empty back lots.
11. Remove any block that hangs out more than 3 m from its support.
12. Throw away any layout whose long side is not about 250 m.
13. Run the tests. If one fails, throw the whole layout away and start again from the same seed.

**The tests:**
- Every door is reached on foot.
- The next door is not seen from a door.
- The melt house is the deepest place, counted from the two gates. Counted from the low flap it is not: the cold yard or the watch house is farther.
- Both pipes and all masts are there.
- The boss room is reached and has a whole ceiling.
- The wall is whole except at the gates.
- Nothing hangs in the air.
- There is a raised walk.

**Result on seeds 1 to 40:** all 40 end in a layout with no fault.
- The long side is 240 to 256 m.
- It takes retries. 8 of the 40 passed their first full build. In total 268 finished layouts were thrown away, 266 of them because a pipe found no way.
- From a door, at most 14 % of the next station's outside is seen. In the smaller version it was 9 %.
- My Python takes 7 to 167 seconds a seed, 17 in the middle. Make the layouts beforehand, not while the player waits.

The fortress passes the same kind of tests, with no fault.

## Counts, for the coder

| | seed 1 | seed 2 | seed 3 | fortress |
|---|---|---|---|---|
| Blocks | 44,648 | 43,290 | 43,018 | 37,309 |
| Plain cubes, can merge | 35,984 (81 %) | 34,680 (80 %) | 34,873 (81 %) | 31,986 (86 %) |
| Shaped pieces | 8,664 | 8,610 | 8,145 | 5,323 |
| Triangles as drawn here, cubes with cut edges | 234,217 | 226,492 | 225,481 | 139,323 |
| Triangles if the cubes are flat and merged | 112,555 | 110,032 | 107,124 | 57,201 |
| 16 m chunks | 213 | 217 | 202 | 148 |

- Merged cubes lose their cut edges. I have not rendered that look.
- After merging, the shaped pieces are the cost: about 94,000 triangles on seed 2. Half blocks and grates are most of it. A simpler half block is the first thing to save on.
- The counts leave out the ground, roof snow, rail, wagons, sensors, mast cable and frozen machines.
- Textures are the block kit's own set at 64 px/m, listed with sizes in ART-KIT-2. This study adds none.

## Files

`ArtSource/Buildings/Blocks/compound_v02/`
- `stations.py`: the eleven buildings and the boss room.
- `compound.py`: the compound's rules and tests.
- `fortress.py`: the fortress and its tests.
- `count.py`: the counts.
- `openings.py`: the walks from the two small openings, and the circle round the wall.
- `map.py`, `find_view.py`: a quick map of a seed, and viewpoints.
- `compound_scene.py`, `eyes.py`, `sheet.py`: the pictures.
- `Compound_seed2_v02.blend`, `Fortress_v02.blend`: the scenes.

`compound_v01/` is the first version, unchanged.
