# GUN-KEEPOUT-1 (Coder 5): the gun took his own unseen capsule for a target

Branch `survival/gun-keepout-1`, cut from the play branch `108674581`. Play camera. Batch runs only.

## Weak points first

1. The fault is real with fired rounds. It holds the first play by the Lead's rule.
2. Only three seeds were fired (2, 4, 1), one view (start view, 12 deg down), aiming held, standing still at his hull place.
3. My table had only two turns with the aim on the capsule on the play camera (seed 2 at 45, seed 4 at 45). The "two more turns" are 0, 180 and 225 deg on each seed, where the aim is not on the capsule.
4. Aiming and the trigger are FORCED by the gate's own switches (`GateAim`, `GateTrigger`). The mouse path was not run.
5. The stand-in enemy is a probe plate (0.6 x 1.8 m, 0.1 m thick) that takes hits. It is not a real machine.
6. The hit mark and the + were not looked at as pictures. By the code the + is drawn at the middle of the screen always, so it does not jump. No still was taken.
7. The mend knows the capsule by its name, "body keep-out". `CrashWatchRig.cs` and `HoldRig.cs` know it the same way. A renamed capsule would bring the fault back; the new gate lines would show it.
8. Other reds stay after the mend and are not this fault: in the hull a wall between the muzzle and the aim point stops some rounds (seed 4 at 180: the enemy on the line is not hit, before and after). That is the camera standing off his shoulder. The same on seed 2 at 0 deg: the round stops in the hull's nose about 31.5 m short of the aim point, before and after; the enemy on the line was hit only because it stood nearer than that wall.
9. The old gun bench gate (`GunPlayGate`) is red with and without the mend, the same four lines. Not from this change. Not looked into.

## What the fired rounds show (before the mend)

| seed, turn | the gun's aim point | what the + is on to the eye | the round | enemy on the +'s line | his health |
|---|---|---|---|---|---|
| 2, 45 deg | his capsule, 1.73 m from the camera | hull wall at 3.10 m | goes 160 deg off the view, ends on his capsule 0.5 m from the muzzle | not hit | 100 -> 100 |
| 4, 45 deg | his capsule, 0.70 m from the camera | bulkhead at 2.89 m | goes 176 deg off the view, ends on his capsule 0.5 m from the muzzle | not hit | 100 -> 100 |
| 1, 45 deg (control, aim not on the capsule) | hull wall at 3.04 m | the same | ends on the aim point | hit | 100 -> 100 |
| open ground, 0 and 180 deg, all seeds | ground 8.7 to 41 m | the same | ends within 0.31 m of the aim point | hit, 6 of 6 | 100 -> 100 |

So: the round is fired backward at him and stops on the capsule. It makes a "hard" miss mark there. He takes no damage. An enemy standing on the + is not hit.

## The mend

One line in `Loop/GunPlay/LoopGun.cs`: `Mine` also counts a collider named "body keep-out". No number changed (damage, spread, range untouched).

## After the mend

| seed, turn | the gun's aim point | the round | enemy on the +'s line |
|---|---|---|---|
| 2, 45 deg | hull wall at 3.10 m, 0.00 m from what the eye sees | ends on it | hit |
| 4, 45 deg | bulkhead at 2.89 m, 0.00 m from what the eye sees | ends on it | hit |

Rounds that end on his capsule: 1, 1, 0 before (seeds 2, 4, 1 on round 1; both rounds of the turn ended there) and 0, 0, 0 after.

## Gates

| gate | before | after |
|---|---|---|
| fired rounds (`-cw31 -cw38 -cwCam -cwCamFire`), seed 2 | exit 1, 3 FAIL | exit 0 |
| the same, seed 4 | exit 1, 3 FAIL | exit 0 |
| the same, seed 1 | exit 0 | exit 0 |
| rifle gate (`-cw31 -cw38`), seed 1 | 20 ok (Coder 3's record) | 20 ok, exit 0, 0 exceptions |
| `Gun4SiegeGate` | not run before | passed, exit 0 |
| `GunPlayGate` (old bench) | exit 1, 4 FAIL lines | exit 1, the same 4 FAIL lines |

Gate outputs (the gates' own lines, cut from the logs): `rifle_gate_after_seed1.txt`, `gun4siege_after.txt`, `gunplay_before.txt`, `gunplay_after.txt` in this folder. The rifle gate was not run before the mend by me; its 20 ok before is Coder 3's record.

The hull camera card's aim counts (5 and 9 of 32) were measured with the gun before this mend. They need a new run on the mended gun, both cameras, before the card goes to the director; when is the Lead's call.

Lines files: `reports/anim/hull-cam-1/hull_cam_lines_firebefore_seed{2,4,1}.txt` and `..._fireafter_seed{2,4,1}.txt`. 12 rounds a run, 0 exceptions in every run.

## How to run

As the other CwProbe gates: `-executeMethod GE.Survival.CrashWatch.EditorTools.CwProbe.RunAndQuit -cw31 -cw38 -cwCam -cwCamTag <tag> -cwCamFire -cwSeed <n>`.
