# Level Designer: engine working grey box s0 (v07c)
2026-12-02. Step 2 and step 3 of the Lead's working grey box brief. **Status: v05 at row 73 (reading 1, locked): tray option A (director-locked) is in. 0 clashes.** The centre plates are unchanged (the bar plate output question is open with Systems and the GM).

Picture: `reports/board/img/Level Designer - Engine working grey box s0 v05.png`. v01–v04 files are kept.

**v07c (2026-12-02): Art's Inspection Port v01 in the deck's centre strip, on every face. 0 clashes.** Picture: `reports/board/img/Level Designer - Inspection Port in grey box v07c.png`.
- Trays v05c: the `PulpitGrate` slats and the pan under them are gone, so you look down through the Port to the Casting Wheel notch. The full-deck collider stays (the Port is visual only).
- New empty `InspectionPort_root` at a 0, o −1.0, deck top 3.9, with the same turn as `LeverBox_root`. The Coder parents `PH_InspectionPort_s0_v01` to it with a zero local transform. The scripts fall back to the slats if the FBX is missing.
- Checked: the pad sits at o −1.95..−1.02, under the lever box plinth (o −1.84..−1.06) and the lever boss (a +0.74, o −1.55). The ring is at o −0.98..−0.02. The Master's stand spot (o −0.4) is on the ring.
- The front and back rail posts (a ±0.7) stand on the Port's frame rim, 0.06 m deep.
- Trays FBX: 54 objects. Clash check: the IsoLimit allow list now includes the Port.

**v07b (2026-12-02): Art's outline v12 (the Casting Wheel notch under the grate, x ±1.2, o −2.0..0, z 1.3..2.2). 0 clashes.** Nothing else changed. Check render: `ArtSource/Environment/EngineGreyBox/renders/LB_place_iso_SW_v07b.png`.

**v07 (2026-12-02): everything together, 0 clashes.** Presentation sheet: `reports/board/img/Level Designer - Grey box engine v07.png`.
- What's in it: Art's outline v11, trays v05b, the P2 shelf, the stairs in the slot, deck IN (o −2.0..0) and lever box v01.
- The lever box is on every face's deck, at the v06b spot.
- The bar bot spots moved to (±5, o 3.5), per Systems' final call.
- Renders: `ArtSource/Environment/EngineGreyBox/renders/PRES_v07_*` (script: scratchpad `pres_v07.py`).

**v06b (2026-12-02): deck D-in locked, lever box placed.** Outline v11 is in. **4 clashes left**, all the bar bot spots (±1.5, o 3.5) on the lanes of front picks ±1/±2 (Systems' call). The stair slot, COL cut and deck-vs-reserve clashes are gone.
- **Deck:** 2.0 m deep (o −2.0..0), per Systems' locked numbers. It's clear of the Casting Wheel reserve.
- **Lever box** (Art `PH_LeverBox_s0_v01`), at the deck's BACK with its face out (south). Picture: `reports/board/img/Level Designer - Lever box placement v01.png`.
  - **Root:** the new empty `LeverBox_root` in the trays FBX, at (a 0, o −1.45, z 3.9), turned 180° about up so the model's front (−Y) faces south. The Coder parents the model under it with a zero local transform.
  - **Lever:** `Lever_pivot` moved to the lever boss (a +0.74, o −1.55, z 4.06), and `VOL_Lever_S` moved with it.
  - **Why:**
    - The factory camera sees the face from both turns that face south.
    - The box's view-shadow falls back into the engine, not over the Inspection Port. Only the gate's top ~0.5 m is behind the box.
    - The player stands in front of it at o −0.4, with an 0.8 m lane to the front rail. That lane also joins the two landings.
  - **F eye:** about (a +0.25, o +0.05, z 5.5), looking at the dial with the Casting Wheel behind.
  - **Turned down:** a side slab, because it would block a stair landing's way onto the deck.
- **B9 (3rd-person camera on the deck):**
  - Clear (3.8 m) facing in, on the slabs and on the landings.
  - With your back to the box, the camera pulls in to about 1.35 m. That's expected, and it doesn't hit the engine.

**v06 (2026-12-02): P2 bar shelf + stairs moved in.** Numbers are from `reports/engine-brief/Systems - P2 shelf and the stair moved in.md`. Picture: `reports/board/img/Level Designer - Engine working grey box s0 v06.png`.
- **Trays v05** (`LD_Trays_Z2_s0.fbx`, re-exported with the deck IN):
  - **The shelf:** `Plinth_shelf` (collider, top 0.5), `Plate_shelf`, `PlateLip_shelf`, `PlateRib_shelf` (ribs at ±1.5) and `PlateZone_iron/any/copper`. **These replace `Plinth_/Plate_/PlateLip_outL/out/outR`, so the Coder needs to know.**
  - **Gutter:** `Gutter_L/R` on the face (o −0.2..0), plus `GutterSpout_m3/0/p3`.
  - **Stairs:** in the face slot at o −1.55..−0.35, foot ±7.5, top ±2.75, landing ±2..2.75. Rails on both sides of the upper half. `StairFoot_L/R` is the ground landing in the slot, and `Apron_` is tile ±8, rows 0–4.
  - **Deck (env `DECK`):**
    - `in` (default, team pick): x ±2, o −2.25..0, with `PulpitGrate` over x ±1.2 (look only; the collider is the full deck), 4 `PulpitPost` on step 0's roof, and front and back rails. The lever is at (0, o −0.75).
    - `balcony`: as v04. It's built as `LD_Trays_Z2_s0_v05_balcony.blend` and its renders, not exported.
- **Volumes:**
  - **Picks:** `VOL_Insert_sf<col>` for the 9 front picks; `VOL_Insert_ss<±5>_r0/r1` for the side picks.
  - **Lanes:** `VOL_Belt_sf<col>` (o 3..5) and `VOL_Belt_ss<±6>`.
  - **Shelf:** `VOL_Mouth_shelf`, and `VOL_Hand_shelf` at −3, 0, +3.
  - **Walk:** the face lane is now on row 5. `VOL_Walk_in` is tile ±8, rows 0–4, and `VOL_Walk_foot` is the foot landing.
  - **Zones:** the low bay / IsoLimit is ±6.5, rows 0–4, nothing over 1.0. The stair no-build is tile ±8, rows 0–4.
  - **3rd-person camera:** o −1.55..+0.45.
  - **Bot spots:** (±1.5, o 3.5).
- **Clash: 43 groups.**
  - **34 wait on Art:** walk (28) and 3rd-person camera (6) against `Step0` / `COL_Engine`. Outline v09 has no stair slot yet (x ±4.6..8.5, o −1.55..0, 0..2.2) and no COL cut under the flight and deck (to 3.0).
  - **5 for Systems:** the deck IN reaches o −2.25, which is 0.25 m into the Casting Wheel reserve (o ≤ −2.0, up to 4.8). The wheel itself is still 0.37 m clear at deck height (front edge o −2.62 at y 3.75). Fix: a deck 2.0 m deep (o −2.0..0), or the reserve front trimmed to −2.25.
  - **4 for Systems:** the bar bot spots (±1.5, o 3.5) sit on the lanes of front picks ±1 and ±2. They're only free when the bot's own line uses lanes −3/0/+3. Keep them as bot-only, or move them to the row-5 walk lane.
  - The rule changes: Insert allows `PlateRib_`/`PlateZone_`; the iso low bay allows the gutter spouts and the deck's grate and posts.

**v05c (2026-12-02): re-run on Art's outline v09, 0 clashes.** Two arches per side at ±11.5 / ±13.5; the hood is ≤ 1.80 and its brow projects 0.3 m over the pit's back strip above 1.52 m. That's clear of every insert volume (top 1.0 m), so it's kept. Renders are `*_row73_v05c.png`.

**v05b (2026-12-02): re-run on Art's outline v08, 0 clashes.** The intake recess is gone, and two Lips arches per tray sit at |a| 11.5 / 13.5 with the hood brow (o 0..0.3, y 1.55..1.97).
- The first run had 16 hits, one per side-feed inserter on row 0 (±10 and ±15): Art's arch frame (o 0..0.12, up to 1.54 m) sits inside the inserter's drop/pick tile.
- That frame sits on the pit's back wall (o 0..0.15), 0.38 m behind where the arm drops (tile centre o 0.5). So the Insert rule now allows `Arch_*`, like the basin itself.
- The hood brow starts at 1.55 m, above every insert volume (top 1.0 m): clear.
- Renders are `*_row73_v05b.png`.

**v05 (2026-12-02): tray option A in, 0 clashes.** Against Art's outline **v07** (recess only the centre bay, mouth arch over each tray) and Gasket v07.
- Trays v04 (`LD_Trays_Z2_s0.fbx`, re-exported): per side one 4×2 twin pit at rows 0–1 (o 0..2), fuel tiles ±11..12 (inner), ore ±13..14 (outer). Floor −0.45, rim +0.10, iron divider at ±12.5, lit lip on the front and both side edges. Names unchanged: `Basin_inL/inR`, `BasinDivider_`, `BasinLip_`, `BasinFuel_`, `BasinOre_` (+ `COL_Basin_*`).
- The `VOL_TraySlot` volumes are gone. New volumes per side (names end `_S`):
  - `VOL_Insert_tf<col>` ×4: front feeds on row 2, columns ±11..14 (own tile + pick row 3 + drop row 1).
  - `VOL_Insert_ts<±10|±15>_r0/_r1` ×4: side feeds on rows 0 and 1; ±10 picks from ±9, ±15 picks from ±16.
  - `VOL_Belt_tf<col>` ×4: belt lanes from row 3 out. Columns ±11, ±12 run through the port to the wall + 6 m; ±13, ±14 stop 2 m short of the wall (piers on ±13..14), so those belts jog in.
  - `VOL_Mouth_trayL/R` (the whole pit is the drop area) and `VOL_Hand_trayL/R` (r 3 m at the tray centre, ±12.5, o 1).
- The volumes FBX is now 127 objects. The eye_mouth renders look at the trays.


**v04 (2026-12-02): 0 clashes.**
- Art's outline **v06**: `COL_Engine` is cut round the Casting Wheel slot and the flywheel bay.
- Art's Gasket **v07**: the wall ends sit exactly at ±12.5.
- Drive looks, from Art's review:
  - the shaft is Ø 0.2 (Systems had 0.15; it's look only), with a bearing block halfway;
  - the gears have chunky teeth: hub pinion 10 and shaft top 10 (1:1); shaft low 8 and axle 16 (2:1).
- The script now takes the newest Gasket for row 73.


**v03 (director: the trays are too small; they must be 2×2 and stick out of the outline):**
- The basins and gutters are left out of the grey box, and the fuel/ore mouths (±10..12) with their inserter, hand and belt volumes.
- New `VOL_TraySlot_L/R_S` (teal): |a| 9.5..16.5, o −2..3. It covers Systems' options A, B and C (`reports/engine-brief/Systems - Intake trays out of the outline.md`).
- Bot spots are Systems' A spots: fuel (±9, o 2.5), ore (±16, o 2.5), bars (±2, o 2.5).
- Stair no-build stays tiles ±6..8 (±5.5..8.5), rows 0–2: column ±9 is the inner side pick-up tile (Systems A, corrected). The face walk lane stops at ±9.5.
- `LD_Trays_Z2_s0.fbx` in Unity is unchanged (plates, stairs, Pulpit still right). Its basins get replaced after the pick.
- **Clash: 2, both Art's `COL_Engine` filling the drive slots** (Art cuts them in outline v06). Every other v02 point is gone with the slot, or fixed by Systems.

## What it is
Every working part of one face, from Systems' parts list (`reports/engine-brief/Systems - Engine grey box parts list.md`), mirrored to all 4 faces, so a test shows nothing blocks anything.
- **Solids:**
  - Art's outline **v05**: the recess, the Casting Wheel slot x ±1.2 o −2..−7.1, and the flywheel bay x ±3.5 o −7..−8.
  - My trays v03.
  - Art's Gasket **v06**, at tile row 73.
  - The flywheel drive (new, mine).
- **Clearance volumes:** see-through, coloured by type, on their own collection.

**v02 changes:**
- Art's real Gasket v06 replaces my placeholder. Its sealed-port rubble is dropped, because the grey box shows every face open.
- The flywheel drive is added.
- The Casting Wheel reserve now matches the slot.
- A drive render is added.
- The clash check is fixed: it had filled in cut holes, which gave false hits on the slots.

The row is still a variable (`GASKET_ROW`). 73 is the locked one; 49 uses Art's v05.

## Flywheel drive (parts list A7/A8, Systems; mine to grey box, Art reviews)
Names `Drive_<part>_S` (copies `_E`, `_N`, `_W`). They're solids in the blend, not exported to Unity yet; tell me if the Coder wants them.

| Part | Numbers (a = along the face, o = out from the face, y = height) |
|---|---|
| `Flywheel` | Ø 6.8, 0.8 thick (o −7.9..−7.1), centre (0, y 4.5), axis along o |
| `FlyHub` | Ø 1.0, o −8.0..−7.0 |
| `HubBevel` | Ø 0.5 pinion on the hub at (0, o −7.0, y 4.5) |
| `Shaft` | Ø 0.15, from (0, o −6.8, y 4.5) to (+0.6, o −4.2, y 3.0) (A8 updated: the top end on the flywheel axis, so both pairs are plain bevels) |
| `ShaftBevelTop` / `ShaftBevelLow` | Ø 0.5 at the top (1:1 with the hub) / Ø 0.4 at the low end |
| `CastWheel` | Ø 3.5, 0.8 wide (a ±0.4), centre (o −4.2, y 3.0), axle along a |
| `CastAxle` / `AxleBevel` | Ø 0.2 axle a ±1.15 / Ø 0.8 bevel at a 0.8..1.0 (2:1, the Casting Wheel slower) |

**One geometry point for Systems/Art:**
- The shaft runs at a +0.6, but the flywheel's axis is at a 0. So the top pair's axes don't meet, and a plain bevel pair can't mesh there: it would need a skew pair.
- In the render the two top gears sit side by side.
- **Fix, my pick:** put the shaft's top end at a 0, just in front of the pinion (o −6.8). The shaft then slants in the plane through the axis, and the top pair is an ordinary bevel pair. The low end stays at a +0.6 on the axle.
- It's a look-only fix; nothing else moves.

## Files
| File | What |
|---|---|
| `tools/blender/make_ld_engine_greybox_s0.py` | Builds the grey box: imports the outline, trays and Gasket; adds the drive and the volumes; mirrors ×4; renders; exports. `GASKET_ROW=73` |
| `tools/blender/ld_greybox_clash.py` | Step 3 clash check: lists every solid inside a volume it must not touch, and writes the report |
| `ArtSource/Environment/EngineGreyBox/LD_EngineGB_s0_row73_v04.blend` | The grey box. Collections: Solids / Volumes |
| `ArtSource/Environment/EngineGreyBox/LD_EngineGB_shapes_row73_v04.json` | Each volume's exact shape (box or cylinder) |
| `ArtSource/Environment/EngineGreyBox/LD_EngineGB_clash_row73_v04.json` | Raw clash pairs |
| `ArtSource/Environment/EngineGreyBox/renders/LD_EngineGB_*_row73_v04.png` | 9 renders: iso_all, iso_S, iso_S_views, plan_S, drive_S, eye_mouth_inL, eye_mouth_inR, eye_plates, eye_pulpit |
| `GrandEngine/Assets/_Game/Art/Layout/LD_EngineGB_Volumes_s0.fbx` | **Unity export: the south-face volumes only** (101 objects under root `GB_Volumes_S`). Unity toggles them; the Coder rotates them for E/N/W, like the trays |
| `reports/Level Designer - Engine grey box clash report.md` | The clash report (made by the script) |
| `reports/board/img/Level Designer - Engine working grey box s0 v03.png` | Board picture (4 views) |

**Solids are not exported again.** They are already in Unity: `PH_EngineOutline_s0_v05.fbx`, `LD_Trays_Z2_s0.fbx` and `PH_Gasket_s0_v06.fbx`.

**Frame:** the same as Art's and the trays: metres, FBX_SCALE_ALL, forward −Z, up Y, world-aligned south (Unity −Z), pivot at the engine centre.

## Volumes (names `VOL_<Type>_<id>_S`; copies `_E`, `_N`, `_W`)
| Type | Colour | Parts list | Shape |
|---|---|---|---|
| Insert | yellow | B1 | own tile + front + back, 0.1–1.0 m, at every mouth |
| Mouth | orange | B2 | the 1 × 1 drop tile at the face |
| Belt | grey | B3 | 0.12 m lanes: fuel/ore ±10, ±11, ±12 out to the wall + 6 m; bars −4, −3, −1, 0, 1, 3, 4 out to o 4.5 |
| Walk | green | B4 | face lane, each stair tread + 2.0 m, landings, Pulpit deck |
| Hand | cyan | B5 | r 3 m cylinder at each mouth |
| Lever | blue | B7 | r 1.5 ring at (0, o 0.9). F works only here (B6 = B7, locked) |
| IsoLimit | white | B8 | low bay: nothing over 0.5 m (stairs and Pulpit allowed); within 7 m of the face: nothing over 4.9 m |
| Cam3p | lilac | B9 | 3rd-person camera space over the flights, every 3 treads, head + 1.8..4.4 m |
| NoBuild | red | B11 | stair feet ±5.5..8.5 rows 0–2; the bay ±5 rows 0–3 |
| Bot | purple | B12 | standing spots (±10.5, o 3), (±11.5, o 3), (0, o 3), r 0.35 h 1.8 |
| Reserve | pink | A7/A8 | Casting Wheel slot a ±1.2, o −7.1..−2.0, y 1.0..4.8; flywheel bay a ±3.5, o −8..−7, y 1..8. Only `Drive_*` may be inside |

**B10 (the F x-ray view) is not built.** It waits on the C3 camera numbers from the code.

## Clash check v02 (row 73, before the slot): 23 clashes, the same on all 4 faces. v03: 2 left (point 4)
The full list is in `reports/Level Designer - Engine grey box clash report.md`. Volumes are shrunk 0.02 m, so touching faces don't count. Box colliders also count when a volume sits inside them.

1. **Bot spots stand on belt lanes (9). For Systems.**
   - (±10.5, o 3) is on belts ±10/±11; (±11.5, o 3) on ±11/±12; (0, o 3) on bar belt 0.
   - Suggestion: (±8.8, o 2.5) and (±2, o 5).
2. **The ±12 ore mouth's inserter back tile is inside step 0 (4).**
   - The recess ends at ±11.5, so the back tile (o −1..0, a 11.5..12.5) hits `Step0` and `COL_Engine`.
   - **My pick:** Art widens the recess to ±12.5. Alternatives: Systems moves that mouth to ±11, or that inserter gets no back tile.
3. **Belts ±12 touch the wall pieces (8). For Art: 5 cm.**
   - The v06 pieces' footing ends at a ±12.45, not ±12.5, so it sits 5 cm inside the port's edge tile, where the ±12 ore belt runs.
   - Fix: trim the piece ends to ±12.5.
4. **`COL_Engine` fills the slots (2). For Art.**
   - The engine collider is one solid box (±23.5, 0..3 m), so the Casting Wheel slot and the flywheel bay are inside it.
   - The meshes are cut correctly (`Step0`/`Step1` are clear).
   - Fix: split `COL_Engine` around the slot and the bay, or accept it if nothing needs to enter there (the camera does for the F view).

**Clear:**
- walk lanes, treads and the deck; belts against the engine and no-build; the lever ring; the 3rd-person camera; both iso limits;
- the inserters at ±10 and ±11, and the bar mouths;
- the drive inside its slot and bay.

## Notes
- **Art (review):**
  - Do the outline v05, the trays v03 and the Gasket v06 sit right together?
  - Points 2, 3 and 4.
  - The drive look (render `drive_S`).
- **Coder:** the volumes FBX has the same names as the shapes JSON. `vol_kind` is a custom property on each object, and is also the second part of the name. Trigger-only.
- **Systems:** points 1 and 2, and the top bevel geometry.
- **Re-run:** `GASKET_ROW=73 blender -b --factory-startup --python tools/blender/make_ld_engine_greybox_s0.py`, then the same with `ld_greybox_clash.py`.
