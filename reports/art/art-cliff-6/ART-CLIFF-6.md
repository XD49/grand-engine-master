# ART-CLIFF-6: two step pieces for the 2 m jumps in the cliff line

Art, 24 Dec 2026. For the Lead, the Checker and the Level Designer. Nothing was seen in Unity.

**Answer:** two looks, each for a step up to the right and a step up to the left. They join every other piece at both sides. My tests found no bare-hand way up.

![The four steps](ART-CLIFF-6_sheet.png)

- **Gully:** a deep crack where the rock has slipped.
- **Nose:** a thick pillar standing almost 2 m out of the wall, with the crack behind it.

## Faults first

1. **The step is always exactly 2.0 m.** Another height needs another piece. So the stretches must stand a whole step apart.
2. **The ground must follow it, front and back.** Without the ramps below, he sees under the rock on the high side. The Level Designer has to build them.
3. **Up and Down of one look are the same rock,** pushed up on the other side. From near a careful player could see it. With 65 to 80 places a map, each of the four comes about 16 to 20 times.
4. **A step piece costs more.** A column is about 3,300 triangles, a normal one about 2,700. For 80 places that is about 0.05 million more, if all were near.
5. The front test finds no hold. Seen slanted, that test calls even the approved plain wall climbable, so I do not count it. Instead I looked for every place where he could stand: none.
6. The test leaves out lying snow, his jump, and the game's own ledge finder.

## Rules for the Level Designer

Heights are in metres above the foot of the low stretch. x runs along the wall from the middle of the step column, seen from the front, right is plus.

1. **Place it like any column:** 8 m wide, three rows, row 2 is 8 m up and 2 m back, row 3 is 16 m up and 4 m back. The zero point is the foot of the **low** side.
2. **Up** means higher to the right. **Down** means higher to the left. The high stretch beside it stands at 2.0.
3. **The crack** is at x = 0.35 for the gully and x = 1.75 for the nose.
4. **Ground in front:** 2.0 m high right up to the crack, then down to 0 over the next 4 m on the low side. In the pictures it starts to drop 0.75 m (gully) or 0.55 m (nose) past the crack.
5. **Ground behind the top:** it climbs the 2 m over 4.3 m, half on each side of the crack. The snow cap does the same.
6. **No ledge piece beside a step.** I did not test that pair.
7. A step stands between straight columns only. It has no corner version.
8. Mix the two looks. Do not use the same one twice in view.

## Checked

| Test | Result |
|---|---|
| Sides against every other piece | 0.000 m apart |
| Snow caps against the normal cap | 0.000 m apart |
| Holds from the front, all four | 0 |
| Places to stand on the face, all four | 0 (the ledge wall, as a control, gives 3,285) |
| The same two tests on the solid shapes, read back from FBX | 0 and 0 |
| Bare rock through the snow behind the edge | 0 % |
| Texture | about 57 pixels a metre, a little under the 64 |
| Swap to the far piece at **210 m**, day fog, foot 0 to 40 m over the crash, seen from four sides | worst patch 1.4 to 2.5 grey steps, limit 3 (table below) |

## The swap at 210 m, tested again on 24 Dec

My first test had the foot at the crash's height and the swap at 120 m. The Checker showed that it can be seen there. These are the new numbers at 210 m. Each is the worst patch, and 3 is the limit.

| Foot 40 m over the crash | Front | Left, 45 degrees | Left, 20 degrees | Right, 45 degrees |
|---|---|---|---|---|
| Gully Up | 2.3 | 1.7 | 2.2 | 2.5 |
| Gully Down | 1.7 | 2.0 | 2.0 | 2.3 |
| Nose Up | 1.5 | 1.4 | 2.2 | 2.5 |
| Nose Down | 1.7 | 1.6 | 2.0 | 2.3 |

- **The far nose changed.** Nose Down was 3.6 from the right, because its far top line cut the tip off. The far top line now has more points. A far nose column is about 290 triangles, it was about 250. All 16 far files were written again.
- In this test the outer columns stay near pieces, because my short test wall has open ends.
- Not tested: feet over 40 m, no fog.

**For the climb test in Unity, try Gully Down first,** inside the crack, 17 to 18 m up. With the older, looser limit the Checker found a row of places there that the plain wall does not have.

## Files

In `ArtSource/Props/CliffKit/v11_step/`, all FBX in `fbx/`:

- `Cliff_Step_Gully_Up1`, `Up2`, `Up3` (first, second and third row), and the same for `Gully_Down`, `Nose_Up`, `Nose_Down`. Each has its solid shape inside, `COL_...`.
- `Cliff_Snow_Cap_Step_Gully_Up` and the three others, for the top row. They use the game's snow material.
- The same names with `_Far` for the far version, about 250 triangles a column. They have their own small picture, `CliffStepFar_512x256.png`.
- `CliffStep_All_2048.png`: the one picture for all near step pieces.

## Still open from the Level Designer's list

ld-cliff-2 also asks for a wall piece that turns 15 degrees. It is not made, and nobody has ordered it from me. **Now made: see ART-CLIFF-7.**
