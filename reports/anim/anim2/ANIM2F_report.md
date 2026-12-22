# ANIM-2f report (Coder 5)

Base: 33204477a (ANIM-2c3). Full playground gate, bench gate and ClimbTests were all run on the final code.

## Gaps first

- **Parked list: not worked top down.** Only the items the five ordered fixes touched moved. Still open: see "Still red".
- **Braced-drop toe 23 cm is now on 30 lines (was 25).** Not a new fault: the 5 extra are the new "then S/A/D" gate lines on 1.6 and 2.4 m, which run the same climb down.
- **S after landing from 1.0 m: left toe 15.7 cm in one frame (limit 15).** Was 19.8 cm on the first run of the new leg. Not under the limit yet. 1.6 and 2.4 m pass; A and D pass on all three heights.
- **Held W on a top under 1 m deep now stands still until release, and that has two side effects on the 0.4 m blocks:** "block 0.4 m top 30 away, key held" and "block 0.4 m top 20 sideways, key held" end with the camera 41 deg off his back (limit 30). He stops at the clip's end angle where before he walked on and the view caught up.
- **"block 1.0 m top 30 away": a hand 10.9 cm off the surface (limit 10), 2 lines, new.** Comes from the cap on the held hand's speed (6 m/s) that removed the 18-22 cm hand jumps.
- **Scramble, new marginal lines:** lane 45 turn back left elbow 5 cm under the surface (limit 5); lane 45 way out over the top left knee 8 cm under (was right knee 5 cm) and right toe 17.0 cm (was 18.5). The lower body costs these.
- **Across still uses the up clip turned sideways.** Feet are narrowed to 55 %; it reads as a crouched shuffle, not a real traverse. Needs its own clip (names below).
- **Generated land patch: still no hands ground to test on** (waiting for a 42-50 deg slope of 4 m or more).
- **Correction to the 2c3 commit message:** "25 red before and after" compared a pick run with a full run. The full gate on 33204477a is 134 red, the same line set as 2e (74d74ced3). The "off square" measure is on 29 climb-down lines, none failing.

## Counts

| | 2e 74d74ced3 | 2c3 33204477a | 2f |
|---|---|---|---|
| Playground gate, red lines | 134 | 134 | **115** |
| Bench gate, items | 16 | 16 | **15** |
| ClimbTests | 9/9 | 9/9 | 9/9 |

30 lines gone, 11 new (6 of the 11 are on gate lines that did not exist before).

Gone: all rock knee jumps after control is back (46 / 26.5 / 68 cm, 4 lines); 'climb down' 1.0 m knee 16 cm; 7 knee 15.1 cm lines on tall blocks tilted toward; hand 18-22 cm in a frame on low tilted tops (14 lines); 1.2 m key held right toe 29.8 cm at the last blend; 2 more last-blend knee lines.
Bench: gone "climb box, cut 2.42 knee 23.2 cm" and "climb down knee 5.5 cm"; new "climb down: a foot jumps 3.6 cm at a hand-over (limit 3)"; 'climb drop to freehang' foot slide 7.2 → 9.1 cm.

## What was done, in the Lead's order

1. **Full gates on 2c3:** done, see the correction above.
2. **S / A / D after a landing:** new gate lines "down from block 1.0 / 1.6 / 2.4 m, then S / A / D" (key pressed 30 frames after control is back). Fix: a foot pin that lets go no longer fades as a share of its offset; the offset from the walk's own toe shrinks at 2.2 m/s.
   **Held W on tilted tops:** the held hand's target moves at 6 m/s at the most. Narrow tops: after a climb, if within 1 m along his walking direction the ground drops 0.3 m or it is another collider, held W does not move him until the key is released. Gate: W stays down 60 frames after a held climb on tops under 1 m deep, fails over 15 cm walked. All 3 such lines: 0 cm.
3. **Rock knee:** three causes, all fixed at the source.
   - The knee side of a pinned leg was turned part of the way to the clip's side; with the two sides opposite, the turn flipped by up to half a turn in one frame. The knee's direction round the hip-to-foot line now changes 480 deg/s at the most.
   - A fully stretched pinned leg threw its knee when the hips dropped 5-7 cm. Reach is capped at 97.5 % of the leg.
   - The way out of a climb ended in the fall 'Land' pose (hips 17 cm down in a frame). A climb no longer counts as time in the air.
4. **Scramble pose:** hips 3 cm lower into the slope, spine pitched 18 deg toward it, head countered. Side sheet: `2f_side_up_45.png`. Feet narrowed on across: `2f_across_45.png`, `2f_across_45_play_camera.png`.
5. **Lane 40: choice B, on his feet with a lean until 42 deg.** With the half-way stoop his hands reached the ground only 39 % and 11 % of 3.1 s; they do not reach it from a half pose, so "planted from 36" could not be honest. Now: no stoop, torso leans up to 22 deg into the slope between 36 and 42, rifle stays in his hands. Gate line added: part way on his hands over 1 s with a hand held under 30 % fails. Lane 40 reads 0.0 s part way. Sheet: `2f_side_lane_40.png`.

## Mixamo clips wanted (search names to try; I have not checked they exist)

- **Across:** "Crouch Walk Left", "Crouch Walk Right", "Crouched Sneaking Left/Right", "Crab Walk", "Crawling" with a sideways variant.
- **Lower up-crawl:** "Crawling", "Low Crawl", "Prone Crawl", "Prone Forward", "Bear Crawl", "Climbing" (a wall-climb loop laid back to 45-50 deg), "Scramble".
- Wanted in each: in place, loops, hands and feet alternate, no rifle in the hands.

## Public members (for Coder 6)

No public method changed. LedgeFind untouched. New: `MixClimber.NarrowHold` (bool, read only).

## Still red (115)

- 34 a hand 10-26 cm off the real surface: tops tilted sideways (22), rocks (6), stair model from its side 74.5 cm (2), hull 2.14 m (2), top 30 away 1.0 m (2).
- 30 braced-drop right toe 23 cm at 2.07 s.
- 16 control back 2.8-3.1 s on tilted tops.
- 10 head inside the shape in 'climb crouch to stand rifle'.
- 7 camera ends 34-63 deg off his back (hull 3, rocks 2, the 2 new 0.4 m lines).
- 'climb down' 1.2 m: knee 24.6 cm and hips 31.5 cm in the block (4 lines).
- Scramble: lanes 35/40 turn-back toe 18-19 cm, lane 45 foot of the slope toe 27 cm, the three lane 45 lines above, rock tall back toe.
- RockSlot_Waist left side: left hand 16.5 cm at 0.10 s.
- Not touched: rifle jump on box climb, letting go of 'climb drop to freehang', bench 'climb wall down' start, toe/knee snap at a wall before Space, walker pushed under the hull wing plate, land bank refusal note.

## ANIM-2f2 (2026-12-22): walking off the top of face 65, W held into the low rocks

Gaps first:
- Going over the edge of face 65 a toe still moves 15-22 cm in one frame (7 lines) and is 20-31 cm inside the block for 0.15-0.28 s.
- W held into the rocks: toe 16 cm in a frame on Waist front and back (limit 15); 1p6m back toe 19 cm inside for 2.0 s.
- New red: '2d rock tall back, down (backing)' toe 18.8 cm in a frame.
- The stop was reproduced only by letting W go at the edge (held W never stopped him here, on this code or on f42696e46). Not eye-checked with real hands on the laptop.
- Face 65 in the gate is a copy built by the gate (the real one is on Coder 6's branch).

Full playground gate: 115 red before, 125 after. The new section 8 (22 lines) adds 10 of them; without it 115 -> 115 (one 2d line gone, one new). Bench gate 15 items before and after. ClimbTests 9/9.

What was wrong and what changed:
- (a) A face of a shape steeper than the hands top held him: the move rules slide him only on the land's height map. Let go of W just past the edge, he stood on the 65 deg face on his hands, and W crept him down at the hands speed (0.6 m in 2.5 s). Now he slides down the fall line of any shape's face steeper than hands top + 2 deg (MixClimberWorld; `ledge.steepSlideOverDeg`). No hands state at a top's edge when his middle is just over such a face. Before: left 0.3-0.8 m under the top on 3 of 6 lines and still 4.6-5.7 m up after 2.5 s of W on all 6. After: at the foot on 4 of 6, on the top on 2 (let go before the edge), and W takes him down on all 6.
- (b) A foot was lifted in full onto whatever was under its toe, so a toe that crossed a rock's steep side went 40 cm up in a frame. Now a face steeper than 55 deg is a wall for a foot (`footWallDeg`), the lift is eased at 3 m/s (`footRiseMs`), and while he is walked a toe is kept out of walls. Most in a frame: 39-43 cm on 8 of 12 rock sides before, 9.5-16.2 cm after.
- Gate section 8: a limb's move is counted over his own move; inside-the-shape is the less of under-the-top and behind-the-side.

New public members: MixClimber `SteepSlide` (set false by a climb that holds him on such a face, for Coder 6's gear climb) and `SteepSliding`.
