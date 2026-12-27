# HULL-PICTURE-1: why the picture at his hull place is bad, and a proposed mend (Coder 5, 27 December)

The Lead's order of 27 December, after LOOK-THROUGH-1 H3 round 3. Branch `survival/look-through-h3`. **A proposal: no camera change is merged anywhere.** The camera file on this branch is a trial for the Checker and the Lead.

Probe: `-cwCamHop -cwCamRifle` (gate `hullcam`). Eight turns at his hull place, 2.5 s standing, then a hop on Space, the Lead's two tests in every frame. The rifle is in his hands in every run here (FORCED: he is set down at the lying rifle and the game's own `TakeRifle` is called).

## Corrections after the Checker's check (main `593da7882`), 27 December. These overrule the lines below.

1. **Weak point 3, "the aim point is on the far wall" is wrong.** On seed 4 at 315 deg the middle of the picture meets his own body's keep-out at 0.51 and 0.59 m, and in the still the middle lies on the floor. From the looking-down pose the aim is not on the far wall.
2. **The looking-down pose comes in five turns of 32, not one:** in full on seed 2 at 270 and 315 deg and on seed 4 at 270 and 315 deg, and 0.72 on seed 3 at 90 deg. Both turns at 270 deg were already ok without it.
3. **Seed 2 at 45 deg does not "stay" red. The later camera makes it red.** With the play branch's camera it is ok (0.18 covered).
4. **The later camera goes over his left shoulder in 10 of 32 turns,** against none on the play branch.
5. **The addition mends three turns, not four.** Seed 3 at 225 deg reads 0.31 for 0.50 s with and without it.
6. **"Where the arm is under 0.7 m" is not what the addition does.** It measures the room behind a point near his head's middle line (at most 0.1 m to the side), not the arm the camera has. So seed 3 at 45 deg (arm 0.48 m) and at 0 deg (0.65 m) get slot 0.00, and seed 1 at 315 deg (0.49 m) gets 0.03.
7. **Cause A, two of the seven rows (seed 1 at 0 deg, seed 3 at 135 deg): the wall behind him is not near.** The near wall is at his right; the camera, moved 0.6 m right, has its arm cut by that wall.
8. **The run that matters most before any merge (the Checker): the aim, from the looking-down pose and from the left shoulder.** Not run.

The aim run and the page for a director's card came after: `HULL-PICTURE-1-AIM_coder5.md`, `HULL-PICTURE-1_card.md`. **The proposal does not go into the first play (the Lead).**

## Weak points first

1. **One run for each seed and camera. Numbers move from run to run** (round 3 showed 0.2 on one number). A turn within 0.05 of a limit can fall either way.
2. **The proposal is two parts and only the hop probe was run on it.** Not run: the hull camera's own gates (rounds 3 to 5: 8 turns, aim turns, the walk through the mouth), the climb gate under the overhang, the camera's cost, open ground. Round 9 has the full aim run on seed 4 red with the later camera (A3, A4, A5); that stands.
3. **The new part (the slot pose in a room) looks straight down at him.** On seed 4 at 315 deg the picture is his head, shoulders and rifle from above at the bottom edge, the walls filling the rest. He is seen, and the aim point is on the far wall, but it is a strange picture. Whether that is wanted is the director's eye, not mine.
4. **The new part can stand half in.** Seed 3 at 90 deg rests at slot 0.72 (the arm is 0.61 m, between the 0.5 and 0.7 m where it comes in). Nothing was seen to flicker, and nothing tested for it.
5. **One turn stays red: seed 2 at 45 deg, 0.28 covered for 2.35 s** (limit a quarter). By my eye that still is a good picture: he is whole, the wall beside him runs along the right. The test counts a wall that runs beside the arm.
6. **Seed 3 at 225 deg reads 0.31 covered for 0.50 s**, right on the time limit, during the hop.
7. **Seed 2: he does not rise in every turn** (H0 red with every camera: 5, 4 and 3 of 8). The roof there is 2.7 m over his feet. Not looked at further.
8. **No pack is drawn on his body in this world**, as far as I can see in the stills; only the rifle. In the stills of seeds 1 and 2 I cannot see the rifle either (the log says it is in his hands); on seed 4 it is plain.
9. **Why the look-off switch was lost in one run of round 2: not found.** That run's own log has the flag on its command line, play entered with no reload of the code, and the same compiled code as the three runs before it where the switch acted. Either the static was false when the climber read it, or the climber's look-through did not run at all in that run; the log cannot part the two. The probe now holds the switch every frame and counts losses (0 in every run since).
10. The trial camera file here lacks the climber's half of round 3 (`RoomHold`, in `FreeClimberMore.cs` on `survival/hull-cam-1-r2`). It does not matter standing in the hull; it does on a climb under a roof.

## The cause, named (files `hull_cam_lines_why_seed1..4.txt`, the play branch's camera)

The play branch has only the first form of camera rule 8 (a room). Hull camera rounds 3 to 11 are on `survival/hull-cam-1-r2` and were never merged.

**A. He at the bottom edge or out of the picture: the wall behind him is nearer than about 1 m.** The arm is cut (0.0 to 0.8 m of 1.85 m). The camera then sits at head height (1.6 to 1.9 m over his feet), 0.5 to 0.6 m to his right and almost level with him, looking 22 deg down past him. His body points leave the frame below.

| seed, turn | wall behind | arm | his points out below (of 16) |
|---|---|---|---|
| 1, 0 deg (NOT a wall behind: the wall is 0.76 m at his right and cuts the arm of the camera moved 0.6 m right) | open | 0.44 m | 11 |
| 2, 0 deg | 0.83 m | 0.01 m | 14 |
| 2, 315 deg | 0.48 m | 0.14 m | 14 |
| 3, 45 deg | 0.96 m | 0.43 m | 9 |
| 3, 135 deg (NOT a wall behind: the wall is 0.96 m at his right) | 2.94 m | 0.20 m | 11 |
| 4, 0 deg | 0.78 m | 0.02 m | 14 |
| 4, 315 deg | 0.43 m | 0.50 m | 10 |

**B. The near wall across the picture: a wall 0.4 to 0.8 m to his right.** Rule 8 moves the camera out to 0.6 m right, so it stands almost on that wall. The wall within 0.5 m of the camera fills 0.28 to 0.44 of the picture (seed 1 at 0 deg: 0.28; seed 2 at 0: 0.39; seed 3 at 90: 0.36; seed 4 at 0: 0.44; seed 4 at 45: 0.35). Where the arm is whole and the wall runs beside it at about 1 m (seed 4 at 135 deg: 0.38; seed 2 at 180 and 225) it fills the right third from farther off.

In several turns both act at once (seed 1 at 0 deg, seeds 2 and 4 at 0 deg): a wall right AND the arm cut.

## The proposal

1. **The later camera as it stands on `survival/hull-cam-1-r2` (`02157ea13`).** It weighs both shoulders and goes over the left one where a wall stands on his right (cause B), and under any roof it keeps the pivot at the shoulder.
2. **One addition for cause A** (`roomSlotArmM`, 0.7 m; 0 = off): under a roof, where the room behind a point near his head's middle line (at most 0.1 m to the side; NOT the camera's own arm) is under 0.7 m, the camera takes the slot pose of rule 7 (up over his head as far as the roof lets it, looking down at him). In `FollowCameraClip.cs`, `SlotWant`.

## Before and after by the Lead's two tests (red turns of 8 at the starting limits; rifle in his hands)

| seed | play branch camera (`why`) | part 1 (`r2cam`) | parts 1 and 2 (`r2slot`) |
|---|---|---|---|
| 1 | 1 (0 deg a, b) | 0 | 0 |
| 2 | 4 (0 b; 180 a; 225 a; 315 b) | 2 (45 a; 315 b) | 1 (45 a) |
| 3 | 4 (45 b; 90 a; 135 a, b; 180 a) | 2 (90 a; 225 a for 0.50 s) | 0 (225: 0.31 for 0.50 s, on the limit) |
| 4 | 6 (0 a, b; 45 a; 90 a; 135 a; 225 a; 315 b) | 1 (315 b) | 0 |

The worst turns, play branch against parts 1 and 2:

| seed, turn | play branch: (a) most covered, s over a quarter; (b) least in frame | parts 1 and 2 |
|---|---|---|
| 1, 0 deg | 0.33, 2.14 s; b red | 0.19, 0 s; 1.00 |
| 2, 0 deg | 0.74, 0.44 s; 0.00 for 2.5 s | 0.15, 0 s; 0.81 |
| 2, 315 deg | 0.00; 0.00 for 2.5 s | 0.00; 0.81 |
| 3, 135 deg | 0.38, 2.50 s; b red 2.5 s | 0.08, 0 s; 0.88 |
| 4, 0 deg | 0.88, 2.50 s; 0.00 for 2.5 s | 0.11, 0 s; 0.56 |
| 4, 315 deg | 0.08; b red 2.5 s | 0.00; 0.75 |

Other gate lines in these runs: H1, H2, H3 ok on all four seeds with parts 1 and 2 (H2 was red on seeds 2 and 4 with the play branch camera: a wall between his head and the camera for 0.77 and 1.62 s). H0 red on seed 2 only (weak point 7). Exit codes 0, 1, 0, 0; 0 exceptions.

## Stills I opened (parts 1 and 2)

- `r2slot_seed1_hop_turn0_at_1.2s.png`: he is whole in the picture, right of the middle; the snow bank at the left edge, the wall at the right edge. Good.
- `r2slot_seed4_hop_turn0_at_1.2s.png`: he is in the picture from the thighs up at the lower right, rifle in hand, the mouth and the land outside open on the left. Good. (Before: he was not in the picture at all.)
- `r2slot_seed2_hop_turn45_at_1.2s.png`: the one red turn. He is whole, in a crouch after the hop, the wall along the right with his shadow on it. Good by my eye.
- `r2slot_seed4_hop_turn315_at_1.2s.png`: the slot pose. Straight down on his head, shoulders and rifle at the bottom edge. Weak point 3.

## Files

Probe: `CrashWatch/Editor/CwProbeHullCam.cs` (`CamWhy`, `-cwCamRifle`). Trial camera: `Core/FollowCameraClip.cs`. Lines: `hull_cam_lines_why_seed1..4.txt`, `..r2cam_seed1..4.txt`, `..r2slot_seed1..4.txt`.
