# LD-CLIFF-TEST-2: the test stretch with 15 degree turns and the bigger notch, seed 1

> **VOID as a rule, 24 December 2026.** The director rejected the closed cliff line and the planned ways ("too hand made"). Cold is the gate, cliffs come where the land makes them, and loot goes on cliffs. Kept for its numbers only. Do not build from this page.

Level Designer, 24 Dec 2026. For the Lead, the Checker, and the coder who builds it. **Planning only. Nothing is built.** Building it waits for the director's yes on the cliff lines card.

**The mast's place on this stretch is in [LD-CLIFF-TEST-3](../ld-cliff-test-3/README.md).**

**This replaces LD-CLIFF-TEST-1.** Do not use that page's ground or piece list.

**What it is:** two walls, 24 m high, with one gate between them, north of the crash. Hand way A is 182 m from the crash, hand way B 188 m.

**What is new:** Art's four pieces that turn the wall 15 degrees (ART-CLIFF-7 and 10), the notch that is twice as big (ART-CLIFF-1f), and a new ground file for both.

![Plan](1_plan.png)

## Faults first

1. **My first ground had two mistakes, now fixed.** In LD-CLIFF-TEST-1 the hidden snow step poked out through thin rock at the step piece, by up to 0.42 m. That page said "no holes", and it was wrong. The first try here had the same fault at a turn piece, up to 0.48 m. The step now stands 0.7 m further back at both places. It was not Art's fault.
2. **The turns do not save ground here.** A straight wall fits this short piece of land just as well. They are in to test the pieces.
3. **The 8 km land and the cliff kit must be in the game first.** The numbers fit only the round 8 km land, seed 1.
4. **He can walk round it.** From the foot of A to the top takes 2.7 minutes by the gate, 4.3 round the end. From B it takes 2.9 either way. It says nothing about how closed the full line feels.
5. **It is not a piece of the final line.** Take it out when the full line comes.
6. **From the crash it will be faint** in the day fog. Judge the look from about 100 m.
7. **It cannot test a turn beside a ledge.** No turn stands next to a ledge here: the ledges are East 2 and 16, the turns are East 6 and 8 and West 2 and 4. That climb stays untested.
8. **The wall ends look made.** The banks are smooth and round. Lay the drifts of [ART-CLIFF-11](../../art/art-cliff-11/ART-CLIFF-11.md) over them.

## What to build, in this order

**All places are metres from the crash on the bare land:** x east, z north. Heights are metres over the land's own height at the crash, 21.72 m in the generator. Do not use the flattened crash site as zero.

1. **Shape the ground** from `ground.bin`. This comes first, because the pieces stand on it.
2. **Keep the area clear.** No trees, rocks, wreck pieces or loose finds inside x -215…165, z 112…265. Nothing dark may ever stand where he sees it through a notch.
3. **Place the 122 pieces** from `pieces.csv`.
4. **Lay the 12 end drifts** on the ground. They are among the 122.
5. **Check** with the list below.

## 1. The ground

`ground.bin` holds a grid of 881 x 381 points, 0.5 m apart. The first point is x -240, z 110. Rows run from south to north, and x runs from west to east inside a row. Each point is two 32-bit floats, little-endian: **height** and **weight**.

```
h = lerp(landHeight(x, z), landHeightAtCrash + height, weight)
```

- **Between grid points:** blend the four points around it, for height and for weight.
- **Outside the grid:** the weight is 0, so the land stays as it is.
- **Use it in the one place the game asks for ground height.** Then feet, snow, far land and robots all agree.
- **Do not smooth it.** The ground jumps up to 24 m between two points. That jump is hidden inside the rock.
- **Loose snow and drifts on top:** leave them off inside the area for the first look. They could bury the lowest holds.

![Cuts across the wall](3_sections.png)

What the file contains, if you need to rebuild it (`y` = metres behind the front of row 1):

| Part | Shape |
|---|---|
| Foot height | West wall +2.25. East wall +4.75 left of the step, +6.75 right of it |
| Top | Foot + 24 m |
| The jump | 6.9 m behind the front. 8.1 m at a notch. **7.6 m at East columns 6 and 10** |
| Dip behind both notches | 4 m deep. Floor 4.8 m wide, 7 m at the top, its middle 0.2 m left of the piece's middle |
| Length of both dips | Full depth to y 11, full height again at about y 25 |
| Room for a cone | Level within 9 cm |
| Banks at the wall ends | 46°, round. He walks up to 42° |
| Gate | A ramp from (-78, 160) to (-60, 250). 92 m long, 14 m wide, 16° |

About 2.8 hectares change. It is 204,000 m³ up and 4,000 m³ down, and only numbers in a file. 22 m² of it lie on the frozen lake.

## 2. The pieces

![Every piece](2_front.png)

`pieces.csv` has one line for each piece: file, x, height, z, turn. All folders are under `ArtSource/Props/CliffKit/`.

| Files | Folder |
|---|---|
| Walls, caps, hand ways, cones, ledges, end drifts | `v08_game/fbx/` |
| The step (Step_Gully) and its cap | `v11_step/fbx/` |
| Turns `Turn15_Out` and `Turn15_In`, and their caps | `v14_turn15/fbx/` |
| Turns `Turn15_OutB` and `Turn15_InB`, and their caps | `v15_turn15b/fbx/` |

- **The place is the piece's own zero point:** the middle of its foot. Never scale it, never mirror it.
- **The turn is no longer the same for all.** 86 pieces stand at 194°, 36 at 179°. Read it from the list.
- **Check one piece first.** The raw files say the front looks to +Z at turn 0, Art's page says -Z. Place Cliff_Hand_Cone_A. Its snow must spread towards the crash. If it runs into the hill, take 180° off every turn: 194 becomes 14, 179 becomes -1.
- **Colliders:** the mesh named COL_ in each file, not convex, never drawn.
- **Snow parts** (names with Snow) use the ground's snow material.
- **End drifts** (Skirt): their height in the list is 0. Lift every point by the ground height under it, plus 3 cm.
- **Near pieces only** for the first look. When the far pieces come, Art proposes to swap at 210 m, not 120.

![Mock-up](4_mockup.jpg)

## 3. Check it

- [ ] No daylight and no hole between two pieces, or between rock and snow. Look hard at East columns 6 and 10, top row.
- [ ] The row ends are not visible from the front. The banks cover them.
- [ ] From the foot, each notch shows sky or snow, nothing dark.
- [ ] He walks up the gate without sliding, and cannot walk up a bank.
- [ ] He climbs A and B from the cone to the top, and walks out through the dip.
- [ ] He can climb nowhere else, also not at the four turns.
- [ ] The four turns look like one bending wall.
- [ ] Take one still from the crash, one from 100 m and one from each cone, by day.

## Art's count of the turns, checked with my own

**Art's numbers hold.** Art counted seeds 1 to 3. I counted seeds 1 to 12 with my own script, along the whole cliff line.

| Average of 12 seeds (lowest to highest) | Only 45° corners | With 15° turns too |
|---|---|---|
| Wall stands off my line by | 1.6 m | **0.9 m** |
| Pieces that turn | 26% (23-28) | 25% (22-29) |
| Joins where the ground changes by over 0.5 m | 57% (52-61) | **31% (26-36)** |
| Joins where it changes by over 2 m | 9.4% (6.7-13.4) | **2.6% (1.5-6.5)** |
| Places for a step piece, per 100 columns | about 25 | **about 10** |

- **Nearly a third of the joins still do not fit by themselves.** There the ground must be shaped to the pieces, as here.
- Seed 1 is the worst with 36%, just over Art's 28 to 35%.
- A map has 1,900 to 2,800 columns, so about 200 to 300 step pieces.

## What I checked, and what I did not

- **Checked by script:** foot level, cone room, dips, bank cover at all row ends, file names. With the gate and both ends shut, no walk under 42° leads up.
- **Checked with rays against Art's real files:** no opening in the wall, and no real pit behind its edge. `above_gap.py` prints three PIT lines (19 points). They lie exactly on a join between two pieces, and 5 mm to either side there is none. Its 85 other hits are all on the end banks.
- **Still open:** which way the raw files' front looks. The coder settles it with the one-piece test above.
- **Seen in Blender:** the views above. No fog in them.
- **Not checked in Unity:** nothing at all. Climbing is not tested on this ground.
- **Guesses:** the gate's 14 m. The walking minutes come from a formula, without snow depth, wind or load.

## For the director

Already on the cliff lines card: build one test stretch first? **My pick: yes.** Nobody has yet seen the wall, the fog and the climb together.

Scripts in `tools/level/ld_gen8`: `test2.py` (ground and pieces), `test2_check.py`, `holes.py` and `above_gap.py` (openings), `test2_draw.py`, `test1_still.py` with `test2_views.json` (Blender), `count15.py` (the count), `mast_a.py` (the mast on way A, see LD-MARK-2).
