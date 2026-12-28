# Stoker G v16b: v16 with three small fixes, one skinned mesh, saved at heat 0

Fixes on v16 (12-15 combined notes): the waist collar sits level on the drum again, the six grille spokes are one full bar each (v15g section, ring to hexagon), all 30 painted nuts and pins are on the atlas (v16 had 22). Tris 4,975 -> 4,955. Everything else below is as v16.

Director's rules (12-15, via the Lead):
- the lowest triangle count that keeps the look;
- parts that move together are one part;
- every bevel is one face.

v16 keeps the v15g look, rig, pivots, take (frames 1-101, six poses), grip, heat formula and glow-map method. Only the mesh is slimmer.

## Import (Unity)
- File: `stoker_G_v16b.fbx`
  - 1 mesh `Stoker_v16`, skinned to `Stoker_Armature`: 31 bones, rigid weights (every vertex has weight 1.0 on one bone).
  - One baked take, `Stoker_take_1_101`. The six poses sit on the same frames as before: stand 1, mid_stride 21, crouch_pick 41, feed 61, sit_on_log 81, dead_face_up 101.
  - 1 light, `emberL`, on the `chest` bone (energy 0 = heat 0).
  - Export settings: -Z forward, Y up, FBX_SCALE_ALL, no leaf bones.
- Skin check: on every frame 1-101, the skinned vertices match the old object rig within 0.0006 mm.
- Bones keep the old part names, so code that drives `head`, `grille_door`, `hand_L` and the others still finds them by name. They are bones now, not objects.
- Heel springs: the `heel_spring_L/R` bones carry the stretch as bone scale on their local Y, baked from the old stretch-to-shin constraint. Unity skins scaled bones as they are; nothing to set up.

## Materials (3 = 2 + embers)
| Material | Faces | Maps |
|---|---|---|
| `m15_atlas` | everything else | `tex_v16b/stoker_v16b_*` (albedo A/B/C/Dead, normal, rough, roughDead, metal), 1024 and 128 |
| `m14_grille_glow` | the 12 glow spans of the grille ring | `stoker_v16b_glow` |
| `m14_embers` | embers in the basket | none |

Heat formula (unchanged from v15g; h = heat 0..1):
- ring emission colour = glow map; ring emission strength = 2.0 * h^1.6;
- ring base colour = lerp((0.030, 0.027, 0.025), (0.11, 0.035, 0.012), h); ring roughness = 0.85 -> 0.5;
- embers emission = 6 * h^1.3;
- emberL energy = 2.5 * h.

## Numbers
| | v15g | v16b |
|---|---|---|
| Tris | 9,614 | 4,955 |
| Vertices after hard-edge + UV splits | 15,373 | 8,747 |
| Meshes / moving parts | 38 objects | 1 mesh, 31 bones |
| Materials | 3 | 3 |
| Builder bevels | 2 two-step + 27 one-face | 17 one-face, 12 dropped (parts under 2 cm or radius under 3 cm), 0 two-step |

## What changed in the mesh
- No boolean weld. Each part's pieces overlap, and every face buried inside another piece is deleted. The weld's cut edges had added about 40% to the count.
- Cylinders get sides by radius: up to 5 cm 8, up to 7.5 cm 10, larger as before. The wrist collar and turntable keep 12 sides.
- 30 small hex nuts and pin heads left the mesh. They are painted into the atlas: raised 1.2 mm in the normal map, worn rim, dark contact ring. 22 of the 30 land on visible faces; the other 8 sit on faces the bake does not see.
- Grille ring: one loft of a 6-point section with 12 proud dividers. It was 36 abutting blocks. The glow spans and divider angles are the same.
- Grille spokes: two straight pieces each, ending on the mid ring and the boss.
- Waist ball: 8 x 4.
- Basket: the hoops only (it is hidden behind the door).
- Heel spring: straight rod plus a plain 6-sided coil body.
- Finger tabs: 4-sided round ends.
- Merged parts (they never move against each other): basket, embers and fuel into `chest`; `hip_L/R` into `torso`; `foot_L/R` into `ankle_L/R`.
- Kept separate (they move): `head` (turns up to 35 degrees in the take), `grille_door`, the arms, hands and fingers, the legs, the heel springs (stretch), and `stick`.

## Files
- `stoker_G_v16b.fbx`: the game file.
- `../stoker_G_v16b_skin.blend`: the skinned mesh + armature (the FBX source).
- `../stoker_G_v16btex_rig.blend`: the textured object rig (38 parts) before merging.
- `../stoker_G_v16b_rig.blend`: the untextured slim rig.
- `../tex_v16b/`: the maps.
- `build16b.json`: per-part build report and bevel counts.
- `decals16bw.json`: the painted nuts and pins.
- `exp16b.json`: export report and skin check.
- Tools in `tools/art/stoker_body_v15/`: body16.py, keys16.py, decals16w.py, export16.py; and `tools/art/stoker_look_v15/grade16.py`.
