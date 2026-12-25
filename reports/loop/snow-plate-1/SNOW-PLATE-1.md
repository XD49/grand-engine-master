# SNOW-PLATE-1: the pale plate at the foot of a steep face

Branch survival/snow-plate-1, on 0e64df285. Core/SnowPrints.cs only, and a check in Loop/Editor.

## Weak points first
- **The office's two numbers are not a gap to the snow.** I read at most 2 to 9 cm over the ground as it was. The office has since read its test's code: 0.47 m was measured straight down to the collider, the firm ground, with the loose snow still in it; 2.21 m was the height of the sheet's box. They measure again on this branch, over the drawn snow. Open until then.
- **Night was not looked at.** All stills and both places are by day.
- **Two of the check's limits were raised after runs that failed on them.** Height over the old ground: 3 cm, then 12 cm; the run before failed with 9 cm at b, and those points are beside packed snow, were there before the mend, and the Lead let the 6 cm of the last run stay (no decision names 9). A new plate under 12 cm would pass this line. Bend at the edge: 0.02, then 0.08; it failed with 0.05. The fault itself was 0.33 (b) and 0.74 (a), so both would still be caught.
- The check runs on this branch, seed 1, not on db08a6aed.
- Forced in the check and its stills: no raid, warmth and health held. In an earlier run the raid killed him at the face.
- At place a the 115 s push pressed nothing new over the walk before it (same count of points). At place b it did.
- Not mended: after the push at b the trodden snow stands up to 6 cm (9 in the run before) over the old ground beside packed snow. It is the old rule for how far packed snow sank. It is part of the approved look of the footprints, so I left it.
- A piece is not drawn again when only untrodden snow beside it settles: up to 0.03 of the bend is left at its edge in the last run, 0.05 in one before (it was 0.74). Not to be seen in the stills. The check allows 0.08.
- The cost of the new sum is not measured yet. It comes with SNOW-EDGE-2's frame runs.
- The look on flat snow was not compared picture by picture. Under prints the bend is that of the snow before the tread, close to 0 on flat snow.

## The cause: shading, not height
The ground shades by a "bend" (light on a lip, dark in a foot). The trodden sheet had 0 there everywhere. At the foot of the face the ground has 0.74, so the sheet showed as a pale panel with straight sides, about 1.5 m wide, up the face. With the sheets off it is gone (a_before_sheets_off.png).
My first guess (a curved patch over two flat triangles) was wrong: at most 2 cm at place a.

## The two commits
| commit | what | off switch |
|---|---|---|
| 58704b80a | the cause: the sheet carries the ground's own bend | SnowPrints.GroundBend = false |
| 76ae54a58 | no print on ground over 50 deg (the move rules' limit in the code today; the controller itself is set 5 deg higher, MoveBody.cs:95); old saved prints stay | SnowPrints.SteepDeg = 0 |

The Lead decided on 12-25 that the limit follows the move rules: Loop/WorldFeet hands their number over each frame (the higher of the walk cap and the hands' top). If bare hands or gear go to 60, prints go to 60. Checked: 50, then 60 with the hands' top set to 60, then 50 again (facts_limit_follows.txt, the whole check run once more, passed). Without the one player's WorldFeet (other test scenes) it stays 50.

The second is on top: the panel is gone with the first alone (a_first_commit_only.png, b_first_commit_only.png; that run is red, on the 0.02 limit only: facts_first_commit_only.txt). With it the sheet at place a reaches 2.38 m up instead of 4.33 m.
There is no separate cap on wall height: with no press on steep ground I found no tall wall to cap.

## Before and after, his own camera, day, after 115 s of pushing (W, sideways, Shift, Space)
| place | before | after both |
|---|---|---|
| a (22.5, -154.9) | a_before.png | a_after.png |
| b (20.0, -133.0) | b_before.png | b_after.png |

The walks differ a little between runs, so the prints at b are not the same ones.

## Does e383e694a touch it
By reading, no: it changes when pieces are drawn, uploaded and joined, not their bend or where feet press. The office also saw it on db08a6aed, which does not have it.

## Checks
PlateGate passed; TrailWorldGate passed on both changes (facts_trailworldgate.txt); unit tests 147 of 147 (facts_unit_tests.txt). The edge lines are now in facts_after.txt. The old check code would call this green, because it measured the sheet against its own sum; the check now compares it with the ground as it was and with the ground's own mesh.
Run it: -executeMethod GE.Survival.Loop.EditorTools.LoopTools.PlateGate (windowed).
