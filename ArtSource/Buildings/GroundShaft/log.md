# Ground Shaft kit, stage 0 grey box v01 (Level Designer, 2026-12-06)

Working names. Spec: Systems "Fuel tiers and freeze rule v04" (f), (h), (j); "M1 on one page v03" section 7. Built headless (the home PC was busy, so there are no Blender renders yet; the sheet is matplotlib).

| file | what |
|---|---|
| `PH_GroundShaft_s0_v01.fbx` | (1) straight shaft, one 1 m tile, laid by the metre along +Z |
| `PH_BevelBox_L_s0_v01.fbx` | (2) Bevel Box, 90° turn: in S (-Z), out E (+X) |
| `PH_BevelBox_T_s0_v01.fbx` | (2) Bevel Box, T split: in S, out E + W |
| `PH_BeltTunnel_s0_v01.fbx` | (3) Belt Tunnel, ONE end; the pair = this + a copy turned 180° on the far side of the gap (1-4 tiles) |
| `PH_ShaftTakeoff_s0_v01.fbx` | (4) take-off: the first tile out of an Engine face socket |
| `PH_GroundShaft_kit_s0_v01.blend` | all five, side by side |
| `LD - Ground Shaft kit s0 v01 sheet.png` | one-page sheet: top views with sizes, side view, an example run with the warm strip |
| scripts | `tools/blender/make_ld_groundshaft_s0.py`, `tools/level/ld_groundshaft_sheet.py` |

## For the Coder
- **Origin** = tile centre on the ground. Tile centres are whole metres (`Grid.ToTile` rounds).
- Blender +Y = Unity **+Z** = the run direction (axis_forward -Z, up Y). Rotate the piece in 90° steps for the other directions.
- **Heights:** shaft axis 0.42 m; every piece tops at **0.60 m** = `shaft_ground_h` (hop, blocks walking). Only the take-off's bronze socket block, against the face, is 0.9 m (crown 1.02).
- **Colliders:** `COL_*` boxes (wire display). Shaft, Bevel and Take-off take the full tile × 0.6 m. The take-off adds a block collider up to 0.9 m at the face. The Belt Tunnel collider covers **only the hood half**, so the belt half stays like a normal belt.
- **Empties:**
  - `SHAFT_In` / `SHAFT_Out` / `SHAFT_Out_A` / `SHAFT_Out_B` at the tile edges, at axis height, for chaining.
  - `SHAFT_Spin` marks the rod axis; spin the `Rod` group about the run axis. The yellow key bar shows the turning.
  - `GEAR_Spin` is on the bevel lid; spin the bronze sun-wheel about Z.
  - `BELT_In`, `BELT_Under` (the dive point, 0.25 m under ground).
  - `FACE_Plane`: the take-off's back = the Engine face plane, at local -0.5.
- **Budgets (tris):** shaft 120, Bevel L 176, Bevel T 200, Belt Tunnel end 120, Take-off 248.
- The take-off's socket block sinks 0.2 m into the face stone (visual only).

## Warm strip (drawn on the sheet)
- Coal (all of M1): the shaft tile + 1 tile each side = **3 m**.
- Later fuels, dashed on the sheet: Pitch 5, Spirit 7, Primer 9.
- The strip's reach shrinks with the ring: reach × R / R_full.

## Open: face sockets (the Lead decides with the playtest A fix list)
- **Options:**
  - **A:** one socket per face, at the face centre.
  - **B:** two per face, at x ±18..20 along the face. They sit outside the Z2 trays (±11..14) and inside the face corners (±23.5).
  - **C:** any face tile.
- **LD pick: B.**
  - A sends the first S shaft straight down raid 1's lane and fences the tray/shelf/stair apron.
  - C lets the player do the same.
  - B keeps that apron clear and still gives a short run to the ring-0 iron (yard check v01, finding 6).
- **Locks it touches:**
  - sys-engine-trays-sym (the Z2 trays at ±11..14);
  - the stairs-in no-build (stair foot tiles ±8, rows 0-1);
  - the Engine v03b face art, which needs two bronze socket blocks per face. The W face (the Drive End) gets the deepest ones, per the lore.

## Other open items
1. The take-off is made for any tile against a face, so it fits any socket call.
2. **Bevel Box height:** I kept it at the 0.6 hop line like the shaft. The spec gives no height.
3. **Shaft Tunnel and Long Shaft gantry:** not in this job (hour ~2:00 and ~3:00). Ready to do them next.
4. Workbench stills: waiting for the Lead to say the PC is free.
