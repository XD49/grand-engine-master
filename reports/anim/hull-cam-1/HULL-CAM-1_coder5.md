# HULL-CAM-1: the third-person camera inside the crash hull (Coder 5)

Branch `survival/hull-cam-1`, made from `survival/sleeper-1` @ `044c93a59`. Seed 1, 20:00, his own camera.

## Weak points first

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
10. (Checker) The rule acts under any solid roof within 5 m: a built shelter, an overhang, other wrecks, not only the hull. None of those was tested.
11. (Checker) Everything was measured standing still, with the view's turn set by code. Walking, turning with the mouse and crossing the hull's mouth were not tested.
12. (Checker) "The camera sits inside the hull walls" from the order was not reproduced: a wall between his head and the camera in 0 of 8 turns before the fix. So it is not shown as fixed.
13. (Checker) Looking up inside the hull was not tested.
14. (Checker) On his way in, turn 0: things nearer than 0.3 m to the camera go from 3% to 6% of the picture.
15. (Checker) "Clear view" does not look at light. On his way in, turns 0 and 315, the floor ahead is almost black in the picture.
16. (Checker) The stills are forced (placed and turned by the test). That is written in stills.txt only, not on the pictures.
17. (Checker, for the aiming test still owed) The picture tips up to 10 deg further down, but his torso still bends by the old view angle (MixBody.cs line 776).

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
