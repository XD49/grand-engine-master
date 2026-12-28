# ART-KIT-1: the first full kit for each side

34 pieces: 25 poured, 9 bolted, and one loose prop. Blender stills, made with Eevee. Nothing is in Unity.

Changed after the first push: the heart grew from 5 to 6 cells wide so that its metal lines up with the 2-cell floors, the solid block is new, and the melt pot moved 0.25 m so that it pours into the mould.

Changed after the Checker's notes: the bolted doorway is open to 1.94 m high and about 0.75 m wide (it was 1.79 m high and half covered). The post now carries a roof on level 2. The hut has no floor on the ground, and its porch roof is on level 2. The sizes in the tables are measured from the models.

Changed after the Checker's notes on the daughter: the heart has a feeding mouth on the side to the left of its tap, the intake has an archway through it, the roof slab is closed at its ends, and the floor with a covered channel is new.

Added after the Lead's rulings: a flue, a floor where the channel splits, a T wall, a roof edge with its corner, and a pier 3 levels high (`poured_new_pieces.jpg`). The archway in the intake is now 2.40 m high at its sides. The bolted walls reach the ground, so no light runs out under them onto the snow.

## Weak points first

1. The poured floors, melt pot, heart and press are very dark and plain by day. The dark steel hides their shapes.
2. The poured ramp and roof have few details, so they look like blocks up close.
3. The bolted set repeats the same sheet pattern, so a long wall looks tiled.
4. The bolted doorway is 1.94 m high and the bolted roof lies at 2.0 m. That is under the Lead's new rule of 2.4 m clear. I have not changed them; it needs a ruling, because it makes every bolted wall 3 levels high.
5. The bolted roof is nearly flat, so it will look wrong under heavy snow.
6. The kit has no damaged or half-buried versions.
7. The sizes were checked only in Blender. Nobody has walked through a doorway or up the ramp in the game.
8. The bolted doorway leaves only about 5 cm to spare round a body 0.70 m wide. Its curtain must have no collision.
9. The pictures here show the poured pieces apart. `reports/art/art-daughter-1/` shows them joined.
10. Several poured pieces are larger than their cells. The size column shows it. The melt pot reaches 0.49 m past its cells where the metal falls.
11. The feeding mouth of the heart does not show in the kit pictures. `feeding_mouth_day.jpg` of the daughter shows it.
12. The roof edge hangs 0.16 m past its cells, and there is no inner corner for it.
13. The flue fits only between this heart and this stack, with one cell for a wall between them.

## What the build code would need

These are facts for your ruling. I have asked nobody to change anything.

1. The grid is the player's: a cell is 1 m, a level is 1 m, a wall stands in the middle of its cell.
2. The build code places only pieces one cell wide. Most poured pieces cover several cells.
3. A wall in the code is one level high and he stacks them. The bolted wall, window, corner, doorway and post are 2 levels in one piece; the poured walls are 3.
4. The code has a wall, a floor, a stair, an ammo box and a slab. It has no doorway, window, corner, post, roof or low wall. A corner there forms by itself where walls meet.
5. The code refuses a floor on the ground: a floor goes on a wall top. The poured floors with the metal channel lie on the ground, so they need this to change.
6. The floor under an outer wall sticks out half a cell past it, because the wall stands in the middle of its cell.
7. A poured wall is 1 m thick at the foot, so it fills its cell.

## The poured kit (machines)

Real size is length x depth x height, with every part that sticks out or goes below the ground.

| Piece | Cells | Levels | Real size, m | Triangles |
| --- | --- | --- | --- | --- |
| Wall with furnace slot | 2 x 1 | 3 | 2.00 x 1.00 x 3.00 | 42 |
| Wall, plain, long | 2 x 1 | 3 | 2.00 x 1.06 x 3.00 | 28 |
| Wall, plain, short | 1 x 1 | 3 | 1.00 x 1.06 x 3.00 | 28 |
| Corner, inner and outer | 1 x 1 | 3 | 1.00 x 1.00 x 3.00 | 32 |
| T join | 1 x 1 | 3 | 1.00 x 1.00 x 3.00 | 32 |
| Pier, carries a roof | 1 x 1 | 3 | 1.00 x 1.00 x 3.00 | 86 |
| Pier | 1 x 1 | 4 | 1.48 x 1.48 x 4.00 | 70 |
| Doorway, hole 2 x 3 m | 4 x 1 | 4 | 4.00 x 1.24 x 4.00 | 60 |
| Floor, plain | 2 x 2 | flat | 2.00 x 2.00 x 0.30 | 10 |
| Floor with metal channel | 2 x 2 | flat | 2.00 x 2.00 x 0.35 | 58 |
| Floor, channel turns | 2 x 2 | flat | 2.00 x 2.00 x 0.35 | 74 |
| Floor, channel splits | 2 x 2 | flat | 2.00 x 2.00 x 0.35 | 96 |
| Floor, channel under a lid | 2 x 2 | flat | 2.00 x 2.00 x 0.35 | 44 |
| Floor with mould | 2 x 2 | flat | 2.00 x 2.00 x 0.35 | 86 |
| Roof | 2 x 2 | on level 3 | 2.00 x 2.00 x 0.42 | 36 |
| Roof edge | 2 x 1 | on level 3 | 2.00 x 0.60 x 0.84 | 20 |
| Roof edge, corner | 1 x 1 | on level 3 | 1.16 x 1.16 x 0.84 | 30 |
| Ramp | 2 x 2 | up 1 | 2.00 x 2.00 x 1.16 | 24 |
| Intake for scrap | 2 x 4 | 4 down to 3 | 2.00 x 4.00 x 4.00 | 52 |
| Solid block, carries ramps | 2 x 2 | 1 | 2.00 x 2.00 x 1.00 | 10 |
| Heart, the melt | 6 x 6 | 7 | 6.00 x 6.23 x 7.00 | 436 |
| Stack | 3 x 3 | 12 | 3.00 x 3.00 x 12.00 | 302 |
| Flue, heart to stack | 2 x 3 | in the air, 4.5 to 6 | 1.20 x 2.30 x 1.53 | 144 |
| Melt pot, tipped | 2 x 2 | 2.5 | 2.32 x 2.00 x 2.70 | 196 |
| Press, joins parts | 4 x 2 | 5 | 4.00 x 1.60 x 5.02 | 202 |

One loose prop goes with it: the cast blank, 10 triangles.

## The bolted kit (rebels)

| Piece | Cells | Levels | Real size, m | Triangles |
| --- | --- | --- | --- | --- |
| Wall | 1 x 1 | 2 | 1.01 x 0.18 x 2.00 | 192 |
| Wall with window | 1 x 1 | 2 | 1.00 x 0.54 x 1.98 | 194 |
| Low wall | 1 x 1 | 1 | 1.00 x 0.58 x 1.01 | 174 |
| Corner | 1 x 1 | 2 | 0.58 x 0.58 x 2.00 | 182 |
| Doorway | 1 x 1 | 2 | 1.01 x 0.23 x 2.07 | 112 |
| Post | 1 x 1 | 2 | 1.00 x 1.00 x 2.00 | 114 |
| Floor | 1 x 1 | flat | 1.00 x 1.00 x 0.10 | 120 |
| Roof | 1 x 1 | on level 2 | 1.02 x 1.10 x 0.16 | 104 |
| Stair | 1 x 1 | up 1 | 0.94 x 1.02 x 1.01 | 128 |

## Textures

All pieces share seven texture sets at 64 px per metre.

| Set | Size |
|---|---|
| Poured concrete | 128 x 256 |
| Cast steel, salvage sheet, canvas | 128 x 128 |
| Frame steel, colour band, tape | 64 x 64 |

## Pictures

Poured: `poured_new_pieces.jpg`, `poured_structure.jpg`, `poured_floors_and_process.jpg`, `poured_heart_and_stack_day.jpg`, `poured_heart_and_stack_night.jpg`

Bolted: `bolted_set.jpg`, and a hut of 5 x 4 cells, all on true cells and levels: `bolted_hut_day.jpg`, `bolted_hut_night.jpg`

## Files

`ArtSource/Buildings/TwoSides/v03/`: `TwoSides_Kit_v03.blend`, `.fbx`, `kit.py`, `stats.json`
