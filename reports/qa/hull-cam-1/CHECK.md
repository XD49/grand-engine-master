# Check: HULL-CAM-1 round 2, one rule under any roof (Coder 5)

**PASS WITH NOTES.** The rule now acts under any roof as you ordered, and the counts match the log. The page's reason for the two red turns is wrong and must be mended.

Checked at `6cdc88a51` (`survival/hull-cam-1`), 25 Dec: the page's round 2, the code change (one switch, one line), the log, the poses, 4 of the 24 stills. No Unity run.

1. **Point b does not match its own log.** The page says that in both red turns the floor 0.4 m to the right of his line is seen. The log says no side is seen:
   - hull place, turn 180, at 1.5 m: his body hides the line and the left, `HULL_Nose` hides the right.
   - way in, turn 45, at 1.0 m: his body hides the line and the left, the right lies behind `HULL_Nose`.
2. **The red turns are not "the cost of this rule".** The same two points were hidden the same way before any fix (`hull_cam_lines_before_seed1.txt`). The new rule made both turns better: 2.0 m ahead is now seen in the first, 1.5 m in the second.
3. **Way in, turn 0: more of the picture is very near the camera.** Things nearer than 0.3 m are now 7% (first form 6%, before 3%). His body is 19%. The page gives only the body. In the still his head and shoulder fill the lower left corner.
4. **The stills still do not carry the word "forced".** The page says so. The standing rule wants it on the picture.

**Holds up:**
- Floor ahead: 6 of 7 at the hull place, 5 of 6 on the way in, 7 of 7 looking down. Never a wall between his head and the camera.
- Open ground: the room rule is 0.00 in all 24 lines. 17 of 24 poses are the same as before. The 7 others are all "20 deg up" and differ by at most 9 mm.
- `roomAnyRoof` off gives back the first form's line of code.

**Not proved (the page says so):** any other roof, walking in and out, aiming, looking up in the hull, other seeds, the playground gates on this form.

**For the Lead:** the probe will stay red on two lines. They were red before the rule too. Either the gate's rule or the camera has to give; that is your word.

---

## Older check
### Check: HULL-CAM-1, the camera inside the crash hull (Coder 5)

**PASS WITH NOTES.** The numbers on the page match the logs and the fix does what the page says, but the rule acts under every roof in the game and was tested in one hull, standing still.

Checked at `a880f94e0` on `survival/hull-cam-1`: the page, the whole code change, all six runs in `facts31fix1_seed1.txt`, and all 50 stills (as contact sheets). I ran no Unity.

1. **The rule is not a hull rule.** `RoomW` in `FollowCameraClip.cs` asks only for something solid within 5 m over his feet and a cut arm. `roomOn` is true by default. A shelter the player builds, an overhang or another wreck will also change the approved camera. The page names no such place and tested none. The walk gate's "block 2.6 m" shows no change, but the page does not say if that block puts a roof over him.
2. **Nothing was tested moving.** The probe sets him down, sets the yaw by code and waits 1.5 s. The rule moves the view up to 10 degrees over 0.35 s. No run shows what it does while he walks, turns with the mouse or crosses the hull mouth. The page does not say this.
3. **The reported bug was not reproduced.** The order (park add 227) says "camera in the walls, floor hidden". Before the fix, a wall stood between his head and the camera in 0 of 8 turns at both places. Only the hidden floor was found and partly fixed. The page should say that "camera in the walls" is neither seen nor fixed.
4. **Looking up in the hull was not tested.** The runs there use 12 and 35 degrees down only. The rule adds its tip-down at any view angle, so looking up is held back where the arm is cut.
5. **Aiming was not tested, as the page says.** One thing to look at in that test: the picture tips up to 10 degrees, but the torso still bends by the old view angle (`MixBody.cs` line 776). The aim ray follows the picture, so that part is right (`PlayerRig.cs` line 49).
6. **"Floor in clear view" does not count light.** On the way in, turns 0 and 315 are counted as fixed. In `after_seed1_way_in_turn_000.png` and `_315.png` the floor ahead is almost black.
7. **Way in, turn 0: more of the picture is now very near the camera.** Things nearer than 0.3 m go from 3% to 6%. The page's table leaves this out.
8. **The stills do not carry the word "forced".** It is in `stills.txt` only. The standing rule wants it on the still.

Holds up: floor ahead 4 to 5 of 7 at the hull place and 3 to 5 of 6 on the way in; his body at most 6% before and 15% after; the four fixed turns at 1.84 to 2.00 m high and 19 to 22 degrees down. Two before runs and three after runs give the same counts. The other turns look the same before and after. The rule is 0.00 on open ground.

Merge: `a880f94e0` merges with `4596b995b` without a clash, though Coder 3 has changed `CwProbeFix1.cs` since the branch was made. The merged code was not compiled.

Not proved: seeds 3 and 7; any other hour; the climb gate with the rule off.

For the Lead: Coder 5 asks if the camera should come in whenever he is under a roof, or stay as it is where no wall cuts the arm. The two red lines stay until you answer. The second part of that question is point 1: should the rule act under every roof, or only in the hull.
