# PH_ShepherdCrane_s0_v02: the Crane after the look pass

Art 2, 1 Jan 2027, order SHEPHERD-10 item 2 (+ the director's add: old machine, clear armour, modules emit). Updated 2 Jan 2027 for two more adds: it must walk on terrain and take a 1 m step, the staff must drag on any ground, and a heavier walk (see the last three sections). Same machine as v01. Read `PH_ShepherdCrane_s0_v01_NOTE.md` first: the tree, the pivots, the hinges and the clip frame table there all still hold. This note only says what is different.

Files here (models and pictures stay on disk, git ignores them): `PH_ShepherdCrane_s0_v02.fbx`, `.blend`, `textures/T_Crane_*.png`, and `PH_ShepherdCrane_s0_v02_8plates.fbx` (see the end). v01 is untouched. Made by `reports/art/enemy-concept-1/tools/crane_rig2.py` (model) and `tex10.py` (textures).

## Weak points first

- NOT opened in Unity. Read back into Blender: the 28 old objects sit and turn exactly as in v01 on 12 checked frames of the old clips (0.0000 off), same parents.
- FOUR NEW OBJECTS, nothing renamed: `Stack_WalkDrive` (mesh, child of `Hips`) and three empties `Emit_Core`, `Emit_ArmDrive` (children of `Body`), `Emit_WalkDrive` (child of `Hips`). None of them is animated; they ride their parent.
- The emits are NOT in the file. They are effects for you to build at the three empties (table below). My pictures and clip fake them with balls.
- The modules and the plates now carry bolts, teeth and spokes, so they are not strictly convex. A convex Mesh Collider wraps them, which is what you want.
- The body plates moved outward 5 to 9 cm (a gap and posts behind them) and are thicker. Pivots did not move. Sizes in the table below.
- The glow strips are part of `Cage`, `Module_ArmDrive` and `Module_WalkDrive`, as material `M_Crane_Glow`. They are not objects.

## What is the same as v01

- The 28 object names, parents, pivots: identical (checked by script against v01).
- The old clips: one take, frames 0 to 229, same table. No frame moved. The heavier walk is a NEW clip after them, `WalkHeavy` 230 to 314, so nothing you built on `Walk` breaks (last section).
- Metres, scale 1, faces -Y in Blender, feet at zero, local X hinges only.

## What changed

- 5928 triangles (v01: 1200). Smooth shading with sharp edges; the FBX carries the normals.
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
| `Emit_WalkDrive` | `Hips` | -0.96 / 3.07 / -0.56 (top of the tall stack; it is on its LEFT) | BLACK SMOKE, rising and drifting back | one thick puff at each footfall (`Walk` frames 12 and 41; `WalkHeavy` frames 242 and 284), a thin trickle otherwise | thick smoke all the time, small flames at the stack | nothing |
| `Emit_ArmDrive` | `Body` | +0.83 / 2.60 / +1.41 (under the front rim of the shoulder guard) | ORANGE SPARKS, falling | 2 a frame while the arm works (WindUp, SwingPlant to frame 126), 1 a frame while the weight is hauled (HammerLoop 161 to 190), a burst of about 14 at the stab (127) and at each blow (154, 202) | sparks all the time; flicker the ring in `M_Crane_Glow` | nothing; glow off |

- With the plates ON the emits still show: smoke above the hip guard, sparks below the shoulder guard, red in the gaps. That is on purpose (the director asked for a leak past the plate edge).
- `M_Crane_Glow` is one material for all glow strips. If the core seam glow and the arm ring must die separately, ask Art 2 to split it in two materials.
- Heat: all three are heat. The stack and the core are the natural heat points for the map.

## Hit shapes: size in the rest pose, metres (right x forward x up; body parts: across x thick x long, along the lean)

| Object | v01 | v02 | v02 tris |
|---|---|---|---|
| `Core` | 0.46 x 0.46 x 0.49 (along the leaning body) | 0.69 x 0.69 x 0.69 (along the leaning body) | 272 |
| `Module_ArmDrive` | 0.86 x 0.99 x 0.99 (along the leaning body) | 0.69 x 1.30 x 1.30 (along the leaning body) | 552 |
| `Module_WalkDrive` | 0.16 x 1.09 x 1.09 | 0.18 x 1.09 x 1.09 | 316 |
| `Plate_1_Hood` | 0.72 x 0.92 x 1.09 (along the leaning body) | 0.80 x 1.22 x 0.65 (along the leaning body) | 20 |
| `Plate_2_BodyFront` | 0.90 x 0.10 x 1.33 (along the leaning body) | 0.92 x 0.22 x 1.33 (along the leaning body) | 96 |
| `Plate_3_BodyBack` | 0.94 x 0.10 x 1.48 (along the leaning body) | 0.94 x 0.16 x 1.50 (along the leaning body) | 96 |
| `Plate_4_FlankRight` | 0.12 x 0.82 x 1.25 (along the leaning body) | 0.14 x 0.80 x 1.06 (along the leaning body) | 94 |
| `Plate_5_FlankLeft` | 0.12 x 0.82 x 1.25 (along the leaning body) | 0.16 x 0.80 x 1.06 (along the leaning body) | 94 |
| `Plate_6_ShoulderGuard` | 0.14 x 1.34 x 1.34 (along the leaning body) | 0.06 x 1.33 x 1.33 (along the leaning body) | 116 |
| `Plate_7_HipGuardLeft` | 0.10 x 1.41 x 1.41 | 0.15 x 1.36 x 1.40 | 60 |

## The eighth plate

`PH_ShepherdCrane_s0_v02_8plates.fbx` is the same model plus one object: `Plate_8_HipGuardRight`, child of `Hips`, pivot at the right hip (right +1.11, up 1.83), a five-sided plate like the left one. Everything else is identical, so swapping the file is the whole change. To rebuild: run `crane_rig2.py` with the environment variable `EIGHT=1`.

## Terrain and the 1 m step (add of 2 Jan)

The director: "Make sure the shepherd can walk on terrain and walk up 1 meter step". You own the motion; this is what the model allows. All numbers are from `tools/range10.py` (it turns the parts and tests the meshes for overlap; contact within 0.5 m of a pivot is the joint itself and is not counted). NOT tested in Unity.

Weak points: a 1 m step is the edge of what the leg can do, not the middle. Lowering the hips makes it worse, not better (second table). The right thigh stops on `Plate_3_BodyBack` when it swings back and up.

Every joint is one hinge about its local X. Lengths, metres: thigh 1.20, shin 1.15, ankle pivot 0.22 above the sole, hip pivot 1.83 above the ground at rest. The knee points BACK (a bird leg).

Free turn from the rest pose, degrees, moving that one joint alone:

| Pivot (object) | One way | The other way |
|---|---|---|
| Hip `Thigh_L` | knee back and up: 92 (stops on Thigh_L against Plate_3_BodyBack) | knee forward and down: 90 (stops on Foot_L against Plate_1_Hood) |
| Hip `Thigh_R` | knee back and up: 60 (stops on Thigh_R against Plate_3_BodyBack) | knee forward and down: 104 (stops on Foot_R against Module_ArmDrive) |
| Knee `Shin_L` | opening (leg straighter): 180 (free all the way) | closing (foot to the front and up): 44 (stops on Foot_L against Rags) |
| Knee `Shin_R` | opening: 180 (free all the way) | closing: 44 (stops on Foot_R against Rags) |
| Ankle `Foot_L` | 162 (stops on Foot_L against Shin_L) | 132 (stops on Foot_L against Shin_L) |
| Ankle `Foot_R` | 178 (stops on Foot_R against Shin_R) | 100 (stops on Foot_R against Shin_R) |
| Waist `Body` | 90 (stops on Plate_1_Hood against Foot_L) | 60 (stops on Plate_3_BodyBack against Thigh_R) |

How high one foot can be put, foot kept level, the other foot on the ground (solved with two-bone IK, then tested for overlap, 0.1 m steps):

| Foot | Foot moved forward, m | Highest clean lift, hips at rest height | Hips lowered 0.25 m |
|---|---|---|---|
| left | -0.4 | 1.2 | 0.9 |
| left | +0.0 | 1.0 | 0.8 |
| left | +0.5 | 1.2 | 1.0 |
| left | +0.9 | 1.6 | 1.5 |
| right | -0.4 | 1.1 | 0.8 |
| right | +0.0 | 1.2 | 0.9 |
| right | +0.5 | 1.3 | 1.0 |
| right | +0.9 | 1.0 | 0.8 |

- On the step the foot can also tip to the slope: on flat ground 60 degrees both ways; with the foot 1 m up, left foot 28 toe-up / 60 toe-down, right foot 32 / 24.
- What changed in the mesh for this (pivots and names did not move): the lower thigh is a FORK and the shin folds into it; the heel is a FORK and the shin drops into it; the right shin's splint moved to the outer face; the heel spurs are shorter; the flywheel, its stack and `Plate_7_HipGuardLeft` sit 3.5 cm further out.

## The staff drags on any ground (add of 2 Jan)

The director: "The staffs need to drag on every ground terrain".

- Hand pivot: `Staff` (child of `Forearm`), a hinge about local X at the grip. It turns FREE ALL THE WAY ROUND, both ways, in the rest pose: nothing touches. The grip is 6.00 m from the tip and 3.00 m above the ground at rest; the staff lies 30 degrees from the ground.
- Tip up 1 m (a bump): turn `Staff` +10.5 degrees. Tip down 1 m (a dip): -11.8 degrees. Both clean, with the arm left as it is. So you can solve it with ONE angle: aim the staff from the grip at the ground point under the shoe.
- Shoulder `UpperArm` (child of `Body`): free 106 one way (hand forward and down), 166 the other (back and up).
- Elbow `Forearm`: free 180 with the hand going forward and down; only 2 the other way (hand back and up, towards the shoulder).
- ONE RULE for the arm: keep the grip at least 0.9 m from the shoulder pivot. Nearer than that, the wrist axle enters `Plate_6_ShoulderGuard`. In the rest pose it is already near that limit, so move the hand away from the shoulder, not toward it. Lengths: upper arm 2.30 m, forearm to the grip 2.05 m.
- The dragged end is now a DRAG SHOE, part of `Staff`: a wedge under the spike, its sole flat on the ground at the 30 degree drag angle, two worn runners bolted on each side. The spike still pokes out in front of it for the stab. On a bump or in a dip the sole tips about 10 degrees, so it rides on its toe or heel; that is meant.
- The `Weight` is slimmer across (0.32 m, was 0.48) so it passes the shoulder guard with air. Its pivot and its slide did not move.
- Old clips, known small faults I may not fix without changing v01's motion: `Forearm` grazes `Plate_6_ShoulderGuard` on 5 frames of `Walk`, and the lamp (`Censer`) passes `Module_ArmDrive` on 11 frames between 104 and 177. `WalkHeavy` has no such frame.

## The heavier walk: clip `WalkHeavy` (add of 2 Jan)

The director: "Make the walk animation heavier too". It is a NEW clip on the end of the same take, so the old `Walk` (2 to 60) still plays as before. Use `WalkHeavy` as the walk from now on.

| | `Walk` (old) | `WalkHeavy` |
|---|---|---|
| Frames | 2 to 60 | 230 to 314 |
| Loop | 58 frames, 2.42 s | 84 frames, 3.5 s; frame 314 is the same pose as frame 230, so play 230 to 313 and loop |
| Ground covered per loop | 1.8 m | 1.8 m (0.9 m a step) |
| Speed | 0.75 m/s | 0.514 m/s |
| FOOTFALL frames | 12 (left), 41 (right) | 242 (left), 284 (right); that is frames 12 and 54 counted from the clip's start |

- Hook the snow print, the thud, the camera shake and the smoke puff on 242 and 284.
- What it does: the foot is lifted slowly to 0.50 m and dropped fast; at each footfall the body sinks 0.25 m and pitches forward, then shudders (two small bounces in the next half second); both feet stand about 0.5 s before the next lift; the staff's shoe stays stuck while the body walks on, then the arm jerks it forward 0.45 m between frames 7 and 15 after each footfall; the lamp swings late.
- Balance rule kept: the walk sinks 0.25 m; the hammer blow sinks 0.26 m and the stab 0.34 m, with more pitch. Shake the camera harder on 127, 154 and 202 than on the footfalls.
- The machine stays in place in the clip (no root motion); move it at 0.514 m/s. The staff jerk is real arm motion in the clip; if you drive the staff end from the ground, keep the stuck-then-jerk beat.
- `WindUp` (61) was built to start from the end of the OLD walk. From `WalkHeavy` cross-fade about 8 frames (0.33 s); my clip does the same.
- `Rags` and the icicles are one rigid object and do not swing; only the lamp swings late. If the rags must swing, that is an effect or a small job for Art 2.
