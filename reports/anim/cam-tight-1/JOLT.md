# CAM-TIGHT-1: the jolt as he leaves the wall, cause and mend

Coder 5, 28 Dec. For the Lead. Weak points first.

## Weak points

1. **The climb gate is still red: 454 red lines, with either camera.** None of them is a camera step or an out-of-picture line. 408 are "hips in body keep-out", the rest are limbs in the rock, the cut tables and the like. They are the old climb reds, the same count with the mend switched off.
2. **One run of each.** Three whole runs on the same tree, batch -nographics. Run-to-run noise was not measured.
3. **The mend changes the play camera too.** It acts on every cast the camera makes, not only on the room rule. The play camera's own old camera reds went with it (see the table).
4. **The rooms were checked in a reduced run only.** Standing turns and walks in four rooms, the room climb, and one hull hop (seed 1). Not the four seeds.
5. **Two "mouse swung 130 deg" cases show a 17.5 cm camera change.** The gate does not count them (the mouse moved the camera). Same number with and without the mend.
6. **The picture pair is from the playground, not the approved white-day look.**
7. **Nobody has looked at this in play.** The camera's feel is the director's to judge.

## The cause

The hold makes a capsule named "body keep-out". It follows him but is not his child.
The camera skipped only his children, so its feelers felt this capsule as world.
As he topped out, the wide roof feeler hit it about 1.78 m over his feet.
The camera took that for a roof 1.85 m up, so the room rule came in.
It pressed the camera down by up to 0.275 m and cut the arm from 1.85 to about 1.2 m.
A frame or two later the capsule was gone and the camera sprang back. That is the jolt.
On generated land at 99,-72 the same press put his head over the top edge of the picture for 0.58 s.

## The mend

`Core/FollowCameraClip.cs`: the camera now treats a collider named "body keep-out" as his own, like his children.
One switch for probes only (`KeepOutIsWorld`, gate flag `-climbKeepOutOld`) gives the old behaviour for a before and after run.
Nothing in `MixBody.cs` was touched.

## The whole gate, same tree (play branch 122b0f749 with STEP-OVER-1, merged in at ce0d79820)

| red kind | before the mend | mended camera | play camera, with the mend |
|---|---|---|---|
| all red lines | 596 | 454 | 454 |
| the camera's step changed (> 8 cm) | 23 (8.2 to 13.1 cm) | 0 | 0 |
| out of the picture (> 0.01 s) | 25 (worst 0.58 s) | 0 | 0 |
| not the whole body in the picture | 96 | 2 | 2 |
| after the climb worse than a bare-hands let-go | 6 | 0 | 0 |
| hips in body keep-out (old, not the camera) | 408 | 408 | 408 |

Worst camera change left in a counted case: 7.6 cm (built wall and floor, at taking hold). Limit 8 cm.
The worst jolt case (generated land at 95,-69): 10.6 cm before, 2.2 cm after.
Generated land at 99,-72: out of the picture 0.58 s before, 0.00 s after.

## The rooms (reduced check, mended, against the approved run)

| check | approved run | with the mend |
|---|---|---|
| bad turns, all places | 13 of 56 | 13 of 56 |
| a wall between his head and the camera | 0 of 56 | 0 of 56 |
| turns with an aim fault | 11 of 112 | 10 of 112 |
| walks in and out | | same within 0.03 s |
| hull hop, seed 1 | | camera within 2 cm |
| room climb, 7 stills | | 6 the same within 4 cm; the last has the camera 1.77 m from his head, was 1.51 m |

## Picture pair

`jolt_pair_worst.jpg`: generated land at 95,-69, 4.82 s, the frame before the spring back. Left before the mend, right after.

## Files

- `climb_gate_merged_before_mend.txt`, `climb_gate_merged_mended.txt`, `climb_gate_merged_play.txt`: the three whole runs.
- Gate flags added: `-climbKeepOutOld`, `FC_CAMTRACE=1`, `FC_JOLT=<tag>` with `FC_JOLT_T=<s>`.
