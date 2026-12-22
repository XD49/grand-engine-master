# ANIM-2: climbing real ground, the playground he can walk

Gate file: `anim2_gate.txt` (150 blocks, 17 real-shape places, 3 rocks, slope lanes, 72 cut / let-go passes). 0 errors logged. Gate is RED on 50 lines. Bench exit gate after the body edits: same four ANIM-1q reds, nothing new.

## Gaps first

1. **Hang-and-drop from 1.8 m and up loses him.** The block he hangs from hides him from the follow camera. Camera jumps about 1 m in a frame and he is out of the picture 0.8-1.5 s. This is a Core camera question (no Core edits by me).
2. **No clip turns him round on the edge.** Going down over 1.3 m is a 0.6 s blend into the braced hang. It looks rough (sheet `anim2_down_2p2.png`). A "stand to hang" clip is needed.
3. **Hands 10-23 cm off on tilted tops.** Tops tilted away or sideways by 20-30 degrees: 20 of 150 blocks over the 10 cm limit. Worst are sideways 30 degrees (19-23 cm). Level tops and tops tilted toward him are inside the limit.
4. **Hands on the rocks 11-20 cm off, one place 90 cm.** The rocks are narrower and bumpier than the clips' block. Waist rock right side reads a 58 degree face, starts the 1.6 m climb and ends 0.65 m up: wrong climb for that face.
5. **Two climbs on generated land slide after the hand-back** (6 cm and 62 cm). The crest there falls away behind; he lands on ground the walker does not hold him on.
6. **Stair model from its side: a hand 75 cm off.** The hand looks for a top where the step is cut away.
7. **Three places read a hand 90 cm off** (land 1.80 m, hull 1.82 m and 3.19 m). I have not looked at these frames; it may be a real miss or the measure.
8. **Hips drop about 21 cm at the first frame of the taller climbs.** That is the body following the real ground when the clip's floor is higher. Not eye-checked as good or bad.
9. **Crawl run speed logged 0.52 m/s** looks too low for the clip. Foot slide on the slope is not measured yet.
10. Not eye-checked by a person. I looked at sheets only.

## What works

- One key, no bench placement. Casts find the wall, crest, height, top slope, depth, headroom. Band by height: box under 1.0 m, to top under 1.9, free hang under 2.6, wall climb to 3.2. Heights between are made up by moving the body and hand targets.
- All 150 ladder blocks start and end on top. Slide after hand-back 0.0 cm on all of them. Real camera 3.3-6.5 cm a frame on every up-climb, never out of the picture.
- Built wall and floor 1, 2, 3 levels: hands 1.1-3.9 cm. Crash hull 1.0-2.6 m: four of six inside the limit.
- 72 cut and let-go passes on blocks, built pieces, rocks, land and hull: all end on the ground, none inside a shape.
- Refusals are clean: too thin, too high (3.2 m), steep slope, nothing.
- Going down: 0.6-1.2 m by the climb down (clean), 1.4-3.0 m hang and drop, 3.2 m refused.

## Rocks (LD, 70ec6ef08) in the three slots

- Turned half round in the slot: as imported the steep face looks to +Z.
- Waist: climbed from all four sides.
- 1.6 m rock: front and right side refused "too thin" (the crest is a ridge under 0.4 m deep there); left side and back climbed.
- Tall: front climbed 2.80 m by the wall climb onto a 37 degree top (sheet `anim2_rock_Tall_front.png`); back refused as "steep slope" (the 45 degree back is hands ground, walked not climbed); one side refused "too thin".
- Side faces 58-73 degrees: the finder calls them walls and starts a climb. The clips are made for 90 degrees, so hands and body sit off the face there. A laid-back face needs its own handling.

## Hands band (42-50 degrees)

- Real crawl clips drive it now; the "hands pose missing" flag is off.
- Blend, not switch: comes in over the last 6 degrees before 42 (live setting). 40 degrees = 67 %, 45 = 100 %. Body tilted to the slope, hands and feet corrected to the ground, rifle on his back.
- My pick: **crawl run**. It reads as a scramble with feet pushing. Hands-and-knees lays the shins flat on a 45 degree rock and reads as sliding. Sheets `anim2_lane_45_run.png`, `anim2_lane_45_knees.png`.
- 50 and 55 degrees refused by the move rules, as set.
- Top-out into the hands pose: the layer takes over after the hand-back; there is no special clip.

## Snow rule

Feet stand on the firm support the walker uses. Hands go to the firm surface under the snow, sunk at most 0.25 m (live setting).

## Generated land patch (48 m, seed 1)

Walk 87 %, hands 8 %, refused 5 %. The finder found a ledge at 5 of 2920 places. Generated terrain has almost no near-vertical faces.

## Cannot climb yet

- Over 3.2 m. Tops under 0.4 m deep. Faces laid back under 50 degrees are slopes, not walls.
- Non-convex shapes can push him out oddly at the end.
- Stair model from the front (0.21 m treads read as too thin; he walks it instead).

## Gear free-climb later: what it needs on top of LedgeFind

1. Stick to the face by its normal: LedgeFind already returns the normal along the whole face, not only at the crest.
2. A direction-blended loop set (up, down, left, right) built from the wall up / wall down clips; sideways clips do not exist yet.
3. Hands and feet to the real face every step, the same hand search used now.
4. Top-out reuse: the same braced-hang-to-crouch chain once the crest is in reach.
5. Limits as a profile: bare hands today, a gear profile later. On terrain, 63-80 degree faces would become climbable; today they are refused or mis-read as walls.
