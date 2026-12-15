# Stoker G v16cs: v16c with the SHEEN-1 texture fix

Only the textures changed. The mesh (4,955 tris), UVs, bones, take, materials and export settings are the same as v16c. See `../v16c/IMPORT_NOTE_v16c.md`.

## In Unity
- Import `stoker_G_v16cs.fbx` like v16c, or keep the v16c FBX and point `m15_atlas` at `../tex_v16cs/stoker_v16cs_*`.
- The maps are albedo A/B/C/Dead, normal, rough, roughDead, metal and glow, at 1024 and 128.

## What changed (grade_proc "sheen" block in tools/art/proc_models/stoker_v16cs.json)
- Ash lies only on up-facing ledges with a crisp edge. It no longer smears down the waist drum as a pale band.
- Runoff streaks are 40% weaker.
- AO darkens real creases only, not whole faces.
- Steel is matte forge scale: roughness 0.74-0.88, metal 0.45.
- Bare-metal wear only on crisp edges and rub points.
- Oil is dull (roughness 0.7), not glossy.
