# LOOK-THROUGH-1: the look-through mend alone, on the trunk tip (Coder 5)

Branch `survival/look-through-1`, from `survival/sleeper-1` @ `395e1f927`. Ordered by the Lead on 26 December; the Checker named it as never run alone (HULL-CAM-1, check `a19ea02ae`).

## Weak points first

1. **Two walls are left after the mend, and they are not the look-through.** Seed 2, turn 0: `HULL_Nose` between his head and the camera for 0.81 s (before: 2.51 s). Seed 4, turn 0: `HULL_Nose_BulkR` for 1.60 s (before: 2.48 s). Nothing is looked through in those turns after the mend. **Corrected (the Checker's check `bfac4acd4`):** seed 2 turn 0 was never looked through, before or after, so that wall is not this fault. Seed 4 turn 0 was looked through for 1.88 s before, and its 1.60 s wall after has no cause named in a log. That they are round 2's room rule is my guess; not proved.
2. **On seed 2 he hardly jumps.** He rose more than 0.15 m in 2 of 8 turns, before and after (0.11 to 0.18 m; once 0.00). **Why is not shown (the Checker): the log gives the roof on seed 2 at 2.6 m over his feet, so it is not a low roof.** I did not look for the cause. Line H0 is red on seed 2, so that seed's hop proves little; the look-through was there all the same before the mend (6 of 8 turns).
3. **The look-through was on from the first frame, not from the hop.** "Looked through for 2.50 s" of a 2.5 s reading means it stood before he left the ground. So the hop is not what starts it. **Corrected (the Checker, read from `Behind()`, not run): "standing in the hull is enough" does not fit the code.** On the ground the rule needs him to press toward the wall, and the probe presses no walking key. The likely start is the probe's own set-down, 0.1 m over the floor before each reading: he is in the air for a moment, and the wall then stays see-through while the camera's sweep touches it. So the probe shows that a moment in the air inside the hull starts it and that it then stays; it does not show a plain stand doing so.
4. **Line H3 (the camera out from under the roof) is a weak line.** Facing into the hull with the mouth behind him the camera stands in the open mouth, with nothing wrong. It is red on seeds 1 and 2 after the mend (2 and 1 turns) and I read those as the mouth; not checked by a still. **On seed 1 turn 0 the camera with no roof over it went from 0.00 s before to 2.37 s after the mend (the Checker): why is not shown. Nothing was looked through in that turn before the mend either, so the mend had nothing to change there; it may be a difference between two runs (the Checker's check `1eb225588`).**
5. **No climb run on this branch; the climb parts are owed once here before a merge (the Checker).** The mend sits in the free climber's file. With a roof over his head the ground look-through is off; a climb under an overhang or in a cave could lose its look-through. On `survival/hull-cam-1-r2` the climb parts were run with it (round 3), not here.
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

What the director would see on the trunk today, by these lines: after a moment in the air inside the hull (the probe's set-down; a plain stand is not shown to start it, see weak point 3), in most turns the hull wall behind him is drawn see-through and stays so, and in about a third of the turns on three of five seeds the camera stands outside the hull with the wall between. After the mend nothing is looked through in these runs. **"Never" would be too wide (the Checker): the mend stops a start under a roof; it does not end a look-through that is already on. A hop outside the mouth and then a walk in is not run.** Also corrected: on seed 2 the wall and the camera outside come together in 2 of 8 turns, not 3.

Files: `hull_cam_lines_hop_before_seed1..5.txt`, `hull_cam_lines_hop_after_seed1..5.txt`.

## To run

`-executeMethod GE.Survival.CrashWatch.EditorTools.CwProbe.RunAndQuit -cw31 -cw38 -cwCam -cwCamHop -cwCamTag <tag> -cwSeed <n>`, about 85 s a seed.
