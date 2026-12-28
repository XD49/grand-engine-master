# Mannequin_v03 zoned (MANNEQUIN-3b, 20 Dec 2026, Art)
- `Mannequin_v03_zoned.fbx`: the Mixamo armature from `../v03/mixamo/Mannequin_v03_rigged_tpose.fbx` (41 bones; names, heads and tails checked unchanged) + 15 skinned zone meshes `Body_<Zone>`, 870 tris, metres, Unity +Z forward, no clips. `.blend` beside it. Script: `tools/art/mannequin_v03/split_zones_v03b.py`.
- Mixamo kept the 15 zone material slots, so the split uses them directly.
- Hand fix (bones untouched): Mixamo put Index1/2/3 at ~55/112/158 mm from the wrist, not on the mesh loops (60/100/145). The knuckle and middle loops were slid onto Index2/Index3, the tip loop to halfway Index3-Index4, the thumb rings onto Thumb2/Thumb3; finger block and thumb re-weighted rigid per segment, 50/50 on each joint loop. Index1 sits mid-palm, so the mitten folds there.
- Seams: duplicated verts with identical weights; 0.000 mm gap on idle aiming, run forward, sprint forward, walk crouching forward, jump up (`test_report.txt`).
- Stills in `review/` (rifle proxy = 0.9 m box with a grip, placed on the line from the right-hand centre to the left-hand centre each frame, no IK): `<clip>_rifle_behind34_5m` (game camera, 5 m, behind-right), `<clip>_rifle_hand_R_close`, `<clip>_rifle_hands_close_below`, `idle_aiming_rifle_front34`, `idle_aiming_shoulder_close`, `walk_crouching_forward_hip_close_side`, `zones_front|back`.

## Rules for whoever makes clothes and armour
- Bind every garment to this armature. Never rename, add, remove or re-proportion bones.
- A garment hides the zones it covers and must reach 1-2 cm past each cut it ends at. Shoulder cut = arm-to-torso seam. Hips is a narrow band: trousers cover Hips + both UpperLegs.
- Bare feet stay as they are. Boots replace the Foot zone and are clearly bigger: about 30 cm long, chunky, 1-2 cm above the ankle cut.
