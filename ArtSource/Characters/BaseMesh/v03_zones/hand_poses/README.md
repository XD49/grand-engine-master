# Hand poses for Mannequin_v03_zoned (MANNEQUIN-3c, 20 Dec 2026, Art)
Four one-pose clips on the frozen Mixamo skeleton (same 41 bone names; heads and tails checked unchanged). Script: `tools/art/mannequin_v03/hand_poses_v03c.py`.

| Clip (FBX take name) | Keyed bones | Pose (Index1/2/3, Thumb1/2/3, degrees) |
|---|---|---|
| `Grip_R_pistolgrip` | RightHandIndex1-3, RightHandThumb1-3 | 62/88/62, 25/35/35: mitten wrapped round a 4 cm grip |
| `Grip_L_foreend` | LeftHandIndex1-3, LeftHandThumb1-3 | 70/70/35, -10/5/5: cupped under a 5 cm fore-end, thumb up the side |
| `Hand_relaxed_L` / `Hand_relaxed_R` | that side's Index1-3, Thumb1-3 | 14/20/14, 8/10/10 |

## Using them in Unity (Coder)
- Import each FBX as an animation only; avatar = **Copy From Other Avatar** -> the avatar of `../Mannequin_v03_zoned.fbx`. Each clip file's own skeleton rests in the posed hand, so never build an avatar from it.
- Blender's FBX exporter writes a curve for all 41 bones (rest values everywhere except the keyed fingers). Play the clips on a layer with an **Avatar Mask that has only that hand's finger and thumb bones** (Generic: tick only the finger transforms; Humanoid: fingers on, everything else off). The wrist is not posed.
- Two frames, the same pose: frame 1 is nudged by 0.01 deg so the exporter keeps the curves. Loop it or hold the last frame.
- Round trip checked: the index and thumb tips in each FBX land within 0.1 mm of the Blender pose.

## Known limits
- Mitten: one finger block. The right thumb hangs below the grip instead of closing over the fingers; it reads as a fist from 5 m.
- Left fore-end: the fingertips sink about 13 mm into a 5 cm box; the grip still reads as cupped. Adjust in Unity by moving the fore-end, not the pose.
- Stills in `review/`: `<clip>_front`, `<clip>_34`, `<clip>_below`; grips with an orange proxy (4 cm cylinder, 5 x 5 cm fore-end).

## Grip_L_cup v1 (MANNEQUIN-3d) - SUPERSEDED by v2 below (the FBX, report and stills now hold v2)
Left support hand under the handguard: palm flat, finger block standing up the far side, thumb up the near side, a U-shaped cup. Script: `tools/art/mannequin_v03/hand_pose_cup_v03d.py`; numbers in `Grip_L_cup_report.txt`.
- Keyed: LeftHandIndex1-3 (0/60/90 deg), LeftHandThumb1-3 (Thumb1 65 deg toward the palm + 30 deg toward the fingers, Thumb2/3 65/45). Same import rules as the other clips (finger-only Avatar Mask, avatar copied from `../Mannequin_v03_zoned.fbx`).
- The fingers fold at Index2, not at the Mixamo first finger joint (Index1), because Index1 sits mid-palm. Folding there would leave a palm 5.5 cm long with 14.6 cm of finger.
- The palm is not turned by this clip; the rifle clips already hold the left palm 18-25 deg from straight up (idle aiming, run forward, walk crouching forward).
- Fit with a 4.6 x 5 cm box resting on the palm, turned 20 deg across the hand: 49 mm clear between thumb and fingers, so it suits handguards about 39-49 mm wide.
- Fingertips: the mitten finger is 9 cm from the fold, longer than the 5 cm side, so the last segment hooks over the top edge and stands 17 mm above the top of the handguard. The thumb tip stays 17 mm below the top.
- Knuckles: each joint loop keeps 92-97 % of its rest radius (no crush). Up to 7 mm of mesh at the hooked finger and the palm crease sinks into the box.
- Stills in `review/`: `Grip_L_cup_near_side`, `_far_side`, `_front` (end-on, shows the U), `_below`. The camera is rolled so the palm faces up.

## Grip_L_cup v2 (MANNEQUIN-3e, 20 Dec 2026) - current
After the director's drawing (`review/director_cup_drawing_12-20.png`): a tight U. The palm lies flat on the bottom face, the fingers go straight up the far face, and the thumb is a short straight post on the near face. Script: `tools/art/mannequin_v03/hand_pose_cup_v03e.py` (it aims each finger and thumb segment at a set direction); numbers in `Grip_L_cup_report.txt`.
- Pose: Index1 flat, Index2 straight up, Index3 leans 10 deg in. Thumb1 lies flat in the palm plane, swung so the thumb lands on the near face. Thumb2 and Thumb3 lie flat on the near face, pointing toward the muzzle and rising 20 and 40 deg, so the rounded tip ends at mid-height (after the director's second drawing, `review/director_thumb_drawing_12-20.jpg`). Same file name and import rules as before.
- Fit with a 4.6 x 5 cm box square to the hand: the finger block touches the far face (1 mm sink) and the thumb the near face (3 mm sink). The thumb tip reaches 27 mm up (53 % of the height).
- Not as drawn: the fingers cannot bend over the top. The frozen skeleton puts the finger bend (Index3) 38 mm up a 50 mm side, so a bend there would cut 12 mm into the handguard. The finger block stands straight, 34 mm past the top, leaning 10 deg in. Bending over a 5 cm handguard needs the Index3 joint about 25 mm further out, which is a skeleton change.
- Base: the inside of the U is the 46 mm box; the outside is 69 mm (finger block + thumb). The palm is wide enough, so nothing was changed for width.
- Knuckles: the finger joint loops keep 96-100 % of their rest radius; the thumb loops keep 89-99 % (no crush).
- Stills in `review/`: `Grip_L_cup_near_side`, `_far_side`, `_front`, `_below` (camera rolled, palm up), plus `Grip_L_cup_v2_front_vs_drawing.png` and `Grip_L_cup_v2_near_side_vs_drawing.png` (his drawings beside v2).
