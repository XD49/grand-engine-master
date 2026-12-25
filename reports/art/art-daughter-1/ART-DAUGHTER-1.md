# ART-DAUGHTER-1: one small daughter foundry, laid out by hand

It is built from the poured kit only, plus cast blanks and slag as loose props. Blender stills, made with Eevee. Nothing is in Unity.

## Weak points first

1. The yard is empty and dark. It has one slag heap on each side and nothing else to do or to hide behind.
2. The way in is almost black at night. Only the hall glows, so a player would go to the way out first.
3. The stack stands outside the north wall and does not touch the heart. The kit has no flue to join them.
4. The melt pots have no visible supply. The metal channel passes them and does not feed them.
5. The roof slabs span 5 cells with only two piers under them, and the piers stick up through the roof.
6. The snow on the ramps and wall tops is still in hard patches.
7. The heart is plain steel up close and needs one strong detail.
8. There are no enemies and no sign of our dead in it yet.
9. Nobody has walked it. The routes were checked only by the cells.

## The flow of the metal

| Step | Place | What you see |
|---|---|---|
| In | Yard, south-west | Four ramps climb through the yard gate to a trough that tips into the heart |
| Melt | Heart, north-west | The great vessel with slits of light, the stack behind it |
| Cast | Hall, west half | The metal runs in through the west door; two pots pour into a double mould |
| Join | Hall, east half | The press with a hot part on its block |
| Out | South gate | The channel turns south and runs out between stacks of cast blanks |

`plan_no_roof.jpg` shows the whole route from above.

## Size

| | |
|---|---|
| Ground covered | 23 x 19 cells, and the stack behind |
| Kit pieces placed | 129, of 18 kinds |
| Triangles in those pieces | 5,310 |

The triangles leave out the snow, the slag and the loose blanks.

There are two ways in: the yard gate, where you climb the ramp and drop off its side, and the hall gate. The west door joins the hall and the yard.

## What the layout taught about the kit

1. Every piece landed on the grid. The heart had to become 6 cells wide first, because an odd width put its metal half a cell off the floors.
2. The ramps needed a solid block under them, so I added one.
3. Before anything is generated, the kit still lacks: a flue, a channel that splits in two, a wall that meets another in a T, and a roof edge.

## Pictures, each by day and by night

`overview`, `way_in`, `yard`, `casting_hall`, `way_out`

## Files

`ArtSource/Buildings/TwoSides/v03/Daughter_Small_v01.blend`. The layout is the function `daughter` in `scene.py` there.
