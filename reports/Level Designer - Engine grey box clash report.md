# Level Designer: engine grey box clash report (wall row 73)

Made by `tools/blender/ld_greybox_clash.py` on `ArtSource/Environment/EngineGreyBox/LD_EngineGB_s0_row73_v06.blend`. Each line is a solid inside a clearance volume it must not touch (Systems' parts list, section C). Volumes are shrunk 0.02 m, so touching doesn't count. All 4 faces are checked; a line lists the faces it happens on.

**43 clashes (172 pairs over the 4 faces).**

| Volume type | Volume | Solid / volume it hits | Faces | Rule |
|---|---|---|---|---|
| Bot | `VOL_Bot_m1_5` | `VOL_Belt_sfm1` | SENW | a bot spot is free standing room, not on a belt lane |
| Bot | `VOL_Bot_m1_5` | `VOL_Belt_sfm2` | SENW | a bot spot is free standing room, not on a belt lane |
| Bot | `VOL_Bot_p1_5` | `VOL_Belt_sfp1` | SENW | a bot spot is free standing room, not on a belt lane |
| Bot | `VOL_Bot_p1_5` | `VOL_Belt_sfp2` | SENW | a bot spot is free standing room, not on a belt lane |
| Cam3p | `VOL_Cam3p_L_00` | `COL_Engine` | SENW | the 3rd-person camera must not hit anything over the flight above head height |
| Cam3p | `VOL_Cam3p_L_00` | `Step0` | SENW | the 3rd-person camera must not hit anything over the flight above head height |
| Cam3p | `VOL_Cam3p_L_03` | `COL_Engine` | SENW | the 3rd-person camera must not hit anything over the flight above head height |
| Cam3p | `VOL_Cam3p_R_00` | `COL_Engine` | SENW | the 3rd-person camera must not hit anything over the flight above head height |
| Cam3p | `VOL_Cam3p_R_00` | `Step0` | SENW | the 3rd-person camera must not hit anything over the flight above head height |
| Cam3p | `VOL_Cam3p_R_03` | `COL_Engine` | SENW | the 3rd-person camera must not hit anything over the flight above head height |
| Reserve | `VOL_Reserve_CastWheel` | `COL_Pulpit` | SENW | the Casting Wheel slot and flywheel bay hold only the drive (outline must be cut) |
| Reserve | `VOL_Reserve_CastWheel` | `COL_PulpitRail` | SENW | the Casting Wheel slot and flywheel bay hold only the drive (outline must be cut) |
| Reserve | `VOL_Reserve_CastWheel` | `Pulpit` | SENW | the Casting Wheel slot and flywheel bay hold only the drive (outline must be cut) |
| Reserve | `VOL_Reserve_CastWheel` | `PulpitGrate` | SENW | the Casting Wheel slot and flywheel bay hold only the drive (outline must be cut) |
| Reserve | `VOL_Reserve_CastWheel` | `PulpitRail` | SENW | the Casting Wheel slot and flywheel bay hold only the drive (outline must be cut) |
| Walk | `VOL_Walk_stairL_01` | `Step0` | SENW | no collider under 2.0 m over a walk lane, tread or deck |
| Walk | `VOL_Walk_stairL_02` | `Step0` | SENW | no collider under 2.0 m over a walk lane, tread or deck |
| Walk | `VOL_Walk_stairL_03` | `Step0` | SENW | no collider under 2.0 m over a walk lane, tread or deck |
| Walk | `VOL_Walk_stairL_04` | `Step0` | SENW | no collider under 2.0 m over a walk lane, tread or deck |
| Walk | `VOL_Walk_stairL_05` | `COL_Engine` | SENW | no collider under 2.0 m over a walk lane, tread or deck |
| Walk | `VOL_Walk_stairL_05` | `Step0` | SENW | no collider under 2.0 m over a walk lane, tread or deck |
| Walk | `VOL_Walk_stairL_06` | `COL_Engine` | SENW | no collider under 2.0 m over a walk lane, tread or deck |
| Walk | `VOL_Walk_stairL_06` | `Step0` | SENW | no collider under 2.0 m over a walk lane, tread or deck |
| Walk | `VOL_Walk_stairL_07` | `COL_Engine` | SENW | no collider under 2.0 m over a walk lane, tread or deck |
| Walk | `VOL_Walk_stairL_07` | `Step0` | SENW | no collider under 2.0 m over a walk lane, tread or deck |
| Walk | `VOL_Walk_stairL_08` | `COL_Engine` | SENW | no collider under 2.0 m over a walk lane, tread or deck |
| Walk | `VOL_Walk_stairL_08` | `Step0` | SENW | no collider under 2.0 m over a walk lane, tread or deck |
| Walk | `VOL_Walk_stairL_09` | `COL_Engine` | SENW | no collider under 2.0 m over a walk lane, tread or deck |
| Walk | `VOL_Walk_stairL_09` | `Step0` | SENW | no collider under 2.0 m over a walk lane, tread or deck |
| Walk | `VOL_Walk_stairR_01` | `Step0` | SENW | no collider under 2.0 m over a walk lane, tread or deck |
| Walk | `VOL_Walk_stairR_02` | `Step0` | SENW | no collider under 2.0 m over a walk lane, tread or deck |
| Walk | `VOL_Walk_stairR_03` | `Step0` | SENW | no collider under 2.0 m over a walk lane, tread or deck |
| Walk | `VOL_Walk_stairR_04` | `Step0` | SENW | no collider under 2.0 m over a walk lane, tread or deck |
| Walk | `VOL_Walk_stairR_05` | `COL_Engine` | SENW | no collider under 2.0 m over a walk lane, tread or deck |
| Walk | `VOL_Walk_stairR_05` | `Step0` | SENW | no collider under 2.0 m over a walk lane, tread or deck |
| Walk | `VOL_Walk_stairR_06` | `COL_Engine` | SENW | no collider under 2.0 m over a walk lane, tread or deck |
| Walk | `VOL_Walk_stairR_06` | `Step0` | SENW | no collider under 2.0 m over a walk lane, tread or deck |
| Walk | `VOL_Walk_stairR_07` | `COL_Engine` | SENW | no collider under 2.0 m over a walk lane, tread or deck |
| Walk | `VOL_Walk_stairR_07` | `Step0` | SENW | no collider under 2.0 m over a walk lane, tread or deck |
| Walk | `VOL_Walk_stairR_08` | `COL_Engine` | SENW | no collider under 2.0 m over a walk lane, tread or deck |
| Walk | `VOL_Walk_stairR_08` | `Step0` | SENW | no collider under 2.0 m over a walk lane, tread or deck |
| Walk | `VOL_Walk_stairR_09` | `COL_Engine` | SENW | no collider under 2.0 m over a walk lane, tread or deck |
| Walk | `VOL_Walk_stairR_09` | `Step0` | SENW | no collider under 2.0 m over a walk lane, tread or deck |
