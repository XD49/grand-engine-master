# Level Designer: handover (2026-12-02, round 3)

**State:** the card draft for the symmetric phase 1 yard + port B has gone to the Lead. Waiting on the card and on Systems' symmetric Y2 numbers. Landmarks (job 6) wait.

## Locked by the director (`Studio - Locked.md`)
- **ld-map-rings: L2.** The ore stays put when the engine is 2×.
- **ld-start-area: S2.** The court is symmetric on every face.
- **ld-raid-routes: R3 smoke fronts.**
- **ld-court-r3:**
  - **Port B:** the Gasket on every face, with one 24 m intake port per face (not the triple port).
  - Frozen ore and R3 as drawn.
  - **"The phase 1 buildable layout is not symmetric: fix it."**
  - Watch the trays: sys-engine-trays wants Y2 symmetric, with stairs from both sides.
- **Frost crust look:** reopened ("needs textures"). Art redoes it. Frozen ore itself stays locked.

## Waiting for the card (sent to the Lead 2026-12-02)
- **Doc:** `reports/Level Designer - Phase 1 yard symmetric + port B.md`.
- **Pictures:** `Level Designer - phase 1 yard now vs symmetric.png`, `Level Designer - court with port B.png`. Script: `tools/level/ld_sym.py`.
- **Cause:**
  - my S2 yard was uneven;
  - `Layout.cs` `PlaceRings` jitters, rolls and flips ring 0.
  - `Ruin.cs` isn't involved, and `Power.Covers` is already symmetric.
- **Fix:**
  - stairs on both sides (±7..8), a centred pile 6 m out;
  - ring 0 fixed and mirrored: inner pairs on the basin lines (±11.5, 16 m out; coal west, iron east); outer pairs at ±25, 19 m out (copper | iron);
  - port B centred over tiles −12..+12 (25 m; Systems' Z2 twin basins at ±11..12, fuel inner, ore outer).
- **Card questions:**
  1. the symmetric yard as drawn;
  2. port B at 25 m rather than 24, so the outer basin lanes clear.
- Systems' locked R3 retune: walls can be built inside the port at half price (not on belt tiles); `gap_cap_per_8m` 6.

## Card ld-yard-symmetric is up; waiting for the director (the trays card first)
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
