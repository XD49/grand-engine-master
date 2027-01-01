# PH_ShepherdCrane_s0_v01: the Shepherd "Crane", block model for the fight room

Art 2, 1 Jan 2027, order SHEPHERD-10 item 1. Stage 0: plain blocks. Shape, size and hit areas are right; the look is not made yet.

Files in this folder (models stay on disk, git ignores them): `PH_ShepherdCrane_s0_v01.fbx`, `PH_ShepherdCrane_s0_v01.blend`. Made by `reports/art/enemy-concept-1/tools/crane_rig.py`; run it again to rebuild both.

## Weak points first

- NOT opened in Unity. I read the FBX back into Blender and every part and frame matched (0.00 m off). If the import looks wrong, tell the Lead.
- The clips are ONE take on one timeline. Cut them in the Unity import settings with the frame table below.
- 7 plates, not 8: the right hip has no guard, only a bare bearing cap (part of `HipShaft`). This is my proposal; the director has not seen it.
- `ArmDead` and `Crippled` are my own poses, not seen by the director.
- No break animation. A plate is one solid object: hide it, or swap it for your own falling pieces.
- The walk is in place. The film moved at 0.75 m/s.

## Import

- Metres. Scale 1. In Blender it faces -Y with Z up, the usual way, so it should face +Z in Unity. Tick "Bake Axis Conversion" if the root comes in turned.
- Animation type Generic. No bones, no skin: every part is a rigid object in a tree. 24 frames a second.
- Every hinge turns about the part's own left-right axis (local X) only. `Weight` only slides along the staff. `Hips` only moves.
- Five materials, flat colours, so you can tell the groups apart: `M_Crane_Frame`, `M_Crane_Plate`, `M_Crane_Module`, `M_Crane_Core`, `M_Crane_Fire`.
- 1200 triangles in all, 28 objects.

## The tree

```
Crane                      root, at the feet, never moves
  Hips                     rises and sinks with each step
    HipShaft               mesh, frame
    Module_WalkDrive       the flywheel on the LEFT hip; spins in Walk
    Plate_7_HipGuardLeft   covers the walk drive
    Thigh_L > Shin_L > Foot_L
    Thigh_R > Shin_R > Foot_R
    Body                   the torso tilt
      Cage                 mesh, frame: the torso cage
      Core
      Rags                 strips under the breastplate; hide them with plate 2 if you like
      Plate_1_Hood, Plate_2_BodyFront, Plate_3_BodyBack, Plate_4_FlankRight, Plate_5_FlankLeft
      Module_ArmDrive      the drum at the RIGHT shoulder
      Plate_6_ShoulderGuard  covers the arm drive
      UpperArm
        Censer > Censer_Fire   the lamp on its chain
        Forearm
          Staff
            Weight         slides along the staff
```

## What breaks, and which plate hides what

| Object | What it is | Under it / what it does | Shape |
|---|---|---|---|
| `Core` | core | the thing to kill | ball, 0.54 across |
| `Module_ArmDrive` | kinetic module | KINETIC MODULE 1: turns the arm | drum, 1.00 across, 0.86 long |
| `Module_WalkDrive` | kinetic module | KINETIC MODULE 2: drives both legs | wheel, 1.09 across, 0.16 thick |
| `Plate_1_Hood` | armour plate | nothing | wedge, about 1.09 long, 0.72 wide, 0.92 deep |
| `Plate_2_BodyFront` | armour plate | the core, from the front | slab, 1.33 long, 0.90 wide, 0.10 thick |
| `Plate_3_BodyBack` | armour plate | the core, from behind | slab, 1.48 long, 0.94 wide, 0.10 thick |
| `Plate_4_FlankRight` | armour plate | the core, from its right | slab, 1.25 long, 0.82 wide, 0.12 thick |
| `Plate_5_FlankLeft` | armour plate | the core, from its left | slab, 1.25 long, 0.82 wide, 0.12 thick |
| `Plate_6_ShoulderGuard` | armour plate | the ARM DRIVE | disc, 1.35 across, 0.14 thick |
| `Plate_7_HipGuardLeft` | armour plate | the WALK DRIVE | disc, 1.41 across, 0.10 thick |

- Core: ONE. Behind four body plates. Breaking a body plate opens a window on that side only.
- Kinetic modules: TWO. Arm drive at the RIGHT shoulder, walk drive at the LEFT hip.
- Arm drive broken: play `ArmDead`. No more blows, no more rollers woken. It can still walk.
- Walk drive broken: it cannot walk. `Crippled` is the held pose. It can still hammer from there (no clip for that yet).
- Hit shapes: use each object's own mesh as a convex collider (12 to 124 triangles each), or the boxes in `reports/art/enemy-concept-1/HIT_SHAPES.md`.

## Clips

| Clip | First frame | Last frame | Seconds | Loop | What |
|---|---|---|---|---|---|
| `Stand` | 0 | 1 | 0.04 | no | rest pose: standing, staff carried, its foot dragging behind |
| `Walk` | 2 | 60 | 2.42 | yes | heavy walk, in place. Move the root 0.75 m/s. The left foot lands at frame 12, the right at 41 |
| `WindUp` | 61 | 97 | 1.50 | no | stops, steps back, sinks, pulls the staff back. Starts where Walk ends |
| `SwingPlant` | 98 | 153 | 2.29 | no | the twirl over the top, the stab, then the first drop of the weight. Follows WindUp |
| `HammerLoop` | 154 | 202 | 2.00 | yes | one blow every 2.0 s. The blow is the FIRST and the LAST frame: wake one roller there |
| `ArmDead` | 203 | 227 | 1.00 | yes | arm drive broken: arm hangs, staff lies in the snow, the lamp sways |
| `Crippled` | 228 | 229 | 0.04 | no | walk drive broken: sunk and leaning on the planted staff (a held pose) |

- The staff hits the ground in `SwingPlant` at frame 127. Shake and snow there.
- Order in a fight: `Walk` (loop) > `WindUp` > `SwingPlant` > `HammerLoop` (loop).
- Nothing plays the way back from planted to walking. Blend to `Stand` for now.

## Every object

Right / up / forward in metres from the point between the feet, at the rest pose. + right is the machine's own right.

| Object | Parent | Pivot at rest: right / up / forward | Own size | Triangles |
|---|---|---|---|---|
| `Crane` | - | -0.00 / 0.00 / -0.00 | empty, a pivot only | 0 |
| `Hips` | Crane | -0.00 / 1.83 / -0.00 | empty, a pivot only | 0 |
| `Body` | Hips | -0.00 / 1.83 / -0.00 | empty, a pivot only | 0 |
| `Module_WalkDrive` | Hips | -0.92 / 1.83 / +0.00 | wheel, 1.09 across, 0.16 thick | 124 |
| `Thigh_L` | Hips | -0.65 / 1.83 / +0.00 | 0.46 / 1.42 / 1.07 | 40 |
| `Thigh_R` | Hips | +0.65 / 1.83 / -0.00 | 0.46 / 1.06 / 1.42 | 40 |
| `Shin_L` | Thigh_L | -0.65 / 0.79 / -0.60 | 0.34 / 0.88 / 1.18 | 12 |
| `Shin_R` | Thigh_R | +0.65 / 1.23 / -1.04 | 0.34 / 1.18 / 0.86 | 12 |
| `Foot_L` | Shin_L | -0.65 / 0.22 / +0.40 | 0.63 / 0.30 / 1.50 | 16 |
| `Foot_R` | Shin_R | +0.65 / 0.22 / -0.50 | 0.63 / 0.30 / 1.50 | 16 |
| `UpperArm` | Body | +1.09 / 3.14 / +1.09 | 0.41 / 2.59 / 0.62 | 64 |
| `Forearm` | UpperArm | +1.09 / 4.87 / +2.60 | 0.86 / 2.49 / 1.16 | 64 |
| `Staff` | Forearm | +1.56 / 3.00 / +1.91 | 0.57 / 3.97 / 6.01 | 112 |
| `Weight` | Staff | +1.56 / 2.60 / +1.21 | 0.60 / 0.97 / 1.08 | 12 |
| `Censer` | UpperArm | +0.75 / 4.87 / +2.60 | 0.32 / 2.00 / 0.32 | 28 |
| `Cage` | Body | -0.00 / 1.83 / -0.00 | 0.89 / 2.40 / 0.85 | 332 |
| `Core` | Body | +0.00 / 2.51 / +0.53 | ball, 0.54 across | 20 |
| `Rags` | Body | +0.00 / 2.24 / +0.99 | 0.70 / 2.05 / 0.77 | 60 |
| `Plate_1_Hood` | Body | +0.00 / 3.39 / +1.72 | wedge, about 1.09 long, 0.72 wide, 0.92 deep | 16 |
| `Plate_2_BodyFront` | Body | +0.00 / 2.21 / +0.88 | slab, 1.33 long, 0.90 wide, 0.10 thick | 12 |
| `Plate_3_BodyBack` | Body | +0.00 / 2.81 / +0.15 | slab, 1.48 long, 0.94 wide, 0.10 thick | 12 |
| `Plate_4_FlankRight` | Body | +0.51 / 2.51 / +0.52 | slab, 1.25 long, 0.82 wide, 0.12 thick | 12 |
| `Plate_5_FlankLeft` | Body | -0.51 / 2.51 / +0.52 | slab, 1.25 long, 0.82 wide, 0.12 thick | 12 |
| `Module_ArmDrive` | Body | +0.88 / 3.14 / +1.09 | drum, 1.00 across, 0.86 long | 44 |
| `Plate_6_ShoulderGuard` | Body | +1.39 / 3.14 / +1.09 | disc, 1.35 across, 0.14 thick | 28 |
| `HipShaft` | Hips | -0.00 / 1.83 / -0.00 | 1.82 / 0.60 / 0.57 | 72 |
| `Plate_7_HipGuardLeft` | Hips | -1.11 / 1.83 / +0.00 | disc, 1.41 across, 0.10 thick | 28 |
| `Censer_Fire` | Censer | +0.75 / 3.21 / +2.60 | 0.22 / 0.26 / 0.22 | 12 |
