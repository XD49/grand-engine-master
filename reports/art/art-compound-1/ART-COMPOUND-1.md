# ART-COMPOUND-1: the daughter as a walled plant of eleven stations

A Blender study. Nothing is in Unity and nothing has been played.

## Weak points first

1. **The order of the stations never changes.** The seed changes turns, distances, yards, gates and wall. It does not change which station follows which. Seeds 1 and 3 look close to mirror images from above. After a few daughters a player will know that the casting hall comes after the product hall. My proposal is to let the seed leave out up to three stations and swap some side branches; this is not built.
2. **The metal and the man do not take the same way.** Scrap and power go to the melt house overhead, by the pipe bridge. The man walks round through the product hall and the casting hall. I did this so that the melt house, the heart, is always the deepest place. The cost: the power house joins the melt house by pipe, not by touching or by a covered way, as Systems asked.
3. **Crates from the loading yard to the parts store have no route of their own.**
4. **The product hall, casting hall and melt house make one long dark run.** Two covered ways and three stations follow each other with no yard between. Only the open roofs over the casting pit and round the melt house break it.
5. **From the back lots he can see two stations at once.** The rule "he does not see what comes next" is tested at the doors only. The stack and the watch house are seen from almost everywhere, on purpose, as landmarks.
6. **The lamps, eyes, ears, wagons, gate leaves and frozen machines are stand-ins.** They hold the room for the real shapes. The frozen machines are not an enemy design. Nothing on the wall turns, sees or hears yet.
7. **Large walls are plain up close.** They need the kit's smaller pieces, dirt and damage. The melt house has cut corners, not rings, but from above it reads as a ring shape. The director should say if that is too close to a ring.
8. **Flat ground only.** On a slope the wall and the covered ways would need steps, and I have not tried it.
9. **No dead daughter is drawn.** The breach in its wall is only a proposal below.
10. **Systems' station list has not been seen by the director.** If it changes, the plan changes.

## Three layouts

Same flat ground, same scale. A man is circled in red. The bar is 100 m.

![seed 1](layout_seed1.jpg)
![seed 2](layout_seed2.jpg)
![seed 3](layout_seed3.jpg)

| | seed 1 | seed 2 | seed 3 |
|---|---|---|---|
| Box round the wall | 209 x 198 m | 158 x 204 m | 211 x 207 m |
| Length of the outer wall | 1,122 m | 864 m | 1,148 m |
| Walk from a gate to the heart | 238 m | 245 m | 240 m |
| Blocks | 41,914 | 39,048 | 41,442 |
| Sensors on the wall | 49 | 37 | 49 |

## At eye height, all on seed 2

The yard: the watch house and the joining hall, two different stations.
![yard](eye_yard_day.jpg)

The covered way from the product hall to the casting hall, with the next door ahead. The runner glows under the grate.
![covered way](eye_covered_way_day.jpg)

Outside the wall at the main gate: lamps, eyes and ears on their posts, and only the stack and roofs above the wall.
![wall and gate](eye_wall_and_gate_day.jpg)

## The size I would pick

About 150 to 210 m a side, with all 11 stations. I would build seed 2 first, because it is the most compact.
- The heart is about 240 m from the nearest gate. That is long enough to get lost in.
- A smaller box leaves no room for the bends that hide the next door.
- A larger one adds only empty yard and wall.

## The stations

The number is the order the metal moves.

| | Station | Shape that tells it apart | Footprint | Height |
|---|---|---|---|---|
| 1 | Loading yard | open, rail, platform, crane arms, toothed canopy | 37 x 17 m | 13 m to the crane |
| 2 | Breaking yard | open bins under forked cranes | 31 x 17 m | 14 m to the crane |
| 3 | Power house | three boilers in a row | 23 x 13 m | 12 m |
| 4 | Melt house | cut corners, the one stack | 35 x 35 m | 41 m |
| 5 | Casting hall | roof open over a pit 3 m deep | 33 x 18 m | 5 m |
| 6 | Product hall | tall frames through the roof | 19 x 17 m | 18 m |
| 7 | Parts store | closed, stepped bunker | 27 x 21 m | 8 m |
| 8 | Joining hall | long, saw-toothed roof | 45 x 15 m | 8 m |
| 9 | Waking house | stepped warm block by the main gate | 23 x 21 m | 15 m |
| 10 | Cold yard | open rows of fins with frozen machines | 31 x 25 m | 11 m |
| 11 | Watch house | tower with a wide head | 13 x 13 m | 24 m |

## The wall and the ways in

The wall is 7 m high, about four men, and 1 m thick. It follows the stations 7 m off. It is made from the same blocks.

| Way in | What it is |
|---|---|
| Rail gate | 5 m wide, at the loading yard, always beside the rail |
| Main gate | 7 m wide between two 12 m towers, with sliding leaves, at the waking house |
| Low flap | 2 m wide and 1.5 m high, crouch only, at the breaking yard. It is the one opening under the 2.4 m rule |
| Slag climb | a slag heap on both sides of the wall behind the melt house. It is a short way to the heart, so Systems may want to guard it or cut it |
| Breach | proposal for a dead daughter only, not drawn |

A post stands about every 26 m along the wall. The posts carry lamp, eye, lamp, ear in turn. The lamps are warm orange, because white belongs to the Watcher. A cable runs round the outside under the top. There are no guns.

## The rules, for a coder

1. Place the loading yard first. The rail always comes in from the same side.
2. Add the next station on the walking order: loading, breaking, product, parts store, joining, waking, cold.
3. Hang the side stations on: casting from product, melt from casting, power from product, watch from joining.
4. Join two stations with a covered way or with a yard. Both have at least one bend, so no door looks at the next.
5. A yard has a mass standing in the middle: a wall, a duct or a raised walk he can climb. At least one raised walk per daughter.
6. If a station does not fit, throw it again.
7. Lay the pipes from the breaking yard and the power house to the melt house, 14 m up, inside the wall only.
8. Draw the outer wall 7 m off everything. Fill narrow notches. Cut the gates where the wall runs straight.
9. Put slag heaps in the empty back lots.
10. Remove any block that hangs out more than 3 m from its support.
11. Run the tests. If one fails, throw the whole layout away and start again from the same seed.

**The tests:**
- Every door is reached on foot.
- The next door is not seen from a door.
- The melt house is the deepest place.
- Both pipes are there.
- The wall is whole except at the gates.
- Nothing hangs in the air.
- There is a raised walk.

**Result on seeds 1 to 40:** all 40 end in a layout with no fault. It takes retries. 11 of the 40 passed their first full build. In total 123 finished layouts were thrown away, 122 of them because a pipe found no straight way. From a door, at most 9 % of the next station's outside is seen. My Python takes 5 to 71 seconds a seed, 17 in the middle. That is too slow to run while the player waits, so make the layouts beforehand or write it faster.

## Counts, for the coder

| | seed 1 | seed 2 | seed 3 |
|---|---|---|---|
| Blocks | 41,914 | 39,048 | 41,442 |
| Plain cubes, can merge | 33,639 (80 %) | 31,071 (80 %) | 33,579 (81 %) |
| Shaped pieces | 8,275 (20 %) | 7,977 (20 %) | 7,863 (19 %) |
| Triangles as drawn here, cubes with cut edges | 220,737 | 203,292 | 217,773 |
| Triangles if the cubes are flat and merged | 106,637 | 100,148 | 103,500 |

- Merging takes the cubes alone from about 117,000 to 14,000 triangles on seed 2. The cubes lose their cut edges. I have not rendered that look.
- Merging was counted inside 16 m chunks. One compound fills about 190 chunks.
- After merging, the shaped pieces are the cost: about 86,000 triangles on seed 2. The half blocks are 31,000 of those and the grates 18,000. A simpler half block is the first thing to save on.
- The counts leave out the ground, roof snow, rail, wagons, sensors and frozen machines.
- Textures are the block kit's own set at 64 px/m, listed with sizes in ART-KIT-2. This study adds none.

## Files

`ArtSource/Buildings/Blocks/compound_v01/`
- `stations.py`: the eleven buildings.
- `compound.py`: the layout rules and tests.
- `count.py`: the counts.
- `map.py`: a quick flat map of any seed.
- `find_view.py`: finds viewpoints.
- `compound_scene.py`, `eyes.py`, `sheet.py`: the pictures.
- `Compound_seed2_v01.blend`: seed 2.
- `first_try/`: my version before the wall and Systems' list.
