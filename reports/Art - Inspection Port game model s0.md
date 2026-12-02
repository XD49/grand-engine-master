# Art: the Inspection Port, stage 0 game model (v01, 2026-12-02)
This is the cast-bronze grate in the Pulpit deck's centre strip. It replaces the LD's grey-box `PulpitGrate` slats in the same hole. The Lead gave the go after the GM's clockwise-glyph ruling.

**Sources:**
- GM - Trays, forecourt and smoke fronts v0.md: cast bronze; the four-stroke glyph in four panels, framed by a tick ring.
- GM - Engine details lore list.md: the glyph reads clockwise, like the crank.
- Systems - P2 shelf and the stair moved in.md: D-in is locked; the strip is x ±1.2, o −2.0..0, top 3.9; it is see-through with a solid collider.

## Files
These are not in Assets; the Coder places them.
- `ArtSource/Props/InspectionPort/PH_InspectionPort_s0_v01.fbx` + `.blend`, made by `tools/blender/make_inspection_port_s0.py`. It has 632 verts, 1044 tris and 8 nodes.
- Renders: `ArtSource/Props/InspectionPort/renders/IP_{top,eye,iso}_v01.png`. They show the lever box v02 as the LD places it, a stand-in Casting Wheel, and a 1.8 m Driver.

## Placement
The frame matches `LeverBox_root`: Z up, +Y = into the face, −Y = out (south).
- The pivot is the strip's centre on top: a 0, o −1.0, z 3.9.
- South face: place it at world (0, −FACE + 1.0, 3.9) = (0, −22.5, 3.9), with no rotation. Other faces: yaw it like the lever box.
- It is visual only: the LD's full-deck collider stays.

## Layout
The strip is 2.4 × 2.0 m.
- **Back metre (o −2.0..−1.0): a solid bronze pad, `IP_Pad`.** The lever box (root o −1.45, plinth o −1.84..−1.06) and its throw stand here, and they block the view down anyway.
- **Front metre (o −1.0..0): the Port.** The Master stands here at the F eye.
  - The tick ring (`IP_Ring`, r 0.43..0.48, centred at o −0.5) carries 16 raised ticks for the 16 fires (`IP_RingTicks`). The tick nearest the god is bigger.
  - Inside the ring is the four-stroke glyph as cast bars (`IP_Glyph`): a 0.58 m square of 2 × 2 panels, with open gaps between the bars. Read as the Master faces the god:
    - **far left:** intake (a down chevron, pointing at you);
    - **far right:** squeeze (two bars);
    - **near right:** power (a solid plate, worn-bright bronze, `IP_Glyph_Power`);
    - **near left:** breathe (an up chevron).
    That reads clockwise.
  - Slats parallel to the face (`IP_Slats`, every 0.12 m, with two bearers under them) fill the rest. You look down through them at the Casting Wheel's gate (the outline v12 notch).
- **Colour (metal order, 12-03):** M_IP_Bronze dark bronze #6E5236, M_IP_BronzeDark #5A4230 (the pad), M_IP_BronzeWorn #86673F (the ticks and the power panel). Was #A57A3E / #7A5A30 / #C99A52. No brass on the port (hands do not work it); bronze is darker than the brass on the lever, quadrant and rails, as the GM's holy-bronze rule asks.

## Open
- **The LD:** take out `PulpitGrate` and leave the hole for this model (or keep the slats as the fallback).
- **The GM:** check the look.
- **Stage 1 (later):** the 128 px bronze texture, and wear on the walked panels.

## GM OK (2026-12-02)
- v01 is OK. The clockwise order is right as the Master faces the god, and the big tick toward the god reads as TDC. Bronze darker than the lever's brass is right.
- **The power panel stays solid**, as on the Throw: it is the glyph's one fixed mark, under the Master's front foot, and worn bright. If the Coder's iso check shows the Casting Wheel's gate hidden, open the other three panels wider (fewer or thinner bars). Never pierce power.

## LD OK (2026-12-02)
- In the game on every face (Trays v05c), 0 clashes. PulpitGrate and its pan are gone. The Coder parents the FBX to `InspectionPort_root` (a 0, o −1.0, top 3.9, same turn as LeverBox_root) with a zero local transform.
- The pad covers o −1.95..−1.02, so the lever box plinth and boss sit on solid bronze. The ring covers o −0.98..−0.02, which takes in the Master's stand spot (o −0.4).
- **Rule for later versions:** keep the frame's outer 6 cm rim solid. The LD's rail posts (a ±0.7, 6 cm square) stand on it at o −0.06..0 and o −2.0..−1.94.
- Card sheet: reports/board/img/Art - Inspection Port v01.png (script tools/comfy/make_inspection_port_sheet_v01.py; renders IP_card_master_v01 / IP_card_iso_v01).
