# ANIM-2b report (Coder 5)

Base: ANIM-2 77879b6cd. Gate file: `anim2_gate.txt` (full run, 31 red lines; ANIM-2 had 50). Bench exits: `../anim1/anim1i_climb_exits.txt`.

## Gaps first

1. **Plain fall, hips out of the picture: NOT fixed.** Walk off 2.0 m: 0.47 s out; 3.0 m: 0.58 s out. It is the landing crouch next to the wall with the boom in at 0.79 m. The 1 m walk-off is clean (0.00 s). The camera jump IS fixed: 97 cm in a frame -> 9.2 cm.
2. **Hands on tilted tops: NOT under 10 cm.** Sideways 20 deg: 11-13 cm; sideways 30 deg: 10-22 cm; away 30 deg: 11-14 cm. What blocks it: the reading is taken while the hand blends from the clip's flat block to the real top (up to 20 cm apart on a 30 deg top). Starting the reach earlier made it worse (37-45 cm, the hand chased the surface while still travelling), so it is taken out again. It needs the clip's block itself tilted to the real top, not a later hand correction.
3. **Rocks still red:** Waist back 14.4 cm, 1p6m left side 10.3 cm, Tall front 15.7 cm. Same cause as 2 (rounded tops).
4. **Land hand-back slide 62 cm: NOT fixed, cause found.** He is handed back 23 cm past the crest on 22 deg snow and slips back off the bank (58 cm back, 159 cm down). The finder reads the top as 9 deg (its average over half a metre). Needs: hand back further in, or refuse when the ground at the stand place is over the walk limit. The 6 cm slide line is gone: that place (1.80 m) is no longer taken as a climb up.
5. **Bench exit gate: 3 new red lines from the new clip, 1 I cannot explain for sure.** The bench plays 'climb drop to freehang' alone, with no view turn (camera 126 cm in a frame, 0.80 s out, hand 10.5 cm in the last blend); in the world the view turns with him and these do not happen (playground: 11.3 cm, 0.00 s out). 'climb down, whole' now reads 0.28 s out of the picture from 0.10 s on the bench; it runs right after that clip with the camera still close (1.23 m). I think it is left-over camera state from the line before, not proven. The four 1q reds are unchanged (3.9 / 4.1 / 3.5 cm hand-over, 8.1 cm slide).
6. **Slide measure on the lane: numbers not trusted.** Crawl run: hands "down" 19-21 % of the time, 135-146 cm/s while down; hands and knees 34-78 cm/s. The meter calls a limb down when it is within 2.5 cm of its lowest point, which also catches the swing past the ground. Frank reading: the limbs are not planted on the slope; no foot or hand lock exists for the crawl.
7. **Hip drop at the first frame:** eased in and out (SmoothDamp 0.12 s, top speed 1.2 m/s) instead of a flat 1.2 m/s from frame one. Total lowering is unchanged (20-29 cm on the taller climbs). I did not add a per-frame hip speed line to the gate.
8. Down from 3.2 m: refused "too high" (downMax 3.0, live setting), as in ANIM-2.
9. Hull 2.60 m: 17.7 cm (29 deg top, same as 2). Hull 3.19 m: 81.8 cm, see item 4 below.

## 1. Going down over 1.3 m
- Used **Drop To Freehang** for the turn-round: it starts standing on the ledge and ends hanging from it, which is exactly the missing piece.
- Used **Freehang Drop** for the release from 2.3 m up (`hangFreeFrom`): feet do not reach the wall. Below 2.3 m the old braced drop is kept (his feet are near the ground; a free hang would put them in it).
- **Stand To Freehang** not used: it is a jump from the ground up to a hang, the wrong direction.
- Results, 1.4 to 3.0 m: hands 3.8 cm, slides 0.0, out of the picture 0.00 s, camera 11.3 cm a frame at most (limit 15). ANIM-2 had 0.77-1.53 s out and up to 110 cm jumps.
- The view turns 180 deg with him during the turn-round (`hangViewTurn`, `hangViewS`). Sheet: `anim2b_down_2p2.png`.

## 2. Camera (granted Core edit)
- `FollowCameraClip.cs` only. `FollowCamera.cs` unchanged.
- Cause: the look-ahead was level only, so the boom was free until his head passed the ledge, then lost a metre in one frame.
- Change: while he falls, his arc is looked 0.6 s ahead (`fallLeadS`), and the boom may come in at 5.5 m/s (`fallInMS`). Off while a climb clip carries him (`FallLeadOff`).
- **Main scene proof:** `LoopTools.CamProbe` run twice, look-ahead off and on: `anim2b_loop_camprobe_fall_off.txt` / `_on.txt`. Same picture: 2 frames over 10 cm in both, both in the old "bank-to" walk; worst 37 cm off, 33 cm on; other lines within 0-4 mm. I could not find a probe that prints the "2.55-3.07 m" pair (that was Coder 2's laptop reading), so this is the proof I have. The probe's own check (no frame over 10 cm) is red before and after my change.
- Sheets: `anim2b_fall_2p0.png`, `anim2b_fall_3p0.png`, hang-drop in `anim2b_down_2p2.png`.

## 3. Rifle on the crawl
- It was a fault, not a reading error: stowed on the chest bone, and the chest curls forward on all fours, so the rifle stood out over his head.
- Now it lies along the hips-to-chest line while the hands layer is on (`stowCrawlPos`, `stowCrawlLean`). Sheets: `anim2b_lane_45_run.png`, `anim2b_lane_45_knees.png`.

## 4. The three 90 cm readings: all three were real misses
- 90.0 was a cap printed when no surface was found round the hand. It now prints the distance to the edge he climbs, with what is under and ahead of the hand.
- **Hull 1.82 m:** one hand past the crate's corner, in the air. Fixed: the finder refuses a top with no place for each hand (`handRoom` 0.24 m, verdict "too narrow"; 3 hull places now refused).
- **Hull 3.19 m:** a wing plate with no wall under it; 'climb wall up' plays against air (81.8 cm). Not fixed. Needs a rule: no wall-up without a face under the crest. Sheet `anim2b_crash_hull_3p19.png`.
- **Land 1.80 m:** hand 65 cm short on a laid-back snow bank. No longer offered as a climb up.

## 5. Waist rock, right side
- Not a wrong pick. The crest on that side is a lip 0.99 m high, so 'climb box' is right; the top behind the lip is lower, so he ends 0.62 m up. Hands 8.6 cm. Sheet `anim2b_rock_Waist_right_side.png`.

## 6. "Wall from deg" = 75 (live, `ledge.wallFromDeg`)
Faces between the hands band and 75 deg are refused for bare hands. What is left climbable on the rocks:
- **Waist:** all four sides (box; 6.7 / 8.8 / 8.6 / 14.4 cm).
- **1p6m:** left side only (10.3 cm). Front and right "too thin", back refused (laid back).
- **Tall:** front only (wall up 2.80 m, 15.7 cm). Left, right, back refused (laid back).
- Land: 2 ledges, 13 places refused. Lanes: 45 deg climbed on hands, 50 and 55 refused.

## 8. Crawl speed
- They did not agree: the loop played at the level speed. Now it plays at the along-slope speed: 0.35 m/s both, at 45 deg (0.75 both at 40 deg).

## Not run
- Bench `GateReport` (only the exit gate). No windowed eye check by me beyond the stills.
