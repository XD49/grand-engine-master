# LOOK-THROUGH-1: the look-through mend alone, on the trunk tip (Coder 5)

Branch `survival/look-through-1`, from `survival/sleeper-1` @ `395e1f927`. Ordered by the Lead on 26 December; the Checker named it as never run alone (HULL-CAM-1, check `a19ea02ae`).

## Weak points first

1. **Two walls are left after the mend, and they are not the look-through.** Seed 2, turn 0: `HULL_Nose` between his head and the camera for 0.81 s (before: 2.51 s). Seed 4, turn 0: `HULL_Nose_BulkR` for 1.60 s (before: 2.48 s). Nothing is looked through in those turns. I take them for the room rule of round 2 as it stands on the trunk ("the wall in the picture at turn 0", HULL-CAM-1); I did not prove that here.
2. **On seed 2 he hardly jumps.** He rose more than 0.15 m in 2 of 8 turns, before and after (0.12 to 0.18 m; once 0.00). Something is over his head there. Line H0 is red on seed 2, so that seed's hop proves little; the look-through was there all the same before the mend (6 of 8 turns).
3. **The look-through was on from the first frame, not from the hop.** "Looked through for 2.50 s" of a 2.5 s reading means it stood before he left the ground. So the hop is not what starts it on the trunk; standing in the hull with a wall behind him is enough in those turns. I did not look for which part of the rule lets that in.
4. **Line H3 (the camera out from under the roof) is a weak line.** Facing into the hull with the mouth behind him the camera stands in the open mouth, with nothing wrong. It is red on seeds 1 and 2 after the mend (2 and 1 turns) and I read those as the mouth; not checked by a still.
5. **No climb run on this branch.** The mend sits in the free climber's file. With a roof over his head the ground look-through is off; a climb under an overhang or in a cave could lose its look-through. On `survival/hull-cam-1-r2` the climb parts were run with it (round 3), not here.
6. **One run a seed, at night, no still, no film.** The director has not seen it.

## What the mend is

One rule in `Anim/Mix/FreeClimb/FreeClimberMore.cs`, `Behind()`: on the ground, with the room rule on and a roof over his head, the wall behind him is not a rock face to look through. Three lines; the same as on `survival/hull-cam-1-r2` @ `351de98ec` (it hangs on `roomOn` alone).

## What the probe does (`CrashWatch/Editor/CwProbeHullCam.cs`, switch `-cwCamHop`)

At his hull place, in each of 8 turns: Space for a jump, then 2.5 s read every frame: is anything looked through (the free climber's own count), is a wall between his head and the camera, is the camera out from under the roof. Lines H0 to H3 judge and can go red.

## Before against after (turns of 8)

| seed | looked through, before / after | a wall between, before / after | camera with no roof over it, before / after |
|---|---|---|---|
| 1 | 6 / 0 | 0 / 0 | 1 / 2 |
| 2 | 6 / 0 | 3 (2.46 to 2.51 s) / 1 (0.81 s) | 3 / 1 |
| 3 | 2 / 0 | 0 / 0 | 0 / 0 |
| 4 | 8 / 0 | 3 (2.48 to 2.51 s) / 1 (1.60 s) | 3 / 0 |
| 5 | 8 / 0 | 3 (2.44 to 2.51 s) / 0 | 3 / 0 |

What the director would see on the trunk today, by these lines: standing in the hull, in most turns the hull wall behind him is drawn see-through, and in about a third of the turns on three of five seeds the camera stands outside the hull with the wall between. After the mend the hull is never see-through.

Files: `hull_cam_lines_hop_before_seed1..5.txt`, `hull_cam_lines_hop_after_seed1..5.txt`.

## To run

`-executeMethod GE.Survival.CrashWatch.EditorTools.CwProbe.RunAndQuit -cw31 -cw38 -cwCam -cwCamHop -cwCamTag <tag> -cwSeed <n>`, about 85 s a seed.
