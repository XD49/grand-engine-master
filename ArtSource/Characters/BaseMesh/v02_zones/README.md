# Mannequin_v02 zoned (MANNEQUIN-2b, 20 Dec 2026, Art)
- `Mannequin_v02_zoned.fbx`: the Mixamo armature (41 bones, unchanged) + 15 skinned zone meshes `Body_<Zone>`: Head, Torso, Hips, UpperArm/ForeArm/Hand/UpperLeg/LowerLeg/Foot _L/_R. 604 tris total, metres, Unity +Z forward, mesh only (no clips). `.blend` beside it.
- Built from `../v01/mixamo/Mannequin_v02_rigged_tpose.fbx` by `tools/art/mannequin_v02/split_zones_v02b.py` (same cut lines as `mark_zones_v02.py`). Mixamo skin weights kept as they were.
- Zones are open shells, no caps. Seam verts are duplicated with identical positions and weights (81 seam sets, max weight difference 0), so seams cannot open in motion: 0.000 mm gap measured on idle aiming, run forward, sprint forward, walk crouching forward, jump up (`test_report.txt`).
- Hide a zone by disabling its renderer. A garment must reach 1-2 cm past the cut to hide the open edge.
- Stills in `review/`: zones_*, pose_* (5 clips), hide_torso_upperarms_*, hands_idle_aiming_close*, hip_crouch_close_side.

## Rules for whoever makes clothes and armour
- Bind every garment to this same Mixamo armature. Never rename, add, remove or re-proportion bones.
- Each zone is an open shell cut at a body seam. A garment hides the zones it covers (turn their renderers off) and must reach 1-2 cm past each cut it ends at, so the open edge never shows.
- Cuts: neck (head seam), shoulder = the arm-to-torso seam (not a sleeve line), elbow, wrist, waist, crotch, knee, ankle.
- Hips is a narrow band between waist and crotch. Trousers should cover Hips + both UpperLegs. A shirt ending at the waist shows its hem at the belt line, with no gap.
