# Level Designer: grey box v07c FBX for the Coder

2026-12-02. The director said yes to the v07 card (v07c, with Inspection Port v01 and lever box v02). This is the file for the "final grey box look".

## The file
- **`ArtSource/Environment/EngineGreyBox/LD_EngineGB_s0_row73_v07c.fbx`**: 64 nodes. Per the new rule it's exported to ArtSource; the Coder moves it into `Assets/_Game/Art/Layout/`.
- Made by `tools/blender/export_ld_engine_greybox_v07c.py`, from trays v05c and the drive in `make_ld_engine_greybox_s0.py`.

## Frame and the mirror rule
- **The same frame and axes as `LD_Trays_Z2_s0.fbx`**:
  - world-aligned: pivot at the engine centre, 1 unit = 1 m, Y up, south = −Z, east = +X;
  - the turn is baked into the meshes, so every mesh node has an identity rotation;
  - the same export settings (−Z forward, Y up, FBX_SCALE_ALL).
- Checked by re-importing both files: all 54 trays nodes match to the millimetre. The only change is the root's name (`Trays_S` → `EngineGB_S`), and no code looks it up.
- **It's one south-face module.** Place it 4 times with `LayoutModels.FaceRot(s)`, exactly like the trays now.

## What's inside
| Group | Nodes | Note |
|---|---|---|
| Trays module v05c | the same 54 as `LD_Trays_Z2_s0` (Basin*, Plate*, PlateLip/Rib/Zone, Gutter*, Stair*, Landing*, StairRail*, StairFoot*, Apron*, LowBay, Pulpit, PulpitPost, PulpitRail, COL_* colliders, empties) | The deck is IN (o −2.0..0). The grey-box `PulpitGrate` slats and the pan are gone; the hole is for Art's Port. The full-deck collider `COL_Pulpit` stays. |
| **New: the flywheel drive** | `Drive_Flywheel`, `Drive_FlyHub`, `Drive_HubBevel`, `Drive_Shaft`, `Drive_ShaftBevelTop`, `Drive_ShaftBevelLow`, `Drive_ShaftBearing`, `Drive_CastWheel`, `Drive_CastAxle`, `Drive_AxleBevel` | Visual only, no colliders. They sit inside the face (the flywheel bay at o −8..−7, the Casting Wheel at o −4.2, under the Port through Art's outline v12 notch). |

**Not inside.** These are Art's own files, already in Unity and placed by code:
- outline `PH_EngineOutline_s0_v12`;
- Gasket `PH_Gasket_s0_v07`;
- lever box `PH_LeverBox_s0_v02`;
- Inspection Port `PH_InspectionPort_s0_v01`.

## Roots (empties)
Face terms are for the south face: a = metres along the face (+ = east), o = metres out from the face line 23.5 (− = into the engine), h = height. In Unity that's x = a, y = h, z = −(23.5 + o).

| Name | a, o, h | Unity south (x, y, z) | Turn | Used by |
|---|---|---|---|---|
| `EngineGB_S` | 0, −23.5, 0 | 0, 0, 0 | none | the module root |
| `Lever_pivot` | +0.74, −1.55, 4.06 | 0.74, 4.06, −21.95 | none | `Layout.LeverSouth` (lever_spot_model 1) and `RelicBuild` |
| `LeverBox_root` | 0, −1.45, 3.9 | 0, 3.9, −22.05 | carries the FBX axis turn, as before | `LeverStand`: Art's lever box v02, zero local |
| `InspectionPort_root` | 0, −1.0, 3.9 | 0, 3.9, −22.5 | the same turn as `LeverBox_root` | `LeverStand`: Art's Port v01, zero local |

## Code placeholders it replaces
- **`Layout.MakeTrays()`** code boxes, on all 4 faces:
  - `Basin_*`, `BasinRim_*` and `Plate_*`;
  - `Stair` (5 blocks each side) and `StairApron`;
  - `Pulpit` and `PulpitLever`.
- These were already replaced whenever `LD_Trays_Z2_s0` loads. v07c is that same module plus the drive. So either:
  - point `LayoutModels.Trays` at `LD_EngineGB_s0` (the prefix doesn't match `LD_EngineGB_Volumes_s0`); **or**
  - keep `LD_Trays_Z2_s0` and add v07c only for its `Drive_*` nodes.

  The Coder's call. The first is simpler: one file.
- **There's no code placeholder for the drive.** The flywheel, shaft and Casting Wheel are new in the game with this file.
- Not mine: the `EngineCore` code boxes (Plinth, Pillar, Crown, Wall, Mouth) are replaced by Art's outline, and the `Gasket.cs` boxes by Art's Gasket.

## Check
- Grey box v07c (outline v12, Gasket v07, trays v05c, lever box, Port, drive): **0 clashes** (`reports/Level Designer - Engine grey box clash report.md`).
- Pictures: `reports/board/img/Level Designer - Grey box engine v07.png` and `reports/board/img/Level Designer - Inspection Port in grey box v07c.png`.
