# ART-CLIFF-REAL-3: big and small rocks, and two paths

**This land, the 8 km land, is not in the game yet. All pictures are from Blender, not the game.**

**Corrected on 25 December, after the Checker:** the first line, con 2, the new cons 3 and 4, the text at the path table, the ledge table and the line at the top of the sheet. The rocks and the paths are the same.

**The director's words:** the shape is organic and he likes it, but repeated this much it shows rocks of one size. He wants random sizes as a composition, big and small together, and some rocks that make a path.

**What changed:**

- **The eight rock shapes are the same meshes as before.** Only their sizes and places are new.
- **Sizes now run from 0.16 to 2.9 times.** Before, they ran from 0.8 to 1.6.
- **A few giants lead.** Middle rocks lean against them, and small ones spill down below.
- **Snow shows between the groups.** Rock hides 57 in 100 of the main band. Before, it hid 73.
- **Two snow paths go up through the band,** with rocks along both sides.

![sheet](sheet.jpg)

*Blender, not the game. It is the same piece of the 8 km land as last time.*

## Cons first

1. **From the path, some rock feet end in hanging points.** The last picture shows it. The shapes were made to go down into a steep hill, and the path cuts that hill. I tried more snow and rubble, and neither cured it. The cure is a few path rocks with a flat foot, which is new modelling.
2. **The paths change the ground.** They are cut up to 2.8 m into the hill and filled up to 3.7 m on the lower side, with drifted snow counted. Rocks alone cannot make a walkable way on a 50 degree hill. The game's land must do this too.
3. **The clear paths hold for this one layout only.** With another random seed the rocks fall elsewhere. The Checker tried two: with seed 1, rock blocks path 1 at one spot. With seed 2 it blocks 13 spots, and the floor is 0.0 m at its narrowest. So the rule does not yet promise an open path.
4. **The way from the valley to the paths is not shown.** Both starts lie on ground of 41 to 42 degrees, too steep to call a walk. My test begins at the start of the path.
5. **The paths are hard to see from the valley.** From 150 m a path is only a thin pale line. He finds it by the gap between the rocks, or when he is close.
6. **A giant is one of the same shapes made bigger.** So its layers are thicker and its flat faces larger. Close up, at its top, it looks plain.
7. **One climb is close to the limit.** At place 3 the longest climb without a rest is 9.9 m. The rule is 10 m. It was 5.6 m before.
8. **The far versions are still not good enough.** I did not work on them. Small rocks now use the version with a third of the triangles at every distance.
9. **Not checked:** Unity, the speed, other pieces of land, and whether he can really climb it.

## The numbers

| | Main band before | Main band now | All rock before | All rock now |
|---|---|---|---|---|
| Giants, 1.7 to 2.9 times | 0 | 9 | 0 | 14 |
| Middle, 0.7 to 1.7 | 145 | 77 | 220 | 137 |
| Small, up to 0.7 | 0 | 148 | 0 | 362 |
| Triangles | 510,000 | 427,000 | 765,000 | 804,000 |

A giant is 22 to 38 m high on paper, with the part under the snow counted.

## The two paths

| | Path 1 | Path 2 |
|---|---|---|
| Length | 219 m | 128 m |
| Climbs | 75 m, to the top | 37 m, to the top |
| Steepest metre | 22 degrees | 21 degrees |
| Narrowest floor | 3.5 m | 4.3 m |
| Rock in the way | none | none |

I tested every half metre, 1.2 m wide and 2.2 m high. This is on paper, not in the game.

**I chose where the paths start.** Both starting points, (196, 137) and (172, 152), are typed into `band.py` by hand. From there a rule draws the line, and the land is cut to fit it.

**Path 1 passes close to two finds:** within 6 m of place 1 and 8 m of place 2. These distances are seen from above, without the height between.

The paths also open the closed cliff line I warned about last time.

## Ledges at the five finds

| Place | From the point to a ledge | Longest climb without a rest, now | The same, before |
|---|---|---|---|
| 1 | 3.4 m | 6.2 m | 4.1 m |
| 2 | 6.0 m | 0.8 m | 2.8 m |
| 3 | 5.0 m | 9.9 m | 5.6 m |
| 4 | 1.6 m | 3.4 m | 4.4 m |
| 5 | 6.5 m | 3.2 m | 8.2 m |

As before, the rule puts one rock with many ledges at every find. This is the same paper test as last time, with the same limits.

## For the director

1. Are the sizes and groups right now?
2. Are two paths enough, and may they be this easy to walk? They skip the climbing.

## For the coder, later

- `band.json` has every rock with its place, turn, size and mesh.
- `heap.npy` holds what the land adds or takes away, 0.5 m a point: snow against the rocks, fans under the gullies, and the paths.
- `paths.npy` holds the two walking lines.
- No FBX yet.

Files: `ArtSource/Props/CliffReal/v03/`. It uses the rocks in `v02/`. Run in this order: `band.py`, `check.py`, `ledges.py`, `render_band.py`, `sheet_band.py`.
