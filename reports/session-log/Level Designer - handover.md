# Level Designer: handover (2026-12-02, round 6, trays v02)

## Round 8 (2026-12-02)
- **Trays v03:** dropped MouthArch/MouthValve (Art's outline owns the arches); re-exported `LD_Trays_Z2_s0.fbx` (49 objects, world-aligned south, 180° in the mesh).
- **Gasket twice as far v2:** ore moves out with the wall (director: "some stay in, some out"). Reading 1 (pick, Systems D1): row 73, ring 0 and 1 in, ring 2 56-66 out, map ±120. Card v81 waits for the director.
- **Working grey box s0 v01** (`reports/Level Designer - Engine working grey box s0.md`): `tools/blender/make_ld_engine_greybox_s0.py` (`GASKET_ROW`, built 73) + `tools/blender/ld_greybox_clash.py`. 19 clashes, all 4 faces: bot spots on belts (Systems), ±12 mouth back tile in step 0 (pick: Art widens recess to ±12.5), reserves inside the outline (Art's slots). B10 x-ray not built (waits for C3 numbers).
- **Director locked reading 1** (row 73). Build sheet section 0 has the numbers (+ Systems: front = max(wall+35, ring2+6), `foundation_wall_cost_mult` 0.35, ring 2 power at stage 5).
- **Grey box v02:** Art's Gasket v06 (seals dropped), flywheel drive `Drive_*` (mine, Systems A7/A8), drive render, clash check fixed (loop_triangles; box colliders count if a volume sits inside). 23 clashes. Top bevel point to Systems (shaft at a +0.6 misses the flywheel axis; pick: top end at a 0).
- O1 blob rule confirmed to Art (+ nuggets stay within the 1 m pad).
- **Director: trays too small** (want 2x2, out of the outline). Systems leads the trays-out card (`reports/engine-brief/Systems - Intake trays out of the outline.md`, pick A twin 4x2 at +-11..14 rows 0-1). My read sent: ±10 side column is belt-only (±9 no-build); ore lanes ±13..15 meet the piers. The ±12.5 recess widening is dropped.
- **Grey box v03:** trays = `VOL_TraySlot` (|a| 9.5..16.5, o -2..3), basins/gutters/intake mouths left out, Systems A bot spots, no-build ±5.5..9.5. Clash 2 (Art COL_Engine). Art reviewed v02 OK. File list sent to the Lead.
- Read on trays-out sent: ✓ A (Systems corrected: no-build ±6..8, ±9 is a pick-up tile, 8 points per side). A8 shaft now from (0, o −6.8, y 4.5). Section 0 map wording: 240 × 240 (±120).
- **Grey box v04:** outline v06 + Gasket v07 → 0 clashes. Drive looks per Art (shaft 0.2 + bearing, toothed bevels 10/10, 8/16). Blob rule addition applied by Art (ore patches v08).
- **Next:** after the trays pick, build the trays (v04 trays script + FBX), put the mouths back in the grey box, re-run the clash check.

## Round 7 (2026-12-02)
- Director (play test): Gasket ~twice as far. Options doc: reports/Level Designer - Gasket twice as far.md, picture ...Gasket twice as far.png, script tools/level/ld_gasket_far.py. Pick: reading 1 = wall row 73 (49 m out), court 147, 8 x 57 tiles, ring 2 -> 56-66 m out, map +-120, new knob front_wall_gap_m 35, field_base_m stays 46. Reading 2 = row 97, court 195, needs ring 3, map +-150. Sent to Systems for the mechanic check and to the Lead. The working grey box frame waits on this pick.
- Director LOCKED the 25 m port: wall on tile row 49 (48.5..49.5), port tiles -12..+12, 8 pieces of 33 tiles (+-12.5..45.5), corners tiles +-46..49 open, court 99 m. Build sheet section 4 + ore band [48.5, 49.5] updated; field_base_m 46 and ore knobs unchanged. Trays fit (x +-11.5 inside +-12.5), no re-export.
- NEXT (Lead, director-approved): full WORKING grey box of the engine, step 2. Inputs: Systems' parts list (Systems leads), Art's PH_EngineOutline_s0_v02 (2 m open recess) and PH_Gasket_s0_v05 as references, same frame. Solid parts as grey boxes plus see-through clearance volumes (inserter reach, belt lanes, walk paths, hand reach, F/lever stand, camera views, no-build) in their own collection, coloured by type and exported separately. One face, mirrored to 4. Step 3: a clash-check script in tools/blender/ that reports each solid inside a volume it must not touch. Renders: iso, plan, and eye level at each mouth and at the Pulpit. Art reviews; then the file list goes to the Lead. Trays v02 becomes part of it.

## Round 6: layout 3D (Lead rule 17: no layout geometry in code)
- Built the Z2 trays stage 0 grey box in Blender 5.1 ("C:/Program Files/Blender Foundation/Blender 5.1/blender.exe"): tools/blender/make_ld_trays_z2_s0.py -> GrandEngine/Assets/_Game/Art/Layout/LD_Trays_Z2_s0.fbx (+ blend and renders in ArtSource/Environment/Trays). Sheet: reports/Level Designer - Z2 trays grey box s0.md; picture: Level Designer - Z2 trays grey box s0.png.
- Format sent to the Coder (metres, forward -Z, up Y, pivot at the engine centre, south face only, COL_ colliders); waiting on their OK.
- Joins sent to Art: belt lanes at +-10/+-11 (OK), and the engine face needs a recess x +-11.5, 1.6 deep, about 1.9 high.
- Open for Systems: no-build under the low flight -> stair_apron_along 3?
- Build line A: no 3D (live LineRenderer overlay).
- v02 DONE (Systems' fix list, reports/engine-brief/Systems - Z2 trays grey box review.md): basins sunk (rim 0.10, floor -0.45), plates 0.50 dishes, all in a 2 m open recess (o -2..0), sloped gutter 1.2->0.6, mouth arches + valve bands, lit brass lips, apron +-5.5..8.5, treads 0.25 + thin stringers (2.2 m clear at x 5.5), colliders stop at o 0 except stairs/rails/Pulpit. FBX same path (53 objects), blend _v02, renders _v02 (+ basin close-up), picture '... grey box s0 v02.png'. Next: Art updates the outline FBX recess; the Coder needs ground holes for the basin pits. The port width (25 m vs 23 m) is with the director.

**State:** ld-buildline **A is locked**. The build sheet for the Coder is done: `reports/Level Designer - Phase 1 build line symmetric.md` (sections 1 build line, 2 ore distance, 3 patch shape, 4 the Gasket v04). Waiting on Art's in-game blob look. Landmarks (job 6) wait for the Lead's go.

## Round 5 (2026-12-02)
- Director on ld-buildline: A, but "the ore patch is too close to the wall". On art-frost-crust-r3: the square patch "looks very cheap".
- **Ore distance:** new knob `ore_gasket_clear_m` 5 (patch grown by the pad, square distance to the band 48–49; also guards the corners). `ore_ring0_min/max_m` 14.5/16.5 (was 14/20), `ore_ring1_min_m` 32 (was 30). All inside L2's bands. L2 preset row in Layout.cs should follow.
- **Patch shape:** `patch_look` 1 blob (pick; 0 squares, 2 cluster), `patch_pad_m` 1.0, `patch_noise` 0.15, `patch_scatter_n` 4. Look only; drills still on the vein squares. Rule sent to Art (asked for the in-game look on the frost r3 slot, frozen + thawed).
- Pictures: `Level Designer - ore further from the wall.png`, `Level Designer - ore patch shapes.png` (script `tools/level/ld_patch.py`).
- If Art wants a bigger pad: `ore_ring0_max_m` = 24.5 − 5 − 2 − pad.

## Locked by the director (`Studio - Locked.md`)
- **ld-map-rings: L2.** The ore stays put when the engine is 2×.
- **ld-start-area: S2.** The court is symmetric on every face.
- **ld-raid-routes: R3 smoke fronts.**
- **ld-court-r3:**
  - **Port B:** the Gasket on every face, with one 24 m intake port per face (not the triple port).
  - Frozen ore and R3 as drawn.
  - **"The phase 1 buildable layout is not symmetric: fix it."**
  - Watch the trays: sys-engine-trays wants Y2 symmetric, with stairs from both sides.
- **sys-engine-trays: Z2 twin basins, LOCKED** (±10..11, fuel inner, ore outer; stairs ±7..8 both sides).
- **ld-yard-symmetric v1: REVISE.** The director meant the highlighted build line, not the ore.
- **Frost crust look:** reopened ("needs textures"). Art redoes it. Frozen ore itself stays locked.

## Waiting for the card: ld-yard-symmetric v2 (sent 2026-12-02)
- **Doc:** `reports/Level Designer - Phase 1 build line symmetric.md`. Picture: `Level Designer - phase 1 build line today vs symmetric.png`. Script: `tools/level/ld_field.py`.
- **Cause:**
  - the line is the power field outline (`Power.cs` Make/Tick): a 59 × 22.5 m box drawn only on open faces;
  - in phase 1 it's on one face only, and 2 open sides make an L with a notch;
  - nothing else limits building (Builder.Check).
- **Options:**
  - A ★: a square ring out to 46 m, split on the diagonals; the open quarter lit, sealed quarters dashed and dim;
  - B: the whole ring powered;
  - or keep today's box.
- Ore unchanged in all of them.

## Superseded: the v1 yard draft (moved the ore; not what the director meant)
- **Z2 version is ready:**
  - pictures `... phase 1 yard now vs symmetric (Z2).png` and `... court with port B (Z2).png`;
  - section "Z2 version" in the yard doc.
- **Systems' final Z2:** basins at ±10..11, so the **port is back to 24 m**.
  - Inner pairs coal + iron, mirrored at ±10.5, 16 m out; outer copper | iron at ±24, 19 m out.
  - **If Z1:** the original split (coal on the fuel side, iron on the ore side) with 24 m.
- `ld_sym.py` now writes the (Z2) files. The non-Z2 pictures are the older 25 m draft.
- **Art:** told 24 m, 8 pieces of 33.5 m (268 m).
- The Lead said: no new draft until the director answers.

## Sent (earlier)
- **Systems:** sent their Z2 numbers, and I asked them for a symmetric port; done: the port is tiles −12..+12.
- **Art:** the corrected numbers: port 25 m centred (tiles −12..+12), corners 6 m, 8 pieces of 33 m (264 m).

## Earlier work (still valid where not replaced)
- `Level Designer - Ore rings and map size.md` (L2).
- `Level Designer - Start area v1.md`: the lessons.
- `Level Designer - Start area v2.md`: the court. The ports section is replaced by port B.
- `Level Designer - Raid routes v2 (R3 smoke fronts).md`: R3. The names are the Gasket and the Blow-by.
- Systems' R3 numbers (a proposal): `reports/Systems - R3 smoke fronts numbers.md`, with `gap_cap` 6, `front_holes_max` by tier and so on.
- **Art:**
  - Gasket grey box: `Art - Forecourt wall v0.png`. It now needs port B.
  - Blow-by looks: B is the pick (stacks stay up; one pair per front on big raids).
  - Frost crust looks v0: being redone.

## Settled with Systems
- flush ore;
- 2 iron : 1 coal;
- no ore on stair aprons;
- the bot reads the knobs;
- edge spawn, about 14 s walk-in;
- `start_belts` 24;
- foundation walls at half price.

- 2026-12-02: **trays v04** (A, director-locked: 4x2 twin pit per side at rows 0-1, fuel +-11..12, ore +-13..14) re-exported to `LD_Trays_Z2_s0.fbx`; **grey box v05** with tray feed volumes (front row 2 cols +-11..14, sides +-10/+-15 rows 0-1), slot removed, against outline v07 + Gasket v07: **0 clashes**. Plates untouched (bar plate output open: Systems + GM). Art to ask about frozen ground round frozen veins.

- 2026-12-02: read for Systems' bar plates P1: OK, but the ±7 drop tiles under the flight only clear 0.78–1.37 m (step colliders), so belt/splitter only (≤ 0.75 m). Bot spots (±2, o 3.5) clear. Row 2 is no longer a walk lane (walk B4 moves to row 5 in v06). P1 goes into grey box v06 after the director picks.
- 2026-12-02: read for Art's frozen ground: B (sealed quarter) is my pick if ring 1 stays out of the sealed quarters (its 160° fan crosses the diagonals) and the melt runs from the face outward with the power radius, not from the port. A is the fallback.

- 2026-12-02: director picked bar plates **P2** (9x2 shelf x +-4.5 rows 0-1) and stairs moved in. Read for Systems' stair doc: OK with flags: tread 0.28 (foot +-7.5 -> top +-2.18, deck x +-2.18 o -2.25..0, lever (0,-0.75)); the slot is only needed at x +-4.6..8.5 (above 2.2 the flight stands on step 0's roof); COL_Engine (to 3.0) must be cut under the flight + deck; Cam3p biased out front (o -1.2..0.8); no-build tile +-8 rows 0-4 (walk-in). Outline v09 checked = grey box v05c, 0 clashes. NEXT: grey box v06 (P2 shelf + stairs moved in) once Systems settles.

- 2026-12-02: **trays v05 + grey box v06** (P2 shelf + stairs in; deck IN exported, balcony blend only). 43 clash groups: 34 wait on Art (stair slot + COL cut in outline), 5 deck-IN vs Casting Wheel reserve (0.25 m; deck 2.0 deep or trim reserve), 4 bar bot spots on lanes +-1/+-2. Balcony variant flag: the landing (o -1.55..-0.35) meets the balcony deck (o -0.6..1.65) over only 0.25 m, so the balcony deck must reach back to o -1.55. Shelf object names replace the plate names (Coder).

## Next
- When Systems sends the symmetric Y2 numbers, redraw with `ld_sym.py` if the trays moved.
- After the card: final numbers to the Coder (a fixed ring-0 table, `ring0_fixed`).
- Then landmarks, when the Lead says go.

## Tools
- The scripts are in `tools/level/`:
  - `ld_maps.py`, `ld_start.py`, `ld_raids.py`, `ld_court.py`, `ld_ports.py`, `ld_sym.py`.
  - Run `python <script> "D:/Game Dev/Dopamine Factory/reports/board/img"`.
- **Code facts:**
  - `Layout.cs` `PlaceRings`: L2;
  - `Power.Covers`: a rectangle per open side, `HalfWidth` = edge + 6;
  - `Grid`: tile centres on integers; `EngineCore.R` is 23 at 1.5×;
  - `Fight.EdgeFar`.

## 2026-12-02: v06b (deck D-in locked) + lever box placement + frost radial read
- Grey box v06b and trays v05b (deck o −2.0..0) on outline v11: **4 clashes**, all the bar bot spots (Systems).
- Lever box at the deck BACK, face out: `LeverBox_root` (a 0, o −1.45, z 3.9, 180° about up). `Lever_pivot` is at (a 0.74, o −1.55, z 4.06).
  - Pictures: `reports/board/img/Level Designer - Lever box placement v01.png`.
  - Render script: scratchpad `lb_sheet.py` (opens the v06b blend; renders `ArtSource/Environment/EngineGreyBox/renders/LB_place_*`).
  - B9: clear, except that with your back to the box the camera pulls in to 1.35 m.
- Frost v03 read sent to Art + Lead:
  - Engine-centre circle clipped at the sealed diagonals (Systems' doc). Art's face-centred circles wrap the corners and thaw sealed veins.
  - The build area follows the heat by the tile-centre rule. The soft look stays inside R.
  - At the card's 9 m first light, the intake trays and stair feet sit in frost.
- Waiting: Lead commit; UI check of the placement; Systems bot spot.

## 2026-12-02: grey box v07 (director's "final look")
- Everything together on outline v11: **0 clashes**. The bar bot spots are at (±5, o 3.5), and the lever box is mirrored to all 4 decks.
- Sheet: `reports/board/img/Level Designer - Grey box engine v07.png`. Systems and Art have been asked to look first; then it goes to the Lead with the count and the root.
- Art's question (the Casting Wheel slot out to the face under the grate): LD says yes, x ±1.2, o −2.0..0, from z 1.3 (clear of the gutter top at 1.2) to 2.2.
- UI: the lever box placement (v06b/v07) is OK. Both clashes are solved and no back lamps are needed. The root is in the UI's Pulpit spec.
- v07b: Art's outline v12 (the wheel notch) with 0 clashes. v07 sheet OK by Systems + Art; panel 3 relabelled as a plan. Waiting: the Lead's commit and card.
- The Lead committed v07b and the relabelled sheet (22d4adb). HOLD until the director answers the v07 card.
- v07c / trays v05c: Art's Inspection Port v01 replaces the PulpitGrate slats and pan (`InspectionPort_root` at o −1.0, same turn as the lever box). 0 clashes. Sheet: `reports/board/img/Level Designer - Inspection Port in grey box v07c.png`. Waiting: the Lead's commit. Still on HOLD for the v07 card.
- The Lead committed v07c (a878096). New rule: if the Coder is mid-run, export layout FBX to ArtSource first and let the Coder move it into Assets. Still on HOLD for the v07 card.
- Team rule 9 (director): no cross-department talk or reviews unless the director asks, or the design changes gameplay a lot (like the engine). Report to the Lead only.
- The director said YES to the v07 card. HOLD over. Exported v07c FBX for the Coder: ArtSource/Environment/EngineGreyBox/LD_EngineGB_s0_row73_v07c.fbx (trays v05c + Drive_*, one south module, same frame as the trays FBX). Doc: reports/Level Designer - Grey box v07c FBX for the Coder.md. Script: tools/blender/export_ld_engine_greybox_v07c.py.

## 2026-12-02: intake trays as hoppers (director playtest)
- Director: "the intake tray should act more like a hopper ... throwing it in, with actual ore particles dropping in."
- **Trays v06 (draft, not locked):** each 2x2 cell is a square funnel: rim +0.10 (ring 0.10 wide), 45° two-tone slopes to a 0.7 m throat at −0.45, iron collar, black shaft to −2.4. Same footprint (fuel ±10.5..12.5, ore ±12.5..14.5, o 0..2) and feeds as v05c. Iron ridge splits fuel|ore; coloured band on the back rim. Empties `HopperMouth_*` / `HopperThroat_*` per cell for the Coder's particles; `COL_Hopper_*` = slopes + floor at the throat. Old `Basin*` names are gone.
- Script `tools/blender/make_ld_trays_z2_s0_v06.py` (v05c script untouched) → `ArtSource/Environment/Trays/LD_Trays_Z2_s0_v06.blend` + `LD_Trays_Z2_s0_v06_hopper.fbx` (70 objects, ArtSource only). Renders `ArtSource/Environment/Trays/renders/*_v06.png` + `LD_Trays_Z2_section_v05c.png`. Sheet: `reports/board/img/Level Designer - Intake hoppers v06.png` (script `tools/level/ld_hopper_sheet.py`).
- **Next (after the director's pick):** grey box v08 with the hoppers + clash check; then the FBX goes to the Coder.
- **Director YES to hoppers.** Grey box **v08**: `make_ld_engine_greybox_s0.py` (VER v08, reads `TRAYS_FBX` = trays v06 hopper FBX in ArtSource, volumes now export to ArtSource as `LD_EngineGB_Volumes_s0_v08.fbx`); clash script VER v08 (Insert rule allows Hopper* parts) → **0 clashes**. Coder FBX `ArtSource/Environment/EngineGreyBox/LD_EngineGB_s0_row73_v08.fbx` (80 objects, 4 HopperMouth, 4 HopperThroat, 4 COL_Hopper) via `tools/blender/export_ld_engine_greybox_v08.py`. Note: `reports/Level Designer - Grey box v08 FBX for the Coder.md`.
- **Next:** Systems' bar mouth spec (via the Lead) → fill `BAR_MOUTH` / `BAR_MOUTH_BOXES` in the export script (+ volumes/clash if it adds solids), re-export v08 final.
- **v08 FINAL with bar mouths** (Systems' spec): trays v06b (`make_ld_trays_z2_s0_v06.py` VER v06b) adds BarHole/BarFrame/BarLip Iron|Copper at x ±3 (sill 1.1, 0.6 × 0.4, lip to o +0.3), empties BarMouth_Iron/Any/Copper (o −0.3) + BarSpout (0, −1, 7); the gutter + spouts are removed. GB volumes VOL_BarDrop_*_in/_out; clash rule BarDrop added, IsoLimit allows the bar mouth parts → 0 clashes. Final FBX `LD_EngineGB_s0_row73_v08.fbx` (85 objects). Open: Art cuts the real x ±3 holes in the outline (the clash check is vertex-based and can't see a solid wall behind a hole plate).

## Landmarks (job 6), 2026-12-02 restart
- Plan v0 sent to the Lead: `reports/Level Designer - Landmarks plan v0.md` + `reports/board/img/Level Designer - Landmarks plan v0.png` (`tools/level/ld_landmarks.py`). A port masts (2 per port, colour/top per face, lit when the face opens), B corner ruins at the 4 wall gaps, C engine plume height (home beacon). Waiting for the go; then stage-0 boxes in grey box v09 + sight-line check.
- 2026-12-03 director rules (Studio - Locked.md: main-pov-3rd, world-size, coop-plan): third person is the MAIN view, iso is build mode only. Judge layouts from eye height first; every layout card shows a 3rd-person view next to the iso. Next engine grey box touch: add 3rd-person check shots (approach from the south, on the stairs, at the lever, in the court during a raid) and report bad reads. World: Valheim-style, 3-5 km test, rings from the engine, 64 m zones. The landmarks plan v0 was drawn for the ±120 m court; it needs a v1 at world scale (see the note to the Lead).
- 2026-12-03 **Landmarks v1 done** (Lead: hold the v0 go, do v1): `reports/Level Designer - Landmarks v1.md`, the top-down per ring + the sight-lines sheet in reports/board/img/, scripts `tools/level/ld_landmarks_v1.py`, `ld_landmarks_v1_sheet.py`, `tools/blender/make_ld_landmarks_v1.py` (blend + 8 renders in ArtSource/Environment/Landmarks/). PROPOSED rings: Home 0-150, Outskirts 150-600, Wilds 600-1400, Deep 1400-2000 (±60 m wobble). Findings: beacon 150 m × 12 m with glow; big landmarks ≥150 m off the roads. Uncommitted; waiting for the Lead/director.
- 2026-12-05 **Gym sketches v01** (Lead brief Sat 5 Dec): `reports/explore/LD - Gym sketches v01.md`, cards + blend + renders in `ArtSource/Environment/Gyms/`, scripts `tools/level/ld_gyms_layout.py` (numbers), `ld_gyms_plan.py`, `tools/blender/make_ld_gyms_v01.py`. Fight Gym 140×300 (pen r40 + 6 gates, wall/turret stretch at y50, swarm lane 40×180, 300 box); B1 64×64; B2 128×128. Uncommitted; waiting for the director's yes.
- 2026-12-05 **Caller + ranged raider s0 v01** (Lead job 10:45): note `reports/explore/LD - Caller and ranged raider s0 v01.md`, card + blend in `ArtSource/Creatures/Caller/`, renders in Caller/renders + Ranged/renders, scripts `tools/blender/make_ld_raiders_caller_ranged_s0.py`, `tools/level/ld_raiders_card.py`. Caller = bell horn + tripod plant; ranged = shell + mortar tube. Uncommitted.
- 2026-12-05 **Gun turret s0 v01 + pads** (Lead 12:35, the turret split was approved): note `reports/explore/LD - Gun turret s0 + pads v01.md`, cards + FBX + blend + log in `ArtSource/Buildings/Turret/`, scripts `tools/blender/make_ld_turret_s0.py`, `tools/level/ld_turret_cards.py`. 2x2, 1.8 m, hatch east, heat fins west; empties TUR_Pivot / TUR_Muzzle / TUR_AmmoIn. Pads: F4 T1-T4, engine E1-E3 (R 50) + P1/P2 at the port (R 80). Uncommitted.
- 2026-12-06 **World map v03 + Final push arena v01** (Lead roadmap job): `reports/explore/level/` (2 PNG + 2 md), script `tools/level/ld_world_v03_push_arena.py`. Map: hub = Home + bowl (rim 900, 8 causeway spokes, Line ring 650), 4 arms N intake/E compression/S power/W exhaust with Stack banks, Deep under the hub, Tender loop NE via the drowned causeway. Arena: pick A = Turnover lever on the engine top (all pulls 27-56 s); B = S Pulpit fails the N side (70 s). Uncommitted.

## 2026-12-06 Ground Shaft kit s0 v01 (Lead job, M1)
- Done headless (PC busy: no renders): 4 pieces + Bevel T variant, FBX each with COL_ box + empties, blend, one-page sheet (matplotlib).
- Files: ArtSource/Buildings/GroundShaft/ (log.md lists them); scripts tools/blender/make_ld_groundshaft_s0.py, tools/level/ld_groundshaft_sheet.py. Uncommitted.
- Heights: axis 0.42, everything tops 0.6 (hop); take-off socket block 0.9 at the face. Origin = tile centre (Grid.ToTile rounds).
- Open: socket tiles per face (Lead/Systems); Bevel height kept at 0.6; Workbench stills when the PC is free; Shaft Tunnel + Long Shaft gantry not done yet.

## 2026-12-06 Playtest A yard check v01 (Lead job)
- Sheet + note in reports/explore/level/ ("LD - Playtest A yard check v01" .png/.md), script tools/level/ld_yard_check_a.py; positions from main 75ea7dbf code. Uncommitted.
- Findings: Gasket port 23.5 m outside R 50 (first wall can't close it); ring-1 iron frozen with no ground mark; lever hidden 3.9 m up; spilled pile covers the shelf apron (move to +-7,-27); starter coal only in 2 pockets south of the trays; raid lane = build lane, so no shaft from the S face centre.
- Socket question sent to the Lead (A centre / B two per face at +-18..20 / C any tile; pick B).
