# ANIM-2e report (Coder 5, 2026-12-22)

Gate `reports/anim/anim2/anim2_gate.txt`: **177 red lines before, 134 after** (58 lines gone, 15 new). Still red. Bench gate: red on the same lines as before plus one new line. ClimbTests 9 of 9.

## Gaps first

1. **Rocks, straight onto his hands after a climb: half fixed.** The camera swing (84-85 deg) is gone: after a climb he now waits for a move key before going onto his hands. The knee jump is NOT fixed and reads bigger (Waist front 46 cm, Waist right 26.5 cm, 1p6m left 68 cm). The hands state was not its cause. It happens while the last foot steps onto the rock after control is back (foot pinned 20-30 cm over the ground he stands on, leg folded, knee changes side in one frame). I tried one fix in the leg solver; no effect; taken out.
2. **Lane 40 still goes up at walking pace (18 m in 11 s) while stooped.** The body now leans in by the slope (layer up to 49 %), but Move/ only slows him from 42 deg. Planted limbs are kept only in the full state (42+); below it no hand is held, and the gate does not measure hand slide in the half-way pose.
3. **The half-way pose is unjudged in motion.** In stills (`anim2e_side_turn_40.png`) he has the rifle on his back and reaches forward with hands in the air near the slope. It may read as "about to fall forward". Needs Coder 2's eyes.
4. **New red, mine:** 7 lines "block 2.0-3.2 m top 30 toward you, key held: left knee 15.1 cm in the last blend" (limit 15) and 1 bench line "climb box, cut 2.42: right knee 22.8 cm after the out". Both come from the new cut facing (he ends facing the view). In exchange 43 "camera ends 36-41 deg off his back" lines are gone (50 before, 7 now) and the 7 "head 17.3 cm" lines on those blocks.
5. **New red on lane 45, way out over the top:** right toe 18.5 cm in a frame and right knee 5 cm under the surface (limit 5).
6. **Walk foot lock (item 4): better, not green.** Lane 35 toe 24.8 -> 18.0 cm, lane 40 32.3 -> 19.2 cm. What is left is three frames in a row of 15-18 cm while running downhill at 1.6x after the view turn: a fast swing, not a pop.
7. **Parked list: only one item done** (facing after a cut on a low step). Everything else is open, see the table.
8. **Generated land: scramble still cannot be shown there** (numbers below).
9. Two things tried and dropped: a fixed 41 deg offset on the cut facing (broke tall blocks), a tilt allowance on the held-key cut (no effect).

## What changed

- **Gradual way onto the hands** (`MixBodyHands.cs`, `MixSettings.handsGradual / handsPartFrom / handsPartFace`). From 36 deg the hands layer comes in by the slope's share, only while he faces up the slope; full state at 42. `OnHands` now means fully on hands; `HandsPart`, `HandsShare`, `HandsAfterClimb()` are new public members on MixBody. No LedgeFind or top-out method changed.
- **Limbs held whole or not** with a timed ease (no half-held limb).
- **After a climb, no hands state until he moves** (`handsWait`); a hands top-out lifts it.
- **Walk foot lock** (`MixBody.Lock`, owner = my file). Cause: a foot let go because the clip pulled it past 0.25 m was planted again the next frame, which dropped the easing offset at once. Now it is not planted again in the same stance, and a foot planted while easing is planted where it is shown.
- **Cut facing** (`MixClimber`): a cut within 60 deg of the view ends facing the view, unless that would stand him off the surface he ends on.

## Move/ grant: every line touched

- `MoveRules.cs` +13 (after line 179): `HandsMapShare(speedShare, deg)` = share x cos(deg); `HandsOffUpCost(...)` = stamina for hands going down / across.
- `MoveSettings.cs` +1 (line 116): `handsDownStaminaShare = 0.5f`, `handsAcrossStaminaShare = 0.5f`.
- `MoveBody.cs` line 98 changed: slope speed uses `HandsMapShare`. Line 150 changed: `moving` threshold 0.05 on hands (map speed over 47 deg is under 0.15). Line 167 added: the down / across cost.
- `Tests/ClimbTests.cs` +28: `HandsSpeedIsAlongTheSlope`, `HandsDownAndAcrossCostHalfOfUp`.

Measured on lane 45: 0.17-0.18 m/s over the map going up (rules 0.25 along the slope; 0.25 x cos 45 = 0.177) = 10.6 m of height a minute, was 14.8. Stamina in the gate legs: up 0.5 in 6 s, down 0.1 in 5 s, across 0.3 in 6 s.

**Proposed rates: down 0.5 of up, across 0.5 of up** (the defaults in the code). Across is charged on the metres moved along the slope times sin(slope), so it costs like climbing that height at half rate. Lead to confirm or change.

## Side sheets, my judgement

- `anim2e_side_up.png`: reads as a climb on hands and feet. Wrong: the torso stays about 45 deg off the slope and the hands reach out at chest height, so it looks like a bear crawl, not a body close to the ground. Hips are high.
- `anim2e_side_down.png`: backing down facing the slope. Reads right from the side. Accept the backwards loop.
- `anim2e_side_across.png`: wrong. A wide frog squat, knees splayed, looks like a spider. Needs its own clip or narrower feet.
- `anim2e_side_entry.png`: rifle goes to his back, then he drops forward. One frame (5) has him on the slope still aiming with deep bent legs: a short odd moment.
- `anim2e_side_exit_top.png`, `anim2e_side_exit_foot.png`, `anim2e_side_rock_up.png`: not looked at closely by me.
- Real camera: `anim2e_cam_up / down / across / entry / exit_top / turn_40.png`.

## Parked list

| Item | State |
|---|---|
| Standing 36-41 deg off the view after a cut on a low step | fixed on most (50 -> 7 lines); left on 0.4 m tilted tops, Waist rock, hull |
| Going-down toe 23 cm, first frame of the braced drop | open, 24 lines. It is in the Animator's own output in the first frame of the cross-fade from 'climb drop to freehang' (toe moves 18 cm against the hips). No fix found |
| 'climb down' 1.0-1.2 m knee 16-25 cm, hips 31 cm in the block | open, not worked |
| Rifle one-frame jump 27-34 cm on the box climb | open, not worked |
| Letting go of 'climb drop to freehang' (hand 21-82 cm, seven times) | open, not worked |
| Bench 'climb wall down' start, 20-38 cm limb jump | open, not worked |
| Toe / knee snap 30-74 cm stopping at a wall before Space | open, not worked |
| Walker pushed 40 cm under the hull wing plate | open, not worked |
| Land bank refusal note gives the wrong reason | open, not worked |
| Tilted-sideways tops and rock hands 10-22 cm | open, 32 lines |
| Control back 2.82-3.12 s on tilted tops | open, 16 lines; tilt allowance did not help |
| Left hand 16.5-17.6 cm at 0.10 s of 'climb box' | open, 15 lines |
| Lane 45 way out at the foot, left toe 27.3 cm walking backward on the level | open, cause not found |

## Generated land (item 6)

The playground patch sampled every 0.5 m (6400 points): under 36 deg 97.0 %, 36-42 deg 0.6 %, **42-50 deg 0.3 %**, steeper 2.1 %. Points with hands ground straight up the slope for 0.5 m: 1; for 1 m: 0; for 2 m: 0.

So on this kind of land the scramble band is a thin seam between walkable ground and cliff, never a stretch. If the real world is made the same way, about 0.3 % of ground is scramble ground and none of it is long enough to notice. This is one patch, not a world measure.

**Question for the Level Designer, through the Lead:** should the playground patch get a 42-50 deg slope at least 4 m long (so the scramble can be shown on generated land), and should world generation make such slopes on purpose?
