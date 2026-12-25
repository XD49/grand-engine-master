# ART-DAUGHTER-1: one small daughter foundry, laid out by hand

It is built from the poured kit only, plus cast blanks and slag as loose props. Blender stills, made with Eevee. Nothing is in Unity.

## Weak points first

1. The yard is empty and dark. It has one slag heap on each side and nothing else to do or to hide behind.
2. The way in is almost black at night. Only the hall glows, so a player would go to the way out first.
3. The stack stands outside the north wall and does not touch the heart. The kit has no flue to join them.
4. The melt pots have no visible supply. The metal channel passes them and does not feed them.
5. The hall roof has a hole of 4 x 4 m over the press, because the press is 5 m high and the walls are 3 m. The rest is closed. A running daughter must be warm inside, so somebody has to rule if this hole may stay.
6. The four piers stick up through the roof. The kit has no pier 3 levels high.
7. Nobody has decided if the hot metal burns the player. Lids cover the channel in both hall doors, but inside the hall it lies open.
8. The snow on the ramps and wall tops is still in hard patches.
9. The heart is plain steel up close and needs one strong detail.
10. There are no enemies and no sign of our dead in it yet.
11. Nobody has walked it. The routes were checked only by the cells and the measured sizes.

## The flow of the metal

| Step | Place | What you see |
|---|---|---|
| In | Yard, south-west | Four ramps climb through the yard gate to a trough that ends at the heart's feeding mouth, 2.5 m above the ground |
| Melt | Heart, north-west | The great vessel with slits of light, the stack behind it |
| Cast | Hall, west half | The metal runs in through the west door, under a lid; two pots pour into a double mould |
| Join | Hall, east half | The press with a hot part on its block |
| Out | South gate | The channel turns south and runs out under a lid between stacks of cast blanks |

`plan_no_roof.jpg` shows the whole route from above.

## Size

| | |
|---|---|
| Ground covered | 23 x 19 cells, and the stack behind |
| Kit pieces placed | 140, of 19 kinds |
| Triangles in those pieces | 5,784 |

The triangles leave out the snow, the slag and the loose blanks.

There are two ways in: the yard gate, where you climb the ramp and drop off its side, and the hall gate. The west door joins the hall and the east half of the yard. An archway under the trough, 2 m wide, joins the east and west halves. It is 2.25 m high in the middle and 1.85 m at its sides; the man is 1.80 m.

## Mended after the Checker's notes

1. The heart has a feeding mouth, and the trough ends at it. Before, the trough stopped 0.5 m short of a closed wall.
2. The archway under the trough is new. Before, the ramps and the trough cut the yard in two.
3. The roof covers 32 of the 36 floor squares; it was 22. There are four piers under it; there were two.
4. The north wall of the hall moved in by one cell, so the roof reaches it.
5. The roof slabs are closed at their ends, so no light shows along the wall tops.
6. A new floor piece carries the channel under a lid, so a player can walk across the whole doorway.
7. The blanks inside the hall have no snow on them.

## What the layout taught about the kit

1. Every piece landed on the grid. The heart had to become 6 cells wide first, because an odd width put its metal half a cell off the floors.
2. The ramps needed a solid block under them, so I added one.
3. Before anything is generated, the kit still lacks: a flue, a channel that splits in two, a wall that meets another in a T, a roof edge, and a pier 3 levels high.

## Pictures, each by day and by night

`overview`, `way_in`, `yard`, `feeding_mouth`, `passage`, `casting_hall`, `way_out`

## Files

`ArtSource/Buildings/TwoSides/v03/Daughter_Small_v01.blend`. The layout is the function `daughter` in `scene.py` there.
