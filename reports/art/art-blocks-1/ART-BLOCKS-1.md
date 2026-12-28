# ART-BLOCKS-1: the looks built from 1 x 1 x 1 m blocks

Two parts, as the director asked: the block types, then the combinations. Blender stills, made with Eevee. Nothing is in Unity.

The count is **17 block types**: 10 poured, 5 bolted, 2 shared. The machine wall, the rebel post and both daughters use only these, plus a few props named below.

## Weak points first

1. She grew. The daughter the director said yes to was 23 x 22 m with her stack. Layout A is 27 x 28 m and layout B 35 x 28 m. The Lead decides whether that is all right.
2. The stack is an octagon of straight faces, not round. Its foot is 5 x 5 m and its shaft 3 x 3 m, in two steps instead of a taper.
3. Every slope is 45°. The gentle lean of the old walls is gone, and so is every gentle ramp. He climbs by stairs.
4. Thin pipes are gone. The one pipe block is 0.66 m thick.
5. The melt pots and the raised causeway are gone. Metal now runs straight from the tap to the moulds.
6. The bolted walls look about 0.1 m thick, but the game's wall is 0.375 m thick, with a 0.5 m post. Shots would stop in the air beside the sheet.
7. The poured blocks have the opposite problem. They fill the whole metre, so with the game's wall shape he and his shots would go about 0.3 m into the concrete. The coder needs two new shapes: a full one and a thin one.
8. A daughter is about 1,900 to 2,000 blocks. The triangles are few, but the game must join far blocks into one mesh. That is work for the coder, and its cost is not measured.
9. The rebel post costs 11,810 triangles in 178 blocks, almost as much as a whole daughter. The frames, bolts and sandbags cause it. It needs a simpler far version.
10. The surface must run on from block to block by its place in the world. If the game's shader does not do that, every block shows its own seam.
11. Up close, all modules share the same wall surface. The machine in the middle tells one room from the next, not the walls.
12. The way round the machines is only 1 m wide in most rooms, and the ceilings are 3 m high. It is fine for walking, but probably too tight for a fight and for the third person camera. A pitch of 10 m instead of 8 would give 2 m, but she would grow again, to about 33 x 34 m.
13. The joins and the routes passed a script. Nobody has walked them.

## Part 1: the blocks

A block looks at its neighbours and takes its own shape, as the wall in the game does now. So edge, corner and end are not types. That is why 17 are enough.

| Family | Type | What it is |
|---|---|---|
| Poured | Block | Plain concrete. Free edges cut themselves |
| Poured | Cast | The same in dark cast steel |
| Poured | Slope | 45°, concrete. It lies, hangs, or stands up as a cut corner |
| Poured | Cast slope | The same in cast steel |
| Poured | Half | Half a metre high, for ledges and roofs |
| Poured | Mouth | A slot with heat behind it. A row becomes one long slot |
| Poured | Runner | The open metal channel. It bends and splits by itself |
| Poured | Grate | A runner under bars, safe to walk on |
| Poured | Mould | A basin, hot or cold. Neighbours become one larger mould |
| Poured | Pipe | Finds its neighbours on all six sides |
| Bolted | Sheet | Salvaged sheet on a light frame, with a colour band if wanted |
| Bolted | Cloth | The same frame with cloth |
| Bolted | Slit | The same frame with a firing slot |
| Bolted | Bags | Sandbags |
| Bolted | Panel | Floor and roof |
| Shared | Stair | Four steps of 0.25 m, as in the game |
| Shared | Rubble | Frozen earth that banks itself |

![Poured and shared blocks, one alone](blocks_poured.jpg)
![What their joining makes](blocks_joined.jpg)
![Bolted blocks](blocks_bolted.jpg)

### Triangles

| Type | One alone | Each one more in a row |
|---|---|---|
| Block | 30 | 10 |
| Cast | 30 | 10 |
| Slope | 6 | 4 |
| Cast slope | 6 | 4 |
| Half | 30 | 14 |
| Mouth | 46 | 20 |
| Runner | 102 | 94 |
| Grate | 76 | 64 |
| Mould | 94 | 74 |
| Pipe | 16 | 18 |
| Stair | 34 | 18 |
| Rubble | 12 | 8 |
| Sheet | 54 | 110 |
| Cloth | 54 | 136 |
| Slit | 54 | 92 |
| Bags | 108 | 180 |
| Panel | 68 | 68 |

Counted standing on the ground by `count.py`; the row is a mean of twelve.

Textures are at 64 px per metre. Concrete is 128 x 256. Cast steel, sheet, canvas and rubble are 128 x 128. Frame steel, tape and the colour band are 64 x 64.

## Part 2: the combinations

### The machine wall and stack
748 blocks of 7 types, 2,807 triangles.

![Machine wall, day](wall_day.jpg)
![Machine wall, night](wall_night.jpg)

### The rebel dug-in post
178 blocks of 7 types, 11,810 triangles. The floor is 1 m under the snow, and four steps go down to the door. The roof is only 2 m above the snow. Inside it is 3 m high, so the door keeps the 2.4 m rule that the old bolted door broke.

The coder needs two things for this: a pit cut 1 m into the ground, and a floor that may lie on the ground. Today the game holds a floor only on a wall top, or within 3 floors of one. Without the pit, the same post can stand on the snow.

![Rebel post, day](post_day.jpg)
![Rebel post, night](post_night.jpg)
![Inside, day](post_inside_day.jpg)
![Inside, night](post_inside_night.jpg)

### The daughter's modules
There are nine. Eight are from the order. The ninth, the slag court, is mine: an open yard that gives a layout some air. Drop it if you do not want it.

![The nine modules, walls and roofs left off](modules.jpg)

Back row: stack, melt, press. Middle row: gate, dock, store. Front row: pour, cool, slag court.

The rules a generator needs:

- A module is 7 x 7 m inside. Neighbours share one wall, so they sit 8 m apart.
- A door may sit only in the middle of a side. It is 3 blocks wide and 3 high. The corners of an indoor door are cut, so its full height is only in the middle.
- The machine stays in the middle 5 x 5 m. The ring round it is always free to walk.
- Hot metal leaves only through the middle of a door, under a grate.
- Each step touches the next: dock, melt, pour, press, gate. Melt also touches the stack. Only cool, store and the slag court may go anywhere.
- On a 3 x 3 square, with gate and dock on the outside, these rules allow 336 layouts.
- The floor is one level, 1 m above the snow. The gate has the stairs and the dock has the rail.

### One daughter, assembled two ways

| | Layout A | Layout B |
|---|---|---|
| Shape | A square, 3 x 3 | Stepped, 4 wide |
| Row at the back | Stack, cool, store | Stack, store |
| Middle row | Melt, pour, press | Dock, melt, pour, cool |
| Row at the front | Dock, slag court, gate | Slag court, press, gate |
| Blocks | 1,911 | 1,966 |
| Triangles | 12,158 | 12,493 |
| Ground covered | 27 x 28 m | 35 x 28 m |
| Faults found by the script | 0 | 0 |

The triangles leave out the props and the snow.

![Layout A, day](daughter_a_day.jpg)
![Layout B, day](daughter_b_day.jpg)
![Layout A, night](daughter_a_night.jpg)
White is the walls, for reading only.

![Layout A from above, roofs off](plan_a.jpg)
![Layout B from above, roofs off](plan_b.jpg)

`check.py` walks both layouts block by block. It tests that every module is reached from the gate, that 3 m are free above his way (the cut corners of an indoor door leave 2 m at the edges and 3 m in the middle), that metal reaches the eight hot moulds of the pouring room, and that no block hangs. The press bed and the top of the stack glow by themselves, and no runner feeds them. It does not test jumping, enemies or feel.

The script also drew 300 of the 336 square layouts at random. None had a fault. It does not test whether the rail runs across the gate's stairs.

![The gate, day](gate_day.jpg)
![The gate, night](gate_night.jpg)
![Pour, night](pour_night.jpg)
![Press, night](press_night.jpg)
![Melt, night](melt_night.jpg)
![Dock, day](dock_day.jpg)
![Cool, day](cool_day.jpg)

## What the 1 m grid loses, and the answer

| Lost | Answer | Kind |
|---|---|---|
| Round stack | Eight sides, from slopes stood on end | Block |
| Taper of the stack | A wide foot, one step, a straight shaft | Blocks |
| Gentle lean and flared foot of walls | One 45° slope at the foot and one at the top | Block |
| Low ledges and roof edges | Half | Half block |
| Thin pipes | One thick pipe; thin ones only as dressing | Block, prop |
| Pots that tip | Runner straight into the mould | Dropped |
| Gentle ramps and the raised causeway | Stairs, and work at floor level | Dropped |
| The way the ore goes in: ramps, trough, feeding mouth | None yet. The dock stands beside the melt, but nothing shows the ore going in | Open |
| Floors on different levels, a daughter on a slope | None yet. One flat floor | Open |
| 2 m free round the heart | 1 m; a pitch of 10 m would give 2 m | Open |
| A second way in | One gate in both layouts; the script takes more than one, but I have not tested it | Open |
| The rebels' tied door curtain | An open door | Dropped, or a prop |
| The rebels' sunken floor and steps | Kept: a pit 1 m deep and one stair | Blocks |
| Rail, crane hook, lamps, cast blanks, slag, snow | Stay loose pieces | Props |

## The stack at 30 m

The height is one number in the script. The foot grows with it. Layout A with a 30 m stack is 2,216 blocks and 12,806 triangles.

![Layout A with a 30 m stack](stack_30m.jpg)

I did not make the line of masts. That waits for the director.

## The giant landmark

It can use the same blocks, marked so that he cannot mine them. I have not built it.

## What carries over from the old kit

- Carries over: the textures, the cast blank, the order in, melt, pour, press, out, and the rules for routes, roof holes and hot metal.
- Does not carry over: the 34 large pieces. They stay where they are in `ArtSource/Buildings/TwoSides/v03`, unchanged.

## Files

`ArtSource/Buildings/Blocks/v01`: `blocks.py` has the types, `modules.py` the modules and layouts, `check.py` the test, `count.py` the triangle counts, `scene.py` the pictures, and the `.blend` files.
