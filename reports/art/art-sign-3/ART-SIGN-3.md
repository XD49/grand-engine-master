# ART-SIGN-3: torn cloth that looks torn

![sheet](sheet.jpg)

*Old on the left, new on the right. Blender, not the game. Nothing was tried in Unity.*

The director's note: the fabric should tear more realistically.

**Changed on approved finds:** only the cloth of the camp and the chute, and the soldier sits 16 cm further from the camp's cloth. The low wing has no cloth and is the same.

**The mast had the same fault,** triangle holes like cut paper. It has the new cloth too.

## Cons first

1. **It costs more triangles.** The numbers are below.
2. **It needs a new material from the coder:** one that cuts out the holes from the picture (alpha clip at 0.5, two pictures, `Cloth_Torn_A` and `Cloth_Torn_B`). Switch on "preserve coverage" for their smaller sizes, or the threads vanish with distance.
3. **The threads are for close up.** At 40 m he sees strips and ragged holes, not threads.
4. **The chute is smaller at 40 m from most sides,** up to 21 % fewer dark pixels, because its loose end is now in strips. It is as tall as before, within 3 pixels. The camp is the same size or a little larger.
5. **The tears hang still.** They do not move in the wind.
6. **There is no snow lying on the cloth.** The sag is in the shape, and frost is painted on it.
7. **The mast's cloth hangs about half a metre lower:** 2.6 m over level snow at its lowest, before 3.1 m. If the ground beside it is 2 m higher, that is 1.4 to 1.6 m, and he would walk through it, because it is not solid.
8. **The big mast cloth (X) reaches into the snow** when the hill rises 9 m under it. The short one (S), your pick, stays 2.5 m clear.
9. **The mast's picture is coarser on its longest part,** about 50 pixels per metre instead of 64.

## What is different

- The tears run along the weave and end in ragged corners.
- The edges fray, with loose threads across some holes.
- The threads at the edge are lighter than the cloth.
- Each strip hangs, turns and curls by itself. The mesh is cut along the painted tears.
- The cloth sags between its ties.

## Triangles

| | Cloth, old | Cloth, new | Cloth, far version |
|---|---|---|---|
| Camp | 118 | 276 | 48 |
| Chute | 168 | 256 | 80 |
| Mast, short cloth (S) | 272 | 544 | 300 |

The big mast cloth (X) is now 712, far 400.

## Far versions

A difference over 3 grey steps can be seen. Counted from 16 directions in day fog.

| | Swap at | Worst there | Closer |
|---|---|---|---|
| Camp | 120 m | 2.4 | 3.5 at 100 m, too much |
| Chute | 100 m | 2.2 | 3.1 at 80 m, just too much |
| Mast S | 260 m | 2.6 | 4.5 at 210 m, too much |

## Still solid to the wind

`COL_..._Cloth` in the camp and chute files is the whole sheet without holes, 48 triangles. So the wind stops at a hole too, as it did before. The mast's cloth is not solid, the same as in version 5.

## Files

- `ArtSource/Props/SmallSigns/v03/fbx/`: `Sign_Camp3`, `Sign_Chute3`, each with `_Far`, and `Sign_Wing3` (its far file is still `v02/fbx/Sign_Wing2_Far`). Use them instead of the older ones.
- The mast: use `ArtSource/Props/CrashMast/v07/fbx/` from ART-MAST-6. It has this cloth. `v06` is one step older.
- `ArtSource/Props/TornCloth/v01/`: `tex/` holds the two pictures, `paint.py` paints them, `torn.py` builds the cloth. The cloth photo was already in the project.

## Added after the Checker's read of ART-SIGN-2 (24 December)

- **The snow heaps are solid now** (`COL_..._Snow`) for the camp, the chute and the wing. Before, he would have walked into them. The strips against the cloth and at the heap's ends are too steep to climb; the rest of the camp's heap he can walk up.
- **The camp stands on 12 degrees now.** Before, its snow edge stood 0.6 m in the air there. The edge now runs further out and deeper, for the wing too. The hill was tested across the wind only.
- **The ground on 12 degrees covers part of the ammo case** at the higher end. Place the finds on the real ground.
- **The far swap was counted before this change to the snow,** and on level ground.

![the camp on slopes](slope.jpg)
