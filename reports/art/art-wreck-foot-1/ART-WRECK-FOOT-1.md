# ART-WRECK-FOOT-1: a deep snow foot, so the small wreck can stand on real ground

![sheet](sheet.jpg)

*Blender, not the game. Nothing was tried in Unity. The sheet compares the snow of version 4 (left) with the new one (right).*

**Snow files changed on 24 December, after the Checker.** A small edge of the snow stood open at 14 of the 40 places, by up to 0.21 m. It is closed now.

**A worse fault, mine since version 3: the solid copy of the snow had the door ramp upside down.** Unity's colliders work from one side, so he would probably have sunk through the ramp. All solid snow looks up now. Do not use the snow files of versions 3 and 4.

**Take the four snow files again;** the wreck, the door leaf and the far file are the same.

**This is its own job, not part of ART-PLANE-1.** The current wreck needs the foot whichever aircraft wins.

## Cons first

1. **The real ground is rougher than 0.6 m.** The Level Designer's 0.6 m was counted on squares of 2 m. On the full 1 m ground, the same 40 places have 0.71 to 0.96 m. I sized the foot for that.
2. **It needs a rule for the height.** The wreck cannot just be put on the middle of the slope. The rule is below.
3. **The snow costs twice as much:** 856 triangles, up from 412. Most of the new part is under the ground and never seen.
4. **The solid snow is not proved in Unity.** I checked the four files triangle by triangle (`chk_up.py`): in the solid snow, and in the same snow he sees, none looks down. Nobody has walked on it.
5. **A few folds show in the snow** on the door's side, left of the ramp, where the ground falls away.
6. **The marks for the four outside pieces of wood are wrong on rough ground,** by up to 0.61 m too high or 0.42 m too low. The game must drop the wood and the door leaf onto the snow.
7. **The ramp can be steeper than before:** 40 degrees at the worst of the 40 places. He walks up to 42.
8. **The far version has no snow,** as before. I did not test the far swap again.

## What changed

| | Version 4 | Version 5 |
|---|---|---|
| Edge of the snow | ends 0.15 m under a flat slope | goes on down, 2.3 m deeper, and more on the low side |
| Ramp to the door | ends 0.25 m under the ground | goes on down at the same slope, with closed sides |
| Low fin | its tip hung 0.59 m over the snow | a drift reaches the tip |
| Torn-off door leaf | fixed to the wreck, hung in the air over a hollow | its own part, lies on the ground |

- The hull, the room, the door, the finds and the wood inside are the same as in version 4.
- The fin was my old fault. It hung on flat ground as well.

## The rule for the height

1. Take the slope file nearest to the slope: 3, 11, 15 or 20 degrees.
2. Turn the wreck so its tail points down the hill.
3. Start with the wreck at the height of the average slope under it.
4. Find the highest real ground under the floor. The floor is 3.2 m wide and 5.2 m long.
5. Move the wreck up or down until its zero height is level with that highest ground. The floor is then 5 cm above it.
6. Do the same check along the ramp, so that no ground sticks out of it.
7. Never move it down more than 0.15 m.

At the 40 places this moves the wreck between 0.15 m down and 0.37 m up. The exact sum is `seat()` in `tail5.py`.

## Checked at the 40 real places

| | Version 4 | Version 5 with the rule |
|---|---|---|
| Places with a gap under the snow's edge | 40 of 40 | **0 of 40** |
| Worst gap | 1.44 m | none |
| Places where ground comes through the floor | 3 | 0 |
| Places where the door is buried | 0 | 0 |
| Steepest ramp | 37 degrees | 40 degrees |

- The ground is the Level Designer's 1 m land for seeds 1 to 40, at the places in LD-WRECK-SEEN-1.
- The snow is wider than the 14 x 14 m on which humps are measured. The gap check does not use that square. It follows the snow's own edge, on 41 x 41 m of land round each place.
- I also tried six made grounds on each slope: flat, hump, hollow, leaning to the door, leaning away, and a saddle.
- **Two counts give 0 of 40.** `check5.py` tests 21 points on each open edge. `chk_edge.py` tests 27, and asks whether a standing man can see it from 7 or 11 m. It also finds no gap on the 24 made grounds.
- All 40 places have slopes of 10 to 16 degrees, so the 3 and 20 degree files were only tried on made ground.
- Not tested: the wind in the room, how he fits inside, and what he sees from far. The hull did not change, so the older numbers should hold.
- The drift under the fin was not walked. It is outside the way to the door.

## Files

`ArtSource/Props/SmallWreck/v05/fbx/`

- `Small_Wreck_T5.fbx`: the wreck, 1,356 triangles, with its marks and collider.
- `Small_Wreck_T5_DoorLeaf.fbx`: the torn-off door, 12 triangles. Its mark in the snow files is `PLACE_DoorLeaf_` with the slope in the name.
- `Small_Wreck_T5_Snow_3deg.fbx`, `_11deg`, `_15deg`, `_20deg`: 856 triangles each, 32 more in the door, and a collider.
- `Small_Wreck_T5_Far.fbx`: 620 triangles.
