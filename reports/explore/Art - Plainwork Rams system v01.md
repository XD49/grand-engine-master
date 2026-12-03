# Plainwork as Rams would design it — the kit system v01

Art, 2026-12-03. This is a one-time trial pass that the director asked for: "if Dieter Rams designed this factory part, what would it look like".
It needs "a systematic scale where parts line up... same size or same corner rounding size".

**EXCEPTION.** For this pass only, the earlier art rules are set aside: the worn look, the materials, L13/L21, and Plainwork v01/v02.
If this pass doesn't work, we go back to the earlier concepts. This is not a lock.

- **Shapes:** Blender only (`tools/blender/make_art_plainwork_rams_v01.py`), rendered in Eevee.
- **Textures:** procedural (Blender shader nodes). No Codex was used in this pass.

## The kit: every part is built only from these numbers

| Rule | Value | Notes |
|---|---|---|
| **Grid unit U** | **0.25 m** | Every size and height is a whole number of U. The floor grid is 1 m (4U). |
| Corner radius **R1** | **0.125 m** (U/2) | Every body, plinth and big housing. |
| Corner radius **R2** | **0.03 m** | Every panel, plate, label strip, arm bar and control edge. |
| (only 2 radii) | | Round parts (pipes, poles, knobs) are plain cylinders. |
| **Grille** | **holes Ø 62.5 mm (U/4), pitch 125 mm (U/2)** | Square grid. A grille field is always a whole number of U, so the holes start and end cleanly. |
| **Knob K1** | **Ø 0.25 m (U)**, 0.125 deep | Small knobs and push buttons. |
| **Wheel K2** | **Ø 0.75 m (3U)**, 0.125 deep | The hand-wheels. |
| **Label strip** | **62.5 mm high (U/4)**, aluminium | One strip per part. |
| **Type** | **40 mm, one size**, dark grey, lower case | Printed on the strip. |
| **Panel gap** | **10 mm** | Between panels, between doors, and between parts placed side by side. Every body is inset 5 mm from its grid cell. |
| **Plinth** | **U high, inset U/2**, dark grey | Every part stands on one, so every part "floats" the same. |
| **Pipe / pole** | pole Ø U, flue Ø 2U | |

### Datum heights (shared lines)

| Height | What sits on it |
|---|---|
| 0.25 m | Plinth top, on every part. |
| **1.0 m** | **The WORK LINE**: belt top, inserter base top, feeder output, storage input slot. |
| 1.5 m | Feeder top, inserter shoulder. |
| 2.0 m | Storage top. |
| 3.0 m | Smelter top. |
| 5.0 m | Pole top and flue top. |

### Look (the Braun / Rams rules for this pass)

- **Bodies:** light warm grey #E4E3DF.
- **Rails, poles, flue, label strips:** brushed aluminium.
- **Plinths and controls:** dark grey #3A3B3D.
- **Accent:** ONE #F2B226 per part, always on its single main control.
- Grilles of round holes. Calm boxes. No stripes on the parts.
- Clean and new.

## The 6 parts (footprints in U)

| Part | Footprint | Body top | The one accent |
|---|---|---|---|
| Belt segment | 4 x 8U (1 x 2 m) | 1.0 m (work line), rubber band between aluminium rails | Stop knob K1 on the end face |
| Inserter arm | 4 x 4U (1 x 1 m) | Base 1.0 m, turret Ø 2U, arm bar U/2, gripper | Knob K1 on the base |
| Tray feeder | 8 x 4U (2 x 1 m) | 1.5 m, hopper recess on top, output slot on the work line | Push button K1 |
| Smelter | 12 x 12U (3 x 3 m) | 3.0 m, round door Ø 6U, side grille, flue Ø 2U to 5 m | Hand-wheel K2 on the door |
| Storage box | 8 x 8U (2 x 2 m) | 2.0 m, two door panels with a 10 mm gap, handle grooves | Latch knob K1 |
| Power pole | 2 x 2U plinth | Pole Ø U to 5.0 m, cross arm 8U, 2 insulators | Band U/2 high at the work line |

## Renders (`ArtSource/Environment/PlainworkRams/renders/`)

1. **Lineup:** the parts in a row on the grid, three-quarter view.
2. **Elevation:** a front view of the lineup with the datum lines and the U grid drawn over it.
3. **Iso build view:** a small factory layout (feeder → belt → inserter → smelter → inserter → storage, plus poles).
4. **Third person:** behind the 1.8 m hooded Master.
5. **Plan:** the layout from above, with the 1 m grid drawn over it.

Sheet: `reports/board/img/Art - Plainwork Rams v01.png`.
