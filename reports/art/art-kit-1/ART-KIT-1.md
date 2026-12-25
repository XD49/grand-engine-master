# ART-KIT-1: the first full kit for each side

27 pieces: 18 poured, 9 bolted, and one loose prop. Blender stills, made with Eevee. Nothing is in Unity.

Changed after the first push: the heart grew from 5 to 6 cells wide so that its metal lines up with the 2-cell floors, the solid block is new, and the melt pot moved 0.25 m so that it pours into the mould.

## Weak points first

1. The poured floors, melt pot, heart and press are very dark and plain by day. The dark steel hides their shapes.
2. The poured ramp and roof have few details, so they look like blocks up close.
3. The bolted set repeats the same sheet pattern, so a long wall looks tiled.
4. The bolted walls have small gaps where light shows through at night. It suits a salvaged hut, but some gaps are an accident.
5. The bolted roof is nearly flat, so it will look wrong under heavy snow.
6. The kit has no damaged or half-buried versions.
7. The sizes were checked only in Blender. Nobody has walked through a doorway or up the ramp in the game.

## What the build code would need

These are facts for your ruling. I have asked nobody to change anything.

1. The grid is the player's: a cell is 1 m, a level is 1 m, a wall stands in the middle of its cell.
2. Today's build code places only one-cell pieces. All nine bolted pieces cover one cell, but the code has no doorway piece.
3. Most poured pieces cover several cells, so the player's code cannot place them as it is.
4. The floor under an outer wall sticks out half a cell past it, because the wall stands in the middle of its cell.
5. A poured wall is 1 m thick at the foot, so it fills its cell.
6. Poured walls are 3 levels high, bolted walls 2.

## The poured kit (machines)

| Piece | Cells | Levels | Triangles |
|---|---|---|---|
| Wall with furnace slot | 2 x 1 | 3 | 42 |
| Wall, plain, long | 2 x 1 | 3 | 28 |
| Wall, plain, short | 1 x 1 | 3 | 28 |
| Corner, inner and outer | 1 x 1 | 3 | 32 |
| Pier | 1 x 1, foot 0.24 m over each side | 4 | 70 |
| Doorway, hole 2 x 3 m | 4 x 1 | 4 | 60 |
| Floor, plain | 2 x 2 | flat | 10 |
| Floor with metal channel | 2 x 2 | flat | 58 |
| Floor, channel turns | 2 x 2 | flat | 74 |
| Floor with mould | 2 x 2 | flat | 86 |
| Roof | 2 x 2 | on level 3 | 36 |
| Ramp | 2 x 2 | up 1 | 24 |
| Intake for scrap | 2 x 4 | 4 down to 3 | 26 |
| Solid block, carries ramps | 2 x 2 | 1 | 10 |
| Heart, the melt | 6 x 6 | 7 | 436 |
| Stack | 3 x 3 | 12 | 302 |
| Melt pot, tipped | 2 x 2 | 2.5 | 196 |
| Press, joins parts | 4 x 2 | 5 | 202 |

One loose prop goes with it: the cast blank, 10 triangles.

## The bolted kit (rebels)

| Piece | Cells | Levels | Triangles |
|---|---|---|---|
| Wall | 1 x 1 | 2 | 192 |
| Wall with window | 1 x 1 | 2 | 194 |
| Low wall | 1 x 1 | 1 | 174 |
| Corner | 1 x 1 | 2 | 182 |
| Doorway | 1 x 1 | 2 | 112 |
| Post | 1 x 1 | 2 | 114 |
| Floor | 1 x 1 | flat | 120 |
| Roof | 1 x 1 | on level 2 | 104 |
| Stair | 1 x 1 | up 1 | 128 |

## Textures

All pieces share seven texture sets at 64 px per metre.

| Set | Size |
|---|---|
| Poured concrete | 128 x 256 |
| Cast steel, salvage sheet, canvas | 128 x 128 |
| Frame steel, colour band, tape | 64 x 64 |

## Pictures

Poured: `poured_structure.jpg`, `poured_floors_and_process.jpg`, `poured_heart_and_stack_day.jpg`, `poured_heart_and_stack_night.jpg`

Bolted: `bolted_set.jpg`, and a hut of 5 x 4 cells that shows the pieces join on the grid: `bolted_hut_day.jpg`, `bolted_hut_night.jpg`

## Files

`ArtSource/Buildings/TwoSides/v03/`: `TwoSides_Kit_v03.blend`, `.fbx`, `kit.py`, `stats.json`
