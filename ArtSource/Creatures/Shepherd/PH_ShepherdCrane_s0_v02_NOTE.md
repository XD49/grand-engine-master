# PH_ShepherdCrane_s0_v02: the Crane after the look pass

Art 2, 1 Jan 2027, order SHEPHERD-10 item 2 (+ the director's add: old machine, clear armour, modules emit). Same machine as v01. Read `PH_ShepherdCrane_s0_v01_NOTE.md` first: the tree, the pivots, the hinges and the clip frame table there all still hold. This note only says what is different.

Files here (models and pictures stay on disk, git ignores them): `PH_ShepherdCrane_s0_v02.fbx`, `.blend`, `textures/T_Crane_*.png`, and `PH_ShepherdCrane_s0_v02_8plates.fbx` (see the end). v01 is untouched. Made by `reports/art/enemy-concept-1/tools/crane_rig2.py` (model) and `tex10.py` (textures).

## Weak points first

- NOT opened in Unity. Read back into Blender: the 28 old objects sit and turn exactly as in v01 on 12 checked frames (0.0000 off), same parents.
- FOUR NEW OBJECTS, nothing renamed: `Stack_WalkDrive` (mesh, child of `Hips`) and three empties `Emit_Core`, `Emit_ArmDrive` (children of `Body`), `Emit_WalkDrive` (child of `Hips`). None of them is animated; they ride their parent.
- The emits are NOT in the file. They are effects for you to build at the three empties (table below). My pictures and clip fake them with balls.
- The modules and the plates now carry bolts, teeth and spokes, so they are not strictly convex. A convex Mesh Collider wraps them, which is what you want.
- The body plates moved outward 5 to 9 cm (a gap and posts behind them) and are thicker. Pivots did not move. Sizes in the table below.
- The glow strips are part of `Cage`, `Module_ArmDrive` and `Module_WalkDrive`, as material `M_Crane_Glow`. They are not objects.

## What is the same as v01

- The 28 object names, parents, pivots: identical (checked by script against v01).
- The clips: one take, frames 0 to 229, same table. No frame moved. No retime.
- Metres, scale 1, faces -Y in Blender, feet at zero, local X hinges only.

## What changed

- 5572 triangles (v01: 1200). Smooth shading with sharp edges; the FBX carries the normals.
- Seven materials: `M_Crane_Frame` (body: bare black steel), `M_Crane_Plate` (armour: frozen pale steel), `M_Crane_Module` (oily bronze), `M_Crane_Frost` (textured), `M_Crane_Core`, `M_Crane_Glow`, `M_Crane_Fire` (these three should glow: core deep red, seam glow orange, lamp warm yellow). An object can carry two or three of them; every plate has a dark `M_Crane_Frame` rim and bolts.
- Four textures, 128 px, tiling every 2 m (64 px a metre), packed inside the FBX and also in `textures/`.
- `Staff`: the collar near the foot is now an anvil that ends 1.25 m from the tip, so the `Weight` lands on it.
- `HipShaft` carries the bare right bearing cap, and on the left the bolt and nut the hip guard hangs on (it pokes through `Plate_7_HipGuardLeft`; when the plate falls the stub stays).
- `Stack_WalkDrive`: a band over the flywheel and two exhaust stacks that stand up behind the hip guard. It is body, not a hit shape. Do not spin it. If you spin the flywheel in code, spin `Module_WalkDrive` about its local X.

## The three emitters

Place in the rest pose, metres: right / up / forward from the feet. Each empty has no rotation of its own; directions below are world directions.

| Empty | Parent | Place | What | Alive | Damaged | Dead |
|---|---|---|---|---|---|---|
| `Emit_Core` | `Body` | 0.00 / 2.51 / +0.53 | a RED LIGHT, inside the cage | slow pulse, one beat each 1.5 s (light and `M_Crane_Core` together); it leaks through the gaps between the four body plates | beat twice as fast and uneven, brighter | light off, core material black |
| `Emit_WalkDrive` | `Hips` | -0.93 / 3.07 / -0.56 (top of the tall stack; it is on its LEFT) | BLACK SMOKE, rising and drifting back | one thick puff at each footfall (Walk frames 12 and 41), a thin trickle otherwise | thick smoke all the time, small flames at the stack | nothing |
| `Emit_ArmDrive` | `Body` | +0.83 / 2.60 / +1.41 (under the front rim of the shoulder guard) | ORANGE SPARKS, falling | 2 a frame while the arm works (WindUp, SwingPlant to frame 126), 1 a frame while the weight is hauled (HammerLoop 161 to 190), a burst of about 14 at the stab (127) and at each blow (154, 202) | sparks all the time; flicker the ring in `M_Crane_Glow` | nothing; glow off |

- With the plates ON the emits still show: smoke above the hip guard, sparks below the shoulder guard, red in the gaps. That is on purpose (the director asked for a leak past the plate edge).
- `M_Crane_Glow` is one material for all glow strips. If the core seam glow and the arm ring must die separately, ask Art 2 to split it in two materials.
- Heat: all three are heat. The stack and the core are the natural heat points for the map.

## Hit shapes: size in the rest pose, metres (right x forward x up; body parts: across x thick x long, along the lean)

| Object | v01 | v02 | v02 tris |
|---|---|---|---|
| `Core` | 0.46 x 0.46 x 0.49 (along the leaning body) | 0.69 x 0.69 x 0.69 (along the leaning body) | 272 |
| `Module_ArmDrive` | 0.86 x 0.99 x 0.99 (along the leaning body) | 0.77 x 1.30 x 1.30 (along the leaning body) | 552 |
| `Module_WalkDrive` | 0.16 x 1.09 x 1.09 | 0.18 x 1.09 x 1.09 | 316 |
| `Plate_1_Hood` | 0.72 x 0.92 x 1.09 (along the leaning body) | 0.80 x 1.22 x 0.65 (along the leaning body) | 20 |
| `Plate_2_BodyFront` | 0.90 x 0.10 x 1.33 (along the leaning body) | 0.92 x 0.22 x 1.33 (along the leaning body) | 96 |
| `Plate_3_BodyBack` | 0.94 x 0.10 x 1.48 (along the leaning body) | 0.94 x 0.16 x 1.50 (along the leaning body) | 96 |
| `Plate_4_FlankRight` | 0.12 x 0.82 x 1.25 (along the leaning body) | 0.14 x 0.80 x 1.06 (along the leaning body) | 94 |
| `Plate_5_FlankLeft` | 0.12 x 0.82 x 1.25 (along the leaning body) | 0.16 x 0.80 x 1.06 (along the leaning body) | 94 |
| `Plate_6_ShoulderGuard` | 0.14 x 1.34 x 1.34 (along the leaning body) | 0.07 x 1.42 x 1.42 (along the leaning body) | 116 |
| `Plate_7_HipGuardLeft` | 0.10 x 1.41 x 1.41 | 0.15 x 1.36 x 1.40 | 60 |

## The eighth plate

`PH_ShepherdCrane_s0_v02_8plates.fbx` is the same model plus one object: `Plate_8_HipGuardRight`, child of `Hips`, pivot at the right hip (right +1.11, up 1.83), a five-sided plate like the left one. Everything else is identical, so swapping the file is the whole change. To rebuild: run `crane_rig2.py` with the environment variable `EIGHT=1`.
