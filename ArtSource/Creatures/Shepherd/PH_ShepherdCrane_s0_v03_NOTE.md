# PH_ShepherdCrane_s0_v03: note for the Coder

A look pass on v02. **Everything in `PH_ShepherdCrane_s0_v02_NOTE.md` still holds**: same object names, same tree, same pivots, same clip frame table (Stand 0-1, Walk 2-60, WindUp 61-97, SwingPlant 98-153, HammerLoop 154-202, ArmDead 203-227, Crippled 228-229, WalkHeavy 230-314), same free ranges or slightly more, same 1 m step, same staff drag shoe.

Read back from the FBX: all 32 objects sit and turn exactly as in v02 on 17 test frames (worst difference 0).

## What is new or different

| What | v02 | v03 |
|---|---|---|
| Objects | 32 | 32, none added, renamed or moved |
| Triangles | 5928 | 6368 (8-plate file: 6472) |
| Materials | M_Crane_Frame, Plate, Module, Frost, Core, Glow, Fire | the same, plus **M_Crane_Armour** (texture `T_Crane_Armour.png`, 512 px) and **M_Crane_DrivePaint** (`T_Crane_Yellow.png`, 128 px) |
| Plates 2 to 7 (and 8) | M_Crane_Plate | mostly M_Crane_Armour; their inner face and bosses are M_Crane_Frame |
| Plate_1_Hood | M_Crane_Plate | M_Crane_Armour |
| Module_WalkDrive, Stack_WalkDrive, Module_ArmDrive | M_Crane_Module | some faces now M_Crane_DrivePaint (the rim blocks, the stack collar, the gear teeth) |
| Cage | as v02 | six copper feed pipes added to its mesh (core to each drive) |

- The armour texture is an atlas with its own UVs. Do not tile it. Point filter or bilinear both work; no mip bleeding guard was painted, so keep mips mild.
- `M_Crane_Plate` is no longer used by any face but is still in the file.
- Scheme B is the same model with `T_Crane_Armour_B.png` in place of `T_Crane_Armour.png` (file `PH_ShepherdCrane_s0_v03_schemeB.fbx`, for pictures only).
- `PH_ShepherdCrane_s0_v03_8plates.fbx` adds `Plate_8_HipGuardRight`, the mirror of plate 7, as in v02.

## What the markings mean (for hit feedback and tutorials)

- Words and numbers are in the paint (unit 07, CR-07, FOUNDRY 3, WALK DRIVE, ARM DRIVE, CORE, LATCH, NO STEP, HOT, KEEP CLEAR). All invented for this machine. The paint on the back plate, the right flank door and the left hip guard is laid flipped so it reads true from outside.
- Red triangle on plates 2, 3, 4, 5: the core is behind this plate.
- Yellow and black bands on plate 7 (and 8), yellow and black ring on plate 6: a drive is behind this plate.
- The flywheel rim and the gear teeth carry yellow blocks, so their spin is easy to see. They spin only because the clips turn the objects, as in v02.

Rebuild: `blender -b -P tools/crane_rig3.py -- <this folder> <work folder>`; textures: `python tools/tex11.py <textures folder>`.
