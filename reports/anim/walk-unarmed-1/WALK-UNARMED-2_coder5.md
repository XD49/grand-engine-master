# WALK-UNARMED-1, second part (Coder 5, 1 January 2027)

Branch `survival/walk-unarmed-2`, on joint-16 276ea3144. Switch `anim.plain_walk`, OFF. The December page beside this one is the first part; it was finished then but never joined.

## Weak points first

1. The arms swing wide in the plain clips. That looks lighter than the heavy, loaded feel. Nothing was damped.
2. Side steps are not square: shoulders 42 to 44 deg short of the way he goes, hips 20 to 22. He turns his body into the step.
3. There is no plain sprint clip. At his top pace on this snow, 3.2 m/s, he plays the plain run clip (its own pace is 3.6) mixed with a fifth of the walk.
4. There is no plain crouch. Crouched without the rifle he still plays the rifle set.
5. Diagonals are blends of forward and side; there is no clip of their own.
6. Backing off plays the plain run-backward clip, because the walk-backward clip alone is too slow for him (0.9 m/s).
7. Not tested: wood in his arms, slopes, deep snow, other seeds than 1, the animation bench gate on this branch.
8. Co-op: the hand check reads the one LoopGrip in the scene. It moves to the player list after co-op step 1.
9. OFF was checked by the same measures, not picture by picture. The controller was rebuilt; compared with joint-16's, nothing is lost and only the plain parts are added.

## The cause

The aim layer is not it: its weight is 0 when he does not aim. With no rifle in the hands the legs, hips and chest simply played the rifle clips, and a 13 deg chest turn meant for the rifle stayed on.

## Measured in the crash world, seed 1, real keys (degrees to the right of the way he goes)

| | shoulders today | shoulders new | hips today | hips new |
|---|---|---|---|---|
| standing | +66 | +3 | +55 | +6 |
| walking | +39 | +4 | +40 | -1 |
| jogging (Shift) | +50 | +1 | +38 | -1 |
| backing off | +59 | +3 | +37 | +7 |
| axe, walking | +39 | +4 | +40 | -1 |
| axe, jogging | +51 | +1 | +38 | -1 |
| rifle in hands, walking | +39 | +39 | +40 | +40 |

The means above hide the swing within a step: shoulders -20 to +19 deg, the clip's own.
Turning on the spot: 100 of 100 deg both ways, with steps.
Change of set: the rifle put away while walking moves a limb 18 cm in a frame at most, taken again 21; plain walking itself moves one 21.
The legs' pace equals his speed in every row. His speeds are as today.

## A fault of mine, found and mended before this commit

The plain clips' speeds were written into the wrong list of `MixSettings.asset`, so the legs found no pace: he played the run clip while walking, then slowed to half pace, and a knee flicked 32 cm in a frame. The rows are in the right list now, the knee is at 20 cm at most, and the probe has two new checks for it (pace, and walk or run).

## Sprint, and what he does with a tool in hand

- **Sprint:** the game has two paces only, walking and Shift. Measured on this snow: 2.0 and 3.2 m/s. Shift is his sprint, and it is the row called jogging here, so his top speed is measured: shoulders +1, hips -1 deg.
- **Axe:** measured, walking and running. Legs, hips and chest go in the plain set, square to his way. The arm hangs and carries the axe as today; it does not swing with the step.
- **Shovel:** the same rule as the axe, by the code. Not measured: in the run of 1 January `gear.shovel` was off, so no shovel was in his hand.
- **Hammer:** picked in the bar, he walks and runs with the same numbers as empty hands, arms swinging. No hammer is to be seen in his hand in the picture of that run (the build switches were off in it).
- **Clip:** `walk_run_no_rifle_behind_and_side.mp4`, 12 s, on disk beside this page, not in git. Taken with `-cwPlainClip <folder>`.

## The axe

Today: the rifle set for the body, the arms hung by code, and its own clips for the chops. New: the plain set for the body, arms as today. Proposal: keep that. An axe walk set (Melee_Axe_47) is on disk if he wants the axe carried with more weight.

## Also changed

A full rebuild of the animation used to lose the axe chop layers. The rebuild now adds them itself.

## Run it again

`-cw31 -cw38 -cwPlain -cwSeed 1`, film with `-cwPlainFilm <folder>`, each frame's numbers with `-cwPlainTrace` (`CrashWatch/Editor/CwProbeWalkPlain.cs`). Limits are my own: 10 deg square (15 backing off), knee 25 cm a frame, legs' pace within 20%.
