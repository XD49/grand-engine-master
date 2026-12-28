# ART-CLIFF-REAL-3: big and small rocks, and two paths

**This land, the 8 km land, is not in the game yet. All pictures are from Blender, not the game.**

**The director approved the cliff on 25 December.**

- His rule now: every cliff keeps a path he can walk barefoot.
- Cliff work is closed until the land is built.
**Changed on 25 December, after the Lead's rulings. The sheet is new too:**

- 45 rocks just above the paths are gone. Their feet ended in hanging points.
- 30 rocks with a level foot stand there instead. **They are three new shapes the director has not seen.**
- The numbers, the path table and the ledge table are new.
- The path rule and the note on the ledge rocks are new.

**The director's words:** the shape is organic and he likes it, but repeated this much it shows rocks of one size. He wants random sizes as a composition, big and small together, and some rocks that make a path.

**What changed:**

- **The eight rock shapes he liked are the same meshes as before.** Only their sizes and places are new. Three new shapes stand beside the paths.
- **Sizes now run from 0.16 to 2.9 times.** Before, they ran from 0.8 to 1.6.
- **A few giants lead.** Middle rocks lean against them, and small ones spill down below.
- **Snow shows between the groups.** Rock hides 50 in 100 of the main band. Before, it hid 73.
- **Two snow paths go up through the band,** with rocks along both sides.

![sheet](sheet.jpg)

*Blender, not the game. It is the same piece of the 8 km land as last time.*

## The rule for paths

**Every cliff band keeps at least one path that a barefoot player can walk, joined to the valley floor.** This is a rule of the world, not only of this drawing. The Lead ruled it on 25 December. Going up is the goal, and bare hands have limits.

This drawing does not fully meet the rule yet: see cons 3 and 4. No generator is built for it, because the big land is not being built now.

## Cons first

1. **The hanging points beside the paths are mostly gone, not all.** The near rock in the last picture stands on the path, but it still narrows toward its foot. The near rocks in both path 1 pictures do so too. A few rocks farther along and higher up still end in points. The new rocks are also plainer close up, and the uphill side of path 2 is barer than before.
2. **The paths change the ground.** They are cut up to 4.2 m into the hill and filled up to 3.8 m on the lower side, with drifted snow counted. The cut was 2.8 m before the new rocks. It leaves faint upright streaks in the snow above path 1. Rocks alone cannot make a walkable way on a 50 degree hill. The game's land must do this too.
3. **The clear paths hold for this one layout only.** With another random seed the rocks fall elsewhere. I tried three others with the new rocks. Seed 1 blocks path 1 at one spot. Seed 2 blocks path 1 at 13 spots. Seed 3 blocks both paths. With seeds 2 and 3 the floor is 0.0 m at its narrowest. Some new rocks also show their open lower edge: one with seed 1 (0.78 m), one with seed 2 (1.2 m) and two with seed 3 (1.1 m and 0.06 m). This layout, seed 5, has none. So the placing script does not yet promise an open path.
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
| Middle, 0.7 to 1.7 | 145 | 101 | 220 | 155 |
| Small, up to 0.7 | 0 | 125 | 0 | 329 |
| Triangles | 510,000 | 444,000 | 765,000 | 795,000 |

A giant is 22 to 38 m high on paper, with the part under the snow counted.

## The two paths

| | Path 1 | Path 2 |
|---|---|---|
| Length | 219 m | 128 m |
| Climbs | 75 m, to the top | 37 m, to the top |
| Steepest metre | 22 degrees | 21 degrees |
| Narrowest floor | 3.8 m | 3.9 m |
| Rock in the way | none | none |

I tested every half metre, 1.2 m wide and 2.2 m high. This is on paper, not in the game.

**I chose where the paths start.** Both starting points, (196, 137) and (172, 152), are typed into `band.py` by hand. From there a rule draws the line, and the land is cut to fit it.

**Path 1 passes close to two finds:** within 6 m of place 1 and 8 m of place 2. These distances are seen from above, without the height between.

The paths also open the closed cliff line I warned about last time.

## Ledges at the five finds

| Place | From the point to a ledge | Longest climb without a rest, now | The same, before |
|---|---|---|---|
| 1 | 4.0 m | 2.9 m | 4.1 m |
| 2 | 6.0 m | 0.8 m | 2.8 m |
| 3 | 5.0 m | 9.9 m | 5.6 m |
| 4 | 1.6 m | 3.4 m | 4.4 m |
| 5 | 6.5 m | 3.2 m | 8.2 m |

**One rock with many ledges stands at every find. This is a try, and the director has not seen it.** The Lead allows it so that the climbing numbers hold. This is the same paper test as last time, with the same limits.

## For the director

1. Are the sizes and groups right now?
2. Are two paths enough, and may they be this easy to walk? They skip the climbing.

## For the coder, later

- `band.json` has every rock with its place, turn, size and mesh.
- `heap.npy` holds what the land adds or takes away, 0.5 m a point: snow against the rocks, fans under the gullies, and the paths.
- `paths.npy` holds the two walking lines.
- No FBX yet.

Files: `ArtSource/Props/CliffReal/v03/`. It uses the rocks in `v02/` and the three new ones in `PathRocks.blend`. Run in this order: `path_rocks.py`, `band.py`, `check.py`, `ledges.py`, `render_band.py`, `sheet_band.py`.
