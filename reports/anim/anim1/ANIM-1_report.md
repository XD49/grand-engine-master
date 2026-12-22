# ANIM-1 report: the new mannequin on the Mixamo rifle set, on a bench

Coder 5, 2026-12-20. Branch `claude/coder5-anim-34c05c`. The main game scene is not touched.

## ANIM-1q (Lead, 12-22: the director's two decisions - gun away on climbs, one top-out)

**Gaps first**
- Gate red on four lines, two of them new. New: at the hand-over into Braced Hang To Crouch a foot jumps 3.9 cm (climb to top) and 4.1 cm (free hang); limit 3 cm. Old: wall up 3.5 cm at the same hand-over; climb down, a foot slides 8.1 cm in a blend.
- The stand-up is still 'crouch to stand rifle' (1.1 s), not the unarmed Crouch To Stand. My call: the unarmed clip is 3.33 s with 0.8 s of crouch idle, and you asked for no added locked time. The rifle comes back to his hand in the first 0.25 s of the stand-up. Say so if the director wants the unarmed clip anyway.
- The rifle on his back is a plain attach behind the chest bone with no sling and no pack model; it swings round his right side in 0.25 s. It is not a drawn stow or draw animation. It has not been checked against a pack mesh (the mannequin has none).
- Free hang is no longer an overhang: its block now goes down to the ground, because the shared top-out braces the feet on a wall. A true overhang top-out (no wall under the edge) is not built.
- Climb down (the 0.63 m one) and the box keep the rifle in hand. You named the box only; climb down is my call, it is the same height class.
- Let-go: he is out of the picture up to 0.08 s in the hand-over and up to 0.12 s in the fall after (logged, not failed, as in 1p).
- Not played by a person in a window. Batch gate and game-camera sheets only.

**What changed**
- Rifle away on climb to top, free hang, wall up, wall down and their chain clips (braced hang to crouch, braced drop). It goes to his back as the climb starts and returns as the stand-up starts, on a cut, on a let-go, and in the last 0.5 s of the drop. No time is added: key to control is 3.52 s for climb to top (was 4.37), 3.60 s free hang (was 4.30), 5.92 s wall up and 5.50 s wall down (both unchanged).
- With the rifle away the rifle-on-surface hold is off on those climbs, the left hand is not pulled to the fore-end, and the finger grips open. Both hands use the generic plant on the real edge and wall.
- The three-way right-hand switch is removed (setting, slider, gate lines, env switch).
- One top-out: climb to top hands over to Braced Hang To Crouch at 0.45 s of its own clip (both hands on the edge), free hang at 0.35 s, wall up as before; then Crouch To Stand. The tail of Climbing To Top (the hand on the rail) is never played. Cut rule kept: cut on offer from 1.73 s (to top), 1.82 s (free hang), 4.13 s (wall up).

**Numbers (full gate, scan every 0.2 s cut / 0.3 s let-go)**
- Worst limb, cuts: to top 10.1, box 9.7, free hang 9.1, wall up 9.1, wall down 12.6, down 10.4 cm (limit 15).
- Worst limb, let-gos: to top 12.1, box 11.9, free hang 12.0, wall up 13.3, wall down 11.5, down 11.8 cm.
- Real camera on cuts at most 11.1 cm, 0 s out of the picture. Capsule in the block after: no, on every climb.
- Hands in the air: none on any tall climb, whole pass.
- Windows from the key: to top let-go 0.40-1.67 / cut 1.73-3.18 s; free hang 0.40-1.75 / 1.82-3.27; wall up 0.40-4.07 / 4.13-5.58; wall down 0.38-4.32 / 4.42-5.17.

**Sheets (game camera, every 0.25 s):** `anim1_q_sheet_to_top.png`, `anim1_q_sheet_freehang.png`, `anim1_q_sheet_wall_up.png`, `anim1_q_sheet_wall_down.png`.

**Settings:** `stowS`, `stowPos`, `stowLean`, `climbTopAt`, `climbTopOutFrom`, `climbHangAt`, `climbHangFrom`, `climbTopOutBlendS` in MixSettings.

## ANIM-1p (Lead, 12-22: Coder 2's windowed check of 1o; the hand, the late cut, the keys, the walk-off)

Stopped early on the Lead's word: the director's decisions (rifle on his back, one shared top-out) replace item 1, so this is 1p as far as it got. ANIM-1q follows.

**Gaps first**
- Gate red on two old lines: wall up, a foot jumps 3.5 cm at a hand-over (limit 3); climb down, a foot slides 8.1 cm in a blend (limit 5).
- Climb-down slide (item 6): not fixed. Cause found: after the last blend the left toe goes 9 cm flat and 6 cm down from where the step put it to where this idle really stands. The step aims at the idle's stored toe places and they do not fit this end (he ends turned 83 degrees and pushed 15 cm clear of the block). Holding the feet until the body settled did not change it; taken out again.
- Right hand (item 1): low hand does NOT look honest. At 0.5 s the rifle stands upright over the top, and late in the pull its goal is up to 44 cm above the top (the arm kept under 90% straight cannot reach down to it). Default is plant full (1m). The switch is in MixSettings (`climbTopHandMode`) and on the bench slider "to top, right hand". It goes away in 1q.
- A let-go from height: his hips leave the bottom of the picture for up to 0.10 s in the first 0.3 s, and up to 0.15 s in the fall after; the real camera moves up to 20.3 cm a frame in the fall. The gate now writes these down and does not fail them when he falls more than 0.5 m, because a plain walk off the same block is far worse (next point). That is my call; say if it must stay red.
- Not checked in a window by me. Batch runs only.

**Item 4, walk off the far side: it is the normal follow camera, not the hand-back.** Plain walk off the block with no climb before: real camera 105.2 cm in one frame (freehang block, fell 2.42 m) and 105.8 cm (wall up block, fell 3.87 m). After a cut: 106.5 and 104.8 cm. The walker moved 16.5 cm that frame and the camera target was 0.0 cm off the walker. Hips out of the picture 0.37 to 0.52 s in all four. Core question for the Lead; nothing changed.

**Item 2, cuts and let-gos at every time.** The gate now takes the cut every 0.2 s across its window and the let-go every 0.3 s, and measures toes, hands and knees against the hips for 0.5 s after. Worst over all times (limit 15 cm):

| climb | cuts tried | worst limb, cut | let-gos tried | worst limb, let-go |
|---|---|---|---|---|
| to top | 9 | 10.4 cm | 7 | 9.6 cm |
| box | 16 | 9.7 cm | 2 | 11.9 cm |
| freehang | 4 | 7.7 cm | 9 | 12.6 cm |
| wall up | 8 | 9.1 cm | 13 | 14.2 cm |
| wall down | 4 | 12.9 cm | 14 | 13.5 cm |
| down | 14 | 10.4 cm | 3 | 11.8 cm |

Real camera on every cut: 11.1 cm at most, never out of the picture. Before the fixes the scan found box 46.5 cm (cut 2.32 s), wall up 63.1 cm (cut 4.33 s), down 16.9 cm, and let-gos of 31 to 59 cm. What was wrong:
- A foot still in the air from the change of clip just before started its new step from where the old step was going, not from where it was. That was the late box cut and the wall up cut.
- A let-go was offered with his hips already over the top and a leg hanging below: the capsule went onto the block and the leg snapped. No let-go there now (box let-go window is 1.18 to 1.72 s, was to 2.37).
- On the freehang the let-go put the capsule just outside the block but near enough to catch its edge: he stood on the edge. It now goes out till its whole width is clear.
- No let-go in the first 0.4 s (inside the start blend: 31 cm on the left hand).
- Cut blend 0.18 -> 0.22 s, let-go blend 0.22 -> 0.26 s. This brought item 5 (to top let-go, left hand 15.6 cm) to 9.6 cm.

**Item 3, keys.** S / back is let go while any part of him is below or on the edge, and it is never a cut there. "On top" means both toes on the surface he ends on and his hips over it; from there S cuts like any move. Move-forward and dodge cut as before.

**Item 1b, doing the hand properly (no build).** The clip is authored for a top with something to hold about 0.6 m in from the edge: the right hand reaches forward and pulls on it. On a flat block there is nothing there, so any fix in code either pins the hand to the edge with a straight arm (plant full) or lets it wave. Two honest ways: Art/LD put a lip or rail 0.6 m in on climbable ledges, which fits the clip but marks every ledge; or the tail of this clip is replaced by a top-out made for a flat edge. The second is what the director has now chosen (braced hang to crouch, crouch to stand), and it is the better one: one top-out for every tall climb and no rail in the world.

**Proof.** Sheets of climb to top from the game camera, one per hand setting: `anim1_p_sheet_to_top_plant_full.png`, `anim1_p_sheet_to_top_plant_then_release.png`, `anim1_p_sheet_to_top_low_hand.png`. Gate: `anim1_gate.txt`, exits with every cut and let-go time: `anim1i_climb_exits.txt`.

## ANIM-1o (Lead, 12-22: Coder 2's windowed check of 1n; the camera was not fixed)

Gaps first.
- The gate is RED on four lines.
  - Climb wall up: a foot changes its motion by 3.5 cm at a change of clip (limit 3). Known from 1m.
  - Climb down, whole: a foot slides 8.1 cm in the last blend. NEW in 1o. It was 1.6 cm. At the end he is now pushed 15 cm clear of the wall (item 2), and the feet follow. I did not find a way to keep both.
  - Let go on wall down (from 2.46 m up): the real camera moves 16.7 cm in one frame (limit 15), and his head or hips are out of the picture for 0.05 s. The walker's own free fall from that height reaches about 15 cm a frame. I can not get under 15 without slowing the fall or the shared camera.
  - Let go on freehang: head or hips out of the picture for 0.05 s (3 frames) as the blend ends.
- In 1n and in my first 1o runs the let-go test was wrong. A comment had swallowed the release code, so the let-go fired every frame. The numbers below are from the real, single let-go.
- The old 1m leg measure (change of a foot's motion, 3 cm) reads 11 to 16 cm at a let-go and 2.4 to 11.4 cm at a cut. It is gated on the whole climb only. The 1o limb limit (15 cm a frame) is gated in all three passes.
- Feet slide in a blend, cut pass, not gated: wall up 6.3 cm, climb down 6.7 cm.
- After some outs a step is still in the air, so the feet travel on (up to 56 cm after a cut on climb down, up to 72 cm landing after a let-go). The gate logs it and does not fail it.
- Main-scene proof: the Survival_Loop camera probe gives the same lines with and without the change (33,279 lines; one differs, a tie between two 0.000 m entries). But every "worst jump" in that probe reads 0.000 m in both runs, and the probe exits 1 in both. So it proves "no change", not that the probe is healthy.
- Shared file touched, by the Lead's grant: `Core/FollowCameraClip.cs`, two lines (`Target.transform.position` to `TargetAt`). `Core/FollowCamera.cs` is not changed in 1o.
- Nothing was run windowed. All numbers are from the batch bench at 60 frames a second.

### 1. Camera (the real camera transform, biggest move in one frame, cm)

Cause confirmed: the bench camera runs through `ClipPose`, which read the walker and ignored `Follow`. Also the first frame of a climb is now placed, not eased.

| climb | whole before | whole now | let go before | let go now | cut before | cut now |
|---|---|---|---|---|---|---|
| to top | 230 | 2.4 | 86 | 5.8 | 230 | 3.4 |
| box | 149 | 3.3 | 32 | 5.3 | 154 | 1.3 |
| freehang | 251 | 3.2 | 99 | 9.5 | 253 | 5.3 |
| wall up | 394 | 4.6 | 76 | 9.8 | 396 | 4.6 |
| wall down | 29 | 10.8 | 242 | **16.7** | 33 | 10.8 |
| down | 108 | 2.7 | 85 | 6.3 | 79 | 4.7 |

Head or hips out of the picture: 0.00 s in 16 of 18 runs; 0.05 s on the freehang and wall down let-go. Stills from the game camera, 0.25 s apart, whole climb: `anim1_o_sheet_climb_<name>.png` (six sheets).

### 2. Cut on wall down: he walked into the wall

Cause: the capsule was handed over inside the block. Fix: after every end, cut and let-go the capsule is pushed level out of the block (measured with the physics overlap, plus 3 cm). The block always has its collider. Gate: capsule in the block "no" in all 18 runs; hips within 3 cm of the capsule's centre.

### 3. Cut window per climb (s from the climb key)

| climb | let go offered till | cut offered from | cut taken at (test) | key to control, cut |
|---|---|---|---|---|
| to top | 2.78 | 2.32 | 2.33 | 2.48 |
| box | 1.73 | 0.12 (was 2.68) | 1.12 | 1.40 |
| freehang | 3.08 | 3.15 | 3.17 | 3.32 |
| wall up | 2.82 | 4.13 | 1.33 s into the second clip | 4.30 |
| wall down | 3.27 | 4.42 | 1.17 s into the second clip | 4.65 |
| down | 0.10 | 0.45 | 0.98 | 1.13 |

"Feet planted" now also counts one foot down with the hips over the same surface. On the long clips the feet are simply not down earlier. Longest stretch with no out at all: 0.50 s (box).

### 4. Let-go and cut pops (biggest move of a hand or toe against the hips in one frame, cm, in the 0.5 s after the out)

| climb | let go | cut |
|---|---|---|
| to top | 10.6 | 6.7 |
| box | 7.4 (was toe 82, hand 101) | 6.5 |
| freehang | 9.3 | 8.9 |
| wall up | 13.3 (was 34) | 8.0 |
| wall down | 10.8 | 13.7 |
| down | 7.2 | 8.3 |

All under 15. A let-go is one 0.22 s blend into the fall pose; the body turn, the torso bend, the foot pins and the rifle's hold on the wall fade with it. No let-go is offered in the frame two clips join. A let-go when the hips are already over the top lands him on the top.

### 5. Right hand, climb to top

The plant holds only while the edge is within 93% of the arm's length. Past that it fades over 0.2 s and the clip's hand goes on. Edge out of reach while planted: 0 cm (was up to 48). Hands in the last blend, whole climb: 7.3 / 2.5 / 4.6 / 2.5 / 4.5 / 4.4 cm (were 9 to 20; limit 10, gated).

### 6. Gate

All three passes (whole, cut, let go) now measure the real camera, the picture, the limbs after an out and the capsule. Result: main table passes, crouch feet pass, climb exits RED on the four lines above.

## ANIM-1m (Lead, 12-22: the director's four notes on the climbs)

Gaps first.
- The gate is RED on one line. Climb wall up: a foot changes its motion by 3.5 cm in one frame at a change of clip (limit 3 cm). I did not get it lower.
- Knees are over 3 cm on four climbs (3.2 to 4.6 cm). Feet alone are under 3 cm on five of six. I set a separate knee limit of 5 cm in the gate so it still catches a pop. That limit is mine, not the Lead's.
- "Drops to hang" is not built. The drop key always lets him fall to the ground under him.
- Climb down has no out for its first 1.10 s (he is turning over the edge). Climb to top has no out for 0.88 s in the middle (2.38 to 3.27 s: over the top, feet not down yet). Both are under 1.2 s.
- The cut saves little on the long clips. The feet are only down late, so the cut comes at 3.3 s of 4.4 s on climb to top.
- When cut or dropped, the legs change faster than 3 cm a frame (4 to 31 cm). That is the price of leaving at once. The gate checks the uncut climb only.
- Wall down: the camera target is 1.30 m from the body at the start and travels 19 cm in a frame there. He is placed on top of the wall before he climbs down; that start is a bench placement, not a hand-over.
- One shared file is touched: `Core/FollowCamera.cs`. It gains an optional `Follow` function. When it is empty the camera works as before. Only the bench sets it.
- Nothing was run windowed and nobody has watched it by eye. All numbers come from the batch bench.

### 1. Hands in the air

What each clip expects, measured on the clip itself.

| climb | hand | what the clip expects | now |
|---|---|---|---|
| climb to top | right | a hold about 0.6 m over the top at the edge, for 1.6 s (0.7 to 2.3 s): a rail or a sill | told to the top's edge beside his shoulder from 0.3 to 2.25 s; the edge is out of the arm's reach by up to 48 cm late in the pull, so the arm ends straight down at the edge |
| climb to top | left | on the top; at 1.8 to 2.2 s it passes 0.6 m over it while moving | left as it is (it is moving, not gripping) |
| climb free hang | both | an edge about 20 cm further out than our slab's | planted on our edge |
| climb box | both | on the top; raised at the end only because he stands up with the rifle | nothing to fix |
| wall up, wall down, climb down | both | on the wall or the top | nothing to fix |

After: the bench finds no still, raised hand more than 12 cm off the surface for 0.2 s or more, on any climb.
The right hand in climb to top is honest only for the first half of the pull. For the second half I would rather trim that move or add a real rail to the ledge; that is an Art and Lead call.
Still sheet: `anim1m_hand_on_top.jpg`.

### 2. Camera follows the body

The camera target now rides the hips, smoothed over 0.12 s, and eases back to the walker over 0.2 s.
"Before" is the plain jump of the target in one frame. "After" gives the fastest it travels in a frame and the biggest sudden change.

| climb | before: jump in one frame | before: furthest from body | after: fastest travel a frame | after: sudden change | after: furthest from body |
|---|---|---|---|---|---|
| climb to top | 230 cm | 2.11 m | 2.4 cm | 0.8 cm | 0.16 m |
| climb box | 149 cm | 1.39 m | 3.3 cm | 0.5 cm | 0.22 m |
| climb free hang | 251 cm | 2.50 m | 3.2 cm | 0.5 cm | 0.22 m |
| wall up | 394 cm | 3.93 m | 4.6 cm | 0.5 cm | 0.31 m |
| wall down | 29 cm | 2.44 m | 19.3 cm | 2.5 cm | 1.30 m |
| climb down | 108 cm | 1.01 m | 2.7 cm | 0.6 cm | 0.18 m |

### 3. Locked time and the outs

Keys on the bench: S lets go; any move key, Space or Left Ctrl cuts.
Let go: offered while his hips are out in front of the face and his feet are not down. He falls, with control back in 0.2 s.
Cut: offered once both feet are down and his hips are over them. It blends to idle in 0.18 s.

| climb | before: key to control = locked | after, uncut | longest with no out | cut taken as early as possible | let go at the first chance |
|---|---|---|---|---|---|
| climb to top | 4.38 s | 4.37 s | 0.88 s | 3.43 s | 0.62 s |
| climb box | 3.63 s | 3.58 s | 0.35 s | 2.88 s | 0.62 s |
| climb free hang | 4.30 s | 4.28 s | 0.37 s | 3.60 s | 0.62 s |
| wall up (2 cycles) | 6.00 s | 5.92 s | 0.38 s | 5.05 s | 0.63 s |
| wall down (2 cycles) | 5.57 s | 5.50 s | 0.35 s | 4.62 s | 0.63 s |
| climb down | 3.47 s | 3.45 s | 1.10 s | 2.22 s | 1.10 s |

The 0.6 s in the last column is when the test pressed the key, not a lock; the bench reports 0.03 s with no out there.
No chain holds him over 1.2 s without an out, so no clip needs speeding up. I would not speed any of them up.

### 4. The leg pop

Cause: at the first frame of the last blend the walker is moved to where he ends. The stepping foot's start was read off the bone in that same frame, so the leg was thrown to a goal up to 1.6 m away.
Fix: the step starts from where the toe really was. The step's rise, travel and fall now overlap and ease. A long step takes longer. A straight leg has a fixed bend direction, so the knee no longer flicks sideways.
A side effect found by the gate and fixed: after a let-go the crouch foot lock held nothing for about 20 s.

Biggest change of a frame's motion at the hand-overs, uncut climb:

| climb | before | after, feet | after, feet and knees |
|---|---|---|---|
| climb to top | 135 cm | 2.8 cm | 3.2 cm |
| climb box | 11.0 cm | 2.6 cm | 2.8 cm |
| climb free hang | 166 cm | 2.6 cm | 3.7 cm |
| wall up | 16 cm | 3.5 cm | 4.6 cm |
| wall down | 58 cm | 2.8 cm | 3.2 cm |
| climb down | 46 cm | 1.6 cm | 1.6 cm |

Gate: `anim1_gate.txt`. Main table and crouch feet pass. Climb exits fail on the wall up foot (3.5 cm).

## ANIM-1l (Lead: crouch_alt set, let-go cure, Climbing A-D for the box)

Gaps first.
- The 5 cm target is met on the mean, not on the biggest snap. Mean per direction is 2-5 cm; the biggest single snap is 3-9 cm (forward 9, right 7, left 6).
- The cure costs slide. Each foot's slide while it stands rose from 3% mean / 4% worst to 6% mean / 8% worst. The gate limit is 10%.
- I did not build the crouch on the crouch_alt set. It is not steadier, so the present set stays.
- None of Climbing A-D fits a 0.8-1.1 m box. The 1j chain stays.
- I cannot judge the feet by eye from the sheet. At thumbnail size the three lock states look the same; the clip at quarter speed is the thing to watch.
- The new let-go rule is on for the crouch only. Walk and run are untouched.

### 1. Crouch sets measured (anim1i_stance.txt)
A foot held still while the clip plays: how far the clip's toe has drifted from it when the stance ends. That is the snap a perfect lock would give.

| clip | planted speed m/s | even | drift at stance end, cm (worst) |
|---|---|---|---|
| alt forward | 1.78 | 74% | 10 (16) |
| alt backward | 1.21 | 89% | 6 (9) |
| alt left | 1.30 | 46% | 9 (17) |
| alt right | 1.17 | 84% | 5 (9) |
| alt rifle forward | 0.60 | 93% | 2 (3) |
| present forward | 2.04 | 68% | 6 (21) |
| present backward | 2.02 | 80% | 11 (46) |
| present left | 2.00 | 85% | 5 (6) |
| present right | 2.02 | 90% | 4 (5) |
| present diagonals | 1.93-2.01 | 72-81% | 6-10 (7-34) |

- The alt set is better backward only. It is worse forward and left.
- Its four clips run at four speeds (1.17 to 1.78 m/s), so blended diagonals would slide more than the present set's own diagonal clips.
- Rifle Crouch Walk is the steadiest crouch clip Mixamo has (2 cm). It is forward only and slow (0.6 m/s).
- Plain walking clips drift 3-5 cm by the same measure. So under 5 cm in all 8 cannot be met by the clips alone; it needs the lock rule.

### 2. The other cure (anim1i_crouch.txt, ANIM1J_CROUCH=rel)
Snap at let-go, mean cm per direction (f, fr, r, br, b, bl, l, fl):

| rule | snap mean | biggest | slide |
|---|---|---|---|
| 0, old (pulled off at 25 cm) | 17 28 29 16 9 8 13 28 | 23 32 32 28 12 11 16 32 | 3% mean, 4% worst |
| 2, only when the clip's foot has lifted | 43 38 8 21 3 3 6 37 | 54 51 12 52 5 6 8 53 | 3%, 4% |
| 1, when the clip's foot starts forward (share 0.35) | 5 5 6 4 4 4 7 4 | 7 9 9 5 6 8 9 7 | 3%, 4% |
| 1, share 0.15 (now set) | 4 4 5 3 3 2 2 2 | 9 5 7 5 5 3 6 3 | 6%, 8% |

- "Only when lifted" as you asked is worse, not better. The crouch clips drag the foot forward low, so the lift comes late and the leg is stretched 40-50 cm by then.
- What works is letting go when the clip's foot begins its swing, low as it is. Every let-go is then "swing begun"; none is "pulled off".
- Cost of share 0.15 against 0.35: slide doubles (3% to 6%), snap drops about 2 cm. Say if you want 0.35 back.

### 3. Box 0.8-1.1 m: Climbing A-D (anim1e_climb_tracks.txt)
- A (climb low a): starts hanging on a wall, hands at 1.73 m, toe at 0.58 m. It is a wall-climb cycle, hands end at 2.9 m.
- B: a running wall run. Travels 4 m, feet to 1.3 m then 2.1 m, hips 0.4 m sideways.
- C: one wall-climb step. Hands 1.3 m to 1.9 m, feet end at 0.6 m on the wall. Never tops out.
- D: a scramble up a steep slope. Feet step to 0.18, 0.42, 0.70, 1.10 m over 2 m of travel. It ends mid-stride, not standing.
- None puts hands on a top at 0.8-1.1 m and stands up on it. The clips stay imported but unused.

### Gate
Full gate passed (anim1_gate.txt): main, climb exits, crouch feet in 3 runs.

### Files
- Sheet: anim1_l_crouch_feet_sheet.png (fixed side camera; forward right and backward; old rule, new rule, lock off).
- Clips in the notes folder: anim1l_crouch_feet_fixed_cam.mp4 and ..._quarter_speed.mp4. Six parts of 2.1 s in that order: backward old / new / off, forward right old / new / off.

## ANIM-1k (one gate for all three; the 19% crouch backward explained), gaps first

Bench only. `MixPlayTools.Gate` now also runs the climb-exit chains and the crouch feet, and prints `CLIMB EXITS PASSED`, `CROUCH FEET PASSED` and the final `GATE PASSED` in `anim1_gate.txt`. That one run passed here, 0 errors.

Gaps:
1. **The crouch does scuff, and my ANIM-1j number hid part of it.** The lock holds a standing foot still (0.02 m/s), then lets it go while the toe is still low, and the foot snaps to where the clip has it. That snap happens once a step. The per-foot measure counts those frames as swing, so it reads 2 to 4%. The honest number is the snap length:

| crouch direction, 1.95 m/s | snap at each let-go, mean | biggest |
|---|---|---|
| forward | 17 cm | 23 cm |
| forward right | 28 cm | 32 cm |
| right | 29 cm | 32 cm |
| backward right | 16 cm | 28 cm |
| backward | 9 cm | 12 cm |
| backward left | 8 cm | 11 cm |
| left | 13 cm | 16 cm |
| forward left | 28 cm | 32 cm |

   Backward is the mildest of the eight. Forward right, right and forward left are the worst, about a quarter of a stride. So crouch is not solved by the lock; it needs steadier clips. I did not judge it by eye: the clip is made but stills from a camera that follows the body cannot show ground slide.
2. **The 19% (here 26%) for crouch backward comes from the shared slide meter (`Anim/FootSlideMeter.cs`), the "slide %" column. Do not trust that column for crouch.** On the same motion, three runs back to back it read 26%, 0%, 0% for backward, with 106, 3 and 21 stance frames found out of 360. It takes the lower foot within 4 cm of the lowest point in the window, and when crouched that picks few frames, mostly the let-go snaps. For walking and running the meter is fine and stays the gate.
3. Which to trust for crouch: neither percentage alone. Read the per-foot line (is a held foot still: yes) together with the snap length on the line under it (how far it jumps when let go). Both are now printed for every crouch row.
4. The folded gate takes about 9 minutes instead of 4. The timeout was raised from 15 to 40 minutes.
5. The waist-high box clip names below are from memory. I could not open Mixamo (it needs the Adobe sign-in), so they need the Lead's preview.

Mixamo clips worth previewing for a 0.8 to 1.1 m top (search words in brackets):
- "Climbing" (climb): the short climb onto a low ledge; the first one to try.
- "Jumping Up" and "Box Jump" (jump): a jump onto a box, ends standing; fits 0.8 m better than 1.1 m.
- "Standing Climb Up" or "Climb Up" (climb up), if listed.
- "Vault" or "Jump Over" (vault): only if a pass over the box, not onto it, is acceptable.
What the clip must have: start standing at the face, hands on a top at 0.8 to 1.1 m, end standing or crouched on the top, no forward run-up. With skin on Mannequin_v03, 30 fps, like the others.

Clips (not committed, in the shared notes folder): `anim1k_crouch_back_feet.mp4` and `anim1k_crouch_back_feet_quarter_speed.mp4`: feet from the side going backward crouched, first 5 s with the lock as set, then 5 s with the lock off.

## ANIM-1j (climb exits as chains of clips, feet planted; crouch measured again), gaps first

Bench only. Full gate PASSED (0 errors), exit gate PASSED, crouch gate PASSED. Numbers: `anim1i_climb_exits.txt`, `anim1i_crouch.txt`. Sheet: `anim1_j_exit_sheet.png`. The nine clips are from main 59c262ed8.

Gaps:
1. **No fetched clip fits a waist-high box.** Climbing To Top needs a 1.60 m ledge (hands start at 1.35 and 1.56 m). Braced Hang To Crouch needs at least 1.38 m of wall. So the box is still the old box clip, cut 0.7 s before its end, then Crouch To Standing With Rifle. It ends standing with the rifle, no morph, but the first half is the old clip. A real fix needs a waist-high clip (Mixamo "Climbing" onto a low box, or a vault-up).
2. **Wall up: the left foot travels 23 cm inside Braced Hang To Crouch itself** as it arrives on the top. That is the clip's own motion, not a blend, and it is not locked.
3. **Wall down ends with his back to the wall, facing away, by a 135 degree turn in the air made in code.** The clip itself lands side-on. The turn has no clip of its own.
4. **Ledge 1.6 m: the left foot takes one 55 cm lifted step in the 0.35 s blend to the idle.** It does not slide, but it is a fast step.
5. Every change of clip plays both clips at 15% speed through the blend, so each chain is 0.15 to 0.6 s longer than the clips' sum.
6. After an exit he keeps the facing he ended with until the player moves, aims or turns the camera over 15 degrees. Before, he turned back to the camera at once.
7. Crouch: the 10% target is met only by the new measure (below). By the old shared meter the reading is still erratic. A clip set is not needed on these numbers; if the director still sees sliding, the set to fetch is Mixamo "Crouched Walking" with rifle in 8 directions (Rifle 8-Way Locomotion Pack: crouch walk).
8. Old settings no longer read by code are still declared (climbExitS, climbExitBoxS, climbWallFoot, climbCutBox, climbTopFrom, climbTopBlendS, climbBoxOnTop).

| exit | chain | time out | slide in blends, L / R | hips pop, cm a frame | ends |
|---|---|---|---|---|---|
| box, waist high | box clip -> Crouch To Standing With Rifle -> idle | 1.90 s | 0.1 / 0.3 cm | 2.8 | standing on the top, both feet on it |
| ledge 1.6 m (new stand) | Climbing To Top -> idle | 0.33 s | 0.1 / 1.2 cm | 2.0 | standing on the top |
| wall up | wall up -> Braced Hang To Crouch -> Crouch To Standing With Rifle -> idle | 3.17 s | 0.2 / 0.3 cm | 2.0 | standing on the top |
| wall down | wall down -> Braced Hang Drop (lands, turns 135 deg) -> idle | 2.28 s | 1.0 / 0.3 cm | 1.8 | on the ground, facing away, rifle 0 cm in the wall |
| climb down | climb down -> idle | 0.33 s | 2.9 / 0.3 cm | 1.4 | on the ground, turned -83 deg |
| free hang | free hang -> idle | 0.33 s | 0.5 / 0.3 cm | 1.5 | standing on the top |

How the feet are planted: at each change of clip the bearing foot is pinned to its world point by leg IK, and the other foot is pinned too or takes one lifted step (up, across, down) to where the next clip has it. The hips are carried on a straight line to where the next clip has them. On the box he stands up as far in from the edge as it takes for both feet, heels too, to be on the top.

Crouch. The old reading was erratic because of the meter, not the feet: the shared slide meter found only 5 to 110 stance frames out of 360 when crouched, since the crouch swings its feet low. The bench gate now also measures each foot by itself: a foot stands while it goes backward against the body, and its speed over the ground then is the slide.

| crouch, 1.95 m/s, 8 directions, 6 s each | worst | mean | directions over 10% |
|---|---|---|---|
| foot lock off (bare clips) | 18% | 15% | 8 of 8 |
| lock as set (rule x2, reach x1), run 1 | 4% | 3% | 0 of 8 |
| run 2 | 4% | 3% | 0 of 8 |
| run 3 | 4% | 3% | 0 of 8 |
| lock rule x2, reach x2.2 | 4% | 3% | 0 of 8 |
| lock rule x4, reach x2.2 | 15% | 5% | 1 of 8 |

So the present lock already holds the crouch under 10% in all 8, the same in 3 runs, and a stronger lock (wider rule) is worse. Nothing in the lock was changed; a new slider "crouchLockReach" exists and is left at 1. Limit of the measure: the frames in which a held foot is let go and catches up count as swing, not slide (14 to 30 frames over 0.5 m/s in 6 s are listed per row).

## ANIM-1i addition (crouch foot slide), gaps first

Bench only. Full gate PASSED (0 errors). Numbers: `anim1i_stance.txt` (each clip's planted-foot speed), `anim1i_crouch.txt` (8 directions at five crouch speeds, and with the foot lock off), crouch rows of `anim1_gate.txt`.

Gaps:
1. **Target not met: crouch slide is not under 10% in all 8 directions, and no crouch speed makes it so.** The slide is inside the crouch clips, not in the speed match. With the foot lock off and each clip at its own speed the bare feet slide 5% to 38% (right 5%, left 9%, the other six 17% to 38%). The foot lock hides it only when it catches.
2. **The reading is erratic.** The same setting reads 0% in one run and 18% to 34% in the next, in the same direction (forward right at 1.95 m/s: 9%, 7%, 34% in three runs). It depends on whether the foot lock catches that foot. So the table below is one run, not a stable figure.
3. The director's guess (crouch too fast) is not the cause. Slower crouch speeds (1.85, 1.74, 1.60, 1.45 m/s) read no better: each still has one to four directions over 10%.
4. What would meet the target: steadier crouch clips (another Mixamo crouch-walk set; the present 8 scuff at each foot change), or a stronger foot lock for crouch. Neither is done. Walking needs nothing: all 8 walk directions read 0% to 2%.

What was wrong and is fixed: the import under-read four crouch clips' own speed (it took a mean that the scuff frames drag down), so those clips played too fast. It now takes the median of the planted foot's speed.

| crouch direction | body speed before | clip's own speed, old reading | clip's own speed, new reading | slide before | slide after (one run) |
|---|---|---|---|---|---|
| forward | 1.74 | 1.84 | 2.04 | 10% | 9% |
| forward right | 1.74 | 1.73 | 2.01 | 9% | 7% |
| right | 1.74 | 2.00 | 2.02 | 0% | 0% |
| backward right | 1.74 | 1.81 | 1.95 | 12% | 19% |
| backward | 1.74 | 1.63 | 2.02 | 43% | 18% |
| backward left | 1.74 | 1.98 | 1.98 | 5% | 7% |
| left | 1.74 | 1.96 | 2.00 | 0% | 3% |
| forward left | 1.74 | 1.84 | 1.96 | 26% | 19% |

Now: the bench crouch speed is **1.95 m/s**, the slowest of the 8 clips' own speeds; the other seven play at x0.96 to x0.99. That is the speed that needs (almost) no rate change. It is 89% of the walk (2.18 m/s), so only a little slower than walking. Any slower speed is rate-matched per direction. Slider (bench): "crouch speed, m/s" (0.8 to 2.2), replacing "crouch: share of the walk speed". The import sets the default from the clips each build.

## ANIM-1i (one roll for every dodge; the way out of each climb), gaps first

Bench only. Full gate PASSED (0 errors), dodge gate PASSED, exit gate PASSED. Clips (outside git, shared notes folder): `anim1i_dodges.mp4` (forward from a stand, walk, run, left, right, back, forward-right), `anim1i_climb_exits.mp4` (the five climbs with their exits, game camera). Stills: `anim1_i_exit_sheet.png` (one row per climb, a still every 4 frames from the cut), `anim1_i_exit_<clip>_NN.png`, `anim1_i_dodge_stand_<direction>_N.png`. Numbers: `anim1i_dodge.txt`, `anim1i_climb_exits.txt`.

Gaps:
1. **The box climb cannot end standing on the top with this clip.** Its hips never rise (0.93 m over the ground from start to end). Its last pose is bent 66 deg over the box, both hands on the top, left toe on the top, right foot still on the ground 0.76 m below. The bench exit is a 0.7 s morph from that pose to standing on the box: hips rise 78 cm, the right foot lifts 75 cm, the left foot slides 113 cm. It reads as a morph, not a climb. Another clip is needed (see "Clips wanted").
2. **Feet slide across every exit.** The rifle idle stands 65 cm wide and staggered; no climb clip ends in that stance. Slide during the 0.4 s blend: free hang 31 / 12 cm, wall down 15 / 48 cm, climb down 48 / 35 cm. The hips do not slide (3 cm). No foot plant was added.
3. **Wall climb down has no landing clip.** The loop is cut with the lower toe on the ground (hips 0.81 m, both feet still on the wall 44 cm apart, hands at 1.3 and 1.8 m) and blended to the idle. He ends facing the wall with the rifle pointing into it. A step-off clip is wanted.
4. **Wall climb up tops out through the free hang clip** (begun 0.2 s in, blended 0.3 s). Hips pop across that change 2.2 cm a frame. The hands are matched by offset only (wall hand 1.96 m, free hang hands 2.30 m), not checked on a still.
5. Hips speed step ("pop") across the exits is 3.5 to 5.0 cm a frame; the hips change height by up to 11 cm in 0.4 s (climb down 1.01 m to the idle's 0.91 m).
6. From a run the dodge distances still differ (3.54 m forward and forward diagonals, 3.23 m the other five). Not changed: see the answer below.
7. `rollSideClips` 0 keeps Roll Left and its mirror in the controller but out of the pick (slider "side clips").
8. Exits are bench code (`MixPlayHost.ClimbOut`, `MixBody.ExitClimb`); the game has no climb yet. Note only: climbing walls becomes a real mechanic later and will cost stamina.

### Dodge

Every direction now plays the Running Dive Roll (state Roll F2, 1.50 s). The body turns to the dodge direction over 0.12 s, rolls, and eases back to the aim over 0.35 s. Sliders (roll): "side clips", "turn to the dodge direction, s", "turn back to the aim after, s".

| from a stand | before (4ec00c79) | after |
|---|---|---|
| distance, all 8 directions | 3.01 m, spread 0 cm | 3.01 m, spread 0 cm |
| clip | Roll L / Roll R on left / right (1.80 s), Roll F2 on the other six | Roll F2 on all 8 |
| left wrist off the fore-end | 56.2 cm on the right roll, up to 2.1 cm on the rest | up to 2.1 cm on all 8 |
| 0.6 s after | forward diagonals 45 deg off the aim; back rolls in a Turn clip | Idle, 0 deg off the aim, all 8 |

| from a run | before | after |
|---|---|---|
| forward, forward left, forward right | 3.54 m | 3.54 m |
| left, right, back, back diagonals | 3.23 m | 3.23 m |

**Answer: no, a diagonal roll does not travel less.** From a stand every direction is 3.01 m. The dive itself always moves 3.00 m. From a run the extra is the speed he carries into the dive: 3.48 m/s forward, 2.18 m/s sideways and backward (he cannot sprint that way). So forward diagonals go as far as forward, and it is sideways and backward that go 31 cm less.

### Climb exits

Each climb ends at a cut before the clip's still tail, then blends to the rifle idle. He ends standing where his hips are at the cut, on the surface under them, turned as the clip turned him; the turn-in-place brings him back to the aim. The hips are held on a straight line and the lower toe on the surface through the blend. Sliders (climb settings): blend length, box blend length, the three cuts, top-out start and blend, wall foot height, box ends on top or on the ground.

| clip | pose at the last frame | blends into | exit built | hips | feet slide L / R | pop |
|---|---|---|---|---|---|---|
| climb box (2.27 s) | bent 66 deg over the box, hands on the top, left toe on the top, right foot on the ground; turned -81 deg | rifle idle standing on the box | cut 0.30 s early + 0.70 s blend | 3 cm flat, +78 cm up | 113 / 44 cm | 5.0 |
| climb freehang (3.87 s) | standing upright on the ledge, hips 0.92 m, feet 60 cm apart, hands low at 0.84 m; turned +43 deg | rifle idle on the ledge | cut 0.05 s early + 0.40 s blend | 3 cm flat, -1 cm | 31 / 12 cm | 3.5 |
| climb wall up (2.00 s loop) | no end pose: mid-wall, hands 1.36 / 1.96 m, toes 0.74 / 0.10 m | free hang pull-up, then idle on the top | chained into climb freehang at 0.20 s over 0.30 s, then its exit | as free hang | 31 / 12 cm | 2.2 at the chain, 3.5 at the exit |
| climb wall down (2.00 s loop) | no end pose: on the wall | rifle idle at the wall's foot | cut 0.43 s before a cycle's end with the lower toe on the ground + 0.40 s blend | 3 cm flat, +9 cm | 15 / 48 cm | 4.0 |
| climb down (3.43 s) | standing upright on the ground, hips 1.01 m, feet 15 cm apart, hands out at 0.9 m; turned -83 deg | rifle idle on the ground | cut 0.45 s early + 0.40 s blend | 3 cm flat, -11 cm | 48 / 35 cm | 4.0 |

After every exit: state Idle, left wrist 0.0 cm off the fore-end, body back on the aim within 2 s.

### Clips wanted (Mixamo, names from memory: preview before download)

1. Box, waist high: a climb that ends standing on the top. Candidates: "Climbing" (the short ledge mantle that ends standing), or "Braced Hang To Crouch" followed by "Crouch To Stand". The present "climb box" would then be dropped.
2. Wall down: a step-off or drop from the wall to standing, such as "Braced Hang Drop" or "Hanging Drop" / "Hard Landing".
3. Wall up: a "Braced Hang To Crouch" would top out from the braced wall pose better than the free hang clip does.

## ANIM-1h (finger block stood on the far face), gaps first

Gaps:
1. **Done in code, not in Art's pose**: the first standing finger bone is turned about the rifle's line until it runs straight up the face (about 10 deg here). Sliders (left hand): "cup: fingers stood up the far face, share" (default 1), "cup: fingers leaned in, deg" (default 0).
2. Only the hand gate was rerun (PASSED); the full gate and clip are from ANIM-1g.
3. Bone numbers, not skin; skin contact judged on the front still only (no gap seen, no sink measured).
4. The thumb moved 0.1 cm out (0.6 cm off the near face) because the whole hand shifted 0.1 cm with the fold joint.

Numbers (standing aim, identical walking): finger bone x +2.8 at the fold and +2.8 at the end joint (y +3.5), so 0.5 cm off the far face (+2.3) along the lower 4.7 cm; Art's own 10 deg lean of the last segment brings it to 0.25 cm off at the top edge and x +2.1 at the tip (y +7.7). Still: `anim1_f_stand_aim_front.png`.

## ANIM-1g final (Art's Grip_L_cup v2 wired; forward dodge always the Running Dive Roll, faster), gaps first

Bench only. Full gate PASSED (0 errors), hand gate PASSED. Clip of the rolls (outside git): `anim1g_rolls.mp4` in the shared notes folder, order: forward from a stand, from a walk, from a run, left, right.

Gaps:
1. **The hand is turned 16.5 deg, not 0, to be square.** My hand frame points between the index root and the thumb root, about 16.5 deg off the arm axis Art squared the box to. At 0 Art's flat thumb ran 2.3 cm into the handguard; at 16.5 the thumb runs exactly along the near face (x drift 0.0 cm over 8.3 cm).
2. **A thin air gap on the far face at mid-height** in the front still: the finger bone stands 0.6 cm outside the far face at the fold and 1.3 cm at the tip (it leans out about 4 deg here; Art's still leans in 10). The thumb bone is 0.5 cm off the near face, so the thumb skin touches or sinks slightly.
3. **Fingers stand straight up, 2.7 cm past the top** (tip y +7.7 over a 5.0 cm side), as the director accepted. No bend over the top.
4. **Thumb tip reaches 1.9 cm up the near face** (38 % of the height); Art measured 2.7 cm (53 %). It is at "about mid-height" but lower than Art's still.
5. **Dodge from a stand: MoveAct only dives with a direction key held**, so "from a stand" means W + Left Ctrl pressed together at 0 m/s. Ctrl alone with no direction does nothing (game rule, not changed).
6. **Start from a stand** (stills `anim1_40_roll_from_stand_0..9.png`, every 3 frames): the body drops to a crouch-lunge in the first 6 frames (0.1 s), then dives. There is no run-up step; it reads as a lunge off the back foot, no pop seen on stills. Not judged in motion by a person.
7. **1.4x playback**: forward roll busy 1.50 s. On the frames it reads as a quick roll, not obviously fast-forward; the get-up (0.37 s) is the part most likely to look rushed. Side rolls at the same 1.4x last 1.80 s.
8. Right roll: the left wrist leaves the fore-end by up to 56 cm (mirrored left clip), unchanged from ANIM-1d.
9. My code thumb turn (first ANIM-1g) is off by default (share 0); the slider stays.

Hand numbers (standing aim; identical walking): fold joint x +2.9 (far face +2.3), palm bones 1.2 cm under the bottom face, palm middle x -1.3, finger tip x +3.6 y +7.7, thumb joints x -5.5 / -2.8 / -3.2, tip x -2.8 y +1.9, 0.0 cm of thumb bone inside the handguard. Handguard unchanged (4.6 x 5.0). Stills: `anim1_f_stand_aim_{front,near,far,below}.png`, also `walk_aim`, `stand_ready`, `walk_ready`. Compare with Art's `review/Grip_L_cup_v2_front_vs_drawing.png` and `review/Grip_L_cup_v2_near_side_vs_drawing.png`.

Settings now: `cupYaw` 16.5, `cupFoldOut` 0.006, `cupThumb` 0, pose file = Art's v2 from main ec24410a.

Dodge:
- Forward dodge always plays the Running Dive Roll (stand, walk, run, and backward). The standing Dive Roll is off the auto pick; it is value 1 on the forward-clip slider.
- Default playback 1.4: Running Dive Roll 2.07 s -> busy 1.50 s (dash 1.11 s + up 0.37 s). Distance: 3.01 m from a stand, 3.23 m from a walk, 3.54 m from a run.
- Sliders, group "roll", exact labels:
  - "forward clip: 0 auto (running dive), 1 dive, 2 running dive, 3 stand to roll, 4 sprint roll": which clip; changes length only through the clip's own length (2.37 / 2.07 / 2.37 / 1.17 s), not distance.
  - "timing: 1 the clip's own, 0 the game's dive": at 1 the roll lasts clip length / playback; at 0 it lasts the game's 0.45 + 0.80 s whatever the clip. Distance unchanged.
  - **"playback (own timing)"** (0.6 to 2.0, default 1.4): the speed slider. Length = clip length / this. Distance unchanged. Live while playing: read at the start of each roll.
  - "travels during this share of the clip": how much of the roll's time the body is moving; the rest is the get-up. Total length and distance unchanged.
  - "left hand kept on the fore-end": hand only.
- Distance is the game's dive (3.0 m asked, `MoveAct` settings) plus carried speed; no roll slider changes it.

## ANIM-1g first part (the cup's thumb closed onto the near face in code; superseded by Art's v2 above), gaps first

Gaps:
1. **The thumb tip stands 3.7 cm above the top of the handguard** (y +8.7, top at +5.0). The thumb is 7.8 cm long from its second joint and the handguard is 5 cm tall, so a thumb lying straight up the face overshoots; Art's pose had it leaning out instead. Laying it forward along the side would lower it; not done.
2. **Turning the base alone could not do it**: Art's thumb bends outward after its second joint, so with the base turned the second joint reached the face while the tip was still 6.3 cm out. The two joints after the base are therefore also turned in code (slider to switch that off); this straightens Art's bend at those joints.
3. Standing and walking forward only, on stills.

Result: thumb tip 0.9 cm off the near face (was 7.4), nearest thumb bone 0.9 cm off it, 0.0 cm inside the handguard (the hand gate fails if any thumb bone is past the face). Rest of the hand as in ANIM-1f.

Stills: `anim1_f_stand_aim_front.png`, `anim1_f_stand_aim_near.png` (and `walk_aim`). Numbers: `anim1f_hand_gate.txt`. Sliders (left hand): thumb closed share, end joints also turned, tip off the face.

## ANIM-1f (left hand: a U cup under the handguard, Art's Grip_L_cup), gaps first

Bench only. Art's `Grip_L_cup` (main 837f5e12) replaces `Grip_L_foreend` for the rifle; the pose is used unchanged.

Gaps:
1. **The thumb stands away from the near face.** Its tip is 7.4 cm out from the near face (x -9.7, face at -2.3), level with the top of the handguard (4.9 of 5.0 cm). It is on the near side and points up, but it leans out like in Art's front still, more than there. Closing it onto the face is a pose change (Art's), or I turn the thumb base in code as in ANIM-1d; not done, the pose is Art's.
2. **The palm middle is 0.8 cm to the near side of the handguard's middle**, not exactly under it: the fold joint must stay outside the far face (x +3.4, face +2.3) or the fingers sink into the handguard. The wrist is 6.8 cm out on the near side.
3. The finger tip hooks over the top (0.8 cm above the top face, 1.6 cm in from the far face): the hook Art and the Lead accepted.
4. Elbow: now swung fully under the line shoulder-wrist (share 1.0, straight down). Aiming it hangs 24 cm under the handguard and 15-19 cm to the near side; it cannot be directly under the gun without the upper arm crossing the chest.
5. Judged on stills, standing and walking forward only; not looked at in strafes, crouch, aim up/down or the rolls. Numbers are bone positions, not skin.

Placement (as ordered): palm flat up (0 deg off the rifle's up, standing and walking); bottom face of the handguard on the palm (palm bones 1.2 cm under it); the handguard turned 20 deg across the hand, as Art fitted; wrist 0.0 cm off its place over 2 s of walking.

Numbers: `anim1f_hand_gate.txt` (GATE PASSED, 0 errors). Stills, square on to the rifle: `anim1_f_stand_aim_{near,far,below,front}.png`, `anim1_f_walk_aim_{...}.png`, also `stand_ready`, `walk_ready`, and `anim1_f_stand_aim_body*.png`. The front still (down the barrel) is the one to hold against Art's `Grip_L_cup_front.png`.

Sliders (group "left hand"): cup on/off (off = ANIM-1d's place), fold joint outside the far face, palm under the bottom face, handguard turned across the hand, elbow share.

## ANIM-1e (climbing with the rifle in the right hand), gaps first

Bench only: key **B** steps through the five climb clips, each on its own grey stand; Home stops. The game's Space climb (`MoveAct`) is not changed and does not use these clips yet.

**Is this hard? With a fixed offset alone: it does not come clean. With the rifle placed by the surface: clean on the wall and ledge, small body touches left.**

Gaps:
1. **A fixed hand offset alone is not clean** (row B below): the gun is inside the wall or ledge for 74-91% of the frames in four of the five clips, up to 46-78 cm. The clips' right hand turns too much during a climb for one offset to keep a 90 cm rifle out of the surface.
2. **Clean needs the surface** (row D, the bench default): within 45 cm of the surface the rifle turns flat onto it under the palm, the hand is raised off the surface by the gun's thickness (2.7-8.2 cm, arm IK), and anything still inside is pushed out. Result: **0 frames through the wall or ledge in all five clips**, rifle never more than 0.2 cm off the palm. On the bench the surface comes from a table per clip; in the game it must come from the climb's own ray (wall point + normal). That is game work, not done.
3. **Body touches that remain** (row D): Freehang 29 of 218 frames, up to 6.8 cm into the head, as he pulls his chest over the ledge (the rifle lies on the ledge top beside his face, still `anim1_e_climb_freehang_surface_*`). Climbing Down 30 of 192 frames, 5.6 cm into the right thigh, while he crouches before the hand goes down; that is the normal carry in a crouch, the same with no climb code. Walls: 1 frame, 2-3 cm, left forearm crossing.
4. **The fingers are not posed for it.** The right hand keeps the pistol-grip finger pose on top of the rifle; a flat hand pressing the gun down needs a pose from Art.
5. **None of the five clips is the game's Space climb** (a pull-up of at most 1.1 m in 1.0 s). "Climbing" (box) ends half-mounted, one knee on a 0.8 m top, and never stands up. "Freehang Climb" starts hanging from a 2.4 m ledge (3.9 s). "Climbing Up/Down Wall" are hand-over-hand loops, 1.25 m a cycle. "Climbing Down" steps down off a 0.63 m box. Using them in the game needs a decision on which climb is which, and MoveAct timing; not mine to change.
6. Measured with boxes on the rifle and capsules on the bones against a flat block, not the real meshes; 0.5 cm counts as through. The close "hand" stills are badly framed on the wall clips (the camera sits inside the block's shadow side); the two side stills are the ones to judge.
7. The rifle's lie was picked by a sweep (12 lies, fewest bad frames): barrel along the fingers, rifle shifted 25 cm back so the hand lies on the handguard. Other lies are on the sliders.

Per clip (60 frames a second; A = usual grip, B = flat under the palm by offset alone, D = placed by the surface):

| clip | frames | A through surface | B through surface | D through surface | D through body |
|---|---|---|---|---|---|
| Climbing (box) | 123 | 89, to 39.1 cm | 91, to 45.7 cm | 0 | 0 |
| Freehang Climb | 218 | 140, to 6.0 cm | 165, to 6.0 cm | 0 | 29, to 6.8 cm (head) |
| Climbing Up Wall (1 cycle) | 108 | 101, to 64.9 cm | 98, to 77.5 cm | 0 | 1, 2.1 cm (left forearm) |
| Climbing Down Wall (1 cycle) | 108 | 101, to 66.0 cm | 98, to 75.7 cm | 0 | 1, 2.8 cm (left forearm) |
| Climbing Down (off a box) | 192 | 7, to 17.8 cm | 7, to 19.5 cm | 0 | 30, to 5.6 cm (right thigh) |

Done as ordered: the rifle stays in the right hand; the left hand leaves the fore-end and climbs bare (IK weight 0, wrist 71 cm from it); aim and fire are locked for the climb (aim weight 0.000); after the climb the left hand is back on the fore-end (0.0 cm off, palm 0 deg off). No sling.

How it looks: on the walls it reads well, the gun lies flat on the wall under the hand and moves with it. On the box top it lies flat on the top under the pushing hand. On the freehang it is flat on the ledge top but long, next to his head as he comes over. My view: workable in the hand; the fallback (rifle on the back) is not needed for wall or ledge contact, but Art's flat-hand pose and the game-side surface ray are needed before it is shown as final.

Numbers: `anim1e_climb_gate.txt` (GATE PASSED, 0 errors), clip tracks `anim1e_climb_tracks.txt`. Stills at the worst frame of each clip: `anim1_e_<clip>_surface_{right,left,hand}.png` (row D) and `anim1_e_<clip>_offset_{right,left,hand}.png` (row B); `anim1_e_after_climb_hands.png`. Sliders: group "climb" (9).

## ANIM-1d item 4 (the dodge is a real roll), gaps first

Bench only. `MoveAct.cs` is not edited: it still starts the dive, moves the capsule and takes the stamina; `MixBody` plays a roll clip, takes out MoveAct's 85-degree tip, and (bench default) stretches the dive's timing on its own MoveAct instance for the length of the roll, then puts it back.

Gaps:
1. **The roll is about twice as long as the current dodge.** Current dodge: 3.0 m in 0.45 s, then 0.80 s down = 1.25 s. The clips at their own speed: Dive Roll 2.37 s, Running Dive Roll 2.07 s, Roll Left 2.50 s. Bench default is the clip's own timing (travel over the first 75%, get up on the spot in the last 25%). Slider "roll > timing" = 0 gives the game's 0.45 + 0.80 s with the clip squeezed to x1.89 (stills `anim1_39_roll_game_timing_*`): it reads as a fast-forward. This is a game-feel choice for the director: long real roll, or short dodge. Playback slider 0.6..1.6 is there to try the middle.
2. **Distance is the same as the current dodge**, because the same code moves the body: 3.23 m from a walk, 3.54 m from a run (asked 3.00; the rest is carried speed). The clips' own travel was 3.65 m (Dive Roll), 4.40 m (Running Dive Roll), 1.22 m (Roll Left, a roll over the shoulder nearly on the spot). So forward rolls cover 12-20% less ground than the clip was made for (not seen: no planted feet in a roll), and the side roll is dragged 3.2 m over the ground while the clip rolls once: it slides. A side dodge wants about 1.2-1.5 m, or a longer side-roll clip.
3. **Roll right (Roll Left mirrored) holds the rifle badly.** The rifle rides the right hand, which in the mirror does the left hand's motion: the gun swings up one-handed over the body. The left hand lets go for this roll (it could not reach: 58 cm). Needs a real right-roll rifle clip, or the rifle moved to the left hand for the roll.
4. No backward roll clip: a dive backward turns him round and rolls forward along the dive (he ends facing away from the aim, then turns back).
5. With the game's timing the main game would also need `diveS`/`getUpS` raised to show the full roll; that is MoveAct's (not mine), not changed.
6. Not checked on slopes or stairs; feet IK is off for the roll.

Picks (what reads best):
- forward, standing or walking: **Dive Roll** (rifle clip; left wrist stays within 1.4 cm of the fore-end).
- forward, running or sprinting (over 2.8 m/s): **Running Dive Roll** (rifle clip; wrist within 4.4 cm).
- left: **Roll Left**; right: Roll Left mirrored (gap 3).
- Not used, on the slider to look at: Stand To Roll and Sprinting Forward Roll are bare-hand clips (hands 52-54 cm apart, the rifle cannot be held two-handed); Sprinting Forward Roll is the only short one (1.17 s) and would fit the game's 1.25 s dodge best if Art gave it a rifle hold.

Numbers (gate, `anim1_gate.txt` lines "roll ..."): all 8 rolls began, body kept upright by the code, dive timing put back after each, 0 errors, GATE PASSED.

Stills: `anim1_33_roll_forward_*`, `34_roll_forward_run_*`, `35_roll_left_*`, `36_roll_right_*`, `37_roll_stand_to_roll_*`, `38_roll_sprint_roll_*`, `39_roll_game_timing_*`. Clip (not in git): `anim1d4_motion.mp4` in the notes folder, rolls from 34.7 s.

Sliders (group "roll"): forward clip 0 auto / 1-4, timing own or game's, playback, travel share, left hand on the fore-end.

### ANIM-2 sets: import check only (not wired, not committed)

`anim2_import_check.txt`: 117 FBX (Action_Adventure_22: 23, Farming_25: 26, Male_Locomotion_10: 11, Melee_Axe_47: 48, Singles_14/climb: 5, Singles_14/pickup: 4) imported as Humanoid on the clip rig's avatar: **117 ok, 0 broken, 0 without a take**. Not checked: how each looks on the body (only that it imports clean). The throw-away copy is deleted; `MixImport.ImportCheckAndQuit` stays for re-runs.

## ANIM-1d (director's bench verdict: left hand, aim, fast spin), gaps first

Gaps:

1. **Left hand: the fingers reach over the top of the handguard.** Art's `Grip_L_foreend` pose fits palm-up and is used unchanged, but its fingers are long for a 4.6 cm handguard: the fingertip ends 2 cm above the top (still `02_hands_far_side`). The thumb in Art's pose is straight; I only turn it at its base to lie on the near side, and its tip also stands above the top edge (`02_hands_close`). A tighter wrap and a bent thumb need a new finger pose from Art; I made none.
2. **The gun lags the crosshair in a fast spin.** At 800 deg/s (360 in 0.45 s), aiming, standing: up to 92 deg behind, back on the aim 0.18 s after the spin stops. A 200 deg flick: 40 deg behind, back in 0.08 s. Walking: 47 deg, 0.10 s. That is the body's turn limit (540 deg/s, slider "body turns to the aim"); at camera speeds under 540 deg/s there is no lag.
3. **In a fast spin the feet slide round**: the hips are pulled at up to 540 deg/s while one 90-degree turn-step clip plays, so the feet do not step that fast. Stepping that matches a 360 spin needs faster turn clips or a foot pivot; not done.
4. **RMB up is the Mixamo rifle idle, not a muzzle-down low-ready.** The rifle is level at chest height (`30_rmb_up_side`). With RMB up the torso no longer follows the camera at all (no pitch, no twist); the body still faces the camera's way when it walks (8-way strafe as before) and squares up by a turn step when standing. I kept the fixed 85% pose correction from ANIM-1c (rifle 3 deg left of the body's front); it does not depend on the camera.
5. **Aim lock-in measured 0.15 s** (9 frames) for the 0.12 s slider: the key is read one frame before the body, and the last frame lands past the mark.
6. Judged from stills, clip frames and numbers; nobody has played it at the keys.
7. The dodge is untouched (as ordered).

Done:

- **Left hand**: a socket under the handguard on the proxy rifle. The hand is turned palm-up (palm normal 0 deg off the rifle's up), fingers across and 35 deg toward the muzzle, first knuckle just past the far side so the fingers wrap up it, thumb on the near side, elbow swung under the gun. No finger joint is inside a box. 7 sliders in a "left hand" group; "palm up under the handguard" 0 gives the old hold back.
- **Aim**: RMB up: aim weight 0.000, aim layer 0.000, spine pitch 0.0 with the camera pitched 21 deg up. RMB down: full in 0.15 s. RMB up again: exactly 0.
- **Spin**: the hips-to-aim angle is kept whole (never wrapped through the back). Spine twist capped at 70 deg (slider), body yaw limited to 540 deg/s (slider), the body always goes the same way round as the camera. Five spins in the gate (360 right, 360 left, 200 right, walking 360, not aiming 360): 0 sign flips, twist never over 70, body turned the same angle as the camera each time.
- Stills: `02_hands_close`, `02_hands_far_side`, `02_hands_below`, `01_ready_hands_near`, `01_ready_hands_far_side`, `30_rmb_up(_side)`, `30_rmb_down(_side)`, `31_spin_0..9` (aiming, from above), `32_spin_relaxed_0..9`. Clip marks in `anim1_clip.txt` (the fast spin is at 29.8 s).
- Gate: passed, 0 errors; walk and run slide unchanged (0-2%).

## ANIM-1c (Lead's six items), gaps first

Gaps:

1. **Crouch backward is still 44% slide, crouch forward-left 28%** (target about 20%). The other crouch rows are 0-12%. The lock holds 60-67% of the crouch foot-frames, but these two clips drag the foot while the meter counts it as down. A wider crouch rule (slider "lock: crouch rule this many times wider", 2) helped forward-right (14 -> 9) and made backward a little worse (39 -> 44). Crouch is bench-only, so I stopped there.
2. **The right thumb stands off the rifle.** It is now exactly on Art's angles (25/35/35), but with the box rifle it points out to the left behind the receiver instead of lying on the grip (still `02_hands_close`). That is a fit between Art's pose and the proxy rifle; I did not change Art's pose.
3. **Stairs: the trailing foot does not reach its step.** The leading foot stands on its step (0.1 cm over it at best); the trailing toe is up to 10 cm over its own step because the hips only drop 12 cm (at 25 cm the body looked like kneeling, still from that try not kept). Going up it reads as pushing off. Going down the stair is not checked.
4. **The foot lock is judged by numbers and the clip, not by a person at the keys.** 0% slide means the held foot is pinned; watch the clip for popping when a foot lets go (blend-out 0.12 s) and for knees snapping at the lock's edge.
5. **The clip is 36 s, not 20-30**, and the game camera cuts the feet at the bottom edge in some walk shots (camera untouched).
6. **The dropped rifle is a scripted fall**, not physics: it falls from the hand, tips onto its side and lies on the ground 3 cm up, about 0.45 m from the body. It does not bounce, slide on a slope or get pushed by the body. It comes back to the hand on revive.
7. **Not aiming, the rifle still points 3 degrees left of the camera** (was 16). The spine takes out 85% of the pose's 16 degrees (slider "not aiming: spine turn..."; 1.0 = fully along the view).
8. Snow sink, lean and stride warp are not ported (as ordered).

Done:

- **Foot lock** (ported rule from the old BodyRig: a toe that is low and slow stays where it came down until it lifts, speeds up or is pulled 25 cm). In `MixBody.LateUpdate`, on the bones, before the spine and the rifle. Slide now: walk 8 ways 0-2%, run forward 0%, sprint 0%. Off while dead, climbing/diving, falling.
- **Ground under each foot**: height map plus a ray for boxes (the stair, the deck). The foot goes up onto its step, the hips drop up to 12 cm, the sole tilts to a slope. 20 degree ramp: lower toe 1.3-5.1 cm over the slope. It ported with the lock in well under the hour.
- **Thumbs set on the bones** from Art's pose files (right 25/35/35 = Art's). The left thumb is turned to lie up the side of the fore-end (still `02_hands_close`).
- **Death**: the rifle leaves the hand in all six deaths (gate lines "death N: rifle dropped").
- **Clip**: `MixPlayTools.Clip` records the game camera at 60 fps; marks in `anim1_clip.txt` (idle 0 s, walk 8 ways 1.5 s, run 13 s, aim up/down 16 s, strafe aiming 19 s, turn in place 23 s, stair + deck + fall 30 s). The mp4 is outside git.
- 11 new sliders in a "feet" group, 3 more for thumbs and the rest aim (44 in all).

The gaps 1, 7 and the thumb part of 9 in the list below are from before ANIM-1c and are answered above.

## Gaps first (ANIM-1 and 1b)

1. **Foot slide at a walk is 9-19%, not under 10%** (forward 15, backward 18; rows differ by about 3 points between runs, and the sideways rows have few planted frames). The feet's speed matches the body's (drift along the way is mostly under 0.1 m/s). What is left is the toe rolling and pivoting while the foot is down. The same clip at its own speed with no blend reads 12% on the same meter, so this is the clips' floor without a foot lock. A foot lock (the old BodyRig has one) is the fix; it is not ported.
2. **Run is a blend, not the run clip.** The game runs at 3.5 m/s. The clips walk at 1.9 and run at 4.7. So the game's run is about 65% run clip + 35% walk clip, playback x1.07. Slide there is 7-12%. It needs the director's eye in motion; stills cannot judge it.
3. **The game only runs forward** (forward, forward-left, forward-right). Shift while strafing or backing stays at walk speed (2.18). That is the game's move rule, not the animation. The run strafe and run backward clips are in the controller but no game speed reaches them.
4. **Sprint clips are never reached at game speeds** (they cover 6.3-7.1 m/s). The bench slider "run speed" shows them; at 5.6 m/s slide is 4-9%.
5. **Crouch is bench-only** (key C): the game has no crouch, and the capsule stays full height. Crouch slide is poor going forward and backward (18-57%), fair sideways (8-13%). The crouch walk clips have a long shuffling contact; they need the foot lock most.
6. **No jump in the game** (director 12-20). Jump up / loop / land are wired: the loop and the landing play on a real fall (walking off the 2 m deck: seen). The jump-up clip only plays from the bench's hop (key J), which lifts the body, not the capsule.
7. **No foot IK on steps, slopes or snow yet.** On the 0.2 m stair the feet go into the steps (still 21). The old body's ground IK, snow sink, lean and stride warp are not ported.
8. **The climb and the dive still only tip the body** (the game's MoveAct, as before). The climb works with this body (1.0 m ledge: climbed). Climb and dive clips are out of scope.
9. **Rifle and hands (after Art's grip poses).** The rifle keeps its line through both palms but moved 5.8 cm so the pistol grip stands in the closed right fist. The left wrist's place moved 4.8 cm and turned 27 degrees from the clip's own hand, so the fore-end lies in the cupped fingers; no finger joint is inside a rifle box, and the wrist is 0.0 cm off its place in every pose measured. Still wrong: the left thumb sticks out forward under the fore-end; the thumbs do not reach Art's angles (see 11); the palms are 0.26 m apart, so the left hand is just ahead of the magazine; in the deaths the rifle stays in the hand and goes through the body or the ground.
10. **The aiming pose stands bladed**: the rifle's line is 16 degrees left of the body's front. The spine turns it onto the aim while aiming (slider "aiming: spine turn onto the aim"). Not aiming, the rifle points a little left of the camera.
11. **Bones and avatars.** The zoned body has 41 rig bones; 34 map to Humanoid (no Spine2 / upper chest, so the aim pitch is on two spine bones; the 7 unmapped are end bones). Thumb and index chains map (12 bones), so the hand layers are Humanoid. Index angles land exactly on Art's (right 62/88/62, left 70/70/35, relaxed 14/20/14). Thumbs do not (right 26/11/8 against Art's 25/35/35): Humanoid gives the two outer thumb joints one axis each. Driving the thumb bones directly would fix it; not done. **The zoned file has an `Armature` node above the Hips; the Mixamo clips and Art's hand-pose files do not, so Unity refuses to copy the zoned avatar onto them.** The clips and hand poses copy the avatar of Mixamo's T-pose file (`Mannequin_v03.fbx`, kept for that; its mesh is unused) and reach the zoned body by Humanoid retargeting (same bones and lengths).
12. **Turn in place is a code turn with the clip's feet**: the clip's own rotation is dropped and the code turns the body over 75% of the clip. The feet shuffle a little against the ground during the turn.
13. **Sprint keeps the left hand on the rifle by IK.** If the sprint clips are a one-hand carry this will look stiff; the slider "left hand held on the fore-end" shows the clip's own arm.
14. Stills are rendered from the game camera in batch (no window), so the bench's readout box is not in them.

## Added after the first commit (Lead, from Art's test)

- **Body = Art's zoned mesh** `Mannequin_v03_zoned.fbx` (15 skinned zone meshes, 870 tris), copied from main fd8107a9 into `Art/Characters/Mannequin_v03/`. All zones visible. The prefab is a variant of it, so a garment can hide a zone by turning that renderer off.
- **Hand layers**: two layers, each masked to one hand's fingers and thumb, each a blend from Art's relaxed pose to the grip (`Grip_R_pistolgrip`, `Grip_L_foreend`), copied into `HandPoses/`. Right hand grips while it holds the rifle; left while it is held on the fore-end; both relax with no rifle (key G). Sliders: "finger poses" (0 shows the clip's open hand), "fingers close / open in", "left hand lower under the fore-end".
- **Fit**: the poses are not changed. The build measures the hollow of each closed hand and moves the rifle (right) and the left wrist's place and turn (left) to it. Stills: `02_hands_close`, `02_hands_below`, `02_hands_close_clip_only` (before), `02_hands_no_rifle`.
- Housekeeping: while copying Art's files I removed this worktree's `ArtSource/` folder by mistake and restored it from the commit (as LFS pointer files, not downloaded). Nothing of it is in my commits.

## What was built

- **Import**: `Assets/_Survival/Art/Characters/Mannequin_v03/` (body + 49 clips in `Clips/`). All 49 import as Humanoid on the body's avatar.
- **Humanoid, not Generic. Why**: in-place playback from the clip's own root, named bones for IK and aim, a body-part mask for the upper-body aim layer, and the 15-zone mesh (or a body with other proportions) takes the same clips. The prefab is a variant of the FBX, and the code reads bones by Humanoid name only, so a new mesh on the same skeleton drops in.
- **In place, not root motion. Why**: the game's walker owns the movement (snow, slope, stamina rules). Every clip plays in place; the code matches the stride to the walker's real velocity. Loop: idles, walks, runs, sprints, jump loop (37 clips). Turns: the clip's rotation is dropped (code turns). Jumps: height from the feet (code lifts).
- **Controller** `Anim/Mix/Mannequin_v03.controller`: Idle (idle / idle aiming), Move (walk / run / sprint 8-way trees under a gait blend), CrouchIdle, CrouchMove 8-way, 4 turns, JumpUp / Fall / Land, 6 deaths; layer 2 = upper-body aiming pose. States are cross-faded from code (`MixBody`); there is no transition web.
- **Driver** `Anim/Mix/MixBody.cs`: reads the walker's real velocity. Gait = the blend whose feet cover that speed; playback rate takes up the rest (walk clip alone up to x1.2). The body faces the aim, so the 8-way blend strafes. Standing, the spine twists up to 55 degrees, then a turn step. Spine and chest pitch with the camera (aim up +37, down -34 degrees measured on the rifle). Left hand by two-bone IK.
- **Bench** scene `Anim/Mix/Scenes/Survival_AnimMix.unity`, by the playground standard: the game's walker, move rules (MoveRig), camera and CAM-CLIP. Flat firm ground, ramps 10 / 20 / 30 degrees, a 0.2 m stair to a 2 m deck, ledges 0.5 / 1.0 m. 32 live sliders (backquote), Save preset.
- **Keys**: WASD, Shift, mouse; RMB aim (V keeps it); C crouch; J hop; K die / up; F facing mode; T turn steps; G rifle; Space climb; Tab readout (shows live foot slide); Home.
- **Rebuild**: menu `Survival/ANIM-1 build` (import settings, speeds, controller, prefab), `Survival/ANIM-1 bench scene`. Gate: `-executeMethod GE.Survival.AnimMix.EditorTools.MixPlayTools.Gate`.

## Numbers

Batch compile: 0 errors. Gate: passed, 0 errors. Full tables: `anim1_gate.txt` (slide, all rows) and `anim1_import.txt` (bone map, every clip's speed).

| Row (game speeds) | Speed m/s | Slide % |
|---|---|---|
| walk, 8 directions | 2.18 | 9-19 (forward 15, backward 18) |
| run forward / fwd-right / fwd-left | 3.48 | 10 / 8 / 11 |
| reference: walk clip at its own speed | 1.91 | 12 |
| reference: run clip at its own speed | 4.74 | 10 |
| sprint forward (bench speed 5.6) | 5.60 | 4-9 |
| crouch, 8 directions (bench) | 1.74 | 8-13 sideways, 18-57 forward / backward |

## Stills (`reports/anim/anim1/`, game camera unless `_side` / `_front`)

Idle aiming `02`, aim up `03`, aim down `04`, strafe `05` `08` `09`, run forward `06`, walk backward `07`, sprint `10`, crouch `11`-`14`, walk aiming `15`, turn in place `16`, jump `17` `18`, fall `19` `20`, stairs `21`, slope `22`, deaths `23`, climb `24`. No video was made.

## Not done (as asked)

Reload, recoil, hit reactions, climb, carry, build, the zone system, deleting old animation. The main game still uses the old body: that swap is ANIM-2.
