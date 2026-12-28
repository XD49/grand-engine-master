# Stoker G v16c: v16b with proper UVs and a new texture

Only the UVs and the texture changed. The mesh (4,955 tris), the 31 bones and their names, the take `Stoker_take_1_101`, the materials, the heat formula and the export settings are the same as v16b. See `../v16b/IMPORT_NOTE_v16b.md` for all of those.

## In Unity
- Import `stoker_G_v16c.fbx` exactly like v16b. Its textures are embedded.
- Point `m15_atlas` at `../tex_v16c/stoker_v16c_*`. The maps are albedo A/B/C/Dead, normal, rough, roughDead and metal, at 1024 and 128.
- The glow map is `stoker_v16c_glow`.
- Shared left/right parts have mirrored UVs. Unity's tangent generation (MikkTSpace) handles mirrored UVs, so the normal map is correct on both sides with the default import settings. Do not set the normals or tangents to "None".

## UV numbers
- One texel density: 578 px per metre at 1024 on every part, fingers included.
- 525 islands; 74% UV fill.
- Shared left/right parts: ankle, foot, forearm, hand, heel spring, hip, shin, thigh.
- 13 grille triangles have zero area, in 3D and in UV. They do not render.

## Files
- `stoker_G_v16c.fbx`: the game file.
- `../stoker_G_v16c_skin.blend`: the FBX source.
- `../stoker_G_v16ctex_rig.blend`: the object rig.
- `uv_info_v16c.json`: islands and density per part.
- `bake_info_v16c.json`, `exp16c.json`.
- `../tex_v16c/stoker_v16c_proc_info.json`: the grade settings used.
