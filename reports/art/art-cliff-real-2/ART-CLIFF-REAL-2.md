# ART-CLIFF-REAL-2: the rock on a real valley side

**This land, the 8 km land, is not in the game yet.** It is the Level Designer's piece of seed 2, 400 x 400 m. **Rock now stands wherever it is steeper than 42 degrees.** The blocks are as they were on the first crag. Nothing is rounded.

**Corrected on 24 December, after the Checker:** the first line, cons 2, 8 and 9, the text at the ledge table, and one label on the sheet. The rock is the same.

![sheet](sheet.jpg)

*Blender, not the game. The fog is my copy of the game's day fog. It is thinner here because the land is high.*

## Cons first

1. **It costs a lot.** The main band is 145 lumps and 510,000 triangles, all near. All rock on the patch is 220 lumps and 765,000.
2. **The far versions are not good enough yet.** The change can be seen at every distance I tried, up to 220 m, also in fog. At 150 m the worst spot changes by 24 to 46 grey steps in day fog with a third of the triangles, and by 45 to 79 on a clear day. My limit is 3. All numbers are in [far_versions.md](far_versions.md). So the lower numbers below show the cost, not a finished swap. This needs a job of its own.
3. **The band is nearly closed.** It is about 340 m long, and only a few snow gullies cut it. Those are as steep as the hill, so he cannot walk up them. He goes round the ends or climbs. The director turned down a closed cliff line before, so he must see this. More gaps are easy to make.
4. **Much of the rock is equally dark and equally broken.** From 150 m the eye finds few large calm faces. Snow dust helps a little.
5. **The row of small rocks under the foot looks scattered by hand,** best seen in the first picture.
6. **From above the lumps lie in rows, like scales.** From the ground I do not see it.
7. **Some ledges lie behind other blocks.** At places 1 and 4 I found no open spot close by from which to show the ledge, so there is no close picture of them. I did not test what he sees from the valley floor.
8. **The climbing check is on paper only.** It looks for ledges and for free air over him. A ledge counts from 1.2 m of free height over it. That is enough to crouch, not to stand. It does not test whether the game's climbing finds a hold. My earlier test of this kind was wrong in the game.
9. **Not checked:** anything in Unity, the speed and the other seeds.

## The numbers

| | Main band | All rock on the patch |
|---|---|---|
| Lumps placed | 145 | 220 |
| Different lumps | 8 | 8 |
| Triangles, all near | 510,000 | 765,000 |
| With a third of the triangles | 184,000 | 275,000 |
| With a seventh | 78,000 | 117,000 |

- The band covers 19,700 square metres seen from above. Rock hides 73 in 100 of it, and the rest is gullies and snow between.
- One lump has 860 to 6,500 triangles, its snow included. Sizes run from 0.8 to 1.6 times.

## How visible is the repeat?

**I do not find it by eye from the ground, and the orange picture shows how often it is there.** The larger lumps never stand closer than 15 m to their twin. The two small ones may, down to 5 m. Three things hide it: each lump turns with the hill, the sizes differ, and the rock picture is laid on by the place in the world.

## Ledges at the five finds

| Place | From the point to a ledge | Longest climb without a rest |
|---|---|---|
| 1 | 2.0 m | 4.1 m |
| 2 | 4.0 m | 2.8 m |
| 3 | 3.6 m | 5.6 m |
| 4 | 3.6 m | 4.4 m |
| 5 | 3.5 m | 8.2 m |

**These places had help.** Before any other rock, `band.py` puts one lump with many ledges at every find. So the table shows helped places, not free rock. The game needs the same rule, or these numbers do not hold.

Places 1 and 2 are in the main band. Places 3, 4 and 5 are in the other rock on the patch.

**On paper, all five keep the Level Designer's rule of 10 m.** Around the five places, about 9 in 10 ledges can be reached that way. A ledge is never exactly at the point, so the game must move the find to the ledge.

## What the game's ground must do

1. **Heap snow against the rock,** about 1 m high, fading out over 3 to 4 m. Without it the foot cuts the snow like a knife.
2. **Lay a fan of snow under each gully,** up to 3.7 m high in my pictures.
3. **Leave the steep ground as it is.** The lumps go 4 m under it. I set each one low enough that its open underside stays covered.
4. **Lay the rock picture on by world position,** and add more snow dust on some stretches than on others.

`heap.npy` holds the added snow as numbers, 0.5 m a point.

## Changed on the approved crag

- The lumps are new. The old four were made for a gentle hill and would hang in the air here. The way the rock is made is the same.
- There is more snow dust on the faces than on the single crag.

## For the coder, later

There is no FBX yet. I would export after the director has seen the look. `band.json` has every lump with its place, turn and size. `band.py` holds the rule that places them.

Files: `ArtSource/Props/CliffReal/v02/`. Run in this order: `lumps.py`, `rims.py`, `band.py`, `ledges.py`, `render_band.py`.
