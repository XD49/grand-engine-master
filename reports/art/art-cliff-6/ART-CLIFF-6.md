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
| Swap to the far piece at 120 m, day fog | worst patch 2.4 to 3.7 grey steps, at the edge of what I call invisible. **Tested at the wrong height: the swap is now 210 m, see ART-CLIFF-5.** The step pieces were not drawn again at 210 m |

## Files

In `ArtSource/Props/CliffKit/v11_step/`, all FBX in `fbx/`:

- `Cliff_Step_Gully_Up1`, `Up2`, `Up3` (first, second and third row), and the same for `Gully_Down`, `Nose_Up`, `Nose_Down`. Each has its solid shape inside, `COL_...`.
- `Cliff_Snow_Cap_Step_Gully_Up` and the three others, for the top row. They use the game's snow material.
- The same names with `_Far` for the far version, about 250 triangles a column. They have their own small picture, `CliffStepFar_512x256.png`.
- `CliffStep_All_2048.png`: the one picture for all near step pieces.

## Still open from the Level Designer's list

ld-cliff-2 also asks for a wall piece that turns 15 degrees. It is not made, and nobody has ordered it from me.
