# Mannequin_v02 (MANNEQUIN-2): player mannequin for Mixamo

Built from the director's base mesh: "Male and Female Low Poly Base Mesh PS1 style" by hikkigami890 (CGTrader, Royalty Free License, "no AI"). Source untouched in `../source_cgtrader/`. Build script: `tools/art/mannequin_v02/build_mannequin_v02.py`.

- `Mannequin_v02.fbx` / `.obj` (+ `.mtl`): mesh only, no rig, no textures. One material `Mannequin_Grey` (0.42, 0.43, 0.45), flat shading.
- T-pose as in the source (arms about 8 degrees below level), faces +Z (FBX/OBJ, Y up), feet on the floor, 1.80 m tall, metres, transforms applied. Origin on the floor between the feet.
- One closed body: the source's 9 loose parts (body+legs, head, nose, 2 arms, 2 hands, 2 feet) were capped and boolean-unioned, then welded. 0 open edges, 0 non-manifold edges, 1 loose part. See `mesh_report.txt`.
- Added: one mid edge loop in each elbow and each knee (each had only two rings).
- Hands: a mitten (two segments) plus a two-segment thumb, from the source. No separate fingers.
- `review/`: front, side, back, beside Mannequin_v01, and a bend test (`bend_test_*`) made with a quick Blender auto-weighted rig, not Mixamo.
