# Level Designer: the phase 1 yard made symmetric, with the port B Gasket (card draft)

> **Superseded 2026-12-02.** The director meant the build line (the power field outline), not the ore. See `Level Designer - Phase 1 build line symmetric.md`.

Level Designer, 2026-12-02. This answers the director on ld-court-r3 (`Studio - Locked.md`):
> "Yes, port B … The phase 1 buildable layout is not symmetric: fix it." The trays are also being made symmetric (sys-engine-trays: Y2 kept, stairs up from both sides).

**Pictures** (`reports/board/img/`):
1. `Level Designer - phase 1 yard now vs symmetric.png`: the south face as it is now, next to the proposal.
2. `Level Designer - court with port B.png`: the whole court, with port B on every face.

**Script:** `tools/level/ld_sym.py`.

## Why it's not symmetric now
1. **My start area (S2):**
   - The ring-0 pairs sit at uneven places, built around one fuel line:
     - coal 5 across, 17 m out;
     - iron 18 across, 16 m out;
     - iron −13 across, 19 m out;
     - copper −24 across, 21 m out.
   - The stair is on the west only.
   - The spilled pile is off to the east.
   - The mouths are uneven (+5, +10, −11).
   - It was laid out for the first lesson, not for the shape.
2. **The game (`Layout.cs`, `PlaceRings`, L2):**
   - Ring 0 is placed on 4 bearings across ±30°. Each bearing is jittered, each distance is rolled anywhere from 14 to 20 m, and each patch is flipped at random.
   - The type order is iron, coal, iron, copper, so coal is off-centre.
   - **So every world gets a different, lopsided ring 0,** even with a symmetric plan.
   - (`Ruin.cs` has nothing to do with it: it only makes the red outlines of buildings destroyed in raids.)
3. **The power field (`Power.Covers`) is already symmetric:** ±29.5 m across, 22.5 m deep at the start. Nothing to fix there.

## The proposal: mirror-symmetric, the same on every face
The south face is shown. The other faces are the same layout turned 90°, with their ore frozen.

| What | Where (tiles/m from the face centre, m out from the 1.5× edge) |
|---|---|
| Bar plates | −4..−3, −1..+1, +3..+4 (Systems' Y2, already mirrored) |
| Stairs | **both sides**, ±7..8, each with its 2 × 3 apron |
| Trays | **Systems' Z2: a twin basin at each end, −12..−11 and +11..+12.** Fuel is the inner half, ore the outer, so each end takes both. Everything sits inside −12..+12 |
| Low centre bay | −5..+5, 4 out (Systems) |
| Spilled pile | **centred**, 2 × 2, about 6 m out, just past the low bay |
| Ring 0, inner pairs | on each basin's line (±11.5), 16 m out: **coal west, iron east**. Their belts run straight into the basin |
| Ring 0, outer pairs | at ±25 across, 19 m out: **copper west, iron east**. Each belt turns in to join its side's basin line. The gap to the inner pair is 8.5 m (≥ 8). The bearing is just under 30°, inside the rule and the power field |
| The Gasket | 25 m out. **Port B: one intake port over tiles −12..+12, centred, 25 m wide.** The exhaust ports are the corner openings, 6 m (3 m each side) |

- **The shape is mirror-symmetric; the ore colours are not.** Ring 0 has to be 2 iron : 1 coal : 1 copper (Systems). Every basin takes both fuel and ore, so any ore can go on either side. Coal is an inner pair so the first belt stays short.
- **Port B is 25 m, not 24.** Systems' basins reach tile ±12, and a tile is 1 m centred on its number, so the outer basin lanes run to ±12.5 m. A 24 m port (±12 m) would put half a tile of wall on those lanes. Tiles −12..+12 means 25 m: it keeps the director's one wide port and the straight belts.
- **Walls inside the port (Systems' locked R3 retune):** walls can go on the foundation inside the port at half price, but not on belt tiles. So you narrow the port into your own funnel. The raider cap per gap scales with width: `gap_cap_per_8m` 6.
- **The lessons still work:**
  - the coal pair sits 16 m out, straight on a basin's line, so the first belt is about 16 tiles (`start_belts` 24 still covers it);
  - the pile is where you wake, in front of the plates.
- **R3 with port B:** each open face has one 25 m port plus the corners. Gap-seek (20 m) finds the port from most of a front, so the port is where you fight. The cap is `gap_cap_per_8m` 6, so a 25 m port takes about 19 at once unless you wall it down.

## For the Coder (after the card)
1. **L2 ring 0 becomes a fixed table:**
   - 4 slots per face, as above;
   - no jitter, no random distance, no flip;
   - mirrored by the face's own axis.
   - Ring 1 and beyond stay seeded.
   - Knob `ring0_fixed` 1.
2. **The sealed faces** get the same 4 slots, frozen (locked: frozen ore). This replaces `sealed_pockets_per_side`.
3. **The pile:** centred, about 6 m out.
4. **The Gasket:**
   - foundation pieces from the corner openings (3 m) to the port (±12.5) on each face: 8 pieces of 33 m;
   - walls snap on at `foundation_wall_cost_mult` 0.5, also inside the port (not on belt tiles).
5. **The bot** reads the table, not positions.

## Needs the director's decision (one card)
1. **The symmetric phase 1 yard as drawn:** yes?
   - stairs on both sides;
   - Systems' twin basins at both ends;
   - a centred pile;
   - ring 0 mirrored on the basin lines;
   - port B centred.
2. **Port B at 25 m (tiles −12..+12) instead of 24 m,** so the outer basin lanes pass clear: yes?

## Z2 version, ready if the director picks Z2 on the trays card (2026-12-02)
Systems' final Z2: a twin basin at **−11..−10 and +10..+11**. The fuel half is the inner column (±10), the ore half the outer one (±11).

**Pictures:** `Level Designer - phase 1 yard now vs symmetric (Z2).png` and `Level Designer - court with port B (Z2).png`.

- **Port B goes back to the locked 24 m,** centred (−12..+12 m). The basins' outer edge is ±11.5 m, so each side has 0.5 m spare. The 25 m question above is dropped.
- **The inner pairs are mixed and mirrored:** one coal vein and one iron vein each, on each basin's line (±10.5, 16 m out).
  - A two-lane belt runs straight into the basin, and each lane tips into its own half.
  - Coal and iron come from both ends, as Systems asked.
- **The outer pairs** stay at ±24, 19 m out (copper | iron). Their gap to the inner pairs is 8.5 m.
- **Still 2 iron : 1 coal : 1 copper** across ring 0, counted in veins: 4 iron, 2 coal, 2 copper.
- **The first belt:** coal 16 m out on the basin line, about 16 tiles.
- **If the director picks Z1** (one ore end and one fuel end), the version above stands, with coal on the fuel side and iron on the ore side, but with Z1's offsets (±10..11) and the 24 m port.

## Depends on
- **Systems' symmetric Y2 (Z2, drafted 2026-12-02):** the numbers above. It still goes on Systems' own card; if the basins move, the inner pairs move with them.
- **Art:** the Gasket grey box changes from 8 m gates to the 25 m port. Its corners stay as they are.
