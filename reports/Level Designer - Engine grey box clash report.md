# Level Designer: engine grey box clash report (wall row 73)

Made by `tools/blender/ld_greybox_clash.py` on `ArtSource/Environment/EngineGreyBox/LD_EngineGB_s0_row73_v03.blend`. Each line is a solid inside a clearance volume it must not touch (Systems' parts list, section C). Volumes are shrunk 0.02 m, so touching doesn't count. All 4 faces are checked; a line lists the faces it happens on.

**2 clashes (8 pairs over the 4 faces).**

| Volume type | Volume | Solid / volume it hits | Faces | Rule |
|---|---|---|---|---|
| Reserve | `VOL_Reserve_CastWheel` | `COL_Engine` | SENW | the Casting Wheel slot and flywheel bay hold only the drive (outline must be cut) |
| Reserve | `VOL_Reserve_Flywheel` | `COL_Engine` | SENW | the Casting Wheel slot and flywheel bay hold only the drive (outline must be cut) |
