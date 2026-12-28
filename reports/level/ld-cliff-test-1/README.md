# LD-CLIFF-TEST-1: one test stretch of the cliff, near the crash, seed 1

> **VOID as a rule, 24 December 2026.** The director rejected the closed cliff line and the planned ways ("too hand made"). Cold is the gate, cliffs come where the land makes them, and loot goes on cliffs. Kept for its numbers only. Do not build from this page.

**Replaced by [LD-CLIFF-TEST-2](../ld-cliff-test-2/README.md). Do not build from this page.** Its ground has a fault: at the step piece, top row, snow pokes out through the rock by up to 0.42 m.

Level Designer, 24 Dec 2026. For the Lead, the Checker, and the coder who builds it. **Planning only. Nothing is built.** Building it waits for the director's yes on the cliff lines card.

**What it is:** two walls, 24 m high, with one gate between them. They stand 285 m from end to end, north of the crash. Hand way A is 182 m from the crash, hand way B 184 m. The step piece is in it too.

![Plan](1_plan.png)

## Faults first

1. **The 8 km land and the cliff kit are not in the game yet.** I found neither in any coder's branch. Both must come in first. The numbers here fit only the round 8 km land, seed 1.
2. **He can walk round it.** From the foot of A to the top above it takes about 3 minutes by the gate, 4 round the east end. From B both take about 3. That is fine for a test. It says nothing about how closed the full line feels.
3. **It is not a piece of the final line.** The gate and the hand ways stand closer together here than the full plan allows. The line is also moved to the foot of the slope, so far less ground is lifted. **Take it out when the full line comes.**
4. **From the crash it will be faint.** By day about 11% of the wall comes through the fog half way up, 20% at its top. To judge the look, walk to about 100 m.
5. **The notch may still double.** Art found that a notch twice as big is the better far sign (ART-CLIFF-1e). This plan uses today's pieces. The change is at the end.

## What to build, in this order

**All places are metres from the crash on the bare land:** x east, z north. Heights are metres over the land's own height at the crash, 21.72 m in the generator. Do not use the flattened crash site as zero.

1. **Shape the ground** from `ground.bin`. This comes first, because the pieces stand on it.
2. **Keep the area clear.** No trees, rocks, wreck pieces or loose finds inside x -215…165, z 112…265. Nothing dark may ever stand behind a notch, up to 16 m back.
3. **Place the 122 pieces** from `pieces.csv`.
4. **Lay the 12 end drifts** on the ground.
5. **Check** with the list below.

## 1. The ground

`ground.bin` holds a grid of 881 x 381 points, 0.5 m apart. That is the game's own grid size. The first point is x -240, z 110. Rows run from south to north, and x runs from west to east inside a row. Each point is two 32-bit floats, little-endian: **height** and **weight**.

```
h = lerp(landHeight(x, z), landHeightAtCrash + height, weight)
```

- **Between grid points:** blend the four points around it, for height and for weight.
- **Outside the grid:** the weight is 0, so the land stays as it is.
- Weight is 1 where I changed the ground. It fades to 0 over 8 m.
- **Use it in the one place the game asks for ground height.** Then feet, snow, far land and robots all agree.
- **Do not smooth it.** The ground jumps up to 24 m between two points. That jump is hidden inside the rock.
- **Loose snow and drifts on top:** leave them off inside the area for the first look. They could bury the lowest holds.

![Cuts across the wall](3_sections.png)

What the file contains, if you need to rebuild or move it (`y` = metres behind the front of row 1):

| Part | Shape |
|---|---|
| Foot | Level from the wall to 12 m in front. Blends into the land by 28 m |
| Foot height | West wall +2.25. East wall +4.25 left of the step, +6.25 right of it |
| The step at the foot | The 2 m are climbed in the 8 m left of the crack |
| The jump | 6.9 m behind the front. 8.1 m at a notch |
| Top | Foot + 24 m, level to y 10, then up 7 cm a metre until it meets the hill. After y 65 it falls away, so it does not fill the valley behind |
| The step on top | The 2 m are climbed over 4.3 m, as in Art's step piece |
| Dip behind notch A | 2 m deep, floor 2.2 m wide, 0.5 m left of the piece's middle |
| Dip behind notch B | 2 m deep, floor 2.5 m wide, 0.8 m right of the middle |
| Length of both dips | Floor level to y 12, full height again at y 20 |
| Room for a cone | 24 m wide and 14 m deep, level within 10 cm |
| Banks at the wall ends | 46°, round, reaching the top about 14 m outside row 1. He walks up to 42° |
| Gate | A ramp from (-78, 160) to (-60, 250), from +0.4 to +26. 92 m long, 14 m wide, 16° |

About 2.8 hectares change. It is 207,000 m³ up and 4,000 m³ down, and only numbers in a file.

## 2. The pieces

![Every piece](2_front.png)

`pieces.csv` has one line for each piece: file, x, height, z, turn.

- **Files:** `ArtSource/Props/CliffKit/v08_game/fbx/`. The step pieces and their cap are in `v11_step/fbx/`. All names in the list exist.
- **The place is the piece's own zero point:** middle of its foot. Never scale it, never mirror it.
- **Turn is 194° about the up axis, for every piece.** That fits a piece whose front looks to +Z at turn 0, as the raw file says. Art's page says -Z. **So check one piece first:** place Cliff_Hand_Cone_A. Its snow must spread towards the crash. If it runs into the hill, use 14° for all.
- **Left to right in the picture is west to east on the ground.**
- **Colliders:** the mesh named COL_ in each file, not convex, never drawn.
- **Snow parts** (names with Snow) use the ground's snow material.
- **End drifts** (Skirt): their height in the list is 0. Lift every point by the ground height under it, plus 3 cm.
- **Near pieces only** for the first look. The far version (ART-CLIFF-5) can come after.
- **If the step pieces are not ready:** use only East columns 1 to 9 and an End_R on each row. Hand way B is then missing. Ask me for a new ground file.

![Mock-up](4_mockup.jpg)

## 3. Check it

- [ ] No daylight and no hole between two pieces, or between rock and snow.
- [ ] The row ends are not visible from the front. The banks cover them.
- [ ] He walks up the gate without sliding.
- [ ] He cannot walk up a bank.
- [ ] He climbs A and B from the cone to the top, and walks out through the dip.
- [ ] He can climb nowhere else on the wall.
- [ ] The step looks like a crack in the rock, not like two walls.
- [ ] Take one still from the crash, one from 100 m and one from each cone, by day.

## If Art doubles the notch

Then only the dips change. Floor 4 m down, 4.5 m wide, 7 m at the top, full height again 16 m behind the edge. The place of every piece stays. I will send a new `ground.bin`.

## What I checked, and what I did not

- **Checked by script:** foot level, cone room, dips, bank cover at all row ends, file names. With the gate and both ends shut, no walk under 42° leads up.
- **Seen in Blender with Art's real files:** I wrote "no holes" here, and that was wrong, see the top of the page. No fog in them.
- **Not checked in Unity:** nothing at all. Climbing is not tested on this ground.
- **The gate's 14 m and the foot's 12 m are my guess.** The walking minutes come from a formula, without snow depth, wind or load.
- **The banks look very even.** They are plain cones of snow. If that shows in the game, they need rocks or drifts from Art.

## For the director

Already on the cliff lines card: build one test stretch first? **My pick: yes.** Nobody has yet seen the wall, the fog and the climb together.

Scripts: `tools/level/ld_gen8/test1.py` (ground and pieces), `test1_check.py`, `test1_draw.py`, `test1_still.py`.
