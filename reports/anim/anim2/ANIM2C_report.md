# ANIM-2c report (Coder 5)

Gate file: `anim2_gate.txt` (full run, every climb twice: key released and key held; the three groups touched by the last fix are run again at the end of the file). Bench: `../anim1/anim1_gate.txt`, `../anim1/anim1i_climb_exits.txt`. Main-scene camera: `anim2c_loop_camprobe.txt`.

## Gaps first

1. **The playground gate is still red: about 47 distinct lines** (full run 59, the last fix cleared 12). None of them is a held key ending a climb.
2. **Going down 1.4 to 3.0 m: one toe moves 23 cm in the first frame when the braced drop takes over** (was 43 to 52 cm on several limbs, and he ended sideways). Cause not found: it is in the animator's own output, with foot goals off.
3. **Going down 1.0 and 1.2 m ('climb down'): left knee 16 / 25 cm in a frame, hips 31 cm inside the block for 0.47 s at 1.2 m.** Not fixed.
4. **Tops tilted sideways: hands 11 to 13 cm off at 20 degrees (1.0 m and 2.8 to 3.2 m), 10 to 22 cm at 30 degrees, head 20 to 24 cm inside the block on the low ones.** As agreed I stop here on sideways 30 and report the number. Tilted toward and away are under 10 cm.
5. **Rocks: hands still 14.5 (Waist back), 11.8 (Waist right), 15.7 cm (Tall front).** Rock_Waist right: the walker does not hold where he is handed back and ends 37 cm lower; the body now eases down (knee 26 cm in a frame from the landing pose) instead of dropping 41 cm in one frame. Waist front and 1p6m left: 15 to 16 cm in a frame after control returns (limit 15).
6. **Bench exit gate: the four 1q reds plus three I did not clear:** 'climb drop to freehang' foot 5.7 cm at the change of clip and 7.2 cm slide in the last blend; 'climb down' right knee 5.5 cm in the last blend (limit 5; new, from the knee-side rule).
7. **Landing after 2 to 3 m walk-offs: not changed, described instead** (0.47 / 0.57 s hips out). In the fall the boom comes in to clear the ledge; on landing he crouches while the boom is still short, so the hips sit under the picture's edge. A fix means lifting the pivot or dropping the pitch while the boom is short after a fall, which changes the Survival_Loop camera for every fall. That is more than a small change.
8. **Not done from Coder 2's list:** rifle barrel through head/chest on tall climbs (bench), right hand by his face in the first 0.75 s of 'climb to top', 'climb drop to freehang' let-go at 0.83 s throwing the left hand, crawl head jump turning back near 40 degrees, rifle in front of his head on the way in, hips under the picture in the lane. The crawl items belong with ANIM-2d.
9. **Still red as before:** stair model from its side (hand 74.5 cm, knee 21 cm; stair model is "not now"), hull 2.14 m hand 11.0 cm, low tilted blocks left hand 15 to 20 cm in 'climb box', hull 1.01 m left hand 17.7 cm.
10. **'down from 3.2 m' prints FAIL but is a correct refusal** (too high). The gate line should count it as a pass; not changed.
11. **Not checked by me in the app with a real keyboard.** The held-key runs drive the walker's move input, not the Input System.

## What changed

- **Held move key:** a key held since before Space does not cut until released and pressed again. No cut is offered while his feet are still on the start ground, unless he asks (S). All 150 blocks, walls, hull and rocks run to the end with the key held.
- **Gate:** every climb twice (released / held); new red lines for any limb or the body over 15 cm in one frame, body more than 10 cm inside a shape, and a held key ending the climb; hip speed per frame printed.
- **Body in the block on the hang (39 cm):** a wall under the edge now gives the braced drop at any height; the free hang is only for an edge with nothing under it. In the shape: 0.0 cm on 1.4 to 3.0 m.
- **Turn-round then drop:** both drop clips are imported turned round in their own root (a turned copy of 'climb braced drop'), so the change of clip no longer blends two roots 180 degrees apart. He ends facing away from the wall, in the picture.
- **One-frame jumps cleared:** walls 1 to 3 levels, hull 1.36 / 2.60 m, Rock_Tall front knee, Rock_Waist left toe, 3.2 m block, tilted-toward tops. Causes: foot lift to the real floor switching in one frame (eased, handed to the pin), rifle flipping its way round against the hand (eased; this is also the box 171 degree turn), planted hands letting go for a blend, hips with no room over a foot pinned high (hips rise up to 30 cm), hand tilt cutting off (eased), hand-back over 30 cm snapped (eased).
- **Refusals:** top with no wall under it ('wall up' only): hull wing 3.19 m refused. Land bank: refused when the top slides him back by the walker's own rule. Thin lip with no place to stand: refused.
- **Bench:** view turn on the turn-round, left-over camera state reset between bench runs (`FollowCameraClip.ResetClip`, called only by the bench host), 'climb down, whole' out-of-picture red gone.
- **Main scene camera:** probe fails on the same two old lines as before 2c (round taken by F; bank-to walk worst 37 cm). `FollowCamera.cs` untouched.

## Crawl, honest numbers (no limb planting yet)

Lane 45, hands and knees, body 0.35 m/s: hands slide 39 cm/s while in stance, toes 30 cm/s. Lane 45 crawl run: hands 133 to 140 cm/s, toes about 125 cm/s. Lane 40 run at 0.75 m/s: 164 to 256 cm/s.

Limb planting cost, three lines:
- Read stance windows per limb from the clip's contacts and lock each to a cast point on the real ground: about one day with its gate.
- Body pitch and hip height must follow the locked limbs, or the arms over-reach: half a day.
- Entry, exit and going down/across need their own locks: this is ANIM-2d.

## Sheets

`anim2c_down_2p2.png`, `anim2c_down_1p0.png`, `anim2c_block_3p2.png`, `anim2c_block_1p6_toward20.png`, `anim2c_rock_Waist_front.png`, `anim2c_rock_Waist_right_side.png`, `anim2c_crash_hull_2p14.png`, `anim2c_built_3_levels.png`, `anim2c_fall_3p0.png`, `anim2c_lane_45_knees.png`.

## ANIM-2c2 hot fix (Coder 2's real-key check of d6c35f49e)

Gaps first:
- **He now lands facing the wall after a tall climb down (1.4 m and over), not turned away.** With him turned away and the camera behind him, the camera had to sit between his back and the wall: under a 2 m wall only his head was in the picture for 1.3 s and the camera jumped 89 cm. So the turn in the air is off in the world (`ledge.hangLandOut`, off; on = the old landing with the view following him round). The bench keeps the turn.
- Held W: control back 2.6 s on level steps 0.4-1.0 m (was 3.8); 2.82-2.83 s on tops tilted toward him and 3.0-3.1 s on tops tilted 30 degrees sideways (my limit 2.8: 12 lines red). It is the same point a tap gets.
- New measure "camera ends N deg off his back" is red on about 45 lines that are NOT climb downs: after a cut on a low step he stands 36-41 degrees off the view (he faces where his hips faced at the cut), crash hull rises 40-63. Not changed here.
- Cut reached by the held key shows three jumps a tap also gives: 'climb down' at 1.2 m right toe 29.8 cm, tops tilted 30 toward him head 17.3 cm, RockSlot_1p6m left side knee 42 cm (he ends 0.41 m up, not 0.80). RockSlot_Waist left side: left hand 16.5 cm at 0.10 s (was 10.7).
- Going-down toe 23 cm at 2.07 s is still there (ANIM-2e).

What changed:
1. Camera flash: `MixBody.ClimbClipS` is set to 0 when a climb begins (it held the last climb's end time for one tick). The gate missed it because the camera was watched from frame 3 on; it is now watched from the frame the key is taken, in cm and in degrees. On the old code the new lines read 225 cm and 73 degrees in one frame; now 10.5 cm and 3.2 degrees. New gate section 2c runs up, down, up, down (key held) on one block with nothing reset between (0.8, 1.4, 2.0, 2.6 m).
2. Held W: once his feet are down on the surface he ends on, a key held since before Space counts as a press. On the start ground it still asks for nothing.
3. Camera behind him: see the first gap. For 'climb down' (under 1.3 m, he ends turned to the side) and after a cut or let-go of a going-down, the view eases to where he faces (`ledge.viewBackS`, `viewBackDegS`, `viewBackEndS`, `viewBackDownAt`). All downs end 0 degrees off his back.

Gate: `anim2_gate.txt` full run, 171 red lines (2c: 136; 32 old reds gone, the rest are the lines above). Bench gate and bench exit gate: output identical to 2c.
