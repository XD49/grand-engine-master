# HULL-PICTURE-1, the aim: where the crosshair lands and where the round goes (Coder 5, 27 December)

The Lead's order of 27 December on `bad5c8512`. Branch `survival/look-through-h3`. **Nothing is merged. The proposal does not go into the first play (the Lead).**

Probe `-cwCamShot` (gate `hullcam`), on the play branch's camera (`Core/FollowCameraClip.cs` as at `fe0738cc4`; the same file at `108674581`) and on the proposed camera. Seeds 1 to 4, one run each. In the hull: 8 turns, start view and level view, from the hip and aiming (32 measures a seed). Open ground: 4 turns, level and start view (16 measures a seed).

## Weak points first

1. **No round was fired.** The crosshair point is the gun's own `AimPoint` (called by reflection) and the muzzle is the gun's own. The round's line is the probe's copy of the gun's rule: the first thing from the muzzle toward the crosshair point that is not his own. The cone of the rifle is left out.
2. **One run for each seed and camera.**
3. **In the hull only the 2 m board could be set in most turns.** A wall is nearer than 5 m. Boards at 5 m: 0 to 4 of 16 measures; at 10 and 30 m: 0 to 2. So "at 10 and 30 m in the hull" is answered for few turns, all with the play branch's camera.
4. **Aiming is FORCED by the gate's aim switch**, not by the mouse.
5. **The board is 4 m square and may stand through a hull wall.** A round that meets that wall first is counted as off the board.
6. **A fault in the gun shows with BOTH cameras; it is not mine to mend** (`Loop/GunPlay/LoopGun.cs`): the gun does not count the hold's "body keep-out" capsule as his own. Where the middle of the picture passes through that capsule, the crosshair point is on his own body and the round goes there. With the play branch's camera this is seed 2 at 45 deg and seed 4 at 45 deg, at the whole arm on seed 2 (camera 1.81 m behind him, only 0.20 m to the right). A follow-up for the gun's owner.

## What the numbers say

**Open ground: the two cameras are the same, and every board that could be set is hit.** On all four seeds: boards at 2 m 16 of 16, at 5 m 14 to 16 of 16, at 10 m 8 to 14, at 30 m 4 to 10 set (rising ground is nearer in the rest); on every one the crosshair is on the board and the round lands within 0.1 m of it. The 4 to 6 "round more than 0.3 m off" on open ground are level views into the sky: nothing is within the gun's 90 m, and the two lines end 2.6 m apart there.

**In the hull, of 32 measures a seed:**

| seed | crosshair on his own body: play / proposed | round more than 0.3 m from the crosshair point: play / proposed |
|---|---|---|
| 1 | 0 / 1 | 0 / 0 |
| 2 | 4 / 3 | 10 / 2 |
| 3 | 0 / 3 | 0 / 6 |
| 4 | 4 / 6 | 4 / 10 |
| all | 8 / 13 of 128 | 14 / 18 of 128 |

Either fault (the Checker's sum): 14 of 128 measures with the play branch's camera, 25 of 128 with the proposed one. By turns: 5 of 32 now (seed 2 at 0, 45, 180, 225; seed 4 at 45), 9 of 32 proposed (seed 1 at 315; seed 2 at 270, 315; seed 3 at 90, 270; seed 4 at 90, 135, 270, 315).

**From the looking-down pose the crosshair is on his own body in 12 of 20 measures, and nothing farther than 4.5 m can be aimed at.** ("The aim is lost" was too wide.) In the other 8 of the 20 the round is 0.00 m off its point, on the snow bank or a hull wall 2.6 to 4.5 m from the camera. Looking up out of the pose was not run. In the turns where the pose stands in full (seed 2 at 270 and 315 deg, seed 4 at 270 and 315 deg) or at 0.72 (seed 3 at 90 deg), the camera is over his head looking 34 to 69 deg down. The crosshair is on his own body 0.5 to 0.8 m from the camera in 12 of the 20 measures there (seed 2: 3, seed 3: 3, seed 4: 6); In those 12 the round's line is 150 to 176 deg off the view's line: the round goes back toward himself. Aiming makes it steeper (10 deg more down). With the play branch's camera the same turns have the crosshair on the wall in front of him and the round on it (0 of those measures on his body), though he is out of the picture in two of them.

**From the left shoulder the crosshair sees past a wall the rifle cannot.** The rifle stays in his right hand. Seed 4 at 90 deg (camera 0.60 m left): the crosshair is on the far wall 4.4 m ahead, the muzzle is 0.02 m from the bulkhead at his right, and the round stops in that bulkhead, 2.4 to 4.2 m from the crosshair point. The 2 m board: crosshair on it, round 1.8 to 1.9 m off. Seed 4 at 135 deg: 0.7 m off. On the play branch's camera these two turns have crosshair and round together on the near wall (and the picture is red: that wall fills it). In the other left-shoulder turns (seed 1 at 0 and 45, seed 2 at 0 and 45, seed 3 at 135 and 180, seed 4 at 0 and 45) crosshair and round agree.

**Also with the proposed camera, right shoulder:** seed 3 at 270 deg, the whole arm: the muzzle is in the bulkhead at his left hand side of the view (0.00 m from the muzzle), the round 0.5 to 2.8 m off. With the play branch's camera that turn has no such line.

**With the play branch's camera, seed 2 at 0 and 180 deg:** the crosshair is on the ground outside (35 m) or on the floor, and the round stops in the hull's nose wall 0.35 to 5 m from the muzzle (up to 31 m off). The proposed camera does not have these. Seed 2 at 225 deg, level view, now: the crosshair is on nothing within range and the round stops 61 and 81 m short of that point (on the ground, on the hull's middle).

**Proposed, seed 1 at 315 deg, level view, aiming:** the crosshair is on his own body with the pose only 0.33 in.

## Read as one line each

- Open ground: no change, the aim is true with both.
- The left shoulder: a true gain in the picture, and one new kind of miss (the round into the wall at his right that the crosshair does not show), seen in 2 of 10 left-shoulder turns.
- The looking-down pose: he is seen; in 12 of 20 measures the aim is on himself, in the rest on things within 4.5 m. It mends two red turns and one near-red at the cost of the aim in five turns.

## Files

`hull_cam_lines_shotplay_seed1..4.txt` (play branch's camera), `hull_cam_lines_shotnew_seed1..4.txt` (proposed). Probe: `CrashWatch/Editor/CwProbeHullCam.cs` (`HullCamShot`, `ShotMeasure`).

## Recount on the mended gun (27 December, the Lead's order)

The numbers above were measured with the gun before GUN-KEEPOUT-1 (`73a314bca`). The one-line mend was brought onto this branch only to measure. Eight new runs, the same probe (`-cwCamShot`), tags `shotplay2` (the play branch's camera) and `shotnew2` (the proposed camera), seeds 1 to 4, all exit 0, 0 exceptions. As before, no round is fired in these runs: the round's line is the probe's copy of the gun's rule.

Weak points: the same as above (one hull place a seed, standing still, two views, hip and aiming). The fired-round test is on `survival/gun-keepout-1`.

| in the hull, of 128 measures | play camera, old gun | play camera, mended | proposed, old gun | proposed, mended |
|---|---|---|---|---|
| the crosshair on his body keep-out | 8 | 0 | 13 | 0 |
| the round more than 0.3 m from the crosshair point | 14 | 5 | 18 | 12 |
| turns of 32 with either fault | 5 | 3 | 9 | 3 |

Turns with a fault on the mended gun:
- Play camera: seed 2 at 0, 180, 225; 5 measures, the round 3.0, 31.5, 31.6, 60.6 and 81.4 m from the point. At 0 and 180 the round stops in the hull's nose short of the point. At 225 (level view) the crosshair is on nothing within 90 m; the round lands on the ground 81 m short from the hip and on HULL_Mid 61 m short when aiming.
- Proposed camera: 12 measures, the round 0.5 to 4.2 m from the point. Seed 3 at 270 (right shoulder, 0.5 m off in the start view on the same hull piece, 2.8 m off in the level view); seed 4 at 90 (2.4 to 4.2 m off) and 135 (0.7 m off, mostly on the same hull piece), both from the left shoulder.

The looking-down pose (5 turns, 20 measures): the crosshair is on the snow bank, the ground or the hull wall 2.5 to 4.5 m from the camera, and the round lands 0.00 m from that point in all 20.

Open ground: unchanged by the mend, the same numbers with both cameras.

Lines: `hull_cam_lines_shotplay2_seed{1..4}.txt`, `hull_cam_lines_shotnew2_seed{1..4}.txt`. The eight card pairs were made again from these runs' stills.
