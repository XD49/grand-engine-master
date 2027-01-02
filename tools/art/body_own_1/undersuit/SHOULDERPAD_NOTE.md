# SHOULDER-PAD handover (HELD until the Lead releases it)

Files (on disk, not in git): `D:/Game Dev/art-out/body-own-1/wr2/p17/handover/`
- `PL_UnderSuit.fbx`: skinned on the mixamorig armature, rest pose, same FBX options as before. 2907 tris / 1558 verts (the pads add 528 tris for both).
- Material slot 0 `PL_UnderSuit`: maps `tex_256/` or `tex_512/` = the pre-bake set (the painted patch is gone).
- Material slot 1 `PL_ShoulderPad`: maps `tex_pad/PL_ShoulderPad_A` (sRGB), `_N` (OpenGL), `_MS` (metal 0, smoothness in A) and `_T` (black, so no tint). Use the same suit shader with these maps.
- `SHOULDERPAD_facts.json`: counts, pad radii and map notes.
- Sheet: `wr2/p17/SHOULDERPAD_phone.jpg` (old caps / painted patch in the game now / new pad).

What changed
- Leather pads are back as raised shells: 2.4 mm rim, 9 mm dome, smooth oval outline, stitched rim. A 3 mm skirt tucks under the cloth.
- Pad weights are fitted over about 30 poses, including the game's exported stand, aim, jog and run poses, so the pad rides on the cloth.
- 28 shoulder cloth verts were re-weighted. The worst spike in the game poses was 25 mm (front of the left shoulder, v511/v512); it is now 15 mm.

Weak points
- With the arms raised 60-90 degrees the shoulder cloth folds over the pad: 36 of 242 pad-top verts go under the cloth at 60 degrees. The old caps did the same; it comes from the rig and the cloth.
- In a few poses the skirt shows a small gap: 1-3 of 48 verts, at most 4.2 mm (game aim_idle, run).
- The 24-segment outline shows faint facets in a 600 px close-up.
- Spikes of about 15 mm remain in the cloth.

Scripts (tools/art/body_own_1/undersuit/)
- Build chain: `shoulder_pad_chain.sh`, which runs `shoulder_pad_restore` -> `shoulder_cloth_fix` -> `shoulder_pad_fit` -> `shoulder_pad_check` / `shoulder_cloth_spikes` -> `render_shoulder` / `render_shoulder_up`.
- Export: `export_shoulderpad.py`. Sheet: `sheet_shoulderpad.py`.
