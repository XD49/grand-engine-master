# Stoker G v15etex: approved v15 shape, hands tidied, textured (saved at heat 0)

This is the v15 shape the director approved: thin arms, plate knee and the clean grille ring. The hands are centred on the wrist axis (v15d). The take, the six poses (frames 1, 21, 41, 61, 81, 101) and the root are the same as v15d. The whole body now has one texture.

- Tris: 9,724.
- Joints: every hand and finger joint has a 0 mm gap in all six poses. The rest of the check is the same as v15d.

## Rig change: finger and thumb pivots moved
Nothing in the game used these bones yet, so they were moved.

- The two finger pivots now sit on the palm centre line.
- The thumb pivot now sits inside the palm block.
- The small thumb carrier block under the palm is gone.
- The poses only key rotation, so they carry over unchanged.
- Positions are the local position in the parent `hand_L` / `hand_R`, in metres (x, y, z):

| Pivot | Old | New |
|---|---|---|
| `finger_a1_L` | (-0.0100, 0.0065, 0.0622) | (0, 0.0137, 0.0622) |
| `finger_b1_L` | (-0.0087, -0.0208, 0.0591) | (0, -0.0137, 0.0591) |
| `thumb1_L` | (-0.0364, -0.0072, 0.0494) | (-0.0205, 0, 0.0494) |
| `finger_a1_R` | (0.0099, 0.0039, 0.0624) | (0, 0.0136, 0.0624) |
| `finger_b1_R` | (0.0082, -0.0232, 0.0583) | (0, -0.0136, 0.0583) |
| `thumb1_R` | (0.0361, -0.0096, 0.0492) | (0.0205, 0, 0.0492) |

- `finger_a2`, `finger_b2` and `thumb2` are children, so they move with their parents. Their own local positions did not change.

## Materials
- `m15_atlas` covers every body part (all 35 meshes, the basket bars included). It uses one UV map, `atlas`. The maps are in `../tex_v15e/`:
  - `stoker_v15e_albedoB` (sRGB, the pick; A is lighter, C is darker);
  - `stoker_v15e_rough`, `stoker_v15e_metal` and `stoker_v15e_normal` (linear).
- Every map comes at 1024 and at 128. The FBX embeds the 1024 set. The game uses 128, as before.
- The dead set is `stoker_v15e_albedoDead` + `stoker_v15e_roughDead`.
- `m14_grille_glow` covers the 24 recessed spans of the grille ring. Drive its emission from heat (table below).
- These keep their own flat materials and have no atlas UVs: `m14_embers` (drive from heat), `c12_fuel_wood` and `m6wood` (the stick).
- So Unity gets 5 materials: atlas, glow, embers, fuel and stick.
- The old stand-ins are gone from the body: `m14_body`, `m14_iron`, `m12_soot`, `c12_basket_iron` and `m15_visor`. The v14 `m11c_atlas` / `m14_atlas` are not used.

## Numbers
- The atlas is 68% used.
- Texel density at 1024:
  - about 500 texels/m on every big part;
  - about 210 texels/m on the fingers, thumbs and heel springs (small islands are shrunk on purpose).
- The left and right parts do not share UVs. Every part has its own islands, because the copied twin UVs came out scrambled.
- Mean linear albedo is A 0.128, B 0.093 and C 0.073. The snow is 0.62.
- Mask cover:
  - soot 8%;
  - wear 13%;
  - oil 11% (at every joint pivot and the door hinge);
  - grime 12% (shins and feet);
  - rust 2% (seams only);
  - ash 1%.

## Heat (same as v14c)
The file is saved at h = 0.

| Value | h = 0 | h = 1 | Curve |
|---|---|---|---|
| `m14_grille_glow` base colour | (0.030, 0.027, 0.025) | (0.11, 0.035, 0.012) | straight line |
| `m14_grille_glow` roughness | 0.85 | 0.5 | straight line |
| `m14_grille_glow` emission colour | (1.0, 0.10, 0.02) | (1.0, 0.27, 0.04) | straight line |
| `m14_grille_glow` emission strength | 0 | 1.4 | 1.4 · h^1.6 |
| `m14_embers` emission strength | 0 | 6 | 6 · h^1.3 |
| fire light `emberL` energy | 0 | 2.5 | 2.5 · h |

## Files
- `stoker_G_v15etex.fbx` has the 1024 textures embedded.
- The rig is in `../stoker_G_v15etex_rig.blend`. The untextured v15e rig is `../stoker_G_v15e_rig.blend`.
- Tools, in `tools/art/stoker_look_v15/`:
  - `tex15.py` unwraps and bakes the data maps (Cycles, for baking only);
  - `grade15.py` grades the maps;
  - `wire15tex.py` wires them onto the rig;
  - `look15.py` renders the snow-scene shots;
  - `export15tex.py` exports.
- The shape is built by `tools/art/stoker_body_v15/body15.py`. The build json has the pivot table under `pivots`.
