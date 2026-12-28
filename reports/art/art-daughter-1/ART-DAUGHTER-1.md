# ART-DAUGHTER-1: one small daughter foundry, laid out by hand

It is built from the poured kit only, plus cast blanks and slag as loose props. Blender stills, made with Eevee. Nothing is in Unity.

## Weak points first

1. The yard is empty and dark. It has one small slag heap on each side and nothing else to do or to hide behind.
2. The way in is almost black at night. Only the hall glows, so a player would go to the way out first.
3. The melt pots have no visible supply. The metal channel passes them and does not feed them.
4. The hall roof has a hole of 4 x 4 m over the press. The Lead ruled that it stays.
5. Snow still lies on the ramps and wall tops in hard patches.
6. The heart is plain steel up close and needs one strong detail.
7. There are no enemies and no sign of our dead in it yet.
8. Nobody has walked it. The routes were tested by the script `check_routes.py`, and the free heights only by the measured sizes.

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
| Kit pieces placed | 161, of 23 kinds |
| Triangles in those pieces | 6,404 |

The triangles leave out the snow, the slag and the loose blanks.

There are two ways in: the yard gate, where you climb the ramp and drop off its side, and the hall gate. The west door joins the hall and the east half of the yard. An archway under the trough, 2 m wide, joins the east and west halves. It is 2.40 m high at its sides and 2.65 m in the middle.

## Built as if hot metal burns him

He never has to step over an open channel here.

| Room | His way past the metal |
|---|---|
| Yard | The short channel from the heart to the hall is under a lid from end to end |
| Yard, slag heaps | Some lumps glow. Treat them as hot until the Lead rules. He passes each heap on the ramp side, over 1 m wide |
| Hall | The channel cuts it in two. Both parts open on both doors, and the channel is under a lid at both doors |
| Outside the south gate | The channel is under a lid for the first 2 m, then open for 4 m. He walks in beside it over the lid |

The lowest place he walks through is the archway, 2.40 m. The doorways leave 2.65 m at their corners, and the hall roof 2.93 m.

## Changed after the Lead's rulings

1. The archway under the trough is higher; its sides were 1.85 m.
2. A flue joins the heart to the stack.
3. The roof has an edge all round, but for the two doorways.
4. Four piers of 3 levels carry the roof, so none sticks up through it.
5. The hall walls join the yard walls with T pieces.
6. The channel in the yard is under a lid.

## Mended after testing the routes cell by cell

The earlier page said that he could pass everywhere. That was wrong in three places.

1. The channel lay open right up to the south gate, so he had to tread on it to come in. It is under a lid there now.
2. A pier beside the gate closed the way to the west part of the hall. It moved.
3. A pier in the north-east closed the way round the turn of the channel. It moved too.

After the Checker's next notes, two more things moved:

1. The slag heaps left less than 0.9 m beside the ramps. They are smaller and stand by the outer walls now.
2. The moved pier stood in a stack of blanks. The stack moved.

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
3. Five things were missing: a flue, a channel that splits, a T wall, a roof edge and a pier 3 levels high. They are in the kit now. This daughter uses all but the split.

## Pictures, each by day and by night

`overview`, `way_in`, `yard`, `feeding_mouth`, `flue`, `passage`, `casting_hall`, `way_out`

## Files

`ArtSource/Buildings/TwoSides/v03/Daughter_Small_v01.blend`. The layout is the function `daughter` in `scene.py` there.
