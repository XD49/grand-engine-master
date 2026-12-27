# CAM-TIGHT-1: the camera in tight places (a PROPOSAL, merged into nothing)

Branch `survival/cam-tight-1`, on the play branch's tip with join 19 (the gun mend) taken in.
The rule works from what is round him: a roof cast, wall casts, the room behind him. It never asks whether it is the hull.
All runs seed 1 unless said, batch mode, pack and rifle on, clock held at 13:00. Limits are the Lead's starting limits.

## Weak points first

Recount of 27 Dec at `6ee3786c9`, after the Lead's ruling. Measure (a) now counts his own body as cover, on every camera. So no (a) number here can be set beside an older one.

1. **By the new measure the mended camera is red in (a) on every walk.** All 8 legs under the 2.36 m roof have over a quarter covered for 0.54 to 1.72 s unbroken. The play camera is red by (a) in 4 legs and by (b) in 4 legs: 7 of 8 legs red by one or the other. The mended camera has no leg red by (b). By (a) the mended camera is WORSE than the play camera in 7 of 8 legs, and in 8 of 8 under the 1.88 m roof. Without his body (run `c_m2`, old measure) six of the eight legs had 0.00 s and none was red, so the new cover on the walks is mostly his own body. `sheet_walk_hut_mended.jpg` at 2.0 s in and 1.0 s out shows his back filling the middle with his head cut by the top edge: the close moment is still there in the doorway walk (the Checker's reading). Not mended.
2. **Standing, mended: 19 bad turns of 56 (a 16, b 5).** By the old measure it was 7 (a 2, b 5). Six of the 16 read 0.27 to 0.29, just over the quarter; the other ten read 0.43 to 0.60 (the Checker's count; my "ten" was the wrong way round). The play camera has 41 of 56. The limit of a quarter was set when his body was not counted; whether it stays is the Lead's.
3. **"His own body" in the measure is his collision capsule, not the drawn body.** On the play camera's climb his arm and shoulder fill about a third of the picture, and the count says 0.20. The count is low for close poses.
4. **Climb in the long room: the mended camera is still at 0.98 m from his head for a moment** (1.3 s), his body fills 0.28. The room is 1.6 m wide. The huts are 1.55 m and 1.67 m. The play camera is at 0.84 to 0.88 m in all three.
5. **Climb, small hut, mended: (a) reads over a quarter for 6.94 s** though his body fills 0.12 and the stills look clear. The cover is the walls beside the camera in a 2.6 m room. Not mended.
6. **His body out of frame with his back at a wall** (my looking-down default): (b) red in 5 of 56 room turns and 4 of 32 hull turns (seeds 2 and 4, turns 270 and 315). The tipped option has (b) 0 in both.
7. **The hull favours the tipped option:** bad turns of 32 on 4 seeds: play camera 19, mended default 6 (a 2, b 4), tipped option 0.
8. **Aim faults are not mended by the camera.** 10 of 112 in the rooms (play camera 8). Each is the muzzle at or in a wall 0.5 to 0.8 m ahead.
9. **Cost.** Mended: 107 casts a frame, 0.21 ms on this PC over the whole room run. Play camera: 10 casts, 0.05 ms. Not trimmed.
10. **Low roof (1.88 m, the game's rule).** Mended: 23 bad turns of 56, all by (a); walks red by (a) in all 8 legs and by (b) in 4. Play camera: 56 of 56; walks red in 6 of 8 legs; one camera move of 0.91 m in one frame (corridor, in).
11. **Hull, seed 2: H0 red on all three cameras, "he does jump in every turn" (3 of 8).** Old red, not the camera's. The play camera is also red in H2 on seeds 2 and 4 (a wall between his head and the camera, up to 2.54 s); the mended ones are not.
12. **`-cwCamPlay` is my reading of the play camera** (three switches off), not proven equal to the play file by a run. **In this recount it also carries one new number:** `roomSideGapM` 0.12 acts under any roof, also with `-cwCamPlay`; the play branch has 0.03 there (found by the Checker). So `g_play`, `g_playlow`, `g_climbplay` and `g_hopplay` are not the pure play camera. Body out of frame is 9 of 56 there against 7 in `a_play24` and `b_play24`; the gap may be the cause, not proved. Play was not rerun with 0.03.
13. Climb: one seed, gear FORCED on. In the long room he falls after 2.5 s (out of stamina); that is not the camera's.
14. The frame time at the largest one-frame camera move is not measured. Seen moving: stills in rows only, no clip.

## The climb mend (27 Dec)

Cause: on the wall the camera began a change of shoulder, and the rule that keeps walls out of the picture then pulled it to 0.35 to 0.55 m behind his head. Three changes, all stand-in numbers:
- no change of shoulder while a climb carries him (`roomSwapNotCarried`);
- the keep-walls-out rule never brings the camera nearer than 1.2 m while there is room behind him (`roomKeepMinM`);
- under a roof the side spot stays 0.12 m off a side wall (`roomSideGapM`; at 0.03 m the arm caught a wall post).

| Climb under a 2.92 m roof, on the wall | play camera | mended |
|---|---|---|
| camera nearest his head, hut 2.6 / hut 3.6 / long room | 0.87 / 0.88 / 0.84 m | 1.55 / 1.67 / 0.98 m |
| his own body fills at the most | 0.20 / 0.20 / 0.24 | 0.12 / 0.09 / 0.28 |
| (a) over a quarter covered, unbroken | 7.07 / 6.94 / 2.46 s | 6.94 / 0.00 / 2.47 s |
| (b) body out of frame, unbroken | 0.00 / 0.00 / 0.04 s | 0.00 s |
| wall between head and camera | 0.00 s | 0.00 s |

Sheet: `sheet_climb_row1_play_row2_mended.jpg` (a still every second, three rooms, play over mended).

## Numbers

Rooms from the game's own wall and floor pieces: hut 2.6 x 2.6 m, hut 3.6 x 3.6 m, long room 1.6 x 3.6 m (each one door), corridor 1.6 m wide and 6 m long. 7 standing spots x 8 turns = 56 picture turns; x 2 views = 112 aim turns. Seed 1.

| Roof 2.36 m | play camera | mended (default) | mended, tipped option |
|---|---|---|---|
| bad picture turns of 56 | 41 (a 35, b 9) | 19 (a 16, b 5) | 16 (a 16, b 0) |
| middle half covered | 23 | 2 | 2 |
| view turned over 15 deg down by the camera | 11 | 5 | 14 |
| aim fault turns of 112 | 8 | 10 | 10 |

| Roof 1.88 m (the game's rule) | play camera | mended (default) |
|---|---|---|
| bad picture turns of 56 | 56 (a 50, b 11) | 23 (a 23, b 0) |
| middle half covered | 9 | 0 |
| aim fault turns of 112 | 10 | 8 |

Walking in and out through the doorway with the view turning a full circle, 8 legs, longest unbroken time:

| Roof 2.36 m | play camera | mended |
|---|---|---|
| (a) covered, huts and long room (6 legs) | 0.08 to 0.61 s (2 red) | 0.54 to 1.01 s (6 red) |
| (a) covered, corridor in / out | 1.42 / 1.60 s (red) | 1.11 / 1.72 s (red) |
| (b) body out of frame, worst leg | 0.76 s (4 legs red) | 0.43 s (0 red) |
| wall between head and camera | 0.29 s (long room, out), 0.19 s (corridor, in) | 0.00 s |
| shoulder changes per full circle | 0 (it has no change) | 1 or 2 |
| camera's largest move in one frame beyond his own | 0.39 m | 0.40 m (long room, out) |

| Roof 1.88 m | play camera | mended |
|---|---|---|
| (a) covered, 8 legs | 0.05 to 2.08 s (4 red) | 0.58 to 3.42 s (8 red) |
| (b) body out of frame, 8 legs | up to 1.90 s (4 red) | up to 0.85 s (4 red) |
| wall between head and camera | up to 0.37 s | 0.01 s |
| shoulder changes per full circle | 0 | 0 to 2 |
| camera's largest move in one frame | 0.91 m (corridor, in) | 0.40 m |

Hull, 4 seeds, 32 turns, bad picture turns per seed: play camera 3, 6, 4, 6; mended default 0, 3, 1, 2; tipped option 0, 0, 0, 0. Aim in the hull on the mended camera, round over 0.3 m from the + point, of 16 a seed: level view 0, 2, 2, 2; start view 0, 0, 2, 2. Open ground 4, 4, 4, 6.

## What I chose for the three weak points

**The looking-down pose.** It read strangely because it sat 2.25 m up straight behind his head and turned the view up to 50 deg further down than he asked. I chose a close pose over his shoulder: 0.15 m over his head, a little to the side, and at most 15 deg further down than his own view. His view stays true; with no room behind him his body leaves the frame. The other option keeps the old pose (`roomSlotDownMaxDeg` under 0): body in frame, view tipped. Row 3 of the rooms sheet shows it. This is the director's to judge.

**The shoulder switch.** It holds while the view turns faster than 25 deg/s and for 0.5 s after, unless the shoulder he has is nearly useless (under 0.35 m of arm). This sits on top of the 1.5 s hold and the 0.4 m gain. Counted while walking a full circle: 1 or 2 changes a leg under the 2.36 m roof, 0 to 2 under the 1.88 m roof (recount of 27 Dec; the earlier run had up to 3). None while a climb carries him. Two changes in one circle are there and back, so it still goes back; what the hold stops is a change while the view is turning fast. Whether that is enough is not shown by a count yet.

**The round stopping in a wall beside the muzzle.** I tried a cost in the shoulder choice when the line from the muzzle to the + point is blocked. It moved nothing: the faults left are the gun standing in the wall, which no shoulder mends. The cost stays in at 0.8 m as a stand-in and can be set to 0. PROPOSED, not built: a "blocked" mark on the + when the round cannot reach its point, or the gun lowered near a wall. Both are gun or HUD work, not mine, and no gun number was changed.

Two more mends, both from the counts: a low roof presses the camera down before it cuts the arm; and no step out to the side while a wall stands near on that side.

## Camera feel numbers (all stand-ins for the director)

New in CAM-TIGHT-1: `roomSwapNotCarried` on, `roomKeepMinM` 1.2, `roomSideGapM` 0.12 (the three of the climb mend), `roomRoofClearM` 0.15, `roomUpMinM` 1.1, `roomSideClearM` 1.4, `roomSideCostM` 0.4, `roomMuzzleCostM` 0.8, `roomMuzzleAt` (0.24, 1.26, 0.79), `roomSwapTurnDegS` 25, `roomSwapQuietS` 0.5, `roomSwapMustM` 0.35, `roomSlotDownMaxDeg` 15, `roomSlotOverHeadM` 0.15, `roomSlotSideK` 0.58, `roomSlotSideMinM` 0.18.
From HULL-PICTURE-1, unchanged: `roomUpM` 1.55, `roomRightM` 0.6, `roomDownDeg` 10, `roomRoofM` 5, `roomRoofR` 0.2, `roomCutMax` 1, `roomCutCostM`, `roomSwapGainM` 0.4, `roomSwapS` 1.2, `roomSwapArmM` 0.5, `roomSwapHoldS` 1.5, `roomSlotArmM` 0.7, `slotUpM` 2.25, `slotBackM` 0.6.
No gun number, speed or balance number was changed.

## Records

Lines: `cam_tight_lines_<tag>_seed1.txt`. The recount of 27 Dec (own body counted, all batch): `g_m` (mended), `g_play`, `g_mlow`, `g_playlow` (roof 1.88), `g_tip` (tipped option), `g_climb`, `g_climbplay`; hull `../hull-cam-1/hull_cam_lines_g_hop`, `g_hopplay`, `g_hoptip`, `g_shot`, seeds 1 to 4. Older tags, old measure: `a_play24`, `b_play24` (play camera, roof 2.36), `a_new24`, `b_new24` (HULL-PICTURE-1 proposal), `c_m2` (mended, picture + aim + walk), `d_low` (mended, roof 1.88), `d_tip` (tipped option), `a_play19`, `a_new19` (roof 1.88), `d_newcost`, `d_playcost` (cost, one hut). Hull: `../hull-cam-1/hull_cam_lines_t2hop_seed1..4`, `t2shot`, `t2tip` (seeds 2, 4).
Sheets: `sheet_rooms_row1_play_row2_mended_row3_tipped_option.jpg`, `sheet_walk_hut_mended.jpg`, `sheet_walk_hut_play.jpg`, `sheet_walk_corridor_mended.jpg`, `sheet_walk_corridor_play.jpg`, `sheet_climb_row1_play_row2_mended.jpg`. All sheets are from the recount.
Run: `-cw31 -cw38 -cwCam -cwCamTight [-cwTightPic] [-cwTightAim] [-cwTightWalk] [-cwTightRoofM 2.4] [-cwCamPlay] [-cwClip name=value]`.
The a_* runs were windowed (before the Lead's batch rule); every run from `c_m1` on is batch mode.
