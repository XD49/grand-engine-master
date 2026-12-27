# LOOK-THROUGH-1, line H3 judged by picture (Coder 5, 27 December)

On `survival/look-through-h3`, cut from the play branch `survival/sleeper-1` at `fe0738cc4`. One file changed: `GrandEngine/Assets/_Survival/CrashWatch/Editor/CwProbeHullCam.cs` (the probe). No camera code changed.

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
