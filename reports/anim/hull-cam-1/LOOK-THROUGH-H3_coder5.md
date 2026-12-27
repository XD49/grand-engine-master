# LOOK-THROUGH-1, line H3 judged by picture (Coder 5, 27 December)

On `survival/look-through-h3`, cut from the play branch `survival/sleeper-1` at `fe0738cc4`. Two files changed: `GrandEngine/Assets/_Survival/CrashWatch/Editor/CwProbeHullCam.cs` (the probe) and, since round 2, `GrandEngine/Assets/_Survival/Anim/Mix/FreeClimb/FreeClimberMore.cs` (one static switch for the probe, `GateLookMendOff`). No camera file changed.

## Round 3 (27 December, evening): the Checker's notes on round 2 (check at main `92ef10da0`). The "before" runs done again.

Read this first; it corrects round 2 below.

### Weak points first

1. **My seed 4 "before" file of round 2 was a run with the mend ON. The Checker saw it; I did not.** Three fresh runs of seed 4 with `-cwLookOff` all show something looked through in 7 of 8 turns and H2 red in 3 of 8 (`hull_cam_lines_h3before2_seed4.txt`, `..before3_seed4.txt`, and the new `..before_seed4.txt`). **Why the switch did not act in that one run I do not know.** The flag was on its command line.
2. **Taken back from round 2:** "6 before" for seed 4 as a like-for-like count, "the same turns as after" for seed 4, and "1.58 s before, so old" for H2.
3. **All four "before" files are new** (the old four are overwritten). The probe now prints at its start which run it is, holds the switch every frame, and counts the frames where it found it changed: 0 in all four. One run each.
4. **Run to run the numbers move.** Seed 1 turn 0 before the mend: round 2 read his body in the frame at the least 0.31 (under half for 1.38 s); this round reads 0.50 (0.00 s). So one run does not carry a claim of 0.2.
5. **H3 itself still reads ok after the mend on seeds 2, 3 and 4**, beside 4, 4 and 6 turns over the Lead's starting limits. H3 asks only in frames with no roof over the camera; the two new tests ask in every frame and are not a gate line yet.
6. **Seed 2, after the mend: he rises only 0.12 to 0.22 m in all eight turns**, against 0.51 m on the other seeds. H0 is red there (6 of 8 over 0.15 m). The roof is low at his hull place on seed 2, I take it; not shown.
7. Still owed: pack and rifle on the body; the floor test not checked; the later hull camera rounds not run here; no limit is a gate line.

### Before against after, the new before runs (files `hull_cam_lines_h3before_seed1..4.txt`, `hull_cam_lines_h3after_seed1..4.txt`)

| seed | red turns before | red turns after | what the mend changes |
|---|---|---|---|
| 1 | 1 of 8 (0 deg) | 1 of 8 (0 deg) | turn 0: over a quarter covered 2.53 s before, 1.68 s after; **the most covered at once 0.39 before, 0.41 after**; his body in the frame at the least 0.50 both |
| 2 | 5 of 8 (0, 180, 225, 270, 315) | 4 of 8 (0, 180, 225, 315) | 270 deg: 0.96 covered and he hidden before; after nothing covered, **but half of his points at the least in the frame, right on the limit, so not "clean"**. 315 deg: 0.63 covered and he hidden before; after none of his body in the frame for 2.50 s |
| 3 | 4 of 8 (45, 90, 135, 180) | 4 of 8, the same turns | numbers within 0.07 |
| 4 | 6 of 8 (0, 45, 90, 135, 225, 315) | 6 of 8, the same turns | The wall at turn 0 is old: 1.61 s with the mend off, 1.59 s with it on. **45 and 90 deg: 0.97 and 0.67 covered and he hidden for 2.51 s before; 0.46 and 0.48 covered and he in the frame after.** Still over the limit, but better. H2: 3 of 8 turns before (the longest 2.51 s), 1 of 8 after (1.59 s) |

**Corrected (the Checker's note on round 3): one turn does change for the worse by test (b).** On seed 2 at 315 deg his body inside the frame goes from 0.94 to 0.00 for 2.50 s, so test (b) goes from ok to red; test (a) goes from red to ok in the same turn. He was hidden before, so he is not seen either way. In every other turn the mend makes nothing worse by these two tests (four seeds, one run each), and it makes seed 4 at 45 and 90 deg and seed 2 at 270 deg better. The bad pictures that stay (turn 0 on seeds 1, 2, 4; seed 3 at 45 to 180 deg; 315 deg on seeds 2 and 4) are there with and without the mend.

- The dark shape on seed 3 at 135 deg may be his own shoulder and hand (the Checker: one of his 16 points is in the frame there). I did not prove it.

## Round 2 (27 December, later): the picture measured in every frame, seeds 1 to 4, before and after the look-through mend (the Lead's ruling; the Checker's notes)

Read this first; it overrules the verdict further down.

### Weak points first

1. **The picture at his hull place is bad in many turns, on every seed, and it is old.** At the Lead's starting limits the turns that would be red are: seed 1: 1 of 8; seed 2: 4 of 8; seed 3: 4 of 8; seed 4: 6 of 8 (after the mend). Before the mend: 1, 5, 4, 6. In most of them it is so for the whole 2.5 s, so it is the place and the turn, not the hop.
2. **The look-through mend did not make turn 0 on seed 1 worse.** Covered over a quarter: 2.52 s unbroken before, 1.68 s after. His body inside the frame at the least: 0.31 before (under half for 1.38 s), 0.50 after. So it does not hold the play branch on that ground. It also did not mend it.
3. **On seed 2 the mend trades one bad picture for another in two turns.** At 270 and 315 deg before: the picture 0.95 and 0.63 covered, his body inside the frame but hidden. After: at 270 deg clean; at 315 deg nothing covered, but none of his body inside the frame for 2.50 s.
4. **Nothing is mended and no limit is a gate line yet.** The two tests print numbers and "RED" or "ok" per turn at the starting limits. The gate's exit does not hang on them. The limits are the Lead's to set.
5. **Other red lines of these runs, named:** seed 2 after: H0 (he rose over 0.15 m in 6 of 8 turns; cause not looked at) and H2 (a wall between for 0.14 s in one turn). Seed 4 after: H2 (1.59 s in one turn; 1.58 s before, so old). Before the mend H1 is red on seeds 1, 2, 3 as expected (that is what the mend is for), and H0, H2, H3 on seed 2.
6. **"Without the floor" reads the same as "with" in every turn.** Either no floor ever lies nearer than he is, or my floor test does nothing. Not checked.
7. **Test (b) is 16 bone points, not his drawn body.** "Inside the frame" is a point test; "not hidden" is a line from the camera to each point.
8. **The first turn (0 deg) is thin on every run** (45 to 90 frames against about 200). Turn 45 in one earlier run had 87.
9. **A new switch in game code:** `FreeClimber.GateLookMendOff` (static, `Anim/Mix/FreeClimb/FreeClimberMore.cs`), read in one place, set only by the probe (`-cwLookOff`) and set back at the probe's end. One run each; no run was repeated.
10. **Pack and rifle on the body: still owed.** He carries none at his hull place in this probe.
11. **Corrections to the first round (the Checker):** the second red turn on seed 1 is turn 0 (2 of 8 in this round's run); at turn 90 he is cut off at the knees and at turn 45 one leg runs to the bottom edge, so not "his whole body"; "he is still seen" tested one point 1.6 m over his feet; three runs were named and two files pushed.

### Numbers, after the mend (the play branch as it stands). Files `hull_cam_lines_h3after_seed1..4.txt`

(a) = the share of the picture covered by something nearer to the camera than he is, at the most, and the longest unbroken time over a quarter. (b) = the least share of 16 body points inside the frame, and the longest unbroken time under half.

| seed | turns red at the starting limits | the worst turn |
|---|---|---|
| 1 | 0 deg (a) | 0 deg: (a) 0.41, 1.68 s; (b) 0.50, 0.00 s |
| 2 | 0 (b), 180 (a), 225 (a), 315 (b) | 0 deg: (a) 0.74 for 0.14 s; (b) 0.00 for 2.52 s |
| 3 | 45 (b), 90 (a), 135 (a)(b), 180 (a) | 135 deg: (a) 0.38, 2.51 s; (b) 0.06, 2.51 s |
| 4 | 0 (a)(b), 45 (a), 90 (a), 135 (a), 225 (a), 315 (b) | 0 deg: (a) 0.88, 2.50 s; (b) 0.00, 2.50 s |

Before the mend (`-cwLookOff`, files `hull_cam_lines_h3before_seed1..4.txt`): seed 1: 0 deg (a)(b); seed 2: 0 (b), 180, 225, 270, 315 (a); seed 3 and seed 4: the same turns as after, numbers within 0.07.

### What the player sees (I opened these four)

- **Seed 1, turn 0** (`h3after_seed1_hop_turn0_over_a_limit_for_0.5s.png`): he is in the picture from the hips up, low and right of the middle. A hull beam covers a broad band on the right, about 40 % by eye. The aim point lies on the far wall.
- **Seed 4, turn 0** (`h3after_seed4_hop_turn0_over_a_limit_for_0.5s.png`): he is not in the picture. A dark wall fills the right 40 % and the snow bank fills the middle. The camera is 0.47 m from his head.
- **Seed 3, turn 135** (`h3after_seed3_hop_turn135_over_a_limit_for_0.5s.png`): he is not in the picture, only his shadow on the wall that fills it. A dark shape at the lower left I cannot name.
- **Seed 1, turn 45** (first round): a good picture, as the Lead and the Checker agreed.

### Verdict

Turn 45 on seed 1 is not a fault. **The picture at his hull place is a real fault of the camera in tight turns: he is pushed out of the frame, or a near wall fills a third or more.** It was there before the look-through mend. It is on the play branch as it stands; whether the later hull camera rounds (survival/hull-cam-1-r2) change it was not run here.

# First round (as checked at 23e822c90)

## Weak points first

1. **I saw one red turn, not two.** Three runs of the hop on seed 1 gave the camera with no roof over it in 1 of 8 turns each time, always the turn 45 deg from facing the fire. Coder 3's run and my older run said 2 of 8. Which second turn that was, I did not see; so there is no still of it.
2. **The first turn (0 deg) is thin.** It ran 69, 45 and 45 frames in 2.5 s, against 190 to 260 in the others (the world still loading). It rose 0.51 m and passed, but it is a weaker reading.
3. **Pack and rifle are not on the body.** The stills are the game camera's own picture in the play world, not a baked body. At his hull place in this probe he carries no pack and no rifle. So the picture was not judged with them on.
4. **Why no roof is found over the camera at 45 deg is not proven.** A line with no width and a 0.2 m ball, both straight up 8 m, meet nothing. The picture shows the hull's inside all round. I take it that the roof's collider has an opening there; not shown. **The ball reading is not to be trusted:** at turn 0 the thin line meets HULL_Nose at 1.47 m and the ball meets nothing, so the ball misses a collider it already touches at its start. Only the thin line counts.
5. **The mended line was run on seed 1 only**, twice. Seeds 2 to 4 not run.
6. **It is so before the hop too.** At 45 deg the camera has no roof over it for the whole 2.51 s, from the first frame. So it is the place and the turn, not the hop.

## What the player sees (I opened each still)

- **Turn 45 deg, the red one** (`h3_seed1_hop_turn45_camera_out_after_0.3s.png`): his whole body is in the picture, left of the middle, in the air over the fire. The aim point lies on the hull wall 3.41 m ahead. Nothing covers the picture. The camera is 1.94 m from his head, the full arm.
- **Turn 90 deg, a turn that passes** (`h3_seed1_hop_turn90_at_0.6s.png`): his whole body is in the picture, low and left of the middle. The aim point lies on the hull wall 2.55 m ahead; the open mouth and the snow outside are seen on the right. Nothing covers the picture.
- **Turn 0 deg, passes** (`h3_seed1_hop_turn0_at_0.6s.png`): lines only read, see the lines file; the right edge of the picture meets the hull at 0.21 m (a near wall at the right edge).

The red turn and the passing turn look alike: the same arm, the same place of his head in the picture (0.43, 0.43).

## Verdict on H3

Not a real fault of the camera, as far as seed 1 shows. The old line asked "is there a collider straight over the camera". That is a stand-in, and it turns red on a picture that is fine.

## The mend (the Lead's order: mend the line so it tests what matters)

- The count of turns with no roof over the camera is still printed, as a note, not as a failure.
- H3 now fails a turn only if, while the camera has no roof over it: a wall stands between his head and the camera, or his head is outside the picture, or more than a quarter of the picture is nearer than 0.3 m.
- Result on seed 1, two runs: H0, H1, H2, H3 all ok; exit 0, 0 exceptions. Files `hull_cam_lines_h3_seed1.txt`, `hull_cam_lines_h3again_seed1.txt`.
- Each still's line also prints what five lines through the picture meet, and where his head is in the picture.

This loosens a gate line. It was ordered by the Lead; the Checker should judge whether the new three tests are enough.

## To run

`CAMTAG=h3 CAMSEED=1 CAMOFF="-cwCamHop"` with the gate `hullcam`.
