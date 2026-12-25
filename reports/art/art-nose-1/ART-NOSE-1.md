# ART-NOSE-1: the narrow gap at the nose opening is now open

**REPLACED by [ART-NOSE-2](../art-nose-2/ART-NOSE-2.md). Do not take v04 into the game: a better walk test shows it still stops him at the same place.**

**I chose OPEN, not closed.** The gap lies at the end of the right wall, on his way into the nose. Closing it would have cost him part of his way in.

**This changes an approved thing:** the snow wedge in the nose's open end. Its low part, a sill of snow up to 0.42 m high, ran across the opening and round the end of the right wall. That low part is gone. The high part against the left wall stays.

Models: `ArtSource/Levels/CrashSite/v04_nose/`. "Right" is as seen from outside, looking in.

## Weak points first
1. **Not tried in Unity.** I laid the hull and the snow on slopes by the game's own steps, in Blender. The slopes are flat planes, not the real ground.
2. On my plane for seed 1 the steel leaves 0.69 m at the coder's spot (they measured 0.70 m). But the old snow does not touch him there in my test. The real ground is rougher, so my test does not prove the mend. Coder 3's 13 walks on the old shape also held him 0 times, so another 0 will not show a difference. The room at his feet, before and after, will.
3. The inside edge of the wedge is steeper now. He can walk on less of it, so the walkable strip on seed 1 is narrower than before: 1.98 m, was 2.78 m. It is still well over 1.2 m.
4. **On very steep ground (27 degrees, as on seed 2) the wall can lean in over the snow.** In two of eight directions the snow then stops 0.68 and 0.77 m from the wall. **His body is 0.78 m wide, and the old snow touched the wall there, so this can be a new narrow gap that was closed before.** In a third direction the snow still touches the wall, as before. A strip of at least 1.58 m stays walkable in all of them.
5. The low snow hid the edge of the steel floor. On my seed 1 plane that edge now shows up to 5 cm over the snow on the right. The coder's older report says single bits stand up to 28 cm out. On 27 degree ground, in the same two directions as in point 4, the floor stands 1.09 and 1.11 m over the snow in the right half. He cannot step up that.
6. The wedge now reads more as one heap against the left wall.
7. The door in the bulkhead behind is a separate narrow place, about 1 m wide. I did not touch it.
8. The other places where this wedge meets the hull, at the left wall, are as before.

## Top view with the colliders
Drawn from the two collision files.

![top view](1_top_view.jpg)

## The look
Blender, not the game.

![the opening](2_the_opening.jpg)

## Measured
| | before | after |
|---|---|---|
| Solid snow to the right wall, on the model | 0 m, it runs into the wall | **1.40 m** |
| The same, laid on my seed 1 slope | 0.26 m | 1.78 m |
| Narrowest strip his body can walk, first 2.4 m of the way in, seed 1 slope | 2.78 m | 1.98 m |
| The same, worst of 18 slopes (flat, seed 1, 13 and 27 degrees in 8 directions) | 1.68 m | 1.58 m |
| Triangles of the wedge, drawn / solid | 258 / 248 | 196 / 184 |

The 1.40 m is measured on the model as built, straight across to the foot of the wall, and counts snow from 2 cm up. `check.py` counts snow from 5 cm up, on the laid hull, so it gives 1.61 m on level ground.

Every other part of both files is the same, corner for corner. No face of the new wedge is at risk of turning to rock.

## For Coder 3
1. Swap both files together: `CrashSite_v04.fbx` over the game's `CrashSite_v02.fbx`, and `CrashDrifts_col.fbx` over the file of the same name. Names, places and UV sets are as before. Keep the `.meta` files.
2. The drawn wedge and the solid wedge both changed, so one without the other will not match.
3. Leave `NoseOff` as it is. The pair rule should find nothing at the right wall now.
4. Please measure the room at his feet (0.12 m up) at (-23.2, -151.6) on seed 1, with the old files and with the new ones. It was 0.70 m.
5. Please run cw44 on seeds 1, 2 and 13. Seed 2 is the steep one: look there for a new narrow gap between the wedge and the right wall.

Rebuild: `build.py`. Check: `check.py`. Pictures: `render.py`, `top_view.py`.
