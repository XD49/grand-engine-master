# HULL-CAM-1: the third-person camera inside the crash hull (Coder 5)

Branch `survival/hull-cam-1`, made from `survival/sleeper-1` @ `044c93a59`. Seed 1, 20:00, his own camera.

## Weak points first

### Round 11 (27 December): the two effects of `roomKeepIn` off, parted at the overhang rock. Probe only, no camera rule changed; still no proposal.

Weak points first.

- **r11-1. One run, one place.** The overhang rock in the climb playground, 8 turns at 3 distances, standing; exit 0, GATE PASSED, 0 errors. Not run in the hull. File `overhang_rock_lines_r11_thin_ball.txt` (switch `FC_ONLY=under,thinball`: `roomRoofR` 0.05 instead of 0.2, `roomKeepIn` on).
- **r11-2. The thin ball is not a proposal.** Round 3 made the ball wide because a thin one slips through the seam between two roof panels of the hull. A thin ball would have to pass the hull rounds 3 to 5 on four seeds first. Not run.
- **r11-3. The switch narrows the ball in two places at once:** over his head (is there a roof) and along the arm (how far back is still roofed). They are not parted from each other.
- **r11-4. My first copy of this run's file was the round 9 file again** (the gate writes `part_under_thinball.txt`, I copied `part_under.txt`). Seen because the switch line was missing; the file on the branch is the right one, with the switch line.
- **r11-5. Still owed:** the 8 mm, what the bulkhead does to the picture, rounds 3 to 5 re-run, a built shelter (held by the Lead).

**What `roomKeepIn` off does, in two parts** (camera to his head at the end of standing, m; `overhang_rock_lines_r9.txt`, this run, `overhang_rock_lines_r8_keep_off.txt`):

| place, turn | rule on, wide ball (as shipped) | rule on, thin ball | rule off |
|---|---|---|---|
| 0.9 m, under the lip, 0 / 45 / 90 / 270 / 315 | 0.66 / 0.87 / 0.88 / 0.88 / 0.87 | 1.94 all five | 1.94 all five |
| 0.9 m, 135 / 180 / 225 | 1.78 / 1.01 / 1.78 | 1.64 / 1.00 / 0.96 | 1.64 / 1.00 / 0.96 |
| 0.4 m, under the overhang, 0 | 0.77 | 0.69 | 1.92 |
| 0.4 m, 45 / 315 | 1.29 / 1.29 | 1.01 / 1.01 | 1.92 / 1.87 |
| 0.4 m, 90 / 270 | 1.44 / 1.44 | 1.85 / 1.85 | 1.92 / 1.85 |
| 0.4 m, 135 / 180 / 225 | 1.09 / 0.66 / 1.09 | 1.09 / 0.66 / 1.09 | 1.22 / 0.66 / 0.49 |

- **Under the lip (0.9 m) the whole cost is the wide ball.** With the thin ball the camera says a roof in 0 of 150 frames at all 8 turns and stands as with the rule off, to the centimetre. So there the close camera comes from the 0.2 m ball touching the lip, not from holding the arm under the roof. **That holds for the five turns facing or sideways to the rock. At 135 and 225 deg the wide ball keeps the camera farther off, not nearer: 1.78 m, against 1.64 and 0.96 m thin (the Checker's note 2).** So the wide ball is not only a cost under the lip.
- **Under the overhang itself (0.4 m) the cost is holding the arm.** The roof is felt with either ball (150 of 150 frames). Facing the rock (0 deg) the arm is 0.35 m thin and 0.50 m wide against 1.85 m free; at 45 and 315 deg it is 0.95 m thin, shorter than wide (1.25 m). Only at 90 and 270 deg does the thin ball free the arm (1.85 m).
- **No wall between his head and the camera in any of the 48 readings** of this run.
- **A third effect, not run (the Checker's note 1, a reading of the code):** `roomKeepIn` off also stops the camera choosing his other shoulder (`FollowCameraClip.cs` lines 304 and 324). That may be why the thin ball and the rule off still differ under the overhang (1.85 against 1.92 m at 90 deg, 1.09 against 0.49 m at 225 deg). No run parts it.
- So the two effects fall on two places: the ball's width decides under the lip, the held arm decides under the overhang. A mend of one leaves the other.

### Round 9 (27 December): the still of the bad aim turn, the roof rule's arm printed, a count of closed sides. No rule of the camera changed; no proposal yet.

Weak points first.

- **r9-1. No proposal for the camera beside the rock. The measure I tried does not part the rock from the hull.** I counted, of 8 level ways round his head, how many meet something within 3 m. Beside the overhang rock it is 3 of 8 at every turn where the roof rule acts. At his hull places it is 5 of 8 (seeds 1, 3, 4 before the bank; seed 3 on the bank), 3 of 8 (seed 1 on the bank and at the stop going in; seed 2 before the bank) and 2 of 8 (seed 2 on the bank). Seed 1's stop going out reads 2 of 8 with no roof (the Checker's note 4). So a rule "hold the camera under the roof only where he is closed in" would let go in the hull on seeds 1 and 2 as well. That is not a proposal. Files `overhang_rock_lines_r9.txt`, `hull_cam_lines_r9bank_seed1..4.txt`.
- **r9-2. The arm, now printed, shows what the rule costs at the rock.** Under the rock the free arm is 1.85 m in 12 of 16 turns where the rule acts (corrected, the Checker's note 3: I wrote 14). The roof rule gives 0.30, 0.50, 0.65 (twice), 0.80 (twice), 1.25 (twice), 1.40 (twice), 1.70 (twice). So the rule alone takes up to 1.55 m off the arm with open ground behind him. In two turns the free arm is itself short (0.29 and 0.83 m): there the rock is behind him and the rule costs nothing. In two more (0.4 m from the rock at 135 and 225 deg) the free arm is about 1.07 m and the rule gives 0.92 m. In the hull the same print reads 1.85 m of 1.85 m in most turns, and as low as 0.50 m of 1.85 m on seed 2 on the bank.
- **r9-3. Why he stands 8 mm lower in the full run: not looked at.** Still owed.
- **r9-4. The two effects of `roomKeepIn` off are not parted.** Still owed; the arm print is the first half of it.
- **r9-5. The camera file has three probe-only lines.** `RoofArmNow`, `RoofArmFree` are written each frame and read by nobody but the probes; `SidesClosed` is a function the camera does not call. Checked by: the bank turns on seeds 1 to 4 run as in round 7 (never a wall between his head and the camera, never a quarter of the picture nearer than 0.3 m; four runs, exit 0, 0 exceptions). The rounds 3 to 5 lines were not re-run.
- **r9-6. The full aim run on seed 4 ends red, as in round 6 and 8** (exit 1, 0 exceptions): A3 right (turn 315, the wall for 1.14 s), A4 LEFT, A5 LEFT, A5 right. A5 is the gun's rule, named in round 6. Nothing new is red.
- **r9-7. A built shelter stays owed** (held by the Lead: no building rig stands in the play world).

**The still: `r9_seed4_aim_turn14_wall_on_the_line.png`.** It is the game camera's own picture, not moved, taken when the wall had been on the line from his head for 0.5 s (full run of 16 turns, seed 4, turn 315 deg, right shoulder). Line 55 of `hull_cam_lines_r9_seed4.txt`: the camera 0.78 m from his head, 0.60 m to his right, 0.14 m over his head; HULL_Nose_BulkR at 0.52 m from his head. I opened the still. What is seen: his shoulder and the rifle at the left edge, the snow field and the other hull pieces in the upper half, and one large shape lit orange by the fire that fills the right half below the middle. **Corrected in round 10 (the Checker's notes 1 and 2): I wrote that the crosshair's point is free and that the shape is a near wall, the bulkhead's edge. Both were wrong.** The middle of the picture lies inside the orange shape. The shape is the snow bank in the hull's mouth, not near: the run of round 10 printed, in the still's own frame, what four lines through the picture meet (`hull_cam_lines_r10_seed4.txt`, lines 50 to 53; still `r10_seed4_aim_turn14_wall_on_the_line.png`, same place and view as round 9). The middle meets COL_BERM_Wedge_Nose_Open at 4.64 m; right of the middle 3.60 m; low right 3.13 m; low middle 3.39 m. So in this turn he aims at the bank from inside the hull, and the picture shows the bank. The bulkhead HULL_Nose_BulkR stands on the line from his head to the camera (0.52 m from his head) and is not what fills the picture. What the bulkhead does to the picture is not shown by this still; I see no part of it I can name.

**The line-320 shoulder mend** (the Lead's list of 27 December) is in the file since round 5 (item r5-1); nothing more was done to it.

### Round 7 (27 December): the overhang rock, the snow bank in the hull's mouth, the bad aim turn traced. Probes only, no camera code changed.

r7-1. **Beside the overhang rock in the open, the room rule pulls the camera in close, also where there is no room.** Climb playground, the wall of 3.4 m with the 115 degree overhang over it (its lip 0.75 m out). The camera's distance from his head, standing, by the way he faces (0 = facing the rock):

| where he stands | 0 | 45 | 90 | 135 | 180 | 225 | 270 | 315 |
|---|---|---|---|---|---|---|---|---|
| 0.4 m from the rock, under the overhang | 0.77 | 1.29 | 1.44 | 1.09 | 0.66 | 1.09 | 1.44 | 1.29 |
| 0.9 m from the rock, just outside the lip, no rock over his head | 0.66 | 0.87 | 0.88 | 1.78 | 1.01 | 1.78 | 0.88 | 0.87 |
| 2.5 m from the rock, in the open | 1.94 | 1.94 | 1.94 | 1.94 | 1.94 | 1.94 | 1.94 | 1.94 |

   What the director would see: he walks up to an overhanging cliff and the camera comes in to an arm's length, as in the hull, with open ground behind him. Facing the rock at 0.9 m (0.66 m) the camera has nothing over it and nothing behind it. The camera says "a roof" in every frame at 0.4 and at 0.9 m, and in none at 2.5 m. **This is my file (`Core/FollowCameraClip.cs`, rule 8, the roof test and "under any roof in full").** Not mended: the rule was the Lead's word of 25 December for the hull, and a change needs the hull runs again. My proposal is under "Proposal" below.
r7-2. **Under and beside the rock, never a wall between his head and the camera** (0 of 48 readings, standing and after Space), and nothing looked through. The gate's line for it is green. Weak: he has no climbing gear on, so Space is only a hop of 0.51 m and he never takes hold; a climb under the overhang with gear is not run. One run, by day, no still.
r7-3. **A built shelter is not run and stays owed.** The play world has no building rig: the lean-to is 1.4 m high and no roof over his head, and the grid walls and floors are only put in by the ice, siege and wall tools. The Lead's word (27 December): do not force one; building code waits until the director has played.
r7-4. **The snow bank in the hull's mouth (`COL_BERM_Wedge_Nose_Open`): the camera is clean while he stands against it.** Seeds 1 to 4, 80 turns of 45 degrees, no key held: a wall between his head and the camera 0 of 80, more than a quarter of the picture nearer than 0.3 m 0 of 80, shoulder changes 0 of 80. He does not move while standing and the climber is off. Seed 1 has the two stop places of round 6 as well.
   - Weak: the camera comes as near as 0.53 m to his head there (seed 1, the stop going in, turn 45), and his body fills up to 0.24 of the picture. That is the room rule doing what it does in the hull.
   - Weak: on seed 4 the place "0.5 m onto the bank" is 3.2 m higher than the place before it and has no roof; he probably stands on top of something there, so those 8 turns say nothing about the bank.
   - Weak: no key is held, so this is not the hang; one run a seed; night; no still.
r7-5. **The bad aim turn of round 6 (seed 4, turn 315, right shoulder) comes back every time in the full run and never alone.** All 16 turns, twice: the wall `HULL_Nose_BulkR` between his head and the camera for 1.13 s and 1.15 s. That one turn alone, twice: 0.00 s. The trace:
   - Before he aims the camera is 0.69 m from his head, no wall between. Alone it is 0.68 m.
   - While he aims the camera moves out slowly, 0.74 m to 0.78 m in 2 s (alone to 0.76 m). The view narrows from 70 to 49.
   - From 0.77 m on, the straight line from his head to the camera meets the bulkhead 0.52 m from his head. The shoulder, the room and the roof readings do not change.
   - So: aiming lets the camera out by 9 cm, and the last 1 to 2 cm puts a bulkhead's edge on the line between his head and the camera. **Cause half found:** why it is 1 to 2 cm farther out in the full run than alone is not shown (he is set down at the same place; I did not print where he stands). **Not shown: what the picture looks like in those frames**; the picture's share nearer than 0.3 m is 0 there, so the camera is probably not inside the wall. Owed: a still of that frame, and his place printed.
r7-6. **Seed 4 again, left shoulder:** his own body on the crosshair's line for 0.04 s in one of the two full runs, and not in the other.

**The Checker's six notes on round 7 (check at main `5f839b240`), all taken; two new runs (round 8: `overhang_rock_lines_r8_keep_on.txt`, `overhang_rock_lines_r8_keep_off.txt`, `hull_cam_lines_r8all_seed4.txt`, `hull_cam_lines_r8one_seed4.txt`):**

- **My first proposal is withdrawn.** It said a roof covers the camera's calm place "on every side" in the hull. That is wrong: my own logs show the hull open at chest height on all four seeds (seed 1 at 0 and 180 degrees, seed 2 at 270, seed 3 at 45, seed 4 at 315). With that proposal the rule could switch off just when the mouth is behind him.
- **The cause at the rock, shown by one run with `roomKeepIn` off** (the Checker's reading of the code, now run):
  - At 0.9 m from the rock, with the switch off the camera says "a roof" in 0 frames and stands at 1.94 m in 5 of 8 turns. With it on: a roof in every frame. So the wide roof ball (`roomRoofR` 0.2 m) touches the lip while nothing is over his head.
  - Then `UnderRoof()` finds no roofed place behind him and takes the shortest arm, 0.3 m. That is the 0.66 m from his head.
  - At 0.4 m, facing the rock: 0.77 m with the switch on, 1.92 m with it off. There 0.35 m of rock is over the ground behind him, so the rule does what it was made for.
- **The proposal now, narrower (not done, the Lead's word first):** in `UnderRoof()`, when no place behind him is under a roof at all, from the full arm down to 0.3 m, the roof rule lets the arm be, as the wall leaves it. In the hull with the mouth behind him the places near him are still roofed, so the rule stays on there; by my reading of the code it would let go only when he stands at the very edge with his back to the open; that is not run. **Not shown:** that nothing changes in the hull; it needs the lines of rounds 3 to 5 again on four seeds. It does not change the 0.77 m under the overhang.
- **The Checker's three notes on round 8 (check at main `a73e4def2`), taken; no new run:**
  - **The narrower proposal would mend only one of the five close turns at 0.9 m.** It acts only when no place behind him is roofed, which gives the arm of 0.3 m and the camera 0.66 m from his head; only turn 0 has that. Turns 45, 90, 270 and 315 stand at 0.87 to 0.88 m, which fits an arm of about 0.6 m: there the wide ball did find a "roofed" place behind him. This is from the numbers and the code; the arm is not printed. So the proposal is not enough for the rock as it stands.
  - **`roomKeepIn` off does two things at once:** the camera is not held under the roof, and the roof ball shrinks from 0.2 to 0.05 m (`FollowCameraClip.cs` line 295). My run shows that the wide ball touches the lip. It does not part the two effects.
  - "It lets go only at the very edge" was worded as a fact; it is my reading and not run (mended above).
- **"The camera with no rock over it in 0 frames" at 0.9 and 2.5 m was not a reading** in round 7: the probe counted it only when rock was over his head. Round 8 counts it always: at 0.9 m, facing the rock (turns 0, 45, 315), the camera has no rock over it in every frame.
- **The bank, r7-4:** 64 of the 80 turns are under a roof. The 16 without: seed 4 "0.5 m onto the bank" and seed 1 "the stop going out". And on seed 1 the probe held his health and warmth at 60 in 13 frames (FORCED).
- **The aim turn, r7-5, corrected:** the difference does not come from the aim; the camera is already 0.69 m against 0.68 m before he aims. His place, printed in round 8: the same to the millimetre across and along, and **8 mm lower in the full run** (height -22.353 against -22.345) after 87 s of turns at that place. So his feet are 8 mm deeper, and the line from the fixed point 1.6 m over his feet to the camera then just meets the bulkhead's edge. The full run again: the wall for the same 1.1 s; alone: none. **Not shown:** why he stands 8 mm lower (the snow packing under him is my guess), and what the picture looks like; a still is still owed.


### Round 6 (27 December): aiming from the left shoulder, and the cause of the hang on seed 1. Probe only, no camera code changed.

r6-1. **Aiming in the hull the shot's line is often stopped by the hull before it reaches the crosshair's point, from both shoulders, and more often from the left.** The gun shoots from the muzzle to the point under the crosshair (`Loop/GunPlay/LoopGun.cs`); in the narrow hull a wall stands in that line. Turns where the line is stopped more than 0.3 m short, of the turns on that shoulder:

| seed | LEFT shoulder | right shoulder |
|---|---|---|
| 1 | 0 of 4 | 1 of 12 |
| 2 | 2 of 5 (up to 5.9 m short, the whole 2 s) | 0 of 11 |
| 3 | 1 of 5 (0.02 s, 0.4 m short) | 3 of 11 |
| 4 | 3 of 8 (up to 3.1 m short, the whole 2 s) | 1 of 8 |
| all | 6 of 22 | 5 of 42 |

   What the director would see in those turns: the crosshair is on a far wall, the shot hits a near wall (`HULL_Nose`, `HULL_Nose_BulkR`) beside him. **This is not the camera's file; `LoopGun.cs` is not mine and I do not know its owner.** I did not fire a shot; the line is read by a ray from the muzzle. Lines A5 are red on all four seeds.
r6-2. **Seed 4, right shoulder, turn 315: a wall (`HULL_Nose_BulkR`) between his head and the camera for 1.13 s while he aims.** Line A3 right is red there. On the left shoulder: never, 0 of 22 turns.
r6-3. **Seed 4, left shoulder, turn 337.5: his own body on the crosshair's line for 0.05 s.** Line A4 LEFT red. Elsewhere never; his head comes no nearer than 0.12 of the picture's height to the crosshair.
r6-4. **The crosshair after a shoulder change is not shown:** the camera did not change shoulder while he aimed in any of 64 turns (A6 ok), so that case never came up.
r6-5. **Weak in the probe:** the rifle is FORCED into his hands (he is set down at it and takes it); aim by the gate's switch, not the mouse; one view height only (12 deg down); 2 s of aim a turn; one run a seed; at night; no still, no film. The camera was on the left shoulder in 4, 5, 5 and 8 of 16 turns.
r6-6. **The hang on seed 1: the cause is in the climb code, not the camera and not the animation.** New trace `hull_cam_lines_r5c_seed1.txt`, 8 stops (he reached 2 of 6 ends with both forms):
   - At every stop the free climber holds a face of 43 to 47 deg (the berm wedge, normal about (-0.7, 0.7, 0.1)), all four limbs planted.
   - His way does not go up that face. It goes across it: 71 deg to the left of straight into the face (going out, at (-20.4, 16.7, -153.4)) or 109 deg to the right (going in, at (-21.3, 15.8, -153.6)).
   - So the climber takes his W for a move sideways along the face, finds no face to hold there ("no hold that way", `FreeClimber.cs` `Climb()`, the sideways part), does not walk him off to the side (`FreeClimberSlope.cs` `OffSide()`), and sets the move to nothing. He hangs.
   - Not shown: why `OffSide()` finds no ground to stand on beside him, with the floor 0.07 to 0.10 m lower 0.4 m ahead; and which key frees him. Handed to Coder 6 (place, seed, trace), by the Lead's ruling. Not mended here.
r6-7. **Still not run in round 6:** a built shelter, a natural overhang. (Round 7 has the overhang; the shelter stays owed, r7-3.)

**The Checker's seven notes on round 6 (check at main `52acc32a5`), all taken:**

- **r6-2 is my camera's fault, and I have no cause yet.** Seed 4, turn 315, right shoulder: `HULL_Nose_BulkR` between his head and the camera for 1.13 s of 2 s of aim, his head 0.63 of the picture's height from the crosshair. The line prints no camera place and no rule, so the cause cannot be read from it. Next step, mine: that one turn again with the camera's place, shoulder and room reading every frame, with aim and without; in round 7.
- **r6-1, "more often from the left" is withdrawn as an effect of the shoulder.** The room picks the shoulder, so the left turns and the right turns look at different walls; the run does not compare the two shoulders on one view. Stopped for the whole 2 s: 4 of 22 turns on the left, 4 of 42 on the right.
- **r6-1, the right column:** on seed 3, turn 337.5, the line is stopped by "swarm hit 2", a machine, not the hull. So the hull stops 4 of 42 on the right, not 5. Seed 3 right, turns 270 and 292.5, are stopped by `HULL_Nose_BulkL`, which I did not name.
- **r6-6, the place has a name already:** it is the stuck spot of park add 482, Coder 3's (-21.2, -153.5) on seed 1, 2.2 m before the hull. Probably one fault; Coder 6 has it.
- **r6-6, the floor ahead:** 0.07 to 0.08 m lower 0.4 m ahead is true only going in. Going out the ground 0.4 m ahead is 0.28 to 0.29 m higher.
- **r6-6, two of the 8 stops have a swarm machine in front of him** (leg 2 and leg 6). The other six have none.
- **r6-6, that the climber reads his W as sideways comes from my reading of the code only.** The log prints his view and his way against the face; it does not print the move the climber was given.



### Round 5 (27 December): the shoulder rule mended, the walk through the mouth, what stops him (the Lead's order of 26 December). Files `hull_cam_lines_r5_seed1..4.txt`

r5-1. **Mended (`Core/FollowCameraClip.cs`): no shoulder change sooner than the 1.5 s hold after the last one, also when the roof is lost or the keep-in is off (a climb).** It went back to his own shoulder at once. I saw no reason for the exception: a wall beside him outside the roof is handled by the side rule that stood before round 3 (it pulls the camera in toward his head). One line more: the shoulder now also holds once the room rule has eased out; without it the side would have jumped back whole in one frame. New probe line 2d judges it and can go red.

r5-2. **The hold holds. Whether the camera changes shoulder more often than before the mend is shown on one seed only (the Checker): round 4 was another walk with fewer arrivals; like for like is seed 2 alone, 4 changes then and 5 now.** Along the rig's way on foot, three times out and in, round 3 on: 7, 5, 11, 5 changes on seeds 1 to 4; the shortest gap 1.50, 1.52, 1.49, 3.98 s (the 1.49 is one frame short of the hold; the line allows 0.05 s). Round 2 never changes. **Eleven changes in 32 s on seed 3 is a restless camera; the director would see the view swing from shoulder to shoulder about every three seconds on that walk. Not mended; the rule that picks the shoulder is too eager near the mouth.**

r5-3. **Three full crossings: seeds 2, 3 and 4 yes (6 of 6 ends, both forms). Seed 1 no: 2 of 6 with round 3 on, 4 of 6 with round 2.** Line 2e is red on seed 1.

r5-4. **What stops him, seeds 3 and 4 (round 4's "3.6 m short" and "1.3 m short"): the probe walked him straight at his hull place into the hull's wall.** `HULL_Nose` stands 0.34 to 0.54 m in front of him at every height from 0.15 to 1.5 m, upright (88 and 96 degrees). Along the rig's way on foot he arrives every time. That was the probe's straight line, not the game.

r5-5. **What stops him, seed 1: the free climber takes hold of the berm wedge and he hangs there with W held. CORRECTED (the Checker's check `10c962771`): my first cause, the hands rule, was wrong.** A new run that prints his state where he stops (`hull_cam_lines_r5b_seed1.txt`): in all 10 stops, in every frame since he last moved 0.3 m (383 to 491 frames), the free climber is on (mode On, its note "no hold that way"), he is not on hands, not refused, not exhausted, and his stamina is 98 or 99. So it is not the walk's slope rule and not tiredness.
   - Where: on `COL_BERM_Wedge_Nose_Open`, 2.0 to 3.1 m from his hull place; the wedge is 46 to 49 degrees there. Going in, the floor 0.4 m ahead is 0.07 to 0.10 m lower: he hangs on it going down as well as up.
   - "Nothing in front of him at any height" was wrong twice: in round 5's leg 1 the wedge stood 0.31 m ahead at 0.35 m up, and in leg 4 a swarm body ("swarm hit 1") 0.70 m ahead.
   - "A slow crawl on hands" is withdrawn; nothing showed it.
   - The straight walk on seed 1 arrived, 2 of 2, in both runs. Along the rig's way on foot he reached 2 of 6 and then 1 of 6 (round 3 on), 4 of 6 and 1 of 6 (round 2): it differs from run to run.
   - **Added after the Checker's check `1eb225588`:**
     - **The play branch probably has this too.** `survival/sleeper-1` at `4ec04a121` has the same `slope: 1` and nearly the same free climber. The walk was not run there.
     - **Why the climber finds no hold there is not in the log.** The note says "no hold that way" and no more; I did not look further.
     - **Two of the ten stops have a swarm machine ahead:** round 2, leg 1 (0.81 m) and leg 2 (0.49 m). In those two the machine may be part of why he does not move on.
     - **HANG-PORT-1:** Coder 6 is mending a hang with W held on slopes in the same climber. Whether that mend frees him on this wedge is not run. The Checker has asked the Lead who owns it; I start no second mend before the answer.
   - **Whose file: mine, but not the camera.** `Anim/Mix/FreeClimb` (the free climber; `FreeClimbSettings.asset` has `slope: 1`, bare slopes are climbable). It takes a 46 to 49 degree wedge in the hull's mouth for a face to hold while he only walks. The wedge itself is Art's hull collider, placed by Coder 3. **Not mended: the Lead's order says mend only in the camera files.** What the director would find on seed 1: walking in or out over the lip of the mouth he sometimes catches hold of the wedge and stops until he lets go or turns. I did not watch it and took no film; which key frees him is not tried.

r5-6. **On seed 1 the picture was blocked for 4.18 s in one stretch with round 3 on (round 2: 0.09 s), and a wall stood between his head and the camera for 0.86 s (round 2: 0.22 s).** I did not split the time by leg, so how much of it falls where he hangs on the wedge is not known. On seeds 3 and 4 round 3 is better (blocked 0.30 and 0.00 s against 2.67 and 3.43 s); on seed 2 worse (0.30 against 0.00 s).

r5-6b. **The camera's biggest move in one frame on that walk (left off the page before):** round 3 on 0.56, 0.78, 0.93, 0.48 m on seeds 1 to 4; round 2 1.43, 0.65, 0.89, 0.88 m.

r5-7. **Run once a seed, at night, the probe holding his health and warmth (FORCED, as round 4). Seed 5 not run (the order named 1 to 4). The still turns and the climb parts were not run again after the mend.** CORRECTED (the Checker): the fast turns were run again; they are the first lines of all four r5 logs, on the mended build. I did not set them against round 4 on the page, and on seed 2 the 360 deg/s turn had 15 frames against 65, so that pair is not fair. The mend touches every place where the shoulder had changed: the climb parts are the ones most worth running again.

### Round 4 (26 December, evening): the two tests the Checker named as not run (check `f2e0a0e6a`). Probe only, no camera code changed. Files `hull_cam_lines_r4_seed1..5.txt`

r4-1. **In a fast turn a wall does come between his head and the camera, with round 3 on.** The eight still turns never showed one. Read every frame over three turns round at 360 deg/s: seed 2 0.31 s, seed 4 0.27 s, seed 5 0.07 s, seeds 1 and 3 none. Round 2 on the same seeds: 0.52, 0.31, 0.13 s, none, none. So at 360 deg/s round 3 is the same or better, and not clean. **At 720 deg/s it is not always better (the Checker):** seed 2 has a wall between for 0.24 s with round 3 on against 0.22 s with round 2; seeds 4 and 5 have 0.05 and 0.08 s with round 3 on (round 2: 0.08 and 0.13 s).

r4-2. **How long the picture is blocked in a fast turn (more than a quarter of it nearer than 0.3 m), 360 deg/s, three turns, seconds in all and the longest stretch:**

| seed | round 3 on | round 2 | at 720 deg/s, round 3 on | at 720, round 2 |
|---|---|---|---|---|
| 1 | 0.01 (0.01) | 0.26 (0.10) | 0.01 (0.01) | 0.17 (0.06) |
| 2 | 0.41 (0.22) | 0.70 (0.25) | 0.38 (0.27) | 0.36 (0.13) |
| 3 | 0.00 | 0.39 (0.15) | 0.00 | 0.24 (0.11) |
| 4 | 0.41 (0.22) | 0.66 (0.23) | 0.16 (0.08) | 0.37 (0.20) |
| 5 | 0.35 (0.17) | 0.41 (0.18) | 0.23 (0.12) | 0.30 (0.16) |

The director would see the wall flash over the picture for up to about a quarter of a second in a fast turn on three of five seeds. Round 3 is better than round 2 in 9 of the 10 pairs; on seed 2 at 720 deg/s it is a little worse (0.38 against 0.36 s, and the whole picture covered in one frame). **Three of the ten pairs are not fair (the Checker): the two runs had very uneven frame counts.** Seed 2 at 360: 23 frames against 98. Seed 3 at 360: 19 against 73. Seed 4 at 720: 112 against 20. Of the seven fair pairs round 3 is better in six.

r4-3. **These fast-turn numbers are weak on seeds 2 and 3: the PC gave 19 to 23 frames in the 3 s turn (131 and 159 ms a frame).** On seeds 1 and 4 it was 14 ms a frame. One run a seed, not repeated.

r4-4. **Walking by keys (W held, the view turned to where he goes) out through the mouth and in, three times: he does not reach every end, with either form.** Reached ends of 6: seed 1 5, seed 2 6, seed 3 4, seed 4 3, seed 5 4; the same counts with round 2. He walks a straight line by one key and stands against something on the way (seed 4: 3.6 m short of his hull place every time; seed 5: 1.2 m short). That is the probe's walk, not a camera line; I did not look at what stops him.

r4-5. **On that walk, round 3 against round 2:**

| seed | shoulder changes (shortest gap) | blocked, s (longest) round 3 / round 2 | wall between head and camera, s, round 3 / round 2 | biggest camera move in a frame, m |
|---|---|---|---|---|
| 1 | 4 (1.2 s) | 0.25 (0.12) / 0.24 (0.10) | 0.56 / 0.54 | 0.77 / 0.78 |
| 2 | 4 (1.3 s) | 0.00 / 0.18 (0.10) | 0.00 / 0.18 | 0.39 / 1.23 |
| 3 | 1 | 0.20 (0.09) / 8.48 (5.48) | 0 / 0 | 1.12 / 1.39 |
| 4 | 1 | 0.10 (0.10) / 0.00 | 0 / 0 | 1.04 / 1.57 |
| 5 | 2 (2.8 s) | 0.84 (0.79) / 1.89 (1.09) | 0 / 0 | 0.63 / 0.67 |

Round 2 never changes shoulder. On seed 1 the wall stands between his head and the camera for about half a second on the walk with both forms: round 3 does not mend that one. On seed 5 the picture is blocked for 0.79 s in one stretch with round 3 on. On seed 3 the two runs are not the same walk (he walked 18.7 m with round 3 on, 32.0 m with round 2), so that row compares little. **Only seed 2 did the walk three times in full (the Checker).** On seed 4 he never came back under the roof after the first way out (3.6 m short each time), so that row is one crossing, not six. On seed 3 with round 3 on he went out and in once, then stood still twice for 20 s. The 8.48 s of round 2 on seed 3 include 20 s legs in which he did not arrive. What stops him in the mouth is not known; the Checker has asked the Lead who looks at it.

r4-6. **The swarm kills him on this walk at night.** On the first try (seed 1) he died outside the mouth and the world began again under the probe. The probe now holds his health and warmth at 60 or more on the walk and prints in how many frames it had to (0 to 886). FORCED, and said in each line.

r4-7. **Still not run:** the look-through mend alone on `survival/sleeper-1`, aiming from the left shoulder, a built shelter, a natural overhang, the climb parts after the meter.

### 26 December, round 3: a form for the new hull (the Lead's order after round 2 was taken out)

Branch `survival/hull-cam-1-r2`, on `survival/sleeper-1` @ `fbb1c412a`. All numbers below are from the last runs, on the code as committed. Five seeds, 20:00, his own camera, standing still and one slow turn. Lines: `hull_cam_lines_r3_seed1.txt` to `_seed5.txt`. Stills, all forced by the test: `r3_seed<N>_hull_place_turn_<deg>.png` and `r3_seed<N>_hull_place_down_turn_<deg>.png`.

**Weak points first.** The Checker's check of `ca04ec52d` (`reports/qa/hull-cam-1/CHECK.md` on main, `3063f9f35`) is answered in r3-10 to r3-14; its page mends are in r3-1 and r3-7.

r3-1. **In the tight turns the camera sits at his head and he is not in the picture.** With his back near a wall the arm is about half a metre or less. Start view: seed 2 at 270 and 315 (0.42, 0.13 m), seed 3 at 45 and 90 (0.47, 0.47 m), seed 4 at 315 (0.35 m), seed 5 at 0, 270 and 315 (0.34, 0.36, 0.07 m). Looking down: seed 2 at 315 (0.16 m), seed 3 at 45 (0.30 m), seed 4 at 315 (0.48 m), seed 5 at 0, 270 and 315 (0.50, 0.50, 0.01 m). The picture then is clear of walls, but it is nearly a first-person picture. Stills: `r3_seed5_hull_place_turn_000.png` (he is cut off at the lower right), `r3_seed5_hull_place_turn_315.png` and `r3_seed2_hull_place_turn_315.png` (he is not in it). The walls there stand 0.4 to 0.6 m behind him, so no third-person arm fits. This form picks "no wall in the picture" over "he is in the picture". That choice is not mine to make for good.
r3-2. **In a turn a wall still fills part of the picture for a moment.** Slow turn (60 deg/s), most of the picture nearer than 0.3 m: seed 1 0%, seed 2 55% (at 354 deg), seed 3 0%, seed 4 23% (at 345 deg), seed 5 18% (at 358 deg); it comes just before the camera changes shoulder. **Fast turn of the mouse (360 deg/s): 28%, 88%, 9%, 53%, 42%**, and the camera moves up to 0.72 m in one frame (seed 2). Against round 2 in the same slow turn (round 3 part off) it is better on all five seeds: 0, 55, 0, 23, 18% with it on, 33, 78, 35, 95, 40% with it off (the Checker's count). Read every 6th frame. I did not measure how many frames it lasts. The numbers move from run to run with the frame rate (seed 2, slow: 44, 63 and 55% in three runs of the same rule).
r3-3. **The camera changes shoulder inside the hull.** In a slow full turn: twice on seeds 1, 3 and 4, once on seeds 2 and 5; the shortest time between two changes 2.2 s. The change takes about 1.2 s and the arm is drawn in while it crosses. He has never seen this camera do that. The biggest move of the camera in one frame in the slow turn is 0.07 to 0.19 m.
r3-4. **The probe's floor line is still red on three seeds.** "Floor 1 to 2 m ahead in clear view" at the hull place: seed 1 5 of 6 turns (4 of 6 in the run before), seed 2 5 of 6, seed 5 2 of 3; seeds 3 and 4 are green (4 of 4). In the red turns the point is hidden by his own body or a hull part beside him (as on the page below, points 3 to 5). Looking 35 deg down the line is green on every seed.
r3-5. **"On his way in" is red on every seed and this rule does not touch it.** That place is not under a roof (room 0.00), so the camera there is the open-ground camera. Floor in clear view 3, 4, 5 and 7 of 8 turns, and 6 of 7.
r3-6. **My first form of round 3 broke the climb camera, and one small part of that is left.** The first form's wider roof feeler took the rock he climbs for a roof and cut the arm. On the overhang climb he was out of the picture 6.42 s (round 2: 0.00 s), and on the 75, 85 and 90 degree faces taken from the top the camera jumped 48, 63 and 14 cm in one frame. I found it only because the full climb gate showed red lines the kept report of 25 December does not have. Three runs of the same two gate parts (`top`, `shapes`) pin it: first form 38 red lines, round 2 30, rule off 29 (`climb_top_shapes_round3_first_form.txt`, `climb_top_shapes_round2.txt`, `climb_top_shapes_rule_off.txt`). The mend: while the free climber has him (on the wall, taking hold, getting off) the round 3 part stands off and the camera is round 2's. After the mend the faces from the top are at round 2's numbers. **Left:** on the overhang he is out of the picture 0.03 s on the climb and 0.73 s after he lets go under it (camera change 4.5 cm), two red lines round 2 does not have. He stands under rock there, so the round 3 rule draws the camera in as it does in the hull. I did not mend that: it is the rule doing what it says under a natural roof.
r3-7. **The full climb gate did not finish, and round 2 itself has two red camera lines.** The full gate ran into its own 90 minute limit on this PC (many Unity runs at once), on the first form. On the mended form I ran four parts alone (`top`, `shapes`, `back`, `turned`): 41 red lines (`reports/climb/climb2/part_top_shapes_back_turned.txt`). Set against round 2 and the kept report of 25 December, by kind of line: the 9 lines of `back` and `turned` are the same 9 as in the kept report (now on the branch: `climb_gate_kept_25dec_build_044c93a59.txt`; it is the full gate's report file as it lay on this PC, never committed here before, and its own first line says build `044c93a59`, 2026-12-25 12:17), the 2 overhang lines of r3-6 are new, the rest are round 2's. The other parts of the gate were not run on the mended form. **Corrected (the Checker's check `a19ea02ae`): the two camera lines I called round 2's own are older than the room rule.** "Face 75 with a 1 m gap, from the top: out of the picture 0.20 s" and "the camera's step changed by 8.1 cm in a frame" are in round 2 and round 3. They are also in the kept report (0.18 s and 8.1 cm), and that report is from build `044c93a59` of 25 December 12:17; the room rule first came in `a880f94e0` at 17:41 that day, and `044c93a59` has no `roomOn` in the camera file. My one run with the rule off did not show them. So they come and go from run to run, and the room rule is not their cause as far as these runs show.
r3-8. **Seed 3 hung twice (no lines, exit 2 after 25 minutes).** Cause: my run script did not set the play log's test switch, so the play log paused the game when the window lost focus ("pause (window lost focus)" in the play log). Not the camera. Rerun with the switch set: it ran through in 5 minutes, lines in `hull_cam_lines_r3_seed3.txt`.
r3-9. Not tested: aiming inside the hull from the left shoulder, the gun's crosshair after a shoulder change, a built shelter, a natural overhang with his back to it (the Checker's point 4). No film.
r3-10. **What the round 3 part costs (the Checker's point 1): about 12 times the casts and 4 times the time of round 2.** Measured in the hull during a full turn, the camera's own pose only, on this PC under other loads. On: 169 to 203 ball casts a frame on average over the five seeds, the most in one frame 461 to 653; 0.37 to 0.85 ms a frame, the most 1.2 to 2.7 ms. One frame on seed 5 read 21.6 ms; the whole frame then was 133 ms, so I take it for the PC and not the camera, but I cannot prove that. Off (round 2): 14 or 15 casts a frame, the most 17; 0.09 to 0.18 ms, the most 0.3 to 0.73 ms. The whole frame in the slow turn, on against off, by seed: 11.9/12.6, 17.0/17.5, 18.3/17.3, 13.0/14.4 and 50.3/35.2 ms. On seeds 1 to 4 that is the same within the PC's noise; on seed 5 the run with it on was 15 ms slower, far more than the camera's own 0.85 ms, so I take it for the PC's load in that run and cannot prove it. Not made cheaper.
r3-11. **Probe line 2b could not go red (the Checker's point 2). Changed:** it now asks for at most two changes in a full turn; the 1.5 s hold would let four through in a slow turn. Green on all seeds, slow and fast. **In the fast turn it cannot go red while he stays under the roof** (the Checker's check `a19ea02ae`): the turn takes 1 s, the hold is 1.5 s, and two changes are allowed. Only the slow turn's line can go red. It is still a weak line there too: it would not catch one change too many in a place that needs none.
r3-12. **Out and in through the mouth (the Checker's point 3): the camera changes shoulder at every crossing but not twice within 1 s.** New probe part and line 2c. He is moved out and in three times at 1.5 m/s: 5 changes on every seed, the shortest time between two 1.5 to 2.1 s. The roof came or went 6 times on seeds 1 to 4 and 18 times on seed 5. The shoulder does go back at once when the roof is lost, past the hold, as the Checker read; in these runs the next change was never nearer than 1.5 s. **That no longer holds (round 4, the Checker's check `451649298`): walking by keys the next change came after 1.2 s on seed 1 and 1.3 s on seed 2, sooner than the 1.5 s hold. The likely place is `FollowCameraClip.cs` line 320: when the roof is lost the shoulder goes back at once.** **I did not mend the rule.** A place where the roof comes and goes quickly (seed 5: 18 times) could still make it flip; the line did not catch one.
r3-13. **That out-and-in run is a poor copy of walking.** He is moved along a straight line by the test, not walked by keys. On four of five seeds the line is not clear at chest height (it goes through `COL_BERM_Wedge_Nose_Open`, on seed 5 through `HULL_Nose`), so part of what it reads is the camera while he stands inside a thing: up to 78% of the picture near and a camera move of up to 1.46 m in one frame. Only seed 2's line is clear: 25% near at the most, 0.31 m. Real walking by keys inside the hull is still not tested.
r3-14. **All runs on this page were made on the working tree before its commit (the Checker's point 7).** So the climb logs say build `1f71d015e` (the commit before) and the first probe lines too. The climb parts were run before the cost meter was added to the camera file; the meter changes nothing unless the probe switches it on. The climb parts were not run again after it.
r3-15. **The look-through mend no longer hangs on `roomKeepIn` (the Checker's last note).** It now stands with the room rule's one switch (`roomOn`) alone, so it can be taken without round 3. With `roomKeepIn` on that is the same code path as in all runs here; the five-seed probe run was made before this one-word change; **the mend alone, without round 3, has not been run anywhere, and it needs a run on `survival/sleeper-1` before it goes in there; when is the Lead's call (the Checker).** After the change the code was compiled and the probe run again on seed 4 only (the seed where the fault was found): no wall between his head and the camera in any turn, the lines in `hull_cam_lines_r3_seed4.txt` are from that run. With `roomKeepIn` off it is not run at all.

**What the form is.** Under a roof, four things together, one switch (`roomKeepIn`, off = round 2 as it was):

1. The rule is in full, as in round 2.
2. The camera itself stays under a roof: the arm is cut to the longest length at which the camera's own place has a roof over it.
3. The picture is not cut by something near the camera: 15 lines are cast from the camera through the picture, and the arm is cut until at most one of them meets something in the first 70% of the way to him.
4. If the other shoulder gives a clearly longer or clearer arm (0.4 m better), the camera goes over to it, and stays at least 1.5 s.

**What it gives at his hull place, facing the fire (turn 0), the place the Checker found:**

| seed | round 2 on the tip | round 3: arm | near 0.3 m | shoulder |
|---|---|---|---|---|
| 1 | arm 0.38 m, 31% of the picture a wall | 1.84 m | 0% | left |
| 2 | not run | 1.09 m | 0% | left |
| 3 | not run | 0.88 m | 0% | right |
| 4 | not run | 0.84 m | 0% | left |
| 5 | not run | 0.34 m | 0% | left |

Standing still, all 8 turns, both views, five seeds: no wall between his head and the camera in any of them, and the most of the picture nearer than 0.3 m is 7% (seed 5, looking down, 315 deg). His body is never over a quarter of the picture (the most 24%).

**A second cause I found on the way (the free climber's look-through).** On seed 4, looking down, the camera stood outside the hull wall in three turns and 45 to 96% of the picture was wall. It was not the camera rule. After the test sets him down he drops 0.1 m, and the free climber then takes the hull wall behind him for a rock face and tells the camera to look through it. The whole hull is one collider, so the camera then ignores the hull and goes outside. In the game the same would come after a hop or a drop inside the hull with his back to the wall: the camera outside the wall until he turns. I did not see it in play; it is read from the probe and the code. The mend is one line in `Anim/Mix/FreeClimb/FreeClimberMore.cs`: the look-through is off while a roof is over his head within the camera's roof height. It also means that under a natural overhang, with his back to a rock face, the camera no longer looks through that face. Not tested on rock.

**Files changed:** `Core/FollowCameraClip.cs` (the form), `Anim/Mix/FreeClimb/FreeClimberMore.cs` (the look-through line, and the hold that keeps round 3 off a climb), `CrashWatch/Editor/CwProbeHullCam.cs` (the probe says shoulder and roof; the slow and the fast turn with line 2b; the cost; out and in through the mouth with line 2c).

**The numbers in it are mine and nobody has ruled on them:** swap when 0.4 m better, hold 1.5 s, change in 1.2 s, at most 1 of 15 lines cut, roof feeler 0.2 m wide.

### 26 December, after the Checker's send-back (main d9f2d9816): the rule costs a wall in the picture at his hull place on the tip

Three probe runs on the tip, seed 1: the rule in full (`hull_cam_lines_tip_fbb1c412a_seed1.txt`), round 2's switch off (`hull_cam_lines_tipfirst_seed1.txt`), the whole rule off (`hull_cam_lines_tipoff_seed1.txt`). Stills of turn 0, forced by the test: `r2tip_`, `tipfirst_` and `tipoff_seed1_hull_place_turn_000.png`, and the same with `_down_`.

0a. **I missed this on my first page of today: at his hull place, facing the fire (turn 0), 31% of the picture is a hull wall nearer than 0.3 m to the camera.** The arm is cut to 0.38 m and his body is pushed to the left edge. The Checker found it.
0b. **It is round 2's rule, on the new hull.** With round 2's switch off, and with the whole rule off, the same turn has the full arm (1.85 m) and 0% near things. So "under any roof" pulls the camera into a wall here.
0c. **With the rule off the picture is not good either.** In the still a wall panel cuts through the picture and the outside shows to its right. The probe says "no wall between his head and the camera" for it, so the probe does not catch that.
0d. **Looking 35 degrees down at turn 0 it is the hull more than the rule**: 31% with the rule in either form, 26% with the rule off.
0e. **The floor line is still better with the rule**: hull place 4 of 6 turns in full, 2 of 6 in the first form, 1 of 6 with the rule off.
0f. So on the tip round 2 trades a wall in the picture at one turn for seeing the floor in more turns. I have not looked for a form of the rule that gives both. **I would not take round 2 into the combined world as it is without the Lead's word.**
0g. The hull place moved 3.7 m on the tip and has other walls round it (the Checker, from my logs; Coder 3: it is in HULL_Nose on all five seeds now). The probe reads the place live, so its numbers are of the new place and cannot be set against the old ones. Points 1 to 5 below that compare with "before the rebase" are wrong in that. The red turns on the tip are 45 and 180 at the hull place and 90, 135, 180, 315 on the way in, not "the same two points".
0h. The probe has no limit for "things nearer than 0.3 m", so no line goes red on 0a. Not added: the number would be mine.

### 26 December: rebased on Coder 3's tip, and what the two red probe lines are (the Lead's ruling 4)

Branch `survival/hull-cam-1-r2` = `survival/sleeper-1` at `fbb1c412a` + round 2. The only code it adds to the tip is 3 lines in `Core/FollowCameraClip.cs` (the switch `roomAnyRoof`). Probe run on it: `hull_cam_lines_tip_fbb1c412a_seed1.txt`.

1. **On the tip the probe reads worse, and I have not found out why.** Hull place: floor ahead in clear view in 4 of 6 turns (before the rebase 6 of 7). Way in: 4 of 8 (before 5 of 6). The hull changed on the tip (struts, filled pockets, the way kept 1.0 m wide), so my guess is that the probe's two standing places no longer sit where they did. I did not check that guess.
2. **"On his way in" is not under a roof on the tip.** The room rule reads 0.00 in all 8 turns there and the camera is the approved open-ground camera (arm 1.85 m). What hides the floor in the 4 red turns is his own body on his line and the snow ground rising beside it. So on the tip that line no longer tests this rule at all. The place must be taken again from Coder 3's present hull.
3. **What the two red lines are.** Each asks: is the floor 1.0, 1.5 and 2.0 m ahead of him seen by the camera, on his line or 0.4 m left or right of it. A turn is red when one such point is seen from none of the three.
4. **Are they real?** As readings, yes: those floor points are not in the picture. As camera faults, no, by what the lines show: the camera has no wall between it and his head, the room rule is fully on at the hull place, and the points are hidden by his own body and by a hull part or the ground beside him. Before the rebase the same two points were hidden the same way before any fix.
5. **Mine to mend?** Not with this rule. Seeing those points needs a different camera in those turns (the other shoulder, or higher). That changes the approved camera and is the Lead's or the director's word. I did not loosen the probe's line.
6. One seed, standing still, no stills kept from this run.

### Round 2: one rule under any roof (the Lead, 12-25)

The rule now acts in full whenever something solid is over his head within 5 m, also with room behind him. Before, it acted only as far as a wall cut the camera's arm. One switch: `roomAnyRoof` in `Core/FollowCameraClip.cs` (off = the first form). Lines: `hull_cam_lines_anyroof_seed1.txt`, poses `open_ground_pose_anyroof_seed1.txt`, 24 stills `anyroof_seed1_*.png`.

Weak points of this round first:

a. **The probe still ends red on the same two lines.** Floor 1 to 2 m ahead in clear view: at his hull place 6 of 7 turns (first form 5 of 7, before any fix 4 of 7); on his way in 5 of 6 (first form 5 of 6, before 3 of 6).
b. **The two turns still red have one floor point each that is seen from no side** (corrected after the Checker's check 6dd5f3665; my first text was wrong). Hull place turn 180, the point 1.5 m ahead: on his line and to the left hidden by his body, to the right hidden by HULL_Nose. Way in turn 45, the point 1.0 m ahead: on his line and to the left hidden by his body, to the right behind HULL_Nose. The same two points were hidden the same way before any fix, so this is not a cost of the rule. The rule made both turns better: the points 2.0 m (hull place 180) and 1.5 m (way in 45) ahead are now seen.
c. **Under any roof means everywhere a roof is**: a built shelter, an overhang, a cave, other wrecks, and anything else solid within 5 m over his head. None of those was run. Whether a tree's branch or a high rock arch counts was not looked at.
d. **The camera now changes as he walks under and out from under a roof** (over 0.35 s), also in the open mouth of the hull where nothing was wrong before. Not tested moving; every number here is standing still.
e. His body is at most 19% of the picture on his way in (first form 13%). Limit 25%.
f. Open ground: the room rule reads 0.00 in all 24 open-ground lines. 17 of 24 poses are the same to the millimetre as the first form's run; the 7 that differ are among the 8 "20 deg up" poses, which differ by millimetres from run to run without any rule too (point 7 below, cause still not found).
g. The playground walk gate and the climb gate were not run again on this form. Aiming in the hull, walking, mouse turning, looking up, other seeds: still not tested.
h. The stills are forced by the test and are not labelled so on the picture.
i. (Checker) On his way in, turn 0: things nearer than 0.3 m to the camera are now 7% of the picture (first form 6%, before any fix 3%).
j. (Checker) The word "forced" is still not on the stills themselves, in either round. Not mended.

### Round 1 (as checked, a880f94e0)

1. **The fix is partial. The probe still ends red (2 lines).** The floor 1 to 2 m ahead is in clear view in 5 of 7 turns at his hull place (before: 4 of 7) and 5 of 6 on his way in (before: 3 of 6).
2. **The turns that stay red are turns where no wall cuts the camera's arm.** There the camera is exactly the approved open-ground camera (arm 1.85 m, room rule 0.00). What hides the floor there is his own body on his line, and hull parts beside it (`HULL_Nose`, `COL_BERM_Wedge_Nose_Tip`). I did not change the camera for these turns, because that would change the approved camera. This needs the Lead's word: pull the camera in whenever he is under a roof (also with room behind him), or leave it.
3. **The pictures still look tilted.** The camera's roll is 0 in every line. The hull itself lies tilted, so its walls and floor run slanted through a level picture. No camera rule changes that.
4. **Aiming inside the hull was not tested.** The Lead's later line about the picture going black when he aims in the hull is not looked at here. All turns are without aim.
5. **"His back fills the screen" did not show in my runs.** His body was at most 6% of the picture before (13% looking down). After the fix it is at most 15%, because the camera is nearer. The limit I set is 25%; that number is mine.
6. **The walk gate and the climb gate of the playground are red on this branch, with and without my rule.** Full runs with the rule on: walk gate 125 red lines, climb gate red with a timeout (58 and 90 minutes; not run again). I ran the walk gate's "block 2.6 m" lines with the rule off and on: the 74 lines are the same letter for letter (25 red both times). The other red lines were not compared with the rule off.
7. **The 8 open-ground poses looking 20 deg up differ by millimetres from run to run**, also between two runs without the rule. I have not found why (my guess: the snow top under him). The 16 poses at the start view and looking 35 deg down are the same to the printed millimetre and 0.01 deg.
8. One seed (1), one hour (20:00), one hull place. Seeds 3 and 7 not run.
9. I added one line to Coder 3's `CwProbeFix1.cs` (it starts the probe on `-cwCam`) and one new file in `CrashWatch/Editor/`. Coder 3 has not seen them.

## The cause

Under the roof a wall shortens the camera's arm along the view line. The arm's start stays 1.8 m over his feet (and rises more in tight spots). So the short arm ends over his head: 2.0 to 2.1 m over his feet, 0.7 to 1.1 m from his axis. He and the floor at 1 m drop out of the picture's lower edge. The slot rule (rule 7) is 0.00 everywhere in the hull; my first guess that it fires was wrong.

## The change (`Core/FollowCameraClip.cs`, rule 8 "a room")

Only when a roof is within 5 m over him AND a wall cuts the arm: the arm's start comes down to 1.55 m and 0.6 m to his right, the rise is switched off, and the view tips up to 10 deg further down. It eases in over 0.35 s. No roof: the rule is 0 and the code path of rules 1 to 7 is as before. He is never faded. Numbers (all mine, stand-ins): `roomRoofM 5`, `roomFullM 0.6`, `roomUpM 1.55`, `roomRightM 0.6`, `roomDownDeg 10`, `roomS 0.35`. `roomOn` switches it off.

## Numbers (files `hull_cam_lines_before_seed1.txt`, `hull_cam_lines_after_seed1.txt`)

| | before | after |
|---|---|---|
| hull place, start view: a wall between his head and the camera | 0 of 8 | 0 of 8 |
| hull place, start view: floor ahead in clear view | 4 of 7 | 5 of 7 |
| hull place, start view: his body, most | 6% | 15% |
| hull place, looking 35 deg down: floor ahead | 7 of 7 | 7 of 7 |
| on his way in (Coder 3's still spot): floor ahead | 3 of 6 | 5 of 6 |
| open ground: floor ahead | 8 of 8 | 8 of 8 |

In the four turns where a wall cuts the arm most (hull place 45 and 315, way in 0 and 315), after: the camera is 1.84 to 2.00 m over his feet, 0.54 to 0.60 m right, looks 19 to 22 deg down, and he is in the picture.

"Floor in clear view" = a floor point 1, 1.5 or 2 m ahead, on his line or 0.4 m left or right of it, is in the picture with nothing in front of it. A point behind a wall from where he stands is not counted. On his line alone his own body hides it also on open ground, which is why the side points count.

## Open ground unchanged

- `open_ground_pose_before_seed1.txt` against `open_ground_pose_after_seed1.txt`: 16 of 24 poses identical (start view, 35 deg down). The 8 looking up: see weak point 7. Room rule 0.00 in all 24.
- An existing gate: the playground walk gate (`PlaygroundClimb.Gate`, `ANIM2_PICK="block 2.6 m"`), rule off against rule on: 74 lines identical. It measures the camera every frame ("out of the picture", the slot rule's move).

## Stills

`before_seed1_*` (rule off) and `after_seed1_*`, 8 turns each: `hull_place`, `hull_place_down`, `way_in`; one `open_ground` each. Sheets: `sheet_hull_place_before_rows12_after_rows34.jpg`, `sheet_way_in_before_rows12_after_rows34.jpg`. What he would see: in two of eight turns at his hull place (45 and 315) and two on his way in, he now stands in the picture over his right shoulder with the floor ahead. The other turns look the same as before.

## To run

`CAMTAG=before CAMOFF=-cwCamOff` or `CAMTAG=after`: `CwProbe.RunAndQuit -cw31 -cw38 -cwCam -cwCamTag <tag> [-cwCamOff] -cwSeed 1`, about 2 minutes.
