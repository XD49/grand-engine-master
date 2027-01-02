# PH_ShepherdCrane_s0_v13c_play (.fbx, .blend): the Shepherd for play

v13c replaces v13b: the work light hangs in FRONT again at full size (66 cm head), and its swing is a simulation baked to keys. Everything else is v13b.

Art 2, 2 Jan 2027, SHEPHERD-27. The approved 24h armour built into the v12 model. Plain flat colours, no textures. Clips are v12, untouched; only the lamp's own keys are new.
Built by `reports/art/enemy-concept-1/tools/crane_play13.py` from `PH_ShepherdCrane_s0_v12_mecha_8plates.blend` with `LAMPK=1.0 SH_W=0.60 LAMPSIM=lamp_swing13c.json NAME=PH_ShepherdCrane_s0_v13c_play`. The swing: `tools/lampmap27.py` (collision map, `GROW=1.05 HOOKDX=0.25 RX=-60,150,3 RY=-24,24,3`) then `MARG=1.0 python tools/lampsim27.py map.json lamp_swing13c.json`. Numbers: `reports/art/enemy-concept-1/work/PH_ShepherdCrane_s0_v13c_play.json` (work folder is not in git; rebuild writes it).

40 objects (33 meshes, 7 empties), 12,223 triangles (v13b: 12,211; the 12 new ones are the hook bar). Forward is -Y, up is Z, metres. Objects in a tree, no bones. Same object names and parents as v13b.

## Names for the Coder
| What | Object(s) |
|---|---|
| Eight shoot-off plates (same names and pivots as v12) | `Plate_1_Hood`, `Plate_2_BodyFront`, `Plate_3_BodyBack`, `Plate_4_FlankRight`, `Plate_5_FlankLeft`, `Plate_6_ShoulderGuard`, `Plate_7_HipGuardLeft`, `Plate_8_HipGuardRight` |
| Kinetic modules | `Module_WalkDrive` (left hip, child of `Hips`, keyed), `Module_ArmDrive` (right shoulder, child of `Body`); emitters `Emit_WalkDrive`, `Emit_ArmDrive` |
| Core | `Core` (child of `Body`), emitter `Emit_Core` |
| Frame, core cradle with claws and cables, head structure | `Cage` (one mesh, child of `Body`), `HipShaft`, `Drive_Pan` (new, child of `Hips`) |
| Work light | `Censer` (boom and yoke, child of `UpperArm`, keyed rotation X and Y), `Lamp_Head` (the target, child of `Censer`, keyed rotation X), `Lamp_Lens` (the lit face, child of `Lamp_Head`). See THE LAMP HINGES below |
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
6. Work light: full size, hanging in front. Its hook sits 25 cm nearer the body's centre line than in v12, on a short square bar added to the `UpperArm` mesh (at the old place the lamp was inside the forearm through the whole walk).
7. Shoulder shield upper corners 12 cm narrower each side (72 -> 60 cm half width at the shoulder line): the forearm corner crossed there on frames 591-592.

## THE LAMP HINGES (for the shot reaction in the game)
The keys are a simulation baked once: a weight on a rigid boom, real gravity, the hook carried by the v12 body motion, bouncing off the other parts. Add the shot kick on top of these keys.
- Rest pose (frame 0): all lamp rotations zero, boom straight down, lens facing forward (-Y).
- Hook = the `Censer` origin. Boom length hook to head pin: 1.78 m. The head pin = the `Lamp_Head` origin.
- Hinge 1, fore-aft: `Censer` local X (the same as the arm's X; it stays parallel to world X in every clip). Plus = the lamp swings back. Baked range -52 to +16 degrees. No hard stop was set; the arm and body are the stops. Between about +15 and +75 degrees the boom is inside the arm.
- Hinge 2, sideways: `Censer` local Y, turned after hinge 1 (Blender Euler order YXZ, Z always 0). Stop at 18 degrees each way. Plus = the lamp swings toward the arm (away from the centre line).
- Yoke: `Lamp_Head` local X. The head hangs level: tilt = minus the boom's lean from straight down, stopped at 50 degrees each way. Baked range -4 to +50.
- Where it is: walk = hangs in front of the chest, sways 12 degrees, touches nothing. Attacks = the elbow goes up and back over the body, so the lamp is carried up and rests leaning 55 to 75 degrees forward over the right shoulder, beside the head, 3.9 to 5.2 m above the ground; it is thrown up at each hit.
- For a kick in the game: a push forward/up or sideways is free in the walk. In the attacks the lamp rests on the shoulder, so only a kick up and forward (hinge 1 toward minus) stays clear of the body.
- Clip ends are pinned so clips can be cut: walk 402/570/1200 = X 2.8, Y -0.8; drop loop 761/825/1049 = X 14.9, Y 9.5; charge hold 905/935 = X 9.0, Y -0.8 (degrees). The last 20 frames of each clip are bent to these.

## Heights above the ground (for the 2.6 m guard wall)
| | Walk (402-570) | Planted (drop loop, charge hold) | Plant hit (711) |
|---|---|---|---|
| Head top (hood) | 3.73 to 4.18 m | 4.19 to 4.41 m | 3.84 m |
| Head bottom (hood lower edge) | 2.56 to 3.11 m | 3.23 to 3.56 m | 2.66 m |
| Core (bottom to top) | 1.93 to 2.97 m | 2.19 to 3.03 m | 2.06 to 2.75 m |
| Lamp head (bottom to top) | 2.20 to 3.63 m | 3.91 to 5.17 m | 3.88 to 4.60 m |
| Highest point (crane arm, staff) | 4.67 to 5.26 m | 5.70 to 5.84 m | 5.81 m |
Measured by `tools/height27.py`. Planted, the staff tip is 0.7 to 0.8 m under the ground.

## Still crossing
- `Weight_Spinner` and `Weight_ChargeGlow` brush `Plate_6_ShoulderGuard` and `Module_ArmDrive` while the weight is carried past (as in v12).
- Old joint overlaps as in v12: `HipShaft` in thighs and walk drive, `Cage` and `HipShaft`, `Censer` bracket in `UpperArm` (now also the hook bar), `Drive_Pan` disc at the left thigh root.
- Lamp pairs, listed apart: `Censer`|`Lamp_Head` on every frame (the head against its own yoke and cable plug, up to 74 triangle pairs when tilted) and `Censer`|`UpperArm` on every frame (the bracket on the hook bar, up to 21). The lamp crosses NO other part on any frame 402 to 1200.

10 crossing pairs in all over frames 402 to 1200 (v13b: 10, v13: 12, v12: 11), checked by `tools/clash26.py`.

## How much of the weak points shows, plates on (walk pose, eye height 1.65 m, 10 m away; `tools/cover26.py`)
- Arm drive: from behind 42%, from the front 28% (the lamp hangs in front of it again; v13b: 68%).
- Walk drive: from behind 52% (11% as drawn).
- Core: 0% from front and back.

Not opened in Unity. FBX re-imported in Blender: 40 objects, 12,223 triangles, 6 materials, keys 0 to 1200; the lamp angles match the .blend frame for frame.
