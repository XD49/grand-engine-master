# Stoker G v16cb: v16c with textures baked from the high model (pass 3)

Only the textures changed. The mesh (4,955 tris), UVs, bones, take, materials and export settings are the same as v16c. See `../v16c/IMPORT_NOTE_v16c.md`.

## In Unity
- Import `stoker_G_v16cb.fbx` like v16c, or keep the v16c FBX and point `m15_atlas` at `../tex_v16cb/stoker_v16cb_*`.
- Game maps: albedo A/B/C/Dead, normal, rough, roughDead, metal, glow, at 1024 and 128.
- `../tex_v16cb/bake_maps/` (normal, AO, curvature, height) are source maps for grade_proc, not game maps.

## Files
- `../stoker_G_v16c_high3.blend` (+ json): the high model baked from (503,545 tris).
- `bake_info_v16cb.json`, `exp16cb.json`, `../stoker_G_v16cb_skin.blend`.
- Tools: `tools/art/stoker_look_v15/hi16c_p3.py`, `bake16cb.py`, `combine16cb.py`, `grade_proc.py` with `tools/art/proc_models/stoker_v16cb.json pbr_modest`.
