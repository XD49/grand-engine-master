# Mannequin_v02 (MANNEQUIN-2): player mannequin for Mixamo

Built from the director's base mesh: "Male and Female Low Poly Base Mesh PS1 style" by hikkigami890 (CGTrader, Royalty Free License, "no AI"). Source untouched in `../source_cgtrader/`. Build script: `tools/art/mannequin_v02/build_mannequin_v02.py`.

- `Mannequin_v02.fbx` / `.obj` (+ `.mtl`): mesh only, no rig, no textures. One material `Mannequin_Grey` (0.42, 0.43, 0.45), flat shading.
- T-pose as in the source (arms about 8 degrees below level), faces +Z (FBX/OBJ, Y up), feet on the floor, 1.80 m tall, metres, transforms applied. Origin on the floor between the feet.
- One closed body: the source's 9 loose parts (body+legs, head, nose, 2 arms, 2 hands, 2 feet) were capped and boolean-unioned, then welded. 0 open edges, 0 non-manifold edges, 1 loose part. See `mesh_report.txt`.
- Added: one mid edge loop in each elbow and each knee (each had only two rings).
- Hands: a mitten (two segments) plus a two-segment thumb, from the source. No separate fingers.
- `review/`: front, side, back, beside Mannequin_v01, and a bend test (`bend_test_*`) made with a quick Blender auto-weighted rig, not Mixamo.

## Zoned upload file (use this one for Mixamo)
- `Mannequin_v02_zoned.fbx` / `.obj` / `.blend`: the same joined watertight mesh (604 tris, 1 piece), now with 15 zone material slots `Zone_Head, Zone_Torso, Zone_Hips, Zone_UpperArm_L/R, Zone_ForeArm_L/R, Zone_Hand_L/R, Zone_UpperLeg_L/R, Zone_LowerLeg_L/R, Zone_Foot_L/R` (all the same grey). L = the character's left (+X in Blender, it faces -Y). The .blend also has same-named vertex groups.
- Material slots are the marks because they survive the Mixamo round trip (Mixamo replaces vertex groups with its own skin weights).
- Cuts follow existing edge loops: neck (head seam), shoulder (arm seam), elbow (added mid loop), wrist (hand seam), waist, crotch, knee (added mid loop), ankle (foot seam). Face counts in `zones.txt`; coloured stills `review/zones_front|back|34.png`.
- After rigging: split the rigged body by material into one object per zone, all on the unchanged Mixamo armature.
