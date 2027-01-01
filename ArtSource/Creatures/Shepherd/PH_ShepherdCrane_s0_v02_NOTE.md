# PH_ShepherdCrane_s0_v02: the Crane after one look pass

Art 2, 1 Jan 2027, order SHEPHERD-10 item 2. Same machine as v01, better shapes and first textures. Read `PH_ShepherdCrane_s0_v01_NOTE.md` first: the tree, the pivots, the hinges and the clip frame table there all still hold. This note only says what is different.

Files here (models and pictures stay on disk, git ignores them): `PH_ShepherdCrane_s0_v02.fbx`, `.blend`, `textures/T_Crane_*.png`, and `PH_ShepherdCrane_s0_v02_8plates.fbx` (see the end). v01 is untouched. Made by `reports/art/enemy-concept-1/tools/crane_rig2.py` (model) and `tex10.py` (textures).

## Weak points first

- NOT opened in Unity. Read back into Blender: all 28 objects sit and turn exactly as in v01 on 12 checked frames (0.0000 off), same tree.
- The modules are NOT convex meshes (gear teeth, wheel spokes). A convex Mesh Collider wraps them to a drum and a disc, which is what you want. The plates and the core are convex as built.
- The plates are thinner and have new outlines, so their sizes changed a little (table below). Pivots did not move.
- The glow strips are part of `Cage`, `Module_ArmDrive` and `Module_WalkDrive`, as a second material. They are not objects. To dim the seam glow when a plate falls, or light it when one cracks, change `M_Crane_Glow`.

## What is the same as v01

- Object names, parents, pivots: identical (checked by script against v01).
- The clips: one take, frames 0 to 229, same table. No frame moved. No retime.
- Metres, scale 1, faces -Y in Blender, feet at zero, local X hinges only.

## What changed

- 4734 triangles (v01: 1200). Smooth shading with sharp edges; the FBX carries the normals.
- Seven materials: `M_Crane_Frame`, `M_Crane_Plate`, `M_Crane_Module`, `M_Crane_Frost` (textured), `M_Crane_Core`, `M_Crane_Glow`, `M_Crane_Fire` (these three should glow: core deep red, seam glow orange, lamp warm yellow). An object can carry two or three of them.
- Four textures, 128 px, tiling every 2 m (64 px a metre), packed inside the FBX and also in `textures/`. Unity: extract them, Filter Mode Bilinear or Point to taste, no compression needed at this size.
- `Staff`: the collar near the foot is now an anvil that ends 1.25 m from the tip, so the `Weight` lands on it and no longer passes through.
- `HipShaft` still carries the bare right bearing cap.

## Hit shapes: size in the rest pose, metres (right x forward x up; body parts: across x thick x long, along the lean)

| Object | v01 | v02 | v02 tris |
|---|---|---|---|
| `Core` | 0.46 x 0.46 x 0.49 (along the leaning body) | 0.69 x 0.69 x 0.69 (along the leaning body) | 272 |
| `Module_ArmDrive` | 0.86 x 0.99 x 0.99 (along the leaning body) | 0.77 x 1.30 x 1.30 (along the leaning body) | 552 |
| `Module_WalkDrive` | 0.16 x 1.09 x 1.09 | 0.18 x 1.09 x 1.09 | 316 |
| `Plate_1_Hood` | 0.72 x 0.92 x 1.09 (along the leaning body) | 0.80 x 1.22 x 0.65 (along the leaning body) | 20 |
| `Plate_2_BodyFront` | 0.90 x 0.10 x 1.33 (along the leaning body) | 0.92 x 0.20 x 1.33 (along the leaning body) | 32 |
| `Plate_3_BodyBack` | 0.94 x 0.10 x 1.48 (along the leaning body) | 0.94 x 0.13 x 1.50 (along the leaning body) | 32 |
| `Plate_4_FlankRight` | 0.12 x 0.82 x 1.25 (along the leaning body) | 0.13 x 0.80 x 1.06 (along the leaning body) | 30 |
| `Plate_5_FlankLeft` | 0.12 x 0.82 x 1.25 (along the leaning body) | 0.13 x 0.80 x 1.06 (along the leaning body) | 30 |
| `Plate_6_ShoulderGuard` | 0.14 x 1.34 x 1.34 (along the leaning body) | 0.07 x 1.38 x 1.38 (along the leaning body) | 70 |
| `Plate_7_HipGuardLeft` | 0.10 x 1.41 x 1.41 | 0.12 x 1.36 x 1.40 | 20 |

## The eighth plate

`PH_ShepherdCrane_s0_v02_8plates.fbx` is the same model plus one object: `Plate_8_HipGuardRight`, child of `Hips`, pivot at the right hip (right +1.11, up 1.83), a plain five-sided plate, 16 triangles. Everything else is identical, so swapping the file is the whole change. To rebuild: run `crane_rig2.py` with the environment variable `EIGHT=1`.
