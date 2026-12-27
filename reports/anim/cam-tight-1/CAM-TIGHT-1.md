# CAM-TIGHT-1: the camera in tight places (a PROPOSAL, merged into nothing)

Branch `survival/cam-tight-1`, on the play branch's tip with join 19 (the gun mend) taken in.
The rule works from what is round him: a roof cast, wall casts, the room behind him. It never asks whether it is the hull.
All runs seed 1 unless said, batch mode, pack and rifle on, clock held at 13:00. Limits are the Lead's starting limits.

## Weak points first

1. **His body out of frame with his back at a wall.** With 0.5 m behind him the mended camera fails (b) in 5 of 56 room turns and 4 of 32 hull turns (seeds 2 and 4, turns 270 and 315). HULL-PICTURE-1 had 1 bad turn of 32 in the hull on the same four seeds and limits (the Checker's count); this one has 4. This is the price of my choice for the looking-down pose (below). The other option passes these turns and is one number away.
2. **Aim faults are not mended by the camera.** 14 of 112 in the rooms, against 14 before and 12 on the play camera. Every one left is the same case: he stands 0.5 to 0.8 m from a wall and the muzzle (0.79 m ahead of him) is at or in that wall.
3. **Cost.** The mended camera makes about 170 casts a frame under a roof, 0.37 ms a frame on this PC. The play camera makes 9 casts, 0.09 ms. Not yet trimmed.
4. **Climbing under a roof: the mended camera comes too close to him.** The covered measure leaves out his own body. On the wall the mended camera comes within 0.65 m of his head (small hut) and 0.61 m (long room), and his back fills the middle of the picture (sheet `sheet_climb_row1_play_row2_mended.jpg`, 2.0 s and 1.5 s). So the 0.00 s and 0.32 s below do not mean a good picture. Not mended. Run once, one seed, gear FORCED on. His head stops 0.28 m under the 2.92 m roof and he hangs there to the end of the 8 s (the Checker's reading), so the run does show him up against the roof. In the long room he falls after 2.5 s (out of stamina); that is not the camera's.
5. **A roof laid by the game's own rule on walls 2 pieces high is 1.88 m over his feet.** He is 1.8 m tall. The order asked for 2.2 to 2.5 m, so the main runs force the roof to 2.36 m (`-cwTightRoofM 2.4`). Both heights are counted.
6. **Hull, seed 2: H0 red, "he does jump in every turn" (4 of 8).** Old red, it was 5 of 8 before this work. Not the camera's.
7. **`-cwCamPlay` is my reading of the play camera** (three switches off), not proven equal to the play file by a run.
8. Measure (a) counts side walls beside the camera. I did not loosen it. The EXTRA number "middle half covered" is printed beside it.
9. **Low roof (1.88 m) walks: 4 of 8 legs are red by (b), and there is no "before".** The play camera was never walked under that roof.
10. **Corridor, way out, roof 2.36 m: the mended camera moves 0.50 m in one frame beyond his own move** (play camera 0.37 m). The cause is not read; the frame time at that move is not measured.
11. Seen moving: stills every 0.5 s in rows (the four `sheet_walk_*` files). No clip was made.

## Numbers

Rooms from the game's own wall and floor pieces: hut 2.6 x 2.6 m, hut 3.6 x 3.6 m, long room 1.6 x 3.6 m (each one door), corridor 1.6 m wide and 6 m long. 7 standing spots x 8 turns = 56 picture turns; x 2 views = 112 aim turns.

| Roof 2.36 m | play camera | HULL-PICTURE-1 proposal | CAM-TIGHT-1 (mended) | mended, tipped option |
|---|---|---|---|---|
| bad picture turns of 56 | 38 (a 36, b 7) | 25 (a 25, b 0) | 7 (a 2, b 5) | 2 (a 2, b 0) |
| middle half covered | 17 | 12 | 2 | 2 |
| view turned over 15 deg down by the camera | 11 | 14 | 4 | 14 |
| aim fault turns of 112 | 12 | 14 | 14 | 10 |

| Roof 1.88 m (the game's rule) | play camera | HULL-PICTURE-1 proposal | CAM-TIGHT-1 (mended) |
|---|---|---|---|
| bad picture turns of 56 | 20 (a 16, b 10) | 17 (a 13, b 7) | 2 (a 2, b 0) |
| aim fault turns of 112 | not run | not run | 9 |

Doorway walks on real keys, the view turned a full circle on each leg, roof 2.36 m. He came through in every leg on both cameras.

| Longest unbroken time | play camera | mended |
|---|---|---|
| (a) covered, huts and long room | up to 0.12 s | 0.00 s |
| (a) covered, corridor in / out | 1.18 s / 1.81 s (RED) | 0.19 s / 0.38 s |
| (b) body out of frame, worst leg | 0.77 s (RED) | 0.47 s |
| wall between head and camera | 0.30 s (long room, out) | 0.00 s |
| shoulder changes per full circle | 0 (it has no change) | 0, 1 or 2 |
| camera's largest move in one frame beyond his own | 0.42 m (0.37 m corridor) | 0.50 m (corridor, out) |

Under the 1.88 m roof the mended camera's walks show (b) red on the way in: 0.83 to 0.86 s in the three rooms, and 0.56 s in the corridor out: 4 of 8 legs red. The play camera was not walked there. Shoulder changes there: up to 3 in one leg (corridor, in).

Climbing a wall inside the room (walls 3 pieces, roof 2.92 m, W held into the far wall for 8 s, tags `e_climb`, `e_climbplay`). Longest unbroken time with over a quarter covered while on the wall: hut 2.6 m play 0.77 s (RED), mended 0.00 s; hut 3.6 m play 0.20 s, mended 0.00 s; long room play 2.55 s (RED), mended 0.32 s. Body out of frame and a wall between head and camera: 0.00 s on both. These counts leave out his own body: see weak point 4.

Hull, 4 seeds, 32 turns, mended camera: (a) 0 of 32; (b) 4 of 32 (seeds 2 and 4). With the tipped option seeds 2 and 4 give (b) 0 of 16. Aim in the hull, 16 measures a seed and view: round over 0.3 m from the + point, level view 0, 2, 2, 2; start view 0, 0, 2, 2. Open ground: 4, 4, 4, 6 of 16, the same counts as before this work on seeds 2 and 4.

## What I chose for the three weak points

**The looking-down pose.** It read strangely because it sat 2.25 m up straight behind his head and turned the view up to 50 deg further down than he asked. I chose a close pose over his shoulder: 0.15 m over his head, a little to the side, and at most 15 deg further down than his own view. His view stays true; with no room behind him his body leaves the frame. The other option keeps the old pose (`roomSlotDownMaxDeg` under 0): body in frame, view tipped. Row 3 of the rooms sheet shows it. This is the director's to judge.

**The shoulder switch.** It holds while the view turns faster than 25 deg/s and for 0.5 s after, unless the shoulder he has is nearly useless (under 0.35 m of arm). This sits on top of the 1.5 s hold and the 0.4 m gain. Counted while walking a full circle: 0 to 2 changes a leg under the 2.36 m roof, up to 3 under the 1.88 m roof. Two changes in one circle are there and back, so it still goes back; what the hold stops is a change while the view is turning fast. Whether that is enough is not shown by a count yet.

**The round stopping in a wall beside the muzzle.** I tried a cost in the shoulder choice when the line from the muzzle to the + point is blocked. It moved nothing: the faults left are the gun standing in the wall, which no shoulder mends. The cost stays in at 0.8 m as a stand-in and can be set to 0. PROPOSED, not built: a "blocked" mark on the + when the round cannot reach its point, or the gun lowered near a wall. Both are gun or HUD work, not mine, and no gun number was changed.

Two more mends, both from the counts: a low roof presses the camera down before it cuts the arm; and no step out to the side while a wall stands near on that side.

## Camera feel numbers (all stand-ins for the director)

New in CAM-TIGHT-1: `roomRoofClearM` 0.15, `roomUpMinM` 1.1, `roomSideClearM` 1.4, `roomSideCostM` 0.4, `roomMuzzleCostM` 0.8, `roomMuzzleAt` (0.24, 1.26, 0.79), `roomSwapTurnDegS` 25, `roomSwapQuietS` 0.5, `roomSwapMustM` 0.35, `roomSlotDownMaxDeg` 15, `roomSlotOverHeadM` 0.15, `roomSlotSideK` 0.58, `roomSlotSideMinM` 0.18.
From HULL-PICTURE-1, unchanged: `roomUpM` 1.55, `roomRightM` 0.6, `roomDownDeg` 10, `roomRoofM` 5, `roomRoofR` 0.2, `roomCutMax` 1, `roomCutCostM`, `roomSwapGainM` 0.4, `roomSwapS` 1.2, `roomSwapArmM` 0.5, `roomSwapHoldS` 1.5, `roomSlotArmM` 0.7, `slotUpM` 2.25, `slotBackM` 0.6.
No gun number, speed or balance number was changed.

## Records

Lines: `cam_tight_lines_<tag>_seed1.txt`. Tags: `a_play24`, `b_play24` (play camera, roof 2.36), `a_new24`, `b_new24` (HULL-PICTURE-1 proposal), `c_m2` (mended, picture + aim + walk), `d_low` (mended, roof 1.88), `d_tip` (tipped option), `a_play19`, `a_new19` (roof 1.88), `d_newcost`, `d_playcost` (cost, one hut). Hull: `../hull-cam-1/hull_cam_lines_t2hop_seed1..4`, `t2shot`, `t2tip` (seeds 2, 4).
Sheets: `sheet_rooms_row1_play_row2_mended_row3_tipped_option.jpg`, `sheet_walk_hut_mended.jpg`, `sheet_walk_hut_play.jpg`, `sheet_walk_corridor_mended.jpg`, `sheet_walk_corridor_play.jpg`.
Run: `-cw31 -cw38 -cwCam -cwCamTight [-cwTightPic] [-cwTightAim] [-cwTightWalk] [-cwTightRoofM 2.4] [-cwCamPlay] [-cwClip name=value]`.
The a_* runs were windowed (before the Lead's batch rule); every run from `c_m1` on is batch mode.
