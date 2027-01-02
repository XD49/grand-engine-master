# PH_ShepherdCrane_s0_v13_play (.fbx, .blend): the Shepherd for play

Art 2, 2 Jan 2027, SHEPHERD-26. The approved 24h armour built into the v12 model. Plain flat colours, no textures. Clips are v12, untouched.
Built by `reports/art/enemy-concept-1/tools/crane_play13.py` from `PH_ShepherdCrane_s0_v12_mecha_8plates.blend`. Numbers: `reports/art/enemy-concept-1/work/PH_ShepherdCrane_s0_v13_play.json` (work folder is not in git; rebuild writes it).

40 objects (33 meshes, 7 empties), 12,211 triangles (v12: 39 objects, 10,338). Forward is -Y, up is Z, metres. Objects in a tree, no bones.

## Names for the Coder
| What | Object(s) |
|---|---|
| Eight shoot-off plates (same names and pivots as v12) | `Plate_1_Hood`, `Plate_2_BodyFront`, `Plate_3_BodyBack`, `Plate_4_FlankRight`, `Plate_5_FlankLeft`, `Plate_6_ShoulderGuard`, `Plate_7_HipGuardLeft`, `Plate_8_HipGuardRight` |
| Kinetic modules | `Module_WalkDrive` (left hip, child of `Hips`, keyed), `Module_ArmDrive` (right shoulder, child of `Body`); emitters `Emit_WalkDrive`, `Emit_ArmDrive` |
| Core | `Core` (child of `Body`), emitter `Emit_Core` |
| Frame, core cradle with claws and cables, head structure | `Cage` (one mesh, child of `Body`), `HipShaft`, `Drive_Pan` (new, child of `Hips`) |
| Work light | `Censer` (boom and yoke, keyed swing, child of `UpperArm`), `Lamp_Head` (the target, child of `Censer`), `Lamp_Lens` (the lit face, child of `Lamp_Head`). `Censer_Fire` is gone |
| Hoist cable | `Cable_Hoist_Run`, `Cable_Hoist_Drop_A`, `Cable_Hoist_Drop_B` |
| Staff ground point | `FX_Staff_Ground` (empty, child of `Staff`) |
| Charge variants (v12) | A: `Weight_Spinner` (rotation keyed). B: `Weight_ChargeGlow`, material `M_Crane_ChargeGlow`; FBX does not carry its brightness, drive it from `v12.charge_show.b_glow.curve` in `tools/crane_rig12_combo.json`. Delete the one not picked |
| Smoke stack | `Stack_WalkDrive` (rotation keyed) |
| Removed | `Rags` (chest bars), `Censer_Fire` |

## Materials (6)
`M_Crane_Armour` bone white (plates only). `M_Crane_Frame` dark grey (everything else). `M_Crane_Glow` (lit faces of the two modules). `M_Crane_Core` (lit faces of the core). `M_Crane_Fire` (lamp lens). `M_Crane_ChargeGlow` (charge light B).
All are one flat colour, roughness 0.75, no texture. Glow, core and lamp are emissive.

## Clips (v12, 24 fps, one timeline)
WalkHeavy 402-570 (move the root at 0.457 m/s). State1_PlantAttack 571-760, hit 711. State2_DropLoop 761-825, hit 811. State2_ChargeHaul 826-904. State2_ChargeHold 905-935. State2_ChargeDrop 936-1004, hit 956. State2_ChargeToLoop 1005-1049. PullOut 1050-1200 (staff free at 1086).

## What the core shader needs from the mesh
- `Core` is its own object (272 triangles), so it can take its own material and be swapped for damage stages.
- It has two material slots: `M_Crane_Core` (the lit faces; put the shader here) and `M_Crane_Frame` (its dark bands).
- It has a UV set (the old v11b unwrap; not laid out for a scrolling or pulsing pattern). If the shader needs a clean 0-1 unwrap or a second UV set, ask Art 2.
- No light is in the file. The warm light in the chamber on the 24h sheet was a render light at the core centre (`Emit_Core`); in the game that is a point light or the shader's job.
- The plates have NO UVs (built flat, plain colour). A texture pass needs an unwrap first.

## Cut after the clash check (the part is cut, the animation is not)
1. Shoulder shield (`Plate_6`): same outline, now a 5 cm slab 13 cm nearer the body, no side walls, boss 8 mm proud, hub flush. The staff and weight are carried 6 cm outside the upper arm.
2. Shoulder back wing (`Plate_6`): 76 -> 22 cm wide, 118 -> 93 cm tall. The upper arm swings through the rest.
3. Hip guard side walls: left lower 24 -> 13 cm, left upper 26 -> 17 cm, right lower 24 -> 18 cm.
4. Left hip hinge bar: only the front 28 cm left (was 112 cm); the rest crossed the smoke stack.
5. Walk drive pan (`Drive_Pan`): disc 63 -> 55 cm radius, half as thick; rim only on the front top quarter.
6. Work light: half size about its hanging point (boom 1.78 -> 0.89 m, head 66 -> 33 cm).

## Still crossing
- `Lamp_Head` into `UpperArm`: 19 frames (658-664, 976-982, 1128-1132).
- `Weight_Spinner` and `Weight_ChargeGlow` brush `Plate_6_ShoulderGuard` and `Module_ArmDrive` while the weight is carried past (as in v12).
- `Forearm` corner through the shield edge: frames 591-592.
- Old joint overlaps as in v12: `HipShaft` in thighs and walk drive, `Cage` and `HipShaft`, `Censer` bracket in `UpperArm`, `Drive_Pan` disc at the left thigh root.

Not opened in Unity. FBX re-imported in Blender: 40 objects, 12,211 triangles, 6 materials, keys 0 to 1200.
