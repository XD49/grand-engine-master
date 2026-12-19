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
