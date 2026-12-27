# CAM-TIGHT-1: the camera in tight places (a PROPOSAL, merged into nothing)

Branch `survival/cam-tight-1`, on the play branch's tip with join 19 (the gun mend) taken in.
The rule works from what is round him: a roof cast, wall casts, the room behind him. It never asks whether it is the hull.
All runs seed 1 unless said, batch mode, pack and rifle on, clock held at 13:00. Limits are the Lead's starting limits.

One run of everything on 27 Dec at `7bb635759` (tags `i_*`), after the Lead's second ruling. Three things changed against the recount before it (`g_*`), so no number here can be set beside an older one:
- The measure is split. **(a)** is cover by the WORLD nearer than he is, red over a quarter for more than 0.5 s. **(b)** is under half of 16 body points in frame for more than 0.5 s. **(c)** is his own body: the camera nearer than 1.0 m to the top of his head for more than 0.5 s, or the top of his head outside the frame for more than 0.5 s. The 1.0 m is my stand-in (`OwnNearM`).
- The play camera now runs with its own 0.03 m side gap. The 0.12 m gap acts only on the mended camera.
- The doorway mend is in (see its own part below).

## Weak points first

1. **The doorway close moment is only half mended.** The Lead offered a set distance off his back. That cannot be held there: a wall stands about 0.5 m behind his view, and a camera 1.0 m back would be inside it. So I built the other half of the order: the camera lifts until the top of his head is in the frame. Result on the 8 walk legs under the 2.36 m roof: his head is cut for 0.00 s on 6 legs, 0.04 s and 0.27 s on the other two (the play camera: 0.12 to 0.46 s on 6 legs); none is red by that. But the camera is still nearer than 1.0 m for 0.90 to 1.36 s on all 8 legs (nearest 0.46 to 0.65 m). By the near-distance half of (c) every leg is red, on both cameras.
2. **Where the mended camera is WORSE than the play camera on the walks (roof 2.36 m):**
   - It is nearer than 1.0 m for LONGER on 5 of 8 legs: hut 2.6 out 0.90 against 0.72 s, hut 3.6 in 1.26 against 0.74 s, hut 3.6 out 1.01 against 0.61 s, long room out 1.18 against 0.88 s, corridor out 1.34 against 1.00 s.
   - It comes CLOSER on 3 legs: hut 3.6 in and long room in 0.46 against 0.52 m, corridor in 0.59 against 0.64 m.
   - His own body fills MORE of the picture on 7 of 8 legs: 0.20 to 0.29 against 0.15 to 0.20. (Long room out is the other way: 0.28 against 0.33.)
   - The shoulder changes 11 times over the 8 legs. The play camera has no change.
   - Long room out: the largest camera move in one frame is 0.37 m against 0.36 m. His head is cut there for 0.04 s against 0.00 s.
   Under the 1.88 m roof it is worse in the same ways on fewer legs: nearer for longer on hut 2.6 out (1.09 against 0.97 s) and corridor in (3.41 against 3.31 s); closer on the two hut legs out (0.63 against 0.71 and 0.67 m); his body fills more on 5 legs (up to 0.35 against 0.19); 8 shoulder changes against 0.
3. **Where it is better on the walks (roof 2.36 m):** cover by the world is lower or equal on all 8 legs (the play camera is higher on 7); body out of frame is red on 3 legs against 4; his head is cut for less time on 6 legs (long room out is the other way, 0.04 s against 0.00 s; corridor in is 0.00 s on both); no wall between his head and the camera (the play camera 0.28 s and 0.19 s).
4. **Walking IN, (b) is still red on the three room legs** (0.61, 0.54, 0.55 s; the play camera 0.74, 0.59, 0.75 s). It is the moment just outside the door with the view turned back: the camera is squeezed against the hut's outer wall. He is outdoors there, so the room rule is off. Still 03 of row 1 in `sheet_walk_hut_mended.jpg` shows only his rifle and shoulder. Not mended.
5. **The corridor walk is red by the world's cover on both cameras:** mended 0.80 and 0.66 s, the play camera 1.27 and 1.30 s.
6. **Standing, mended, roof 2.36 m: 22 turns of 56 are red by one measure or another** (a 10, b 5, c 15, all 15 by the near distance; nearest 0.52 m). The play camera has 38 (a 24, b 11, c 22, his head cut in 11). The mended camera's (c) is in the corners, the long room and the corridor; the two hut middles are clean on every measure.
7. **Low roof (1.88 m, the game's rule), mended: 32 turns of 56 red, 25 of them by the near distance** (nearest 0.42 m). Under that roof the camera cannot go up, so it stays close. The play camera is red on 56 of 56, with his head cut in 38.
8. **"His own body fills" is his collision capsule, not the drawn body.** The number is low for close poses. That is why (c) is judged by distance and by his head, as the Lead ruled.
9. **Climb, mended: (a) is red in 2 of 3 rooms.** Small hut 0.53 s (just over), long room 2.47 s (the walls of a 1.6 m room beside the camera). (c) is clean in all three: nearest the top of his head 1.35, 1.31 and 0.97 m. The play camera: (a) red in 2 rooms, (c) red in all 3, with his head out of the frame for 6.08, 6.39 and 1.13 s.
10. **His body out of frame with his back at a wall** (my looking-down default): (b) red in 5 of 56 room turns and 4 of 32 hull turns (seeds 2 and 4, turns 270 and 315). The tipped option has (b) 0 in both.
11. **Hull, 4 seeds, 32 turns:** red by any measure: play camera 20 (a 10, b 8, c 13), mended 9 (a 0, b 4, c 9), tipped option 9 (a 0, b 0, c 9). The 9 by (c) are the near distance: the hull is narrow. The mended default comes as close as 0.37 m on seed 2; the tipped option never closer than 0.52 m.
12. **Aim faults are not mended by the camera.** 11 of 112 in the rooms (play camera 13). Each is the muzzle at or in a wall 0.5 to 0.8 m ahead.
13. **Cost.** Mended: 106 casts a frame, 0.20 ms on this PC over the whole room run; on the climb 227 casts, 0.38 ms. Play camera: 10 casts, 0.05 ms. Not trimmed.
14. **Hull, seed 2: H0 red on all three cameras, "he does jump in every turn"** (2 of 8 on the mended ones, 1 of 8 on play). Old red, not the camera's. The play camera is also red in H2 on seeds 2 and 4 (a wall between his head and the camera, up to 1.71 s); the mended ones are not.
15. **`-cwCamPlay` is my reading of the play camera** (three switches off, and now its own 0.03 m gap), not proven equal to the play file by a run.
16. Climb: one seed, gear FORCED on. In the long room he falls after 2.5 s (out of stamina); that is not the camera's. The old overhang climb gate was not rerun.
17. The frame time at the largest one-frame camera move is not measured. Seen moving: stills in rows only, no clip.

## The doorway mend (27 Dec, second ruling)

Cause, from run `h_w1`: in the doorway a wall part about 0.5 m behind his view cuts the arm to 0.22 to 0.54 m, and the roof press pushed the short arm down 0.13 to 0.41 m more, so his head left the top of the frame. Two changes, stand-in numbers:
- in a room the camera lifts until the top of his head is inside 0.85 of the frame's half height (`roomHeadInK` 0.85, `roomHeadTopM` 0.05), never through the roof;
- the roof press counts the arm as it really is when it is short.
Before and after on the mended camera (walk only, `h_w1` to `i_m`): his head out of the frame up to 0.48 s, now up to 0.27 s; his body filled up to 0.67, now up to 0.29. The near distance did not change (0.48 to 0.61 m before, 0.46 to 0.65 m now).

**The cap on the eased lift (the Checker's note, after the `i_*` run).** The wanted lift was capped at the roof, but the eased value was not capped again. Now the eased value is also cut at the roof and at anything over the camera, every frame. Walks rerun under both roofs after it (`j_w`, `j_wlow`, walk only): every leg within 0.05 s and 0.03 m of the `i_*` run, but four things. Hut 2.6 in has (a) 0.08 s against 0.00 s. Corridor in under the 1.88 m roof is nearer than 1.0 m for 1.75 s against 3.41 s. Corridor out under that roof has (b) 0.55 s against 0.47 s, so it crosses the limit. And the first leg of each walk-only run shows one camera move of 1.49 m in one frame; the walk-only runs before the cap (`h_w1`, `h_w2`) show the same 1.49 m, and the full run where the walks come after the standing turns shows 0.29 m. My reading: it is the probe's first placement, not the camera in play; not proved. No further run was made (the Lead's order).

## The climb mend (27 Dec, first ruling)

Cause: on the wall the camera began a change of shoulder, and the rule that keeps walls out of the picture then pulled it to 0.35 to 0.55 m behind his head. Three changes, all stand-in numbers:
- no change of shoulder while a climb carries him (`roomSwapNotCarried`);
- the keep-walls-out rule never brings the camera nearer than 1.2 m while there is room behind him (`roomKeepMinM`);
- under a roof the side spot stays 0.12 m off a side wall (`roomSideGapM`; at 0.03 m the arm caught a wall post). On the mended camera only.

| Climb under a 2.92 m roof, on the wall (hut 2.6 / hut 3.6 / long room) | play camera | mended |
|---|---|---|
| (a) world cover over a quarter, unbroken | 0.74 / 0.20 / 2.44 s | 0.53 / 0.00 / 2.47 s |
| (b) body out of frame, unbroken | 0.00 / 0.00 / 0.04 s | 0.00 s |
| (c) camera nearest the top of his head | 0.80 / 0.80 / 0.80 m | 1.35 / 1.31 / 0.97 m |
| (c) nearer than 1.0 m, unbroken | 6.07 / 6.31 / 1.18 s | 0.00 / 0.00 / 0.13 s |
| (c) top of his head outside the frame | 6.08 / 6.39 / 1.13 s | 0.00 s |
| wall between head and camera | 0.00 s | 0.00 s |

Sheet: `sheet_climb_row1_play_row2_mended.jpg` (three rooms, play over mended, 8 stills each).

## Numbers

Rooms from the game's own wall and floor pieces: hut 2.6 x 2.6 m, hut 3.6 x 3.6 m, long room 1.6 x 3.6 m (each one door), corridor 1.6 m wide and 6 m long. 7 standing spots x 8 turns = 56 picture turns; x 2 views = 112 aim turns. Seed 1.

| Roof 2.36 m, turns of 56 | play camera | mended (default) | mended, tipped option |
|---|---|---|---|
| (a) red: cover by the world | 24 | 10 | 8 |
| (b) red: body out of frame | 11 | 5 | 0 |
| red by (a) or (b) | 29 | 13 | 8 |
| (c) red: his own body | 22 (near 22, head cut 11) | 15 (near 15, head cut 0) | 15 (near 15, head cut 0) |
| red by any | 38 | 22 | 22 |
| camera nearest the top of his head | 0.44 m | 0.52 m | 0.69 m |
| middle half covered | 23 | 2 | 2 |
| view turned over 15 deg down by the camera | 11 | 5 | 14 |
| aim fault turns of 112 | 13 | 11 | 11 |

| Roof 1.88 m (the game's rule), turns of 56 | play camera | mended (default) |
|---|---|---|
| (a) red | 16 | 8 |
| (b) red | 11 | 0 |
| (c) red | 56 (near 56, head cut 38) | 25 (near 25, head cut 0) |
| red by any | 56 | 32 |
| camera nearest the top of his head | 0.44 m | 0.42 m |
| aim fault turns of 112 | 11 | 8 |

Walking in and out through the doorway with the view turning a full circle. Longest unbroken time per leg; play camera / mended. Red in bold.

| Roof 2.36 m, leg | (a) world cover, s | (b) body out, s | (c) nearest, m | (c) nearer than 1.0 m, s | (c) head cut, s | body fills | shoulder changes |
|---|---|---|---|---|---|---|---|
| hut 2.6, in | 0.09 / 0.00 | **0.74** / **0.61** | 0.50 / 0.50 | **1.36** / **1.36** | 0.46 / 0.27 | 0.18 / 0.20 | 0 / 0 |
| hut 2.6, out | 0.00 / 0.00 | **0.75** / 0.00 | 0.47 / 0.61 | **0.72** / **0.90** | 0.24 / 0.00 | 0.15 / 0.28 | 0 / 1 |
| hut 3.6, in | 0.09 / 0.00 | **0.59** / **0.54** | 0.52 / 0.46 | **0.74** / **1.26** | 0.25 / 0.00 | 0.16 / 0.29 | 0 / 1 |
| hut 3.6, out | 0.13 / 0.00 | 0.49 / 0.00 | 0.51 / 0.65 | **0.61** / **1.01** | 0.22 / 0.00 | 0.18 / 0.28 | 0 / 2 |
| long room, in | 0.17 / 0.00 | **0.75** / **0.55** | 0.52 / 0.46 | **1.59** / **1.33** | 0.27 / 0.00 | 0.19 / 0.29 | 0 / 1 |
| long room, out | 0.27 / 0.21 | 0.00 / 0.07 | 0.52 / 0.54 | **0.88** / **1.18** | 0.00 / 0.04 | 0.33 / 0.28 | 0 / 2 |
| corridor, in | **1.27** / **0.80** | 0.35 / 0.00 | 0.64 / 0.59 | **1.40** / **1.01** | 0.00 / 0.00 | 0.19 / 0.28 | 0 / 2 |
| corridor, out | **1.30** / **0.66** | 0.50 / 0.17 | 0.65 / 0.64 | **1.00** / **1.34** | 0.12 / 0.00 | 0.20 / 0.27 | 0 / 2 |

Wall between his head and the camera: play camera 0.28 s (long room, out) and 0.19 s (corridor, in); mended 0.00 s on all legs. Largest camera move in one frame beyond his own: play camera 0.22 to 0.41 m, mended 0.16 to 0.37 m.

| Roof 1.88 m, leg | (a) world cover, s | (b) body out, s | (c) nearest, m | (c) nearer than 1.0 m, s | (c) head cut, s | body fills | shoulder changes |
|---|---|---|---|---|---|---|---|
| hut 2.6, in | 0.06 / 0.00 | **1.08** / **0.87** | 0.37 / 0.38 | **1.74** / **1.75** | 0.24 / 0.20 | 0.32 / 0.30 | 0 / 0 |
| hut 2.6, out | 0.00 / 0.00 | 0.09 / 0.00 | 0.71 / 0.63 | **0.97** / **1.09** | 0.13 / 0.00 | 0.18 / 0.33 | 0 / 1 |
| hut 3.6, in | 0.06 / 0.00 | **1.96** / **0.85** | 0.34 / 0.38 | **1.97** / **1.90** | **1.09** / 0.14 | 0.13 / 0.28 | 0 / 0 |
| hut 3.6, out | 0.00 / 0.00 | 0.14 / 0.00 | 0.67 / 0.63 | **1.19** / **1.11** | 0.16 / 0.00 | 0.19 / 0.35 | 0 / 1 |
| long room, in | 0.00 / 0.00 | **1.20** / **0.96** | 0.35 / 0.40 | **2.00** / **2.00** | **0.54** / 0.17 | 0.28 / 0.33 | 0 / 0 |
| long room, out | 0.25 / 0.10 | 0.12 / 0.00 | 0.65 / 0.73 | **1.24** / **1.20** | 0.15 / 0.00 | 0.31 / 0.33 | 0 / 2 |
| corridor, in | **0.69** / 0.00 | 0.35 / 0.00 | 0.38 / 0.59 | **3.31** / **3.41** | 0.23 / 0.00 | 0.36 / 0.35 | 0 / 2 |
| corridor, out | **0.55** / 0.00 | **0.57** / 0.47 | 0.37 / 0.45 | **4.20** / **3.40** | 0.24 / 0.00 | 0.42 / 0.31 | 0 / 2 |

Largest camera move in one frame under the 1.88 m roof: play camera up to 0.84 m (corridor, in), mended up to 0.24 m.

Hull, 4 seeds, 8 turns a seed, red turns per seed (seeds 1 to 4):

| Hull | play camera | mended (default) | tipped option |
|---|---|---|---|
| (a) red | 1, 3, 3, 3 | 0, 0, 0, 0 | 0, 0, 0, 0 |
| (b) red | 2, 2, 2, 2 | 0, 2, 0, 2 | 0, 0, 0, 0 |
| (c) red | 2, 3, 4, 4 | 1, 2, 3, 3 | 1, 2, 3, 3 |
| red by any | 3, 6, 5, 6 | 1, 2, 3, 3 | 1, 2, 3, 3 |
| camera nearest the top of his head | 0.66, 0.36, 0.54, 0.37 m | 0.53, 0.37, 0.69, 0.41 m | 0.52, 0.66, 0.69, 0.68 m |

Aim in the hull on the mended camera, round over 0.3 m from the + point, of 16 a seed: level view 0, 2, 2, 2; start view 0, 0, 2, 2. Open ground 4, 4, 4, 6. Unchanged from the recount before.

## What I chose for the three weak points

**The looking-down pose.** It read strangely because it sat 2.25 m up straight behind his head and turned the view up to 50 deg further down than he asked. I chose a close pose over his shoulder: 0.15 m over his head, a little to the side, and at most 15 deg further down than his own view. His view stays true; with no room behind him his body leaves the frame. The other option keeps the old pose (`roomSlotDownMaxDeg` under 0): body in frame, view tipped. Row 3 of the rooms sheet shows it. This is the director's to judge.

**The shoulder switch.** It holds while the view turns faster than 25 deg/s and for 0.5 s after, unless the shoulder he has is nearly useless (under 0.35 m of arm). This sits on top of the 1.5 s hold and the 0.4 m gain. Counted while walking a full circle: 0 to 2 changes a leg under either roof, 11 in all over the 8 legs under the 2.36 m roof and 8 under the 1.88 m roof (the earlier run had up to 3). None while a climb carries him. Two changes in one circle are there and back, so it still goes back; what the hold stops is a change while the view is turning fast. Whether that is enough is not shown by a count yet.

**The round stopping in a wall beside the muzzle.** I tried a cost in the shoulder choice when the line from the muzzle to the + point is blocked. It moved nothing: the faults left are the gun standing in the wall, which no shoulder mends. The cost stays in at 0.8 m as a stand-in and can be set to 0. PROPOSED, not built: a "blocked" mark on the + when the round cannot reach its point, or the gun lowered near a wall. Both are gun or HUD work, not mine, and no gun number was changed.

Two more mends, both from the counts: a low roof presses the camera down before it cuts the arm; and no step out to the side while a wall stands near on that side.

## Camera feel numbers (all stand-ins for the director)

New in CAM-TIGHT-1: `roomHeadInK` 0.85, `roomHeadTopM` 0.05 (the doorway mend), `roomSwapNotCarried` on, `roomKeepMinM` 1.2, `roomSideGapM` 0.12 (the three of the climb mend), `roomRoofClearM` 0.15, `roomUpMinM` 1.1, `roomSideClearM` 1.4, `roomSideCostM` 0.4, `roomMuzzleCostM` 0.8, `roomMuzzleAt` (0.24, 1.26, 0.79), `roomSwapTurnDegS` 25, `roomSwapQuietS` 0.5, `roomSwapMustM` 0.35, `roomSlotDownMaxDeg` 15, `roomSlotOverHeadM` 0.15, `roomSlotSideK` 0.58, `roomSlotSideMinM` 0.18.
From HULL-PICTURE-1, unchanged: `roomUpM` 1.55, `roomRightM` 0.6, `roomDownDeg` 10, `roomRoofM` 5, `roomRoofR` 0.2, `roomCutMax` 1, `roomCutCostM`, `roomSwapGainM` 0.4, `roomSwapS` 1.2, `roomSwapArmM` 0.5, `roomSwapHoldS` 1.5, `roomSlotArmM` 0.7, `slotUpM` 2.25, `slotBackM` 0.6.
The probe's own limit for (c): `OwnNearM` 1.0 m, my stand-in; the Lead or the director may set it.
No gun number, speed or balance number was changed.

## Records

Lines: `cam_tight_lines_<tag>_seed1.txt`. The one run of everything, 27 Dec at `7bb635759` (split measure, all batch, every run exit 0 but the hull's old H0 and H2 reds named above): `i_m` (mended), `i_play`, `i_mlow`, `i_playlow` (roof 1.88), `i_tip` (tipped option), `i_climb`, `i_climbplay`; hull `../hull-cam-1/hull_cam_lines_i_hop`, `i_hopplay`, `i_hoptip`, `i_shot`, seeds 1 to 4. Doorway walk before and after the lift: `h_w1`, `h_w2`. The recount before it (own body counted inside (a), play camera with the 0.12 m gap): `g_m` (mended), `g_play`, `g_mlow`, `g_playlow` (roof 1.88), `g_tip` (tipped option), `g_climb`, `g_climbplay`; hull `../hull-cam-1/hull_cam_lines_g_hop`, `g_hopplay`, `g_hoptip`, `g_shot`, seeds 1 to 4. Older tags, old measure: `a_play24`, `b_play24` (play camera, roof 2.36), `a_new24`, `b_new24` (HULL-PICTURE-1 proposal), `c_m2` (mended, picture + aim + walk), `d_low` (mended, roof 1.88), `d_tip` (tipped option), `a_play19`, `a_new19` (roof 1.88), `d_newcost`, `d_playcost` (cost, one hut). Hull: `../hull-cam-1/hull_cam_lines_t2hop_seed1..4`, `t2shot`, `t2tip` (seeds 2, 4).
Sheets: `sheet_rooms_row1_play_row2_mended_row3_tipped_option.jpg`, `sheet_walk_hut_mended.jpg`, `sheet_walk_hut_play.jpg`, `sheet_walk_corridor_mended.jpg`, `sheet_walk_corridor_play.jpg`, `sheet_climb_row1_play_row2_mended.jpg`. All sheets are from the `i_*` run.
Run: `-cw31 -cw38 -cwCam -cwCamTight [-cwTightPic] [-cwTightAim] [-cwTightWalk] [-cwTightRoofM 2.4] [-cwCamPlay] [-cwClip name=value]`.
The a_* runs were windowed (before the Lead's batch rule); every run from `c_m1` on is batch mode.
